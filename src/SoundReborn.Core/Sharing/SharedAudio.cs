using SoundReborn.Core.Models;
using SoundReborn.Core.Voice;

namespace SoundReborn.Core.Sharing;

/// <summary>
/// Un fichier audio partagé vers l'application, déjà copié dans son dossier
/// temporaire, avec ce que ses étiquettes disent de lui.
/// </summary>
public sealed class SharedAudioFile
{
    /// <summary>Le chemin de la copie, sur le téléphone.</summary>
    public required string Path { get; init; }

    public string? Title { get; init; }

    public string? Artist { get; init; }

    public string? Album { get; init; }

    /// <summary>Durée en secondes ; 0 quand elle n'est pas connue.</summary>
    public int DurationSec { get; init; }

    /// <summary>Le type MIME annoncé par l'application qui partage, ou deviné par l'extension.</summary>
    public string? Mime { get; init; }

    /// <summary>La pochette extraite du fichier, quand il en porte une.</summary>
    public string? ArtPath { get; init; }

    /// <summary>Le titre à montrer : celui des étiquettes, sinon le nom du fichier sans extension.</summary>
    public string DisplayTitle => !string.IsNullOrWhiteSpace(Title)
        ? Title!.Trim()
        : System.IO.Path.GetFileNameWithoutExtension(Path);
}

/// <summary>Pourquoi un partage n'a pas pu jouer.</summary>
public enum SharedPlayRefusal
{
    None,

    /// <summary>Aucun fichier lisible.</summary>
    NoFiles,

    /// <summary>L'enceinte n'a pas l'agent STR.</summary>
    NoAgent,

    /// <summary>Le téléphone n'a pas de route vers l'enceinte (autre réseau, données mobiles).</summary>
    NoRoute,

    /// <summary>L'enceinte a refusé ou n'a pas répondu.</summary>
    Failed,
}

/// <summary>Le résultat d'un partage : combien de fichiers partent, et le refus éventuel.</summary>
public sealed record SharedPlayResult(SharedPlayRefusal Refusal, int Count = 0)
{
    public bool Succeeded => Refusal == SharedPlayRefusal.None;
}

/// <summary>
/// Fait jouer sur l'enceinte des fichiers audio du téléphone, en Wi-Fi et sans
/// Bluetooth : le téléphone les sert (<see cref="SharedFileServer"/>) et l'agent
/// STR les donne à l'enceinte comme des pistes de la bibliothèque musicale. Un
/// fichier seul part sur /api/play, plusieurs forment une file (/api/queue) où
/// « suivant » et « précédent » fonctionnent.
///
/// Un seul partage à la fois : en démarrer un nouveau retire les adresses du
/// précédent. Le serveur reste ouvert tant que l'objet vit, puisque l'enceinte
/// lit le fichier au fil de l'écoute.
/// </summary>
public sealed class SharedAudioPlayer : IDisposable
{
    private readonly object _gate = new();
    private SharedFileServer? _server;

    /// <summary>L'adresse sur laquelle le dernier partage est servi, ou null.</summary>
    public string? ServingAddress => _server?.Address.ToString();

    /// <summary>Le serveur en marche, pour les essais. Null avant le premier partage.</summary>
    public SharedFileServer? Server => _server;

