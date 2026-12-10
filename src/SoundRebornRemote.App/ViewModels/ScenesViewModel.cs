using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SoundReborn.Core;
using SoundReborn.Core.Models;
using SoundRebornRemote.App.Services;

namespace SoundRebornRemote.App.ViewModels;

/// <summary>Les couleurs des pastilles d'ambiance (lisibles en clair comme en foncé).</summary>
public static class SceneColors
{
    private static readonly string[] Palette =
    {
        "#D79A2B", "#7C5CFF", "#2F7FF0", "#2FA36B", "#D24B4B", "#E07A2F", "#2BB3C0", "#B556C9",
    };

    public static int Count => Palette.Length;

    public static string Hex(int index) => Palette[Math.Clamp(index, 0, Palette.Length - 1)];
}

/// <summary>Une tuile de la carte « Ambiances ».</summary>
public sealed partial class SceneItem : ObservableObject
{
    public SceneItem(Scene scene) => Scene = scene;

    public Scene Scene { get; private set; }

    public string Title => Scene.Name;

    public string ColorHex => SceneColors.Hex(Scene.Color);

    /// <summary>« Cuisine + Salon », puis « Nostalgie · 25 / 20 », la minuterie au besoin.</summary>
    [ObservableProperty]
    private string _detail = "";

    /// <summary>Elle se lance : la barre d'avancement de la tuile.</summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsIdle))]
    private bool _isRunning;

    /// <summary>De 0 à 1 pendant le lancement.</summary>
    [ObservableProperty]
    private double _progress;

    /// <summary>La dernière lancée, et elle a démarré : bordure verte, quelques secondes (ScenesViewModel.DoneDuration).</summary>
    [ObservableProperty]
    private bool _isDone;

    /// <summary>Le mode « Modifier » : la croix pour la supprimer.</summary>
    [ObservableProperty]
    private bool _isEditing;

    public bool IsIdle => !IsRunning;

    public void Replace(Scene scene)
    {
        Scene = scene;
        OnPropertyChanged(nameof(Title));
        OnPropertyChanged(nameof(ColorHex));
    }
}

/// <summary>
/// La carte « Ambiances » de l'onglet Lecture, sous les présélections : une tuile
/// par ambiance, qu'un appui lance ; « Modifier » pour les changer ou les
/// supprimer ; « ＋ Nouvelle ambiance » pour la composer, ou garder ce qui joue.
/// Huit au plus. Elles vivent dans le téléphone (<see cref="SceneStore"/>).
/// </summary>
public sealed partial class ScenesViewModel : BaseViewModel
{
    private readonly SceneRunner _runner;
    private readonly PresetsViewModel _presets;
    private List<Scene> _scenes;
    private bool _running;
    private int _doneVersion;

    public ScenesViewModel(SpeakerManager speakers, ZoneLocator zones, PresetsViewModel presets) : base(speakers)
    {
        _runner = new SceneRunner(speakers, zones);
        _presets = presets;
        _scenes = SceneStore.Load();
        Rebuild();
        Localization.LanguageChanged += (_, _) => OnMainThread(RefreshDetails);
        Speakers.KnownSpeakersChanged += (_, _) => OnMainThread(RefreshDetails);

        // Une restauration de sauvegarde a remplacé la liste : on la relit.
        SceneStore.Changed += (sender, _) =>
        {
            if (!ReferenceEquals(sender, this))
            {
                OnMainThread(Reload);
            }
        };
    }

    /// <summary>Relit la liste gardée (après une restauration).</summary>
    public void Reload()
    {
        _scenes = SceneStore.Load();
        Rebuild();
    }

    public ObservableCollection<SceneItem> Items { get; } = new();

    /// <summary>Relevé de ce qui joue, pour « Garder ce qui joue » : fourni par l'onglet Lecture.</summary>
    public Func<Task<Scene?>>? CaptureAsync { get; set; }

    /// <summary>Ouvre l'éditeur (la page le pousse) ; null dans les essais, qui le pilotent eux-mêmes.</summary>
    public Func<SceneEditorViewModel, Task>? OpenEditor { get; set; }

