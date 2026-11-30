using AndroidX.Media3.Common;
using AndroidX.Media3.Common.Text;
using AudioAttributes = AndroidX.Media3.Common.AudioAttributes;
using DeviceInfo = AndroidX.Media3.Common.DeviceInfo;
using MediaMetadata = AndroidX.Media3.Common.MediaMetadata;

namespace SoundRebornRemote.App;

/// <summary>
/// Les rappels de Media3 qui comptent pour l'écoute sur le téléphone : l'état du
/// lecteur (prêt, terminé) et les erreurs. Toutes les autres méthodes de
/// Player.Listener sont présentes, vides, comme dans le MediaElement du MAUI
/// Community Toolkit : une méthode absente fait planter Media3 à l'exécution
/// (AbstractMethodError) quand il l'appelle.
/// </summary>
public sealed class PreviewPlayerListener : Java.Lang.Object, IPlayerListener
{
    private readonly Action<int> _stateChanged;
    private readonly Action<PlaybackException?> _failed;

    public PreviewPlayerListener(Action<int> stateChanged, Action<PlaybackException?> failed)
    {
        _stateChanged = stateChanged;
        _failed = failed;
    }

    public void OnPlaybackStateChanged(int playbackState) => _stateChanged(playbackState);

    public void OnPlayerError(PlaybackException? error) => _failed(error);

    // ---------------------------------------------------------------- Le reste, vide

    public void OnPlayerStateChanged(bool playWhenReady, int playbackState)
    {
    }

    public void OnPlaybackParametersChanged(PlaybackParameters? playbackParameters)
    {
    }

    public void OnVideoSizeChanged(VideoSize? videoSize)
    {
    }

    public void OnVolumeChanged(float volume)
    {
    }

    public void OnAudioAttributesChanged(AudioAttributes? audioAttributes)
    {
    }

    public void OnAudioSessionIdChanged(int audioSessionId)
    {
    }

    public void OnAvailableCommandsChanged(PlayerCommands? player)
    {
    }

    public void OnCues(CueGroup? cues)
    {
    }

    public void OnDeviceInfoChanged(DeviceInfo? deviceInfo)
    {
    }

    public void OnDeviceVolumeChanged(int volume, bool muted)
    {
    }

    public void OnEvents(IPlayer? player, PlayerEvents? playerEvents)
    {
    }

    public void OnIsLoadingChanged(bool isLoading)
    {
    }

    public void OnIsPlayingChanged(bool isPlaying)
    {
    }

    public void OnLoadingChanged(bool isLoading)
    {
    }

    public void OnMaxSeekToPreviousPositionChanged(long maxSeekToPreviousPositionMs)
    {
    }

    public void OnMediaItemTransition(MediaItem? mediaItem, int reason)
    {
    }

    public void OnMediaMetadataChanged(MediaMetadata? mediaMetadata)
    {
    }

    public void OnMetadata(Metadata? metadata)
    {
    }

    public void OnPlayWhenReadyChanged(bool playWhenReady, int reason)
    {
    }

    public void OnPositionDiscontinuity(PlayerPositionInfo? oldPosition, PlayerPositionInfo? newPosition, int reason)
    {
    }

    public void OnPlaybackSuppressionReasonChanged(int playbackSuppressionReason)
    {
    }

    public void OnPlayerErrorChanged(PlaybackException? error)
    {
    }

    public void OnPlaylistMetadataChanged(MediaMetadata? mediaMetadata)
    {
    }

    public void OnRenderedFirstFrame()
    {
    }

    public void OnRepeatModeChanged(int repeatMode)
    {
    }

    public void OnSeekBackIncrementChanged(long seekBackIncrementMs)
    {
    }

    public void OnSeekForwardIncrementChanged(long seekForwardIncrementMs)
    {
    }

    public void OnShuffleModeEnabledChanged(bool shuffleModeEnabled)
    {
    }

    public void OnSkipSilenceEnabledChanged(bool skipSilenceEnabled)
    {
    }

    public void OnSurfaceSizeChanged(int width, int height)
    {
    }

    public void OnTimelineChanged(Timeline? timeline, int reason)
    {
    }

    public void OnTrackSelectionParametersChanged(TrackSelectionParameters? trackSelectionParameters)
    {
    }

    public void OnTracksChanged(Tracks? tracks)
    {
    }
}
