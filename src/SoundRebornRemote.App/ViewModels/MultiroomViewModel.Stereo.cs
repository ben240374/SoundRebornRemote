using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SoundReborn.Core;
using SoundReborn.Core.Models;
using SoundRebornRemote.App.Services;

namespace SoundRebornRemote.App.ViewModels;

/// <summary>
/// Paire stéréo : deux SoundTouch 10 qui jouent ensemble, l'enceinte pilotée à
/// gauche, l'autre à droite. Tout passe par l'agent STR de l'enceinte de gauche
/// (POST /api/box/zone avec « stereo »), qui pilote /addGroup du firmware et
/// vérifie la paire sur les deux enceintes. Une paire n'est pas un groupe
/// multi-pièces : elle se crée, se renomme et se défait ici, à part.
/// </summary>
public sealed partial class MultiroomViewModel
{
    /// <summary>Les enceintes proposées comme moitié droite, dans l'ordre de <see cref="StereoPartnerLabels"/>.</summary>
    private readonly List<SpeakerEndpoint> _stereoPartners = new();

    /// <summary>Les adresses des deux moitiés de la paire en cours, lues sur l'agent.</summary>
    private IReadOnlyList<string> _stereoMemberIps = Array.Empty<string>();

    public ObservableCollection<string> StereoPartnerLabels { get; } = new();

