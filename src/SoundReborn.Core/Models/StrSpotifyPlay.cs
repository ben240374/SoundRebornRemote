using System.Text.Json;
using System.Text.Json.Serialization;

namespace SoundReborn.Core.Models;

/// <summary>Corps de POST /api/spotify/play (agent 1.15.0).</summary>
public sealed class StrSpotifyPlayRequest
{
    [JsonPropertyName("uri")] public string Uri { get; set; } = "";

    /// <summary>Démarrer sur un morceau au hasard, aléatoire allumé. Sinon, la playlist reprend où elle s'était arrêtée.</summary>
    [JsonPropertyName("shuffle")] public bool? Shuffle { get; set; }

    /// <summary>Jouer la playlist en boucle.</summary>
    [JsonPropertyName("repeat")] public bool? Repeat { get; set; }

    /// <summary>Le nom affiché par l'enceinte ; sans lui, l'agent va le chercher.</summary>
    [JsonPropertyName("name")] public string? Name { get; set; }

    [JsonPropertyName("art")] public string? Art { get; set; }
}

/// <summary>
/// Ce que dit GET /api/spotify/play du dernier lancement : « starting » (le moteur
/// charge encore), « started », « superseded » (autre chose a été lancé entre-temps),
/// « failed » avec un code, ou « none » avant le premier.
/// </summary>
public sealed class StrSpotifyPlayState
{
    public const string Starting = "starting";
    public const string Started = "started";
    public const string Superseded = "superseded";
    public const string Failed = "failed";
    public const string None = "none";

    public string State { get; init; } = None;

    /// <summary>Pour « failed » : spotify-not-logged-in, spotify-not-reachable, spotify-account-refused…</summary>
    public string Code { get; init; } = "";

    public string Uri { get; init; } = "";

    public bool HasFailed => State == Failed;

    public static StrSpotifyPlayState Parse(string? json)
    {
        if (string.IsNullOrWhiteSpace(json))
        {
            return new StrSpotifyPlayState();
        }

        try
        {
            using var document = JsonDocument.Parse(json);
            var root = document.RootElement;

            if (root.ValueKind != JsonValueKind.Object)
            {
                return new StrSpotifyPlayState();
            }

            var state = StreamingJson.Text(root, "state").ToLowerInvariant();

            return new StrSpotifyPlayState
            {
                State = state.Length == 0 ? None : state,
                Code = StreamingJson.Text(root, "code").ToLowerInvariant(),
                Uri = StreamingJson.Text(root, "uri"),
            };
        }
        catch (JsonException)
        {
            return new StrSpotifyPlayState();
        }
    }
}
