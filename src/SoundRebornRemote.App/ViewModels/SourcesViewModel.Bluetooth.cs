using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SoundRebornRemote.App.Services;

namespace SoundRebornRemote.App.ViewModels;

/// <summary>
/// La carte « Bluetooth » des Sources : mettre l'enceinte en mode appairage, ou lui
/// faire oublier les appareils appairés. Le firmware seul le sait faire (port
/// 8090) ; l'agent STR n'a pas de point pour cela. La carte n'apparaît que sur une
/// enceinte qui annonce la source Bluetooth.
/// </summary>
public sealed partial class SourcesViewModel
{
    /// <summary>L'enceinte annonce la source BLUETOOTH : la carte s'affiche.</summary>
    [ObservableProperty]
    private bool _hasBluetooth;

    private void UpdateBluetooth()
        => HasBluetooth = Sources.Any(s => string.Equals(s.Source, "BLUETOOTH", StringComparison.OrdinalIgnoreCase));

    /// <summary>Mode appairage : l'enceinte apparaît dans les réglages Bluetooth du téléphone.</summary>
    [RelayCommand]
    private Task PairBluetoothAsync() => RunAsync(
        d => d.Bose.EnterBluetoothPairingAsync(),
        Localization.Get("S_BluetoothPairing", Device?.Endpoint.DisplayName ?? ""));

    /// <summary>Oublie tous les appareils appairés, après confirmation : chacun devra être appairé de nouveau.</summary>
    [RelayCommand]
    private async Task ForgetBluetoothAsync()
    {
        var device = Device;

        if (device is null)
        {
            IsError = true;
            StatusMessage = Localization.Get("S_NoSpeaker");
            return;
        }

        var forget = Localization.Get("L_BluetoothForget");
        var answer = await Shell.Current.DisplayActionSheetAsync(
            Localization.Get("L_BluetoothForgetAsk", device.Endpoint.DisplayName),
            Localization.Get("L_Cancel"),
            null,
            forget).ConfigureAwait(true);

        if (answer != forget)
        {
            return;
        }

        await RunAsync(d => d.Bose.ClearBluetoothPairedAsync(), Localization.Get("S_BluetoothForgotten", device.Endpoint.DisplayName));
    }
}
