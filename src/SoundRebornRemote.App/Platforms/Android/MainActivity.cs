using Android.App;
using Android.Content.PM;
using Android.Media;
using Android.OS;
using Android.Views;
using Microsoft.Maui.ApplicationModel;
using SoundRebornRemote.App.Services;

namespace SoundRebornRemote.App;

[Activity(
    Theme = "@style/Maui.SplashTheme",
    MainLauncher = true,
    LaunchMode = LaunchMode.SingleTop,
    ConfigurationChanges = ConfigChanges.ScreenSize
        | ConfigChanges.Orientation
        | ConfigChanges.UiMode
        | ConfigChanges.ScreenLayout
        | ConfigChanges.SmallestScreenSize
        | ConfigChanges.Density)]
// Raccourcis de l'icône (AppActions de MAUI) : l'intention qui les porte arrive ici.
[IntentFilter(new[] { Microsoft.Maui.ApplicationModel.Platform.Intent.ActionAppAction },
    Categories = new[] { global::Android.Content.Intent.CategoryDefault })]
public class MainActivity : MauiAppCompatActivity
{
    // ---------------------------------------------------------- Balayage d'onglet
    //
    // Le geste est reconnu ici, au niveau de l'activité, et non par un
    // SwipeGestureRecognizer posé sur les pages : un tel reconnaisseur capte le
    // toucher sur le ScrollView et bloque le défilement de la page.
    //
    // DispatchTouchEvent ne fait qu'observer le toucher au passage, puis le
    // transmet inchangé à la vue visée (« return base.… » dans tous les cas).
    // Le défilement, les curseurs et les boutons gardent donc exactement leur
    // comportement d'origine.

    /// <summary>Course horizontale minimale, en dp.</summary>
    private const double MinimumTravel = 110;

    /// <summary>Au-delà, c'est un glissement réfléchi et non un balayage.</summary>
    private const long MaximumDuration = 450;

    /// <summary>Le geste doit être franchement horizontal.</summary>
    private const double HorizontalRatio = 2.5;

    private float _downX;
    private float _downY;
    private long _downAt;
    private bool _tracking;

    protected override void OnCreate(Bundle? savedInstanceState)
    {
        base.OnCreate(savedInstanceState);

        // Lancée par un partage (ShareReceiverActivity). Une activité recréée par
        // le système rapporte l'intention d'origine : on ne la traite qu'au premier
        // démarrage, sinon le même lien rouvrirait la page.
        if (savedInstanceState is null)
        {
            TakeSharedText(Intent);
            TakeSharedAudio(Intent);
        }
    }

    // ---------------------------------------------------------- Raccourcis de l'icône
    //
    // MAUI lit l'intention d'un raccourci dans ces deux points : au retour au
    // premier plan (application lancée par le raccourci) et à l'arrivée d'une
    // nouvelle intention (application déjà ouverte, activité « SingleTop »).

    protected override void OnResume()
    {
        base.OnResume();
        Microsoft.Maui.ApplicationModel.Platform.OnResume(this);
    }

    protected override void OnNewIntent(global::Android.Content.Intent? intent)
    {
        base.OnNewIntent(intent);
        Microsoft.Maui.ApplicationModel.Platform.OnNewIntent(intent);
        TakeSharedText(intent);
        TakeSharedAudio(intent);
    }

    // ---------------------------------------------------------- Texte partagé
    //
    // Relayé par ShareReceiverActivity sous une action propre à l'application :
    // ni MAUI ni les raccourcis ne la connaissent, et l'intention ne sert qu'une fois.

    private static void TakeSharedText(global::Android.Content.Intent? intent)
    {
        try
        {
            if (intent?.Action != ShareReceiverActivity.SharedTextAction)
            {
                return;
            }

            var text = intent.GetStringExtra(ShareReceiverActivity.SharedTextExtra);

            // Consommée : un retour à l'activité ne doit pas la rejouer.
            intent.SetAction(null);
            intent.RemoveExtra(ShareReceiverActivity.SharedTextExtra);

            App.HandleSharedText(text);
        }
        catch (Exception)
        {
            // Un partage ne doit jamais empêcher l'application de s'ouvrir.
        }
    }

    // ---------------------------------------------------------- Fichiers audio partagés
    //
    // Relayés par ShareReceiverActivity avec l'autorisation de les lire : ils sont
    // copiés tout de suite, en tâche de fond, puis joués sur l'enceinte.

    private void TakeSharedAudio(global::Android.Content.Intent? intent)
    {
        try
        {
            if (intent?.Action != ShareReceiverActivity.SharedAudioAction)
            {
                return;
            }

            var uris = (intent.GetStringArrayExtra(ShareReceiverActivity.SharedAudioExtra) ?? Array.Empty<string>())
                .Select(text => global::Android.Net.Uri.Parse(text))
                .OfType<global::Android.Net.Uri>()
                .ToList();

            // Consommée : un retour à l'activité ne doit pas la rejouer.
            intent.SetAction(null);
            intent.RemoveExtra(ShareReceiverActivity.SharedAudioExtra);

            if (uris.Count == 0)
            {
                return;
            }

            var context = ApplicationContext ?? this;

            _ = Task.Run(async () =>
            {
                try
                {
                    App.HandleSharedAudio(await SharedAudioImporter.ImportAsync(context, uris).ConfigureAwait(false));
                }
                catch (Exception)
                {
                    App.HandleSharedAudio(Array.Empty<SoundReborn.Core.Sharing.SharedAudioFile>());
                }
            });
        }
        catch (Exception)
        {
            // Un partage ne doit jamais empêcher l'application de s'ouvrir.
        }
    }

