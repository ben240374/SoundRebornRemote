namespace SoundRebornRemote.App.Services;

/// <summary>Ce que le mode « écran » fait d'un toucher, avant que l'interface ne le reçoive.</summary>
public interface IScreenTouch
{
    /// <summary>
    /// Un doigt se pose. Vrai : le geste entier s'arrête là — il a réveillé l'écran
    /// noir — et ne lance rien de ce qui se trouve dessous.
    /// </summary>
    bool TouchStarted();

    /// <summary>Le doigt se lève, ou le geste est annulé.</summary>
    void TouchEnded();
}

/// <summary>
/// Le lien entre l'activité Android et le mode « écran ». L'activité signale ici
/// chaque doigt posé et levé, avant l'interface ; la page du mode écran s'y
/// inscrit tant qu'elle est affichée.
/// </summary>
public static class ScreenWake
{
    /// <summary>La page du mode écran, tant qu'elle est affichée ; null sinon.</summary>
    public static IScreenTouch? Target { get; set; }

    /// <summary>Le mode écran est affiché : le balayage d'onglet ne doit rien changer derrière lui.</summary>
    public static bool IsActive => Target is not null;

    /// <summary>Un doigt se pose. Vrai : le geste entier est gardé par le mode écran.</summary>
    public static bool TouchStarted()
    {
        try
        {
            return Target?.TouchStarted() ?? false;
        }
        catch (Exception)
        {
            // Le mode écran ne doit jamais empêcher un toucher d'atteindre l'interface.
            return false;
        }
    }

    /// <summary>Le doigt se lève, ou le geste est annulé.</summary>
    public static void TouchEnded()
    {
        try
        {
            Target?.TouchEnded();
        }
        catch (Exception)
        {
            // Voir TouchStarted.
        }
    }
}
