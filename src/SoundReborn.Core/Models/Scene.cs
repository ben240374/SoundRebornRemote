using System.Text.Json;
using System.Text.Json.Serialization;

namespace SoundReborn.Core.Models;

/// <summary>
/// Une ambiance : une situation d'écoute rappelée d'un seul appui. Quelles
/// enceintes (la première dirige le groupe), ce qui joue, le volume de chacune,
/// et deux options : les autres enceintes en veille, une minuterie de sommeil.
/// Elle est gardée dans le téléphone ; l'agent STR n'a pas d'endroit pour ça.
/// </summary>
public sealed class Scene
{
    [JsonPropertyName("id")] public string Id { get; set; } = "";

    [JsonPropertyName("name")] public string Name { get; set; } = "";

    /// <summary>Couleur de la pastille, de 0 à <see cref="SceneList.ColorCount"/> − 1.</summary>
    [JsonPropertyName("color")] public int Color { get; set; }

    /// <summary>Les enceintes ; la première est la principale (celle qui joue, les autres la suivent).</summary>
    [JsonPropertyName("speakers")] public List<SceneSpeaker> Speakers { get; set; } = new();

    [JsonPropertyName("play")] public ScenePlay Play { get; set; } = new();

    /// <summary>Les enceintes connues qui ne sont pas dans l'ambiance passent en veille.</summary>
    [JsonPropertyName("othersStandby")] public bool OthersStandby { get; set; }

    /// <summary>Minuterie de sommeil, en minutes ; 0 : aucune.</summary>
    [JsonPropertyName("sleep")] public int SleepMinutes { get; set; }

    [JsonIgnore] public SceneSpeaker? Main => Speakers.FirstOrDefault();
}

/// <summary>Une enceinte d'une ambiance, reconnue par son identifiant (l'adresse IP peut changer).</summary>
public sealed class SceneSpeaker
{
    [JsonPropertyName("deviceId")] public string DeviceId { get; set; } = "";

    /// <summary>La dernière adresse connue : seulement quand l'identifiant ne suffit pas.</summary>
    [JsonPropertyName("host")] public string Host { get; set; } = "";

    /// <summary>Le nom au moment de l'enregistrement, pour l'affichage.</summary>
    [JsonPropertyName("name")] public string Name { get; set; } = "";

    /// <summary>Volume de 0 à 100 ; null : le volume ne change pas.</summary>
    [JsonPropertyName("volume")] public int? Volume { get; set; }
}

/// <summary>Ce que joue une ambiance sur l'enceinte principale.</summary>
public sealed class ScenePlay
{
    /// <summary>Rien ne change : l'enceinte reprend ce qu'elle jouait.</summary>
    public const string Keep = "keep";

    /// <summary>Une touche de l'enceinte principale, 1 à 12.</summary>
    public const string Key = "key";

    /// <summary>Une station (Local, favori STR, ce qui jouait) : son adresse.</summary>
    public const string Station = "station";

    /// <summary>Une playlist, un album ou un artiste Spotify (agent 1.15.0).</summary>
    public const string Spotify = "spotify";

    /// <summary>Une entrée de l'historique de l'agent : un dossier de la bibliothèque, une piste.</summary>
    public const string Recent = "recent";

    [JsonPropertyName("kind")] public string Kind { get; set; } = Keep;

    [JsonPropertyName("slot")] public int Slot { get; set; }

    [JsonPropertyName("url")] public string? Url { get; set; }

    [JsonPropertyName("name")] public string? Name { get; set; }

    [JsonPropertyName("codec")] public string? Codec { get; set; }

    [JsonPropertyName("art")] public string? Art { get; set; }

    /// <summary>Pour <see cref="Spotify"/> : spotify:playlist:…, spotify:album:…, spotify:artist:….</summary>
    [JsonPropertyName("uri")] public string? Uri { get; set; }

    /// <summary>Pour <see cref="Recent"/> : l'entrée telle que l'agent l'a donnée.</summary>
    [JsonPropertyName("entry")] public RecentEntry? Entry { get; set; }

    /// <summary>Vrai quand ce qui est décrit peut être lancé (une touche, une adresse, une URI…).</summary>
    [JsonIgnore]
    public bool IsComplete => Kind switch
    {
        Keep => true,
        Key => Slot is >= 1 and <= 12,
        Station => !string.IsNullOrWhiteSpace(Url),
        Spotify => SpotifyLink.IsPlayableUri(Uri),
        Recent => Entry is { CanReplay: true },
        _ => false,
    };
}

/// <summary>La liste des ambiances, gardée en JSON dans le téléphone.</summary>
public static class SceneList
{
    /// <summary>Au plus huit : une carte qui reste lisible.</summary>
    public const int MaxCount = 8;

    /// <summary>Le nombre de couleurs proposées.</summary>
    public const int ColorCount = 8;

    /// <summary>Volumes acceptés.</summary>
    public const int MaxVolume = 100;

    /// <summary>
    /// Les valeurs par défaut ne s'écrivent pas : une entrée d'historique sans durée
    /// porte un JsonElement vide, qu'on ne saurait pas écrire, et un 0 se relit 0.
    /// </summary>
    private static readonly JsonSerializerOptions Options = new()
    {
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingDefault,
    };

    /// <summary>Lit la liste ; ce qui est illisible ou incomplet est laissé de côté, jamais une erreur.</summary>
    public static List<Scene> Parse(string? json)
    {
        if (string.IsNullOrWhiteSpace(json))
        {
            return new List<Scene>();
        }

        try
        {
            var scenes = JsonSerializer.Deserialize<List<Scene>>(json, Options) ?? new List<Scene>();
            return scenes.Where(IsUsable).Select(Normalize).Take(MaxCount).ToList();
        }
        catch (JsonException)
        {
            return new List<Scene>();
        }
    }

    public static string Serialize(IEnumerable<Scene> scenes)
        => JsonSerializer.Serialize(scenes.Take(MaxCount).ToList(), Options);

    /// <summary>Une copie complète (l'éditeur travaille sur une copie, jamais sur l'ambiance gardée).</summary>
    public static Scene Copy(Scene scene) => JsonSerializer.Deserialize<Scene>(JsonSerializer.Serialize(scene, Options), Options)!;

    private static bool IsUsable(Scene? scene)
        => scene is not null &&
           !string.IsNullOrWhiteSpace(scene.Name) &&
           scene.Speakers.Count > 0 &&
           scene.Speakers.All(s => !string.IsNullOrWhiteSpace(s.DeviceId) || !string.IsNullOrWhiteSpace(s.Host));

    private static Scene Normalize(Scene scene)
    {
        if (string.IsNullOrWhiteSpace(scene.Id))
        {
            scene.Id = Guid.NewGuid().ToString("N");
        }

        scene.Name = scene.Name.Trim();
        scene.Color = Math.Clamp(scene.Color, 0, ColorCount - 1);
        scene.SleepMinutes = Math.Clamp(scene.SleepMinutes, 0, 720);
        scene.Play ??= new ScenePlay();

        foreach (var speaker in scene.Speakers)
        {
            if (speaker.Volume is int volume)
            {
                speaker.Volume = Math.Clamp(volume, 0, MaxVolume);
            }
        }

        // Un contenu qui ne se lance plus (touche hors limites, adresse vide) : l'ambiance
        // garde ses enceintes et ses volumes, et reprend ce qui jouait.
        if (!scene.Play.IsComplete)
        {
            scene.Play = new ScenePlay();
        }

        return scene;
    }
}
