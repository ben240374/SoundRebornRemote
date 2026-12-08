using System.Collections.ObjectModel;
using System.Net;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SoundReborn.Core;
using SoundReborn.Core.Models;
using SoundRebornRemote.App.Services;

namespace SoundRebornRemote.App.ViewModels;

/// <summary>Un favori STR tel qu'affiché dans la liste.</summary>
public sealed partial class StrFavoriteItem : ObservableObject, IPreviewable
{
    /// <summary>Ce favori joue en ce moment sur le téléphone.</summary>
    [ObservableProperty]
    private bool _isPreviewing;

    /// <summary>Une station Pandora n'a pas d'adresse : rien à écouter sur le téléphone.</summary>
    public bool CanPreview => PhonePreview.CanPlay(Favorite.PlayableUrl);

    string IPreviewable.PreviewName => Name;

    string? IPreviewable.PreviewUrl => CanPreview ? Favorite.PlayableUrl : null;

    public required StrFavorite Favorite { get; init; }

    public string Name => Favorite.DisplayName;

    /// <summary>Pays, format et débit quand l'annuaire les donne ; sinon l'hôte du flux.</summary>
    public required string Detail { get; init; }

    public bool CanPlay => Favorite.CanPlay;

    [ObservableProperty]
    private ImageSource? _artSource;

    [ObservableProperty]
    private bool _hasArt;

    /// <summary>Vrai pour la station que l'enceinte joue en ce moment.</summary>
    [ObservableProperty]
    private bool _isActive;

    /// <summary>En tête de liste : pas de flèche « monter ».</summary>
    [ObservableProperty]
    private bool _isFirst;

    /// <summary>En fin de liste : pas de flèche « descendre ».</summary>
    [ObservableProperty]
    private bool _isLast;

    /// <summary>La ligne qu'on fait glisser : estompée le temps du geste.</summary>
    [ObservableProperty]
    private bool _isDragged;

    /// <summary>Pendant un glisser : le favori tombera juste au-dessus de cette ligne.</summary>
    [ObservableProperty]
    private bool _dropAbove;

    /// <summary>Pendant un glisser : le favori tombera juste au-dessous de cette ligne.</summary>
    [ObservableProperty]
    private bool _dropBelow;
}

/// <summary>
/// Les favoris STR : les stations étoilées de l'application STR sur ordinateur, que
/// l'agent garde sur chaque enceinte STR (agent récent). Ce sont les mêmes partout :
/// un favori ajouté ou retiré ici l'est aussi sur les autres enceintes et dans
/// l'application sur ordinateur, quelques secondes plus tard.
///
/// - La liste se lit sur l'enceinte sélectionnée ; un agent qui ne connaît pas les
///   favoris (404) cache le sélecteur « ★ STR ».
/// - Toucher un favori le lance sur l'enceinte sélectionnée, comme « Local ».
/// - « ⋯ » : le mettre sur une touche, le garder dans « Local », le retirer.
/// - On ajoute une station trouvée par la recherche, ou la radio qui joue.
/// - Jamais de PUT /api/favorites : c'est la synchronisation de l'application sur
///   ordinateur, qui défairait le changement. POST et DELETE seulement.
///
/// La liste prend la place de la grille des touches, comme « Local », quand on
/// choisit « ★ STR » à côté de « Une fois », « Deux fois » et « Local », dans les
/// onglets Lecture et Présélections. Les logos ne se chargent qu'à ce moment-là,
/// après ceux des touches.
/// </summary>
public sealed partial class StrFavoritesViewModel : BaseViewModel
{
    private readonly ArtworkCache _artwork;

    /// <summary>Six logos à la fois au plus : une longue liste ne sature pas le réseau.</summary>
    private readonly SemaphoreSlim _artGate = new(6);

    private int _loadVersion;
    private string? _host;
    private string? _playingStation;

