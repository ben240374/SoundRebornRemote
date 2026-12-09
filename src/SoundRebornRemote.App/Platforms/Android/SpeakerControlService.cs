using Android.App;
using Android.Content;
using Android.Content.PM;
using Android.Graphics;
using Android.Graphics.Drawables;
using Android.Media;
using Android.Media.Session;
using Android.OS;
using SoundReborn.Core;
using SoundReborn.Core.Models;
using SoundRebornRemote.App.Services;

namespace SoundRebornRemote.App;

/// <summary>
/// La notification de lecture, quand l'application passe à l'arrière-plan pendant
/// que l'enceinte joue : ce qui joue, avec sa pochette, et précédent, lecture/pause,
/// suivant, sur l'écran verrouillé comme dans le volet des notifications.
///
/// Elle porte une session multimédia qui se déclare « lecture à distance » : les
/// touches de volume du téléphone règlent alors l'enceinte, écran éteint compris,
/// et le curseur de volume d'Android affiche celui de l'enceinte.
///
/// Le service relit l'enceinte toutes les quelques secondes tant qu'elle joue. Il
/// s'arrête de lui-même quand elle se met en veille, quand elle reste muette un
/// moment, quand elle ne répond plus, ou quand on touche la croix — l'enceinte peut
/// alors passer en veille profonde, comme l'application fermée le permet.
///
/// Le type « mediaPlayback » est celui qu'Android 14 et suivants demandent pour
/// une notification de lecture.
/// </summary>
[Service(Exported = false, ForegroundServiceType = ForegroundService.TypeMediaPlayback)]
public sealed class SpeakerControlService : Service
{
    public const int NotificationId = 4808;

    private const string ChannelId = "playback";
    private const string ActionStart = "be.barbaix.soundrebornremote.CONTROL_START";
    private const string ActionStop = "be.barbaix.soundrebornremote.CONTROL_STOP";
    private const string ActionCommand = "be.barbaix.soundrebornremote.CONTROL_COMMAND";
    private const string ExtraCommand = "command";
    private const string CustomClose = "be.barbaix.soundrebornremote.CLOSE";

    /// <summary>Relecture de l'enceinte pendant la lecture.</summary>
    private static readonly TimeSpan PollInterval = TimeSpan.FromSeconds(8);

    /// <summary>En pause ou à l'arrêt plus longtemps, la notification s'efface.</summary>
    private static readonly TimeSpan IdleLimit = TimeSpan.FromMinutes(3);

    /// <summary>Relectures ratées d'affilée avant d'abandonner (enceinte éteinte, Wi-Fi perdu).</summary>
    private const int MaxFailures = 4;

    /// <summary>Le volume part vers l'enceinte une fois les touches relâchées.</summary>
    private const int VolumeDelayMs = 150;

    private readonly object _gate = new();
    private QuickRemote? _remote;
    private MediaSession? _session;
    private SpeakerVolume? _volume;
    private RemoteSnapshot _snapshot = new();
    private CancellationTokenSource? _loop;
    private Timer? _volumeTimer;
    private int _pendingVolume = -1;
    private bool _foreground;
    private int _failures;
    private DateTimeOffset? _idleSince;

    /// <summary>Vrai pendant que la notification de lecture est affichée.</summary>
    public static bool IsRunning { get; private set; }

    public override IBinder? OnBind(Intent? intent) => null;

    // ---------------------------------------------------------- Démarrage et arrêt

    /// <summary>Affiche la notification de lecture pour l'enceinte de l'état enregistré.</summary>
    public static void Start(Context context)
    {
        var intent = new Intent(context, typeof(SpeakerControlService));
        intent.SetAction(ActionStart);

        if (OperatingSystem.IsAndroidVersionAtLeast(26))
        {
            context.StartForegroundService(intent);
        }
        else
        {
            context.StartService(intent);
        }
    }

    /// <summary>L'application revient : la notification s'efface.</summary>
    public static void Stop(Context context)
    {
        if (!IsRunning)
        {
            return;
        }

        var intent = new Intent(context, typeof(SpeakerControlService));
        intent.SetAction(ActionStop);
        context.StartService(intent);
    }

