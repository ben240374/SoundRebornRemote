using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SoundReborn.Core;
using SoundReborn.Core.Models;
using SoundRebornRemote.App.Services;

namespace SoundRebornRemote.App.ViewModels;

/// <summary>
/// Choix de l'enceinte et de la langue, plus un bloc de diagnostic pour
/// comprendre ce que l'enceinte expose réellement.
/// </summary>
public sealed partial class SettingsViewModel : BaseViewModel
{
    private readonly SpeakerDiscovery _discovery;
    private readonly ArtworkCache _artwork;
    private readonly ZoneLocator _zones;
    private bool _suppressLanguageApply;
    private bool _suppressThemeApply;

    public SettingsViewModel(
        SpeakerManager speakers, SpeakerDiscovery discovery, ArtworkCache artwork, ZoneLocator zones)
        : base(speakers)
    {
        _discovery = discovery;
        _artwork = artwork;
        _zones = zones;
        Alarms = new AlarmsViewModel(speakers);
        Display = new DisplaySettingsViewModel(speakers);
        Battery = new BatterySettingsViewModel(speakers);
        FolderKeys = new FolderKeysSettingsViewModel(speakers);

        foreach (var speaker in Speakers.KnownSpeakers)
        {
            KnownSpeakers.Add(speaker);
        }

        foreach (var language in Localization.Available)
        {
            LanguageNames.Add(Localization.NameOf(language));
        }

        // Le Picker travaille sur des chaînes et un index : pas de liaison sur un
        // type d'élément, donc rien que le compilateur XAML puisse mal résoudre.
        _suppressLanguageApply = true;
        SelectedLanguageIndex = Localization.Available.ToList().IndexOf(Localization.Current);
        _suppressLanguageApply = false;

        BuildThemeLabels();
        RefreshStrGap();

        CurrentSpeakerLabel = Localization.Get("L_NoSpeakerSelected");

        // L'enceinte active se change aussi depuis l'onglet Lecture. Sans cet
        // abonnement, cet écran gardait le nom de la précédente : il n'écrivait
        // l'étiquette qu'après sa propre sélection, et son OnAppearing ne
        // travaille qu'au tout premier affichage.
        Speakers.DeviceChanged += (_, _) => OnMainThread(ApplyCurrentSpeaker);

        // Idem pour la liste : une enceinte trouvée ou oubliée ailleurs doit
        // apparaître ou disparaître ici sans attendre un redémarrage.
        Speakers.KnownSpeakersChanged += (_, _) => OnMainThread(Sync);

        ApplyCurrentSpeaker();
        Localization.LanguageChanged += (_, _) => OnMainThread(RefreshLabels);
    }

    /// <summary>
    /// Met l'étiquette en accord avec l'enceinte DÉSIGNÉE — celle que l'utilisateur a
    /// touchée — et non avec celle qui reçoit les commandes. Dans un groupe, les deux
    /// diffèrent : tout est joué par le maître, donc c'est lui qu'on commande, et le
    /// dire ici laisserait croire que la sélection n'a pas été prise en compte.
    /// </summary>
    private void ApplyCurrentSpeaker()
    {
        var selected = Speakers.SelectedEndpoint ?? Device?.Endpoint;

        CurrentSpeakerLabel = selected is null
            ? Localization.Get("L_NoSpeakerSelected")
            : $"{selected.DisplayName} — {selected.Summary}";

        IsRedirected = Speakers.IsRedirected;
        RedirectNote = IsRedirected
            ? Localization.Get("L_CommandsGoTo", Device?.Endpoint.DisplayName ?? "")
            : "";

        Sync();

        // Les réveils appartiennent à l'enceinte désignée : ils suivent la sélection.
        _ = Alarms.LoadAsync();

        // L'écran aussi : chaque enceinte a ses propres réglages.
        _ = Display.LoadAsync();

        // La batterie, sur une SoundTouch Portable.
        _ = Battery.LoadAsync();

        // Les touches de dossier (agent 1.17.0).
        _ = FolderKeys.LoadAsync();
    }

    /// <summary>Réveils et volume de départ de l'enceinte désignée.</summary>
    public AlarmsViewModel Alarms { get; }

