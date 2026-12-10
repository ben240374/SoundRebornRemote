using System.Collections.ObjectModel;
using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SoundReborn.Core;
using SoundReborn.Core.Models;
using SoundRebornRemote.App.Services;

namespace SoundRebornRemote.App.ViewModels;

/// <summary>Une pastille de couleur de l'éditeur.</summary>
public sealed partial class SceneColorOption : ObservableObject
{
    public required int Index { get; init; }

    public string Hex => SceneColors.Hex(Index);

    [ObservableProperty]
    private bool _isSelected;
}

/// <summary>Une enceinte proposée dans l'éditeur : cochée, principale, son volume.</summary>
public sealed partial class SceneSpeakerOption : ObservableObject
{
    public required SceneSpeaker Speaker { get; init; }

    /// <summary>Vrai quand le téléphone la connaît encore ; sinon elle est gardée telle quelle.</summary>
    public required bool IsKnown { get; init; }

    public string Name => IsKnown ? Speaker.Name : Localization.Get("L_SceneSpeakerGone", Speaker.Name);

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(ShowVolume))]
    [NotifyPropertyChangedFor(nameof(CanBeMain))]
    private bool _isChecked;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(CanBeMain))]
    private bool _isMain;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(VolumeText))]
    private double _volume = SceneEditorViewModel.DefaultVolume;

    /// <summary>Le curseur se montre quand l'éditeur règle les volumes et que l'enceinte est cochée.</summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(ShowVolume))]
    private bool _setsVolumes;

    public bool ShowVolume => IsChecked && SetsVolumes;

    /// <summary>« Principale » se propose sur une enceinte cochée qui ne l'est pas déjà.</summary>
    public bool CanBeMain => IsChecked && !IsMain;

    public string VolumeText => ((int)Math.Round(Volume)).ToString(CultureInfo.InvariantCulture);
}

/// <summary>Un choix de contenu : touche, station, Spotify, reprise, ou ce qui a été gardé.</summary>
public sealed partial class SceneKindOption : ObservableObject
{
    public required string Kind { get; init; }

    public required string Label { get; init; }

    [ObservableProperty]
    private bool _isSelected;
}

/// <summary>
/// L'éditeur d'une ambiance (page modale). Il travaille sur une copie : rien n'est
/// gardé avant « Enregistrer ». « Essayer » lance la copie telle qu'elle est.
/// </summary>
public sealed partial class SceneEditorViewModel : ObservableObject
{
    /// <summary>Volume proposé quand l'ambiance n'en avait pas.</summary>
    public const int DefaultVolume = 25;

    /// <summary>Choix de minuterie, en minutes (0 : aucune).</summary>
    public static readonly int[] SleepChoices = { 0, 15, 30, 45, 60, 90, 120 };

    /// <summary>Contenu « station choisie » : Local et favoris de l'agent dans une seule liste.</summary>
    public const string KindStation = "pick";

    /// <summary>Contenu gardé tel quel (une entrée de l'historique, une station hors des listes).</summary>
    public const string KindCaptured = "captured";

    private readonly ScenesViewModel _owner;
    private readonly PresetsViewModel _presets;
    private readonly SpeakerManager _speakers;
    private readonly Scene _scene;
    private readonly ScenePlay? _captured;
    private readonly List<ScenePlay> _stations = new();
    private readonly List<int> _keySlots = new();