    public StrFavoritesViewModel(SpeakerManager speakers, ArtworkCache artwork) : base(speakers)
    {
        _artwork = artwork;
        Speakers.DeviceChanged += (_, _) => OnMainThread(() => _ = LoadAsync());

        // Les flèches du rangement suivent chaque lecture et chaque déplacement.
        Items.CollectionChanged += (_, _) => MarkEdges();
    }

    public ObservableCollection<StrFavoriteItem> Items { get; } = new();

    /// <summary>L'agent de l'enceinte sélectionnée connaît les favoris : le sélecteur « ★ STR » se montre.</summary>
    [ObservableProperty]
    private bool _isAvailable;

    [ObservableProperty]
    private bool _isLoading;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsEmpty), nameof(ShowCount), nameof(CanReorder), nameof(ShowReorder))]
    private int _count;

    partial void OnCountChanged(int value)
    {
        // Moins de deux favoris : plus rien à ranger.
        if (value < 2)
        {
            IsReordering = false;
        }
    }

    public bool IsEmpty => Count == 0;

    /// <summary>La pastille du choix « Favoris STR » : seulement s'il y en a.</summary>
    public bool ShowCount => Count > 0;

    /// <summary>Vrai quand les onglets montrent cette liste à la place des touches de l'enceinte.</summary>
    [ObservableProperty]
    private bool _isShown;

    partial void OnIsShownChanged(bool value)
    {
        if (value)
        {
            foreach (var item in Items.Where(i => !i.HasArt))
            {
                _ = LoadArtAsync(item);
            }
        }
    }

    /// <summary>« Mettre sur une touche » : la feuille des touches de l'onglet Présélections.</summary>
    public Func<RadioStation, Task>? PickKey { get; set; }

    /// <summary>« Garder dans Local » : la liste du téléphone.</summary>
    public Func<RadioStation, bool>? KeepLocal { get; set; }

    /// <summary>« Écouter sur le téléphone », confié à l'onglet Présélections, qui tient le lecteur.</summary>
    public Func<IPreviewable, Task>? Preview { get; set; }

    /// <summary>Le téléphone sait lire un flux : le petit haut-parleur de chaque ligne est proposé.</summary>
    public bool CanPreviewOnPhone { get; set; }

    [RelayCommand(AllowConcurrentExecutions = true)]
    private Task PreviewAsync(StrFavoriteItem? item)
        => item is not null && Preview is { } preview ? preview(item) : Task.CompletedTask;

    // ================================================================ Lecture

    /// <summary>
    /// Relit les favoris sur l'enceinte sélectionnée. Une lecture dépassée par une
    /// autre (changement d'enceinte) est jetée. Un hoquet réseau sur la même
    /// enceinte garde la liste déjà montrée.
    /// </summary>
    public async Task LoadAsync()
    {
        var version = ++_loadVersion;
        var device = Device;
        var str = device?.Str;

        if (str is null)
        {
            Hide();
            return;
        }

        var sameHost = string.Equals(_host, device!.Host, StringComparison.OrdinalIgnoreCase);
        IsLoading = true;

        try
        {
            var favorites = await str.GetFavoritesAsync().ConfigureAwait(true);

            if (version != _loadVersion)
            {
                return;
            }

            _host = device.Host;
            Apply(favorites);
            IsAvailable = true;
        }
        catch (Exception ex)
        {
            if (version != _loadVersion)
            {
                return;
            }

            if (ex is SpeakerException { StatusCode: HttpStatusCode.NotFound } || !sameHost || !IsAvailable)
            {
                // Agent sans favoris, ou autre enceinte jamais lue : pas de carte.
                Hide();
            }
        }
        finally
        {
            if (version == _loadVersion)
            {
                IsLoading = false;
            }
        }
    }

    [RelayCommand]
    private Task RefreshAsync() => LoadAsync();

    /// <summary>Textes traduits : à refaire quand la langue change.</summary>
    public void RebuildLabels()
    {
        StatusMessage = null;
        IsError = false;
    }

    private void Hide()
    {
        _host = null;

        // Plus de favoris sur cette enceinte : la grille des touches revient.
        IsShown = false;
        IsAvailable = false;
        Items.Clear();
        Count = 0;
    }

    private void Apply(IReadOnlyList<StrFavorite> favorites)
    {
        // Les logos déjà chargés restent : la liste se relit après chaque ajout.
        var art = Items.Where(i => i.HasArt)
            .GroupBy(i => i.Favorite.Key, StringComparer.Ordinal)
            .ToDictionary(g => g.Key, g => g.First().ArtSource, StringComparer.Ordinal);

        Items.Clear();

        foreach (var favorite in favorites)
        {
            var item = new StrFavoriteItem { Favorite = favorite, Detail = DetailOf(favorite) };

            if (art.TryGetValue(favorite.Key, out var source) && source is not null)
            {
                item.ArtSource = source;
                item.HasArt = true;
            }

            Items.Add(item);
        }

        Count = Items.Count;
        MarkActive();

        if (IsShown)
        {
            foreach (var item in Items.Where(i => !i.HasArt))
            {
                _ = LoadArtAsync(item);
            }
        }
    }

    // ================================================================ Ranger

    /// <summary>
    /// Mode « ranger » : chaque ligne montre ▲ et ▼ à la place de ⋯. Chaque
    /// déplacement est envoyé à l'agent (POST /api/favorites/order), qui le
    /// transmet aux autres enceintes et à l'application sur ordinateur.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(ShowReorder))]
    private bool _isReordering;

    /// <summary>Au moins deux favoris : il y a de quoi ranger.</summary>
    public bool CanReorder => Count > 1;

    /// <summary>Le bouton « Ranger la liste » (hors mode rangement).</summary>
    public bool ShowReorder => CanReorder && !IsReordering;

    [RelayCommand]
    private void ToggleReorder() => IsReordering = !IsReordering && CanReorder;

    [RelayCommand]
    private void MoveUp(StrFavoriteItem? item) => Move(item, -1);

    [RelayCommand]
    private void MoveDown(StrFavoriteItem? item) => Move(item, +1);

    private void Move(StrFavoriteItem? item, int step)
    {
        if (item is null)
        {
            return;
        }

        var from = Items.IndexOf(item);
        MoveFrom(from, from + step);
    }

    /// <summary>La ligne en cours de glissement (appui long sur Android) ; un appui court joue le favori.</summary>
    private StrFavoriteItem? _dragged;

    [RelayCommand]
    private void DragStart(StrFavoriteItem? item)
    {
        EndDrag();
        _dragged = item;

        if (item is not null)
        {
            item.IsDragged = true;
        }
    }

    /// <summary>Le doigt passe sur une ligne : un trait montre où le favori tombera.</summary>
    [RelayCommand]
    private void DragOver(StrFavoriteItem? target)
    {
        var dragged = _dragged;

        if (dragged is null || target is null)
        {
            return;
        }

        var from = Items.IndexOf(dragged);
        var to = Items.IndexOf(target);

        foreach (var item in Items)
        {
            if (!ReferenceEquals(item, target))
            {
                item.DropAbove = false;
                item.DropBelow = false;
            }
        }

        target.DropAbove = to < from;
        target.DropBelow = to > from;
    }

    [RelayCommand]
    private void DragLeave(StrFavoriteItem? target)
    {
        if (target is not null)
        {
            target.DropAbove = false;
            target.DropBelow = false;
        }
    }

    /// <summary>Déposé sur une autre ligne : le favori glissé prend sa place.</summary>
    [RelayCommand]
    private void DropOn(StrFavoriteItem? target)
    {
        var dragged = _dragged;
        EndDrag();

        if (dragged is null || target is null || ReferenceEquals(dragged, target))
        {
            return;
        }

        MoveFrom(Items.IndexOf(dragged), Items.IndexOf(target));
    }

    [RelayCommand]
    private void EndDrag()
    {
        if (_dragged is not null)
        {
            _dragged.IsDragged = false;
            _dragged = null;
        }

        foreach (var item in Items)
        {
            item.DropAbove = false;
            item.DropBelow = false;
        }
    }

    private void MoveFrom(int from, int to)
    {
        if (from < 0 || to < 0 || from >= Items.Count || to >= Items.Count || from == to)
        {
            return;
        }

        Items.Move(from, to);
        _ = SaveOrderAsync();
    }

    /// <summary>Un envoi d'ordre en cours ; un déplacement pendant ce temps en demande un autre.</summary>
    private bool _orderSending;
    private bool _orderPending;

    /// <summary>
    /// Envoie l'ordre affiché. Les envois ne se croisent pas : des déplacements
    /// rapprochés n'en font partir qu'un de plus, avec l'ordre le plus récent.
    /// Refusé : la liste est relue, pour montrer l'ordre que l'enceinte garde.
    /// </summary>
    private async Task SaveOrderAsync()
    {
        if (_orderSending)
        {
            _orderPending = true;
            return;
        }

        var str = Device?.Str;

        if (str is null)
        {
            return;
        }

        _orderSending = true;

        try
        {
            do
            {
                _orderPending = false;
                var keys = Items.Select(i => i.Favorite.Key).ToList();
                await str.SetFavoritesOrderAsync(keys).ConfigureAwait(true);
            }
            while (_orderPending);

            StatusMessage = null;
            IsError = false;
        }
        catch (Exception ex)
        {
            _orderPending = false;
            IsReordering = false;
            IsError = true;
            StatusMessage = ex is SpeakerException { StatusCode: HttpStatusCode.NotFound }
                ? Localization.Get("S_FavOrderNeedsAgent")
                : Localization.Get("S_FavOrderFailed");
            _ = LoadAsync();
        }
        finally
        {
            _orderSending = false;
        }
    }

    private void MarkEdges()
    {
        for (var i = 0; i < Items.Count; i++)
        {
            Items[i].IsFirst = i == 0;
            Items[i].IsLast = i == Items.Count - 1;
        }
    }

    private static string DetailOf(StrFavorite favorite)
    {
        if (favorite.IsPandora)
        {
            return "Pandora";
        }

        var parts = new List<string>();

        if (!string.IsNullOrWhiteSpace(favorite.Country))
        {
            parts.Add(favorite.Country!.Trim());
        }

        if (!string.IsNullOrWhiteSpace(favorite.Codec))
        {
            parts.Add(favorite.Bitrate is > 0
                ? $"{favorite.Codec!.Trim()} {favorite.Bitrate} kbps"
                : favorite.Codec!.Trim());
        }

        if (parts.Count == 0 && Uri.TryCreate(favorite.PlayableUrl, UriKind.Absolute, out var uri))
        {
            parts.Add(uri.Host);
        }

        return string.Join(" · ", parts);
    }

    /// <summary>Met en avant le favori que l'enceinte joue. Appelée avec chaque état reçu.</summary>
    public void SyncActive(string? stationName, bool isIdle)
    {
        _playingStation = isIdle ? null : stationName?.Trim();
        MarkActive();
    }

    private void MarkActive()
    {
        var playing = _playingStation;
        var match = string.IsNullOrWhiteSpace(playing)
            ? null
            : Items.FirstOrDefault(i => string.Equals(i.Name, playing, StringComparison.OrdinalIgnoreCase));

        foreach (var item in Items)
        {
            item.IsActive = ReferenceEquals(item, match);
        }
    }

    // ================================================================ Lancer, menu

    [RelayCommand]
    private async Task PlayAsync(StrFavoriteItem? item)
    {
        if (item is null || IsBusy)
        {
            return;
        }

        if (!item.CanPlay)
        {
            IsError = true;
            StatusMessage = Localization.Get("S_FavNotPlayable", item.Name);
            return;
        }

        var device = Device;

        if (device?.Str is null)
        {
            IsError = true;
            StatusMessage = Localization.Get(device is null ? "S_NoSpeaker" : "S_NeedAgentStation");
            return;
        }

        await RunAsync(d => d.PlayStationAsync(item.Favorite.ToStation()),
            Localization.Get("S_StationPlaying", item.Name)).ConfigureAwait(true);

        if (!IsError)
        {
            SyncActive(item.Name, false);
        }
    }

    /// <summary>« ⋯ » d'un favori : touche, Local, retirer.</summary>
    [RelayCommand]
    private async Task MoreAsync(StrFavoriteItem? item)
    {
        if (item is null)
        {
            return;
        }

        var onKey = Localization.Get("L_FavOnKey");
        var keepLocal = Localization.Get("L_AddLocal");
        var remove = Localization.Get("L_FavRemove");

        var choices = item.CanPlay
            ? new[] { onKey, keepLocal, remove }
            : new[] { remove };

        var choice = await Shell.Current.DisplayActionSheetAsync(
            item.Name,
            Localization.Get("L_Cancel"),
            null,
            choices).ConfigureAwait(true);

        if (choice == onKey && PickKey is { } pick)
        {
            await pick(item.Favorite.ToStation()).ConfigureAwait(true);
        }
        else if (choice == keepLocal && KeepLocal is { } keep)
        {
            keep(item.Favorite.ToStation());
        }
        else if (choice == remove)
        {
            await RemoveAsync(item).ConfigureAwait(true);
        }
    }

    // ================================================================ Retirer

    private async Task RemoveAsync(StrFavoriteItem item)
    {
        var go = Localization.Get("L_FavRemoveGo");

        var answer = await Shell.Current.DisplayActionSheetAsync(
            Localization.Get("L_FavRemoveConfirm", item.Name),
            Localization.Get("L_Cancel"),
            null,
            go).ConfigureAwait(true);

        if (answer != go)
        {
            return;
        }

        var str = Device?.Str;

        if (str is null)
        {
            IsError = true;
            StatusMessage = Localization.Get("S_NoSpeaker");
            return;
        }

        var key = item.Favorite.Key;
        IsBusy = true;

        try
        {
            await str.RemoveFavoriteAsync(key).ConfigureAwait(true);
        }
        catch (Exception ex)
        {
            ShowError(ex);
            return;
        }
        finally
        {
            IsBusy = false;
        }

        await LoadAsync().ConfigureAwait(true);

        // La liste relue fait foi : un favori toujours là n'a pas été retiré.
        if (Items.Any(i => string.Equals(i.Favorite.Key, key, StringComparison.Ordinal)))
        {
            IsError = true;
            StatusMessage = Localization.Get("S_FavNotRemoved", item.Name);
        }
        else
        {
            ShowInfo(Localization.Get("S_FavRemoved", item.Name));
        }
    }

    // ================================================================ Ajouter

    /// <summary>Ajoute une station trouvée par la recherche. Le message est celui de cette carte.</summary>
    public Task AddStationAsync(RadioStation station) => AddAsync(StrFavorite.FromStation(station));

    /// <summary>« ★ Ajouter ce qui joue » : la radio que l'enceinte joue en ce moment.</summary>
    [RelayCommand]
    private async Task AddPlayingAsync()
    {
        var device = Device;

        if (device?.Str is not { } str)
        {
            IsError = true;
            StatusMessage = Localization.Get(device is null ? "S_NoSpeaker" : "S_NeedAgentStation");
            return;
        }

        LocalPreset? found;
        IsBusy = true;

        try
        {
            var now = await device.GetNowPlayingAsync().ConfigureAwait(true);
            var recent = await ReadOrEmpty(() => str.GetRecentAsync()).ConfigureAwait(true);
            var presets = await ReadOrEmpty(() => str.GetPresetsAsync()).ConfigureAwait(true);
            found = LocalPresetList.FromPlaying(now, recent, presets, device.Host, str.LastPlayed);
        }
        catch (Exception ex)
        {
            ShowError(ex);
            return;
        }
        finally
        {
            IsBusy = false;
        }

        if (found is null)
        {
            IsError = true;
            StatusMessage = Localization.Get("S_FavNothing");
            return;
        }

        await AddAsync(StrFavorite.FromLocal(found), matchName: true).ConfigureAwait(true);
    }

    /// <summary>
    /// Ajoute un favori, sauf s'il est déjà dans la liste : même adresse, ou, pour
    /// « Ajouter ce qui joue », même nom. Sans identifiant d'annuaire, la clé que
    /// l'agent calcule (« nom|url ») différerait de celle du favori existant, et il
    /// l'ajouterait une seconde fois.
    /// </summary>
    private async Task AddAsync(StrFavorite favorite, bool matchName = false)
    {
        var str = Device?.Str;

        if (str is null)
        {
            IsError = true;
            StatusMessage = Localization.Get("S_NoSpeaker");
            return;
        }

        if (favorite.Name is not { Length: > 0 } || !favorite.CanPlay)
        {
            IsError = true;
            StatusMessage = Localization.Get("S_LocalBadUrl");
            return;
        }

        if (FindExisting(favorite, matchName) is { } existing)
        {
            IsShown = true;
            ShowInfo(Localization.Get("S_FavAlready", existing.Name));
            return;
        }

        IsBusy = true;
        StrFavoriteAdded result;

        try
        {
            result = await str.AddFavoriteAsync(favorite).ConfigureAwait(true);
        }
        catch (SpeakerException ex) when (ex.StatusCode is HttpStatusCode.NotFound or HttpStatusCode.MethodNotAllowed)
        {
            IsError = true;
            StatusMessage = Localization.Get("S_FavAgentTooOld");
            return;
        }
        catch (SpeakerException ex) when (ex.StatusCode == HttpStatusCode.BadRequest && !string.IsNullOrWhiteSpace(ex.ResponseBody))
        {
            IsError = true;
            StatusMessage = Localization.Get("S_AlarmRefused", ex.ResponseBody!.Trim());
            return;
        }
        catch (Exception ex)
        {
            ShowError(ex);
            return;
        }
        finally
        {
            IsBusy = false;
        }

        await LoadAsync().ConfigureAwait(true);
        IsShown = true;
        ShowInfo(Localization.Get(result.Added ? "S_FavAdded" : "S_FavAlready", favorite.Name));
    }

    // ================================================================ Outils

    private StrFavoriteItem? FindExisting(StrFavorite favorite, bool matchName)
    {
        static bool Same(string? a, string? b)
            => !string.IsNullOrWhiteSpace(a) && !string.IsNullOrWhiteSpace(b) &&
               string.Equals(a.Trim(), b.Trim(), StringComparison.OrdinalIgnoreCase);

        var urls = new[] { favorite.Url, favorite.UrlResolved };

        return Items.FirstOrDefault(i =>
                   urls.Any(u => Same(u, i.Favorite.Url) || Same(u, i.Favorite.UrlResolved))) ??
               (matchName ? Items.FirstOrDefault(i => Same(i.Name, favorite.Name)) : null);
    }

    private async Task LoadArtAsync(StrFavoriteItem item)
    {
        if (item.HasArt || string.IsNullOrWhiteSpace(item.Favorite.Favicon))
        {
            return;
        }

        await _artGate.WaitAsync().ConfigureAwait(true);

        try
        {
            if (item.HasArt)
            {
                return;
            }

            var (source, _) = await _artwork.GetFromChainAsync(item.Favorite.Favicon, background: true).ConfigureAwait(true);

            if (source is not null)
            {
                item.ArtSource = source;
                item.HasArt = true;
            }
        }
        catch (Exception)
        {
            // Pas de logo : le symbole de repli reste.
        }
        finally
        {
            _artGate.Release();
        }
    }

    private static async Task<IReadOnlyList<T>> ReadOrEmpty<T>(Func<Task<IReadOnlyList<T>>> read)
    {
        try
        {
            return await read().ConfigureAwait(true);
        }
        catch (Exception)
        {
            return Array.Empty<T>();
        }
    }
}