    /// <summary>Réglages de l'écran de l'enceinte désignée.</summary>
    public DisplaySettingsViewModel Display { get; }

    /// <summary>Batterie de l'enceinte désignée (SoundTouch Portable).</summary>
    public BatterySettingsViewModel Battery { get; }

    /// <summary>Touches de dossier de l'enceinte désignée : toujours au premier morceau (agent 1.17.0).</summary>
    public FolderKeysSettingsViewModel FolderKeys { get; }

    /// <summary>Vrai quand les commandes partent vers le maître du groupe, pas vers la sélection.</summary>
    [ObservableProperty]
    private bool _isRedirected;

    [ObservableProperty]
    private string _redirectNote = "";

    // ---------------------------------------------------------------- Thème

    public ObservableCollection<string> ThemeNames { get; } = new();

    [ObservableProperty]
    private int _selectedThemeIndex = -1;

    partial void OnSelectedThemeIndexChanged(int value)
    {
        if (_suppressThemeApply || value < 0 || value >= ThemeService.Available.Count)
        {
            return;
        }

        var choice = ThemeService.Available[value];

        if (choice != ThemeService.Current)
        {
            ThemeService.Set(choice);
        }
    }

    private void BuildThemeLabels()
    {
        _suppressThemeApply = true;

        try
        {
            ThemeNames.Clear();

            foreach (var choice in ThemeService.Available)
            {
                ThemeNames.Add(Localization.Get(ThemeService.LabelKey(choice)));
            }

            SelectedThemeIndex = ThemeService.Available.ToList().IndexOf(ThemeService.Current);
        }
        finally
        {
            _suppressThemeApply = false;
        }
    }

    // ------------------------------------------ Contrôle depuis le téléphone

    /// <summary>Les touches de volume du téléphone règlent l'enceinte, application ouverte.</summary>
    [ObservableProperty]
    private bool _phoneVolumeKeys = PhoneControl.VolumeKeysEnabled;

    partial void OnPhoneVolumeKeysChanged(bool value) => PhoneControl.VolumeKeysEnabled = value;

    /// <summary>La notification de lecture quand l'application passe à l'arrière-plan.</summary>
    [ObservableProperty]
    private bool _phoneNotification = PhoneControl.NotificationEnabled;

    partial void OnPhoneNotificationChanged(bool value) => PhoneControl.NotificationEnabled = value;

    // ------------------------------------------ Mode écran

    /// <summary>
    /// Minutes sans toucher avant que le mode écran passe au noir (1 à 15). Le
    /// curseur glisse librement ; on enregistre et on affiche la minute entière.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(ScreenSleepLabel))]
    private double _screenSleepMinutes = ScreenModeSettings.SleepMinutes;

    partial void OnScreenSleepMinutesChanged(double value)
        => ScreenModeSettings.SleepMinutes = ScreenModeSettings.ClampMinutes((int)Math.Round(value));

    /// <summary>« 5 min » : le même mot dans les six langues.</summary>
    public string ScreenSleepLabel => $"{ScreenModeSettings.ClampMinutes((int)Math.Round(ScreenSleepMinutes))} min";

    /// <summary>
    /// Secondes sans toucher avant que la molette de volume agrandie se réduise
    /// (3 à 30). Même principe que le délai de l'écran noir.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(ScreenVolumeLabel))]
    private double _screenVolumeSeconds = ScreenModeSettings.VolumeSeconds;

    partial void OnScreenVolumeSecondsChanged(double value)
        => ScreenModeSettings.VolumeSeconds = ScreenModeSettings.ClampSeconds((int)Math.Round(value));

    /// <summary>« 5 s » : le même symbole dans les six langues.</summary>
    public string ScreenVolumeLabel => $"{ScreenModeSettings.ClampSeconds((int)Math.Round(ScreenVolumeSeconds))} s";

    /// <summary>Alignement des titres et des boutons du mode écran, en paysage : left, center ou right.</summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(ScreenAlignLeft), nameof(ScreenAlignCenter), nameof(ScreenAlignRight))]
    private string _screenAlignment = ScreenModeSettings.Alignment;

    public bool ScreenAlignLeft => ScreenAlignment == ScreenModeSettings.AlignLeft;

