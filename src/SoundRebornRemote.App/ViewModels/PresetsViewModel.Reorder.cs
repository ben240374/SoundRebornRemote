using System.ComponentModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SoundReborn.Core;
using SoundRebornRemote.App.Services;

namespace SoundRebornRemote.App.ViewModels;

/// <summary>Une tuile, pendant le rangement des touches.</summary>
public sealed partial class PresetTile
{
    /// <summary>Le rangement est en cours : ◀ ▶ remplacent l'écoute, ✎ et ✕.</summary>
    [ObservableProperty]
    private bool _isReordering;

    /// <summary>◀ : la touche peut prendre la place de celle d'avant.</summary>
    [ObservableProperty]
    private bool _canMoveBack;

    /// <summary>▶ : la touche peut prendre la place de celle d'après.</summary>
    [ObservableProperty]
    private bool _canMoveForward;

    /// <summary>La touche suit le doigt (appui long, puis glisser).</summary>
    [ObservableProperty]
    private bool _isDragged;

    /// <summary>Le doigt est au-dessus de cette touche : lâchée ici, les deux s'échangent.</summary>
    [ObservableProperty]
    private bool _isDropTarget;

    /// <summary>Appui long puis glisser : une touche du magasin de l'agent, à tout moment.</summary>
    [ObservableProperty]
    private bool _canDrag;

    /// <summary>Une touche peut recevoir celle qu'on glisse (pas une touche de l'enceinte seule).</summary>
    [ObservableProperty]
    private bool _canDrop;

    /// <summary>
    /// Pendant un glisser, ce que la touche portera une fois lâchée : « Bel RTL
    /// ici » sur la touche visée, « Classic 21 ici » (ou « Touche vide ») sur
    /// celle de départ. Vide hors glisser.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(ShowDropHint))]
    private string _dropHint = "";

    public bool ShowDropHint => DropHint.Length > 0;

    /// <summary>
    /// Une touche que seul le firmware connaît : absente du magasin de l'agent,
    /// il ne peut ni la déplacer ni mettre une autre touche à sa place.
    /// </summary>
    public bool IsBoxOnly => !IsEmpty && !CanEdit;
}