    // ---------------------------------------------------------- Touches de volume
    //
    // Application ouverte, les touches de volume du téléphone règlent l'enceinte
    // pilotée (réglage « Contrôle depuis le téléphone »). Le téléphone garde la
    // main quand il joue lui-même du son (écoute d'une station, enregistrement),
    // pendant un appel, ou quand aucune enceinte n'est pilotée.

    private bool _volumeKeyTaken;

    public override bool OnKeyDown([global::Android.Runtime.GeneratedEnum] Keycode keyCode, KeyEvent? e)
    {
        if (keyCode is Keycode.VolumeUp or Keycode.VolumeDown && TakeVolumeKey(keyCode == Keycode.VolumeUp))
        {
            _volumeKeyTaken = true;
            return true;
        }

        return base.OnKeyDown(keyCode, e);
    }

    public override bool OnKeyUp([global::Android.Runtime.GeneratedEnum] Keycode keyCode, KeyEvent? e)
    {
        // Le relâchement d'une touche déjà prise ne doit pas régler le téléphone.
        if (keyCode is Keycode.VolumeUp or Keycode.VolumeDown && _volumeKeyTaken)
        {
            _volumeKeyTaken = false;
            return true;
        }

        return base.OnKeyUp(keyCode, e);
    }

    private bool TakeVolumeKey(bool up)
    {
        try
        {
            if (GetSystemService(AudioService) is AudioManager audio &&
                (audio.IsMusicActive || (int)audio.Mode != 0))
            {
                return false;
            }

            return SoundRebornRemote.App.Services.ServiceHelper
                .Get<SoundRebornRemote.App.ViewModels.PlayerViewModel>()
                .HandleVolumeKey(up);
        }
        catch (Exception)
        {
            return false;
        }
    }

    /// <summary>Vrai du doigt posé au doigt levé, quand ce geste ne sert qu'au mode écran.</summary>
    private bool _wakeGesture;

    public override bool DispatchTouchEvent(MotionEvent? e)
    {
        // Mode « écran » : un appui sur l'écran noir le rallume, et ce geste-là
        // s'arrête ici, pour ne pas lancer en plus ce qui se trouvait dessous. Le
        // doigt posé et le doigt levé sont signalés dans tous les cas : c'est de là
        // que partent les délais du mode écran (écran noir, molette agrandie).
        if (e is not null)
        {
            var ends = e.ActionMasked is MotionEventActions.Up or MotionEventActions.Cancel;

            if (e.ActionMasked == MotionEventActions.Down)
            {
                _wakeGesture = SoundRebornRemote.App.Services.ScreenWake.TouchStarted();
            }

            if (ends)
            {
                SoundRebornRemote.App.Services.ScreenWake.TouchEnded();
            }

            if (_wakeGesture)
            {
                if (ends)
                {
                    _wakeGesture = false;
                }

                return true;
            }
        }

        try
        {
            Observe(e);
        }
        catch (Exception)
        {
            // Un geste mal interprété ne doit jamais empêcher le toucher
            // d'atteindre l'interface.
            _tracking = false;
        }

        return base.DispatchTouchEvent(e);
    }

    private void Observe(MotionEvent? e)
    {
        if (e is null)
        {
            return;
        }

        switch (e.ActionMasked)
        {
            case MotionEventActions.Down:
                _downX = e.GetX();
                _downY = e.GetY();
                _downAt = e.EventTime;
                _tracking = true;
                break;

            case MotionEventActions.PointerDown:
                // Deux doigts : pincement ou autre, ce n'est pas un balayage.
                _tracking = false;
                break;

            case MotionEventActions.Cancel:
                _tracking = false;
                break;

            case MotionEventActions.Up:
                if (_tracking)
                {
                    Evaluate(e);
                }

                _tracking = false;
                break;
        }
    }

    private void Evaluate(MotionEvent e)
    {
        // « this. » explicite : le projet possède un dossier Resources, autant ne
        // laisser aucun doute sur la propriété visée (celle de l'activité).
        var density = this.Resources?.DisplayMetrics?.Density ?? 1f;

        if (density <= 0f)
        {
            density = 1f;
        }

        var dx = (e.GetX() - _downX) / density;
        var dy = (e.GetY() - _downY) / density;
        var elapsed = e.EventTime - _downAt;

        if (elapsed <= 0 || elapsed > MaximumDuration)
        {
            return;
        }

        if (Math.Abs(dx) < MinimumTravel)
        {
            return;
        }

        if (Math.Abs(dx) < Math.Abs(dy) * HorizontalRatio)
        {
            return;
        }

        // Vers la gauche : on avance dans la barre d'onglets.
        var step = dx < 0 ? 1 : -1;

        MainThread.BeginInvokeOnMainThread(() => TabSwipe.Move(step));
    }
}
