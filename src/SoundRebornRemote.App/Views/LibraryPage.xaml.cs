using SoundRebornRemote.App.Services;
using SoundRebornRemote.App.ViewModels;

namespace SoundRebornRemote.App.Views;

/// <summary>
/// La page « Bibliothèque musicale », modale. Tout le travail est dans
/// <see cref="LibraryViewModel"/> ; ici, seulement l'ouverture et la fermeture.
/// </summary>
public partial class LibraryPage : ContentPage
{
    private readonly LibraryViewModel _viewModel;

    public LibraryPage()
    {
        InitializeComponent();

        _viewModel = ServiceHelper.Get<LibraryViewModel>();
        BindingContext = _viewModel;
    }

    /// <summary>Ouvre la page, ou la laisse telle quelle si elle est déjà ouverte (double appui).</summary>
    public static async Task ShowAsync(INavigation navigation)
    {
        if (navigation.ModalStack.Any(page => page is LibraryPage))
        {
            return;
        }

        await navigation.PushModalAsync(new LibraryPage());
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        _ = _viewModel.OpenAsync();
    }

    protected override void OnDisappearing()
    {
        // L'écoute sur l'appareil s'arrête avec la page.
        _viewModel.Close();
        base.OnDisappearing();
    }

    /// <summary>
    /// Le bouton retour d'Android remonte d'abord d'un dossier ; à la liste des
    /// serveurs, il referme la page.
    /// </summary>
    protected override bool OnBackButtonPressed()
    {
        if (!_viewModel.IsAtServers && _viewModel.GoUpCommand.CanExecute(null))
        {
            _viewModel.GoUpCommand.Execute(null);
            return true;
        }

        return base.OnBackButtonPressed();
    }

    // ------------------------------------------------ Barre d'avancement de l'écoute

    private void OnPhoneSeekStarted(object? sender, EventArgs e) => _viewModel.BeginPhoneSeek();

    private void OnPhoneSeekChanged(object? sender, ValueChangedEventArgs e) => _viewModel.PreviewPhoneSeek(e.NewValue);

    private void OnPhoneSeekCompleted(object? sender, EventArgs e) => _viewModel.EndPhoneSeek(PhoneSeek.Value);

    private async void OnBack(object? sender, TappedEventArgs e)
    {
        // « async void » : une exception ici fermerait l'application.
        try
        {
            if (Navigation.ModalStack.Contains(this))
            {
                await Navigation.PopModalAsync();
            }
        }
        catch (Exception)
        {
            // Déjà refermée (double appui) : rien à faire.
        }
    }
}