/// <summary>
/// Ranger les touches : une touche prend la place d'une autre, dans sa rangée
/// (1 à 6, ou 7 à 12). Un appui long puis un glisser sur une autre touche les
/// échange, à tout moment, chaque tuile disant ce qu'elle portera une fois la
/// touche lâchée ; « Ranger les touches » ajoute ◀ et ▶, qui déplacent d'une
/// place. Chaque déplacement part tout de suite vers l'agent
/// (<see cref="PresetReorder"/>), puis les touches sont relues.
/// </summary>
public sealed partial class PresetsViewModel
{
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(ShowKeysReorder))]
    private bool _isReorderingKeys;

    /// <summary>
    /// Il y a de quoi ranger : la grille est montrée, l'agent sait modifier les
    /// touches (1.8.0+), et au moins une touche est dans son magasin.
    /// </summary>
    public bool CanReorderKeys => ShowKeys && Device?.CanEditPresets == true && Presets.Any(t => t.CanEdit);

    /// <summary>Le bouton « Ranger les touches » (hors rangement).</summary>
    public bool ShowKeysReorder => CanReorderKeys && !IsReorderingKeys;

    private PresetTile? _draggedKey;

    /// <summary>Branché une fois, à la construction : les flèches suivent ce que portent les touches.</summary>
    private void HookKeyReorder()
    {
        foreach (var tile in Presets)
        {
            tile.PropertyChanged += OnTileChanged;
        }

        PropertyChanged += (_, e) =>
        {
            if (e.PropertyName is nameof(ShowKeys) or nameof(IsBusy))
            {
                UpdateKeyMoves();
            }
        };
    }

    private void OnTileChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName is nameof(PresetTile.CanEdit) or nameof(PresetTile.IsEmpty) or nameof(PresetTile.Slot))
        {
            UpdateKeyMoves();
        }
    }

    partial void OnIsReorderingKeysChanged(bool value)
    {
        if (value && _previewing is PresetTile)
        {
            StopPreview();
        }

        EndKeyDrag();
        UpdateKeyMoves();
    }

    [RelayCommand]
    private void ToggleKeysReorder() => IsReorderingKeys = !IsReorderingKeys && CanReorderKeys;

    /// <summary>Recalcule les flèches de chaque tuile, et quitte le rangement quand il n'a plus lieu d'être.</summary>
    private void UpdateKeyMoves()
    {
        // Liste « Local » ou « ★ STR » ouverte, ou agent qui ne sait plus modifier
        // les touches : on sort. Un changement de rangée, lui, ne fait pas sortir
        // (les tuiles se vident un instant le temps de la relecture).
        if (IsReorderingKeys && (!ShowKeys || Device?.CanEditPresets != true))
        {
            IsReorderingKeys = false;
            return;
        }

        var on = IsReorderingKeys;
        var editable = ShowKeys && Device?.CanEditPresets == true;

        for (var index = 0; index < Presets.Count; index++)
        {
            var tile = Presets[index];
            tile.IsReordering = on;
            tile.CanDrag = editable && !IsBusy && tile.CanEdit;
            tile.CanDrop = editable && !IsBusy && !tile.IsBoxOnly;
            tile.CanMoveBack = on && !IsBusy && tile.CanEdit && index > 0 && !Presets[index - 1].IsBoxOnly;
            tile.CanMoveForward = on && !IsBusy && tile.CanEdit && index < Presets.Count - 1 && !Presets[index + 1].IsBoxOnly;
        }

        OnPropertyChanged(nameof(CanReorderKeys));
        OnPropertyChanged(nameof(ShowKeysReorder));
    }

    [RelayCommand]
    private Task MoveKeyBackAsync(PresetTile? tile) => MoveKeyByAsync(tile, -1);

    [RelayCommand]
    private Task MoveKeyForwardAsync(PresetTile? tile) => MoveKeyByAsync(tile, +1);

    private Task MoveKeyByAsync(PresetTile? tile, int step)
    {
        if (tile is null)
        {
            return Task.CompletedTask;
        }

        var index = Presets.IndexOf(tile) + step;
        return index >= 0 && index < Presets.Count ? MoveKeyAsync(tile, Presets[index]) : Task.CompletedTask;
    }

    [RelayCommand]
    private void KeyDragStart(PresetTile? tile)
    {
        EndKeyDrag();

        if (tile is not { CanDrag: true })
        {
            return;
        }

        _draggedKey = tile;
        tile.IsDragged = true;
    }

    /// <summary>
    /// Le doigt passe sur une touche : elle s'allume et dit « Bel RTL ici » ; la
    /// touche de départ dit ce qu'elle recevra en échange.
    /// </summary>
    [RelayCommand]
    private void KeyDragOver(PresetTile? target)
    {
        var dragged = _draggedKey;
        var valid = dragged is not null && target is { CanDrop: true } && !ReferenceEquals(target, dragged);

        foreach (var tile in Presets)
        {
            var isTarget = valid && ReferenceEquals(tile, target);
            tile.IsDropTarget = isTarget;
            tile.DropHint = isTarget ? Localization.Get("L_KeyDropHere", dragged!.Name) : "";
        }

        if (valid)
        {
            dragged!.DropHint = target!.IsEmpty
                ? Localization.Get("L_KeyDropEmpty")
                : Localization.Get("L_KeyDropHere", target.Name);
        }
    }

    [RelayCommand]
    private void KeyDragLeave(PresetTile? target)
    {
        if (target is null || !target.IsDropTarget)
        {
            return;
        }

        target.IsDropTarget = false;
        target.DropHint = "";

        if (_draggedKey is not null)
        {
            _draggedKey.DropHint = "";
        }
    }

    /// <summary>Lâchée sur une autre touche : les deux s'échangent.</summary>
    [RelayCommand]
    private async Task KeyDropOnAsync(PresetTile? target)
    {
        var dragged = _draggedKey;
        EndKeyDrag();

        if (dragged is null || target is null || ReferenceEquals(dragged, target))
        {
            return;
        }

        await MoveKeyAsync(dragged, target).ConfigureAwait(true);
    }

    [RelayCommand]
    private void EndKeyDrag()
    {
        if (_draggedKey is not null)
        {
            _draggedKey.IsDragged = false;
            _draggedKey = null;
        }

        foreach (var tile in Presets)
        {
            tile.IsDropTarget = false;
            tile.DropHint = "";
        }
    }

    /// <summary>
    /// La touche <paramref name="tile"/> prend la place de <paramref name="target"/>
    /// (échange, ou passage sur une touche vide), puis les touches sont relues.
    /// </summary>
    private async Task MoveKeyAsync(PresetTile tile, PresetTile target)
    {
        if (IsBusy || !tile.CanEdit || Device is not { CanEditPresets: true, Str: { } str })
        {
            return;
        }

        var from = tile.Slot;
        var to = target.Slot;

        if (target.IsBoxOnly)
        {
            IsError = true;
            StatusMessage = Localization.Get("S_KeyMoveBoxOnly", PresetKeys.Label(to));
            return;
        }

        IsBusy = true;
        string? message = null;
        var failed = false;

        try
        {
            message = await PresetReorder.SwapAsync(str, from, to).ConfigureAwait(true) switch
            {
                KeyMoveOutcome.Swapped => Localization.Get("S_KeysSwapped", PresetKeys.Label(from), PresetKeys.Label(to)),
                KeyMoveOutcome.Moved => Localization.Get("S_KeyMoved", PresetKeys.Label(from), PresetKeys.Label(to)),
                _ => Localization.Get("S_KeyGone", PresetKeys.Label(from)),
            };
        }
        catch (PresetMoveException ex)
        {
            failed = true;
            message = ex.Restored
                ? ReorderRefusal(ex.InnerException ?? ex)
                : Localization.Get("S_KeyMoveLost", PresetKeys.Label(ex.Slot));
        }
        catch (Exception ex)
        {
            failed = true;
            message = ReorderRefusal(ex);
        }

        IsBusy = false;
        await RefreshAsync().ConfigureAwait(true);

        IsError = failed;
        StatusMessage = message;
    }

    /// <summary>Un agent sans écriture d'un jeu de touches (404) : le dire ; le reste, tel quel.</summary>
    private static string ReorderRefusal(Exception ex)
        => ex is SpeakerException { StatusCode: System.Net.HttpStatusCode.NotFound or System.Net.HttpStatusCode.MethodNotAllowed }
            ? Localization.Get("S_KeysReorderNeedsAgent")
            : ErrorText(ex);
}
