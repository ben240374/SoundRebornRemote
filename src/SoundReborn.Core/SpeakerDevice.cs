using SoundReborn.Core.Models;

namespace SoundReborn.Core;

/// <summary>
/// Façade sur une enceinte : réunit l'API Bose (8090), l'API de l'agent STR
/// quand il est présent (8888/17008) et le flux de notifications (8080).
///
/// Règle de routage : on passe par STR dès qu'il répond, parce que c'est la surface
/// stable et qu'elle gère l'état de l'enceinte (réveil, reprise). On retombe sur
/// l'API Bose sinon, ou quand STR refuse la commande.
/// </summary>
public sealed class SpeakerDevice : IAsyncDisposable
{
    private SpeakerDevice(SpeakerEndpoint endpoint, BoseApiClient bose, StrApiClient? str, GabboSocket notifications)
    {
        Endpoint = endpoint;
        Bose = bose;
        Str = str;
        Notifications = notifications;
    }

    public SpeakerEndpoint Endpoint { get; }

    public BoseApiClient Bose { get; }

    public StrApiClient? Str { get; }

    public GabboSocket Notifications { get; }

    public bool HasStr => Str is not null;

    public string Host => Endpoint.Host;

    /// <summary>Plage de graves du modèle, lue une fois à la connexion.</summary>
    public BassCapabilities BassCapabilities { get; private set; } = BassCapabilities.Unknown;

    /// <summary>Version de l'agent STR, lue une fois à la connexion. Null sans agent.</summary>
    public AgentInfo? Agent { get; private set; }

    /// <summary>
    /// Relit la version et les fonctions de l'agent : après une mise à jour faite
    /// depuis l'ordinateur, l'application gardait sinon celle lue à la connexion.
    /// Vrai quand la version a changé. Un agent muet garde ce qui était connu.
    /// </summary>
    public async Task<bool> RefreshAgentAsync(CancellationToken ct = default)
    {
        if (Str is null)
        {
            return false;
        }

        try
        {
            var before = AgentVersionText;
            var agent = await Str.GetAgentInfoAsync(ct).ConfigureAwait(false);

            if (agent is null)
            {
                return false;
            }

            Agent = agent;
            if (!string.IsNullOrWhiteSpace(agent.DisplayVersion))
            {
                Endpoint.AgentVersion = agent.DisplayVersion;
            }
            return !string.Equals(before, AgentVersionText, StringComparison.Ordinal);
        }
        catch (Exception)
        {
            return false;
        }
    }

    /// <summary>
    /// La version de l'agent telle qu'on la connaît : celle lue à la connexion,
    /// sinon la dernière enregistrée pour cette enceinte. Vide sans agent.
    /// </summary>
    public string AgentVersionText => Str is null
        ? ""
        : string.IsNullOrWhiteSpace(Agent?.Version) ? Endpoint.AgentVersion : Agent!.Version!;

    /// <summary>
    /// Vrai quand l'agent répond mais annonce une version antérieure à
    /// <see cref="AgentRequirement.Minimum"/>. Faux sans agent ou sans version lisible.
    /// </summary>
    public bool AgentTooOld => Str is not null && AgentRequirement.IsTooOld(AgentVersionText);

    /// <summary>
    /// Vrai quand on peut renommer ou effacer les touches du magasin de l'agent
    /// (PATCH et DELETE /api/presets/n) : un agent à la version minimale (1.8.0).
    /// </summary>
    public bool CanEditPresets => Str is not null && !AgentTooOld;

    /// <summary>Vrai quand l'agent sait ajouter le titre Spotify en cours aux Titres likés (agent 1.8.1+).</summary>
    public bool SupportsSpotifyLiked => Str is not null && Agent?.SupportsSpotifyLiked == true;

    /// <summary>Vrai quand l'agent sait la lecture aléatoire et la répétition de son Spotify.</summary>
    public bool SupportsSpotifyPlayModes => Str is not null && Agent?.SupportsSpotifyPlayModes == true;

    /// <summary>
    /// Vrai quand l'agent annonce au moins la version 1.15.0 : annonce sur tout le
    /// groupe, Spotify lancé sans touche, sourdine du groupe par l'agent.
    /// </summary>
    public bool HasAgent115 => Str is not null && AgentRequirement.IsAtLeast(AgentVersionText, AgentRequirement.Release115);

