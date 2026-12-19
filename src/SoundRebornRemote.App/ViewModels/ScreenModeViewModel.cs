using System.ComponentModel;
using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SoundRebornRemote.App.Services;

namespace SoundRebornRemote.App.ViewModels;

/// <summary>
/// Le mode « écran » : ce que joue l'enceinte, en plein écran, pour un téléphone ou
/// une tablette posé sur un meuble. Tout le travail reste dans
/// <see cref="PlayerViewModel"/> (ce qui joue, le volume, les flèches) : cette
/// vue-modèle n'ajoute que ce qui est propre à l'écran.
///
/// Sous les titres, une petite molette de volume et les boutons précédent,
/// lecture/pause et suivant restent affichés. Un appui sur la petite molette
/// l'agrandit par-dessus l'écran pour régler le volume ; un appui ailleurs (hors
/// boutons) montre la croix qui ferme le mode écran. L'une et l'autre se retirent
/// après les secondes choisies dans Réglages sans toucher. Après les minutes
/// choisies sans toucher, l'écran passe au noir ; un appui le rallume sans rien
/// lancer. L'heure, le nom de l'enceinte et l'alignement suivent aussi les réglages.
///
/// Les instants sont passés en paramètre (heure universelle pour les délais,
/// heure locale pour l'horloge), ou lus par <see cref="UtcNow"/> pour une commande :
/// la page les lit, les essais les choisissent.
/// </summary>
public sealed partial class ScreenModeViewModel : ObservableObject
{
    public ScreenModeViewModel(PlayerViewModel player)
    {
        Player = player;
    }

    public PlayerViewModel Player { get; }

    /// <summary>L'heure universelle, pour les commandes (molette, croix). Remplacée par les essais.</summary>
    public Func<DateTime> UtcNow { get; set; } = () => DateTime.UtcNow;

    /// <summary>L'heure, au-dessus de ce qui joue.</summary>
    [ObservableProperty]
    private string _clock = "";

    /// <summary>La molette de volume est agrandie, par-dessus l'écran.</summary>
    [ObservableProperty]
    private bool _isVolumeOpen;

    /// <summary>La croix qui ferme le mode écran est affichée (après un appui hors boutons).</summary>
    [ObservableProperty]
    private bool _isCloseVisible;

    /// <summary>Le délai est écoulé : écran noir. Le prochain toucher le rallume.</summary>
    [ObservableProperty]
    private bool _isAsleep;

    /// <summary>L'heure est affichée en haut à gauche (réglage).</summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(ShowTopBar))]
    private bool _showClock = true;

    /// <summary>Le nom de l'enceinte est affiché en haut à droite (réglage).</summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(ShowTopBar))]
    private bool _showSpeaker = true;

    /// <summary>La ligne du haut existe ; sans l'heure ni le nom, le reste prend toute la hauteur.</summary>
    public bool ShowTopBar => ShowClock || ShowSpeaker;

    /// <summary>Alignement des titres et des boutons en paysage (réglage) : left, center ou right.</summary>
    public string Alignment { get; private set; } = ScreenModeSettings.AlignCenter;

    /// <summary>Minutes sans toucher avant l'écran noir, lues dans les réglages à l'ouverture.</summary>
    public int SleepMinutes { get; private set; } = ScreenModeSettings.DefaultMinutes;

    /// <summary>Secondes sans toucher avant que la molette agrandie et la croix se retirent, lues à l'ouverture.</summary>
    public int VolumeSeconds { get; private set; } = ScreenModeSettings.DefaultSeconds;

    /// <summary>Le sous-titre, sauf s'il redit le titre (« En veille » deux fois).</summary>
    public bool ShowSubtitle => HasText(Player.Subtitle) && !Same(Player.Subtitle, Player.Title);

    /// <summary>La source (et la station), sauf si elle redit le titre ou le sous-titre.</summary>
    public bool ShowSource =>
        HasText(Player.SourceLabel) &&
        !Same(Player.SourceLabel, Player.Title) &&
        !(ShowSubtitle && Same(Player.SourceLabel, Player.Subtitle));

    private TimeSpan VolumeFor => TimeSpan.FromSeconds(VolumeSeconds);

    private DateTime _lastTouch;
    private DateTime _volumeUntil;
    private DateTime _closeUntil;
    private bool _fingerDown;
    private bool _attached;

