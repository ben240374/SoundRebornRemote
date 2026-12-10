using System.Text.RegularExpressions;

namespace SoundReborn.Core.Models;

/// <summary>
/// Un lien Spotify partagé (« Partager → Copier le lien » dans Spotify), ramené à
/// ce que l'agent STR 1.15.0 sait lancer sans touche (POST /api/spotify/play) :
/// une URI spotify:playlist:…, spotify:album:…, spotify:artist:… ou
/// spotify:user:…:playlist:…. Un morceau seul, un podcast ou un épisode ne se
/// lancent pas ainsi : l'agent les refuse.
/// </summary>
public static class SpotifyLink
{
    public const string Playlist = "playlist";
    public const string Album = "album";
    public const string Artist = "artist";
    public const string Track = "track";

    /// <summary>
    /// open.spotify.com/[intl-xx/]{type}/{id}, ou open.spotify.com/user/{nom}/playlist/{id}
    /// (ancienne forme). Les paramètres (?si=…) et l'ancre sont ignorés.
    /// </summary>
    private static readonly Regex Web = new(
        @"^https?://open\.spotify\.com/(?:intl-[a-z]{2}(?:-[a-z]{2})?/)?(?:(?:embed/)?(?<type>playlist|album|artist|track|show|episode)/(?<id>[A-Za-z0-9]{10,40})|user/(?<user>[^/?#\s]{1,64})/playlist/(?<uid>[A-Za-z0-9]{10,40}))/?(?:[?#].*)?$",
        RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

    /// <summary>spotify:{type}:{id}, ou spotify:user:{nom}:playlist:{id}.</summary>
    private static readonly Regex UriForm = new(
        @"^spotify:(?:(?<type>playlist|album|artist|track|show|episode):(?<id>[A-Za-z0-9]{10,40})|user:(?<user>[^:\s]{1,64}):playlist:(?<uid>[A-Za-z0-9]{10,40}))$",
        RegexOptions.CultureInvariant);

    /// <summary>Les liens courts de Spotify, qui renvoient vers open.spotify.com.</summary>
    private static readonly Regex Short = new(
        @"^https://(?:spotify\.link|spoti\.fi|spotify\.app\.link)/[A-Za-z0-9_\-]{3,64}/?(?:[?#].*)?$",
        RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

    private static readonly Regex Candidate = new(
        @"(?:https?://[^\s<>""']+|spotify:[A-Za-z0-9:_\-.%]+)",
        RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

    /// <summary>
    /// Le premier lien Spotify d'un texte partagé (« Écoute … sur Spotify :
    /// https://open.spotify.com/playlist/… »), lien court compris. Null sans lien
    /// Spotify. Une ponctuation collée à la fin est retirée.
    /// </summary>
    public static string? Find(string? text)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            return null;
        }

        foreach (Match match in Candidate.Matches(text))
        {
            var candidate = match.Value.TrimEnd('.', ',', ';', '!', '?', ')', ']', '}', '»');

            if (Web.IsMatch(candidate) || UriForm.IsMatch(candidate) || Short.IsMatch(candidate))
            {
                return candidate;
            }
        }

        return null;
    }

    /// <summary>Un lien court (spotify.link…) : il faut d'abord le suivre pour connaître la playlist.</summary>
    public static bool IsShortLink(string? link) => Short.IsMatch((link ?? "").Trim());

    /// <summary>
    /// L'URI et la nature d'un lien ou d'une URI Spotify : (« spotify:playlist:… »,
    /// « playlist »). Null pour autre chose, ou pour un lien court pas encore suivi.
    /// </summary>
    public static (string Uri, string Kind)? Parse(string? link)
    {
        var text = (link ?? "").Trim();
        var match = Web.Match(text);

        if (!match.Success)
        {
            match = UriForm.Match(text);
        }

        if (!match.Success)
        {
            return null;
        }

        if (match.Groups["uid"].Success)
        {
            return ($"spotify:user:{match.Groups["user"].Value}:playlist:{match.Groups["uid"].Value}", Playlist);
        }

        var kind = match.Groups["type"].Value.ToLowerInvariant();
        return ($"spotify:{kind}:{match.Groups["id"].Value}", kind);
    }

    /// <summary>Redirections suivies au plus pour un lien court.</summary>
    private const int MaxHops = 5;

    /// <summary>
    /// Suit un lien court (spotify.link…) jusqu'au lien open.spotify.com qu'il
    /// désigne. Les redirections sont suivies ici, une par une, que le client HTTP
    /// les suive lui-même ou non ; une page qui redirige en JavaScript est lue pour
    /// y trouver le lien. Null quand rien n'en sort, dans le délai donné.
    /// </summary>
    public static async Task<(string Uri, string Kind)?> ResolveShortAsync(HttpClient http, string link, TimeSpan budget, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(http);

        using var cts = CancellationTokenSource.CreateLinkedTokenSource(ct);
        cts.CancelAfter(budget);

        try
        {
            var next = new System.Uri(link.Trim());

            for (var hop = 0; hop < MaxHops; hop++)
            {
                using var request = new HttpRequestMessage(HttpMethod.Get, next);
                using var response = await http.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, cts.Token).ConfigureAwait(false);

                // Un client qui suit lui-même les redirections : l'adresse finale.
                if (Parse(response.RequestMessage?.RequestUri?.ToString()) is { } followed)
                {
                    return followed;
                }

                if ((int)response.StatusCode is >= 300 and < 400 && response.Headers.Location is { } location)
                {
                    next = location.IsAbsoluteUri ? location : new System.Uri(next, location);

                    if (Parse(next.ToString()) is { } target)
                    {
                        return target;
                    }

                    continue;
                }

                if (!response.IsSuccessStatusCode)
                {
                    return null;
                }

                // Une page de renvoi : le lien open.spotify.com est dans son code.
                var page = await ReadAtMostAsync(response.Content, 128 * 1024, cts.Token).ConfigureAwait(false);
                return FindOpen(page.Replace("\\/", "/", StringComparison.Ordinal));
            }
        }
        catch (Exception) when (!ct.IsCancellationRequested)
        {
            // Délai dépassé, réseau absent, adresse illisible : pas de lien.
        }

        return null;
    }