    /// <summary>Levé après une ambiance qui a démarré : l'onglet Lecture se relit.</summary>
    public event EventHandler? Ran;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(EditLabel))]
    private bool _isEditing;

    public string EditLabel => Localization.Get(IsEditing ? "L_LocalReorderDone" : "L_SceneEdit");

    public bool HasScenes => Items.Count > 0;

    public bool CanAdd => Items.Count < SceneList.MaxCount;

    /// <summary>Les ambiances gardées (sauvegarde, raccourcis, essais).</summary>
    public IReadOnlyList<Scene> Scenes => _scenes;

    partial void OnIsEditingChanged(bool value)
    {
        foreach (var item in Items)
        {
            item.IsEditing = value;
        }
    }

    [RelayCommand]
    private void ToggleEditing() => IsEditing = !IsEditing && HasScenes;

    /// <summary>Un appui sur une tuile : la lancer, ou l'ouvrir en mode « Modifier ».</summary>
    [RelayCommand]
    private async Task TapAsync(SceneItem? item)
    {
        if (item is null)
        {
            return;
        }

        if (IsEditing)
        {
            await OpenAsync(SceneEditorViewModel.ForEdit(this, _presets, Speakers, item.Scene)).ConfigureAwait(true);
            return;
        }

        await RunItemAsync(item).ConfigureAwait(true);
    }

    /// <summary>« ＋ Nouvelle ambiance » : garder ce qui joue, ou la composer.</summary>
    [RelayCommand]
    private async Task AddAsync()
    {
        if (!CanAdd)
        {
            IsError = true;
            StatusMessage = Localization.Get("S_SceneTooMany", SceneList.MaxCount);
            return;
        }

        var now = Localization.Get("L_SceneFromNow");
        var compose = Localization.Get("L_SceneCompose");
        var choice = await Shell.Current.DisplayActionSheetAsync(
            Localization.Get("L_SceneNew"),
            Localization.Get("L_Cancel"),
            null,
            now, compose).ConfigureAwait(true);

        if (choice == now)
        {
            await KeepPlayingAsync().ConfigureAwait(true);
        }
        else if (choice == compose)
        {
            await OpenAsync(SceneEditorViewModel.ForNew(this, _presets, Speakers, NextColor())).ConfigureAwait(true);
        }
    }

    /// <summary>
    /// « Ce qui joue maintenant » : les enceintes du groupe, ce qui joue et les
    /// volumes, relevés tels quels ; il ne reste qu'à nommer l'ambiance.
    /// </summary>
    public async Task KeepPlayingAsync()
    {
        if (CaptureAsync is null || await CaptureAsync().ConfigureAwait(true) is not { } scene)
        {
            IsError = true;
            StatusMessage = Localization.Get(Device is null ? "S_NoSpeaker" : "S_SceneNothingToKeep");
            return;
        }

        var typed = await Shell.Current.DisplayPromptAsync(
            Localization.Get("L_SceneKeepTitle"),
            DescribeScene(scene),
            Localization.Get("L_SceneKeepGo"),
            Localization.Get("L_Cancel"),
            maxLength: 40,
            initialValue: scene.Name).ConfigureAwait(true);

        var name = (typed ?? "").Trim();

        if (typed is null)
        {
            return;
        }

        scene.Name = name.Length > 0 ? name : DefaultName();
        scene.Color = NextColor();
        Store(scene);
        ShowInfo(Localization.Get("S_SceneKept", scene.Name));
    }

    [RelayCommand]
    private async Task DeleteAsync(SceneItem? item)
    {
        if (item is null)
        {
            return;
        }

        var go = Localization.Get("L_SceneDelete");
        var answer = await Shell.Current.DisplayActionSheetAsync(
            Localization.Get("L_SceneDeleteQuestion", item.Title),
            Localization.Get("L_Cancel"),
            go).ConfigureAwait(true);

        if (answer == go)
        {
            Remove(item.Scene.Id);
        }
    }

    // ---------------------------------------------------------------- Liste

    /// <summary>Ajoute ou remplace une ambiance (même identifiant), puis enregistre.</summary>
    public void Store(Scene scene)
    {
        var index = _scenes.FindIndex(s => s.Id == scene.Id);

        if (index >= 0)
        {
            _scenes[index] = scene;
        }
        else if (_scenes.Count < SceneList.MaxCount)
        {
            _scenes.Add(scene);
        }
        else
        {
            IsError = true;
            StatusMessage = Localization.Get("S_SceneTooMany", SceneList.MaxCount);
            return;
        }

        Save();
    }

    public void Remove(string id)
    {
        if (_scenes.RemoveAll(s => s.Id == id) > 0)
        {
            Save();
        }

        if (!HasScenes)
        {
            IsEditing = false;
        }
    }

    private void Save()
    {
        if (!SceneStore.Save(_scenes, this))
        {
            IsError = true;
            StatusMessage = Localization.Get("S_LocalNotSaved");
        }

        Rebuild();
    }

    private void Rebuild()
    {
        var done = Items.FirstOrDefault(i => i.IsDone)?.Scene.Id;
        Items.Clear();

        foreach (var scene in _scenes)
        {
            Items.Add(new SceneItem(scene)
            {
                Detail = DescribeScene(scene),
                IsEditing = IsEditing,
                IsDone = scene.Id == done,
            });
        }

        OnPropertyChanged(nameof(HasScenes));
        OnPropertyChanged(nameof(CanAdd));
    }

    private void RefreshDetails()
    {
        foreach (var item in Items)
        {
            item.Detail = DescribeScene(item.Scene);
        }

        OnPropertyChanged(nameof(EditLabel));
    }

    private int NextColor()
    {
        for (var color = 0; color < SceneColors.Count; color++)
        {
            if (_scenes.All(s => s.Color != color))
            {
                return color;
            }
        }

        return _scenes.Count % SceneColors.Count;
    }

    /// <summary>« Ambiance 3 », premier numéro libre.</summary>
    public string DefaultName()
    {
        for (var n = 1; ; n++)
        {
            var name = Localization.Get("L_SceneDefaultName", n);

            if (_scenes.All(s => !string.Equals(s.Name, name, StringComparison.OrdinalIgnoreCase)))
            {
                return name;
            }
        }
    }

    // ---------------------------------------------------------------- Lancer

    private async Task RunItemAsync(SceneItem item)
    {
        if (_running)
        {
            return;
        }

        // Un nouveau lancement annule l'effacement prévu du précédent.
        var version = ++_doneVersion;

        foreach (var other in Items)
        {
            other.IsDone = false;
        }

        item.IsRunning = true;
        item.Progress = 0;

        try
        {
            var progress = new Progress<int>(percent => item.Progress = percent / 100.0);
            var (message, isError) = await RunSceneAsync(item.Scene, progress).ConfigureAwait(true);
            item.IsDone = !isError;
            IsError = isError;
            StatusMessage = message;

            if (!isError)
            {
                _ = ClearDoneLaterAsync(version, item.Scene.Id, message);
            }
        }
        finally
        {
            item.IsRunning = false;
        }
    }

    /// <summary>Durée de la confirmation d'un lancement réussi (bordure verte et message).</summary>
    public static TimeSpan DoneDuration { get; set; } = TimeSpan.FromSeconds(10);

    /// <summary>
    /// La bordure verte confirme que l'ambiance a démarré ; elle ne dit pas ce qui
    /// joue ensuite (une station changée, une enceinte coupée). Elle s'efface donc
    /// après <see cref="DoneDuration"/>, avec le message de réussite s'il est
    /// encore affiché. Un message d'erreur, lui, reste.
    /// </summary>
    private async Task ClearDoneLaterAsync(int version, string sceneId, string message)
    {
        await Task.Delay(DoneDuration).ConfigureAwait(true);

        if (version != _doneVersion)
        {
            return;
        }

        OnMainThread(() =>
        {
            foreach (var item in Items.Where(i => i.Scene.Id == sceneId))
            {
                item.IsDone = false;
            }

            if (!IsError && StatusMessage == message)
            {
                StatusMessage = null;
            }
        });
    }

    /// <summary>
    /// Lance une ambiance (gardée ou essayée depuis l'éditeur) et rend le compte rendu.
    /// L'enceinte principale devient celle qu'on pilote.
    /// </summary>
    public async Task<(string Message, bool IsError)> RunSceneAsync(Scene scene, IProgress<int>? progress = null)
    {
        if (_running)
        {
            return (Localization.Get("S_SceneBusy"), true);
        }

        _running = true;

        try
        {
            var outcome = await _runner.RunAsync(scene, progress).ConfigureAwait(true);

            if (outcome.Started && outcome.Main is { } main &&
                !string.Equals(Speakers.SelectedEndpoint?.Host, main.Host, StringComparison.OrdinalIgnoreCase))
            {
                try
                {
                    await Speakers.SelectAsync(main).ConfigureAwait(true);
                }
                catch (Exception)
                {
                    // L'ambiance joue ; l'onglet garde l'enceinte d'avant.
                }
            }

            if (outcome.Started)
            {
                Ran?.Invoke(this, EventArgs.Empty);
            }

            return (Report(scene, outcome), !outcome.Started || outcome.Missing.Count > 0 || outcome.Unfollowed.Count > 0);
        }
        catch (Exception ex)
        {
            return (ErrorText(ex), true);
        }
        finally
        {
            _running = false;
        }
    }

    private static string Report(Scene scene, SceneOutcome outcome)
    {
        if (!outcome.Started)
        {
            var why = outcome.ErrorText
                      ?? (outcome.Error is SceneLibraryOfflineException offline ? LibraryOfflineMessage(offline.Server) : null)
                      ?? (outcome.Error is { } ex ? ErrorText(ex) : Localization.Get("S_SceneFailed", scene.Name));
            return Localization.Get("S_SceneNotStarted", scene.Name, why);
        }

        var parts = new List<string> { Localization.Get("S_SceneDone", scene.Name) };

        if (outcome.Missing.Count > 0)
        {
            parts.Add(Localization.Get("S_SceneMissing", string.Join(", ", outcome.Missing)));
        }

        if (outcome.Unfollowed.Count > 0)
        {
            parts.Add(Localization.Get("S_SceneUnfollowed", string.Join(", ", outcome.Unfollowed)));
        }

        return string.Join(" ", parts);
    }

    private async Task OpenAsync(SceneEditorViewModel editor)
    {
        if (OpenEditor is { } open)
        {
            await open(editor).ConfigureAwait(true);
        }
    }

    // ---------------------------------------------------------------- Description

    /// <summary>« Cuisine + Salon », à la ligne « Nostalgie · 25 / 20 », puis la minuterie.</summary>
    public string DescribeScene(Scene scene)
    {
        var known = Speakers.KnownSpeakers;
        var names = scene.Speakers.Select(s => SceneRunner.Resolve(s, known)?.DisplayName ?? s.Name).ToList();
        var line = new List<string> { DescribePlay(scene) };
        var volumes = scene.Speakers.Where(s => s.Volume is not null).Select(s => s.Volume!.Value.ToString(System.Globalization.CultureInfo.InvariantCulture)).ToList();

        if (volumes.Count > 0)
        {
            line.Add(string.Join(" / ", volumes));
        }

        var text = string.Join(" + ", names) + "\n" + string.Join(" · ", line);

        if (scene.SleepMinutes > 0)
        {
            text += "\n" + Localization.Get("L_SceneSleepShort", scene.SleepMinutes);
        }

        return text;
    }

    private string DescribePlay(Scene scene)
    {
        var play = scene.Play;

        switch (play.Kind)
        {
            case ScenePlay.Key:
                var main = scene.Main is { } m ? SceneRunner.Resolve(m, Speakers.KnownSpeakers) : null;
                var name = _presets.KeyNameFor(main?.Host, play.Slot);
                var label = Localization.Get("L_KeyNumber", PresetKeys.Label(play.Slot));
                return name.Length > 0 ? $"{label} · {name}" : label;
            case ScenePlay.Station:
                return string.IsNullOrWhiteSpace(play.Name) ? play.Url ?? "" : play.Name!;
            case ScenePlay.Spotify:
                return string.IsNullOrWhiteSpace(play.Name) ? "Spotify" : $"Spotify · {play.Name}";
            case ScenePlay.Recent:
                return play.Entry?.DisplayTitle ?? "";
            default:
                return Localization.Get("L_SceneKeepPlaying");
        }
    }
}
