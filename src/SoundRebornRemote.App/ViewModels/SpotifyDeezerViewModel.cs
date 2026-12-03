using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SoundReborn.Core;
using SoundReborn.Core.Models;
using SoundRebornRemote.App.Services;

namespace SoundRebornRemote.App.ViewModels;

/// <summary>
/// La page « Spotify &amp; Deezer », ouverte depuis Réglages : la même chose que la
/// vue Spotify &amp; Deezer de l'application de bureau de STR, pour l'enceinte qui
/// reçoit les commandes (en groupe, le maître, puisque c'est lui qui joue).
///
/// Ce qu'on NE peut PAS faire, et pourquoi :
///   – se connecter à Spotify depuis l'application : le compte arrive sur
///     l'enceinte quand on la choisit dans Spotify (Spotify Connect). La page
///     dit quel compte y est, et ouvre Spotify ;
///   – relier un compte Deezer : impossible sans le cloud Bose (STR l'a retiré
///     de ses deux applications). Seul un compte déjà relié à l'enceinte marche.
///
/// Ce qu'on peut faire : voir l'état de Spotify et de Deezer sur l'enceinte,
/// « Vérifier à nouveau » et « Déconnecter » Deezer, faire jouer un lien Deezer
/// (collé, ou partagé depuis l'application Deezer), et garder ce qui joue sur une
/// touche — une playlist Spotify ou Deezer comprise.
/// </summary>
public sealed partial class SpotifyDeezerViewModel : BaseViewModel
{
    /// <summary>Après qu'une connexion Deezer a été rendue : relectures, comme la page téléphone de STR.</summary>
    public static TimeSpan[] RecheckFollowUps { get; set; } =
    {
        TimeSpan.FromSeconds(6), TimeSpan.FromSeconds(30), TimeSpan.FromSeconds(95),
    };

    private readonly PresetsViewModel _presets;

    /// <summary>Une lecture dépassée par une autre — enceinte changée entre-temps — est jetée.</summary>
    private int _loadVersion;

    private CancellationTokenSource? _followUps;

    public SpotifyDeezerViewModel(SpeakerManager speakers, PresetsViewModel presets) : base(speakers)
    {
        _presets = presets;

        // L'enceinte qui reçoit les commandes peut changer pendant que la page est
        // ouverte (groupe formé ailleurs, autre enceinte choisie) : on relit.
        Speakers.DeviceChanged += (_, _) => OnMainThread(() =>
        {
            if (IsOpen)
            {
                _ = RefreshAsync();
            }
        });

        Localization.LanguageChanged += (_, _) => OnMainThread(() =>
        {
            if (IsOpen)
            {
                _ = RefreshAsync();
            }
        });
    }

    /// <summary>La page est à l'écran : posé par la page elle-même.</summary>
    public bool IsOpen { get; private set; }

    // ---------------------------------------------------------------- Enceinte

    [ObservableProperty]
    private string _speakerName = "";

    /// <summary>L'enceinte a l'agent STR : sans lui, rien de cette page ne fonctionne.</summary>
    [ObservableProperty]
    private bool _hasAgent;

    [ObservableProperty]
    private string _noAgentNote = "";

    [ObservableProperty]
    private bool _isLoading;

    // ---------------------------------------------------------------- Spotify

    [ObservableProperty]
    private string _spotifyState = "";

    [ObservableProperty]
    private bool _hasSpotifyRefusal;

    [ObservableProperty]
    private string _spotifyRefusal = "";

    [ObservableProperty]
    private string _spotifyRefusalHelp = "";

    [ObservableProperty]
    private string _spotifyMessage = "";

    [ObservableProperty]
    private bool _spotifyMessageIsError;

    // ---------------------------------------------------------------- Deezer

    /// <summary>L'agent connaît Deezer (1.9.0 et suivants) : la carte et le lien sont proposés.</summary>
    [ObservableProperty]
    private bool _deezerSupported;

    /// <summary>L'agent ne connaît pas Deezer : on le dit au lieu d'une carte vide.</summary>
    [ObservableProperty]
    private bool _deezerUnsupported;

    [ObservableProperty]
    private string _deezerState = "";

    [ObservableProperty]
    private bool _deezerStuck;

    [ObservableProperty]
    private bool _deezerRejected;

    [ObservableProperty]
    private bool _canDisconnectDeezer;

    [ObservableProperty]
    private bool _isDeezerBusy;

    [ObservableProperty]
    private string _deezerMessage = "";

    [ObservableProperty]
    private bool _deezerMessageIsError;

