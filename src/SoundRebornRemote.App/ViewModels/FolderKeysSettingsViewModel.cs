using CommunityToolkit.Mvvm.ComponentModel;
using SoundReborn.Core;
using SoundReborn.Core.Models;
using SoundRebornRemote.App.Services;

namespace SoundRebornRemote.App.ViewModels;

/// <summary>
/// La carte « Touches de dossier » des Réglages, pour l'enceinte DÉSIGNÉE (agent
/// STR 1.17.0) : chaque appui sur une touche de dossier ou de liste repart du
/// premier morceau (d'un morceau au hasard en lecture aléatoire) au lieu de
/// reprendre là où elle s'était arrêtée. Désactivé par défaut. Enregistré dès
/// qu'on touche la case ; la carte reste cachée quand l'agent ne connaît pas ce
/// réglage.
/// </summary>
public sealed partial class FolderKeysSettingsViewModel : BaseViewModel
{
    private int _loadVersion;

    /// <summary>Vrai pendant qu'on pose la valeur lue : la case ne doit rien envoyer.</summary>
    private bool _applying;

    private StrApiClient? _agent;

    public FolderKeysSettingsViewModel(SpeakerManager speakers) : base(speakers)
    {
    }

    /// <summary>L'agent connaît le réglage : la carte s'affiche.</summary>
    [ObservableProperty]
    private bool _isAvailable;

    /// <summary>Toujours commencer au premier morceau.</summary>
    [ObservableProperty]
    private bool _fromTop;

    /// <summary>Relit le réglage de l'enceinte désignée. Une lecture dépassée par une autre est jetée.</summary>
    public async Task LoadAsync()
    {
        var version = ++_loadVersion;
        var agent = AgentFor(Speakers.SelectedEndpoint ?? Device?.Endpoint);

        if (agent is null)
        {
            _agent = null;
            Apply(null);
            return;
        }

        bool? enabled;

        try
        {
            enabled = await agent.GetFolderKeysFromTopAsync().ConfigureAwait(true);
        }
        catch (Exception)
        {
            // Agent antérieur à 1.17.0 (404) ou enceinte injoignable : pas de carte.
            enabled = null;
        }

        if (version != _loadVersion)
        {
            return;
        }

        _agent = enabled is null ? null : agent;
        Apply(enabled);
    }

    private void Apply(bool? enabled)
    {
        _applying = true;

        try
        {
            IsAvailable = enabled is not null;
            FromTop = enabled == true;
        }
        finally
        {
            _applying = false;
        }

        if (!IsAvailable)
        {
            StatusMessage = null;
        }
    }

    partial void OnFromTopChanged(bool value)
    {
        if (!_applying)
        {
            _ = SaveAsync(value);
        }
    }

    private async Task SaveAsync(bool on)
    {
        var agent = _agent;

        if (agent is null)
        {
            return;
        }

        try
        {
            await agent.SetFolderKeysFromTopAsync(on).ConfigureAwait(true);
            ShowInfo(Localization.Get(on ? "S_FolderKeysFromTopOn" : "S_FolderKeysFromTopOff"));
        }
        catch (Exception ex)
        {
            ShowError(ex);

            // Ce que l'enceinte a vraiment.
            await LoadAsync().ConfigureAwait(true);
        }
    }

    private StrApiClient? AgentFor(SpeakerEndpoint? target)
    {
        if (target is null)
        {
            return null;
        }

        var device = Device;

        if (device is not null && string.Equals(target.Host, device.Host, StringComparison.OrdinalIgnoreCase))
        {
            return device.Str;
        }

        return target.StrPort is int port ? new StrApiClient(target.Host, port, Speakers.Http) : null;
    }
}