    /// <summary>
    /// La page s'affiche : écran allumé, molette réduite, croix cachée ; délais et
    /// affichage repris dans les réglages.
    /// </summary>
    public void Attach(DateTime utcNow, DateTime localNow)
    {
        SleepMinutes = ScreenModeSettings.SleepMinutes;
        VolumeSeconds = ScreenModeSettings.VolumeSeconds;
        Alignment = ScreenModeSettings.Alignment;
        ShowClock = ScreenModeSettings.ShowClock;
        ShowSpeaker = ScreenModeSettings.ShowSpeaker;
        _lastTouch = utcNow;
        _fingerDown = false;
        IsAsleep = false;
        IsVolumeOpen = false;
        IsCloseVisible = false;
        UpdateClock(localNow);

        if (!_attached)
        {
            _attached = true;
            Player.PropertyChanged += OnPlayerChanged;
        }

        // Ce qui a pu changer pendant que la page était cachée.
        OnPropertyChanged(nameof(Alignment));
        OnPropertyChanged(nameof(ShowSubtitle));
        OnPropertyChanged(nameof(ShowSource));
    }

    /// <summary>La page disparaît : plus d'écoute de la vue-modèle partagée.</summary>
    public void Detach()
    {
        if (_attached)
        {
            _attached = false;
            Player.PropertyChanged -= OnPlayerChanged;
        }

        _fingerDown = false;
        IsAsleep = false;
        IsVolumeOpen = false;
        IsCloseVisible = false;
    }

    /// <summary>
    /// Un doigt se pose. Écran noir : il se rallume, et ce geste-là s'arrête là
    /// (vrai) — il ne lance pas le bouton qui se trouvait dessous. Sinon le toucher
    /// suit son cours vers le bouton ou la molette visés.
    /// </summary>
    public bool TouchStarted(DateTime utcNow)
    {
        _fingerDown = true;
        _lastTouch = utcNow;

        if (IsAsleep)
        {
            IsAsleep = false;
            IsVolumeOpen = false;
            IsCloseVisible = false;
            return true;
        }

        // Molette agrandie, croix affichée : rien ne se retire tant que le doigt est
        // posé (voir Tick), et les délais repartent du doigt levé (voir TouchEnded).
        return false;
    }

    /// <summary>Le doigt se lève : les délais repartent de là (une molette tournée longtemps compte jusqu'au bout).</summary>
    public void TouchEnded(DateTime utcNow)
    {
        _fingerDown = false;
        _lastTouch = utcNow;

        if (IsVolumeOpen)
        {
            _volumeUntil = utcNow + VolumeFor;
        }

        if (IsCloseVisible)
        {
            _closeUntil = utcNow + VolumeFor;
        }
    }

    /// <summary>Chaque seconde : l'heure, la molette et la croix qui se retirent, l'écran qui passe au noir.</summary>
    public void Tick(DateTime utcNow, DateTime localNow)
    {
        UpdateClock(localNow);

        // Doigt posé (molette en cours) : rien ne change sous lui.
        if (_fingerDown)
        {
            return;
        }

        if (IsVolumeOpen && utcNow >= _volumeUntil)
        {
            IsVolumeOpen = false;
        }

        if (IsCloseVisible && utcNow >= _closeUntil)
        {
            IsCloseVisible = false;
        }

        if (!IsAsleep && utcNow - _lastTouch >= TimeSpan.FromMinutes(SleepMinutes))
        {
            IsAsleep = true;
            IsVolumeOpen = false;
            IsCloseVisible = false;
        }
    }

    /// <summary>Appui sur la petite molette : elle s'agrandit pour régler le volume.</summary>
    [RelayCommand]
    private void OpenVolume()
    {
        if (IsAsleep)
        {
            return;
        }

        _volumeUntil = UtcNow() + VolumeFor;
        IsVolumeOpen = true;
    }

    /// <summary>Appui à côté de la molette agrandie : elle se réduit tout de suite.</summary>
    [RelayCommand]
    private void CloseVolume() => IsVolumeOpen = false;

    /// <summary>Appui sur l'écran, hors boutons : la croix qui ferme apparaît le temps habituel.</summary>
    [RelayCommand]
    private void RevealClose()
    {
        if (IsAsleep)
        {
            return;
        }

        _closeUntil = UtcNow() + VolumeFor;
        IsCloseVisible = true;
    }

    /// <summary>L'heure à afficher, au format court de la langue du téléphone (14:05, 2:05 PM).</summary>
    public void UpdateClock(DateTime localNow) => Clock = localNow.ToString("t", CultureInfo.CurrentCulture);

    private void OnPlayerChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName is nameof(PlayerViewModel.Title) or nameof(PlayerViewModel.Subtitle) or nameof(PlayerViewModel.SourceLabel))
        {
            OnPropertyChanged(nameof(ShowSubtitle));
            OnPropertyChanged(nameof(ShowSource));
        }
    }

    private static bool HasText(string? text) => !string.IsNullOrWhiteSpace(text);

    private static bool Same(string? a, string? b)
        => string.Equals(a?.Trim(), b?.Trim(), StringComparison.OrdinalIgnoreCase);
}
