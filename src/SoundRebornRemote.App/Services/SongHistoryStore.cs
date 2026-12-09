using SoundReborn.Core.Models;

namespace SoundRebornRemote.App.Services;

/// <summary>
/// L'historique des morceaux, rangé dans les préférences. L'onglet Lecture et la
/// notification de lecture (application fermée) y écrivent tous deux : chaque
/// ajout relit la liste enregistrée avant d'écrire, pour ne rien perdre de ce
/// que l'autre a noté entre-temps.
/// </summary>
public static class SongHistoryStore
{
    private const string StorageKey = "song_history";

    private static readonly object Gate = new();

    public static List<HeardSong> Load()
    {
        lock (Gate)
        {
            try
            {
                return SongHistory.Parse(Preferences.Default.Get(StorageKey, ""));
            }
            catch (Exception)
            {
                return new List<HeardSong>();
            }
        }
    }

    public static void Save(IEnumerable<HeardSong> songs)
    {
        lock (Gate)
        {
            try
            {
                Preferences.Default.Set(StorageKey, SongHistory.Serialize(songs));
            }
            catch (Exception)
            {
                // Préférences indisponibles : la liste vit le temps de la session.
            }
        }
    }

    /// <summary>
    /// Ajoute le morceau à la liste enregistrée. Rend la liste à jour quand il a
    /// été ajouté, null sinon (déjà vu, ou sans artiste).
    /// </summary>
    public static List<HeardSong>? Add(RadioSong? song, string? station, string? art, DateTimeOffset now)
    {
        lock (Gate)
        {
            var songs = Load();

            if (!SongHistory.TryAdd(songs, song, station, art, now))
            {
                return null;
            }

            Save(songs);
            return songs;
        }
    }
}
