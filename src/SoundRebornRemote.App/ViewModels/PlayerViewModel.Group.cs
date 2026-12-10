namespace SoundRebornRemote.App.ViewModels;

/// <summary>
/// L'onglet Lecture prévient la carte « Message vocal » quand l'enceinte pilotée
/// entre dans un groupe ou en sort : elle propose alors d'annoncer sur tout le
/// groupe (agent 1.15.0). Une paire stéréo n'est pas un groupe pour elle : les
/// deux moitiés jouent déjà le même message.
/// </summary>
public sealed partial class PlayerViewModel
{
    private VoiceMessageViewModel? _voice;

    /// <summary>La carte « Message vocal », posée à la construction (MauiProgram).</summary>
    public VoiceMessageViewModel? Voice
    {
        get => _voice;
        set
        {
            _voice = value;
            TellVoiceAboutGroup();
        }
    }

    partial void OnIsGroupActiveChanged(bool value) => TellVoiceAboutGroup();

    partial void OnIsStereoPairChanged(bool value) => TellVoiceAboutGroup();

    private void TellVoiceAboutGroup() => _voice?.SetGrouped(IsGroupActive && !IsStereoPair);
}