    private SceneEditorViewModel(ScenesViewModel owner, PresetsViewModel presets, SpeakerManager speakers, Scene scene, bool isNew)
    {
        _owner = owner;
        _presets = presets;
        _speakers = speakers;
        _scene = scene;
        IsNew = isNew;
        _name = scene.Name;
        _othersStandby = scene.OthersStandby;

        for (var i = 0; i < SceneColors.Count; i++)
        {
            Colors.Add(new SceneColorOption { Index = i, IsSelected = i == scene.Color });
        }

        BuildSpeakers();
        BuildStations();

        // Ce qu'aucune liste ne sait reproduire (historique, station relevée) reste un choix à part.
        var play = scene.Play;

        if (play.Kind == ScenePlay.Recent ||
            play.Kind == ScenePlay.Station && FindStation(play.Url) < 0)
        {
            _captured = play;
        }

        BuildKinds();
        _kind = play.Kind switch
        {
            ScenePlay.Key => ScenePlay.Key,
            ScenePlay.Spotify => ScenePlay.Spotify,
            ScenePlay.Station when _captured is null => KindStation,
            ScenePlay.Station or ScenePlay.Recent => KindCaptured,
            _ => ScenePlay.Keep,
        };
        _spotifyText = play.Kind == ScenePlay.Spotify ? play.Uri ?? "" : "";
        _selectedStationIndex = play.Kind == ScenePlay.Station ? Math.Max(FindStation(play.Url), _stations.Count > 0 ? 0 : -1) : (_stations.Count > 0 ? 0 : -1);
        _selectedSleepIndex = Math.Max(0, Array.IndexOf(SleepChoices, scene.SleepMinutes));

        if (_selectedSleepIndex == 0 && scene.SleepMinutes > 0)
        {
            // Une valeur hors liste (sauvegarde d'une autre version) : la plus proche au-dessus.
            _selectedSleepIndex = Array.FindIndex(SleepChoices, m => m >= scene.SleepMinutes) is var idx and >= 0 ? idx : SleepChoices.Length - 1;
        }

        BuildKeys(play.Kind == ScenePlay.Key ? play.Slot : 1);
        SyncKindSelection();

        foreach (var label in SleepChoices.Select(SleepLabel))
        {
            SleepLabels.Add(label);
        }
    }

    public static SceneEditorViewModel ForNew(ScenesViewModel owner, PresetsViewModel presets, SpeakerManager speakers, int color)
    {
        var scene = new Scene
        {
            Id = Guid.NewGuid().ToString("N"),
            Name = owner.DefaultName(),
            Color = color,
        };

        // L'enceinte pilotée est proposée d'office.
        if (speakers.SelectedEndpoint is { } current)
        {
            scene.Speakers.Add(new SceneSpeaker { DeviceId = current.DeviceId, Host = current.Host, Name = current.DisplayName });
        }

        return new SceneEditorViewModel(owner, presets, speakers, scene, isNew: true);
    }

    public static SceneEditorViewModel ForEdit(ScenesViewModel owner, PresetsViewModel presets, SpeakerManager speakers, Scene scene)
        => new(owner, presets, speakers, SceneList.Copy(scene), isNew: false);

    /// <summary>La page se ferme (enregistrée, supprimée ou abandonnée).</summary>
    public event EventHandler? Closed;

    public bool IsNew { get; }

    public string Title => Localization.Get(IsNew ? "L_SceneNew" : "L_SceneEditTitle");

    public ObservableCollection<SceneColorOption> Colors { get; } = new();

    public ObservableCollection<SceneSpeakerOption> SpeakerOptions { get; } = new();

    public ObservableCollection<SceneKindOption> Kinds { get; } = new();

    public ObservableCollection<string> KeyLabels { get; } = new();

    public ObservableCollection<string> StationLabels { get; } = new();

    public ObservableCollection<string> SleepLabels { get; } = new();

    [ObservableProperty]
    private string _name;