    /// <summary>
    /// Vrai quand l'agent lance une playlist Spotify sans touche : il l'annonce
    /// (« spotifyContextPlay »), ou il est en version 1.15.0 et suivantes.
    /// </summary>
    public bool SupportsSpotifyContextPlay => Str is not null && (Agent?.SupportsSpotifyContextPlay == true || HasAgent115);

    /// <summary>Vrai quand l'agent annonce une version qui ne sait pas copier les touches vers une autre enceinte.</summary>
    public bool AgentTooOldForPresetCopy => Str is not null && AgentRequirement.IsBelow(AgentVersionText, AgentRequirement.PresetCopy);

    /// <summary>
    /// Ouvre une session : détecte l'agent STR si son port n'est pas déjà connu,
    /// lit les capacités de graves et démarre le flux de notifications.
    /// </summary>
    public static async Task<SpeakerDevice> ConnectAsync(
        SpeakerEndpoint endpoint,
        HttpClient http,
        bool startNotifications = true,
        CancellationToken ct = default)
    {
        var bose = new BoseApiClient(endpoint.Host, http);

        if (endpoint.StrPort is null)
        {
            var probe = await StrApiClient
                .ProbeAsync(endpoint.Host, http, TimeSpan.FromSeconds(2), ct)
                .ConfigureAwait(false);

            if (probe is { } found)
            {
                endpoint.StrPort = found.Port;

                if (!string.IsNullOrWhiteSpace(found.Version))
                {
                    endpoint.AgentVersion = found.Version;
                }
            }
        }

        var str = endpoint.StrPort is { } port ? new StrApiClient(endpoint.Host, port, http) : null;
        var device = new SpeakerDevice(endpoint, bose, str, new GabboSocket(endpoint.Host));

        try
        {
            device.BassCapabilities = await bose.GetBassCapabilitiesAsync(ct).ConfigureAwait(false);
        }
        catch (Exception)
        {
            device.BassCapabilities = BassCapabilities.Unknown;
        }

        if (str is not null)
        {
            try
            {
                device.Agent = await str.GetAgentInfoAsync(ct).ConfigureAwait(false);
                endpoint.AgentVersion = device.Agent?.DisplayVersion ?? "";
            }
            catch (Exception)
            {
                // Agent trop ancien pour /api/agent/version : on affiche juste le port.
            }
        }

        if (startNotifications)
        {
            device.Notifications.Start();
        }

        return device;
    }

    /// <summary>
    /// Une session légère, pour une commande isolée (widget, notification) : ni
    /// sonde de l'agent, ni lecture des graves, ni flux de notifications. Le port de
    /// l'agent doit déjà être connu, sans quoi tout passe par le firmware. La version
    /// de l'agent n'est pas lue : les fonctions qui en dépendent restent éteintes.
    /// </summary>
    public static SpeakerDevice CreateLight(SpeakerEndpoint endpoint, HttpClient http)
    {
        ArgumentNullException.ThrowIfNull(endpoint);
        ArgumentNullException.ThrowIfNull(http);

        var str = endpoint.StrPort is { } port ? new StrApiClient(endpoint.Host, port, http) : null;
        return new SpeakerDevice(endpoint, new BoseApiClient(endpoint.Host, http), str, new GabboSocket(endpoint.Host));
    }

    // ---------------------------------------------------------------- Lecture d'état

    public async Task<NowPlaying> GetNowPlayingAsync(CancellationToken ct = default)
    {
        if (Str is not null)
        {
            try
            {
                // L'agent met un micro-cache devant le firmware : moins de risque
                // de figer un BoseApp fragile quand plusieurs clients interrogent.
                return await Str.GetStatusAsync(ct).ConfigureAwait(false);
            }
            catch (Exception ex) when (IsDefiniteRefusal(ex))
            {
                // Refus net de l'agent : on retombe sur le firmware.
            }
        }

        return await Bose.GetNowPlayingAsync(ct).ConfigureAwait(false);
    }

    public async Task<VolumeState> GetVolumeAsync(CancellationToken ct = default)
    {
        if (Str is not null)
        {
            try
            {
                var volume = await Str.GetVolumeAsync(ct).ConfigureAwait(false);

                if (volume is not null)
                {
                    return new VolumeState(volume.Target, volume.Value, volume.Muted);
                }
            }
            catch (Exception ex) when (IsDefiniteRefusal(ex))
            {
                // Refus net de l'agent : on retombe sur le firmware.
            }
        }

        return await Bose.GetVolumeAsync(ct).ConfigureAwait(false);
    }

    public Task<BassState> GetBassAsync(CancellationToken ct = default) => Bose.GetBassAsync(ct);

