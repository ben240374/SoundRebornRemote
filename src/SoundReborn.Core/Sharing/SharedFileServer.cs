using System.Collections.Concurrent;
using System.Globalization;
using System.Net;
using System.Net.Sockets;
using System.Text;

namespace SoundReborn.Core.Sharing;

/// <summary>
/// Sert en HTTP, depuis le téléphone, les fichiers audio partagés vers
/// l'enceinte (« Partager → SoundReborn Remote » dans une application de
/// fichiers ou de musique). L'enceinte vient les chercher elle-même, comme une
/// piste de la bibliothèque musicale, et y avance par plages d'octets.
///
/// Même principe que <see cref="Voice.ClipServer"/> pour le message vocal, mais
/// pour des fichiers sur disque, de toute taille, qui restent servis tant que la
/// lecture peut en avoir besoin :
///
///   – il n'écoute que sur l'adresse du téléphone dans le réseau de l'enceinte ;
///   – chaque fichier a un chemin qui porte 128 bits de hasard : seul ce que
///     l'application a donné à l'enceinte est atteignable ;
///   – GET et HEAD seulement, plages d'octets, en-têtes bornés en taille et en
///     temps, connexions simultanées plafonnées.
/// </summary>
public sealed class SharedFileServer : IDisposable
{
    private const int MaxHeaderBytes = 8 * 1024;

    /// <summary>Connexions servies en même temps ; au-delà, elles sont fermées aussitôt.</summary>
    private const int MaxConnections = 8;

    /// <summary>Fichiers servis en même temps : une file de lecture raisonnable, pochettes comprises.</summary>
    public const int MaxFiles = 400;

    private static readonly TimeSpan HeaderTimeout = TimeSpan.FromSeconds(10);

    private readonly TcpListener _listener;
    private readonly CancellationTokenSource _stop = new();
    private readonly SemaphoreSlim _slots = new(MaxConnections, MaxConnections);
    private readonly ConcurrentDictionary<string, SharedFile> _files = new(StringComparer.Ordinal);
    private int _requests;

    private SharedFileServer(IPAddress bindAddress)
    {
        Address = bindAddress;
        _listener = new TcpListener(bindAddress, 0);
        _listener.Start();
        Port = ((IPEndPoint)_listener.LocalEndpoint).Port;

        _ = AcceptLoopAsync();
    }

    /// <summary>L'adresse du téléphone sur laquelle le serveur écoute.</summary>
    public IPAddress Address { get; }

    /// <summary>Le port choisi par le système.</summary>
    public int Port { get; }

    /// <summary>Nombre de requêtes reçues pour un fichier connu.</summary>
    public int Requests => Volatile.Read(ref _requests);

    /// <summary>Nombre de fichiers servis.</summary>
    public int FileCount => _files.Count;

    /// <summary>Démarre le serveur sur un port libre de l'adresse donnée.</summary>
    public static SharedFileServer Start(IPAddress bindAddress)
    {
        ArgumentNullException.ThrowIfNull(bindAddress);
        return new SharedFileServer(bindAddress);
    }

    /// <summary>
    /// Rend un fichier atteignable et donne son adresse complète. Le nom visible
    /// garde l'extension (certaines enceintes s'en servent pour deviner le format).
    /// </summary>
    public string Add(string filePath, string contentType)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(filePath);

        if (!File.Exists(filePath))
        {
            throw new FileNotFoundException("Fichier à partager introuvable.", filePath);
        }

        if (_files.Count >= MaxFiles)
        {
            throw new InvalidOperationException("Trop de fichiers partagés à la fois.");
        }

        var extension = SafeExtension(Path.GetExtension(filePath));
        var path = $"/share-{Guid.NewGuid():N}/file{extension}";
        _files[path] = new SharedFile(filePath, string.IsNullOrWhiteSpace(contentType) ? "application/octet-stream" : contentType);

