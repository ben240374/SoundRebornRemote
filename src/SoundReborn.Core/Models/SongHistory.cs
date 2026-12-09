using System.Text.Json;
using System.Text.Json.Serialization;

namespace SoundReborn.Core.Models;

/// <summary>Un morceau entendu à la radio : ce que la station a annoncé dans son flux.</summary>
public sealed class HeardSong
{
    [JsonPropertyName("artist")] public string Artist { get; set; } = "";

    [JsonPropertyName("title")] public string Title { get; set; } = "";

    /// <summary>La station qui le jouait, telle que l'enceinte la nomme.</summary>
    [JsonPropertyName("station")] public string? Station { get; set; }

    /// <summary>Le logo de la station (une adresse, ou des candidats séparés par « | »).</summary>
    [JsonPropertyName("art")] public string? Art { get; set; }

    /// <summary>Le moment où l'application l'a vu passer, avec son fuseau.</summary>
    [JsonPropertyName("at")] public DateTimeOffset HeardAt { get; set; }

    /// <summary>« Artiste Titre » : ce qu'on cherche dans Spotify, Deezer ou YouTube.</summary>
    [JsonIgnore] public string Query => $"{Artist} {Title}".Trim();

    /// <summary>Vrai pour le même morceau, sans tenir compte des majuscules ni des espaces autour.</summary>
    public bool IsSameSong(string artist, string title)
        => string.Equals(Artist.Trim(), artist.Trim(), StringComparison.OrdinalIgnoreCase) &&
           string.Equals(Title.Trim(), title.Trim(), StringComparison.OrdinalIgnoreCase);
}

/// <summary>
/// L'historique « C'était quoi cette chanson ? » : les morceaux qu'une radio a
/// annoncés pendant que l'application la suivait, le plus récent en tête.
///
/// Seul un morceau avec un artiste y entre. Une station qui envoie un texte sans
/// « Artiste - Titre » envoie presque toujours le nom d'une émission, une
/// publicité ou un slogan : rien qu'on voudrait retrouver.
///
/// Sans état : l'application garde la liste dans ses préférences, en JSON. La
/// lecture est tolérante, un texte abîmé donne une liste vide.
/// </summary>
public static class SongHistory
{
    /// <summary>Au-delà, les plus anciens tombent.</summary>
    public const int MaxCount = 200;

    /// <summary>
    /// Le même morceau revu dans ce délai n'est pas ajouté une seconde fois : la
    /// station le répète à chaque relance du flux, et l'application le relit
    /// à chaque retour au premier plan.
    /// </summary>
    public static readonly TimeSpan RepeatWindow = TimeSpan.FromMinutes(45);

    private static readonly JsonSerializerOptions Options = new()
    {
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
    };

    /// <summary>Lit une liste enregistrée ; les entrées incomplètes sont écartées.</summary>
    public static List<HeardSong> Parse(string? json)
    {
        if (string.IsNullOrWhiteSpace(json))
        {
            return new List<HeardSong>();
        }

        try
        {
            var list = JsonSerializer.Deserialize<List<HeardSong>>(json, Options) ?? new List<HeardSong>();

            return list
                .Where(s => s is not null && !string.IsNullOrWhiteSpace(s.Artist) && !string.IsNullOrWhiteSpace(s.Title))
                .OrderByDescending(s => s.HeardAt)
                .Take(MaxCount)
                .ToList();
        }
        catch (JsonException)
        {
            return new List<HeardSong>();
        }
    }

    public static string Serialize(IEnumerable<HeardSong> songs)
        => JsonSerializer.Serialize(songs.Take(MaxCount).ToList(), Options);

    /// <summary>
    /// Ajoute le morceau en tête de <paramref name="songs"/> s'il le mérite : un
    /// artiste et un titre, et pas déjà vu dans <see cref="RepeatWindow"/>. Vrai
    /// quand la liste a changé.
    /// </summary>
    public static bool TryAdd(List<HeardSong> songs, RadioSong? song, string? station, string? art, DateTimeOffset now)
    {
        ArgumentNullException.ThrowIfNull(songs);

        var artist = (song?.Artist ?? "").Trim();
        var title = (song?.Song ?? "").Trim();

        if (artist.Length == 0 || title.Length == 0)
        {
            return false;
        }

        // Le même morceau tout juste vu : la station le renvoie, rien de neuf.
        if (songs.Any(s => s.IsSameSong(artist, title) && now - s.HeardAt < RepeatWindow))
        {
            return false;
        }

        songs.Insert(0, new HeardSong
        {
            Artist = artist,
            Title = title,
            Station = string.IsNullOrWhiteSpace(station) ? null : station.Trim(),
            Art = string.IsNullOrWhiteSpace(art) ? null : art.Trim(),
            HeardAt = now,
        });

        if (songs.Count > MaxCount)
        {
            songs.RemoveRange(MaxCount, songs.Count - MaxCount);
        }

        return true;
    }
}

/// <summary>
/// Les adresses qui cherchent un morceau ailleurs. Rien n'est demandé à ces
/// services par l'application : elle ouvre la recherche, l'application ou le
/// navigateur du téléphone fait le reste.
/// </summary>
public static class SongLinks
{
    /// <summary>L'application Shazam pour Android.</summary>
    public const string ShazamPackage = "com.shazam.android";

    /// <summary>Sa page sur le Play Store, quand elle n'est pas installée.</summary>
    public const string ShazamStorePage = "https://play.google.com/store/apps/details?id=" + ShazamPackage;

    /// <summary>La recherche dans l'application Spotify (« spotify:search: »).</summary>
    public static string SpotifyApp(HeardSong song) => "spotify:search:" + Escape(song.Query);

    /// <summary>La même recherche sur le site, quand l'application n'est pas là.</summary>
    public static string SpotifyWeb(HeardSong song) => "https://open.spotify.com/search/" + Escape(song.Query);

    /// <summary>Deezer : son lien ouvre l'application quand elle est installée.</summary>
    public static string Deezer(HeardSong song) => "https://www.deezer.com/search/" + Escape(song.Query);

    public static string YouTube(HeardSong song) => "https://www.youtube.com/results?search_query=" + Escape(song.Query);

    private static string Escape(string text) => Uri.EscapeDataString(text.Trim());
}
