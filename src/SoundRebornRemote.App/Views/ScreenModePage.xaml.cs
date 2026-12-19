using System.ComponentModel;
using SoundRebornRemote.App.Services;
using SoundRebornRemote.App.ViewModels;

namespace SoundRebornRemote.App.Views;

/// <summary>
/// Le mode « écran ». Ce qu'il montre et quand il le montre vient de
/// <see cref="ScreenModeViewModel"/> ; ici, ce qui tient à l'écran lui-même : la
/// mise en page selon le sens de l'appareil, l'écran qui reste allumé, les barres
/// d'Android cachées, la luminosité baissée quand l'écran passe au noir, et les
/// touchers que l'activité Android signale avant l'interface.
///
/// La page est poussée dans l'onglet Lecture, pas ouverte en modale : elle vit
/// ainsi dans la fenêtre de l'activité, la seule dont on cache les barres et dont
/// on reçoit les touchers.
/// </summary>
public partial class ScreenModePage : ContentPage, IScreenTouch
{
    /// <summary>Luminosité de l'écran noir (0 à 1) : au plus bas, sans éteindre l'écran.</summary>
    private const float SleepBrightness = 0.01f;

    /// <summary>Évite qu'un double appui sur « Mode écran » ouvre deux pages.</summary>
    private static bool _opening;

    private readonly ScreenModeViewModel _viewModel;
    private IDispatcherTimer? _timer;
    private Window? _window;
    private bool? _landscape;
    private int _volumeVersion;
    private int _closeVersion;

    public ScreenModePage()
    {
        InitializeComponent();
        _viewModel = new ScreenModeViewModel(ServiceHelper.Get<PlayerViewModel>());
        BindingContext = _viewModel;
        _viewModel.PropertyChanged += OnViewModelChanged;
        SizeChanged += (_, _) => OnPageResized(Width, Height);
    }

    /// <summary>Ouvre le mode écran par-dessus l'onglet, ou ne fait rien s'il est déjà ouvert.</summary>
    public static async Task ShowAsync(INavigation navigation)
    {
        if (_opening || navigation.NavigationStack.Any(page => page is ScreenModePage))
        {
            return;
        }

        _opening = true;

        try
        {
            await navigation.PushAsync(new ScreenModePage());
        }
        finally
        {
            _opening = false;
        }
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();

        _viewModel.Player.EnterScreenMode();
        _viewModel.Attach(DateTime.UtcNow, DateTime.Now);
        ScreenWake.Target = this;

        try
        {
            DeviceDisplay.Current.KeepScreenOn = true;
        }
        catch (Exception)
        {
            // Sans effet sur cette plateforme : l'écran suivra le réglage du téléphone.
        }

        ShowSystemBars(false);

        // Retour au premier plan (autre application, écran rallumé) : Android peut
        // avoir rendu les barres entre-temps.
        if (_window is null && Window is { } window)
        {
            _window = window;
            _window.Resumed += OnWindowResumed;
        }

        _timer ??= CreateTimer();
        _timer.Start();
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();

        _timer?.Stop();

        if (ReferenceEquals(ScreenWake.Target, this))
        {
            ScreenWake.Target = null;
        }

        if (_window is not null)
        {
            _window.Resumed -= OnWindowResumed;
            _window = null;
        }

        _viewModel.Detach();
        SetBrightness(null);
        ShowSystemBars(true);

        try
        {
            DeviceDisplay.Current.KeepScreenOn = false;
        }
        catch (Exception)
        {
            // Voir OnAppearing.
        }

        _viewModel.Player.LeaveScreenMode();
    }

    private void OnWindowResumed(object? sender, EventArgs e)
    {
        ShowSystemBars(false);

        if (_viewModel.IsAsleep)
        {
            SetBrightness(SleepBrightness);
        }
    }

    private IDispatcherTimer CreateTimer()
    {
        var timer = Dispatcher.CreateTimer();
        timer.Interval = TimeSpan.FromSeconds(1);
        timer.Tick += (_, _) => _viewModel.Tick(DateTime.UtcNow, DateTime.Now);
        return timer;
    }

    // ---------------------------------------------------------------- Touchers

    /// <summary>Signalé par l'activité, avant l'interface. Vrai : le geste s'arrête là.</summary>
    bool IScreenTouch.TouchStarted() => _viewModel.TouchStarted(DateTime.UtcNow);

    void IScreenTouch.TouchEnded() => _viewModel.TouchEnded(DateTime.UtcNow);