        return $"http://{Address}:{Port.ToString(CultureInfo.InvariantCulture)}{path}";
    }

    /// <summary>Oublie tous les fichiers : leurs adresses ne répondent plus (404).</summary>
    public void Clear() => _files.Clear();

    public void Dispose()
    {
        if (_stop.IsCancellationRequested)
        {
            return;
        }

        _stop.Cancel();
        _files.Clear();

        try
        {
            _listener.Stop();
        }
        catch (Exception)
        {
            // Déjà fermé.
        }

        _stop.Dispose();
    }

    /// <summary>
    /// L'extension d'une copie de fichier audio : celle du nom quand elle est
    /// sûre, sinon celle que le type MIME annoncé indique, sinon « .bin ».
    /// </summary>
    public static string SafeExtensionOf(string? extension, string? mime)
    {
        var fromName = SafeExtension(extension);

        if (fromName != ".bin")
        {
            return fromName;
        }

        return (mime ?? "").Trim().ToLowerInvariant() switch
        {
            "audio/mpeg" or "audio/mp3" => ".mp3",
            "audio/mp4" or "audio/x-m4a" or "audio/aac" or "audio/m4a" => ".m4a",
            "audio/flac" or "audio/x-flac" => ".flac",
            "audio/wav" or "audio/x-wav" or "audio/wave" => ".wav",
            "audio/ogg" or "audio/vorbis" => ".ogg",
            "audio/x-ms-wma" => ".wma",
            _ => ".bin",
        };
    }

    /// <summary>« .mp3 » gardé tel quel ; un nom étrange devient « .bin ».</summary>
    internal static string SafeExtension(string? extension)
    {
        if (string.IsNullOrWhiteSpace(extension) || extension.Length > 8)
        {
            return ".bin";
        }

        var clean = extension.Trim().ToLowerInvariant();
        return clean.Length > 1 && clean[0] == '.' && clean.Skip(1).All(char.IsAsciiLetterOrDigit) ? clean : ".bin";
    }

    private async Task AcceptLoopAsync()
    {
        while (!_stop.IsCancellationRequested)
        {
            TcpClient client;

            try
            {
                client = await _listener.AcceptTcpClientAsync(_stop.Token).ConfigureAwait(false);
            }
            catch (Exception)
            {
                return;
            }

            if (!_slots.Wait(0))
            {
                client.Dispose();
                continue;
            }

            _ = Task.Run(async () =>
            {
                try
                {
                    await HandleAsync(client).ConfigureAwait(false);
                }
                finally
                {
                    _slots.Release();
                }
            });
        }
    }

    private async Task HandleAsync(TcpClient client)
    {
        using (client)
        {
            try
            {
                client.NoDelay = true;
                var stream = client.GetStream();
                var request = await ReadHeaderAsync(stream).ConfigureAwait(false);

                if (request is null)
                {
                    return;
                }

                var (method, path, range) = request.Value;

                if (!_files.TryGetValue(path, out var file) || !File.Exists(file.Path))
                {
                    await WriteStatusAsync(stream, 404, "Not Found").ConfigureAwait(false);
                    return;
                }

                if (method is not ("GET" or "HEAD"))
                {
                    await WriteStatusAsync(stream, 405, "Method Not Allowed").ConfigureAwait(false);
                    return;
                }

                Interlocked.Increment(ref _requests);

                await using var content = new FileStream(
                    file.Path, FileMode.Open, FileAccess.Read, FileShare.Read, 64 * 1024, useAsync: true);

                var total = content.Length;
                var (start, end, partial) = ParseRange(range, total);

                if (start < 0)
                {
                    var refused = $"HTTP/1.1 416 Range Not Satisfiable\r\nContent-Range: bytes */{total.ToString(CultureInfo.InvariantCulture)}\r\n" +
                                  "Content-Length: 0\r\nConnection: close\r\n\r\n";
                    await stream.WriteAsync(Encoding.ASCII.GetBytes(refused), _stop.Token).ConfigureAwait(false);
                    return;
                }

                var length = end - start + 1;
                var header = new StringBuilder()
                    .Append(partial ? "HTTP/1.1 206 Partial Content\r\n" : "HTTP/1.1 200 OK\r\n")
                    .Append("Content-Type: ").Append(file.ContentType).Append("\r\n")
                    .Append("Content-Length: ").Append(length.ToString(CultureInfo.InvariantCulture)).Append("\r\n")
                    .Append("Accept-Ranges: bytes\r\n");

                if (partial)
                {
                    header.Append("Content-Range: bytes ")
                          .Append(start.ToString(CultureInfo.InvariantCulture)).Append('-')
                          .Append(end.ToString(CultureInfo.InvariantCulture)).Append('/')
                          .Append(total.ToString(CultureInfo.InvariantCulture)).Append("\r\n");
                }

                header.Append("Cache-Control: no-store\r\nConnection: close\r\n\r\n");
                await stream.WriteAsync(Encoding.ASCII.GetBytes(header.ToString()), _stop.Token).ConfigureAwait(false);

                if (method == "GET" && length > 0)
                {
                    content.Seek(start, SeekOrigin.Begin);
                    await CopyAsync(content, stream, length, _stop.Token).ConfigureAwait(false);
                    await stream.FlushAsync(_stop.Token).ConfigureAwait(false);
                }
            }
            catch (Exception)
            {
                // Connexion coupée par l'enceinte (elle avance ou change de piste) : rien à faire.
            }
        }
    }

    private static async Task CopyAsync(Stream from, Stream to, long length, CancellationToken ct)
    {
        var buffer = new byte[64 * 1024];
        var left = length;

        while (left > 0)
        {
            var read = await from.ReadAsync(buffer.AsMemory(0, (int)Math.Min(buffer.Length, left)), ct).ConfigureAwait(false);

            if (read == 0)
            {
                return;
            }

            await to.WriteAsync(buffer.AsMemory(0, read), ct).ConfigureAwait(false);
            left -= read;
        }
    }

    /// <summary>Lit la ligne de requête et les en-têtes. Null quand ce n'est pas une requête HTTP lisible.</summary>
    private static async Task<(string Method, string Path, string? Range)?> ReadHeaderAsync(NetworkStream stream)
    {
        using var timeout = new CancellationTokenSource(HeaderTimeout);
        var buffer = new byte[MaxHeaderBytes];
        var filled = 0;

        while (filled < buffer.Length)
        {
            var read = await stream.ReadAsync(buffer.AsMemory(filled), timeout.Token).ConfigureAwait(false);

            if (read == 0)
            {
                return null;
            }

            filled += read;

            var text = Encoding.ASCII.GetString(buffer, 0, filled);
            var end = text.IndexOf("\r\n\r\n", StringComparison.Ordinal);

            if (end < 0)
            {
                continue;
            }

            var lines = text[..end].Split("\r\n");
            var parts = lines[0].Split(' ');

            if (parts.Length < 2)
            {
                return null;
            }

            string? range = null;

            foreach (var line in lines.Skip(1))
            {
                var colon = line.IndexOf(':');

                if (colon > 0 && line[..colon].Trim().Equals("Range", StringComparison.OrdinalIgnoreCase))
                {
                    range = line[(colon + 1)..].Trim();
                }
            }

            var path = parts[1];
            var query = path.IndexOf('?');

            return (parts[0].ToUpperInvariant(), query >= 0 ? path[..query] : path, range);
        }

        return null;
    }

    /// <summary>
    /// Une seule plage « bytes=a-b », « bytes=a- » ou « bytes=-n ». Sans plage, ou
    /// avec une forme non prise en charge, tout le fichier. Début négatif : plage
    /// impossible (416).
    /// </summary>
    internal static (long Start, long End, bool Partial) ParseRange(string? range, long length)
    {
        if (length == 0)
        {
            return (0, -1, false);
        }

        if (string.IsNullOrWhiteSpace(range) ||
            !range.StartsWith("bytes=", StringComparison.OrdinalIgnoreCase) ||
            range.Contains(','))
        {
            return (0, length - 1, false);
        }

        var spec = range[6..].Trim();
        var dash = spec.IndexOf('-');

        if (dash < 0)
        {
            return (0, length - 1, false);
        }

        var first = spec[..dash].Trim();
        var last = spec[(dash + 1)..].Trim();

        if (first.Length == 0)
        {
            if (!long.TryParse(last, NumberStyles.None, CultureInfo.InvariantCulture, out var suffix) || suffix <= 0)
            {
                return (0, length - 1, false);
            }

            return (Math.Max(0, length - suffix), length - 1, true);
        }

        if (!long.TryParse(first, NumberStyles.None, CultureInfo.InvariantCulture, out var start))
        {
            return (0, length - 1, false);
        }

        if (start >= length)
        {
            return (-1, -1, true);
        }

        var end = length - 1;

        if (last.Length > 0 && long.TryParse(last, NumberStyles.None, CultureInfo.InvariantCulture, out var to))
        {
            end = Math.Min(to, length - 1);
        }

        return end < start ? (-1, -1, true) : (start, end, true);
    }

    private static Task WriteStatusAsync(NetworkStream stream, int code, string reason)
        => stream.WriteAsync(Encoding.ASCII.GetBytes(
            $"HTTP/1.1 {code} {reason}\r\nContent-Length: 0\r\nConnection: close\r\n\r\n")).AsTask();

    private sealed record SharedFile(string Path, string ContentType);
}
