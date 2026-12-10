using SoundReborn.Core;
using SoundReborn.Core.Models;

namespace SoundRebornRemote.App.Services;

/// <summary>Ce qu'a donné une ambiance.</summary>
/// <param name="Started">Vrai quand l'enceinte principale joue ce qui était demandé.</param>
/// <param name="Main">L'enceinte principale, à piloter ensuite.</param>
/// <param name="Missing">Les enceintes de l'ambiance que le téléphone ne connaît plus.</param>
/// <param name="Unfollowed">Les enceintes qui n'ont pas suivi (groupe, volume).</param>
/// <param name="Error">Pourquoi rien n'a démarré, quand <paramref name="Started"/> est faux.</param>
public sealed record SceneOutcome(
    bool Started,
    SpeakerEndpoint? Main,
    IReadOnlyList<string> Missing,
    IReadOnlyList<string> Unfollowed,
    Exception? Error = null,
    string? ErrorText = null);

/// <summary>
/// Lance une ambiance, dans l'ordre qui évite les surprises :
///
///   1. l'enceinte principale quitte le groupe d'une autre, si elle en suivait un ;
///   2. elle lance ce qui doit jouer (ce qui la réveille) ;
///   3. le groupe se forme autour d'elle — ou se défait s'il n'y a qu'elle ;
///   4. chaque enceinte prend son volume, une fois allumée (sinon le volume de
///      départ de l'enceinte, appliqué à son réveil, reprendrait le dessus) ;
///   5. les autres enceintes passent en veille, la minuterie démarre, si demandé.
///
/// Une enceinte qui ne répond pas est nommée, et les autres font quand même leur
/// part. Seul l'échec du lancement de ce qui joue arrête tout : grouper des
/// enceintes muettes n'aurait pas de sens. Un groupe permanent mémorisé n'est
/// jamais effacé : il se reforme à la lecture suivante, comme d'habitude.
/// </summary>
public sealed class SceneRunner
{
    private readonly SpeakerManager _speakers;
    private readonly ZoneLocator _zones;

    public SceneRunner(SpeakerManager speakers, ZoneLocator zones)
    {
        _speakers = speakers ?? throw new ArgumentNullException(nameof(speakers));
        _zones = zones ?? throw new ArgumentNullException(nameof(zones));
    }

    /// <summary>L'enceinte connue que désigne une enceinte d'ambiance : par identifiant, sinon par adresse.</summary>
    public static SpeakerEndpoint? Resolve(SceneSpeaker speaker, IEnumerable<SpeakerEndpoint> known)
    {
        var list = known.ToList();

        return list.FirstOrDefault(e => !string.IsNullOrWhiteSpace(speaker.DeviceId) &&
                                        string.Equals(e.DeviceId, speaker.DeviceId, StringComparison.OrdinalIgnoreCase))
               ?? list.FirstOrDefault(e => !string.IsNullOrWhiteSpace(speaker.Host) &&
                                           string.Equals(e.Host, speaker.Host, StringComparison.OrdinalIgnoreCase));
    }

