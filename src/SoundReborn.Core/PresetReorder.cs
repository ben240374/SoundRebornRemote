using System.Text.Json.Nodes;

namespace SoundReborn.Core;

/// <summary>Ce qu'un rangement de touches a fait.</summary>
public enum KeyMoveOutcome
{
    /// <summary>La touche de départ était vide : rien à déplacer.</summary>
    NothingToMove,

    /// <summary>Deux touches garnies ont échangé leur place.</summary>
    Swapped,

    /// <summary>Une touche est passée sur une touche vide.</summary>
    Moved,
}

/// <summary>
/// Un déplacement vers une touche vide a échoué après que la touche de départ a
/// été vidée. <see cref="Restored"/> dit si elle a pu être remise.
/// </summary>
public sealed class PresetMoveException : Exception
{
    public PresetMoveException(int slot, bool restored, Exception inner)
        : base(restored
            ? $"Déplacement de la touche {slot} refusé ; la touche a été remise."
            : $"Déplacement de la touche {slot} refusé, et la touche n'a pas pu être remise.", inner)
    {
        Slot = slot;
        Restored = restored;
    }

    public int Slot { get; }

    public bool Restored { get; }
}

/// <summary>
/// Range les touches de l'enceinte dans le magasin de l'agent STR : une touche
/// prend la place d'une autre, dans la même rangée (1 à 6, ou 7 à 12).
///
/// Deux touches garnies s'échangent en UNE écriture (PUT /api/presets) : l'agent
/// vérifie « une station sur une seule touche » sur le résultat, un échange est
/// donc accepté, et rien n'est écrit si l'ensemble est refusé. Il recopie ensuite
/// les touches 1 à 6 sur l'enceinte, pour les touches physiques.
///
/// Vers une touche vide, la touche de départ doit d'abord être vidée (sinon la
/// même station serait sur deux touches) : si l'écriture suivante échoue, elle
/// est remise telle qu'elle était.
///
/// Chaque touche est renvoyée avec TOUS ses champs, lus juste avant (compte et
/// playlist Spotify, dossier de bibliothèque, logo) : seul son numéro change.
/// </summary>
public static class PresetReorder
{
    public const int PerRow = 6;

    public const int Total = 12;

    /// <summary>Deux touches de la même rangée.</summary>
    public static bool SameRow(int a, int b) => (a - 1) / PerRow == (b - 1) / PerRow;

    public static async Task<KeyMoveOutcome> SwapAsync(StrApiClient str, int from, int to, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(str);

        if (from is < 1 or > Total || to is < 1 or > Total || from == to || !SameRow(from, to))
        {
            throw new ArgumentOutOfRangeException(nameof(to), $"Touches {from} et {to} : même rangée, numéros différents.");
        }

        var store = await str.GetPresetsRawAsync(ct).ConfigureAwait(false);
        var moving = Find(store, from);

        if (moving is null)
        {
            return KeyMoveOutcome.NothingToMove;
        }

        var target = Find(store, to);

        if (target is not null)
        {
            await str.PutPresetsAsync(new JsonArray(OnSlot(moving, to), OnSlot(target, from)), ct).ConfigureAwait(false);
            return KeyMoveOutcome.Swapped;
        }

        await str.DeletePresetAsync(from, ct).ConfigureAwait(false);

        try
        {
            await str.PutPresetsAsync(new JsonArray(OnSlot(moving, to)), ct).ConfigureAwait(false);
            return KeyMoveOutcome.Moved;
        }
        catch (Exception ex) when (!ct.IsCancellationRequested)
        {
            var restored = false;

            try
            {
                await str.PutPresetsAsync(new JsonArray(OnSlot(moving, from)), CancellationToken.None).ConfigureAwait(false);
                restored = true;
            }
            catch (Exception)
            {
                // L'agent ne répond plus : l'appelant le dit, la touche est à refaire.
            }

            throw new PresetMoveException(from, restored, ex);
        }
    }

    /// <summary>La touche <paramref name="slot"/> du magasin, ou null quand elle est vide.</summary>
    private static JsonObject? Find(JsonArray store, int slot)
        => store.OfType<JsonObject>().FirstOrDefault(p =>
            p["slot"] is JsonValue value && value.TryGetValue<int>(out var number) && number == slot);

    /// <summary>Une copie complète de la touche, sous un autre numéro.</summary>
    private static JsonObject OnSlot(JsonObject preset, int slot)
    {
        var copy = (JsonObject)preset.DeepClone();
        copy["slot"] = slot;
        return copy;
    }
}
