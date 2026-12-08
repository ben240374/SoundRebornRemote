using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace SoundReborn.Core.Models;

/// <summary>
/// Un serveur de musique enregistré sur l'enceinte (GET /api/library/servers) :
/// un NAS (Synology, FRITZ!Box, Plex…) que l'application STR sur ordinateur a
/// ajouté comme source de musique, ou la clé USB branchée sur l'enceinte.
///
/// C'est l'agent qui cherche et parcourt ces serveurs (SSDP et ContentDirectory) :
/// l'application ne fait que lui demander la liste et le contenu des dossiers.
/// </summary>
public sealed class StrLibraryServer
{
    [JsonPropertyName("udn")] public string? Udn { get; set; }
    [JsonPropertyName("name")] public string? Name { get; set; }

    /// <summary>« usb » pour la clé branchée sur l'enceinte, vide pour un serveur du réseau.</summary>
    [JsonPropertyName("kind")] public string? Kind { get; set; }

    /// <summary>
    /// Pourquoi une clé USB n'est pas lisible (install-stick, not-fat32,
    /// big-clusters, unreadable, unsupported-model) ; elle n'a alors pas d'UDN.
    /// </summary>
    [JsonPropertyName("refusal")]
    public string? Refusal { get; set; }

    [JsonPropertyName("label")] public string? Label { get; set; }

    [JsonIgnore] public bool IsUsb => string.Equals(Kind, "usb", StringComparison.OrdinalIgnoreCase);

    /// <summary>Vrai quand on peut l'ouvrir : un UDN, et pas de refus.</summary>
    [JsonIgnore] public bool IsBrowsable => !string.IsNullOrWhiteSpace(Udn) && string.IsNullOrWhiteSpace(Refusal);

    [JsonIgnore] public string DisplayName => string.IsNullOrWhiteSpace(Name) ? Udn ?? "" : Name!;
}

/// <summary>Un dossier d'une page de bibliothèque.</summary>
public sealed class StrLibraryFolder
{
    [JsonPropertyName("id")] public string Id { get; set; } = "";
    [JsonPropertyName("title")] public string? Title { get; set; }
    [JsonPropertyName("childCount")] public int ChildCount { get; set; }
    [JsonPropertyName("class")] public string? Class { get; set; }

    [JsonIgnore] public string DisplayTitle => string.IsNullOrWhiteSpace(Title) ? Id : Title!;
}

/// <summary>Une piste d'une page de bibliothèque : son adresse sur le serveur de musique.</summary>
public sealed class StrLibraryTrack
{
    [JsonPropertyName("title")] public string? Title { get; set; }
    [JsonPropertyName("artist")] public string? Artist { get; set; }
    [JsonPropertyName("album")] public string? Album { get; set; }

    /// <summary>L'adresse du fichier sur le serveur (le NAS) : l'enceinte et le téléphone la lisent tels quels.</summary>
    [JsonPropertyName("url")] public string Url { get; set; } = "";

    [JsonPropertyName("art")] public string? Art { get; set; }

    /// <summary>
    /// Le type du fichier. Il compte : envoyé à /api/play, il dit à l'agent que
    /// c'est un fichier de bibliothèque, à passer tel quel à l'enceinte.
    /// </summary>
    [JsonPropertyName("mime")] public string? Mime { get; set; }

    [JsonPropertyName("durationSec")] public int DurationSec { get; set; }
    [JsonPropertyName("trackNumber")] public int TrackNumber { get; set; }
    [JsonPropertyName("discNumber")] public int DiscNumber { get; set; }

    [JsonIgnore] public string DisplayTitle => string.IsNullOrWhiteSpace(Title) ? FileName(Url) : Title!;

    /// <summary>« Artiste · 3:42 », ou ce qui en est connu.</summary>
    [JsonIgnore]
    public string Detail
    {
        get
        {
            var parts = new List<string>();

            if (!string.IsNullOrWhiteSpace(Artist))
            {
                parts.Add(Artist!.Trim());
            }

            if (DurationSec > 0)
            {
                parts.Add(FormatDuration(DurationSec));
            }

            return string.Join(" · ", parts);
        }
    }

