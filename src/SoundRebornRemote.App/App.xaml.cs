using SoundRebornRemote.App.Services;

namespace SoundRebornRemote.App;

public partial class App : Application
{
    public App()
    {
        InitializeComponent();

        // Les libellés doivent être dans le dictionnaire avant que la première page
        // ne se construise, sinon les {DynamicResource L_...} restent vides.
        Localization.ApplyToResources(Resources);

        // Le thème enregistré s'applique avant le premier rendu : pas de flash clair
        // au lancement quand l'utilisateur a choisi le mode foncé.
        ThemeService.Initialize(this);

        // Les raccourcis de l'icône suivent la langue de l'application.
        Localization.LanguageChanged += (_, _) => _ = PublishShortcutsAsync();

        // … et la liste des ambiances (les deux premières y figurent).
        SceneStore.Changed += (_, _) => _ = PublishShortcutsAsync();
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        // Les onglets se construisent tout de suite (même coût qu'avant), mais la page
        // d'ouverture s'affiche d'abord : le logo, le nom, « By BNoIT ». Elle cède la
        // place aux onglets quand son animation est finie, ou sur un appui.
        var shell = new AppShell();
        var window = new Window { Title = "SoundReborn Remote" };
        window.Page = new Views.IntroPage(() => MainThread.BeginInvokeOnMainThread(() => window.Page = shell));

        // Application à l'arrière-plan : l'écoute d'une station sur l'appareil s'arrête,
        // et l'enceinte n'est plus interrogée (elle peut passer en veille profonde).
        window.Stopped += (_, _) =>
        {
            try
            {
                ServiceHelper.Get<ViewModels.PresetsViewModel>().StopPreview();
                ServiceHelper.Get<ViewModels.PlayerViewModel>().EnterBackground();
            }
            catch (Exception)
            {
                // Conteneur pas encore prêt : rien n'a pu commencer.
            }
        };

        // Retour dans l'application (après avoir choisi l'enceinte dans Spotify, par
        // exemple) : la page « Spotify & Deezer », si elle est ouverte, se relit.
        window.Resumed += (_, _) =>
        {
            try
            {
                _ = ServiceHelper.Get<ViewModels.PlayerViewModel>().LeaveBackgroundAsync();

                var streaming = ServiceHelper.Get<ViewModels.SpotifyDeezerViewModel>();

                if (streaming.IsOpen)
                {
                    _ = streaming.RefreshCommand.ExecuteAsync(null);
                }
            }
            catch (Exception)
            {
                // Conteneur pas encore prêt : la page n'a pas pu être ouverte.
            }
        };

        // Raccourcis de l'icône : publiés dans la langue de l'application, et refaits
        // quand elle change.
        _ = PublishShortcutsAsync();

        return window;
    }

    // ---------------------------------------------------------- Raccourcis de l'icône

    /// <summary>
    /// Publie « Tout mettre en veille », les deux premières ambiances et les touches
    /// 1 à 3 (quatre raccourcis au plus) dans le menu de l'icône (appui long). Sans
    /// prise en charge par le système : rien.
    /// </summary>
    private static async Task PublishShortcutsAsync()
    {
        try
        {
            if (!Microsoft.Maui.ApplicationModel.AppActions.Current.IsSupported)
            {
                return;
            }

            var actions = Services.ShortcutRunner.Definitions()
                .Select(d => new Microsoft.Maui.ApplicationModel.AppAction(d.Id, d.Title, d.Subtitle, d.Icon))
                .ToList();

            await Microsoft.Maui.ApplicationModel.AppActions.Current.SetAsync(actions).ConfigureAwait(false);
        }
        catch (Exception)
        {
            // Lanceur sans raccourcis, ou refus du système : l'application marche sans.
        }
    }

    // ---------------------------------------------------------- Texte partagé

