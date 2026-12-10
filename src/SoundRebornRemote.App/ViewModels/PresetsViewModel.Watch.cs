using SoundReborn.Core.Models;

namespace SoundRebornRemote.App.ViewModels;

/// <summary>
/// Les touches relues d'elles-mêmes : une touche rangée, renommée ou changée
/// depuis un autre téléphone (ou l'application STR sur ordinateur) apparaît ici
/// sans rien toucher.
///
/// Tant qu'un onglet qui montre les touches est à l'écran (Présélections, Lecture),
/// le magasin de l'agent est relu à intervalle régulier — une seule petite
/// question à l'agent — et la grille n'est refaite que s'il a changé. Rien ne part
/// application à l'arrière-plan, ni pendant un glisser, une modification ou une
/// relecture déjà en cours. L'agent ne prévient pas lui-même d'un changement de
/// touches : c'est donc à l'application de regarder.
/// </summary>
public sealed partial class PresetsViewModel
{
    /// <summary>Intervalle entre deux relectures du magasin de l'agent.</summary>
    public static TimeSpan WatchInterval { get; set; } = TimeSpan.FromSeconds(20);

    /// <summary>Le nombre d'onglets à l'écran qui montrent les touches.</summary>
    private int _watchers;

    private bool _watchPaused;
    private CancellationTokenSource? _watch;

    /// <summary>Un onglet qui montre les touches apparaît.</summary>
    public void BeginWatching()
    {
        _watchers++;
        UpdateWatch();
    }

    /// <summary>Il disparaît.</summary>
    public void EndWatching()
    {
        if (_watchers > 0)
        {
            _watchers--;
        }

        UpdateWatch();
    }

    /// <summary>Application à l'arrière-plan : plus rien ; au retour, la relecture reprend.</summary>
    public void PauseWatching(bool paused)
    {
        _watchPaused = paused;
        UpdateWatch();
    }

    /// <summary>Vrai tant que la relecture régulière tourne (essais).</summary>
    public bool IsWatching => _watch is not null;

    private void UpdateWatch()
    {
        var wanted = _watchers > 0 && !_watchPaused;

        if (wanted && _watch is null)
        {
            _watch = new CancellationTokenSource();
            _ = WatchLoopAsync(_watch.Token);
        }
        else if (!wanted && _watch is not null)
        {
            _watch.Cancel();
            _watch.Dispose();
            _watch = null;
        }
    }

    private async Task WatchLoopAsync(CancellationToken token)
    {
        try
        {
            while (!token.IsCancellationRequested)
            {
                // Sur le fil de l'interface : la grille se refait là où elle s'affiche.
                await Task.Delay(WatchInterval, token).ConfigureAwait(true);
                await CheckForChangesAsync().ConfigureAwait(true);
            }
        }
        catch (OperationCanceledException)
        {
            // Plus d'onglet à l'écran, ou application à l'arrière-plan.
        }
        catch (Exception)
        {
            // Une relecture ratée n'arrête pas l'application ; l'onglet suivant la relance.
        }
    }

    /// <summary>
    /// Relit le magasin de l'agent ; refait la grille s'il a changé. Vrai quand la
    /// grille a été refaite. Rien pendant une modification, un glisser ou une
    /// relecture, ni pour une enceinte dont la grille n'a pas encore été lue.
    /// </summary>
    public async Task<bool> CheckForChangesAsync()
    {
        var device = Device;

        if (device?.Str is not { } str || !CanCheckNow() || !IsSnapshotOf(device))
        {
            return false;
        }

        IReadOnlyList<StrPreset> store;

        try
        {
            store = await str.GetPresetsAsync().ConfigureAwait(true);
        }
        catch (Exception)
        {
            // Agent muet un instant : la grille reste telle quelle.
            return false;
        }

        // Pendant la question, l'enceinte a pu changer ou une modification commencer.
        if (!ReferenceEquals(device, Device) || !CanCheckNow() ||
            Signature(store) == Signature(_lastStore.Values))
        {
            return false;
        }

        await RefreshAsync().ConfigureAwait(true);
        return true;
    }

    private bool CanCheckNow() => !IsBusy && !IsRefreshing && _draggedKey is null;

    /// <summary>Ce qui se voit d'une touche : un changement de l'un de ces champs refait la grille.</summary>
    private static string Signature(IEnumerable<StrPreset> presets)
        => string.Join('\n', presets
            .OrderBy(p => p.Slot)
            .Select(p => string.Join('|', p.Slot, p.Name, p.Type, p.StreamUrl, p.Uri, p.Art, p.Account, p.Source)));
}
