using SoundRebornRemote.App.Services;
using SoundRebornRemote.App.ViewModels;

namespace SoundRebornRemote.App.Views;

public partial class SourcesPage : ContentPage
{
    private readonly SourcesViewModel _viewModel;

    public SourcesPage()
    {
        InitializeComponent();

        _viewModel = ServiceHelper.Get<SourcesViewModel>();
        BindingContext = _viewModel;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();

        if (_viewModel.RefreshCommand.CanExecute(null))
        {
            _viewModel.RefreshCommand.Execute(null);
        }
    }

    /// <summary>Ouvre la bibliothèque musicale (une seule fois, même après un double appui).</summary>
    private async void OnOpenLibrary(object? sender, EventArgs e)
    {
        // « async void » : une exception ici fermerait l'application.
        try
        {
            await LibraryPage.ShowAsync(Navigation);
        }
        catch (Exception)
        {
            // La page n'a pas pu s'ouvrir : Sources reste affiché.
        }
    }
}
