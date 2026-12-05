using System.Net;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SoundReborn.Core;
using SoundReborn.Core.Models;
using SoundRebornRemote.App.Services;

namespace SoundRebornRemote.App.ViewModels;

/// <summary>
/// Lecture aléatoire et répétition d'un dossier de la bibliothèque qui joue sur
/// l'enceinte (la file de lecture de l'agent : un dossier lancé depuis
/// l'application, une carte « Écoutés récemment », une touche portant un dossier).
/// Les mêmes boutons que pour le Spotify de STR, dans la carte « En ce moment ».
///
/// C'est la réponse de GET /api/queue (« active ») qui décide : les boutons ne
/// s'affichent que pendant qu'une file joue. Rien pour la radio, Spotify, le
/// Bluetooth ou l'entrée AUX. L'agent retient le réglage pour les dossiers
/// suivants, touches comprises.
///
/// Sa propre vue-modèle, alimentée par celle de la lecture à chaque état reçu.
/// </summary>
public sealed partial class LibraryQueueViewModel : BaseViewModel
{
    /// <summary>Relecture de la file pendant la lecture : un réglage changé ailleurs, une file terminée.</summary>
    public static TimeSpan RefreshInterval { get; set; } = TimeSpan.FromSeconds(20);

    /// <summary>Sources où une file de l'agent ne peut pas jouer : la file n'y est pas demandée.</summary>
    private static readonly HashSet<string> ForeignSources = new(StringComparer.OrdinalIgnoreCase)
    {
        "BLUETOOTH", "AUX", "PRODUCT", "AIRPLAY", "TUNEIN", "DEEZER",
    };

    /// <summary>Enceintes dont l'agent ne connaît pas /api/queue (404) : plus rien n'y est demandé.</summary>
    private readonly HashSet<string> _unsupported = new(StringComparer.OrdinalIgnoreCase);

    private string? _host;
    private string _trackKey = "";
    private bool _candidate;
    private DateTime _readAt = DateTime.MinValue;

    /// <summary>Change à chaque enceinte et à chaque réglage : une lecture plus ancienne est ignorée.</summary>
    private int _version;

    public LibraryQueueViewModel(SpeakerManager speakers) : base(speakers)
    {
    }

    /// <summary>Les boutons 🔀 et 🔁 : une file de l'agent joue sur l'enceinte.</summary>
    [ObservableProperty]
    private bool _showModes;

    [ObservableProperty]
    private bool _isShuffle;

    /// <summary>off, all (tout le dossier) ou one (la piste).</summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsRepeatOn), nameof(IsRepeatOne), nameof(IsRepeatAll))]
    private string _repeatMode = StrQueueState.RepeatOff;

    public bool IsRepeatOn => RepeatMode != StrQueueState.RepeatOff;

    public bool IsRepeatOne => RepeatMode == StrQueueState.RepeatOne;

    /// <summary>L'icône sans le « 1 » : répétition coupée ou de tout le dossier.</summary>
    public bool IsRepeatAll => RepeatMode != StrQueueState.RepeatOne;

    /// <summary>La raison d'un refus. Vide le reste du temps.</summary>
    [ObservableProperty]
    private string _note = "";

    [ObservableProperty]
    private bool _noteIsError;

    /// <summary>Appelé par la vue-modèle de la lecture à chaque état reçu de l'enceinte.</summary>
    public void Update(SpeakerDevice? device, NowPlaying nowPlaying)
    {
        var host = device?.Host;

        if (!string.Equals(host, _host, StringComparison.OrdinalIgnoreCase))
        {
            // Autre enceinte : rien de la précédente ne vaut ici.
            _host = host;
            _trackKey = "";
            _version++;
            ShowModes = false;
            Note = "";
            NoteIsError = false;
        }

        _candidate = device?.Str is not null &&
                     host is not null &&
                     !_unsupported.Contains(host) &&
                     MayBeQueue(nowPlaying);

        if (!_candidate)
        {
            _trackKey = "";
            ShowModes = false;
            return;
        }

        // La file est relue à chaque piste (un dossier qui commence, la piste
        // suivante), pas à chaque état reçu.
        var key = string.Join('|', nowPlaying.Track, nowPlaying.Content?.Location, nowPlaying.Content?.ItemName);

        if (!string.Equals(key, _trackKey, StringComparison.Ordinal))
        {
            _trackKey = key;
            Note = "";
            NoteIsError = false;
            _ = ReadAsync();
        }
    }

