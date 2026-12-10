using SoundReborn.Core.Models;

namespace SoundRebornRemote.App.Services;

/// <summary>
/// Les ambiances gardées dans le téléphone (préférences, en JSON). Les raccourcis
/// de l'icône suivent la liste : <see cref="Changed"/> les fait republier.
/// </summary>
public static class SceneStore
{
    public const string Key = "scenes";

    /// <summary>Levé après chaque enregistrement de la liste.</summary>
    public static event EventHandler? Changed;

    public static List<Scene> Load()
    {
        try
        {
            return SceneList.Parse(Preferences.Default.Get(Key, string.Empty));
        }
        catch (Exception)
        {
            return new List<Scene>();
        }
    }

    /// <summary>Enregistre la liste. Faux quand le téléphone a refusé.</summary>
    /// <param name="sender">Qui enregistre : il ne relit pas sa propre liste à l'événement.</param>
    public static bool Save(IEnumerable<Scene> scenes, object? sender = null)
    {
        try
        {
            Preferences.Default.Set(Key, SceneList.Serialize(scenes));
        }
        catch (Exception)
        {
            return false;
        }

        try
        {
            Changed?.Invoke(sender, EventArgs.Empty);
        }
        catch (Exception)
        {
            // Raccourcis non republiés : la liste, elle, est enregistrée.
        }

        return true;
    }
}
