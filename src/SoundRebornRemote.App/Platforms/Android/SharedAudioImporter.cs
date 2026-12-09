using Android.Content;
using Android.Media;
using Android.Provider;
using SoundReborn.Core.Sharing;

namespace SoundRebornRemote.App;

/// <summary>
/// Les fichiers audio partagés vers l'application (« Partager → SoundReborn
/// Remote ») : copiés dans le cache de l'application, avec ce que disent leurs
/// étiquettes (titre, artiste, album, durée, pochette).
///
/// Une copie, parce que l'autorisation de lire un fichier partagé ne dure pas :
/// l'enceinte, elle, le lira au fil de l'écoute, parfois une heure plus tard.
/// Chaque nouveau partage remplace le précédent.
/// </summary>
internal static class SharedAudioImporter
{
    /// <summary>Au-delà, le reste du partage est laissé de côté.</summary>
    public const int MaxFiles = 100;

    private static string Folder => Path.Combine(FileSystem.CacheDirectory, "shared-audio");

    public static async Task<IReadOnlyList<SharedAudioFile>> ImportAsync(
        Context context,
        IReadOnlyList<Android.Net.Uri> uris,
        CancellationToken ct = default)
    {
        var files = new List<SharedAudioFile>();
        var resolver = context.ContentResolver;

        if (resolver is null || uris.Count == 0)
        {
            return files;
        }

        PrepareFolder();

        for (var index = 0; index < uris.Count && index < MaxFiles; index++)
        {
            ct.ThrowIfCancellationRequested();

            try
            {
                if (await CopyAsync(resolver, uris[index], index, ct).ConfigureAwait(false) is { } file)
                {
                    files.Add(file);
                }
            }
            catch (Exception) when (!ct.IsCancellationRequested)
            {
                // Un fichier illisible n'empêche pas les autres de partir.
            }
        }

        return files;
    }

    /// <summary>Vide le dossier : le partage précédent n'est plus servi.</summary>
    private static void PrepareFolder()
    {
        try
        {
            if (Directory.Exists(Folder))
            {
                Directory.Delete(Folder, recursive: true);
            }
        }
        catch (Exception)
        {
            // Un fichier encore ouvert : il sera écrasé ou laissé, sans gêner.
        }

        Directory.CreateDirectory(Folder);
    }

    private static async Task<SharedAudioFile?> CopyAsync(ContentResolver resolver, Android.Net.Uri uri, int index, CancellationToken ct)
    {
        var name = DisplayName(resolver, uri);
        var mime = resolver.GetType(uri);
        var extension = SharedFileServer.SafeExtensionOf(Path.GetExtension(name ?? ""), mime);
        var path = Path.Combine(Folder, $"{index:D3}{extension}");

        await using (var input = resolver.OpenInputStream(uri))
        {
            if (input is null)
            {
                return null;
            }

            await using var output = File.Create(path);
            await input.CopyToAsync(output, 64 * 1024, ct).ConfigureAwait(false);
        }

        if (new FileInfo(path).Length == 0)
        {
            File.Delete(path);
            return null;
        }

        var (title, artist, album, duration, art) = ReadTags(path, index);

        return new SharedAudioFile
        {
            Path = path,
            Title = !string.IsNullOrWhiteSpace(title) ? title : Path.GetFileNameWithoutExtension(name ?? ""),
            Artist = artist,
            Album = album,
            DurationSec = duration,
            Mime = mime,
            ArtPath = art,
        };
    }

    /// <summary>Le nom du fichier tel que l'application qui partage le donne.</summary>
    private static string? DisplayName(ContentResolver resolver, Android.Net.Uri uri)
    {
        try
        {
            using var cursor = resolver.Query(uri, new[] { IOpenableColumns.DisplayName }, null, null, null);

            if (cursor is not null && cursor.MoveToFirst())
            {
                var column = cursor.GetColumnIndex(IOpenableColumns.DisplayName);
                return column >= 0 ? cursor.GetString(column) : null;
            }
        }
        catch (Exception)
        {
            // Pas de nom : l'extension viendra du type annoncé.
        }

        return uri.LastPathSegment;
    }

    /// <summary>Titre, artiste, album, durée (s) et pochette extraite, quand le fichier les porte.</summary>
    private static (string? Title, string? Artist, string? Album, int Duration, string? Art) ReadTags(string path, int index)
    {
        var retriever = new MediaMetadataRetriever();

        try
        {
            retriever.SetDataSource(path);

            var title = Clean(retriever.ExtractMetadata(MetadataKey.Title));
            var artist = Clean(retriever.ExtractMetadata(MetadataKey.Artist));
            var album = Clean(retriever.ExtractMetadata(MetadataKey.Album));
            var duration = int.TryParse(retriever.ExtractMetadata(MetadataKey.Duration), out var ms) && ms > 0 ? ms / 1000 : 0;

            string? art = null;
            var picture = retriever.GetEmbeddedPicture();

            if (picture is { Length: > 0 })
            {
                art = Path.Combine(Folder, $"{index:D3}-art{(IsPng(picture) ? ".png" : ".jpg")}");
                File.WriteAllBytes(art, picture);
            }

            return (title, artist, album, duration, art);
        }
        catch (Exception)
        {
            return (null, null, null, 0, null);
        }
        finally
        {
            try
            {
                retriever.Release();
            }
            catch (Exception)
            {
                // Déjà libéré.
            }
        }
    }

    private static string? Clean(string? text) => string.IsNullOrWhiteSpace(text) ? null : text.Trim();

    private static bool IsPng(byte[] bytes)
        => bytes.Length > 4 && bytes[0] == 0x89 && bytes[1] == 0x50 && bytes[2] == 0x4E && bytes[3] == 0x47;
}
