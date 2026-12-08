using System.Collections.ObjectModel;
using System.Globalization;
using System.Net;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SoundReborn.Core;
using SoundReborn.Core.Models;
using SoundRebornRemote.App.Services;

namespace SoundRebornRemote.App.ViewModels;

/// <summary>
/// La bibliothèque musicale : la musique d'un serveur du réseau (un NAS Synology,
/// une FRITZ!Box, Plex…) ou de la clé USB branchée sur l'enceinte, comme la
/// Bibliothèque de l'application STR sur ordinateur.
///
/// C'est l'agent STR qui trouve les serveurs et lit leurs dossiers : l'application
/// lui demande la liste des serveurs enregistrés sur l'enceinte, puis le contenu
/// des dossiers, page par page (200 éléments). Un morceau se joue :
///   – sur l'enceinte (POST /api/play avec son type de fichier), ou tout un dossier
///     (POST /api/library/play-folder) ;
///   – sur l'appareil (<see cref="ILocalPlayer"/>), lu directement sur le serveur,
///     avec pause, avancement et morceau suivant dans le dossier.
///
/// L'écoute sur l'appareil s'arrête quand la page se ferme.
/// </summary>
public sealed partial class LibraryViewModel : BaseViewModel
{
    private readonly ILocalPlayer _phone;

    /// <summary>Numéro de la lecture de liste en cours : une réponse dépassée est jetée.</summary>
    private int _loadVersion;

    /// <summary>L'enceinte dont la liste des serveurs est affichée.</summary>
    private string? _loadedHost;

    private StrLibraryServer? _server;

    /// <summary>Les dossiers ouverts depuis le haut du serveur : (identifiant, titre).</summary>
    private readonly List<(string Id, string Title)> _path = new();

    /// <summary>Position de la page suivante du dossier affiché.</summary>
    private int _nextStart;

    // L'écoute sur l'appareil : les morceaux du dossier d'où elle est partie.
    private List<StrLibraryTrack> _phoneQueue = new();
    private int _phoneIndex = -1;
    private int _phoneVersion;
    private CancellationTokenSource? _phoneCts;
    private CancellationTokenSource? _progressCts;

    public LibraryViewModel(SpeakerManager speakers, ILocalPlayer phone) : base(speakers)
    {
        _phone = phone;
        _phone.Ended += (_, _) => OnMainThread(OnPhoneEnded);
        _phone.Failed += (_, detail) => OnMainThread(() => OnPhoneFailed(detail));

        // Autre enceinte pendant que la page est ouverte : ses serveurs à elle.
        Speakers.DeviceChanged += (_, _) => OnMainThread(() =>
        {
            if (IsOpen && !string.Equals(_loadedHost, Device?.Host, StringComparison.OrdinalIgnoreCase))
            {
                _ = LoadServersAsync();
            }
        });

        Localization.LanguageChanged += (_, _) => OnMainThread(UpdateTexts);
    }

    public ObservableCollection<StrLibraryServer> Servers { get; } = new();

    /// <summary>Les serveurs que l'enceinte voit sur le réseau et qui ne sont pas encore activés.</summary>
    public ObservableCollection<StrMediaServer> AvailableServers { get; } = new();

    public ObservableCollection<StrLibraryFolder> Folders { get; } = new();

    public ObservableCollection<StrLibraryTrack> Tracks { get; } = new();

    [ObservableProperty]
    private bool _isOpen;

    [ObservableProperty]
    private string _speakerName = "";

    [ObservableProperty]
    private bool _isLoading;

    /// <summary>Vrai à la liste des serveurs, faux dans un serveur.</summary>
    [ObservableProperty]
    private bool _isAtServers = true;

    /// <summary>« Synology › Musique › Artiste ».</summary>
    [ObservableProperty]
    private string _pathText = "";

    [ObservableProperty]
    private bool _hasMore;

    /// <summary>Une remarque à la place de la liste : pas d'agent, agent trop ancien, aucun serveur, dossier vide.</summary>
    [ObservableProperty]
    private string _note = "";

    [ObservableProperty]
    private bool _hasNote;

    [ObservableProperty]
    private bool _canPlayFolder;