    /// <param name="progress">De 0 à 100, à chaque étape franchie (la barre de la tuile).</param>
    public async Task<SceneOutcome> RunAsync(Scene scene, IProgress<int>? progress = null, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(scene);

        var known = _speakers.KnownSpeakers.ToList();
        var missing = new List<string>();
        var members = new List<(SpeakerEndpoint Endpoint, int? Volume)>();

        foreach (var speaker in scene.Speakers)
        {
            var endpoint = Resolve(speaker, known);

            if (endpoint is null)
            {
                missing.Add(string.IsNullOrWhiteSpace(speaker.Name) ? speaker.Host : speaker.Name);
            }
            else if (members.All(m => !string.Equals(m.Endpoint.Host, endpoint.Host, StringComparison.OrdinalIgnoreCase)))
            {
                members.Add((endpoint, speaker.Volume));
            }
        }

        // Sans l'enceinte principale, l'ambiance n'a plus de sens : rien n'est tenté.
        if (members.Count == 0 || scene.Main is { } wantedMain && Resolve(wantedMain, known) is null)
        {
            return new SceneOutcome(false, null, missing, Array.Empty<string>(),
                ErrorText: Localization.Get("S_SceneMainMissing", scene.Main?.Name ?? ""));
        }

        var main = members[0].Endpoint;
        var others = members.Skip(1).Select(m => m.Endpoint).ToList();
        var needsAgent = others.Count > 0 || scene.SleepMinutes > 0 ||
                         scene.Play.Kind is ScenePlay.Station or ScenePlay.Spotify or ScenePlay.Recent ||
                         scene.Play is { Kind: ScenePlay.Key, Slot: > 6 };

        if (needsAgent && !main.HasStr)
        {
            return new SceneOutcome(false, main, missing, Array.Empty<string>(),
                ErrorText: Localization.Get("S_SceneNeedsAgent", main.DisplayName));
        }

        var device = SameHost(_speakers.Current?.Host, main.Host) ? _speakers.Current! : SpeakerDevice.CreateLight(main, _speakers.Http);
        var unfollowed = new List<string>();
        progress?.Report(5);

        // 1. L'enceinte principale suivait le groupe d'une autre : elle en sort.
        var zone = await ReadZoneAsync(main, known, ct).ConfigureAwait(false);

        if (zone.Grouped && !zone.IsMaster(main.Host))
        {
            await LeaveZoneAsync(zone, main, ct).ConfigureAwait(false);
            zone = ZoneSnapshot.None;
        }

        progress?.Report(20);

        // 2. Ce qui doit jouer, sur l'enceinte principale.
        try
        {
            await StartAsync(device, scene.Play, ct).ConfigureAwait(false);
        }
        catch (Exception ex) when (!ct.IsCancellationRequested)
        {
            return new SceneOutcome(false, main, missing, unfollowed, ex);
        }

        progress?.Report(50);

        // 3. Le groupe autour d'elle, ou plus de groupe du tout.
        if (others.Count > 0)
        {
            try
            {
                await device.Str!.FormZoneAsync(new StrZoneFormRequest
                {
                    Master = new StrZoneMemberRef { DeviceId = main.DeviceId, Ip = main.Host },
                    Slaves = others.Select(o => new StrZoneMemberRef { DeviceId = o.DeviceId, Ip = o.Host }).ToList(),
                    Mode = "native",
                    Permanent = false,
                }, ct).ConfigureAwait(false);
            }
            catch (Exception) when (!ct.IsCancellationRequested)
            {
                unfollowed.AddRange(others.Select(o => o.DisplayName));
            }
        }
        else if (zone.Grouped)
        {
            await DissolveAsync(device, main, ct).ConfigureAwait(false);
        }

        progress?.Report(70);

        // 4. Les volumes, une fois tout le monde en place. Toutes en même temps :
        //    chacune attend son propre réveil (voir ApplyVolumeAsync).
        var withVolume = members.Where(m => m.Volume is not null).ToList();
        var applied = await Task.WhenAll(withVolume.Select(m =>
            ApplyVolumeAsync(SameHost(main.Host, m.Endpoint.Host) ? device : SpeakerDevice.CreateLight(m.Endpoint, _speakers.Http),
                m.Endpoint, m.Volume!.Value, ct))).ConfigureAwait(false);

        for (var i = 0; i < withVolume.Count; i++)
        {
            if (!applied[i] && !unfollowed.Contains(withVolume[i].Endpoint.DisplayName))
            {
                unfollowed.Add(withVolume[i].Endpoint.DisplayName);
            }
        }

        progress?.Report(85);

        // 5. Les autres en veille, la minuterie.
        if (scene.OthersStandby)
        {
            var rest = known.Where(e => e.HasStr && members.All(m => !SameHost(m.Endpoint.Host, e.Host))).ToList();
            await Task.WhenAll(rest.Select(e => StandbyAsync(e, ct))).ConfigureAwait(false);
        }

        if (scene.SleepMinutes > 0)
        {
            try
            {
                await device.Str!.SetSleepAsync(scene.SleepMinutes, group: others.Count > 0, ct).ConfigureAwait(false);
            }
            catch (Exception) when (!ct.IsCancellationRequested)
            {
                unfollowed.Add(Localization.Get("L_SceneSleepPart"));
            }
        }

        progress?.Report(100);
        return new SceneOutcome(true, main, missing, unfollowed);
    }

