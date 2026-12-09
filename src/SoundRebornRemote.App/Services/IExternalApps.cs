namespace SoundRebornRemote.App.Services;

/// <summary>Les autres applications du téléphone que l'on peut ouvrir directement.</summary>
public interface IExternalApps
{
    /// <summary>
    /// Ouvre Shazam, qui écoute alors l'enceinte par le micro. Faux quand
    /// l'application n'est pas installée ou n'a pas pu s'ouvrir.
    /// </summary>
    Task<bool> OpenShazamAsync();
}

/// <summary>Sans accès aux autres applications (hors Android, essais).</summary>
public sealed class NoExternalApps : IExternalApps
{
    public static NoExternalApps Instance { get; } = new();

    public Task<bool> OpenShazamAsync() => Task.FromResult(false);
}