    public override StartCommandResult OnStartCommand(Intent? intent, StartCommandFlags flags, int startId)
    {
        try
        {
            switch (intent?.Action)
            {
                case ActionStop:
                    // Un service lancé au premier plan doit l'être avant de s'arrêter.
                    if (!_foreground)
                    {
                        ShowFirst(PhoneControl.LoadSnapshot());
                    }

                    Shutdown();
                    return StartCommandResult.NotSticky;

                case ActionCommand:
                    if (!_foreground)
                    {
                        ShowFirst(PhoneControl.LoadSnapshot());
                        StartLoop();
                    }

                    if (Enum.TryParse<RemoteCommand>(intent!.GetStringExtra(ExtraCommand), out var command))
                    {
                        Run(command);
                    }

                    return StartCommandResult.NotSticky;

                default:
                    var snapshot = PhoneControl.LoadSnapshot();

                    if (!_foreground)
                    {
                        // Premier geste obligatoire : la notification, tout de suite,
                        // avant toute question au réseau (Android laisse cinq secondes).
                        ShowFirst(snapshot);
                    }

                    if (!snapshot.HasSpeaker)
                    {
                        Shutdown();
                        return StartCommandResult.NotSticky;
                    }

                    StartLoop();
                    return StartCommandResult.NotSticky;
            }
        }
        catch (Exception)
        {
            // Rien ici ne doit faire tomber l'application : on s'efface.
            Shutdown();
            return StartCommandResult.NotSticky;
        }
    }

    public override void OnDestroy()
    {
        Release();
        base.OnDestroy();
    }

    /// <summary>Session, volume et notification au premier plan, avec l'état connu.</summary>
    private void ShowFirst(RemoteSnapshot snapshot)
    {
        _snapshot = snapshot;
        _remote ??= new QuickRemote(RemoteHttp.Client);
        EnsureSession(snapshot);
        ApplySession(snapshot, art: null);

        var notification = Build(snapshot, art: null);

        if (OperatingSystem.IsAndroidVersionAtLeast(29))
        {
            StartForeground(NotificationId, notification, ForegroundService.TypeMediaPlayback);
        }
        else
        {
            StartForeground(NotificationId, notification);
        }

        _foreground = true;
        IsRunning = true;

        // La pochette arrive ensuite, sans retarder la notification.
        _ = RefreshArtAsync(snapshot);
    }

    private void StartLoop()
    {
        lock (_gate)
        {
            if (_loop is not null)
            {
                return;
            }

            _loop = new CancellationTokenSource();
            _failures = 0;
            _idleSince = null;
            var token = _loop.Token;
            _ = Task.Run(() => LoopAsync(token), token);
        }
    }

    private void Shutdown()
    {
        Release();

        try
        {
            if (_foreground)
            {
                StopForeground(StopForegroundFlags.Remove);
            }
        }
        catch (Exception)
        {
            // Déjà retiré.
        }

        _foreground = false;
        StopSelf();
    }

    private void Release()
    {
        lock (_gate)
        {
            _loop?.Cancel();
            _loop = null;
            _volumeTimer?.Dispose();
            _volumeTimer = null;
        }

        try
        {
            if (_session is not null)
            {
                _session.Active = false;
                _session.Release();
            }
        }
        catch (Exception)
        {
            // Session déjà libérée.
        }

        _session = null;
        _volume = null;
        IsRunning = false;
    }

    // ---------------------------------------------------------- Relecture régulière

    private async Task LoopAsync(CancellationToken ct)
    {
        try
        {
            // Une relecture tout de suite : l'état enregistré peut dater un peu.
            await RefreshAsync(RemoteCommand.Refresh, ct).ConfigureAwait(false);

            while (!ct.IsCancellationRequested)
            {
                await Task.Delay(PollInterval, ct).ConfigureAwait(false);
                await RefreshAsync(RemoteCommand.Refresh, ct).ConfigureAwait(false);
            }
        }
        catch (System.OperationCanceledException)
        {
            // Arrêt demandé.
        }
        catch (Exception)
        {
            OnMain(Shutdown);
        }
    }

    /// <summary>Une commande de la notification : elle part, puis l'affichage suit l'enceinte.</summary>
    private void Run(RemoteCommand command)
    {
        var token = _loop?.Token ?? CancellationToken.None;
        _ = Task.Run(() => RefreshAsync(command, token), token);
    }

