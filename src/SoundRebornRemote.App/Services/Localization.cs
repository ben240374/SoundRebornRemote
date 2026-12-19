using System.Globalization;

namespace SoundRebornRemote.App.Services;

public enum AppLanguage
{
    French,
    English,
    German,
    Dutch,
    Spanish,
    Italian,
}

/// <summary>
/// Traductions de l'application.
///
/// Volontairement une table en C# plutôt que des fichiers .resx : pas de fichier
/// généré par le concepteur à garder synchronisé, tout compile, et ajouter une
/// langue tient en une colonne de plus dans Add().
///
/// Les libellés de l'interface sont poussés dans le dictionnaire de ressources de
/// l'application ; les vues les consomment via {DynamicResource L_...}, ce qui les
/// met à jour immédiatement quand la langue change, sans redémarrage.
/// Le code (messages d'état) appelle Get() directement.
/// </summary>
public static class Localization
{
    private const string LanguageKey = "app_language";

    private static readonly Dictionary<string, string[]> Table = new(StringComparer.Ordinal);

    static Localization()
    {
        Fill();
        Current = LoadSavedLanguage();

        // Dès le départ, la culture du processus suit la langue choisie : sinon les
        // noms de pays et de langues des filtres sortiraient dans la langue du
        // téléphone, pas dans celle de l'application.
        ApplyCulture(Current);
    }

    /// <summary>Déclenché après chaque changement de langue, une fois les ressources à jour.</summary>
    public static event EventHandler? LanguageChanged;

    public static AppLanguage Current { get; private set; }

    public static IReadOnlyList<AppLanguage> Available { get; } = new[]
    {
        AppLanguage.French,
        AppLanguage.English,
        AppLanguage.German,
        AppLanguage.Dutch,
        AppLanguage.Spanish,
        AppLanguage.Italian,
    };

    /// <summary>Nom de la langue dans la langue elle-même — on ne le traduit pas.</summary>
    public static string NameOf(AppLanguage language) => language switch
    {
        AppLanguage.French => "Français",
        AppLanguage.English => "English",
        AppLanguage.German => "Deutsch",
        AppLanguage.Dutch => "Nederlands",
        AppLanguage.Spanish => "Español",
        AppLanguage.Italian => "Italiano",
        _ => language.ToString(),
    };

    public static string Get(string key)
    {
        if (Table.TryGetValue(key, out var values))
        {
            var index = (int)Current;
            var value = index < values.Length ? values[index] : null;

            if (!string.IsNullOrEmpty(value))
            {
                return value;
            }

            // Libellé manquant dans cette langue : l'anglais, compris du plus grand
            // nombre, sinon le français.
            return index != 0 && values.Length > 1 && !string.IsNullOrEmpty(values[1]) ? values[1] : values[0];
        }

        // Clé absente : on renvoie la clé, ce qui saute aux yeux pendant les tests.
        return key;
    }

    public static string Get(string key, params object[] args)
    {
        try
        {
            return string.Format(CultureInfo.CurrentCulture, Get(key), args);
        }
        catch (FormatException)
        {
            return Get(key);
        }
    }

    /// <summary>Aligne la culture du processus sur la langue de l'interface.</summary>
    private static void ApplyCulture(AppLanguage language)
    {
        // Les textes que la bibliothèque commune affiche d'elle-même suivent la langue.
        SoundReborn.Core.Models.NowPlaying.StandbyText = Get("L_Standby");
        SoundReborn.Core.Models.NowPlaying.NothingPlayingText = Get("L_NothingPlaying");

        try
        {
            var culture = CultureOf(language);
            CultureInfo.DefaultThreadCurrentUICulture = culture;
            CultureInfo.CurrentUICulture = culture;
        }
        catch (Exception)
        {
            // Culture indisponible sur l'appareil : les noms resteront en anglais.
        }
    }

    /// <summary>Culture .NET correspondante, utilisée pour les noms de pays et de langues.</summary>
    public static CultureInfo CultureOf(AppLanguage language) => CultureInfo.GetCultureInfo(language switch
    {
        AppLanguage.English => "en",
        AppLanguage.German => "de",
        AppLanguage.Dutch => "nl",
        AppLanguage.Spanish => "es",
        AppLanguage.Italian => "it",
        _ => "fr",
    });

    public static void SetLanguage(AppLanguage language, bool persist = true)
    {
        Current = language;

        ApplyCulture(language);

        if (persist)
        {
            try
            {
                Preferences.Default.Set(LanguageKey, language.ToString());
            }
            catch (Exception)
            {
                // La persistance du réglage n'est pas critique.
            }
        }

        ApplyToResources();
        LanguageChanged?.Invoke(null, EventArgs.Empty);
    }

    /// <summary>
    /// Écrit toutes les chaînes dans le dictionnaire de ressources de l'application.
    /// À appeler une fois au démarrage, puis à chaque changement de langue.
    /// </summary>
    public static void ApplyToResources(ResourceDictionary? target = null)
    {
        // Au tout premier appel, App n'est pas encore affectée à Application.Current :
        // le constructeur d'App passe donc son propre dictionnaire.
        var resources = target ?? Application.Current?.Resources;

        if (resources is null)
        {
            return;
        }

        foreach (var key in Table.Keys)
        {
            if (key.StartsWith("L_", StringComparison.Ordinal))
            {
                resources[key] = Get(key);
            }
        }
    }

    private static AppLanguage LoadSavedLanguage()
    {
        try
        {
            var saved = Preferences.Default.Get(LanguageKey, string.Empty);

            if (!string.IsNullOrWhiteSpace(saved) && Enum.TryParse<AppLanguage>(saved, out var parsed))
            {
                return parsed;
            }
        }
        catch (Exception)
        {
            // Premier lancement, ou préférences illisibles.
        }

        // Pas de choix enregistré : on suit la langue du téléphone si elle est gérée,
        // et l'anglais sert de repli pour toutes les autres — c'est la convention,
        // et un utilisateur polonais ou portugais comprendra mieux l'anglais que le
        // français. Dès qu'une langue est choisie dans les réglages, elle prime.
        return CultureInfo.CurrentUICulture.TwoLetterISOLanguageName.ToLowerInvariant() switch
        {
            "fr" => AppLanguage.French,
            "de" => AppLanguage.German,
            "nl" => AppLanguage.Dutch,
            "es" => AppLanguage.Spanish,
            "it" => AppLanguage.Italian,
            _ => AppLanguage.English,
        };
    }

    private static void Add(string key, string fr, string en, string de, string nl, string es, string it)
        => Table[key] = new[] { fr, en, de, nl, es, it };

    private static void Fill()
    {
        // ---------------------------------------------------------- Onglets
        Add("L_TabPlayer", "Lecture", "Now playing", "Wiedergabe", "Afspelen", "Reproducción", "Riproduzione");
        // Libellés courts : la barre d'onglets d'Android tronque au-delà.
        Add("L_TabPresets", "Présélections", "Presets", "Presets", "Presets", "Presintonías", "Preselezioni");
        Add("L_TabSources", "Sources", "Sources", "Quellen", "Bronnen", "Fuentes", "Sorgenti");
        Add("L_TabMultiroom", "Groupes", "Groups", "Gruppen", "Groepen", "Grupos", "Gruppi");
        Add("L_TabSettings", "Réglages", "Settings", "Einstellungen", "Instellingen", "Ajustes", "Impostazioni");

        // ---------------------------------------------------------- Page Lecture
        Add("L_Speaker", "ENCEINTE", "SPEAKER", "LAUTSPRECHER", "SPEAKER", "ALTAVOZ", "DIFFUSORE");
        Add("L_Live", "direct", "live", "live", "live", "en vivo", "in diretta");
        Add("L_Polling", "sondage", "polling", "Abfrage", "polling", "sondeo", "interrogazione");
        Add("L_Volume", "VOLUME", "VOLUME", "LAUTSTÄRKE", "VOLUME", "VOLUMEN", "VOLUME");
        Add("L_Bass", "GRAVES", "BASS", "BÄSSE", "LAGE TONEN", "GRAVES", "BASSI");
        Add("L_BassNote",
            "L'API SoundTouch n'expose pas de réglage d'aigus — seuls les graves sont pilotables.",
            "The SoundTouch API exposes no treble control — only bass can be adjusted.",
            "Die SoundTouch-API bietet keine Höhenregelung — nur die Bässe lassen sich einstellen.",
            "De SoundTouch-API kent geen regeling voor hoge tonen — alleen de lage tonen zijn instelbaar.",
            "La API de SoundTouch no ofrece control de agudos — solo se pueden ajustar los graves.",
            "L'API SoundTouch non offre la regolazione degli acuti — si possono regolare solo i bassi.");
        Add("L_Presets", "PRÉSÉLECTIONS", "PRESETS", "PRESETS", "PRESETS", "PRESINTONÍAS", "PRESELEZIONI");
        Add("L_Refresh", "Rafraîchir", "Refresh", "Aktualisieren", "Vernieuwen", "Actualizar", "Aggiorna");
        Add("L_PowerButton", "Veille / Allumer", "Standby / Power on", "Standby / Einschalten", "Stand-by / Aanzetten", "Reposo / Encender", "Standby / Accensione");
        Add("L_NoSpeakerTitle", "Aucune enceinte", "No speaker", "Kein Lautsprecher", "Geen speaker", "Sin altavoz", "Nessun diffusore");
        Add("L_NoSpeakerDetail",
            "Choisis une enceinte dans Réglages",
            "Pick a speaker in Settings",
            "Wähle einen Lautsprecher unter Einstellungen",
            "Kies een speaker bij Instellingen",
            "Elige un altavoz en Ajustes",
            "Scegli un diffusore nelle Impostazioni");
        Add("L_Standby", "En veille", "Standby", "Standby", "Stand-by", "En reposo", "Standby");
        Add("L_NothingPlaying", "Rien en lecture", "Nothing playing", "Nichts in Wiedergabe", "Niets aan het afspelen", "Nada en reproducción", "Niente in riproduzione");

        // ---------------------------------------------------------- Sources (noms affichés)
        Add("L_SrcRadio", "Radio Internet", "Internet radio", "Internetradio", "Internetradio", "Radio por Internet", "Radio internet");
        Add("L_SrcLibrary", "Bibliothèque réseau", "Network library", "Netzwerkbibliothek", "Netwerkbibliotheek", "Biblioteca de red", "Libreria di rete");
        Add("L_SrcAux", "Entrée AUX", "AUX input", "AUX-Eingang", "AUX-ingang", "Entrada AUX", "Ingresso AUX");
        Add("L_SrcNotification", "Annonce", "Announcement", "Ansage", "Melding", "Aviso", "Annuncio");

        // ---------------------------------------------------------- Page Présélections
        Add("L_PresetsHint",
            "Touche une tuile pour lancer la présélection. Pour en enregistrer une, garde la touche appuyée sur l'enceinte ou passe par l'application STR du bureau.",
            "Tap a tile to start a preset. To store one, hold the key on the speaker itself or use the STR desktop app.",
            "Tippe auf eine Kachel, um ein Preset zu starten. Zum Speichern die Taste am Lautsprecher gedrückt halten oder die STR-Desktop-App verwenden.",
            "Tik op een tegel om een preset te starten. Opslaan doe je door de toets op de speaker ingedrukt te houden of via de STR-desktopapp.",
            "Toca una tarjeta para lanzar una presintonía. Para guardarla, mantén pulsada la tecla en el altavoz o usa la app STR de escritorio.",
            "Tocca un riquadro per avviare una preselezione. Per memorizzarne una, tieni premuto il tasto sul diffusore oppure usa l'app STR per computer.");
        Add("L_PresetEmpty", "vide", "empty", "leer", "leeg", "vacía", "vuota");
        Add("L_PresetNumber", "Présélection {0}", "Preset {0}", "Preset {0}", "Preset {0}", "Presintonía {0}", "Preselezione {0}");

        // ---------------------------------------------------------- Page Sources
        Add("L_Bluetooth", "Bluetooth", "Bluetooth", "Bluetooth", "Bluetooth", "Bluetooth", "Bluetooth");
        Add("L_Aux", "AUX", "AUX", "AUX", "AUX", "AUX", "AUX");
        Add("L_StandbyButton", "Veille", "Standby", "Standby", "Stand-by", "Reposo", "Standby");
        Add("L_Spotify", "SPOTIFY", "SPOTIFY", "SPOTIFY", "SPOTIFY", "SPOTIFY", "SPOTIFY");
        Add("L_SpotifyHint",
            "Sélectionne l'enceinte dans l'application Spotify (Spotify Connect). Elle apparaît dès que l'agent STR tourne.",
            "Pick the speaker inside the Spotify app (Spotify Connect). It shows up as soon as the STR agent is running.",
            "Wähle den Lautsprecher in der Spotify-App (Spotify Connect). Er erscheint, sobald der STR-Agent läuft.",
            "Kies de speaker in de Spotify-app (Spotify Connect). Hij verschijnt zodra de STR-agent draait.",
            "Selecciona el altavoz en la aplicación Spotify (Spotify Connect). Aparece en cuanto el agente STR está activo.",
            "Scegli il diffusore nell'app Spotify (Spotify Connect). Compare non appena l'agente STR è in funzione.");
        Add("L_SpotifyNoAgent",
            "Aucun agent STR détecté sur cette enceinte : Spotify Connect ne fonctionnera pas, le cloud Bose qui l'assurait est arrêté.",
            "No STR agent on this speaker: Spotify Connect will not work, the Bose cloud that provided it is shut down.",
            "Kein STR-Agent auf diesem Lautsprecher: Spotify Connect funktioniert nicht, die Bose-Cloud dafür ist abgeschaltet.",
            "Geen STR-agent op deze speaker: Spotify Connect werkt niet, de Bose-cloud die dit verzorgde is gestopt.",
            "Sin agente STR en este altavoz: Spotify Connect no funcionará, la nube de Bose que lo proporcionaba está apagada.",
            "Nessun agente STR su questo diffusore: Spotify Connect non funzionerà, il cloud Bose che lo forniva è stato chiuso.");
        Add("L_SpeakerSources", "SOURCES DE L'ENCEINTE", "SPEAKER SOURCES", "QUELLEN DES LAUTSPRECHERS", "BRONNEN VAN DE SPEAKER", "FUENTES DEL ALTAVOZ", "SORGENTI DEL DIFFUSORE");
        Add("L_NoSources",
            "Aucune source listée. Rafraîchis, ou réveille l'enceinte.",
            "No sources listed. Refresh, or wake the speaker.",
            "Keine Quellen gelistet. Aktualisiere, oder wecke den Lautsprecher.",
            "Geen bronnen gevonden. Vernieuw, of wek de speaker.",
            "No hay fuentes. Actualiza, o despierta el altavoz.",
            "Nessuna sorgente elencata. Aggiorna o riattiva il diffusore.");
        Add("L_PlayStream", "JOUER UN FLUX", "PLAY A STREAM", "STREAM ABSPIELEN", "STREAM AFSPELEN", "REPRODUCIR UN FLUJO", "RIPRODURRE UN FLUSSO");
        Add("L_PlayStreamButton", "Lancer", "Play", "Abspielen", "Afspelen", "Reproducir", "Riproduci");
        Add("L_PlayStreamNote",
            "L'agent convertit une adresse HTTPS en HTTP : le moteur UPnP de l'enceinte refuse TLS.",
            "The agent rewrites an HTTPS address to HTTP: the speaker's UPnP renderer rejects TLS.",
            "Der Agent wandelt eine HTTPS-Adresse in HTTP um: der UPnP-Renderer des Lautsprechers lehnt TLS ab.",
            "De agent zet een HTTPS-adres om naar HTTP: de UPnP-renderer van de speaker weigert TLS.",
            "El agente convierte una dirección HTTPS en HTTP: el motor UPnP del altavoz rechaza TLS.",
            "L'agente riscrive un indirizzo HTTPS in HTTP: il renderer UPnP del diffusore rifiuta il TLS.");
        // ---------------------------------------------------------- Enregistrement (Sources)
        Add("L_RecTitle", "ENREGISTRER", "RECORD", "AUFNEHMEN", "OPNEMEN", "GRABAR", "REGISTRA");
        Add("L_RecButton", "Enregistrer", "Record", "Aufnehmen", "Opnemen", "Grabar", "Registra");
        Add("L_RecStop", "Arrêter", "Stop", "Stoppen", "Stoppen", "Detener", "Ferma");
        Add("L_RecMax", "max 5 min", "max 5 min", "max. 5 Min.", "max. 5 min", "máx. 5 min", "max 5 min");
        Add("L_RecReady",
            "{0} — flux disponible",
            "{0} — stream available",
            "{0} — Stream verfügbar",
            "{0} — stream beschikbaar",
            "{0} — flujo disponible",
            "{0} — flusso disponibile");
        Add("L_RecDelete", "Supprimer", "Delete", "Löschen", "Verwijderen", "Eliminar", "Elimina");
        Add("L_RecDeleteAsk",
            "Supprimer l'enregistrement {0} du {1} à {2} ?",
            "Delete the recording {0} of {1} at {2}?",
            "Die Aufnahme {0} vom {1} um {2} löschen?",
            "De opname {0} van {1} om {2} verwijderen?",
            "¿Eliminar la grabación {0} del {1} a las {2}?",
            "Eliminare la registrazione {0} del {1} alle {2}?");
        Add("L_RecNotifTitle",
            "Enregistrement en cours",
            "Recording",
            "Aufnahme läuft",
            "Opname bezig",
            "Grabando",
            "Registrazione");
        Add("L_RecMinSec", "{0} min {1:00}", "{0} min {1:00}", "{0} Min. {1:00}", "{0} min {1:00}", "{0} min {1:00}", "{0} min {1:00}");
        Add("L_RecNone",
            "Aucun enregistrement pour l'instant.",
            "No recordings yet.",
            "Noch keine Aufnahmen.",
            "Nog geen opnames.",
            "Todavía no hay grabaciones.",
            "Ancora nessuna registrazione.");
        Add("S_RecNeedAgent",
            "Il faut l'agent STR sur cette enceinte pour enregistrer.",
            "Recording needs the STR agent on this speaker.",
            "Zum Aufnehmen braucht dieser Lautsprecher den STR-Agenten.",
            "Opnemen vereist de STR-agent op deze speaker.",
            "Para grabar, este altavoz necesita el agente STR.",
            "La registrazione richiede l'agente STR su questo diffusore.");
        Add("L_CopyTitle",
            "COPIER LES TOUCHES",
            "COPY THE KEYS",
            "TASTEN KOPIEREN",
            "TOETSEN KOPIËREN",
            "COPIAR LAS TECLAS",
            "COPIA I TASTI");
        Add("L_CopyHint",
            "Copie les touches de {0} vers une autre enceinte STR.",
            "Copies the keys of {0} to another STR speaker.",
            "Kopiert die Tasten von {0} auf einen anderen STR-Lautsprecher.",
            "Kopieert de toetsen van {0} naar een andere STR-speaker.",
            "Copia las teclas de {0} a otro altavoz STR.",
            "Copia i tasti di {0} su un altro diffusore STR.");
        Add("L_CopyButton",
            "Copier vers…",
            "Copy to…",
            "Kopieren nach…",
            "Kopiëren naar…",
            "Copiar a…",
            "Copia su…");
        Add("L_CopyChoose",
            "Copier les touches de {0} vers :",
            "Copy the keys of {0} to:",
            "Tasten von {0} kopieren nach:",
            "De toetsen van {0} kopiëren naar:",
            "Copiar las teclas de {0} a:",
            "Copia i tasti di {0} su:");
        Add("L_CopyAll",
            "Toutes les enceintes",
            "All speakers",
            "Alle Lautsprecher",
            "Alle speakers",
            "Todos los altavoces",
            "Tutti i diffusori");
        Add("L_CopyAllTargets",
            "toutes les enceintes STR",
            "all STR speakers",
            "alle STR-Lautsprecher",
            "alle STR-speakers",
            "todos los altavoces STR",
            "tutti i diffusori STR");
        Add("L_CopyConfirm",
            "Copier vers {0} ? Chaque touche réglée sur {1} remplace celle de la cible ; les autres touches de la cible restent. Une touche Spotify transmet aussi le compte Spotify de {1}.",
            "Copy to {0}? Each key set on {1} replaces the target's; the target's other keys stay. A Spotify key also hands on the Spotify account of {1}.",
            "Nach {0} kopieren? Jede auf {1} belegte Taste ersetzt die des Ziels; die übrigen Tasten des Ziels bleiben. Eine Spotify-Taste überträgt auch das Spotify-Konto von {1}.",
            "Kopiëren naar {0}? Elke toets die op {1} is ingesteld, vervangt die van het doel; de andere toetsen van het doel blijven. Een Spotify-toets geeft ook het Spotify-account van {1} door.",
            "¿Copiar a {0}? Cada tecla configurada en {1} sustituye a la del destino; las demás teclas del destino se mantienen. Una tecla de Spotify también transmite la cuenta de Spotify de {1}.",
            "Copiare su {0}? Ogni tasto impostato su {1} sostituisce quello di destinazione; gli altri tasti di destinazione restano. Un tasto Spotify trasmette anche l'account Spotify di {1}.");
        Add("L_CopyGo",
            "Copier",
            "Copy",
            "Kopieren",
            "Kopiëren",
            "Copiar",
            "Copia");
        Add("S_CopyRunning",
            "Copie en cours…",
            "Copying…",
            "Wird kopiert…",
            "Bezig met kopiëren…",
            "Copiando…",
            "Copia in corso…");
        Add("S_CopyDone",
            "{0} : touches copiées ({1}).",
            "{0}: keys copied ({1}).",
            "{0}: Tasten kopiert ({1}).",
            "{0}: toetsen gekopieerd ({1}).",
            "{0}: teclas copiadas ({1}).",
            "{0}: tasti copiati ({1}).");
        Add("S_CopyRow1Only",
            "Seconde rangée non copiée : cette enceinte n'en a pas.",
            "Second row not copied: this speaker has none.",
            "Zweite Reihe nicht kopiert: Dieser Lautsprecher hat keine.",
            "Tweede rij niet gekopieerd: deze speaker heeft er geen.",
            "Segunda fila no copiada: este altavoz no la tiene.",
            "Seconda fila non copiata: questo diffusore non ne ha.");
        Add("S_CopySpotify",
            "Compte Spotify transmis.",
            "Spotify account handed on.",
            "Spotify-Konto übertragen.",
            "Spotify-account doorgegeven.",
            "Cuenta de Spotify transmitida.",
            "Account Spotify trasmesso.");
        Add("S_CopyConflict",
            "{0} : « {1} » y est déjà sur la touche {2}. Rien n'a été écrit sur cette enceinte.",
            "{0}: “{1}” is already on key {2} there. Nothing was written to this speaker.",
            "{0}: „{1}“ liegt dort schon auf Taste {2}. Auf diesen Lautsprecher wurde nichts geschrieben.",
            "{0}: “{1}” staat daar al op toets {2}. Er is niets naar deze speaker geschreven.",
            "{0}: «{1}» ya está allí en la tecla {2}. No se ha escrito nada en este altavoz.",
            "{0}: “{1}” è già sul tasto {2} di quel diffusore. Su questo diffusore non è stato scritto nulla.");
        Add("S_CopyUnreachable",
            "{0} : injoignable, rien n'a été copié.",
            "{0}: unreachable, nothing was copied.",
            "{0}: nicht erreichbar, nichts wurde kopiert.",
            "{0}: onbereikbaar, er is niets gekopieerd.",
            "{0}: inaccesible, no se ha copiado nada.",
            "{0}: irraggiungibile, non è stato copiato nulla.");
        Add("S_CopyRefused",
            "{0} : copie refusée par l'enceinte.",
            "{0}: the speaker refused the copy.",
            "{0}: Der Lautsprecher hat das Kopieren abgelehnt.",
            "{0}: de speaker weigerde de kopie.",
            "{0}: el altavoz rechazó la copia.",
            "{0}: il diffusore ha rifiutato la copia.");
        Add("S_CopyUnknown",
            "{0} : {1} ne la connaît pas encore. Réessaie dans quelques minutes.",
            "{0}: {1} does not know it yet. Try again in a few minutes.",
            "{0}: {1} kennt ihn noch nicht. Versuche es in ein paar Minuten erneut.",
            "{0}: {1} kent hem nog niet. Probeer het over een paar minuten opnieuw.",
            "{0}: {1} todavía no lo conoce. Vuelve a intentarlo dentro de unos minutos.",
            "{0}: {1} non lo conosce ancora. Riprova tra qualche minuto.");
        Add("S_CopyFailed",
            "{0} : échec ({1}).",
            "{0}: failed ({1}).",
            "{0}: fehlgeschlagen ({1}).",
            "{0}: mislukt ({1}).",
            "{0}: error ({1}).",
            "{0}: non riuscita ({1}).");
        Add("S_CopyBusy",
            "Une copie est déjà en cours sur cette enceinte.",
            "A copy is already running on this speaker.",
            "Auf diesem Lautsprecher läuft bereits ein Kopiervorgang.",
            "Er loopt al een kopie op deze speaker.",
            "Ya hay una copia en curso en este altavoz.",
            "Su questo diffusore è già in corso una copia.");
        Add("S_CopyNoPresets",
            "Cette enceinte n'a aucune touche réglée à copier.",
            "This speaker has no key set to copy.",
            "Dieser Lautsprecher hat keine belegte Taste zum Kopieren.",
            "Deze speaker heeft geen ingestelde toets om te kopiëren.",
            "Este altavoz no tiene ninguna tecla configurada que copiar.",
            "Questo diffusore non ha tasti impostati da copiare.");
        Add("S_CopyNoTargets",
            "Aucune enceinte cible n'a répondu.",
            "No target speaker answered.",
            "Kein Ziellautsprecher hat geantwortet.",
            "Geen enkele doelspeaker antwoordde.",
            "Ningún altavoz de destino respondió.",
            "Nessun diffusore di destinazione ha risposto.");
        Add("S_CopyTooOld",
            "La copie des touches demande l'agent STR 1.6.5 ou plus récent sur {0}.",
            "Copying the keys needs STR agent 1.6.5 or later on {0}.",
            "Das Kopieren der Tasten braucht den STR-Agenten 1.6.5 oder neuer auf {0}.",
            "Toetsen kopiëren vereist STR-agent 1.6.5 of nieuwer op {0}.",
            "Copiar las teclas requiere el agente STR 1.6.5 o posterior en {0}.",
            "La copia dei tasti richiede l'agente STR 1.6.5 o successivo su {0}.");
        Add("S_CopyNoOther",
            "Aucune autre enceinte STR connue. Lance un balayage dans Réglages.",
            "No other STR speaker known. Run a scan in Settings.",
            "Kein anderer STR-Lautsprecher bekannt. Starte eine Suche in den Einstellungen.",
            "Geen andere STR-speaker bekend. Start een scan in Instellingen.",
            "No se conoce ningún otro altavoz STR. Lanza una búsqueda en Ajustes.",
            "Nessun altro diffusore STR conosciuto. Avvia una ricerca nelle Impostazioni.");
        Add("S_CopyTimeout",
            "La copie continue sur l'enceinte ; vérifie les touches dans un moment.",
            "The copy goes on on the speaker; check the keys in a moment.",
            "Das Kopieren läuft auf dem Lautsprecher weiter; prüfe die Tasten gleich.",
            "De kopie loopt verder op de speaker; controleer de toetsen zo meteen.",
            "La copia continúa en el altavoz; comprueba las teclas dentro de un momento.",
            "La copia prosegue sul diffusore; controlla i tasti tra un momento.");
        Add("L_Like",
            "J'aime",
            "Like",
            "Gefällt mir",
            "Vind ik leuk",
            "Me gusta",
            "Mi piace");
        Add("L_Unlike",
            "Je n'aime pas",
            "Dislike",
            "Gefällt mir nicht",
            "Vind ik niet leuk",
            "No me gusta",
            "Non mi piace");
        Add("L_Shuffle",
            "Lecture aléatoire",
            "Shuffle",
            "Zufallswiedergabe",
            "Willekeurig afspelen",
            "Aleatorio",
            "Riproduzione casuale");
        Add("L_Repeat",
            "Répéter (aucun, la playlist, le titre)",
            "Repeat (off, the playlist, the song)",
            "Wiederholen (aus, die Playlist, der Titel)",
            "Herhalen (uit, de afspeellijst, het nummer)",
            "Repetir (no, la lista, la canción)",
            "Ripeti (no, la playlist, il brano)");
        Add("S_PlayModeNotPlaying",
            "Aléatoire et répétition ne se règlent que pendant que le Spotify de STR joue.",
            "Shuffle and repeat can only be set while STR's Spotify is playing.",
            "Zufall und Wiederholen lassen sich nur einstellen, während das Spotify von STR spielt.",
            "Willekeurig en herhalen zijn alleen in te stellen terwijl de Spotify van STR speelt.",
            "Aleatorio y repetir solo se ajustan mientras suena el Spotify de STR.",
            "Casuale e ripeti si impostano solo mentre suona lo Spotify di STR.");
        Add("S_PlayModeFailed",
            "Spotify n'a pas pris le réglage. Réessaie dans un instant.",
            "Spotify did not take the setting. Try again in a moment.",
            "Spotify hat die Einstellung nicht übernommen. Versuche es gleich noch einmal.",
            "Spotify nam de instelling niet over. Probeer het zo opnieuw.",
            "Spotify no aceptó el ajuste. Inténtalo de nuevo en un momento.",
            "Spotify non ha accettato l'impostazione. Riprova tra un attimo.");
        Add("L_NetWired",
            "Câble réseau",
            "Network cable",
            "Netzwerkkabel",
            "Netwerkkabel",
            "Cable de red",
            "Cavo di rete");
        Add("L_WifiExcellent",
            "Wi-Fi : excellent",
            "Wi-Fi: excellent",
            "WLAN: sehr gut",
            "Wifi: uitstekend",
            "Wi-Fi: excelente",
            "Wi-Fi: eccellente");
        Add("L_WifiGood",
            "Wi-Fi : bon",
            "Wi-Fi: good",
            "WLAN: gut",
            "Wifi: goed",
            "Wi-Fi: bueno",
            "Wi-Fi: buono");
        Add("L_WifiFair",
            "Wi-Fi : moyen",
            "Wi-Fi: fair",
            "WLAN: ausreichend",
            "Wifi: redelijk",
            "Wi-Fi: regular",
            "Wi-Fi: discreto");
        Add("L_WifiWeak",
            "Wi-Fi : faible",
            "Wi-Fi: weak",
            "WLAN: schwach",
            "Wifi: zwak",
            "Wi-Fi: débil",
            "Wi-Fi: debole");
        Add("S_FavOrderNeedsAgent",
            "Cet agent STR ne sait pas encore ranger les favoris : mets-le à jour depuis l'application STR sur ordinateur.",
            "This STR agent cannot reorder favourites yet: update it from the STR desktop app.",
            "Dieser STR-Agent kann Favoriten noch nicht ordnen: Aktualisiere ihn über die STR-App am Computer.",
            "Deze STR-agent kan favorieten nog niet ordenen: werk hem bij via de STR-app op de computer.",
            "Este agente STR aún no sabe ordenar los favoritos: actualízalo desde la aplicación STR del ordenador.",
            "Questo agente STR non sa ancora riordinare i preferiti: aggiornalo dall'app STR sul computer.");
        Add("S_FavOrderFailed",
            "Le nouvel ordre n'a pas été pris : la liste montre celui que l'enceinte garde.",
            "The new order was not taken: the list shows the one the speaker keeps.",
            "Die neue Reihenfolge wurde nicht übernommen: Die Liste zeigt die, die der Lautsprecher speichert.",
            "De nieuwe volgorde is niet overgenomen: de lijst toont die van de speaker.",
            "El nuevo orden no se aplicó: la lista muestra el que guarda el altavoz.",
            "Il nuovo ordine non è stato preso: l'elenco mostra quello del diffusore.");
        Add("L_VoiceWholeGroup",
            "Sur tout le groupe : le message passe sur chaque enceinte du groupe, qui reprend ensuite ce qu'elle jouait",
            "On the whole group: the message plays on every speaker of the group, which then goes back to what it was playing",
            "In der ganzen Gruppe: Die Nachricht läuft auf jedem Lautsprecher der Gruppe, der danach weiterspielt, was er gespielt hat",
            "Op de hele groep: het bericht speelt op elke speaker van de groep, die daarna verdergaat met wat hij speelde",
            "En todo el grupo: el mensaje suena en cada altavoz del grupo, que luego vuelve a lo que reproducía",
            "Su tutto il gruppo: il messaggio suona su ogni diffusore del gruppo, che poi riprende ciò che riproduceva");
        Add("S_VoiceSentGroup",
            "Message envoyé à tout le groupe.",
            "Message sent to the whole group.",
            "Nachricht an die ganze Gruppe gesendet.",
            "Bericht verstuurd naar de hele groep.",
            "Mensaje enviado a todo el grupo.",
            "Messaggio inviato a tutto il gruppo.");
        Add("L_VoiceTheGroup",
            "tout le groupe",
            "the whole group",
            "die ganze Gruppe",
            "de hele groep",
            "todo el grupo",
            "tutto il gruppo");
        Add("S_SpotifyPlayNotLoggedIn",
            "Aucun compte Spotify sur l'enceinte : choisis-la une fois comme appareil dans l'application Spotify, puis réessaie.",
            "No Spotify account on the speaker: pick it once as a device in the Spotify app, then try again.",
            "Kein Spotify-Konto auf dem Lautsprecher: Wähle ihn einmal in der Spotify-App als Gerät aus und versuche es erneut.",
            "Geen Spotify-account op de speaker: kies hem één keer als apparaat in de Spotify-app en probeer het opnieuw.",
            "No hay cuenta de Spotify en el altavoz: elígelo una vez como dispositivo en la aplicación Spotify y vuelve a intentarlo.",
            "Nessun account Spotify sul diffusore: sceglilo una volta come dispositivo nell'app Spotify, poi riprova.");
        Add("S_SpotifyPlayPremium",
            "Le compte Spotify de l'enceinte est gratuit : il faut Spotify Premium.",
            "The speaker's Spotify account is a free one: Spotify Premium is needed.",
            "Das Spotify-Konto des Lautsprechers ist kostenlos: Spotify Premium ist nötig.",
            "Het Spotify-account van de speaker is gratis: Spotify Premium is nodig.",
            "La cuenta de Spotify del altavoz es gratuita: hace falta Spotify Premium.",
            "L'account Spotify del diffusore è gratuito: serve Spotify Premium.");
        Add("S_SpotifyPlayNoEngine",
            "Cette enceinte n'a pas le moteur Spotify de STR.",
            "This speaker does not have STR's Spotify engine.",
            "Dieser Lautsprecher hat die Spotify-Engine von STR nicht.",
            "Deze speaker heeft de Spotify-engine van STR niet.",
            "Este altavoz no tiene el motor Spotify de STR.",
            "Questo diffusore non ha il motore Spotify di STR.");
        Add("S_SpotifyPlayUnsupported",
            "Ainsi, Spotify ne lance qu'une playlist, un album ou un artiste.",
            "This way, Spotify only starts a playlist, an album or an artist.",
            "Auf diese Weise startet Spotify nur eine Playlist, ein Album oder einen Interpreten.",
            "Zo start Spotify alleen een playlist, een album of een artiest.",
            "Así, Spotify solo inicia una lista, un álbum o un artista.",
            "Così, Spotify avvia solo una playlist, un album o un artista.");
        Add("S_SpotifyPlayGrouped",
            "Cette enceinte suit un groupe : lance la lecture sur l'enceinte principale du groupe.",
            "This speaker follows a group: start playback on the group's main speaker.",
            "Dieser Lautsprecher folgt einer Gruppe: Starte die Wiedergabe auf dem Hauptlautsprecher der Gruppe.",
            "Deze speaker volgt een groep: start het afspelen op de hoofdspeaker van de groep.",
            "Este altavoz sigue a un grupo: inicia la reproducción en el altavoz principal del grupo.",
            "Questo diffusore segue un gruppo: avvia la riproduzione sul diffusore principale del gruppo.");
        Add("S_SpotifyPlayNotReachable",
            "Spotify n'a pas répondu à temps : réessaie dans un instant.",
            "Spotify did not answer in time: try again in a moment.",
            "Spotify hat nicht rechtzeitig geantwortet: Versuche es gleich noch einmal.",
            "Spotify antwoordde niet op tijd: probeer het zo opnieuw.",
            "Spotify no respondió a tiempo: inténtalo de nuevo en un momento.",
            "Spotify non ha risposto in tempo: riprova tra un attimo.");
        Add("S_SpotifyPlayAccountRefused",
            "Spotify refuse la musique à ce compte (un Premium expiré se présente de la même façon).",
            "Spotify refuses audio to this account (an expired Premium looks the same).",
            "Spotify verweigert diesem Konto die Musik (ein abgelaufenes Premium sieht genauso aus).",
            "Spotify weigert muziek voor dit account (een verlopen Premium ziet er hetzelfde uit).",
            "Spotify niega el audio a esta cuenta (un Premium caducado se ve igual).",
            "Spotify rifiuta l'audio a questo account (un Premium scaduto appare uguale).");
        Add("S_SpotifyPlayFailed",
            "Spotify n'a pas pu démarrer sur l'enceinte.",
            "Spotify could not start on the speaker.",
            "Spotify konnte auf dem Lautsprecher nicht starten.",
            "Spotify kon niet starten op de speaker.",
            "Spotify no pudo iniciarse en el altavoz.",
            "Spotify non è riuscito ad avviarsi sul diffusore.");
        Add("S_SpotifyLinkNeedsAgent",
            "Lancer une playlist Spotify sans touche demande l'agent STR 1.15.0 ou plus récent.",
            "Starting a Spotify playlist without a key needs STR agent 1.15.0 or later.",
            "Eine Spotify-Playlist ohne Taste zu starten erfordert den STR-Agenten 1.15.0 oder neuer.",
            "Een Spotify-playlist zonder toets starten vraagt de STR-agent 1.15.0 of nieuwer.",
            "Iniciar una lista de Spotify sin tecla requiere el agente STR 1.15.0 o posterior.",
            "Avviare una playlist Spotify senza tasto richiede l'agente STR 1.15.0 o successivo.");
        Add("S_SpotifyLinkUnknown",
            "Ce lien Spotify n'a pas pu être lu. Dans Spotify, utilise « Partager → Copier le lien » sur la playlist ou l'album.",
            "This Spotify link could not be read. In Spotify, use “Share → Copy link” on the playlist or album.",
            "Dieser Spotify-Link konnte nicht gelesen werden. Nutze in Spotify „Teilen → Link kopieren“ bei der Playlist oder dem Album.",
            "Deze Spotify-link kon niet gelezen worden. Gebruik in Spotify „Delen → Link kopiëren” op de playlist of het album.",
            "No se pudo leer este enlace de Spotify. En Spotify, usa «Compartir → Copiar enlace» en la lista o el álbum.",
            "Impossibile leggere questo link Spotify. In Spotify, usa «Condividi → Copia link» sulla playlist o sull'album.");
        Add("S_SpotifyLinkTrack",
            "Un morceau seul ne se lance pas ainsi : partage plutôt la playlist, l'album ou l'artiste.",
            "A single song cannot be started this way: share the playlist, album or artist instead.",
            "Ein einzelner Titel lässt sich so nicht starten: Teile lieber die Playlist, das Album oder den Interpreten.",
            "Eén nummer start je zo niet: deel liever de playlist, het album of de artiest.",
            "Una sola canción no se inicia así: comparte mejor la lista, el álbum o el artista.",
            "Un singolo brano non si avvia così: condividi piuttosto la playlist, l'album o l'artista.");
        Add("S_SpotifyLinkPlaying",
            "Spotify démarre sur {0} ; la musique peut mettre une dizaine de secondes à venir.",
            "Spotify is starting on {0}; the music can take about ten seconds to come.",
            "Spotify startet auf {0}; die Musik kann etwa zehn Sekunden brauchen.",
            "Spotify start op {0}; de muziek kan een tiental seconden op zich laten wachten.",
            "Spotify se inicia en {0}; la música puede tardar unos diez segundos.",
            "Spotify si avvia su {0}; la musica può impiegare una decina di secondi.");
        Add("S_TransferSpotifyTooOld",
            "{0} n'a pas l'agent STR 1.15.0 : il ne peut pas reprendre une playlist Spotify.",
            "{0} does not have STR agent 1.15.0: it cannot take over a Spotify playlist.",
            "{0} hat den STR-Agenten 1.15.0 nicht: Er kann keine Spotify-Playlist übernehmen.",
            "{0} heeft de STR-agent 1.15.0 niet: hij kan geen Spotify-playlist overnemen.",
            "{0} no tiene el agente STR 1.15.0: no puede retomar una lista de Spotify.",
            "{0} non ha l'agente STR 1.15.0: non può riprendere una playlist Spotify.");
        Add("S_TransferSpotifyFailed",
            "{0} n'a pas pu reprendre la playlist : {1} La musique continue ici.",
            "{0} could not take over the playlist: {1} The music goes on here.",
            "{0} konnte die Playlist nicht übernehmen: {1} Die Musik läuft hier weiter.",
            "{0} kon de playlist niet overnemen: {1} De muziek speelt hier verder.",
            "{0} no pudo retomar la lista: {1} La música sigue aquí.",
            "{0} non ha potuto riprendere la playlist: {1} La musica continua qui.");
        Add("L_RestartButton",
            "Redémarrer l'enceinte",
            "Restart the speaker",
            "Lautsprecher neu starten",
            "Speaker herstarten",
            "Reiniciar el altavoz",
            "Riavvia il diffusore");
        Add("L_RestartGo",
            "Redémarrer",
            "Restart",
            "Neu starten",
            "Herstarten",
            "Reiniciar",
            "Riavvia");
        Add("L_RestartQuestionSpeaker",
            "Redémarrer {0} ? L'enceinte redémarre entièrement : environ une minute sans son.",
            "Restart {0}? The speaker restarts fully: about a minute without sound.",
            "{0} neu starten? Der Lautsprecher startet komplett neu: etwa eine Minute ohne Ton.",
            "{0} herstarten? De speaker start volledig opnieuw: ongeveer een minuut zonder geluid.",
            "¿Reiniciar {0}? El altavoz se reinicia por completo: alrededor de un minuto sin sonido.",
            "Riavviare {0}? Il diffusore si riavvia completamente: circa un minuto senza suono.");
        Add("L_RestartQuestionAgent",
            "Redémarrer {0} ? Sur ce modèle, seul ST Reborn redémarre (un redémarrage complet pourrait laisser l'enceinte éteinte) : quelques secondes. Pour un redémarrage complet, débranche-la.",
            "Restart {0}? On this model only ST Reborn restarts (a full restart could leave the speaker dark): a few seconds. For a full restart, unplug it.",
            "{0} neu starten? Bei diesem Modell startet nur ST Reborn neu (ein kompletter Neustart könnte den Lautsprecher dunkel lassen): wenige Sekunden. Für einen kompletten Neustart den Stecker ziehen.",
            "{0} herstarten? Op dit model start alleen ST Reborn opnieuw (een volledige herstart kan de speaker donker laten): enkele seconden. Haal voor een volledige herstart de stekker eruit.",
            "¿Reiniciar {0}? En este modelo solo se reinicia ST Reborn (un reinicio completo podría dejar el altavoz apagado): unos segundos. Para un reinicio completo, desenchúfalo.",
            "Riavviare {0}? Su questo modello si riavvia solo ST Reborn (un riavvio completo potrebbe lasciare il diffusore spento): pochi secondi. Per un riavvio completo, scollegalo.");
        Add("S_RestartSpeakerDone",
            "{0} redémarre : il revient d'ici une minute environ.",
            "{0} is restarting: it comes back in about a minute.",
            "{0} startet neu: Er ist in etwa einer Minute zurück.",
            "{0} herstart: hij is over ongeveer een minuut terug.",
            "{0} se reinicia: vuelve en un minuto aproximadamente.",
            "{0} si riavvia: torna tra circa un minuto.");
        Add("S_RestartAgentDone",
            "ST Reborn redémarre sur {0} : il revient dans quelques secondes.",
            "ST Reborn is restarting on {0}: it comes back in a few seconds.",
            "ST Reborn startet auf {0} neu: in wenigen Sekunden zurück.",
            "ST Reborn herstart op {0}: over enkele seconden terug.",
            "ST Reborn se reinicia en {0}: vuelve en unos segundos.",
            "ST Reborn si riavvia su {0}: torna tra pochi secondi.");
        Add("S_RestartNeedsAgent",
            "Redémarrer l'enceinte depuis l'application demande l'agent STR 1.15.0 ou plus récent.",
            "Restarting the speaker from the app needs STR agent 1.15.0 or later.",
            "Den Lautsprecher aus der App neu zu starten erfordert den STR-Agenten 1.15.0 oder neuer.",
            "De speaker vanuit de app herstarten vraagt de STR-agent 1.15.0 of nieuwer.",
            "Reiniciar el altavoz desde la aplicación requiere el agente STR 1.15.0 o posterior.",
            "Riavviare il diffusore dall'app richiede l'agente STR 1.15.0 o successivo.");
        Add("S_RestartUpdating",
            "Une mise à jour de l'agent est en cours : réessaie quand elle sera finie.",
            "An agent update is running: try again when it is done.",
            "Ein Update des Agenten läuft: Versuche es danach erneut.",
            "Er loopt een update van de agent: probeer het opnieuw als die klaar is.",
            "Hay una actualización del agente en curso: inténtalo cuando termine.",
            "È in corso un aggiornamento dell'agente: riprova quando sarà finito.");
        Add("S_RestartAlready",
            "{0} redémarre déjà.",
            "{0} is already restarting.",
            "{0} startet bereits neu.",
            "{0} herstart al.",
            "{0} ya se está reiniciando.",
            "{0} si sta già riavviando.");
        Add("S_RestartRefused",
            "{0} refuse de redémarrer maintenant.",
            "{0} refuses to restart now.",
            "{0} verweigert jetzt den Neustart.",
            "{0} weigert nu te herstarten.",
            "{0} se niega a reiniciarse ahora.",
            "{0} rifiuta di riavviarsi ora.");
        Add("L_DisplayAlways",
            "Toujours",
            "Always",
            "Immer",
            "Altijd",
            "Siempre",
            "Sempre");
        Add("L_DisplayBrief",
            "10 s à chaque changement",
            "10 s at each change",
            "10 s bei jedem Wechsel",
            "10 s bij elke wissel",
            "10 s en cada cambio",
            "10 s a ogni cambio");
        Add("L_ScenesTitle",
            "AMBIANCES",
            "SCENES",
            "SZENEN",
            "SFEREN",
            "AMBIENTES",
            "ATMOSFERE");
        Add("L_ScenesEmpty",
            "Une ambiance rappelle d'un appui des enceintes, ce qu'elles jouent et leurs volumes. Par exemple : « Matin cuisine », « Soirée salon ».",
            "A scene recalls in one tap which speakers play, what they play and at what volume. For example: “Kitchen morning”, “Living room evening”.",
            "Eine Szene ruft mit einem Tippen ab, welche Lautsprecher was in welcher Lautstärke spielen. Zum Beispiel: „Küche morgens“, „Wohnzimmer abends“.",
            "Een sfeer roept met één tik op welke speakers wat spelen en op welk volume. Bijvoorbeeld: ‘Keuken ochtend’, ‘Woonkamer avond’.",
            "Un ambiente recupera con un toque qué altavoces suenan, qué reproducen y a qué volumen. Por ejemplo: «Cocina mañana», «Salón noche».",
            "Un'atmosfera richiama con un tocco quali diffusori suonano, cosa e a che volume. Per esempio: «Cucina mattina», «Salotto sera».");
        Add("L_SceneAdd",
            "＋ Nouvelle ambiance",
            "＋ New scene",
            "＋ Neue Szene",
            "＋ Nieuwe sfeer",
            "＋ Nuevo ambiente",
            "＋ Nuova atmosfera");
        Add("L_SceneEdit",
            "Modifier",
            "Edit",
            "Bearbeiten",
            "Bewerken",
            "Editar",
            "Modifica");
        Add("L_SceneNew",
            "Nouvelle ambiance",
            "New scene",
            "Neue Szene",
            "Nieuwe sfeer",
            "Nuevo ambiente",
            "Nuova atmosfera");
        Add("L_SceneEditTitle",
            "Modifier l'ambiance",
            "Edit scene",
            "Szene bearbeiten",
            "Sfeer bewerken",
            "Editar ambiente",
            "Modifica atmosfera");
        Add("L_SceneFromNow",
            "Ce qui joue maintenant",
            "What's playing now",
            "Was gerade läuft",
            "Wat nu speelt",
            "Lo que suena ahora",
            "Ciò che suona ora");
        Add("L_SceneCompose",
            "La composer moi-même",
            "Build it myself",
            "Selbst zusammenstellen",
            "Zelf samenstellen",
            "Crearlo yo mismo",
            "Comporla da me");
        Add("S_SceneTooMany",
            "{0} ambiances au plus : supprimes-en une d'abord.",
            "{0} scenes at most: delete one first.",
            "Höchstens {0} Szenen: Lösche zuerst eine.",
            "Maximaal {0} sferen: verwijder er eerst een.",
            "{0} ambientes como máximo: elimina uno primero.",
            "Al massimo {0} atmosfere: eliminane prima una.");
        Add("S_SceneNothingToKeep",
            "Impossible de lire ce que joue l'enceinte.",
            "Could not read what the speaker is playing.",
            "Was der Lautsprecher spielt, ließ sich nicht lesen.",
            "Kon niet lezen wat de speaker speelt.",
            "No se pudo leer lo que reproduce el altavoz.",
            "Impossibile leggere cosa suona l'diffusore.");
        Add("L_SceneKeepTitle",
            "Garder cette ambiance",
            "Keep this scene",
            "Diese Szene behalten",
            "Deze sfeer bewaren",
            "Guardar este ambiente",
            "Conserva questa atmosfera");
        Add("L_SceneKeepGo",
            "Garder",
            "Keep",
            "Behalten",
            "Bewaren",
            "Guardar",
            "Conserva");
        Add("S_SceneKept",
            "Ambiance « {0} » gardée.",
            "Scene “{0}” saved.",
            "Szene „{0}“ gespeichert.",
            "Sfeer ‘{0}’ bewaard.",
            "Ambiente «{0}» guardado.",
            "Atmosfera «{0}» salvata.");
        Add("L_SceneDelete",
            "Supprimer l'ambiance",
            "Delete scene",
            "Szene löschen",
            "Sfeer verwijderen",
            "Eliminar ambiente",
            "Elimina atmosfera");
        Add("L_SceneDeleteQuestion",
            "Supprimer l'ambiance « {0} » ?",
            "Delete the scene “{0}”?",
            "Szene „{0}“ löschen?",
            "Sfeer ‘{0}’ verwijderen?",
            "¿Eliminar el ambiente «{0}»?",
            "Eliminare l'atmosfera «{0}»?");
        Add("L_SceneDefaultName",
            "Ambiance {0}",
            "Scene {0}",
            "Szene {0}",
            "Sfeer {0}",
            "Ambiente {0}",
            "Atmosfera {0}");
        Add("S_SceneBusy",
            "Une ambiance est déjà en cours de lancement.",
            "A scene is already starting.",
            "Eine Szene wird bereits gestartet.",
            "Er wordt al een sfeer gestart.",
            "Ya se está iniciando un ambiente.",
            "Un'atmosfera è già in avvio.");
        Add("S_SceneDone",
            "« {0} » est lancée.",
            "“{0}” is on.",
            "„{0}“ läuft.",
            "‘{0}’ is gestart.",
            "«{0}» está en marcha.",
            "«{0}» è avviata.");
        Add("S_SceneNotStarted",
            "« {0} » n'a pas démarré : {1}",
            "“{0}” did not start: {1}",
            "„{0}“ ist nicht gestartet: {1}",
            "‘{0}’ is niet gestart: {1}",
            "«{0}» no se inició: {1}",
            "«{0}» non è partita: {1}");
        Add("S_SceneFailed",
            "l'enceinte principale n'a pas répondu.",
            "the main speaker did not answer.",
            "der Hauptlautsprecher hat nicht geantwortet.",
            "de hoofdspeaker antwoordde niet.",
            "el altavoz principal no respondió.",
            "l'diffusore principale non ha risposto.");
        Add("S_SceneMissing",
            "Introuvable : {0}.",
            "Not found: {0}.",
            "Nicht gefunden: {0}.",
            "Niet gevonden: {0}.",
            "No encontrado: {0}.",
            "Non trovato: {0}.");
        Add("S_SceneUnfollowed",
            "N'a pas suivi : {0}.",
            "Did not follow: {0}.",
            "Nicht gefolgt: {0}.",
            "Niet gevolgd: {0}.",
            "No siguió: {0}.",
            "Non ha seguito: {0}.");
        Add("S_SceneMainMissing",
            "l'enceinte principale « {0} » est introuvable.",
            "the main speaker “{0}” cannot be found.",
            "der Hauptlautsprecher „{0}“ ist nicht auffindbar.",
            "de hoofdspeaker ‘{0}’ is niet te vinden.",
            "no se encuentra el altavoz principal «{0}».",
            "l'diffusore principale «{0}» non si trova.");
        Add("S_SceneNeedsAgent",
            "{0} n'a pas l'agent STR, nécessaire pour cette ambiance (groupe, station, Spotify, minuterie ou touches 7 à 12).",
            "{0} has no STR agent, which this scene needs (group, station, Spotify, sleep timer or keys 7 to 12).",
            "{0} hat keinen STR-Agenten, den diese Szene braucht (Gruppe, Sender, Spotify, Sleep-Timer oder Tasten 7 bis 12).",
            "{0} heeft geen STR-agent, nodig voor deze sfeer (groep, zender, Spotify, slaaptimer of toetsen 7 tot 12).",
            "{0} no tiene el agente STR, necesario para este ambiente (grupo, emisora, Spotify, temporizador o teclas 7 a 12).",
            "{0} non ha l'agente STR, necessario per questa atmosfera (gruppo, stazione, Spotify, timer o tasti da 7 a 12).");
        Add("L_SceneSleepPart",
            "la minuterie",
            "the sleep timer",
            "der Sleep-Timer",
            "de slaaptimer",
            "el temporizador",
            "il timer");
        Add("L_SceneSleepShort",
            "Arrêt dans {0} min",
            "Off in {0} min",
            "Aus in {0} Min.",
            "Uit over {0} min",
            "Apagado en {0} min",
            "Spegnimento tra {0} min");
        Add("L_SceneSleepNone",
            "Pas de minuterie",
            "No sleep timer",
            "Kein Sleep-Timer",
            "Geen slaaptimer",
            "Sin temporizador",
            "Nessun timer");
        Add("L_SceneKeepPlaying",
            "Reprend ce qui jouait",
            "Resumes what was playing",
            "Setzt fort, was lief",
            "Hervat wat speelde",
            "Reanuda lo que sonaba",
            "Riprende ciò che suonava");
        Add("L_SceneSpeakerGone",
            "{0} (introuvable)",
            "{0} (not found)",
            "{0} (nicht gefunden)",
            "{0} (niet gevonden)",
            "{0} (no encontrado)",
            "{0} (non trovato)");
        Add("S_SceneNoSpeaker",
            "Coche au moins une enceinte.",
            "Tick at least one speaker.",
            "Kreuze mindestens einen Lautsprecher an.",
            "Vink minstens één speaker aan.",
            "Marca al menos un altavoz.",
            "Seleziona almeno un diffusore.");
        Add("S_SceneNoStation",
            "Choisis une station.",
            "Choose a station.",
            "Wähle einen Sender.",
            "Kies een zender.",
            "Elige una emisora.",
            "Scegli una stazione.");
        Add("L_SceneFromLocal",
            "Local",
            "Local",
            "Lokal",
            "Lokaal",
            "Local",
            "Locale");
        Add("L_SceneFromFavorites",
            "★ STR",
            "★ STR",
            "★ STR",
            "★ STR",
            "★ STR",
            "★ STR");
        Add("L_SceneKindKey",
            "Touche",
            "Key",
            "Taste",
            "Toets",
            "Tecla",
            "Tasto");
        Add("L_SceneKindStation",
            "Station",
            "Station",
            "Sender",
            "Zender",
            "Emisora",
            "Stazione");
        Add("L_SceneKindCaptured",
            "Ce qui jouait",
            "What was playing",
            "Was lief",
            "Wat speelde",
            "Lo que sonaba",
            "Ciò che suonava");
        Add("L_SceneKindKeep",
            "Ne rien changer",
            "Change nothing",
            "Nichts ändern",
            "Niets wijzigen",
            "No cambiar nada",
            "Non cambiare nulla");
        Add("L_SceneName",
            "Nom",
            "Name",
            "Name",
            "Naam",
            "Nombre",
            "Nome");
        Add("L_SceneSpeakers",
            "Enceintes",
            "Speakers",
            "Lautsprecher",
            "Speakers",
            "Altavoces",
            "Altoparlanti");
        Add("L_SceneSpeakersHint",
            "La principale joue ; les autres cochées la suivent en groupe.",
            "The main one plays; the other ticked speakers follow it as a group.",
            "Der Hauptlautsprecher spielt; die anderen angekreuzten folgen ihm als Gruppe.",
            "De hoofdspeaker speelt; de andere aangevinkte volgen als groep.",
            "El principal reproduce; los demás marcados lo siguen en grupo.",
            "Il principale suona; gli altri selezionati lo seguono in gruppo.");
        Add("L_SceneMain",
            "Principale",
            "Main",
            "Haupt",
            "Hoofd",
            "Principal",
            "Principale");
        Add("L_SceneMakeMain",
            "En faire la principale",
            "Make main",
            "Zum Haupt machen",
            "Hoofdspeaker maken",
            "Hacer principal",
            "Rendi principale");
        Add("L_SceneSetVolumes",
            "Régler le volume de chaque enceinte",
            "Set each speaker's volume",
            "Lautstärke jedes Lautsprechers einstellen",
            "Volume van elke speaker instellen",
            "Ajustar el volumen de cada altavoz",
            "Regola il volume di ogni diffusore");
        Add("L_ScenePlays",
            "Ce qui joue",
            "What plays",
            "Was läuft",
            "Wat speelt",
            "Lo que suena",
            "Cosa suona");
        Add("L_SceneNoStations",
            "Aucune station dans « Local » ni dans « ★ STR ». Ajoutes-en depuis l'onglet Présélections.",
            "No station in “Local” or “★ STR”. Add some from the Presets tab.",
            "Kein Sender in „Lokal“ oder „★ STR“. Füge welche im Tab Presets hinzu.",
            "Geen zender in ‘Lokaal’ of ‘★ STR’. Voeg er toe via het tabblad Presets.",
            "Ninguna emisora en «Local» ni en «★ STR». Añade alguna desde la pestaña Presintonías.",
            "Nessuna stazione in «Locale» o «★ STR». Aggiungine dalla scheda Preselezioni.");
        Add("L_SceneSpotifyHint",
            "Colle le lien d'une playlist, d'un album ou d'un artiste (Spotify → Partager → Copier le lien). Demande l'agent 1.15.0 avec un compte Spotify.",
            "Paste the link of a playlist, album or artist (Spotify → Share → Copy link). Needs agent 1.15.0 with a Spotify account.",
            "Füge den Link einer Playlist, eines Albums oder Interpreten ein (Spotify → Teilen → Link kopieren). Erfordert Agent 1.15.0 mit Spotify-Konto.",
            "Plak de link van een playlist, album of artiest (Spotify → Delen → Link kopiëren). Vereist agent 1.15.0 met een Spotify-account.",
            "Pega el enlace de una lista, un álbum o un artista (Spotify → Compartir → Copiar enlace). Requiere el agente 1.15.0 con una cuenta de Spotify.",
            "Incolla il link di una playlist, un album o un artista (Spotify → Condividi → Copia link). Richiede l'agente 1.15.0 con un account Spotify.");
        Add("L_SceneOptions",
            "Options",
            "Options",
            "Optionen",
            "Opties",
            "Opciones",
            "Opzioni");
        Add("L_SceneOthersStandby",
            "Mettre les autres enceintes en veille",
            "Put the other speakers on standby",
            "Andere Lautsprecher in Standby",
            "Andere speakers op stand-by",
            "Poner los demás altavoces en espera",
            "Metti gli altri diffusori in standby");
        Add("L_SceneSleep",
            "Minuterie",
            "Sleep timer",
            "Sleep-Timer",
            "Slaaptimer",
            "Temporizador",
            "Timer");
        Add("L_SceneTry",
            "Essayer",
            "Try",
            "Testen",
            "Proberen",
            "Probar",
            "Prova");
        Add("L_SceneSave",
            "Enregistrer",
            "Save",
            "Speichern",
            "Opslaan",
            "Guardar",
            "Salva");
        Add("S_ShortcutSceneGone",
            "Cette ambiance n'existe plus.",
            "This scene no longer exists.",
            "Diese Szene gibt es nicht mehr.",
            "Deze sfeer bestaat niet meer.",
            "Este ambiente ya no existe.",
            "Questa atmosfera non esiste più.");
        Add("L_BackupRestoreScenes",
            "Ambiances : {0} (celles qui manquent sont ajoutées, huit au plus)",
            "Scenes: {0} (missing ones are added, eight at most)",
            "Szenen: {0} (fehlende werden hinzugefügt, höchstens acht)",
            "Sferen: {0} (ontbrekende worden toegevoegd, maximaal acht)",
            "Ambientes: {0} (se añaden los que faltan, ocho como máximo)",
            "Atmosfere: {0} (si aggiungono quelle mancanti, al massimo otto)");
        Add("S_BackupScenesImported",
            "Ambiances : {0} ajoutée(s) sur {1}.",
            "Scenes: {0} of {1} added.",
            "Szenen: {0} von {1} hinzugefügt.",
            "Sferen: {0} van {1} toegevoegd.",
            "Ambientes: {0} de {1} añadidos.",
            "Atmosfere: {0} di {1} aggiunte.");
        Add("L_TilePlaying",
            "En lecture",
            "Playing",
            "Wiedergabe",
            "Speelt",
            "Reproduciendo",
            "In riproduzione");
        Add("L_TilePaused",
            "En pause",
            "Paused",
            "Pausiert",
            "Gepauzeerd",
            "En pausa",
            "In pausa");
        Add("L_AgentNoticeOne",
            "{0} a l'agent STR {1} ; cette version de l'application est faite pour la {2}.",
            "{0} has STR agent {1}; this version of the app is made for {2}.",
            "{0} hat den STR-Agenten {1}; diese App-Version ist für {2} gemacht.",
            "{0} heeft STR-agent {1}; deze versie van de app is gemaakt voor {2}.",
            "{0} tiene el agente STR {1}; esta versión de la aplicación está hecha para la {2}.",
            "{0} ha l'agente STR {1}; questa versione dell'app è fatta per la {2}.");
        Add("L_AgentNoticeMany",
            "{0} enceintes ont un agent STR plus ancien que la {1} : {2}.",
            "{0} speakers have an STR agent older than {1}: {2}.",
            "{0} Lautsprecher haben einen STR-Agenten älter als {1}: {2}.",
            "{0} speakers hebben een STR-agent ouder dan {1}: {2}.",
            "{0} altavoces tienen un agente STR anterior a la {1}: {2}.",
            "{0} diffusori hanno un agente STR precedente alla {1}: {2}.");
        Add("L_AgentNoticeMissing",
            "Ne marcheront pas, notamment : {0}.",
            "Will not work, among others: {0}.",
            "Funktioniert nicht, unter anderem: {0}.",
            "Werkt niet, onder meer: {0}.",
            "No funcionará, entre otras cosas: {0}.",
            "Non funzioneranno, tra l'altro: {0}.");
        Add("L_AgentMiss110",
            "Deezer dans la maison, aléatoire et répétition de Spotify",
            "Deezer around the home, Spotify shuffle and repeat",
            "Deezer im Haus, Zufallswiedergabe und Wiederholen bei Spotify",
            "Deezer in huis, shuffle en herhalen bij Spotify",
            "Deezer en casa, aleatorio y repetición de Spotify",
            "Deezer in casa, casuale e ripetizione di Spotify");
        Add("L_AgentMiss1102",
            "batterie de la Portable",
            "Portable battery",
            "Akku der Portable",
            "batterij van de Portable",
            "batería de la Portable",
            "batteria della Portable");
        Add("L_AgentMiss113",
            "montée progressive des réveils",
            "alarm fade-in",
            "sanftes Ansteigen der Wecker",
            "geleidelijk luider wordende wekkers",
            "subida progresiva de las alarmas",
            "aumento graduale delle sveglie");
        Add("L_AgentMiss115",
            "message vocal sur tout le groupe, Spotify sans touche (liens partagés, ambiances, passage d'enceinte), sourdine de groupe, redémarrage de l'enceinte, titre 10 s à l'écran",
            "voice message on the whole group, Spotify without a key (shared links, scenes, moving to another speaker), group mute, speaker restart, title shown 10 s on the display",
            "Sprachnachricht in der ganzen Gruppe, Spotify ohne Taste (geteilte Links, Szenen, Lautsprecherwechsel), Stummschaltung der Gruppe, Neustart des Lautsprechers, Titel 10 s im Display",
            "spraakbericht op de hele groep, Spotify zonder toets (gedeelde links, sferen, naar een andere speaker), groep dempen, speaker herstarten, titel 10 s op het display",
            "mensaje de voz en todo el grupo, Spotify sin tecla (enlaces compartidos, ambientes, pasar a otro altavoz), silencio del grupo, reinicio del altavoz, título 10 s en la pantalla",
            "messaggio vocale su tutto il gruppo, Spotify senza tasto (link condivisi, atmosfere, passaggio a un altro diffusore), silenziamento del gruppo, riavvio del diffusore, titolo 10 s sul display");
        Add("L_AgentNoticeHow",
            "Comment mettre à jour",
            "How to update",
            "So aktualisierst du",
            "Zo werk je bij",
            "Cómo actualizar",
            "Come aggiornare");
        Add("L_AgentNoticeHide",
            "Masquer jusqu'à la prochaine version de l'agent",
            "Hide until the next agent version",
            "Bis zur nächsten Agent-Version ausblenden",
            "Verbergen tot de volgende agentversie",
            "Ocultar hasta la próxima versión del agente",
            "Nascondi fino alla prossima versione dell'agente");
        Add("L_AgentNoticeHowText",
            "L'agent STR se met à jour depuis l'application STR sur ordinateur (PC ou Mac), sur le même réseau que l'enceinte : ouvre-la, choisis l'enceinte et installe la version {0} ou plus récente. Ensuite, « Rafraîchir » dans l'onglet Lecture relit la version, et ce bandeau disparaît.",
            "The STR agent is updated from the STR desktop app (PC or Mac), on the same network as the speaker: open it, choose the speaker and install version {0} or later. Then “Refresh” in the Play tab reads the version again, and this banner goes away.",
            "Der STR-Agent wird über die STR-App auf dem Computer (PC oder Mac) im selben Netz wie der Lautsprecher aktualisiert: Öffne sie, wähle den Lautsprecher und installiere Version {0} oder neuer. Danach liest „Aktualisieren“ im Tab Wiedergabe die Version neu, und dieses Banner verschwindet.",
            "De STR-agent werk je bij vanuit de STR-app op de computer (pc of Mac), op hetzelfde netwerk als de speaker: open hem, kies de speaker en installeer versie {0} of nieuwer. Daarna leest ‘Vernieuwen’ in het tabblad Afspelen de versie opnieuw, en verdwijnt deze balk.",
            "El agente STR se actualiza desde la aplicación STR del ordenador (PC o Mac), en la misma red que el altavoz: ábrela, elige el altavoz e instala la versión {0} o posterior. Después, «Actualizar» en la pestaña Reproducción vuelve a leer la versión y este aviso desaparece.",
            "L'agente STR si aggiorna dall'app STR per computer (PC o Mac), sulla stessa rete del diffusore: aprila, scegli il diffusore e installa la versione {0} o successiva. Poi «Aggiorna» nella scheda Riproduzione rilegge la versione, e questo avviso scompare.");
        Add("L_AgentNoticeOpenPage",
            "Ouvrir la page de ST Reborn",
            "Open the ST Reborn page",
            "Seite von ST Reborn öffnen",
            "Pagina van ST Reborn openen",
            "Abrir la página de ST Reborn",
            "Apri la pagina di ST Reborn");
        Add("L_StereoSection",
            "PAIRE STÉRÉO",
            "STEREO PAIR",
            "STEREOPAAR",
            "STEREOPAAR",
            "PAR ESTÉREO",
            "COPPIA STEREO");
        Add("L_StereoIntro",
            "Deux SoundTouch 10 jouent ensemble en stéréo : celle-ci à gauche, l'autre à droite. L'agent STR doit tourner sur les deux.",
            "Two SoundTouch 10 play together in stereo: this one on the left, the other on the right. The STR agent must run on both.",
            "Zwei SoundTouch 10 spielen zusammen in Stereo: dieser links, der andere rechts. Auf beiden muss der STR-Agent laufen.",
            "Twee SoundTouch 10 spelen samen in stereo: deze links, de andere rechts. Op beide moet de STR-agent draaien.",
            "Dos SoundTouch 10 suenan juntos en estéreo: este a la izquierda, el otro a la derecha. El agente STR debe funcionar en ambos.",
            "Due SoundTouch 10 suonano insieme in stereo: questo a sinistra, l'altro a destra. L'agente STR deve girare su entrambi.");
        Add("L_StereoRight",
            "Enceinte de droite",
            "Right speaker",
            "Rechter Lautsprecher",
            "Rechter speaker",
            "Altavoz derecho",
            "Diffusore destro");
        Add("L_StereoNoPartner",
            "Aucune autre SoundTouch 10 avec l'agent STR n'est connue. Lance un balayage dans Réglages.",
            "No other SoundTouch 10 with the STR agent is known. Run a scan in Settings.",
            "Kein anderer SoundTouch 10 mit STR-Agent bekannt. Starte eine Suche in den Einstellungen.",
            "Geen andere SoundTouch 10 met de STR-agent bekend. Start een scan in Instellingen.",
            "No se conoce ningún otro SoundTouch 10 con el agente STR. Lanza una búsqueda en Ajustes.",
            "Nessun altro SoundTouch 10 con l'agente STR è noto. Avvia una ricerca in Impostazioni.");
        Add("L_StereoNamePlaceholder",
            "Nom de la paire (facultatif)",
            "Pair name (optional)",
            "Name des Paars (optional)",
            "Naam van het paar (optioneel)",
            "Nombre del par (opcional)",
            "Nome della coppia (facoltativo)");
        Add("L_StereoCreate",
            "Créer la paire",
            "Create the pair",
            "Paar erstellen",
            "Paar maken",
            "Crear el par",
            "Crea la coppia");
        Add("L_StereoRename",
            "Renommer",
            "Rename",
            "Umbenennen",
            "Hernoemen",
            "Renombrar",
            "Rinomina");
        Add("L_StereoUndo",
            "Défaire la paire",
            "Undo the pair",
            "Paar auflösen",
            "Paar opheffen",
            "Deshacer el par",
            "Sciogli la coppia");
        Add("L_StereoPairNote",
            "Le nouveau nom est envoyé aux deux enceintes. Défaire la paire rend chacune indépendante.",
            "The new name goes to both speakers. Undoing the pair makes each one independent again.",
            "Der neue Name geht an beide Lautsprecher. Wenn du das Paar auflöst, spielt jeder wieder für sich.",
            "De nieuwe naam gaat naar beide speakers. Als je het paar opheft, speelt elk weer apart.",
            "El nuevo nombre se envía a los dos altavoces. Deshacer el par deja cada uno independiente.",
            "Il nuovo nome va a entrambi i diffusori. Sciogliendo la coppia, ognuno torna indipendente.");
        Add("L_StereoUndoAsk",
            "Défaire la paire stéréo « {0} » ? Chaque enceinte rejouera seule.",
            "Undo the stereo pair \"{0}\"? Each speaker will play on its own again.",
            "Stereopaar „{0}“ auflösen? Jeder Lautsprecher spielt dann wieder allein.",
            "Stereopaar „{0}” opheffen? Elke speaker speelt dan weer alleen.",
            "¿Deshacer el par estéreo «{0}»? Cada altavoz volverá a sonar solo.",
            "Sciogliere la coppia stereo «{0}»? Ogni diffusore tornerà a suonare da solo.");
        Add("S_StereoNeedsAgent",
            "Une paire stéréo passe par l'agent STR, absent de cette enceinte.",
            "A stereo pair goes through the STR agent, which this speaker does not have.",
            "Ein Stereopaar läuft über den STR-Agenten, und dieser Lautsprecher hat keinen.",
            "Een stereopaar loopt via de STR-agent, en deze speaker heeft er geen.",
            "Un par estéreo pasa por el agente STR, que este altavoz no tiene.",
            "Una coppia stereo passa dall'agente STR, che questo diffusore non ha.");
        Add("S_StereoAlreadyPaired",
            "Cette enceinte fait déjà partie d'une paire stéréo.",
            "This speaker is already part of a stereo pair.",
            "Dieser Lautsprecher gehört schon zu einem Stereopaar.",
            "Deze speaker hoort al bij een stereopaar.",
            "Este altavoz ya forma parte de un par estéreo.",
            "Questo diffusore fa già parte di una coppia stereo.");
        Add("S_StereoInGroup",
            "Une enceinte d'un groupe multi-pièces ne peut pas entrer dans une paire. Défais d'abord le groupe, puis crée la paire.",
            "A speaker in a multi-room group cannot join a pair. Undo the group first, then create the pair.",
            "Ein Lautsprecher in einer Multiroom-Gruppe kann kein Paar bilden. Löse zuerst die Gruppe auf und erstelle dann das Paar.",
            "Een speaker in een multiroomgroep kan geen paar vormen. Hef eerst de groep op en maak daarna het paar.",
            "Un altavoz de un grupo multisala no puede formar un par. Deshaz primero el grupo y luego crea el par.",
            "Un diffusore in un gruppo multiroom non può entrare in una coppia. Sciogli prima il gruppo, poi crea la coppia.");
        Add("S_StereoStoredGroup",
            "Cette enceinte garde un groupe permanent que la paire effacerait. Supprime-le d'abord, puis crée la paire.",
            "This speaker keeps a permanent group that the pair would erase. Remove it first, then create the pair.",
            "Dieser Lautsprecher hat eine dauerhafte Gruppe gespeichert, die das Paar löschen würde. Entferne sie zuerst und erstelle dann das Paar.",
            "Deze speaker bewaart een permanente groep die het paar zou wissen. Verwijder die eerst en maak daarna het paar.",
            "Este altavoz guarda un grupo permanente que el par borraría. Elimínalo primero y luego crea el par.",
            "Questo diffusore conserva un gruppo permanente che la coppia cancellerebbe. Eliminalo prima, poi crea la coppia.");
        Add("S_StereoPickPartner",
            "Choisis l'enceinte de droite.",
            "Pick the right speaker.",
            "Wähle den rechten Lautsprecher.",
            "Kies de rechter speaker.",
            "Elige el altavoz derecho.",
            "Scegli il diffusore destro.");
        Add("S_StereoPairing",
            "Création de la paire… Les deux enceintes s'allument ; cela peut prendre une minute.",
            "Creating the pair… Both speakers switch on; this can take a minute.",
            "Paar wird erstellt … Beide Lautsprecher schalten sich ein; das kann eine Minute dauern.",
            "Paar wordt gemaakt… Beide speakers gaan aan; dit kan een minuut duren.",
            "Creando el par… Los dos altavoces se encienden; puede tardar un minuto.",
            "Creazione della coppia… Entrambi i diffusori si accendono; può richiedere un minuto.");
        Add("S_StereoPaired",
            "Paire stéréo « {0} » créée.",
            "Stereo pair \"{0}\" created.",
            "Stereopaar „{0}“ erstellt.",
            "Stereopaar „{0}” gemaakt.",
            "Par estéreo «{0}» creado.",
            "Coppia stereo «{0}» creata.");
        Add("S_StereoPartnerUnreachable",
            "Les deux enceintes n'ont pas pu se joindre : la paire a été défaite. Elles doivent être sur le même réseau et se voir directement.",
            "The two speakers could not reach each other, so the pair was undone. They must be on the same network and see each other directly.",
            "Die beiden Lautsprecher konnten sich nicht erreichen, das Paar wurde wieder aufgelöst. Sie müssen im selben Netz sein und sich direkt sehen.",
            "De twee speakers konden elkaar niet bereiken, dus het paar is weer opgeheven. Ze moeten op hetzelfde netwerk zitten en elkaar rechtstreeks zien.",
            "Los dos altavoces no pudieron comunicarse y el par se deshizo. Deben estar en la misma red y verse directamente.",
            "I due diffusori non sono riusciti a raggiungersi, quindi la coppia è stata sciolta. Devono essere sulla stessa rete e vedersi direttamente.");
        Add("S_StereoPartnerDidNotStore",
            "L'enceinte de droite n'a pas rejoint la paire : elle a été défaite. Vérifie que les deux enceintes sont sur le même réseau et réessaie.",
            "The right speaker did not join the pair, so it was undone. Check that both speakers are on the same network and try again.",
            "Der rechte Lautsprecher ist dem Paar nicht beigetreten, es wurde wieder aufgelöst. Prüfe, ob beide im selben Netz sind, und versuche es erneut.",
            "De rechter speaker sloot niet aan bij het paar, dus het is weer opgeheven. Controleer of beide op hetzelfde netwerk zitten en probeer opnieuw.",
            "El altavoz derecho no se unió al par y se deshizo. Comprueba que los dos estén en la misma red y vuelve a intentarlo.",
            "Il diffusore destro non è entrato nella coppia, quindi è stata sciolta. Controlla che entrambi siano sulla stessa rete e riprova.");
        Add("S_StereoFailed",
            "La paire ne s'est pas formée. Seules deux SoundTouch 10 peuvent former une paire.",
            "The pair did not form. Only two SoundTouch 10 can form a pair.",
            "Das Paar wurde nicht gebildet. Nur zwei SoundTouch 10 können ein Paar bilden.",
            "Het paar is niet gevormd. Alleen twee SoundTouch 10 kunnen een paar vormen.",
            "El par no se formó. Solo dos SoundTouch 10 pueden formar un par.",
            "La coppia non si è formata. Solo due SoundTouch 10 possono formare una coppia.");
        Add("S_StereoFailedDetail",
            "La paire ne s'est pas formée. Réponse de l'agent : {0}",
            "The pair did not form. The agent says: {0}",
            "Das Paar wurde nicht gebildet. Antwort des Agenten: {0}",
            "Het paar is niet gevormd. Antwoord van de agent: {0}",
            "El par no se formó. Respuesta del agente: {0}",
            "La coppia non si è formata. Risposta dell'agente: {0}");
        Add("S_StereoNotPaired",
            "Cette enceinte ne fait partie d'aucune paire stéréo : rien n'a changé.",
            "This speaker is not part of any stereo pair: nothing changed.",
            "Dieser Lautsprecher gehört zu keinem Stereopaar: Nichts wurde geändert.",
            "Deze speaker hoort bij geen enkel stereopaar: er is niets veranderd.",
            "Este altavoz no forma parte de ningún par estéreo: no ha cambiado nada.",
            "Questo diffusore non fa parte di alcuna coppia stereo: non è cambiato nulla.");
        Add("S_StereoNameEmpty",
            "Saisis le nouveau nom de la paire.",
            "Type the pair's new name.",
            "Gib den neuen Namen des Paars ein.",
            "Typ de nieuwe naam van het paar.",
            "Escribe el nuevo nombre del par.",
            "Scrivi il nuovo nome della coppia.");
        Add("S_StereoRenameAgent",
            "Renommer une paire demande l'agent STR {1} ou plus récent (cette enceinte : {0}).",
            "Renaming a pair needs STR agent {1} or later (this speaker: {0}).",
            "Zum Umbenennen eines Paars braucht es STR-Agent {1} oder neuer (dieser Lautsprecher: {0}).",
            "Een paar hernoemen vraagt STR-agent {1} of nieuwer (deze speaker: {0}).",
            "Renombrar un par requiere el agente STR {1} o posterior (este altavoz: {0}).",
            "Rinominare una coppia richiede l'agente STR {1} o successivo (questo diffusore: {0}).");
        Add("S_StereoRenamed",
            "Paire renommée « {0} ».",
            "Pair renamed \"{0}\".",
            "Paar in „{0}“ umbenannt.",
            "Paar hernoemd tot „{0}”.",
            "Par renombrado «{0}».",
            "Coppia rinominata «{0}».");
        Add("S_StereoRenamedPartial",
            "« {0} » est enregistré sur cette enceinte, mais pas sur {1}. Réessaie quand elle répond.",
            "\"{0}\" is saved on this speaker, but not on {1}. Try again when it answers.",
            "„{0}“ ist auf diesem Lautsprecher gespeichert, aber nicht auf {1}. Versuche es erneut, wenn er antwortet.",
            "„{0}” is opgeslagen op deze speaker, maar niet op {1}. Probeer opnieuw als die antwoordt.",
            "«{0}» está guardado en este altavoz, pero no en {1}. Vuelve a intentarlo cuando responda.",
            "«{0}» è salvato su questo diffusore, ma non su {1}. Riprova quando risponde.");
        Add("S_StereoRenamedSelfOnly",
            "« {0} » est enregistré sur cette enceinte. L'autre moitié de la paire n'a pas pu être identifiée : renomme-la aussi depuis elle.",
            "\"{0}\" is saved on this speaker. The other half of the pair could not be identified: rename it from that speaker too.",
            "„{0}“ ist auf diesem Lautsprecher gespeichert. Die andere Hälfte des Paars war nicht erkennbar: Benenne es auch von dort aus um.",
            "„{0}” is opgeslagen op deze speaker. De andere helft van het paar kon niet worden bepaald: hernoem het ook vanaf die speaker.",
            "«{0}» está guardado en este altavoz. No se pudo identificar la otra mitad del par: renómbralo también desde ella.",
            "«{0}» è salvato su questo diffusore. L'altra metà della coppia non è stata identificata: rinominala anche da lì.");
        Add("S_StereoUndoUnconfirmed",
            "L'enceinte n'a pas confirmé la fin de la paire. Actualise, puis réessaie si elle est toujours là.",
            "The speaker did not confirm that the pair is undone. Refresh, then try again if it is still there.",
            "Der Lautsprecher hat das Auflösen des Paars nicht bestätigt. Aktualisiere und versuche es erneut, falls es noch besteht.",
            "De speaker bevestigde niet dat het paar is opgeheven. Vernieuw en probeer opnieuw als het er nog is.",
            "El altavoz no confirmó que el par se deshizo. Actualiza y vuelve a intentarlo si sigue ahí.",
            "Il diffusore non ha confermato lo scioglimento della coppia. Aggiorna e riprova se c'è ancora.");
        Add("S_StereoUndone",
            "Paire stéréo défaite : chaque enceinte joue de nouveau seule.",
            "Stereo pair undone: each speaker plays on its own again.",
            "Stereopaar aufgelöst: Jeder Lautsprecher spielt wieder allein.",
            "Stereopaar opgeheven: elke speaker speelt weer alleen.",
            "Par estéreo deshecho: cada altavoz vuelve a sonar solo.",
            "Coppia stereo sciolta: ogni diffusore suona di nuovo da solo.");
        Add("L_SpeakerRename",
            "Renommer l'enceinte",
            "Rename the speaker",
            "Lautsprecher umbenennen",
            "Speaker hernoemen",
            "Renombrar el altavoz",
            "Rinomina il diffusore");
        Add("L_SpeakerRenameTitle",
            "Nouveau nom de l'enceinte",
            "New speaker name",
            "Neuer Name des Lautsprechers",
            "Nieuwe naam van de speaker",
            "Nuevo nombre del altavoz",
            "Nuovo nome del diffusore");
        Add("L_SpeakerRenameMessage",
            "Le nom se voit ici, dans Spotify et dans les autres applications. « & » devient « + », « < » et « > » sont retirés : l'enceinte ne les supporte pas.",
            "The name shows here, in Spotify and in other apps. \"&\" becomes \"+\", \"<\" and \">\" are removed: the speaker cannot handle them.",
            "Der Name erscheint hier, in Spotify und in anderen Apps. „&“ wird zu „+“, „<“ und „>“ werden entfernt: Der Lautsprecher verträgt sie nicht.",
            "De naam verschijnt hier, in Spotify en in andere apps. „&” wordt „+”, „<” en „>” worden verwijderd: de speaker kan ze niet aan.",
            "El nombre aparece aquí, en Spotify y en otras aplicaciones. «&» pasa a «+», «<» y «>» se quitan: el altavoz no los admite.",
            "Il nome appare qui, in Spotify e nelle altre app. «&» diventa «+», «<» e «>» vengono tolti: il diffusore non li supporta.");
        Add("S_SpeakerRenamed",
            "« {0} » s'appelle maintenant « {1} ».",
            "\"{0}\" is now called \"{1}\".",
            "„{0}“ heißt jetzt „{1}“.",
            "„{0}” heet nu „{1}”.",
            "«{0}» ahora se llama «{1}».",
            "«{0}» ora si chiama «{1}».");
        Add("S_SpeakerRenamedCleaned",
            "Enceinte renommée « {0} » (caractères que l'enceinte ne supporte pas remplacés).",
            "Speaker renamed \"{0}\" (characters the speaker cannot handle were replaced).",
            "Lautsprecher in „{0}“ umbenannt (Zeichen, die er nicht verträgt, wurden ersetzt).",
            "Speaker hernoemd tot „{0}” (tekens die de speaker niet aankan, zijn vervangen).",
            "Altavoz renombrado «{0}» (se sustituyeron caracteres que el altavoz no admite).",
            "Diffusore rinominato «{0}» (sostituiti i caratteri che il diffusore non supporta).");
        Add("L_FolderKeysTitle",
            "Bibliothèque – touches",
            "Library – keys",
            "Bibliothek – Tasten",
            "Bibliotheek – toetsen",
            "Biblioteca – teclas",
            "Libreria – tasti");
        Add("L_FolderKeysFromTop",
            "Toujours commencer au premier morceau",
            "Always start at the first track",
            "Immer beim ersten Titel beginnen",
            "Altijd bij het eerste nummer beginnen",
            "Empezar siempre por la primera pista",
            "Inizia sempre dal primo brano");
        Add("L_FolderKeysNote",
            "Une touche de dossier ou de liste de lecture reprend d'habitude là où elle s'était arrêtée. Cochée, chaque appui repart du début (d'un morceau au hasard en lecture aléatoire).",
            "A folder or playlist key usually resumes where it stopped. When ticked, every press starts from the beginning (a random track with shuffle on).",
            "Eine Ordner- oder Playlist-Taste macht normalerweise dort weiter, wo sie aufgehört hat. Angehakt beginnt jeder Druck von vorn (bei Zufallswiedergabe mit einem zufälligen Titel).",
            "Een map- of afspeellijsttoets gaat normaal verder waar hij stopte. Aangevinkt begint elke druk opnieuw vooraan (met een willekeurig nummer bij shuffle).",
            "Una tecla de carpeta o lista suele seguir donde se quedó. Marcada, cada pulsación empieza desde el principio (con una pista al azar en aleatorio).",
            "Un tasto cartella o playlist di solito riprende da dove si era fermato. Se spuntato, ogni pressione riparte dall'inizio (da un brano a caso in riproduzione casuale).");
        Add("S_FolderKeysFromTopOn",
            "Les touches de dossier commenceront au premier morceau.",
            "Folder keys will start at the first track.",
            "Ordnertasten beginnen ab jetzt beim ersten Titel.",
            "Maptoetsen beginnen voortaan bij het eerste nummer.",
            "Las teclas de carpeta empezarán por la primera pista.",
            "I tasti cartella inizieranno dal primo brano.");
        Add("S_FolderKeysFromTopOff",
            "Les touches de dossier reprendront là où elles s'étaient arrêtées.",
            "Folder keys will resume where they stopped.",
            "Ordnertasten machen wieder dort weiter, wo sie aufgehört haben.",
            "Maptoetsen gaan weer verder waar ze stopten.",
            "Las teclas de carpeta seguirán donde se quedaron.",
            "I tasti cartella riprenderanno da dove si erano fermati.");
        Add("L_BluetoothTitle",
            "Bluetooth",
            "Bluetooth",
            "Bluetooth",
            "Bluetooth",
            "Bluetooth",
            "Bluetooth");
        Add("L_BluetoothNote",
            "Mets l'enceinte en mode appairage, puis choisis-la dans les réglages Bluetooth du téléphone, de la tablette ou de l'ordinateur.",
            "Put the speaker in pairing mode, then pick it in the Bluetooth settings of the phone, tablet or computer.",
            "Versetze den Lautsprecher in den Kopplungsmodus und wähle ihn dann in den Bluetooth-Einstellungen von Handy, Tablet oder Computer.",
            "Zet de speaker in koppelmodus en kies hem dan in de Bluetooth-instellingen van de telefoon, tablet of computer.",
            "Pon el altavoz en modo de emparejamiento y elígelo en los ajustes Bluetooth del teléfono, la tableta o el ordenador.",
            "Metti il diffusore in modalità di associazione, poi sceglilo nelle impostazioni Bluetooth del telefono, del tablet o del computer.");
        Add("L_BluetoothPair",
            "Appairer un appareil",
            "Pair a device",
            "Gerät koppeln",
            "Apparaat koppelen",
            "Emparejar un dispositivo",
            "Associa un dispositivo");
        Add("L_BluetoothForget",
            "Oublier les appareils",
            "Forget devices",
            "Geräte vergessen",
            "Apparaten vergeten",
            "Olvidar dispositivos",
            "Dimentica i dispositivi");
        Add("L_BluetoothForgetAsk",
            "Oublier tous les appareils Bluetooth appairés à « {0} » ? Chacun devra être appairé de nouveau.",
            "Forget every Bluetooth device paired with \"{0}\"? Each one will have to be paired again.",
            "Alle mit „{0}“ gekoppelten Bluetooth-Geräte vergessen? Jedes muss danach neu gekoppelt werden.",
            "Alle Bluetooth-apparaten vergeten die met „{0}” gekoppeld zijn? Elk moet daarna opnieuw gekoppeld worden.",
            "¿Olvidar todos los dispositivos Bluetooth emparejados con «{0}»? Habrá que emparejar cada uno de nuevo.",
            "Dimenticare tutti i dispositivi Bluetooth associati a «{0}»? Ognuno dovrà essere associato di nuovo.");
        Add("S_BluetoothPairing",
            "« {0} » est en mode appairage : choisis-la maintenant dans les réglages Bluetooth de ton appareil.",
            "\"{0}\" is in pairing mode: pick it now in your device's Bluetooth settings.",
            "„{0}“ ist im Kopplungsmodus: Wähle ihn jetzt in den Bluetooth-Einstellungen deines Geräts.",
            "„{0}” staat in koppelmodus: kies hem nu in de Bluetooth-instellingen van je apparaat.",
            "«{0}» está en modo de emparejamiento: elígelo ahora en los ajustes Bluetooth de tu dispositivo.",
            "«{0}» è in modalità di associazione: sceglilo ora nelle impostazioni Bluetooth del tuo dispositivo.");
        Add("S_BluetoothForgotten",
            "« {0} » a oublié ses appareils Bluetooth.",
            "\"{0}\" forgot its Bluetooth devices.",
            "„{0}“ hat seine Bluetooth-Geräte vergessen.",
            "„{0}” is zijn Bluetooth-apparaten vergeten.",
            "«{0}» ha olvidado sus dispositivos Bluetooth.",
            "«{0}» ha dimenticato i suoi dispositivi Bluetooth.");
        Add("S_StereoPairedUnnamed",
            "Paire stéréo créée.",
            "Stereo pair created.",
            "Stereopaar erstellt.",
            "Stereopaar gemaakt.",
            "Par estéreo creado.",
            "Coppia stereo creata.");
        Add("L_StereoUndoAskUnnamed",
            "Défaire la paire stéréo ? Chaque enceinte rejouera seule.",
            "Undo the stereo pair? Each speaker will play on its own again.",
            "Stereopaar auflösen? Jeder Lautsprecher spielt dann wieder allein.",
            "Stereopaar opheffen? Elke speaker speelt dan weer alleen.",
            "¿Deshacer el par estéreo? Cada altavoz volverá a sonar solo.",
            "Sciogliere la coppia stereo? Ogni diffusore tornerà a suonare da solo.");
        Add("L_ScreenMode",
            "Mode écran",
            "Screen mode",
            "Bildschirmmodus",
            "Schermmodus",
            "Modo pantalla",
            "Modalità schermo");
        Add("L_ScreenModeOpen",
            "Mode écran",
            "Screen mode",
            "Bildschirmmodus",
            "Schermmodus",
            "Modo pantalla",
            "Modalità schermo");
        Add("L_ScreenMuted",
            "Muet",
            "Muted",
            "Stumm",
            "Gedempt",
            "Silencio",
            "Muto");
        Add("L_ScreenPrevious",
            "Précédent",
            "Previous",
            "Zurück",
            "Vorige",
            "Anterior",
            "Precedente");
        Add("L_ScreenNext",
            "Suivant",
            "Next",
            "Weiter",
            "Volgende",
            "Siguiente",
            "Successivo");
        Add("L_ScreenPlayPause",
            "Lecture ou pause",
            "Play or pause",
            "Wiedergabe oder Pause",
            "Afspelen of pauze",
            "Reproducir o pausa",
            "Riproduci o pausa");
        Add("S_ScreenNoPreset",
            "Aucune autre présélection garnie.",
            "No other preset is set.",
            "Kein weiteres Preset belegt.",
            "Geen andere preset ingesteld.",
            "No hay otra presintonía guardada.",
            "Nessun'altra preselezione salvata.");
        Add("L_ScreenSleepLabel",
            "Écran noir après",
            "Screen goes black after",
            "Bildschirm schwarz nach",
            "Scherm zwart na",
            "Pantalla negra tras",
            "Schermo nero dopo");
        Add("L_ScreenSleepNote",
            "Sans toucher pendant ce temps, le mode écran passe au noir. Un appui sur l'écran le rallume, sans rien lancer.",
            "With no touch for this long, screen mode goes black. A tap on the screen brings it back without starting anything.",
            "Ohne Berührung in dieser Zeit wird der Bildschirmmodus schwarz. Ein Tippen auf den Bildschirm weckt ihn wieder, ohne etwas zu starten.",
            "Zonder aanraking gedurende deze tijd wordt de schermmodus zwart. Een tik op het scherm maakt hem weer wakker, zonder iets te starten.",
            "Sin tocar durante este tiempo, el modo pantalla se pone en negro. Un toque en la pantalla lo vuelve a encender sin iniciar nada.",
            "Senza tocchi per questo tempo, la modalità schermo diventa nera. Un tocco sullo schermo la riaccende senza avviare nulla.");
        Add("L_ScreenVolumeLabel",
            "Molette de volume agrandie pendant",
            "Large volume dial stays for",
            "Großer Lautstärkeregler bleibt",
            "Grote volumeknop blijft",
            "Rueda de volumen grande durante",
            "Manopola del volume grande per");
        Add("L_ScreenVolumeNote",
            "Un appui sur la petite molette du mode écran l'agrandit pour régler le volume ; un appui ailleurs sur l'écran montre la croix qui le ferme. Sans toucher pendant ce temps, l'une et l'autre disparaissent.",
            "A tap on the small dial in screen mode makes it large to set the volume; a tap elsewhere on the screen shows the cross that closes it. With no touch for this long, both go away.",
            "Ein Tippen auf den kleinen Regler im Bildschirmmodus vergrößert ihn zum Einstellen der Lautstärke; ein Tippen anderswo auf den Bildschirm zeigt das Kreuz zum Schließen. Ohne Berührung in dieser Zeit verschwinden beide wieder.",
            "Een tik op de kleine knop in de schermmodus maakt hem groot om het volume te regelen; een tik elders op het scherm toont het kruisje om te sluiten. Zonder aanraking gedurende deze tijd verdwijnen ze allebei.",
            "Un toque en la rueda pequeña del modo pantalla la agranda para ajustar el volumen; un toque en otra parte de la pantalla muestra la cruz que lo cierra. Sin tocar durante este tiempo, ambas desaparecen.",
            "Un tocco sulla piccola manopola della modalità schermo la ingrandisce per regolare il volume; un tocco altrove sullo schermo mostra la croce che la chiude. Senza tocchi per questo tempo, spariscono entrambe.");
        Add("L_ScreenAlignLabel",
            "Titres et boutons en paysage",
            "Titles and buttons in landscape",
            "Titel und Tasten im Querformat",
            "Titels en knoppen in liggende stand",
            "Títulos y botones en horizontal",
            "Titoli e pulsanti in orizzontale");
        Add("L_ScreenAlignLeft",
            "À gauche",
            "Left",
            "Links",
            "Links",
            "Izquierda",
            "Sinistra");
        Add("L_ScreenAlignCenter",
            "Au centre",
            "Centre",
            "Mitte",
            "Midden",
            "Centro",
            "Centro");
        Add("L_ScreenAlignRight",
            "À droite",
            "Right",
            "Rechts",
            "Rechts",
            "Derecha",
            "Destra");
        Add("L_ScreenShowClock",
            "Afficher l'heure",
            "Show the time",
            "Uhrzeit anzeigen",
            "Tijd tonen",
            "Mostrar la hora",
            "Mostra l'ora");
        Add("L_ScreenShowSpeaker",
            "Afficher le nom de l'enceinte",
            "Show the speaker's name",
            "Namen des Lautsprechers anzeigen",
            "Naam van de speaker tonen",
            "Mostrar el nombre del altavoz",
            "Mostra il nome del diffusore");
        Add("L_ScreenTopNote",
            "Sans l'heure ni le nom, la pochette et les titres prennent toute la hauteur de l'écran.",
            "Without the time or the name, the cover and titles use the full height of the screen.",
            "Ohne Uhrzeit und Namen nutzen Cover und Titel die ganze Bildschirmhöhe.",
            "Zonder tijd en naam gebruiken de hoes en de titels de volle hoogte van het scherm.",
            "Sin la hora ni el nombre, la carátula y los títulos ocupan toda la altura de la pantalla.",
            "Senza l'ora né il nome, la copertina e i titoli occupano tutta l'altezza dello schermo.");
        Add("S_LibraryPlayingFrom",
            "« {0} » joue sur {1}, puis la suite du dossier.",
            "\"{0}\" plays on {1}, then the rest of the folder.",
            "„{0}“ spielt auf {1}, danach der Rest des Ordners.",
            "\"{0}\" speelt op {1}, daarna de rest van de map.",
            "«{0}» suena en {1}, y luego el resto de la carpeta.",
            "«{0}» suona su {1}, poi il resto della cartella.");
        Add("L_SharePlayOn",
            "Jouer sur quelle enceinte ?",
            "Play on which speaker?",
            "Auf welchem Lautsprecher abspielen?",
            "Op welke speaker afspelen?",
            "¿En qué altavoz reproducir?",
            "Su quale diffusore riprodurre?");
        Add("S_ShareNoSpeaker",
            "Aucune enceinte choisie : choisis-en une dans l'onglet Réglages, puis partage à nouveau.",
            "No speaker chosen: pick one in the Settings tab, then share again.",
            "Kein Lautsprecher gewählt: Wähle einen im Tab Einstellungen und teile dann erneut.",
            "Geen speaker gekozen: kies er een op het tabblad Instellingen en deel daarna opnieuw.",
            "Ningún altavoz elegido: elige uno en la pestaña Ajustes y vuelve a compartir.",
            "Nessun diffusore scelto: scegline uno nella scheda Impostazioni, poi condividi di nuovo.");
        Add("S_ShareFilePlaying",
            "« {0} » joue sur {1}, depuis ce téléphone.",
            "\"{0}\" plays on {1}, from this phone.",
            "„{0}“ spielt auf {1}, von diesem Telefon.",
            "\"{0}\" speelt op {1}, vanaf deze telefoon.",
            "«{0}» suena en {1}, desde este teléfono.",
            "«{0}» suona su {1}, da questo telefono.");
        Add("S_ShareFilesPlaying",
            "{0} fichiers jouent sur {1}, depuis ce téléphone : suivant et précédent les parcourent.",
            "{0} files play on {1}, from this phone: next and previous step through them.",
            "{0} Dateien spielen auf {1}, von diesem Telefon: Weiter und Zurück blättern durch sie.",
            "{0} bestanden spelen op {1}, vanaf deze telefoon: volgende en vorige bladeren erdoor.",
            "{0} archivos suenan en {1}, desde este teléfono: siguiente y anterior los recorren.",
            "{0} file suonano su {1}, da questo telefono: successivo e precedente li scorrono.");
        Add("S_ShareNothingReadable",
            "Aucun fichier audio lisible dans ce partage.",
            "No readable audio file in this share.",
            "Keine lesbare Audiodatei in dieser Freigabe.",
            "Geen leesbaar audiobestand in deze deling.",
            "Ningún archivo de audio legible en lo compartido.",
            "Nessun file audio leggibile in questa condivisione.");
        Add("S_ShareNeedsAgent",
            "Jouer un fichier ou un flux partagé demande l'agent STR sur l'enceinte.",
            "Playing a shared file or stream needs the STR agent on the speaker.",
            "Eine geteilte Datei oder einen Stream abzuspielen erfordert den STR-Agenten auf dem Lautsprecher.",
            "Een gedeeld bestand of stream afspelen vraagt de STR-agent op de speaker.",
            "Reproducir un archivo o una transmisión compartidos requiere el agente STR en el altavoz.",
            "Riprodurre un file o un flusso condiviso richiede l'agente STR sul diffusore.");
        Add("S_ShareNoRoute",
            "Le téléphone ne voit pas l'enceinte : il doit être sur le même Wi-Fi qu'elle.",
            "The phone cannot see the speaker: it must be on the same Wi-Fi.",
            "Das Telefon sieht den Lautsprecher nicht: Es muss im selben WLAN sein.",
            "De telefoon ziet de speaker niet: hij moet op dezelfde wifi zitten.",
            "El teléfono no ve el altavoz: debe estar en la misma Wi-Fi.",
            "Il telefono non vede il diffusore: deve essere sulla stessa rete Wi-Fi.");
        Add("S_ShareFailed",
            "{0} n'a pas pu lancer la lecture.",
            "{0} could not start playing.",
            "{0} konnte die Wiedergabe nicht starten.",
            "{0} kon het afspelen niet starten.",
            "{0} no pudo iniciar la reproducción.",
            "{0} non è riuscito ad avviare la riproduzione.");
        Add("S_ShareStreamPlaying",
            "Le flux de {0} joue sur {1}.",
            "The stream from {0} plays on {1}.",
            "Der Stream von {0} spielt auf {1}.",
            "De stream van {0} speelt op {1}.",
            "La transmisión de {0} suena en {1}.",
            "Il flusso di {0} suona su {1}.");
        Add("L_SongHistoryOpen",
            "♪ C'était quoi cette chanson ?",
            "♪ What was that song?",
            "♪ Welcher Song war das?",
            "♪ Welk nummer was dat?",
            "♪ ¿Qué canción era?",
            "♪ Che canzone era?");
        Add("L_SongHistoryTitle",
            "C'était quoi cette chanson ?",
            "What was that song?",
            "Welcher Song war das?",
            "Welk nummer was dat?",
            "¿Qué canción era?",
            "Che canzone era?");
        Add("L_SongHistoryHeard",
            "Titres entendus",
            "Songs heard",
            "Gehörte Titel",
            "Gehoorde nummers",
            "Canciones escuchadas",
            "Brani ascoltati");
        Add("L_SongHistoryEmpty",
            "Aucun titre pour l'instant. Les morceaux que les radios annoncent s'ajoutent ici pendant que l'application ou sa notification de lecture les suit.",
            "No songs yet. The songs radios announce are added here while the app or its playback notification follows them.",
            "Noch keine Titel. Die Songs, die Radiosender ankündigen, kommen hierher, solange die App oder ihre Wiedergabe-Benachrichtigung sie verfolgt.",
            "Nog geen nummers. De nummers die radiozenders aankondigen komen hier terecht zolang de app of haar afspeelmelding ze volgt.",
            "Aún no hay canciones. Las canciones que anuncian las radios se añaden aquí mientras la aplicación o su notificación de reproducción las sigue.",
            "Ancora nessun brano. I brani che le radio annunciano si aggiungono qui mentre l'app o la sua notifica di riproduzione li segue.");
        Add("L_SongHistoryMore",
            "Voir plus",
            "Show more",
            "Mehr anzeigen",
            "Meer tonen",
            "Ver más",
            "Mostra altro");
        Add("L_SongHistoryClear",
            "Vider la liste",
            "Clear the list",
            "Liste leeren",
            "Lijst wissen",
            "Vaciar la lista",
            "Svuota l'elenco");
        Add("L_SongHistoryClearQuestion",
            "Retirer tous les titres de la liste ?",
            "Remove every song from the list?",
            "Alle Titel aus der Liste entfernen?",
            "Alle nummers uit de lijst verwijderen?",
            "¿Quitar todas las canciones de la lista?",
            "Rimuovere tutti i brani dall'elenco?");
        Add("L_SongHistoryNote",
            "Les titres viennent du flux de la radio : seuls ceux qui donnent un artiste sont gardés. Un appui ouvre la recherche dans Spotify, Deezer ou YouTube ; rien n'est envoyé à ces services par l'application. La liste reste sur ce téléphone (200 titres au plus).",
            "The songs come from the radio's stream: only those with an artist are kept. A tap opens the search in Spotify, Deezer or YouTube; the app sends nothing to these services. The list stays on this phone (200 songs at most).",
            "Die Titel kommen aus dem Stream des Senders: Nur solche mit Interpret werden behalten. Ein Tippen öffnet die Suche in Spotify, Deezer oder YouTube; die App sendet diesen Diensten nichts. Die Liste bleibt auf diesem Telefon (höchstens 200 Titel).",
            "De nummers komen uit de stream van de zender: alleen die met een artiest blijven bewaard. Een tik opent de zoekopdracht in Spotify, Deezer of YouTube; de app stuurt niets naar die diensten. De lijst blijft op deze telefoon (hoogstens 200 nummers).",
            "Las canciones vienen de la transmisión de la radio: solo se guardan las que indican un artista. Un toque abre la búsqueda en Spotify, Deezer o YouTube; la aplicación no envía nada a esos servicios. La lista se queda en este teléfono (200 canciones como máximo).",
            "I brani arrivano dal flusso della radio: si tengono solo quelli con un artista. Un tocco apre la ricerca in Spotify, Deezer o YouTube; l'app non invia nulla a questi servizi. L'elenco resta su questo telefono (al massimo 200 brani).");
        Add("L_SongCount",
            "{0} titres",
            "{0} songs",
            "{0} Titel",
            "{0} nummers",
            "{0} canciones",
            "{0} brani");
        Add("L_SongCountOne",
            "{0} titre",
            "{0} song",
            "{0} Titel",
            "{0} nummer",
            "{0} canción",
            "{0} brano");
        Add("L_Today",
            "Aujourd'hui",
            "Today",
            "Heute",
            "Vandaag",
            "Hoy",
            "Oggi");
        Add("L_Yesterday",
            "Hier",
            "Yesterday",
            "Gestern",
            "Gisteren",
            "Ayer",
            "Ieri");
        Add("L_SongInSpotify",
            "Chercher dans Spotify",
            "Search in Spotify",
            "In Spotify suchen",
            "Zoeken in Spotify",
            "Buscar en Spotify",
            "Cerca in Spotify");
        Add("L_SongInDeezer",
            "Chercher dans Deezer",
            "Search in Deezer",
            "In Deezer suchen",
            "Zoeken in Deezer",
            "Buscar en Deezer",
            "Cerca in Deezer");
        Add("L_SongInYouTube",
            "Chercher sur YouTube",
            "Search on YouTube",
            "Auf YouTube suchen",
            "Zoeken op YouTube",
            "Buscar en YouTube",
            "Cerca su YouTube");
        Add("L_SongCopy",
            "Copier « artiste – titre »",
            "Copy \"artist – title\"",
            "„Interpret – Titel“ kopieren",
            "\"Artiest – titel\" kopiëren",
            "Copiar «artista – título»",
            "Copia «artista – titolo»");
        Add("L_SongRemove",
            "Retirer de la liste",
            "Remove from the list",
            "Aus der Liste entfernen",
            "Uit de lijst verwijderen",
            "Quitar de la lista",
            "Rimuovi dall'elenco");
        Add("S_SongCopied",
            "Copié : à coller où tu veux.",
            "Copied: paste it wherever you like.",
            "Kopiert: Füge es ein, wo du willst.",
            "Gekopieerd: plak het waar je wilt.",
            "Copiado: pégalo donde quieras.",
            "Copiato: incollalo dove vuoi.");
        Add("L_ShazamTitle",
            "Rien d'annoncé ?",
            "Nothing announced?",
            "Nichts angekündigt?",
            "Niets aangekondigd?",
            "¿Nada anunciado?",
            "Niente annunciato?");
        Add("L_ShazamNote",
            "Une radio qui ne donne pas ses titres, AUX ou Bluetooth : Shazam peut écouter l'enceinte par le micro du téléphone. Approche-le de l'enceinte.",
            "A radio that does not send its songs, AUX or Bluetooth: Shazam can listen to the speaker through the phone's microphone. Hold the phone near the speaker.",
            "Ein Sender ohne Titelangaben, AUX oder Bluetooth: Shazam kann den Lautsprecher über das Mikrofon des Telefons hören. Halte das Telefon nah an den Lautsprecher.",
            "Een zender die zijn nummers niet doorgeeft, AUX of Bluetooth: Shazam kan via de microfoon van de telefoon naar de speaker luisteren. Houd de telefoon dicht bij de speaker.",
            "Una radio que no envía sus canciones, AUX o Bluetooth: Shazam puede escuchar el altavoz con el micrófono del teléfono. Acerca el teléfono al altavoz.",
            "Una radio che non invia i suoi brani, AUX o Bluetooth: Shazam può ascoltare il diffusore con il microfono del telefono. Avvicina il telefono al diffusore.");
        Add("L_ShazamOpen",
            "Identifier avec Shazam",
            "Identify with Shazam",
            "Mit Shazam erkennen",
            "Herkennen met Shazam",
            "Identificar con Shazam",
            "Riconosci con Shazam");
        Add("S_ShazamUnavailable",
            "Shazam n'a pas pu s'ouvrir, et le Play Store non plus.",
            "Shazam could not open, and neither could the Play Store.",
            "Shazam ließ sich nicht öffnen, der Play Store auch nicht.",
            "Shazam kon niet openen, de Play Store ook niet.",
            "Shazam no pudo abrirse, ni tampoco Play Store.",
            "Shazam non si è aperto, e nemmeno il Play Store.");
        Add("L_TransferOpen",
            "Passer à une autre enceinte",
            "Move to another speaker",
            "Auf einen anderen Lautsprecher wechseln",
            "Naar een andere speaker verplaatsen",
            "Pasar a otro altavoz",
            "Passa a un altro diffusore");
        Add("L_TransferQuestion",
            "« {0} » continue sur quelle enceinte ? Celle-ci se met ensuite en veille.",
            "Which speaker carries on with \"{0}\"? This one then goes to standby.",
            "Auf welchem Lautsprecher geht „{0}“ weiter? Dieser geht danach in Standby.",
            "Op welke speaker gaat \"{0}\" verder? Deze gaat daarna in stand-by.",
            "¿En qué altavoz continúa «{0}»? Este pasa luego a reposo.",
            "Su quale diffusore continua «{0}»? Questo va poi in standby.");
        Add("S_TransferDone",
            "La musique est passée sur {0} ; {1} est en veille.",
            "The music moved to {0}; {1} is on standby.",
            "Die Musik ist auf {0} gewechselt; {1} ist im Standby.",
            "De muziek is naar {0} verplaatst; {1} staat in stand-by.",
            "La música pasó a {0}; {1} está en reposo.",
            "La musica è passata su {0}; {1} è in standby.");
        Add("S_TransferDoneSourceOn",
            "La musique joue sur {0}, mais {1} n'a pas voulu se mettre en veille.",
            "The music plays on {0}, but {1} would not go to standby.",
            "Die Musik spielt auf {0}, aber {1} wollte nicht in Standby gehen.",
            "De muziek speelt op {0}, maar {1} wilde niet in stand-by.",
            "La música suena en {0}, pero {1} no quiso pasar a reposo.",
            "La musica suona su {0}, ma {1} non è andato in standby.");
        Add("S_TransferNoOther",
            "Aucune autre enceinte avec l'agent STR n'est connue.",
            "No other speaker with the STR agent is known.",
            "Kein anderer Lautsprecher mit dem STR-Agenten ist bekannt.",
            "Geen andere speaker met de STR-agent bekend.",
            "No se conoce ningún otro altavoz con el agente STR.",
            "Nessun altro diffusore con l'agente STR è conosciuto.");
        Add("S_TransferNeedsAgent",
            "Passer la musique d'une enceinte à l'autre demande l'agent STR sur les deux.",
            "Moving the music between speakers needs the STR agent on both.",
            "Musik zwischen Lautsprechern zu verschieben erfordert den STR-Agenten auf beiden.",
            "Muziek tussen speakers verplaatsen vraagt de STR-agent op beide.",
            "Pasar la música de un altavoz a otro requiere el agente STR en ambos.",
            "Spostare la musica da un diffusore all'altro richiede l'agente STR su entrambi.");
        Add("S_TransferNothing",
            "{0} ne joue rien : rien à faire passer.",
            "{0} is not playing anything: nothing to move.",
            "{0} spielt nichts: nichts zu verschieben.",
            "{0} speelt niets: niets om te verplaatsen.",
            "{0} no reproduce nada: nada que pasar.",
            "{0} non riproduce nulla: niente da spostare.");
        Add("S_TransferGrouped",
            "Cette enceinte dirige un groupe : défais-le d'abord, sinon les autres perdraient la musique.",
            "This speaker leads a group: undo it first, or the others would lose the music.",
            "Dieser Lautsprecher führt eine Gruppe: Löse sie zuerst auf, sonst verlieren die anderen die Musik.",
            "Deze speaker leidt een groep: hef die eerst op, anders verliezen de andere de muziek.",
            "Este altavoz dirige un grupo: deshazlo primero, o los demás perderían la música.",
            "Questo diffusore guida un gruppo: scioglilo prima, altrimenti gli altri perderebbero la musica.");
        Add("S_TransferFailed",
            "{0} n'a pas pu reprendre la musique ; rien n'a changé.",
            "{0} could not pick up the music; nothing changed.",
            "{0} konnte die Musik nicht übernehmen; nichts hat sich geändert.",
            "{0} kon de muziek niet overnemen; er is niets veranderd.",
            "{0} no pudo retomar la música; nada ha cambiado.",
            "{0} non è riuscito a riprendere la musica; non è cambiato nulla.");
        Add("S_TransferNotMovable",
            "Ce qui joue ne peut pas passer à une autre enceinte (Bluetooth, AUX, télévision, Spotify ou Deezer depuis leur application, touche Spotify). Utilise plutôt un groupe.",
            "What is playing cannot move to another speaker (Bluetooth, AUX, TV, Spotify or Deezer from their app, a Spotify key). Use a group instead.",
            "Was gerade spielt, kann nicht auf einen anderen Lautsprecher wechseln (Bluetooth, AUX, Fernseher, Spotify oder Deezer aus ihrer App, eine Spotify-Taste). Nutze stattdessen eine Gruppe.",
            "Wat er speelt kan niet naar een andere speaker (bluetooth, AUX, tv, Spotify of Deezer vanuit hun app, een Spotify-toets). Gebruik liever een groep.",
            "Lo que suena no puede pasar a otro altavoz (Bluetooth, AUX, televisión, Spotify o Deezer desde su aplicación, una tecla Spotify). Usa mejor un grupo.",
            "Ciò che suona non può passare a un altro diffusore (Bluetooth, AUX, TV, Spotify o Deezer dalla loro app, un tasto Spotify). Usa piuttosto un gruppo.");
        Add("L_PhoneTitle",
            "Contrôle depuis le téléphone",
            "Control from the phone",
            "Steuerung vom Telefon",
            "Bediening vanaf de telefoon",
            "Control desde el teléfono",
            "Controllo dal telefono");
        Add("L_PhoneVolumeKeys",
            "Les touches de volume du téléphone règlent l'enceinte quand l'application est ouverte (sauf si le téléphone joue lui-même du son, ou pendant un appel)",
            "The phone's volume keys set the speaker while the app is open (unless the phone plays sound itself, or during a call)",
            "Die Lautstärketasten des Telefons regeln den Lautsprecher, solange die App offen ist (außer wenn das Telefon selbst Ton abspielt oder während eines Anrufs)",
            "De volumeknoppen van de telefoon regelen de speaker zolang de app open is (behalve als de telefoon zelf geluid speelt, of tijdens een gesprek)",
            "Las teclas de volumen del teléfono ajustan el altavoz mientras la aplicación está abierta (salvo si el teléfono reproduce sonido él mismo, o durante una llamada)",
            "I tasti del volume del telefono regolano il diffusore quando l'app è aperta (tranne se il telefono riproduce audio da sé, o durante una chiamata)");
        Add("L_PhoneNotification",
            "Notification de lecture : quand tu quittes l'application pendant que l'enceinte joue, ce qui joue s'affiche avec précédent, lecture/pause et suivant, aussi sur l'écran verrouillé ; les touches de volume règlent alors l'enceinte, écran éteint compris",
            "Playback notification: when you leave the app while the speaker plays, what is playing shows with previous, play/pause and next, also on the lock screen; the volume keys then set the speaker, screen off included",
            "Wiedergabe-Benachrichtigung: Wenn du die App verlässt, während der Lautsprecher spielt, wird das Gespielte mit Zurück, Wiedergabe/Pause und Weiter angezeigt, auch auf dem Sperrbildschirm; die Lautstärketasten regeln dann den Lautsprecher, auch bei ausgeschaltetem Bildschirm",
            "Afspeelmelding: als je de app verlaat terwijl de speaker speelt, verschijnt wat er speelt met vorige, afspelen/pauzeren en volgende, ook op het vergrendelscherm; de volumeknoppen regelen dan de speaker, ook met het scherm uit",
            "Notificación de reproducción: cuando sales de la aplicación mientras el altavoz suena, lo que suena aparece con anterior, reproducir/pausa y siguiente, también en la pantalla de bloqueo; las teclas de volumen ajustan entonces el altavoz, incluso con la pantalla apagada",
            "Notifica di riproduzione: quando esci dall'app mentre il diffusore suona, ciò che suona appare con precedente, riproduci/pausa e successivo, anche sulla schermata di blocco; i tasti del volume regolano allora il diffusore, anche a schermo spento");
        Add("L_PhoneWidgetNote",
            "Widget : appui long sur l'écran d'accueil → Widgets → SoundReborn Remote. Il montre l'enceinte pilotée, ce qu'elle joue, ses touches 1 à 6 et le volume.",
            "Widget: long press on the home screen → Widgets → SoundReborn Remote. It shows the controlled speaker, what it plays, its keys 1 to 6 and the volume.",
            "Widget: Startbildschirm lange drücken → Widgets → SoundReborn Remote. Es zeigt den gesteuerten Lautsprecher, was er spielt, seine Tasten 1 bis 6 und die Lautstärke.",
            "Widget: lang drukken op het startscherm → Widgets → SoundReborn Remote. Het toont de bediende speaker, wat hij speelt, zijn toetsen 1 tot 6 en het volume.",
            "Widget: mantén pulsada la pantalla de inicio → Widgets → SoundReborn Remote. Muestra el altavoz controlado, lo que reproduce, sus teclas 1 a 6 y el volumen.",
            "Widget: tieni premuto sulla schermata Home → Widget → SoundReborn Remote. Mostra il diffusore controllato, ciò che riproduce, i suoi tasti da 1 a 6 e il volume.");
        Add("L_PlaybackChannel",
            "Lecture sur l'enceinte",
            "Playback on the speaker",
            "Wiedergabe auf dem Lautsprecher",
            "Afspelen op de speaker",
            "Reproducción en el altavoz",
            "Riproduzione sul diffusore");
        Add("L_PlaybackPrevious",
            "Précédent",
            "Previous",
            "Zurück",
            "Vorige",
            "Anterior",
            "Precedente");
        Add("L_PlaybackPlay",
            "Lecture",
            "Play",
            "Wiedergabe",
            "Afspelen",
            "Reproducir",
            "Riproduci");
        Add("L_PlaybackPause",
            "Pause",
            "Pause",
            "Pause",
            "Pauzeren",
            "Pausa",
            "Pausa");
        Add("L_PlaybackNext",
            "Suivant",
            "Next",
            "Weiter",
            "Volgende",
            "Siguiente",
            "Successivo");
        Add("L_PlaybackClose",
            "Fermer",
            "Close",
            "Schließen",
            "Sluiten",
            "Cerrar",
            "Chiudi");
        Add("L_WidgetNoSpeaker",
            "Touche ici pour choisir une enceinte",
            "Tap here to choose a speaker",
            "Hier tippen, um einen Lautsprecher zu wählen",
            "Tik hier om een speaker te kiezen",
            "Toca aquí para elegir un altavoz",
            "Tocca qui per scegliere un diffusore");
        Add("L_WidgetVolumeDown",
            "Volume moins",
            "Volume down",
            "Leiser",
            "Volume lager",
            "Bajar volumen",
            "Abbassa il volume");
        Add("L_WidgetVolumeUp",
            "Volume plus",
            "Volume up",
            "Lauter",
            "Volume hoger",
            "Subir volumen",
            "Alza il volume");
        Add("L_AlarmFadeIn",
            "Monter le son progressivement (démarre doucement, atteint le volume en une minute)",
            "Fade in (starts quietly, reaches the volume in one minute)",
            "Langsam lauter werden (beginnt leise, erreicht die Lautstärke in einer Minute)",
            "Geleidelijk luider (begint zacht, bereikt het volume in één minuut)",
            "Subir el volumen poco a poco (empieza bajo y llega al volumen en un minuto)",
            "Alzare il volume gradualmente (parte piano e raggiunge il volume in un minuto)");
        Add("L_SkipTitle",
            "Jours sans réveil",
            "Days without alarms",
            "Tage ohne Wecker",
            "Dagen zonder wekker",
            "Días sin alarma",
            "Giorni senza sveglia");
        Add("L_SkipNote",
            "Aucun réveil de cette enceinte ne sonne ces jours-là : congés, jours fériés, vacances.",
            "No alarm of this speaker rings on these days: days off, public holidays, vacations.",
            "An diesen Tagen klingelt kein Wecker dieses Lautsprechers: freie Tage, Feiertage, Urlaub.",
            "Op deze dagen gaat geen wekker van deze speaker af: vrije dagen, feestdagen, vakantie.",
            "Ninguna alarma de este altavoz suena esos días: días libres, festivos, vacaciones.",
            "In questi giorni nessuna sveglia di questo diffusore suona: giorni liberi, festivi, vacanze.");
        Add("L_SkipNone",
            "Aucun jour pour l'instant.",
            "No days yet.",
            "Noch keine Tage.",
            "Nog geen dagen.",
            "Ningún día por ahora.",
            "Nessun giorno per ora.");
        Add("L_SkipRemove",
            "Retirer ces jours",
            "Remove these days",
            "Diese Tage entfernen",
            "Deze dagen verwijderen",
            "Quitar estos días",
            "Togli questi giorni");
        Add("L_SkipCount",
            "{0} jour(s) sur {1} au plus",
            "{0} day(s) of {1} at most",
            "{0} Tag(e) von höchstens {1}",
            "{0} dag(en) van maximaal {1}",
            "{0} día(s) de {1} como máximo",
            "{0} giorno/i su {1} al massimo");
        Add("L_SkipHolidays",
            "Jours fériés du pays",
            "Public holidays of the country",
            "Feiertage des Landes",
            "Feestdagen van het land",
            "Festivos del país",
            "Festività del paese");
        Add("L_SkipCountry",
            "Pays",
            "Country",
            "Land",
            "Land",
            "País",
            "Paese");
        Add("L_SkipHolidaysNote",
            "Les jours fériés nationaux des douze prochains mois, ajoutés et tenus à jour par l'application à chaque ouverture des réveils. Un jour retiré de la liste n'est pas remis.",
            "The national public holidays of the next twelve months, added and kept up to date by the app each time the alarms open. A day removed from the list is not put back.",
            "Die landesweiten Feiertage der nächsten zwölf Monate, von der App hinzugefügt und bei jedem Öffnen der Wecker aktuell gehalten. Ein aus der Liste entfernter Tag kommt nicht zurück.",
            "De landelijke feestdagen van de komende twaalf maanden, door de app toegevoegd en bij elke opening van de wekkers bijgewerkt. Een dag die je uit de lijst haalt, komt niet terug.",
            "Los festivos nacionales de los próximos doce meses, añadidos y actualizados por la aplicación cada vez que se abren las alarmas. Un día quitado de la lista no vuelve.",
            "Le festività nazionali dei prossimi dodici mesi, aggiunte e aggiornate dall'app a ogni apertura delle sveglie. Un giorno tolto dalla lista non torna.");
        Add("L_SkipAddTitle",
            "Ajouter une date ou une période",
            "Add a date or a period",
            "Datum oder Zeitraum hinzufügen",
            "Een datum of periode toevoegen",
            "Añadir una fecha o un periodo",
            "Aggiungi una data o un periodo");
        Add("L_SkipFrom",
            "Du",
            "From",
            "Vom",
            "Van",
            "Del",
            "Dal");
        Add("L_SkipTo",
            "Au",
            "To",
            "Bis",
            "Tot",
            "Al",
            "Al");
        Add("L_SkipWeekdays",
            "Seulement ces jours de la semaine",
            "Only these days of the week",
            "Nur diese Wochentage",
            "Alleen deze dagen van de week",
            "Solo estos días de la semana",
            "Solo questi giorni della settimana");
        Add("L_SkipAdd",
            "Ajouter",
            "Add",
            "Hinzufügen",
            "Toevoegen",
            "Añadir",
            "Aggiungi");
        Add("L_SkipHoliday",
            "jour férié",
            "public holiday",
            "Feiertag",
            "feestdag",
            "festivo",
            "festività");
        Add("L_SkipDays",
            "{0} jours",
            "{0} days",
            "{0} Tage",
            "{0} dagen",
            "{0} días",
            "{0} giorni");
        Add("L_SkipPreviewRange",
            "{0} → {1} : {2} jour(s)",
            "{0} → {1}: {2} day(s)",
            "{0} → {1}: {2} Tag(e)",
            "{0} → {1}: {2} dag(en)",
            "{0} → {1}: {2} día(s)",
            "{0} → {1}: {2} giorno/i");
        Add("S_SkipPast",
            "Ces dates sont déjà passées.",
            "These dates are already past.",
            "Diese Tage sind schon vorbei.",
            "Deze dagen zijn al voorbij.",
            "Esas fechas ya pasaron.",
            "Queste date sono già passate.");
        Add("S_SkipNoDay",
            "Aucun jour coché dans cette période.",
            "No ticked day in this period.",
            "In diesem Zeitraum ist kein Tag angehakt.",
            "Geen aangevinkte dag in deze periode.",
            "Ningún día marcado en ese periodo.",
            "Nessun giorno spuntato in questo periodo.");
        Add("S_SkipAdded",
            "{0} jour(s) sans réveil ajouté(s).",
            "{0} day(s) without alarms added.",
            "{0} Tag(e) ohne Wecker hinzugefügt.",
            "{0} dag(en) zonder wekker toegevoegd.",
            "{0} día(s) sin alarma añadido(s).",
            "{0} giorno/i senza sveglia aggiunto/i.");
        Add("S_SkipRemoved",
            "Retiré : {0}.",
            "Removed: {0}.",
            "Entfernt: {0}.",
            "Verwijderd: {0}.",
            "Quitado: {0}.",
            "Tolto: {0}.");
        Add("S_SkipHolidaysOn",
            "Jours fériés ajoutés : {0}.",
            "Public holidays added: {0}.",
            "Feiertage hinzugefügt: {0}.",
            "Feestdagen toegevoegd: {0}.",
            "Festivos añadidos: {0}.",
            "Festività aggiunte: {0}.");
        Add("S_SkipHolidaysRenewed",
            "Jours fériés mis à jour : {0}.",
            "Public holidays updated: {0}.",
            "Feiertage aktualisiert: {0}.",
            "Feestdagen bijgewerkt: {0}.",
            "Festivos actualizados: {0}.",
            "Festività aggiornate: {0}.");
        Add("S_SkipHolidaysOff",
            "Jours fériés retirés.",
            "Public holidays removed.",
            "Feiertage entfernt.",
            "Feestdagen verwijderd.",
            "Festivos quitados.",
            "Festività tolte.");
        Add("S_SkipTooMany",
            "Trop de jours : l'enceinte en garde {0} au plus. Retire d'abord des jours de la liste.",
            "Too many days: the speaker keeps {0} at most. Remove days from the list first.",
            "Zu viele Tage: Der Lautsprecher speichert höchstens {0}. Entferne zuerst Tage aus der Liste.",
            "Te veel dagen: de speaker bewaart er maximaal {0}. Haal eerst dagen uit de lijst.",
            "Demasiados días: el altavoz guarda {0} como máximo. Quita primero días de la lista.",
            "Troppi giorni: il diffusore ne conserva al massimo {0}. Togli prima dei giorni dalla lista.");
        Add("L_RepeatFolder",
            "Répéter (aucun, le dossier, le morceau)",
            "Repeat (off, the folder, the track)",
            "Wiederholen (aus, der Ordner, das Stück)",
            "Herhalen (uit, de map, het nummer)",
            "Repetir (no, la carpeta, la pista)",
            "Ripeti (no, la cartella, il brano)");
        Add("S_QueueModeFailed",
            "L'agent n'a pas pris le réglage. Réessaie dans un instant.",
            "The agent did not take the setting. Try again in a moment.",
            "Der Agent hat die Einstellung nicht übernommen. Versuche es gleich noch einmal.",
            "De agent nam de instelling niet over. Probeer het zo opnieuw.",
            "El agente no aceptó el ajuste. Inténtalo de nuevo en un momento.",
            "L'agente non ha accettato l'impostazione. Riprova tra un attimo.");
        Add("L_SeekBar",
            "Position dans le morceau : faire glisser pour avancer ou reculer",
            "Position in the track: slide to move forward or back",
            "Position im Stück: zum Vor- oder Zurückspulen schieben",
            "Positie in het nummer: schuif om vooruit of terug te gaan",
            "Posición en la pista: desliza para avanzar o retroceder",
            "Posizione nel brano: trascina per andare avanti o indietro");
        Add("S_SeekNotPlaying",
            "La lecture ne se déplace que pendant que le morceau joue, pas en pause.",
            "The position can only be moved while the track plays, not while paused.",
            "Die Position lässt sich nur verschieben, während das Stück spielt, nicht in der Pause.",
            "De positie is alleen te verplaatsen terwijl het nummer speelt, niet tijdens een pauze.",
            "La posición solo se mueve mientras suena la pista, no en pausa.",
            "La posizione si sposta solo mentre il brano suona, non in pausa.");
        Add("S_SeekNotPossible",
            "Ce morceau ne permet pas de déplacer la lecture.",
            "This track's position cannot be moved.",
            "Bei diesem Stück lässt sich die Position nicht verschieben.",
            "Bij dit nummer is de positie niet te verplaatsen.",
            "En esta pista no se puede mover la posición.",
            "In questo brano la posizione non si può spostare.");
        Add("S_SeekRefused",
            "L'enceinte n'a pas déplacé la lecture. Réessaie dans un instant.",
            "The speaker did not move the position. Try again in a moment.",
            "Der Lautsprecher hat die Position nicht verschoben. Versuche es gleich noch einmal.",
            "De speaker verplaatste de positie niet. Probeer het zo opnieuw.",
            "El altavoz no movió la posición. Inténtalo de nuevo en un momento.",
            "Il diffusore non ha spostato la posizione. Riprova tra un attimo.");
        Add("L_LikedAccount",
            "Le titre va dans les Titres likés du compte Spotify de l'enceinte.",
            "The song goes to the Liked Songs of the speaker's Spotify account.",
            "Der Titel landet in den Lieblingssongs des Spotify-Kontos des Lautsprechers.",
            "Het nummer gaat naar de Gelikete nummers van het Spotify-account van de speaker.",
            "La canción va a las canciones que te gustan de la cuenta de Spotify del altavoz.",
            "Il brano va nei Brani che ti piacciono dell'account Spotify del diffusore.");
        Add("S_LikedSaved",
            "Ajouté aux Titres likés : {0}.",
            "Added to Liked Songs: {0}.",
            "Zu den Lieblingssongs hinzugefügt: {0}.",
            "Toegevoegd aan Gelikete nummers: {0}.",
            "Añadida a Tus me gusta: {0}.",
            "Aggiunto ai Brani che ti piacciono: {0}.");
        Add("S_LikedRemoved",
            "Retiré des Titres likés : {0}.",
            "Removed from Liked Songs: {0}.",
            "Aus den Lieblingssongs entfernt: {0}.",
            "Verwijderd uit Gelikete nummers: {0}.",
            "Quitada de Tus me gusta: {0}.",
            "Rimosso dai Brani che ti piacciono: {0}.");
        Add("S_LikedNotPlaying",
            "Spotify ne joue plus sur cette enceinte.",
            "Spotify is no longer playing on this speaker.",
            "Spotify spielt auf diesem Lautsprecher nicht mehr.",
            "Spotify speelt niet meer op deze speaker.",
            "Spotify ya no suena en este altavoz.",
            "Spotify non è più in riproduzione su questo diffusore.");
        Add("S_LikedNoTrack",
            "Aucun titre Spotify en cours.",
            "No Spotify song is playing.",
            "Es läuft kein Spotify-Titel.",
            "Er speelt geen Spotify-nummer.",
            "No suena ninguna canción de Spotify.",
            "Nessun brano Spotify in riproduzione.");
        Add("S_LikedNotSong",
            "Ce qui joue n'est pas un morceau (podcast, publicité…).",
            "What is playing is not a song (podcast, ad…).",
            "Was läuft, ist kein Song (Podcast, Werbung…).",
            "Wat er speelt is geen nummer (podcast, advertentie…).",
            "Lo que suena no es una canción (pódcast, anuncio…).",
            "Ciò che è in riproduzione non è un brano (podcast, pubblicità…).");
        Add("S_LikedNoEngine",
            "Cette enceinte n'a pas le moteur Spotify de STR.",
            "This speaker does not have STR's Spotify engine.",
            "Dieser Lautsprecher hat die Spotify-Engine von STR nicht.",
            "Deze speaker heeft de Spotify-engine van STR niet.",
            "Este altavoz no tiene el motor de Spotify de STR.",
            "Questo diffusore non ha il motore Spotify di STR.");
        Add("S_LikedEngineOld",
            "Le moteur Spotify de l'enceinte est trop ancien : mets STR à jour.",
            "The speaker's Spotify engine is too old: update STR.",
            "Die Spotify-Engine des Lautsprechers ist zu alt: Aktualisiere STR.",
            "De Spotify-engine van de speaker is te oud: werk STR bij.",
            "El motor de Spotify del altavoz es demasiado antiguo: actualiza STR.",
            "Il motore Spotify del diffusore è troppo vecchio: aggiorna STR.");
        Add("S_LikedNoSession",
            "Le moteur Spotify de l'enceinte n'est connecté à aucun compte.",
            "The speaker's Spotify engine is not logged in to any account.",
            "Die Spotify-Engine des Lautsprechers ist bei keinem Konto angemeldet.",
            "De Spotify-engine van de speaker is bij geen enkel account aangemeld.",
            "El motor de Spotify del altavoz no ha iniciado sesión en ninguna cuenta.",
            "Il motore Spotify del diffusore non è collegato a nessun account.");
        Add("S_LikedRefusedBySpotify",
            "Spotify a refusé la demande.",
            "Spotify refused the request.",
            "Spotify hat die Anfrage abgelehnt.",
            "Spotify weigerde het verzoek.",
            "Spotify rechazó la solicitud.",
            "Spotify ha rifiutato la richiesta.");
        Add("S_LikedRateLimited",
            "Trop de demandes à Spotify : réessaie dans un instant.",
            "Too many requests to Spotify: try again in a moment.",
            "Zu viele Anfragen an Spotify: Versuche es gleich noch einmal.",
            "Te veel verzoeken aan Spotify: probeer het zo opnieuw.",
            "Demasiadas solicitudes a Spotify: vuelve a intentarlo en un momento.",
            "Troppe richieste a Spotify: riprova tra un momento.");
        Add("S_LikedTimeout",
            "Spotify n'a pas répondu à temps.",
            "Spotify did not answer in time.",
            "Spotify hat nicht rechtzeitig geantwortet.",
            "Spotify antwoordde niet op tijd.",
            "Spotify no respondió a tiempo.",
            "Spotify non ha risposto in tempo.");
        Add("S_LikedFailed",
            "Échec ({0}).",
            "Failed ({0}).",
            "Fehlgeschlagen ({0}).",
            "Mislukt ({0}).",
            "Error ({0}).",
            "Non riuscito ({0}).");
        Add("S_LikedUnreachable",
            "L'enceinte ne répond pas.",
            "The speaker does not answer.",
            "Der Lautsprecher antwortet nicht.",
            "De speaker antwoordt niet.",
            "El altavoz no responde.",
            "Il diffusore non risponde.");
        Add("L_JoinPlaying",
            "{0} joue « {1} ».",
            "{0} is playing “{1}”.",
            "{0} spielt „{1}“.",
            "{0} speelt “{1}”.",
            "{0} está reproduciendo «{1}».",
            "{0} sta riproducendo “{1}”.");
        Add("L_JoinPaused",
            "{0} est en pause sur « {1} ».",
            "{0} is paused on “{1}”.",
            "{0} ist bei „{1}“ pausiert.",
            "{0} staat gepauzeerd op “{1}”.",
            "{0} está en pausa en «{1}».",
            "{0} è in pausa su “{1}”.");
        Add("L_JoinThenPlays",
            "L'ajouter au groupe arrête cette écoute pour jouer « {0} ».",
            "Adding it to the group stops that to play “{0}”.",
            "Beim Hinzufügen zur Gruppe endet das, und „{0}“ läuft.",
            "Toevoegen aan de groep stopt dat om “{0}” te spelen.",
            "Añadirlo al grupo detiene eso para reproducir «{0}».",
            "Aggiungerlo al gruppo interrompe questo ascolto per riprodurre “{0}”.");
        Add("L_JoinThenStops",
            "L'ajouter au groupe arrête cette écoute.",
            "Adding it to the group stops that.",
            "Beim Hinzufügen zur Gruppe endet das.",
            "Toevoegen aan de groep stopt dat.",
            "Añadirlo al grupo detiene eso.",
            "Aggiungerlo al gruppo interrompe questo ascolto.");
        Add("L_JoinGo",
            "Ajouter",
            "Add",
            "Hinzufügen",
            "Toevoegen",
            "Añadir",
            "Aggiungi");
        Add("S_RecSizeLimit",
            "Enregistrement arrêté : le flux arrive anormalement vite et remplirait le téléphone. {0} gardées.",
            "Recording stopped: the stream arrives abnormally fast and would fill the phone. {0} kept.",
            "Aufnahme gestoppt: Der Stream kommt ungewöhnlich schnell und würde das Telefon füllen. {0} behalten.",
            "Opname gestopt: de stream komt abnormaal snel binnen en zou de telefoon vullen. {0} bewaard.",
            "Grabación detenida: el flujo llega anormalmente rápido y llenaría el teléfono. Se conservan {0}.",
            "Registrazione fermata: il flusso arriva in modo anomalo e riempirebbe il telefono. {0} conservati.");
        Add("S_RecOffline",
            "Enceinte injoignable : l'enregistrement n'est pas possible pour l'instant. Tes enregistrements restent disponibles.",
            "Speaker unreachable: recording is not possible for now. Your recordings stay available.",
            "Lautsprecher nicht erreichbar: Aufnehmen ist im Moment nicht möglich. Deine Aufnahmen bleiben verfügbar.",
            "Speaker onbereikbaar: opnemen is nu niet mogelijk. Je opnames blijven beschikbaar.",
            "Altavoz inaccesible: por ahora no se puede grabar. Tus grabaciones siguen disponibles.",
            "Diffusore irraggiungibile: per ora non è possibile registrare. Le tue registrazioni restano disponibili.");
        Add("S_RecNoSpeaker",
            "Aucune enceinte connectée : l'enregistrement n'est pas possible. Tes enregistrements restent disponibles.",
            "No speaker connected: recording is not possible. Your recordings stay available.",
            "Kein Lautsprecher verbunden: Aufnehmen ist nicht möglich. Deine Aufnahmen bleiben verfügbar.",
            "Geen speaker verbonden: opnemen is niet mogelijk. Je opnames blijven beschikbaar.",
            "Ningún altavoz conectado: no se puede grabar. Tus grabaciones siguen disponibles.",
            "Nessun diffusore collegato: non è possibile registrare. Le tue registrazioni restano disponibili.");
        Add("S_RecNotPlaying",
            "Aucune radio internet en cours.",
            "No internet radio playing.",
            "Es läuft kein Internetradio.",
            "Er speelt geen internetradio.",
            "No se está reproduciendo ninguna radio por internet.",
            "Nessuna radio internet in riproduzione.");
        Add("S_RecNotRadio",
            "{0} : enregistrement impossible.",
            "{0}: recording not possible.",
            "{0}: Aufnahme nicht möglich.",
            "{0}: opnemen niet mogelijk.",
            "{0}: no se puede grabar.",
            "{0}: registrazione non possibile.");
        Add("S_RecNoUrl",
            "Le flux de cette station n'est pas accessible.",
            "This station's stream is not reachable.",
            "Der Stream dieses Senders ist nicht erreichbar.",
            "De stream van deze zender is niet bereikbaar.",
            "El flujo de esta emisora no está accesible.",
            "Il flusso di questa stazione non è raggiungibile.");
        Add("S_RecHls",
            "Flux HLS non pris en charge.",
            "HLS streams are not supported.",
            "HLS-Streams werden nicht unterstützt.",
            "HLS-streams worden niet ondersteund.",
            "Los flujos HLS no son compatibles.",
            "I flussi HLS non sono supportati.");
        Add("S_RecNotAudio",
            "Ce flux n'est pas un fichier audio.",
            "This stream is not audio.",
            "Dieser Stream ist kein Audio.",
            "Deze stream is geen audio.",
            "Este flujo no es audio.",
            "Questo flusso non è audio.");
        Add("S_RecFull",
            "10 enregistrements : supprime-en un pour en faire un nouveau.",
            "10 recordings: delete one to make a new one.",
            "10 Aufnahmen: Lösche eine, um eine neue zu machen.",
            "10 opnames: verwijder er een om een nieuwe te maken.",
            "10 grabaciones: elimina una para hacer otra.",
            "10 registrazioni: eliminane una per farne una nuova.");
        Add("S_RecNetworkDetail",
            "Impossible d'ouvrir le flux ({0}).",
            "Could not open the stream ({0}).",
            "Der Stream ließ sich nicht öffnen ({0}).",
            "De stream kon niet worden geopend ({0}).",
            "No se pudo abrir el flujo ({0}).",
            "Impossibile aprire il flusso ({0}).");
        Add("S_RecNetwork",
            "Impossible d'ouvrir le flux.",
            "Could not open the stream.",
            "Der Stream konnte nicht geöffnet werden.",
            "De stream kon niet worden geopend.",
            "No se pudo abrir el flujo.",
            "Impossibile aprire il flusso.");
        Add("S_RecBusy",
            "Un enregistrement est déjà en cours.",
            "A recording is already in progress.",
            "Es läuft bereits eine Aufnahme.",
            "Er loopt al een opname.",
            "Ya hay una grabación en curso.",
            "È già in corso una registrazione.");
        Add("S_RecSaved",
            "Enregistré : {0}.",
            "Recorded: {0}.",
            "Aufgenommen: {0}.",
            "Opgenomen: {0}.",
            "Grabado: {0}.",
            "Registrato: {0}.");
        Add("S_RecSavedMax",
            "Enregistré : 5 min (maximum atteint).",
            "Recorded: 5 min (maximum reached).",
            "Aufgenommen: 5 Min. (Maximum erreicht).",
            "Opgenomen: 5 min (maximum bereikt).",
            "Grabado: 5 min (máximo alcanzado).",
            "Registrato: 5 min (massimo raggiunto).");
        Add("S_RecInterrupted",
            "Enregistrement interrompu (réseau) – {0} gardées.",
            "Recording interrupted (network) – {0} kept.",
            "Aufnahme unterbrochen (Netzwerk) – {0} behalten.",
            "Opname onderbroken (netwerk) – {0} bewaard.",
            "Grabación interrumpida (red): se conservan {0}.",
            "Registrazione interrotta (rete) – {0} conservati.");
        Add("S_RecTooShort",
            "Enregistrement trop court, il n'a pas été gardé.",
            "Recording too short, it was not kept.",
            "Aufnahme zu kurz, sie wurde nicht behalten.",
            "Opname te kort, ze is niet bewaard.",
            "Grabación demasiado corta, no se ha conservado.",
            "Registrazione troppo breve, non è stata conservata.");
        Add("S_RecDeleted",
            "Enregistrement supprimé.",
            "Recording deleted.",
            "Aufnahme gelöscht.",
            "Opname verwijderd.",
            "Grabación eliminada.",
            "Registrazione eliminata.");

        Add("L_Recent", "ÉCOUTÉ RÉCEMMENT", "RECENTLY PLAYED", "ZULETZT GEHÖRT", "ONLANGS AFGESPEELD", "ESCUCHADO RECIENTEMENTE", "ASCOLTATI DI RECENTE");
        Add("L_NoRecent",
            "Rien dans l'historique de l'agent.",
            "Nothing in the agent's history.",
            "Nichts im Verlauf des Agenten.",
            "Niets in de geschiedenis van de agent.",
            "Nada en el historial del agente.",
            "Nulla nella cronologia dell'agente.");

        // ---------------------------------------------------------- Page Multi-pièces
        Add("L_Master", "ENCEINTE MAÎTRE", "MASTER SPEAKER", "HAUPTLAUTSPRECHER", "HOOFDSPEAKER", "ALTAVOZ PRINCIPAL", "DIFFUSORE PRINCIPALE");
        Add("L_MasterNote",
            "C'est elle qui diffuse le flux ; les autres le suivent. Change d'enceinte active pour changer de maître.",
            "It broadcasts the stream; the others follow it. Switch the active speaker to change the master.",
            "Er sendet den Stream; die anderen folgen ihm. Wechsle den aktiven Lautsprecher, um den Hauptlautsprecher zu ändern.",
            "Deze speaker zendt de stream uit; de andere volgen. Wissel van actieve speaker om de hoofdspeaker te wijzigen.",
            "Es el que difunde el flujo; los demás lo siguen. Cambia de altavoz activo para cambiar de principal.",
            "Trasmette il flusso; gli altri lo seguono. Cambia il diffusore attivo per cambiare il principale.");
        Add("L_NotMasterNote",
            "L'enceinte pilotée suit ce groupe, elle ne le diffuse pas. Les commandes de groupe s'adressent au maître ci-dessus.",
            "The controlled speaker follows this group, it does not broadcast it. Group commands are addressed to the master above.",
            "Der gesteuerte Lautsprecher folgt dieser Gruppe, er sendet sie nicht. Gruppenbefehle gehen an den Master oben.",
            "De bediende speaker volgt deze groep, hij zendt ze niet uit. Groepsopdrachten gaan naar de master hierboven.",
            "El altavoz controlado sigue este grupo, no lo emite. Los mandos de grupo se dirigen al maestro de arriba.",
            "Il diffusore controllato segue questo gruppo, non lo trasmette. I comandi del gruppo vanno al principale qui sopra.");
        Add("L_SpeakersToGroup", "ENCEINTES À GROUPER", "SPEAKERS TO GROUP", "ZU GRUPPIERENDE LAUTSPRECHER", "SPEAKERS OM TE GROEPEREN", "ALTAVOCES A AGRUPAR", "DIFFUSORI DA RAGGRUPPARE");
        Add("L_NoOtherSpeakers",
            "Aucune autre enceinte connue. Lance un balayage dans Réglages.",
            "No other speaker known. Run a scan in Settings.",
            "Kein weiterer Lautsprecher bekannt. Starte einen Suchlauf unter Einstellungen.",
            "Geen andere speaker bekend. Start een scan bij Instellingen.",
            "No se conoce ningún otro altavoz. Lanza un escaneo en Ajustes.",
            "Nessun altro diffusore conosciuto. Avvia una ricerca nelle Impostazioni.");
        Add("L_PermanentGroup",
            "Groupe permanent (reformé à la prochaine lecture)",
            "Permanent group (re-formed on the next play)",
            "Dauerhafte Gruppe (wird bei der nächsten Wiedergabe neu gebildet)",
            "Permanente groep (wordt bij de volgende weergave hersteld)",
            "Grupo permanente (se recrea en la próxima reproducción)",
            "Gruppo permanente (ricomposto alla prossima riproduzione)");
        Add("L_FormGroup", "Grouper", "Group", "Gruppieren", "Groeperen", "Agrupar", "Raggruppa");
        Add("L_Dissolve", "Dissoudre", "Dissolve", "Auflösen", "Ontbinden", "Disolver", "Sciogli");
        Add("L_GroupVolume", "VOLUME DU GROUPE", "GROUP VOLUME", "GRUPPENLAUTSTÄRKE", "GROEPSVOLUME", "VOLUMEN DEL GRUPO", "VOLUME DEL GRUPPO");
        Add("L_ApplyToGroup", "Appliquer à tout le groupe", "Apply to the whole group", "Auf die ganze Gruppe anwenden", "Op de hele groep toepassen", "Aplicar a todo el grupo", "Applica a tutto il gruppo");
        Add("L_NoActiveGroup", "Pas de groupe actif.", "No active group.", "Keine aktive Gruppe.", "Geen actieve groep.", "Sin grupo activo.", "Nessun gruppo attivo.");

        // ---------------------------------------------------------- Page Réglages
        // « Sélectionnée » et non « active » : dans un groupe, l'enceinte désignée
        // n'est pas celle qui reçoit les commandes.
        Add("L_ActiveSpeaker", "ENCEINTE SÉLECTIONNÉE", "SELECTED SPEAKER", "AUSGEWÄHLTER LAUTSPRECHER", "GEKOZEN SPEAKER", "ALTAVOZ SELECCIONADO", "DIFFUSORE SELEZIONATO");
        Add("L_CommandsGoTo",
            "Elle suit un groupe : les commandes vont à {0}, qui diffuse.",
            "It follows a group: commands go to {0}, which does the playing.",
            "Er folgt einer Gruppe: Befehle gehen an {0}, der wiedergibt.",
            "Hij volgt een groep: opdrachten gaan naar {0}, die afspeelt.",
            "Sigue a un grupo: los comandos van a {0}, que reproduce.",
            "Segue un gruppo: i comandi vanno a {0}, che si occupa della riproduzione.");
        Add("L_NoSpeakerSelected", "Aucune enceinte sélectionnée", "No speaker selected", "Kein Lautsprecher ausgewählt", "Geen speaker geselecteerd", "Ningún altavoz seleccionado", "Nessun diffusore selezionato");
        Add("L_Search", "RECHERCHE", "SEARCH", "SUCHE", "ZOEKEN", "BÚSQUEDA", "RICERCA");
        Add("L_ScanButton", "Balayer le réseau local", "Scan the local network", "Lokales Netzwerk durchsuchen", "Lokaal netwerk scannen", "Escanear la red local", "Cerca nella rete locale");
        Add("L_ScanNote",
            "Le balayage interroge chaque adresse du sous-réseau sur le port 8090. Le téléphone doit être sur le même Wi-Fi que les enceintes.",
            "The scan probes every address of the subnet on port 8090. The phone must be on the same Wi-Fi as the speakers.",
            "Der Suchlauf prüft jede Adresse des Subnetzes auf Port 8090. Das Telefon muss im selben WLAN sein wie die Lautsprecher.",
            "De scan bevraagt elk adres van het subnet op poort 8090. De telefoon moet op dezelfde wifi zitten als de speakers.",
            "El escaneo consulta cada dirección de la subred en el puerto 8090. El teléfono debe estar en la misma wifi que los altavoces.",
            "La ricerca interroga ogni indirizzo della sottorete sulla porta 8090. Il telefono deve essere sulla stessa rete Wi-Fi dei diffusori.");
        Add("L_Add", "Ajouter", "Add", "Hinzufügen", "Toevoegen", "Añadir", "Aggiungi");
        Add("L_KnownSpeakers", "ENCEINTES CONNUES", "KNOWN SPEAKERS", "BEKANNTE LAUTSPRECHER", "BEKENDE SPEAKERS", "ALTAVOCES CONOCIDOS", "DIFFUSORI CONOSCIUTI");
        Add("L_NoKnownSpeakers",
            "Aucune enceinte connue. Lance un balayage.",
            "No speaker known yet. Run a scan.",
            "Noch kein Lautsprecher bekannt. Starte einen Suchlauf.",
            "Nog geen speaker bekend. Start een scan.",
            "Aún no hay altavoces. Lanza un escaneo.",
            "Ancora nessun diffusore conosciuto. Avvia una ricerca.");
        Add("L_Use", "Utiliser", "Use", "Verwenden", "Gebruiken", "Usar", "Usa");

        // ------------------------------------------- Enceintes sans agent STR
        Add("L_ReadyForStr",
            "Sans STR — prête pour l'installation",
            "No STR — ready for installation",
            "Ohne STR — bereit zur Installation",
            "Zonder STR — klaar voor installatie",
            "Sin STR — lista para instalar",
            "Senza STR — pronto per l'installazione");
        Add("L_StrMissingTitle", "AGENT STR MANQUANT", "STR AGENT MISSING", "STR-AGENT FEHLT", "STR-AGENT ONTBREEKT", "FALTA EL AGENTE STR", "AGENTE STR MANCANTE");
        Add("L_StrMissingOne",
            "Une enceinte connue n'a pas l'agent STR.",
            "One known speaker has no STR agent.",
            "Ein bekannter Lautsprecher hat keinen STR-Agenten.",
            "Eén bekende speaker heeft geen STR-agent.",
            "Un altavoz conocido no tiene el agente STR.",
            "Un diffusore conosciuto non ha l'agente STR.");
        Add("L_StrMissingMany",
            "{0} enceintes connues n'ont pas l'agent STR.",
            "{0} known speakers have no STR agent.",
            "{0} bekannte Lautsprecher haben keinen STR-Agenten.",
            "{0} bekende speakers hebben geen STR-agent.",
            "{0} altavoces conocidos no tienen el agente STR.",
            "{0} diffusori conosciuti non hanno l'agente STR.");
        Add("L_StrMissingBody",
            "Sans l'agent, seules les fonctions du firmware restent : volume, graves, touches déjà enregistrées. La recherche de stations, l'enregistrement des touches et le groupage fiable passent par STR.\n\nL'installation ne peut pas se faire depuis le téléphone : elle ouvre un accès système sur l'enceinte, y copie l'agent et la redémarre. Elle se fait depuis l'outil STR sur PC ou Mac, qui gère aussi les cas de récupération.",
            "Without the agent, only firmware features remain: volume, bass, presets already stored. Station search, saving presets and reliable grouping all go through STR.\n\nInstalling cannot be done from the phone: it opens a system access on the speaker, copies the agent onto it and reboots it. It is done with the STR tool on PC or Mac, which also handles recovery cases.",
            "Ohne den Agenten bleiben nur Firmware-Funktionen: Lautstärke, Bass, bereits gespeicherte Tasten. Sendersuche, Tastenbelegung und zuverlässige Gruppen laufen über STR.\n\nDie Installation ist vom Telefon aus nicht möglich: sie öffnet einen Systemzugang am Lautsprecher, kopiert den Agenten darauf und startet ihn neu. Das macht das STR-Werkzeug für PC oder Mac, das auch Wiederherstellungsfälle abdeckt.",
            "Zonder de agent blijven alleen firmwarefuncties over: volume, bass, al opgeslagen toetsen. Zenders zoeken, toetsen opslaan en betrouwbaar groeperen gaan via STR.\n\nInstalleren kan niet vanaf de telefoon: het opent een systeemtoegang op de speaker, kopieert de agent erop en herstart hem. Dat doet het STR-programma op pc of Mac, dat ook herstelgevallen aankan.",
            "Sin el agente solo quedan las funciones del firmware: volumen, graves, teclas ya guardadas. Buscar emisoras, guardar teclas y agrupar de forma fiable pasan por STR.\n\nLa instalación no puede hacerse desde el teléfono: abre un acceso de sistema en el altavoz, copia el agente y lo reinicia. Se hace con la herramienta STR para PC o Mac, que también cubre los casos de recuperación.",
            "Senza l'agente restano solo le funzioni del firmware: volume, bassi, preselezioni già memorizzate. La ricerca delle stazioni, il salvataggio delle preselezioni e i gruppi affidabili passano tutti da STR.\n\nL'installazione non si può fare dal telefono: apre un accesso di sistema sul diffusore, vi copia l'agente e lo riavvia. Si fa con lo strumento STR su PC o Mac, che gestisce anche i casi di ripristino.");
        Add("L_StrMissingOpen",
            "Voir comment installer STR",
            "See how to install STR",
            "So installiert man STR",
            "Zie hoe je STR installeert",
            "Ver cómo instalar STR",
            "Vedi come installare STR");
        Add("L_Diagnostics", "DIAGNOSTIC", "DIAGNOSTICS", "DIAGNOSE", "DIAGNOSE", "DIAGNÓSTICO", "DIAGNOSTICA");
        Add("L_DiagnoseButton", "Interroger l'enceinte active", "Query the active speaker", "Aktiven Lautsprecher abfragen", "Actieve speaker bevragen", "Consultar el altavoz activo", "Interroga il diffusore attivo");
        Add("L_Language", "LANGUE", "LANGUAGE", "SPRACHE", "TAAL", "IDIOMA", "LINGUA");
        Add("L_LanguageNote",
            "Le changement est immédiat et retenu pour les prochains lancements.",
            "The change takes effect at once and is kept for future launches.",
            "Die Änderung wirkt sofort und bleibt für künftige Starts erhalten.",
            "De wijziging werkt meteen en blijft bewaard voor volgende keren.",
            "El cambio se aplica de inmediato y se conserva para próximos inicios.",
            "La modifica vale subito e viene mantenuta ai prossimi avvii.");

        // ---------------------------------------------------------- Messages d'état
        Add("S_NoSpeaker",
            "Aucune enceinte sélectionnée. Va dans Réglages pour en chercher une.",
            "No speaker selected. Go to Settings to find one.",
            "Kein Lautsprecher ausgewählt. Suche einen unter Einstellungen.",
            "Geen speaker geselecteerd. Zoek er een bij Instellingen.",
            "Ningún altavoz seleccionado. Busca uno en Ajustes.",
            "Nessun diffusore selezionato. Vai nelle Impostazioni per trovarne uno.");
        Add("S_Timeout",
            "L'enceinte n'a pas répondu à temps.",
            "The speaker did not answer in time.",
            "Der Lautsprecher hat nicht rechtzeitig geantwortet.",
            "De speaker antwoordde niet op tijd.",
            "El altavoz no respondió a tiempo.",
            "Il diffusore non ha risposto in tempo.");
        Add("S_PowerOnRefused",
            "L'enceinte n'a pas répondu à l'allumage. Si elle fait partie d'un groupe, elle suit l'enceinte maître : allume plutôt celle-ci, ou dissous le groupe.",
            "The speaker did not come on. If it belongs to a group it follows the master speaker: turn that one on instead, or dissolve the group.",
            "Der Lautsprecher ist nicht angegangen. Gehört er zu einer Gruppe, folgt er dem Master: schalte stattdessen diesen ein oder löse die Gruppe auf.",
            "De speaker ging niet aan. Hoort hij bij een groep, dan volgt hij de masterspeaker: zet die aan of ontbind de groep.",
            "El altavoz no se ha encendido. Si pertenece a un grupo, sigue al altavoz maestro: enciende ese, o disuelve el grupo.",
            "Il diffusore non si è acceso. Se fa parte di un gruppo segue il diffusore principale: accendi quello, oppure sciogli il gruppo.");
        Add("S_Unreachable",
            "Enceinte injoignable. Même réseau Wi-Fi ?",
            "Speaker unreachable. Same Wi-Fi network?",
            "Lautsprecher nicht erreichbar. Gleiches WLAN?",
            "Speaker onbereikbaar. Zelfde wifi-netwerk?",
            "Altavoz inaccesible. ¿Misma red wifi?",
            "Diffusore irraggiungibile. Stessa rete Wi-Fi?");
        Add("S_NoRadioMirror",
            "Aucun miroir radio-browser n'a répondu. Le téléphone a-t-il accès à Internet ?",
            "No radio-browser mirror answered. Does the phone have Internet access?",
            "Kein radio-browser-Spiegel hat geantwortet. Hat das Telefon Internetzugang?",
            "Geen enkele radio-browser-mirror antwoordde. Heeft de telefoon internettoegang?",
            "Ningún espejo de radio-browser respondió. ¿Tiene el teléfono acceso a Internet?",
            "Nessun mirror di radio-browser ha risposto. Il telefono ha accesso a Internet?");
        Add("S_DeviceRefused",
            "{0} refusé par l'enceinte : {1}",
            "{0} refused by the speaker: {1}",
            "{0} vom Lautsprecher abgelehnt: {1}",
            "{0} geweigerd door de speaker: {1}",
            "{0} rechazado por el altavoz: {1}",
            "{0} rifiutato dal diffusore: {1}");
        Add("S_HttpStatus",
            "{0} a répondu {1}.",
            "{0} answered {1}.",
            "{0} hat mit {1} geantwortet.",
            "{0} antwoordde {1}.",
            "{0} respondió {1}.",
            "{0} ha risposto {1}.");
        Add("S_HttpStatusNotFound",
            "{0} a répondu {1} : l'agent STR de cette enceinte ne connaît pas ce point de terminaison (version trop ancienne ?).",
            "{0} answered {1}: the STR agent of this speaker does not know this endpoint (version too old?).",
            "{0} hat mit {1} geantwortet: Der STR-Agent dieses Lautsprechers kennt diesen Endpunkt nicht (Version zu alt?).",
            "{0} antwoordde {1}: de STR-agent van deze speaker kent dit eindpunt niet (versie te oud?).",
            "{0} respondió {1}: el agente STR de este altavoz no conoce este punto de acceso (¿versión demasiado antigua?).",
            "{0} ha risposto {1}: l'agente STR di questo diffusore non conosce questo endpoint (versione troppo vecchia?).");
        Add("S_Scanning", "Balayage du réseau local…", "Scanning the local network…", "Lokales Netzwerk wird durchsucht…", "Lokaal netwerk scannen…", "Escaneando la red local…", "Ricerca nella rete locale…");
        Add("S_NoneFound",
            "Aucune enceinte trouvée. Vérifie que le téléphone est sur le même Wi-Fi (pas en 4G, pas sur un réseau invité).",
            "No speaker found. Check the phone is on the same Wi-Fi (not on mobile data, not on a guest network).",
            "Kein Lautsprecher gefunden. Prüfe, ob das Telefon im selben WLAN ist (nicht mobil, nicht im Gastnetz).",
            "Geen speaker gevonden. Controleer of de telefoon op dezelfde wifi zit (niet op mobiel, niet op een gastnetwerk).",
            "No se encontró ningún altavoz. Comprueba que el teléfono esté en la misma wifi (no en datos móviles ni en red de invitados).",
            "Nessun diffusore trovato. Verifica che il telefono sia sulla stessa rete Wi-Fi (non sui dati mobili, non su una rete ospiti).");
        Add("S_OneFound", "1 enceinte trouvée.", "1 speaker found.", "1 Lautsprecher gefunden.", "1 speaker gevonden.", "1 altavoz encontrado.", "1 diffusore trovato.");
        Add("S_ManyFound", "{0} enceintes trouvées.", "{0} speakers found.", "{0} Lautsprecher gefunden.", "{0} speakers gevonden.", "{0} altavoces encontrados.", "{0} diffusori trovati.");
        Add("S_EnterIp",
            "Saisis l'adresse IP de l'enceinte, par exemple 192.168.1.42.",
            "Enter the speaker's IP address, for example 192.168.1.42.",
            "Gib die IP-Adresse des Lautsprechers ein, zum Beispiel 192.168.1.42.",
            "Voer het IP-adres van de speaker in, bijvoorbeeld 192.168.1.42.",
            "Escribe la dirección IP del altavoz, por ejemplo 192.168.1.42.",
            "Inserisci l'indirizzo IP del diffusore, ad esempio 192.168.1.42.");
        Add("S_NothingAt",
            "Rien ne répond à l'API SoundTouch sur {0}:8090.",
            "Nothing answers the SoundTouch API at {0}:8090.",
            "Auf {0}:8090 antwortet keine SoundTouch-API.",
            "Niets antwoordt op de SoundTouch-API op {0}:8090.",
            "Nada responde a la API SoundTouch en {0}:8090.",
            "Nessuna risposta dall'API SoundTouch su {0}:8090.");
        Add("S_Added", "{0} ajoutée.", "{0} added.", "{0} hinzugefügt.", "{0} toegevoegd.", "{0} añadido.", "{0} aggiunto.");
        Add("S_Connected", "Connecté à {0}.", "Connected to {0}.", "Verbunden mit {0}.", "Verbonden met {0}.", "Conectado a {0}.", "Connesso a {0}.");
        Add("S_Removed", "{0} retirée de la liste.", "{0} removed from the list.", "{0} aus der Liste entfernt.", "{0} uit de lijst verwijderd.", "{0} eliminado de la lista.", "{0} rimosso dall'elenco.");
        Add("S_SelectFirst",
            "Sélectionne d'abord une enceinte.",
            "Select a speaker first.",
            "Wähle zuerst einen Lautsprecher.",
            "Selecteer eerst een speaker.",
            "Selecciona primero un altavoz.",
            "Seleziona prima un diffusore.");
        Add("S_PresetStarted", "{0} lancée", "{0} started", "{0} gestartet", "{0} gestart", "{0} iniciada", "{0} avviata");
        Add("S_NoPresets",
            "Aucune présélection enregistrée.",
            "No preset stored.",
            "Kein Preset gespeichert.",
            "Geen preset opgeslagen.",
            "Ninguna presintonía guardada.",
            "Nessuna preselezione memorizzata.");
        Add("S_SourceSet", "Source : {0}", "Source: {0}", "Quelle: {0}", "Bron: {0}", "Fuente: {0}", "Sorgente: {0}");
        Add("S_StandbySet", "Mise en veille", "Going to standby", "Wird in Standby versetzt", "Naar stand-by", "Poniendo en reposo", "Passaggio in standby");
        Add("S_StreamStarted", "Flux lancé", "Stream started", "Stream gestartet", "Stream gestart", "Flujo iniciado", "Flusso avviato");
        Add("S_EnterStream",
            "Saisis l'adresse d'un flux.",
            "Enter a stream address.",
            "Gib eine Stream-Adresse ein.",
            "Voer een streamadres in.",
            "Escribe la dirección de un flujo.",
            "Inserisci l'indirizzo di un flusso.");
        Add("S_NeedAgentUrl",
            "Jouer une URL demande l'agent STR (l'ancien point /speaker du firmware est mort).",
            "Playing a URL needs the STR agent (the firmware's old /speaker endpoint is dead).",
            "Eine URL abzuspielen erfordert den STR-Agenten (der alte /speaker-Endpunkt der Firmware ist tot).",
            "Een URL afspelen vereist de STR-agent (het oude /speaker-eindpunt van de firmware is dood).",
            "Reproducir una URL requiere el agente STR (el antiguo endpoint /speaker del firmware está muerto).",
            "Per riprodurre un URL serve l'agente STR (il vecchio endpoint /speaker del firmware non funziona più).");
        Add("S_NeedAgentReplay",
            "Rejouer un flux demande l'agent STR.",
            "Replaying a stream needs the STR agent.",
            "Einen Stream erneut abzuspielen erfordert den STR-Agenten.",
            "Een stream opnieuw afspelen vereist de STR-agent.",
            "Volver a reproducir un flujo requiere el agente STR.",
            "Per riascoltare un flusso serve l'agente STR.");
        Add("S_NotReplayable",
            "Cette entrée ne porte pas d'adresse rejouable.",
            "This entry carries no replayable address.",
            "Dieser Eintrag enthält keine erneut abspielbare Adresse.",
            "Dit item bevat geen herspeelbaar adres.",
            "Esta entrada no tiene una dirección reproducible.",
            "Questa voce non ha un indirizzo riascoltabile.");
        Add("S_Replaying", "Relance : {0}", "Replaying: {0}", "Erneut: {0}", "Opnieuw: {0}", "Repitiendo: {0}", "Riascolto: {0}");
        Add("S_CheckOne",
            "Coche au moins une enceinte à ajouter au groupe.",
            "Tick at least one speaker to add to the group.",
            "Wähle mindestens einen Lautsprecher für die Gruppe aus.",
            "Vink minstens één speaker aan om toe te voegen.",
            "Marca al menos un altavoz para añadir al grupo.",
            "Spunta almeno un diffusore da aggiungere al gruppo.");
        Add("S_OnlyOneSpeaker",
            "Une seule enceinte connue. Lance un balayage dans Réglages pour en trouver d'autres.",
            "Only one speaker known. Run a scan in Settings to find others.",
            "Nur ein Lautsprecher bekannt. Starte einen Suchlauf unter Einstellungen.",
            "Slechts één speaker bekend. Start een scan bij Instellingen.",
            "Solo se conoce un altavoz. Lanza un escaneo en Ajustes.",
            "Un solo diffusore conosciuto. Avvia una ricerca nelle Impostazioni per trovarne altri.");
        Add("S_GroupFormed", "Groupe formé", "Group formed", "Gruppe gebildet", "Groep gevormd", "Grupo formado", "Gruppo formato");
        Add("S_GroupDissolved", "Groupe dissous", "Group dissolved", "Gruppe aufgelöst", "Groep ontbonden", "Grupo disuelto", "Gruppo sciolto");
        Add("S_GroupStillUp",
            "L'enceinte a gardé le groupe : {0} membre(s) encore liés.",
            "The speaker kept the group: {0} member(s) still linked.",
            "Der Lautsprecher hat die Gruppe behalten: {0} Mitglied(er) noch verbunden.",
            "De speaker hield de groep aan: {0} lid/leden nog verbonden.",
            "El altavoz mantuvo el grupo: {0} miembro(s) aún enlazados.",
            "Il diffusore ha mantenuto il gruppo: {0} membro/i ancora collegati.");
        Add("S_StereoPairKept",
            "Le groupe est défait, la paire stéréo reste active.",
            "The group is undone; the stereo pair is still active.",
            "Die Gruppe ist aufgelöst, das Stereopaar bleibt bestehen.",
            "De groep is opgeheven, het stereopaar blijft actief.",
            "El grupo está deshecho; la pareja estéreo sigue activa.",
            "Il gruppo è sciolto; la coppia stereo è ancora attiva.");
        Add("S_ZoneUnreadable",
            "Zone illisible : rien n'a été modifié, pour ne pas perdre le groupe enregistré.",
            "Zone unreadable: nothing was changed, so the saved group is not lost.",
            "Zone nicht lesbar: nichts geändert, damit die gespeicherte Gruppe erhalten bleibt.",
            "Zone onleesbaar: er is niets gewijzigd, zodat de opgeslagen groep blijft.",
            "Zona ilegible: no se cambió nada, para no perder el grupo guardado.",
            "Zona illeggibile: non è stato modificato nulla, quindi il gruppo salvato non va perso.");
        Add("S_GroupVolumeApplied", "Volume du groupe appliqué", "Group volume applied", "Gruppenlautstärke angewendet", "Groepsvolume toegepast", "Volumen de grupo aplicado", "Volume del gruppo applicato");
        Add("S_NeedAgentGroupVolume",
            "Le volume de groupe demande l'agent STR.",
            "Group volume needs the STR agent.",
            "Die Gruppenlautstärke erfordert den STR-Agenten.",
            "Groepsvolume vereist de STR-agent.",
            "El volumen de grupo requiere el agente STR.",
            "Il volume del gruppo richiede l'agente STR.");
        Add("S_MissingDeviceId",
            "Identifiant manquant pour {0}. Relance un balayage dans Réglages.",
            "Missing device id for {0}. Run a scan again in Settings.",
            "Fehlende Geräte-ID für {0}. Starte erneut einen Suchlauf unter Einstellungen.",
            "Ontbrekende apparaat-id voor {0}. Start opnieuw een scan bij Instellingen.",
            "Falta el identificador de {0}. Vuelve a lanzar un escaneo en Ajustes.",
            "Identificativo mancante per {0}. Avvia di nuovo una ricerca nelle Impostazioni.");

        // ---------------------------------------------------------- Transport et thème
        Add("L_NowPlaying", "EN LECTURE", "NOW PLAYING", "WIEDERGABE", "SPEELT NU", "EN REPRODUCCIÓN", "IN RIPRODUZIONE");
        Add("L_Stop", "Arrêt", "Stop", "Stopp", "Stop", "Parar", "Stop");
        Add("L_PowerOnAction", "Allumer", "Power on", "Einschalten", "Aanzetten", "Encender", "Accendi");
        Add("L_PowerOffAction", "Veille", "Standby", "Standby", "Stand-by", "Reposo", "Standby");
        Add("L_GroupWith", "GROUPER AVEC", "GROUP WITH", "GRUPPIEREN MIT", "GROEPEREN MET", "AGRUPAR CON", "RAGGRUPPA CON");
        Add("L_Theme", "THÈME", "THEME", "DESIGN", "THEMA", "TEMA", "TEMA");
        Add("L_ThemeSystem", "Système", "System", "System", "Systeem", "Sistema", "Sistema");
        Add("L_ThemeLight", "Clair", "Light", "Hell", "Licht", "Claro", "Chiaro");
        Add("L_ThemeDark", "Foncé", "Dark", "Dunkel", "Donker", "Oscuro", "Scuro");
        Add("L_ThemeNote",
            "« Système » suit le réglage d'affichage du téléphone.",
            "\"System\" follows the phone's display setting.",
            "„System“ folgt der Anzeigeeinstellung des Telefons.",
            "\"Systeem\" volgt de weergave-instelling van de telefoon.",
            "«Sistema» sigue el ajuste de pantalla del teléfono.",
            "\"Sistema\" segue l'impostazione di visualizzazione del telefono.");
        Add("L_ClearArtCache", "Vider le cache des logos", "Clear the logo cache", "Logo-Cache leeren", "Logocache wissen", "Vaciar la caché de logos", "Svuota la cache dei loghi");
        Add("S_ArtCacheCleared",
            "Cache vidé. Les logos seront retéléchargés.",
            "Cache cleared. Logos will be downloaded again.",
            "Cache geleert. Logos werden erneut geladen.",
            "Cache gewist. Logo's worden opnieuw gedownload.",
            "Caché vaciada. Los logos se descargarán de nuevo.",
            "Cache svuotata. I loghi verranno scaricati di nuovo.");

        // ---------------------------------------------------------- Recherche de radios
        Add("L_RadioSearch", "TROUVER UNE STATION", "FIND A STATION", "SENDER SUCHEN", "EEN ZENDER ZOEKEN", "BUSCAR UNA EMISORA", "TROVA UNA STAZIONE");
        Add("L_RadioPlaceholder", "ex. Bel RTL, Nostalgie, jazz…", "e.g. BBC, NDR, jazz…", "z. B. NDR, WDR, Jazz…", "bijv. Radio 1, NPO, jazz…", "p. ej. Cadena SER, jazz…", "es. BBC, NDR, jazz…");
        Add("L_SearchButton", "Rechercher", "Search", "Suchen", "Zoeken", "Buscar", "Cerca");
        Add("L_TopStations", "Top liste", "Top list", "Top-Liste", "Toplijst", "Top lista", "Le più ascoltate");
        Add("L_Country", "Pays", "Country", "Land", "Land", "País", "Paese");
        Add("L_LanguageFilter", "Langue", "Language", "Sprache", "Taal", "Idioma", "Lingua");
        Add("L_AllCountries", "Tous les pays", "All countries", "Alle Länder", "Alle landen", "Todos los países", "Tutti i paesi");
        Add("L_AllLanguages", "Toutes les langues", "All languages", "Alle Sprachen", "Alle talen", "Todos los idiomas", "Tutte le lingue");
        Add("L_BoseOnly",
            "Compatibles Bose uniquement",
            "Bose-compatible only",
            "Nur Bose-kompatible",
            "Alleen Bose-compatibel",
            "Solo compatibles con Bose",
            "Solo compatibili Bose");
        Add("L_RadioSource",
            "Annuaire radio-browser.info",
            "radio-browser.info directory",
            "Verzeichnis radio-browser.info",
            "Gids radio-browser.info",
            "Directorio radio-browser.info",
            "elenco radio-browser.info");
        Add("L_NoResults",
            "Aucune station. Élargis la recherche ou décoche le filtre.",
            "No station. Widen the search or clear the filter.",
            "Kein Sender. Suche erweitern oder Filter abwählen.",
            "Geen zender. Verbreed de zoekopdracht of zet het filter uit.",
            "Ninguna emisora. Amplía la búsqueda o quita el filtro.",
            "Nessuna stazione. Amplia la ricerca o togli il filtro.");
        Add("L_Listen", "Écouter maintenant", "Play now", "Jetzt abspielen", "Nu afspelen", "Escuchar ahora", "Ascolta ora");
        Add("L_AssignToKey", "Affecter à la touche {0}", "Assign to key {0}", "Auf Taste {0} legen", "Toewijzen aan toets {0}", "Asignar a la tecla {0}", "Assegna al tasto {0}");
        Add("L_Cancel", "Annuler", "Cancel", "Abbrechen", "Annuleren", "Cancelar", "Annulla");
        Add("L_ChooseAction", "Que faire de cette station ?", "What to do with this station?", "Was mit diesem Sender tun?", "Wat doen met deze zender?", "¿Qué hacer con esta emisora?", "Cosa fare con questa stazione?");
        Add("S_Searching", "Recherche en cours…", "Searching…", "Suche läuft…", "Bezig met zoeken…", "Buscando…", "Ricerca…");
        Add("S_StationPlaying", "Lecture : {0}", "Playing: {0}", "Wiedergabe: {0}", "Speelt af: {0}", "Reproduciendo: {0}", "In riproduzione: {0}");
        Add("S_StationSaved", "{0} enregistrée sur la touche {1}", "{0} saved to key {1}", "{0} auf Taste {1} gespeichert", "{0} opgeslagen op toets {1}", "{0} guardada en la tecla {1}", "{0} salvata sul tasto {1}");
        Add("S_NeedAgentStation",
            "Chercher et enregistrer des stations demande l'agent STR.",
            "Finding and saving stations needs the STR agent.",
            "Sender suchen und speichern erfordert den STR-Agenten.",
            "Zenders zoeken en opslaan vereist de STR-agent.",
            "Buscar y guardar emisoras requiere el agente STR.",
            "Per trovare e salvare le stazioni serve l'agente STR.");

        // ---------------------------------------------------------- Recherche : filtres de l'application PC de STR
        Add("L_SortTitle", "Trier", "Sort", "Sortieren", "Sorteren", "Ordenar", "Ordina");
        Add("L_SortVotes", "Popularité", "Popularity", "Beliebtheit", "Populariteit", "Popularidad", "Popolarità");
        Add("L_SortClicks", "Les plus écoutées", "Most played", "Meistgehört", "Meest beluisterd", "Más escuchadas", "Più ascoltate");
        Add("L_SortTrend", "Tendance", "Trending", "Im Trend", "Trending", "Tendencia", "Di tendenza");
        Add("L_SortName", "Nom (A → Z)", "Name (A → Z)", "Name (A → Z)", "Naam (A → Z)", "Nombre (A → Z)", "Nome (A → Z)");
        Add("L_SortBitrate", "Débit", "Bitrate", "Bitrate", "Bitrate", "Tasa de bits", "Bitrate");
        Add("L_BitrateTitle", "Débit", "Bitrate", "Bitrate", "Bitrate", "Tasa de bits", "Bitrate");
        Add("L_BitrateAll", "Débit : tous", "Bitrate: any", "Bitrate: alle", "Bitrate: alle", "Tasa: todas", "Bitrate: tutti");
        Add("L_BitrateMin", "{0} kbit/s ou plus", "{0} kbit/s or more", "ab {0} kbit/s", "{0} kbit/s of meer", "{0} kbit/s o más", "{0} kbit/s o più");
        Add("L_OnlyWorking", "En service uniquement", "Working stations only", "Nur erreichbare", "Alleen werkende zenders", "Solo emisoras activas", "Solo stazioni attive");
        Add("L_AllGenres", "Tous", "All", "Alle", "Alle", "Todos", "Tutti");
        Add("L_MoreGenres", "Plus de genres ({0})", "More genres ({0})", "Mehr Genres ({0})", "Meer genres ({0})", "Más géneros ({0})", "Altri generi ({0})");
        Add("L_FewerGenres", "Moins de genres", "Fewer genres", "Weniger Genres", "Minder genres", "Menos géneros", "Meno generi");
        Add("L_GenrePop", "Pop", "Pop", "Pop", "Pop", "Pop", "Pop");
        Add("L_GenreRock", "Rock", "Rock", "Rock", "Rock", "Rock", "Rock");
        Add("L_GenreHits", "Tubes", "Hits", "Hits", "Hits", "Éxitos", "Successi");
        Add("L_GenreOldies", "Anciens succès", "Oldies", "Oldies", "Oldies", "Clásicos", "Oldies");
        Add("L_GenreJazz", "Jazz", "Jazz", "Jazz", "Jazz", "Jazz", "Jazz");
        Add("L_GenreClassical", "Classique", "Classical", "Klassik", "Klassiek", "Clásica", "Classica");
        Add("L_GenreChill", "Chill", "Chill", "Chill", "Chill", "Chill", "Chill");
        Add("L_GenreDance", "Dance", "Dance", "Dance", "Dance", "Dance", "Dance");
        Add("L_GenreElectronic", "Électronique", "Electronic", "Elektronisch", "Elektronisch", "Electrónica", "Elettronica");
        Add("L_GenreHouse", "House", "House", "House", "House", "House", "House");
        Add("L_GenreHipHop", "Hip Hop", "Hip Hop", "Hip-Hop", "Hiphop", "Hip hop", "Hip hop");
        Add("L_GenreLatin", "Latino", "Latin", "Latin", "Latin", "Latina", "Latina");
        Add("L_Genre80s", "Années 80", "80s", "80er", "Jaren 80", "Años 80", "Anni '80");
        Add("L_Genre90s", "Années 90", "90s", "90er", "Jaren 90", "Años 90", "Anni '90");
        Add("L_GenreNews", "Actualités", "News", "Nachrichten", "Nieuws", "Noticias", "Notizie");
        Add("L_ResultsFiltered",
            "{0} masquée(s) par « Compatibles Bose » ou le débit.",
            "{0} hidden by \"Bose-compatible\" or the bitrate.",
            "{0} durch „Bose-kompatibel“ oder die Bitrate ausgeblendet.",
            "{0} verborgen door „Bose-compatibel” of de bitrate.",
            "{0} ocultas por «Compatibles con Bose» o la tasa de bits.",
            "{0} nascoste da «Compatibili Bose» o dal bitrate.");
        Add("S_AllFiltered",
            "Les stations trouvées sont toutes masquées : décoche « Compatibles Bose » ou baisse le débit.",
            "Every station found is hidden: clear \"Bose-compatible\" or lower the bitrate.",
            "Alle gefundenen Sender sind ausgeblendet: „Bose-kompatibel“ abwählen oder die Bitrate senken.",
            "Alle gevonden zenders zijn verborgen: zet „Bose-compatibel” uit of verlaag de bitrate.",
            "Todas las emisoras encontradas están ocultas: quita «Compatibles con Bose» o baja la tasa de bits.",
            "Tutte le stazioni trovate sono nascoste: togli «Compatibili Bose» o abbassa il bitrate.");
        Add("L_RelaxedHint",
            "L'annuaire signale ces stations hors service. Elles jouent parfois très bien : son contrôle se fait depuis l'étranger.",
            "The directory reports these stations as down. They often play fine: its check runs from abroad.",
            "Das Verzeichnis meldet diese Sender als nicht erreichbar. Oft spielen sie trotzdem: geprüft wird vom Ausland aus.",
            "De gids meldt deze zenders als onbereikbaar. Vaak spelen ze toch: de controle gebeurt vanuit het buitenland.",
            "El directorio marca estas emisoras como caídas. A menudo suenan bien: su control se hace desde el extranjero.",
            "L'elenco segnala queste stazioni come non attive. Spesso funzionano: il controllo avviene dall'estero.");
        Add("L_StationUnchecked",
            "Hors service au dernier contrôle de l'annuaire",
            "Down at the directory's last check",
            "Bei der letzten Prüfung nicht erreichbar",
            "Onbereikbaar bij de laatste controle",
            "Caída en el último control",
            "Non attiva all'ultimo controllo");
        Add("L_LoadMore", "Voir plus", "Show more", "Mehr anzeigen", "Meer tonen", "Ver más", "Mostra altre");
        Add("L_AddMissingStation",
            "Une station manque ? Ajoute-la sur radio-browser.info : elle sera trouvable ici, et pour tout le monde.",
            "A station is missing? Add it on radio-browser.info: it will turn up here, and for everyone.",
            "Fehlt ein Sender? Trag ihn auf radio-browser.info ein: Dann findest du ihn hier, und alle anderen auch.",
            "Mist er een zender? Voeg hem toe op radio-browser.info: dan vind je hem hier, en iedereen met jou.",
            "¿Falta una emisora? Añádela en radio-browser.info: aparecerá aquí, y para todos.",
            "Manca una stazione? Aggiungila su radio-browser.info: comparirà qui, e per tutti.");
        Add("L_PastedAddress", "Adresse collée", "Pasted address", "Eingefügte Adresse", "Geplakt adres", "Dirección pegada", "Indirizzo incollato");

        // ---------------------------------------------------------- Écoute sur l'appareil / diffusion sur l'enceinte
        // Deux verbes distincts dans chaque langue : écouter (appareil), diffuser (enceinte).
        Add("L_ThisPhone", "ce téléphone", "this phone", "diesem Telefon", "deze telefoon", "este teléfono", "questo telefono");
        Add("L_ThisTablet", "cette tablette", "this tablet", "diesem Tablet", "deze tablet", "esta tableta", "questo tablet");
        Add("L_ThisDevice", "cet appareil", "this device", "diesem Gerät", "dit apparaat", "este dispositivo", "questo dispositivo");
        Add("L_ListenOnDevice", "📱 ▶  Écouter sur {0}", "📱 ▶  Listen on {0}", "📱 ▶  Auf {0} anhören", "📱 ▶  Beluisteren op {0}", "📱 ▶  Escuchar en {0}", "📱 ▶  Ascolta su {0}");
        Add("L_StopOnDevice", "📱 ■  Arrêter sur {0}", "📱 ■  Stop on {0}", "📱 ■  Auf {0} stoppen", "📱 ■  Stoppen op {0}", "📱 ■  Detener en {0}", "📱 ■  Ferma su {0}");
        Add("L_BroadcastOn", "🔊  Diffuser sur {0}", "🔊  Play on {0}", "🔊  Auf {0} abspielen", "🔊  Afspelen op {0}", "🔊  Reproducir en {0}", "🔊  Riproduci su {0}");
        Add("L_BroadcastNoSpeaker",
            "🔊  Diffuser sur l'enceinte (aucune choisie)",
            "🔊  Play on the speaker (none selected)",
            "🔊  Auf dem Lautsprecher abspielen (keiner gewählt)",
            "🔊  Afspelen op de speaker (geen gekozen)",
            "🔊  Reproducir en el altavoz (ninguno elegido)",
            "🔊  Riproduci sul diffusore (nessuno scelto)");
        Add("L_MoreActions", "⋯  Touches, Local…", "⋯  Keys, Local…", "⋯  Tasten, Local…", "⋯  Toetsen, Local…", "⋯  Teclas, Local…", "⋯  Tasti, Local…");
        Add("L_PreviewConnecting", "📱  Connexion à {0}…", "📱  Connecting to {0}…", "📱  Verbindung zu {0}…", "📱  Verbinden met {0}…", "📱  Conectando con {0}…", "📱  Connessione a {0}…");
        Add("L_PreviewPlaying", "📱  Sur {0} : {1}", "📱  On {0}: {1}", "📱  Auf {0}: {1}", "📱  Op {0}: {1}", "📱  En {0}: {1}", "📱  Su {0}: {1}");
        Add("L_PreviewStop", "■  Arrêter", "■  Stop", "■  Stoppen", "■  Stoppen", "■  Detener", "■  Ferma");
        Add("L_PreviewOnPhone",
            "Écouter sur le téléphone",
            "Listen on the phone",
            "Auf dem Telefon anhören",
            "Beluisteren op de telefoon",
            "Escuchar en el teléfono",
            "Ascolta sul telefono");
        Add("S_PreviewNothing",
            "{0} n'a pas d'adresse que le téléphone puisse écouter.",
            "{0} has no address the phone can play.",
            "{0} hat keine Adresse, die das Telefon abspielen kann.",
            "{0} heeft geen adres dat de telefoon kan afspelen.",
            "{0} no tiene una dirección que el teléfono pueda reproducir.",
            "{0} non ha un indirizzo che il telefono possa riprodurre.");
        Add("S_PreviewUnsupported",
            "L'écoute sur l'appareil n'est pas disponible ici.",
            "Listening on the device is not available here.",
            "Das Anhören auf dem Gerät ist hier nicht verfügbar.",
            "Beluisteren op het apparaat is hier niet beschikbaar.",
            "Escuchar en el dispositivo no está disponible aquí.",
            "L'ascolto sul dispositivo non è disponibile qui.");
        Add("S_PreviewFailed",
            "Cette station ne joue pas sur {0}. Elle peut quand même jouer sur l'enceinte : l'agent STR convertit ce que l'appareil ne lit pas.",
            "This station does not play on {0}. It may still play on the speaker: the STR agent converts what the device cannot read.",
            "Dieser Sender spielt nicht auf {0}. Auf dem Lautsprecher kann er trotzdem laufen: Der STR-Agent wandelt um, was das Gerät nicht liest.",
            "Deze zender speelt niet op {0}. Op de speaker kan hij toch spelen: de STR-agent zet om wat het apparaat niet leest.",
            "Esta emisora no suena en {0}. Puede sonar igualmente en el altavoz: el agente STR convierte lo que el dispositivo no lee.",
            "Questa stazione non si sente su {0}. Può comunque suonare sul diffusore: l'agente STR converte ciò che il dispositivo non legge.");
        Add("S_PreviewMobileData",
            "Hors Wi-Fi, l'écoute utilise les données mobiles (environ 1 Mo par minute à 128 kbit/s).",
            "Away from Wi-Fi, listening uses mobile data (about 1 MB per minute at 128 kbit/s).",
            "Ohne WLAN nutzt das Anhören mobile Daten (etwa 1 MB pro Minute bei 128 kbit/s).",
            "Zonder wifi gebruikt beluisteren mobiele data (ongeveer 1 MB per minuut bij 128 kbit/s).",
            "Sin Wi-Fi, escuchar usa datos móviles (alrededor de 1 MB por minuto a 128 kbit/s).",
            "Senza Wi-Fi, l'ascolto usa i dati mobili (circa 1 MB al minuto a 128 kbit/s).");
        Add("S_PreviewEnded",
            "L'écoute sur {0} s'est arrêtée : le flux s'est coupé.",
            "Listening on {0} stopped: the stream dropped.",
            "Das Anhören auf {0} wurde beendet: Der Stream ist abgebrochen.",
            "Het beluisteren op {0} is gestopt: de stream viel weg.",
            "La escucha en {0} se detuvo: el flujo se cortó.",
            "L'ascolto su {0} si è fermato: il flusso si è interrotto.");

        // ---------------------------------------------------------- Pays
        // Traduits à la main : sur Android, RegionInfo.DisplayName renvoie le nom
        // NATIF du pays (« België », « Lëtzebuerg »), pas sa traduction.
        Add("L_CtryBE", "Belgique", "Belgium", "Belgien", "België", "Bélgica", "Belgio");
        Add("L_CtryFR", "France", "France", "Frankreich", "Frankrijk", "Francia", "Francia");
        Add("L_CtryNL", "Pays-Bas", "Netherlands", "Niederlande", "Nederland", "Países Bajos", "Paesi Bassi");
        Add("L_CtryDE", "Allemagne", "Germany", "Deutschland", "Duitsland", "Alemania", "Germania");
        Add("L_CtryLU", "Luxembourg", "Luxembourg", "Luxemburg", "Luxemburg", "Luxemburgo", "Lussemburgo");
        Add("L_CtryCH", "Suisse", "Switzerland", "Schweiz", "Zwitserland", "Suiza", "Svizzera");
        Add("L_CtryGB", "Royaume-Uni", "United Kingdom", "Vereinigtes Königreich", "Verenigd Koninkrijk", "Reino Unido", "Regno Unito");
        Add("L_CtryES", "Espagne", "Spain", "Spanien", "Spanje", "España", "Spagna");
        Add("L_CtryIT", "Italie", "Italy", "Italien", "Italië", "Italia", "Italia");
        Add("L_CtryPT", "Portugal", "Portugal", "Portugal", "Portugal", "Portugal", "Portogallo");
        Add("L_CtryUS", "États-Unis", "United States", "Vereinigte Staaten", "Verenigde Staten", "Estados Unidos", "Stati Uniti");
        Add("L_CtryCA", "Canada", "Canada", "Kanada", "Canada", "Canadá", "Canada");
        Add("L_CtryAT", "Autriche", "Austria", "Österreich", "Oostenrijk", "Austria", "Austria");
        Add("L_CtryIE", "Irlande", "Ireland", "Irland", "Ierland", "Irlanda", "Irlanda");
        Add("L_CtryDK", "Danemark", "Denmark", "Dänemark", "Denemarken", "Dinamarca", "Danimarca");
        Add("L_CtrySE", "Suède", "Sweden", "Schweden", "Zweden", "Suecia", "Svezia");
        Add("L_CtryNO", "Norvège", "Norway", "Norwegen", "Noorwegen", "Noruega", "Norvegia");
        Add("L_CtryFI", "Finlande", "Finland", "Finnland", "Finland", "Finlandia", "Finlandia");
        Add("L_CtryPL", "Pologne", "Poland", "Polen", "Polen", "Polonia", "Polonia");
        Add("L_CtryCZ", "Tchéquie", "Czechia", "Tschechien", "Tsjechië", "Chequia", "Cechia");
        Add("L_CtryGR", "Grèce", "Greece", "Griechenland", "Griekenland", "Grecia", "Grecia");
        Add("L_CtryTR", "Turquie", "Turkey", "Türkei", "Turkije", "Turquía", "Turchia");
        Add("L_CtryMA", "Maroc", "Morocco", "Marokko", "Marokko", "Marruecos", "Marocco");
        Add("L_CtryBR", "Brésil", "Brazil", "Brasilien", "Brazilië", "Brasil", "Brasile");
        Add("L_CtryMX", "Mexique", "Mexico", "Mexiko", "Mexico", "México", "Messico");
        Add("L_CtryAR", "Argentine", "Argentina", "Argentinien", "Argentinië", "Argentina", "Argentina");
        Add("L_CtryAU", "Australie", "Australia", "Australien", "Australië", "Australia", "Australia");
        Add("L_CtryJP", "Japon", "Japan", "Japan", "Japan", "Japón", "Giappone");
        Add("L_CtryMQ", "Martinique", "Martinique", "Martinique", "Martinique", "Martinica", "Martinica");
        Add("L_CtryRE", "La Réunion", "Réunion", "Réunion", "Réunion", "Reunión", "Riunione");
        Add("L_CtryGP", "Guadeloupe", "Guadeloupe", "Guadeloupe", "Guadeloupe", "Guadalupe", "Guadalupa");
        Add("L_CtryGF", "Guyane", "French Guiana", "Französisch-Guayana", "Frans-Guyana", "Guayana Francesa", "Guyana francese");
        Add("L_CtryYT", "Mayotte", "Mayotte", "Mayotte", "Mayotte", "Mayotte", "Mayotte");
        Add("L_CtryNC", "Nouvelle-Calédonie", "New Caledonia", "Neukaledonien", "Nieuw-Caledonië", "Nueva Caledonia", "Nuova Caledonia");
        Add("L_CtryPF", "Polynésie française", "French Polynesia", "Französisch-Polynesien", "Frans-Polynesië", "Polinesia Francesa", "Polinesia francese");
        Add("L_CtryPM", "Saint-Pierre-et-Miquelon", "Saint Pierre and Miquelon", "Saint-Pierre und Miquelon", "Saint-Pierre en Miquelon", "San Pedro y Miquelón", "Saint-Pierre e Miquelon");
        Add("L_CtryDZ", "Algérie", "Algeria", "Algerien", "Algerije", "Argelia", "Algeria");
        Add("L_CtryCI", "Côte d'Ivoire", "Côte d'Ivoire", "Elfenbeinküste", "Ivoorkust", "Costa de Marfil", "Costa d'Avorio");
        Add("L_CtryTN", "Tunisie", "Tunisia", "Tunesien", "Tunesië", "Túnez", "Tunisia");
        Add("L_CtryCM", "Cameroun", "Cameroon", "Kamerun", "Kameroen", "Camerún", "Camerun");
        Add("L_CtrySN", "Sénégal", "Senegal", "Senegal", "Senegal", "Senegal", "Senegal");

        // ---------------------------------------------------------- Affectation d'une station
        Add("L_ReplacePreset", "Remplacer {0}", "Replace {0}", "{0} ersetzen", "{0} vervangen", "Sustituir {0}", "Sostituisci {0}");
        Add("L_AssignEmpty", "Affecter à cette touche", "Assign to this key", "Auf diese Taste legen", "Aan deze toets toewijzen", "Asignar a esta tecla", "Assegna a questo tasto");
        Add("L_Controls", "COMMANDES", "CONTROLS", "STEUERUNG", "BEDIENING", "CONTROLES", "COMANDI");
        Add("L_RightNow", "EN CE MOMENT", "RIGHT NOW", "GERADE EBEN", "OP DIT MOMENT", "AHORA MISMO", "ORA");
        Add("S_Refreshed", "Actualisé", "Refreshed", "Aktualisiert", "Bijgewerkt", "Actualizado", "Aggiornato");
        Add("L_ResultsHeader", "RÉSULTATS ({0})", "RESULTS ({0})", "ERGEBNISSE ({0})", "RESULTATEN ({0})", "RESULTADOS ({0})", "RISULTATI ({0})");
        Add("S_GroupedWith", "Groupé avec {0}", "Grouped with {0}", "Mit {0} gruppiert", "Gegroepeerd met {0}", "Agrupado con {0}", "Raggruppato con {0}");
        Add("S_Grouping", "Groupement avec {0} en cours…", "Grouping with {0}…", "Gruppierung mit {0} läuft…", "Groeperen met {0}…", "Agrupando con {0}…", "Raggruppamento con {0}…");
        Add("S_Ungrouping", "Retrait de {0} du groupe en cours…", "Removing {0} from the group…", "{0} wird aus der Gruppe entfernt…", "{0} wordt uit de groep gehaald…", "Retirando {0} del grupo…", "Rimozione di {0} dal gruppo…");
        Add("S_Ungrouped", "{0} retirée du groupe", "{0} removed from the group", "{0} aus der Gruppe entfernt", "{0} uit de groep gehaald", "{0} retirado del grupo", "{0} rimosso dal gruppo");
        Add("L_VolumeOfGroup",
            "Volume de l'ensemble du groupe",
            "Volume of the whole group",
            "Lautstärke der ganzen Gruppe",
            "Volume van de hele groep",
            "Volumen de todo el grupo",
            "Volume di tutto il gruppo");
        Add("L_VolumeOfPair",
            "Volume de la paire stéréo « {0} »",
            "Volume of the stereo pair \"{0}\"",
            "Lautstärke des Stereopaars „{0}“",
            "Volume van het stereopaar „{0}”",
            "Volumen del par estéreo «{0}»",
            "Volume della coppia stereo «{0}»");
        Add("L_InStereoPair",
            "Paire stéréo « {0} »",
            "Stereo pair \"{0}\"",
            "Stereopaar „{0}“",
            "Stereopaar „{0}”",
            "Par estéreo «{0}»",
            "Coppia stereo «{0}»");
        Add("L_StereoPairDefault",
            "Paire stéréo",
            "Stereo pair",
            "Stereopaar",
            "Stereopaar",
            "Par estéreo",
            "Coppia stereo");
        Add("L_LevelGroup",
            "Égaliser",
            "Level all",
            "Angleichen",
            "Gelijkzetten",
            "Igualar",
            "Livella tutti");
        Add("L_LevelGroupHint",
            "La touche « = » met toutes les enceintes à cette valeur.",
            "The “=” key sets every speaker to this value.",
            "Die Taste „=“ setzt alle Lautsprecher auf diesen Wert.",
            "De toets “=” zet alle speakers op deze waarde.",
            "La tecla «=» pone todos los altavoces en este valor.",
            "Il tasto “=” porta ogni diffusore a questo valore.");
        Add("S_SlaveCannotForm",
            "Cette enceinte suit {0}. Sélectionne {0} pour modifier le groupe.",
            "This speaker follows {0}. Select {0} to change the group.",
            "Dieser Lautsprecher folgt {0}. Wähle {0}, um die Gruppe zu ändern.",
            "Deze speaker volgt {0}. Kies {0} om de groep te wijzigen.",
            "Este altavoz sigue a {0}. Selecciona {0} para cambiar el grupo.",
            "Questo diffusore segue {0}. Seleziona {0} per modificare il gruppo.");
        Add("L_SlaveOfGroup",
            "Cette enceinte suit le groupe. Touche l'enceinte cochée pour l'en retirer.",
            "This speaker follows the group. Tap the ticked speaker to leave it.",
            "Dieser Lautsprecher folgt der Gruppe. Tippe auf den angehakten Lautsprecher, um ihn zu verlassen.",
            "Deze speaker volgt de groep. Tik op de aangevinkte speaker om hem te verlaten.",
            "Este altavoz sigue al grupo. Toca el altavoz marcado para salir.",
            "Questo diffusore segue il gruppo. Tocca il diffusore spuntato per uscirne.");
        Add("S_GroupLevelled",
            "Toutes les enceintes à {0} %",
            "All speakers at {0}%",
            "Alle Lautsprecher auf {0} %",
            "Alle speakers op {0} %",
            "Todos los altavoces al {0} %",
            "Tutti i diffusori al {0}%");
        Add("L_PerSpeaker", "PAR ENCEINTE", "PER SPEAKER", "PRO LAUTSPRECHER", "PER SPEAKER", "POR ALTAVOZ", "PER DIFFUSORE");
        Add("L_GroupedBadge", "groupé", "grouped", "gruppiert", "gegroepeerd", "agrupado", "raggruppato");
        Add("L_TapToUngroup",
            "Touche une enceinte cochée pour la retirer du groupe.",
            "Tap a ticked speaker to remove it from the group.",
            "Tippe auf einen angehakten Lautsprecher, um ihn aus der Gruppe zu nehmen.",
            "Tik op een aangevinkte speaker om hem uit de groep te halen.",
            "Toca un altavoz marcado para sacarlo del grupo.",
            "Tocca un diffusore spuntato per toglierlo dal gruppo.");

        // ---------------------------------------------------------- À propos
        Add("L_About", "À PROPOS", "ABOUT", "ÜBER", "OVER", "ACERCA DE", "INFORMAZIONI");
        Add("L_AppTagline",
            "Télécommande locale pour enceintes Bose SoundTouch.",
            "Local remote for Bose SoundTouch speakers.",
            "Lokale Fernbedienung für Bose-SoundTouch-Lautsprecher.",
            "Lokale afstandsbediening voor Bose SoundTouch-speakers.",
            "Mando local para altavoces Bose SoundTouch.",
            "Telecomando locale per diffusori Bose SoundTouch.");
        Add("L_DeveloperBy",
            "Développée par",
            "Developed by",
            "Entwickelt von",
            "Ontwikkeld door",
            "Desarrollada por",
            "Sviluppata da");
        Add("L_QrLatestShort",
            "Dernière version",
            "Latest version",
            "Neueste Version",
            "Nieuwste versie",
            "Última versión",
            "Ultima versione");
        Add("L_QrLatestCaption",
            "Dernière version sur GitHub",
            "Latest version on GitHub",
            "Neueste Version auf GitHub",
            "Nieuwste versie op GitHub",
            "Última versión en GitHub",
            "Ultima versione su GitHub");
        Add("L_TapToClose",
            "Touche l'écran pour fermer",
            "Tap the screen to close",
            "Zum Schließen auf den Bildschirm tippen",
            "Tik op het scherm om te sluiten",
            "Toca la pantalla para cerrar",
            "Tocca lo schermo per chiudere");
        Add("L_SupportTitle",
            "SOUTENIR SOUNDREBORN REMOTE",
            "SUPPORT SOUNDREBORN REMOTE",
            "SOUNDREBORN REMOTE UNTERSTÜTZEN",
            "SOUNDREBORN REMOTE STEUNEN",
            "APOYAR SOUNDREBORN REMOTE",
            "SOSTIENI SOUNDREBORN REMOTE");
        Add("L_SupportBody",
            "L'application est gratuite, sans publicité ni collecte de données. Si elle te rend service, un café aide à la faire évoluer.",
            "The app is free, with no ads and no data collection. If it is useful to you, a coffee helps it keep improving.",
            "Die App ist kostenlos, ohne Werbung und ohne Datensammlung. Wenn sie dir nützt, hilft ein Kaffee, sie weiterzuentwickeln.",
            "De app is gratis, zonder reclame en zonder gegevensverzameling. Heb je er iets aan, dan helpt een koffie om haar verder te verbeteren.",
            "La aplicación es gratuita, sin publicidad ni recogida de datos. Si te resulta útil, un café ayuda a seguir mejorándola.",
            "L'app è gratuita, senza pubblicità né raccolta di dati. Se ti è utile, un caffè aiuta a farla crescere.");
        Add("L_SupportButton",
            "Offrir un café sur Ko-fi",
            "Buy a coffee on Ko-fi",
            "Einen Kaffee auf Ko-fi spendieren",
            "Een koffie trakteren op Ko-fi",
            "Invitar a un café en Ko-fi",
            "Offri un caffè su Ko-fi");
        Add("L_SupportNote",
            "Le don se fait sur le site de Ko-fi, à ton choix. Rien n'est débloqué en échange : l'application reste la même pour tout le monde.",
            "The donation is made on the Ko-fi website, as you choose. Nothing is unlocked in return: the app stays the same for everyone.",
            "Die Spende erfolgt auf der Ko-fi-Website, ganz nach deiner Wahl. Dafür wird nichts freigeschaltet: Die App bleibt für alle gleich.",
            "De gift gebeurt op de website van Ko-fi, naar keuze. Er wordt niets ontgrendeld in ruil: de app blijft voor iedereen dezelfde.",
            "La donación se hace en la web de Ko-fi, a tu elección. No se desbloquea nada a cambio: la aplicación sigue igual para todos.",
            "La donazione si fa sul sito di Ko-fi, a tua scelta. In cambio non si sblocca nulla: l'app resta uguale per tutti.");
        Add("L_ThanksTitle", "STR — SoundTouch Reborn", "STR — SoundTouch Reborn", "STR — SoundTouch Reborn", "STR — SoundTouch Reborn", "STR — SoundTouch Reborn", "STR — SoundTouch Reborn");
        Add("L_ThanksBody",
            "Quand Bose a coupé son cloud le 6 mai 2026, les enceintes SoundTouch perdaient l'essentiel de leur usage. Jens Roggenfelder (JRpersonal) a écrit STR, l'agent qui tourne sur l'enceinte elle-même et lui rend tout ce que le cloud assurait. Cette application ne fait que lui parler : sans son travail, elle n'aurait rien à piloter.",
            "When Bose shut its cloud down on 6 May 2026, SoundTouch speakers lost most of what made them useful. Jens Roggenfelder (JRpersonal) wrote STR, the agent that runs on the speaker itself and gives back everything the cloud used to provide. This app only talks to it: without his work, it would have nothing to control.",
            "Als Bose am 6. Mai 2026 seine Cloud abschaltete, verloren die SoundTouch-Lautsprecher fast ihren gesamten Nutzen. Jens Roggenfelder (JRpersonal) schrieb STR, den Agenten, der auf dem Lautsprecher selbst läuft und zurückgibt, was die Cloud leistete. Diese App spricht nur mit ihm: ohne seine Arbeit hätte sie nichts zu steuern.",
            "Toen Bose op 6 mei 2026 zijn cloud uitzette, verloren de SoundTouch-speakers vrijwel hun hele nut. Jens Roggenfelder (JRpersonal) schreef STR, de agent die op de speaker zelf draait en teruggeeft wat de cloud deed. Deze app praat er alleen mee: zonder zijn werk zou ze niets te besturen hebben.",
            "Cuando Bose apagó su nube el 6 de mayo de 2026, los altavoces SoundTouch perdieron casi toda su utilidad. Jens Roggenfelder (JRpersonal) escribió STR, el agente que corre en el propio altavoz y devuelve lo que la nube aportaba. Esta aplicación solo habla con él: sin su trabajo, no tendría nada que controlar.",
            "Quando Bose ha chiuso il suo cloud il 6 maggio 2026, i diffusori SoundTouch hanno perso gran parte di ciò che li rendeva utili. Jens Roggenfelder (JRpersonal) ha scritto STR, l'agente che gira sul diffusore stesso e restituisce tutto ciò che il cloud forniva. Questa app parla solo con lui: senza il suo lavoro non avrebbe nulla da comandare.");
        Add("L_ThanksLicense",
            "STR est publié sous licence MIT.",
            "STR is released under the MIT licence.",
            "STR steht unter der MIT-Lizenz.",
            "STR valt onder de MIT-licentie.",
            "STR se publica bajo licencia MIT.",
            "STR è distribuito con licenza MIT.");
        Add("L_OpenWebsite", "Site du projet STR", "STR project website", "Website des STR-Projekts", "Website van het STR-project", "Sitio del proyecto STR", "Sito del progetto STR");
        Add("L_OpenSource", "Code source", "Source code", "Quellcode", "Broncode", "Código fuente", "Codice sorgente");
        Add("L_RadioCredit",
            "Annuaire des stations : radio-browser.info, base ouverte tenue par des bénévoles.",
            "Station directory: radio-browser.info, an open database kept by volunteers.",
            "Senderverzeichnis: radio-browser.info, eine offene, von Freiwilligen gepflegte Datenbank.",
            "Zendergids: radio-browser.info, een open database bijgehouden door vrijwilligers.",
            "Directorio de emisoras: radio-browser.info, una base abierta mantenida por voluntarios.",
            "Elenco delle stazioni: radio-browser.info, una banca dati aperta curata da volontari.");
        Add("L_IndependenceNotice",
            "Application indépendante du projet STR : ni développée, ni maintenue, ni prise en charge par lui. Les problèmes rencontrés avec elle sont à signaler à son auteur.",
            "This app is independent of the STR project: not built, maintained or supported by it. Report problems with the app to its author.",
            "Diese App ist unabhängig vom STR-Projekt: sie wird von ihm weder entwickelt noch gepflegt noch unterstützt. Probleme mit der App bitte an ihren Autor melden.",
            "Deze app staat los van het STR-project: niet erdoor gebouwd, onderhouden of ondersteund. Meld problemen met de app bij de auteur ervan.",
            "Aplicación independiente del proyecto STR: ni desarrollada, ni mantenida, ni respaldada por él. Informa de los problemas con la aplicación a su autor.",
            "Questa app è indipendente dal progetto STR: non è realizzata, mantenuta né supportata da esso. Segnala i problemi dell'app al suo autore.");
        Add("L_TrademarkNotice",
            "Projet personnel, sans lien avec Bose Corporation. « Bose » et « SoundTouch » sont des marques de Bose Corporation, citées pour indiquer la compatibilité.",
            "Personal project, not affiliated with Bose Corporation. “Bose” and “SoundTouch” are trademarks of Bose Corporation, named here to indicate compatibility.",
            "Privates Projekt, nicht mit der Bose Corporation verbunden. „Bose“ und „SoundTouch“ sind Marken der Bose Corporation und werden hier nur genannt, um die Kompatibilität anzugeben.",
            "Persoonlijk project, niet verbonden aan Bose Corporation. “Bose” en “SoundTouch” zijn merken van Bose Corporation, hier genoemd om de compatibiliteit aan te geven.",
            "Proyecto personal, sin vínculo con Bose Corporation. «Bose» y «SoundTouch» son marcas de Bose Corporation, citadas aquí para indicar la compatibilidad.",
            "Progetto personale, non affiliato a Bose Corporation. “Bose” e “SoundTouch” sono marchi di Bose Corporation, citati qui per indicare la compatibilità.");
        Add("L_ClaudeCredit",
            "Application écrite avec Claude (Anthropic).",
            "App written with Claude (Anthropic).",
            "App geschrieben mit Claude (Anthropic).",
            "App geschreven met Claude (Anthropic).",
            "Aplicación escrita con Claude (Anthropic).",
            "App scritta con Claude (Anthropic).");

        // ---------------------------------------------------------- Diagnostic
        Add("D_Name", "Nom", "Name", "Name", "Naam", "Nombre", "Nome");
        Add("D_Model", "Modèle", "Model", "Modell", "Model", "Modelo", "Modello");
        Add("D_Firmware", "Firmware", "Firmware", "Firmware", "Firmware", "Firmware", "Firmware");
        Add("D_Address", "Adresse", "Address", "Adresse", "Adres", "Dirección", "Indirizzo");
        Add("D_Agent", "Agent STR", "STR agent", "STR-Agent", "STR-agent", "Agente STR", "Agente STR");
        Add("D_AgentYes", "oui, port {0}", "yes, port {0}", "ja, Port {0}", "ja, poort {0}", "sí, puerto {0}", "sì, porta {0}");
        Add("D_AgentNo", "non détecté", "not detected", "nicht erkannt", "niet gevonden", "no detectado", "non rilevato");
        Add("D_AgentSilent",
            "ne répond pas (ports 17008 et 8888 essayés)",
            "no answer (ports 17008 and 8888 tried)",
            "keine Antwort (Ports 17008 und 8888 versucht)",
            "geen antwoord (poorten 17008 en 8888 geprobeerd)",
            "sin respuesta (puertos 17008 y 8888 probados)",
            "nessuna risposta (porte 17008 e 8888 provate)");
        Add("D_AgentStored",
            "dernière version connue : {0}",
            "last known version: {0}",
            "zuletzt bekannte Version: {0}",
            "laatst bekende versie: {0}",
            "última versión conocida: {0}",
            "ultima versione conosciuta: {0}");
        Add("D_Notifications", "Notifications", "Notifications", "Benachrichtigungen", "Meldingen", "Notificaciones", "Notifiche");
        Add("D_WsUp", "WebSocket 8080 connecté", "WebSocket 8080 connected", "WebSocket 8080 verbunden", "WebSocket 8080 verbonden", "WebSocket 8080 conectado", "WebSocket 8080 connesso");
        Add("D_WsDown", "hors ligne", "offline", "offline", "offline", "sin conexión", "non connesso");
        Add("D_BassRange", "{0} à {1} (défaut {2})", "{0} to {1} (default {2})", "{0} bis {1} (Standard {2})", "{0} tot {1} (standaard {2})", "{0} a {1} (por defecto {2})", "da {0} a {1} (predefinito {2})");
        Add("D_BassNone", "non réglables sur ce modèle", "not adjustable on this model", "bei diesem Modell nicht einstellbar", "niet instelbaar op dit model", "no ajustables en este modelo", "non regolabile su questo modello");
        Add("D_Endpoints", "Points exposés", "Exposed endpoints", "Verfügbare Endpunkte", "Beschikbare eindpunten", "Endpoints expuestos", "Endpoint esposti");
        Add("S_PresetsUnread",
            "Touches non relues — l'enceinte n'a pas répondu.",
            "Presets not re-read — the speaker did not answer.",
            "Tasten nicht neu gelesen — der Lautsprecher hat nicht geantwortet.",
            "Toetsen niet opnieuw gelezen — de speaker antwoordde niet.",
            "Teclas no releídas — el altavoz no respondió.",
            "Preselezioni non rilette — il diffusore non ha risposto.");
        Add("D_Zone", "Zone vue par chaque enceinte", "Zone as each speaker sees it", "Zone aus Sicht jedes Lautsprechers", "Zone zoals elke speaker die ziet", "Zona según cada altavoz", "Zona vista da ogni diffusore");
        Add("D_EndpointsNone",
            "/supportedURLs non disponible.",
            "/supportedURLs not available.",
            "/supportedURLs nicht verfügbar.",
            "/supportedURLs niet beschikbaar.",
            "/supportedURLs no disponible.",
            "/supportedURLs non disponibile.");

        // ---------------------------------------------------------- Seconde rangée de touches
        Add("L_RowOnce", "Une fois", "Once", "Einmal", "Eén keer", "Una vez", "Una volta");
        Add("L_RowTwice", "Deux fois", "Twice", "Zweimal", "Twee keer", "Dos veces", "Due volte");

        // ---------------------------------------------------------- Renommer, effacer une touche (1.8.2)
        Add("L_KeyNumber", "Touche {0}", "Key {0}", "Taste {0}", "Toets {0}", "Tecla {0}", "Tasto {0}");
        Add("L_KeyRenameTitle",
            "Renommer la touche {0}",
            "Rename key {0}",
            "Taste {0} umbenennen",
            "Toets {0} hernoemen",
            "Renombrar la tecla {0}",
            "Rinomina il tasto {0}");
        Add("L_KeyRenameMessage",
            "Seul le nom change : la station et son image restent.",
            "Only the name changes: the station and its picture stay.",
            "Nur der Name ändert sich: Sender und Bild bleiben.",
            "Alleen de naam verandert: de zender en zijn afbeelding blijven.",
            "Solo cambia el nombre: la emisora y su imagen se mantienen.",
            "Cambia solo il nome: la stazione e la sua immagine restano.");
        Add("L_KeyRenameGo", "Renommer", "Rename", "Umbenennen", "Hernoemen", "Renombrar", "Rinomina");
        Add("L_KeyClearConfirm",
            "Effacer la touche {0} ({1}) ?",
            "Clear key {0} ({1})?",
            "Taste {0} ({1}) löschen?",
            "Toets {0} ({1}) wissen?",
            "¿Borrar la tecla {0} ({1})?",
            "Cancellare il tasto {0} ({1})?");
        Add("L_KeyClearGo", "Effacer", "Clear", "Löschen", "Wissen", "Borrar", "Cancella");
        Add("S_KeyRenamed", "Touche {0} renommée.", "Key {0} renamed.", "Taste {0} umbenannt.", "Toets {0} hernoemd.", "Tecla {0} renombrada.", "Tasto {0} rinominato.");
        Add("S_KeyCleared", "Touche {0} effacée.", "Key {0} cleared.", "Taste {0} gelöscht.", "Toets {0} gewist.", "Tecla {0} borrada.", "Tasto {0} cancellato.");
        Add("S_KeyGone",
            "La touche {0} est déjà vide : elle a été modifiée ailleurs.",
            "Key {0} is already empty: it was changed elsewhere.",
            "Taste {0} ist bereits leer: Sie wurde anderswo geändert.",
            "Toets {0} is al leeg: hij werd elders gewijzigd.",
            "La tecla {0} ya está vacía: se cambió en otro lugar.",
            "Il tasto {0} è già vuoto: è stato modificato altrove.");
        Add("L_KeysReorder",
            "Ranger les touches",
            "Reorder the keys",
            "Tasten ordnen",
            "Toetsen ordenen",
            "Ordenar las teclas",
            "Riordina i tasti");
        Add("L_KeysReorderHint",
            "◀ et ▶ déplacent une touche d'une place ; ou appui long sur une touche, puis glisse-la sur une autre : les deux s'échangent. Chaque rangée (1 à 6, puis 7 à 12) se range seule. Les touches de l'enceinte suivent.",
            "◀ and ▶ move a key by one place; or long-press a key, then drag it onto another: the two swap. Each row (1 to 6, then 7 to 12) is reordered on its own. The speaker's keys follow.",
            "◀ und ▶ verschieben eine Taste um einen Platz; oder eine Taste lange drücken und auf eine andere ziehen: Die beiden tauschen. Jede Reihe (1 bis 6, dann 7 bis 12) wird für sich geordnet. Die Tasten des Lautsprechers folgen.",
            "◀ en ▶ verplaatsen een toets één plaats; of houd een toets lang ingedrukt en sleep hem op een andere: de twee wisselen. Elke rij (1 tot 6, dan 7 tot 12) wordt apart geordend. De toetsen van de speaker volgen.",
            "◀ y ▶ mueven una tecla un lugar; o mantén pulsada una tecla y arrástrala sobre otra: las dos se intercambian. Cada fila (1 a 6, luego 7 a 12) se ordena por separado. Las teclas del altavoz siguen.",
            "◀ e ▶ spostano un tasto di un posto; oppure tieni premuto un tasto e trascinalo su un altro: i due si scambiano. Ogni fila (da 1 a 6, poi da 7 a 12) si riordina da sola. I tasti del diffusore seguono.");
        Add("L_KeysDragHint",
            "Pour changer l'ordre : appui long sur une touche, puis glisse-la sur une autre ; les deux s'échangent. Ou « Ranger les touches » pour des flèches.",
            "To change the order: long-press a key, then drag it onto another; the two swap. Or “Reorder the keys” for arrows.",
            "Reihenfolge ändern: eine Taste lange drücken und auf eine andere ziehen; die beiden tauschen. Oder „Tasten ordnen“ für Pfeile.",
            "Volgorde wijzigen: houd een toets lang ingedrukt en sleep hem op een andere; de twee wisselen. Of „Toetsen ordenen” voor pijlen.",
            "Para cambiar el orden: mantén pulsada una tecla y arrástrala sobre otra; las dos se intercambian. O «Ordenar las teclas» para usar flechas.",
            "Per cambiare l'ordine: tieni premuto un tasto e trascinalo su un altro; i due si scambiano. Oppure «Riordina i tasti» per le frecce.");
        Add("L_KeyDropHere",
            "{0} ici",
            "{0} here",
            "{0} hierher",
            "{0} hier",
            "{0} aquí",
            "{0} qui");
        Add("L_KeyDropEmpty",
            "Touche vide",
            "Empty key",
            "Leere Taste",
            "Lege toets",
            "Tecla vacía",
            "Tasto vuoto");
        Add("L_KeyMoveBack",
            "Déplacer d'une place vers la gauche",
            "Move one place left",
            "Einen Platz nach links",
            "Eén plaats naar links",
            "Mover un lugar a la izquierda",
            "Sposta di un posto a sinistra");
        Add("L_KeyMoveForward",
            "Déplacer d'une place vers la droite",
            "Move one place right",
            "Einen Platz nach rechts",
            "Eén plaats naar rechts",
            "Mover un lugar a la derecha",
            "Sposta di un posto a destra");
        Add("S_KeysSwapped",
            "Touches {0} et {1} échangées.",
            "Keys {0} and {1} swapped.",
            "Tasten {0} und {1} getauscht.",
            "Toetsen {0} en {1} gewisseld.",
            "Teclas {0} y {1} intercambiadas.",
            "Tasti {0} e {1} scambiati.");
        Add("S_KeyMoved",
            "Touche {0} déplacée sur la touche {1}.",
            "Key {0} moved to key {1}.",
            "Taste {0} auf Taste {1} verschoben.",
            "Toets {0} verplaatst naar toets {1}.",
            "Tecla {0} movida a la tecla {1}.",
            "Tasto {0} spostato sul tasto {1}.");
        Add("S_KeysReorderNeedsAgent",
            "Cet agent STR ne sait pas encore ranger les touches : mets-le à jour depuis l'application STR sur ordinateur.",
            "This STR agent cannot reorder the keys yet: update it from the STR desktop app.",
            "Dieser STR-Agent kann die Tasten noch nicht ordnen: Aktualisiere ihn über die STR-Desktop-App.",
            "Deze STR-agent kan de toetsen nog niet ordenen: werk hem bij via de STR-desktopapp.",
            "Este agente STR aún no sabe ordenar las teclas: actualízalo desde la aplicación STR de escritorio.",
            "Questo agente STR non sa ancora riordinare i tasti: aggiornalo dall'app STR per computer.");
        Add("S_KeyMoveBoxOnly",
            "La touche {0} n'est connue que de l'enceinte, pas de l'agent STR : elle ne peut pas être déplacée. Enregistre-la à nouveau pour la ranger.",
            "Key {0} is only known to the speaker, not to the STR agent: it cannot be moved. Save it again to reorder it.",
            "Taste {0} kennt nur der Lautsprecher, nicht der STR-Agent: Sie kann nicht verschoben werden. Speichere sie neu, um sie zu ordnen.",
            "Toets {0} is alleen bekend bij de speaker, niet bij de STR-agent: hij kan niet verplaatst worden. Sla hem opnieuw op om hem te ordenen.",
            "La tecla {0} solo la conoce el altavoz, no el agente STR: no se puede mover. Guárdala de nuevo para ordenarla.",
            "Il tasto {0} è noto solo al diffusore, non all'agente STR: non può essere spostato. Salvalo di nuovo per riordinarlo.");
        Add("S_KeyMoveLost",
            "La touche {0} a été vidée pour le déplacement, mais l'agent n'a pas pu la remettre : enregistre-la à nouveau.",
            "Key {0} was cleared for the move, but the agent could not put it back: save it again.",
            "Taste {0} wurde für das Verschieben geleert, aber der Agent konnte sie nicht zurücksetzen: Speichere sie neu.",
            "Toets {0} werd voor het verplaatsen gewist, maar de agent kon hem niet terugzetten: sla hem opnieuw op.",
            "La tecla {0} se vació para moverla, pero el agente no pudo restaurarla: guárdala de nuevo.",
            "Il tasto {0} è stato svuotato per lo spostamento, ma l'agente non ha potuto rimetterlo: salvalo di nuovo.");
        Add("S_AlreadyOnKey",
            "Déjà enregistré sur la touche {0}.",
            "Already stored on key {0}.",
            "Bereits auf Taste {0} gespeichert.",
            "Staat al op toets {0}.",
            "Ya está guardado en la tecla {0}.",
            "Già memorizzata sul tasto {0}.");
        Add("S_AlreadyOnKeyNamed",
            "{0} est déjà sur la touche {1}.",
            "{0} is already on key {1}.",
            "{0} liegt bereits auf Taste {1}.",
            "{0} staat al op toets {1}.",
            "{0} ya está en la tecla {1}.",
            "{0} è già sul tasto {1}.");

        // ---------------------------------------------------------- Paires stéréo et groupe enregistré
        Add("S_StereoCannotExtend",
            "Cette enceinte fait partie d'une paire stéréo : une paire ne peut pas diriger un groupe. Lancez le groupe depuis une autre enceinte, puis ajoutez-y la paire (agent STR 1.6.3 ou plus récent).",
            "This speaker is half of a stereo pair: a pair cannot lead a group. Start the group on another speaker, then add the pair to it (STR agent 1.6.3 or later).",
            "Dieser Lautsprecher gehört zu einem Stereopaar: Ein Paar kann keine Gruppe leiten. Starten Sie die Gruppe auf einem anderen Lautsprecher und fügen Sie dann das Paar hinzu (STR-Agent 1.6.3 oder neuer).",
            "Deze speaker maakt deel uit van een stereopaar: een paar kan geen groep leiden. Start de groep op een andere speaker en voeg het paar daarna toe (STR-agent 1.6.3 of nieuwer).",
            "Este altavoz forma parte de un par estéreo: un par no puede dirigir un grupo. Inicie el grupo en otro altavoz y añada después el par (agente STR 1.6.3 o posterior).",
            "Questo diffusore è metà di una coppia stereo: una coppia non può guidare un gruppo. Avvia il gruppo su un altro diffusore, poi aggiungi la coppia (agente STR 1.6.3 o successivo).");
        Add("L_SavedGroupAsk",
            "Un groupe permanent est enregistré sur cette enceinte. Former un autre groupe peut le remplacer.",
            "A permanent group is saved on this speaker. Forming a different group may replace it.",
            "Auf diesem Lautsprecher ist eine permanente Gruppe gespeichert. Eine andere Gruppe zu bilden kann sie ersetzen.",
            "Op deze speaker is een permanente groep opgeslagen. Een andere groep vormen kan die vervangen.",
            "Hay un grupo permanente guardado en este altavoz. Formar otro grupo puede sustituirlo.",
            "Su questo diffusore è salvato un gruppo permanente. Formare un gruppo diverso potrebbe sostituirlo.");
        Add("L_SavedGroupAskNamed",
            "Un groupe permanent est enregistré sur cette enceinte ({0}). Former un autre groupe peut le remplacer.",
            "A permanent group is saved on this speaker ({0}). Forming a different group may replace it.",
            "Auf diesem Lautsprecher ist eine permanente Gruppe gespeichert ({0}). Eine andere Gruppe zu bilden kann sie ersetzen.",
            "Op deze speaker is een permanente groep opgeslagen ({0}). Een andere groep vormen kan die vervangen.",
            "Hay un grupo permanente guardado en este altavoz ({0}). Formar otro grupo puede sustituirlo.",
            "Su questo diffusore è salvato un gruppo permanente ({0}). Formare un gruppo diverso potrebbe sostituirlo.");
        Add("L_FormAnyway",
            "Former ce groupe quand même",
            "Form this group anyway",
            "Diese Gruppe trotzdem bilden",
            "Deze groep toch vormen",
            "Formar este grupo de todos modos",
            "Forma comunque questo gruppo");
        Add("L_SetAsideAsk",
            "Un groupe ordinaire est enregistré sur cette enceinte. S'il a été formé par-dessus un groupe permanent, l'agent garde ce dernier de côté, et le nouveau groupe permanent le remplacera.",
            "An ordinary group is saved on this speaker. If it was formed on top of a permanent group, the agent keeps that one aside, and the new permanent group will replace it.",
            "Auf diesem Lautsprecher ist eine normale Gruppe gespeichert. Wurde sie über einer permanenten Gruppe gebildet, hält der Agent diese zurück, und die neue permanente Gruppe ersetzt sie.",
            "Op deze speaker is een gewone groep opgeslagen. Werd die gevormd boven op een permanente groep, dan houdt de agent die apart, en de nieuwe permanente groep vervangt haar.",
            "Hay un grupo normal guardado en este altavoz. Si se formó encima de un grupo permanente, el agente lo guarda aparte y el nuevo grupo permanente lo sustituirá.",
            "Su questo diffusore è salvato un gruppo normale. Se è stato formato sopra un gruppo permanente, l'agente tiene quest'ultimo da parte, e il nuovo gruppo permanente lo sostituirà.");
        Add("S_AgentTooOldGroups",
            "L'agent STR de cette enceinte ({0}) est trop ancien pour modifier les groupes : la version {1} ou plus récente est nécessaire. Mettez-le à jour avec l'application STR sur ordinateur.",
            "This speaker's STR agent ({0}) is too old to change groups: version {1} or later is needed. Update it with the STR app on a computer.",
            "Der STR-Agent dieses Lautsprechers ({0}) ist zu alt, um Gruppen zu ändern: Version {1} oder neuer ist nötig. Aktualisieren Sie ihn mit der STR-App am Computer.",
            "De STR-agent van deze speaker ({0}) is te oud om groepen te wijzigen: versie {1} of nieuwer is nodig. Werk hem bij met de STR-app op een computer.",
            "El agente STR de este altavoz ({0}) es demasiado antiguo para cambiar grupos: se necesita la versión {1} o posterior. Actualícelo con la aplicación STR en un ordenador.",
            "L'agente STR di questo diffusore ({0}) è troppo vecchio per modificare i gruppi: serve la versione {1} o successiva. Aggiornalo con l'app STR su un computer.");
        Add("L_AgentTooOldShort", "trop ancien", "too old", "zu alt", "te oud", "demasiado antiguo", "troppo vecchio");
        Add("D_AgentTooOld",
            "trop ancien, {0} minimum",
            "too old, {0} minimum",
            "zu alt, mindestens {0}",
            "te oud, minimaal {0}",
            "demasiado antiguo, mínimo {0}",
            "troppo vecchio, minimo {0}");
        Add("L_AgentOldTitle", "AGENT STR TROP ANCIEN", "STR AGENT TOO OLD", "STR-AGENT ZU ALT", "STR-AGENT TE OUD", "AGENTE STR DEMASIADO ANTIGUO", "AGENTE STR TROPPO VECCHIO");
        Add("L_AgentOldOne",
            "Une enceinte connue a un agent STR antérieur à la version {0}.",
            "One known speaker has an STR agent older than version {0}.",
            "Ein bekannter Lautsprecher hat einen STR-Agenten älter als Version {0}.",
            "Eén bekende speaker heeft een STR-agent ouder dan versie {0}.",
            "Un altavoz conocido tiene un agente STR anterior a la versión {0}.",
            "Un diffusore conosciuto ha un agente STR precedente alla versione {0}.");
        Add("L_AgentOldMany",
            "{0} enceintes connues ont un agent STR antérieur à la version {1}.",
            "{0} known speakers have an STR agent older than version {1}.",
            "{0} bekannte Lautsprecher haben einen STR-Agenten älter als Version {1}.",
            "{0} bekende speakers hebben een STR-agent ouder dan versie {1}.",
            "{0} altavoces conocidos tienen un agente STR anterior a la versión {1}.",
            "{0} diffusori conosciuti hanno un agente STR precedente alla versione {1}.");
        Add("L_AgentOldBody",
            "L'application ne modifie pas les groupes de ces enceintes : un agent plus ancien remplace le groupe permanent enregistré au lieu de le garder. Le reste fonctionne. La mise à jour se fait avec l'application STR sur PC ou Mac.",
            "The app does not change the groups of these speakers: an older agent replaces the saved permanent group instead of keeping it. Everything else works. Updating is done with the STR app on PC or Mac.",
            "Die App ändert die Gruppen dieser Lautsprecher nicht: Ein älterer Agent ersetzt die gespeicherte permanente Gruppe, statt sie zu behalten. Alles andere funktioniert. Das Update erfolgt mit der STR-App auf PC oder Mac.",
            "De app wijzigt de groepen van deze speakers niet: een oudere agent vervangt de opgeslagen permanente groep in plaats van haar te bewaren. De rest werkt. Bijwerken gebeurt met de STR-app op pc of Mac.",
            "La aplicación no cambia los grupos de estos altavoces: un agente más antiguo sustituye el grupo permanente guardado en lugar de conservarlo. Todo lo demás funciona. La actualización se hace con la aplicación STR en PC o Mac.",
            "L'app non modifica i gruppi di questi diffusori: un agente più vecchio sostituisce il gruppo permanente salvato invece di conservarlo. Tutto il resto funziona. L'aggiornamento si fa con l'app STR su PC o Mac.");
        Add("L_AgentOldOpen",
            "Voir comment mettre STR à jour",
            "See how to update STR",
            "So aktualisiert man STR",
            "Zie hoe je STR bijwerkt",
            "Ver cómo actualizar STR",
            "Vedi come aggiornare STR");
        Add("L_AlarmsTitle",
            "RÉVEILS",
            "ALARMS",
            "WECKER",
            "WEKKERS",
            "ALARMAS",
            "SVEGLIE");
        Add("L_AlarmsNoSpeaker",
            "Aucune enceinte sélectionnée.",
            "No speaker selected.",
            "Kein Lautsprecher ausgewählt.",
            "Geen speaker geselecteerd.",
            "Ningún altavoz seleccionado.",
            "Nessun diffusore selezionato.");
        Add("L_AlarmsNoAgent",
            "Les réveils demandent l'agent STR sur cette enceinte.",
            "Alarms need the STR agent on this speaker.",
            "Wecker brauchen den STR-Agenten auf diesem Lautsprecher.",
            "Wekkers hebben de STR-agent op deze speaker nodig.",
            "Las alarmas necesitan el agente STR en este altavoz.",
            "Le sveglie richiedono l'agente STR su questo diffusore.");
        Add("L_AlarmsUnavailable",
            "L'agent STR de cette enceinte ne répond pas pour les réveils. Réessayez avec « Rafraîchir ».",
            "This speaker's STR agent does not answer for alarms. Try again with \"Refresh\".",
            "Der STR-Agent dieses Lautsprechers antwortet nicht für die Wecker. Versuchen Sie es erneut mit „Aktualisieren“.",
            "De STR-agent van deze speaker antwoordt niet voor de wekkers. Probeer opnieuw met \"Vernieuwen\".",
            "El agente STR de este altavoz no responde para las alarmas. Vuelva a intentarlo con «Actualizar».",
            "L'agente STR di questo diffusore non risponde per le sveglie. Riprova con \"Aggiorna\".");
        Add("L_AlarmsNone",
            "Aucun réveil sur cette enceinte.",
            "No alarm on this speaker.",
            "Kein Wecker auf diesem Lautsprecher.",
            "Geen wekker op deze speaker.",
            "Ninguna alarma en este altavoz.",
            "Nessuna sveglia su questo diffusore.");
        Add("L_AlarmOn",
            "Activé",
            "On",
            "Ein",
            "Aan",
            "Activada",
            "Attiva");
        Add("L_AlarmOff",
            "Désactivé",
            "Off",
            "Aus",
            "Uit",
            "Desactivada",
            "Disattivata");
        Add("L_AlarmNext",
            "Prochain réveil : {0}",
            "Next alarm: {0}",
            "Nächster Wecker: {0}",
            "Volgende wekker: {0}",
            "Próxima alarma: {0}",
            "Prossima sveglia: {0}");
        Add("S_AlarmClockUntrusted",
            "L'horloge de l'enceinte n'est pas encore à l'heure : aucun réveil ne sonnera tant qu'elle ne l'est pas.",
            "The speaker's clock is not set yet: no alarm will ring until it is.",
            "Die Uhr des Lautsprechers ist noch nicht gestellt: Kein Wecker klingelt, bevor sie es ist.",
            "De klok van de speaker staat nog niet goed: geen wekker gaat af zolang dat zo is.",
            "El reloj del altavoz aún no está en hora: ninguna alarma sonará hasta que lo esté.",
            "L'orologio del diffusore non è ancora impostato: nessuna sveglia suonerà finché non lo sarà.");
        Add("S_AlarmZoneUnknown",
            "Le fuseau horaire enregistré est inconnu de l'enceinte : aucun réveil n'est programmé.",
            "The saved time zone is unknown to the speaker: no alarm is scheduled.",
            "Die gespeicherte Zeitzone ist dem Lautsprecher unbekannt: Kein Wecker ist geplant.",
            "De opgeslagen tijdzone is onbekend voor de speaker: er is geen wekker gepland.",
            "El altavoz no reconoce la zona horaria guardada: no hay ninguna alarma programada.",
            "Il fuso orario salvato è sconosciuto al diffusore: nessuna sveglia è programmata.");
        Add("L_AlarmZoneUtc",
            "Fuseau horaire de l'enceinte : UTC.",
            "Speaker time zone: UTC.",
            "Zeitzone des Lautsprechers: UTC.",
            "Tijdzone van de speaker: UTC.",
            "Zona horaria del altavoz: UTC.",
            "Fuso orario del diffusore: UTC.");
        Add("L_AlarmZoneUtcFix",
            "Fuseau horaire de l'enceinte : UTC. Celui du téléphone ({0}) sera enregistré avec le prochain réveil.",
            "Speaker time zone: UTC. The phone's ({0}) will be saved with the next alarm.",
            "Zeitzone des Lautsprechers: UTC. Die des Telefons ({0}) wird mit dem nächsten Wecker gespeichert.",
            "Tijdzone van de speaker: UTC. Die van de telefoon ({0}) wordt met de volgende wekker opgeslagen.",
            "Zona horaria del altavoz: UTC. La del teléfono ({0}) se guardará con la próxima alarma.",
            "Fuso orario del diffusore: UTC. Quello del telefono ({0}) verrà salvato con la prossima sveglia.");
        Add("L_AlarmZone",
            "Fuseau horaire de l'enceinte : {0}",
            "Speaker time zone: {0}",
            "Zeitzone des Lautsprechers: {0}",
            "Tijdzone van de speaker: {0}",
            "Zona horaria del altavoz: {0}",
            "Fuso orario del diffusore: {0}");
        Add("L_AlarmNew",
            "NOUVEAU RÉVEIL",
            "NEW ALARM",
            "NEUER WECKER",
            "NIEUWE WEKKER",
            "NUEVA ALARMA",
            "NUOVA SVEGLIA");
        Add("L_AlarmEdit",
            "RÉVEIL DE {0}",
            "ALARM AT {0}",
            "WECKER UM {0}",
            "WEKKER OM {0}",
            "ALARMA DE LAS {0}",
            "SVEGLIA ALLE {0}");
        Add("S_AlarmNoDay",
            "Choisissez au moins un jour.",
            "Pick at least one day.",
            "Wählen Sie mindestens einen Tag.",
            "Kies minstens één dag.",
            "Elija al menos un día.",
            "Scegli almeno un giorno.");
        Add("S_AlarmIncomplete",
            "Choisissez l'heure et la touche.",
            "Pick the time and the key.",
            "Wählen Sie Uhrzeit und Taste.",
            "Kies het uur en de toets.",
            "Elija la hora y la tecla.",
            "Scegli l'ora e il tasto.");
        Add("S_AlarmAdded",
            "Réveil de {0} ajouté.",
            "Alarm at {0} added.",
            "Wecker um {0} hinzugefügt.",
            "Wekker om {0} toegevoegd.",
            "Alarma de las {0} añadida.",
            "Sveglia alle {0} aggiunta.");
        Add("S_AlarmSaved",
            "Réveil de {0} enregistré.",
            "Alarm at {0} saved.",
            "Wecker um {0} gespeichert.",
            "Wekker om {0} opgeslagen.",
            "Alarma de las {0} guardada.",
            "Sveglia alle {0} salvata.");
        Add("S_AlarmFull",
            "Cette enceinte a déjà huit réveils, le maximum.",
            "This speaker already has eight alarms, the maximum.",
            "Dieser Lautsprecher hat bereits acht Wecker, das Maximum.",
            "Deze speaker heeft al acht wekkers, het maximum.",
            "Este altavoz ya tiene ocho alarmas, el máximo.",
            "Questo diffusore ha già otto sveglie, il massimo.");
        Add("S_AlarmGone",
            "Ce réveil a été supprimé ailleurs entre-temps. La liste est à jour.",
            "This alarm was deleted elsewhere in the meantime. The list is up to date.",
            "Dieser Wecker wurde inzwischen anderswo gelöscht. Die Liste ist aktuell.",
            "Deze wekker werd intussen elders verwijderd. De lijst is bijgewerkt.",
            "Esta alarma se eliminó en otro lugar mientras tanto. La lista está actualizada.",
            "Nel frattempo questa sveglia è stata eliminata altrove. L'elenco è aggiornato.");
        Add("L_AlarmDelete",
            "Supprimer ce réveil",
            "Delete this alarm",
            "Diesen Wecker löschen",
            "Deze wekker verwijderen",
            "Eliminar esta alarma",
            "Elimina questa sveglia");
        Add("L_AlarmDeleteAsk",
            "Supprimer le réveil de {0} ?",
            "Delete the alarm at {0}?",
            "Den Wecker um {0} löschen?",
            "De wekker om {0} verwijderen?",
            "¿Eliminar la alarma de las {0}?",
            "Eliminare la sveglia delle {0}?");
        Add("S_AlarmDeleted",
            "Réveil supprimé.",
            "Alarm deleted.",
            "Wecker gelöscht.",
            "Wekker verwijderd.",
            "Alarma eliminada.",
            "Sveglia eliminata.");
        Add("S_AlarmConflict",
            "Les réveils changent sans cesse ailleurs : rien n'a été enregistré. Réessayez.",
            "The alarms keep changing elsewhere: nothing was saved. Try again.",
            "Die Wecker ändern sich ständig anderswo: Nichts wurde gespeichert. Versuchen Sie es erneut.",
            "De wekkers veranderen voortdurend elders: er is niets opgeslagen. Probeer opnieuw.",
            "Las alarmas cambian sin cesar en otro lugar: no se guardó nada. Vuelva a intentarlo.",
            "Le sveglie continuano a cambiare altrove: non è stato salvato nulla. Riprova.");
        Add("S_AlarmRefused",
            "L'enceinte a refusé : {0}",
            "The speaker refused: {0}",
            "Der Lautsprecher hat abgelehnt: {0}",
            "De speaker weigerde: {0}",
            "El altavoz lo rechazó: {0}",
            "Il diffusore ha rifiutato: {0}");
        Add("S_StartVolumeOff",
            "Volume de départ désactivé.",
            "Start volume switched off.",
            "Startlautstärke ausgeschaltet.",
            "Startvolume uitgeschakeld.",
            "Volumen de inicio desactivado.",
            "Volume di avvio disattivato.");
        Add("S_StartVolumeSet",
            "Volume de départ réglé à {0}.",
            "Start volume set to {0}.",
            "Startlautstärke auf {0} gesetzt.",
            "Startvolume ingesteld op {0}.",
            "Volumen de inicio ajustado a {0}.",
            "Volume di avvio impostato a {0}.");
        Add("L_AlarmAutoOffNever",
            "Jamais",
            "Never",
            "Nie",
            "Nooit",
            "Nunca",
            "Mai");
        Add("L_AlarmAutoOffMinutes",
            "Après {0} min",
            "After {0} min",
            "Nach {0} Min.",
            "Na {0} min",
            "Tras {0} min",
            "Dopo {0} min");
        Add("L_AlarmSnoozeMinutes",
            "{0} min",
            "{0} min",
            "{0} Min.",
            "{0} min",
            "{0} min",
            "{0} min");
        Add("L_AlarmKey",
            "Touche {0}",
            "Key {0}",
            "Taste {0}",
            "Toets {0}",
            "Tecla {0}",
            "Tasto {0}");
        Add("L_AlarmKeyEmpty",
            "vide",
            "empty",
            "leer",
            "leeg",
            "vacía",
            "vuoto");
        Add("L_AlarmEveryDay",
            "Tous les jours",
            "Every day",
            "Täglich",
            "Elke dag",
            "Todos los días",
            "Tutti i giorni");
        Add("L_AlarmWeekdays",
            "Du lundi au vendredi",
            "Monday to Friday",
            "Montag bis Freitag",
            "Maandag tot vrijdag",
            "De lunes a viernes",
            "Dal lunedì al venerdì");
        Add("L_AlarmDaysWork", "Lun → Ven", "Mon → Fri", "Mo → Fr", "Ma → Vr", "Lun → Vie", "Lun → Ven");
        Add("L_AlarmDaysWeekend", "Week-end", "Weekend", "Wochenende", "Weekend", "Fin de semana", "Weekend");
        Add("L_AlarmDaysAll", "Tous les jours", "Every day", "Täglich", "Elke dag", "Todos los días", "Tutti i giorni");
        Add("L_AlarmWeekend",
            "Le week-end",
            "Weekends",
            "Am Wochenende",
            "In het weekend",
            "Fines de semana",
            "Fine settimana");
        Add("L_AlarmOffAt",
            "Arrêt à {0}, réglé depuis la page téléphone de STR : il est conservé.",
            "Switches off at {0}, set from the STR phone page: it is kept.",
            "Schaltet um {0} ab, auf der STR-Telefonseite eingestellt: bleibt erhalten.",
            "Schakelt uit om {0}, ingesteld via de STR-telefoonpagina: blijft behouden.",
            "Se apaga a las {0}, ajustado desde la página de teléfono de STR: se conserva.",
            "Si spegne alle {0}, impostato dalla pagina STR del telefono: viene mantenuto.");
        Add("L_AlarmAdd",
            "Ajouter un réveil",
            "Add an alarm",
            "Wecker hinzufügen",
            "Wekker toevoegen",
            "Añadir una alarma",
            "Aggiungi una sveglia");
        Add("L_AlarmHour",
            "Heure",
            "Hour",
            "Stunde",
            "Uur",
            "Hora",
            "Ora");
        Add("L_AlarmDays",
            "Jours",
            "Days",
            "Tage",
            "Dagen",
            "Días",
            "Giorni");
        Add("L_DayMonday",
            "Lun",
            "Mon",
            "Mo",
            "Ma",
            "Lun",
            "Lun");
        Add("L_DayTuesday",
            "Mar",
            "Tue",
            "Di",
            "Di",
            "Mar",
            "Mar");
        Add("L_DayWednesday",
            "Mer",
            "Wed",
            "Mi",
            "Wo",
            "Mié",
            "Mer");
        Add("L_DayThursday",
            "Jeu",
            "Thu",
            "Do",
            "Do",
            "Jue",
            "Gio");
        Add("L_DayFriday",
            "Ven",
            "Fri",
            "Fr",
            "Vr",
            "Vie",
            "Ven");
        Add("L_DaySaturday",
            "Sam",
            "Sat",
            "Sa",
            "Za",
            "Sáb",
            "Sab");
        Add("L_DaySunday",
            "Dim",
            "Sun",
            "So",
            "Zo",
            "Dom",
            "Dom");
        Add("L_AlarmKeyTitle",
            "Touche jouée",
            "Key to play",
            "Gespielte Taste",
            "Gespeelde toets",
            "Tecla que suena",
            "Tasto da riprodurre");
        Add("L_AlarmUseVolume",
            "Régler le volume du réveil",
            "Set the alarm volume",
            "Weckerlautstärke einstellen",
            "Volume van de wekker instellen",
            "Ajustar el volumen de la alarma",
            "Imposta il volume della sveglia");
        Add("L_AlarmAutoOffTitle",
            "Arrêt automatique",
            "Automatic switch-off",
            "Automatisch ausschalten",
            "Automatisch uitschakelen",
            "Apagado automático",
            "Spegnimento automatico");
        Add("L_AlarmSnoozeTitle",
            "Répétition",
            "Snooze",
            "Schlummern",
            "Sluimeren",
            "Repetición",
            "Posticipa");
        Add("L_AlarmSnoozeNote",
            "La répétition ne sert que si une touche de la télécommande (pouce ou AUX) répète le réveil : voir « Touche de répétition » plus bas.",
            "Snooze only works if a remote key (thumbs or AUX) snoozes the alarm: see \"Snooze key\" below.",
            "Schlummern wirkt nur, wenn eine Taste der Fernbedienung (Daumen oder AUX) den Wecker schlummern lässt: siehe „Schlummertaste“ weiter unten.",
            "Sluimeren werkt alleen als een toets van de afstandsbediening (duim of AUX) de wekker laat sluimeren: zie \"Sluimertoets\" hieronder.",
            "La repetición solo funciona si una tecla del mando (pulgar o AUX) repite la alarma: ver «Tecla de repetición» más abajo.",
            "Il posticipo funziona solo se un tasto del telecomando (pollici o AUX) posticipa la sveglia: vedi \"Tasto posticipa\" più sotto.");
        Add("L_AlarmEnabled",
            "Réveil activé",
            "Alarm on",
            "Wecker aktiv",
            "Wekker aan",
            "Alarma activada",
            "Sveglia attiva");
        Add("L_AlarmSave",
            "Enregistrer",
            "Save",
            "Speichern",
            "Opslaan",
            "Guardar",
            "Salva");
        Add("L_StartVolumeTitle",
            "VOLUME DE DÉPART",
            "START VOLUME",
            "STARTLAUTSTÄRKE",
            "STARTVOLUME",
            "VOLUMEN DE INICIO",
            "VOLUME DI AVVIO");
        Add("L_StartVolumeUse",
            "Démarrer toujours à ce volume",
            "Always start at this volume",
            "Immer mit dieser Lautstärke starten",
            "Altijd op dit volume starten",
            "Empezar siempre con este volumen",
            "Parti sempre con questo volume");
        Add("L_StartVolumeNote",
            "Le niveau que prend l'enceinte quand on l'allume et qu'elle se met à jouer. Un volume réglé pendant l'écoute n'est jamais modifié.",
            "The level the speaker takes when it is switched on and starts playing. A volume set while listening is never changed.",
            "Die Lautstärke, die der Lautsprecher beim Einschalten annimmt, sobald er spielt. Eine während des Hörens eingestellte Lautstärke wird nie geändert.",
            "Het niveau dat de speaker krijgt wanneer hij wordt aangezet en begint te spelen. Een volume dat tijdens het luisteren is ingesteld, wordt nooit gewijzigd.",
            "El nivel que toma el altavoz al encenderlo y empezar a sonar. Un volumen ajustado durante la escucha nunca se modifica.",
            "Il livello che il diffusore assume quando viene acceso e inizia a suonare. Un volume regolato durante l'ascolto non viene mai modificato.");
        Add("L_StartVolumeSave",
            "Enregistrer le volume de départ",
            "Save the start volume",
            "Startlautstärke speichern",
            "Startvolume opslaan",
            "Guardar el volumen de inicio",
            "Salva il volume di avvio");
        Add("L_SnoozeKeysTitle",
            "TOUCHE DE RÉPÉTITION",
            "SNOOZE KEY",
            "SCHLUMMERTASTE",
            "SLUIMERTOETS",
            "TECLA DE REPETICIÓN",
            "TASTO POSTICIPA");
        Add("L_SnoozeKeysNote",
            "La touche cochée répète un réveil qui sonne, après le délai choisi pour ce réveil. Hors réveil, un pouce ne fait rien ; AUX passe comme d'habitude sur l'entrée AUX.",
            "The ticked key snoozes a ringing alarm, for the delay chosen for that alarm. Outside an alarm, a thumbs key does nothing; AUX switches to the AUX input as usual.",
            "Die angehakte Taste lässt einen klingelnden Wecker schlummern, für die bei diesem Wecker gewählte Dauer. Außerhalb eines Weckers tut eine Daumentaste nichts; AUX schaltet wie gewohnt auf den AUX-Eingang.",
            "De aangevinkte toets laat een afgaande wekker sluimeren, voor de tijd die voor die wekker is gekozen. Buiten een wekker doet een duimtoets niets; AUX schakelt zoals gewoonlijk naar de AUX-ingang.",
            "La tecla marcada repite una alarma que suena, tras el tiempo elegido para esa alarma. Fuera de una alarma, un pulgar no hace nada; AUX cambia como siempre a la entrada AUX.",
            "Il tasto spuntato posticipa una sveglia che suona, del tempo scelto per quella sveglia. Fuori da una sveglia, un tasto pollice non fa nulla; AUX passa come sempre all'ingresso AUX.");
        Add("L_SnoozeKeyAux",
            "AUX",
            "AUX",
            "AUX",
            "AUX",
            "AUX",
            "AUX");
        Add("L_SnoozeKeyThumbsUp",
            "Pouce levé 👍",
            "Thumbs up 👍",
            "Daumen hoch 👍",
            "Duim omhoog 👍",
            "Pulgar arriba 👍",
            "Pollice su 👍");
        Add("L_SnoozeKeyThumbsDown",
            "Pouce baissé 👎",
            "Thumbs down 👎",
            "Daumen runter 👎",
            "Duim omlaag 👎",
            "Pulgar abajo 👎",
            "Pollice giù 👎");
        Add("L_SnoozeKeyCurrent",
            "{0} (aujourd'hui : {1})",
            "{0} (now: {1})",
            "{0} (derzeit: {1})",
            "{0} (nu: {1})",
            "{0} (ahora: {1})",
            "{0} (ora: {1})");
        Add("L_SnoozeKeysSave",
            "Enregistrer la touche de répétition",
            "Save the snooze key",
            "Schlummertaste speichern",
            "Sluimertoets opslaan",
            "Guardar la tecla de repetición",
            "Salva il tasto posticipa");
        Add("S_SnoozeKeyReplaces",
            "{0} : la répétition remplacera « {1} ».",
            "{0}: snooze will replace \"{1}\".",
            "{0}: Schlummern ersetzt „{1}“.",
            "{0}: sluimeren vervangt \"{1}\".",
            "{0}: la repetición sustituirá «{1}».",
            "{0}: il posticipo sostituirà \"{1}\".");
        Add("S_SnoozeKeysSaved",
            "Répétition du réveil enregistrée sur : {0}.",
            "Snooze saved on: {0}.",
            "Schlummern gespeichert auf: {0}.",
            "Sluimeren opgeslagen op: {0}.",
            "Repetición guardada en: {0}.",
            "Posticipo salvato su: {0}.");
        Add("S_SnoozeKeysNone",
            "Plus aucune touche ne répète le réveil.",
            "No key snoozes the alarm any more.",
            "Keine Taste lässt den Wecker mehr schlummern.",
            "Geen enkele toets laat de wekker nog sluimeren.",
            "Ya ninguna tecla repite la alarma.",
            "Nessun tasto posticipa più la sveglia.");
        Add("L_KeyActionSnooze",
            "répéter le réveil",
            "snooze",
            "Schlummern",
            "sluimeren",
            "repetir la alarma",
            "posticipa");
        Add("L_KeyActionSleep",
            "minuterie de sommeil",
            "sleep timer",
            "Einschlaftimer",
            "slaaptimer",
            "temporizador de apagado",
            "timer di spegnimento");
        Add("L_KeyActionSleepFixed",
            "minuterie {0} min",
            "sleep timer {0} min",
            "Einschlaftimer {0} Min.",
            "slaaptimer {0} min",
            "temporizador {0} min",
            "timer {0} min");
        Add("L_KeyActionBassUp",
            "graves +",
            "bass +",
            "Bass +",
            "bas +",
            "graves +",
            "bassi +");
        Add("L_KeyActionBassDown",
            "graves −",
            "bass −",
            "Bass −",
            "bas −",
            "graves −",
            "bassi −");
        Add("L_KeyActionShuffle",
            "lecture aléatoire Spotify",
            "Spotify shuffle",
            "Spotify-Zufallswiedergabe",
            "Spotify shuffle",
            "aleatorio de Spotify",
            "riproduzione casuale Spotify");
        Add("L_KeyActionRepeat",
            "répétition Spotify",
            "Spotify repeat",
            "Spotify-Wiederholung",
            "Spotify herhalen",
            "repetición de Spotify",
            "ripetizione Spotify");

        // ---------------------------------------------------------- Garder ce qui joue
        Add("L_KeepPlaying",
            "Garder ce qui joue sur une touche",
            "Keep what's playing on a key",
            "Laufendes auf eine Taste legen",
            "Wat nu speelt op een toets zetten",
            "Guardar lo que suena en una tecla",
            "Salva su un tasto ciò che suona");
        Add("L_KeepPlayingTitle", "Sur quelle touche ?", "On which key?", "Auf welche Taste?", "Op welke toets?", "¿En qué tecla?", "Su quale tasto?");
        Add("S_NeedAgentKeep",
            "Garder ce qui joue demande l'agent STR.",
            "Keeping what's playing needs the STR agent.",
            "Laufendes zu speichern erfordert den STR-Agenten.",
            "Bewaren wat nu speelt vereist de STR-agent.",
            "Guardar lo que suena requiere el agente STR.",
            "Per salvare ciò che suona serve l'agente STR.");
        Add("S_Kept",
            "{0} : enregistré sur la touche {1}",
            "{0} saved to key {1}",
            "{0} auf Taste {1} gespeichert",
            "{0} opgeslagen op toets {1}",
            "{0}: guardado en la tecla {1}",
            "{0} salvata sul tasto {1}");
        Add("S_KeptAlready",
            "{0} est déjà sur la touche {1}",
            "{0} is already on key {1}",
            "{0} liegt bereits auf Taste {1}",
            "{0} staat al op toets {1}",
            "{0} ya está en la tecla {1}",
            "{0} è già sul tasto {1}");
        Add("S_NothingToKeep",
            "Ce qui joue ne peut pas être gardé sur une touche (veille, AUX ou Bluetooth).",
            "What's playing cannot be kept on a key (standby, AUX or Bluetooth).",
            "Das Laufende lässt sich nicht auf eine Taste legen (Standby, AUX oder Bluetooth).",
            "Wat nu speelt kan niet op een toets worden gezet (stand-by, AUX of Bluetooth).",
            "Lo que suena no se puede guardar en una tecla (reposo, AUX o Bluetooth).",
            "Ciò che suona non può essere salvato su un tasto (standby, AUX o Bluetooth).");
        Add("S_GroupMutePartly",
            "Sourdine : ces enceintes n'ont pas suivi : {0}",
            "Mute: these speakers did not follow: {0}",
            "Stumm: Diese Lautsprecher sind nicht gefolgt: {0}",
            "Dempen: deze speakers volgden niet: {0}",
            "Silencio: estos altavoces no siguieron: {0}",
            "Muto: questi diffusori non hanno seguito: {0}");
        Add("L_StreamingTitle",
            "Spotify & Deezer",
            "Spotify & Deezer",
            "Spotify & Deezer",
            "Spotify & Deezer",
            "Spotify y Deezer",
            "Spotify e Deezer");
        Add("L_StreamingCardNote",
            "Le compte Spotify de l'enceinte, Deezer, et une playlist sur une touche.",
            "The speaker's Spotify account, Deezer, and a playlist on a key.",
            "Das Spotify-Konto des Lautsprechers, Deezer und eine Playlist auf einer Taste.",
            "Het Spotify-account van de speaker, Deezer en een afspeellijst op een toets.",
            "La cuenta de Spotify del altavoz, Deezer y una lista en una tecla.",
            "L'account Spotify del diffusore, Deezer e una playlist su un tasto.");
        Add("L_StreamingOpen",
            "Ouvrir",
            "Open",
            "Öffnen",
            "Openen",
            "Abrir",
            "Apri");
        Add("L_Back",
            "Retour",
            "Back",
            "Zurück",
            "Terug",
            "Atrás",
            "Indietro");
        Add("L_Beta",
            "Bêta",
            "Beta",
            "Beta",
            "Bèta",
            "Beta",
            "Beta");
        Add("L_Paste",
            "Coller",
            "Paste",
            "Einfügen",
            "Plakken",
            "Pegar",
            "Incolla");
        Add("S_StreamingNeedsAgent",
            "Cette page demande l'agent STR sur l'enceinte.",
            "This page needs the STR agent on the speaker.",
            "Diese Seite braucht den STR-Agenten auf dem Lautsprecher.",
            "Deze pagina heeft de STR-agent op de speaker nodig.",
            "Esta página necesita el agente STR en el altavoz.",
            "Questa pagina richiede l'agente STR sul diffusore.");
        Add("L_SpotifyHowTo",
            "Aucune connexion à faire ici : le compte arrive sur l'enceinte quand on la choisit dans Spotify. Ouvre Spotify, touche l'icône des appareils, choisis l'entrée de l'enceinte qui se termine par « (STR) » et lance une playlist.",
            "There is no sign-in here: the account reaches the speaker when you pick it in Spotify. Open Spotify, tap the devices icon, choose the speaker's entry ending in \"(STR)\" and start a playlist.",
            "Hier gibt es keine Anmeldung: Das Konto kommt auf den Lautsprecher, wenn du ihn in Spotify auswählst. Öffne Spotify, tippe auf das Gerätesymbol, wähle den Eintrag des Lautsprechers mit „(STR)“ am Ende und starte eine Playlist.",
            "Hier hoef je niet in te loggen: het account komt op de speaker als je hem in Spotify kiest. Open Spotify, tik op het apparatenicoon, kies de ingang van de speaker die eindigt op „(STR)” en start een afspeellijst.",
            "Aquí no hay que iniciar sesión: la cuenta llega al altavoz cuando lo eliges en Spotify. Abre Spotify, toca el icono de dispositivos, elige la entrada del altavoz que termina en «(STR)» e inicia una lista.",
            "Qui non serve accedere: l'account arriva sul diffusore quando lo scegli in Spotify. Apri Spotify, tocca l'icona dei dispositivi, scegli la voce del diffusore che termina con «(STR)» e avvia una playlist.");
        Add("L_SpotifyPremiumNote",
            "Les touches Spotify demandent Spotify Premium.",
            "Spotify keys need Spotify Premium.",
            "Spotify-Tasten brauchen Spotify Premium.",
            "Spotify-toetsen vereisen Spotify Premium.",
            "Las teclas de Spotify necesitan Spotify Premium.",
            "I tasti Spotify richiedono Spotify Premium.");
        Add("L_SpotifyOpen",
            "Ouvrir Spotify",
            "Open Spotify",
            "Spotify öffnen",
            "Spotify openen",
            "Abrir Spotify",
            "Apri Spotify");
        Add("L_SpotifyPlanPremium",
            "Premium",
            "Premium",
            "Premium",
            "Premium",
            "Premium",
            "Premium");
        Add("L_SpotifyPlanFree",
            "gratuit",
            "free",
            "kostenlos",
            "gratis",
            "gratuita",
            "gratuito");
        Add("S_SpotifyAccount",
            "Compte connecté sur l'enceinte : {0}",
            "Account on the speaker: {0}",
            "Konto auf dem Lautsprecher: {0}",
            "Account op de speaker: {0}",
            "Cuenta en el altavoz: {0}",
            "Account sul diffusore: {0}");
        Add("S_SpotifyAccountPlan",
            "Compte connecté sur l'enceinte : {0} ({1})",
            "Account on the speaker: {0} ({1})",
            "Konto auf dem Lautsprecher: {0} ({1})",
            "Account op de speaker: {0} ({1})",
            "Cuenta en el altavoz: {0} ({1})",
            "Account sul diffusore: {0} ({1})");
        Add("S_SpotifyNoAccount",
            "Aucun compte Spotify n'est encore connecté au Spotify de STR sur cette enceinte.",
            "No Spotify account has reached STR's Spotify on this speaker yet.",
            "Mit dem Spotify von STR auf diesem Lautsprecher ist noch kein Spotify-Konto verbunden.",
            "Er is nog geen Spotify-account verbonden met de Spotify van STR op deze speaker.",
            "Todavía no hay ninguna cuenta de Spotify conectada al Spotify de STR en este altavoz.",
            "Nessun account Spotify è ancora collegato allo Spotify di STR su questo diffusore.");
        Add("S_SpotifyNoEngine",
            "Le Spotify de STR ne répond pas sur cette enceinte.",
            "STR's Spotify does not answer on this speaker.",
            "Das Spotify von STR antwortet auf diesem Lautsprecher nicht.",
            "De Spotify van STR antwoordt niet op deze speaker.",
            "El Spotify de STR no responde en este altavoz.",
            "Lo Spotify di STR non risponde su questo diffusore.");
        Add("S_SpotifyNotInstalled",
            "Spotify n'est pas installé sur ce téléphone.",
            "Spotify is not installed on this phone.",
            "Spotify ist auf diesem Telefon nicht installiert.",
            "Spotify is niet geïnstalleerd op deze telefoon.",
            "Spotify no está instalado en este teléfono.",
            "Spotify non è installato su questo telefono.");
        Add("S_SpotifyRefused",
            "Spotify refuse de diffuser ce compte sur (STR). Si l'enceinte affiche aussi sa propre entrée Spotify, sans (STR), celle-ci peut encore le lire.",
            "Spotify won't stream this account on (STR). If the speaker also shows its own Spotify entry, without (STR), that one may still play it.",
            "Spotify sperrt dieses Konto für (STR). Zeigt der Lautsprecher auch seinen eigenen Spotify-Eintrag ohne (STR), kann dieser es eventuell noch spielen.",
            "Spotify streamt dit account niet op (STR). Toont de speaker ook zijn eigen Spotify-ingang, zonder (STR), dan kan die het misschien nog afspelen.",
            "Spotify no reproduce esta cuenta en (STR). Si el altavoz muestra también su propia entrada de Spotify, sin (STR), esa puede que aún la reproduzca.",
            "Spotify non riproduce questo account su (STR). Se il diffusore mostra anche la propria voce Spotify, senza (STR), quella potrebbe ancora riprodurlo.");
        Add("S_SpotifyRefusedNamed",
            "Spotify refuse de diffuser le compte {0} sur (STR). Si l'enceinte affiche aussi sa propre entrée Spotify, sans (STR), celle-ci peut encore le lire.",
            "Spotify won't stream the account {0} on (STR). If the speaker also shows its own Spotify entry, without (STR), that one may still play it.",
            "Spotify sperrt das Konto {0} für (STR). Zeigt der Lautsprecher auch seinen eigenen Spotify-Eintrag ohne (STR), kann dieser es eventuell noch spielen.",
            "Spotify streamt het account {0} niet op (STR). Toont de speaker ook zijn eigen Spotify-ingang, zonder (STR), dan kan die het misschien nog afspelen.",
            "Spotify no reproduce la cuenta {0} en (STR). Si el altavoz muestra también su propia entrada de Spotify, sin (STR), esa puede que aún la reproduzca.",
            "Spotify non riproduce l'account {0} su (STR). Se il diffusore mostra anche la propria voce Spotify, senza (STR), quella potrebbe ancora riprodurlo.");
        Add("S_SpotifyRefusedFree",
            "Spotify refuse de diffuser ce compte sur (STR), car c'est un compte gratuit.",
            "Spotify won't stream this account on (STR) because it is a free account.",
            "Spotify sperrt dieses Konto für (STR), weil es ein kostenloses Konto ist.",
            "Spotify streamt dit account niet op (STR), omdat het een gratis account is.",
            "Spotify no reproduce esta cuenta en (STR) porque es una cuenta gratuita.",
            "Spotify non riproduce questo account su (STR) perché è un account gratuito.");
        Add("S_SpotifyRefusedFreeNamed",
            "Spotify refuse de diffuser le compte {0} sur (STR), car c'est un compte gratuit.",
            "Spotify won't stream the account {0} on (STR) because it is a free account.",
            "Spotify sperrt das Konto {0} für (STR), weil es ein kostenloses Konto ist.",
            "Spotify streamt het account {0} niet op (STR), omdat het een gratis account is.",
            "Spotify no reproduce la cuenta {0} en (STR) porque es una cuenta gratuita.",
            "Spotify non riproduce l'account {0} su (STR) perché è un account gratuito.");
        Add("S_SpotifyRefusedWhy",
            "Spotify refuse certains comptes sur des lecteurs comme (STR), même avec Premium. C'est une règle de Spotify, pas une panne de l'enceinte.",
            "Spotify refuses some accounts on players like (STR), even with Premium. This is Spotify's rule, not a fault of your speaker.",
            "Spotify sperrt manche Konten für Player wie (STR), auch mit Premium. Das ist eine Regel von Spotify, kein Fehler deines Lautsprechers.",
            "Spotify weigert sommige accounts op spelers zoals (STR), ook met Premium. Dat is een regel van Spotify, geen fout van je speaker.",
            "Spotify rechaza algunas cuentas en reproductores como (STR), incluso con Premium. Es una norma de Spotify, no un fallo de tu altavoz.",
            "Spotify rifiuta alcuni account su lettori come (STR), anche con Premium. È una regola di Spotify, non un guasto del diffusore.");
        Add("S_SpotifyRefusedTry",
            "Pour vérifier, lance une fois la lecture depuis un autre compte Spotify sur l'entrée qui se termine par (STR). Si celui-ci joue, Spotify refuse seulement ce compte.",
            "To check, play once from another Spotify account on the entry ending in (STR). If that one plays, Spotify refuses only this account.",
            "Zum Prüfen spiele einmal mit einem anderen Spotify-Konto auf dem Eintrag mit (STR) am Ende. Wenn das spielt, sperrt Spotify nur dieses Konto.",
            "Om het te controleren speel je één keer af vanaf een ander Spotify-account op de ingang die eindigt op (STR). Speelt dat wel, dan weigert Spotify alleen dit account.",
            "Para comprobarlo, reproduce una vez desde otra cuenta de Spotify en la entrada que termina en (STR). Si esa suena, Spotify solo rechaza esta cuenta.",
            "Per verificare, avvia una volta la riproduzione da un altro account Spotify sulla voce che termina con (STR). Se quello suona, Spotify rifiuta solo questo account.");
        Add("S_SpotifyRefusedFreeWhy",
            "Spotify sur (STR) ne joue qu'avec Spotify Premium.",
            "Spotify on (STR) only plays with Spotify Premium.",
            "Spotify auf (STR) spielt nur mit Spotify Premium.",
            "Spotify op (STR) speelt alleen met Spotify Premium.",
            "Spotify en (STR) solo suena con Spotify Premium.",
            "Spotify su (STR) suona solo con Spotify Premium.");
        Add("S_SpotifyRefusedFreeTry",
            "Si ce compte passe à Premium, redémarre ensuite l'enceinte. Ou lance une fois la lecture depuis un compte Premium sur l'entrée de l'enceinte qui se termine par (STR), puis enregistre à nouveau les touches Spotify.",
            "If you upgrade this account to Premium, restart the speaker afterwards. Or play once from a Premium account on the speaker's entry ending in (STR), then save your Spotify keys again.",
            "Wenn du dieses Konto auf Premium umstellst, starte den Lautsprecher danach neu. Oder spiele einmal mit einem Premium-Konto auf dem Eintrag des Lautsprechers mit (STR) am Ende und speichere deine Spotify-Tasten danach neu.",
            "Zet je dit account om naar Premium, start de speaker daarna opnieuw. Of speel één keer af vanaf een Premium-account op de ingang van de speaker die eindigt op (STR) en sla daarna je Spotify-toetsen opnieuw op.",
            "Si pasas esta cuenta a Premium, reinicia después el altavoz. O reproduce una vez desde una cuenta Premium en la entrada del altavoz que termina en (STR) y guarda de nuevo tus teclas de Spotify.",
            "Se passi questo account a Premium, riavvia poi il diffusore. Oppure avvia una volta la riproduzione da un account Premium sulla voce del diffusore che termina con (STR), poi salva di nuovo i tasti Spotify.");
        Add("L_DeezerNote",
            "Une nouvelle connexion à Deezer n'est pas possible sans le cloud Bose. Un compte Deezer déjà relié à cette enceinte continue de fonctionner : les liens et les touches Deezer y jouent. Sinon, Deezer s'écoute depuis le téléphone en Bluetooth.",
            "A new Deezer sign-in is not possible without the Bose cloud. A Deezer account that was linked to this speaker before keeps working: Deezer links and keys play on it. Otherwise play Deezer from your phone over Bluetooth.",
            "Eine neue Deezer-Anmeldung ist ohne die Bose-Cloud nicht möglich. Ein Deezer-Konto, das schon vorher mit diesem Lautsprecher verbunden war, funktioniert weiter: Deezer-Links und -Tasten spielen darauf. Sonst spielst du Deezer vom Handy über Bluetooth ab.",
            "Een nieuwe Deezer-aanmelding is zonder de Bose-cloud niet mogelijk. Een Deezer-account dat al eerder aan deze speaker gekoppeld was, blijft werken: Deezer-links en -toetsen spelen erop af. Speel Deezer anders vanaf je telefoon af via Bluetooth.",
            "No es posible iniciar una nueva sesión en Deezer sin la nube de Bose. Una cuenta de Deezer que ya estaba vinculada a este altavoz sigue funcionando: los enlaces y las teclas de Deezer suenan en él. Si no, reproduce Deezer desde tu móvil por Bluetooth.",
            "Un nuovo accesso a Deezer non è possibile senza il cloud Bose. Un account Deezer già collegato a questo diffusore continua a funzionare: i link e i tasti Deezer suonano su di esso. Altrimenti ascolta Deezer dal telefono via Bluetooth.");
        Add("L_SpotifyThumbsNote",
            "Télécommande : pendant que le Spotify de STR joue, pouce levé ajoute le titre en cours à tes Titres likés, pouce baissé l'en retire. Un pouce choisi comme touche de répétition des réveils garde ce rôle.",
            "Remote: while STR's Spotify plays, thumbs up adds the playing song to your Liked Songs and thumbs down removes it. A thumb chosen as the alarms' snooze key keeps that role.",
            "Fernbedienung: Während das Spotify von STR spielt, fügt Daumen hoch den laufenden Song zu deinen Lieblingssongs hinzu, Daumen runter entfernt ihn. Ein Daumen, der als Schlummertaste der Wecker gewählt ist, behält diese Rolle.",
            "Afstandsbediening: terwijl de Spotify van STR speelt, voegt duim omhoog het huidige nummer toe aan je Gelikete nummers en haalt duim omlaag het eruit. Een duim die als sluimertoets van de wekkers gekozen is, houdt die rol.",
            "Mando: mientras suena el Spotify de STR, pulgar arriba añade la canción actual a Tus me gusta y pulgar abajo la quita. Un pulgar elegido como tecla de repetición de las alarmas conserva esa función.",
            "Telecomando: mentre suona lo Spotify di STR, pollice su aggiunge il brano in corso ai Brani che ti piacciono e pollice giù lo toglie. Un pollice scelto come tasto posticipa delle sveglie mantiene quel ruolo.");
        Add("L_DeezerVoteTitle",
            "Deezer de retour : un vote",
            "Deezer back: one vote",
            "Deezer zurück: eine Stimme",
            "Deezer terug: één stem",
            "Que vuelva Deezer: un voto",
            "Deezer di nuovo: un voto");
        Add("L_DeezerVoteBody",
            "Seul Deezer peut rendre possible une nouvelle connexion. Son support renvoie vers la communauté Deezer, où les idées les plus votées et commentées sont celles qui se font. Il y a une idée pour toutes les enceintes SoundTouch : vote pour celle-là plutôt que d'en ouvrir une autre.",
            "Only Deezer can make a new sign-in possible. Its support points to the Deezer Community, where the ideas with the most votes and comments get built. There is one idea for all SoundTouch speakers: vote for that one rather than opening another.",
            "Nur Deezer kann eine neue Anmeldung wieder möglich machen. Der Support verweist auf die Deezer-Community, wo die Ideen mit den meisten Stimmen und Kommentaren umgesetzt werden. Es gibt eine Idee für alle SoundTouch-Lautsprecher: Stimm für diese ab, statt eine neue anzulegen.",
            "Alleen Deezer kan een nieuwe aanmelding weer mogelijk maken. De support verwijst naar de Deezer Community, waar de ideeën met de meeste stemmen en reacties worden gebouwd. Er is één idee voor alle SoundTouch-speakers: stem daarop in plaats van een nieuw te openen.",
            "Solo Deezer puede hacer posible un nuevo inicio de sesión. Su soporte remite a la Comunidad de Deezer, donde se hacen las ideas con más votos y comentarios. Hay una idea para todos los altavoces SoundTouch: vota por esa en lugar de abrir otra.",
            "Solo Deezer può rendere di nuovo possibile un accesso. Il suo supporto rimanda alla Community di Deezer, dove vengono realizzate le idee con più voti e commenti. C'è un'idea per tutti i diffusori SoundTouch: vota quella invece di aprirne un'altra.");
        Add("L_DeezerVoteStep1",
            "1. Ouvre l'idée avec le bouton ci-dessous.",
            "1. Open the idea with the button below.",
            "1. Öffne die Idee mit der Schaltfläche unten.",
            "1. Open het idee met de knop hieronder.",
            "1. Abre la idea con el botón de abajo.",
            "1. Apri l'idea con il pulsante qui sotto.");
        Add("L_DeezerVoteStep2",
            "2. Connecte-toi en haut à droite de la communauté Deezer.",
            "2. Log in at the top right of the Deezer Community.",
            "2. Melde dich oben rechts in der Deezer-Community an.",
            "2. Log rechtsboven in op de Deezer Community.",
            "2. Inicia sesión arriba a la derecha en la Comunidad de Deezer.",
            "2. Accedi in alto a destra nella Community di Deezer.");
        Add("L_DeezerVoteStep3",
            "3. Touche le bouton de vote (Upvote).",
            "3. Tap the vote button (Upvote).",
            "3. Tippe auf die Abstimmungsschaltfläche (Upvote).",
            "3. Tik op de stemknop (Upvote).",
            "3. Toca el botón de voto (Upvote).",
            "3. Tocca il pulsante di voto (Upvote).");
        Add("L_DeezerVoteStep4",
            "4. Laisse un court commentaire avec le modèle de ton enceinte : les nouveaux commentaires gardent l'idée en haut de la liste.",
            "4. Leave a short comment with your speaker model: new comments keep the idea near the top of the list.",
            "4. Schreib einen kurzen Kommentar mit deinem Lautsprechermodell: Neue Kommentare halten die Idee oben in der Liste.",
            "4. Laat een korte reactie achter met het model van je speaker: nieuwe reacties houden het idee bovenaan de lijst.",
            "4. Deja un breve comentario con el modelo de tu altavoz: los comentarios nuevos mantienen la idea arriba de la lista.",
            "4. Lascia un breve commento con il modello del tuo diffusore: i nuovi commenti tengono l'idea in cima all'elenco.");
        Add("L_DeezerVoteOpen",
            "Voter chez Deezer",
            "Vote at Deezer",
            "Bei Deezer abstimmen",
            "Stemmen bij Deezer",
            "Votar en Deezer",
            "Vota su Deezer");
        Add("L_DeezerRecheck",
            "Vérifier à nouveau",
            "Check again",
            "Neu prüfen",
            "Opnieuw controleren",
            "Comprobar de nuevo",
            "Verifica di nuovo");
        Add("L_DeezerDisconnect",
            "Déconnecter",
            "Disconnect",
            "Trennen",
            "Loskoppelen",
            "Desconectar",
            "Disconnetti");
        Add("L_DeezerDisconnectTitle",
            "Déconnecter Deezer ?",
            "Disconnect Deezer?",
            "Deezer trennen?",
            "Deezer loskoppelen?",
            "¿Desconectar Deezer?",
            "Disconnettere Deezer?");
        Add("S_DeezerDisconnectConfirm",
            "L'enceinte oubliera son compte Deezer. Une nouvelle connexion à Deezer n'est pas possible sans le cloud Bose : les touches avec des playlists Deezer ne joueront plus jamais.",
            "The speaker forgets its Deezer account. A new Deezer sign-in is not possible without the Bose cloud, so keys with Deezer playlists stop playing for good.",
            "Der Lautsprecher vergisst sein Deezer-Konto. Eine neue Deezer-Anmeldung ist ohne die Bose-Cloud nicht möglich, Tasten mit Deezer-Playlists spielen danach also endgültig nicht mehr.",
            "De speaker vergeet zijn Deezer-account. Een nieuwe Deezer-aanmelding is zonder de Bose-cloud niet mogelijk, dus toetsen met Deezer-afspeellijsten spelen daarna definitief niet meer.",
            "El altavoz olvidará su cuenta de Deezer. No es posible iniciar una nueva sesión en Deezer sin la nube de Bose, así que las teclas con listas de Deezer dejarán de sonar para siempre.",
            "Il diffusore dimenticherà il suo account Deezer. Un nuovo accesso a Deezer non è possibile senza il cloud Bose: i tasti con playlist Deezer non suoneranno mai più.");
        Add("S_DeezerDisconnected",
            "Déconnecté.",
            "Disconnected.",
            "Getrennt.",
            "Losgekoppeld.",
            "Desconectado.",
            "Disconnesso.");
        Add("S_DeezerDisconnectFailed",
            "L'enceinte n'a pas supprimé le compte : {0}",
            "The speaker did not remove the account: {0}",
            "Der Lautsprecher hat das Konto nicht entfernt: {0}",
            "De speaker heeft het account niet verwijderd: {0}",
            "El altavoz no eliminó la cuenta: {0}",
            "Il diffusore non ha rimosso l'account: {0}");
        Add("L_DeezerStuck",
            "Le client Deezer de l'enceinte est bloqué par une tentative de connexion précédente. Débranche l'enceinte pendant dix secondes pour le débloquer.",
            "The speaker's Deezer client is stuck on an earlier sign-in attempt. Unplug the speaker for ten seconds to clear it.",
            "Der Deezer-Client des Lautsprechers hängt an einem früheren Anmeldeversuch. Trenn den Lautsprecher für zehn Sekunden vom Strom, um das zu beheben.",
            "De Deezer-client van de speaker hangt nog aan een eerdere aanmeldpoging. Haal de stekker van de speaker tien seconden uit het stopcontact om dat op te lossen.",
            "El cliente de Deezer del altavoz se ha quedado bloqueado por un intento de inicio de sesión anterior. Desenchufa el altavoz durante diez segundos para solucionarlo.",
            "Il client Deezer del diffusore è bloccato da un tentativo di accesso precedente. Scollega il diffusore per dieci secondi per sbloccarlo.");
        Add("L_DeezerRejected",
            "Deezer a refusé la connexion Deezer reliée à cette enceinte. Elle ne peut pas être renouvelée sans le cloud Bose.",
            "Deezer rejected the Deezer login linked to this speaker. It can't be renewed without the Bose cloud.",
            "Deezer hat die mit diesem Lautsprecher verbundene Deezer-Anmeldung abgelehnt. Ohne die Bose-Cloud lässt sie sich nicht erneuern.",
            "Deezer heeft de aan deze speaker gekoppelde Deezer-aanmelding geweigerd. Zonder de Bose-cloud kan die niet worden vernieuwd.",
            "Deezer ha rechazado el inicio de sesión de Deezer vinculado a este altavoz. No se puede renovar sin la nube de Bose.",
            "Deezer ha rifiutato l'accesso Deezer collegato a questo diffusore. Non può essere rinnovato senza il cloud Bose.");
        Add("L_DeezerNeedsAgent",
            "L'agent STR de cette enceinte ne gère pas encore Deezer : il faut STR 1.9.0 ou plus récent.",
            "This speaker's STR agent does not handle Deezer yet: it needs STR 1.9.0 or later.",
            "Der STR-Agent dieses Lautsprechers kann Deezer noch nicht: Dafür braucht es STR 1.9.0 oder neuer.",
            "De STR-agent van deze speaker ondersteunt Deezer nog niet: daarvoor is STR 1.9.0 of nieuwer nodig.",
            "El agente STR de este altavoz aún no admite Deezer: hace falta STR 1.9.0 o posterior.",
            "L'agente STR di questo diffusore non gestisce ancora Deezer: serve STR 1.9.0 o successivo.");
        Add("L_PreviewNoSoundInTime",
            "aucun son reçu à temps",
            "no sound received in time",
            "kein Ton rechtzeitig empfangen",
            "geen geluid op tijd ontvangen",
            "no se ha recibido sonido a tiempo",
            "nessun suono ricevuto in tempo");
        Add("L_BatteryTitle",
            "Batterie",
            "Battery",
            "Akku",
            "Batterij",
            "Batería",
            "Batteria");
        Add("L_BatteryLevel",
            "🔋 {0} %",
            "🔋 {0} %",
            "🔋 {0} %",
            "🔋 {0} %",
            "🔋 {0} %",
            "🔋 {0} %");
        Add("L_BatteryCharging",
            "en charge",
            "charging",
            "lädt",
            "laadt op",
            "cargando",
            "in carica");
        Add("L_BatteryMains",
            "sur secteur",
            "on mains",
            "am Netz",
            "op netstroom",
            "conectado a la red",
            "alla rete");
        Add("L_BatteryLeft",
            "≈ {0} h {1}",
            "≈ {0} h {1}",
            "≈ {0} h {1}",
            "≈ {0} u {1}",
            "≈ {0} h {1}",
            "≈ {0} h {1}");
        Add("L_BatteryUnknown",
            "Charge pas encore connue.",
            "Charge not known yet.",
            "Ladestand noch unbekannt.",
            "Lading nog niet bekend.",
            "Carga aún desconocida.",
            "Carica non ancora nota.");
        Add("L_BatteryTone",
            "Bip quand la batterie est faible",
            "Beep when the battery is low",
            "Signalton bei schwachem Akku",
            "Pieptoon bij een bijna lege batterij",
            "Pitido cuando la batería está baja",
            "Segnale acustico quando la batteria è scarica");
        Add("L_BatteryToneNote",
            "L'enceinte bipe à 20 % puis à 10 %, seulement quand elle est allumée.",
            "The speaker beeps at 20 % and again at 10 %, only while it is on.",
            "Der Lautsprecher piept bei 20 % und bei 10 %, nur wenn er eingeschaltet ist.",
            "De speaker piept bij 20 % en bij 10 %, alleen als hij aan staat.",
            "El altavoz pita al 20 % y al 10 %, solo cuando está encendido.",
            "Il diffusore emette un segnale al 20 % e al 10 %, solo quando è acceso.");
        Add("L_BatteryTest",
            "Essayer le bip",
            "Try the beep",
            "Signalton testen",
            "Pieptoon proberen",
            "Probar el pitido",
            "Prova il segnale");
        Add("S_BatteryToneOn",
            "Bip de batterie faible activé.",
            "Low-battery beep on.",
            "Signalton bei schwachem Akku eingeschaltet.",
            "Pieptoon bij lege batterij aan.",
            "Pitido de batería baja activado.",
            "Segnale di batteria scarica attivato.");
        Add("S_BatteryToneOff",
            "Bip de batterie faible coupé.",
            "Low-battery beep off.",
            "Signalton bei schwachem Akku ausgeschaltet.",
            "Pieptoon bij lege batterij uit.",
            "Pitido de batería baja desactivado.",
            "Segnale di batteria scarica disattivato.");
        Add("S_BatteryTestSent",
            "L'enceinte montre l'avertissement et fait le bip.",
            "The speaker shows the warning and beeps.",
            "Der Lautsprecher zeigt die Warnung und piept.",
            "De speaker toont de waarschuwing en piept.",
            "El altavoz muestra el aviso y pita.",
            "Il diffusore mostra l'avviso ed emette il segnale.");
        Add("L_DeezerHhTitle",
            "Deezer dans la maison",
            "Deezer around the home",
            "Deezer im Haus",
            "Deezer in huis",
            "Deezer en casa",
            "Deezer in casa");
        Add("L_DeezerHhNote",
            "Chaque enceinte STR et sa connexion Deezer. La connexion gardée par cette enceinte peut être copiée vers une enceinte du même compte dont Deezer ne fonctionne pas.",
            "Each STR speaker and its Deezer login. The login this speaker keeps can be copied to a speaker on the same account whose Deezer does not work.",
            "Jeder STR-Lautsprecher und seine Deezer-Anmeldung. Die Anmeldung, die dieser Lautsprecher aufbewahrt, kann auf einen Lautsprecher desselben Kontos kopiert werden, auf dem Deezer nicht funktioniert.",
            "Elke STR-speaker en zijn Deezer-aanmelding. De aanmelding die deze speaker bewaart, kan worden gekopieerd naar een speaker met hetzelfde account waarop Deezer niet werkt.",
            "Cada altavoz STR y su inicio de sesión de Deezer. El inicio de sesión que guarda este altavoz se puede copiar a un altavoz de la misma cuenta en el que Deezer no funciona.",
            "Ogni diffusore STR e il suo accesso Deezer. L'accesso conservato da questo diffusore può essere copiato su un diffusore dello stesso account su cui Deezer non funziona.");
        Add("L_DeezerHhThisSpeaker",
            "{0} (cette enceinte)",
            "{0} (this speaker)",
            "{0} (dieser Lautsprecher)",
            "{0} (deze speaker)",
            "{0} (este altavoz)",
            "{0} (questo diffusore)");
        Add("L_DeezerHhWorks",
            "Deezer fonctionne",
            "Deezer works",
            "Deezer funktioniert",
            "Deezer werkt",
            "Deezer funciona",
            "Deezer funziona");
        Add("L_DeezerHhConnecting",
            "Connexion en cours…",
            "Connecting…",
            "Verbindung läuft…",
            "Bezig met verbinden…",
            "Conectando…",
            "Connessione in corso…");
        Add("L_DeezerHhNoLogin",
            "Aucune connexion Deezer",
            "No Deezer login",
            "Keine Deezer-Anmeldung",
            "Geen Deezer-aanmelding",
            "Sin inicio de sesión de Deezer",
            "Nessun accesso Deezer");
        Add("L_DeezerHhRefused",
            "Deezer refuse sa connexion",
            "Deezer refuses its login",
            "Deezer lehnt seine Anmeldung ab",
            "Deezer weigert zijn aanmelding",
            "Deezer rechaza su inicio de sesión",
            "Deezer rifiuta il suo accesso");
        Add("L_DeezerHhNotSetUp",
            "Deezer n'est pas configuré sur cette enceinte",
            "Deezer is not set up on this speaker",
            "Deezer ist auf diesem Lautsprecher nicht eingerichtet",
            "Deezer is niet ingesteld op deze speaker",
            "Deezer no está configurado en este altavoz",
            "Deezer non è configurato su questo diffusore");
        Add("L_DeezerHhUnreachable",
            "Ne répond pas",
            "Not answering",
            "Antwortet nicht",
            "Antwoordt niet",
            "No responde",
            "Non risponde");
        Add("L_DeezerHhOldAgent",
            "Agent STR trop ancien pour le dire",
            "STR agent too old to tell",
            "STR-Agent zu alt, um es zu sagen",
            "STR-agent te oud om het te zeggen",
            "Agente STR demasiado antiguo para saberlo",
            "Agente STR troppo vecchio per dirlo");
        Add("L_DeezerHhUnknown",
            "État inconnu",
            "Unknown state",
            "Unbekannter Zustand",
            "Onbekende toestand",
            "Estado desconocido",
            "Stato sconosciuto");
        Add("L_DeezerHhSameAccount",
            "Même compte Deezer que {0}",
            "Same Deezer account as {0}",
            "Dasselbe Deezer-Konto wie {0}",
            "Hetzelfde Deezer-account als {0}",
            "Misma cuenta de Deezer que {0}",
            "Stesso account Deezer di {0}");
        Add("L_DeezerHhOtherAccount",
            "Autre compte Deezer",
            "Another Deezer account",
            "Anderes Deezer-Konto",
            "Ander Deezer-account",
            "Otra cuenta de Deezer",
            "Altro account Deezer");
        Add("L_DeezerHhFromPeer",
            "Connexion reçue de {0}",
            "Login received from {0}",
            "Anmeldung von {0} erhalten",
            "Aanmelding ontvangen van {0}",
            "Inicio de sesión recibido de {0}",
            "Accesso ricevuto da {0}");
        Add("L_DeezerHhRestored",
            "Connexion remise depuis une sauvegarde",
            "Login put back from a backup",
            "Anmeldung aus einer Sicherung zurückgespielt",
            "Aanmelding teruggezet uit een back-up",
            "Inicio de sesión restaurado desde una copia de seguridad",
            "Accesso ripristinato da un backup");
        Add("L_DeezerHhAlone",
            "Aucune autre enceinte STR n'a été trouvée.",
            "No other STR speaker was found.",
            "Kein anderer STR-Lautsprecher gefunden.",
            "Geen andere STR-speaker gevonden.",
            "No se ha encontrado ningún otro altavoz STR.",
            "Nessun altro diffusore STR trovato.");
        Add("L_DeezerCopyHere",
            "Copier ici",
            "Copy here",
            "Hierher kopieren",
            "Hierheen kopiëren",
            "Copiar aquí",
            "Copia qui");
        Add("L_DeezerCopyAll",
            "Copier vers toutes celles qui en ont besoin",
            "Copy to all that need it",
            "Auf alle kopieren, die sie brauchen",
            "Kopiëren naar alle die het nodig hebben",
            "Copiar a todos los que lo necesitan",
            "Copia su tutti quelli che ne hanno bisogno");
        Add("L_DeezerUseOlder",
            "Utiliser l'ancienne connexion",
            "Use the older login",
            "Ältere Anmeldung verwenden",
            "Oudere aanmelding gebruiken",
            "Usar el inicio de sesión anterior",
            "Usa l'accesso precedente");
        Add("L_DeezerUseOlderNote",
            "Deezer refuse la connexion actuelle, mais STR garde une connexion plus ancienne du même compte.",
            "Deezer refuses the current login, but STR keeps an older login for the same account.",
            "Deezer lehnt die aktuelle Anmeldung ab, aber STR bewahrt eine ältere Anmeldung desselben Kontos auf.",
            "Deezer weigert de huidige aanmelding, maar STR bewaart een oudere aanmelding van hetzelfde account.",
            "Deezer rechaza el inicio de sesión actual, pero STR guarda uno anterior de la misma cuenta.",
            "Deezer rifiuta l'accesso attuale, ma STR conserva un accesso precedente dello stesso account.");
        Add("S_DeezerHouseholdFailed",
            "Impossible de lire les enceintes de la maison : {0}",
            "Could not read the speakers around the home: {0}",
            "Die Lautsprecher im Haus konnten nicht gelesen werden: {0}",
            "De speakers in huis konden niet worden gelezen: {0}",
            "No se han podido leer los altavoces de casa: {0}",
            "Impossibile leggere i diffusori di casa: {0}");
        Add("S_DeezerCopyNone",
            "Aucune enceinte n'avait besoin de la connexion.",
            "No speaker needed the login.",
            "Kein Lautsprecher brauchte die Anmeldung.",
            "Geen enkele speaker had de aanmelding nodig.",
            "Ningún altavoz necesitaba el inicio de sesión.",
            "Nessun diffusore aveva bisogno dell'accesso.");
        Add("S_DeezerCopyAccepted",
            "{0} : connexion copiée. L'enceinte se reconnecte à Deezer.",
            "{0}: login copied. The speaker reconnects to Deezer.",
            "{0}: Anmeldung kopiert. Der Lautsprecher verbindet sich wieder mit Deezer.",
            "{0}: aanmelding gekopieerd. De speaker maakt opnieuw verbinding met Deezer.",
            "{0}: inicio de sesión copiado. El altavoz se vuelve a conectar a Deezer.",
            "{0}: accesso copiato. Il diffusore si riconnette a Deezer.");
        Add("S_DeezerCopyRefused",
            "{0} a refusé la connexion : {1}",
            "{0} refused the login: {1}",
            "{0} hat die Anmeldung abgelehnt: {1}",
            "{0} heeft de aanmelding geweigerd: {1}",
            "{0} ha rechazado el inicio de sesión: {1}",
            "{0} ha rifiutato l'accesso: {1}");
        Add("S_DeezerCopyNotNeeded",
            "{0} n'en a pas besoin.",
            "{0} does not need it.",
            "{0} braucht sie nicht.",
            "{0} heeft het niet nodig.",
            "{0} no lo necesita.",
            "{0} non ne ha bisogno.");
        Add("S_DeezerCopyOtherAccount",
            "{0} utilise un autre compte Deezer : rien n'a été copié.",
            "{0} uses another Deezer account: nothing was copied.",
            "{0} verwendet ein anderes Deezer-Konto: nichts wurde kopiert.",
            "{0} gebruikt een ander Deezer-account: er is niets gekopieerd.",
            "{0} usa otra cuenta de Deezer: no se ha copiado nada.",
            "{0} usa un altro account Deezer: non è stato copiato nulla.");
        Add("S_DeezerCopyUnreachable",
            "{0} ne répond pas.",
            "{0} is not answering.",
            "{0} antwortet nicht.",
            "{0} antwoordt niet.",
            "{0} no responde.",
            "{0} non risponde.");
        Add("S_DeezerCopyOldAgent",
            "{0} a un agent STR trop ancien.",
            "{0} has an STR agent that is too old.",
            "{0} hat einen zu alten STR-Agenten.",
            "{0} heeft een te oude STR-agent.",
            "{0} tiene un agente STR demasiado antiguo.",
            "{0} ha un agente STR troppo vecchio.");
        Add("S_DeezerCopyOther",
            "{0} : {1}",
            "{0}: {1}",
            "{0}: {1}",
            "{0}: {1}",
            "{0}: {1}",
            "{0}: {1}");
        Add("S_DeezerCopyNoLogin",
            "Cette enceinte ne garde aucune connexion Deezer à copier.",
            "This speaker keeps no Deezer login to copy.",
            "Dieser Lautsprecher bewahrt keine Deezer-Anmeldung zum Kopieren auf.",
            "Deze speaker bewaart geen Deezer-aanmelding om te kopiëren.",
            "Este altavoz no guarda ningún inicio de sesión de Deezer que copiar.",
            "Questo diffusore non conserva alcun accesso Deezer da copiare.");
        Add("S_DeezerCopyOwnRejected",
            "Deezer refuse la connexion de cette enceinte : elle ne peut pas être copiée.",
            "Deezer refuses this speaker's login: it cannot be copied.",
            "Deezer lehnt die Anmeldung dieses Lautsprechers ab: Sie kann nicht kopiert werden.",
            "Deezer weigert de aanmelding van deze speaker: die kan niet worden gekopieerd.",
            "Deezer rechaza el inicio de sesión de este altavoz: no se puede copiar.",
            "Deezer rifiuta l'accesso di questo diffusore: non può essere copiato.");
        Add("S_DeezerCopyBusy",
            "Une copie est déjà en cours. Réessayez dans un instant.",
            "A copy is already running. Try again in a moment.",
            "Ein Kopiervorgang läuft bereits. Versuchen Sie es gleich noch einmal.",
            "Er loopt al een kopie. Probeer het zo meteen opnieuw.",
            "Ya hay una copia en curso. Inténtelo de nuevo en un momento.",
            "Una copia è già in corso. Riprovi tra un attimo.");
        Add("S_DeezerCopyUnknownTarget",
            "Cette enceinte n'est plus dans la liste. Actualisez la page.",
            "That speaker is no longer in the list. Refresh the page.",
            "Dieser Lautsprecher ist nicht mehr in der Liste. Aktualisieren Sie die Seite.",
            "Die speaker staat niet meer in de lijst. Vernieuw de pagina.",
            "Ese altavoz ya no está en la lista. Actualice la página.",
            "Quel diffusore non è più nell'elenco. Aggiorni la pagina.");
        Add("S_DeezerOlderDone",
            "Ancienne connexion remise. L'enceinte se reconnecte à Deezer, cela peut prendre une minute et demie.",
            "Older login put back. The speaker reconnects to Deezer; this can take a minute and a half.",
            "Ältere Anmeldung zurückgespielt. Der Lautsprecher verbindet sich wieder mit Deezer, das kann anderthalb Minuten dauern.",
            "Oudere aanmelding teruggezet. De speaker maakt opnieuw verbinding met Deezer, dat kan anderhalve minuut duren.",
            "Inicio de sesión anterior restaurado. El altavoz se vuelve a conectar a Deezer, puede tardar un minuto y medio.",
            "Accesso precedente ripristinato. Il diffusore si riconnette a Deezer, può richiedere un minuto e mezzo.");
        Add("S_DeezerOlderNotRefused",
            "Deezer ne refuse pas la connexion actuelle : rien n'a été changé.",
            "Deezer does not refuse the current login: nothing was changed.",
            "Deezer lehnt die aktuelle Anmeldung nicht ab: Nichts wurde geändert.",
            "Deezer weigert de huidige aanmelding niet: er is niets gewijzigd.",
            "Deezer no rechaza el inicio de sesión actual: no se ha cambiado nada.",
            "Deezer non rifiuta l'accesso attuale: non è stato cambiato nulla.");
        Add("S_DeezerOlderNone",
            "STR ne garde aucune connexion plus ancienne pour ce compte.",
            "STR keeps no older login for this account.",
            "STR bewahrt keine ältere Anmeldung für dieses Konto auf.",
            "STR bewaart geen oudere aanmelding voor dit account.",
            "STR no guarda ningún inicio de sesión anterior para esta cuenta.",
            "STR non conserva alcun accesso precedente per questo account.");
        Add("S_DeezerConnected",
            "Connecté en tant que {0}. Prêt à jouer.",
            "Connected as {0}. Ready to play.",
            "Verbunden als {0}. Bereit zum Abspielen.",
            "Verbonden als {0}. Klaar om af te spelen.",
            "Conectado como {0}. Listo para reproducir.",
            "Connesso come {0}. Pronto a suonare.");
        Add("S_DeezerConnectedNoName",
            "Connecté. Prêt à jouer.",
            "Connected. Ready to play.",
            "Verbunden. Bereit zum Abspielen.",
            "Verbonden. Klaar om af te spelen.",
            "Conectado. Listo para reproducir.",
            "Connesso. Pronto a suonare.");
        Add("S_DeezerConnecting",
            "L'enceinte récupère sa connexion Deezer. Cela peut prendre une minute.",
            "The speaker is taking its Deezer login back. This can take a minute.",
            "Der Lautsprecher holt sich seine Deezer-Anmeldung zurück. Das kann eine Minute dauern.",
            "De speaker haalt zijn Deezer-aanmelding terug. Dit kan een minuut duren.",
            "El altavoz está recuperando su sesión de Deezer. Puede tardar un minuto.",
            "Il diffusore sta recuperando il suo accesso Deezer. Può richiedere un minuto.");
        Add("S_DeezerRefused",
            "L'enceinte a refusé la connexion ({0}).",
            "The speaker refused the login ({0}).",
            "Der Lautsprecher hat die Anmeldung abgelehnt ({0}).",
            "De speaker heeft de aanmelding geweigerd ({0}).",
            "El altavoz rechazó el inicio de sesión ({0}).",
            "Il diffusore ha rifiutato l'accesso ({0}).");
        Add("S_DeezerNoAnswer",
            "L'enceinte n'a pas répondu à la connexion.",
            "The speaker did not answer the login.",
            "Der Lautsprecher hat auf die Anmeldung nicht geantwortet.",
            "De speaker heeft niet op de aanmelding gereageerd.",
            "El altavoz no respondió al inicio de sesión.",
            "Il diffusore non ha risposto all'accesso.");
        Add("S_DeezerNotReady",
            "L'enceinte a accepté la connexion mais ne peut pas la terminer sans le cloud Bose ({0}).",
            "The speaker took the login but cannot finish it without the Bose cloud ({0}).",
            "Der Lautsprecher hat die Anmeldung angenommen, kann sie ohne die Bose-Cloud aber nicht abschließen ({0}).",
            "De speaker heeft de aanmelding aangenomen, maar kan die zonder de Bose-cloud niet afronden ({0}).",
            "El altavoz aceptó el inicio de sesión, pero no puede completarlo sin la nube de Bose ({0}).",
            "Il diffusore ha accettato l'accesso ma non può completarlo senza il cloud Bose ({0}).");
        Add("S_DeezerUnavailableState",
            "L'enceinte a un compte Deezer mais n'est pas connectée.",
            "The speaker holds a Deezer account but is not logged in.",
            "Der Lautsprecher hat ein Deezer-Konto, ist aber nicht angemeldet.",
            "De speaker heeft een Deezer-account, maar is niet ingelogd.",
            "El altavoz tiene una cuenta de Deezer, pero no tiene la sesión iniciada.",
            "Il diffusore ha un account Deezer ma non è connesso.");
        Add("S_DeezerNotConnected",
            "Aucun compte Deezer n'est relié à cette enceinte.",
            "No Deezer account is linked to this speaker.",
            "Mit diesem Lautsprecher ist kein Deezer-Konto verbunden.",
            "Er is geen Deezer-account aan deze speaker gekoppeld.",
            "No hay ninguna cuenta de Deezer vinculada a este altavoz.",
            "Nessun account Deezer è collegato a questo diffusore.");
        Add("S_DeezerUnknown",
            "L'enceinte n'a pas répondu.",
            "The speaker did not answer.",
            "Der Lautsprecher hat nicht geantwortet.",
            "De speaker heeft niet geantwoord.",
            "El altavoz no respondió.",
            "Il diffusore non ha risposto.");
        Add("L_DeezerLinkTitle",
            "Lien Deezer",
            "Deezer link",
            "Deezer-Link",
            "Deezer-link",
            "Enlace de Deezer",
            "Link Deezer");
        Add("L_DeezerLinkHint",
            "Une playlist, un album ou un titre : dans l'application Deezer, touche Partager puis SoundReborn Remote, ou copie le lien et colle-le ici. Il joue sur le client Deezer de l'enceinte.",
            "A playlist, album or track: in the Deezer app, tap Share then SoundReborn Remote, or copy the link and paste it here. It plays on the speaker's own Deezer client.",
            "Eine Playlist, ein Album oder ein Titel: Tippe in der Deezer-App auf Teilen und dann auf SoundReborn Remote, oder kopiere den Link und füge ihn hier ein. Er spielt über den Deezer-Client des Lautsprechers.",
            "Een afspeellijst, album of nummer: tik in de Deezer-app op Delen en dan op SoundReborn Remote, of kopieer de link en plak hem hier. Hij speelt via de Deezer-client van de speaker.",
            "Una lista, un álbum o una canción: en la app de Deezer, toca Compartir y luego SoundReborn Remote, o copia el enlace y pégalo aquí. Suena en el cliente de Deezer del altavoz.",
            "Una playlist, un album o un brano: nell'app Deezer tocca Condividi e poi SoundReborn Remote, oppure copia il link e incollalo qui. Suona sul client Deezer del diffusore.");
        Add("L_DeezerPlayLink",
            "Lire sur l'enceinte",
            "Play on the speaker",
            "Auf dem Lautsprecher abspielen",
            "Afspelen op de speaker",
            "Reproducir en el altavoz",
            "Riproduci sul diffusore");
        Add("L_DeezerKindPlaylist",
            "Playlist Deezer",
            "Deezer playlist",
            "Deezer-Playlist",
            "Deezer-afspeellijst",
            "Lista de Deezer",
            "Playlist Deezer");
        Add("L_DeezerKindAlbum",
            "Album Deezer",
            "Deezer album",
            "Deezer-Album",
            "Deezer-album",
            "Álbum de Deezer",
            "Album Deezer");
        Add("L_DeezerKindTrack",
            "Titre Deezer",
            "Deezer track",
            "Deezer-Titel",
            "Deezer-nummer",
            "Canción de Deezer",
            "Brano Deezer");
        Add("L_DeezerKindShare",
            "Lien de partage Deezer",
            "Deezer share link",
            "Deezer-Teilen-Link",
            "Deezer-deellink",
            "Enlace para compartir de Deezer",
            "Link di condivisione Deezer");
        Add("S_DeezerNotALink",
            "Ce n'est pas un lien vers une playlist, un album ou un titre Deezer.",
            "This is not a link to a Deezer playlist, album or track.",
            "Das ist kein Link zu einer Deezer-Playlist, einem Album oder einem Titel.",
            "Dit is geen link naar een Deezer-afspeellijst, -album of -nummer.",
            "Esto no es un enlace a una lista, un álbum o una canción de Deezer.",
            "Questo non è un link a una playlist, un album o un brano Deezer.");
        Add("S_DeezerShareReceived",
            "Lien Deezer reçu. Touche « Lire sur l'enceinte ».",
            "Deezer link received. Tap \"Play on the speaker\".",
            "Deezer-Link erhalten. Tippe auf „Auf dem Lautsprecher abspielen“.",
            "Deezer-link ontvangen. Tik op „Afspelen op de speaker”.",
            "Enlace de Deezer recibido. Toca «Reproducir en el altavoz».",
            "Link Deezer ricevuto. Tocca «Riproduci sul diffusore».");
        Add("S_DeezerShareNoLink",
            "Le texte partagé ne contient pas de lien Deezer.",
            "The shared text contains no Deezer link.",
            "Der geteilte Text enthält keinen Deezer-Link.",
            "De gedeelde tekst bevat geen Deezer-link.",
            "El texto compartido no contiene ningún enlace de Deezer.",
            "Il testo condiviso non contiene alcun link Deezer.");
        Add("S_ClipboardEmpty",
            "Le presse-papiers est vide.",
            "The clipboard is empty.",
            "Die Zwischenablage ist leer.",
            "Het klembord is leeg.",
            "El portapapeles está vacío.",
            "Gli appunti sono vuoti.");
        Add("S_DeezerStarting",
            "Démarrage…",
            "Starting…",
            "Wird gestartet…",
            "Wordt gestart…",
            "Iniciando…",
            "Avvio…");
        Add("S_DeezerStarted",
            "{0} joue maintenant. Pour le garder, touche « Garder ce qui joue sur une touche » plus bas.",
            "{0} plays now. To keep it, tap \"Keep what's playing on a key\" below.",
            "{0} spielt jetzt. Um es zu behalten, tippe unten auf „Laufendes auf eine Taste legen“.",
            "{0} speelt nu. Om het te bewaren, tik je hieronder op „Wat nu speelt op een toets zetten”.",
            "{0} suena ahora. Para guardarlo, toca «Guardar lo que suena en una tecla» más abajo.",
            "{0} suona ora. Per tenerlo, tocca «Salva su un tasto ciò che suona» qui sotto.");
        Add("S_DeezerPlayFailed",
            "La lecture n'a pas démarré : {0}",
            "It did not start: {0}",
            "Es ist nicht gestartet: {0}",
            "Het is niet gestart: {0}",
            "No se inició: {0}",
            "La riproduzione non è partita: {0}");
        Add("S_DeezerNotLinked",
            "Cette enceinte n'a pas de compte Deezer, et aucun nouveau compte ne peut être relié sans le cloud Bose. Deezer s'écoute alors depuis le téléphone en Bluetooth.",
            "This speaker has no Deezer account, and a new one can't be linked without the Bose cloud. Play Deezer from your phone over Bluetooth instead.",
            "Dieser Lautsprecher hat kein Deezer-Konto, und ohne die Bose-Cloud lässt sich keins neu verbinden. Spiel Deezer dann vom Handy über Bluetooth ab.",
            "Deze speaker heeft geen Deezer-account, en zonder de Bose-cloud kan er geen nieuw worden gekoppeld. Speel Deezer dan vanaf je telefoon af via Bluetooth.",
            "Este altavoz no tiene cuenta de Deezer, y sin la nube de Bose no se puede vincular una nueva. Reproduce Deezer desde tu móvil por Bluetooth.",
            "Questo diffusore non ha un account Deezer, e senza il cloud Bose non se ne può collegare uno nuovo. Ascolta Deezer dal telefono via Bluetooth.");
        Add("S_DeezerServiceUnavailable",
            "La connexion Deezer de l'enceinte ne fonctionne pas pour le moment. Voir la carte Deezer ci-dessus.",
            "The speaker's Deezer login does not work right now. See the Deezer card above.",
            "Die Deezer-Anmeldung des Lautsprechers funktioniert gerade nicht. Siehe die Deezer-Karte oben.",
            "De Deezer-aanmelding van de speaker werkt op dit moment niet. Zie de Deezer-kaart hierboven.",
            "El inicio de sesión de Deezer del altavoz no funciona ahora mismo. Mira la tarjeta de Deezer de arriba.",
            "L'accesso Deezer del diffusore al momento non funziona. Vedi la scheda Deezer qui sopra.");
        Add("S_DeezerUnresolved",
            "Ce n'est pas un lien vers une playlist, un album ou un titre Deezer. Ouvre-le dans un navigateur et copie l'adresse de la barre d'adresse.",
            "This is not a Deezer playlist, album or track link. Open it in a browser and copy the address from the address bar.",
            "Das ist kein Link zu einer Deezer-Playlist, einem Album oder einem Titel. Öffne ihn im Browser und kopiere die Adresse aus der Adresszeile.",
            "Dit is geen link naar een Deezer-afspeellijst, -album of -nummer. Open hem in een browser en kopieer het adres uit de adresbalk.",
            "Esto no es un enlace a una lista, un álbum o una canción de Deezer. Ábrelo en un navegador y copia la dirección de la barra de direcciones.",
            "Questo non è un link a una playlist, un album o un brano Deezer. Aprilo in un browser e copia l'indirizzo dalla barra degli indirizzi.");
        Add("L_StreamingKeepTitle",
            "Sur une touche",
            "On a key",
            "Auf eine Taste",
            "Op een toets",
            "En una tecla",
            "Su un tasto");
        Add("L_StreamingKeepNote",
            "Lance une playlist ou un album Spotify ou Deezer sur l'enceinte, puis choisis la touche où le garder. Marche aussi pour une radio ou un dossier de la bibliothèque.",
            "Start a Spotify or Deezer playlist or album on the speaker, then choose the key to keep it on. Also works for a radio station or a library folder.",
            "Starte eine Spotify- oder Deezer-Playlist oder ein Album auf dem Lautsprecher und wähle dann die Taste, auf der es bleiben soll. Geht auch mit einem Radiosender oder einem Ordner der Bibliothek.",
            "Start een Spotify- of Deezer-afspeellijst of -album op de speaker en kies dan de toets waarop het moet blijven. Werkt ook voor een radiozender of een map uit de bibliotheek.",
            "Inicia en el altavoz una lista o un álbum de Spotify o Deezer y elige la tecla donde guardarlo. También sirve para una emisora o una carpeta de la biblioteca.",
            "Avvia sul diffusore una playlist o un album Spotify o Deezer, poi scegli il tasto su cui tenerlo. Funziona anche per una radio o una cartella della libreria.");
        Add("S_KeepFailed",
            "Ce qui joue n'a pas pu être gardé : {0}",
            "What's playing could not be kept: {0}",
            "Das Laufende ließ sich nicht speichern: {0}",
            "Wat nu speelt kon niet worden bewaard: {0}",
            "No se pudo guardar lo que suena: {0}",
            "Non è stato possibile salvare ciò che suona: {0}");
        Add("L_DisplayTitle",
            "Écran de l'enceinte",
            "Speaker display",
            "Lautsprecher-Display",
            "Display van de speaker",
            "Pantalla del altavoz",
            "Display del diffusore");
        Add("L_DisplayNote",
            "Ce que STR affiche sur l'écran de l'enceinte choisie. Une case s'enregistre dès qu'on la touche.",
            "What STR shows on the selected speaker's display. A box is saved as soon as you tap it.",
            "Was STR auf dem Display des gewählten Lautsprechers zeigt. Ein Kästchen wird gespeichert, sobald du es antippst.",
            "Wat STR op het display van de gekozen speaker toont. Een vakje wordt opgeslagen zodra je het aantikt.",
            "Lo que STR muestra en la pantalla del altavoz elegido. Una casilla se guarda en cuanto la tocas.",
            "Ciò che STR mostra sul display del diffusore scelto. Una casella si salva appena la tocchi.");
        Add("L_DisplayTrack",
            "Titre en cours",
            "Current track",
            "Aktueller Titel",
            "Huidig nummer",
            "Canción actual",
            "Brano in corso");
        Add("L_DisplayArtist",
            "Artiste",
            "Artist",
            "Interpret",
            "Artiest",
            "Artista",
            "Artista");
        Add("L_DisplayTitleOnly",
            "Titre",
            "Title",
            "Titel",
            "Titel",
            "Título",
            "Titolo");
        Add("L_DisplayBoth",
            "Les deux",
            "Both",
            "Beides",
            "Beide",
            "Ambos",
            "Entrambi");
        Add("L_DisplayClock",
            "Heure pendant la lecture, en Bluetooth et AUX",
            "Time during playback, on Bluetooth and AUX",
            "Uhrzeit bei Wiedergabe, Bluetooth und AUX",
            "Tijd tijdens afspelen, bij Bluetooth en AUX",
            "Hora durante la reproducción, en Bluetooth y AUX",
            "Ora durante la riproduzione, in Bluetooth e AUX");
        Add("L_DisplayMessages",
            "Message quand une touche ne peut pas jouer",
            "Notes when a key cannot play",
            "Hinweise, wenn eine Taste nicht spielen kann",
            "Melding als een toets niet kan spelen",
            "Aviso cuando una tecla no puede sonar",
            "Avviso quando un tasto non può suonare");
        Add("L_DisplayNotices",
            "Notifications (touche enregistrée, touche vide)",
            "Notices (key saved, key empty)",
            "Meldungen (Taste gespeichert, Taste leer)",
            "Meldingen (toets opgeslagen, toets leeg)",
            "Avisos (tecla guardada, tecla vacía)",
            "Notifiche (tasto salvato, tasto vuoto)");
        Add("L_DisplaySplash",
            "Logo STR au démarrage",
            "STR logo at start-up",
            "STR-Logo beim Start",
            "STR-logo bij het opstarten",
            "Logo de STR al arrancar",
            "Logo STR all'avvio");
        Add("S_DisplaySaved",
            "Enregistré.",
            "Saved.",
            "Gespeichert.",
            "Opgeslagen.",
            "Guardado.",
            "Salvato.");
        Add("S_DisplaySaveFailed",
            "Le réglage n'a pas pu être enregistré.",
            "The setting could not be saved.",
            "Die Einstellung konnte nicht gespeichert werden.",
            "De instelling kon niet worden opgeslagen.",
            "No se pudo guardar el ajuste.",
            "Non è stato possibile salvare l'impostazione.");
        Add("L_IdentifyNote",
            "Trouver cette enceinte : HELLO et son nom s'affichent sur son écran pendant quelques secondes.",
            "Find this speaker: HELLO and its name show on its display for a few seconds.",
            "Diesen Lautsprecher finden: HELLO und sein Name erscheinen für ein paar Sekunden auf seinem Display.",
            "Deze speaker vinden: HELLO en zijn naam verschijnen een paar seconden op zijn display.",
            "Encontrar este altavoz: HELLO y su nombre aparecen unos segundos en su pantalla.",
            "Trova questo diffusore: HELLO e il suo nome compaiono sul display per qualche secondo.");
        Add("L_IdentifyButton",
            "Dire bonjour",
            "Say hello",
            "Hallo sagen",
            "Hallo zeggen",
            "Saludar",
            "Saluta");
        Add("S_IdentifyShown",
            "Regarde l'enceinte : elle dit bonjour sur son écran.",
            "Look at the speaker: it says hello on its display.",
            "Schau auf den Lautsprecher: Er sagt Hallo auf seinem Display.",
            "Kijk naar de speaker: hij zegt hallo op zijn display.",
            "Mira el altavoz: saluda en su pantalla.",
            "Guarda il diffusore: saluta sul suo display.");
        Add("S_IdentifyNoDisplay",
            "Cette enceinte n'a pas d'écran sur lequel STR peut dessiner.",
            "This speaker has no display STR can draw on.",
            "Dieser Lautsprecher hat kein Display, auf das STR zeichnen kann.",
            "Deze speaker heeft geen display waarop STR kan tekenen.",
            "Este altavoz no tiene una pantalla en la que STR pueda dibujar.",
            "Questo diffusore non ha un display su cui STR possa disegnare.");
        Add("S_IdentifyBusy",
            "L'écran est occupé pour le moment. Réessaie dans un instant.",
            "The display is busy right now. Try again in a moment.",
            "Das Display ist gerade belegt. Versuch es gleich noch mal.",
            "Het display is nu bezet. Probeer het zo meteen opnieuw.",
            "La pantalla está ocupada ahora mismo. Inténtalo de nuevo en un momento.",
            "Il display è occupato in questo momento. Riprova tra un attimo.");
        Add("S_IdentifyFailed",
            "L'enceinte n'a pas répondu. Réessaie dans un instant.",
            "The speaker did not answer. Try again in a moment.",
            "Der Lautsprecher hat nicht geantwortet. Versuch es gleich noch mal.",
            "De speaker antwoordde niet. Probeer het zo meteen opnieuw.",
            "El altavoz no respondió. Inténtalo de nuevo en un momento.",
            "Il diffusore non ha risposto. Riprova tra un attimo.");

        // ---------------------------------------------------------- Historique : bibliothèque
        Add("S_LibraryOffline",
            "Le serveur de médias est éteint ou introuvable : rien n'a été lancé.",
            "The media server is off or cannot be found: nothing was started.",
            "Der Medienserver ist aus oder nicht auffindbar: Es wurde nichts gestartet.",
            "De mediaserver staat uit of is niet te vinden: er is niets gestart.",
            "El servidor multimedia está apagado o no se encuentra: no se ha iniciado nada.",
            "Il server multimediale è spento o introvabile: non è stato avviato nulla.");
        Add("S_LibraryOfflineNamed",
            "Le serveur de médias {0} est éteint ou introuvable : rien n'a été lancé.",
            "Media server {0} is off or cannot be found: nothing was started.",
            "Der Medienserver {0} ist aus oder nicht auffindbar: Es wurde nichts gestartet.",
            "Mediaserver {0} staat uit of is niet te vinden: er is niets gestart.",
            "El servidor multimedia {0} está apagado o no se encuentra: no se ha iniciado nada.",
            "Il server multimediale {0} è spento o introvabile: non è stato avviato nulla.");
        Add("L_LibraryTitle",
            "Bibliothèque musicale",
            "Music library",
            "Musikbibliothek",
            "Muziekbibliotheek",
            "Biblioteca musical",
            "Libreria musicale");
        Add("L_LibraryCardNote",
            "La musique de ton serveur (Synology, FRITZ!Box, Plex…) ou de la clé USB de l'enceinte, à jouer sur l'enceinte ou à écouter sur cet appareil.",
            "The music on your server (Synology, FRITZ!Box, Plex…) or on the speaker's USB stick, to play on the speaker or listen to on this device.",
            "Die Musik deines Servers (Synology, FRITZ!Box, Plex…) oder des USB-Sticks im Lautsprecher, auf dem Lautsprecher abspielen oder auf diesem Gerät hören.",
            "De muziek op je server (Synology, FRITZ!Box, Plex…) of op de USB-stick van de speaker, om op de speaker af te spelen of op dit apparaat te beluisteren.",
            "La música de tu servidor (Synology, FRITZ!Box, Plex…) o de la memoria USB del altavoz, para reproducir en el altavoz o escuchar en este dispositivo.",
            "La musica del tuo server (Synology, FRITZ!Box, Plex…) o della chiavetta USB del diffusore, da riprodurre sul diffusore o ascoltare su questo dispositivo.");
        Add("L_LibraryOpen",
            "Ouvrir la bibliothèque",
            "Open the library",
            "Bibliothek öffnen",
            "Bibliotheek openen",
            "Abrir la biblioteca",
            "Apri la libreria");
        Add("L_LibraryHint",
            "Les serveurs activés sur cette enceinte. Le haut-parleur joue sur l'enceinte, le casque sur cet appareil, qui doit être sur le même Wi-Fi que le serveur.",
            "The servers enabled on this speaker. The speaker icon plays on the speaker, the headphones on this device, which must be on the same Wi-Fi as the server.",
            "Die auf diesem Lautsprecher aktivierten Server. Das Lautsprecher-Symbol spielt auf dem Lautsprecher, der Kopfhörer auf diesem Gerät, das im selben WLAN wie der Server sein muss.",
            "De servers die op deze speaker zijn ingeschakeld. Het speakerpictogram speelt op de speaker, de koptelefoon op dit apparaat, dat op hetzelfde wifi moet zitten als de server.",
            "Los servidores activados en este altavoz. El altavoz reproduce en el altavoz, los auriculares en este dispositivo, que debe estar en la misma wifi que el servidor.",
            "I server attivati su questo diffusore. L'altoparlante riproduce sul diffusore, le cuffie su questo dispositivo, che deve essere sulla stessa rete Wi-Fi del server.");
        Add("L_LibraryServers",
            "SERVEURS",
            "SERVERS",
            "SERVER",
            "SERVERS",
            "SERVIDORES",
            "SERVER");
        Add("L_LibraryUp",
            "Remonter",
            "Up",
            "Nach oben",
            "Omhoog",
            "Subir",
            "Su");
        Add("L_LibraryMore",
            "Afficher la suite",
            "Show more",
            "Mehr anzeigen",
            "Meer tonen",
            "Mostrar más",
            "Mostra altro");
        Add("L_LibraryPlayFolder",
            "Jouer le dossier sur l'enceinte",
            "Play the folder on the speaker",
            "Ordner auf dem Lautsprecher abspielen",
            "Map op de speaker afspelen",
            "Reproducir la carpeta en el altavoz",
            "Riproduci la cartella sul diffusore");
        Add("L_LibraryKeepHint",
            "Pour garder sur une touche ce que joue l'enceinte : onglet Lecture, « Garder ce qui joue sur une touche ».",
            "To keep what the speaker plays on a key: Now playing tab, \"Keep what's playing on a key\".",
            "Um das, was der Lautsprecher spielt, auf einer Taste zu behalten: Tab Wiedergabe, „Laufendes auf eine Taste legen“.",
            "Om wat de speaker speelt op een toets te bewaren: tabblad Afspelen, \"Wat nu speelt op een toets zetten\".",
            "Para guardar en una tecla lo que suena en el altavoz: pestaña Reproducción, «Guardar lo que suena en una tecla».",
            "Per tenere su un tasto ciò che suona il diffusore: scheda Riproduzione, «Salva su un tasto ciò che suona».");
        Add("L_LibraryOnSpeaker",
            "Jouer sur l'enceinte",
            "Play on the speaker",
            "Auf dem Lautsprecher abspielen",
            "Op de speaker afspelen",
            "Reproducir en el altavoz",
            "Riproduci sul diffusore");
        Add("L_LibraryOnPhone",
            "Écouter sur cet appareil",
            "Listen on this device",
            "Auf diesem Gerät hören",
            "Op dit apparaat beluisteren",
            "Escuchar en este dispositivo",
            "Ascolta su questo dispositivo");
        Add("L_LibraryHere",
            "SUR CET APPAREIL",
            "ON THIS DEVICE",
            "AUF DIESEM GERÄT",
            "OP DIT APPARAAT",
            "EN ESTE DISPOSITIVO",
            "SU QUESTO DISPOSITIVO");
        Add("L_LibraryPrevious",
            "Morceau précédent",
            "Previous track",
            "Vorheriger Titel",
            "Vorig nummer",
            "Pista anterior",
            "Brano precedente");
        Add("L_LibraryNext",
            "Morceau suivant",
            "Next track",
            "Nächster Titel",
            "Volgend nummer",
            "Pista siguiente",
            "Brano successivo");
        Add("L_LibraryPause",
            "Pause ou lecture",
            "Pause or play",
            "Pause oder Wiedergabe",
            "Pauze of afspelen",
            "Pausa o reproducción",
            "Pausa o riproduzione");
        Add("L_LibraryStop",
            "Arrêter",
            "Stop",
            "Stopp",
            "Stoppen",
            "Detener",
            "Ferma");
        Add("L_LibraryNeedsAgent",
            "La bibliothèque demande l'agent STR sur l'enceinte, dans une version qui la connaît : mets-le à jour avec l'application STR sur ordinateur.",
            "The library needs the STR agent on the speaker, in a version that knows it: update it with the STR desktop app.",
            "Die Bibliothek braucht den STR-Agenten auf dem Lautsprecher, in einer Version, die sie kennt: aktualisiere ihn mit der STR-Desktop-App.",
            "De bibliotheek vereist de STR-agent op de speaker, in een versie die haar kent: werk hem bij met de STR-desktopapp.",
            "La biblioteca necesita el agente STR en el altavoz, en una versión que la conozca: actualízalo con la aplicación de escritorio de STR.",
            "La libreria richiede l'agente STR sul diffusore, in una versione che la conosca: aggiornalo con l'app desktop di STR.");
        Add("L_LibraryNoServers",
            "Aucun serveur de musique n'est encore activé sur cette enceinte. Active ton serveur dans la liste ci-dessous.",
            "No music server is enabled on this speaker yet. Enable your server in the list below.",
            "Auf diesem Lautsprecher ist noch kein Musikserver aktiviert. Aktiviere deinen Server in der Liste unten.",
            "Er is nog geen muziekserver ingeschakeld op deze speaker. Schakel je server in via de lijst hieronder.",
            "Aún no hay ningún servidor de música activado en este altavoz. Activa tu servidor en la lista de abajo.",
            "Nessun server musicale è ancora attivato su questo diffusore. Attiva il tuo server nell'elenco qui sotto.");
        Add("L_LibraryEmpty",
            "Ce dossier est vide.",
            "This folder is empty.",
            "Dieser Ordner ist leer.",
            "Deze map is leeg.",
            "Esta carpeta está vacía.",
            "Questa cartella è vuota.");
        Add("L_LibraryAddServer",
            "Ajouter un serveur",
            "Add a server",
            "Server hinzufügen",
            "Server toevoegen",
            "Añadir un servidor",
            "Aggiungi un server");
        Add("L_LibrarySeenTitle",
            "SERVEURS VUS PAR L'ENCEINTE",
            "SERVERS THE SPEAKER SEES",
            "SERVER, DIE DER LAUTSPRECHER SIEHT",
            "SERVERS DIE DE SPEAKER ZIET",
            "SERVIDORES QUE VE EL ALTAVOZ",
            "SERVER VISTI DAL DIFFUSORE");
        Add("L_LibrarySeenNote",
            "Active un serveur pour le parcourir ici. La lecture sur l'enceinte peut demander quelques minutes la première fois, le temps qu'elle confirme la source.",
            "Enable a server to browse it here. Playing on the speaker can take a few minutes the first time, while it confirms the source.",
            "Aktiviere einen Server, um ihn hier zu durchsuchen. Die Wiedergabe auf dem Lautsprecher kann beim ersten Mal einige Minuten dauern, bis er die Quelle bestätigt.",
            "Schakel een server in om hem hier te doorbladeren. Afspelen op de speaker kan de eerste keer enkele minuten duren, terwijl hij de bron bevestigt.",
            "Activa un servidor para explorarlo aquí. La reproducción en el altavoz puede tardar unos minutos la primera vez, mientras confirma la fuente.",
            "Attiva un server per sfogliarlo qui. La riproduzione sul diffusore può richiedere qualche minuto la prima volta, il tempo di confermare la sorgente.");
        Add("L_LibraryEnable",
            "Activer",
            "Enable",
            "Aktivieren",
            "Inschakelen",
            "Activar",
            "Attiva");
        Add("L_LibraryNoneSeen",
            "L'enceinte ne voit aucun serveur de musique sur le réseau. Vérifie que le serveur DLNA est allumé (sur un Synology : le paquet Media Server).",
            "The speaker sees no music server on the network. Check that the DLNA server is on (on a Synology: the Media Server package).",
            "Der Lautsprecher sieht keinen Musikserver im Netzwerk. Prüfe, ob der DLNA-Server läuft (auf einer Synology: das Paket Media Server).",
            "De speaker ziet geen muziekserver in het netwerk. Controleer of de DLNA-server aan staat (op een Synology: het pakket Media Server).",
            "El altavoz no ve ningún servidor de música en la red. Comprueba que el servidor DLNA esté encendido (en un Synology: el paquete Media Server).",
            "Il diffusore non vede alcun server musicale in rete. Controlla che il server DLNA sia acceso (su un Synology: il pacchetto Media Server).");
        Add("L_LibraryAllEnabled",
            "Tous les serveurs que l'enceinte voit sont déjà activés.",
            "Every server the speaker sees is already enabled.",
            "Alle Server, die der Lautsprecher sieht, sind bereits aktiviert.",
            "Alle servers die de speaker ziet, zijn al ingeschakeld.",
            "Todos los servidores que ve el altavoz ya están activados.",
            "Tutti i server visti dal diffusore sono già attivati.");
        Add("L_Close",
            "Fermer",
            "Close",
            "Schließen",
            "Sluiten",
            "Cerrar",
            "Chiudi");
        Add("S_LibraryServerEnabled",
            "{0} est activé sur cette enceinte : tu peux le parcourir. La lecture sur l'enceinte peut demander quelques minutes la première fois.",
            "{0} is enabled on this speaker: you can browse it. Playing on the speaker can take a few minutes the first time.",
            "{0} ist auf diesem Lautsprecher aktiviert: Du kannst ihn durchsuchen. Die Wiedergabe auf dem Lautsprecher kann beim ersten Mal einige Minuten dauern.",
            "{0} is ingeschakeld op deze speaker: je kunt hem doorbladeren. Afspelen op de speaker kan de eerste keer enkele minuten duren.",
            "{0} está activado en este altavoz: puedes explorarlo. La reproducción en el altavoz puede tardar unos minutos la primera vez.",
            "{0} è attivato su questo diffusore: puoi sfogliarlo. La riproduzione sul diffusore può richiedere qualche minuto la prima volta.");
        Add("L_PowerOn",
            "allumée",
            "on",
            "eingeschaltet",
            "aan",
            "encendido",
            "acceso");
        Add("L_PowerStandby",
            "en veille",
            "in standby",
            "im Standby",
            "in stand-by",
            "en reposo",
            "in standby");
        Add("S_LibraryUsbRefused",
            "STR ne peut pas lire cette clé USB ({0}). L'application STR sur ordinateur dit quoi faire.",
            "STR cannot read this USB stick ({0}). The STR desktop app says what to do.",
            "STR kann diesen USB-Stick nicht lesen ({0}). Die STR-Desktop-App sagt, was zu tun ist.",
            "STR kan deze USB-stick niet lezen ({0}). De STR-desktopapp zegt wat je moet doen.",
            "STR no puede leer esta memoria USB ({0}). La aplicación de escritorio de STR indica qué hacer.",
            "STR non può leggere questa chiavetta USB ({0}). L'app desktop di STR dice cosa fare.");
        Add("S_LibraryPlaying",
            "« {0} » joue sur {1}.",
            "\"{0}\" plays on {1}.",
            "„{0}“ spielt auf {1}.",
            "\"{0}\" speelt op {1}.",
            "«{0}» suena en {1}.",
            "«{0}» suona su {1}.");
        Add("S_LibraryFolderStarting",
            "Lancement du dossier « {0} »…",
            "Starting the folder \"{0}\"…",
            "Ordner „{0}“ wird gestartet…",
            "Map \"{0}\" wordt gestart…",
            "Iniciando la carpeta «{0}»…",
            "Avvio della cartella «{0}»…");
        Add("S_LibraryFolderPlaying",
            "Le dossier « {0} » joue sur l'enceinte : {1} morceaux.",
            "The folder \"{0}\" plays on the speaker: {1} tracks.",
            "Der Ordner „{0}“ spielt auf dem Lautsprecher: {1} Titel.",
            "De map \"{0}\" speelt op de speaker: {1} nummers.",
            "La carpeta «{0}» suena en el altavoz: {1} pistas.",
            "La cartella «{0}» suona sul diffusore: {1} brani.");
        Add("S_LibraryFolderCut",
            "Il était trop grand : seule une partie joue.",
            "It was too large: only part of it plays.",
            "Er war zu groß: Nur ein Teil wird gespielt.",
            "Hij was te groot: alleen een deel speelt.",
            "Era demasiado grande: solo suena una parte.",
            "Era troppo grande: ne suona solo una parte.");
        Add("S_LibraryFolderEmpty",
            "Ce dossier n'a aucun morceau que l'enceinte peut jouer.",
            "This folder has no track the speaker can play.",
            "Dieser Ordner hat keinen Titel, den der Lautsprecher spielen kann.",
            "Deze map heeft geen nummer dat de speaker kan afspelen.",
            "Esta carpeta no tiene ninguna pista que el altavoz pueda reproducir.",
            "Questa cartella non ha brani che il diffusore possa riprodurre.");
        Add("S_LibraryFolderFailed",
            "Le dossier n'a pas pu être lancé.",
            "The folder could not be started.",
            "Der Ordner konnte nicht gestartet werden.",
            "De map kon niet worden gestart.",
            "No se pudo iniciar la carpeta.",
            "Non è stato possibile avviare la cartella.");
        Add("S_LibraryFolderNeedsAgent",
            "Jouer tout un dossier demande un agent STR plus récent : mets-le à jour avec l'application STR sur ordinateur.",
            "Playing a whole folder needs a newer STR agent: update it with the STR desktop app.",
            "Einen ganzen Ordner abzuspielen braucht einen neueren STR-Agenten: aktualisiere ihn mit der STR-Desktop-App.",
            "Een hele map afspelen vereist een nieuwere STR-agent: werk hem bij met de STR-desktopapp.",
            "Reproducir una carpeta entera necesita un agente STR más reciente: actualízalo con la aplicación de escritorio de STR.",
            "Riprodurre un'intera cartella richiede un agente STR più recente: aggiornalo con l'app desktop di STR.");
        Add("S_LibraryPhoneFailed",
            "« {0} » ne joue pas sur cet appareil.",
            "\"{0}\" does not play on this device.",
            "„{0}“ spielt auf diesem Gerät nicht.",
            "\"{0}\" speelt niet op dit apparaat.",
            "«{0}» no suena en este dispositivo.",
            "«{0}» non suona su questo dispositivo.");
        Add("S_LibraryPhoneStopped",
            "L'écoute de « {0} » s'est interrompue.",
            "Listening to \"{0}\" stopped.",
            "Die Wiedergabe von „{0}“ wurde unterbrochen.",
            "Het beluisteren van \"{0}\" is onderbroken.",
            "La escucha de «{0}» se interrumpió.",
            "L'ascolto di «{0}» si è interrotto.");
        Add("S_LibraryHiRes",
            "L'enceinte ne lit pas ce fichier : sa fréquence d'échantillonnage dépasse 48 kHz. Il s'écoute sur cet appareil.",
            "The speaker cannot play this file: its sample rate is above 48 kHz. It can be heard on this device.",
            "Der Lautsprecher kann diese Datei nicht abspielen: Ihre Abtastrate liegt über 48 kHz. Auf diesem Gerät lässt sie sich hören.",
            "De speaker kan dit bestand niet afspelen: de samplefrequentie ligt boven 48 kHz. Op dit apparaat is het wel te beluisteren.",
            "El altavoz no puede reproducir este archivo: su frecuencia de muestreo supera los 48 kHz. Se puede escuchar en este dispositivo.",
            "Il diffusore non può riprodurre questo file: la sua frequenza di campionamento supera i 48 kHz. Si può ascoltare su questo dispositivo.");

        // ---------------------------------------------------------- Minuterie de sommeil
        Add("L_Sleep", "Minuterie de sommeil", "Sleep timer", "Sleeptimer", "Slaaptimer", "Temporizador de apagado", "Timer di spegnimento");
        Add("L_SleepIn", "Veille dans {0} min", "Standby in {0} min", "Standby in {0} Min.", "Stand-by over {0} min", "Reposo en {0} min", "Standby tra {0} min");
        Add("L_SleepInGroup",
            "Veille du groupe dans {0} min",
            "Group standby in {0} min",
            "Gruppe in {0} Min. im Standby",
            "Groep in stand-by over {0} min",
            "Grupo en reposo en {0} min",
            "Standby del gruppo tra {0} min");
        Add("L_SleepTitle", "Mettre en veille dans…", "Go to standby in…", "In den Standby in…", "Naar stand-by over…", "Pasar a reposo en…", "Passare in standby tra…");
        Add("L_SleepCancel", "Annuler la minuterie", "Cancel the timer", "Timer abbrechen", "Timer annuleren", "Cancelar el temporizador", "Annulla il timer");
        Add("L_Minutes", "{0} min", "{0} min", "{0} Min.", "{0} min", "{0} min", "{0} min");
        Add("L_SleepScope",
            "Que faut-il mettre en veille ?",
            "What should go to standby?",
            "Was soll in den Standby?",
            "Wat moet naar stand-by?",
            "¿Qué debe pasar a reposo?",
            "Cosa deve andare in standby?");
        Add("L_SleepWholeGroup", "Tout le groupe", "The whole group", "Die ganze Gruppe", "De hele groep", "Todo el grupo", "Tutto il gruppo");
        Add("L_SleepOnlyThis", "Seulement {0}", "Only {0}", "Nur {0}", "Alleen {0}", "Solo {0}", "Solo {0}");
        Add("S_NeedAgentSleep",
            "La minuterie de sommeil demande l'agent STR.",
            "The sleep timer needs the STR agent.",
            "Der Sleeptimer erfordert den STR-Agenten.",
            "De slaaptimer vereist de STR-agent.",
            "El temporizador requiere el agente STR.",
            "Il timer di spegnimento richiede l'agente STR.");
        Add("S_SleepCancelled", "Minuterie annulée", "Timer cancelled", "Timer abgebrochen", "Timer geannuleerd", "Temporizador cancelado", "Timer annullato");
        Add("S_SleepSet",
            "{0} passera en veille dans {1} min",
            "{0} will go to standby in {1} min",
            "{0} geht in {1} Min. in den Standby",
            "{0} gaat over {1} min naar stand-by",
            "{0} pasará a reposo en {1} min",
            "{0} andrà in standby tra {1} min");
        Add("S_SleepSetGroup",
            "Le groupe passera en veille dans {0} min",
            "The group will go to standby in {0} min",
            "Die Gruppe geht in {0} Min. in den Standby",
            "De groep gaat over {0} min naar stand-by",
            "El grupo pasará a reposo en {0} min",
            "Il gruppo andrà in standby tra {0} min");

        // ---------------------------------------------------------- Présélections « Local » et message vocal (1.8.3)
        Add("L_RowLocal",
            "Local",
            "Local",
            "Lokal",
            "Lokaal",
            "Local",
            "Locale");
        // Nom de la pastille à l'étoile : lu par TalkBack, affiché sur un appui long.
        Add("L_RowFavorites",
            "Favoris STR",
            "STR favourites",
            "STR-Favoriten",
            "STR-favorieten",
            "Favoritos STR",
            "Preferiti STR");
        Add("L_AddLocal",
            "Ajouter à Local",
            "Add to Local",
            "Zu Lokal hinzufügen",
            "Toevoegen aan Lokaal",
            "Añadir a Local",
            "Aggiungi a Locale");
        Add("L_FavNote",
            "Les stations étoilées de l'application STR : les mêmes sur toutes les enceintes STR et sur l'ordinateur. Un favori ajouté ou retiré ici l'est aussi là-bas. Toucher un favori le lance sur l'enceinte.",
            "The starred stations of the STR app: the same on every STR speaker and on the computer. A favourite added or removed here is added or removed there too. Tap a favourite to play it on the speaker.",
            "Die mit Stern markierten Sender der STR-App: dieselben auf allen STR-Lautsprechern und am Computer. Ein hier hinzugefügter oder entfernter Favorit wird auch dort hinzugefügt oder entfernt. Antippen spielt ihn auf dem Lautsprecher.",
            "De zenders met een ster in de STR-app: dezelfde op elke STR-speaker en op de computer. Een favoriet die je hier toevoegt of verwijdert, verandert daar ook. Tik op een favoriet om hem op de speaker te spelen.",
            "Las emisoras con estrella de la aplicación STR: las mismas en todos los altavoces STR y en el ordenador. Un favorito añadido o quitado aquí también lo es allí. Toca un favorito para ponerlo en el altavoz.",
            "Le stazioni con la stella dell'app STR: le stesse su tutti i diffusori STR e sul computer. Un preferito aggiunto o tolto qui lo è anche là. Tocca un preferito per avviarlo sul diffusore.");
        Add("L_FavEmpty",
            "Aucun favori pour l'instant. Ajoute une station depuis la recherche (⋯ puis « ★ Ajouter aux favoris STR ») ou ce qui joue.",
            "No favourites yet. Add a station from the search (⋯ then \"★ Add to STR favourites\") or what is playing.",
            "Noch keine Favoriten. Füge einen Sender aus der Suche hinzu (⋯ und dann „★ Zu STR-Favoriten“) oder das, was gerade läuft.",
            "Nog geen favorieten. Voeg een zender toe vanuit het zoeken (⋯ en dan \"★ Aan STR-favorieten toevoegen\") of wat nu speelt.",
            "Aún no hay favoritos. Añade una emisora desde la búsqueda (⋯ y luego «★ Añadir a favoritos STR») o lo que suena.",
            "Nessun preferito per ora. Aggiungi una stazione dalla ricerca (⋯ poi \"★ Aggiungi ai preferiti STR\") o ciò che suona.");
        Add("L_FavAddPlaying",
            "★ Ajouter ce qui joue",
            "★ Add what's playing",
            "★ Laufendes hinzufügen",
            "★ Wat nu speelt toevoegen",
            "★ Añadir lo que suena",
            "★ Aggiungi ciò che suona");
        Add("L_AddFavorite",
            "★ Ajouter aux favoris STR",
            "★ Add to STR favourites",
            "★ Zu STR-Favoriten",
            "★ Aan STR-favorieten toevoegen",
            "★ Añadir a favoritos STR",
            "★ Aggiungi ai preferiti STR");
        Add("L_FavOnKey",
            "Mettre sur une touche…",
            "Put on a key…",
            "Auf eine Taste legen…",
            "Op een toets zetten…",
            "Poner en una tecla…",
            "Metti su un tasto…");
        Add("L_FavRemove",
            "Retirer des favoris STR",
            "Remove from STR favourites",
            "Aus STR-Favoriten entfernen",
            "Uit STR-favorieten verwijderen",
            "Quitar de favoritos STR",
            "Togli dai preferiti STR");
        Add("L_FavRemoveGo",
            "Retirer",
            "Remove",
            "Entfernen",
            "Verwijderen",
            "Quitar",
            "Togli");
        Add("L_FavRemoveConfirm",
            "Retirer « {0} » des favoris STR ? Il disparaît aussi des autres enceintes et de l'ordinateur.",
            "Remove \"{0}\" from the STR favourites? It also goes from the other speakers and the computer.",
            "„{0}“ aus den STR-Favoriten entfernen? Er verschwindet auch von den anderen Lautsprechern und vom Computer.",
            "\"{0}\" uit de STR-favorieten verwijderen? Hij verdwijnt ook van de andere speakers en van de computer.",
            "¿Quitar «{0}» de los favoritos STR? También desaparece de los demás altavoces y del ordenador.",
            "Togliere \"{0}\" dai preferiti STR? Sparisce anche dagli altri diffusori e dal computer.");
        Add("S_FavNotPlayable",
            "« {0} » se lance depuis l'application STR (station sans adresse de flux).",
            "\"{0}\" plays from the STR app (station without a stream address).",
            "„{0}“ startet über die STR-App (Sender ohne Streamadresse).",
            "\"{0}\" start vanuit de STR-app (zender zonder streamadres).",
            "«{0}» se pone desde la aplicación STR (emisora sin dirección de flujo).",
            "\"{0}\" si avvia dall'app STR (stazione senza indirizzo di flusso).");
        Add("S_FavRemoved",
            "« {0} » retiré des favoris STR.",
            "\"{0}\" removed from the STR favourites.",
            "„{0}“ aus den STR-Favoriten entfernt.",
            "\"{0}\" uit de STR-favorieten verwijderd.",
            "«{0}» quitado de los favoritos STR.",
            "\"{0}\" tolto dai preferiti STR.");
        Add("S_FavNotRemoved",
            "« {0} » est toujours dans les favoris STR : l'enceinte ne l'a pas retiré.",
            "\"{0}\" is still in the STR favourites: the speaker did not remove it.",
            "„{0}“ ist noch in den STR-Favoriten: der Lautsprecher hat ihn nicht entfernt.",
            "\"{0}\" staat nog in de STR-favorieten: de speaker heeft hem niet verwijderd.",
            "«{0}» sigue en los favoritos STR: el altavoz no lo ha quitado.",
            "\"{0}\" è ancora nei preferiti STR: il diffusore non l'ha tolto.");
        Add("S_FavAdded",
            "« {0} » ajouté aux favoris STR.",
            "\"{0}\" added to the STR favourites.",
            "„{0}“ zu den STR-Favoriten hinzugefügt.",
            "\"{0}\" aan de STR-favorieten toegevoegd.",
            "«{0}» añadido a los favoritos STR.",
            "\"{0}\" aggiunto ai preferiti STR.");
        Add("S_FavAlready",
            "« {0} » est déjà dans les favoris STR.",
            "\"{0}\" is already in the STR favourites.",
            "„{0}“ ist schon in den STR-Favoriten.",
            "\"{0}\" staat al in de STR-favorieten.",
            "«{0}» ya está en los favoritos STR.",
            "\"{0}\" è già nei preferiti STR.");
        Add("S_FavNothing",
            "Rien à ajouter : l'enceinte ne joue pas de radio internet.",
            "Nothing to add: the speaker is not playing an internet radio.",
            "Nichts hinzuzufügen: der Lautsprecher spielt kein Internetradio.",
            "Niets toe te voegen: de speaker speelt geen internetradio.",
            "Nada que añadir: el altavoz no está poniendo una radio por internet.",
            "Niente da aggiungere: il diffusore non sta suonando una radio internet.");
        Add("S_FavAgentTooOld",
            "L'agent STR de cette enceinte ne sait pas encore ajouter un favori depuis le téléphone : mets-le à jour avec l'application STR sur ordinateur.",
            "The STR agent on this speaker cannot add a favourite from the phone yet: update it with the STR app on a computer.",
            "Der STR-Agent dieses Lautsprechers kann noch keinen Favoriten vom Telefon hinzufügen: aktualisiere ihn mit der STR-App am Computer.",
            "De STR-agent van deze speaker kan nog geen favoriet vanaf de telefoon toevoegen: werk hem bij met de STR-app op de computer.",
            "El agente STR de este altavoz aún no puede añadir un favorito desde el teléfono: actualízalo con la aplicación STR del ordenador.",
            "L'agente STR di questo diffusore non sa ancora aggiungere un preferito dal telefono: aggiornalo con l'app STR sul computer.");
        Add("L_LocalEmpty",
            "Aucune présélection locale. Ajoute la radio qui joue, une adresse, ou une station trouvée par la recherche (« Ajouter à Local »). Elles restent dans ce téléphone.",
            "No local presets yet. Add the radio that is playing, an address, or a station found by the search (“Add to Local”). They stay on this phone.",
            "Noch keine lokalen Presets. Füge den laufenden Sender, eine Adresse oder einen in der Suche gefundenen Sender hinzu („Zu Lokal hinzufügen“). Sie bleiben auf diesem Telefon.",
            "Nog geen lokale presets. Voeg de zender toe die speelt, een adres, of een zender uit de zoekfunctie (“Toevoegen aan Lokaal”). Ze blijven op deze telefoon.",
            "Aún no hay presintonías locales. Añade la radio que suena, una dirección o una emisora encontrada en la búsqueda («Añadir a Local»). Se quedan en este teléfono.",
            "Nessuna preselezione locale. Aggiungi la radio in riproduzione, un indirizzo o una stazione trovata con la ricerca («Aggiungi a Locale»). Restano su questo telefono.");
        Add("L_LocalAddPlaying",
            "Ajouter ce qui joue",
            "Add what is playing",
            "Laufenden Sender hinzufügen",
            "Wat speelt toevoegen",
            "Añadir lo que suena",
            "Aggiungi ciò che suona");
        Add("L_LocalAddUrl",
            "Ajouter une adresse",
            "Add an address",
            "Adresse hinzufügen",
            "Adres toevoegen",
            "Añadir una dirección",
            "Aggiungi un indirizzo");
        Add("L_LocalEditGo",
            "Renommer ou corriger l'adresse",
            "Rename or fix the address",
            "Umbenennen oder Adresse korrigieren",
            "Hernoemen of adres verbeteren",
            "Renombrar o corregir la dirección",
            "Rinomina o correggi l'indirizzo");
        Add("L_LocalEditUrl",
            "Modifier l'adresse",
            "Edit the address",
            "Adresse ändern",
            "Adres wijzigen",
            "Cambiar la dirección",
            "Modifica l'indirizzo");
        Add("L_LocalEditUrlTitle",
            "Adresse du flux",
            "Stream address",
            "Stream-Adresse",
            "Streamadres",
            "Dirección del flujo",
            "Indirizzo del flusso");
        Add("L_LocalEditUrlGo",
            "Enregistrer",
            "Save",
            "Speichern",
            "Opslaan",
            "Guardar",
            "Salva");
        Add("S_LocalUrlChanged",
            "Adresse de {0} modifiée.",
            "Address of {0} changed.",
            "Adresse von {0} geändert.",
            "Adres van {0} gewijzigd.",
            "Dirección de {0} cambiada.",
            "Indirizzo di {0} modificato.");
        Add("S_LocalUrlTaken",
            "Une autre station de la liste a déjà cette adresse.",
            "Another station in the list already has this address.",
            "Ein anderer Sender der Liste hat diese Adresse bereits.",
            "Een andere zender in de lijst heeft dit adres al.",
            "Otra emisora de la lista ya tiene esta dirección.",
            "Un'altra stazione dell'elenco ha già questo indirizzo.");
        Add("L_LocalReorder",
            "Ranger la liste",
            "Reorder the list",
            "Liste ordnen",
            "Lijst ordenen",
            "Ordenar la lista",
            "Riordina l'elenco");
        Add("L_LocalDragHint",
            "Pour changer l'ordre : appui long sur une station, puis glisse-la sur une autre. Ou « Ranger la liste » pour des flèches.",
            "To change the order: long-press a station, then drag it onto another. Or “Reorder the list” for arrows.",
            "Reihenfolge ändern: einen Sender lange drücken und auf einen anderen ziehen. Oder „Liste ordnen“ für Pfeile.",
            "Volgorde wijzigen: houd een zender lang ingedrukt en sleep hem op een andere. Of „Lijst ordenen” voor pijlen.",
            "Para cambiar el orden: mantén pulsada una emisora y arrástrala sobre otra. O «Ordenar la lista» para usar flechas.",
            "Per cambiare l'ordine: tieni premuta una stazione e trascinala su un'altra. Oppure «Riordina l'elenco» per le frecce.");
        Add("L_LocalReorderDone",
            "Terminé",
            "Done",
            "Fertig",
            "Klaar",
            "Hecho",
            "Fatto");
        Add("L_LocalMoveUp",
            "Monter",
            "Move up",
            "Nach oben",
            "Omhoog",
            "Subir",
            "Sposta su");
        Add("L_LocalMoveDown",
            "Descendre",
            "Move down",
            "Nach unten",
            "Omlaag",
            "Bajar",
            "Sposta giù");
        Add("L_LocalUrlTitle",
            "Adresse du flux",
            "Stream address",
            "Stream-Adresse",
            "Streamadres",
            "Dirección del flujo",
            "Indirizzo del flusso");
        Add("L_LocalUrlMessage",
            "Colle l'adresse http ou https de la radio.",
            "Paste the radio's http or https address.",
            "Füge die http- oder https-Adresse des Senders ein.",
            "Plak het http- of https-adres van de zender.",
            "Pega la dirección http o https de la radio.",
            "Incolla l'indirizzo http o https della radio.");
        Add("L_Next",
            "Suivant",
            "Next",
            "Weiter",
            "Volgende",
            "Siguiente",
            "Avanti");
        Add("L_LocalNameTitle",
            "Nom de la radio",
            "Radio name",
            "Name des Senders",
            "Naam van de zender",
            "Nombre de la radio",
            "Nome della radio");
        Add("L_LocalNameMessage",
            "Le nom affiché dans la liste.",
            "The name shown in the list.",
            "Der Name in der Liste.",
            "De naam in de lijst.",
            "El nombre que se muestra en la lista.",
            "Il nome mostrato nell'elenco.");
        Add("L_LocalAddGo",
            "Ajouter",
            "Add",
            "Hinzufügen",
            "Toevoegen",
            "Añadir",
            "Aggiungi");
        Add("L_LocalRenameTitle",
            "Renommer la présélection",
            "Rename the preset",
            "Preset umbenennen",
            "Preset hernoemen",
            "Renombrar la presintonía",
            "Rinomina la preselezione");
        Add("L_LocalRemoveGo",
            "Retirer",
            "Remove",
            "Entfernen",
            "Verwijderen",
            "Quitar",
            "Rimuovi");
        Add("L_LocalRemoveConfirm",
            "Retirer {0} des présélections locales ?",
            "Remove {0} from the local presets?",
            "{0} aus den lokalen Presets entfernen?",
            "{0} uit de lokale presets verwijderen?",
            "¿Quitar {0} de las presintonías locales?",
            "Rimuovere {0} dalle preselezioni locali?");
        Add("S_LocalNothing",
            "Rien à ajouter : seule une radio internet dont l'adresse est connue peut être gardée.",
            "Nothing to add: only an internet radio whose address is known can be kept.",
            "Nichts hinzuzufügen: Nur ein Internetradio mit bekannter Adresse kann gespeichert werden.",
            "Niets toe te voegen: alleen een internetradio met een bekend adres kan worden bewaard.",
            "Nada que añadir: solo se puede guardar una radio por internet cuya dirección se conoce.",
            "Niente da aggiungere: si può salvare solo una radio internet di cui si conosce l'indirizzo.");
        Add("S_LocalBadUrl",
            "Adresse non valable : elle doit commencer par http:// ou https://.",
            "Invalid address: it must start with http:// or https://.",
            "Ungültige Adresse: Sie muss mit http:// oder https:// beginnen.",
            "Ongeldig adres: het moet beginnen met http:// of https://.",
            "Dirección no válida: debe empezar por http:// o https://.",
            "Indirizzo non valido: deve iniziare con http:// o https://.");
        Add("S_LocalAlready",
            "{0} est déjà dans la liste locale.",
            "{0} is already in the local list.",
            "{0} ist bereits in der lokalen Liste.",
            "{0} staat al in de lokale lijst.",
            "{0} ya está en la lista local.",
            "{0} è già nell'elenco locale.");
        Add("S_LocalFull",
            "La liste locale est pleine ({0} présélections).",
            "The local list is full ({0} presets).",
            "Die lokale Liste ist voll ({0} Presets).",
            "De lokale lijst is vol ({0} presets).",
            "La lista local está llena ({0} presintonías).",
            "L'elenco locale è pieno ({0} preselezioni).");
        Add("S_LocalAdded",
            "{0} ajoutée aux présélections locales.",
            "{0} added to the local presets.",
            "{0} zu den lokalen Presets hinzugefügt.",
            "{0} toegevoegd aan de lokale presets.",
            "{0} añadida a las presintonías locales.",
            "{0} aggiunta alle preselezioni locali.");
        Add("S_LocalRenamed",
            "Renommée : {0}.",
            "Renamed: {0}.",
            "Umbenannt: {0}.",
            "Hernoemd: {0}.",
            "Renombrada: {0}.",
            "Rinominata: {0}.");
        Add("S_LocalRemoved",
            "{0} retirée.",
            "{0} removed.",
            "{0} entfernt.",
            "{0} verwijderd.",
            "{0} quitada.",
            "{0} rimossa.");
        Add("S_LocalNotSaved",
            "La liste n'a pas pu être enregistrée sur le téléphone.",
            "The list could not be saved on the phone.",
            "Die Liste konnte nicht auf dem Telefon gespeichert werden.",
            "De lijst kon niet op de telefoon worden opgeslagen.",
            "No se pudo guardar la lista en el teléfono.",
            "Impossibile salvare l'elenco sul telefono.");
        Add("L_VoiceTitle",
            "Message vocal",
            "Voice message",
            "Sprachnachricht",
            "Spraakbericht",
            "Mensaje de voz",
            "Messaggio vocale");
        Add("L_VoiceTextPlaceholder",
            "Texte à lire sur l'enceinte",
            "Text for the speaker to read",
            "Text, den der Lautsprecher vorliest",
            "Tekst die de luidspreker voorleest",
            "Texto que leerá el altavoz",
            "Testo da leggere sul diffusore");
        Add("L_VoiceSpeak",
            "Lire",
            "Read",
            "Vorlesen",
            "Voorlezen",
            "Leer",
            "Leggi");
        Add("L_VoiceHint",
            "Le micro n'enregistre que pendant l'appui sur le bouton rond ; le son part vers ton enceinte, sur le réseau local, puis est effacé du téléphone. L'enceinte joue le message puis reprend ce qu'elle jouait. Le texte est lu par la voix de Google : il passe par Google, et l'enceinte doit avoir accès à internet. En groupe, le message passe par l'enceinte choisie.",
            "The microphone records only while you hold the round button; the sound goes to your speaker over the local network, then is deleted from the phone. The speaker plays the message, then goes back to what it was playing. The text is read by Google's voice: it goes through Google, and the speaker needs internet access. In a group, the message goes to the selected speaker.",
            "Das Mikrofon nimmt nur auf, solange du den runden Knopf hältst; der Ton geht über das lokale Netz an deinen Lautsprecher und wird danach vom Telefon gelöscht. Der Lautsprecher spielt die Nachricht und setzt dann fort, was er gespielt hat. Der Text wird von der Google-Stimme gelesen: Er läuft über Google, und der Lautsprecher braucht Internetzugang. In einer Gruppe geht die Nachricht an den gewählten Lautsprecher.",
            "De microfoon neemt alleen op terwijl je de ronde knop vasthoudt; het geluid gaat via het lokale netwerk naar je speaker en wordt daarna van de telefoon gewist. De luidspreker speelt het bericht en gaat daarna verder met wat hij speelde. De tekst wordt voorgelezen door de stem van Google: hij gaat via Google, en de luidspreker heeft internettoegang nodig. In een groep gaat het bericht naar de gekozen luidspreker.",
            "El micrófono solo graba mientras mantienes el botón redondo; el sonido va a tu altavoz por la red local y luego se borra del teléfono. El altavoz reproduce el mensaje y luego vuelve a lo que sonaba. El texto lo lee la voz de Google: pasa por Google, y el altavoz necesita acceso a internet. En un grupo, el mensaje va al altavoz elegido.",
            "Il microfono registra solo mentre tieni premuto il pulsante rotondo; il suono va al tuo diffusore sulla rete locale, poi viene cancellato dal telefono. Il diffusore riproduce il messaggio, poi riprende ciò che suonava. Il testo è letto dalla voce di Google: passa da Google, e il diffusore deve avere accesso a internet. In un gruppo, il messaggio va al diffusore scelto.");
        Add("S_VoiceNoMic",
            "Le micro n'est pas autorisé. Autorise-le dans les réglages d'Android.",
            "The microphone is not allowed. Allow it in the Android settings.",
            "Das Mikrofon ist nicht erlaubt. Erlaube es in den Android-Einstellungen.",
            "De microfoon is niet toegestaan. Sta hem toe in de Android-instellingen.",
            "El micrófono no está permitido. Permítelo en los ajustes de Android.",
            "Il microfono non è autorizzato. Autorizzalo nelle impostazioni di Android.");
        Add("S_VoiceMicFailed",
            "Le micro n'a pas pu démarrer.",
            "The microphone could not start.",
            "Das Mikrofon konnte nicht starten.",
            "De microfoon kon niet starten.",
            "No se pudo iniciar el micrófono.",
            "Impossibile avviare il microfono.");
        Add("S_VoiceCancelled",
            "Message abandonné.",
            "Message discarded.",
            "Nachricht verworfen.",
            "Bericht verworpen.",
            "Mensaje descartado.",
            "Messaggio annullato.");
        Add("S_VoiceNothing",
            "Rien n'a été enregistré.",
            "Nothing was recorded.",
            "Es wurde nichts aufgenommen.",
            "Er is niets opgenomen.",
            "No se ha grabado nada.",
            "Non è stato registrato nulla.");
        Add("S_VoiceTooBig",
            "Message trop lourd pour l'enceinte (8 Mo au plus).",
            "Message too large for the speaker (8 MB at most).",
            "Nachricht zu groß für den Lautsprecher (höchstens 8 MB).",
            "Bericht te groot voor de luidspreker (hoogstens 8 MB).",
            "Mensaje demasiado grande para el altavoz (8 MB como máximo).",
            "Messaggio troppo grande per il diffusore (8 MB al massimo).");
        Add("S_VoiceSending",
            "Envoi à l'enceinte…",
            "Sending to the speaker…",
            "Wird an den Lautsprecher gesendet…",
            "Versturen naar de luidspreker…",
            "Enviando al altavoz…",
            "Invio al diffusore…");
        Add("S_VoiceSent",
            "Message envoyé à {0}.",
            "Message sent to {0}.",
            "Nachricht an {0} gesendet.",
            "Bericht verstuurd naar {0}.",
            "Mensaje enviado a {0}.",
            "Messaggio inviato a {0}.");
        Add("S_VoiceSpoken",
            "Texte envoyé à {0}.",
            "Text sent to {0}.",
            "Text an {0} gesendet.",
            "Tekst verstuurd naar {0}.",
            "Texto enviado a {0}.",
            "Testo inviato a {0}.");
        Add("S_VoiceSpokenFor",
            "Texte envoyé à {0} : environ {1} s de message.",
            "Text sent to {0}: about {1} s of message.",
            "Text an {0} gesendet: etwa {1} s Nachricht.",
            "Tekst verzonden naar {0}: ongeveer {1} s bericht.",
            "Texto enviado a {0}: unos {1} s de mensaje.",
            "Testo inviato a {0}: circa {1} s di messaggio.");
        Add("S_VoiceNoNetwork",
            "Le téléphone n'a pas d'adresse sur le réseau de l'enceinte.",
            "The phone has no address on the speaker's network.",
            "Das Telefon hat keine Adresse im Netzwerk des Lautsprechers.",
            "De telefoon heeft geen adres op het netwerk van de luidspreker.",
            "El teléfono no tiene dirección en la red del altavoz.",
            "Il telefono non ha un indirizzo sulla rete del diffusore.");
        Add("S_VoiceNotFetched",
            "L'enceinte n'est pas venue chercher le message. Le Wi-Fi isole peut-être les appareils (réseau invité).",
            "The speaker did not fetch the message. The Wi-Fi may be isolating devices (guest network).",
            "Der Lautsprecher hat die Nachricht nicht abgeholt. Das WLAN isoliert vielleicht die Geräte (Gastnetz).",
            "De luidspreker heeft het bericht niet opgehaald. De wifi isoleert misschien de apparaten (gastnetwerk).",
            "El altavoz no recogió el mensaje. Quizá la wifi aísla los dispositivos (red de invitados).",
            "Il diffusore non ha prelevato il messaggio. Forse il Wi-Fi isola i dispositivi (rete ospiti).");
        Add("S_VoiceNeedAgent",
            "Le message vocal demande l'agent STR.",
            "The voice message needs the STR agent.",
            "Die Sprachnachricht erfordert den STR-Agenten.",
            "Het spraakbericht vereist de STR-agent.",
            "El mensaje de voz requiere el agente STR.",
            "Il messaggio vocale richiede l'agente STR.");
        Add("S_VoiceUnsupported",
            "L'agent STR de cette enceinte ne connaît pas encore les annonces. Mets-le à jour.",
            "This speaker's STR agent does not know announcements yet. Update it.",
            "Der STR-Agent dieses Lautsprechers kennt noch keine Durchsagen. Aktualisiere ihn.",
            "De STR-agent van deze luidspreker kent nog geen aankondigingen. Werk hem bij.",
            "El agente STR de este altavoz aún no admite anuncios. Actualízalo.",
            "L'agente STR di questo diffusore non conosce ancora gli annunci. Aggiornalo.");
        Add("L_VoiceHoldHint",
            "Maintiens pour parler, relâche pour envoyer",
            "Hold to talk, release to send",
            "Halten zum Sprechen, loslassen zum Senden",
            "Ingedrukt houden om te spreken, loslaten om te versturen",
            "Mantén pulsado para hablar, suelta para enviar",
            "Tieni premuto per parlare, rilascia per inviare");
        Add("L_VoiceReleaseHint",
            "Relâche pour envoyer",
            "Release to send",
            "Loslassen zum Senden",
            "Loslaten om te versturen",
            "Suelta para enviar",
            "Rilascia per inviare");
        Add("S_VoiceRecording",
            "Je t'écoute… relâche pour envoyer (1 minute au plus).",
            "Listening… release to send (1 minute at most).",
            "Ich höre zu… loslassen zum Senden (höchstens 1 Minute).",
            "Ik luister… loslaten om te versturen (hoogstens 1 minuut).",
            "Te escucho… suelta para enviar (1 minuto como máximo).",
            "Ti ascolto… rilascia per inviare (1 minuto al massimo).");
        Add("S_VoiceHold",
            "Maintiens le bouton pendant que tu parles, puis relâche-le pour envoyer.",
            "Hold the button while you speak, then release it to send.",
            "Halte die Taste gedrückt, während du sprichst, und lass sie dann zum Senden los.",
            "Houd de knop ingedrukt terwijl je spreekt en laat hem dan los om te versturen.",
            "Mantén pulsado el botón mientras hablas y suéltalo para enviar.",
            "Tieni premuto il pulsante mentre parli, poi rilascialo per inviare.");
        Add("L_VoiceKeep",
            "Garder",
            "Keep",
            "Behalten",
            "Bewaren",
            "Guardar",
            "Salva");
        Add("L_VoiceTexts",
            "Textes gardés",
            "Kept texts",
            "Gespeicherte Texte",
            "Bewaarde teksten",
            "Textos guardados",
            "Testi salvati");
        Add("L_VoiceTextEditTitle",
            "Modifier le texte",
            "Edit the text",
            "Text bearbeiten",
            "Tekst bewerken",
            "Editar el texto",
            "Modifica il testo");
        Add("L_VoiceTextEditMessage",
            "Le texte que l'enceinte lira.",
            "The text the speaker will read.",
            "Der Text, den der Lautsprecher vorliest.",
            "De tekst die de luidspreker zal voorlezen.",
            "El texto que leerá el altavoz.",
            "Il testo che il diffusore leggerà.");
        Add("L_VoiceTextEditGo",
            "Modifier",
            "Edit",
            "Bearbeiten",
            "Bewerken",
            "Editar",
            "Modifica");
        Add("L_VoiceTextDeleteGo",
            "Supprimer",
            "Delete",
            "Löschen",
            "Verwijderen",
            "Eliminar",
            "Elimina");
        Add("L_VoiceTextDeleteConfirm",
            "Supprimer « {0} » ?",
            "Delete “{0}”?",
            "„{0}“ löschen?",
            "“{0}” verwijderen?",
            "¿Eliminar «{0}»?",
            "Eliminare «{0}»?");
        Add("S_VoiceTextAlready",
            "Ce texte est déjà gardé.",
            "This text is already kept.",
            "Dieser Text ist bereits gespeichert.",
            "Deze tekst is al bewaard.",
            "Este texto ya está guardado.",
            "Questo testo è già salvato.");
        Add("S_VoiceTextsFull",
            "{0} textes au plus : supprimes-en un pour en garder un autre.",
            "{0} texts at most: delete one to keep another.",
            "Höchstens {0} Texte: Lösche einen, um einen anderen zu behalten.",
            "Hoogstens {0} teksten: verwijder er een om een andere te bewaren.",
            "{0} textos como máximo: elimina uno para guardar otro.",
            "{0} testi al massimo: eliminane uno per salvarne un altro.");
        Add("S_VoiceTextKept",
            "Texte gardé.",
            "Text kept.",
            "Text gespeichert.",
            "Tekst bewaard.",
            "Texto guardado.",
            "Testo salvato.");
        Add("S_VoiceTextEdited",
            "Texte modifié.",
            "Text edited.",
            "Text bearbeitet.",
            "Tekst bewerkt.",
            "Texto editado.",
            "Testo modificato.");
        Add("S_VoiceTextDeleted",
            "Texte supprimé.",
            "Text deleted.",
            "Text gelöscht.",
            "Tekst verwijderd.",
            "Texto eliminado.",
            "Testo eliminato.");

        // ---------------------------------------------------------- Volume des annonces, sauvegarde des favoris (1.9.0)
        Add("L_VoiceVolumeSpeaker",
            "Volume des annonces : celui de l'enceinte",
            "Announcement volume: the speaker's own",
            "Lautstärke der Durchsagen: die des Lautsprechers",
            "Volume van aankondigingen: dat van de speaker",
            "Volumen de los anuncios: el del altavoz",
            "Volume degli annunci: quello del diffusore");
        Add("L_VoiceVolumeValue",
            "Volume des annonces : {0} %",
            "Announcement volume: {0} %",
            "Lautstärke der Durchsagen: {0} %",
            "Volume van aankondigingen: {0} %",
            "Volumen de los anuncios: {0} %",
            "Volume degli annunci: {0} %");
        // ---------------------------------------------------------- Mise à jour (version GitHub)
        Add("L_UpdateTitle", "MISE À JOUR", "UPDATE", "AKTUALISIERUNG", "UPDATE", "ACTUALIZACIÓN", "AGGIORNAMENTO");
        Add("L_UpdateInstalled", "Version installée : {0}", "Installed version: {0}", "Installierte Version: {0}", "Geïnstalleerde versie: {0}", "Versión instalada: {0}", "Versione installata: {0}");
        Add("L_UpdateAuto",
            "Vérifier automatiquement auprès de GitHub (l'application à chaque lancement, l'agent STR une fois par jour)",
            "Check automatically with GitHub (the app at every launch, the STR agent once a day)",
            "Automatisch bei GitHub prüfen (die App bei jedem Start, den STR-Agenten einmal am Tag)",
            "Automatisch controleren bij GitHub (de app bij elke start, de STR-agent één keer per dag)",
            "Comprobar automáticamente en GitHub (la aplicación en cada inicio, el agente STR una vez al día)",
            "Controlla automaticamente su GitHub (l'app a ogni avvio, l'agente STR una volta al giorno)");
        Add("L_UpdateCheck", "Vérifier maintenant", "Check now", "Jetzt prüfen", "Nu controleren", "Comprobar ahora", "Controlla ora");
        Add("L_UpdateAvailable", "Version {0} disponible", "Version {0} available", "Version {0} verfügbar", "Versie {0} beschikbaar", "Versión {0} disponible", "Versione {0} disponibile");
        Add("L_UpdateNotes", "Nouveautés", "What's new", "Neuigkeiten", "Nieuw", "Novedades", "Novità");
        Add("L_UpdateInstall", "Installer", "Install", "Installieren", "Installeren", "Instalar", "Installa");
        Add("L_UpdateLater", "Plus tard", "Later", "Später", "Later", "Más tarde", "Più tardi");
        Add("L_AgentNewTitle",
            "AGENT STR : NOUVELLE VERSION",
            "STR AGENT: NEW VERSION",
            "STR-AGENT: NEUE VERSION",
            "STR-AGENT: NIEUWE VERSIE",
            "AGENTE STR: NUEVA VERSIÓN",
            "AGENTE STR: NUOVA VERSIONE");
        Add("L_AgentNewSummary",
            "La version {0} de l'agent STR est disponible.",
            "Version {0} of the STR agent is available.",
            "Version {0} des STR-Agenten ist verfügbar.",
            "Versie {0} van de STR-agent is beschikbaar.",
            "La versión {0} del agente STR está disponible.",
            "La versione {0} dell'agente STR è disponibile.");
        Add("L_AgentNewSpeakers",
            "À mettre à jour : {0}",
            "To update: {0}",
            "Zu aktualisieren: {0}",
            "Bij te werken: {0}",
            "Por actualizar: {0}",
            "Da aggiornare: {0}");
        Add("L_AgentNewBody",
            "L'agent se met à jour avec l'application STR sur ordinateur, pas depuis le téléphone. La version est lue sur GitHub au plus une fois par jour.",
            "The agent is updated with the STR app on a computer, not from the phone. The version is read from GitHub at most once a day.",
            "Der Agent wird mit der STR-App am Computer aktualisiert, nicht vom Telefon aus. Die Version wird höchstens einmal am Tag auf GitHub gelesen.",
            "De agent wordt bijgewerkt met de STR-app op de computer, niet vanaf de telefoon. De versie wordt hoogstens één keer per dag op GitHub gelezen.",
            "El agente se actualiza con la aplicación STR del ordenador, no desde el teléfono. La versión se lee en GitHub como mucho una vez al día.",
            "L'agente si aggiorna con l'app STR sul computer, non dal telefono. La versione viene letta su GitHub al massimo una volta al giorno.");
        Add("L_AgentNewShort",
            "{0} dispo",
            "{0} available",
            "{0} verfügbar",
            "{0} beschikbaar",
            "{0} disponible",
            "{0} disponibile");
        Add("L_UpdateOpenPage", "Ouvrir la page de la version", "Open the release page", "Versionsseite öffnen", "Versiepagina openen", "Abrir la página de la versión", "Apri la pagina della versione");
        Add("L_UpdateDownloading", "Téléchargement… {0} %", "Downloading… {0}%", "Download… {0} %", "Downloaden… {0}%", "Descargando… {0} %", "Download… {0}%");
        Add("L_UpdateHint",
            "Le fichier est vérifié avant l'installation (taille et empreinte publiées sur GitHub). Android te demande ensuite de confirmer.",
            "The file is checked before installing (size and fingerprint published on GitHub). Android then asks you to confirm.",
            "Die Datei wird vor der Installation geprüft (auf GitHub veröffentlichte Größe und Prüfsumme). Danach fragt Android nach deiner Bestätigung.",
            "Het bestand wordt vóór de installatie gecontroleerd (grootte en vingerafdruk zoals op GitHub). Daarna vraagt Android om te bevestigen.",
            "El archivo se comprueba antes de instalar (tamaño y huella publicados en GitHub). Después Android te pide confirmar.",
            "Il file viene controllato prima dell'installazione (dimensione e impronta pubblicate su GitHub). Poi Android ti chiede di confermare.");
        Add("S_UpdateChecking", "Vérification…", "Checking…", "Prüfung…", "Controleren…", "Comprobando…", "Controllo…");
        Add("S_UpdateNone", "Tu as la dernière version ({0}).", "You have the latest version ({0}).", "Du hast die neueste Version ({0}).", "Je hebt de nieuwste versie ({0}).", "Tienes la última versión ({0}).", "Hai l'ultima versione ({0}).");
        Add("S_UpdateFound", "La version {0} est disponible.", "Version {0} is available.", "Version {0} ist verfügbar.", "Versie {0} is beschikbaar.", "La versión {0} está disponible.", "La versione {0} è disponibile.");
        Add("S_UpdateCheckFailed",
            "Vérification impossible : GitHub n'a pas répondu. Le téléphone a-t-il accès à internet ?",
            "Could not check: GitHub did not answer. Does the phone have internet access?",
            "Prüfung nicht möglich: GitHub hat nicht geantwortet. Hat das Telefon Internetzugang?",
            "Controle niet mogelijk: GitHub antwoordde niet. Heeft de telefoon internet?",
            "No se pudo comprobar: GitHub no respondió. ¿Tiene el teléfono acceso a internet?",
            "Controllo impossibile: GitHub non ha risposto. Il telefono ha accesso a internet?");
        Add("S_UpdateAllowInstall",
            "Autorise SoundReborn Remote à installer des applications dans l'écran qui vient de s'ouvrir, puis reviens et touche « Installer ».",
            "Allow SoundReborn Remote to install apps in the screen that just opened, then come back and tap \"Install\".",
            "Erlaube SoundReborn Remote im eben geöffneten Bildschirm, Apps zu installieren, komm zurück und tippe auf „Installieren“.",
            "Sta SoundReborn Remote toe om apps te installeren in het scherm dat net openging, kom terug en tik op „Installeren”.",
            "Permite que SoundReborn Remote instale aplicaciones en la pantalla que se acaba de abrir, vuelve y toca «Instalar».",
            "Consenti a SoundReborn Remote di installare app nella schermata appena aperta, poi torna e tocca «Installa».");
        Add("S_UpdateInstallerOpened",
            "Fichier vérifié. Confirme l'installation dans l'écran d'Android.",
            "File checked. Confirm the installation in Android's screen.",
            "Datei geprüft. Bestätige die Installation im Android-Bildschirm.",
            "Bestand gecontroleerd. Bevestig de installatie in het scherm van Android.",
            "Archivo comprobado. Confirma la instalación en la pantalla de Android.",
            "File controllato. Conferma l'installazione nella schermata di Android.");
        Add("S_UpdateCancelled", "Téléchargement annulé.", "Download cancelled.", "Download abgebrochen.", "Download geannuleerd.", "Descarga cancelada.", "Download annullato.");
        Add("S_UpdateBadFile",
            "Le fichier téléchargé ne correspond pas à celui publié sur GitHub : il n'est pas installé.",
            "The downloaded file does not match the one published on GitHub: it is not installed.",
            "Die heruntergeladene Datei entspricht nicht der auf GitHub veröffentlichten: Sie wird nicht installiert.",
            "Het gedownloade bestand komt niet overeen met dat op GitHub: het wordt niet geïnstalleerd.",
            "El archivo descargado no coincide con el publicado en GitHub: no se instala.",
            "Il file scaricato non corrisponde a quello pubblicato su GitHub: non viene installato.");
        Add("S_UpdateDownloadFailed",
            "Le téléchargement a échoué. Tu peux réessayer, ou installer depuis la page de la version.",
            "The download failed. You can try again, or install from the release page.",
            "Der Download ist fehlgeschlagen. Versuch es noch einmal oder installiere über die Versionsseite.",
            "De download is mislukt. Probeer opnieuw of installeer via de versiepagina.",
            "La descarga falló. Puedes reintentarlo o instalar desde la página de la versión.",
            "Il download non è riuscito. Puoi riprovare o installare dalla pagina della versione.");

        Add("L_BackupTitle",
            "SAUVEGARDE",
            "BACKUP",
            "SICHERUNG",
            "BACK-UP",
            "COPIA DE SEGURIDAD",
            "BACKUP");
        Add("L_BackupHint",
            "Un seul fichier avec tout ce qui peut se perdre : les présélections « Local », les textes gardés et les réglages de l'application (langue, thème, mises à jour, volume des messages, enceintes connues), plus ce que l'agent STR garde pour l'enceinte sélectionnée (touches 1 à 12, réveils, volumes de départ et maximum, touche de répétition, écran). Garde-le où tu veux (Drive, e-mail…). La restauration dit ce qu'elle va faire avant de le faire ; elle ajoute les présélections et textes qui manquent, reprend les réglages, et remet la partie enceinte sur l'enceinte sélectionnée — ce qui permet aussi de recopier une enceinte sur une autre. Le groupe permanent n'y est pas. Une touche Spotify ne joue que si l'enceinte est connectée au même compte Spotify.",
            "One file with everything that can be lost: the local presets, the kept texts and the app settings (language, theme, updates, message volume, known speakers), plus what the STR agent keeps for the selected speaker (keys 1 to 12, alarms, start and maximum volumes, snooze key, display). Keep it wherever you like (Drive, e-mail…). Restoring says what it will do before doing it; it adds the missing presets and texts, takes over the settings, and puts the speaker part back on the selected speaker — which also lets you copy one speaker onto another. The permanent group is not included. A Spotify key only plays if the speaker is signed in to the same Spotify account.",
            "Eine einzige Datei mit allem, was verloren gehen kann: die lokalen Presets, die gespeicherten Texte und die App-Einstellungen (Sprache, Design, Updates, Nachrichtenlautstärke, bekannte Lautsprecher), dazu, was der STR-Agent für den ausgewählten Lautsprecher bewahrt (Tasten 1 bis 12, Wecker, Start- und Höchstlautstärke, Schlummertaste, Display). Bewahre sie auf, wo du willst (Drive, E-Mail…). Die Wiederherstellung sagt, was sie tun wird, bevor sie es tut; sie fügt fehlende Presets und Texte hinzu, übernimmt die Einstellungen und schreibt den Lautsprecher-Teil auf den ausgewählten Lautsprecher — so lässt sich auch ein Lautsprecher auf einen anderen übertragen. Die feste Gruppe ist nicht enthalten. Eine Spotify-Taste spielt nur, wenn der Lautsprecher mit demselben Spotify-Konto verbunden ist.",
            "Eén bestand met alles wat verloren kan gaan: de lokale presets, de bewaarde teksten en de app-instellingen (taal, thema, updates, berichtvolume, bekende speakers), plus wat de STR-agent voor de geselecteerde speaker bewaart (toetsen 1 tot 12, wekkers, start- en maximumvolume, sluimertoets, scherm). Bewaar het waar je wilt (Drive, e-mail…). Terugzetten zegt wat het gaat doen voordat het dat doet; het voegt ontbrekende presets en teksten toe, neemt de instellingen over en zet het speakerdeel terug op de geselecteerde speaker — zo kun je ook een speaker naar een andere kopiëren. De vaste groep zit er niet in. Een Spotify-toets speelt alleen als de speaker met hetzelfde Spotify-account verbonden is.",
            "Un solo archivo con todo lo que se puede perder: las presintonías «Local», los textos guardados y los ajustes de la aplicación (idioma, tema, actualizaciones, volumen de los mensajes, altavoces conocidos), más lo que el agente STR guarda para el altavoz seleccionado (teclas 1 a 12, alarmas, volúmenes de inicio y máximo, tecla de repetición, pantalla). Guárdalo donde quieras (Drive, correo…). La restauración dice lo que va a hacer antes de hacerlo; añade las presintonías y textos que faltan, retoma los ajustes y devuelve la parte del altavoz al altavoz seleccionado — lo que también permite copiar un altavoz a otro. El grupo permanente no está incluido. Una tecla de Spotify solo suena si el altavoz está conectado a la misma cuenta de Spotify.",
            "Un solo file con tutto ciò che si può perdere: le preselezioni «Locale», i testi salvati e le impostazioni dell'app (lingua, tema, aggiornamenti, volume dei messaggi, diffusori conosciuti), più ciò che l'agente STR conserva per il diffusore selezionato (tasti da 1 a 12, sveglie, volume di avvio e massimo, tasto posticipa, display). Conservalo dove vuoi (Drive, e-mail…). Il ripristino dice cosa farà prima di farlo; aggiunge le preselezioni e i testi mancanti, riprende le impostazioni e rimette la parte del diffusore sul diffusore selezionato — il che permette anche di copiare un diffusore su un altro. Il gruppo permanente non è incluso. Un tasto Spotify suona solo se il diffusore è collegato allo stesso account Spotify.");
        Add("L_BackupNoSpeaker",
            "Aucune enceinte choisie : seule l'application sera sauvegardée.",
            "No speaker chosen: only the app will be backed up.",
            "Kein Lautsprecher gewählt: Nur die App wird gesichert.",
            "Geen speaker gekozen: alleen de app wordt bewaard.",
            "Ningún altavoz elegido: solo se guardará la aplicación.",
            "Nessun diffusore scelto: verrà salvata solo l'app.");
        Add("L_BackupSpeakerNoAgent",
            "{0} n'a pas l'agent STR : seule l'application sera sauvegardée.",
            "{0} has no STR agent: only the app will be backed up.",
            "{0} hat keinen STR-Agenten: Nur die App wird gesichert.",
            "{0} heeft geen STR-agent: alleen de app wordt bewaard.",
            "{0} no tiene el agente STR: solo se guardará la aplicación.",
            "{0} non ha l'agente STR: verrà salvata solo l'app.");
        Add("S_FullBackupSaved",
            "Fichier prêt : réglages, {0} présélection(s) « Local », {1} texte(s) ; {2} : {3} touche(s), {4} réveil(s).",
            "File ready: settings, {0} local preset(s), {1} text(s) – {2}: {3} key(s), {4} alarm(s).",
            "Datei bereit: Einstellungen, {0} lokale(s) Preset(s), {1} Text(e) – {2}: {3} Taste(n), {4} Wecker.",
            "Bestand klaar: instellingen, {0} lokale preset(s), {1} tekst(en) – {2}: {3} toets(en), {4} wekker(s).",
            "Archivo listo: ajustes, {0} presintonía(s) «Local», {1} texto(s) – {2}: {3} tecla(s), {4} alarma(s).",
            "File pronto: impostazioni, {0} preselezione/i «Locale», {1} testo/i; {2}: {3} tasto/i, {4} sveglia/e.");
        Add("S_FullBackupAppOnly",
            "Fichier prêt : réglages, {0} présélection(s) « Local », {1} texte(s). Aucune enceinte avec l'agent STR : sa partie n'y est pas.",
            "File ready: settings, {0} local preset(s), {1} text(s). No speaker with the STR agent: its part is not included.",
            "Datei bereit: Einstellungen, {0} lokale(s) Preset(s), {1} Text(e). Kein Lautsprecher mit STR-Agent: sein Teil fehlt.",
            "Bestand klaar: instellingen, {0} lokale preset(s), {1} tekst(en). Geen speaker met de STR-agent: zijn deel ontbreekt.",
            "Archivo listo: ajustes, {0} presintonía(s) «Local», {1} texto(s). Ningún altavoz con el agente STR: su parte no está incluida.",
            "File pronto: impostazioni, {0} preselezione/i «Locale», {1} testo/i. Nessun diffusore con l'agente STR: la sua parte non c'è.");
        Add("S_FullBackupSpeakerFailed",
            "Fichier prêt : réglages, {0} présélection(s) « Local », {1} texte(s). {2} n'a pas pu être lue ({3}) : sa partie n'y est pas.",
            "File ready: settings, {0} local preset(s), {1} text(s). {2} could not be read ({3}): its part is not included.",
            "Datei bereit: Einstellungen, {0} lokale(s) Preset(s), {1} Text(e). {2} konnte nicht gelesen werden ({3}): sein Teil fehlt.",
            "Bestand klaar: instellingen, {0} lokale preset(s), {1} tekst(en). {2} kon niet gelezen worden ({3}): zijn deel ontbreekt.",
            "Archivo listo: ajustes, {0} presintonía(s) «Local», {1} texto(s). No se pudo leer {2} ({3}): su parte no está incluida.",
            "File pronto: impostazioni, {0} preselezione/i «Locale», {1} testo/i. Impossibile leggere {2} ({3}): la sua parte non c'è.");
        Add("L_BackupRestoreAsk",
            "Restaurer la sauvegarde du {0} ?",
            "Restore the backup from {0}?",
            "Die Sicherung vom {0} wiederherstellen?",
            "De back-up van {0} terugzetten?",
            "¿Restaurar la copia del {0}?",
            "Ripristinare il backup del {0}?");
        Add("L_BackupRestoreApp",
            "{0} présélection(s) « Local » et {1} texte(s), ajoutés s'ils manquent.",
            "{0} local preset(s) and {1} text(s), added if missing.",
            "{0} lokale(s) Preset(s) und {1} Text(e), hinzugefügt, falls sie fehlen.",
            "{0} lokale preset(s) en {1} tekst(en), toegevoegd als ze ontbreken.",
            "{0} presintonía(s) «Local» y {1} texto(s), añadidos si faltan.",
            "{0} preselezione/i «Locale» e {1} testo/i, aggiunti se mancano.");
        Add("L_BackupRestoreAppSettings",
            "Les réglages de l'application, et {0} présélection(s) « Local » et {1} texte(s), ajoutés s'ils manquent.",
            "The app settings, and {0} local preset(s) and {1} text(s), added if missing.",
            "Die App-Einstellungen sowie {0} lokale(s) Preset(s) und {1} Text(e), hinzugefügt, falls sie fehlen.",
            "De app-instellingen, en {0} lokale preset(s) en {1} tekst(en), toegevoegd als ze ontbreken.",
            "Los ajustes de la aplicación, y {0} presintonía(s) «Local» y {1} texto(s), añadidos si faltan.",
            "Le impostazioni dell'app, e {0} preselezione/i «Locale» e {1} testo/i, aggiunti se mancano.");
        Add("L_BackupRestoreSpeaker",
            "Sur {0} : les réglages de « {1} » ({2} touche(s), {3} réveil(s)). Les touches du fichier remplacent celles de {0} (les autres ne changent pas) ; ses réveils sont remplacés.",
            "On {0}: the settings of \"{1}\" ({2} key(s), {3} alarm(s)). The keys in the file replace those of {0} (the others stay), and its alarms are replaced.",
            "Auf {0}: die Einstellungen von „{1}“ ({2} Taste(n), {3} Wecker). Die Tasten der Datei ersetzen die von {0} (die anderen bleiben) – seine Wecker werden ersetzt.",
            "Op {0}: de instellingen van „{1}” ({2} toets(en), {3} wekker(s)). De toetsen uit het bestand vervangen die van {0} (de andere blijven) – zijn wekkers worden vervangen.",
            "En {0}: los ajustes de «{1}» ({2} tecla(s), {3} alarma(s)). Las teclas del archivo sustituyen a las de {0} (las demás se quedan) – sus alarmas se sustituyen.",
            "Su {0}: le impostazioni di «{1}» ({2} tasto/i, {3} sveglia/e). I tasti del file sostituiscono quelli di {0} (gli altri restano) – le sue sveglie vengono sostituite.");
        Add("L_BackupRestoreNoSpeaker",
            "Les réglages de l'enceinte « {0} » ne sont pas restaurés : choisis d'abord une enceinte avec l'agent STR.",
            "The settings of the speaker \"{0}\" are not restored: first choose a speaker with the STR agent.",
            "Die Einstellungen des Lautsprechers „{0}“ werden nicht wiederhergestellt: Wähle zuerst einen Lautsprecher mit STR-Agent.",
            "De instellingen van de speaker „{0}” worden niet teruggezet: kies eerst een speaker met de STR-agent.",
            "Los ajustes del altavoz «{0}» no se restauran: elige primero un altavoz con el agente STR.",
            "Le impostazioni del diffusore «{0}» non vengono ripristinate: scegli prima un diffusore con l'agente STR.");
        Add("L_SpeakerBackupTarget",
            "Enceinte : {0}",
            "Speaker: {0}",
            "Lautsprecher: {0}",
            "Speaker: {0}",
            "Altavoz: {0}",
            "Diffusore: {0}");
        Add("L_SpeakerBackupSave",
            "Sauvegarder dans un fichier",
            "Save to a file",
            "In eine Datei sichern",
            "In een bestand opslaan",
            "Guardar en un archivo",
            "Salva in un file");
        Add("L_SpeakerBackupRestore",
            "Restaurer depuis un fichier…",
            "Restore from a file…",
            "Aus einer Datei wiederherstellen…",
            "Terugzetten uit een bestand…",
            "Restaurar desde un archivo…",
            "Ripristina da un file…");
        Add("L_SpeakerRestoreGo",
            "Restaurer",
            "Restore",
            "Wiederherstellen",
            "Terugzetten",
            "Restaurar",
            "Ripristina");
        Add("L_ShortcutStandbyShort",
            "Tout en veille",
            "All standby",
            "Alle Standby",
            "Alles stand-by",
            "Todo en espera",
            "Tutto standby");
        Add("L_ShortcutStandbyLong",
            "Tout mettre en veille",
            "All speakers to standby",
            "Alle in Standby",
            "Alles op stand-by zetten",
            "Poner todo en espera",
            "Metti tutto in standby");
        Add("L_ShortcutKeyShort",
            "Touche {0}",
            "Key {0}",
            "Taste {0}",
            "Toets {0}",
            "Tecla {0}",
            "Tasto {0}");
        Add("L_ShortcutKeyLong",
            "Lancer la touche {0}",
            "Play key {0}",
            "Taste {0} abspielen",
            "Toets {0} afspelen",
            "Poner la tecla {0}",
            "Avvia il tasto {0}");
        Add("S_ShortcutNoSpeaker",
            "Aucune enceinte joignable : choisis-en une dans Réglages.",
            "No speaker reachable: pick one in Settings.",
            "Kein Lautsprecher erreichbar: wähle einen in den Einstellungen.",
            "Geen speaker bereikbaar: kies er een in Instellingen.",
            "Ningún altavoz accesible: elige uno en Ajustes.",
            "Nessun diffusore raggiungibile: scegline uno in Impostazioni.");
        Add("S_ShortcutNoAgent",
            "Aucune enceinte avec l'agent STR : rien n'a été mis en veille.",
            "No speaker with the STR agent: nothing was put on standby.",
            "Kein Lautsprecher mit dem STR-Agenten: nichts wurde in Standby gesetzt.",
            "Geen speaker met de STR-agent: er is niets op stand-by gezet.",
            "Ningún altavoz con el agente STR: no se ha puesto nada en espera.",
            "Nessun diffusore con l'agente STR: nulla è stato messo in standby.");
        Add("S_ShortcutStandbyDone",
            "{0} enceinte(s) mise(s) en veille.",
            "{0} speaker(s) put on standby.",
            "{0} Lautsprecher in Standby gesetzt.",
            "{0} speaker(s) op stand-by gezet.",
            "{0} altavoz/altavoces en espera.",
            "{0} diffusore/i in standby.");
        Add("S_ShortcutStandbyPartly",
            "{0} sur {1} mise(s) en veille ; sans réponse : {2}.",
            "{0} of {1} put on standby; no answer: {2}.",
            "{0} von {1} in Standby; keine Antwort: {2}.",
            "{0} van {1} op stand-by; geen antwoord: {2}.",
            "{0} de {1} en espera; sin respuesta: {2}.",
            "{0} su {1} in standby; nessuna risposta: {2}.");
        Add("S_ShortcutStandbySkipped",
            "{0} enceinte(s) sans agent STR non touchée(s) : leur seule commande de mise en veille les allumerait si elles étaient éteintes.",
            "{0} speaker(s) without the STR agent left alone: their only standby command would switch them on if they were off.",
            "{0} Lautsprecher ohne STR-Agent nicht angetastet: ihr einziger Standby-Befehl würde sie einschalten, wenn sie aus wären.",
            "{0} speaker(s) zonder STR-agent niet aangeraakt: hun enige stand-byopdracht zou ze aanzetten als ze uit stonden.",
            "{0} altavoz/altavoces sin agente STR sin tocar: su única orden de espera los encendería si estuvieran apagados.",
            "{0} diffusore/i senza agente STR non toccato/i: il loro unico comando di standby li accenderebbe se fossero spenti.");
        Add("S_ShortcutKeyPlayed",
            "Touche {0} lancée sur {1}.",
            "Key {0} playing on {1}.",
            "Taste {0} spielt auf {1}.",
            "Toets {0} speelt op {1}.",
            "Tecla {0} sonando en {1}.",
            "Tasto {0} avviato su {1}.");
        Add("S_SpeakerBackupReading",
            "Lecture de l'enceinte…",
            "Reading the speaker…",
            "Lautsprecher wird gelesen…",
            "Speaker wordt gelezen…",
            "Leyendo el altavoz…",
            "Lettura del diffusore…");
        Add("S_SpeakerRestoreChanged",
            "L'enceinte sélectionnée a changé : rien n'a été restauré.",
            "The selected speaker changed: nothing was restored.",
            "Der ausgewählte Lautsprecher hat gewechselt: nichts wurde wiederhergestellt.",
            "De geselecteerde speaker is veranderd: er is niets teruggezet.",
            "El altavoz seleccionado ha cambiado: no se ha restaurado nada.",
            "Il diffusore selezionato è cambiato: non è stato ripristinato nulla.");
        Add("S_SpeakerRestoring",
            "Restauration sur {0}…",
            "Restoring onto {0}…",
            "Wiederherstellung auf {0}…",
            "Terugzetten op {0}…",
            "Restaurando en {0}…",
            "Ripristino su {0}…");
        Add("S_SpeakerRestored",
            "Restauré sur {0} :",
            "Restored onto {0}:",
            "Auf {0} wiederhergestellt:",
            "Teruggezet op {0}:",
            "Restaurado en {0}:",
            "Ripristinato su {0}:");
        Add("S_SpeakerRestoredPartly",
            "Restauré en partie sur {0} :",
            "Partly restored onto {0}:",
            "Teilweise auf {0} wiederhergestellt:",
            "Gedeeltelijk teruggezet op {0}:",
            "Restaurado en parte en {0}:",
            "Ripristinato in parte su {0}:");
        Add("S_SpeakerRestorePresets",
            "{0} touches",
            "{0} keys",
            "{0} Tasten",
            "{0} toetsen",
            "{0} teclas",
            "{0} tasti");
        Add("S_SpeakerRestorePresetsFailed",
            "Touches non restaurées : {0}",
            "Keys not restored: {0}",
            "Tasten nicht wiederhergestellt: {0}",
            "Toetsen niet teruggezet: {0}",
            "Teclas no restauradas: {0}",
            "Tasti non ripristinati: {0}");
        Add("S_SpeakerRestoreNoSecondRow",
            "{0} touches de la seconde rangée passées : cette enceinte ne l'a pas.",
            "{0} second-row keys skipped: this speaker does not have it.",
            "{0} Tasten der zweiten Reihe übersprungen: dieser Lautsprecher hat sie nicht.",
            "{0} toetsen van de tweede rij overgeslagen: deze speaker heeft die niet.",
            "{0} teclas de la segunda fila omitidas: este altavoz no la tiene.",
            "{0} tasti della seconda fila saltati: questo diffusore non ce l'ha.");
        Add("S_SpeakerRestoreAlarms",
            "{0} réveils",
            "{0} alarms",
            "{0} Wecker",
            "{0} wekkers",
            "{0} alarmas",
            "{0} sveglie");
        Add("S_SpeakerRestoreAlarmsFailed",
            "Réveils non restaurés : {0}",
            "Alarms not restored: {0}",
            "Wecker nicht wiederhergestellt: {0}",
            "Wekkers niet teruggezet: {0}",
            "Alarmas no restauradas: {0}",
            "Sveglie non ripristinate: {0}");
        Add("S_SpeakerRestoreStartVolume",
            "volume de départ {0}",
            "start volume {0}",
            "Startlautstärke {0}",
            "startvolume {0}",
            "volumen de inicio {0}",
            "volume di avvio {0}");
        Add("S_SpeakerRestoreStartVolumeOff",
            "volume de départ désactivé",
            "start volume off",
            "Startlautstärke aus",
            "startvolume uit",
            "volumen de inicio desactivado",
            "volume di avvio disattivato");
        Add("S_SpeakerRestoreStartVolumeFailed",
            "Volume de départ non restauré : {0}",
            "Start volume not restored: {0}",
            "Startlautstärke nicht wiederhergestellt: {0}",
            "Startvolume niet teruggezet: {0}",
            "Volumen de inicio no restaurado: {0}",
            "Volume di avvio non ripristinato: {0}");
        Add("S_SpeakerRestoreKeyActions",
            "touches de la télécommande",
            "remote keys",
            "Tasten der Fernbedienung",
            "toetsen van de afstandsbediening",
            "teclas del mando",
            "tasti del telecomando");
        Add("S_SpeakerRestoreKeyActionsFailed",
            "Touches de la télécommande non restaurées : {0}",
            "Remote keys not restored: {0}",
            "Tasten der Fernbedienung nicht wiederhergestellt: {0}",
            "Toetsen van de afstandsbediening niet teruggezet: {0}",
            "Teclas del mando no restauradas: {0}",
            "Tasti del telecomando non ripristinati: {0}");
        Add("S_SpeakerRestoreMaxVolume",
            "volume maximum {0}",
            "maximum volume {0}",
            "Höchstlautstärke {0}",
            "maximumvolume {0}",
            "volumen máximo {0}",
            "volume massimo {0}");
        Add("S_SpeakerRestoreMaxVolumeOff",
            "volume maximum désactivé",
            "maximum volume off",
            "Höchstlautstärke aus",
            "maximumvolume uit",
            "volumen máximo desactivado",
            "volume massimo disattivato");
        Add("S_SpeakerRestoreMaxVolumeFailed",
            "Volume maximum non restauré : {0}",
            "Maximum volume not restored: {0}",
            "Höchstlautstärke nicht wiederhergestellt: {0}",
            "Maximumvolume niet teruggezet: {0}",
            "Volumen máximo no restaurado: {0}",
            "Volume massimo non ripristinato: {0}");
        Add("S_SpeakerRestoreDisplay",
            "écran : {0} réglage(s)",
            "display: {0} setting(s)",
            "Display: {0} Einstellung(en)",
            "scherm: {0} instelling(en)",
            "pantalla: {0} ajuste(s)",
            "display: {0} impostazione/i");
        Add("S_SpeakerRestoreDisplayFailed",
            "Réglages de l'écran non restaurés : {0}",
            "Display settings not restored: {0}",
            "Display-Einstellungen nicht wiederhergestellt: {0}",
            "Scherminstellingen niet teruggezet: {0}",
            "Ajustes de la pantalla no restaurados: {0}",
            "Impostazioni del display non ripristinate: {0}");
        Add("S_SpeakerRestoreUnsupported",
            "l'agent de cette enceinte ne le gère pas",
            "the agent on this speaker does not support it",
            "der Agent dieses Lautsprechers unterstützt das nicht",
            "de agent van deze speaker ondersteunt dat niet",
            "el agente de este altavoz no lo admite",
            "l'agente di questo diffusore non lo supporta");
        Add("L_BackupShareTitle",
            "Sauvegarde des favoris SoundReborn Remote",
            "SoundReborn Remote favourites backup",
            "Sicherung der Favoriten von SoundReborn Remote",
            "Back-up van favorieten van SoundReborn Remote",
            "Copia de los favoritos de SoundReborn Remote",
            "Backup dei preferiti di SoundReborn Remote");
        Add("L_BackupPickTitle",
            "Choisir une sauvegarde des favoris",
            "Choose a favourites backup",
            "Eine Sicherung der Favoriten wählen",
            "Een back-up van favorieten kiezen",
            "Elegir una copia de los favoritos",
            "Scegli un backup dei preferiti");
        Add("S_BackupImported",
            "Ajouté : {0} présélection(s) « Local », {1} texte(s).",
            "Added: {0} local preset(s), {1} text(s).",
            "Hinzugefügt: {0} lokale(s) Preset(s), {1} Text(e).",
            "Toegevoegd: {0} lokale preset(s), {1} tekst(en).",
            "Añadido: {0} presintonía(s) «Local», {1} texto(s).",
            "Aggiunto: {0} preselezione/i «Locale», {1} testo/i.");
        Add("S_BackupImportedAll",
            "Réglages repris. Ajouté : {0} présélection(s) « Local », {1} texte(s).",
            "Settings restored. Added: {0} local preset(s), {1} text(s).",
            "Einstellungen übernommen. Hinzugefügt: {0} lokale(s) Preset(s), {1} Text(e).",
            "Instellingen overgenomen. Toegevoegd: {0} lokale preset(s), {1} tekst(en).",
            "Ajustes recuperados. Añadido: {0} presintonía(s) «Local», {1} texto(s).",
            "Impostazioni riprese. Aggiunto: {0} preselezione/i «Locale», {1} testo/i.");
        Add("S_BackupNothingNew",
            "Rien de nouveau : tout ce que contient le fichier est déjà là (ou les listes sont pleines).",
            "Nothing new: everything in the file is already here (or the lists are full).",
            "Nichts Neues: Alles aus der Datei ist schon da (oder die Listen sind voll).",
            "Niets nieuws: alles uit het bestand staat er al (of de lijsten zijn vol).",
            "Nada nuevo: todo lo del archivo ya está (o las listas están llenas).",
            "Niente di nuovo: tutto ciò che contiene il file c'è già (o gli elenchi sono pieni).");
        Add("S_BackupNotRecognized",
            "Ce fichier n'est pas une sauvegarde des favoris de SoundReborn Remote.",
            "This file is not a SoundReborn Remote favourites backup.",
            "Diese Datei ist keine Sicherung der Favoriten von SoundReborn Remote.",
            "Dit bestand is geen back-up van favorieten van SoundReborn Remote.",
            "Este archivo no es una copia de los favoritos de SoundReborn Remote.",
            "Questo file non è un backup dei preferiti di SoundReborn Remote.");

        // ---------------------------------------------------------- Message vocal : réessayer (1.9.0)
        Add("L_VoiceRetry",
            "Réessayer",
            "Try again",
            "Erneut versuchen",
            "Opnieuw proberen",
            "Reintentar",
            "Riprova");
        Add("S_VoiceTextFetchFailed",
            "L'enceinte n'a pas obtenu la voix de Google ({0}). Vérifie qu'elle a accès à internet, puis réessaie.",
            "The speaker could not get Google's voice ({0}). Check that it has internet access, then try again.",
            "Der Lautsprecher hat die Google-Stimme nicht erhalten ({0}). Prüfe, ob er Internetzugang hat, und versuche es erneut.",
            "De luidspreker kreeg de stem van Google niet ({0}). Controleer of hij internettoegang heeft en probeer opnieuw.",
            "El altavoz no obtuvo la voz de Google ({0}). Comprueba que tiene acceso a internet y vuelve a intentarlo.",
            "Il diffusore non ha ottenuto la voce di Google ({0}). Verifica che abbia accesso a internet, poi riprova.");
        Add("S_VoiceTextFetchFailedPlain",
            "L'enceinte n'a pas obtenu la voix de Google. Vérifie qu'elle a accès à internet, puis réessaie.",
            "The speaker could not get Google's voice. Check that it has internet access, then try again.",
            "Der Lautsprecher hat die Google-Stimme nicht erhalten. Prüfe, ob er Internetzugang hat, und versuche es erneut.",
            "De luidspreker kreeg de stem van Google niet. Controleer of hij internettoegang heeft en probeer opnieuw.",
            "El altavoz no obtuvo la voz de Google. Comprueba que tiene acceso a internet y vuelve a intentarlo.",
            "Il diffusore non ha ottenuto la voce di Google. Verifica che abbia accesso a internet, poi riprova.");
        Add("S_VoiceClipFetchFailed",
            "L'enceinte n'a pas pu chercher le message sur le téléphone ({0}). Réessaie.",
            "The speaker could not fetch the message from the phone ({0}). Try again.",
            "Der Lautsprecher konnte die Nachricht nicht vom Telefon abholen ({0}). Versuche es erneut.",
            "De luidspreker kon het bericht niet van de telefoon ophalen ({0}). Probeer opnieuw.",
            "El altavoz no pudo recoger el mensaje del teléfono ({0}). Vuelve a intentarlo.",
            "Il diffusore non ha potuto prelevare il messaggio dal telefono ({0}). Riprova.");
        Add("S_VoiceClipFetchFailedPlain",
            "L'enceinte n'a pas pu chercher le message sur le téléphone. Réessaie.",
            "The speaker could not fetch the message from the phone. Try again.",
            "Der Lautsprecher konnte die Nachricht nicht vom Telefon abholen. Versuche es erneut.",
            "De luidspreker kon het bericht niet van de telefoon ophalen. Probeer opnieuw.",
            "El altavoz no pudo recoger el mensaje del teléfono. Vuelve a intentarlo.",
            "Il diffusore non ha potuto prelevare il messaggio dal telefono. Riprova.");
    }
}
