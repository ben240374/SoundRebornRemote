using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SoundReborn.Core;
using SoundReborn.Core.Models;
using SoundRebornRemote.App.Services;

namespace SoundRebornRemote.App.ViewModels;

/// <summary>
/// La carte « Batterie » des Réglages, pour l'enceinte DÉSIGNÉE : seulement sur une
/// SoundTouch Portable avec l'agent STR 1.10.2 ou plus récent. Elle montre la
/// charge et règle le bip de batterie faible (à 20 % et 10 %, enceinte allumée),
/// enregistré dès qu'on touche la case, comme les réglages de l'écran.
/// </summary>
public sealed partial class BatterySettingsViewModel : BaseViewModel
{
    private int _loadVersion;

    /// <summary>Vrai pendant qu'on pose la valeur lue : la case ne doit rien envoyer.</summary>
    private bool _applying;

    private StrApiClient? _agent;

    public BatterySettingsViewModel(SpeakerManager speakers) : base(speakers)
    {
        // Le texte de la charge suit la langue de l'application.
        Localization.LanguageChanged += (_, _) => OnMainThread(() =>
        {
            if (IsAvailable)
            {
                _ = LoadAsync();
            }
        });
    }

    /// <summary>L'enceinte a une batterie : la carte s'affiche.</summary>
    [ObservableProperty]
    private bool _isAvailable;

    /// <summary>« 🔋 62 % · ≈ 3 h 10 ».</summary>
    [ObservableProperty]
    private string _levelText = "";

    [ObservableProperty]
    private bool _isLow;

    /// <summary>Le bip de batterie faible.</summary>
    [ObservableProperty]
    private bool _warnTone;

    [ObservableProperty]
    private bool _isTesting;

    /// <summary>Relit la batterie de l'enceinte désignée. Une lecture dépassée par une autre est jetée.</summary>
    public async Task LoadAsync()
    {
        var version = ++_loadVersion;
        var target = Speakers.SelectedEndpoint ?? Device?.Endpoint;
        var agent = AgentFor(target);

        if (agent is null)
        {
            _agent = null;
            Apply(null);
            return;
        }

        StrBattery? battery;

        try
        {
            battery = await agent.GetBatteryAsync().ConfigureAwait(true);
        }
        catch (Exception)
        {
            // Agent antérieur à 1.10.2 (404) ou enceinte injoignable : pas de carte.
            battery = null;
        }

        if (version != _loadVersion)
        {
            return;
        }

        _agent = agent;
        Apply(battery);
    }

    private void Apply(StrBattery? battery)
    {
        _applying = true;

        try
        {
            IsAvailable = battery is { Supported: true };
            LevelText = battery is { Supported: true, Known: true }
                ? PlayerViewModel.DescribeBattery(battery)
                : battery is { Supported: true } ? Localization.Get("L_BatteryUnknown") : "";
            IsLow = battery?.IsLow == true;
            WarnTone = battery?.WarnTone == true;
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

    partial void OnWarnToneChanged(bool value)
    {
        if (!_applying)
        {
            _ = SaveWarnToneAsync(value);
        }
    }

    private async Task SaveWarnToneAsync(bool on)
    {
        var agent = _agent;

        if (agent is null)
        {
            return;
        }

        try
        {
            await agent.SetBatteryWarnToneAsync(on).ConfigureAwait(true);
            ShowInfo(Localization.Get(on ? "S_BatteryToneOn" : "S_BatteryToneOff"));
        }
        catch (Exception ex)
        {
            ShowError(ex);

            // Ce que l'enceinte a vraiment.
            await LoadAsync().ConfigureAwait(true);
        }
    }

    /// <summary>« Essayer » : l'enceinte montre l'avertissement et fait le bip, tout de suite.</summary>
    [RelayCommand]
    private async Task TestAsync()
    {
        var agent = _agent;

        if (agent is null || IsTesting)
        {
            return;
        }

        IsTesting = true;

        try
        {
            await agent.TestBatteryWarningAsync().ConfigureAwait(true);
            ShowInfo(Localization.Get("S_BatteryTestSent"));
        }
        catch (Exception ex)
        {
            ShowError(ex);
        }
        finally
        {
            IsTesting = false;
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