    // ---------------------------------------------------------------- Deezer dans la maison (agent 1.10.0)

    /// <summary>Chaque enceinte STR de la maison et sa connexion Deezer, celle-ci d'abord.</summary>
    public System.Collections.ObjectModel.ObservableCollection<DeezerHouseholdRow> Household { get; } = new();

    /// <summary>L'agent sait dire où en est Deezer dans la maison : la section est montrée.</summary>
    [ObservableProperty]
    private bool _householdSupported;

    [ObservableProperty]
    private bool _isHouseholdLoading;

    /// <summary>Seule l'enceinte interrogée répond : aucune autre enceinte STR trouvée.</summary>
    [ObservableProperty]
    private bool _householdAlone;

    /// <summary>Au moins deux enceintes peuvent recevoir la connexion : « Copier vers toutes ».</summary>
    [ObservableProperty]
    private bool _canCopyToAll;

    /// <summary>Deezer refuse la connexion actuelle et une ancienne du même compte est gardée.</summary>
    [ObservableProperty]
    private bool _canUseOlderLogin;

    [ObservableProperty]
    private string _householdMessage = "";

    [ObservableProperty]
    private bool _householdMessageIsError;

    /// <summary>Une lecture de la maison dépassée par une autre est jetée.</summary>
    private int _householdVersion;

