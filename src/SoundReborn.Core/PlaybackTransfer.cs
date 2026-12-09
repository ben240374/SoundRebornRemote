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
    /// Spotify ou Deezer pilotés depuis leur application, une touche Spotify.
    /// </summary>
    NotMovable,

    /// <summary>L'enceinte de départ dirige un groupe : le déplacer le déferait.</summary>
    Grouped,

    /// <summary>Le serveur de médias du dossier est éteint.</summary>
    ServerOffline,

    /// <summary>L'enceinte d'arrivée a refusé ou n'a pas répondu.</summary>
    Failed,
}

/// <summary>Ce qui va être déplacé : l'entrée de l'historique de l'agent qui décrit ce qui joue.</summary>
public sealed record TransferPlan(RecentEntry Entry, string Name);

/// <summary>Le plan, ou la raison pour laquelle il n'y en a pas.</summary>
public sealed record TransferPlanResult(TransferPlan? Plan, TransferRefusal Refusal);

/// <summary>Le résultat du déplacement.</summary>
/// <param name="Refusal"><see cref="TransferRefusal.None"/> quand l'enceinte d'arrivée joue.</param>
/// <param name="SourceStillOn">Vrai quand l'enceinte de départ n'a pas voulu se mettre en veille.</param>
/// <param name="Server">Le serveur de médias éteint, quand c'est la raison.</param>
public sealed record TransferOutcome(TransferRefusal Refusal, bool SourceStillOn = false, string? Server = null)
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
/// par son adresse. L'entrée la plus récente de l'agent de départ doit décrire ce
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

    /// <summary>Lit ce que joue l'enceinte de départ et dit s'il peut être relancé ailleurs.</summary>
    public static async Task<TransferPlanResult> PlanAsync(SpeakerDevice source, CancellationToken ct = default)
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

        var isRadio = NowPlayingText.RadioSources.Contains(now.Source) && !NowPlayingText.IsSpotifyKey(now);
        var isLibrary = LibrarySources.Contains(now.Source);

        if (!isRadio && !isLibrary)
        {
            return new TransferPlanResult(null, TransferRefusal.NotMovable);
        }

        try
        {
            if ((await source.GetZoneAsync(ct).ConfigureAwait(false)).IsGrouped)
            {
                return new TransferPlanResult(null, TransferRefusal.Grouped);
            }
        }
        catch (Exception) when (!ct.IsCancellationRequested)
        {
            // Groupe illisible : le firmware n'en dit rien, on continue sans.
        }

        var recent = await str.GetRecentAsync(ct).ConfigureAwait(false);
        var newest = recent.FirstOrDefault();

        if (newest is null || !Describes(newest, now, isRadio))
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
        catch (Exception) when (!ct.IsCancellationRequested)
        {
            return new TransferOutcome(TransferRefusal.Failed);
        }

        if (started.Offline)
        {
            return new TransferOutcome(TransferRefusal.ServerOffline, Server: started.Server);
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
    /// station pour une radio, la même piste ou le même album pour la bibliothèque.
    /// </summary>
    internal static bool Describes(RecentEntry entry, NowPlaying now, bool isRadio)
    {
        if (string.IsNullOrWhiteSpace(entry.CardUrl) && !entry.IsQueueCard)
        {
            return false;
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

    private static bool Same(string? a, string? b)
        => !string.IsNullOrWhiteSpace(a) && !string.IsNullOrWhiteSpace(b) &&
           string.Equals(a.Trim(), b.Trim(), StringComparison.OrdinalIgnoreCase);

    private static string? FirstNonEmpty(params string?[] values)
        => values.FirstOrDefault(v => !string.IsNullOrWhiteSpace(v));
}
