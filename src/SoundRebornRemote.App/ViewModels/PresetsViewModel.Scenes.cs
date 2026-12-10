namespace SoundRebornRemote.App.ViewModels;

/// <summary>Ce que les ambiances demandent à l'onglet Présélections : le nom d'une touche.</summary>
public sealed partial class PresetsViewModel
{
    /// <summary>
    /// Le nom de la touche <paramref name="slot"/> de l'enceinte <paramref name="host"/>,
    /// tel que la dernière lecture l'a vu ; vide pour une autre enceinte ou une touche vide.
    /// </summary>
    public string KeyNameFor(string? host, int slot)
    {
        if (!SameHost(_snapshotHost, host))
        {
            return "";
        }

        if (_lastStore.TryGetValue(slot, out var stored) && !string.IsNullOrWhiteSpace(stored.Name))
        {
            return stored.Name.Trim();
        }

        return _lastHardware.TryGetValue(slot, out var hardware) && !hardware.IsEmpty ? hardware.Name : "";
    }

    /// <summary>Vrai quand l'enceinte <paramref name="host"/> a la seconde rangée (touches 7 à 12).</summary>
    public bool HasSecondRowFor(string? host) => SameHost(_snapshotHost, host) && HasSecondRow;
}
