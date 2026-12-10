using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SoundReborn.Core;
using SoundReborn.Core.Models;
using SoundRebornRemote.App.Services;

namespace SoundRebornRemote.App.ViewModels;

/// <summary>
/// L'onglet Lecture, côté téléphone : les touches de volume, la notification et
/// le widget qui pilotent l'enceinte hors de l'application, l'historique des
/// morceaux entendus, et le passage de la musique d'une enceinte à l'autre.
/// </summary>
public sealed partial class PlayerViewModel
{
    // ---------------------------------------------------------- Historique des morceaux

    /// <summary>« C'était quoi cette chanson ? » : les morceaux annoncés par les radios.</summary>
    public SongHistoryViewModel History { get; } = new();

    /// <summary>Ouvre Shazam ; remplacé sur Android.</summary>
    public IExternalApps ExternalApps
    {
        get => History.ExternalApps;
        set => History.ExternalApps = value;
    }

    /// <summary>Note le morceau qu'une radio annonce (appelé à chaque titre en direct).</summary>
    private void RecordHeardSong(RadioSong song, string? station, NowPlaying nowPlaying)
        => History.Record(song, station, FirstNonEmpty(nowPlaying.ArtUrl, nowPlaying.Content?.ContainerArt));

    // ---------------------------------------------------------- Widget et notification

    /// <summary>Widget et notification ; remplacés sur Android.</summary>
    public IRemoteSurfaces Surfaces { get; set; } = NoRemoteSurfaces.Instance;

    /// <summary>Les candidats de la vignette affichée, pour le widget et la notification.</summary>
    private string _snapshotArt = "";

    private string _lastPublished = "";

    /// <summary>L'état de l'enceinte pilotée tel que l'écran le montre.</summary>
    public RemoteSnapshot CurrentSnapshot()
    {
        var known = PhoneControl.LoadSnapshot();
        var device = Device;
        var endpoint = device?.Endpoint;

        // Les noms des touches 1 à 6 : ceux affichés ; ceux connus quand l'écran
        // montre la seconde rangée ou qu'une autre enceinte était pilotée.
        var sameSpeaker = endpoint is not null && string.Equals(known.Host, endpoint.Host, StringComparison.OrdinalIgnoreCase);
        var keys = sameSpeaker && known.Keys.Count == RemoteSnapshot.KeyCount
            ? known.Keys.ToList()
            : Enumerable.Repeat("", RemoteSnapshot.KeyCount).ToList();

        foreach (var tile in Presets)
        {
            if (tile.Slot >= 1 && tile.Slot <= RemoteSnapshot.KeyCount)
            {
                keys[tile.Slot - 1] = tile.IsEmpty ? "" : tile.Name;
            }
        }

        return new RemoteSnapshot
        {
            Host = endpoint?.Host ?? "",
            StrPort = endpoint?.StrPort,
            SpeakerName = endpoint?.DisplayName ?? "",
            Title = Title ?? "",
            Subtitle = Subtitle ?? "",
            Art = IsStandby || _snapshotArt.Length == 0 ? null : _snapshotArt,
            IsPlaying = IsPlaying,
            IsStandby = IsStandby,
            Volume = device is null ? -1 : (int)Math.Round(Volume),
            Keys = keys,
            UpdatedAt = DateTimeOffset.Now,
        };
    }

    /// <summary>
    /// Donne l'état affiché au widget, s'il a changé. Appelé après chaque relecture
    /// et à chaque volume réglé ; ne coûte rien quand rien n'a bougé.
    /// </summary>
    private void PublishSnapshot()
    {
        UpdateTransferAvailability();

        if (Device is null)
        {
            return;
        }

        try
        {
            var snapshot = CurrentSnapshot();
            var stamp = snapshot.UpdatedAt;
            snapshot.UpdatedAt = default;
            var identity = snapshot.Serialize();

            if (string.Equals(identity, _lastPublished, StringComparison.Ordinal))
            {
                return;
            }

            _lastPublished = identity;
            snapshot.UpdatedAt = stamp;
            PhoneControl.SaveSnapshot(snapshot);
            Surfaces.Publish(snapshot);
        }
        catch (Exception)
        {
            // Le widget garde son dernier état : l'application, elle, continue.
        }
    }

    /// <summary>
    /// L'application passe à l'arrière-plan : si l'enceinte joue et que
    /// l'utilisateur le veut, la notification de lecture prend le relais.
    /// </summary>
    private void HandOverToNotification()
    {
        if (!PhoneControl.NotificationEnabled || Device is null || IsStandby || !IsPlaying)
        {
            return;
        }

        try
        {
            var snapshot = CurrentSnapshot();
            PhoneControl.SaveSnapshot(snapshot);
            Surfaces.EnterBackground(snapshot);
        }
        catch (Exception)
        {
            // Sans notification, l'application reste utilisable comme avant.
        }
    }