    private static Task StartAsync(SpeakerDevice device, ScenePlay play, CancellationToken ct) => play.Kind switch
    {
        ScenePlay.Key => device.RecallPresetAsync(play.Slot, ct),
        ScenePlay.Station => device.Str!.PlayUrlAsync(play.Url!, play.Name, play.Codec, play.Art, ct),
        ScenePlay.Spotify => device.Str!.PlaySpotifyAsync(play.Uri!, play.Name, play.Art, ct),
        ScenePlay.Recent => ReplayAsync(device.Str!, play.Entry!, ct),
        _ => WakeAsync(device, ct),
    };

    /// <summary>Une entrée de l'historique ; un serveur de médias éteint est un échec.</summary>
    private static async Task ReplayAsync(StrApiClient str, RecentEntry entry, CancellationToken ct)
    {
        var outcome = await str.ReplayAsync(entry, ct).ConfigureAwait(false);

        if (outcome.Offline)
        {
            throw new SceneLibraryOfflineException(outcome.Server);
        }
    }

    /// <summary>Rien à lancer : l'enceinte en veille est allumée (elle reprend ce qu'elle jouait).</summary>
    private static async Task WakeAsync(SpeakerDevice device, CancellationToken ct)
    {
        var now = await device.GetNowPlayingAsync(ct).ConfigureAwait(false);

        if (now.IsStandby)
        {
            await device.SetPowerAsync(true, ct).ConfigureAwait(false);
        }
    }

    private async Task<ZoneSnapshot> ReadZoneAsync(SpeakerEndpoint main, IReadOnlyList<SpeakerEndpoint> known, CancellationToken ct)
    {
        try
        {
            return await _zones.LocateAsync(main.Host, known, ct).ConfigureAwait(false);
        }
        catch (Exception) when (!ct.IsCancellationRequested)
        {
            return ZoneSnapshot.None;
        }
    }

    /// <summary>L'enceinte principale quitte le groupe qu'elle suivait (par le firmware du maître).</summary>
    private async Task LeaveZoneAsync(ZoneSnapshot zone, SpeakerEndpoint main, CancellationToken ct)
    {
        try
        {
            await new BoseApiClient(zone.MasterIp, _speakers.Http).RemoveZoneSlaveAsync(
                zone.MasterDeviceId,
                zone.MasterIp,
                new[] { new ZoneMember { DeviceId = main.DeviceId, IpAddress = main.Host } },
                ct).ConfigureAwait(false);
        }
        catch (Exception) when (!ct.IsCancellationRequested)
        {
            // Le lancement qui suit la sort du groupe de toute façon, sur la plupart des modèles.
        }
    }

    /// <summary>Une ambiance d'une seule enceinte : son groupe se défait (le groupe mémorisé reste).</summary>
    private static async Task DissolveAsync(SpeakerDevice device, SpeakerEndpoint main, CancellationToken ct)
    {
        try
        {
            if (device.Str is { } str)
            {
                await str.DissolveZoneAsync(ct: ct).ConfigureAwait(false);
            }
            else
            {
                await device.Bose.DissolveZoneAsync(main.DeviceId, main.Host, ct).ConfigureAwait(false);
            }
        }
        catch (Exception) when (!ct.IsCancellationRequested)
        {
            // Le groupe reste : l'enceinte principale joue quand même ce qui était demandé.
        }
    }

    /// <summary>
    /// Attente maximale du réveil d'une enceinte avant de lui donner son volume :
    /// une enceinte en veille qui rejoint le groupe ne s'allume que quelques
    /// secondes après la formation du groupe.
    /// </summary>
    public static TimeSpan WakeBudget { get; set; } = TimeSpan.FromSeconds(10);

    /// <summary>Intervalle entre deux lectures de l'état pendant cette attente.</summary>
    public static TimeSpan PollInterval { get; set; } = TimeSpan.FromMilliseconds(500);

    /// <summary>Délai avant de relire le volume posé (voir <see cref="ApplyVolumeAsync"/>).</summary>
    public static TimeSpan SettleDelay { get; set; } = TimeSpan.FromSeconds(2);

