using SoundReborn.Core.Models;

namespace SoundRebornRemote.App.Services;

/// <summary>
/// Ce qui pilote l'enceinte hors de l'application : le widget de l'écran
/// d'accueil, et la notification de lecture avec les touches de volume du
/// téléphone quand l'application est à l'arrière-plan.
///
/// L'application leur donne l'état à montrer ; la partie Android
/// (<c>AndroidRemoteSurfaces</c>) fait le reste. Hors Android, rien.
/// </summary>
public interface IRemoteSurfaces
{
    /// <summary>Vrai quand le système sait afficher widget et notification.</summary>
    bool IsSupported { get; }

    /// <summary>L'état à afficher a changé : le widget se redessine.</summary>
    void Publish(RemoteSnapshot snapshot);

    /// <summary>
    /// L'application passe à l'arrière-plan. Quand l'enceinte joue et que
    /// l'utilisateur le veut, la notification de lecture prend le relais.
    /// </summary>
    void EnterBackground(RemoteSnapshot snapshot);

    /// <summary>L'application revient : la notification s'efface, l'application reprend la main.</summary>
    void LeaveBackground();
}

/// <summary>Sans widget ni notification (hors Android, essais).</summary>
public sealed class NoRemoteSurfaces : IRemoteSurfaces
{
    public static NoRemoteSurfaces Instance { get; } = new();

    public bool IsSupported => false;

    public void Publish(RemoteSnapshot snapshot)
    {
    }

    public void EnterBackground(RemoteSnapshot snapshot)
    {
    }

    public void LeaveBackground()
    {
    }
}