    /// <summary>L'agent connaît la bibliothèque : on peut y ajouter un serveur.</summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(ShowAddServerButton))]
    private bool _canAddServers;

    /// <summary>La liste des serveurs vus par l'enceinte est ouverte.</summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(ShowAddServerButton))]
    private bool _isAddingServers;

    /// <summary>« Ajouter un serveur », tant que la liste des serveurs vus n'est pas ouverte.</summary>
    public bool ShowAddServerButton => CanAddServers && !IsAddingServers;

    [ObservableProperty]
    private bool _isSearchingServers;

    /// <summary>« L'enceinte ne voit aucun serveur… » quand la liste est vide.</summary>
    [ObservableProperty]
    private string _availableNote = "";

    [ObservableProperty]
    private bool _hasAvailableNote;

    // ---------------------------------------------------------------- Écoute sur l'appareil

    public bool IsPhoneSupported => _phone.IsSupported;

    [ObservableProperty]
    private bool _isPhoneActive;

    [ObservableProperty]
    private bool _isPhonePlaying;

    [ObservableProperty]
    private bool _isPhoneStarting;

    [ObservableProperty]
    private string _phoneTitle = "";

    [ObservableProperty]
    private string _phoneDetail = "";

    /// <summary>Avancement, de 0 à 1.</summary>
    [ObservableProperty]
    private double _phoneProgress;

    /// <summary>« 1:23 / 4:05 ».</summary>
    [ObservableProperty]
    private string _phoneTime = "";

    [ObservableProperty]
    private bool _hasPhonePrevious;

    [ObservableProperty]
    private bool _hasPhoneNext;

    // ================================================================ Ouverture

    /// <summary>
    /// À l'ouverture de la page : la liste des serveurs, ou le dossier où l'on
    /// était si l'enceinte n'a pas changé.
    /// </summary>
    public async Task OpenAsync()
    {
        IsOpen = true;
        var device = Device;
        SpeakerName = device?.Endpoint.DisplayName ?? "";

        if (device is not null &&
            string.Equals(_loadedHost, device.Host, StringComparison.OrdinalIgnoreCase) &&
            (Servers.Count > 0 || _server is not null))
        {
            return;
        }

        await LoadServersAsync().ConfigureAwait(true);
    }

    /// <summary>À la fermeture de la page : l'écoute sur l'appareil s'arrête.</summary>
    public void Close()
    {
        IsOpen = false;
        StopPhone();
    }

    // ================================================================ Liste

    [RelayCommand(AllowConcurrentExecutions = true)]
    private Task RefreshAsync()
        => _server is null ? LoadServersAsync() : LoadFolderAsync(append: false);

