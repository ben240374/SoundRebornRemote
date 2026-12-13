using CommunityToolkit.Mvvm.Input;
using SoundReborn.Core;
using SoundRebornRemote.App.Services;

namespace SoundRebornRemote.App.ViewModels;

/// <summary>
/// « Renommer l'enceinte », dans la carte de l'enceinte active : l'enceinte
/// DÉSIGNÉE, comme le diagnostic. Avec l'agent STR, le nom passe par lui
/// (PUT /api/box/name) : il le nettoie et recolle le compte que le firmware remet
/// à zéro à chaque changement de nom. Sans agent, directement au firmware.
/// </summary>
public sealed partial class SettingsViewModel
{
    /// <summary>Longueur maximale proposée à la saisie.</summary>
    internal const int MaxSpeakerNameLength = 64;

    [RelayCommand]
    private async Task RenameSpeakerAsync()
    {
        var endpoint = Speakers.SelectedEndpoint ?? Device?.Endpoint;

        if (endpoint is null)
        {
            ShowInfo(Localization.Get("S_SelectFirst"));
            return;
        }

        if (IsBusy)
        {
            return;
        }

        var current = endpoint.DisplayName;

        var typed = await Shell.Current.DisplayPromptAsync(
            Localization.Get("L_SpeakerRenameTitle"),
            Localization.Get("L_SpeakerRenameMessage"),
            Localization.Get("L_KeyRenameGo"),
            Localization.Get("L_Cancel"),
            maxLength: MaxSpeakerNameLength,
            initialValue: endpoint.Name).ConfigureAwait(true);

        // Annuler, ne rien taper ou garder le même nom n'envoie rien.
        var wanted = (typed ?? "").Trim();
        var clean = SpeakerName.Sanitise(wanted);

        if (clean.Length == 0 || string.Equals(clean, endpoint.Name, StringComparison.Ordinal))
        {
            return;
        }

        IsBusy = true;

        try
        {
            string stored;

            if (endpoint.StrPort is int port)
            {
                var device = Device;
                var agent = device is not null && device.Str is not null &&
                            string.Equals(device.Host, endpoint.Host, StringComparison.OrdinalIgnoreCase)
                    ? device.Str
                    : new StrApiClient(endpoint.Host, port, Speakers.Http);

                stored = await agent.SetSpeakerNameAsync(clean).ConfigureAwait(true);
            }
            else
            {
                await new BoseApiClient(endpoint.Host, Speakers.Http).SetNameAsync(clean).ConfigureAwait(true);
                stored = clean;
            }

            // La liste des enceintes, l'étiquette du haut et la mémoire suivent le nouveau nom.
            endpoint.Name = stored;
            Speakers.SaveKnownSpeakers();

            // Seule l'étiquette change : relancer tout ApplyCurrentSpeaker relirait
            // réveils, écran et batterie pour rien.
            if (ReferenceEquals(Speakers.SelectedEndpoint ?? Device?.Endpoint, endpoint))
            {
                CurrentSpeakerLabel = $"{endpoint.DisplayName} — {endpoint.Summary}";
            }

            ShowInfo(string.Equals(stored, wanted, StringComparison.Ordinal)
                ? Localization.Get("S_SpeakerRenamed", current, stored)
                : Localization.Get("S_SpeakerRenamedCleaned", stored));
        }
        catch (Exception ex)
        {
            ShowError(ex);
        }
        finally
        {
            IsBusy = false;
        }
    }
}