    /// <summary>« 3:42 », ou « 1:02:05 » au-delà d'une heure.</summary>
    public static string FormatDuration(int seconds)
    {
        if (seconds <= 0)
        {
            return "0:00";
        }

        var time = TimeSpan.FromSeconds(seconds);
        return time.TotalHours >= 1
            ? string.Format(CultureInfo.InvariantCulture, "{0}:{1:00}:{2:00}", (int)time.TotalHours, time.Minutes, time.Seconds)
            : string.Format(CultureInfo.InvariantCulture, "{0}:{1:00}", time.Minutes, time.Seconds);
    }

    private static string FileName(string url)
    {
        try
        {
            var path = new Uri(url).AbsolutePath;
            var name = Uri.UnescapeDataString(path[(path.LastIndexOf('/') + 1)..]);
            return name.Length > 0 ? name : url;
        }
        catch (UriFormatException)
        {
            return url;
        }
    }
}

/// <summary>
/// Une page d'un dossier (GET /api/library/browse) : 200 éléments au plus. Un
/// serveur éteint répond « offline » au lieu des dossiers et des pistes.
/// </summary>
public sealed class StrLibraryPage
{
    [JsonPropertyName("server")] public string? Server { get; set; }
    [JsonPropertyName("folders")] public List<StrLibraryFolder> Folders { get; set; } = new();
    [JsonPropertyName("tracks")] public List<StrLibraryTrack> Tracks { get; set; } = new();

    /// <summary>Nombre total d'éléments du dossier, toutes pages comprises (0 si le serveur ne le dit pas).</summary>
    [JsonPropertyName("total")] public int Total { get; set; }

    [JsonPropertyName("start")] public int Start { get; set; }

    /// <summary>Éléments que le serveur a rendus pour cette page (dossiers et pistes, avant tri).</summary>
    [JsonPropertyName("count")] public int Count { get; set; }

    [JsonPropertyName("offline")] public bool Offline { get; set; }
}

/// <summary>Réponse de POST /api/library/play-folder.</summary>
public sealed class StrLibraryFolderPlay
{
    /// <summary>« ok » quand le dossier joue.</summary>
    [JsonPropertyName("status")] public string? Status { get; set; }

    /// <summary>Nombre de pistes lancées.</summary>
    [JsonPropertyName("tracks")] public int Tracks { get; set; }

    /// <summary>Vrai quand la lecture s'est arrêtée avant la fin du dossier (trop de pistes ou de dossiers).</summary>
    [JsonPropertyName("cut")] public bool Cut { get; set; }

    [JsonPropertyName("cutDepth")] public bool CutDepth { get; set; }

    [JsonPropertyName("skippedHiRes")] public int SkippedHiRes { get; set; }

    [JsonPropertyName("offline")] public bool Offline { get; set; }
    [JsonPropertyName("server")] public string? Server { get; set; }

    /// <summary>« folder-empty » quand le dossier n'a rien de lisible.</summary>
    [JsonPropertyName("code")] public string? Code { get; set; }

    [JsonPropertyName("error")] public string? Error { get; set; }

    [JsonIgnore] public bool IsPlaying => string.Equals(Status, "ok", StringComparison.OrdinalIgnoreCase) && !Offline;
}

/// <summary>Corps de POST /api/library/play-folder.</summary>
public sealed class StrLibraryFolderRequest
{
    [JsonPropertyName("udn")] public string Udn { get; set; } = "";
    [JsonPropertyName("id")] public string Id { get; set; } = "";
    [JsonPropertyName("name")] public string? Name { get; set; }
    [JsonPropertyName("art")] public string? Art { get; set; }
}

/// <summary>
/// Un serveur de musique tel que l'enceinte le voit sur le réseau
/// (GET /api/box/mediaservers). « Enabled » : activé comme source de musique sur
/// cette enceinte ; il figure alors dans la bibliothèque. « Registered » : la
/// source est déjà confirmée par l'enceinte (quelques minutes après l'activation).
/// </summary>
public sealed class StrMediaServer
{
    /// <summary>L'UDN du serveur, sans « uuid: », tel que l'enceinte le rapporte.</summary>
    [JsonPropertyName("id")] public string Id { get; set; } = "";

