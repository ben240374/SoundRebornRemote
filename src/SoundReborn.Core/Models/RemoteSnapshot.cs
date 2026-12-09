using System.Text.Json;
using System.Text.Json.Serialization;

namespace SoundReborn.Core.Models;

/// <summary>
/// Ce que montrent la notification de lecture et le widget : l'enceinte pilotée,
/// ce qu'elle joue, son volume et le nom de ses six touches.
///
/// L'application l'écrit à chaque relecture ; le widget et le service le relisent
/// quand l'application est fermée. D'où le JSON : c'est la seule chose qu'ils
/// partagent, par les préférences de l'application.
/// </summary>
public sealed class RemoteSnapshot
{
    /// <summary>Nombre de touches montrées : la première rangée de l'enceinte.</summary>
    public const int KeyCount = 6;

    [JsonPropertyName("host")] public string Host { get; set; } = "";

    /// <summary>Port de l'agent STR, null sans agent.</summary>
    [JsonPropertyName("strPort")] public int? StrPort { get; set; }

    [JsonPropertyName("name")] public string SpeakerName { get; set; } = "";

    [JsonPropertyName("title")] public string Title { get; set; } = "";

    [JsonPropertyName("subtitle")] public string Subtitle { get; set; } = "";

    /// <summary>La pochette ou le logo : une adresse, ou des candidats séparés par « | ».</summary>
    [JsonPropertyName("art")] public string? Art { get; set; }

    [JsonPropertyName("playing")] public bool IsPlaying { get; set; }

    [JsonPropertyName("standby")] public bool IsStandby { get; set; }

    /// <summary>Volume de 0 à 100 ; -1 quand il n'a pas pu être lu.</summary>
    [JsonPropertyName("volume")] public int Volume { get; set; } = -1;

    /// <summary>Le nom des touches 1 à 6, vide pour une touche libre.</summary>
    [JsonPropertyName("keys")] public List<string> Keys { get; set; } = new();

    [JsonPropertyName("at")] public DateTimeOffset UpdatedAt { get; set; }

    /// <summary>Le morceau qu'une radio annonce à la dernière relecture (pour l'historique ; pas enregistré).</summary>
    [JsonIgnore] public RadioSong? RadioSong { get; set; }

    /// <summary>La station qui joue à la dernière relecture (pas enregistrée).</summary>
    [JsonIgnore] public string? Station { get; set; }

    /// <summary>Vrai quand une enceinte est connue : sans elle, rien à piloter.</summary>
    [JsonIgnore] public bool HasSpeaker => !string.IsNullOrWhiteSpace(Host);

    /// <summary>Le nom de la touche <paramref name="slot"/> (1 à 6), vide si inconnu.</summary>
    public string KeyName(int slot)
        => slot >= 1 && slot <= Keys.Count ? Keys[slot - 1] ?? "" : "";

    /// <summary>L'adresse de l'enceinte telle que l'application la connaît.</summary>
    public SpeakerEndpoint ToEndpoint() => new()
    {
        Host = Host,
        Name = SpeakerName,
        StrPort = StrPort,
    };

    private static readonly JsonSerializerOptions Options = new()
    {
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
    };

    public string Serialize() => JsonSerializer.Serialize(this, Options);

    /// <summary>Lecture tolérante : un texte abîmé donne un état vide, jamais une exception.</summary>
    public static RemoteSnapshot Parse(string? json)
    {
        if (string.IsNullOrWhiteSpace(json))
        {
            return new RemoteSnapshot();
        }

        try
        {
            var snapshot = JsonSerializer.Deserialize<RemoteSnapshot>(json, Options) ?? new RemoteSnapshot();
            snapshot.Keys ??= new List<string>();
            snapshot.Title ??= "";
            snapshot.Subtitle ??= "";
            snapshot.SpeakerName ??= "";
            snapshot.Host ??= "";
            return snapshot;
        }
        catch (JsonException)
        {
            return new RemoteSnapshot();
        }
    }