    /// <summary>Appelé par la minuterie de l'onglet Lecture : relit la file de loin en loin.</summary>
    public void Tick()
    {
        if (_candidate && !IsBusy && DateTime.UtcNow - _readAt >= RefreshInterval)
        {
            _ = ReadAsync();
        }
    }

    /// <summary>
    /// Ce qui peut être une file de l'agent : l'enceinte joue, et ni Spotify, ni une
    /// radio relayée par l'agent (« /stream/ »), ni une entrée de l'enceinte.
    /// </summary>
    public static bool MayBeQueue(NowPlaying nowPlaying)
    {
        if (nowPlaying.IsIdle || SpotifyLikeViewModel.IsSpotify(nowPlaying))
        {
            return false;
        }

        if (ForeignSources.Contains(nowPlaying.Source ?? "") ||
            ForeignSources.Contains(nowPlaying.Content?.Source ?? ""))
        {
            return false;
        }

        var location = nowPlaying.Content?.Location ?? "";
        return !location.Contains("/stream/", StringComparison.OrdinalIgnoreCase) &&
               !location.Contains("/spotify/", StringComparison.OrdinalIgnoreCase);
    }

    [RelayCommand]
    private Task ToggleShuffleAsync()
        => SetAsync(str => str.SetQueueShuffleAsync(!IsShuffle));

    /// <summary>Aucune répétition → tout le dossier → la piste → aucune.</summary>
    [RelayCommand]
    private Task StepRepeatAsync()
        => SetAsync(str => str.SetQueueRepeatAsync(StrQueueState.NextRepeat(RepeatMode)));

    private async Task ReadAsync()
    {
        var host = _host;

        if (Device?.Str is not { } str || host is null)
        {
            return;
        }

        _readAt = DateTime.UtcNow;
        var version = _version;

        try
        {
            var state = await str.GetQueueAsync().ConfigureAwait(true);

            // Un réglage envoyé entre-temps, ou une autre enceinte : cette lecture est dépassée.
            if (version != _version || IsBusy)
            {
                return;
            }

            Apply(state);
        }
        catch (SpeakerException ex) when (ex.StatusCode == HttpStatusCode.NotFound)
        {
            // Agent sans file de lecture : plus de question à cette enceinte.
            if (version == _version)
            {
                _unsupported.Add(host);
                _candidate = false;
                ShowModes = false;
            }
        }
        catch (Exception)
        {
            // Agent muet : les boutons gardent ce qu'ils montraient.
        }
    }

    private async Task SetAsync(Func<StrApiClient, Task<StrQueueState>> send)
    {
        if (IsBusy || Device?.Str is not { } str || !ShowModes)
        {
            return;
        }

        IsBusy = true;
        _version++;
        var version = _version;

        try
        {
            var state = await send(str).ConfigureAwait(true);

            if (version == _version)
            {
                Apply(state);
                Note = "";
                NoteIsError = false;
            }
        }
        catch (SpeakerException)
        {
            NoteIsError = true;
            Note = Localization.Get("S_QueueModeFailed");
        }
        catch (Exception)
        {
            NoteIsError = true;
            Note = Localization.Get("S_LikedUnreachable");
        }
        finally
        {
            IsBusy = false;
        }
    }

    private void Apply(StrQueueState state)
    {
        ShowModes = state.Active && _candidate;

        if (state.Active)
        {
            IsShuffle = state.Shuffle;
            RepeatMode = state.Repeat;
        }
    }
}
