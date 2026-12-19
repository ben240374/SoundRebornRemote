# SoundReborn Remote — Handleiding

Versie 1.20.0 · Android 7 en hoger

> Talen: [Français](fr.md) · [English](en.md) · [Deutsch](de.md) · **Nederlands** · [Español](es.md) · [Italiano](it.md)

---

## Inhoud

1. [Wat je vooraf nodig hebt](#1-wat-je-vooraf-nodig-hebt)
2. [Installeren](#2-installeren)
3. [Eerste start](#3-eerste-start)
4. [Het tabblad Afspelen](#4-het-tabblad-afspelen)
5. [Het tabblad Presets](#5-het-tabblad-presets)
6. [Het tabblad Bronnen](#6-het-tabblad-bronnen)
7. [Het tabblad Groepen](#7-het-tabblad-groepen)
8. [Het tabblad Instellingen](#8-het-tabblad-instellingen)
9. [Gebaren](#9-gebaren)
10. [Wat te doen als…](#10-wat-te-doen-als)
11. [Bekende beperkingen](#11-bekende-beperkingen)
12. [Vermeldingen](#12-vermeldingen)

---

## 1. Wat je vooraf nodig hebt

SoundReborn Remote bedient **Bose SoundTouch**-speakers vanaf een Android-telefoon of
-tablet. Alles gebeurt op je eigen netwerk: geen account, geen onlinedienst, geen
gegevens die het huis verlaten.

Vier voorwaarden:

- **Telefoon en speakers op dezelfde wifi.** Let op gastnetwerken en modems die apparaten
  van elkaar afschermen — dan wordt er niets gevonden.
- **De STR-agent op de speakers.** Die vervangt wat de Bose-cloud deed tot ze op
  6 mei 2026 werd uitgezet. Zonder de agent werkt de app nog wel, maar beperkt tot wat de
  firmware alleen biedt: volume, bass, al opgeslagen toetsen. Zenders zoeken, toetsen
  toewijzen en betrouwbaar groeperen lopen allemaal via de agent.
  Installeren gebeurt met het STR-programma voor pc of Mac — <https://st-reborn.de>.
  **Deze app installeert hem niet**; ze wijst alleen de speakers aan die hem missen.
- **Een STR-agent 1.8.0 of nieuwer om groepen te wijzigen.** Met een oudere agent meldt
  de app dat en laat ze de groepen ongemoeid; de rest werkt.
- **Android 7 of hoger.**

---

## 2. Installeren

De app wordt niet via de Play Store verspreid. Je downloadt ze op de *Releases*-pagina van
het project: <https://github.com/ben240374/SoundRebornRemote/releases>

1. Download het `.apk`-bestand op de telefoon.
2. Open het. Android vraagt toestemming om uit een onbekende bron te installeren — geef
   die aan de app die gedownload heeft, meestal de browser.
3. Installeren, daarna openen.

Daarna meldt de app zelf nieuwe versies en kan ze installeren (tabblad Instellingen,
**Update**).

Bij de eerste start wordt geen bijzondere toestemming gevraagd: de app raakt contacten,
locatie noch opslag aan.

---

## 3. Eerste start

De app start in de taal van de telefoon als ze die kent — Frans, Engels, Duits,
Nederlands, Spaans, Italiaans — en anders in het Engels. Je kunt dit altijd wijzigen.

Bij het starten toont een korte openingspagina het logo, de naam van de app en "By BNoIT", en maakt daarna plaats voor de tabbladen; een tik slaat haar over.

Bij de eerste start is er nog geen speaker bekend. Ga naar **Instellingen** en dan
**Lokaal netwerk scannen**.

![Instellingen](../images/06-reglages.jpg)

De zoekactie verloopt in twee stappen. Eerst vraagt ze apparaten zich aan te melden
(mDNS) — de snelle weg, twee tot drie seconden. Antwoordt niemand, dan bevraagt ze alle
254 adressen van het subnet één voor één op poort 8090: enkele seconden trager, maar het
werkt ook waar multicast wordt gefilterd.

Gevonden speakers verschijnen onder **BEKENDE SPEAKERS**. Tik bij de gewenste op
**Gebruiken**. Hij wordt onthouden: bij de volgende start verbindt de app zich er vanzelf
weer mee.

Vindt de scan niets terwijl je het IP-adres van de speaker kent, typ het dan in het
daarvoor bestemde veld en tik op **Toevoegen**.

---

## 4. Het tabblad Afspelen

Het hoofdscherm, dat je opent om snel iets te doen.

![Afspelen](../images/01-lecture.jpg)

### De speaker kiezen

Bovenaan één kaart per bekende speaker, met model en versie van de STR-agent. De blauw
omlijnde kaart is de bediende speaker; tik op een andere kaart om te wisselen, zonder
langs de instellingen te gaan.

Onder het kleine speakerpictogram van elke kaart toont een stip de toestand van de speaker: **groen**, hij staat aan (speelt, is gepauzeerd of wacht op een bron); **grijs**, hij staat in stand-by; geen stip, hij antwoordt niet. Elke speaker wordt ongeveer elke 30 seconden opnieuw gelezen, de bediende meteen. De verbinding met de speaker (live of peiling) staat in Instellingen, **Diagnose**. Ernaast tonen bogen de **wifi** van de speaker: vier bij een uitstekend signaal, drie goed, twee redelijk (oranje), één zwak (rood); een **netwerkaansluiting (RJ45)** betekent dat hij met een kabel verbonden is. Niets als het niet bekend is. Het signaal wordt ongeveer elke vijf minuten op de speaker zelf gelezen.

Een speaker die deel uitmaakt van een stereopaar toont de naam van het paar op zijn kaart. Gaat de app naar de achtergrond (geminimaliseerd, of scherm uit), dan vraagt ze de speakers niets meer; bij terugkeer leest ze meteen alles opnieuw. Bestaat er een nieuwere versie van de STR-agent, dan staat die in donkerrood naast de versie ("1.10.2 beschikbaar"). Een SoundTouch Portable toont ook zijn lading ("🔋 62 %", "laadt op", "op netstroom" of de resterende tijd), in rood bij 20 % of minder op batterij (STR-agent 1.10.2 of nieuwer).

**STR-agent achter.** Deze versie van de app is gemaakt voor STR-agent 1.15.0. Heeft een bekende speaker een oudere agent, dan noemt een amberkleurige balk bovenaan het tabblad Afspelen hem met zijn versie en zegt wat er bij hem niet werkt. Er wordt niets geblokkeerd: te nieuwe functies worden verborgen of met een melding geweigerd (alleen groepen en toetsen vragen minstens agent 1.8.0). **Zo werk je bij** legt het bijwerken vanuit de STR-app op de computer uit en opent de pagina van ST Reborn; het kruisje verbergt de balk tot een versie verandert. Een versie die de app niet kon lezen, telt niet.

### Nu aan het spelen

De hoes, de titel en de bron van wat er speelt. Bij een radiozender diens logo en naam,
bij Spotify de albumhoes.

Als de speaker de lengte van het nummer kent (de eigen Spotify-ingang van de speaker, een
nummer uit de bibliotheek), verschijnt onder de titel een voortgangsbalk met de verstreken
tijd en de lengte. Geen balk voor een radiozender of een Spotify-toets van STR: de agent
geeft de lengte van zijn nummers nog niet door.

Bij een nummer uit de muziekbibliotheek dat de speaker zelf ophaalt, heeft de balk een klein bolletje: schuif het om vooruit of terug te gaan in het nummer. De STR-agent staat dat alleen toe terwijl het nummer speelt, niet tijdens een pauze; bij een radio of Spotify blijft de balk een gewone balk.

Als Spotify speelt en de STR-agent versie 1.8.1 of nieuwer heeft, verschijnen onder de
titel twee knoppen: **Vind ik leuk** voegt het huidige nummer toe aan Gelikete nummers,
**Vind ik niet leuk** haalt het eruit, zoals de duimtoetsen van de afstandsbediening. Het
nummer gaat naar het Spotify-account waarmee de **speaker** is aangemeld, niet per se dat
op je telefoon. Een speaker met scherm toont “LIKED” of “REMOVED”.

Tijdens een Spotify-toets (een preset die een Spotify-afspeellijst speelt) kent de speaker
alleen de naam van de afspeellijst. Met STR-agent 1.8.2 of nieuwer toont de app in plaats
daarvan het nummer, de artiest en de hoes, met “Spotify · afspeellijst” als bron; het nummer
wordt ongeveer elke vijf seconden opnieuw gelezen. Met STR 1.11.0 of nieuwer toont ook een afspeellijst of album dat vanuit de Spotify-app is gestart zijn naam, in plaats van "Spotify".

Bij een internetradio toont de app ook het nummer dat de zender aankondigt, zoals het
scherm van de speaker: de titel groot, de artiest eronder, en “zender · Internetradio” als
bron. Een zender die niets stuurt, of alleen zijn eigen naam, houdt de gewone weergave; een
tekst zonder artiest (een programma, reclame) wordt getoond zoals hij is. Het nummer wordt
ongeveer elke vijf seconden opnieuw gelezen.

**♪ Welk nummer was dat?**, onderaan de kaart, opent de lijst van nummers die de zenders aankondigden terwijl de app (of haar afspeelmelding) de speaker volgde, de nieuwste eerst, met het uur en de zender. Alleen titels met een artiest worden bewaard: een programma of reclame komt er niet in, en een nummer dat de zender binnen drie kwartier herhaalt, wordt één keer genoteerd. Een tik op een nummer biedt **Zoeken in Spotify** (de app als die geïnstalleerd is, anders de website), Deezer of YouTube, **"Artiest – titel" kopiëren** of **Uit de lijst verwijderen**; **Lijst wissen** wist alles. De lijst blijft op de telefoon (hoogstens 200 nummers) en de app stuurt niets naar die diensten.

Als er niets aangekondigd wordt (een stille zender, de AUX-ingang, Bluetooth), opent **Herkennen met Shazam** de Shazam-app, die via de microfoon van de telefoon naar de speaker luistert; zonder Shazam opent zijn pagina in de Play Store.

### Schermmodus

De knop **Schermmodus**, bovenaan de kaart **Op dit moment**, toont schermvullend en zonder de Android-balken wat de speaker speelt: voor een telefoon of tablet die op een meubel staat. Je ziet de tijd en de naam van de speaker (beide kun je verbergen), de hoes of het zenderlogo en ernaast (liggend) of eronder (staand) de titel, de artiest, de bron en de voortgang van het nummer als de bron die geeft. In liggende stand staan titels en knoppen in het midden van de zone naast de hoes, of links of rechts volgens de instelling.

Onder de titels:

- een kleine **volumeknop**. Een tik maakt hem groot: leg je vinger op de ring en draai, met de klok mee om luider te zetten; kort tikken in het midden dempt of zet het geluid weer aan. Na enkele seconden zonder aanraking (standaard 5, instelbaar) wordt hij weer klein, of meteen met een tik ernaast. In een groep regelt hij de hele groep;
- **vorige**, **afspelen/pauze** en **volgende**. Bij Spotify, Deezer, de muziekbibliotheek of Bluetooth wisselen vorige en volgende van nummer. Anders (radio, niets aan het spelen) starten ze de vorige of volgende ingestelde preset, van 1 tot 12 (1 tot 6 zonder tweede rij), rond en rond. Voor een bepaalde zender sluit je de schermmodus en ga je via de presets.

Een tik op het scherm, naast de knoppen, toont rechtsboven een kruisje dat de schermmodus sluit; het verdwijnt vanzelf na dezelfde tijd als de knop. De terugknop van Android sluit ook. Het scherm blijft aan zolang de modus open is. Zonder aanraking gedurende de tijd die je kiest in **Instellingen → Schermmodus** (1 tot 15 minuten, standaard 5) wordt het zwart; een tik maakt het weer wakker, zonder iets te starten. Een veeg vanaf de rand van het scherm toont de Android-balken even.

### Bediening

Vier toetsen: stoppen, vorige, afspelen/pauzeren, volgende. Afhankelijk van de bron doen
sommige niets — een live radiostream laat zich niet terugspoelen.

De groene balk **Stand-by** schakelt de speaker uit; is hij uit, dan staat er
**Inschakelen**.

Onder de balk zet **Slaaptimer** de speaker na 15 tot 120 minuten in stand-by. Zolang
hij loopt, toont de link de resterende tijd; tik erop om de duur te wijzigen of te
annuleren. In een groep vraagt de app of de hele groep moet uitgaan of alleen de
geselecteerde speaker. De timer leeft in de STR-agent van de speaker: hij loopt door als
je de app sluit, maar een herstart van de speaker annuleert hem. De link verschijnt
alleen als de agent de timer kent. Met STR-agent 1.11.1 of nieuwer wordt de muziek in de laatste twee minuten langzaam zachter, in plaats van abrupt te stoppen.

Terwijl de Spotify van STR speelt (STR-agent 1.10.0 of nieuwer), komen er twee knoppen bij: **willekeurig afspelen** zet het aan of uit voor de afspeellijst, **herhalen** gaat van geen herhaling naar de hele afspeellijst, dan naar het ene nummer en weer naar geen. Een knop die aan staat is gekleurd; voor het ene nummer verandert het herhaalpictogram.

Terwijl een map uit de muziekbibliotheek op de speaker speelt (gestart vanaf de pagina **Muziekbibliotheek**, een kaart ‘Onlangs beluisterd’ of een toets met een map), verschijnen dezelfde twee knoppen: **willekeurig afspelen** mengt de map, **herhalen** gaat van geen herhaling naar de hele map, dan naar het ene nummer en weer naar geen. De STR-agent onthoudt deze instelling voor de volgende mappen, toetsen inbegrepen. Niets bij een radio, Spotify (zijn eigen knoppen hierboven) of Bluetooth.

**Naar een andere speaker verplaatsen**, onder de slaaptimer, laat wat speelt verdergaan op een andere speaker: kies hem in de lijst, hij neemt de zender of de bibliotheekmap over, daarna gaat de eerste speaker in stand-by en bedient de app de nieuwe. De knop verschijnt alleen als een andere speaker de STR-agent heeft. Het werkt voor een radiozender en voor de muziekbibliotheek (een map, of één nummer); niet voor Bluetooth of de AUX-ingang, en niet voor een speaker die een groep leidt (hef de groep eerst op). Een zender begint opnieuw live, een map begint weer bij het begin. Een Spotify-playlist, -album of -artiest gaat ook mee als de speaker van aankomst STR-agent 1.15.0 heeft: hij neemt de playlist over met zijn eigen Spotify-account; lukt dat zijn Spotify-module niet, dan blijft de eerste speaker spelen en zegt de app waarom.

### Volume

Demping, gelijkzetten, min, schuif, plus. Het percentage staat rechts. In een groep onthoudt de dempknop het niveau van elke speaker van de groep, de hoofdspeaker inbegrepen, en zet hun volume dan op 0; een tweede tik geeft elke speaker zijn vorige niveau terug (ook als de app intussen gesloten was; een intussen verhoogd volume blijft). Een speaker die niet volgde, wordt genoemd. Een speaker alleen houdt zijn eigen demping.

Bij een stereopaar heet de schuif "Volume van het stereopaar", gevolgd door de naam van het paar, en regelt hij beide speakers samen; er zijn dan geen regels **Per speaker**.

Hoort de speaker bij een groep, dan wordt deze schuif **het volume van de hele groep**:
hij verschuift alle speakers met dezelfde stap en houdt zo de verhouding aan die je hebt
ingesteld. Keuken op 60 en woonkamer op 30 — de groep 10 omhoog geeft 70 en 40, niet 70
en 35.

De toets **=** tussen demping en min doet het omgekeerde: hij zet *alle* speakers van de
groep op de getoonde waarde. Groep op 25, iedereen op 25. Hij verschijnt alleen zolang
er een groep actief is — alleen valt er niets gelijk te zetten.

Onder de schuif geeft **Per speaker** een regel per lid van de groep, met een eigen
schuif en eigen toetsen − en +, zodat je de keuken zachter kunt zetten zonder de
woonkamer aan te raken. Een uitgeschakelde speaker staat vaag en reageert niet: een
opdracht ernaartoe zou de app alleen voor niets laten wachten.

**Volumeknoppen van de telefoon**: met de app open regelen ze de bediende speaker, in stappen van 2. De telefoon houdt zijn knoppen als hij zelf geluid speelt (voorbeluisteren van een zender, opname), tijdens een gesprek, of als de speaker in stand-by staat. De instelling staat in **Instellingen → Bediening vanaf de telefoon**.

Met STR-agent 1.15.0 loopt het dempen van een groep via de agent, in één verzoek: elke speaker dempt zichzelf of zet zijn geluid weer aan. Een speaker die niet gevolgd heeft, wordt op de gewone manier behandeld (volume naar 0, daarna terug naar het vorige niveau).

### Bass en presets

![Bass en presets](../images/02-lecture-graves.jpg)

De bass loopt van -10 tot +10, afhankelijk van het model. **Een regeling voor hoge tonen
is er niet**: de API van de speaker biedt die niet — het is geen vergetelheid van de app.

De zes presets staan hier ook, om een tabbladwissel te besparen. De groen omlijnde tegel
is degene die speelt.

Als de STR-agent de tweede rij ondersteunt, verschijnen boven de tegels twee knoppen,
**Eén keer** en **Twee keer**: de tweede toont de zes zenders die de speaker start
wanneer een toets twee keer wordt ingedrukt. De keuze geldt voor beide tabbladen. Elke tegel toont bovenaan de naam van zijn toets (“Toets 1” tot “Toets 6”, in beide rijen),
en de knop **Twee keer** draagt een klein getal: hoeveel toetsen van de tweede rij een zender
hebben.

Rechts van de knoppen vervangt **Lokaal** de tegels door je lokale presets, die op de
telefoon blijven (zie het tabblad Presets); **Eén keer** brengt de toetsen van de speaker
terug. De knoppen tonen een tekening in plaats van een woord: één opgestoken vinger
voor **Eén keer**, twee vingers voor **Twee keer**, een telefoon voor **Lokaal**, een ster
voor **★ STR**. Lang drukken toont hun naam.

Ook de knop **Eén keer** draagt een klein getal: hoeveel toetsen van de eerste rij een
zender hebben.

**Wat nu speelt op een toets zetten**, onder de tegels, bewaart wat de speaker op dit
moment speelt — zender, album of nummer uit de bibliotheek — op de toets van je keuze.
Een Spotify- of Deezer-afspeellijst of -album kan ook worden bewaard (Spotify-toetsen
vereisen Spotify Premium); AUX en Bluetooth kunnen zo niet worden bewaard.

### Sferen

Onder de presets roept de kaart **Sferen** met één tik een luistersituatie op: welke speakers spelen, wat ze spelen en op welk volume. Bijvoorbeeld ‘Keuken ochtend’: de keuken alleen, Bel RTL, volume 25; ‘Avond’: woonkamer en keuken gegroepeerd, een playlist, 20 en 15, de andere speakers op stand-by, uit over 60 minuten.

- **＋ Nieuwe sfeer** biedt **Wat nu speelt** — de speakers van de huidige groep, wat er speelt en de volumes worden overgenomen, je geeft alleen nog een naam — of **Zelf samenstellen**.
- In de editor: de naam en een kleur; de speakers om aan te vinken, waarvan één de **hoofd**speaker (die speelt; de andere volgen hem als groep); **Volume van elke speaker instellen**, met een schuifregelaar per speaker (zonder dit vakje veranderen de volumes niet); wat er speelt — een **Toets** van de hoofdspeaker, een **Zender** uit ‘Lokaal’ of ‘★ STR’, een **Spotify**-playlist, -album of -artiest (plak de link), of **Niets wijzigen**; tot slot **Andere speakers op stand-by** en een **Slaaptimer**. **Proberen** start de sfeer zonder hem te bewaren, **Opslaan** bewaart hem.
- Een tik op een tegel start de sfeer: de hoofdspeaker verlaat de groep die hij volgde, start, de groep vormt zich rond hem (of wordt opgeheven als hij alleen is), elke speaker krijgt zijn volume, daarna gaan de andere op stand-by en start de slaaptimer. Een balk toont de voortgang; de tegel krijgt enkele seconden een groene rand als het klaar is, en de hoofdspeaker wordt de speaker die de app bedient. Een speaker die niet gevonden wordt of niet gevolgd heeft, wordt genoemd.
- **Bewerken**: een tik op een tegel opent de editor, het kruisje verwijdert de sfeer na bevestiging; **Klaar** gaat terug naar de tegels.

Hoogstens acht sferen, bewaard op de telefoon en in de back-up. De eerste twee verschijnen ook in de snelkoppelingen van het app-pictogram (zie [Gebaren](#9-gebaren)). De groep van een sfeer is een gewone groep: een onthouden permanente groep blijft onthouden. Een groep, een zender, Spotify, de slaaptimer of de toetsen 7 tot 12 vragen de STR-agent op de hoofdspeaker; Spotify vraagt agent 1.15.0 en een Spotify Premium-account op de speaker.

### Spraakbericht

De kaart **Spraakbericht** laat de speaker spreken en daarna verdergaan met wat hij speelde.

- **Je stem**: houd de ronde microfoonknop ingedrukt terwijl je spreekt en laat hem los om
  te versturen (hoogstens 1 minuut). Tijdens de opname wordt de knop rood. De telefoon
  houdt het bericht bij tot de speaker het komt ophalen en wist het daarna.
- **Een tekst**: typ hem onder de knop, dan **Voorlezen**. De speaker leest hem met de stem
  van Google, in de taal van de app; hij heeft internettoegang nodig, en de tekst gaat via
  Google.
- **Bewaren** zet de getypte tekst in de lijst van bewaarde teksten (hoogstens tien). Tik
  op een bewaarde tekst om hem te laten voorlezen; **✎** bewerkt hem, **✕** verwijdert hem
  na bevestiging.

Een korte trilling meldt dat de microfoon loopt: spreek vanaf dan. De app voegt wat stilte
toe voor en na je bericht, zodat de speaker, die zijn versterker met vertraging opent, het
begin niet inslikt. Een tekst telt hoogstens 200 tekens.

De schuifregelaar **Volume van aankondigingen** regelt het volume van het bericht, stem en
tekst: helemaal links houdt de speaker zijn volume; anders gaat hij voor het bericht naar dat
volume en daarna terug naar het vorige. De microfoon van de telefoon is niet instelbaar: voor
een luider bericht schuif je deze regelaar hoger.

Het bericht gaat naar de speaker die de opdrachten krijgt. In een groep, met STR-agent 1.15.0 op die speaker, laat het vakje **Op de hele groep** (eerst aangevinkt) het op elke speaker van de groep spelen, die daarna verdergaat met wat hij speelde; niet aangevinkt spreekt alleen de speaker die de opdrachten krijgt. De eerste keer vraagt Android toegang tot de microfoon. De kaart verschijnt alleen met de STR-agent.

Met STR-agent 1.10.0 of nieuwer zegt de bevestiging van een tekst ook hoeveel seconden het bericht duurt.

### Groeperen met

Eén chip per speaker, behalve die welke de opdrachten krijgt. Tik erop om die speaker
aan de groep toe te voegen; een vinkje en een groene rand verschijnen. Nog een tik haalt
hem er weer uit.

Groeperen duurt enkele seconden: intussen toont het blok *Groeperen met …*, daarna het resultaat — of de fout, in het rood.

**De master wordt opgezocht, niet aangenomen.** In een groep speelt één speaker af en
volgen de andere. Kies je een speaker die volgt, dan zegt de app dat — *Gegroepeerd met
…*, in amber — en stuurt bediening, presets en volume naar de master, want die
speelt af. Een speaker kiezen onderbreekt dus nooit wat je aan het luisteren bent.
Stand-by en de slaaptimer zijn de uitzondering: die werken op de geselecteerde speaker.

Op een volgende speaker is de aangevinkte chip die speaker zelf: erop tikken verlaat de
groep. Uitbreiden gebeurt vanaf de master, want die stelt de groep samen.

**Een speaker uitzetten haalt hem eerst uit de groep** en heft de groep op als het de
laatste was. Zet je hem weer aan, dan staat hij op zichzelf, speelt af wat hij af te
spelen heeft, en kun je hem opnieuw groeperen.

De link **Vernieuwen** onderaan leest alles opnieuw: lopende titel, hoes, volume, staat
van de groep. Hij leest ook de versie van de STR-agent van elke speaker opnieuw: na een update vanaf de computer tonen de kaarten bovenaan de nieuwe versie.

Speelt de speaker die je toevoegt iets anders, of staat hij op pauze, dan zegt de app dat
vóór het groeperen: “Salon speelt Radio Contact. Toevoegen aan de groep stopt dat om Bel RTL
te spelen.” Er verandert niets tot je op **Toevoegen** tikt. Een speaker in stand-by, of
een die al hetzelfde speelt, wordt zonder vraag toegevoegd.

---

### Buiten de app: melding en widget

**Afspeelmelding.** Als je de app verlaat terwijl de speaker speelt, toont een melding wat er speelt, met de hoes, **vorige**, **afspelen/pauze**, **volgende** en een kruisje om ze te sluiten, in het meldingenpaneel en op het vergrendelscherm. Zolang ze er is, regelen de volumeknoppen van de telefoon de speaker, ook met het scherm uit, en toont de volumeschuif van Android het volume van de speaker. Ze leest ongeveer elke acht seconden opnieuw en verdwijnt vanzelf als de speaker in stand-by gaat, langer dan drie minuten gepauzeerd blijft, niet meer antwoordt, of als je terugkeert naar de app. Een tik op de melding opent de app weer. Nummers die de zender intussen aankondigt, gaan naar **Welk nummer was dat?**.

**Widget.** Lang drukken op het startscherm → **Widgets** → **SoundReborn Remote**. Hij toont de bediende speaker, wat hij speelt en de hoes, zijn toetsen 1 tot 6 met hun naam, volume − en +, en afspelen/pauze. Hij werkt zonder de app te openen; een tik op de titel opent ze. Hij vraagt de speaker niet uit zichzelf: hij wordt bijgewerkt als de app of de melding de speaker leest, en na elke tik.

Beide stel je in via **Instellingen → Bediening vanaf de telefoon**.

**Tegel bij Snelle instellingen.** Veeg twee keer omlaag vanaf de bovenkant van het scherm, tik op het potlood (**Bewerken**) en zet de tegel **SoundReborn** in het paneel. Hij toont de naam van de bediende speaker en eronder wat die speelt; tijdens het afspelen is hij aan. Een tik speelt of pauzeert zonder de app te openen (in stand-by zet hij de speaker aan); zonder gekozen speaker opent hij de app. Bij het openen van het paneel leest hij de speaker opnieuw, tenzij de app dat net gedaan heeft.

### Delen naar de speaker

In een bestanden- of muziekapp speelt **Delen → SoundReborn Remote** een of meer audiobestanden van de telefoon af op de speaker, via wifi, zonder Bluetooth. De telefoon serveert de bestanden en de STR-agent geeft ze aan de speaker als nummers uit de muziekbibliotheek: titel, artiest en hoes komen uit de tags van het bestand. Meerdere bestanden vormen een wachtrij, waarin **vorige** en **volgende** werken (met een oudere agent zonder wachtrij speelt alleen het eerste bestand). Met meerdere speakers met STR vraagt de app welke moet spelen. Een nieuwe deling vervangt de vorige.

De telefoon moet op dezelfde wifi als de speaker blijven, en de app moet blijven leven tijdens het luisteren: de afspeelmelding zorgt daarvoor als je ze verlaat.

Het adres van een stream (radio, podcast), gedeeld als link, speelt op dezelfde manier, als een zender. Een Spotify-link — playlist, album of artiest, gedeeld vanuit de Spotify-app (**Delen → SoundReborn Remote**) — start meteen op de bediende speaker, met het Spotify-account dat er al op staat (STR-agent 1.15.0, Spotify Premium); één nummer start je zo niet. Een Deezer-link gaat zoals voorheen naar de pagina **Spotify & Deezer**.

## 5. Het tabblad Presets

![Presets](../images/03-preselections.jpg)

### De zes toetsen

Dezelfde als de fysieke toetsen op de speaker. Elke tegel toont het zenderlogo en de
bitrate. Tikken start het afspelen; de groene omlijning markeert wat er speelt.

Logo's worden gedownload en daarna lokaal bewaard. Ontbreekt er een, dan publiceert de
zender geen bruikbare afbeelding, of antwoordt zijn server niet.

### Eén keer, twee keer

Met een recente STR-agent (v1.6 en later) draagt elke toets van de speaker twee zenders:
één druk start de eerste, twee snelle drukken de tweede. De knoppen **Eén keer** en
**Twee keer** kiezen de getoonde rij; de tegels houden hun toetsnummer, ① tot ⑥.

De tweede rij bestaat alleen in de agent: op een speaker zonder agent, of met een
oudere, verschijnen de knoppen niet.

Een toets die alleen in de tweede rij een zender heeft, verschijnt leeg onder **Eén keer**:
één druk op de speaker start dan de zender van de tweede rij (STR-agent 1.6.3 en nieuwer).

**Beluisteren op de telefoon**: in dit tabblad heeft elke tegel met een radiozender, onder **Eén keer** als onder **Twee keer**, een kleine luidspreker, net als elke regel van **Lokaal** en **★ STR**. Hij speelt de zender af op de telefoon, om hem te horen voordat je hem op de speaker start, en wordt **■** tijdens het luisteren. Een balk onder de toetsen zegt wat er speelt, met **■ Stoppen** en **Afspelen op …**. Eén keer luisteren tegelijk; het stopt als je van rij of tabblad wisselt. Een Spotify-toets, of een zender zonder adres dat de telefoon kan afspelen, heeft geen luidspreker. Mislukt de speler van de telefoon, dan probeert de app het zelf opnieuw, tot drie keer; vanaf de tweede poging opent ze de stream zelf en geeft ze hem speelklaar aan de speler (handig voor sommige AAC-zenders). Speelt de zender dan nog niet, dan verschijnt het bericht in die balk, met klein de oorzaak; het verdwijnt zodra het luisteren start.

### Lokale presets

De knop **Lokaal**, rechts, toont presets die op de telefoon blijven, naast de toetsen van
de speaker, zoveel je wilt (hoogstens 100). Tik op een regel om de zender op de gekozen
speaker te starten; **✎** hernoemt hem, **✕** verwijdert hem na bevestiging. De regel van
de zender die speelt is groen.

**✎** biedt ook **Adres wijzigen**, om het streamadres van een zender te verbeteren: het moet met http of https beginnen en mag niet al het adres van een andere zender in de lijst zijn.

Om de volgorde te wijzigen, houd je een zender lang ingedrukt en sleep je hem op een
andere: hij neemt diens plaats in. Tijdens het slepen toont een blauwe lijn waar hij terechtkomt. **Lijst ordenen** (onder de lijst, vanaf twee zenders) vervangt **✎** en **✕** door **▲**
en **▼**: elke tik zet de zender één plaats hoger of lager. **Klaar** stopt het ordenen.
De volgorde blijft op de telefoon en in de back-up.

Om er toe te voegen:

- **Wat speelt toevoegen** bewaart de zender die de speaker nu speelt, met het
  oorspronkelijke adres van de stream en zijn logo;
- **Adres toevoegen** vraagt het http- of https-adres van de stream, dan een naam;
- tik in de zoekfunctie op een zender, dan **Toevoegen aan Lokaal**.

Deze presets blijven op deze telefoon: de toetsen van de speaker kennen ze niet, en een
andere telefoon ziet ze niet. Een Spotify-afspeellijst kan er niet in: de STR-agent start
een afspeellijst alleen vanaf een van zijn toetsen. Om ze bij een herinstallatie te bewaren, exporteer je ze in het tabblad Instellingen (**Back-up**).

### Een toets hernoemen en wissen

Elke tegel toont bovenaan de naam van zijn toets. Bij een toets die de STR-agent heeft
opgeslagen staan er twee kleine knoppen naast: **✎** hernoemt de toets en **✕** wist hem, na
bevestiging. Hernoemen verandert alleen de getoonde naam: de zender, zijn afbeelding en de
afspeellijst van een Spotify-toets blijven. Een naam telt hoogstens 64 tekens. De knop **Twee
keer** toont hoeveel toetsen van de tweede rij een zender hebben.

Een toets die alleen de firmware van de speaker kent, en een lege toets, hebben die knoppen
niet: de agent zou niets te hernoemen of te wissen hebben.

### De toetsen ordenen

Met de STR-agent 1.8.0 of nieuwer verander je de volgorde van de toetsen in het raster zelf: houd een toets lang ingedrukt, sleep hem op een andere, en de twee wisselen. Tijdens het slepen krijgt de doeltoets een blauwe rand en toont "Bel RTL hier", en de vertrektoets toont wat hij in ruil krijgt (of "Lege toets"). **Toetsen ordenen**, onder het raster, voegt ◀ en ▶ toe om een toets één plaats te verplaatsen. Bel RTL op 1 en Classic 21 op 2: ▶ op Bel RTL, en Classic 21 gaat naar 1. Een toets kan ook naar een lege toets. De toetsen 1 tot 6 en 7 tot 12 (twee keer ingedrukt) worden elk binnen hun eigen rij geordend; ga van **Eén keer** naar **Twee keer** om de andere te ordenen. Elke verplaatsing wordt meteen verstuurd: de toets houdt zijn naam, logo, Spotify-account of map, en de toetsen van de speaker volgen. Tijdens het ordenen start een tik de toets niet; **Klaar** gaat terug naar het gewone raster. Een toets die alleen de speaker kent (opgeslagen vóór STR, zonder naam in de agent) blijft op zijn plaats: sla hem opnieuw op om hem te ordenen.

De toetsen worden elke 20 seconden vanzelf opnieuw gelezen zolang het tabblad Presets of Afspelen in beeld is: een toets die op een andere telefoon verplaatst, hernoemd of opgeslagen is, verschijnt hier zonder dat je iets doet. Tijdens het slepen of een wijziging wordt niets gelezen, en ook niet als de app op de achtergrond staat.

### De toetsen naar een andere speaker kopiëren

De kaart **Toetsen kopiëren** kopieert alle toetsen van de gekozen speaker naar een andere
STR-speaker, of naar allemaal. Tik op **Kopiëren naar…**, kies het doel en bevestig. Elke
toets die hier is ingesteld, vervangt die van het doel; de andere toetsen van het doel
blijven. Beide rijen gaan naar een doel dat er twee heeft. Hoort er een Spotify-toets bij
de kopie, dan wordt het Spotify-account van deze speaker aan het doel doorgegeven: de
bevestigingsvraag zegt het. Het resultaat verschijnt per speaker.

Kopiëren vereist STR-agent 1.6.5 of nieuwer op de gekozen speaker.

### STR-favorieten

Met een recente STR-agent toont de knop **★ STR**, rechts van **Lokaal** (tabbladen
Afspelen en Presets), in plaats van de toetsen de zenders met een ster in de STR-app op
de computer. Ze zijn op elke STR-speaker dezelfde: een favoriet die je hier toevoegt of
verwijdert, verandert enkele seconden later ook op de andere speakers en op de computer.
**Eén keer** of **Twee keer** brengt de toetsen terug.

- Tik op een favoriet om hem op de geselecteerde speaker te spelen.
- **⋯** biedt **Op een toets zetten…**, **Toevoegen aan Lokaal** en **Uit STR-favorieten
  verwijderen** (na bevestiging).
- **★ Wat nu speelt toevoegen** bewaart de radio die de speaker speelt; in het zoeken biedt
  **⋯ Toetsen, Local…** **★ Aan STR-favorieten toevoegen**.
- Een Pandora-zender staat in de lijst, maar start vanuit de STR-app.
- **Lijst ordenen** (vanaf twee favorieten), of een favoriet lang indrukken en op een andere slepen, wijzigt de volgorde, zoals bij **Lokaal**. De volgorde gaat naar de speaker, die hem doorgeeft aan de andere STR-speakers en aan de app op de computer.
- Het badge op de knop **★ STR** toont het aantal favorieten.

### Een zender vinden

Het zoekveld bevraagt **radio-browser.info**, een open gids die door vrijwilligers wordt
bijgehouden. Het zoeken volgt dat van de STR-desktopapp:

- **Land** (alle in alfabetische volgorde, overzeese gebieden inbegrepen: Martinique,
  Réunion, Guadeloupe…) en **Taal** beperken de zoekactie; **Sorteren** rangschikt op populariteit
  (stemmen), beluisteringen, trend, naam of bitrate. Een wijziging herhaalt de laatste
  zoekactie.
- De **genrechips** (Alle, Pop, Rock, Hits, Jazz, Jaren 80…) filteren op genre; de eerste
  twee hangen van het land af (Levenslied en Nederlandstalig voor Nederland). **Meer
  genres** voegt de meest voorkomende genres van de gids toe. Zonder iets te typen
  doorbladert een chip de gids, zoals de Toplijst.
- **Toplijst** toont de zenders met de meeste stemmen, met deze filters.
- Een zoekopdracht van meerdere woorden zoekt die woorden ook in de genres („rock belge”),
  en vindt een naam met andere leestekens („Mi Soul” vindt „Mi-Soul”).
- Een stream-adres dat je in het veld plakt (http://… of https://…) vindt de zender van de
  gids die het uitzendt; een onbekend adres verschijnt als **Geplakt adres**, dat je kunt
  beluisteren of opslaan zoals elke andere zender.
- **Meer tonen**, onder de resultaten, voegt de volgende pagina toe.

**Alleen werkende zenders** (standaard aan) laat de zenders weg die de gids bij de laatste
controle onbereikbaar vond. Een net toegevoegde, nog niet gecontroleerde zender blijft
zichtbaar. Vindt een naam alleen zenders die als onbereikbaar gemeld zijn, dan worden ze
toch getoond, met een waarschuwing: de gids controleert vanuit het buitenland, en een
zender die alleen in zijn eigen land uitzendt lijkt daar dood terwijl hij bij jou prima
speelt.

**Alleen Bose-compatibel** (standaard aan, zo laten) filtert de formaten weg die
SoundTouch-speakers niet kunnen decoderen (Ogg, Opus, FLAC) en die stilte zonder foutmelding
zouden opleveren. **Bitrate** verbergt zenders onder een gekozen bitrate; zenders zonder
bekende bitrate blijven. Beide filters werken op de ontvangen lijst, zonder nieuwe
zoekactie, en het aantal verborgen zenders staat onder de titel van de resultaten.

**Mist er een zender?** De link onder de resultaten opent radio-browser.info, waar iedereen
hem kan toevoegen: dan vind je hem hier, en iedereen met jou.

Tik op een resultaat: de regel opent en biedt drie keuzes die je niet kunt verwarren.

- **📱 ▶ Beluisteren op deze telefoon** (of **deze tablet**): de zender speelt op het
  apparaat, zodat je hem hoort voor je hem op de speaker zet. De knop wordt
  **📱 ■ Stoppen**; een balk boven de resultaten toont wat er speelt, met **■ Stoppen** en
  **🔊 Afspelen op …**. Eén zender tegelijk; het stopt als je het tabblad of de app verlaat,
  en als je de zender op de speaker zet. Zonder wifi gebruikt het mobiele data (ongeveer
  1 MB per minuut bij 128 kbit/s). Een zender die niet op het apparaat speelt, kan toch op
  de speaker spelen: de STR-agent zet formaten om die de speler van Android niet leest.
- **🔊 Afspelen op Keuken**: met de volledige naam van de gekozen speaker; de zender start
  daar, zonder iets op te slaan.
- **⋯ Toetsen, Local…** opent een actieblad met **Afspelen op Keuken**, **★ Aan STR-favorieten toevoegen** (recente agent), **Toevoegen aan
  Local**, dan **① Aan deze toets toewijzen** als de toets vrij is, of **① Bel RTL
  vervangen** als hij bezet is — de naam van de zender die er al staat wordt getoond, zodat
  je er geen overschrijft waar je aan hechtte.

**Toewijzen vereist de STR-agent.** Zonder hem kun je alleen meteen luisteren; opslaan
gebeurt dan door de toets op de speaker zelf ingedrukt te houden, of via de
STR-desktopapp.

Met de tweede rij biedt het menu twaalf toetsen aan: **①** tot **⑥**, daarna **①×2**
tot **⑥×2**. Een zender staat maar op één toets: staat hij al ergens anders, dan weigert
de agent en zegt de app op welke toets hij staat.

---

## 6. Het tabblad Bronnen

![Bronnen](../images/04-sources.jpg)

**Bluetooth**, **AUX** en **Stand-by** bovenaan: drie rechtstreekse snelkoppelingen.

**Bluetooth** (op een speaker met Bluetooth): **Apparaat koppelen** zet de speaker in koppelmodus; kies hem daarna in de Bluetooth-instellingen van de telefoon, tablet of computer. Zodra het apparaat gekoppeld is, schakelt de speaker vanzelf naar Bluetooth. **Apparaten vergeten** wist na bevestiging alle gekoppelde apparaten: elk moet daarna opnieuw gekoppeld worden.

**Spotify** wordt niet vanuit deze app bediend. Open Spotify op je telefoon en kies de
speaker in de apparaatkiezer (Spotify Connect): hij verschijnt daar zodra de STR-agent
draait.

**Bronnen van de speaker** toont wat de speaker opgeeft, met de toestand: `READY` betekent
beschikbaar, `UNAVAILABLE` dat de bron wel bestaat maar niet bruikbaar is — doorgaans een
streamingdienst waarvan het account sinds de cloud-afsluiting onbereikbaar is.

**Een stream afspelen** aanvaardt het adres van een rechtstreekse audiostream — een
`.mp3` of een `.m3u8` — en start die op de speaker. Handig voor een webradio die in de
gids ontbreekt. Hiervoor is de STR-agent nodig.

**Muziekbibliotheek** (STR-agent nodig) opent de muziek op je servers in het netwerk — een Synology-NAS, een FRITZ!Box, Plex… — en op de USB-stick in de speaker. De agent zoekt ze en leest hun mappen: de lijst toont de servers die op de speaker zijn ingeschakeld. **Server toevoegen** toont de servers die de speaker in het netwerk ziet: **Inschakelen** maakt er een muziekbron van deze speaker van, en hij is meteen te doorbladeren; afspelen op de speaker kan de eerste keer enkele minuten duren. Als er geen server is ingeschakeld, verschijnt die lijst vanzelf. Tik op een server en dan op een map; **Omhoog**, of de terugknop van Android, gaat één niveau terug, en **Meer tonen** leest mappen met meer dan 200 items.

Bij elk nummer speelt het **speaker**pictogram het af op de speaker, de **koptelefoon** op deze telefoon of tablet, rechtstreeks van de server gelezen: je moet op hetzelfde wifi zitten. **Map op de speaker afspelen** start de hele map in de volgorde van de nummers, of de albums van een artiestenmap; **Volgende** gaat naar het volgende nummer. Om wat speelt op een toets te bewaren: tabblad Afspelen, **Wat nu speelt op een toets zetten**. In een map met meerdere nummers speelt het speakerpictogram dit nummer en daarna de rest van de map: volgende, vorige, willekeurig en herhalen werken (voor de getoonde nummers).

Tijdens het luisteren op het apparaat toont een balk onderaan de pagina het nummer, de voortgang en de knoppen vorige, pauze, volgende en stop; aan het einde van een nummer volgt het volgende uit de map. Schuif het kleine bolletje op de balk om vooruit of terug te gaan in het nummer. Het luisteren stopt wanneer je de pagina verlaat. De speaker speelt geen FLAC- of WAV-bestanden boven 48 kHz: de app zegt het, en ze zijn op het apparaat te beluisteren. Een uitgeschakelde server wordt gemeld.

**Opnemen** bewaart een fragment van de internetradio die de speaker afspeelt op je
telefoon, om het opnieuw te beluisteren of door te sturen (WhatsApp, e-mail…). Tik op
**Opnemen**: de opname stopt wanneer je op **Stoppen** tikt, of vanzelf na 5 minuten. Ze
loopt door met het scherm uit: een melding "Opname bezig" toont de teller en een knop
**Stoppen**. Bij de eerste opname vragen Android 13 en later om meldingen toe te staan; weiger
je, dan wordt er toch opgenomen, alleen zonder melding.

Alleen internetradio's waarvan de stream bereikbaar is, kunnen worden opgenomen:
STR-voorkeuzes, zenders uit de gids, met de hand gestarte streams. Spotify, Deezer,
Bluetooth en AUX lopen niet via de telefoon en kunnen niet worden opgenomen, HLS-streams
(`.m3u8`) evenmin. De telefoon opent de stream van de zender naast de speaker: het
luisteren wordt niet verstoord, maar de opname verbruikt data, ongeveer 1 MB per minuut.

De lijst bewaart de laatste 10 opnames, met zender, datum en duur. ▶ speelt ze af op de
telefoon, ⤴ opent het deelmenu van Android, de prullenbak verwijdert na bevestiging. Boven
10 weigert de app een nieuwe opname: verwijder eerst die je niet meer nodig hebt. De opnames
blijven in de app en verdwijnen als je de app verwijdert. De lijst blijft beschikbaar, ook als geen enkele speaker antwoordt: alleen opnemen is dan niet mogelijk.

Terwijl een opname speelt, verschijnen eronder een schuifbalk en een teller: “01:23 / 04:50”,
positie en duur. Versleep de balk om door de opname te gaan.

**Onlangs afgespeeld** toont de geschiedenis die de agent bijhoudt: tik op een regel om
opnieuw te starten. Een Spotify-playlist, -album of -artiest uit de lijst start ook opnieuw, met STR-agent 1.15.0 op de speaker.

Een album of map uit de bibliotheek wordt volledig opnieuw afgespeeld, niet alleen het
eerste nummer. Staat de mediaserver uit, dan zegt de app dat, in plaats van een weergave
aan te kondigen die nooit start.

---

## 7. Het tabblad Groepen

![Groepen](../images/05-groupes.jpg)

**Masterspeaker** noemt degene die werkelijk afspeelt — afgelezen bij de speakers zelf,
niet aangenomen als degene die je hebt gekozen.

**Te groeperen speakers**: vink aan wie moet volgen, dan **Groeperen**. **Opheffen**
haalt de hele groep uit elkaar.

Een speaker hoort maar bij één groep tegelijk, en de master stelt die samen. Volgt de
gekozen speaker een andere, dan is **Groeperen** grijs en verwijst een bericht je naar
de master.

De optie **Blijvende groep** vraagt de agent de groep bij de volgende weergave opnieuw
te vormen, in plaats van hem uiteen te laten vallen als de muziek stopt. De app leest
deze vlag nu terug voordat zij een bestaande groep uitbreidt en geeft hem ongewijzigd
door: één speaker toevoegen maakt van een blijvende groep geen gewone meer.

**Groepsvolume** werkt op alle speakers tegelijk en verschuift de waarden zonder de
onderlinge afstanden aan te tasten. Keuken op 60 en woonkamer op 30 — de groep 10 omhoog
geeft 70 en 40, niet 70 en 35. Onder die schuif heeft elke speaker van de groep zijn
eigen. **Op de hele groep toepassen** zet iedereen op dezelfde waarde, net als de toets
**=** in het tabblad Afspelen.

Een permanente groep blijft zoals je hem hebt samengesteld. Een van de speakers in
stand-by zetten haalt hem uit de groep die speelt, zonder hem uit de opgeslagen groep te
verwijderen: bij de volgende weergave doet hij weer mee. En als een permanente groep op
zijn volgende weergave wacht, meldt de app dat en vraagt hij om bevestiging voordat er
een andere groep voor in de plaats komt.

Speelt er geen groep, is er een gewone groep opgeslagen en vink je **Permanente groep**
aan, dan vraagt de app ook eerst bevestiging: een permanente groep die de agent erachter
apart houdt, zou vervangen worden.

Het blok **Groepsvolume** verschijnt alleen wanneer er een groep bestaat.

**Stereopaar**: twee SoundTouch 10 spelen samen in stereo, de gekozen speaker links, de andere rechts. De kaart verschijnt alleen op een SoundTouch 10 met de STR-agent, die ook op de andere speaker moet draaien. Kies de **Rechter speaker**, geef desgewenst een naam en tik op **Paar maken**: beide speakers gaan aan en het paar wordt op elk gecontroleerd voordat het gemeld wordt; dat kan een minuut duren. Een speaker in een multiroomgroep kan geen paar vormen: hef eerst de groep op.

Hoort de speaker bij een paar, dan toont de kaart de naam ervan. **Hernoemen** stuurt de nieuwe naam naar beide speakers (STR-agent 1.16.0). **Paar opheffen** maakt na bevestiging elke speaker weer zelfstandig. **Ontbinden** hoger op de pagina heft alleen de multiroomgroep op en laat het paar staan.

---

## 8. Het tabblad Instellingen

![Speakerinstellingen](../images/07-reglages-enceintes.jpg)

De rubrieken **Taal** (met het thema), **Bediening vanaf de telefoon**, **Schermmodus**, **Startvolume**, **Display van de speaker**, **Wekkers**, **Spotify & Deezer**, **Bibliotheek – toetsen** en **Back-up** zijn ingeklapt: tik op de titel of op de pijl rechts om ze te openen of in te klappen. Bij elke start van de app zijn ze allemaal weer ingeklapt.

**Gekozen speaker**: naam, adres en model. Dit is de speaker die jij hebt gekozen — niet
per se degene die de opdrachten krijgt. Volgt hij een groep, dan zegt een amberkleurige
regel waar de opdrachten werkelijk heen gaan, en waarom.

**Speaker hernoemen**: de nieuwe naam van de gekozen speaker, die je hier, in Spotify en in andere apps ziet. „&” wordt „+”, „<” en „>” worden verwijderd: met die tekens speelt de speaker geen Spotify of muziekbibliotheek meer. Met de STR-agent gaat de naam via hem.

**Taal**: Nederlands, Frans, Engels, Duits, Spaans, Italiaans. De wijziging geldt meteen, zonder
herstart, en wordt onthouden.

**Thema**: Systeem, Licht of Donker. "Systeem" volgt de weergave-instelling van de
telefoon, inclusief de automatische omschakeling 's avonds.

**Bediening vanaf de telefoon**: twee vakjes, standaard aangevinkt. **Volumeknoppen**: met de app open regelen de knoppen van de telefoon de speaker. **Afspeelmelding**: als je de app tijdens het afspelen verlaat, neemt de melding het over, met de volumeknoppen (zie [Buiten de app](#buiten-de-app-melding-en-widget)). De widget voeg je toe vanaf het startscherm.

**Schermmodus**: **Scherm zwart na**: zonder aanraking gedurende 1 tot 15 minuten (standaard 5) wordt de schermmodus zwart; een tik maakt hem weer wakker. **Grote volumeknop blijft**: zonder aanraking gedurende 3 tot 30 seconden (standaard 5) wordt de grote knop weer klein en verdwijnt het kruisje om te sluiten. **Titels en knoppen in liggende stand**: links, in het midden (standaard) of rechts van de zone naast de hoes; in staande stand blijft alles gecentreerd. **Tijd tonen** en **Naam van de speaker tonen**: zonder beide gebruiken de hoes en de titels de volle hoogte van het scherm. Zie [Schermmodus](#schermmodus).

**Startvolume**: het niveau dat de speaker krijgt wanneer hij wordt aangezet en begint te
spelen. Vink het vakje aan, kies het niveau en tik op **Startvolume opslaan**. Een volume
dat tijdens het luisteren is ingesteld, wordt nooit gewijzigd. Sinds STR 1.11.0 onthoudt de speaker ook per zender hoeveel je het volume vlak na het starten hoger of lager zet, en start hem de volgende keer daar (hoogstens 8 stappen, nooit boven het maximumvolume, niet in een groep). Het startvolume gaat voor: wanneer afspelen de speaker aanzet, geldt het startvolume, en een wekker houdt zijn eigen volume.

**Display van de speaker**: op een speaker waarop STR het display kan tekenen
(SoundTouch 20, 30, Portable), dezelfde instellingen als in de STR-desktopapp: **Huidig
nummer** (met **Artiest**, **Titel** of **Beide**), **Tijd tijdens afspelen, bij
Bluetooth en AUX**, **Melding als een toets niet kan spelen**, **Meldingen (toets
opgeslagen, toets leeg)** en **STR-logo bij het opstarten**. Alleen de regels die de
speaker kan, verschijnen; een speaker zonder display toont geen kaart. Elk vakje wordt
opgeslagen zodra je het aantikt. **Hallo zeggen** toont een paar seconden HELLO en de naam
van de speaker op zijn display: handig om te weten welke speaker welke is.

Met STR-agent 1.15.0 kiezen twee knoppen onder **Huidig nummer** wanneer de titel verschijnt: **Altijd**, of **10 s bij elke wissel** (de titel verschijnt tien seconden bij elk nieuw nummer, daarna gaat het scherm uit; met **Tijd tijdens afspelen, bij Bluetooth en AUX** aangevinkt toont het in plaats daarvan de tijd).

**Wekkers**: die van de gekozen speaker — een wekker laat alleen de speaker afgaan waarop
hij is opgeslagen, ook in een groep. Elke wekker speelt een toets (1 tot 6, of 1 tot 6
twee keer ingedrukt) op het gekozen uur en de gekozen dagen (de snelkoppelingen **Ma → Vr**, **Weekend** en **Elke dag** vinken de dagen in één keer aan; elk vakje blijft apart aan te passen). Je stelt ook het volume in
(of houdt dat van de speaker), het automatisch uitschakelen en de sluimerduur. De kaart
toont de volgende wekker zoals de speaker hem plant, en waarschuwt als zijn klok nog niet
goed staat. Is de tijdzone van de speaker leeg (UTC), dan wordt die van de telefoon met
de volgende wekker opgeslagen. Elders gewijzigde wekkers — STR-telefoonpagina,
desktopapp — worden niet overschreven: de app slaat alleen op wat jij hebt gewijzigd.
Vereist de STR-agent. Het uur stel je in op de klok van de telefoon. Het prullenbakje van een regel verwijdert de wekker, na bevestiging.

**Geleidelijk luider** (STR-agent 1.13.0 of nieuwer): met een gekozen volume laat het vakje de wekker zacht beginnen; hij bereikt zijn volume in één minuut. Het volume tijdens het luider worden wijzigen stopt het.

**Dagen zonder wekker** (in de wekkerkaart): op deze dagen gaat geen wekker van deze speaker af. Kies een datum, of een periode **Van** … **Tot** …; bij een periode vink je de dagen van de week uit die niet mogen tellen (bijvoorbeeld alleen de woensdagen van juli). Elke datum staat er met zijn dag bij, en opeenvolgende dagen vormen één regel. **Feestdagen van het land** voegt de landelijke feestdagen van de komende twaalf maanden toe voor het gekozen land (standaard dat van de telefoon): België, Frankrijk, Luxemburg, Zwitserland, Nederland, Duitsland, Oostenrijk, Spanje, Italië, Verenigd Koninkrijk (Engeland en Wales) of Verenigde Staten. De app houdt ze bij elke opening van de wekkers bij en verwijdert voorbije data; een feestdag die je uit de lijst haalt, komt niet terug. Regionale dagen zitten er niet bij: voeg ze met de hand toe. De speaker bewaart maximaal 120 dagen (60 bij een oudere agent).

**Sluimertoets** (in de wekkerkaart): vink de toets van de afstandsbediening aan die een
afgaande wekker laat sluimeren — **AUX**, **Duim omhoog** of **Duim omlaag** — en dan
**Sluimertoets opslaan**. Buiten een wekker doet een duimtoets niets en schakelt AUX zoals
gewoonlijk naar de AUX-ingang. Een duimtoets die al een andere actie heeft (slaaptimer,
bas…) zegt dat; aanvinken vervangt die, en de app zegt het vooraf. Alleen de vakjes die je
verandert worden geschreven: een actie die elders op een andere toets is gezet, blijft.
Een toets met een opgeslagen groep weigert de speaker, met de reden. Een duim die hier is aangevinkt, voegt geen Spotify-nummers meer toe aan je Gelikete nummers.

**Spotify & Deezer**: **Openen** toont een pagina voor de speaker die de opdrachten
ontvangt. In de app hoef je niet in te loggen: het Spotify-account komt op de speaker als
je hem in Spotify kiest (de ingang die eindigt op „(STR)”), en een nieuwe Deezer-aanmelding
is zonder de Bose-cloud niet mogelijk. De pagina toont welk Spotify-account op de speaker
staat (en of Spotify het weigert), opent Spotify, toont de Deezer-status (**Opnieuw
controleren**, **Loskoppelen** na bevestiging), speelt een Deezer-link af — geplakt, of
gedeeld vanuit de Deezer-app met **Delen → SoundReborn Remote** — en zet wat nu speelt op
een toets, Spotify- en Deezer-afspeellijsten inbegrepen. Deezer vereist STR 1.9.0 of
nieuwer; bij STR is het nog bèta. De pagina noemt ook de duimtoetsen van de afstandsbediening: terwijl de Spotify van STR speelt, voegt duim omhoog het nummer toe aan je Gelikete nummers en haalt duim omlaag het eruit. In de Deezer-kaart opent **Stemmen bij Deezer** het ST Reborn-idee in de Deezer Community, met de stappen om te stemmen en te reageren: alleen Deezer kan nieuwe aanmeldingen weer mogelijk maken.

Met STR 1.10.0 of nieuwer toont de kaart **Deezer in huis** elke STR-speaker en zijn Deezer-aanmelding: die werkt, ontbreekt, wordt door Deezer geweigerd, of de speaker antwoordt niet; en of hij hetzelfde account gebruikt als de speaker van de pagina. **Hierheen kopiëren** stuurt de aanmelding die deze speaker bewaart naar een speaker met hetzelfde account waarop Deezer niet werkt; **Kopiëren naar alle die het nodig hebben** doet dat voor allemaal. Weigert Deezer de huidige aanmelding en bewaart STR een oudere van hetzelfde account, dan zet **Oudere aanmelding gebruiken** die terug.

**Batterij** (SoundTouch Portable, STR-agent 1.10.2 of nieuwer): de lading van de gekozen speaker, het vakje **Pieptoon bij een bijna lege batterij** (de speaker piept bij 20 % en bij 10 %, alleen als hij aan staat), opgeslagen zodra je het aantikt, en **Pieptoon proberen**, dat de waarschuwing toont en meteen piept.

**Bibliotheek – toetsen** (STR-agent 1.17.0): een toets met een map uit de muziekbibliotheek of een afspeellijst gaat normaal verder waar hij stopte. Met **Altijd bij het eerste nummer beginnen** begint elke druk opnieuw vooraan (met een willekeurig nummer bij shuffle). De instelling geldt voor de gekozen speaker en wordt bewaard zodra je het vakje aantikt.

**Zoeken**: de netwerkscan en het handmatig invoeren van een IP-adres. Het zoeken vraagt
eerst mDNS en doorzoekt het subnet alleen als dat niets oplevert. De scan blijft beperkt
tot privé-adresbereiken en bereikt dus nooit een mobiel netwerk of een VPN-tunnel.

**Bekende speakers**: de onthouden lijst. **Gebruiken** schakelt over, **✕** vergeet
hem. Een speaker met de melding **"Geen STR — klaar voor installatie"** antwoordt prima
maar heeft geen agent; verderop verschijnt dan een uitlegblok met een link naar de site
van het STR-project.

Een speaker waarvan de agent ouder is dan versie 1.8.0 toont een vergelijkbaar blok,
**STR-agent te oud**, en zijn kaart in het tabblad Afspelen vermeldt "te oud".

**STR-agent: nieuwe versie**: hoogstens één keer per dag, bij het openen van Instellingen,
leest de app op GitHub de nieuwste versie van de STR-agent. Hebben bekende speakers een
oudere agent, dan noemt een kaart ze, met **Nieuw** en **Later** (de kaart komt terug bij
de volgende versie), en hun kaart in het tabblad Afspelen toont "1.9.1 beschikbaar". De
agent wordt bijgewerkt met de STR-app op de computer. Het vakje **Automatisch controleren**
van de kaart **Update** zet ook dit uit.

**Diagnose**: *Speaker bevragen* gaat over de **gekozen** speaker — naam, model,
apparaat-ID, firmwareversie, de agent met zijn poort en zijn live op 17008 en 8888
gelezen versie, de staat van de meldingen, het bassbereik, de lijst met herkende
API-eindpunten, en wat elke bekende speaker over de huidige zone verklaart. Dit is de
informatie die bij een probleemmelding hoort. *Logocache legen* dwingt het opnieuw
ophalen van zenderafbeeldingen af.

**Speaker herstarten** (onder *Speaker bevragen*, STR-agent 1.15.0): na bevestiging herstart de agent de hele speaker — ongeveer een minuut zonder geluid — of, als de speaker niet veilig kan herstarten, alleen de agent, in enkele seconden. De vraag zegt welke van de twee. Geweigerd tijdens een update van de agent.

**Back-up**: één bestand met alles wat verloren kan gaan. Eerst wat alleen op de telefoon
leeft — de lokale presets, de bewaarde teksten van het spraakbericht en de app-instellingen
(taal, thema, **Automatisch controleren**, berichtvolume, bekende speakers); een update houdt
ze, een verwijdering wist ze, ook die welke Android eist voor het installeren van een APK met
een andere sleutel. Daarna wat de STR-agent voor de geselecteerde speaker bewaart — de
toetsen 1 tot 12 (een Spotify-toets met zijn afspeellijst), de wekkers, het start- en
maximumvolume, de sluimertoets en de scherminstellingen. De kaart noemt de speaker die
erbij zit; zonder speaker met de STR-agent wordt alleen de app bewaard.

De sferen horen bij de bewaarde instellingen; bij het terugzetten worden de ontbrekende toegevoegd (hoogstens acht).

**In een bestand opslaan** maakt het bestand en opent delen (Drive, e-mail, Bestanden…).
**Terugzetten uit een bestand…** zegt eerst wat er gaat gebeuren, en na bevestiging:
ontbrekende presets en teksten uit het bestand worden toegevoegd, zonder iets te vervangen
of te verwijderen; de instellingen vervangen die van de app, en de speakers komen bij de
lijst; het speakerdeel gaat naar de geselecteerde speaker — zo kun je ook een speaker naar
een andere kopiëren. De toetsen uit het bestand vervangen die van de speaker, de andere
blijven; de wekkers worden vervangen; zonder tweede rij op het doel worden toetsen 7 tot 12
overslagen; maximumvolume en scherm worden alleen geschreven als de doelspeaker ze kent.
Het verslag zegt wat teruggezet is en wat de speaker weigerde. De vaste groep wordt niet
bewaard. Een Spotify-toets speelt alleen als de speaker met hetzelfde Spotify-account
verbonden is. Bestanden van eerdere versies (alleen favorieten of alleen een speaker) zijn
ook terug te zetten.

**Update** (versie geïnstalleerd vanaf GitHub): bij elke start vraagt de app aan GitHub of er een nieuwere versie is; het vakje **Automatisch controleren** zet dat
uit. **Nu controleren** doet het op verzoek. Is er een, dan verschijnt ook een balk in het
tabblad Afspelen (**Nieuw**, **Later**, **Installeren**). **Later** verbergt hem tot de volgende start. **Installeren** downloadt de APK,
controleert dat grootte en SHA-256-vingerafdruk precies die van GitHub zijn, en opent dan
het installatiescherm van Android, waar je bevestigt. De eerste keer vraagt Android om
SoundReborn Remote toe te staan apps te installeren. Android weigert te installeren over
een APK die met een andere sleutel is ondertekend: een testversie vanuit Visual Studio
wordt zo niet bijgewerkt.

**SoundReborn Remote steunen**: **Een koffie trakteren op Ko-fi** opent de pagina
[ko-fi.com/bnoitdev](https://ko-fi.com/bnoitdev) in de browser. De gift gebeurt op de
website van Ko-fi; er wordt niets ontgrendeld in ruil, de app blijft voor iedereen dezelfde.
Deze kaart bestaat niet in de Google Play-versie.

**Over**: het logo en de versie van de app, de ontwikkelaar (naam en contactadres, dat in
de mailapp opent); een tik op een logo toont het groot, de vermelding van het STR-project met een link
naar zijn site in de gekozen taal, en de juridische vermeldingen. De tekst over het STR-project klapt open met een tik op de titel. Rechts van de ontwikkelaar opent een QR-code op een ander apparaat de GitHub-pagina van de nieuwste versie, om daar de APK te downloaden; een tik toont hem groot. Hij ontbreekt in de Google Play-versie.

---

## 9. Gebaren

**Horizontaal vegen** gaat naar het volgende of vorige tabblad: Afspelen → Presets →
Bronnen → Groepen → Instellingen. Het gebaar moet vlot zijn; langzaam slepen wordt niet
als tabbladwissel gelezen.

Een veeg die **op een schuifregelaar** begint, wordt door die regelaar opgevangen: dat is
bewust, anders zou het volume niet meer in te stellen zijn. Begin het gebaar op een vrij
stuk.

**Lang drukken op het app-pictogram** (Android-launcher): **Alles stand-by** zet elke
bekende speaker met STR-agent op stand-by — een speaker zonder agent wordt niet aangeraakt,
want zijn enige stand-byopdracht zou hem aanzetten als hij uit stond —, daarna komen de
eerste twee **sferen** en **Toets 1** tot **Toets 3** (op de geselecteerde speaker), vier
snelkoppelingen in totaal; zonder sferen de drie toetsen. De app opent op het tabblad
Afspelen en zegt wat er gedaan is. Deze snelkoppelingen kun je op het startscherm zetten.

---

## 10. Wat te doen als…

**De scan vindt geen enkele speaker.**
Controleer of de telefoon op dezelfde wifi zit als de speakers, en niet op het gastnetwerk
of op mobiele data. Sommige modems schermen apparaten van elkaar af — die instelling heet
meestal *AP-isolatie* of *clientmodus*. Ken je het IP-adres, voer het dan handmatig in bij
Instellingen.

**De speaker verschijnt maar reageert nergens op.**
Waarschijnlijk staat hij in diepe slaapstand. Wek hem met de aan-uitknop op het tabblad
Afspelen, of druk op een toets op de speaker zelf.

**Een preset doet niets.**
Een lege toets heeft niets te starten. Kijk ook of de speaker niet uitstaat.

**Er worden geen zenderlogo's getoond.**
Leeg de logocache bij de diagnose. Blijft het bij één bepaalde zender, dan ligt het aan
diens eigen afbeeldingsserver.

**Bij een speaker ontbreekt de agentversie.**
Ofwel is de agent er niet geïnstalleerd, ofwel is hij te oud om zijn versienummer te
publiceren. Voer de scan opnieuw uit.

**De groep komt niet tot stand.**
Beide speakers moeten aanstaan en bereikbaar zijn. Mist er één de STR-agent, dan verloopt
het groeperen via de firmware: minder betrouwbaar, en soms zonder melding geweigerd.

**De app staat in de verkeerde taal.**
Instellingen → Taal. Jouw keuze gaat voor op de taal van de telefoon.

**De knop Opnemen is grijs.**
De melding onder de titel geeft de reden: er speelt niets, de bron is geen internetradio,
of het streamadres van deze zender is onbekend. Start de zender opnieuw via een voorkeuze of
de gids en open daarna het tabblad Bronnen opnieuw.

**De speaker speelt het spraakbericht niet.**
De melding onder de kaart zegt waarom. Is de speaker het niet komen ophalen, dan isoleert
de wifi waarschijnlijk de apparaten (gastnetwerk). Een te korte druk verstuurt niets:
houd je vinger op de knop terwijl je spreekt. De voorgelezen tekst vraagt internettoegang
op de speaker. Is een bericht niet vertrokken, dan verstuurt **Opnieuw proberen** naast de reden het
ongewijzigd opnieuw, zonder nieuwe opname.

**Mijn lokale presets zijn na een update verdwenen.**
Een gewone update houdt ze. Ze verdwijnen als de app verwijderd werd — Android eist dat om
over te stappen naar een versie met een andere sleutel, bijvoorbeeld van een testversie uit
Visual Studio naar de gepubliceerde versie. Exporteer ze eerst via Instellingen → **Back-up
van de app** en importeer daarna het bestand.

---

## 11. Bekende beperkingen

- **Geen regeling voor hoge tonen.** De API van de speaker biedt die niet.
- **De app installeert de STR-agent niet.** Dat vergt systeemtoegang tot de speaker en een
  herstart; dat is het werk van het STR-programma voor pc of Mac.
- **Agentversie: 1.15.0 aanbevolen, minstens 1.8.0.** Onder 1.15.0 zegt de balk in het tabblad Afspelen wat er ontbreekt.
- **Spotify wordt vanuit Spotify bediend**, via Spotify Connect.
- **Het luisteren naar de bibliotheek op het apparaat** stopt wanneer je de pagina verlaat: vooralsnog niet met het scherm uit, en geen bediening op het vergrendelscherm.
- **Alleen Android.** Er is geen iOS-versie.
- **De tweede rij, de slaaptimer en ‘wat nu speelt op een toets zetten’ vereisen een
  recente STR-agent.** Met een oudere agent verschijnen deze opdrachten niet of worden ze
  geweigerd.
- **Stereoparen.** De app maakt geen stereopaar en heft er geen op. Een paar kan geen
  groep leiden; met een STR-agent 1.6.3 of nieuwer kan het aansluiten bij een groep die op
  een andere speaker is gestart.
- **Opnemen: alleen internetradio**, hoogstens 5 minuten per opname, 10 opnames
  bewaard.
- **Toetsen kopiëren: STR-agent 1.6.5 of nieuwer** op de bronspeaker.
- **Vind ik leuk en Vind ik niet leuk: STR-agent 1.8.1 of nieuwer.** Het nummer gaat naar
  het Spotify-account waarmee de speaker is aangemeld.
- **Toetsen hernoemen en wissen: STR-agent 1.8.0 of nieuwer; het nummer van een
  Spotify-toets: 1.8.2 of nieuwer.**
- **Spraakbericht op een hele groep: STR-agent 1.15.0 of nieuwer.** De voorgelezen tekst
  gaat via de stem van Google: hij verlaat je netwerk, en de speaker heeft internettoegang
  nodig.
- **Lokale presets: alleen zenders**, bewaard op deze telefoon.
- **Spotify: niet verspringen in het nummer.** De voortgangsbalk is af te lezen, maar noch
  de STR-agent noch de Bose-firmware laat toe vooruit of terug te springen in een
  Spotify-nummer. Vorige en volgende blijven onder **Bediening**.
- **Willekeurig afspelen en herhalen: STR-agent 1.10.0 of nieuwer**, en alleen terwijl de Spotify van STR speelt.
- **Feestdagen: alleen landelijke**, berekend door de app; dagen van een regio, kanton of deelstaat voeg je met de hand toe.
- **Willekeurig afspelen en herhalen voor een map:** alleen terwijl een map uit de muziekbibliotheek op de speaker speelt. **Verplaatsen in een nummer:** een nummer uit de muziekbibliotheek, terwijl het speelt.
- **Deezer in huis: STR-agent 1.10.0 of nieuwer.**
- **Batterij van de Portable: STR-agent 1.10.2 of nieuwer.**
- **Stereopaar: twee SoundTouch 10, met de STR-agent op beide.** Een paar hernoemen vraagt agent 1.16.0; **Altijd bij het eerste nummer beginnen** agent 1.17.0.
- **Gedeelde bestanden**: de telefoon serveert ze zelf. Als Android de app stopt (afspeelmelding uitgeschakeld, agressieve batterijbesparing), stopt het afspelen tijdens het lopende nummer.
- **Widget**: hij werkt zichzelf niet bij; wijzigingen van elders (afstandsbediening, andere telefoon) verschijnen pas bij de volgende lezing.
- **Sferen: hoogstens acht**, bewaard op deze telefoon (en in de back-up); een andere telefoon ziet ze niet.
- **Spotify-links, een Spotify-playlist in een sfeer of naar een andere speaker verplaatst: STR-agent 1.15.0 of nieuwer**, met een Spotify Premium-account op de speaker. Eén nummer start je zo niet.
- **Tegel bij Snelle instellingen**: alleen afspelen/pauzeren.

---

## 12. Vermeldingen

SoundReborn Remote is een persoonlijk project onder MIT-licentie.

Het wordt **niet geproduceerd of goedgekeurd door Bose Corporation**. "Bose" en
"SoundTouch" zijn merken van Bose Corporation, hier uitsluitend genoemd om de
compatibiliteit aan te geven.

Het staat **los van het STR-project**: daardoor niet gebouwd, onderhouden of ondersteund.
Problemen met deze app meld je
[in de eigen repository](https://github.com/ben240374/SoundRebornRemote/issues), niet bij
het STR-project.

De agent **STR (SoundTouch Reborn)** is het werk van Jens Roggenfelder
([JRpersonal](https://github.com/JRpersonal/streborn)) — <https://st-reborn.de>. Zonder
hem zou deze app niets te besturen hebben.

De zendergids komt van [radio-browser.info](https://www.radio-browser.info).

De code is geschreven met Claude (Anthropic).

Om de app te steunen: <https://ko-fi.com/bnoitdev>.