    /// <summary>Le premier lien open.spotify.com (ou URI spotify:) qu'un texte contient, déjà analysé.</summary>
    private static (string Uri, string Kind)? FindOpen(string text)
    {
        foreach (Match match in Candidate.Matches(text))
        {
            var candidate = match.Value.TrimEnd('.', ',', ';', '!', '?', ')', ']', '}', '»', '\\');

            if (Parse(candidate) is { } parsed)
            {
                return parsed;
            }
        }

        return null;
    }

    private static async Task<string> ReadAtMostAsync(HttpContent content, int limit, CancellationToken ct)
    {
        await using var stream = await content.ReadAsStreamAsync(ct).ConfigureAwait(false);
        var buffer = new byte[limit];
        var total = 0;

        while (total < limit)
        {
            var read = await stream.ReadAsync(buffer.AsMemory(total, limit - total), ct).ConfigureAwait(false);

            if (read == 0)
            {
                break;
            }

            total += read;
        }

        return System.Text.Encoding.UTF8.GetString(buffer, 0, total);
    }

    /// <summary>Vrai pour ce que l'agent lance sans touche : playlist, album, artiste.</summary>
    public static bool IsPlayableKind(string? kind) => kind is Playlist or Album or Artist;

    /// <summary>Vrai pour une URI que POST /api/spotify/play accepte.</summary>
    public static bool IsPlayableUri(string? uri)
        => UriForm.IsMatch((uri ?? "").Trim()) && Parse(uri) is { } parsed && IsPlayableKind(parsed.Kind);
}