    public async Task<SharedPlayResult> PlayAsync(
        SpeakerDevice device,
        IReadOnlyList<SharedAudioFile> files,
        CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(device);
        ArgumentNullException.ThrowIfNull(files);

        var usable = files.Where(f => File.Exists(f.Path)).ToList();

        if (usable.Count == 0)
        {
            return new SharedPlayResult(SharedPlayRefusal.NoFiles);
        }

        if (device.Str is not { } str)
        {
            return new SharedPlayResult(SharedPlayRefusal.NoAgent);
        }

        var local = ClipServer.LocalAddressFor(device.Host);

        if (local is null)
        {
            return new SharedPlayResult(SharedPlayRefusal.NoRoute);
        }

        var server = ServerFor(local);
        var items = new List<StrQueueStartItem>();

        foreach (var file in usable)
        {
            var mime = MimeFor(file.Path, file.Mime);
            string? art = null;

            if (!string.IsNullOrWhiteSpace(file.ArtPath) && File.Exists(file.ArtPath))
            {
                art = server.Add(file.ArtPath!, ImageMimeFor(file.ArtPath!));
            }

            items.Add(new StrQueueStartItem
            {
                Url = server.Add(file.Path, mime),
                Title = file.DisplayTitle,
                Artist = string.IsNullOrWhiteSpace(file.Artist) ? null : file.Artist!.Trim(),
                Album = string.IsNullOrWhiteSpace(file.Album) ? null : file.Album!.Trim(),
                Art = art,
                Mime = mime,
                DurationSec = file.DurationSec > 0 ? file.DurationSec : null,
            });
        }

        try
        {
            if (items.Count == 1)
            {
                await PlayOneAsync(str, items[0], ct).ConfigureAwait(false);
            }
            else
            {
                try
                {
                    await str.PlayQueueAsync(new StrQueueStartRequest { Items = items, Start = 0 }, ct).ConfigureAwait(false);
                }
                catch (SpeakerException ex) when (ex.StatusCode == System.Net.HttpStatusCode.NotFound)
                {
                    // Agent sans file de lecture : le premier fichier seul.
                    await PlayOneAsync(str, items[0], ct).ConfigureAwait(false);
                    return new SharedPlayResult(SharedPlayRefusal.None, 1);
                }
            }
        }
        catch (Exception) when (!ct.IsCancellationRequested)
        {
            return new SharedPlayResult(SharedPlayRefusal.Failed);
        }

        return new SharedPlayResult(SharedPlayRefusal.None, items.Count);
    }

    private static Task PlayOneAsync(StrApiClient str, StrQueueStartItem item, CancellationToken ct)
        => str.PlayLibraryTrackAsync(new StrLibraryTrack
        {
            Url = item.Url,
            Title = item.Title,
            Artist = item.Artist,
            Album = item.Album,
            Art = item.Art,
            Mime = item.Mime,
            DurationSec = item.DurationSec ?? 0,
        }, ct);

    /// <summary>Le serveur sur la bonne adresse, vidé du partage précédent.</summary>
    private SharedFileServer ServerFor(System.Net.IPAddress local)
    {
        lock (_gate)
        {
            if (_server is not null && !_server.Address.Equals(local))
            {
                _server.Dispose();
                _server = null;
            }

            _server ??= SharedFileServer.Start(local);
            _server.Clear();
            return _server;
        }
    }

    /// <summary>
    /// Le type MIME à donner à l'enceinte : celui annoncé s'il désigne de l'audio
    /// précis, sinon celui que l'extension indique.
    /// </summary>
    public static string MimeFor(string path, string? declared)
    {
        if (!string.IsNullOrWhiteSpace(declared) &&
            declared.StartsWith("audio/", StringComparison.OrdinalIgnoreCase) &&
            !declared.EndsWith("/*", StringComparison.Ordinal))
        {
            return declared.Trim().ToLowerInvariant();
        }

        return System.IO.Path.GetExtension(path).ToLowerInvariant() switch
        {
            ".mp3" => "audio/mpeg",
            ".m4a" or ".mp4" or ".aac" => "audio/mp4",
            ".flac" => "audio/flac",
            ".wav" => "audio/wav",
            ".ogg" or ".oga" => "audio/ogg",
            ".wma" => "audio/x-ms-wma",
            _ => "audio/mpeg",
        };
    }

    private static string ImageMimeFor(string path)
        => System.IO.Path.GetExtension(path).ToLowerInvariant() switch
        {
            ".png" => "image/png",
            ".webp" => "image/webp",
            _ => "image/jpeg",
        };

    public void Dispose()
    {
        lock (_gate)
        {
            _server?.Dispose();
            _server = null;
        }
    }
}
