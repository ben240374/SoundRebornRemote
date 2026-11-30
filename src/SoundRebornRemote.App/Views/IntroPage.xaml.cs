namespace SoundRebornRemote.App.Views;

/// <summary>
/// La page d'ouverture : le logo, le nom de l'application, puis « By BNoIT ».
/// Quand l'animation est finie (ou sur un appui), elle appelle <see cref="Done"/>
/// une seule fois ; App.CreateWindow y met alors les onglets.
/// </summary>
public partial class IntroPage : ContentPage
{
    /// <summary>Le temps pendant lequel tout reste affiché avant de passer aux onglets.</summary>
    private static readonly TimeSpan Hold = TimeSpan.FromMilliseconds(650);

    private readonly Action _done;
    private int _finished;

    public IntroPage(Action done)
    {
        InitializeComponent();
        _done = done;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        _ = PlayAsync();
    }

    private async Task PlayAsync()
    {
        try
        {
            // Le logo est déjà là, à la place de celui d'Android ; il remonte un peu
            // pendant que le nom apparaît dessous, puis vient la signature.
            await Task.WhenAll(
                Halo.FadeToAsync(1, 500, Easing.CubicOut),
                Emblem.ScaleToAsync(1.04, 500, Easing.CubicOut),
                NameBlock.FadeToAsync(1, 450, Easing.CubicOut),
                NameBlock.TranslateToAsync(0, 0, 450, Easing.CubicOut));

            await Task.WhenAll(
                Emblem.ScaleToAsync(1.0, 300, Easing.CubicInOut),
                Signature.FadeToAsync(1, 350, Easing.CubicOut),
                Signature.TranslateToAsync(0, 0, 350, Easing.CubicOut));

            await Task.Delay(Hold);
            await Root.FadeToAsync(0, 220, Easing.CubicIn);
        }
        catch (Exception)
        {
            // Une animation interrompue ne doit pas bloquer l'ouverture.
        }

        Finish();
    }

    private void OnSkip(object? sender, TappedEventArgs e) => Finish();

    private void Finish()
    {
        if (Interlocked.Exchange(ref _finished, 1) == 0)
        {
            _done();
        }
    }
}
