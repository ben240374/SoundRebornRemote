using SoundReborn.Core.Models;

namespace SoundRebornRemote.App.Services;

/// <summary>
/// Les réglages et l'état partagé du pilotage depuis le téléphone : touches de
/// volume, notification de lecture, widget.
///
/// Tout passe par les préférences de l'application : le widget et le service de
/// notification les relisent quand l'application est fermée.
/// </summary>
public static class PhoneControl
{
    private const string VolumeKeysKey = "phone_volume_keys";
    private const string NotificationKey = "phone_media_notification";
    private const string SnapshotKey = "remote_snapshot";

    private static readonly object Gate = new();

    /// <summary>Les touches de volume du téléphone règlent l'enceinte quand l'application est ouverte.</summary>
    public static bool VolumeKeysEnabled
    {
        get => Preferences.Default.Get(VolumeKeysKey, true);
        set => Preferences.Default.Set(VolumeKeysKey, value);
    }

    /// <summary>
    /// La notification de lecture (et les touches de volume écran verrouillé)
    /// quand l'application passe à l'arrière-plan pendant que l'enceinte joue.
    /// </summary>
    public static bool NotificationEnabled
    {
        get => Preferences.Default.Get(NotificationKey, true);
        set => Preferences.Default.Set(NotificationKey, value);
    }

    /// <summary>Le dernier état connu de l'enceinte pilotée.</summary>
    public static RemoteSnapshot LoadSnapshot()
    {
        lock (Gate)
        {
            return RemoteSnapshot.Parse(Preferences.Default.Get(SnapshotKey, ""));
        }
    }

    public static void SaveSnapshot(RemoteSnapshot snapshot)
    {
        ArgumentNullException.ThrowIfNull(snapshot);

        lock (Gate)
        {
            Preferences.Default.Set(SnapshotKey, snapshot.Serialize());
        }
    }
}
