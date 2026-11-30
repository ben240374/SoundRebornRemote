using Android.Content;
using Android.Net;
using SoundReborn.Core.Recording;
using SoundRebornRemote.App.Services;
using DefaultHttpDataSource = AndroidX.Media3.DataSource.DefaultHttpDataSource;
using DefaultMediaSourceFactory = AndroidX.Media3.ExoPlayer.Source.DefaultMediaSourceFactory;
using ExoPlayerBuilder = AndroidX.Media3.ExoPlayer.ExoPlayerBuilder;
using IExoPlayer = AndroidX.Media3.ExoPlayer.IExoPlayer;
using MediaItem = AndroidX.Media3.Common.MediaItem;
using PlaybackException = AndroidX.Media3.Common.PlaybackException;

namespace SoundRebornRemote.App;

/// <summary>
/// Écoute d'une station sur l'appareil, par Media3 (ExoPlayer), le lecteur de
/// Google qu'utilisent la plupart des applications de radio Android. Le lecteur
/// intégré d'Android (MediaPlayer) refusait des flux AAC que l'enceinte joue sans
/// peine (Nostalgie Belgique, Sud Radio) : renvois avec jeton, début de flux au
/// milieu d'une trame, connexion perdue. Rien n'est enregistré : le son sort du
/// haut-parleur ou du casque, puis tout est libéré.
///
/// Le lecteur est créé et piloté depuis le fil principal : ses rappels (prêt,
/// erreur, fin) y arrivent aussi, ce qui évite toute course avec un arrêt
/// demandé entre-temps.
/// </summary>
public sealed class AndroidStreamPreview : IStreamPreview
{
    /// <summary>Le flux doit commencer à jouer dans ce délai, sinon l'essai échoue (voir PreviewRetry).</summary>
    private static readonly TimeSpan StartTimeout = TimeSpan.FromSeconds(15);

    /// <summary>Media3 : STATE_READY et STATE_ENDED (Player.STATE_*).</summary>
    private const int StateReady = 3;
    private const int StateEnded = 4;

    private readonly HttpClient _http;
    private IExoPlayer? _player;
    private PreviewPlayerListener? _listener;

    /// <summary>Le relais local de l'essai en cours (voir <see cref="StreamRelay"/>), ou null.</summary>
    private StreamRelay? _relay;

    /// <summary>Numéro de l'écoute en cours : un rappel d'une écoute déjà remplacée est ignoré.</summary>
    private int _generation;

    public AndroidStreamPreview(HttpClient http) => _http = http;

    public bool IsSupported => true;

    public string DeviceKind => Microsoft.Maui.Devices.DeviceInfo.Current.Idiom == DeviceIdiom.Tablet ? "tablet"
        : Microsoft.Maui.Devices.DeviceInfo.Current.Idiom == DeviceIdiom.Phone ? "phone"
        : "other";

    public bool IsOnMobileData
    {
        get
        {
            try
            {
                var manager = Android.App.Application.Context.GetSystemService(Context.ConnectivityService) as ConnectivityManager;
                var capabilities = manager?.GetNetworkCapabilities(manager.ActiveNetwork);

                return capabilities is not null &&
                       capabilities.HasTransport(TransportType.Cellular) &&
                       !capabilities.HasTransport(TransportType.Wifi);
            }
            catch (Exception)
            {
                return false;
            }
        }
    }

    public event EventHandler? Ended;

    /// <summary>
    /// Démarre l'écoute, avec de nouveaux essais quand le lecteur échoue (voir
    /// <see cref="PreviewRetry"/>) : le premier sur l'adresse de la station, les
    /// suivants par le relais local, qui sert au lecteur un flux déjà propre.
    /// </summary>
    public Task StartAsync(string url, CancellationToken ct)
        => PreviewRetry.RunAsync(url, StartOnceAsync, StartRelayAsync, ct);

    /// <summary>Un nouveau relais local pour cette station ; l'ancien, s'il y en avait un, s'arrête.</summary>
    private async Task<string> StartRelayAsync(string url, CancellationToken ct)
    {
        // Liste .pls / .m3u : le relais ouvre directement le flux qu'elle contient.
        var playable = await StreamPreparer.ResolveForPlaybackAsync(_http, url, ct).ConfigureAwait(false);

        // Écoute arrêtée ou remplacée entre-temps : ce relais ne doit pas prendre
        // la place de celui d'une écoute plus récente.
        ct.ThrowIfCancellationRequested();

        var relay = StreamRelay.Start(_http, playable);
        Interlocked.Exchange(ref _relay, relay)?.Dispose();
        return relay.Url;
    }