    [JsonPropertyName("ip")] public string? Ip { get; set; }
    [JsonPropertyName("manufacturer")] public string? Manufacturer { get; set; }
    [JsonPropertyName("modelName")] public string? ModelName { get; set; }
    [JsonPropertyName("friendlyName")] public string? FriendlyName { get; set; }
    [JsonPropertyName("registered")] public bool Registered { get; set; }
    [JsonPropertyName("enabled")] public bool Enabled { get; set; }
    [JsonPropertyName("status")] public string? Status { get; set; }

    [JsonIgnore] public string DisplayName => string.IsNullOrWhiteSpace(FriendlyName) ? Id : FriendlyName!;

    /// <summary>« Synology · DS220+ · 192.168.1.10 », ce qui en est connu.</summary>
    [JsonIgnore]
    public string Detail => string.Join(" · ", new[] { Manufacturer, ModelName, Ip }
        .Where(part => !string.IsNullOrWhiteSpace(part))
        .Select(part => part!.Trim()));
}

/// <summary>Réponse de GET /api/box/mediaservers.</summary>
public sealed class StrMediaServerList
{
    [JsonPropertyName("servers")] public List<StrMediaServer> Servers { get; set; } = new();
}

/// <summary>
/// La file de lecture de l'agent (GET /api/queue, et la réponse de POST
/// /api/queue/shuffle et /api/queue/repeat) : ce qui joue quand un dossier de la
/// bibliothèque, une carte « Écoutés récemment » ou une touche portant un dossier
/// est lancé. Seuls l'état actif, l'aléatoire et la répétition sont lus : la liste
/// des pistes ne sert pas ici.
///
/// Une réponse illisible (une page HTML d'un agent qui ne connaît pas la route,
/// un corps vide) se lit comme une file inactive.
/// </summary>
public sealed class StrQueueState
{
    /// <summary>Répétition : aucune, tout le dossier, la piste seule (parseRepeat de l'agent).</summary>
    public const string RepeatOff = "off";
    public const string RepeatAll = "all";
    public const string RepeatOne = "one";

    /// <summary>Vrai quand une file joue sur l'enceinte.</summary>
    public bool Active { get; init; }

    public bool Shuffle { get; init; }

    /// <summary>off, all ou one ; off pour toute autre valeur.</summary>
    public string Repeat { get; init; } = RepeatOff;

    /// <summary>La répétition qui suit : aucune → tout le dossier → la piste → aucune.</summary>
    public static string NextRepeat(string? repeat) => repeat switch
    {
        RepeatOff => RepeatAll,
        RepeatAll => RepeatOne,
        _ => RepeatOff,
    };

    public static StrQueueState Parse(string? json)
    {
        if (string.IsNullOrWhiteSpace(json))
        {
            return new StrQueueState();
        }

        try
        {
            using var document = JsonDocument.Parse(json);
            var root = document.RootElement;

            if (root.ValueKind != JsonValueKind.Object)
            {
                return new StrQueueState();
            }

            var repeat = root.TryGetProperty("repeat", out var r) && r.ValueKind == JsonValueKind.String
                ? (r.GetString() ?? "").Trim().ToLowerInvariant()
                : "";

            return new StrQueueState
            {
                Active = root.TryGetProperty("active", out var a) && a.ValueKind == JsonValueKind.True,
                Shuffle = root.TryGetProperty("shuffle", out var s) && s.ValueKind == JsonValueKind.True,
                Repeat = repeat is RepeatAll or RepeatOne ? repeat : RepeatOff,
            };
        }
        catch (JsonException)
        {
            return new StrQueueState();
        }
    }
}

/// <summary>
/// Où l'enceinte en est dans le morceau (GET /api/position, et la réponse de POST
/// /api/seek). « Seekable » : l'agent accepterait maintenant de déplacer la
/// lecture, seulement pour un fichier de la bibliothèque que l'enceinte lit
/// elle-même, pendant qu'il joue. Une réponse illisible se lit comme « rien ».
/// </summary>
public sealed class StrTrackPosition
{
    public bool Ok { get; init; }

