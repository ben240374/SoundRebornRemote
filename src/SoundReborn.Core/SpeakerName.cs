using System.Text;

namespace SoundReborn.Core;

/// <summary>
/// La règle des noms qu'on écrit sur une enceinte, la même que l'agent STR
/// (speakername.Sanitise). Le lecteur UPnP du firmware (port 8091) recopie le nom
/// sans l'échapper dans sa description : avec « &amp; », « &lt; » ou « &gt; », il ne
/// redémarre plus, et Spotify comme la bibliothèque musicale se taisent sur cette
/// enceinte alors que la radio marche encore.
/// </summary>
public static class SpeakerName
{
    /// <summary>
    /// « &amp; » devient « + », « &lt; » et « &gt; » sont retirés, les caractères de
    /// contrôle aussi, les blancs autour sont ôtés. Un nom déjà sûr revient tel quel.
    /// </summary>
    public static string Sanitise(string? name)
    {
        if (string.IsNullOrEmpty(name))
        {
            return "";
        }

        var builder = new StringBuilder(name.Length);

        foreach (var c in name)
        {
            if (c == '&')
            {
                builder.Append('+');
            }
            else if (c is '<' or '>' || char.IsControl(c))
            {
                // retiré
            }
            else
            {
                builder.Append(c);
            }
        }

        return builder.ToString().Trim();
    }

    /// <summary>Vrai quand le nom porte un caractère que le firmware ne supporte pas.</summary>
    public static bool IsUnsafe(string? name)
        => !string.IsNullOrEmpty(name) && name.Any(c => c is '&' or '<' or '>' || char.IsControl(c));
}