    private async Task RefreshAsync(RemoteCommand command, CancellationToken ct)
    {
        var remote = _remote ??= new QuickRemote(RemoteHttp.Client);
        var before = _snapshot;
        var result = await remote.RunAsync(before, command, ct: ct).ConfigureAwait(false);
        var snapshot = result.Snapshot;

        if (ct.IsCancellationRequested)
        {
            return;
        }

        // L'enceinte n'a pas répondu : l'état rendu est celui d'avant.
        if (snapshot.UpdatedAt == before.UpdatedAt)
        {
            if (++_failures >= MaxFailures)
            {
                OnMain(Shutdown);
            }

            return;
        }

        _failures = 0;
        _snapshot = snapshot;
        PhoneControl.SaveSnapshot(snapshot);

        // Les morceaux annoncés pendant l'absence de l'application vont à l'historique.
        if (snapshot.RadioSong is { } song)
        {
            SongHistoryStore.Add(song, snapshot.Station, snapshot.Art, DateTimeOffset.Now);
        }

        if (snapshot.IsStandby)
        {
            OnMain(Shutdown);
            return;
        }

        if (snapshot.IsPlaying)
        {
            _idleSince = null;
        }
        else
        {
            _idleSince ??= DateTimeOffset.Now;

            if (DateTimeOffset.Now - _idleSince > IdleLimit)
            {
                OnMain(Shutdown);
                return;
            }
        }

        var art = await RemoteArt.LoadAsync(snapshot.Art, ct).ConfigureAwait(false);

        OnMain(() =>
        {
            if (!_foreground)
            {
                return;
            }

            ApplySession(snapshot, art);
            Notify(Build(snapshot, art));
            SpeakerWidgetProvider.Update(this, snapshot);
        });
    }

    private async Task RefreshArtAsync(RemoteSnapshot snapshot)
    {
        var art = await RemoteArt.LoadAsync(snapshot.Art).ConfigureAwait(false);

        if (art is null)
        {
            return;
        }

        OnMain(() =>
        {
            if (_foreground && ReferenceEquals(snapshot, _snapshot))
            {
                ApplySession(snapshot, art);
                Notify(Build(snapshot, art));
            }
        });
    }

    // ---------------------------------------------------------- Session multimédia

    private void EnsureSession(RemoteSnapshot snapshot)
    {
        if (_session is not null)
        {
            return;
        }

        _session = new MediaSession(this, "SoundRebornRemote");
        _session.SetCallback(new SessionCallback(this));
        _session.SetSessionActivity(OpenAppIntent());

        // Lecture à distance : les touches de volume du téléphone règlent l'enceinte.
        _volume = new SpeakerVolume(this, Math.Clamp(snapshot.Volume, 0, 100));
        _session.SetPlaybackToRemote(_volume);
        _session.Active = true;
    }

    private void ApplySession(RemoteSnapshot snapshot, Bitmap? art)
    {
        if (_session is null)
        {
            return;
        }

        var metadata = new MediaMetadata.Builder();
        metadata.PutString(MediaMetadata.MetadataKeyTitle, snapshot.Title);
        metadata.PutString(MediaMetadata.MetadataKeyArtist, snapshot.Subtitle);
        metadata.PutString(MediaMetadata.MetadataKeyAlbum, snapshot.SpeakerName);

        if (art is not null)
        {
            metadata.PutBitmap(MediaMetadata.MetadataKeyAlbumArt, art);
        }

        _session.SetMetadata(metadata.Build());

        var state = new PlaybackState.Builder();
        state.SetActions(PlaybackState.ActionPlay | PlaybackState.ActionPause | PlaybackState.ActionPlayPause |
                         PlaybackState.ActionSkipToNext | PlaybackState.ActionSkipToPrevious | PlaybackState.ActionStop);
        state.SetState(
            snapshot.IsPlaying ? PlaybackStateCode.Playing : PlaybackStateCode.Paused,
            PlaybackState.PlaybackPositionUnknown,
            snapshot.IsPlaying ? 1f : 0f);

        // Android 13+ : la croix dans les commandes multimédias du volet.
        state.AddCustomAction(CustomClose, Localization.Get("L_PlaybackClose"), Resource.Drawable.ic_media_close);
        _session.SetPlaybackState(state.Build());

        // Le volume relu prime, sauf pendant qu'on le règle.
        if (_volume is not null && snapshot.Volume >= 0 && _pendingVolume < 0)
        {
            _volume.CurrentVolume = Math.Clamp(snapshot.Volume, 0, 100);
        }
    }

