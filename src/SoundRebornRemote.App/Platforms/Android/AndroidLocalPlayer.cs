using SoundRebornRemote.App.Services;
using DefaultHttpDataSource = AndroidX.Media3.DataSource.DefaultHttpDataSource;
using DefaultMediaSourceFactory = AndroidX.Media3.ExoPlayer.Source.DefaultMediaSourceFactory;
using ExoPlayerBuilder = AndroidX.Media3.ExoPlayer.ExoPlayerBuilder;
using IExoPlayer = AndroidX.Media3.ExoPlayer.IExoPlayer;
using MediaItem = AndroidX.Media3.Common.MediaItem;
using PlaybackException = AndroidX.Media3.Common.PlaybackException;

namespace SoundRebornRemote.App;

/// <summary>
/// Lecture d'un morceau de la bibliothèque sur l'appareil, par Media3 (ExoPlayer),
/// le même lecteur que l'écoute des stations (<see cref="AndroidStreamPreview"/>).
/// Le fichier est lu directement sur le serveur de musique du réseau : MP3, AAC,
/// FLAC, OGG, WAV. Rien n'est enregistré.
///
/// Le lecteur est créé et piloté depuis le fil principal, comme l'exige Media3 ;
/// ses rappels (prêt, fin, erreur) y arrivent aussi.
/// </summary>
public sealed class AndroidLocalPlayer : ILocalPlayer
{
    /// <summary>Le morceau doit commencer dans ce délai, sinon la lecture échoue.</summary>
    private static readonly TimeSpan StartTimeout = TimeSpan.FromSeconds(20);

    /// <summary>Media3 : STATE_READY et STATE_ENDED (Player.STATE_*).</summary>
    private const int StateReady = 3;
    private const int StateEnded = 4;

    private IExoPlayer? _player;
    private PreviewPlayerListener? _listener;

    /// <summary>Numéro du morceau en cours : un rappel d'un morceau déjà remplacé est ignoré.</summary>
    private int _generation;

    public bool IsSupported => true;

    public event EventHandler? Ended;

    public event EventHandler<string>? Failed;

    public double PositionSeconds
    {
        get
        {
            var player = _player;

            if (player is null || !MainThread.IsMainThread)
            {
                return 0;
            }

            try
            {
                return Math.Max(0, player.CurrentPosition) / 1000d;
            }
            catch (Exception)
            {
                return 0;
            }
        }
    }

    public double DurationSeconds
    {
        get
        {
            var player = _player;

            if (player is null || !MainThread.IsMainThread)
            {
                return 0;
            }

            try
            {
                // Durée inconnue : Media3 renvoie C.TIME_UNSET, une grande valeur négative.
                var duration = player.Duration;
                return duration > 0 ? duration / 1000d : 0;
            }
            catch (Exception)
            {
                return 0;
            }
        }
    }

    public Task PlayAsync(string url, CancellationToken ct)
        => MainThread.InvokeOnMainThreadAsync(async () =>
        {
            ct.ThrowIfCancellationRequested();
            ReleaseCurrent();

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
                        // Le morceau est arrivé à sa fin.
                        ReleaseCurrent();
                        Ended?.Invoke(this, EventArgs.Empty);
                    }
                },
                error =>
                {
                    if (generation != _generation)
                    {
                        return;
                    }

                    var text = Describe(error);

                    // Avant le départ : la lecture échoue. Après : elle s'est coupée.
                    if (!ready.TrySetException(new IOException(text)))
                    {
                        ReleaseCurrent();
                        Failed?.Invoke(this, text);
                    }
                });

            try
            {
                var player = new ExoPlayerBuilder(Android.App.Application.Context).Build()
                    ?? throw new InvalidOperationException("ExoPlayer");
                _player = player;
                _listener = listener;
                player.AddListener(listener);

                var http = new DefaultHttpDataSource.Factory();
                http.SetUserAgent("SoundRebornRemote (Android)");
                http.SetAllowCrossProtocolRedirects(true);
                http.SetConnectTimeoutMs(10_000);
                http.SetReadTimeoutMs(20_000);

                var builder = new MediaItem.Builder();
                builder.SetUri(url);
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
                if (generation == _generation)
                {
                    ReleaseCurrent();
                }

                throw;
            }
        });

    public void Pause() => OnMain(() =>
    {
        if (_player is { } player)
        {
            player.PlayWhenReady = false;
        }
    });

    public void Resume() => OnMain(() =>
    {
        if (_player is { } player)
        {
            player.PlayWhenReady = true;
        }
    });

    public void SeekTo(double seconds) => OnMain(() =>
    {
        if (_player is not { } player)
        {
            return;
        }

        try
        {
            player.SeekTo((long)(Math.Max(0, seconds) * 1000));
        }
        catch (Exception)
        {
            // Morceau pas encore prêt : la lecture continue où elle en est.
        }
    });

    public void Stop() => OnMain(() =>
    {
        _generation++;
        ReleaseCurrent();
    });

    private static void OnMain(Action action)
    {
        if (MainThread.IsMainThread)
        {
            action();
        }
        else
        {
            MainThread.BeginInvokeOnMainThread(action);
        }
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