    private void DisposeRelay() => Interlocked.Exchange(ref _relay, null)?.Dispose();

    private async Task StartOnceAsync(string url, CancellationToken ct)
    {
        // Liste .pls / .m3u : le lecteur veut l'adresse du flux qu'elle contient.
        var playable = await StreamPreparer.ResolveForPlaybackAsync(_http, url, ct).ConfigureAwait(false);

        await MainThread.InvokeOnMainThreadAsync(async () =>
        {
            // Une écoute plus récente a pu être demandée pendant la lecture de la
            // liste .pls / .m3u : celle-ci ne doit pas l'arrêter en démarrant.
            ct.ThrowIfCancellationRequested();

            // Le lecteur précédent seulement : le relais de cet essai doit rester.
            StopPlayer();

            var generation = ++_generation;
            var ready = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);

            var listener = new PreviewPlayerListener(
                state =>
                {
                    if (generation != _generation)
                    {
                        return;
                    }

                    if (state == StateReady)
                    {
                        ready.TrySetResult();
                    }
                    else if (state == StateEnded && ready.Task.IsCompleted)
                    {
                        // Le flux s'est arrêté de lui-même pendant l'écoute.
                        Release(generation);
                        Ended?.Invoke(this, EventArgs.Empty);
                    }
                },
                error =>
                {
                    if (generation != _generation)
                    {
                        return;
                    }

                    // Avant le départ : l'essai échoue. Après : le flux s'est coupé.
                    if (!ready.TrySetException(new IOException(Describe(error))))
                    {
                        Release(generation);
                        Ended?.Invoke(this, EventArgs.Empty);
                    }
                });

            IExoPlayer? player = null;

            try
            {
                player = new ExoPlayerBuilder(Android.App.Application.Context).Build()
                    ?? throw new InvalidOperationException("ExoPlayer");
                _player = player;
                _listener = listener;
                player.AddListener(listener);

                // Certaines stations refusent un lecteur sans User-Agent ; d'autres
                // renvoient de http vers https (ou l'inverse) : ExoPlayer ne suit ces
                // renvois que si on le lui permet.
                var http = new DefaultHttpDataSource.Factory();
                http.SetUserAgent("SoundRebornRemote (Android)");
                http.SetAllowCrossProtocolRedirects(true);
                http.SetConnectTimeoutMs(10_000);
                http.SetReadTimeoutMs(15_000);

                var builder = new MediaItem.Builder();
                builder.SetUri(playable);
                var item = builder.Build() ?? throw new InvalidOperationException("MediaItem");

                var source = new DefaultMediaSourceFactory(http).CreateMediaSource(item)
                    ?? throw new InvalidOperationException("MediaSource");

                player.SetMediaSource(source);
                player.PlayWhenReady = true;
                player.Prepare();

                using var timeout = CancellationTokenSource.CreateLinkedTokenSource(ct);
                timeout.CancelAfter(StartTimeout);
                await ready.Task.WaitAsync(timeout.Token);
            }
            catch (Exception)
            {
                Release(generation);
                throw;
            }
        }).ConfigureAwait(false);
    }

    /// <summary>« ExoPlayer ERROR_CODE_IO_BAD_HTTP_STATUS (2004) » : affiché en petit sous le message.</summary>
    private static string Describe(PlaybackException? error)
    {
        if (error is null)
        {
            return "ExoPlayer ?";
        }

        var name = string.IsNullOrWhiteSpace(error.ErrorCodeName) ? "ERROR" : error.ErrorCodeName;
        return $"ExoPlayer {name} ({error.ErrorCode})";
    }

    public void Stop()
    {
        DisposeRelay();
        StopPlayer();
    }

    /// <summary>Arrête et libère le lecteur, sans toucher au relais.</summary>
    private void StopPlayer()
    {
        if (MainThread.IsMainThread)
        {
            _generation++;
            ReleaseCurrent();
        }
        else
        {
            MainThread.BeginInvokeOnMainThread(StopPlayer);
        }
    }

    /// <summary>Libère le lecteur de cette écoute, si c'est toujours la sienne.</summary>
    private void Release(int generation)
    {
        if (generation == _generation)
        {
            ReleaseCurrent();
        }
    }

    private void ReleaseCurrent()
    {
        var player = _player;
        var listener = _listener;
        _player = null;
        _listener = null;

        if (player is null)
        {
            return;
        }

        try
        {
            if (listener is not null)
            {
                player.RemoveListener(listener);
            }

            player.Stop();
        }
        catch (Exception)
        {
            // Lecteur pas encore prêt ou déjà arrêté.
        }

        try
        {
            player.Release();
        }
        catch (Exception)
        {
            // Déjà libéré.
        }
    }
}