    private void TakeBackFromNotification()
    {
        try
        {
            Surfaces.LeaveBackground();

            // Des morceaux notés pendant l'absence : la liste se relit.
            History.Reload();
        }
        catch (Exception)
        {
            // Rien à reprendre.
        }
    }

    // ---------------------------------------------------------- Touches de volume

    /// <summary>
    /// Une touche de volume du téléphone, application ouverte. Vrai quand elle a
    /// réglé l'enceinte ; faux pour laisser le téléphone régler son propre son
    /// (réglage coupé, aucune enceinte, enceinte en veille).
    /// </summary>
    public bool HandleVolumeKey(bool up)
    {
        if (!PhoneControl.VolumeKeysEnabled || Device is null || IsStandby || _inBackground)
        {
            return false;
        }

        VolumeStep((up ? QuickRemote.KeyVolumeStep : -QuickRemote.KeyVolumeStep).ToString(System.Globalization.CultureInfo.InvariantCulture));
        return true;
    }

    // ---------------------------------------------------------- Passer la musique à une autre enceinte

    /// <summary>Vrai quand une autre enceinte avec l'agent peut reprendre ce qui joue.</summary>
    [ObservableProperty]
    private bool _canTransfer;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsNotTransferring))]
    private bool _isTransferring;

    public bool IsNotTransferring => !IsTransferring;

    private void UpdateTransferAvailability()
        => CanTransfer = Device is { HasStr: true } device &&
                         !IsStandby &&
                         SpeakerChoices.Any(c => c.HasAgent &&
                                                 !string.Equals(c.Host, device.Host, StringComparison.OrdinalIgnoreCase));

    /// <summary>
    /// « Passer à une autre enceinte » : l'enceinte choisie reprend ce qui joue,
    /// celle-ci se met en veille, et l'application pilote la nouvelle.
    /// </summary>
    [RelayCommand]
    private async Task TransferAsync()
    {
        if (Device is not { } source || IsTransferring)
        {
            return;
        }

        var targets = SpeakerChoices
            .Where(c => c.HasAgent && !string.Equals(c.Host, source.Host, StringComparison.OrdinalIgnoreCase))
            .ToList();

        if (targets.Count == 0)
        {
            ShowTransferError(Localization.Get("S_TransferNoOther"));
            return;
        }

        IsTransferring = true;

        try
        {
            var plan = await PlaybackTransfer.PlanAsync(source).ConfigureAwait(true);

            if (plan.Plan is not { } what)
            {
                ShowTransferError(RefusalText(plan.Refusal, null, source.Endpoint.DisplayName));
                return;
            }

            var names = targets.Select(t => t.Name).ToArray();
            var choice = await Shell.Current.DisplayActionSheetAsync(
                Localization.Get("L_TransferQuestion", what.Name),
                Localization.Get("L_Cancel"),
                null,
                names).ConfigureAwait(true);

            var target = targets.FirstOrDefault(t => t.Name == choice);

            if (target is null || !ReferenceEquals(source, Device))
            {
                return;
            }

            var arrival = SpeakerDevice.CreateLight(target.Endpoint, Speakers.Http);
            var outcome = await PlaybackTransfer.ExecuteAsync(source, arrival, what).ConfigureAwait(true);

            if (!outcome.Succeeded)
            {
                // Le moteur Spotify d'arrivée a dit pourquoi (pas de compte, Premium…).
                var spotifyReason = outcome.Refusal == TransferRefusal.SpotifyFailed || SpotifyFailureText(outcome.Code) is not null;
                ShowTransferError(spotifyReason
                    ? Localization.Get("S_TransferSpotifyFailed", target.Name, SpotifyFailureOrGeneric(outcome.Code))
                    : RefusalText(outcome.Refusal, outcome.Server, target.Name));
                return;
            }

            // La nouvelle enceinte devient celle qu'on pilote : on la voit jouer.
            await Speakers.SelectAsync(target.Endpoint).ConfigureAwait(true);

            ShowInfo(Localization.Get(
                outcome.SourceStillOn ? "S_TransferDoneSourceOn" : "S_TransferDone",
                target.Name,
                source.Endpoint.DisplayName));
        }
        catch (Exception ex)
        {
            ShowError(ex);
        }
        finally
        {
            IsTransferring = false;
        }
    }

    private void ShowTransferError(string message)
    {
        IsError = true;
        StatusMessage = message;
    }

    private static string RefusalText(TransferRefusal refusal, string? server, string speaker) => refusal switch
    {
        TransferRefusal.NoAgent => Localization.Get("S_TransferNeedsAgent"),
        TransferRefusal.NothingPlaying => Localization.Get("S_TransferNothing", speaker),
        TransferRefusal.Grouped => Localization.Get("S_TransferGrouped"),
        TransferRefusal.ServerOffline => LibraryOfflineMessage(server),
        TransferRefusal.Failed => Localization.Get("S_TransferFailed", speaker),
        TransferRefusal.TargetTooOld => Localization.Get("S_TransferSpotifyTooOld", speaker),
        _ => Localization.Get("S_TransferNotMovable"),
    };
}