    /// <summary>Un volume demandé par les touches du téléphone ou le curseur d'Android.</summary>
    private void RequestVolume(int volume)
    {
        volume = Math.Clamp(volume, 0, 100);

        if (_volume is not null)
        {
            _volume.CurrentVolume = volume;
        }

        lock (_gate)
        {
            _pendingVolume = volume;
            _volumeTimer?.Dispose();
            _volumeTimer = new Timer(_ => SendVolume(), null, VolumeDelayMs, Timeout.Infinite);
        }
    }

    private void SendVolume()
    {
        int volume;

        lock (_gate)
        {
            volume = _pendingVolume;
        }

        if (volume < 0 || _remote is not { } remote)
        {
            return;
        }

        _ = Task.Run(async () =>
        {
            await remote.SetVolumeAsync(_snapshot, volume).ConfigureAwait(false);

            lock (_gate)
            {
                // Une autre valeur a pu être demandée entre-temps : elle partira à son tour.
                if (_pendingVolume == volume)
                {
                    _pendingVolume = -1;
                }
            }
        });
    }

    private void OnPlayRequested(bool wantPlaying)
    {
        // Lecture demandée alors que l'enceinte joue (ou l'inverse) : rien à basculer.
        if (_snapshot.IsPlaying == wantPlaying && !_snapshot.IsStandby)
        {
            return;
        }

        Run(RemoteCommand.PlayPause);
    }

    // ---------------------------------------------------------- Notification

    private Notification Build(RemoteSnapshot snapshot, Bitmap? art)
    {
        EnsureChannel(this);

        Notification.Builder builder = OperatingSystem.IsAndroidVersionAtLeast(26)
            ? new Notification.Builder(this, ChannelId)
            : new Notification.Builder(this);

        builder.SetSmallIcon(Resource.Drawable.ic_stat_speaker);
        builder.SetContentTitle(string.IsNullOrWhiteSpace(snapshot.Title) ? snapshot.SpeakerName : snapshot.Title);
        builder.SetContentText(snapshot.Subtitle);
        builder.SetSubText(snapshot.SpeakerName);
        builder.SetContentIntent(OpenAppIntent());
        builder.SetDeleteIntent(ServiceIntent(ActionStop, null, 10));
        builder.SetVisibility(NotificationVisibility.Public);
        builder.SetCategory(Notification.CategoryTransport);
        builder.SetShowWhen(false);
        builder.SetOnlyAlertOnce(true);

        if (art is not null)
        {
            builder.SetLargeIcon(art);
        }

        builder.AddAction(CommandAction(Resource.Drawable.ic_media_prev, "L_PlaybackPrevious", RemoteCommand.Previous, 11));
        builder.AddAction(snapshot.IsPlaying
            ? CommandAction(Resource.Drawable.ic_media_pause, "L_PlaybackPause", RemoteCommand.PlayPause, 12)
            : CommandAction(Resource.Drawable.ic_media_play, "L_PlaybackPlay", RemoteCommand.PlayPause, 12));
        builder.AddAction(CommandAction(Resource.Drawable.ic_media_next, "L_PlaybackNext", RemoteCommand.Next, 13));
        builder.AddAction(new Notification.Action.Builder(
            Icon.CreateWithResource(this, Resource.Drawable.ic_media_close),
            Localization.Get("L_PlaybackClose"),
            ServiceIntent(ActionStop, null, 14)).Build());

        var style = new Notification.MediaStyle();
        style.SetShowActionsInCompactView(0, 1, 2);

        if (_session?.SessionToken is { } token)
        {
            style.SetMediaSession(token);
        }

        builder.SetStyle(style);
        return builder.Build();
    }

    private Notification.Action CommandAction(int icon, string labelKey, RemoteCommand command, int requestCode)
        => new Notification.Action.Builder(
            Icon.CreateWithResource(this, icon),
            Localization.Get(labelKey),
            ServiceIntent(ActionCommand, command, requestCode)).Build();

