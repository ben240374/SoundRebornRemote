using SoundReborn.Core.Models;

namespace SoundReborn.Core;

/// <summary>Pourquoi la musique ne peut pas passer d'une enceinte à l'autre.</summary>
public enum TransferRefusal
{
    None,

    /// <summary>L'une des deux enceintes n'a pas l'agent STR.</summary>
    NoAgent,

    /// <summary>L'enceinte de départ est en veille ou ne joue rien.</summary>
    NothingPlaying,

    /// <summary>
    /// Ce qui joue ne se relance pas ailleurs : Bluetooth, AUX, la télévision,
    /// Spotify ou Deezer pilotés depuis leur application, un morceau Spotify seul.
    /// </summary>
    NotMovable,

    /// <summary>L'enceinte de départ dirige un groupe : le déplacer le déferait.</summary>
    Grouped,

    /// <summary>Le serveur de médias du dossier est éteint.</summary>
    ServerOffline,

    /// <summary>L'enceinte d'arrivée a refusé ou n'a pas répondu.</summary>
    Failed,

    /// <summary>Une playlist Spotify : l'agent de l'enceinte d'arrivée est antérieur à 1.15.0.</summary>
    TargetTooOld,

    /// <summary>
    /// Une playlist Spotify : l'enceinte d'arrivée a pris la demande, puis son
    /// moteur Spotify n'a pas pu jouer (pas de compte, Spotify injoignable…).
    /// Le code de l'agent est dans <see cref="TransferOutcome.Code"/>.
    /// </summary>
    SpotifyFailed,
}

/// <summary>Ce qui va être déplacé : l'entrée de l'historique de l'agent qui décrit ce qui joue.</summary>
public sealed record TransferPlan(RecentEntry Entry, string Name);

/// <summary>Le plan, ou la raison pour laquelle il n'y en a pas.</summary>
public sealed record TransferPlanResult(TransferPlan? Plan, TransferRefusal Refusal);

/// <summary>Le résultat du déplacement.</summary>
/// <param name="Refusal"><see cref="TransferRefusal.None"/> quand l'enceinte d'arrivée joue.</param>
/// <param name="SourceStillOn">Vrai quand l'enceinte de départ n'a pas voulu se mettre en veille.</param>
/// <param name="Server">Le serveur de médias éteint, quand c'est la raison.</param>
/// <param name="Code">Le code de l'agent pour <see cref="TransferRefusal.SpotifyFailed"/>.</param>
public sealed record TransferOutcome(TransferRefusal Refusal, bool SourceStillOn = false, string? Server = null, string? Code = null)
{
    public bool Succeeded => Refusal == TransferRefusal.None;
}

/// <summary>
/// Fait passer la musique d'une enceinte à une autre : l'autre reprend ce qui
/// jouait, puis la première se met en veille. Ce n'est pas un groupe : à la fin,
/// une seule enceinte joue.
///
/// Ce qui joue est relancé comme l'agent relance une entrée de son historique
/// (« Récemment écouté ») : une radio par son adresse, un album ou un dossier de
/// la bibliothèque par sa carte (il repart de sa première piste), une piste seule
/// par son adresse, une playlist, un album ou un artiste Spotify du moteur de STR
/// par son URI (agent 1.15.0 à l'arrivée, avec un compte Spotify). L'entrée la plus récente de l'agent de départ doit décrire ce
/// qui joue ; si ce n'est pas le cas, rien n'est tenté plutôt que de lancer
/// autre chose.
/// </summary>
public static class PlaybackTransfer
{
    /// <summary>Sources de la bibliothèque musicale telles que l'enceinte les annonce.</summary>
    private static readonly HashSet<string> LibrarySources = new(StringComparer.OrdinalIgnoreCase)
    {
        "UPNP", "STORED_MUSIC", "STORED_MUSIC_MEDIA_RENDERER", "LOCAL_MUSIC",
    };