    public bool ScreenAlignCenter => ScreenAlignment == ScreenModeSettings.AlignCenter;

    public bool ScreenAlignRight => ScreenAlignment == ScreenModeSettings.AlignRight;

    /// <summary>Une pastille d'alignement touchée : enregistrée aussitôt.</summary>
    [RelayCommand]
    private void SetScreenAlignment(string? alignment)
    {
        ScreenModeSettings.Alignment = ScreenModeSettings.NormalizeAlignment(alignment);
        ScreenAlignment = ScreenModeSettings.Alignment;
    }

    /// <summary>L'heure en haut du mode écran.</summary>
    [ObservableProperty]
    private bool _screenShowClock = ScreenModeSettings.ShowClock;

    partial void OnScreenShowClockChanged(bool value) => ScreenModeSettings.ShowClock = value;

    /// <summary>Le nom de l'enceinte en haut du mode écran.</summary>
    [ObservableProperty]
    private bool _screenShowSpeaker = ScreenModeSettings.ShowSpeaker;

    partial void OnScreenShowSpeakerChanged(bool value) => ScreenModeSettings.ShowSpeaker = value;

    // ------------------------------------------ Enceintes sans agent STR

    /// <summary>
    /// Vrai dès qu'une enceinte connue répond sur le port 8090 sans qu'aucun agent
    /// STR n'écoute. Le balayage relève déjà l'information ; ce bloc la rend visible
    /// et renvoie vers l'outil d'installation, qui n'est pas celui-ci.
    /// </summary>
    [ObservableProperty]
    private bool _hasSpeakersWithoutStr;

    [ObservableProperty]
    private string _strMissingSummary = "";

    private void RefreshStrGap()
    {
        var missing = KnownSpeakers.Count(s => s.NeedsStr);

        HasSpeakersWithoutStr = missing > 0;

        StrMissingSummary = missing switch
        {
            0 => "",
            1 => Localization.Get("L_StrMissingOne"),
            _ => Localization.Get("L_StrMissingMany", missing),
        };

        // Même bloc, pour un agent présent mais antérieur à la version minimale.
        var outdated = KnownSpeakers.Count(s => s.HasStr && AgentRequirement.IsTooOld(s.AgentVersion));

        HasOutdatedAgents = outdated > 0;

        OutdatedAgentSummary = outdated switch
        {
            0 => "",
            1 => Localization.Get("L_AgentOldOne", AgentRequirement.MinimumLabel),
            _ => Localization.Get("L_AgentOldMany", outdated, AgentRequirement.MinimumLabel),
        };
    }

    /// <summary>Vrai dès qu'une enceinte connue annonce un agent STR antérieur à la version minimale.</summary>
    [ObservableProperty]
    private bool _hasOutdatedAgents;

    [ObservableProperty]
    private string _outdatedAgentSummary = "";

    [RelayCommand]
    private void ClearArtCache()
    {
        _artwork.Clear();
        ShowInfo(Localization.Get("S_ArtCacheCleared"));
    }

    // ---------------------------------------------------------------- À propos

    public const string StrSourceCode = "https://github.com/JRpersonal/streborn";

    /// <summary>
    /// Le site STR est traduit et sert chaque langue sous son propre chemin.
    /// On vise directement celui de la langue choisie dans l'application, au lieu
    /// de laisser le navigateur décider selon ses propres préférences.
    /// </summary>
    public string StrWebsite => Localization.Current switch
    {
        AppLanguage.French => "https://st-reborn.de/fr/",
        AppLanguage.German => "https://st-reborn.de/de/",
        AppLanguage.Dutch => "https://st-reborn.de/nl/",
        AppLanguage.Spanish => "https://st-reborn.de/es/",
        _ => "https://st-reborn.de/",
    };

    /// <summary>Le développeur de l'application, montré dans « À propos ».</summary>
    public const string DeveloperNameText = "Benoît Barbaix";

    /// <summary>L'adresse de contact publique du développeur.</summary>
    public const string DeveloperEmailText = "bno.it.dev@gmail.com";

    public string DeveloperName => DeveloperNameText;

    public string DeveloperEmail => DeveloperEmailText;