    /// <summary>Position en secondes, -1 si la réponse n'en donne pas.</summary>
    public int PositionSec { get; init; } = -1;

    /// <summary>Durée en secondes ; 0 pour une radio, -1 si la réponse n'en donne pas.</summary>
    public int DurationSec { get; init; } = -1;

    public bool Seekable { get; init; }

    public static StrTrackPosition Parse(string? json)
    {
        if (string.IsNullOrWhiteSpace(json))
        {
            return new StrTrackPosition();
        }

        try
        {
            using var document = JsonDocument.Parse(json);
            var root = document.RootElement;

            if (root.ValueKind != JsonValueKind.Object)
            {
                return new StrTrackPosition();
            }

            return new StrTrackPosition
            {
                Ok = root.TryGetProperty("ok", out var ok) && ok.ValueKind == JsonValueKind.True,
                PositionSec = Seconds(root, "positionSec"),
                DurationSec = Seconds(root, "durationSec"),
                Seekable = root.TryGetProperty("seekable", out var seek) && seek.ValueKind == JsonValueKind.True,
            };
        }
        catch (JsonException)
        {
            return new StrTrackPosition();
        }
    }

    private static int Seconds(JsonElement root, string name)
        => root.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.Number && value.TryGetDouble(out var number) && number >= 0
            ? (int)Math.Min(number, int.MaxValue)
            : -1;
}

/// <summary>
/// Corps de POST /api/queue : une liste de pistes jouée par l'agent à partir de
/// <see cref="Start"/>, avec suivant, précédent, aléatoire et répétition.
/// L'aléatoire et la répétition ne sont pas envoyés : la file prend ceux que
/// l'enceinte retient.
/// </summary>
public sealed class StrQueueStartRequest
{
    [JsonPropertyName("items")] public List<StrQueueStartItem> Items { get; set; } = new();

    /// <summary>La position de la première piste jouée dans <see cref="Items"/>.</summary>
    [JsonPropertyName("start")] public int Start { get; set; }

    /// <summary>Le dossier, pour « Écoutés récemment » et pour garder le dossier sur une touche.</summary>
    [JsonPropertyName("card")] public StrQueueCard? Card { get; set; }
}

/// <summary>Une piste de la file : son adresse sur le serveur de musique et ce qu'on en sait.</summary>
public sealed class StrQueueStartItem
{
    [JsonPropertyName("url")] public string Url { get; set; } = "";
    [JsonPropertyName("title")] public string? Title { get; set; }
    [JsonPropertyName("art")] public string? Art { get; set; }
    [JsonPropertyName("mime")] public string? Mime { get; set; }
    [JsonPropertyName("duration_sec")] public int? DurationSec { get; set; }
    [JsonPropertyName("artist")] public string? Artist { get; set; }
    [JsonPropertyName("album")] public string? Album { get; set; }

    public static StrQueueStartItem From(StrLibraryTrack track) => new()
    {
        Url = track.Url,
        Title = track.DisplayTitle,
        Art = string.IsNullOrWhiteSpace(track.Art) ? null : track.Art,
        Mime = string.IsNullOrWhiteSpace(track.Mime) ? null : track.Mime,
        DurationSec = track.DurationSec > 0 ? track.DurationSec : null,
        Artist = string.IsNullOrWhiteSpace(track.Artist) ? null : track.Artist,
        Album = string.IsNullOrWhiteSpace(track.Album) ? null : track.Album,
    };
}

/// <summary>L'identité du dossier joué : « queue:&lt;udn&gt;:&lt;dossier&gt; », son nom, sa pochette, son serveur.</summary>
public sealed class StrQueueCard
{
    [JsonPropertyName("key")] public string Key { get; set; } = "";
    [JsonPropertyName("name")] public string? Name { get; set; }
    [JsonPropertyName("art")] public string? Art { get; set; }
    [JsonPropertyName("source")] public string? Source { get; set; }
}
