# SoundReborn Remote — Manuale d'uso

Versione 1.20.0 · Android 7 e successivi

> Lingue: [Français](fr.md) · [English](en.md) · [Deutsch](de.md) · [Nederlands](nl.md) · [Español](es.md) · **Italiano**

---

## Indice

1. [Cosa serve prima](#1-cosa-serve-prima)
2. [Installazione](#2-installazione)
3. [Primo avvio](#3-primo-avvio)
4. [La scheda Riproduzione](#4-la-scheda-riproduzione)
5. [La scheda Preselezioni](#5-la-scheda-preselezioni)
6. [La scheda Sorgenti](#6-la-scheda-sorgenti)
7. [La scheda Gruppi](#7-la-scheda-gruppi)
8. [La scheda Impostazioni](#8-la-scheda-impostazioni)
9. [Gesti](#9-gesti)
10. [Cosa fare se…](#10-cosa-fare-se)
11. [Limiti noti](#11-limiti-noti)
12. [Note legali](#12-note-legali)

---

## 1. Cosa serve prima

SoundReborn Remote comanda i diffusori **Bose SoundTouch** da un telefono o da un tablet
Android. Tutto avviene sulla tua rete locale: nessun account, nessun servizio online,
nessun dato che esce da casa.

Quattro condizioni:

- **Telefono e diffusori sulla stessa rete Wi-Fi.** Attenzione alle reti ospiti e ai
  router che isolano i dispositivi tra loro: in quel caso non verrà trovato nulla.
- **L'agente STR installato sui diffusori.** Sostituisce ciò che forniva il cloud Bose fino
  alla sua chiusura, il 6 maggio 2026. Senza di esso l'app funziona ancora, ma si limita a
  ciò che espone il solo firmware: volume, bassi, preselezioni già memorizzate. La ricerca
  delle stazioni, l'assegnazione delle preselezioni e i gruppi affidabili passano tutti
  dall'agente. L'installazione si fa con lo strumento STR per PC o Mac —
  <https://st-reborn.de>. **Questa app non lo installa**; segnala soltanto i diffusori che
  ne sono privi.
- **Un agente STR 1.8.0 o successivo per modificare i gruppi.** Con un agente più vecchio,
  l'app lo dice e non tocca i gruppi; tutto il resto funziona.
- **Android 7 o successivo.**

---

## 2. Installazione

L'app non è distribuita tramite il Play Store. Scaricala dalla pagina *Releases* del
progetto: <https://github.com/ben240374/SoundRebornRemote/releases>

1. Scarica il file `.apk` sul telefono.
2. Aprilo. Android chiederà il permesso di installare da una fonte sconosciuta: concedilo
   all'app che ha fatto il download, di solito il browser.
3. Installa, poi apri.

In seguito l'app segnala da sola le nuove versioni e sa installarle (scheda Impostazioni,
**Aggiornamento**).

Al primo avvio non viene chiesto nessun permesso particolare: l'app non tocca né i
contatti, né la posizione, né la memoria.

---

## 3. Primo avvio

L'app si apre nella lingua del telefono se la conosce — francese, inglese, tedesco,
olandese, spagnolo, italiano — e in inglese altrimenti. Puoi cambiarla in qualsiasi
momento.

All'avvio, una breve pagina di apertura mostra il logo, il nome dell'app e «By BNoIT», poi lascia il posto alle schede; un tocco la salta.

Al primo avvio non è conosciuto nessun diffusore. Vai in **Impostazioni**, poi **Cerca
nella rete locale**.

![Impostazioni](../images/06-reglages.jpg)

La ricerca avviene in due tempi. Prima chiede ai dispositivi di annunciarsi (mDNS): è la
via rapida, due o tre secondi. Se nessuno risponde, interroga uno per uno i 254 indirizzi
della sottorete sulla porta 8090 — qualche secondo in più, ma funziona anche dove il
multicast è filtrato.

I diffusori trovati compaiono sotto **DIFFUSORI CONOSCIUTI**. Tocca **Usa** su quello che
vuoi comandare. Viene ricordato: al prossimo avvio l'app vi si ricollega da sola.

Se la ricerca non trova nulla ma conosci l'indirizzo IP del diffusore, scrivilo nel campo
previsto e tocca **Aggiungi**.

---

## 4. La scheda Riproduzione

La schermata principale, quella che apri per agire in fretta.

![Riproduzione](../images/01-lecture.jpg)

### Scegliere il diffusore

In alto, una scheda per ogni diffusore conosciuto, con il modello e la versione
dell'agente STR. La scheda bordata di blu è quella comandata; tocca un'altra scheda per
cambiare, senza passare dalle impostazioni.

Sotto il piccolo altoparlante di ogni scheda, un pallino indica lo stato del diffusore: **verde**, è acceso (riproduce, è in pausa o attende una sorgente); **grigio**, è in standby; nessun pallino, non risponde. Ogni diffusore viene riletto all'incirca ogni 30 secondi, quello comandato subito. Il collegamento con il diffusore (in diretta o interrogazione) si legge in Impostazioni, **Diagnostica**. Accanto, degli archi indicano il **Wi-Fi** del diffusore: quattro per un segnale eccellente, tre buono, due discreto (in arancione), uno debole (in rosso); una **presa di rete (RJ45)** indica che è collegato via cavo. Niente quando non si sa. Il segnale viene letto sul diffusore stesso circa ogni cinque minuti.

Un diffusore che fa parte di una coppia stereo mostra sulla sua scheda il nome della coppia. Quando l'app passa in secondo piano (ridotta, o schermo spento), smette di interrogare i diffusori; al ritorno rilegge subito tutto. Quando esiste una versione più recente dell'agente STR, compare in rosso scuro accanto alla versione («1.10.2 disponibile»). Un SoundTouch Portable mostra anche la sua carica («🔋 62 %», «in carica», «alla rete» o il tempo restante), in rosso al 20 % o meno a batteria (agente STR 1.10.2 o successivo).

**Agente STR in ritardo.** Questa versione dell'app è fatta per l'agente STR 1.15.0. Quando un diffusore conosciuto ha un agente più vecchio, un avviso ambra in cima alla scheda Riproduzione lo nomina con la sua versione e dice cosa non funzionerà su di lui. Non viene bloccato nulla: le funzioni troppo recenti si nascondono o vengono rifiutate con un messaggio (solo i gruppi e i tasti richiedono almeno l'agente 1.8.0). **Come aggiornare** spiega l'aggiornamento dall'app STR per computer e apre la pagina di ST Reborn; la croce nasconde l'avviso finché una versione non cambia. Una versione che l'app non è riuscita a leggere non conta.

### Ora

La copertina, il titolo e la sorgente di ciò che suona. Per una radio, il suo logo e il
suo nome; per Spotify, la copertina dell'album.

Quando il diffusore conosce la durata del brano (la voce Spotify del diffusore stesso, un
brano della libreria), sotto il titolo compare una barra di avanzamento con il tempo
trascorso e la durata. Nessuna barra per una radio o per un tasto Spotify di STR: l'agente
non fornisce ancora la durata dei suoi brani.

Per un brano della libreria che il diffusore legge da sé, la barra ha una pallina: trascinala per andare avanti o indietro nel brano. L'agente STR lo consente solo durante la riproduzione, non in pausa; per una radio o Spotify la barra resta una semplice barra.

Quando suona Spotify e l'agente STR è alla versione 1.8.1 o successiva, sotto il titolo
compaiono due pulsanti: **Mi piace** aggiunge il brano in corso ai Brani che ti piacciono,
**Non mi piace** lo toglie, come i tasti con il pollice del telecomando. Il brano va
nell'account Spotify con cui è collegato il **diffusore**, che non è per forza quello del
tuo telefono. Un diffusore con display mostra «LIKED» o «REMOVED».

Durante un tasto Spotify (una preselezione che riproduce una playlist Spotify), il
diffusore conosce solo il nome della playlist. Con l'agente STR 1.8.2 o successivo, l'app
mostra al suo posto il brano, l'artista e la copertina, con «Spotify · playlist» come
sorgente; il brano viene riletto circa ogni cinque secondi. Con STR 1.11.0 o successivo, anche una playlist o un album avviato dall'app Spotify mostra il suo nome, invece di «Spotify».

Per una radio internet, l'app mostra anche il brano che la stazione annuncia, come il
display del diffusore: il titolo in grande, l'artista sotto e «stazione · Radio internet»
come sorgente. Una stazione che non invia nulla, o solo il proprio nome, mantiene la
visualizzazione abituale; un testo senza artista (un programma, una pubblicità) è mostrato
così com'è. Il brano viene riletto circa ogni cinque secondi.

**♪ Che canzone era?**, in fondo alla scheda, apre l'elenco dei brani che le radio hanno annunciato mentre l'app (o la sua notifica di riproduzione) seguiva il diffusore, dal più recente al più vecchio, con l'ora e la stazione. Si tengono solo i titoli che indicano un artista: una trasmissione o una pubblicità non entra, e un brano che la stazione ripete entro tre quarti d'ora viene annotato una volta. Toccando un brano si può scegliere **Cerca in Spotify** (l'app se installata, altrimenti il sito), Deezer o YouTube, **Copia «artista – titolo»** o **Rimuovi dall'elenco**; **Svuota l'elenco** cancella tutto. L'elenco resta sul telefono (200 brani al massimo) e l'app non invia nulla a questi servizi.

Quando non viene annunciato nulla (una radio muta, l'ingresso AUX, il Bluetooth), **Riconosci con Shazam** apre l'app Shazam, che ascolta il diffusore dal microfono del telefono; senza Shazam, si apre la sua pagina del Play Store.

### Modalità schermo

Il pulsante **Modalità schermo**, in alto nella scheda **Ora**, mostra a schermo intero, senza le barre di Android, ciò che suona il diffusore: per un telefono o un tablet appoggiato su un mobile. Si vedono l'ora e il nome del diffusore (entrambi si possono nascondere), la copertina o il logo della stazione e, accanto (in orizzontale) o sotto (in verticale), il titolo, l'artista, la sorgente e l'avanzamento del brano quando la sorgente lo fornisce. In orizzontale, titoli e pulsanti sono centrati nella zona accanto alla copertina, o allineati a sinistra o a destra secondo l'impostazione.

Sotto i titoli:

- una piccola **manopola del volume**. Un tocco la ingrandisce: appoggia il dito sull'anello e gira, in senso orario per alzare; un tocco breve al centro toglie o ridà l'audio. Torna piccola dopo qualche secondo senza tocchi (5 all'inizio, regolabile), o subito con un tocco accanto. In un gruppo regola tutto il gruppo;
- **precedente**, **riproduci/pausa** e **successivo**. Con Spotify, Deezer, la libreria musicale o il Bluetooth, precedente e successivo cambiano brano. Altrimenti (radio, niente in riproduzione) avviano la preselezione salvata precedente o successiva, da 1 a 12 (da 1 a 6 senza seconda fila), facendo il giro. Per una stazione precisa, chiudi la modalità schermo e passa dalle preselezioni.

Un tocco sullo schermo, fuori dai pulsanti, mostra in alto a destra una croce che chiude la modalità schermo; sparisce da sola dopo lo stesso tempo della manopola. Anche il tasto indietro di Android chiude. Lo schermo resta acceso finché la modalità è aperta. Senza tocchi per il tempo scelto in **Impostazioni → Modalità schermo** (da 1 a 15 minuti, 5 all'inizio) diventa nero; un tocco lo riaccende senza avviare nulla. Uno scorrimento dal bordo dello schermo mostra per un attimo le barre di Android.

### Comandi

Quattro tasti: stop, precedente, riproduci/pausa, successivo. A seconda della sorgente
alcuni non hanno effetto: un flusso radio in diretta non si può riavvolgere.

La barra verde **Standby** spegne il diffusore; una volta spento, diventa **Accendi**.

Sotto la barra, **Timer di spegnimento** manda il diffusore in standby dopo un tempo da 15
a 120 minuti. Mentre è attivo, il collegamento mostra il tempo rimanente; toccalo per
cambiare la durata o annullare. In un gruppo, l'app chiede se spegnere tutto il gruppo o
solo il diffusore selezionato. Il timer vive nell'agente STR del diffusore: continua se
chiudi l'app, ma un riavvio del diffusore lo annulla. Il collegamento compare solo se
l'agente conosce il timer. Con l'agente STR 1.11.1 o successivo, la musica si abbassa gradualmente negli ultimi due minuti, invece di fermarsi di colpo.

Mentre suona lo Spotify di STR (agente STR 1.10.0 o successivo), compaiono due pulsanti in più: **riproduzione casuale** la attiva o disattiva per la playlist, **ripeti** passa da nessuna ripetizione all'intera playlist, poi al solo brano, poi di nuovo a nessuna. Un pulsante attivo è colorato; per il solo brano l'icona di ripetizione cambia.

Mentre una cartella della libreria suona sul diffusore (avviata dalla pagina **Libreria musicale**, da una scheda Ascoltati di recente o da un tasto che contiene una cartella), compaiono gli stessi due pulsanti: **riproduzione casuale** mescola la cartella, **ripeti** passa da nessuna ripetizione all'intera cartella, poi al solo brano, poi di nuovo a nessuna. L'agente STR conserva questa impostazione per le cartelle successive, tasti compresi. Niente per una radio, Spotify (i suoi pulsanti qui sopra) o il Bluetooth.

**Passa a un altro diffusore**, sotto il timer, fa continuare ciò che suona su un altro diffusore: sceglilo nell'elenco, riprende la stazione o la cartella della libreria, poi il diffusore di partenza va in standby e l'app controlla il nuovo. Il pulsante compare solo se un altro diffusore ha l'agente STR. Funziona per una radio e per la libreria musicale (una cartella o un brano singolo); non per il Bluetooth o l'ingresso AUX, né per un diffusore che guida un gruppo (sciogli prima il gruppo). Una radio riparte in diretta, una cartella ricomincia dall'inizio. Anche una playlist, un album o un artista Spotify passa quando il diffusore di arrivo ha l'agente STR 1.15.0: riprende la playlist con il proprio account Spotify; se il suo motore Spotify non ci riesce, il diffusore di partenza continua a suonare e l'app dice perché.

### Volume

Muto, livello, meno, cursore, più. La percentuale è indicata a destra. In un gruppo, il muto annota il livello di ogni diffusore del gruppo, quello principale compreso, poi ne porta il volume a 0; un secondo tocco restituisce a ciascuno il livello di prima (anche se l'app è stata chiusa nel frattempo; un volume alzato nel frattempo resta). Un diffusore che non ha seguito viene indicato. Un diffusore da solo mantiene il proprio muto.

Per una coppia stereo, il cursore si intitola «Volume della coppia stereo», seguito dal nome della coppia, e regola insieme i due diffusori; non ci sono righe **Per diffusore**.

Quando il diffusore fa parte di un gruppo, questo cursore diventa **il volume di tutto il
gruppo**: spostarlo sposta ogni diffusore della stessa quantità, e così l'equilibrio che hai
impostato tra loro resta. Se la cucina è a 60 e il soggiorno a 30, alzare il gruppo di 10 dà
70 e 40, non 70 e 35.

Il tasto **=**, tra muto e meno, fa il contrario: porta *ogni* diffusore del gruppo al
valore indicato. Gruppo a 25, tutti a 25. Compare solo quando un gruppo è attivo: da solo,
un diffusore non ha nulla da livellare.

Sotto il cursore, **Per diffusore** elenca ogni membro del gruppo con il suo cursore e i
suoi tasti − e +, così puoi abbassare la cucina senza toccare il soggiorno. Un diffusore
spento appare attenuato e non reagisce: mandargli un comando farebbe solo aspettare l'app
per niente.

**Tasti del volume del telefono**: con l'app aperta, regolano il diffusore controllato, di 2 in 2. Il telefono tiene i suoi tasti quando riproduce lui stesso un suono (ascolto di prova di una stazione, registrazione), durante una chiamata o quando il diffusore è in standby. L'impostazione è in **Impostazioni → Controllo dal telefono**.

Con l'agente STR 1.15.0, il silenziamento di un gruppo passa dall'agente, con una sola richiesta: ogni diffusore si silenzia o riattiva il suono da sé. Un diffusore che non ha seguito viene trattato nel modo abituale (volume a 0, poi il livello precedente).

### Bassi e preselezioni

![Bassi e preselezioni](../images/02-lecture-graves.jpg)

I bassi vanno da -10 a +10 a seconda del modello. **Non c'è regolazione degli acuti**:
l'API del diffusore non ne offre — non è una dimenticanza dell'app.

Le sei preselezioni sono ripetute qui per risparmiare un cambio di scheda. Il riquadro
bordato di verde è quello che suona.

Quando l'agente STR gestisce la seconda fila, sopra i riquadri compaiono due pulsanti,
**Una volta** e **Due volte**: il secondo mostra le sei stazioni che il diffusore avvia
quando si preme due volte un tasto. La scelta vale per entrambe le schede. Ogni riquadro
porta in alto il nome del suo tasto («Tasto 1» – «Tasto 6», in entrambe le file), e il
pulsante **Due volte** porta un piccolo numero: quanti tasti della seconda fila hanno una
stazione.

A destra dei pulsanti, **Locale** sostituisce i riquadri con le tue preselezioni locali,
salvate nel telefono (vedi la scheda Preselezioni); **Una volta** riporta i tasti del
diffusore. Questi pulsanti mostrano un disegno invece di
una parola: un dito alzato per **Una volta**, due dita per **Due volte**, un telefono per
**Locale**, una stella per **★ STR**. Una pressione lunga mostra il loro nome.

Anche il pulsante **Una volta** porta un piccolo numero: quanti tasti della prima fila
hanno una stazione.

**Salva su un tasto ciò che suona**, sotto i riquadri, memorizza sul tasto che scegli ciò
che il diffusore riproduce in questo momento — stazione, album o brano della libreria.
Si salva anche una playlist o un album Spotify o Deezer (i tasti Spotify richiedono
Spotify Premium); AUX e Bluetooth non si possono salvare in questo modo.

### Atmosfere

Sotto le preselezioni, la scheda **Atmosfere** richiama con un tocco una situazione d'ascolto: quali diffusori suonano, cosa suonano e a che volume. Per esempio «Cucina mattina»: la cucina da sola, Bel RTL, volume 25; «Sera»: salotto e cucina in gruppo, una playlist, 20 e 15, gli altri diffusori in standby, spegnimento tra 60 minuti.

- **＋ Nuova atmosfera** propone **Ciò che suona ora** — si rilevano i diffusori del gruppo in corso, ciò che suona e i volumi, resta solo da dare un nome — oppure **Comporla da me**.
- Nell'editor: il nome e un colore; i diffusori da spuntare, uno dei quali **principale** (quello che suona; gli altri lo seguono in gruppo); **Regola il volume di ogni diffusore**, con un cursore per diffusore (senza questa casella i volumi non cambiano); ciò che suona — un **Tasto** del diffusore principale, una **Stazione** di «Locale» o di «★ STR», una playlist, un album o un artista **Spotify** (incolla il suo link), oppure **Non cambiare nulla**; infine **Metti gli altri diffusori in standby** e un **Timer**. **Prova** avvia l'atmosfera senza salvarla, **Salva** la conserva.
- Un tocco su una tessera avvia l'atmosfera: il diffusore principale lascia il gruppo che seguiva, parte, il gruppo si forma intorno a lui (o si scioglie se è da solo), ogni diffusore prende il suo volume, poi gli altri vanno in standby e parte il timer. Una barra mostra l'avanzamento; la tessera si contorna di verde per qualche secondo a fine lancio, e il diffusore principale diventa quello che l'app controlla. Un diffusore non trovato o che non ha seguito viene nominato.
- **Modifica**: un tocco su una tessera apre l'editor, la croce elimina l'atmosfera dopo conferma; **Fatto** torna alle tessere.

Al massimo otto atmosfere, conservate nel telefono e nel backup. Le prime due compaiono anche nelle scorciatoie dell'icona (vedi [Gesti](#9-gesti)). Il gruppo di un'atmosfera è un gruppo normale: un gruppo permanente memorizzato resta memorizzato. Un gruppo, una stazione, Spotify, il timer o i tasti da 7 a 12 richiedono l'agente STR sul diffusore principale; Spotify richiede l'agente 1.15.0 e un account Spotify Premium sul diffusore.

### Messaggio vocale

La scheda **Messaggio vocale** fa parlare il diffusore, poi lo lascia riprendere ciò che
suonava.

- **La tua voce**: tieni premuto il pulsante rotondo del microfono mentre parli, rilascialo
  per inviare (1 minuto al massimo). Durante la registrazione il pulsante diventa rosso. Il
  telefono conserva il messaggio finché il diffusore non viene a prenderlo, poi lo cancella.
- **Un testo**: scrivilo sotto il pulsante, poi **Leggi**. Il diffusore lo legge con la voce
  di Google, nella lingua dell'app; deve avere accesso a internet, e il testo passa da
  Google.
- **Salva** aggiunge il testo scritto all'elenco dei testi salvati (dieci al massimo). Tocca
  un testo salvato per farlo leggere; **✎** lo modifica, **✕** lo elimina dopo conferma.

Una breve vibrazione segnala che il microfono è in funzione: parla da quel momento.
L'app aggiunge un po' di silenzio prima e dopo il messaggio, perché il diffusore, che apre
l'amplificatore con un ritardo, non ne inghiotta l'inizio. Un testo conta al massimo 200
caratteri.

Il cursore **Volume degli annunci** regola il volume del messaggio, voce e testo: tutto a
sinistra, il diffusore mantiene il suo volume; altrimenti passa a quel volume per il
messaggio, poi torna a quello di prima. Il microfono del telefono non si regola: per un
messaggio più forte, alza questo cursore.

Il messaggio va al diffusore che riceve i comandi. In un gruppo, con l'agente STR 1.15.0 su quel diffusore, la casella **Su tutto il gruppo** (spuntata all'inizio) lo fa suonare su ogni diffusore del gruppo, che poi riprende ciò che riproduceva; senza spunta parla solo il diffusore che riceve i comandi. La prima volta Android chiede l'accesso al microfono. La scheda compare solo con l'agente STR.

Con l'agente STR 1.10.0 o successivo, la conferma di un testo dice anche quanti secondi dura il messaggio.

### Raggruppa con

Un pulsante per ogni diffusore, tranne quello a cui vanno i comandi. Tocca un pulsante per
aggiungere quel diffusore al gruppo; compaiono una spunta e un bordo verde. Toccalo di
nuovo per toglierlo.

Il raggruppamento richiede qualche secondo: nel frattempo il riquadro mostra
*Raggruppamento con …*, poi il risultato — o l'errore, in rosso.

**Il diffusore principale viene trovato, non presunto.** In un gruppo, un diffusore
trasmette e gli altri lo seguono. Se selezioni un diffusore che segue, l'app lo dice —
*Raggruppato con …* in ambra — e invia trasporto, preselezioni e volume al principale,
perché è lui che suona. Selezionare un diffusore quindi non interrompe mai ciò che stai
ascoltando. Standby e timer di spegnimento fanno eccezione: agiscono sul diffusore
selezionato.

Su un diffusore che segue, il pulsante spuntato è il diffusore stesso: toccarlo lo fa
uscire dal gruppo. Il gruppo si allarga dal diffusore principale, perché è lui che lo
compone.

**Spegnere un diffusore lo toglie prima dal gruppo**, e scioglie il gruppo se era l'ultimo
membro. Riaccenderlo ti restituisce un diffusore da solo, che suona ciò che suona, e che
puoi raggruppare di nuovo.

Il collegamento **Aggiorna** in fondo rilegge tutto: titolo in corso, copertina, volume,
stato del gruppo. Rilegge anche la versione dell'agente STR di ogni diffusore: dopo un aggiornamento fatto dal computer, le schede in alto mostrano la nuova versione.

Se il diffusore che aggiungi suona qualcos'altro, o è in pausa, l'app lo dice prima di
raggruppare: «Salon sta riproducendo Radio Contact. Aggiungerlo al gruppo interrompe questo
ascolto per riprodurre Bel RTL.» Non cambia nulla finché non tocchi **Aggiungi**. Un
diffusore in standby, o che suona già la stessa cosa, viene aggiunto senza domanda.

---

### Fuori dall'app: notifica e widget

**Notifica di riproduzione.** Quando lasci l'app mentre il diffusore suona, una notifica mostra ciò che suona, con la copertina, **precedente**, **riproduci/pausa**, **successivo** e una croce per chiuderla, nella tendina delle notifiche e sulla schermata di blocco. Finché c'è, i tasti del volume del telefono regolano il diffusore, anche a schermo spento, e il cursore del volume di Android mostra quello del diffusore. Si rilegge circa ogni otto secondi e sparisce da sola quando il diffusore va in standby, resta in pausa più di tre minuti, non risponde più, o quando torni nell'app. Toccando la notifica si riapre l'app. I brani che la radio annuncia nel frattempo vanno in **Che canzone era?**.

**Widget.** Pressione prolungata sulla schermata iniziale → **Widget** → **SoundReborn Remote**. Mostra il diffusore controllato, ciò che suona e la copertina, i tasti da 1 a 6 con il loro nome, volume − e +, e riproduci/pausa. Funziona senza aprire l'app; toccando il titolo la si apre. Non interroga il diffusore da solo: si aggiorna quando l'app o la notifica leggono il diffusore, e dopo ogni tocco.

Entrambi si regolano in **Impostazioni → Controllo dal telefono**.

**Riquadro delle impostazioni rapide.** Scorri due volte verso il basso dal bordo superiore dello schermo, tocca la matita (**Modifica**) e metti il riquadro **SoundReborn** nel pannello. Porta il nome del diffusore controllato e, sotto, ciò che suona; è acceso durante la riproduzione. Un tocco avvia o mette in pausa senza aprire l'app (in standby accende il diffusore); senza diffusore scelto apre l'app. Rilegge il diffusore all'apertura del pannello, a meno che l'app non l'abbia appena fatto.

### Condividere verso il diffusore

In un'app di file o di musica, **Condividi → SoundReborn Remote** fa suonare uno o più file audio del telefono sul diffusore, via Wi-Fi, senza Bluetooth. Il telefono serve i file e l'agente STR li passa al diffusore come brani della libreria musicale: titolo, artista e copertina vengono dai tag del file. Più file formano una coda, dove **precedente** e **successivo** funzionano (con un agente più vecchio, senza coda di riproduzione, suona solo il primo file). Con più diffusori dotati di STR, l'app chiede quale deve suonare. Una nuova condivisione sostituisce la precedente.

Il telefono deve restare sulla stessa rete Wi-Fi del diffusore, e l'app deve restare attiva durante l'ascolto: ci pensa la notifica di riproduzione quando la lasci.

L'indirizzo di un flusso (radio, podcast) condiviso come link suona allo stesso modo, come una stazione. Un link Spotify — playlist, album o artista, condiviso dall'app Spotify (**Condividi → SoundReborn Remote**) — parte direttamente sul diffusore controllato, con l'account Spotify che vi è già (agente STR 1.15.0, Spotify Premium); un singolo brano non si avvia così. Un link Deezer va, come prima, alla pagina **Spotify e Deezer**.

## 5. La scheda Preselezioni

![Preselezioni](../images/03-preselections.jpg)

### I sei tasti

Gli stessi sei dei tasti fisici del diffusore. Ogni riquadro mostra il logo della stazione
e il suo bitrate. Tocca per avviare la riproduzione; il bordo verde indica quello che suona.

I loghi vengono scaricati e poi conservati sul telefono. Quando ne manca uno, la stazione
non pubblica un'immagine utilizzabile, oppure il suo server non risponde.

### Una volta, due volte

Con un agente STR recente (v1.6 e successivi), ogni tasto del diffusore porta due
stazioni: una pressione avvia la prima, due pressioni rapide la seconda. I pulsanti **Una
volta** e **Due volte** scelgono la fila mostrata; i riquadri mantengono il numero del
tasto, da ① a ⑥.

La seconda fila esiste solo nell'agente: i pulsanti non compaiono su un diffusore senza
agente, o con un agente più vecchio.

Un tasto che ha una stazione solo sulla seconda fila appare vuoto sotto **Una volta**: una
sola pressione sul diffusore avvia allora la stazione della seconda fila (agente STR 1.6.3
e successivi).

**Ascolta sul telefono**: in questa scheda, ogni riquadro che porta una radio, sia in **Una volta** sia in **Due volte**, ha un piccolo altoparlante, come ogni riga di **Locale** e di **★ STR**. Fa suonare la stazione sul telefono, per sentirla prima di avviarla sul diffusore, e diventa **■** durante l'ascolto. Una barra sotto i tasti dice cosa suona, con **■ Ferma** e **Riproduci su …**. Un solo ascolto alla volta; si ferma quando si cambia fila o scheda. Un tasto Spotify, o una stazione senza un indirizzo che il telefono possa riprodurre, non ha l'altoparlante. Se il lettore del telefono non riesce, l'app riprova da sola, fino a tre volte; dal secondo tentativo apre lei stessa il flusso e lo passa al lettore pronto da suonare (utile per alcune stazioni in AAC). Se la stazione continua a non suonare, il messaggio compare in quella barra, con in piccolo la causa; scompare appena un ascolto parte.

### Preselezioni «Locale»

Il pulsante **Locale**, a destra, mostra preselezioni salvate nel telefono, oltre ai tasti
del diffusore e in numero libero (100 al massimo). Tocca una riga per avviare la radio sul
diffusore scelto; **✎** la rinomina, **✕** la rimuove dopo conferma. La riga della radio in
riproduzione è verde.

**✎** offre anche **Modifica l'indirizzo**, per correggere l'indirizzo del flusso di una stazione: deve iniziare con http o https e non essere già quello di un'altra stazione dell'elenco.

Per cambiare l'ordine, tieni premuta una stazione e trascinala su un'altra: ne prende il
posto. Durante il trascinamento, una linea blu mostra dove finirà. **Riordina l'elenco** (sotto l'elenco, da due stazioni) sostituisce **✎** e **✕** con **▲**
e **▼**: ogni tocco sposta la stazione di un posto in su o in giù. **Fatto** chiude il
riordino. L'ordine resta nel telefono e nel backup.

Per aggiungerne:

- **Aggiungi ciò che suona** salva la radio che il diffusore riproduce in questo momento,
  con l'indirizzo originale del flusso e il suo logo;
- **Aggiungi un indirizzo** chiede l'indirizzo http o https del flusso, poi un nome;
- nella ricerca, tocca una stazione, poi **Aggiungi a Locale**.

Queste preselezioni restano in questo telefono: i tasti del diffusore non le conoscono, e
un altro telefono non le vede. Una playlist Spotify non può esservi salvata: l'agente STR
avvia una playlist solo da uno dei suoi tasti. Per conservarle in caso di reinstallazione, esportale dalla scheda Impostazioni (**Backup**).

### Rinominare e cancellare un tasto

Ogni riquadro porta in alto il nome del suo tasto. Su un tasto memorizzato dall'agente STR,
accanto ci sono due piccoli pulsanti: **✎** rinomina il tasto e **✕** lo cancella, dopo
conferma. Rinominare cambia solo il nome mostrato: la stazione, la sua immagine e la
playlist di un tasto Spotify restano. Un nome conta al massimo 64 caratteri. Il pulsante
**Due volte** indica quanti tasti della seconda fila hanno una stazione.

Un tasto che conosce solo il firmware del diffusore, e un tasto vuoto, non hanno questi
pulsanti: l'agente non avrebbe nulla da rinominare né da cancellare.

### Riordinare i tasti

Con l'agente STR 1.8.0 o successivo, l'ordine dei tasti si cambia direttamente nella griglia: tieni premuto un tasto, trascinalo su un altro, e i due si scambiano. Durante il trascinamento, il tasto di destinazione si incornicia di blu e mostra «Bel RTL qui», e il tasto di partenza mostra ciò che riceverà in cambio (o «Tasto vuoto»). **Riordina i tasti**, sotto la griglia, aggiunge ◀ e ▶ per spostare un tasto di un posto. Bel RTL sull'1 e Classic 21 sul 2: ▶ su Bel RTL, e Classic 21 passa all'1. Un tasto può anche andare su un tasto vuoto. I tasti da 1 a 6 e da 7 a 12 (premuti due volte) si riordinano ciascuno nella propria fila; passa da **Una volta** a **Due volte** per riordinare l'altra. Ogni spostamento parte subito: il tasto conserva nome, logo, account Spotify o cartella, e i tasti del diffusore seguono. Durante il riordino, un tocco non avvia il tasto; **Fatto** torna alla griglia abituale. Un tasto che conosce solo il diffusore (salvato prima di STR, senza nome nell'agente) resta al suo posto: salvalo di nuovo per riordinarlo.

I tasti si rileggono da soli ogni 20 secondi finché la scheda Preselezioni o la scheda Riproduzione è sullo schermo: un tasto spostato, rinominato o salvato da un altro telefono compare qui senza toccare nulla. Non si rilegge nulla durante un trascinamento o una modifica, né con l'app in background.

### Copiare i tasti su un altro diffusore

Il riquadro **Copia i tasti** copia tutti i tasti del diffusore selezionato su un altro
diffusore STR, o su tutti. Tocca **Copia su…**, scegli la destinazione, poi conferma. Ogni
tasto impostato qui sostituisce quello di destinazione; gli altri tasti di destinazione
restano. Entrambe le file vanno a una destinazione che ne ha due. Quando un tasto Spotify fa
parte della copia, l'account Spotify di questo diffusore viene trasmesso alla destinazione:
la domanda di conferma lo dice. Il risultato è mostrato per diffusore.

La copia richiede l'agente STR 1.6.5 o successivo sul diffusore selezionato.

### Preferiti STR

Con un agente STR recente, il pulsante **★ STR**, a destra di **Locale** (schede
Riproduzione e Preselezioni), mostra al posto dei tasti le stazioni con la stella dell'app
STR sul computer. Sono le stesse su tutti i diffusori STR: un preferito aggiunto o tolto
qui lo è anche, pochi secondi dopo, sugli altri diffusori e sul computer. **Una volta** o
**Due volte** riporta i tasti.

- Tocca un preferito per avviarlo sul diffusore selezionato.
- **⋯** propone **Metti su un tasto…**, **Aggiungi a Locale** e **Togli dai preferiti STR**
  (dopo conferma).
- **★ Aggiungi ciò che suona** salva la radio che il diffusore sta suonando; nella ricerca,
  **⋯ Tasti, Local…** propone **★ Aggiungi ai preferiti STR**.
- Una stazione Pandora compare nell'elenco, ma si avvia dall'app STR.
- **Riordina l'elenco** (da due preferiti), oppure una pressione lunga su un preferito e il trascinamento su un altro, cambia l'ordine, come per **Locale**. L'ordine viene inviato al diffusore, che lo passa agli altri diffusori STR e all'app sul computer.
- Il badge del pulsante **★ STR** indica il numero di preferiti.

### Trovare una stazione

La casella di ricerca interroga **radio-browser.info**, un elenco aperto curato da
volontari. La ricerca segue quella dell'app desktop di STR:

- **Paese** (tutti in ordine alfabetico, territori d'oltremare compresi: Martinica,
  Riunione, Guadalupa…) e **Lingua** restringono la ricerca; **Ordina** dispone le stazioni per
  popolarità (voti), ascolti, tendenza, nome o bitrate. Cambiare una di queste scelte
  ripete l'ultima ricerca.
- Le **etichette dei generi** (Tutti, Pop, Rock, Successi, Jazz, Anni '80…) filtrano per
  genere; le prime due dipendono dal paese (Italo e Italian per l'Italia). **Altri
  generi** aggiunge i generi più frequenti dell'elenco. Senza scrivere nulla, un'etichetta
  sfoglia l'elenco, come Le più ascoltate.
- **Le più ascoltate** mostra le stazioni più votate, con questi filtri.
- Una ricerca di più parole cerca quelle parole anche nei generi («rock belge»), e trova un
  nome scritto con un'altra punteggiatura («Mi Soul» trova «Mi-Soul»).
- Un indirizzo di flusso incollato nella casella (http://… o https://…) trova la stazione
  dell'elenco che lo trasmette; se è sconosciuto compare come **Indirizzo incollato**, che
  puoi ascoltare o salvare come le altre.
- **Mostra altre**, sotto i risultati, aggiunge la pagina successiva.

**Solo stazioni attive** (spuntata in partenza) esclude le stazioni che l'elenco ha trovato
non attive all'ultimo controllo. Una stazione appena aggiunta, non ancora controllata,
resta visibile. Se un nome trova solo stazioni segnalate come non attive, vengono mostrate
comunque, con un avviso: l'elenco controlla dall'estero, e una radio limitata al suo paese
lì sembra spenta mentre a casa tua funziona benissimo.

**Solo compatibili Bose** (spuntata in partenza, meglio lasciarla così) esclude i formati
che i diffusori SoundTouch non sanno decodificare (Ogg, Opus, FLAC), che darebbero silenzio
senza alcun messaggio d'errore. **Bitrate** nasconde le stazioni sotto un bitrate scelto;
quelle con bitrate sconosciuto restano. Entrambi i filtri agiscono sulla lista ricevuta,
senza nuova ricerca, e il numero di stazioni nascoste compare sotto il titolo dei
risultati.

**Manca una stazione?** Il link sotto i risultati apre radio-browser.info, dove chiunque può
aggiungerla: comparirà qui, e per tutti.

Tocca un risultato: la riga si apre e offre tre scelte impossibili da confondere.

- **📱 ▶ Ascolta su questo telefono** (o **questo tablet**): la stazione suona sul
  dispositivo, per sentirla prima di mandarla al diffusore. Il pulsante diventa
  **📱 ■ Ferma**; una barra sopra i risultati dice cosa suona, con **■ Ferma** e **🔊 Riproduci
  su …**. Una stazione alla volta; si ferma uscendo dalla scheda o dall'app, e quando la
  stazione va sul diffusore. Senza Wi-Fi usa i dati mobili (circa 1 MB al minuto a
  128 kbit/s). Una stazione che non suona sul dispositivo può comunque suonare sul
  diffusore: l'agente STR converte formati che il lettore di Android non legge.
- **🔊 Riproduci su Cucina**: con il nome completo del diffusore scelto; la stazione parte
  lì, senza memorizzare nulla.
- **⋯ Tasti, Local…** apre un menu con **Riproduci su Cucina**, **★ Aggiungi ai preferiti STR** (agente recente), **Aggiungi a Local**, poi
  **① Assegna a questo tasto** se il tasto è libero, oppure **① Sostituisci Bel RTL** se è
  occupato — il nome della stazione già presente è indicato, così non sovrascrivi quella a
  cui tenevi.

**L'assegnazione richiede l'agente STR.** Senza di esso è possibile solo l'ascolto
immediato; la memorizzazione si fa allora tenendo premuto il tasto sul diffusore stesso,
oppure dall'app STR per computer.

Con la seconda fila, il menu offre dodici tasti: da **①** a **⑥**, poi da **①×2** a
**⑥×2**. Una stazione occupa un solo tasto: se è già memorizzata altrove, l'agente rifiuta
e l'app indica il tasto che la porta.

---

## 6. La scheda Sorgenti

![Sorgenti](../images/04-sources.jpg)

**Bluetooth**, **AUX** e **Standby** in alto: tre scorciatoie dirette.

**Bluetooth** (su un diffusore con Bluetooth): **Associa un dispositivo** mette il diffusore in modalità di associazione; poi sceglilo nelle impostazioni Bluetooth del telefono, del tablet o del computer. Una volta associato il dispositivo, il diffusore passa da solo al Bluetooth. **Dimentica i dispositivi** cancella, dopo conferma, tutti i dispositivi associati: ognuno dovrà essere associato di nuovo.

**Spotify** non si comanda da questa app. Apri Spotify sul telefono e scegli il diffusore
nel selettore dei dispositivi (Spotify Connect): compare lì non appena l'agente STR è in
funzione.

**Sorgenti del diffusore** elenca ciò che il diffusore dichiara, con il suo stato: `READY`
significa disponibile, `UNAVAILABLE` che la sorgente esiste ma non si può usare — di solito
un servizio di streaming il cui account non è più raggiungibile dalla chiusura del cloud.

**Riprodurre un flusso** accetta l'indirizzo di un flusso audio diretto — un `.mp3` o un
`.m3u8` — e lo avvia sul diffusore. Utile per una web radio assente dall'elenco. Richiede
l'agente STR.

**Libreria musicale** (richiede l'agente STR) apre la musica dei tuoi server di rete — un NAS Synology, una FRITZ!Box, Plex… — e della chiavetta USB inserita nel diffusore. È l'agente a cercarli e a leggerne le cartelle: l'elenco mostra i server attivati sul diffusore. **Aggiungi un server** mostra quelli che il diffusore vede in rete: **Attiva** ne fa una sorgente musicale di questo diffusore, e si può sfogliare subito; la riproduzione sul diffusore può richiedere qualche minuto la prima volta. Se nessun server è attivato, quell'elenco compare da solo. Tocca un server, poi una cartella; **Su**, o il tasto indietro di Android, torna di un livello, e **Mostra altro** legge le cartelle con più di 200 elementi.

Su ogni brano, l'**altoparlante** lo riproduce sul diffusore, le **cuffie** lo fanno ascoltare su questo telefono o tablet, letto direttamente dal server: bisogna essere sulla stessa rete Wi-Fi. **Riproduci la cartella sul diffusore** avvia tutta la cartella nell'ordine dei brani, o gli album di una cartella di artista; **Avanti** passa al brano successivo. Per tenere su un tasto ciò che suona: scheda Riproduzione, **Salva su un tasto ciò che suona**. In una cartella con più brani, l'altoparlante riproduce questo brano e poi il resto della cartella: successivo, precedente, casuale e ripeti funzionano (per i brani mostrati).

Durante l'ascolto sul dispositivo, una barra in fondo alla pagina mostra il brano, l'avanzamento e i pulsanti precedente, pausa, successivo e stop; alla fine di un brano segue il successivo della cartella. Trascina la pallina sulla barra per andare avanti o indietro nel brano. L'ascolto si ferma quando lasci la pagina. Il diffusore non riproduce file FLAC o WAV oltre i 48 kHz: l'app lo dice, e si possono ascoltare sul dispositivo. Un server spento viene segnalato.

**Registra** conserva sul telefono un estratto della radio internet che suona sul
diffusore, per riascoltarlo o inviarlo (WhatsApp, e-mail…). Tocca **Registra**: la
registrazione si ferma quando tocchi **Ferma**, o da sola dopo 5 minuti. Continua anche a
schermo spento: una notifica «Registrazione» mostra il contatore e un pulsante **Ferma**.
Alla prima registrazione, Android 13 e successivi chiedono di consentire le notifiche; se
rifiuti, la registrazione funziona comunque, senza la notifica.

Si registrano solo le radio internet il cui flusso è raggiungibile: preselezioni STR,
stazioni trovate nell'elenco, flussi avviati a mano. Spotify, Deezer, Bluetooth e AUX non
passano dal telefono e non si possono registrare, come pure i flussi HLS (`.m3u8`). Il
telefono apre il flusso della stazione accanto al diffusore: l'ascolto non viene
disturbato, ma la registrazione consuma dati, circa 1 MB al minuto.

L'elenco conserva le ultime 10 registrazioni, con la stazione, la data e la durata. ▶ le
riproduce sul telefono, ⤴ apre il menu di condivisione di Android, il cestino elimina dopo
conferma. Oltre 10, l'app non ne fa una nuova: elimina prima quella che non ti serve più. Le
registrazioni restano nell'app e vengono eliminate se la disinstalli. L'elenco resta
disponibile anche quando nessun diffusore risponde: è impossibile solo registrare.

Durante l'ascolto di una registrazione, sotto di essa compaiono una barra e un contatore:
«01:23 / 04:50», la posizione e la durata. Trascina la barra per spostarti nella
registrazione.

**Ascoltati di recente** mostra la cronologia conservata dall'agente: tocca una riga per
riavviarla. Anche una playlist, un album o un artista Spotify dell'elenco si riavvia, con l'agente STR 1.15.0 sul diffusore.

Un album o una cartella della libreria vengono riprodotti per intero, non solo il primo
brano. Se il server multimediale è spento, l'app lo dice invece di annunciare una
riproduzione che non parte mai.

---

## 7. La scheda Gruppi

![Gruppi](../images/05-groupes.jpg)

**Diffusore principale** indica quello che trasmette davvero — letto dai diffusori stessi,
non presunto come quello che hai selezionato.

**Diffusori da raggruppare**: spunta quelli che devono seguire, poi **Raggruppa**.
**Sciogli** scioglie tutto il gruppo.

Un diffusore appartiene a un solo gruppo alla volta, ed è il principale che lo compone. Se
il diffusore che hai selezionato ne segue un altro, **Raggruppa** è disattivato e un
messaggio ti indirizza al principale.

L'opzione **Gruppo permanente** chiede all'agente di ricomporre il gruppo alla prossima
riproduzione, invece di lasciarlo sciogliere quando la musica si ferma. Prima di allargare
un gruppo esistente, l'app rilegge questa opzione e la ripassa invariata: aggiungere un
diffusore non trasforma più un gruppo permanente in un gruppo normale.

**Volume del gruppo** agisce su tutti i diffusori insieme, spostando i volumi e mantenendo
le differenze. Se la cucina è a 60 e il soggiorno a 30, alzare il gruppo di 10 dà 70 e 40 —
non 70 e 35. Sotto quel cursore, ogni diffusore del gruppo ha il suo. **Applica a tutto il
gruppo** porta tutti allo stesso valore, come fa il tasto **=** nella scheda Riproduzione.
Questo riquadro compare solo quando esiste un gruppo.

Un gruppo permanente resta come l'hai costruito. Mettere in standby uno dei suoi diffusori
lo toglie dal gruppo che suona senza toglierlo dal gruppo salvato: rientra alla prossima
riproduzione. E quando un gruppo permanente aspetta la sua prossima riproduzione, l'app lo
dice e chiede conferma prima di formarne un altro al suo posto.

Se nessun gruppo suona, è salvato un gruppo normale e tu spunti **Gruppo permanente**,
l'app chiede anche in questo caso: un gruppo permanente che l'agente tiene da parte dietro
di esso verrebbe sostituito.

**Coppia stereo**: due SoundTouch 10 suonano insieme in stereo, il diffusore selezionato a sinistra e l'altro a destra. La scheda compare solo su un SoundTouch 10 con l'agente STR, che deve girare anche sull'altro diffusore. Scegli il **Diffusore destro**, dai un nome se vuoi, poi **Crea la coppia**: entrambi i diffusori si accendono e la coppia viene verificata su ciascuno prima di essere annunciata, il che può richiedere un minuto. Un diffusore in un gruppo multiroom non può entrare in una coppia: sciogli prima il gruppo.

Quando il diffusore fa parte di una coppia, la scheda ne mostra il nome. **Rinomina** invia il nuovo nome a entrambi i diffusori (agente STR 1.16.0). **Sciogli la coppia**, dopo conferma, rende ogni diffusore indipendente. **Sciogli**, più in alto, scioglie solo il gruppo multiroom e lascia la coppia com'è.

---

## 8. La scheda Impostazioni

![Impostazioni del diffusore](../images/07-reglages-enceintes.jpg)

Le sezioni **Lingua** (con il tema), **Controllo dal telefono**, **Modalità schermo**, **Volume di avvio**, **Display del diffusore**, **Sveglie**, **Spotify e Deezer**, **Libreria – tasti** e **Backup** sono chiuse: tocca il titolo o la freccia a destra per aprirle o chiuderle. A ogni avvio dell'app sono di nuovo tutte chiuse.

**Diffusore selezionato**: nome, indirizzo e modello. È il diffusore che hai scelto — non
per forza quello che riceve i comandi. Quando segue un gruppo, una riga in ambra dice dove
vanno davvero i comandi, e perché.

**Rinomina il diffusore**: il nuovo nome del diffusore selezionato, quello che si vede qui, in Spotify e nelle altre app. «&» diventa «+», «<» e «>» vengono tolti: con questi caratteri il diffusore non riproduce più Spotify né la libreria musicale. Con l'agente STR, il nome passa da lui.

**Lingua**: italiano, francese, inglese, tedesco, olandese, spagnolo. La modifica è
immediata, senza riavvio, e viene ricordata.

**Tema**: Sistema, Chiaro o Scuro. «Sistema» segue l'impostazione di visualizzazione del
telefono, compreso il passaggio automatico della sera.

**Controllo dal telefono**: due caselle, spuntate all'inizio. **Tasti del volume**: con l'app aperta, i tasti del telefono regolano il diffusore. **Notifica di riproduzione**: lasciando l'app durante la riproduzione, la notifica prende il testimone, con i tasti del volume (vedi [Fuori dall'app](#fuori-dallapp-notifica-e-widget)). Il widget si aggiunge dalla schermata iniziale.

**Modalità schermo**: **Schermo nero dopo**: senza tocchi per 1-15 minuti (5 all'inizio), la modalità schermo diventa nera; un tocco la riaccende. **Manopola del volume grande per**: senza tocchi per 3-30 secondi (5 all'inizio), la manopola grande torna piccola e la croce che chiude sparisce. **Titoli e pulsanti in orizzontale**: a sinistra, al centro (all'inizio) o a destra della zona accanto alla copertina; in verticale tutto resta centrato. **Mostra l'ora** e **Mostra il nome del diffusore**: senza nessuno dei due, la copertina e i titoli occupano tutta l'altezza dello schermo. Vedi [Modalità schermo](#modalità-schermo).

**Volume di avvio**: il livello che il diffusore assume quando viene acceso e inizia a
suonare. Spunta la casella, scegli il livello, poi **Salva il volume di avvio**. Un volume
regolato durante l'ascolto non viene mai modificato. Da STR 1.11.0 il diffusore ricorda anche, per ogni stazione, di quanto alzi o abbassi il volume subito dopo averla avviata, e la riavvia lì la volta successiva (al massimo 8 passi, mai oltre il volume massimo, non in un gruppo). Il volume di avvio ha la precedenza: quando una riproduzione accende il diffusore si applica lui, e una sveglia mantiene il proprio volume.

**Display del diffusore**: su un diffusore sul cui display STR sa disegnare (SoundTouch
20, 30, Portable), le stesse impostazioni dell'app STR per computer: **Brano in corso**
(con **Artista**, **Titolo** o **Entrambi**), **Ora durante la riproduzione, in Bluetooth
e AUX**, **Avviso quando un tasto non può suonare**, **Notifiche (tasto salvato, tasto
vuoto)** e **Logo STR all'avvio**. Compaiono solo le righe che il diffusore sa fare, e un
diffusore senza display non mostra la scheda. Ogni casella si salva appena la tocchi.
**Saluta** mostra HELLO e il nome del diffusore sul suo display per qualche secondo: utile
per capire quale diffusore è quale.

Con l'agente STR 1.15.0, due pulsanti sotto **Brano in corso** scelgono quando compare il titolo: **Sempre**, oppure **10 s a ogni cambio** (il titolo compare per dieci secondi a ogni nuovo brano, poi lo schermo si spegne; con **Ora durante la riproduzione, in Bluetooth e AUX** spuntata, mostra invece l'ora).

**Sveglie**: quelle del diffusore selezionato — una sveglia suona solo sul diffusore su cui
è salvata, anche in un gruppo. Ogni sveglia riproduce un tasto (da 1 a 6, o da 1 a 6 premuto
due volte) all'ora e nei giorni che scegli (le scorciatoie **Lun → Ven**, **Weekend** e **Tutti i giorni** spuntano i giorni in un colpo; ogni casella resta modificabile). Imposti anche il suo volume (o mantieni quello
del diffusore), lo spegnimento automatico e la durata del posticipo. La scheda mostra la
prossima sveglia come la prevede il diffusore, e avvisa quando il suo orologio non è ancora
impostato. Se il fuso orario del diffusore è vuoto (UTC), quello del telefono viene salvato
con la prossima sveglia. Le sveglie modificate altrove — la pagina STR del telefono, l'app
per computer — non vengono sovrascritte: l'app salva solo ciò che hai cambiato. Richiede
l'agente STR. L'ora si imposta sul quadrante dell'orologio del telefono. Il cestino su una
riga elimina la sveglia, dopo conferma.

**Volume graduale** (agente STR 1.13.0 o successivo): con un volume scelto, la casella fa partire la sveglia piano; raggiunge il volume in un minuto. Cambiare il volume durante la salita la interrompe.

**Giorni senza sveglia** (nella scheda delle sveglie): in questi giorni nessuna sveglia di questo diffusore suona. Scegli una data, o un periodo **Dal** … **Al** …; in un periodo, togli la spunta ai giorni della settimana da escludere (per esempio, solo i mercoledì di luglio). Ogni data è mostrata con il suo giorno, e i giorni consecutivi formano una sola riga. **Festività del paese** aggiunge le festività nazionali dei prossimi dodici mesi per il paese scelto (di base quello del telefono): Belgio, Francia, Lussemburgo, Svizzera, Paesi Bassi, Germania, Austria, Spagna, Italia, Regno Unito (Inghilterra e Galles) o Stati Uniti. L'app le aggiorna a ogni apertura delle sveglie e toglie le date passate; una festività tolta dalla lista non torna. I giorni regionali non ci sono: aggiungili a mano. Il diffusore conserva al massimo 120 giorni (60 con un agente più vecchio).

**Tasto posticipa** (nella scheda delle sveglie): spunta il tasto del telecomando che
posticipa una sveglia che suona — **AUX**, **Pollice su** o **Pollice giù** — poi **Salva il
tasto posticipa**. Fuori da una sveglia, un tasto pollice non fa nulla e AUX passa come
sempre all'ingresso AUX. Un tasto pollice che ha già un'altra azione (timer, bassi…) lo
indica; spuntarlo la sostituisce, e l'app lo dice prima. Vengono scritte solo le caselle
che cambi: un'azione impostata altrove su un altro tasto resta. Un tasto con un gruppo
salvato viene rifiutato dal diffusore, che dice perché. Un pollice spuntato qui non aggiunge più brani Spotify ai Brani che ti piacciono.

**Spotify e Deezer**: **Apri** mostra una pagina per il diffusore che riceve i comandi.
Nell'app non serve accedere: l'account Spotify arriva sul diffusore quando lo scegli in
Spotify (la voce che termina con «(STR)»), e un nuovo accesso a Deezer non è possibile
senza il cloud Bose. La pagina dice quale account Spotify c'è sul diffusore (e se Spotify
lo rifiuta), apre Spotify, mostra lo stato di Deezer (**Verifica di nuovo**,
**Disconnetti** dopo conferma), riproduce un link Deezer — incollato, o condiviso dall'app
Deezer con **Condividi → SoundReborn Remote** — e salva su un tasto ciò che suona, playlist
Spotify o Deezer comprese. Deezer richiede STR 1.9.0 o successivo; in STR è ancora in beta. La pagina ricorda anche i tasti pollice del telecomando: mentre suona lo Spotify di STR, pollice su aggiunge il brano ai Brani che ti piacciono e pollice giù lo toglie. Nella scheda Deezer, **Vota su Deezer** apre l'idea di ST Reborn nella Community di Deezer, con i passi per votare e commentare: solo Deezer può riaprire i nuovi accessi.

Con STR 1.10.0 o successivo, la scheda **Deezer in casa** mostra ogni diffusore STR e il suo accesso Deezer: funziona, non c'è, Deezer lo rifiuta, o il diffusore non risponde; e se usa lo stesso account del diffusore della pagina. **Copia qui** invia l'accesso conservato da questo diffusore a un diffusore dello stesso account su cui Deezer non funziona; **Copia su tutti quelli che ne hanno bisogno** lo fa per tutti. Quando Deezer rifiuta l'accesso attuale e STR ne conserva uno precedente dello stesso account, **Usa l'accesso precedente** lo ripristina.

**Batteria** (SoundTouch Portable, agente STR 1.10.2 o successivo): la carica del diffusore scelto, la casella **Segnale acustico quando la batteria è scarica** (il diffusore emette un segnale al 20 % e al 10 %, solo da acceso), salvata appena la tocchi, e **Prova il segnale**, che mostra l'avviso ed emette subito il segnale.

**Libreria – tasti** (agente STR 1.17.0): un tasto con una cartella della libreria musicale o una playlist di solito riprende da dove si era fermato. Con **Inizia sempre dal primo brano**, ogni pressione riparte dall'inizio (da un brano a caso in riproduzione casuale). L'impostazione vale per il diffusore selezionato e si salva appena si tocca la casella.

**Ricerca**: la ricerca nella rete, e l'inserimento manuale per indirizzo IP. La scoperta
interroga prima mDNS e scandisce la sottorete solo se non trova nulla. La scansione è
limitata agli intervalli di indirizzi privati, quindi non raggiunge mai una rete mobile o
un tunnel VPN.

**Diffusori conosciuti**: l'elenco memorizzato. **Usa** passa a uno di essi, **✕** lo
dimentica. Un diffusore segnato **«Senza STR — pronto per l'installazione»** risponde bene
ma non ha l'agente; più in basso compare allora un riquadro esplicativo, con un
collegamento al sito del progetto STR.

Un diffusore il cui agente è precedente alla versione 1.8.0 fa comparire un riquadro
simile, **Agente STR troppo vecchio**, e la sua scheda nella scheda Riproduzione indica
«troppo vecchio».

**Agente STR: nuova versione**: al massimo una volta al giorno, all'apertura delle
Impostazioni, l'app legge su GitHub l'ultima versione dell'agente STR. Quando diffusori
conosciuti hanno un agente più vecchio, una scheda li nomina, con **Novità** e **Più tardi**
(la scheda torna con la versione successiva), e la loro scheda nella scheda Riproduzione
mostra "1.9.1 disponibile". L'agente si aggiorna con l'app STR sul computer. La casella
**Controlla automaticamente** della scheda **Aggiornamento** disattiva anche questo.

**Diagnostica**: *Interroga il diffusore attivo* riporta i dati del diffusore
**selezionato** — nome, modello, identificativo, versione del firmware, l'agente con la sua
porta e la sua versione lette in diretta su 17008 e 8888, lo stato delle notifiche,
l'intervallo dei bassi, l'elenco degli endpoint API riconosciuti, e ciò che ogni diffusore
conosciuto dichiara sulla zona attuale. Sono le informazioni da allegare a una
segnalazione. *Svuota la cache dei loghi* obbliga a scaricare di nuovo le immagini delle
stazioni.

**Riavvia il diffusore** (sotto *Interroga il diffusore attivo*, agente STR 1.15.0): dopo conferma, l'agente riavvia l'intero diffusore — circa un minuto senza suono — oppure, quando il diffusore non può riavviarsi senza rischi, solo l'agente, in pochi secondi. La domanda dice quale dei due. Rifiutato durante un aggiornamento dell'agente.

**Backup**: un solo file con tutto ciò che si può perdere. Prima ciò che vive solo nel
telefono — le preselezioni «Locale», i testi salvati del messaggio vocale e le impostazioni
dell'app (lingua, tema, **Controlla automaticamente**, volume dei messaggi, diffusori
conosciuti); un aggiornamento li conserva, una disinstallazione li cancella, compresa quella
che Android impone prima di installare un APK firmato con un'altra chiave. Poi ciò che
l'agente STR conserva per il diffusore selezionato — i tasti da 1 a 12 (un tasto Spotify con
la sua playlist), le sveglie, il volume di avvio e massimo, il tasto posticipa e le
impostazioni del display. La scheda indica il diffusore incluso; senza diffusore con
l'agente STR, viene salvata solo l'app.

Le atmosfere fanno parte delle impostazioni salvate; al ripristino si aggiungono quelle mancanti (al massimo otto).

**Salva in un file** crea il file e apre la condivisione (Drive, e-mail, File…).
**Ripristina da un file…** dice prima cosa farà e, dopo conferma: le preselezioni e i testi
del file che mancano vengono aggiunti, senza sostituire né eliminare nulla; le sue
impostazioni sostituiscono quelle dell'app e i suoi diffusori si aggiungono all'elenco; la
parte del diffusore va sul diffusore selezionato — il che serve anche a copiare un
diffusore su un altro. I tasti del file sostituiscono quelli del diffusore, gli altri
restano; le sue sveglie vengono sostituite; senza seconda fila sulla destinazione, i tasti
da 7 a 12 vengono saltati; volume massimo e display vengono scritti solo se il diffusore di
destinazione li gestisce. Il resoconto dice cosa è stato ripristinato e cosa il diffusore
ha rifiutato. Il gruppo permanente non viene salvato. Un tasto Spotify suona solo se il
diffusore è collegato allo stesso account Spotify. Anche i file delle versioni precedenti
(solo preferiti o solo diffusore) si ripristinano.

**Aggiornamento** (versione installata da GitHub): a ogni avvio l'app chiede a GitHub se è uscita una versione più recente; la casella **Controlla
automaticamente** lo disattiva. **Controlla ora** lo fa a richiesta. Se c'è, compare anche
un avviso nella scheda Riproduzione (**Novità**, **Più tardi**, **Installa**). **Più tardi** lo nasconde fino al prossimo avvio. **Installa**
scarica l'APK, verifica che abbia esattamente dimensione e impronta SHA-256 pubblicate su
GitHub, poi apre il programma di installazione di Android, dove confermi. La prima volta
Android chiede di consentire a SoundReborn Remote di installare app. Android rifiuta di
installare sopra un APK firmato con un'altra chiave: una versione di prova avviata da
Visual Studio non si aggiorna così.

**Sostieni SoundReborn Remote**: **Offri un caffè su Ko-fi** apre la pagina
[ko-fi.com/bnoitdev](https://ko-fi.com/bnoitdev) nel browser. La donazione si fa sul sito
di Ko-fi; in cambio non si sblocca nulla, l'app resta uguale per tutti. Questa scheda non
esiste nella versione Google Play.

**Informazioni**: il logo e la versione dell'app, lo sviluppatore (nome e indirizzo di
contatto, che si apre nella posta); toccando un logo lo si vede in grande, il ringraziamento al progetto STR con un
collegamento al suo sito, e le note legali. Il testo sul progetto STR si apre toccando il suo titolo. A destra dello sviluppatore, un codice QR apre su un altro dispositivo la pagina GitHub dell'ultima versione, per scaricarvi l'APK; un tocco lo mostra in grande. Non è presente nella versione Google Play.

---

## 9. Gesti

**Uno scorrimento orizzontale** passa alla scheda successiva o precedente: Riproduzione →
Preselezioni → Sorgenti → Gruppi → Impostazioni. Il gesto deve essere deciso; un
trascinamento lento non viene letto come un cambio di scheda.

Uno scorrimento che parte **su un cursore** viene preso dal cursore: è voluto, altrimenti
il volume diventerebbe impossibile da regolare. Inizia il gesto su una zona neutra.

**Pressione lunga sull'icona dell'app** (launcher di Android): **Tutto standby** mette in
standby ogni diffusore conosciuto con l'agente STR — un diffusore senza agente non viene
toccato, perché il suo unico comando di standby lo accenderebbe se fosse spento —, poi
vengono le prime due **atmosfere** e **Tasto 1** a **Tasto 3** (sul diffusore selezionato),
quattro scorciatoie in tutto; senza atmosfere, i tre tasti. L'app si apre sulla scheda
Riproduzione e dice cosa è stato fatto. Queste scorciatoie si possono mettere nella
schermata iniziale.

---

## 10. Cosa fare se…

**La ricerca non trova nessun diffusore.**
Verifica che il telefono sia sulla stessa rete Wi-Fi dei diffusori, non sulla rete ospiti
né sui dati mobili. Alcuni router isolano i dispositivi tra loro — l'impostazione si chiama
di solito *isolamento AP* o *modalità client*. Se conosci l'indirizzo IP, inseriscilo a
mano nelle Impostazioni.

**Il diffusore compare ma non risponde nulla.**
Probabilmente è in standby profondo. Riattivalo con il pulsante di accensione della scheda
Riproduzione, o premi un tasto fisico sul diffusore.

**Una preselezione non fa nulla.**
Un tasto vuoto non ha nulla da avviare. Verifica anche che il diffusore non sia spento.

**Non compare nessun logo delle stazioni.**
Svuota la cache dei loghi nella diagnostica. Se il problema resta per una stazione in
particolare, la causa è il suo server di immagini.

**Su un diffusore manca la versione dell'agente.**
O l'agente non è installato, o è troppo vecchio per pubblicare il suo numero di versione.
Avvia di nuovo la ricerca.

**Il gruppo non si forma.**
Entrambi i diffusori devono essere accesi e raggiungibili. Se uno dei due non ha l'agente
STR, il raggruppamento passa dal firmware, meno affidabile, che a volte rifiuta senza
messaggio.

**L'app è nella lingua sbagliata.**
Impostazioni → Lingua. La tua scelta prevale sulla lingua del telefono.

**Il pulsante Registra è disattivato.**
Il messaggio sotto il titolo ne dà il motivo: non suona nulla, la sorgente non è una radio
internet, oppure l'indirizzo del flusso di questa stazione è sconosciuto. Riavvia la
stazione da una preselezione o dall'elenco, poi riapri la scheda Sorgenti.

**Il diffusore non riproduce il messaggio vocale.**
Il messaggio sotto la scheda ne indica il motivo. Se il diffusore non è venuto a prenderlo,
probabilmente il Wi-Fi isola i dispositivi (rete ospiti). Una pressione troppo breve non
invia nulla: tieni il dito sul pulsante mentre parli. Il testo letto richiede che il
diffusore abbia accesso a internet. Se un messaggio non è partito, **Riprova**, accanto al motivo, lo rinvia così com'è,
senza registrarlo di nuovo.

**Le mie preselezioni «Locale» sono sparite dopo un aggiornamento.**
Un aggiornamento normale le conserva. Spariscono quando l'app è stata disinstallata —
Android lo impone per passare a una versione firmata con un'altra chiave, per esempio da una
versione di prova avviata da Visual Studio alla versione pubblicata. Esportale prima in
Impostazioni → **Backup**, poi importa il file.

---

## 11. Limiti noti

- **Nessuna regolazione degli acuti.** L'API del diffusore non ne offre.
- **L'app non installa l'agente STR.** Servono un accesso di sistema al diffusore e un
  riavvio; è il compito dello strumento STR per PC o Mac.
- **Versione dell'agente: 1.15.0 consigliata, almeno 1.8.0.** Sotto la 1.15.0, l'avviso nella scheda Riproduzione dice cosa manca.
- **Spotify si comanda da Spotify**, tramite Spotify Connect.
- **L'ascolto della libreria sul dispositivo** si ferma quando lasci la sua pagina: per ora niente ascolto a schermo spento, né comandi sulla schermata di blocco.
- **Solo Android.** Non esiste una versione iOS.
- **La seconda fila, il timer di spegnimento e «salva ciò che suona» richiedono un agente
  STR recente.** Con un agente più vecchio questi comandi non compaiono o vengono rifiutati.
- **Coppie stereo.** L'app non crea né scioglie una coppia stereo. Una coppia non può
  guidare un gruppo; con un agente STR 1.6.3 o successivo può unirsi a un gruppo avviato su
  un altro diffusore.
- **Registrazione: solo radio internet**, al massimo 5 minuti per registrazione, 10
  registrazioni conservate.
- **Copia dei tasti: agente STR 1.6.5 o successivo** sul diffusore di origine.
- **Mi piace e Non mi piace: agente STR 1.8.1 o successivo.** Il brano va nell'account
  Spotify con cui è collegato il diffusore.
- **Rinominare e cancellare i tasti: agente STR 1.8.0 o successivo; il brano di un tasto
  Spotify: 1.8.2 o successivo.**
- **Messaggio vocale su un intero gruppo: agente STR 1.15.0 o successivo.** Il testo
  letto passa dalla voce di Google: esce dalla tua rete, e il diffusore deve avere accesso a
  internet.
- **Preselezioni «Locale»: solo radio**, salvate in questo telefono.
- **Spotify: niente spostamenti nel brano.** La barra di avanzamento si legge, ma né
  l'agente STR né il firmware Bose permettono di andare avanti o indietro in un brano
  Spotify. Precedente e successivo restano sotto **Comandi**.
- **Riproduzione casuale e ripetizione: agente STR 1.10.0 o successivo**, e solo mentre suona lo Spotify di STR.
- **Festività: solo nazionali**, calcolate dall'app; i giorni di una regione, cantone o stato si aggiungono a mano.
- **Riproduzione casuale e ripetizione di una cartella:** solo mentre una cartella della libreria suona sul diffusore. **Spostarsi nel brano:** un brano della libreria, mentre suona.
- **Deezer in casa: agente STR 1.10.0 o successivo.**
- **Batteria del Portable: agente STR 1.10.2 o successivo.**
- **Coppia stereo: due SoundTouch 10, con l'agente STR su entrambi.** Rinominare una coppia richiede l'agente 1.16.0; **Inizia sempre dal primo brano**, l'agente 1.17.0.
- **File condivisi**: li serve il telefono stesso. Se Android ferma l'app (notifica di riproduzione disattivata, risparmio energetico aggressivo), la riproduzione si ferma durante il brano in corso.
- **Widget**: non si aggiorna da solo; ciò che cambia altrove (telecomando, altro telefono) compare solo alla lettura successiva.
- **Atmosfere: al massimo otto**, conservate in questo telefono (e nel backup); un altro telefono non le vede.
- **Link Spotify, una playlist Spotify in un'atmosfera o passata a un altro diffusore: agente STR 1.15.0 o successivo**, con un account Spotify Premium sul diffusore. Un singolo brano non si avvia così.
- **Riquadro delle impostazioni rapide**: solo riproduzione/pausa.

---

## 12. Note legali

SoundReborn Remote è un progetto personale, distribuito con licenza MIT.

**Non è prodotto né approvato da Bose Corporation.** «Bose» e «SoundTouch» sono marchi di
Bose Corporation, citati qui solo per indicare la compatibilità.

È **indipendente dal progetto STR**: non è realizzato, mantenuto né supportato da esso. I
problemi di questa app vanno segnalati
[sul suo repository](https://github.com/ben240374/SoundRebornRemote/issues), non al
progetto STR.

L'agente **STR (SoundTouch Reborn)** è opera di Jens Roggenfelder
([JRpersonal](https://github.com/JRpersonal/streborn)) — <https://st-reborn.de>. Senza di
esso, questa app non avrebbe nulla da comandare.

L'elenco delle stazioni è fornito da [radio-browser.info](https://www.radio-browser.info).

Il codice è stato scritto con Claude (Anthropic).

Per sostenere l'app: <https://ko-fi.com/bnoitdev>.
