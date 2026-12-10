using SoundRebornRemote.App.ViewModels;

namespace SoundRebornRemote.App.Views;

/// <summary>
/// L'éditeur d'une ambiance, modal. Tout le travail est dans
/// <see cref="SceneEditorViewModel"/> ; ici, seulement l'ouverture et la fermeture.
/// </summary>
public partial class SceneEditorPage : ContentPage
{
    private readonly SceneEditorViewModel _viewModel;
    private bool _closing;

    public SceneEditorPage(SceneEditorViewModel viewModel)
    {
        InitializeComponent();

        _viewModel = viewModel;
        BindingContext = _viewModel;
        _viewModel.Closed += OnClosed;
    }

    /// <summary>Ouvre l'éditeur, sauf s'il l'est déjà (double appui).</summary>
    public static async Task ShowAsync(INavigation navigation, SceneEditorViewModel viewModel)
    {
        if (navigation.ModalStack.Any(page => page is SceneEditorPage))
        {
            return;
        }

        await navigation.PushModalAsync(new SceneEditorPage(viewModel));
    }

    private async void OnClosed(object? sender, EventArgs e)
    {
        // « async void » : une exception ici fermerait l'application.
        if (_closing)
        {
            return;
        }

        _closing = true;
        _viewModel.Closed -= OnClosed;

        try
        {
            await Navigation.PopModalAsync();
        }
        catch (Exception)
        {
            // Déjà refermée (bouton retour pendant l'enregistrement) : rien à faire.
        }
    }

    protected override void OnDisappearing()
    {
        // Refermée par le bouton retour d'Android : plus d'événement vers une page partie.
        _viewModel.Closed -= OnClosed;
        base.OnDisappearing();
    }
}