    /// <summary>
    /// Attente avant de demander à l'agent d'arrivée comment s'est passé le
    /// lancement d'une playlist Spotify : il répond dès que l'enceinte a pris le
    /// flux, le moteur charge ensuite. L'agent conseille de demander une fois,
    /// quelques secondes après.
    /// </summary>
    public static TimeSpan SpotifyCheckDelay { get; set; } = TimeSpan.FromSeconds(4);

    /// <summary>Lit ce que joue l'enceinte de départ et dit s'il peut être relancé ailleurs.</summary>
    /// <param name="allowGrouped">
    /// Vrai pour une ambiance gardée depuis un groupe : ce qui joue est relevé quand
    /// même (le transfert, lui, refuse une enceinte groupée).
    /// </param>
    public static async Task<TransferPlanResult> PlanAsync(SpeakerDevice source, CancellationToken ct = default, bool allowGrouped = false)
    {
        ArgumentNullException.ThrowIfNull(source);

        if (source.Str is not { } str)
        {
            return new TransferPlanResult(null, TransferRefusal.NoAgent);
        }

        var now = await source.GetNowPlayingAsync(ct).ConfigureAwait(false);

        if (now.IsIdle || now.PlayStatus == PlayStatus.Stop)
        {
            return new TransferPlanResult(null, TransferRefusal.NothingPlaying);
        }

        var isSpotify = NowPlayingText.IsSpotifyKey(now);
        var isRadio = NowPlayingText.RadioSources.Contains(now.Source) && !isSpotify;
        var isLibrary = LibrarySources.Contains(now.Source);

        if (!isRadio && !isLibrary && !isSpotify)
        {
            return new TransferPlanResult(null, TransferRefusal.NotMovable);
        }

        try
        {
            if (!allowGrouped && (await source.GetZoneAsync(ct).ConfigureAwait(false)).IsGrouped)
            {
                return new TransferPlanResult(null, TransferRefusal.Grouped);
            }
        }
        catch (Exception) when (!ct.IsCancellationRequested)
        {
            // Groupe illisible : le firmware n'en dit rien, on continue sans.
        }

        // Spotify : le moteur de STR dit lui-même quelle playlist il joue. C'est plus
        // sûr que l'historique, où le nom de la touche et celui de la playlist
        // peuvent différer.
        if (isSpotify && await EngineContextAsync(str, ct).ConfigureAwait(false) is { } context)
        {
            var station = NowPlayingText.StationOf(now);
            var entry = new RecentEntry { Source = "spotify", CardUrl = context, CardName = station };
            return new TransferPlanResult(new TransferPlan(entry, FirstNonEmpty(station, "Spotify")!), TransferRefusal.None);
        }

        var recent = await str.GetRecentAsync(ct).ConfigureAwait(false);
        var newest = recent.FirstOrDefault();

        if (newest is null || !Describes(newest, now, isRadio, isSpotify))
        {
            return new TransferPlanResult(null, TransferRefusal.NotMovable);
        }

        var name = FirstNonEmpty(newest.CardName, NowPlayingText.StationOf(now), now.Track) ?? "";
        return new TransferPlanResult(new TransferPlan(newest, name), TransferRefusal.None);
    }