    public Task<IReadOnlyList<PresetInfo>> GetPresetsAsync(CancellationToken ct = default) => Bose.GetPresetsAsync(ct);

    public Task<IReadOnlyList<SourceItem>> GetSourcesAsync(CancellationToken ct = default) => Bose.GetSourcesAsync(ct);

    public Task<ZoneState> GetZoneAsync(CancellationToken ct = default) => Bose.GetZoneAsync(ct);

    // ---------------------------------------------------------------- Commandes

    public async Task SetVolumeAsync(int volume, CancellationToken ct = default)
    {
        volume = Math.Clamp(volume, 0, 100);

        if (Str is not null)
        {
            try
            {
                await Str.SetVolumeAsync(volume, ct).ConfigureAwait(false);
                return;
            }
            catch (Exception ex) when (IsDefiniteRefusal(ex))
            {
                // Refus net de l'agent : on retombe sur le firmware.
            }
        }

        await Bose.SetVolumeAsync(volume, ct).ConfigureAwait(false);
    }

    /// <summary>La touche MUTE du firmware : une bascule.</summary>
    public Task ToggleMuteAsync(CancellationToken ct = default) => Bose.PressKeyAsync(RemoteKey.Mute, ct);

    /// <summary>Coupe ou rend le son dans l'état demandé (<see cref="MuteControl"/>).</summary>
    public Task<bool> SetMuteAsync(bool muted, CancellationToken ct = default)
        => MuteControl.SetAsync(Str, Bose, muted, ct);

    public async Task PlayPauseAsync(bool isPlaying, CancellationToken ct = default)
    {
        if (Str is not null)
        {
            try
            {
                if (isPlaying)
                {
                    await Str.PauseAsync(ct).ConfigureAwait(false);
                }
                else
                {
                    await Str.ResumeAsync(ct).ConfigureAwait(false);
                }

                return;
            }
            catch (Exception ex) when (IsDefiniteRefusal(ex))
            {
                // Refus net de l'agent : on retombe sur le firmware.
            }
        }

        await Bose.PressKeyAsync(RemoteKey.PlayPause, ct).ConfigureAwait(false);
    }

    public async Task NextAsync(CancellationToken ct = default)
    {
        if (Str is not null)
        {
            try
            {
                await Str.NextAsync(ct).ConfigureAwait(false);
                return;
            }
            catch (Exception ex) when (IsDefiniteRefusal(ex))
            {
                // Refus net de l'agent : on retombe sur le firmware.
            }
        }

        await Bose.PressKeyAsync(RemoteKey.NextTrack, ct).ConfigureAwait(false);
    }

    public async Task PreviousAsync(CancellationToken ct = default)
    {
        if (Str is not null)
        {
            try
            {
                await Str.PreviousAsync(ct).ConfigureAwait(false);
                return;
            }
            catch (Exception ex) when (IsDefiniteRefusal(ex))
            {
                // Refus net de l'agent : on retombe sur le firmware.
            }
        }

        await Bose.PressKeyAsync(RemoteKey.PrevTrack, ct).ConfigureAwait(false);
    }

    /// <summary>
    /// Rappelle une présélection. Avec STR on vise d'abord son magasin, qui sait jouer
    /// une radio ou une playlist Spotify que le cloud Bose gérait autrefois ; sinon
    /// on mime l'appui sur la touche matérielle.
    /// </summary>
    public async Task RecallPresetAsync(int slot, CancellationToken ct = default)
    {
        // La seconde rangée (7 à 12) n'existe que dans le magasin de l'agent : les
        // touches du firmware s'arrêtent à 6. Aucun repli matériel n'est possible,
        // et tenter PRESET_n lancerait une AUTRE station que celle demandée.
        if (slot > 6)
        {
            if (Str is null)
            {
                throw new InvalidOperationException("La seconde rangée de présélections demande l'agent STR.");
            }

            await Str.PlaySlotAsync(slot, ct).ConfigureAwait(false);
            return;
        }

        if (Str is not null)
        {
            try
            {
                await Str.PlaySlotAsync(slot, ct).ConfigureAwait(false);
                return;
            }
            catch (Exception ex) when (IsDefiniteRefusal(ex))
            {
                // Refus net de l'agent : la touche matérielle reste une option.
            }
        }

        await Bose.RecallPresetAsync(slot, ct).ConfigureAwait(false);
    }