    private PendingIntent ServiceIntent(string action, RemoteCommand? command, int requestCode)
    {
        var intent = new Intent(this, typeof(SpeakerControlService));
        intent.SetAction(action);

        if (command is { } value)
        {
            intent.PutExtra(ExtraCommand, value.ToString());
        }

        return PendingIntent.GetService(this, requestCode, intent, PendingIntentFlags.UpdateCurrent | PendingIntentFlags.Immutable)!;
    }

    private PendingIntent OpenAppIntent()
    {
        var open = new Intent(this, typeof(MainActivity));
        open.SetFlags(ActivityFlags.SingleTop | ActivityFlags.NewTask);
        return PendingIntent.GetActivity(this, 0, open, PendingIntentFlags.UpdateCurrent | PendingIntentFlags.Immutable)!;
    }

    private void Notify(Notification notification)
    {
        try
        {
            if (GetSystemService(NotificationService) is NotificationManager manager)
            {
                manager.Notify(NotificationId, notification);
            }
        }
        catch (Exception)
        {
            // Une notification manquée : la suivante corrigera.
        }
    }

    /// <summary>Canal « Lecture » : importance basse, sans son ni vibration.</summary>
    private static void EnsureChannel(Context context)
    {
        if (!OperatingSystem.IsAndroidVersionAtLeast(26))
        {
            return;
        }

        if (context.GetSystemService(NotificationService) is not NotificationManager manager ||
            manager.GetNotificationChannel(ChannelId) is not null)
        {
            return;
        }

        var channel = new NotificationChannel(ChannelId, Localization.Get("L_PlaybackChannel"), NotificationImportance.Low);
        channel.SetSound(null, null);
        channel.EnableVibration(false);
        channel.SetShowBadge(false);
        manager.CreateNotificationChannel(channel);
    }

    private static void OnMain(Action action)
        => MainThread.BeginInvokeOnMainThread(() =>
        {
            try
            {
                action();
            }
            catch (Exception)
            {
                // Le service ne doit jamais faire tomber l'application.
            }
        });

    // ---------------------------------------------------------- Rappels du système

    /// <summary>Les boutons de la notification et des commandes multimédias d'Android 13+.</summary>
    private sealed class SessionCallback : MediaSession.Callback
    {
        private readonly SpeakerControlService _owner;

        public SessionCallback(SpeakerControlService owner) => _owner = owner;

        public override void OnPlay() => _owner.OnPlayRequested(wantPlaying: true);

        public override void OnPause() => _owner.OnPlayRequested(wantPlaying: false);

        public override void OnSkipToNext() => _owner.Run(RemoteCommand.Next);

        public override void OnSkipToPrevious() => _owner.Run(RemoteCommand.Previous);

        public override void OnStop() => _owner.Shutdown();

        public override void OnCustomAction(string action, Bundle? extras)
        {
            if (action == CustomClose)
            {
                _owner.Shutdown();
            }
        }
    }

    /// <summary>Le volume de l'enceinte, vu par Android comme celui d'un appareil à distance (0 à 100).</summary>
    private sealed class SpeakerVolume : VolumeProvider
    {
        private readonly SpeakerControlService _owner;

        public SpeakerVolume(SpeakerControlService owner, int current)
            : base(VolumeControl.Absolute, 100, current)
            => _owner = owner;

        public override void OnSetVolumeTo(int volume) => _owner.RequestVolume(volume);

        public override void OnAdjustVolume(Adjust direction)
        {
            if (direction == Adjust.Raise)
            {
                _owner.RequestVolume(CurrentVolume + QuickRemote.KeyVolumeStep);
            }
            else if (direction == Adjust.Lower)
            {
                _owner.RequestVolume(CurrentVolume - QuickRemote.KeyVolumeStep);
            }
        }
    }
}

/// <summary>
/// Le client HTTP du widget et de la notification, qui vivent parfois sans
/// l'application ouverte. Sans délai propre : chaque appel pose le sien.
/// </summary>
internal static class RemoteHttp
{
    public static HttpClient Client { get; } = Create();

    private static HttpClient Create()
    {
        var http = new HttpClient { Timeout = Timeout.InfiniteTimeSpan };
        http.DefaultRequestHeaders.ExpectContinue = false;
        return http;
    }
}