    /// <summary>
    /// Un texte partagé vers l'application. Un lien Spotify ou l'adresse d'un flux
    /// joue sur l'enceinte (l'onglet Lecture en rend compte) ; sinon (un lien
    /// Deezer), l'onglet Réglages s'affiche et la page « Spotify &amp; Deezer »
    /// s'ouvre, le lien déjà dans son champ. Au lancement à froid, l'interface
    /// n'existe pas encore : on l'attend quelques secondes.
    /// </summary>
    public static void HandleSharedText(string? text)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            return;
        }

        // Un lien Spotify (playlist, album, artiste) démarre sur l'enceinte (agent
        // 1.15.0) ; l'adresse d'un flux (radio, podcast) joue comme une station ; un
        // lien Deezer va à la page qui sait le jouer ou le mettre sur une touche.
        if (SoundReborn.Core.Models.SpotifyLink.Find(text) is { } spotify)
        {
            PlayShared(service => service.PlaySpotifyLinkAsync(spotify));
            return;
        }

        if (SharedAudioService.StreamUrlIn(text) is { } stream)
        {
            PlayShared(service => service.PlayStreamAsync(stream));
            return;
        }

        MainThread.BeginInvokeOnMainThread(async () =>
        {
            try
            {
                if (await WaitForShellAsync().ConfigureAwait(true) is not { } shell)
                {
                    return;
                }

                if (shell.Navigation.ModalStack.Count == 0)
                {
                    await shell.GoToAsync("//settings").ConfigureAwait(true);
                }

                await Views.SpotifyDeezerPage.ShowAsync(shell.Navigation, text).ConfigureAwait(true);
            }
            catch (Exception)
            {
                // Un partage ne doit jamais fermer l'application.
            }
        });
    }

    /// <summary>
    /// Des fichiers audio partagés vers l'application, déjà copiés : ils jouent sur
    /// l'enceinte choisie, et l'onglet Lecture en donne le compte rendu.
    /// </summary>
    public static void HandleSharedAudio(IReadOnlyList<SoundReborn.Core.Sharing.SharedAudioFile> files)
    {
        if (files.Count == 0)
        {
            // Rien de lisible : pas de question sur l'enceinte, seulement le compte rendu.
            PlayShared(_ => Task.FromResult((Localization.Get("S_ShareNothingReadable"), true)), chooseSpeaker: false);
            return;
        }

        PlayShared(service => service.PlayFilesAsync(files));
    }

    /// <summary>L'onglet Lecture, le choix de l'enceinte, la lecture, puis le compte rendu.</summary>
    private static void PlayShared(
        Func<SharedAudioService, Task<(string Message, bool IsError)>> play,
        bool chooseSpeaker = true)
    {
        MainThread.BeginInvokeOnMainThread(async () =>
        {
            try
            {
                if (await WaitForShellAsync().ConfigureAwait(true) is not { } shell)
                {
                    return;
                }

                await shell.GoToAsync("//player").ConfigureAwait(true);

                var service = ServiceHelper.Get<SharedAudioService>();

                // Au lancement à froid, l'enceinte pilotée se reconnecte encore.
                var speakers = ServiceHelper.Get<SpeakerManager>();

                for (var attempt = 0; attempt < 50 && speakers.Current is null; attempt++)
                {
                    await Task.Delay(100).ConfigureAwait(true);
                }

                if (chooseSpeaker && !await service.ChooseSpeakerAsync().ConfigureAwait(true))
                {
                    return;
                }

                var (message, isError) = await play(service).ConfigureAwait(true);
                ServiceHelper.Get<ViewModels.PlayerViewModel>().ShowShortcutResult(message, isError);
            }
            catch (Exception)
            {
                // Un partage ne doit jamais fermer l'application.
            }
        });
    }

    /// <summary>Au lancement à froid, l'interface n'existe pas encore : on l'attend quelques secondes.</summary>
    private static async Task<Shell?> WaitForShellAsync()
    {
        for (var attempt = 0; attempt < 50 && Shell.Current is null; attempt++)
        {
            await Task.Delay(100).ConfigureAwait(true);
        }

        return Shell.Current;
    }

    /// <summary>
    /// Un raccourci de l'icône a été touché (MauiProgram : OnAppAction). L'action se
    /// fait en tâche de fond ; l'onglet Lecture s'affiche et en donne le compte rendu.
    /// </summary>
    public static void HandleAppAction(Microsoft.Maui.ApplicationModel.AppAction action)
    {
        var id = action?.Id;

        MainThread.BeginInvokeOnMainThread(async () =>
        {
            try
            {
                var (message, isError) = await ServiceHelper.Get<Services.ShortcutRunner>().RunAsync(id).ConfigureAwait(true);

                if (string.IsNullOrWhiteSpace(message))
                {
                    return;
                }

                if (Shell.Current is { } shell)
                {
                    await shell.GoToAsync("//player").ConfigureAwait(true);
                }

                ServiceHelper.Get<ViewModels.PlayerViewModel>().ShowShortcutResult(message, isError);
            }
            catch (Exception)
            {
                // Un raccourci ne doit jamais fermer l'application.
            }
        });
    }
}