    // ---------------------------------------------------------------- Lien Deezer

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(LinkKind))]
    [NotifyPropertyChangedFor(nameof(HasLinkKind))]
    [NotifyPropertyChangedFor(nameof(CanPlayLink))]
    private string _linkText = "";

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(CanPlayLink))]
    private bool _isLinkBusy;

    [ObservableProperty]
    private string _linkMessage = "";

    [ObservableProperty]
    private bool _linkMessageIsError;

    /// <summary>Ce que le lien désigne, ou ce qui ne va pas avec lui ; vide sans lien.</summary>
    public string LinkKind
    {
        get
        {
            var link = LinkText.Trim();

            if (link.Length == 0)
            {
                return "";
            }

            if (!SoundReborn.Core.Models.DeezerLink.IsPlayable(link))
            {
                return Localization.Get("S_DeezerNotALink");
            }

            return SoundReborn.Core.Models.DeezerLink.KindOf(link) switch
            {
                "playlist" => Localization.Get("L_DeezerKindPlaylist"),
                "album" => Localization.Get("L_DeezerKindAlbum"),
                "track" => Localization.Get("L_DeezerKindTrack"),
                _ => Localization.Get("L_DeezerKindShare"),
            };
        }
    }

    public bool HasLinkKind => LinkKind.Length > 0;

    public bool CanPlayLink => !IsLinkBusy && SoundReborn.Core.Models.DeezerLink.IsPlayable(LinkText);

    // ---------------------------------------------------------------- Garder sur une touche

    [ObservableProperty]
    private bool _isKeepBusy;

    // ---------------------------------------------------------------- Page

    /// <summary>La page apparaît : on lit l'état de l'enceinte.</summary>
    public Task OpenAsync()
    {
        IsOpen = true;
        return RefreshAsync();
    }

    /// <summary>La page s'en va : les relectures prévues s'arrêtent.</summary>
    public void Close()
    {
        IsOpen = false;
        CancelFollowUps();
    }

    /// <summary>
    /// Un texte partagé depuis une autre application (Deezer : « Partager »). Le
    /// premier lien Deezer qu'il contient remplit le champ ; sans lien Deezer, on
    /// le dit, et le champ garde ce qu'il avait.
    /// </summary>
    public void OfferSharedText(string? text)
    {
        var link = SoundReborn.Core.Models.DeezerLink.Find(text);

        if (link is null)
        {
            LinkMessageIsError = true;
            LinkMessage = Localization.Get("S_DeezerShareNoLink");
            return;
        }

        LinkText = link;
        LinkMessageIsError = false;
        LinkMessage = Localization.Get("S_DeezerShareReceived");
    }

    // ---------------------------------------------------------------- Lecture de l'état

    [RelayCommand(AllowConcurrentExecutions = true)]
    private async Task RefreshAsync()
    {
        var version = ++_loadVersion;
        var device = Device;
        var agent = device?.Str;

        SpeakerName = device?.Endpoint.DisplayName ?? "";
        HasAgent = agent is not null;
        NoAgentNote = device is null
            ? Localization.Get("S_NoSpeaker")
            : agent is null ? Localization.Get("S_StreamingNeedsAgent") : "";

        if (agent is null)
        {
            ClearSpotify();
            ClearDeezer();
            DeezerSupported = false;
            DeezerUnsupported = false;
            ClearHousehold();
            return;
        }

        IsLoading = true;

        try
        {
            var spotify = ReadSpotifyAsync(agent);
            var deezer = ReadDeezerAsync(agent);
            await Task.WhenAll(spotify, deezer).ConfigureAwait(true);

            if (version != _loadVersion)
            {
                return;
            }

            ApplySpotify(spotify.Result);
            ApplyDeezerRead(deezer.Result);

            // La maison se lit à part : l'agent interroge chaque enceinte, ce qui peut
            // prendre plus longtemps que le reste de la page.
            if (deezer.Result is not null)
            {
                _ = LoadHouseholdAsync(agent);
            }
            else
            {
                ClearHousehold();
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

    private static async Task<StrSpotifyInfo?> ReadSpotifyAsync(StrApiClient agent)
    {
        try
        {
            return await agent.GetSpotifyInfoAsync().ConfigureAwait(false);
        }
        catch (Exception)
        {
            return null;
        }
    }

    private static async Task<StrDeezerState?> ReadDeezerAsync(StrApiClient agent)
    {
        try
        {
            return await agent.GetDeezerStateAsync().ConfigureAwait(false);
        }
        catch (Exception)
        {
            return null;
        }
    }

    // ---------------------------------------------------------------- Spotify

    private void ClearSpotify()
    {
        SpotifyState = "";
        HasSpotifyRefusal = false;
        SpotifyRefusal = "";
        SpotifyRefusalHelp = "";
    }

    /// <summary>
    /// L'état du Spotify de STR sur l'enceinte. Les phrases du refus sont celles
    /// des applications de STR : un compte gratuit n'a pas la même explication
    /// qu'un compte Premium que Spotify refuse.
    /// </summary>
    private void ApplySpotify(StrSpotifyInfo? info)
    {
        if (info is null)
        {
            ClearSpotify();
            SpotifyState = Localization.Get("S_SpotifyNoEngine");
            return;
        }

        var account = info.AccountLabel;

        if (account.Length == 0)
        {
            SpotifyState = Localization.Get("S_SpotifyNoAccount");
        }
        else
        {
            var plan = info.IsPremium ? Localization.Get("L_SpotifyPlanPremium")
                : info.IsFree ? Localization.Get("L_SpotifyPlanFree")
                : "";

            SpotifyState = plan.Length == 0
                ? Localization.Get("S_SpotifyAccount", account)
                : Localization.Get("S_SpotifyAccountPlan", account, plan);
        }

        HasSpotifyRefusal = info.IsRefused;

        if (!info.IsRefused)
        {
            SpotifyRefusal = "";
            SpotifyRefusalHelp = "";
            return;
        }

        // Le nom n'est donné que pour un refus mémorisé par l'enceinte.
        var name = info.AccountRefused ? info.AccountRefusedName : "";

        if (info.IsFree)
        {
            SpotifyRefusal = name.Length > 0
                ? Localization.Get("S_SpotifyRefusedFreeNamed", name)
                : Localization.Get("S_SpotifyRefusedFree");
            SpotifyRefusalHelp = Localization.Get("S_SpotifyRefusedFreeWhy") + " " + Localization.Get("S_SpotifyRefusedFreeTry");
        }
        else
        {
            SpotifyRefusal = name.Length > 0
                ? Localization.Get("S_SpotifyRefusedNamed", name)
                : Localization.Get("S_SpotifyRefused");
            SpotifyRefusalHelp = Localization.Get("S_SpotifyRefusedWhy") + " " + Localization.Get("S_SpotifyRefusedTry");
        }
    }

    /// <summary>
    /// Ouvre l'application Spotify : c'est là qu'on choisit l'enceinte (l'entrée qui
    /// se termine par « (STR) ») et qu'on lance une playlist.
    /// </summary>
    [RelayCommand]
    private async Task OpenSpotifyAsync()
    {
        SpotifyMessage = "";

        try
        {
            if (await Launcher.Default.TryOpenAsync(new Uri("spotify:")).ConfigureAwait(true))
            {
                return;
            }
        }
        catch (Exception)
        {
            // Pas d'application pour ce lien : on le dit ci-dessous.
        }

        SpotifyMessageIsError = true;
        SpotifyMessage = Localization.Get("S_SpotifyNotInstalled");
    }

    // ---------------------------------------------------------------- Deezer : vote

    /// <summary>
    /// L'idée « ST Reborn » dans la communauté Deezer, celle que la carte Deezer de
    /// STR (1.11.0) demande de soutenir. Une seule idée, pour que les votes ne se
    /// dispersent pas.
    /// </summary>
    public const string DeezerIdeaUrl =
        "https://en.deezercommunity.com/ideas/let-subscribers-use-their-own-deezer-account-on-bose-soundtouch-speakers-again-83639";

    /// <summary>Ouvre l'idée dans le navigateur, pour voter et commenter.</summary>
    [RelayCommand]
    private async Task OpenDeezerVoteAsync()
    {
        DeezerMessage = "";

        try
        {
            await Launcher.Default.OpenAsync(new Uri(DeezerIdeaUrl)).ConfigureAwait(true);
        }
        catch (Exception ex)
        {
            DeezerMessageIsError = true;
            DeezerMessage = ErrorText(ex);
        }
    }

    // ---------------------------------------------------------------- Deezer : carte

    private void ClearDeezer()
    {
        DeezerState = "";
        DeezerStuck = false;
        DeezerRejected = false;
        CanDisconnectDeezer = false;
    }

    /// <summary>Une lecture de l'état : sans réponse lisible, l'agent ne connaît pas Deezer.</summary>
    private void ApplyDeezerRead(StrDeezerState? state)
    {
        if (state is null || !state.IsKnown)
        {
            ClearDeezer();
            DeezerSupported = false;
            DeezerUnsupported = true;
            return;
        }

        DeezerSupported = true;
        DeezerUnsupported = false;
        ApplyDeezer(state);
    }

    private void ApplyDeezer(StrDeezerState state)
    {
        DeezerState = DescribeDeezer(state);
        DeezerStuck = state.IsStuck;
        DeezerRejected = state.ShowRejected;
        CanDisconnectDeezer = state.CanDisconnect;
    }

    /// <summary>Le nom de l'état que l'agent a décidé, avec les phrases de la page téléphone de STR.</summary>
    public static string DescribeDeezer(StrDeezerState state) => state.State switch
    {
        StrDeezerState.Connected => state.Account.Length > 0
            ? Localization.Get("S_DeezerConnected", state.Account)
            : Localization.Get("S_DeezerConnectedNoName"),
        StrDeezerState.Connecting => Localization.Get("S_DeezerConnecting"),
        StrDeezerState.Failed => state.Reason switch
        {
            "refused" => Localization.Get("S_DeezerRefused", state.Detail),
            "no-answer" => Localization.Get("S_DeezerNoAnswer"),
            _ => Localization.Get("S_DeezerNotReady", state.Detail),
        },
        StrDeezerState.Unavailable => Localization.Get("S_DeezerUnavailableState"),
        StrDeezerState.NotConnected => Localization.Get("S_DeezerNotConnected"),
        _ => Localization.Get("S_DeezerUnknown"),
    };

    /// <summary>
    /// « Vérifier à nouveau » : quand l'agent garde une connexion Deezer que
    /// l'enceinte a perdue, il la lui rend. L'enceinte met jusqu'à une minute et
    /// demie à se reconnecter : la carte se relit alors d'elle-même.
    /// </summary>
    [RelayCommand]
    private async Task RecheckDeezerAsync()
    {
        var agent = Device?.Str;

        if (agent is null || IsDeezerBusy)
        {
            return;
        }

        IsDeezerBusy = true;
        DeezerMessage = "";

        try
        {
            StrDeezerState state;

            try
            {
                state = await agent.RecheckDeezerAsync().ConfigureAwait(true);
            }
            catch (Exception)
            {
                // Comme la page téléphone : sans réponse à la vérification, on relit l'état.
                state = await agent.GetDeezerStateAsync().ConfigureAwait(true);
            }

            if (!ReferenceEquals(agent, Device?.Str))
            {
                return;
            }

            ApplyDeezerRead(state);

            if (state.RecreateRan)
            {
                ScheduleFollowUps(agent);
            }
        }
        catch (Exception ex)
        {
            DeezerMessageIsError = true;
            DeezerMessage = AgentMessage(ex);
        }
        finally
        {
            IsDeezerBusy = false;
        }

        if (HouseholdSupported && ReferenceEquals(agent, Device?.Str))
        {
            _ = LoadHouseholdAsync(agent);
        }
    }

    /// <summary>
    /// « Déconnecter » : l'enceinte oublie son compte Deezer. Sans le cloud Bose,
    /// aucun compte ne pourra être relié ensuite : on demande d'abord.
    /// </summary>
    [RelayCommand]
    private async Task DisconnectDeezerAsync()
    {
        var agent = Device?.Str;

        if (agent is null || IsDeezerBusy)
        {
            return;
        }

        var sure = await Shell.Current.DisplayAlertAsync(
            Localization.Get("L_DeezerDisconnectTitle"),
            Localization.Get("S_DeezerDisconnectConfirm"),
            Localization.Get("L_DeezerDisconnect"),
            Localization.Get("L_Cancel")).ConfigureAwait(true);

        if (!sure)
        {
            return;
        }

        IsDeezerBusy = true;
        DeezerMessage = "";

        try
        {
            await agent.DisconnectDeezerAsync().ConfigureAwait(true);
            DeezerMessageIsError = false;
            DeezerMessage = Localization.Get("S_DeezerDisconnected");
        }
        catch (Exception ex)
        {
            DeezerMessageIsError = true;
            DeezerMessage = Localization.Get("S_DeezerDisconnectFailed", AgentMessage(ex));
        }
        finally
        {
            IsDeezerBusy = false;
        }

        // Ce que l'enceinte dit maintenant, réussite ou non.
        if (ReferenceEquals(agent, Device?.Str))
        {
            ApplyDeezerRead(await ReadDeezerAsync(agent).ConfigureAwait(true));

            if (HouseholdSupported)
            {
                _ = LoadHouseholdAsync(agent);
            }
        }
    }

    // ---------------------------------------------------------------- Deezer dans la maison

    private void ClearHousehold()
    {
        _householdVersion++;
        Household.Clear();
        HouseholdSupported = false;
        IsHouseholdLoading = false;
        HouseholdAlone = false;
        CanCopyToAll = false;
        CanUseOlderLogin = false;
        HouseholdMessage = "";
    }

    /// <summary>
    /// Lit GET /api/deezer/household. Un agent plus ancien répond 404 : la section
    /// reste cachée. Une autre erreur est dite dans la section.
    /// </summary>
    private async Task LoadHouseholdAsync(StrApiClient agent)
    {
        var version = ++_householdVersion;
        IsHouseholdLoading = true;

        try
        {
            var household = await agent.GetDeezerHouseholdAsync().ConfigureAwait(true);

            if (version != _householdVersion || !ReferenceEquals(agent, Device?.Str))
            {
                return;
            }

            HouseholdSupported = true;
            ApplyHousehold(household);
        }
        catch (Exception ex)
        {
            if (version != _householdVersion || !ReferenceEquals(agent, Device?.Str))
            {
                return;
            }

            if (ex is SpeakerException { StatusCode: System.Net.HttpStatusCode.NotFound })
            {
                ClearHousehold();
                return;
            }

            HouseholdSupported = true;
            Household.Clear();
            HouseholdAlone = false;
            CanCopyToAll = false;
            CanUseOlderLogin = false;
            HouseholdMessageIsError = true;
            HouseholdMessage = Localization.Get("S_DeezerHouseholdFailed", AgentMessage(ex));
        }
        finally
        {
            if (version == _householdVersion)
            {
                IsHouseholdLoading = false;
            }
        }
    }

    private void ApplyHousehold(StrDeezerHousehold household)
    {
        Household.Clear();

        var selfName = household.Speakers.FirstOrDefault(s => s.Self)?.Name ?? SpeakerName;

        foreach (var speaker in household.Speakers)
        {
            Household.Add(new DeezerHouseholdRow(speaker, selfName, CopyToAsync));
        }

        HouseholdAlone = household.Speakers.All(s => s.Self);
        CanCopyToAll = household.Speakers.Count(s => !s.Self && s.CanCopy) >= 2;
        CanUseOlderLogin = household.Speakers.Any(s => s.Self && s.CanUseOlder);
    }

    private Task CopyToAsync(DeezerHouseholdRow row) => CopyAsync(row.Id);

    /// <summary>« Copier vers toutes » : chaque enceinte du même compte dont Deezer ne fonctionne pas.</summary>
    [RelayCommand]
    private Task CopyDeezerToAllAsync() => CopyAsync(null);

    /// <summary>Envoie la connexion gardée par cette enceinte à une autre (ou à toutes), puis relit la maison.</summary>
    private async Task CopyAsync(string? target)
    {
        var agent = Device?.Str;

        if (agent is null || IsDeezerBusy)
        {
            return;
        }

        IsDeezerBusy = true;
        HouseholdMessage = "";

        try
        {
            var result = await agent.CopyDeezerLoginAsync(target).ConfigureAwait(true);

            if (!ReferenceEquals(agent, Device?.Str))
            {
                return;
            }

            HouseholdMessageIsError = result.Copied == 0;
            HouseholdMessage = result.Results.Count == 0
                ? Localization.Get("S_DeezerCopyNone")
                : string.Join("\n", result.Results.Select(DescribeCopy));
        }
        catch (Exception ex)
        {
            HouseholdMessageIsError = true;
            HouseholdMessage = DescribeDeezerRefusal(ex);
        }
        finally
        {
            IsDeezerBusy = false;
        }

        if (ReferenceEquals(agent, Device?.Str))
        {
            _ = LoadHouseholdAsync(agent);
        }
    }

    /// <summary>
    /// « Utiliser l'ancienne connexion » : Deezer refuse la connexion actuelle, l'agent
    /// remet la précédente du même compte et la rend à l'enceinte.
    /// </summary>
    [RelayCommand]
    private async Task UseOlderDeezerLoginAsync()
    {
        var agent = Device?.Str;

        if (agent is null || IsDeezerBusy)
        {
            return;
        }

        IsDeezerBusy = true;
        DeezerMessage = "";

        try
        {
            var state = await agent.UseOlderDeezerLoginAsync().ConfigureAwait(true);

            if (!ReferenceEquals(agent, Device?.Str))
            {
                return;
            }

            ApplyDeezerRead(state);
            DeezerMessageIsError = false;
            DeezerMessage = Localization.Get("S_DeezerOlderDone");
            ScheduleFollowUps(agent);
        }
        catch (Exception ex)
        {
            DeezerMessageIsError = true;
            DeezerMessage = DescribeDeezerRefusal(ex);
        }
        finally
        {
            IsDeezerBusy = false;
        }

        if (ReferenceEquals(agent, Device?.Str))
        {
            _ = LoadHouseholdAsync(agent);
        }
    }

    /// <summary>Ce qu'est devenue une cible de la copie, en clair.</summary>
    public static string DescribeCopy(StrDeezerCopyOutcome outcome)
    {
        var name = outcome.Name.Length > 0 ? outcome.Name : outcome.Id;

        return outcome.Kind switch
        {
            StrDeezerCopyOutcome.Accepted => Localization.Get("S_DeezerCopyAccepted", name),
            "refused" => Localization.Get("S_DeezerCopyRefused", name, outcome.Detail.Length > 0 ? outcome.Detail : "?"),
            "not-needed" => Localization.Get("S_DeezerCopyNotNeeded", name),
            "hash-mismatch" => Localization.Get("S_DeezerCopyOtherAccount", name),
            "unreachable" => Localization.Get("S_DeezerCopyUnreachable", name),
            "old-agent" => Localization.Get("S_DeezerCopyOldAgent", name),
            _ => Localization.Get("S_DeezerCopyOther", name, outcome.Outcome),
        };
    }

    /// <summary>Les refus de la copie et de l'ancienne connexion que l'on sait nommer ; sinon la phrase de l'agent.</summary>
    private static string DescribeDeezerRefusal(Exception ex) => DeezerRefusalCode(ex) switch
    {
        "no-kept-login" => Localization.Get("S_DeezerCopyNoLogin"),
        "own-login-rejected" => Localization.Get("S_DeezerCopyOwnRejected"),
        "busy" => Localization.Get("S_DeezerCopyBusy"),
        "unknown-target" => Localization.Get("S_DeezerCopyUnknownTarget"),
        "not-refused" => Localization.Get("S_DeezerOlderNotRefused"),
        "no-older-login" => Localization.Get("S_DeezerOlderNone"),
        _ => AgentMessage(ex),
    };

    /// <summary>Le code d'un refus : « code » du corps, sinon « error » quand c'est un seul mot.</summary>
    internal static string? DeezerRefusalCode(Exception ex)
    {
        if (StrRefusal.From(ex) is { } refusal)
        {
            return refusal.Code;
        }

        if (ex is not SpeakerException { ResponseBody: { } body } || string.IsNullOrWhiteSpace(body))
        {
            return null;
        }

        try
        {
            using var document = System.Text.Json.JsonDocument.Parse(body);

            if (document.RootElement.ValueKind == System.Text.Json.JsonValueKind.Object &&
                document.RootElement.TryGetProperty("error", out var error) &&
                error.ValueKind == System.Text.Json.JsonValueKind.String)
            {
                var text = (error.GetString() ?? "").Trim().ToLowerInvariant();
                return System.Text.RegularExpressions.Regex.IsMatch(text, "^[a-z-]+$") ? text : null;
            }
        }
        catch (System.Text.Json.JsonException)
        {
            var text = body.Trim().ToLowerInvariant();
            return System.Text.RegularExpressions.Regex.IsMatch(text, "^[a-z-]+$") ? text : null;
        }

        return null;
    }

    private void ScheduleFollowUps(StrApiClient agent)
    {
        CancelFollowUps();

        var cts = new CancellationTokenSource();
        _followUps = cts;
        _ = FollowUpAsync(agent, cts.Token);
    }

    private async Task FollowUpAsync(StrApiClient agent, CancellationToken ct)
    {
        try
        {
            var elapsed = TimeSpan.Zero;

            foreach (var at in RecheckFollowUps)
            {
                var wait = at - elapsed;

                if (wait > TimeSpan.Zero)
                {
                    await Task.Delay(wait, ct).ConfigureAwait(true);
                }

                elapsed = at;

                if (ct.IsCancellationRequested || !ReferenceEquals(agent, Device?.Str))
                {
                    return;
                }

                var state = await ReadDeezerAsync(agent).ConfigureAwait(true);

                if (ct.IsCancellationRequested || !ReferenceEquals(agent, Device?.Str))
                {
                    return;
                }

                ApplyDeezerRead(state);
            }
        }
        catch (OperationCanceledException)
        {
            // Page fermée ou nouvelle vérification : ces relectures n'ont plus lieu d'être.
        }
    }

    private void CancelFollowUps()
    {
        _followUps?.Cancel();
        _followUps = null;
    }

    // ---------------------------------------------------------------- Deezer : lien

    /// <summary>Colle le presse-papiers dans le champ du lien (le premier lien Deezer qu'il contient, s'il y en a un).</summary>
    [RelayCommand]
    private async Task PasteLinkAsync()
    {
        string? text = null;

        try
        {
            text = await Clipboard.Default.GetTextAsync().ConfigureAwait(true);
        }
        catch (Exception)
        {
            // Presse-papiers illisible : comme vide.
        }

        if (string.IsNullOrWhiteSpace(text))
        {
            LinkMessageIsError = true;
            LinkMessage = Localization.Get("S_ClipboardEmpty");
            return;
        }

        LinkText = SoundReborn.Core.Models.DeezerLink.Find(text) ?? text.Trim();
        LinkMessage = "";
    }

    /// <summary>Fait jouer le lien par le client Deezer de l'enceinte.</summary>
    [RelayCommand]
    private async Task PlayLinkAsync()
    {
        var agent = Device?.Str;
        var link = LinkText.Trim();

        if (agent is null || IsLinkBusy)
        {
            return;
        }

        if (!SoundReborn.Core.Models.DeezerLink.IsPlayable(link))
        {
            LinkMessageIsError = true;
            LinkMessage = Localization.Get("S_DeezerNotALink");
            return;
        }

        IsLinkBusy = true;
        LinkMessageIsError = false;
        LinkMessage = Localization.Get("S_DeezerStarting");

        try
        {
            var played = await agent.PlayDeezerAsync(link).ConfigureAwait(true);
            var name = played.Name.Length > 0 ? played.Name : "Deezer";

            LinkMessageIsError = false;
            LinkMessage = Localization.Get("S_DeezerStarted", name);
        }
        catch (Exception ex)
        {
            LinkMessageIsError = true;
            LinkMessage = StrRefusal.From(ex)?.Code switch
            {
                "deezer-not-linked" => Localization.Get("S_DeezerNotLinked"),
                "native-service-unavailable" => Localization.Get("S_DeezerServiceUnavailable"),
                "deezer-link-unresolved" => Localization.Get("S_DeezerUnresolved"),
                _ => Localization.Get("S_DeezerPlayFailed", AgentMessage(ex)),
            };
        }
        finally
        {
            IsLinkBusy = false;
        }
    }

    // ---------------------------------------------------------------- Garder sur une touche

    /// <summary>
    /// Garde ce que l'enceinte joue sur une touche choisie : une playlist Spotify ou
    /// Deezer, mais aussi une radio ou un dossier de la bibliothèque. Même chemin
    /// que « Garder ce qui joue sur une touche » de l'onglet Lecture.
    /// </summary>
    [RelayCommand]
    private async Task KeepPlayingAsync()
    {
        var device = Device;

        if (device is null)
        {
            IsError = true;
            StatusMessage = Localization.Get("S_NoSpeaker");
            return;
        }

        if (device.Str is not { } agent)
        {
            IsError = true;
            StatusMessage = Localization.Get("S_NeedAgentKeep");
            return;
        }

        if (IsKeepBusy)
        {
            return;
        }

        IsKeepBusy = true;

        try
        {
            var slot = await _presets.PickSlotAsync(Localization.Get("L_KeepPlayingTitle")).ConfigureAwait(true);

            if (slot is not { } key)
            {
                return;
            }

            var playing = await device.GetNowPlayingAsync().ConfigureAwait(true);
            var kept = await agent.KeepPlayingAsync(key, playing).ConfigureAwait(true);

            await _presets.RevealSlotAsync(key).ConfigureAwait(true);

            var name = kept.Name.Length > 0 ? kept.Name : playing.DisplayTitle;
            ShowInfo(Localization.Get(kept.Unchanged ? "S_KeptAlready" : "S_Kept", name, PresetKeys.Label(key)));
        }
        catch (SpeakerException ex) when (ex.StatusCode is { } code && (int)code == 422)
        {
            IsError = true;
            StatusMessage = Localization.Get("S_NothingToKeep");
        }
        catch (Exception ex) when (IsKnownRefusal(ex))
        {
            ShowError(ex);
        }
        catch (Exception ex)
        {
            IsError = true;
            StatusMessage = Localization.Get("S_KeepFailed", AgentMessage(ex));
        }
        finally
        {
            IsKeepBusy = false;
        }
    }
}

/// <summary>Une enceinte de la maison et sa connexion Deezer, comme la zone Deezer de STR.</summary>
public sealed class DeezerHouseholdRow
{
    private readonly Func<DeezerHouseholdRow, Task> _copy;

    public DeezerHouseholdRow(StrDeezerHouseholdSpeaker speaker, string selfName, Func<DeezerHouseholdRow, Task> copy)
    {
        _copy = copy;
        Id = speaker.Id;
        IsSelf = speaker.Self;
        CanCopy = !speaker.Self && speaker.CanCopy;

        var name = speaker.Name.Length > 0 ? speaker.Name : speaker.Id;
        Name = speaker.Self ? Localization.Get("L_DeezerHhThisSpeaker", name) : name;
        StateText = DescribeState(speaker);
        Detail = DescribeDetail(speaker, selfName);
        CopyCommand = new AsyncRelayCommand(() => _copy(this));
    }

    public string Id { get; }

    public string Name { get; }

    public bool IsSelf { get; }

    public string StateText { get; }

    /// <summary>Compte et origine de la connexion ; vide quand il n'y a rien à dire.</summary>
    public string Detail { get; }

    public bool HasDetail => Detail.Length > 0;

    /// <summary>« Copier ici » : même compte, et Deezer ne fonctionne pas sur cette enceinte.</summary>
    public bool CanCopy { get; }

    public IAsyncRelayCommand CopyCommand { get; }

    public static string DescribeState(StrDeezerHouseholdSpeaker speaker) => speaker.State switch
    {
        StrDeezerHouseholdSpeaker.Works => Localization.Get("L_DeezerHhWorks"),
        StrDeezerHouseholdSpeaker.Connecting => Localization.Get("L_DeezerHhConnecting"),
        StrDeezerHouseholdSpeaker.NoLogin => Localization.Get("L_DeezerHhNoLogin"),
        StrDeezerHouseholdSpeaker.Refused => Localization.Get("L_DeezerHhRefused"),
        StrDeezerHouseholdSpeaker.NotSetUp => Localization.Get("L_DeezerHhNotSetUp"),
        _ => speaker.Why switch
        {
            "unreachable" => Localization.Get("L_DeezerHhUnreachable"),
            "old-agent" => Localization.Get("L_DeezerHhOldAgent"),
            _ => Localization.Get("L_DeezerHhUnknown"),
        },
    };

    public static string DescribeDetail(StrDeezerHouseholdSpeaker speaker, string selfName)
    {
        var parts = new List<string>();

        if (!speaker.Self)
        {
            if (speaker.Account == "same")
            {
                parts.Add(Localization.Get("L_DeezerHhSameAccount", selfName));
            }
            else if (speaker.Account == "other")
            {
                parts.Add(Localization.Get("L_DeezerHhOtherAccount"));
            }
        }

        if (speaker.From == "peer" && speaker.FromName.Length > 0)
        {
            parts.Add(Localization.Get("L_DeezerHhFromPeer", speaker.FromName));
        }
        else if (speaker.From == "restored")
        {
            parts.Add(Localization.Get("L_DeezerHhRestored"));
        }

        return string.Join(" · ", parts);
    }
}
