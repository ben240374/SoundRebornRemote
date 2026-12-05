namespace SoundRebornRemote.App.Services;

/// <summary>
/// Lecture d'un morceau sur l'appareil lui-même (le téléphone ou la tablette) :
/// un fichier de la bibliothèque musicale, lu directement sur le serveur de
/// musique du réseau (le NAS). À la différence de l'écoute d'une station
/// (<see cref="IStreamPreview"/>), un morceau a une fin, se met en pause et
/// montre son avancement.
///
/// Toutes les méthodes s'appellent depuis le fil principal.
/// </summary>
public interface ILocalPlayer
{
    /// <summary>Vrai quand l'appareil sait lire un morceau.</summary>
    bool IsSupported { get; }

    /// <summary>
    /// Lit le morceau ; se termine quand le son sort, ou lève une exception si le
    /// fichier ne s'ouvre pas. Arrête d'abord le morceau précédent.
    /// </summary>
    Task PlayAsync(string url, CancellationToken ct);

    void Pause();

    void Resume();

    /// <summary>Arrête et libère le lecteur. Sans effet s'il n'y a rien.</summary>
    void Stop();

    /// <summary>Déplace la lecture à cette position du morceau, en secondes. Sans effet s'il n'y a rien.</summary>
    void SeekTo(double seconds);

    /// <summary>Position dans le morceau, en secondes (0 si inconnue).</summary>
    double PositionSeconds { get; }

    /// <summary>Durée du morceau, en secondes (0 si inconnue).</summary>
    double DurationSeconds { get; }

    /// <summary>Le morceau est arrivé à sa fin.</summary>
    event EventHandler? Ended;

    /// <summary>La lecture s'est interrompue sur une erreur (serveur coupé, fichier illisible).</summary>
    event EventHandler<string>? Failed;
}

/// <summary>Pas de lecture sur l'appareil (autre plateforme, essais).</summary>
public sealed class NoLocalPlayer : ILocalPlayer
{
    public bool IsSupported => false;

    public Task PlayAsync(string url, CancellationToken ct) => throw new NotSupportedException();

    public void Pause()
    {
    }

    public void Resume()
    {
    }

    public void Stop()
    {
    }

    public void SeekTo(double seconds)
    {
    }

    public double PositionSeconds => 0;

    public double DurationSeconds => 0;

    public event EventHandler? Ended
    {
        add { }
        remove { }
    }

    public event EventHandler<string>? Failed
    {
        add { }
        remove { }
    }
}
