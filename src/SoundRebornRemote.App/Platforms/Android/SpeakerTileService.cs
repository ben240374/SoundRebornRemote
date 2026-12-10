using System.Runtime.Versioning;
using Android.App;
using Android.Content;
using Android.OS;
using Android.Service.QuickSettings;
using SoundReborn.Core;
using SoundReborn.Core.Models;
using SoundRebornRemote.App.Services;

namespace SoundRebornRemote.App;

/// <summary>
/// La tuile du volet des réglages rapides (glisser deux fois vers le bas, puis
/// « Modifier » pour l'ajouter) : lecture/pause de l'enceinte pilotée, sans ouvrir
/// l'application. Allumée pendant la lecture ; son nom est celui de l'enceinte, en
/// dessous ce qu'elle joue.
///
/// Comme le widget, elle part du dernier état connu (<see cref="PhoneControl"/>),
/// relit l'enceinte quand le volet s'ouvre, et passe par <see cref="QuickRemote"/>
/// pour l'appui. Sans enceinte choisie, un appui ouvre l'application.
/// </summary>
[SupportedOSPlatform("android24.0")]
[Service(
    Name = "be.barbaix.soundrebornremote.SpeakerTileService",
    Label = "@string/tile_label",
    Icon = "@drawable/ic_stat_speaker",
    Exported = true,
    Permission = "android.permission.BIND_QUICK_SETTINGS_TILE")]
[IntentFilter(new[] { "android.service.quicksettings.action.QS_TILE" })]
public sealed class SpeakerTileService : TileService
{
    /// <summary>Budget d'une relecture à l'ouverture du volet : il se referme vite.</summary>
    private static readonly TimeSpan RefreshBudget = TimeSpan.FromSeconds(4);

    /// <summary>Un état plus récent que cela n'est pas relu à l'ouverture du volet.</summary>
    private static readonly TimeSpan FreshFor = TimeSpan.FromSeconds(15);

    /// <summary>Budget d'un appui, comme le widget.</summary>
    private static readonly TimeSpan CommandBudget = TimeSpan.FromSeconds(9);

    private readonly Handler _main = new(Looper.MainLooper!);
    private bool _listening;
    private int _busy;

    /// <summary>Compte des appuis : une relecture partie avant un appui n'affiche pas son résultat.</summary>
    private int _clicks;

    public override void OnStartListening()
    {
        base.OnStartListening();
        _listening = true;

        var snapshot = PhoneControl.LoadSnapshot();
        Show(snapshot);

        // L'état a pu changer depuis (télécommande Bose, autre téléphone) : on relit,
        // sauf s'il vient d'être enregistré (l'application ou la notification l'ont
        // à jour, et c'est souvent elles qui demandent ce dessin).
        if (snapshot.HasSpeaker && Volatile.Read(ref _busy) == 0 &&
            DateTimeOffset.Now - snapshot.UpdatedAt > FreshFor)
        {
            _ = RunAsync(snapshot, RemoteCommand.Refresh, RefreshBudget, Volatile.Read(ref _clicks));
        }
    }

    public override void OnStopListening()
    {
        _listening = false;
        base.OnStopListening();
    }

    public override void OnClick()
    {
        base.OnClick();

        var snapshot = PhoneControl.LoadSnapshot();

        if (!snapshot.HasSpeaker)
        {
            OpenApp();
            return;
        }

        // Un appui à la fois : un second pendant la commande inverserait le premier.
        if (Interlocked.Exchange(ref _busy, 1) == 1)
        {
            return;
        }

        // Réponse immédiate à l'appui ; l'état relu suit.
        var clicks = Interlocked.Increment(ref _clicks);
        snapshot.IsPlaying = !snapshot.IsPlaying;
        Show(snapshot);
        _ = RunAsync(PhoneControl.LoadSnapshot(), RemoteCommand.PlayPause, CommandBudget, clicks, release: true);
    }

