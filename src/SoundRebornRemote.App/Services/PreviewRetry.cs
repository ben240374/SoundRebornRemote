namespace SoundRebornRemote.App.Services;

/// <summary>
/// Les essais d'une écoute sur l'appareil. Le lecteur d'Android refuse parfois une
/// station qu'il pourrait jouer : flux AAC qui ne commence pas sur le début d'une
/// trame, renvoi vers un autre serveur avec un jeton, serveur qui refuse une
/// connexion. On réessaie donc seul avant de dire que la station ne joue pas.
///
/// Règles :
///   – au plus <see cref="Attempts"/> essais ;
///   – le premier donne l'adresse de la station telle quelle au lecteur ;
///   – les suivants passent par <c>fallback</c> : le relais local de
///     l'application, qui ouvre lui-même le flux et le sert déjà propre ;
///   – une écoute arrêtée ou remplacée (<paramref name="ct"/>) s'arrête aussitôt.
/// </summary>
public static class PreviewRetry
{
    /// <summary>Nombre d'essais au plus.</summary>
    public static int Attempts { get; set; } = 3;

    /// <summary>Pause entre deux essais : le serveur a le temps de libérer la connexion.</summary>
    public static TimeSpan Pause { get; set; } = TimeSpan.FromMilliseconds(500);

    /// <summary>
    /// Lance <paramref name="start"/> jusqu'à ce qu'il réussisse. Lève la dernière
    /// erreur quand tous les essais ont échoué.
    /// </summary>
    public static async Task RunAsync(
        string url,
        Func<string, CancellationToken, Task> start,
        Func<string, CancellationToken, Task<string>> fallback,
        CancellationToken ct)
    {
        var target = url;

        for (var attempt = 1; ; attempt++)
        {
            ct.ThrowIfCancellationRequested();

            try
            {
                await start(target, ct).ConfigureAwait(false);
                return;
            }
            catch (Exception) when (attempt < Attempts && !ct.IsCancellationRequested)
            {
                // Échec du lecteur, ou flux muet jusqu'au bout du délai : on recommence,
                // par le relais local cette fois.
            }

            await Task.Delay(Pause, ct).ConfigureAwait(false);

            try
            {
                target = await fallback(url, ct).ConfigureAwait(false);
            }
            catch (OperationCanceledException) when (ct.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception)
            {
                // Relais impossible à démarrer : on réessaie l'adresse telle quelle.
                target = url;
            }
        }
    }
}
