namespace SoundReborn.Core;

/// <summary>
/// La version minimale de l'agent STR que l'application accepte pour modifier
/// les groupes.
///
/// Avant la v1.4.0, un groupe formé sans « permanent » par-dessus un groupe
/// permanent écrasait ce dernier au lieu de le mettre de côté ; plusieurs règles
/// de l'application reposent sur ce comportement. Depuis l'application 1.8.2, le
/// seuil est la v1.8.0 : c'est la version pour laquelle l'application est écrite
/// et vérifiée (renommer et effacer une touche en font partie).
/// </summary>
public static class AgentRequirement
{
    /// <summary>1.8.0.</summary>
    public static Version Minimum { get; } = new(1, 8, 0);

    /// <summary>« 1.8.0 », pour les messages.</summary>
    public static string MinimumLabel => $"{Minimum.Major}.{Minimum.Minor}.{Minimum.Build}";

    /// <summary>
    /// La version de l'agent pour laquelle cette version de l'application est faite :
    /// en dessous, rien n'est bloqué (les fonctions plus récentes se cachent ou se
    /// refusent), mais l'onglet Lecture le signale et dit ce qui manque.
    /// </summary>
    public static Version Recommended { get; } = new(1, 15, 0);

    /// <summary>« 1.15.0 », pour les messages.</summary>
    public static string RecommendedLabel => $"{Recommended.Major}.{Recommended.Minor}.{Recommended.Build}";

    /// <summary>Deezer dans la maison, aléatoire et répétition de Spotify, durée d'un message : agent 1.10.0.</summary>
    public static Version Release110 { get; } = new(1, 10, 0);

    /// <summary>Batterie de la SoundTouch Portable : agent 1.10.2.</summary>
    public static Version PortableBattery { get; } = new(1, 10, 2);

    /// <summary>Copie des touches vers une autre enceinte (POST /api/box/preset-copy) : agent 1.6.5.</summary>
    public static Version PresetCopy { get; } = new(1, 6, 5);

    /// <summary>Montée progressive d'un réveil (champ « fadeIn ») : agent 1.13.0.</summary>
    public static Version AlarmFadeIn { get; } = new(1, 13, 0);

    /// <summary>
    /// Agent 1.15.0 : une annonce sur tout le groupe (« group »), Spotify lancé sans
    /// touche (POST /api/spotify/play), la sourdine du groupe (/api/box/zone/mute).
    /// Un agent plus ancien ignore « group » sans rien dire : on ne l'envoie qu'à
    /// partir de cette version.
    /// </summary>
    public static Version Release115 { get; } = new(1, 15, 0);

    /// <summary>Renommer une paire stéréo (POST /api/box/zone/stereo-name) : agent 1.16.0.</summary>
    public static Version StereoNames { get; } = new(1, 16, 0);

    /// <summary>« 1.16.0 », pour les messages.</summary>
    public static string StereoNamesLabel => $"{StereoNames.Major}.{StereoNames.Minor}.{StereoNames.Build}";

    /// <summary>
    /// Lit « v1.6.3 », « 1.6.3 », « 1.6.3-beta » ou « 1.6 ». Null quand le texte
    /// ne commence pas par au moins deux nombres séparés par un point : une version
    /// illisible n'est pas une version trop ancienne.
    /// </summary>
    public static Version? Parse(string? text)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            return null;
        }

        var value = text.Trim();

        if (value.StartsWith('v') || value.StartsWith('V'))
        {
            value = value[1..];
        }

        // On ne garde que la tête « chiffres et points » : un suffixe de
        // préversion ou de compilation ne change pas la version de l'agent.
        var length = 0;

        while (length < value.Length && (char.IsAsciiDigit(value[length]) || value[length] == '.'))
        {
            length++;
        }

        var parts = value[..length].Split('.', StringSplitOptions.RemoveEmptyEntries);

        if (parts.Length < 2)
        {
            return null;
        }

        var numbers = new int[3];

        for (var i = 0; i < 3 && i < parts.Length; i++)
        {
            if (!int.TryParse(parts[i], System.Globalization.NumberStyles.None,
                    System.Globalization.CultureInfo.InvariantCulture, out numbers[i]))
            {
                return null;
            }
        }

        return new Version(numbers[0], numbers[1], numbers[2]);
    }

    /// <summary>
    /// Vrai seulement pour une version LUE et inférieure au minimum. Une version
    /// inconnue ou illisible ne bloque rien.
    /// </summary>
    public static bool IsTooOld(string? version) => IsBelow(version, Minimum);

    /// <summary>
    /// Vrai seulement pour une version LUE et inférieure à <paramref name="minimum"/>.
    /// Une version inconnue ne bloque rien : l'agent dira lui-même s'il ne sait pas.
    /// </summary>
    public static bool IsBelow(string? version, Version minimum) => Parse(version) is { } read && read < minimum;

    /// <summary>
    /// Vrai seulement pour une version LUE et au moins égale à <paramref name="minimum"/>.
    /// Sert à proposer un réglage qu'un agent plus ancien ne connaîtrait pas.
    /// </summary>
    public static bool IsAtLeast(string? version, Version minimum) => Parse(version) is { } read && read >= minimum;
}