    /// <summary>Vrai : chaque enceinte cochée prend le volume de son curseur.</summary>
    [ObservableProperty]
    private bool _setsVolumes;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(ShowKeys))]
    [NotifyPropertyChangedFor(nameof(ShowStations))]
    [NotifyPropertyChangedFor(nameof(ShowSpotify))]
    [NotifyPropertyChangedFor(nameof(ShowCaptured))]
    private string _kind;

    [ObservableProperty]
    private int _selectedKeyIndex;

    [ObservableProperty]
    private int _selectedStationIndex;

    [ObservableProperty]
    private string _spotifyText;

    [ObservableProperty]
    private int _selectedSleepIndex;

    [ObservableProperty]
    private bool _othersStandby;

    /// <summary>Le compte rendu (erreur de saisie, résultat de l'essai).</summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasMessage))]
    private string? _message;

    [ObservableProperty]
    private bool _isError;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsIdle))]
    private bool _isBusy;

    public bool IsIdle => !IsBusy;

    public bool HasMessage => !string.IsNullOrEmpty(Message);

    public bool ShowKeys => Kind == ScenePlay.Key;

    public bool ShowStations => Kind == KindStation;

    public bool HasNoStations => _stations.Count == 0;

    public bool ShowSpotify => Kind == ScenePlay.Spotify;

    public bool ShowCaptured => Kind == KindCaptured;

    public string CapturedLabel => _captured switch
    {
        { Kind: ScenePlay.Recent, Entry: { } entry } => entry.DisplayTitle,
        { } play => string.IsNullOrWhiteSpace(play.Name) ? play.Url ?? "" : play.Name!,
        _ => "",
    };

    public bool CanDelete => !IsNew;

    partial void OnSetsVolumesChanged(bool value)
    {
        foreach (var option in SpeakerOptions)
        {
            option.SetsVolumes = value;
        }
    }

    partial void OnKindChanged(string value) => SyncKindSelection();

    // ---------------------------------------------------------------- Commandes

    [RelayCommand]
    private void SelectColor(SceneColorOption? option)
    {
        if (option is null)
        {
            return;
        }

        foreach (var color in Colors)
        {
            color.IsSelected = color == option;
        }
    }

    [RelayCommand]
    private void SelectKind(SceneKindOption? option)
    {
        if (option is not null)
        {
            Kind = option.Kind;
        }
    }

    /// <summary>Cocher ou décocher une enceinte ; la principale passe à la suivante cochée.</summary>
    [RelayCommand]
    private void ToggleSpeaker(SceneSpeakerOption? option)
    {
        if (option is null)
        {
            return;
        }

        option.IsChecked = !option.IsChecked;
        FixMain(option.IsChecked ? null : option);
    }

    /// <summary>« Principale » : l'enceinte qui joue, les autres la suivent.</summary>
    [RelayCommand]
    private void MakeMain(SceneSpeakerOption? option)
    {
        if (option is null || !option.IsChecked)
        {
            return;
        }

        foreach (var other in SpeakerOptions)
        {
            other.IsMain = other == option;
        }

        // Les touches dépendent de l'enceinte principale.
        BuildKeys(CurrentSlot());
    }

    [RelayCommand]
    private async Task SaveAsync()
    {
        var scene = await BuildAsync().ConfigureAwait(true);

        if (scene is null)
        {
            return;
        }

        _owner.Store(scene);
        Closed?.Invoke(this, EventArgs.Empty);
    }

    [RelayCommand]
    private async Task TryAsync()
    {
        var scene = await BuildAsync().ConfigureAwait(true);

        if (scene is null)
        {
            return;
        }

        IsBusy = true;

        try
        {
            var (text, isError) = await _owner.RunSceneAsync(scene).ConfigureAwait(true);
            IsError = isError;
            Message = text;
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private async Task DeleteAsync()
    {
        var go = Localization.Get("L_SceneDelete");
        var answer = await Shell.Current.DisplayActionSheetAsync(
            Localization.Get("L_SceneDeleteQuestion", string.IsNullOrWhiteSpace(Name) ? _scene.Name : Name.Trim()),
            Localization.Get("L_Cancel"),
            go).ConfigureAwait(true);

        if (answer == go)
        {
            _owner.Remove(_scene.Id);
            Closed?.Invoke(this, EventArgs.Empty);
        }
    }

    [RelayCommand]
    private void Cancel() => Closed?.Invoke(this, EventArgs.Empty);

    // ---------------------------------------------------------------- Construction de l'ambiance

    /// <summary>
    /// L'ambiance telle que l'éditeur la montre, ou null avec le message qui dit quoi
    /// corriger. Un lien Spotify court est résolu ici (une requête au plus).
    /// </summary>
    public async Task<Scene?> BuildAsync()
    {
        Message = null;
        IsError = false;

        var chosen = SpeakerOptions.Where(o => o.IsChecked).ToList();

        if (chosen.Count == 0)
        {
            return Fail("S_SceneNoSpeaker");
        }

        var play = await BuildPlayAsync().ConfigureAwait(true);

        if (play is null)
        {
            return null;
        }

        var main = chosen.FirstOrDefault(o => o.IsMain) ?? chosen[0];
        var ordered = new[] { main }.Concat(chosen.Where(o => o != main));
        var name = (Name ?? "").Trim();

        return new Scene
        {
            Id = _scene.Id,
            Name = name.Length > 0 ? name[..Math.Min(name.Length, 40)] : _owner.DefaultName(),
            Color = Colors.FirstOrDefault(c => c.IsSelected)?.Index ?? _scene.Color,
            Speakers = ordered.Select(o => new SceneSpeaker
            {
                DeviceId = o.Speaker.DeviceId,
                Host = o.Speaker.Host,
                Name = o.Speaker.Name,
                Volume = SetsVolumes ? Math.Clamp((int)Math.Round(o.Volume), 0, SceneList.MaxVolume) : null,
            }).ToList(),
            Play = play,
            OthersStandby = OthersStandby,
            SleepMinutes = SleepChoices[Math.Clamp(SelectedSleepIndex, 0, SleepChoices.Length - 1)],
        };
    }

    private async Task<ScenePlay?> BuildPlayAsync()
    {
        switch (Kind)
        {
            case ScenePlay.Key:
                return new ScenePlay { Kind = ScenePlay.Key, Slot = CurrentSlot() };

            case KindStation:
                if (SelectedStationIndex < 0 || SelectedStationIndex >= _stations.Count)
                {
                    return FailPlay("S_SceneNoStation");
                }

                var station = _stations[SelectedStationIndex];
                return new ScenePlay { Kind = ScenePlay.Station, Url = station.Url, Name = station.Name, Codec = station.Codec, Art = station.Art };

            case ScenePlay.Spotify:
                return await BuildSpotifyAsync().ConfigureAwait(true);

            case KindCaptured when _captured is not null:
                return _captured;

            default:
                return new ScenePlay();
        }
    }

    private async Task<ScenePlay?> BuildSpotifyAsync()
    {
        var text = (SpotifyText ?? "").Trim();
        var link = SpotifyLink.Find(text) ?? (SpotifyLink.IsPlayableUri(text) ? text : null);

        if (link is null)
        {
            return FailPlay("S_SpotifyLinkUnknown");
        }

        (string Uri, string Kind)? found;

        if (SpotifyLink.IsShortLink(link))
        {
            IsBusy = true;

            try
            {
                found = await SpotifyLink.ResolveShortAsync(_speakers.Http, link, SharedAudioService.ShortLinkBudget).ConfigureAwait(true);
            }
            finally
            {
                IsBusy = false;
            }
        }
        else
        {
            found = SpotifyLink.Parse(link);
        }

        if (found is not { } parsed)
        {
            return FailPlay("S_SpotifyLinkUnknown");
        }

        if (!SpotifyLink.IsPlayableKind(parsed.Kind))
        {
            return FailPlay("S_SpotifyLinkTrack");
        }

        // Le nom affiché sur l'enceinte : celui que l'ambiance avait pour la même URI, sinon le sien.
        var keepName = _scene.Play is { Kind: ScenePlay.Spotify } old && old.Uri == parsed.Uri ? old.Name : null;
        var name = (Name ?? "").Trim();
        return new ScenePlay
        {
            Kind = ScenePlay.Spotify,
            Uri = parsed.Uri,
            Name = keepName ?? (name.Length > 0 ? name : null),
            Art = keepName is not null ? _scene.Play.Art : null,
        };
    }

    private Scene? Fail(string key)
    {
        IsError = true;
        Message = Localization.Get(key);
        return null;
    }

    private ScenePlay? FailPlay(string key)
    {
        IsError = true;
        Message = Localization.Get(key);
        return null;
    }

    // ---------------------------------------------------------------- Listes

    private void BuildSpeakers()
    {
        var known = _speakers.KnownSpeakers.ToList();
        var main = _scene.Main;

        // D'abord les enceintes de l'ambiance (dans son ordre), puis les autres connues.
        foreach (var speaker in _scene.Speakers)
        {
            var endpoint = SceneRunner.Resolve(speaker, known);
            var copy = new SceneSpeaker
            {
                DeviceId = endpoint?.DeviceId is { Length: > 0 } id ? id : speaker.DeviceId,
                Host = endpoint?.Host ?? speaker.Host,
                Name = endpoint?.DisplayName ?? speaker.Name,
            };

            if (SpeakerOptions.Any(o => Same(o.Speaker, copy)))
            {
                continue;
            }

            SpeakerOptions.Add(new SceneSpeakerOption
            {
                Speaker = copy,
                IsKnown = endpoint is not null,
                IsChecked = true,
                IsMain = speaker == main,
                Volume = speaker.Volume ?? DefaultVolume,
            });
        }

        foreach (var endpoint in known)
        {
            var speaker = new SceneSpeaker { DeviceId = endpoint.DeviceId, Host = endpoint.Host, Name = endpoint.DisplayName };

            if (SpeakerOptions.All(o => !Same(o.Speaker, speaker)))
            {
                SpeakerOptions.Add(new SceneSpeakerOption { Speaker = speaker, IsKnown = true });
            }
        }

        _setsVolumes = _scene.Speakers.Any(s => s.Volume is not null);

        foreach (var option in SpeakerOptions)
        {
            option.SetsVolumes = _setsVolumes;
        }

        FixMain(null);
    }

    /// <summary>Exactement une principale parmi les cochées ; <paramref name="leaving"/> vient d'être décochée.</summary>
    private void FixMain(SceneSpeakerOption? leaving)
    {
        if (leaving is not null)
        {
            leaving.IsMain = false;
        }

        var checkedOptions = SpeakerOptions.Where(o => o.IsChecked).ToList();

        foreach (var option in SpeakerOptions.Where(o => !o.IsChecked))
        {
            option.IsMain = false;
        }

        if (checkedOptions.Count > 0 && checkedOptions.All(o => !o.IsMain))
        {
            checkedOptions[0].IsMain = true;
        }

        if (KeyLabels.Count > 0)
        {
            BuildKeys(CurrentSlot());
        }
    }

    private void BuildStations()
    {
        foreach (var preset in _presets.Local.SavedPresets.Where(p => LocalPresetList.IsStreamUrl(p.Url)))
        {
            AddStation(preset.Url, preset.Name, preset.Codec, ArtworkCache.SplitCandidates(preset.Art).FirstOrDefault(), "L_SceneFromLocal");
        }

        foreach (var item in _presets.Favorites.Items.Where(i => i.CanPlay))
        {
            var favorite = item.Favorite;
            AddStation(favorite.PlayableUrl, favorite.DisplayName, favorite.Codec, favorite.Favicon, "L_SceneFromFavorites");
        }
    }

    private void AddStation(string url, string name, string? codec, string? art, string originKey)
    {
        if (string.IsNullOrWhiteSpace(url) || FindStation(url) >= 0)
        {
            return;
        }

        _stations.Add(new ScenePlay { Kind = ScenePlay.Station, Url = url.Trim(), Name = name, Codec = codec, Art = art });
        StationLabels.Add($"{name} · {Localization.Get(originKey)}");
    }

    private int FindStation(string? url)
        => string.IsNullOrWhiteSpace(url)
            ? -1
            : _stations.FindIndex(s => string.Equals(s.Url, url.Trim(), StringComparison.OrdinalIgnoreCase));

    private void BuildKinds()
    {
        Kinds.Add(new SceneKindOption { Kind = ScenePlay.Key, Label = Localization.Get("L_SceneKindKey") });
        Kinds.Add(new SceneKindOption { Kind = KindStation, Label = Localization.Get("L_SceneKindStation") });
        Kinds.Add(new SceneKindOption { Kind = ScenePlay.Spotify, Label = "Spotify" });

        if (_captured is not null)
        {
            Kinds.Add(new SceneKindOption { Kind = KindCaptured, Label = Localization.Get("L_SceneKindCaptured") });
        }

        Kinds.Add(new SceneKindOption { Kind = ScenePlay.Keep, Label = Localization.Get("L_SceneKindKeep") });
    }

    private void SyncKindSelection()
    {
        foreach (var option in Kinds)
        {
            option.IsSelected = option.Kind == Kind;
        }
    }

    /// <summary>Les touches de l'enceinte principale, avec leur nom quand l'onglet Présélections le connaît.</summary>
    private void BuildKeys(int wanted)
    {
        var host = SpeakerOptions.FirstOrDefault(o => o.IsMain)?.Speaker.Host;
        var count = _presets.HasSecondRowFor(host) || wanted > PresetKeys.PerRow ? PresetKeys.Total : PresetKeys.PerRow;

        _keySlots.Clear();
        KeyLabels.Clear();

        for (var slot = 1; slot <= count; slot++)
        {
            var label = Localization.Get("L_KeyNumber", PresetKeys.Label(slot));
            var name = _presets.KeyNameFor(host, slot);
            _keySlots.Add(slot);
            KeyLabels.Add(name.Length > 0 ? $"{label} · {name}" : label);
        }

        SelectedKeyIndex = Math.Max(0, _keySlots.IndexOf(Math.Clamp(wanted, 1, count)));
    }

    private int CurrentSlot()
        => SelectedKeyIndex >= 0 && SelectedKeyIndex < _keySlots.Count ? _keySlots[SelectedKeyIndex] : 1;

    private static string SleepLabel(int minutes)
        => minutes == 0 ? Localization.Get("L_SceneSleepNone") : Localization.Get("L_SceneSleepShort", minutes);

    private static bool Same(SceneSpeaker a, SceneSpeaker b)
        => !string.IsNullOrWhiteSpace(a.DeviceId) && string.Equals(a.DeviceId, b.DeviceId, StringComparison.OrdinalIgnoreCase) ||
           !string.IsNullOrWhiteSpace(a.Host) && string.Equals(a.Host, b.Host, StringComparison.OrdinalIgnoreCase);
}