    public async Task SetBassAsync(int value, CancellationToken ct = default)
    {
        if (BassCapabilities.Available)
        {
            value = Math.Clamp(value, BassCapabilities.Min, BassCapabilities.Max);
        }

        if (Str is not null)
        {
            try
            {
                await Str.SetBassAsync(value, ct).ConfigureAwait(false);
                return;
            }
            catch (Exception ex) when (IsDefiniteRefusal(ex))
            {
                // Refus net de l'agent : on retombe sur le firmware.
            }
        }

        await Bose.SetBassAsync(value, ct).ConfigureAwait(false);
    }

    /// <summary>Allumage ou mise en veille. STR sait en plus reprendre la dernière station.</summary>
    public async Task SetPowerAsync(bool on, CancellationToken ct = default)
    {
        if (Str is not null)
        {
            try
            {
                await Str.SetPowerAsync(on, ct).ConfigureAwait(false);
                return;
            }
            catch (Exception ex) when (IsDefiniteRefusal(ex))
            {
                // Refus net de l'agent : on retombe sur le firmware.
            }
        }

        await Bose.PressKeyAsync(RemoteKey.Power, ct).ConfigureAwait(false);
    }

    public Task SelectSourceAsync(SourceItem source, CancellationToken ct = default)
        => Bose.SelectAsync(source.ToContentItem(), ct);

    /// <summary>
    /// Lance une station trouvée dans l'annuaire. Passe par l'agent, qui ajoute les
    /// métadonnées DIDL, bascule HTTPS en HTTP et convertit le HLS à la volée —
    /// autant de choses que l'enceinte seule ne sait pas faire.
    /// </summary>
    public Task PlayStationAsync(RadioStation station, CancellationToken ct = default)
    {
        if (Str is null)
        {
            throw new InvalidOperationException("Jouer une station demande l'agent STR.");
        }

        // Le codec part tel que l'annuaire le donne : c'est ce que l'agent attend.
        // Y mettre un type MIME le ferait basculer en mode « fichier local ».
        return Str.PlayUrlAsync(station.PlayableUrl, station.Name, station.Codec, station.Favicon, ct);
    }

    /// <summary>Enregistre une station sur une touche de présélection (1 à 12).</summary>
    public Task SaveStationAsync(RadioStation station, int slot, CancellationToken ct = default)
    {
        if (Str is null)
        {
            throw new InvalidOperationException("Enregistrer une présélection demande l'agent STR.");
        }

        return Str.SavePresetAsync(station.ToPreset(slot), ct);
    }


    /// <summary>
    /// Décide si l'échec d'un appel à l'agent autorise le repli sur la touche
    /// matérielle.
    ///
    /// La question n'est pas « est-ce que ça a échoué », mais « est-ce que la
    /// requête est arrivée ». POWER et PLAY_PAUSE sont des bascules : rejouer une
    /// commande déjà reçue éteint l'enceinte qu'on voulait allumer.
    ///
    /// Deux cas seulement autorisent le repli, et ils ont en commun que l'enceinte
    /// n'a rien exécuté :
    ///
    ///   – un refus net, 4xx ou refus annoncé dans le corps. L'agent a compris et
    ///     a dit non ;
    ///   – un échec AVANT l'établissement de la connexion : nom non résolu, port
    ///     fermé, poignée de main TLS ratée. Rien n'est parti.
    ///
    /// Tout le reste interdit le repli. Un 502 en particulier : l'agent le renvoie
    /// quand sa propre lecture du firmware expire, et cette lecture-là a très bien
    /// pu aboutir côté enceinte. Une connexion coupée après l'envoi est dans le
    /// même cas, et se présente aussi comme une HttpRequestException — c'est
    /// pourquoi ce type ne suffit pas à lui seul.
    /// </summary>
    private static bool IsDefiniteRefusal(Exception ex) => ex switch
    {
        SpeakerException speaker => speaker.IsRefusal,
        HttpRequestException request => FailedBeforeSending(request),
        _ => false,
    };

    /// <summary>
    /// Vrai quand l'échec réseau s'est produit avant que la requête ne parte.
    /// HttpRequestError date de .NET 8 ; auparavant il fallait lire le message,
    /// ce qui dépendait de la langue du système.
    /// </summary>
    private static bool FailedBeforeSending(HttpRequestException ex)
        => ex.HttpRequestError is HttpRequestError.ConnectionError
                               or HttpRequestError.NameResolutionError
                               or HttpRequestError.SecureConnectionError
                               or HttpRequestError.ProxyTunnelError;

    public async ValueTask DisposeAsync() => await Notifications.DisposeAsync().ConfigureAwait(false);
}
