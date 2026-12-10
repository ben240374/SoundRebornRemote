using CommunityToolkit.Mvvm.Input;
using SoundReborn.Core;
using SoundRebornRemote.App.Services;

namespace SoundRebornRemote.App.ViewModels;

/// <summary>
/// « Redémarrer l'enceinte » (agent 1.15.0), dans la carte Diagnostic : l'enceinte
/// sélectionnée, comme le diagnostic, pas forcément celle qui reçoit les ordres.
/// L'agent dit d'abord ce qu'il fera — un vrai redémarrage, ou seulement celui de
/// ST Reborn sur les modèles qu'un redémarrage logiciel peut laisser éteints —
/// et c'est ce qui est demandé à l'utilisateur avant d'envoyer.
/// </summary>
public sealed partial class SettingsViewModel
{
    [RelayCommand]
    private async Task RestartSpeakerAsync()
    {
        var endpoint = Speakers.SelectedEndpoint ?? Device?.Endpoint;

        if (endpoint is null)
        {
            ShowInfo(Localization.Get("S_SelectFirst"));
            return;
        }

        if (endpoint.StrPort is not int port)
        {
            IsError = true;
            StatusMessage = Localization.Get("S_RestartNeedsAgent");
            return;
        }

        if (IsBusy)
        {
            return;
        }

        var agent = new StrApiClient(endpoint.Host, port, Speakers.Http);
        var name = endpoint.DisplayName;
        IsBusy = true;

        try
        {
            string mode;

            try
            {
                mode = await agent.GetRestartModeAsync().ConfigureAwait(true);
            }
            catch (SpeakerException ex) when (ex.StatusCode == System.Net.HttpStatusCode.NotFound)
            {
                IsError = true;
                StatusMessage = Localization.Get("S_RestartNeedsAgent");
                return;
            }

            var agentOnly = mode == "agent";
            var go = Localization.Get("L_RestartGo");
            var answer = await Shell.Current.DisplayActionSheetAsync(
                Localization.Get(agentOnly ? "L_RestartQuestionAgent" : "L_RestartQuestionSpeaker", name),
                Localization.Get("L_Cancel"),
                null,
                go).ConfigureAwait(true);

            if (answer != go)
            {
                return;
            }

            var done = await agent.RestartAsync().ConfigureAwait(true);
            ShowInfo(Localization.Get((done.Length > 0 ? done : mode) == "agent" ? "S_RestartAgentDone" : "S_RestartSpeakerDone", name));
        }
        catch (SpeakerException ex) when (ex.StatusCode == System.Net.HttpStatusCode.Conflict)
        {
            var body = ex.ResponseBody ?? "";
            IsError = true;
            StatusMessage = body.Contains("updating", StringComparison.OrdinalIgnoreCase) ? Localization.Get("S_RestartUpdating")
                : body.Contains("restarting", StringComparison.OrdinalIgnoreCase) ? Localization.Get("S_RestartAlready", name)
                : Localization.Get("S_RestartRefused", name);
        }
        catch (Exception ex)
        {
            ShowError(ex);
        }
        finally
        {
            IsBusy = false;
        }
    }
}
