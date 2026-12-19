namespace SoundRebornRemote.App.Services;

/// <summary>
/// Les réglages du mode « écran » : après combien de minutes sans toucher l'écran
/// passe au noir, combien de secondes la molette de volume agrandie (et la croix
/// qui ferme) restent affichées, l'alignement des titres et des boutons, l'heure
/// et le nom de l'enceinte. Réglages du téléphone, les mêmes pour toutes les enceintes.
/// </summary>
public static class ScreenModeSettings
{
    private const string SleepKey = "screen_mode_sleep_minutes";
    private const string VolumeKey = "screen_mode_volume_seconds";

    public const int MinimumMinutes = 1;

    public const int MaximumMinutes = 15;

    /// <summary>Tant que l'utilisateur n'a rien choisi.</summary>
    public const int DefaultMinutes = 5;

    public const int MinimumSeconds = 3;

    public const int MaximumSeconds = 30;

    /// <summary>Tant que l'utilisateur n'a rien choisi.</summary>
    public const int DefaultSeconds = 5;

    /// <summary>Minutes sans toucher avant l'écran noir, toujours entre 1 et 15.</summary>
    public static int SleepMinutes
    {
        get => ClampMinutes(Preferences.Default.Get(SleepKey, DefaultMinutes));
        set => Preferences.Default.Set(SleepKey, ClampMinutes(value));
    }

    /// <summary>Secondes sans toucher avant que la molette agrandie se réduise, toujours entre 3 et 30.</summary>
    public static int VolumeSeconds
    {
        get => ClampSeconds(Preferences.Default.Get(VolumeKey, DefaultSeconds));
        set => Preferences.Default.Set(VolumeKey, ClampSeconds(value));
    }

    public static int ClampMinutes(int minutes) => Math.Clamp(minutes, MinimumMinutes, MaximumMinutes);

    public static int ClampSeconds(int seconds) => Math.Clamp(seconds, MinimumSeconds, MaximumSeconds);

    // ------------------------------------------------------------ Affichage

    private const string AlignmentKey = "screen_mode_alignment";
    private const string ClockKey = "screen_mode_show_clock";
    private const string SpeakerKey = "screen_mode_show_speaker";

    /// <summary>Alignement des titres et des boutons, en paysage.</summary>
    public const string AlignLeft = "left";

    public const string AlignCenter = "center";

    public const string AlignRight = "right";

    /// <summary>
    /// Alignement des titres et des boutons à droite de la pochette, en paysage :
    /// <see cref="AlignLeft"/>, <see cref="AlignCenter"/> (au départ) ou
    /// <see cref="AlignRight"/>. Une valeur inconnue vaut le centre.
    /// </summary>
    public static string Alignment
    {
        get => NormalizeAlignment(Preferences.Default.Get(AlignmentKey, AlignCenter));
        set => Preferences.Default.Set(AlignmentKey, NormalizeAlignment(value));
    }

    /// <summary>L'heure en haut à gauche (affichée au départ).</summary>
    public static bool ShowClock
    {
        get => Preferences.Default.Get(ClockKey, true);
        set => Preferences.Default.Set(ClockKey, value);
    }

    /// <summary>Le nom de l'enceinte en haut à droite (affiché au départ).</summary>
    public static bool ShowSpeaker
    {
        get => Preferences.Default.Get(SpeakerKey, true);
        set => Preferences.Default.Set(SpeakerKey, value);
    }

    public static string NormalizeAlignment(string? value) => value switch
    {
        AlignLeft => AlignLeft,
        AlignRight => AlignRight,
        _ => AlignCenter,
    };
}
