using Android.Graphics;
using SoundRebornRemote.App.Services;

namespace SoundRebornRemote.App;

/// <summary>
/// La vignette de la notification et du widget : la première image de la chaîne
/// de candidats (« a|b|c ») que le cache de l'application sait obtenir, réduite
/// pour rester légère (une notification et un widget voyagent entre processus).
/// </summary>
internal static class RemoteArt
{
    /// <summary>Côté maximal, en pixels : assez pour un grand écran, sans dépasser les limites d'Android.</summary>
    private const int MaxSide = 384;

    private static readonly ArtworkCache Cache = new();
    private static readonly object Gate = new();
    private static string _lastKey = "";
    private static Bitmap? _lastBitmap;

    /// <summary>L'image, ou null quand aucune n'a pu être obtenue. Jamais d'exception.</summary>
    public static async Task<Bitmap?> LoadAsync(string? art, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(art))
        {
            return null;
        }

        lock (Gate)
        {
            if (string.Equals(art, _lastKey, StringComparison.Ordinal) && _lastBitmap is { IsRecycled: false } same)
            {
                return same;
            }
        }

        foreach (var candidate in ArtworkCache.SplitCandidates(art))
        {
            try
            {
                var path = await Cache.GetLocalPathAsync(candidate, ct, background: true).ConfigureAwait(false);

                if (path is null || Decode(path) is not { } bitmap)
                {
                    continue;
                }

                lock (Gate)
                {
                    _lastKey = art;
                    _lastBitmap = bitmap;
                }

                return bitmap;
            }
            catch (Exception) when (!ct.IsCancellationRequested)
            {
                // Candidat suivant.
            }
        }

        return null;
    }

    /// <summary>Décode en sous-échantillonnant : une pochette de 1500 px n'a rien à faire dans un widget.</summary>
    private static Bitmap? Decode(string path)
    {
        try
        {
            var bounds = new BitmapFactory.Options { InJustDecodeBounds = true };
            BitmapFactory.DecodeFile(path, bounds);

            if (bounds.OutWidth <= 0 || bounds.OutHeight <= 0)
            {
                return null;
            }

            var sample = 1;

            while (bounds.OutWidth / (sample * 2) >= MaxSide && bounds.OutHeight / (sample * 2) >= MaxSide)
            {
                sample *= 2;
            }

            return BitmapFactory.DecodeFile(path, new BitmapFactory.Options { InSampleSize = sample });
        }
        catch (Exception)
        {
            return null;
        }
    }
}
