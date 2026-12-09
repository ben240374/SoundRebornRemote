using SoundReborn.Core.Models;

namespace SoundReborn.Core;

/// <summary>Ce qu'un widget ou une notification peut demander à l'enceinte.</summary>
public enum RemoteCommand
{
    /// <summary>Rien : seulement relire l'état.</summary>
    Refresh,
    PlayPause,
    Next,
    Previous,
    VolumeUp,
    VolumeDown,

    /// <summary>Une touche de 1 à 6 (le numéro est donné à part).</summary>
    Preset,
}

/// <summary>
/// Pilote une enceinte en une seule commande, sans l'application ouverte : le
/// widget de l'écran d'accueil et la notification de lecture passent par ici.
///
/// Chaque appel ouvre une session légère (<see cref="SpeakerDevice.CreateLight"/>),
/// fait sa commande avec les mêmes règles que l'application (l'agent d'abord, le
/// firmware en repli), puis relit l'état pour l'affichage. Une commande qui
/// échoue n'empêche pas la relecture : l'affichage dit alors ce qui est vrai.
/// </summary>
public sealed class QuickRemote
{
    /// <summary>Pas d'une touche de volume du téléphone : 1 serait trop lent sur 0–100.</summary>
    public const int KeyVolumeStep = 2;

    private readonly HttpClient _http;

    public QuickRemote(HttpClient http) => _http = http ?? throw new ArgumentNullException(nameof(http));

    /// <summary>
    /// Fait la commande puis relit l'état. Le résultat porte toujours l'enceinte,
    /// même quand elle ne répond pas : l'affichage garde alors ce qu'il savait.
    /// </summary>
    public async Task<RemoteResult> RunAsync(
        RemoteSnapshot known,
        RemoteCommand command,
        int slot = 0,
        CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(known);

        if (!known.HasSpeaker)
        {
            return new RemoteResult(known, Done: false);
        }

        var device = SpeakerDevice.CreateLight(known.ToEndpoint(), _http);
        var done = command == RemoteCommand.Refresh;

        try
        {
            switch (command)
            {
                case RemoteCommand.PlayPause:
                    var now = await device.GetNowPlayingAsync(ct).ConfigureAwait(false);

                    // En veille, « lecture » rallume l'enceinte sur ce qu'elle jouait.
                    if (now.IsStandby)
                    {
                        await device.SetPowerAsync(true, ct).ConfigureAwait(false);
                    }
                    else
                    {
                        await device.PlayPauseAsync(now.IsPlaying, ct).ConfigureAwait(false);
                    }

                    done = true;
                    break;

                case RemoteCommand.Next:
                    await device.NextAsync(ct).ConfigureAwait(false);
                    done = true;
                    break;

                case RemoteCommand.Previous:
                    await device.PreviousAsync(ct).ConfigureAwait(false);
                    done = true;
                    break;

                case RemoteCommand.VolumeUp:
                case RemoteCommand.VolumeDown:
                    var volume = await device.GetVolumeAsync(ct).ConfigureAwait(false);
                    var step = command == RemoteCommand.VolumeUp ? KeyVolumeStep : -KeyVolumeStep;
                    await device.SetVolumeAsync(Math.Clamp(volume.Target + step, 0, 100), ct).ConfigureAwait(false);
                    done = true;
                    break;

                case RemoteCommand.Preset:
                    if (slot is >= 1 and <= RemoteSnapshot.KeyCount)
                    {
                        await device.RecallPresetAsync(slot, ct).ConfigureAwait(false);
                        done = true;
                    }

                    break;
            }
        }
        catch (Exception) when (!ct.IsCancellationRequested)
        {
            // Commande refusée ou enceinte injoignable : la relecture dira l'état réel.
        }

        var snapshot = await ReadAsync(device, known, ct).ConfigureAwait(false);
        return new RemoteResult(snapshot, done);
    }

    /// <summary>Pose un volume précis (la notification règle en absolu).</summary>
    public async Task<bool> SetVolumeAsync(RemoteSnapshot known, int volume, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(known);

        if (!known.HasSpeaker)
        {
            return false;
        }

        try
        {
            await SpeakerDevice.CreateLight(known.ToEndpoint(), _http)
                .SetVolumeAsync(Math.Clamp(volume, 0, 100), ct)
                .ConfigureAwait(false);
            return true;
        }
        catch (Exception) when (!ct.IsCancellationRequested)
        {
            return false;
        }
    }

    /// <summary>
    /// Relit ce qui joue, le volume et le nom des touches. Ce qui ne répond pas
    /// garde la valeur connue : un affichage vide vaut moins qu'un affichage un
    /// peu ancien.
    /// </summary>
    public async Task<RemoteSnapshot> ReadAsync(SpeakerDevice device, RemoteSnapshot known, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(device);
        ArgumentNullException.ThrowIfNull(known);

        var snapshot = new RemoteSnapshot
        {
            Host = known.Host,
            StrPort = known.StrPort,
            SpeakerName = known.SpeakerName,
            Title = known.Title,
            Subtitle = known.Subtitle,
            Art = known.Art,
            IsPlaying = known.IsPlaying,
            IsStandby = known.IsStandby,
            Volume = known.Volume,
            Keys = known.Keys.ToList(),
            UpdatedAt = known.UpdatedAt,
        };

        try
        {
            var now = await device.GetNowPlayingAsync(ct).ConfigureAwait(false);
            StrStreamTitle? live = null;

            if (device.Str is { } str && NowPlayingText.HasLiveTitle(now))
            {
                try
                {
                    live = await str.GetStreamTitleAsync(ct).ConfigureAwait(false);
                }
                catch (Exception) when (!ct.IsCancellationRequested)
                {
                    live = null;
                }
            }

            var (title, subtitle) = NowPlayingText.For(now, live);
            snapshot.Title = title;
            snapshot.Subtitle = subtitle;
            snapshot.IsPlaying = now.IsPlaying;
            snapshot.IsStandby = now.IsStandby;
            snapshot.Art = now.IsIdle
                ? null
                : live is not null && NowPlayingText.IsSpotifyKey(now) && !string.IsNullOrWhiteSpace(live.Art)
                    ? live.Art
                    : FirstNonEmpty(now.ArtUrl, now.Content?.ContainerArt);
            snapshot.RadioSong = NowPlayingText.RadioSongOf(now, live);
            snapshot.Station = NowPlayingText.StationOf(now);
            snapshot.UpdatedAt = DateTimeOffset.Now;
        }
        catch (Exception) when (!ct.IsCancellationRequested)
        {
            return snapshot;
        }

        try
        {
            var volume = await device.GetVolumeAsync(ct).ConfigureAwait(false);
            snapshot.Volume = volume.Target;
        }
        catch (Exception) when (!ct.IsCancellationRequested)
        {
            // Le volume connu reste.
        }

        // Les noms des touches changent rarement : relus seulement quand on n'en a aucun.
        if (snapshot.Keys.All(string.IsNullOrWhiteSpace))
        {
            try
            {
                snapshot.Keys = RemoteSnapshot.KeyNamesFrom(await device.GetPresetsAsync(ct).ConfigureAwait(false));
            }
            catch (Exception) when (!ct.IsCancellationRequested)
            {
                // Sans noms, le widget montre les numéros seuls.
            }
        }

        return snapshot;
    }

    private static string? FirstNonEmpty(params string?[] values)
        => values.FirstOrDefault(v => !string.IsNullOrWhiteSpace(v));
}

/// <summary>L'état relu après une commande, et si la commande est partie.</summary>
public sealed record RemoteResult(RemoteSnapshot Snapshot, bool Done);
