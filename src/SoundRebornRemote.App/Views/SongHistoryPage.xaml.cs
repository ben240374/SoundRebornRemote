using SoundRebornRemote.App.Services;
using SoundRebornRemote.App.ViewModels;

namespace SoundRebornRemote.App.Views;

/// <summary>
/// La page « C'était quoi cette chanson ? », modale. Tout le travail est dans
/// <see cref="SongHistoryViewModel"/> ; ici, seulement l'ouverture et la fermeture.
/// </summary>
public partial class SongHistoryPage : ContentPage
{
    public SongHistoryPage()
    {
        InitializeComponent();
        BindingContext = ServiceHelper.Get<PlayerViewModel>().History;
    }

    /// <summary>Ouvre la page, ou la laisse telle quelle si elle est déjà ouverte (double appui).</summary>
    public static async Task ShowAsync(INavigation navigation)
    {
        if (navigation.ModalStack.Any(page => page is SongHistoryPage))
        {
            return;
        }

        await navigation.PushModalAsync(new SongHistoryPage());
    }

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
