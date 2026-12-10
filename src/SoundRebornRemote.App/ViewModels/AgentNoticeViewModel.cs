using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SoundReborn.Core;
using SoundRebornRemote.App.Services;

namespace SoundRebornRemote.App.ViewModels;

/// <summary>
/// Le bandeau ambre de l'onglet Lecture : une ou plusieurs enceintes ont un agent
/// STR plus ancien que la version pour laquelle l'application est faite
/// (<see cref="AgentRequirement.Recommended"/>). Il nomme les enceintes et leur
/// version, dit ce qui ne marchera pas, et comment mettre l'agent à jour.
///
/// Rien n'est bloqué pour autant : le minimum bloquant reste
/// <see cref="AgentRequirement.Minimum"/>. Une version inconnue ne compte pas.
/// La croix masque le bandeau jusqu'à ce qu'une version change (une enceinte mise
/// à jour mais encore en retard, une nouvelle enceinte en retard) : il revient alors.
/// </summary>
public sealed partial class AgentNoticeViewModel : BaseViewModel
{
    /// <summary>Les enceintes et versions du bandeau masqué : « id=version » triés.</summary>
    public const string DismissedKey = "agent_notice_dismissed";

    private string _signature = "";

    public AgentNoticeViewModel(SpeakerManager speakers) : base(speakers)
    {
        Speakers.KnownSpeakersChanged += (_, _) => OnMainThread(Recompute);
        Localization.LanguageChanged += (_, _) => OnMainThread(Recompute);
        Recompute();
    }

    [ObservableProperty]
    private bool _showBanner;

    /// <summary>« Cuisine a l'agent STR 1.13.0 ; l'application est faite pour la 1.15.0. »</summary>
    [ObservableProperty]
    private string _title = "";

    /// <summary>« Ne marcheront pas : … ».</summary>
    [ObservableProperty]
    private string _missing = "";

    /// <summary>Relit la liste des enceintes connues et leur version.</summary>
    public void Recompute()
    {
        var late = Speakers.KnownSpeakers
            .Where(s => s.HasStr && AgentRequirement.IsBelow(s.AgentVersion, AgentRequirement.Recommended))
            .Select(s => (s.DisplayName, Id: string.IsNullOrWhiteSpace(s.DeviceId) ? s.Host : s.DeviceId, Version: AgentRequirement.Parse(s.AgentVersion)!))
            .OrderBy(s => s.DisplayName, StringComparer.CurrentCultureIgnoreCase)
            .ToList();

        _signature = string.Join(";", late.Select(s => $"{s.Id}={s.Version}").OrderBy(x => x, StringComparer.Ordinal));

        if (late.Count == 0)
        {
            Title = "";
            Missing = "";
            ShowBanner = false;
            return;
        }

        Title = late.Count == 1
            ? Localization.Get("L_AgentNoticeOne", late[0].DisplayName, Label(late[0].Version), AgentRequirement.RecommendedLabel)
            : Localization.Get("L_AgentNoticeMany", late.Count, AgentRequirement.RecommendedLabel,
                string.Join(", ", late.Select(s => $"{s.DisplayName} ({Label(s.Version)})")));

        Missing = MissingFor(late.Min(s => s.Version)!);
        ShowBanner = !string.Equals(ReadDismissed(), _signature, StringComparison.Ordinal);
    }

    /// <summary>Ce qui manque à un agent de cette version, du plus ancien au plus récent.</summary>
    public static string MissingFor(Version version)
    {
        var parts = new List<string>();

        if (version < AgentRequirement.Release110)
        {
            parts.Add(Localization.Get("L_AgentMiss110"));
        }

        if (version < AgentRequirement.PortableBattery)
        {
            parts.Add(Localization.Get("L_AgentMiss1102"));
        }

        if (version < AgentRequirement.AlarmFadeIn)
        {
            parts.Add(Localization.Get("L_AgentMiss113"));
        }

        if (version < AgentRequirement.Release115)
        {
            parts.Add(Localization.Get("L_AgentMiss115"));
        }

        return parts.Count == 0 ? "" : Localization.Get("L_AgentNoticeMissing", string.Join(" ; ", parts));
    }

    /// <summary>« Comment mettre à jour » : l'explication, et la page de ST Reborn.</summary>
    [RelayCommand]
    private async Task HowToAsync()
    {
        var open = Localization.Get("L_AgentNoticeOpenPage");
        var choice = await Shell.Current.DisplayActionSheetAsync(
            Localization.Get("L_AgentNoticeHowText", AgentRequirement.RecommendedLabel),
            Localization.Get("L_Cancel"),
            null,
            open).ConfigureAwait(true);

        if (choice != open)
        {
            return;
        }

        try
        {
            await Launcher.Default.OpenAsync(AgentReleaseClient.ReleasesPage).ConfigureAwait(true);
        }
        catch (Exception)
        {
            // Pas de navigateur : l'explication suffit.
        }
    }

    /// <summary>La croix : masqué jusqu'au prochain changement de version.</summary>
    [RelayCommand]
    private void Dismiss()
    {
        try
        {
            Preferences.Default.Set(DismissedKey, _signature);
        }
        catch (Exception)
        {
            // Sans stockage, masqué pour cette fois seulement.
        }

        ShowBanner = false;
    }

    private static string ReadDismissed()
    {
        try
        {
            return Preferences.Default.Get(DismissedKey, "");
        }
        catch (Exception)
        {
            return "";
        }
    }

    private static string Label(Version version) => $"{version.Major}.{version.Minor}.{version.Build}";
}