    private void OnViewModelChanged(object? sender, PropertyChangedEventArgs e)
    {
        switch (e.PropertyName)
        {
            case nameof(ScreenModeViewModel.IsAsleep):
                SetBrightness(_viewModel.IsAsleep ? SleepBrightness : null);
                break;

            case nameof(ScreenModeViewModel.IsVolumeOpen):
                Fade(VolumeLayer, _viewModel.IsVolumeOpen, ++_volumeVersion, () => _volumeVersion);
                break;

            case nameof(ScreenModeViewModel.IsCloseVisible):
                Fade(CloseButton, _viewModel.IsCloseVisible, ++_closeVersion, () => _closeVersion);
                break;

            // Réglages relus à l'ouverture : la mise en page suit.
            case nameof(ScreenModeViewModel.ShowTopBar):
            case nameof(ScreenModeViewModel.Alignment):
                Relayout();
                break;
        }
    }

    /// <summary>
    /// Fait apparaître ou disparaître une couche en fondu. <paramref name="version"/>
    /// numérote la demande : une couche rouverte pendant qu'elle s'efface reste affichée.
    /// </summary>
    private static async void Fade(VisualElement view, bool show, int version, Func<int> latest)
    {
        // « async void » : une exception ici fermerait l'application.
        try
        {
            if (show)
            {
                view.IsVisible = true;
                await view.FadeToAsync(1, 150, Easing.CubicOut);
            }
            else
            {
                await view.FadeToAsync(0, 250, Easing.CubicIn);

                if (version == latest())
                {
                    view.IsVisible = false;
                }
            }
        }
        catch (Exception)
        {
            view.Opacity = show ? 1 : 0;
            view.IsVisible = show;
        }
    }

    private async void OnClose(object? sender, TappedEventArgs e)
    {
        // « async void » : une exception ici fermerait l'application.
        try
        {
            if (ReferenceEquals(Navigation.NavigationStack.LastOrDefault(), this))
            {
                await Navigation.PopAsync();
            }
        }
        catch (Exception)
        {
            // Déjà refermée (double appui) : rien à faire.
        }
    }

    // ---------------------------------------------------------------- Mise en page

    /// <summary>Refait la mise en page entière (réglages d'affichage changés).</summary>
    private void Relayout()
    {
        _landscape = null;
        OnPageResized(Width, Height);
    }

    private void OnPageResized(double width, double height)
    {
        if (width <= 0 || height <= 0)
        {
            return;
        }

        var landscape = width > height;

        if (_landscape != landscape)
        {
            _landscape = landscape;
            Arrange(landscape);
        }

        ApplySizes(landscape, width, height);
    }

    /// <summary>
    /// Paysage : la pochette à gauche ; à droite, les titres en haut et les
    /// commandes en bas, à hauteur de la pochette, alignés selon le réglage (à
    /// gauche, au centre ou à droite de cette zone). Portrait : la pochette, puis
    /// les titres, puis les commandes, toujours centrés.
    /// </summary>
    private void Arrange(bool landscape)
    {
        NowContent.RowDefinitions.Clear();
        NowContent.ColumnDefinitions.Clear();
        InfoPanel.RowDefinitions.Clear();

        var (text, row) = !landscape
            ? (TextAlignment.Center, LayoutOptions.Center)
            : _viewModel.Alignment switch
            {
                ScreenModeSettings.AlignLeft => (TextAlignment.Start, LayoutOptions.Start),
                ScreenModeSettings.AlignRight => (TextAlignment.End, LayoutOptions.End),
                _ => (TextAlignment.Center, LayoutOptions.Center),
            };

        foreach (var label in new[] { TitleLabel, SubtitleLabel, SourceText, StatusLabel })
        {
            label.HorizontalTextAlignment = text;
        }

        ControlsRow.HorizontalOptions = row;

        // En paysage, les titres partagent la hauteur de la pochette avec les commandes.
        SubtitleLabel.MaxLines = landscape ? 1 : 2;
        SourceText.MaxLines = landscape ? 1 : 2;

        if (landscape)
        {
            NowContent.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
            NowContent.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Star));
            NowContent.ColumnSpacing = 36;
            NowContent.RowSpacing = 0;
            Place(ArtFrame, 0, 0);
            Place(InfoPanel, 0, 1);