    /// <summary>
    /// Donne son volume à une enceinte de l'ambiance. Une enceinte qui sort de veille
    /// prend, en s'allumant, son volume de départ (réglage de l'agent STR) : posé
    /// avant ce réveil, le volume de l'ambiance serait aussitôt écrasé. On attend
    /// donc qu'elle soit allumée, on pose le volume, puis on le relit un peu plus
    /// tard et on le repose une fois s'il a été changé entre-temps.
    /// </summary>
    private async Task<bool> ApplyVolumeAsync(SpeakerDevice reader, SpeakerEndpoint endpoint, int level, CancellationToken ct)
    {
        level = Math.Clamp(level, 0, SceneList.MaxVolume);
        await WaitAwakeAsync(reader, ct).ConfigureAwait(false);

        if (!await SetVolumeAsync(endpoint, level, ct).ConfigureAwait(false))
        {
            return false;
        }

        await Task.Delay(SettleDelay, ct).ConfigureAwait(false);

        try
        {
            var now = await reader.GetVolumeAsync(ct).ConfigureAwait(false);

            if (now.Target == level)
            {
                return true;
            }
        }
        catch (Exception) when (!ct.IsCancellationRequested)
        {
            // Volume illisible : on le repose, par précaution.
        }

        return await SetVolumeAsync(endpoint, level, ct).ConfigureAwait(false);
    }

    /// <summary>
    /// Attend qu'une enceinte ne soit plus en veille, au plus <see cref="WakeBudget"/>.
    /// Une enceinte qui ne répond pas n'est pas attendue : le volume, ensuite, le dira.
    /// </summary>
    private static async Task WaitAwakeAsync(SpeakerDevice device, CancellationToken ct)
    {
        var deadline = DateTime.UtcNow + WakeBudget;

        while (true)
        {
            try
            {
                if (!(await device.GetNowPlayingAsync(ct).ConfigureAwait(false)).IsStandby)
                {
                    return;
                }
            }
            catch (Exception) when (!ct.IsCancellationRequested)
            {
                return;
            }

            if (DateTime.UtcNow >= deadline)
            {
                return;
            }

            await Task.Delay(PollInterval, ct).ConfigureAwait(false);
        }
    }

    /// <summary>Le volume d'une enceinte, par son agent (le reste du groupe ne suit pas), sinon en direct.</summary>
    private async Task<bool> SetVolumeAsync(SpeakerEndpoint endpoint, int level, CancellationToken ct)
    {
        level = Math.Clamp(level, 0, SceneList.MaxVolume);

        if (endpoint.StrPort is int port)
        {
            try
            {
                await new StrApiClient(endpoint.Host, port, _speakers.Http).SetVolumeAsync(level, ct).ConfigureAwait(false);
                return true;
            }
            catch (Exception) when (!ct.IsCancellationRequested)
            {
                // L'agent refuse : en direct, ci-dessous.
            }
        }

        try
        {
            await new BoseApiClient(endpoint.Host, _speakers.Http).SetVolumeAsync(level, ct).ConfigureAwait(false);
            return true;
        }
        catch (Exception) when (!ct.IsCancellationRequested)
        {
            return false;
        }
    }

    private async Task StandbyAsync(SpeakerEndpoint endpoint, CancellationToken ct)
    {
        try
        {
            await new StrApiClient(endpoint.Host, endpoint.StrPort!.Value, _speakers.Http).SetPowerAsync(false, ct).ConfigureAwait(false);
        }
        catch (Exception) when (!ct.IsCancellationRequested)
        {
            // Une enceinte déjà éteinte ou injoignable : rien à faire de plus.
        }
    }

    private static bool SameHost(string? a, string? b)
        => !string.IsNullOrWhiteSpace(a) && string.Equals(a, b, StringComparison.OrdinalIgnoreCase);
}

/// <summary>Le dossier d'une ambiance est sur un serveur de médias éteint.</summary>
public sealed class SceneLibraryOfflineException : Exception
{
    public SceneLibraryOfflineException(string? server)
        : base("Serveur de médias éteint.") => Server = server;

    public string? Server { get; }
}