    /// <summary>
    /// Lance <paramref name="plan"/> sur <paramref name="target"/>, puis met
    /// <paramref name="source"/> en veille si l'arrivée a bien démarré.
    /// </summary>
    public static async Task<TransferOutcome> ExecuteAsync(
        SpeakerDevice source,
        SpeakerDevice target,
        TransferPlan plan,
        CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(target);
        ArgumentNullException.ThrowIfNull(plan);

        if (target.Str is not { } str)
        {
            return new TransferOutcome(TransferRefusal.NoAgent);
        }

        StrReplayOutcome started;

        try
        {
            started = await str.ReplayAsync(plan.Entry, ct).ConfigureAwait(false);
        }
        catch (SpeakerException ex) when (plan.Entry.IsSpotifyContext && ex.StatusCode == System.Net.HttpStatusCode.NotFound)
        {
            // Agent d'arrivée sans POST /api/spotify/play : antérieur à 1.15.0.
            return new TransferOutcome(TransferRefusal.TargetTooOld);
        }
        catch (Exception ex) when (!ct.IsCancellationRequested)
        {
            return new TransferOutcome(TransferRefusal.Failed, Code: StrRefusal.From(ex)?.Code);
        }

        if (started.Offline)
        {
            return new TransferOutcome(TransferRefusal.ServerOffline, Server: started.Server);
        }

        // Spotify : l'enceinte a pris le flux, mais le moteur peut encore échouer
        // (pas de compte, Spotify injoignable). On le demande une fois avant
        // d'éteindre l'enceinte de départ : elle continue de jouer en cas d'échec.
        if (plan.Entry.IsSpotifyContext)
        {
            await Task.Delay(SpotifyCheckDelay, ct).ConfigureAwait(false);

            try
            {
                var state = await str.GetSpotifyPlayStateAsync(ct).ConfigureAwait(false);

                if (state.HasFailed)
                {
                    return new TransferOutcome(TransferRefusal.SpotifyFailed, Code: state.Code);
                }
            }
            catch (Exception) when (!ct.IsCancellationRequested)
            {
                // L'état ne se lit pas : le lancement a été accepté, on poursuit.
            }
        }

        try
        {
            await source.SetPowerAsync(false, ct).ConfigureAwait(false);
            return new TransferOutcome(TransferRefusal.None);
        }
        catch (Exception) when (!ct.IsCancellationRequested)
        {
            return new TransferOutcome(TransferRefusal.None, SourceStillOn: true);
        }
    }

    /// <summary>
    /// Vrai quand l'entrée de l'historique décrit bien ce qui joue : la même
    /// station pour une radio, la même piste ou le même album pour la bibliothèque,
    /// une playlist Spotify du moteur de STR (au même nom quand les deux en ont un).
    /// </summary>
    internal static bool Describes(RecentEntry entry, NowPlaying now, bool isRadio, bool isSpotify = false)
    {
        if (string.IsNullOrWhiteSpace(entry.CardUrl) && !entry.IsQueueCard)
        {
            return false;
        }

        if (isSpotify)
        {
            if (!entry.IsSpotifyContext)
            {
                return false;
            }

            // L'enceinte annonce le nom de la playlist (le nom de la touche, ou celui
            // donné au lancement). Deux noms différents : ce n'est pas la même.
            var playing = NowPlayingText.StationOf(now);
            return string.IsNullOrWhiteSpace(entry.CardName) ||
                   string.IsNullOrWhiteSpace(playing) ||
                   Same(entry.CardName, playing);
        }

        if (isRadio)
        {
            return string.Equals(entry.Source, "radio", StringComparison.OrdinalIgnoreCase) &&
                   Same(entry.CardName, NowPlayingText.StationOf(now));
        }

        return entry.IsLibrary &&
               (Same(entry.Track, now.Track) ||
                Same(entry.CardName, now.Track) ||
                Same(entry.CardName, now.Album) ||
                Same(entry.CardName, now.Content?.ItemName));
    }

    /// <summary>La playlist, l'album ou l'artiste que joue le moteur Spotify de STR, ou null.</summary>
    private static async Task<string?> EngineContextAsync(StrApiClient str, CancellationToken ct)
    {
        try
        {
            var info = await str.GetSpotifyInfoAsync(ct).ConfigureAwait(false);
            return SpotifyLink.IsPlayableUri(info.Context) ? info.Context : null;
        }
        catch (Exception) when (!ct.IsCancellationRequested)
        {
            return null;
        }
    }

    private static bool Same(string? a, string? b)
        => !string.IsNullOrWhiteSpace(a) && !string.IsNullOrWhiteSpace(b) &&
           string.Equals(a.Trim(), b.Trim(), StringComparison.OrdinalIgnoreCase);

    private static string? FirstNonEmpty(params string?[] values)
        => values.FirstOrDefault(v => !string.IsNullOrWhiteSpace(v));
}