            InfoPanel.RowDefinitions.Add(new RowDefinition(GridLength.Star));
            InfoPanel.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
            TextsPanel.VerticalOptions = LayoutOptions.Start;
        }
        else
        {
            NowContent.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
            NowContent.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
            NowContent.ColumnSpacing = 0;
            NowContent.RowSpacing = 28;
            Place(ArtFrame, 0, 0);
            Place(InfoPanel, 1, 0);

            InfoPanel.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
            InfoPanel.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
            TextsPanel.VerticalOptions = LayoutOptions.Center;
            InfoPanel.HeightRequest = -1;
        }
    }

    private static void Place(View view, int row, int column)
    {
        Grid.SetRow(view, row);
        Grid.SetColumn(view, column);
    }

    /// <summary>
    /// Pochette, textes, boutons et molette prennent la place que laisse l'écran,
    /// sans déborder : les tailles suivent le petit côté, d'un téléphone à une tablette.
    /// </summary>
    private void ApplySizes(bool landscape, double width, double height)
    {
        var shortSide = Math.Min(width, height);

        // Sans l'heure ni le nom, la ligne du haut disparaît : le reste prend toute la
        // hauteur, et les textes grandissent un peu.
        var topBar = _viewModel.ShowTopBar;
        var scale = topBar ? 1.0 : 1.12;
        MainLayer.RowSpacing = topBar ? 8 : 0;

        // Les textes.
        var title = Math.Clamp(shortSide * 0.075 * scale, 24, 60);
        TitleLabel.FontSize = title;
        SubtitleLabel.FontSize = Math.Round(title * 0.7);
        SourceText.FontSize = Math.Max(14, Math.Round(title * 0.5));
        StatusLabel.FontSize = Math.Max(13, Math.Round(title * 0.45));
        ClockLabel.FontSize = Math.Clamp(shortSide * 0.1, 32, 72);
        SpeakerLabel.FontSize = Math.Max(14, Math.Round(title * 0.5));

        // Les commandes, sobres : la place va aux titres.
        var play = Math.Round(Math.Clamp(shortSide * 0.16, 52, 80));
        var side = Math.Round(play * 0.8);
        var small = Math.Round(play * 1.15);
        PlayButton.WidthRequest = play;
        PlayButton.HeightRequest = play;
        PreviousButton.WidthRequest = side;
        PreviousButton.HeightRequest = side;
        NextButton.WidthRequest = side;
        NextButton.HeightRequest = side;
        SmallKnob.WidthRequest = small;
        SmallKnob.HeightRequest = small;
        var controls = small;

        // La pochette : marges de la couche (28 + 28, 16 + 20) et ligne du haut ôtées.
        var usableWidth = width - 56;
        var topHeight = !topBar ? 0 : (_viewModel.ShowClock ? ClockLabel.FontSize * 1.4 : SpeakerLabel.FontSize * 1.6) + 8;
        var usableHeight = height - 36 - topHeight;
        double art;

        if (landscape)
        {
            art = Math.Min(usableHeight, usableWidth * 0.42);
        }
        else
        {
            // Sous la pochette : deux lignes de titre, d'artiste et de source, l'avancement,
            // un message, puis les commandes.
            var below = (title * 5.3) + 70 + 16 + controls;
            art = Math.Min(usableWidth, usableHeight - 28 - below);
        }

        art = Math.Clamp(art, 80, 640);
        ArtFrame.WidthRequest = art;
        ArtFrame.HeightRequest = art;
        GlyphLabel.FontSize = Math.Round(art * 0.35);

        // En paysage, titres et commandes occupent la hauteur de la pochette.
        if (landscape)
        {
            InfoPanel.HeightRequest = art;
        }

        // La molette agrandie.
        var knob = landscape ? Math.Min(height * 0.7, width * 0.5) : Math.Min(width * 0.75, height * 0.5);
        knob = Math.Clamp(knob, 160, 420);
        Knob.WidthRequest = knob;
        Knob.HeightRequest = knob;
    }

    // ---------------------------------------------------------------- Android

    /// <summary>La luminosité de cette fenêtre seulement ; null rend celle du téléphone.</summary>
    private static void SetBrightness(float? level)
    {
#if ANDROID
        try
        {
            var window = Microsoft.Maui.ApplicationModel.Platform.CurrentActivity?.Window;

            if (window?.Attributes is { } attributes)
            {
                attributes.ScreenBrightness = level ?? Android.Views.WindowManagerLayoutParams.BrightnessOverrideNone;
                window.Attributes = attributes;
            }
        }
        catch (Exception)
        {
            // Un écran qui ne baisse pas vaut mieux qu'une page qui se ferme.
        }
#endif
    }

    /// <summary>
    /// Cache ou rend la barre d'état et la barre de navigation. Cachées, un glissement
    /// depuis le bord les montre un instant ; un toucher ordinaire arrive à la page.
    /// </summary>
    private static void ShowSystemBars(bool show)
    {
#if ANDROID
        try
        {
            var window = Microsoft.Maui.ApplicationModel.Platform.CurrentActivity?.Window;

            if (window?.DecorView is not { } decor)
            {
                return;
            }

            var controller = new AndroidX.Core.View.WindowInsetsControllerCompat(window, decor);

            if (show)
            {
                controller.Show(AndroidX.Core.View.WindowInsetsCompat.Type.SystemBars());
            }
            else
            {
                controller.SystemBarsBehavior = AndroidX.Core.View.WindowInsetsControllerCompat.BehaviorShowTransientBarsBySwipe;
                controller.Hide(AndroidX.Core.View.WindowInsetsCompat.Type.SystemBars());
            }
        }
        catch (Exception)
        {
            // Les barres restent visibles : le mode écran marche quand même.
        }
#endif
    }
}