    /// <param name="clicks">Le compte des appuis au départ : changé depuis, le résultat est dépassé.</param>
    private async Task RunAsync(RemoteSnapshot known, RemoteCommand command, TimeSpan budget, int clicks, bool release = false)
    {
        try
        {
            using var cts = new CancellationTokenSource(budget);
            var result = await new QuickRemote(RemoteHttp.Client).RunAsync(known, command, 0, cts.Token).ConfigureAwait(false);

            if (clicks != Volatile.Read(ref _clicks))
            {
                return;
            }

            PhoneControl.SaveSnapshot(result.Snapshot);
            SpeakerWidgetProvider.Update(ApplicationContext ?? this, result.Snapshot);
            _main.Post(() => Show(result.Snapshot));
        }
        catch (Exception)
        {
            // Enceinte injoignable dans le délai : la tuile reprend le dernier état connu.
            if (clicks == Volatile.Read(ref _clicks))
            {
                _main.Post(() => Show(PhoneControl.LoadSnapshot()));
            }
        }
        finally
        {
            if (release)
            {
                Volatile.Write(ref _busy, 0);
            }
        }
    }

    /// <summary>Dessine la tuile. Rien hors de l'écoute : la tuile n'est alors plus valable.</summary>
    private void Show(RemoteSnapshot snapshot)
    {
        try
        {
            if (!_listening || QsTile is not { } tile)
            {
                return;
            }

            if (!snapshot.HasSpeaker)
            {
                tile.Label = "SoundReborn Remote";
                tile.State = TileState.Inactive;
                SetSubtitle(tile, Localization.Get("L_WidgetNoSpeaker"));
                tile.ContentDescription = Localization.Get("L_WidgetNoSpeaker");
            }
            else
            {
                var what = snapshot.IsStandby
                    ? Localization.Get("L_PowerStandby")
                    : string.IsNullOrWhiteSpace(snapshot.Title) ? Localization.Get(snapshot.IsPlaying ? "L_TilePlaying" : "L_TilePaused") : snapshot.Title;

                tile.Label = string.IsNullOrWhiteSpace(snapshot.SpeakerName) ? "SoundReborn Remote" : snapshot.SpeakerName;
                tile.State = snapshot.IsPlaying && !snapshot.IsStandby ? TileState.Active : TileState.Inactive;
                SetSubtitle(tile, what);
                tile.ContentDescription = $"{tile.Label}, {what}. {Localization.Get(snapshot.IsPlaying ? "L_PlaybackPause" : "L_PlaybackPlay")}";
            }

            tile.UpdateTile();
        }
        catch (Exception)
        {
            // Volet refermé entre-temps : rien à dessiner.
        }
    }

    /// <summary>Le sous-titre n'existe qu'à partir d'Android 10 ; avant, le nom suffit.</summary>
    private static void SetSubtitle(Tile tile, string text)
    {
        if (OperatingSystem.IsAndroidVersionAtLeast(29))
        {
            tile.Subtitle = text;
        }
    }

    /// <summary>Ouvre l'application en refermant le volet (déverrouillage demandé par le système).</summary>
    private void OpenApp()
    {
        try
        {
            var open = new Intent(this, typeof(MainActivity));
            open.SetFlags(ActivityFlags.SingleTop | ActivityFlags.NewTask);

            if (OperatingSystem.IsAndroidVersionAtLeast(34))
            {
                var pending = PendingIntent.GetActivity(this, 0, open, PendingIntentFlags.UpdateCurrent | PendingIntentFlags.Immutable);

                if (pending is not null)
                {
                    StartActivityAndCollapse(pending);
                }
            }
            else
            {
#pragma warning disable CA1422 // Remplacée en Android 14 par la variante PendingIntent, utilisée ci-dessus.
                StartActivityAndCollapse(open);
#pragma warning restore CA1422
            }
        }
        catch (Exception)
        {
            // Ouverture refusée : l'icône de l'application reste là.
        }
    }

    /// <summary>
    /// Demande au système de relire la tuile (l'application a changé d'état). Sans
    /// tuile posée, Android ne fait rien.
    /// </summary>
    public static void RequestUpdate(Context context)
    {
        try
        {
            if (OperatingSystem.IsAndroidVersionAtLeast(24))
            {
                RequestListeningState(context, new ComponentName(context, Java.Lang.Class.FromType(typeof(SpeakerTileService))));
            }
        }
        catch (Exception)
        {
            // Tuile absente, ou refus du système : rien à faire.
        }
    }
}
