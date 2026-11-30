using System.Globalization;
using System.Net;
using System.Net.Sockets;
using System.Text;

namespace SoundReborn.Core.Recording;

/// <summary>
/// Relais local pour l'écoute sur le téléphone : l'application ouvre elle-même le
/// flux de la station (comme pour un enregistrement) et le sert au lecteur
/// d'Android sur http://127.0.0.1, déjà propre :
///   – les renvois, les jetons de connexion et le TLS sont réglés par HttpClient ;
///   – le type est clair (audio/aac ou audio/mpeg) ;
///   – un flux AAC commence sur le début d'une trame ADTS. Le lecteur d'Android
///     reconnaît l'AAC à ses premiers octets : un flux qui démarre au milieu
///     d'une trame était refusé, une fois sur deux ou toujours selon la station.
///
/// Chaque requête du lecteur ouvre sa propre connexion vers la station. Rien n'est
/// gardé : les octets passent, puis tout est libéré à <see cref="Dispose"/>.
/// </summary>
public sealed class StreamRelay : IDisposable
{
    private const int MaxHeaderBytes = 8 * 1024;

    /// <summary>Au-delà, une connexion du lecteur est fermée aussitôt.</summary>
    private const int MaxConnections = 3;

    /// <summary>Octets examinés au plus pour trouver le début d'une trame AAC.</summary>
    internal const int AlignWindow = 64 * 1024;

    private static readonly TimeSpan HeaderTimeout = TimeSpan.FromSeconds(10);

    private readonly HttpClient _http;
    private readonly string _source;
    private readonly TcpListener _listener;
    private readonly CancellationTokenSource _stop = new();
    private readonly SemaphoreSlim _slots = new(MaxConnections, MaxConnections);
    private int _requests;

    private StreamRelay(HttpClient http, string source)
    {
        _http = http;
        _source = source;
        _listener = new TcpListener(IPAddress.Loopback, 0);
        _listener.Start();
        Port = ((IPEndPoint)_listener.LocalEndpoint).Port;
        _ = AcceptLoopAsync();
    }

    public int Port { get; }

    /// <summary>L'adresse à donner au lecteur.</summary>
    public string Url => $"http://127.0.0.1:{Port.ToString(CultureInfo.InvariantCulture)}/live";

    /// <summary>Nombre de requêtes reçues du lecteur.</summary>
    public int Requests => Volatile.Read(ref _requests);

    /// <summary>Démarre le relais sur un port libre de 127.0.0.1, pour le flux <paramref name="source"/>.</summary>
    public static StreamRelay Start(HttpClient http, string source)
    {
        ArgumentNullException.ThrowIfNull(http);
        ArgumentException.ThrowIfNullOrWhiteSpace(source);
        return new StreamRelay(http, source);
    }