    /// <summary>Ouvre l'application de messagerie, l'adresse déjà remplie.</summary>
    public string DeveloperMailto => "mailto:" + DeveloperEmailText;

    /// <summary>La page Ko-fi du développeur : un lien, aucun paiement dans l'application.</summary>
    public const string DonationUrl = "https://ko-fi.com/bnoitdev";

    public string SupportUrl => DonationUrl;

    /// <summary>Faux dans la version Google Play, aux règles de paiement plus strictes.</summary>
    public static bool SupportAvailable =>
#if PLAY_STORE
        false;
#else
        true;
#endif

    public bool ShowSupport => SupportAvailable;

    /// <summary>
    /// Le QR code de la dernière version sur GitHub (À propos). Absent de la version
    /// Google Play, comme la mise à jour depuis GitHub.
    /// </summary>
    public bool ShowLatestQr => UpdateViewModel.IsAvailable;

    /// <summary>« V1.20.0 », sous le nom de l'application dans « À propos ».</summary>
    public string VersionNumber
    {
        get
        {
            try
            {
                return $"V{AppInfo.Current.VersionString}";
            }
            catch (Exception)
            {
                return "";
            }
        }
    }

    /// <summary>« SoundReborn Remote V1.6.4 » — le code de version Android n'intéresse personne.</summary>
    public string AppVersion
    {
        get
        {
            try
            {
                return $"{AppInfo.Current.Name} V{AppInfo.Current.VersionString}";
            }
            catch (Exception)
            {
                return "SoundReborn Remote";
            }
        }
    }

    [RelayCommand]
    private async Task OpenUrlAsync(string? url)
    {
        if (string.IsNullOrWhiteSpace(url))
        {
            return;
        }

        try
        {
            await Launcher.Default.OpenAsync(new Uri(url)).ConfigureAwait(true);
        }
        catch (Exception ex)
        {
            ShowError(ex);
        }
    }

    public ObservableCollection<SpeakerEndpoint> KnownSpeakers { get; } = new();

    public ObservableCollection<string> LanguageNames { get; } = new();

    [ObservableProperty]
    private int _selectedLanguageIndex = -1;

    partial void OnSelectedLanguageIndexChanged(int value)
    {
        if (_suppressLanguageApply || value < 0 || value >= Localization.Available.Count)
        {
            return;
        }

        var language = Localization.Available[value];

        if (language != Localization.Current)
        {
            Localization.SetLanguage(language);
        }
    }

    [ObservableProperty]
    private bool _isScanning;

    [ObservableProperty]
    private string _manualHost = "";

    [ObservableProperty]
    private string _currentSpeakerLabel = "";

    [ObservableProperty]
    private string _diagnostics = "";

    [ObservableProperty]
    private bool _hasDiagnostics;

    [RelayCommand]
    private async Task ScanAsync()
    {
        if (IsScanning)
        {
            return;
        }

        IsScanning = true;
        ShowInfo(Localization.Get("S_Scanning"));

        try
        {
            // DiscoverAsync interroge le mDNS en premier et ne balaie le /24 que si
            // personne ne s'est annoncé : sur un réseau ordinaire, la liste arrive en
            // une seconde ou deux au lieu de 254 requêtes HTTP.
            var found = await _discovery.DiscoverAsync(speaker => OnMainThread(() =>
            {
                Speakers.Remember(speaker);

                if (!KnownSpeakers.Contains(speaker))
                {
                    KnownSpeakers.Add(speaker);
                }
            })).ConfigureAwait(true);

            Sync();

            ShowInfo(found.Count switch
            {
                0 => Localization.Get("S_NoneFound"),
                1 => Localization.Get("S_OneFound"),
                _ => Localization.Get("S_ManyFound", found.Count),
            });
        }
        catch (Exception ex)
        {
            ShowError(ex);
        }
        finally
        {
            IsScanning = false;
        }
    }

