using Android.Content;
using SoundReborn.Core.Models;
using SoundRebornRemote.App.Services;

namespace SoundRebornRemote.App;

/// <summary>
/// Le widget, la tuile des réglages rapides et la notification de lecture côté Android. Rien ici ne doit gêner
/// l'application : chaque appel au système est protégé.
/// </summary>
public sealed class AndroidRemoteSurfaces : IRemoteSurfaces
{
    private static Context AppContext => Android.App.Application.Context;

    public bool IsSupported => true;

    public void Publish(RemoteSnapshot snapshot)
    {
        try
        {
            SpeakerWidgetProvider.Update(AppContext, snapshot);
        }
        catch (Exception)
        {
            // Pas de widget posé, ou lanceur qui refuse : rien à faire.
        }

        // La tuile des réglages rapides se relit (sans tuile posée : rien).
        SpeakerTileService.RequestUpdate(AppContext);
    }

    public void EnterBackground(RemoteSnapshot snapshot)
    {
        try
        {
            // Android 12+ autorise ce démarrage : l'application quitte à l'instant
            // un état visible. Un refus du système laisse simplement sans notification.
            SpeakerControlService.Start(AppContext);
        }
        catch (Exception)
        {
            // Sans notification, l'enceinte se pilote toujours depuis l'application.
        }
    }

    public void LeaveBackground()
    {
        try
        {
            SpeakerControlService.Stop(AppContext);
        }
        catch (Exception)
        {
            // Service déjà arrêté.
        }
    }
}