    public void Dispose()
    {
        if (_stop.IsCancellationRequested)
        {
            return;
        }

        _stop.Cancel();

        try
        {
            _listener.Stop();
        }
        catch (Exception)
        {
            // Déjà fermé.
        }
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

            if (!await _slots.WaitAsync(0).ConfigureAwait(false))
            {
                client.Dispose();
                continue;
            }

            _ = ServeAsync(client);
        }
    }

    private async Task ServeAsync(TcpClient client)
    {
        try
        {
            using (client)
            {
                client.NoDelay = true;
                var network = client.GetStream();

                if (!await ReadRequestAsync(network).ConfigureAwait(false))
                {
                    return;
                }

                Interlocked.Increment(ref _requests);
                PreparedStream upstream;

                try
                {
                    upstream = await StreamPreparer.OpenAsync(_http, _source, _stop.Token).ConfigureAwait(false);
                }
                catch (Exception)
                {
                    await WriteAsync(network, "HTTP/1.1 502 Bad Gateway\r\nContent-Length: 0\r\nConnection: close\r\n\r\n").ConfigureAwait(false);
                    return;
                }

                using (upstream)
                {
                    var type = PlayerType(upstream.ContentType);
                    await WriteAsync(network,
                        $"HTTP/1.1 200 OK\r\nContent-Type: {type}\r\nCache-Control: no-cache\r\nConnection: close\r\n\r\n").ConfigureAwait(false);

                    var buffer = new byte[16 * 1024];

                    if (type == "audio/aac")
                    {
                        var start = await FillAsync(upstream.Body, buffer, AlignWindow).ConfigureAwait(false);
                        var head = start.Data;
                        var offset = FindAdtsStart(head, head.Length);
                        await network.WriteAsync(head.AsMemory(offset < 0 ? 0 : offset), _stop.Token).ConfigureAwait(false);
                    }

                    int read;

                    while ((read = await upstream.Body.ReadAsync(buffer, _stop.Token).ConfigureAwait(false)) > 0)
                    {
                        await network.WriteAsync(buffer.AsMemory(0, read), _stop.Token).ConfigureAwait(false);
                    }
                }
            }
        }
        catch (Exception)
        {
            // Lecteur parti, relais arrêté ou station coupée : la connexion se ferme.
        }
        finally
        {
            _slots.Release();
        }
    }

    /// <summary>Lit la requête du lecteur jusqu'à la ligne vide ; son contenu ne compte pas.</summary>
    private async Task<bool> ReadRequestAsync(NetworkStream network)
    {
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(_stop.Token);
        timeout.CancelAfter(HeaderTimeout);

        var buffer = new byte[1024];
        var seen = new List<byte>();

        while (seen.Count < MaxHeaderBytes)
        {
            var read = await network.ReadAsync(buffer, timeout.Token).ConfigureAwait(false);

            if (read == 0)
            {
                return false;
            }

            seen.AddRange(buffer.AsSpan(0, read).ToArray());

            if (EndsHeaders(seen))
            {
                return true;
            }
        }

        return false;
    }

    private static bool EndsHeaders(List<byte> data)
    {
        for (var i = 3; i < data.Count; i++)
        {
            if (data[i - 3] == '\r' && data[i - 2] == '\n' && data[i - 1] == '\r' && data[i] == '\n')
            {
                return true;
            }
        }

        return false;
    }

    private async Task WriteAsync(NetworkStream network, string text)
    {
        var bytes = Encoding.ASCII.GetBytes(text);
        await network.WriteAsync(bytes, _stop.Token).ConfigureAwait(false);
    }

    /// <summary>Lit jusqu'à <paramref name="want"/> octets, ou moins si le flux s'arrête.</summary>
    private async Task<(byte[] Data, bool Ended)> FillAsync(Stream body, byte[] buffer, int want)
    {
        var collected = new MemoryStream();

        while (collected.Length < want)
        {
            var read = await body.ReadAsync(buffer.AsMemory(0, (int)Math.Min(buffer.Length, want - collected.Length)), _stop.Token).ConfigureAwait(false);

            if (read == 0)
            {
                return (collected.ToArray(), true);
            }

            collected.Write(buffer, 0, read);

            // Dès qu'un début de trame confirmé est là, inutile d'attendre davantage.
            if (collected.Length >= 4096 && FindAdtsStart(collected.GetBuffer(), (int)collected.Length, confirmedOnly: true) >= 0)
            {
                break;
            }
        }

        return (collected.ToArray(), false);
    }

    /// <summary>Le type que le lecteur reconnaît : audio/aac pour toutes les variantes d'AAC, audio/mpeg pour le MP3.</summary>
    public static string PlayerType(string? contentType)
    {
        var type = (contentType ?? "").Split(';')[0].Trim().ToLowerInvariant();

        return type switch
        {
            "audio/aac" or "audio/aacp" or "audio/x-aac" or "audio/mp4a-latm" => "audio/aac",
            "audio/mpeg" or "audio/mp3" or "audio/x-mpeg" => "audio/mpeg",
            "" => "application/octet-stream",
            _ => type,
        };
    }

    /// <summary>
    /// Position du premier en-tête ADTS (synchro 0xFFF, couche 00, longueur
    /// plausible), confirmé de préférence par l'en-tête de la trame suivante.
    /// -1 quand il n'y en a pas.
    /// </summary>
    public static int FindAdtsStart(byte[] data, int count, bool confirmedOnly = false)
    {
        var candidate = -1;

        for (var i = 0; i + 7 <= count; i++)
        {
            if (!IsAdtsHeader(data, i, count, out var length))
            {
                continue;
            }

            var next = i + length;

            if (next + 7 <= count)
            {
                if (IsAdtsHeader(data, next, count, out _))
                {
                    return i;
                }

                continue;
            }

            // La trame suivante n'est pas encore là : un candidat, faute de mieux.
            if (candidate < 0)
            {
                candidate = i;
            }
        }

        return confirmedOnly ? -1 : candidate;
    }

    private static bool IsAdtsHeader(byte[] data, int i, int count, out int frameLength)
    {
        frameLength = 0;

        if (i + 7 > count || data[i] != 0xFF || (data[i + 1] & 0xF6) != 0xF0)
        {
            return false;
        }

        // Fréquence d'échantillonnage 15 : interdite.
        if (((data[i + 2] >> 2) & 0x0F) == 0x0F)
        {
            return false;
        }

        frameLength = ((data[i + 3] & 0x03) << 11) | (data[i + 4] << 3) | ((data[i + 5] & 0xE0) >> 5);
        return frameLength >= 7;
    }
}