    /// <summary>La liste des serveurs de musique enregistrés sur l'enceinte (et sa clé USB).</summary>
    public async Task LoadServersAsync()
    {
        var version = ++_loadVersion;
        var device = Device;
        var agent = device?.Str;

        _loadedHost = device?.Host;
        SpeakerName = device?.Endpoint.DisplayName ?? "";
        _server = null;
        _path.Clear();
        IsAtServers = true;
        CanPlayFolder = false;
        HasMore = false;
        Folders.Clear();
        Tracks.Clear();
        Servers.Clear();
        StatusMessage = null;
        CanAddServers = false;
        CloseAvailable();
        UpdatePath();

        if (device is null || agent is null)
        {
            SetNote(Localization.Get(device is null ? "S_NoSpeaker" : "L_LibraryNeedsAgent"));
            return;
        }

        SetNote("");
        IsLoading = true;

        try
        {
            var servers = await agent.GetLibraryServersAsync().ConfigureAwait(true);

            if (version != _loadVersion)
            {
                return;
            }

            foreach (var server in servers)
            {
                Servers.Add(server);
            }

            CanAddServers = true;

            if (Servers.Count == 0)
            {
                // Aucun serveur activé : on montre tout de suite ceux que l'enceinte voit.
                SetNote(Localization.Get("L_LibraryNoServers"));
                _ = ShowAvailableServersAsync();
            }
        }
        catch (SpeakerException ex) when (ex.StatusCode is HttpStatusCode.NotFound or HttpStatusCode.MethodNotAllowed)
        {
            // Agent antérieur à la bibliothèque : on le dit plutôt qu'une liste vide.
            if (version == _loadVersion)
            {
                SetNote(Localization.Get("L_LibraryNeedsAgent"));
            }
        }
        catch (Exception ex)
        {
            if (version == _loadVersion)
            {
                ShowError(ex);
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

    // ---------------------------------------------------------------- Ajouter un serveur

    /// <summary>
    /// Les serveurs de musique que l'enceinte voit sur le réseau (GET
    /// /api/box/mediaservers), sauf ceux déjà activés : un appui sur « Activer »
    /// en fait une source de musique de cette enceinte.
    /// </summary>
    [RelayCommand]
    private async Task ShowAvailableServersAsync()
    {
        var agent = Device?.Str;

        if (agent is null || IsSearchingServers)
        {
            return;
        }

        var version = _loadVersion;
        IsAddingServers = true;
        IsSearchingServers = true;
        AvailableServers.Clear();
        SetAvailableNote("");

        try
        {
            var found = await agent.GetBoxMediaServersAsync().ConfigureAwait(true);

            if (version != _loadVersion || !IsAddingServers)
            {
                return;
            }

            foreach (var server in found.Where(s => !s.Enabled && !string.IsNullOrWhiteSpace(s.Id)))
            {
                AvailableServers.Add(server);
            }

            if (AvailableServers.Count == 0)
            {
                SetAvailableNote(Localization.Get(found.Count == 0 ? "L_LibraryNoneSeen" : "L_LibraryAllEnabled"));
            }
        }
        catch (Exception ex)
        {
            if (version == _loadVersion && IsAddingServers)
            {
                SetAvailableNote(ErrorText(ex));
            }
        }
        finally
        {
            IsSearchingServers = false;
        }
    }

    [RelayCommand]
    private void HideAvailableServers() => CloseAvailable();

    /// <summary>Active le serveur sur l'enceinte, puis relit la liste : il y apparaît aussitôt.</summary>
    [RelayCommand]
    private async Task EnableServerAsync(StrMediaServer? server)
    {
        var agent = Device?.Str;

        if (server is null || agent is null || IsBusy)
        {
            return;
        }

        IsBusy = true;

        try
        {
            await agent.EnableBoxMediaServerAsync(server.Id, server.FriendlyName).ConfigureAwait(true);
            await LoadServersAsync().ConfigureAwait(true);
            ShowInfo(Localization.Get("S_LibraryServerEnabled", server.DisplayName));
        }
        catch (Exception ex)
        {
            ShowError(ex);
        }
        finally
        {
            IsBusy = false;
        }
    }

    private void CloseAvailable()
    {
        IsAddingServers = false;
        AvailableServers.Clear();
        SetAvailableNote("");
    }

    private void SetAvailableNote(string text)
    {
        AvailableNote = text;
        HasAvailableNote = text.Length > 0;
    }

    [RelayCommand]
    private async Task OpenServerAsync(StrLibraryServer? server)
    {
        if (server is null)
        {
            return;
        }

        if (!server.IsBrowsable)
        {
            ShowInfo(Localization.Get("S_LibraryUsbRefused", server.Refusal ?? "?"));
            return;
        }

        _server = server;
        _path.Clear();
        IsAtServers = false;
        await LoadFolderAsync(append: false).ConfigureAwait(true);
    }

    [RelayCommand]
    private async Task OpenFolderAsync(StrLibraryFolder? folder)
    {
        if (folder is null || _server is null)
        {
            return;
        }

        _path.Add((folder.Id, folder.DisplayTitle));
        await LoadFolderAsync(append: false).ConfigureAwait(true);
    }

    /// <summary>Remonte d'un dossier ; du haut d'un serveur, revient à la liste des serveurs.</summary>
    [RelayCommand]
    private async Task GoUpAsync()
    {
        if (_server is null)
        {
            return;
        }

        if (_path.Count == 0)
        {
            await BackToServersAsync().ConfigureAwait(true);
            return;
        }

        _path.RemoveAt(_path.Count - 1);
        await LoadFolderAsync(append: false).ConfigureAwait(true);
    }

    /// <summary>Revient à la liste des serveurs, sans la relire si elle est déjà là.</summary>
    private async Task BackToServersAsync()
    {
        if (Servers.Count == 0)
        {
            await LoadServersAsync().ConfigureAwait(true);
            return;
        }

        ++_loadVersion;
        _server = null;
        _path.Clear();
        IsAtServers = true;
        IsLoading = false;
        CanPlayFolder = false;
        HasMore = false;
        Folders.Clear();
        Tracks.Clear();
        StatusMessage = null;
        SetNote("");
        UpdatePath();
    }

    [RelayCommand]
    private Task LoadMoreAsync() => LoadFolderAsync(append: true);

    /// <summary>Lit le dossier courant : sa première page, ou la suivante (<paramref name="append"/>).</summary>
    private async Task LoadFolderAsync(bool append)
    {
        var server = _server;
        var agent = Device?.Str;

        if (server is null || agent is null)
        {
            return;
        }

        var version = ++_loadVersion;
        var id = _path.Count > 0 ? _path[^1].Id : "";
        var start = append ? _nextStart : 0;

        if (!append)
        {
            Folders.Clear();
            Tracks.Clear();
            HasMore = false;
            _nextStart = 0;
        }

        StatusMessage = null;
        SetNote("");
        UpdatePath();
        CanPlayFolder = false;
        IsLoading = true;

        try
        {
            var page = await agent.BrowseLibraryAsync(server.Udn!, id, start).ConfigureAwait(true);

            if (version != _loadVersion)
            {
                return;
            }

            if (page.Offline)
            {
                IsError = true;
                StatusMessage = LibraryOfflineMessage(page.Server ?? server.DisplayName);
                return;
            }

            foreach (var folder in page.Folders)
            {
                Folders.Add(folder);
            }

            foreach (var track in page.Tracks.Where(t => !string.IsNullOrWhiteSpace(t.Url)))
            {
                Tracks.Add(track);
            }

            _nextStart = start + Math.Max(page.Count, page.Folders.Count + page.Tracks.Count);
            HasMore = page.Total > _nextStart && page.Count > 0;

            if (Folders.Count == 0 && Tracks.Count == 0)
            {
                SetNote(Localization.Get("L_LibraryEmpty"));
            }
        }
        catch (Exception ex)
        {
            if (version == _loadVersion)
            {
                ShowError(ex);
            }
        }
        finally
        {
            if (version == _loadVersion)
            {
                IsLoading = false;

                // Tout un dossier se joue dans un dossier, pas au haut du serveur
                // (ce serait toute la bibliothèque).
                CanPlayFolder = _path.Count > 0 && (Folders.Count > 0 || Tracks.Count > 0);
            }
        }
    }

    private void SetNote(string text)
    {
        Note = text;
        HasNote = text.Length > 0;
    }

    private void UpdatePath()
    {
        if (_server is null)
        {
            PathText = "";
            return;
        }

        PathText = string.Join(" › ", new[] { _server.DisplayName }.Concat(_path.Select(p => p.Title)));
    }

    private void UpdateTexts()
    {
        if (!IsOpen)
        {
            return;
        }

        if (HasNote && _server is null && Servers.Count == 0 && !IsLoading)
        {
            _ = LoadServersAsync();
        }

        UpdatePhoneTime();
    }

    // ================================================================ Sur l'enceinte

    /// <summary>
    /// Le haut-parleur d'une piste. Dans un dossier d'au moins deux pistes, tout le
    /// dossier (les pistes affichées) joue à partir de celle-ci, par la file de
    /// l'agent : suivant, précédent, aléatoire et répétition fonctionnent. Seule
    /// dans son dossier, la piste joue seule, comme avant.
    /// </summary>
    [RelayCommand]
    private async Task PlayOnSpeakerAsync(StrLibraryTrack? track)
    {
        var agent = Device?.Str;

        if (track is null || agent is null)
        {
            return;
        }

        var index = Tracks.IndexOf(track);

        if (index >= 0 && Tracks.Count >= 2 && _server is { Udn.Length: > 0 } server)
        {
            if (await PlayFromTrackAsync(agent, server, index).ConfigureAwait(true))
            {
                return;
            }
        }

        try
        {
            var outcome = await agent.PlayLibraryTrackAsync(track).ConfigureAwait(true);

            if (outcome.Offline)
            {
                IsError = true;
                StatusMessage = LibraryOfflineMessage(outcome.Server ?? _server?.DisplayName);
                return;
            }

            ShowInfo(Localization.Get("S_LibraryPlaying", track.DisplayTitle, SpeakerName));
        }
        catch (Exception ex)
        {
            ShowError(ex);
        }
    }

    /// <summary>
    /// Les pistes affichées sur l'enceinte, à partir de la piste <paramref name="index"/>.
    /// Faux seulement quand l'agent ne connaît pas la file (404) : la piste joue
    /// alors seule. Un refus (serveur éteint, haute résolution…) est dit et compte
    /// comme traité.
    /// </summary>
    private async Task<bool> PlayFromTrackAsync(StrApiClient agent, StrLibraryServer server, int index)
    {
        var tracks = Tracks.ToList();
        var track = tracks[index];
        var folder = _path.Count > 0 ? _path[^1] : default;

        var request = new StrQueueStartRequest
        {
            Items = tracks.Select(StrQueueStartItem.From).ToList(),
            Start = index,
            // Au haut du serveur, il n'y a pas de dossier à retenir.
            Card = _path.Count == 0 ? null : new StrQueueCard
            {
                Key = $"queue:{server.Udn}:{folder.Id}",
                Name = folder.Title,
                Art = tracks.FirstOrDefault(t => !string.IsNullOrWhiteSpace(t.Art))?.Art,
                Source = server.DisplayName,
            },
        };

        IsBusy = true;

        try
        {
            await agent.PlayQueueAsync(request).ConfigureAwait(true);
            ShowInfo(Localization.Get("S_LibraryPlayingFrom", track.DisplayTitle, SpeakerName));
            return true;
        }
        catch (SpeakerException ex) when (ex.StatusCode == HttpStatusCode.NotFound && StrRefusal.From(ex) is null)
        {
            // Agent sans file : la piste seule, comme avant.
            return false;
        }
        catch (Exception ex)
        {
            ShowError(ex);
            return true;
        }
        finally
        {
            IsBusy = false;
        }
    }

    /// <summary>Tout le dossier ouvert sur l'enceinte, dans l'ordre des pistes ; ses sous-dossiers s'il n'a pas de pistes.</summary>
    [RelayCommand]
    private async Task PlayFolderOnSpeakerAsync()
    {
        var agent = Device?.Str;
        var server = _server;

        if (agent is null || server is null || _path.Count == 0)
        {
            return;
        }

        var (id, title) = _path[^1];
        IsBusy = true;
        ShowInfo(Localization.Get("S_LibraryFolderStarting", title));

        try
        {
            var result = await agent.PlayLibraryFolderAsync(new StrLibraryFolderRequest
            {
                Udn = server.Udn!,
                Id = id,
                Name = title,
                Art = Tracks.FirstOrDefault(t => !string.IsNullOrWhiteSpace(t.Art))?.Art,
            }).ConfigureAwait(true);

            if (result.Offline)
            {
                IsError = true;
                StatusMessage = LibraryOfflineMessage(result.Server ?? server.DisplayName);
                return;
            }

            if (!result.IsPlaying)
            {
                IsError = true;
                StatusMessage = Localization.Get(result.Code == "folder-empty" ? "S_LibraryFolderEmpty" : "S_LibraryFolderFailed");
                return;
            }

            var message = Localization.Get("S_LibraryFolderPlaying", title, result.Tracks);

            if (result.Cut || result.CutDepth)
            {
                message += " " + Localization.Get("S_LibraryFolderCut");
            }

            ShowInfo(message);
        }
        catch (SpeakerException ex) when (ex.StatusCode == HttpStatusCode.NotFound && StrRefusal.From(ex) is null)
        {
            // Agent antérieur à « jouer le dossier ».
            IsError = true;
            StatusMessage = Localization.Get("S_LibraryFolderNeedsAgent");
        }
        catch (Exception ex)
        {
            ShowError(ex);
        }
        finally
        {
            IsBusy = false;
        }
    }

    // ================================================================ Sur l'appareil

    /// <summary>Écoute le morceau sur l'appareil ; les suivants du dossier s'enchaînent.</summary>
    [RelayCommand]
    private Task ListenOnPhoneAsync(StrLibraryTrack? track)
    {
        if (track is null || !_phone.IsSupported)
        {
            return Task.CompletedTask;
        }

        _phoneQueue = Tracks.ToList();
        _phoneIndex = Math.Max(0, _phoneQueue.IndexOf(track));

        if (_phoneQueue.Count == 0)
        {
            _phoneQueue.Add(track);
            _phoneIndex = 0;
        }

        return StartPhoneAsync();
    }

    [RelayCommand]
    private void PhonePlayPause()
    {
        if (!IsPhoneActive || IsPhoneStarting)
        {
            return;
        }

        if (IsPhonePlaying)
        {
            _phone.Pause();
            IsPhonePlaying = false;
        }
        else
        {
            _phone.Resume();
            IsPhonePlaying = true;
        }
    }

    [RelayCommand]
    private Task PhoneNextAsync()
    {
        if (!IsPhoneActive || _phoneIndex + 1 >= _phoneQueue.Count)
        {
            return Task.CompletedTask;
        }

        _phoneIndex++;
        return StartPhoneAsync();
    }

    [RelayCommand]
    private Task PhonePreviousAsync()
    {
        if (!IsPhoneActive || _phoneIndex <= 0)
        {
            return Task.CompletedTask;
        }

        _phoneIndex--;
        return StartPhoneAsync();
    }

    [RelayCommand]
    private void PhoneStop() => StopPhone();

    private async Task StartPhoneAsync()
    {
        if (_phoneIndex < 0 || _phoneIndex >= _phoneQueue.Count)
        {
            StopPhone();
            return;
        }

        var track = _phoneQueue[_phoneIndex];
        var version = ++_phoneVersion;

        _phoneCts?.Cancel();
        _phoneCts?.Dispose();
        var cts = new CancellationTokenSource();
        _phoneCts = cts;

        IsPhoneActive = true;
        IsPhoneStarting = true;
        IsPhonePlaying = false;
        PhoneTitle = track.DisplayTitle;
        PhoneDetail = string.IsNullOrWhiteSpace(track.Artist) ? track.Album ?? "" : track.Artist!;
        PhoneProgress = 0;
        _phoneSeeking = false;
        UpdatePhoneButtons();
        UpdatePhoneTime();
        StatusMessage = null;

        try
        {
            await _phone.PlayAsync(track.Url, cts.Token).ConfigureAwait(true);

            if (version != _phoneVersion)
            {
                return;
            }

            IsPhoneStarting = false;
            IsPhonePlaying = true;
            StartProgress();
        }
        catch (Exception ex)
        {
            if (version != _phoneVersion || cts.IsCancellationRequested)
            {
                return;
            }

            IsPhoneStarting = false;
            IsPhonePlaying = false;
            IsError = true;
            StatusMessage = Localization.Get("S_LibraryPhoneFailed", track.DisplayTitle) +
                            (string.IsNullOrWhiteSpace(ex.Message) ? "" : " (" + ex.Message + ")");
        }
    }

    private void StopPhone()
    {
        ++_phoneVersion;
        _phoneCts?.Cancel();
        _phoneCts?.Dispose();
        _phoneCts = null;
        StopProgress();

        if (IsPhoneActive)
        {
            _phone.Stop();
        }

        IsPhoneActive = false;
        IsPhonePlaying = false;
        IsPhoneStarting = false;
        _phoneSeeking = false;
        PhoneProgress = 0;
        PhoneTime = "";
        _phoneIndex = -1;
        UpdatePhoneButtons();
    }

    /// <summary>Le morceau est fini : le suivant du dossier, ou la fin.</summary>
    private void OnPhoneEnded()
    {
        if (!IsPhoneActive)
        {
            return;
        }

        if (_phoneIndex + 1 < _phoneQueue.Count)
        {
            _phoneIndex++;
            _ = StartPhoneAsync();
        }
        else
        {
            StopPhone();
        }
    }

    private void OnPhoneFailed(string detail)
    {
        if (!IsPhoneActive)
        {
            return;
        }

        var title = PhoneTitle;
        StopPhone();
        IsError = true;
        StatusMessage = Localization.Get("S_LibraryPhoneStopped", title) +
                        (string.IsNullOrWhiteSpace(detail) ? "" : " (" + detail + ")");
    }

    private void UpdatePhoneButtons()
    {
        HasPhonePrevious = IsPhoneActive && _phoneIndex > 0;
        HasPhoneNext = IsPhoneActive && _phoneIndex >= 0 && _phoneIndex + 1 < _phoneQueue.Count;
    }

    private void StartProgress()
    {
        StopProgress();
        var cts = new CancellationTokenSource();
        _progressCts = cts;
        _ = ProgressLoopAsync(cts.Token);
    }

    private void StopProgress()
    {
        _progressCts?.Cancel();
        _progressCts?.Dispose();
        _progressCts = null;
    }

    private async Task ProgressLoopAsync(CancellationToken ct)
    {
        try
        {
            while (!ct.IsCancellationRequested)
            {
                OnMainThread(UpdatePhoneTime);
                await Task.Delay(500, ct).ConfigureAwait(false);
            }
        }
        catch (OperationCanceledException)
        {
            // Écoute arrêtée ou morceau suivant.
        }
    }

    /// <summary>Avancement et « 1:23 / 4:05 » ; la durée du serveur quand le lecteur ne la connaît pas encore.</summary>
    public void UpdatePhoneTime()
    {
        if (!IsPhoneActive)
        {
            PhoneTime = "";
            return;
        }

        // Pendant que le doigt déplace la boule, elle n'est pas ramenée en arrière.
        if (_phoneSeeking)
        {
            return;
        }

        var position = _phone.PositionSeconds;
        var duration = PhoneDuration();

        PhoneProgress = duration > 0 ? Math.Clamp(position / duration, 0, 1) : 0;
        PhoneTime = FormatPhoneTime(position, duration);
    }

    // ================================================================ Déplacer la lecture

    /// <summary>Le doigt est sur la boule de la barre d'avancement.</summary>
    private bool _phoneSeeking;

    /// <summary>Le doigt se pose sur la barre : l'avancement ne la déplace plus.</summary>
    public void BeginPhoneSeek()
    {
        if (IsPhoneActive)
        {
            _phoneSeeking = true;
        }
    }

    /// <summary>Pendant le glissement : le temps visé (0 à 1 de la barre).</summary>
    public void PreviewPhoneSeek(double fraction)
    {
        if (!_phoneSeeking)
        {
            return;
        }

        var duration = PhoneDuration();

        if (duration > 0)
        {
            PhoneTime = FormatPhoneTime(Math.Clamp(fraction, 0, 1) * duration, duration);
        }
    }

    /// <summary>Le doigt se lève : la lecture va à l'endroit choisi (0 à 1 de la barre).</summary>
    public void EndPhoneSeek(double fraction)
    {
        if (!_phoneSeeking)
        {
            return;
        }

        _phoneSeeking = false;
        var duration = PhoneDuration();

        if (IsPhoneActive && !IsPhoneStarting && duration > 0 && !double.IsNaN(fraction))
        {
            var target = Math.Clamp(fraction, 0, 1) * duration;

            // Pas jusqu'au bout exact : le morceau finirait aussitôt.
            _phone.SeekTo(Math.Min(target, Math.Max(0, duration - 1)));
            PhoneProgress = Math.Clamp(target / duration, 0, 1);
            PhoneTime = FormatPhoneTime(target, duration);
            return;
        }

        UpdatePhoneTime();
    }

    /// <summary>La durée du lecteur, ou celle du serveur quand le lecteur ne la connaît pas encore.</summary>
    private double PhoneDuration()
    {
        var duration = _phone.DurationSeconds;

        if (duration <= 0 && _phoneIndex >= 0 && _phoneIndex < _phoneQueue.Count)
        {
            duration = _phoneQueue[_phoneIndex].DurationSec;
        }

        return duration;
    }

    private static string FormatPhoneTime(double position, double duration)
        => duration > 0
            ? string.Format(CultureInfo.InvariantCulture, "{0} / {1}",
                StrLibraryTrack.FormatDuration((int)position), StrLibraryTrack.FormatDuration((int)duration))
            : StrLibraryTrack.FormatDuration((int)position);
}