    [RelayCommand]
    private async Task AddManualAsync()
    {
        var host = ManualHost?.Trim();

        if (string.IsNullOrWhiteSpace(host))
        {
            ShowInfo(Localization.Get("S_EnterIp"));
            return;
        }

        IsScanning = true;

        try
        {
            var speaker = await _discovery.ProbeAsync(host).ConfigureAwait(true);

            if (speaker is null)
            {
                IsError = true;
                StatusMessage = Localization.Get("S_NothingAt", host);
                return;
            }

            Speakers.Remember(speaker);
            Sync();
            ManualHost = "";
            ShowInfo(Localization.Get("S_Added", speaker.DisplayName));
        }
        catch (Exception ex)
        {
            ShowError(ex);
        }
        finally
        {
            IsScanning = false;
        }
    }

    [RelayCommand]
    private async Task SelectAsync(SpeakerEndpoint? speaker)
    {
        if (speaker is null)
        {
            return;
        }

        IsBusy = true;

        try
        {
            var device = await Speakers.SelectAsync(speaker).ConfigureAwait(true);

            // L'étiquette suit DeviceChanged ; on ne l'écrit pas une seconde fois ici,
            // deux sources pour la même valeur finissent toujours par diverger.
            ShowInfo(Localization.Get("S_Connected", device.Endpoint.DisplayName));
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

    [RelayCommand]
    private void Forget(SpeakerEndpoint? speaker)
    {
        if (speaker is null)
        {
            return;
        }

        Speakers.Forget(speaker);
        KnownSpeakers.Remove(speaker);
        RefreshStrGap();
        ShowInfo(Localization.Get("S_Removed", speaker.DisplayName));
    }

    /// <summary>
    /// Relit les informations de l'enceinte SÉLECTIONNÉE — celle qui est nommée en
    /// haut de cet écran — et affiche ce qu'elle accepte.
    ///
    /// Pas l'enceinte commandée : dans un groupe, c'est le maître qui la reçoit, et
    /// on se retrouvait alors à interroger toujours la même quelle que soit la
    /// sélection. Les clients sont donc construits sur l'adresse sélectionnée, et on
    /// ne réutilise ceux de la connexion en cours que si elle vise la même enceinte.
    /// </summary>
    [RelayCommand]
    private async Task DiagnoseAsync()
    {
        var endpoint = Speakers.SelectedEndpoint ?? Device?.Endpoint;

        if (endpoint is null)
        {
            ShowInfo(Localization.Get("S_SelectFirst"));
            return;
        }

        var device = Device;
        var isCommanded = device is not null &&
            string.Equals(device.Host, endpoint.Host, StringComparison.OrdinalIgnoreCase);

        var bose = isCommanded ? device!.Bose : new BoseApiClient(endpoint.Host, Speakers.Http);

        IsBusy = true;

        try
        {
            var info = await bose.GetInfoAsync().ConfigureAwait(true);

            // Version relue MAINTENANT, et sur les DEUX ports : c'est justement pour
            // vérifier une mise à jour qu'on ouvre ce bloc, et une réinstallation de
            // l'agent peut le faire changer de port. Interroger le seul port
            // enregistré donnait alors un silence — et le silence, retombant sur la
            // valeur en cache, avait toutes les apparences d'une version relue.
            var probe = await StrApiClient
                .ProbeAsync(endpoint.Host, Speakers.Http, TimeSpan.FromSeconds(4))
                .ConfigureAwait(true);

            string agent;

            if (probe is { } found)
            {
                if (endpoint.StrPort != found.Port ||
                    !string.Equals(endpoint.AgentVersion, found.Version, StringComparison.Ordinal))
                {
                    endpoint.StrPort = found.Port;
                    endpoint.AgentVersion = found.Version;
                    Speakers.SaveKnownSpeakers();
                    RefreshStrGap();
                }

                agent = Localization.Get("D_AgentYes", found.Port) + $", {found.Version}";

                if (AgentRequirement.IsTooOld(found.Version))
                {
                    agent += $" — {Localization.Get("D_AgentTooOld", AgentRequirement.MinimumLabel)}";
                }
            }
            else if (endpoint.HasStr)
            {
                // L'agent ne répond pas maintenant. On montre quand même ce qui est
                // enregistré, mais en le disant : sans cette mention, une version
                // périmée passait pour une version fraîche.
                agent = Localization.Get("D_AgentSilent") +
                    (string.IsNullOrWhiteSpace(endpoint.AgentVersion)
                        ? ""
                        : $" — {Localization.Get("D_AgentStored", endpoint.AgentVersion)}");
            }
            else
            {
                agent = Localization.Get("D_AgentNo");
            }

            var lines = new List<string>
            {
                $"{Localization.Get("D_Name")} : {info.Name}",
                $"{Localization.Get("D_Model")} : {info.Type}",
                $"deviceID : {info.DeviceId}",
                $"{Localization.Get("D_Firmware")} : {info.SoftwareVersion ?? "?"}",
                $"{Localization.Get("D_Address")} : {endpoint.Host}",
                $"{Localization.Get("D_Agent")} : {agent}",
            };

            // Le WebSocket et les capacités de graves ne sont relevés que sur
            // l'enceinte connectée : les annoncer pour une autre serait inventer.
            if (isCommanded)
            {
                var bass = device!.BassCapabilities.Available
                    ? Localization.Get("D_BassRange",
                        device.BassCapabilities.Min,
                        device.BassCapabilities.Max,
                        device.BassCapabilities.Default)
                    : Localization.Get("D_BassNone");

                lines.Add($"{Localization.Get("D_Notifications")} : " +
                          Localization.Get(device.Notifications.IsConnected ? "D_WsUp" : "D_WsDown"));
                lines.Add($"{Localization.Get("L_Bass")} : {bass}");
            }

            try
            {
                var urls = await bose.GetSupportedUrlsAsync().ConfigureAwait(true);
                lines.Add($"{Localization.Get("D_Endpoints")} ({urls.Count}) : {string.Join(", ", urls.Take(30))}");
            }
            catch (Exception)
            {
                lines.Add($"{Localization.Get("D_Endpoints")} : {Localization.Get("D_EndpointsNone")}");
            }

            // Ce que chaque enceinte dit de la zone, et ce que l'application en
            // retient. Quand l'écran et la réalité divergent, la réponse est ici.
            lines.Add($"{Localization.Get("D_Zone")} :");
            lines.AddRange((await _zones.DescribeAsync(endpoint.Host, Speakers.KnownSpeakers).ConfigureAwait(true)).Select(l => "  " + l));

            Diagnostics = string.Join(Environment.NewLine, lines);
            HasDiagnostics = true;
            ShowInfo(null);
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

    /// <summary>Reconnecte l'enceinte mémorisée au lancement de l'application.</summary>
    public async Task InitializeAsync()
    {
        ApplyCurrentSpeaker();

        if (Device is not null)
        {
            return;
        }

        if (await Speakers.TryRestoreAsync().ConfigureAwait(true) is not null)
        {
            // DeviceChanged a déjà remis l'étiquette à jour.
            ShowInfo(null);
        }
    }

    /// <summary>
    /// Remet la langue et le thème choisis en accord avec ceux en vigueur, après
    /// l'importation d'une sauvegarde qui les a changés sans passer par ces listes.
    /// </summary>
    public void SyncAppSettings()
    {
        _suppressLanguageApply = true;
        SelectedLanguageIndex = Localization.Available.ToList().IndexOf(Localization.Current);
        _suppressLanguageApply = false;

        BuildThemeLabels();
    }

    private void RefreshLabels()
    {
        BuildThemeLabels();
        RefreshStrGap();
        Alarms.RebuildLabels();

        // Le lien « Site du projet STR » suit la langue de l'interface.
        OnPropertyChanged(nameof(StrWebsite));

        if (Device is null)
        {
            CurrentSpeakerLabel = Localization.Get("L_NoSpeakerSelected");
        }

        // Le diagnostic déjà affiché reste dans son ancienne langue : on l'efface
        // plutôt que de laisser un texte à moitié traduit.
        Diagnostics = "";
        HasDiagnostics = false;
        ShowInfo(null);
    }

    private void Sync()
    {
        foreach (var speaker in Speakers.KnownSpeakers)
        {
            if (!KnownSpeakers.Contains(speaker))
            {
                KnownSpeakers.Add(speaker);
            }
        }

        for (var i = KnownSpeakers.Count - 1; i >= 0; i--)
        {
            if (!Speakers.KnownSpeakers.Contains(KnownSpeakers[i]))
            {
                KnownSpeakers.RemoveAt(i);
            }
        }

        RefreshStrGap();
    }
}
