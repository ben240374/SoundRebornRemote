namespace SoundRebornRemote.App.Views;

/// <summary>Un logo en grand sur fond sombre (celui de l'icône), refermé d'un appui.</summary>
public partial class ImagePreviewPage : ContentPage
{
    public ImagePreviewPage(string imageFile, string caption)
    {
        InitializeComponent();

        Picture.Source = ImageSource.FromFile(imageFile);
        Caption.Text = caption;
        Caption.IsVisible = !string.IsNullOrWhiteSpace(caption);
        SemanticProperties.SetDescription(Picture, caption);
    }

    /// <summary>Ouvre l'image, une seule fois même après un double appui.</summary>
    public static async Task ShowAsync(INavigation navigation, string imageFile, string caption)
    {
        if (navigation.ModalStack.Any(page => page is ImagePreviewPage))
        {
            return;
        }

        await navigation.PushModalAsync(new ImagePreviewPage(imageFile, caption));
    }

    private async void OnClose(object? sender, TappedEventArgs e)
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