    /// <summary>Les noms des six touches, dans l'ordre, à partir de ce que l'enceinte annonce.</summary>
    public static List<string> KeyNamesFrom(IEnumerable<PresetInfo> presets)
    {
        var names = Enumerable.Repeat("", KeyCount).ToList();

        foreach (var preset in presets)
        {
            if (preset.Id >= 1 && preset.Id <= KeyCount && !preset.IsEmpty)
            {
                names[preset.Id - 1] = preset.Name;
            }
        }

        return names;
    }
}

/// <summary>
/// Le titre et le sous-titre de ce qui joue, pour un affichage hors de
/// l'application (notification, widget) : le morceau quand la radio ou la
/// touche Spotify le donne, sinon ce que l'enceinte annonce.
/// </summary>
public static class NowPlayingText
{
    /// <summary>Sources de radio internet : la station annonce le morceau dans le flux.</summary>
    public static readonly IReadOnlySet<string> RadioSources = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
    {
        "LOCAL_INTERNET_RADIO", "INTERNET_RADIO", "TUNEIN",
    };

    /// <summary>Vrai quand l'agent peut donner le morceau en direct : une radio ou une touche Spotify.</summary>
    public static bool HasLiveTitle(NowPlaying nowPlaying)
        => !nowPlaying.IsIdle &&
           (RadioSources.Contains(nowPlaying.Source) || IsSpotifyKey(nowPlaying));

    /// <summary>Une touche Spotify : le flux relayé par l'agent (« /spotify/ » dans l'adresse).</summary>
    public static bool IsSpotifyKey(NowPlaying nowPlaying)
        => !nowPlaying.IsIdle &&
           !string.Equals(nowPlaying.Source, "SPOTIFY", StringComparison.OrdinalIgnoreCase) &&
           nowPlaying.Content?.Location?.Contains("/spotify/", StringComparison.OrdinalIgnoreCase) == true;

    /// <summary>Le nom de la station qui joue, tel que l'enceinte l'annonce.</summary>
    public static string? StationOf(NowPlaying nowPlaying)
        => !string.IsNullOrWhiteSpace(nowPlaying.StationName) ? nowPlaying.StationName
         : !string.IsNullOrWhiteSpace(nowPlaying.Content?.ItemName) ? nowPlaying.Content!.ItemName
         : null;

    /// <summary>Le morceau qu'une radio annonce, null sans artiste ni titre utilisable.</summary>
    public static RadioSong? RadioSongOf(NowPlaying nowPlaying, StrStreamTitle? live)
    {
        if (live is null || live.HasSong || nowPlaying.IsIdle || !RadioSources.Contains(nowPlaying.Source))
        {
            return null;
        }

        return live.RadioSongFor(StationOf(nowPlaying));
    }

    /// <summary>(titre, sous-titre) à montrer pour <paramref name="nowPlaying"/>.</summary>
    public static (string Title, string Subtitle) For(NowPlaying nowPlaying, StrStreamTitle? live)
    {
        if (nowPlaying.IsIdle && string.IsNullOrWhiteSpace(nowPlaying.Track))
        {
            return (nowPlaying.IsStandby ? NowPlaying.StandbyText : NowPlaying.NothingPlayingText, "");
        }

        if (live is not null && IsSpotifyKey(nowPlaying) && live.HasSong)
        {
            return (live.Track!, live.Artist ?? "");
        }

        if (RadioSongOf(nowPlaying, live) is { } radio)
        {
            var station = StationOf(nowPlaying) ?? "";
            var subtitle = string.IsNullOrWhiteSpace(radio.Artist)
                ? station
                : string.IsNullOrWhiteSpace(station) ? radio.Artist! : $"{radio.Artist} · {station}";
            return (radio.Song, subtitle);
        }

        return (nowPlaying.DisplayTitle, nowPlaying.DisplaySubtitle);
    }
}