    /// <summary>
    /// Vrai quand la carte « Paire stéréo » a un sens : un agent STR assez récent et
    /// une enceinte qui peut être une SoundTouch 10. Seule la SoundTouch 10 sait
    /// former une paire ; les autres modèles ne voient pas la carte.
    /// </summary>
    [ObservableProperty]
    private bool _canUseStereo;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsNotStereoPair))]
    [NotifyPropertyChangedFor(nameof(StereoPairLabel))]
    private bool _isStereoPair;

    public bool IsNotStereoPair => !IsStereoPair;

    /// <summary>Le nom que portent les enceintes ; « Stereo pair » quand personne ne l'a nommée.</summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(StereoPairLabel))]
    private string _stereoPairName = "";

    /// <summary>« Paire stéréo « Salon » », ou « Paire stéréo » seul pour une paire sans nom.</summary>
    public string StereoPairLabel => IsDefaultPairName(StereoPairName)
        ? Localization.Get("L_StereoPairDefault")
        : Localization.Get("L_InStereoPair", StereoPairName.Trim());

    /// <summary>Le nom que l'agent donne à une paire que personne n'a nommée.</summary>
    private const string AgentDefaultPairName = "Stereo pair";

    /// <summary>Vrai pour une paire sans nom à elle : vide, ou le nom par défaut de l'agent.</summary>
    private static bool IsDefaultPairName(string? name)
        => string.IsNullOrWhiteSpace(name) || string.Equals(name.Trim(), AgentDefaultPairName, StringComparison.OrdinalIgnoreCase);

    /// <summary>Le nom saisi : celui d'une paire à créer, ou le nouveau nom de la paire en cours.</summary>
    [ObservableProperty]
    private string _stereoName = "";

    [ObservableProperty]
    private int _stereoPartnerIndex = -1;

    [ObservableProperty]
    private bool _hasStereoPartners;

    /// <summary>Faux pendant une opération sur la paire (jusqu'à une minute) : les boutons attendent.</summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsStereoIdle))]
    private bool _isStereoBusy;

    public bool IsStereoIdle => !IsStereoBusy;

    private SpeakerEndpoint? SelectedPartner =>
        StereoPartnerIndex >= 0 && StereoPartnerIndex < _stereoPartners.Count ? _stereoPartners[StereoPartnerIndex] : null;

    /// <summary>
    /// Vrai pour une SoundTouch 10, et pour un modèle encore inconnu : le firmware
    /// tranche alors lui-même. Faux pour tout modèle connu qui n'en est pas une.
    /// </summary>
    internal static bool MaybeStereoModel(string? type)
        => string.IsNullOrWhiteSpace(type) || type.Contains("SoundTouch 10", StringComparison.OrdinalIgnoreCase);

    private void ResetStereo(bool canUse)
    {
        CanUseStereo = canUse;
        IsStereoPair = false;
        StereoPairName = "";
        _stereoMemberIps = Array.Empty<string>();
        _stereoPartners.Clear();
        StereoPartnerLabels.Clear();
        StereoPartnerIndex = -1;
        HasStereoPartners = false;
    }

    /// <summary>
    /// Lit l'état stéréo de l'enceinte pilotée. Sur un autre modèle que la
    /// SoundTouch 10, rien n'est lu : le firmware de certains châssis met plusieurs
    /// secondes à répondre qu'il n'a pas de paire.
    /// </summary>
    private async Task LoadStereoAsync(SpeakerDevice device)
    {
        // L'enceinte choisie à droite survit à la relecture, si elle est encore proposée.
        var keptPartner = SelectedPartner?.Host;

        ResetStereo(device.Str is not null && !device.AgentTooOld && MaybeStereoModel(device.Endpoint.Type));

        if (!CanUseStereo || device.Str is null)
        {
            return;
        }

        var facts = await device.Str.GetZoneFactsAsync().ConfigureAwait(true);

        if (facts is { Stereo: true })
        {
            IsStereoPair = true;
            StereoPairName = facts.StereoName?.Trim() ?? "";
            // Le champ montre le nom à changer ; vide pour une paire sans nom, l'indication s'y lit alors.
            StereoName = IsDefaultPairName(StereoPairName) ? "" : StereoPairName;
            _stereoMemberIps = facts.StereoMemberIps;
            return;
        }

        foreach (var endpoint in Speakers.KnownSpeakers)
        {
            if (string.Equals(endpoint.Host, device.Host, StringComparison.OrdinalIgnoreCase) ||
                !endpoint.HasStr ||
                !MaybeStereoModel(endpoint.Type))
            {
                continue;
            }

            _stereoPartners.Add(endpoint);
            StereoPartnerLabels.Add(endpoint.DisplayName);
        }

        HasStereoPartners = _stereoPartners.Count > 0;

        var kept = _stereoPartners.FindIndex(p => string.Equals(p.Host, keptPartner, StringComparison.OrdinalIgnoreCase));
        StereoPartnerIndex = kept >= 0 ? kept : (_stereoPartners.Count == 1 ? 0 : -1);
    }

    [RelayCommand]
    private async Task CreateStereoPairAsync()
    {
        var device = Device;

        if (device is null)
        {
            IsError = true;
            StatusMessage = Localization.Get("S_NoSpeaker");
            return;
        }

        if (device.Str is null)
        {
            IsError = true;
            StatusMessage = Localization.Get("S_StereoNeedsAgent");
            return;
        }

        if (device.AgentTooOld)
        {
            IsError = true;
            StatusMessage = AgentTooOldForGroups(device);
            return;
        }

        if (IsStereoPair)
        {
            ShowInfo(Localization.Get("S_StereoAlreadyPaired"));
            return;
        }

        // Une enceinte d'un groupe multi-pièces ne peut pas devenir la moitié d'une
        // paire : le groupe resterait debout derrière elle. L'agent le refuse aussi ;
        // on le dit avant de réveiller quoi que ce soit.
        if (IsGrouped)
        {
            IsError = true;
            StatusMessage = Localization.Get("S_StereoInGroup");
            return;
        }

        var partner = SelectedPartner;

        if (partner is null)
        {
            ShowInfo(Localization.Get("S_StereoPickPartner"));
            return;
        }

        var name = string.IsNullOrWhiteSpace(StereoName) ? null : StereoName.Trim();

        IsStereoBusy = true;
        ShowInfo(Localization.Get("S_StereoPairing"));

        try
        {
            var result = await device.Str.CreateStereoPairAsync(new StrStereoPairRequest
            {
                Master = new StrZoneMemberRef { DeviceId = device.Endpoint.DeviceId, Ip = device.Host },
                Slaves = { new StrZoneMemberRef { DeviceId = partner.DeviceId, Ip = partner.Host } },
                Name = name,
            }).ConfigureAwait(true);

            if (result.Ok)
            {
                await RelayPairDocumentAsync(result).ConfigureAwait(true);

                var given = name ?? result.Name;
                ShowInfo(IsDefaultPairName(given)
                    ? Localization.Get("S_StereoPairedUnnamed")
                    : Localization.Get("S_StereoPaired", given!.Trim()));
            }
            else
            {
                // Une paire que l'agent a défaite aussitôt (une seule moitié la gardait)
                // laisse peut-être une fiche chez la partenaire : on l'efface pour lui.
                if (!string.IsNullOrEmpty(result.Reason))
                {
                    await RelayPairClearAsync(result.PartnerMargeCleared, result.PartnerIp).ConfigureAwait(true);
                }

                IsError = true;
                StatusMessage = StereoFailureText(result);
            }
        }
        catch (Exception ex)
        {
            ShowError(ex);
        }
        finally
        {
            IsStereoBusy = false;
        }

        await RefreshKeepingStatusAsync();
    }

    /// <summary>Ce que l'écran dit d'une paire qui ne s'est pas formée, la raison de l'agent d'abord.</summary>
    private static string StereoFailureText(StrStereoPairResult result)
    {
        if (result.Reason == "partnerUnreachable")
        {
            return Localization.Get("S_StereoPartnerUnreachable");
        }

        if (result.Reason == "partnerDidNotStore")
        {
            return Localization.Get("S_StereoPartnerDidNotStore");
        }

        if (result.InZone)
        {
            return Localization.Get("S_StereoInGroup");
        }

        if (result.StoredGroup)
        {
            return Localization.Get("S_StereoStoredGroup");
        }

        return string.IsNullOrWhiteSpace(result.Error)
            ? Localization.Get("S_StereoFailed")
            : Localization.Get("S_StereoFailedDetail", result.Error!.Trim());
    }

    [RelayCommand]
    private async Task RenameStereoPairAsync()
    {
        var device = Device;

        if (device?.Str is null)
        {
            IsError = true;
            StatusMessage = Localization.Get(device is null ? "S_NoSpeaker" : "S_StereoNeedsAgent");
            return;
        }

        if (!IsStereoPair)
        {
            ShowInfo(Localization.Get("S_StereoNotPaired"));
            return;
        }

        var name = (StereoName ?? "").Trim();

        if (name.Length == 0)
        {
            ShowInfo(Localization.Get("S_StereoNameEmpty"));
            return;
        }

        // Un agent plus ancien ne connaît pas ce point : il répondrait 404.
        if (AgentRequirement.IsBelow(device.AgentVersionText, AgentRequirement.StereoNames))
        {
            IsError = true;
            StatusMessage = Localization.Get("S_StereoRenameAgent", device.AgentVersionText, AgentRequirement.StereoNamesLabel);
            return;
        }

        IsStereoBusy = true;

        try
        {
            await device.Str.SetStereoNameAsync(name).ConfigureAwait(true);

            // Chaque moitié garde sa propre copie du nom : la seconde aussi doit l'apprendre.
            var others = _stereoMemberIps
                .Where(ip => !string.Equals(ip, device.Host, StringComparison.OrdinalIgnoreCase) && ip != "127.0.0.1")
                .ToList();

            var missed = new List<string>();

            foreach (var ip in others)
            {
                var agent = await AgentForAsync(ip).ConfigureAwait(true);

                try
                {
                    if (agent is null)
                    {
                        missed.Add(NameOf(ip));
                        continue;
                    }

                    await agent.SetStereoNameAsync(name).ConfigureAwait(true);
                }
                catch (Exception)
                {
                    missed.Add(NameOf(ip));
                }
            }

            if (others.Count == 0)
            {
                // L'agent n'a pas dit qui est l'autre moitié : on ne peut pas la prévenir.
                IsError = true;
                StatusMessage = Localization.Get("S_StereoRenamedSelfOnly", name);
            }
            else if (missed.Count > 0)
            {
                IsError = true;
                StatusMessage = Localization.Get("S_StereoRenamedPartial", name, string.Join(", ", missed));
            }
            else
            {
                ShowInfo(Localization.Get("S_StereoRenamed", name));
            }
        }
        catch (Exception ex)
        {
            ShowError(ex);
        }
        finally
        {
            IsStereoBusy = false;
        }

        await RefreshKeepingStatusAsync();
    }

    [RelayCommand]
    private async Task UndoStereoPairAsync()
    {
        var device = Device;

        if (device?.Str is null)
        {
            IsError = true;
            StatusMessage = Localization.Get(device is null ? "S_NoSpeaker" : "S_StereoNeedsAgent");
            return;
        }

        if (!IsStereoPair)
        {
            ShowInfo(Localization.Get("S_StereoNotPaired"));
            return;
        }

        var question = IsDefaultPairName(StereoPairName)
            ? Localization.Get("L_StereoUndoAskUnnamed")
            : Localization.Get("L_StereoUndoAsk", StereoPairName.Trim());

        if (!await ConfirmChoiceAsync(question, Localization.Get("L_StereoUndo")).ConfigureAwait(true))
        {
            return;
        }

        IsStereoBusy = true;

        try
        {
            // « ?stereo=1 » : seule cette demande défait une paire. La dissolution
            // ordinaire du groupe la laisse en place, et c'est voulu.
            var result = await device.Str.DissolveZoneAsync(stereo: true).ConfigureAwait(true);

            if (result.Nothing)
            {
                // L'agent n'a trouvé aucune paire : rien n'a changé, et on ne l'annonce pas défaite.
                IsError = true;
                StatusMessage = Localization.Get("S_StereoNotPaired");
            }
            else if (!result.Ok)
            {
                IsError = true;
                StatusMessage = Localization.Get("S_StereoUndoUnconfirmed");
            }
            else
            {
                if (result.Stereo)
                {
                    await RelayPairClearAsync(result.PartnerMargeCleared, result.PartnerIp).ConfigureAwait(true);
                }

                ShowInfo(Localization.Get("S_StereoUndone"));
            }
        }
        catch (Exception ex)
        {
            ShowError(ex);
        }
        finally
        {
            IsStereoBusy = false;
        }

        await RefreshKeepingStatusAsync();
    }

    /// <summary>
    /// Pose chez la partenaire le document de la paire, quand l'agent de gauche n'a
    /// pas pu le faire (les agents de la série I ne se parlent pas, le téléphone
    /// joint les deux). Au mieux : la paire existe déjà, seule la fiche de la
    /// partenaire reste à corriger, ce que l'agent refera à la prochaine occasion.
    /// </summary>
    private async Task RelayPairDocumentAsync(StrStereoPairResult result)
    {
        if (result.PartnerMargeSynced == true ||
            string.IsNullOrWhiteSpace(result.CanonicalGroup) ||
            string.IsNullOrWhiteSpace(result.PartnerIp))
        {
            return;
        }

        if (await AgentForAsync(result.PartnerIp!).ConfigureAwait(true) is { } agent)
        {
            await agent.SetPairDocumentAsync(result.CanonicalGroup!).ConfigureAwait(true);
        }
    }

    /// <summary>Efface chez la partenaire la fiche d'une paire défaite, quand l'agent n'a pas pu. Au mieux.</summary>
    private async Task RelayPairClearAsync(bool? alreadyCleared, string? partnerIp)
    {
        if (alreadyCleared == true || string.IsNullOrWhiteSpace(partnerIp))
        {
            return;
        }

        if (await AgentForAsync(partnerIp!).ConfigureAwait(true) is { } agent)
        {
            await agent.ClearPairDocumentAsync().ConfigureAwait(true);
        }
    }

    /// <summary>
    /// L'agent STR d'une autre enceinte : son port connu, sinon celui que la
    /// sonde trouve. Null quand aucun agent ne répond.
    /// </summary>
    private async Task<StrApiClient?> AgentForAsync(string ip)
    {
        var known = Speakers.KnownSpeakers.FirstOrDefault(k =>
            string.Equals(k.Host, ip, StringComparison.OrdinalIgnoreCase));

        if (known?.StrPort is int port)
        {
            return new StrApiClient(ip, port, Speakers.Http);
        }

        var found = await StrApiClient.ProbeAsync(ip, Speakers.Http, TimeSpan.FromSeconds(3)).ConfigureAwait(true);
        return found is { } probe ? new StrApiClient(ip, probe.Port, Speakers.Http) : null;
    }

    /// <summary>Le nom qu'on connaît à une adresse, sinon l'adresse.</summary>
    private string NameOf(string ip)
        => Speakers.KnownSpeakers.FirstOrDefault(k => string.Equals(k.Host, ip, StringComparison.OrdinalIgnoreCase))?.DisplayName ?? ip;

    /// <summary>Une question à deux réponses : <paramref name="proceed"/> ou « Annuler ». Vrai seulement pour la première.</summary>
    private static async Task<bool> ConfirmChoiceAsync(string question, string proceed)
    {
        var choice = await Shell.Current.DisplayActionSheetAsync(
            question,
            Localization.Get("L_Cancel"),
            null,
            proceed).ConfigureAwait(true);

        return choice == proceed;
    }
}
