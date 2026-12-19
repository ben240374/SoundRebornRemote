# SoundReborn Remote — Handbuch

Version 1.20.0 · Android 7 und neuer

> Sprachen: [Français](fr.md) · [English](en.md) · **Deutsch** · [Nederlands](nl.md) · [Español](es.md) · [Italiano](it.md)

---

## Inhalt

1. [Was vorher da sein muss](#1-was-vorher-da-sein-muss)
2. [Installation](#2-installation)
3. [Erster Start](#3-erster-start)
4. [Der Reiter Wiedergabe](#4-der-reiter-wiedergabe)
5. [Der Reiter Presets](#5-der-reiter-presets)
6. [Der Reiter Quellen](#6-der-reiter-quellen)
7. [Der Reiter Gruppen](#7-der-reiter-gruppen)
8. [Der Reiter Einstellungen](#8-der-reiter-einstellungen)
9. [Gesten](#9-gesten)
10. [Was tun, wenn…](#10-was-tun-wenn)
11. [Bekannte Grenzen](#11-bekannte-grenzen)
12. [Hinweise](#12-hinweise)

---

## 1. Was vorher da sein muss

SoundReborn Remote steuert **Bose-SoundTouch-Lautsprecher** von einem Android-Telefon
oder -Tablet aus. Alles läuft im lokalen Netz: kein Konto, kein Onlinedienst, keine Daten,
die das Haus verlassen.

Vier Voraussetzungen:

- **Telefon und Lautsprecher im selben WLAN.** Vorsicht bei Gastnetzen und Routern, die
  Geräte voneinander abschotten — dann wird nichts gefunden.
- **Der STR-Agent auf den Lautsprechern.** Er ersetzt das, was die Bose-Cloud bis zu
  ihrer Abschaltung am 6. Mai 2026 geleistet hat. Ohne ihn funktioniert die App zwar
  weiter, aber beschränkt auf das, was allein die Firmware bietet: Lautstärke, Bass,
  bereits gespeicherte Tasten. Sendersuche, Tastenbelegung und zuverlässige Gruppen
  laufen alle über den Agenten.
  Installiert wird er mit dem STR-Werkzeug für PC oder Mac — <https://st-reborn.de>.
  **Diese App installiert ihn nicht**; sie weist lediglich auf Lautsprecher hin, denen er
  fehlt.
- **Ein STR-Agent 1.8.0 oder neuer, um Gruppen zu ändern.** Bei einem älteren Agenten
  weist die App darauf hin und lässt die Gruppen unverändert; alles andere funktioniert.
- **Android 7 oder neuer.**

---

## 2. Installation

Die App wird nicht über den Play Store verteilt. Sie steht auf der *Releases*-Seite des
Projekts: <https://github.com/ben240374/SoundRebornRemote/releases>

1. Lade die `.apk` auf das Telefon.
2. Öffne sie. Android fragt nach der Erlaubnis, aus einer unbekannten Quelle zu
   installieren — erteile sie der App, die heruntergeladen hat, meist dem Browser.
3. Installieren, dann öffnen.

Danach meldet die App neue Versionen selbst und kann sie installieren (Tab Einstellungen,
**Aktualisierung**).

Beim ersten Start wird keine besondere Berechtigung verlangt: Die App greift weder auf
Kontakte noch auf Standort noch auf Speicher zu.

---

## 3. Erster Start

Die App startet in der Sprache des Telefons, sofern sie sie kennt — Französisch,
Englisch, Deutsch, Niederländisch, Spanisch, Italienisch — sonst auf Englisch. Ändern lässt sich das
jederzeit.

Beim Start zeigt eine kurze Eröffnungsseite das Logo, den Namen der App und „By BNoIT“ und macht dann den Tabs Platz; ein Tippen überspringt sie.

Beim ersten Start ist kein Lautsprecher bekannt. Gehe zu **Einstellungen** und dann auf
**Lokales Netzwerk durchsuchen**.

![Einstellungen](../images/06-reglages.jpg)

Die Suche läuft in zwei Stufen. Zuerst bittet sie die Geräte, sich zu melden (mDNS) — der
schnelle Weg, zwei bis drei Sekunden. Antwortet niemand, fragt sie alle 254 Adressen des
Subnetzes einzeln auf Port 8090 ab: einige Sekunden länger, funktioniert aber auch dort,
wo Multicast gefiltert wird.

Gefundene Lautsprecher erscheinen unter **BEKANNTE LAUTSPRECHER**. Tippe bei dem
gewünschten auf **Verwenden**. Er wird gemerkt: Beim nächsten Start verbindet sich die
App von selbst wieder.

Findet der Suchlauf nichts, du kennst aber die IP-Adresse des Lautsprechers, trage sie in
das vorgesehene Feld ein und tippe auf **Hinzufügen**.

---

## 4. Der Reiter Wiedergabe

Der Hauptbildschirm, den man öffnet, um schnell etwas zu tun.

![Wiedergabe](../images/01-lecture.jpg)

### Die Wahl des Lautsprechers

Oben je eine Karte pro bekanntem Lautsprecher, mit Modell und Version des STR-Agenten.
Die blau umrandete Karte ist der gesteuerte Lautsprecher; tippe auf eine andere Karte, um
zu wechseln, ohne den Umweg über die Einstellungen.

Unter dem kleinen Lautsprecher-Symbol jeder Karte zeigt ein Punkt den Zustand des Lautsprechers: **grün**, er ist eingeschaltet (spielt, ist pausiert oder wartet auf eine Quelle); **grau**, er ist im Standby; kein Punkt, er antwortet nicht. Jeder Lautsprecher wird etwa alle 30 Sekunden neu gelesen, der gesteuerte sofort. Die Verbindung zum Lautsprecher (direkt oder Abfrage) steht unter Einstellungen, **Diagnose**. Daneben zeigen Bögen das **WLAN** des Lautsprechers: vier bei sehr gutem Signal, drei gut, zwei ausreichend (orange), einer schwach (rot); eine **Netzwerkbuchse (RJ45)** heißt, dass er per Kabel verbunden ist. Nichts, wenn es nicht bekannt ist. Das Signal wird etwa alle fünf Minuten am Lautsprecher selbst gelesen.

Ein Lautsprecher, der zu einem Stereopaar gehört, zeigt auf seiner Karte den Namen des Paars. Geht die App in den Hintergrund (minimiert oder Bildschirm aus), fragt sie die Lautsprecher nicht mehr ab; zurück im Vordergrund liest sie sofort alles neu. Gibt es eine neuere Version des STR-Agenten, erscheint sie in Dunkelrot neben der Version („1.10.2 verfügbar“). Eine SoundTouch Portable zeigt außerdem ihren Ladestand („🔋 62 %“, „lädt“, „am Netz“ oder die Restzeit), in Rot bei 20 % oder weniger im Akkubetrieb (STR-Agent 1.10.2 oder neuer).

**STR-Agent im Rückstand.** Diese App-Version ist für den STR-Agenten 1.15.0 gemacht. Hat ein bekannter Lautsprecher einen älteren Agenten, nennt ihn ein bernsteinfarbenes Banner oben im Tab Wiedergabe mit seiner Version und sagt, was bei ihm nicht funktioniert. Gesperrt wird dadurch nichts: Zu neue Funktionen werden ausgeblendet oder mit einer Meldung abgelehnt (nur Gruppen und Tasten verlangen mindestens den Agenten 1.8.0). **So aktualisierst du** erklärt die Aktualisierung über die STR-App auf dem Computer und öffnet die Seite von ST Reborn; das Kreuz blendet das Banner aus, bis sich eine Version ändert. Eine Version, die die App nicht lesen konnte, zählt nicht.

### Gerade läuft

Cover, Titel und Quelle des Laufenden. Bei einem Radiosender dessen Logo und Name, bei
Spotify das Albumcover.

Kennt der Lautsprecher die Länge des Titels (der eigene Spotify-Eintrag des Lautsprechers,
ein Titel aus der Bibliothek), erscheint unter dem Titel ein Fortschrittsbalken mit
abgelaufener Zeit und Länge. Kein Balken bei einem Radiosender oder einer Spotify-Taste
von STR: Der Agent gibt die Länge seiner Titel noch nicht an.

Bei einem Stück aus der Musikbibliothek, das der Lautsprecher selbst abruft, hat die Leiste eine kleine Kugel: Schiebe sie, um im Stück vor- oder zurückzuspringen. Der STR-Agent erlaubt das nur während der Wiedergabe, nicht in der Pause; bei einem Radio oder Spotify bleibt die Leiste eine einfache Leiste.

Wenn Spotify läuft und der STR-Agent Version 1.8.1 oder neuer hat, erscheinen unter dem
Titel zwei Tasten: **Gefällt mir** fügt den laufenden Song zu den Lieblingssongs hinzu,
**Gefällt mir nicht** entfernt ihn, wie die Daumentasten der Fernbedienung. Der Song landet
im Spotify-Konto, mit dem der **Lautsprecher** angemeldet ist, nicht unbedingt in dem auf
deinem Telefon. Ein Lautsprecher mit Display zeigt „LIKED“ oder „REMOVED“.

Während einer Spotify-Taste (ein Preset, das eine Spotify-Playlist spielt) kennt der
Lautsprecher nur den Namen der Playlist. Mit dem STR-Agenten 1.8.2 oder neuer zeigt die App
stattdessen den Titel, den Interpreten und das Cover, mit „Spotify · Playlist“ als Quelle;
der Titel wird etwa alle fünf Sekunden neu gelesen. Mit STR 1.11.0 oder neuer zeigt auch eine Playlist oder ein Album, das in der Spotify-App gestartet wurde, seinen Namen statt „Spotify“.

Bei einem Internetradio zeigt die App außerdem den Titel, den der Sender ansagt, so wie
das Display des Lautsprechers: den Titel groß, den Interpreten darunter und „Sender ·
Internetradio“ als Quelle. Ein Sender, der nichts schickt oder nur seinen eigenen Namen,
behält die übliche Anzeige; ein Text ohne Interpret (eine Sendung, Werbung) wird so
gezeigt, wie er ist. Der Titel wird etwa alle fünf Sekunden neu gelesen.

**♪ Welcher Song war das?** unten in der Karte öffnet die Liste der Titel, die die Sender angekündigt haben, während die App (oder ihre Wiedergabe-Benachrichtigung) den Lautsprecher verfolgte, der neueste zuerst, mit Uhrzeit und Sender. Nur Titel mit Interpret werden behalten: eine Sendung oder Werbung kommt nicht hinein, und ein Titel, den der Sender innerhalb einer Dreiviertelstunde wiederholt, wird einmal notiert. Ein Tippen auf einen Titel bietet **In Spotify suchen** (die App, wenn installiert, sonst die Website), Deezer oder YouTube, **„Interpret – Titel“ kopieren** oder **Aus der Liste entfernen**; **Liste leeren** löscht alles. Die Liste bleibt auf dem Telefon (höchstens 200 Titel), und die App schickt nichts an diese Dienste.

Wenn nichts angekündigt wird (ein stummer Sender, der AUX-Eingang, Bluetooth), öffnet **Mit Shazam erkennen** die Shazam-App, die den Lautsprecher über das Mikrofon des Telefons hört; ohne Shazam öffnet sich seine Seite im Play Store.

### Bildschirmmodus

Die Schaltfläche **Bildschirmmodus** oben in der Karte **Gerade eben** zeigt im Vollbild und ohne die Android-Leisten, was der Lautsprecher spielt: für ein Handy oder Tablet, das auf einem Möbel steht. Zu sehen sind die Uhrzeit und der Name des Lautsprechers (beides lässt sich ausblenden), das Cover oder Senderlogo und daneben (Querformat) oder darunter (Hochformat) der Titel, der Interpret, die Quelle und der Fortschritt des Stücks, wenn die Quelle ihn liefert. Im Querformat stehen Titel und Tasten mittig im Bereich neben dem Cover, oder je nach Einstellung links oder rechts.

Unter den Titeln:

- ein kleiner **Lautstärkeregler**. Ein Tippen vergrößert ihn: Finger auf den Ring legen und drehen, im Uhrzeigersinn wird es lauter; ein kurzes Tippen in die Mitte schaltet stumm oder wieder laut. Nach einigen Sekunden ohne Berührung (anfangs 5, einstellbar) wird er wieder klein, oder sofort mit einem Tippen daneben. In einer Gruppe regelt er die ganze Gruppe;
- **zurück**, **Wiedergabe/Pause** und **weiter**. Bei Spotify, Deezer, der Musikbibliothek oder Bluetooth wechseln zurück und weiter den Titel. Sonst (Radio, nichts in Wiedergabe) starten sie das vorherige oder nächste belegte Preset, von 1 bis 12 (1 bis 6 ohne zweite Reihe), im Kreis. Für einen bestimmten Sender schließt du den Bildschirmmodus und gehst über die Presets.

Ein Tippen auf den Bildschirm, abseits der Tasten, zeigt oben rechts ein Kreuz, das den Bildschirmmodus schließt; es verschwindet nach derselben Zeit wie der Regler von selbst. Die Zurück-Taste von Android schließt ebenfalls. Der Bildschirm bleibt an, solange der Modus offen ist. Ohne Berührung während der unter **Einstellungen → Bildschirmmodus** gewählten Zeit (1 bis 15 Minuten, anfangs 5) wird er schwarz; ein Tippen weckt ihn wieder, ohne etwas zu starten. Ein Wischen vom Bildschirmrand zeigt die Android-Leisten kurz an.

### Steuerung

Vier Tasten: Stopp, zurück, Wiedergabe/Pause, vor. Je nach Quelle bleiben manche ohne
Wirkung — ein Livestream lässt sich nicht zurückspulen.

Der grüne Balken **Standby** schaltet den Lautsprecher aus; ist er aus, heißt er
**Einschalten**.

Unter dem Balken schickt **Sleeptimer** den Lautsprecher nach 15 bis 120 Minuten in den
Standby. Solange er läuft, zeigt der Link die Restzeit; tippe darauf, um die Dauer zu
ändern oder abzubrechen. In einer Gruppe fragt die App, ob die ganze Gruppe oder nur der
ausgewählte Lautsprecher ausgehen soll. Der Timer lebt im STR-Agenten des Lautsprechers:
Er läuft weiter, wenn du die App schließt, ein Neustart des Lautsprechers bricht ihn aber
ab. Der Link erscheint nur, wenn der Agent den Timer kennt. Mit dem STR-Agenten 1.11.1 oder neuer wird die Musik in den letzten zwei Minuten langsam leiser, statt abrupt zu enden.

Wenn das Spotify von STR spielt (STR-Agent 1.10.0 oder neuer), kommen zwei Tasten hinzu: **Zufallswiedergabe** schaltet sie für die Playlist ein oder aus, **Wiederholen** wechselt von keiner Wiederholung zur ganzen Playlist, dann zum einzelnen Titel und wieder zu keiner. Eine eingeschaltete Taste ist farbig; für den einzelnen Titel ändert sich das Wiederholen-Symbol.

Während ein Ordner der Musikbibliothek auf dem Lautsprecher spielt (gestartet über die Seite **Musikbibliothek**, eine Karte „Zuletzt gehört“ oder eine Taste mit einem Ordner), erscheinen dieselben zwei Tasten: **Zufallswiedergabe** mischt den Ordner, **Wiederholen** wechselt von keiner Wiederholung zum ganzen Ordner, dann zum einzelnen Stück und wieder zu keiner. Der STR-Agent behält diese Einstellung für die nächsten Ordner, Tasten eingeschlossen. Nichts bei einem Radio, Spotify (seine eigenen Tasten oben) oder Bluetooth.

**Auf einen anderen Lautsprecher wechseln** unter dem Sleep-Timer lässt das Gespielte auf einem anderen Lautsprecher weiterlaufen: Wähle ihn in der Liste, er übernimmt den Sender oder den Bibliotheksordner, dann geht der erste Lautsprecher in Standby, und die App steuert den neuen. Die Schaltfläche erscheint nur, wenn ein anderer Lautsprecher den STR-Agenten hat. Das geht für einen Radiosender und für die Musikbibliothek (ein Ordner oder ein einzelner Titel); nicht für Bluetooth oder den AUX-Eingang und nicht für einen Lautsprecher, der eine Gruppe führt (löse die Gruppe zuerst auf). Ein Sender startet live neu, ein Ordner beginnt wieder von vorn. Eine Spotify-Playlist, ein Album oder ein Interpret wechselt ebenfalls, wenn der Ziellautsprecher den STR-Agenten 1.15.0 hat: Er übernimmt die Playlist mit seinem eigenen Spotify-Konto; schafft sein Spotify-Modul das nicht, spielt der erste Lautsprecher weiter, und die App sagt, warum.

### Lautstärke

Stumm, Angleichen, Minus, Regler, Plus. Der Prozentwert steht rechts. In einer Gruppe merkt sich Stumm die Lautstärke jedes Lautsprechers der Gruppe, den Hauptlautsprecher eingeschlossen, und setzt sie dann auf 0; ein zweites Tippen gibt jedem seine vorige Lautstärke zurück (auch wenn die App inzwischen geschlossen war; eine inzwischen erhöhte Lautstärke bleibt). Ein Lautsprecher, der nicht gefolgt ist, wird genannt. Ein einzelner Lautsprecher behält seine eigene Stummschaltung.

Bei einem Stereopaar heißt der Regler „Lautstärke des Stereopaars“, gefolgt vom Namen des Paars, und regelt beide Lautsprecher zusammen; Zeilen **Pro Lautsprecher** gibt es dann nicht.

Gehört der Lautsprecher zu einer Gruppe, wird dieser Regler zur **Lautstärke der ganzen
Gruppe**: Er verschiebt alle Lautsprecher um denselben Betrag und erhält damit das
Verhältnis, das du eingestellt hast. Küche auf 60, Wohnzimmer auf 30 — die Gruppe um 10
angehoben ergibt 70 und 40, nicht 70 und 35.

Die Taste **=** zwischen Stumm und Minus macht das Gegenteil: Sie setzt *alle*
Lautsprecher der Gruppe auf den angezeigten Wert. Gruppe auf 25, alle auf 25. Sie
erscheint nur, solange eine Gruppe aktiv ist — allein gibt es nichts anzugleichen.

Unter dem Regler führt **Pro Lautsprecher** jedes Mitglied der Gruppe mit eigenem Regler
und eigenen Tasten − und + auf, sodass du die Küche leiser stellen kannst, ohne das
Wohnzimmer anzurühren. Ein ausgeschalteter Lautsprecher wird blass dargestellt und
reagiert nicht: Ein Befehl an ihn ließe die App nur vergeblich warten.

**Lautstärketasten des Telefons**: Bei offener App regeln sie den gesteuerten Lautsprecher in Zweierschritten. Das Telefon behält seine Tasten, wenn es selbst Ton abspielt (Vorhören eines Senders, Aufnahme), während eines Anrufs oder wenn der Lautsprecher im Standby ist. Die Einstellung steht unter **Einstellungen → Steuerung vom Telefon**.

Mit dem STR-Agenten 1.15.0 läuft die Stummschaltung einer Gruppe über den Agenten, in einer einzigen Anfrage: Jeder Lautsprecher schaltet sich selbst stumm oder wieder laut. Ein Lautsprecher, der nicht gefolgt ist, wird auf die gewohnte Weise behandelt (Lautstärke auf 0, dann wieder der vorherige Wert).

### Bass und Presets

![Bass und Presets](../images/02-lecture-graves.jpg)

Der Bass reicht je nach Modell von -10 bis +10. **Eine Höhenregelung gibt es nicht**: Die
API des Lautsprechers bietet keine — das ist kein Versäumnis der App.

Die sechs Presets stehen hier noch einmal, um einen Reiterwechsel zu sparen. Die grün
umrandete Kachel ist die laufende.

Wenn der STR-Agent die zweite Reihe unterstützt, erscheinen über den Kacheln zwei
Schaltflächen, **Einmal** und **Zweimal**: Die zweite zeigt die sechs Sender, die der
Lautsprecher startet, wenn eine Taste zweimal gedrückt wird. Die Wahl gilt für beide
Reiter. Jede Kachel trägt oben den Namen ihrer Taste („Taste 1“ bis „Taste 6“, in beiden Reihen),
und die Schaltfläche **Zweimal** zeigt eine kleine Zahl: wie viele Tasten der zweiten Reihe
einen Sender tragen.

Rechts neben den Schaltflächen ersetzt **Lokal** die Kacheln durch deine lokalen
Presets, die auf dem Telefon bleiben (siehe Reiter Presets); **Einmal** bringt die Tasten
des Lautsprechers zurück. Die Schaltflächen zeigen ein Bild statt
eines Wortes: ein erhobener Finger für **Einmal**, zwei Finger für **Zweimal**, ein Telefon
für **Lokal**, ein Stern für **★ STR**. Langes Drücken zeigt ihren Namen.

Auch die Schaltfläche **Einmal** zeigt eine kleine Zahl: wie viele Tasten der ersten
Reihe einen Sender tragen.

**Laufendes auf eine Taste legen**, unter den Kacheln, speichert das, was der
Lautsprecher gerade spielt — Sender, Album oder Titel aus der Bibliothek — auf der Taste
deiner Wahl. Eine Spotify- oder Deezer-Playlist oder ein Album lässt sich ebenfalls speichern
(Spotify-Tasten brauchen Spotify Premium); AUX und Bluetooth lassen sich so nicht speichern.

### Szenen

Unter den Presets ruft die Karte **Szenen** mit einem Tippen eine Hörsituation ab: welche Lautsprecher spielen, was sie spielen und wie laut. Zum Beispiel „Küche morgens“: die Küche allein, Bel RTL, Lautstärke 25; „Abend“: Wohnzimmer und Küche gruppiert, eine Playlist, 20 und 15, die anderen Lautsprecher in Standby, aus in 60 Minuten.

- **＋ Neue Szene** bietet **Was gerade läuft** — die Lautsprecher der aktuellen Gruppe, das Gespielte und die Lautstärken werden übernommen, du gibst nur noch einen Namen — oder **Selbst zusammenstellen**.
- Im Editor: Name und Farbe; die Lautsprecher zum Ankreuzen, einer davon der **Haupt**-Lautsprecher (er spielt, die anderen folgen ihm als Gruppe); **Lautstärke jedes Lautsprechers einstellen**, mit einem Regler pro Lautsprecher (ohne dieses Kästchen bleiben die Lautstärken, wie sie sind); was spielt — eine **Taste** des Hauptlautsprechers, ein **Sender** aus „Lokal“ oder „★ STR“, eine **Spotify**-Playlist, ein Album oder ein Interpret (Link einfügen) oder **Nichts ändern**; schließlich **Andere Lautsprecher in Standby** und ein **Sleep-Timer**. **Testen** startet die Szene, ohne sie zu behalten, **Speichern** behält sie.
- Ein Tippen auf eine Kachel startet die Szene: Der Hauptlautsprecher verlässt die Gruppe, der er folgte, startet, die Gruppe bildet sich um ihn (oder löst sich auf, wenn er allein ist), jeder Lautsprecher nimmt seine Lautstärke, dann gehen die anderen in Standby und der Sleep-Timer startet. Ein Balken zeigt den Fortschritt; die Kachel bekommt für einige Sekunden einen grünen Rahmen, und der Hauptlautsprecher wird der, den die App steuert. Ein Lautsprecher, der nicht gefunden wird oder nicht gefolgt ist, wird genannt.
- **Bearbeiten**: Ein Tippen auf eine Kachel öffnet den Editor, das Kreuz löscht die Szene nach Bestätigung; **Fertig** kehrt zu den Kacheln zurück.

Höchstens acht Szenen, auf dem Telefon und in der Sicherung gespeichert. Die ersten zwei erscheinen auch in den Verknüpfungen des App-Symbols (siehe [Gesten](#9-gesten)). Die Gruppe einer Szene ist eine gewöhnliche Gruppe: Eine gespeicherte dauerhafte Gruppe bleibt gespeichert. Eine Gruppe, ein Sender, Spotify, der Sleep-Timer oder die Tasten 7 bis 12 brauchen den STR-Agenten auf dem Hauptlautsprecher; Spotify braucht den Agenten 1.15.0 und ein Spotify-Premium-Konto auf dem Lautsprecher.

### Sprachnachricht

Die Karte **Sprachnachricht** lässt den Lautsprecher sprechen und danach fortsetzen, was
er gespielt hat.

- **Deine Stimme**: halte die runde Mikrofontaste gedrückt, während du sprichst, und lass
  sie zum Senden los (höchstens 1 Minute). Während der Aufnahme wird die Taste rot. Das
  Telefon behält die Nachricht, bis der Lautsprecher sie abholt, und löscht sie dann.
- **Ein Text**: tippe ihn unter der Taste ein, dann **Vorlesen**. Der Lautsprecher liest ihn
  mit der Google-Stimme in der Sprache der App; er braucht Internetzugang, und der Text
  läuft über Google.
- **Behalten** legt den getippten Text in die Liste der gespeicherten Texte (höchstens
  zehn). Tippe auf einen gespeicherten Text, um ihn vorlesen zu lassen; **✎** bearbeitet
  ihn, **✕** löscht ihn nach Bestätigung.

Eine kurze Vibration zeigt an, dass das Mikrofon läuft: Sprich ab dann. Die App fügt vor
und nach deiner Nachricht etwas Stille ein, damit der Lautsprecher, der seinen Verstärker
verzögert öffnet, den Anfang nicht verschluckt. Ein Text hat höchstens 200 Zeichen.

Der Regler **Lautstärke der Durchsagen** stellt die Lautstärke der Nachricht ein, Stimme
und Text: ganz links behält der Lautsprecher seine Lautstärke; sonst wechselt er für die
Nachricht auf diese Lautstärke und kehrt danach zur vorherigen zurück. Das Mikrofon des
Telefons lässt sich nicht einstellen: Für eine lautere Nachricht schiebe diesen Regler hoch.

Die Nachricht geht an den Lautsprecher, der die Befehle erhält. In einer Gruppe, mit dem STR-Agenten 1.15.0 auf diesem Lautsprecher, lässt das Kästchen **In der ganzen Gruppe** (anfangs angekreuzt) sie auf jedem Lautsprecher der Gruppe laufen, der danach weiterspielt, was er gespielt hat; ohne Haken spricht nur der Lautsprecher, der die Befehle erhält. Beim ersten Mal fragt Android nach dem Zugriff auf das Mikrofon. Die Karte erscheint nur mit dem STR-Agenten.

Mit STR-Agent 1.10.0 oder neuer sagt die Bestätigung eines Textes auch, wie viele Sekunden die Nachricht dauert.

### Gruppieren mit

Ein Plättchen je Lautsprecher, außer dem, der die Befehle erhält. Tippe darauf, um den
Lautsprecher der Gruppe hinzuzufügen; ein Haken und ein grüner Rand erscheinen. Noch
einmal tippen nimmt ihn wieder heraus.

Das Gruppieren dauert einige Sekunden: Währenddessen zeigt der Block *Gruppierung mit … läuft…*, danach das Ergebnis — oder den Fehler, in Rot.

**Der Master wird ermittelt, nicht angenommen.** In einer Gruppe gibt ein Lautsprecher
wieder, die anderen folgen ihm. Wählst du einen folgenden Lautsprecher, sagt die App es
— *Gruppiert mit …*, in Bernstein — und schickt Transport, Presets und
Lautstärke an den Master, denn er ist es, der wiedergibt. Einen Lautsprecher zu wählen
unterbricht also nie, was gerade läuft. Standby und Sleeptimer sind die Ausnahme: Sie
wirken auf den ausgewählten Lautsprecher.

Auf einem folgenden Lautsprecher ist das angehakte Plättchen dieser Lautsprecher selbst:
Tippen verlässt die Gruppe. Erweitert wird die Gruppe vom Master aus, denn er stellt sie
zusammen.

**Einen Lautsprecher auszuschalten nimmt ihn zuerst aus der Gruppe** und löst die Gruppe
auf, wenn es der letzte war. Beim Wiedereinschalten steht er allein da, gibt wieder, was
er wiederzugeben hat, und kann erneut gruppiert werden.

Der Link **Aktualisieren** unten liest alles neu: laufender Titel, Cover, Lautstärke,
Zustand der Gruppe. Er liest auch die Version des STR-Agenten jedes Lautsprechers neu: Nach einem Update vom Computer aus zeigen die Karten oben die neue Version.

Spielt der Lautsprecher, den du hinzufügst, etwas anderes oder ist er pausiert, sagt die
App das vor dem Gruppieren: „Salon spielt Radio Contact. Beim Hinzufügen zur Gruppe endet
das, und Bel RTL läuft.“ Nichts ändert sich, bis du **Hinzufügen** tippst. Ein Lautsprecher
im Standby, oder einer, der schon dasselbe spielt, wird ohne Rückfrage hinzugefügt.

---

### Außerhalb der App: Benachrichtigung und Widget

**Wiedergabe-Benachrichtigung.** Wenn du die App verlässt, während der Lautsprecher spielt, zeigt eine Benachrichtigung das Gespielte mit Cover, **Zurück**, **Wiedergabe/Pause**, **Weiter** und einem Kreuz zum Schließen, in der Benachrichtigungsleiste und auf dem Sperrbildschirm. Solange sie da ist, regeln die Lautstärketasten des Telefons den Lautsprecher, auch bei ausgeschaltetem Bildschirm, und der Lautstärkeregler von Android zeigt die des Lautsprechers. Sie liest etwa alle acht Sekunden neu und verschwindet von selbst, wenn der Lautsprecher in Standby geht, länger als drei Minuten pausiert, nicht mehr antwortet oder wenn du in die App zurückkehrst. Ein Tippen auf die Benachrichtigung öffnet die App wieder. Titel, die der Sender in dieser Zeit ankündigt, kommen in **Welcher Song war das?**.

**Widget.** Startbildschirm lange drücken → **Widgets** → **SoundReborn Remote**. Es zeigt den gesteuerten Lautsprecher, was er spielt, sein Cover, seine Tasten 1 bis 6 mit Namen, Lautstärke − und + sowie Wiedergabe/Pause. Es funktioniert, ohne die App zu öffnen; ein Tippen auf den Titel öffnet sie. Es fragt den Lautsprecher nicht von selbst ab: Es wird aktualisiert, wenn die App oder die Benachrichtigung den Lautsprecher liest, und nach jedem Tippen.

Beides wird unter **Einstellungen → Steuerung vom Telefon** eingestellt.

**Kachel der Schnelleinstellungen.** Wische zweimal vom oberen Bildschirmrand nach unten, tippe auf den Stift (**Bearbeiten**) und lege die Kachel **SoundReborn** ins Feld. Sie trägt den Namen des gesteuerten Lautsprechers und darunter, was er spielt; während der Wiedergabe leuchtet sie. Ein Tippen schaltet Wiedergabe/Pause, ohne die App zu öffnen (im Standby schaltet es den Lautsprecher ein); ohne gewählten Lautsprecher öffnet es die App. Beim Öffnen des Felds liest sie den Lautsprecher neu, außer die App hat das gerade getan.

### Zum Lautsprecher teilen

In einer Datei- oder Musik-App spielt **Teilen → SoundReborn Remote** eine oder mehrere Audiodateien des Telefons auf dem Lautsprecher ab, über WLAN, ohne Bluetooth. Das Telefon stellt die Dateien bereit, und der STR-Agent gibt sie dem Lautsprecher wie Titel der Musikbibliothek: Titel, Interpret und Cover kommen aus den Tags der Datei. Mehrere Dateien bilden eine Warteschlange, in der **Zurück** und **Weiter** funktionieren (mit einem älteren Agenten ohne Warteschlange spielt nur die erste Datei). Bei mehreren Lautsprechern mit STR fragt die App, welcher spielen soll. Ein neues Teilen ersetzt das vorige.

Das Telefon muss im selben WLAN wie der Lautsprecher bleiben, und die App muss während des Hörens am Leben bleiben: Das übernimmt die Wiedergabe-Benachrichtigung, wenn du sie verlässt.

Die Adresse eines Streams (Radio, Podcast), als Link geteilt, spielt genauso, wie ein Sender. Ein Spotify-Link — Playlist, Album oder Interpret, aus der Spotify-App geteilt (**Teilen → SoundReborn Remote**) — startet direkt auf dem gesteuerten Lautsprecher, mit dem Spotify-Konto, das dort schon angemeldet ist (STR-Agent 1.15.0, Spotify Premium); ein einzelner Titel lässt sich so nicht starten. Ein Deezer-Link geht wie bisher zur Seite **Spotify & Deezer**.

## 5. Der Reiter Presets

![Presets](../images/03-preselections.jpg)

### Die sechs Tasten

Dieselben wie die physischen Tasten am Lautsprecher. Jede Kachel zeigt Senderlogo und
Bitrate. Tippen startet die Wiedergabe; der grüne Rahmen markiert die laufende.

Logos werden heruntergeladen und danach lokal behalten. Fehlt eines, veröffentlicht der
Sender kein brauchbares Bild, oder sein Server antwortet nicht.

### Einmal, zweimal

Mit einem aktuellen STR-Agenten (ab v1.6) trägt jede Taste des Lautsprechers zwei
Sender: Ein Druck startet den ersten, zwei schnelle Drücke den zweiten. Die
Schaltflächen **Einmal** und **Zweimal** wählen die angezeigte Reihe; die Kacheln
behalten ihre Tastennummer, ① bis ⑥.

Die zweite Reihe existiert nur im Agenten: Auf einem Lautsprecher ohne Agent oder mit
einem älteren erscheinen die Schaltflächen nicht.

Eine Taste, die nur in der zweiten Reihe einen Sender hat, erscheint unter **Einmal**
leer: Ein einfacher Druck am Lautsprecher startet dann den Sender der zweiten Reihe
(STR-Agent 1.6.3 und neuer).

**Auf dem Telefon anhören**: In diesem Tab hat jede Kachel mit einem Radiosender, unter **Einmal** wie unter **Zweimal**, einen kleinen Lautsprecher, ebenso jede Zeile von **Lokal** und **★ STR**. Er spielt den Sender auf dem Telefon ab, um ihn vor dem Start auf dem Lautsprecher zu hören, und wird beim Hören zu **■**. Eine Leiste unter den Tasten sagt, was läuft, mit **■ Stopp** und **Auf … abspielen**. Immer nur ein Hören auf einmal; es endet, wenn man die Reihe oder den Tab wechselt. Eine Spotify-Taste oder ein Sender ohne Adresse, die das Telefon abspielen kann, hat keinen Lautsprecher. Scheitert der Player des Telefons, versucht es die App selbst erneut, bis zu dreimal; ab dem zweiten Versuch öffnet sie den Stream selbst und gibt ihn spielbereit an den Player weiter (hilfreich bei manchen AAC-Sendern). Spielt der Sender dann immer noch nicht, erscheint die Meldung in dieser Leiste, klein darunter die Ursache; sie verschwindet, sobald ein Hören beginnt.

### Lokale Presets

Die Schaltfläche **Lokal** rechts zeigt Presets, die auf dem Telefon bleiben, zusätzlich zu
den Tasten des Lautsprechers und in beliebiger Zahl (höchstens 100). Tippe auf eine Zeile,
um den Sender auf dem gewählten Lautsprecher zu starten; **✎** benennt ihn um, **✕**
entfernt ihn nach Bestätigung. Die Zeile des laufenden Senders ist grün.

**✎** bietet auch **Adresse ändern** an, um die Streamadresse eines Senders zu korrigieren: Sie muss mit http oder https beginnen und darf nicht schon die Adresse eines anderen Senders der Liste sein.

Um die Reihenfolge zu ändern, drücke lange auf einen Sender und ziehe ihn auf einen
anderen: Er nimmt dessen Platz ein. Beim Ziehen zeigt eine blaue Linie, wo er landet. **Liste ordnen** (unter der Liste, ab zwei Sendern) ersetzt **✎** und **✕** durch **▲**
und **▼**: Jedes Tippen schiebt den Sender um eine Stelle nach oben oder unten. **Fertig**
beendet das Ordnen. Die Reihenfolge bleibt auf dem Telefon und in der Sicherung.

Zum Hinzufügen:

- **Laufenden Sender hinzufügen** behält den Sender, den der Lautsprecher gerade spielt,
  mit der ursprünglichen Adresse des Streams und seinem Logo;
- **Adresse hinzufügen** fragt nach der http- oder https-Adresse des Streams, dann nach
  einem Namen;
- in der Suche einen Sender antippen, dann **Zu Lokal hinzufügen**.

Diese Presets bleiben auf diesem Telefon: Die Tasten des Lautsprechers kennen sie nicht,
und ein anderes Telefon sieht sie nicht. Eine Spotify-Playlist lässt sich dort nicht
ablegen: Der STR-Agent startet eine Playlist nur von einer seiner Tasten. Um sie bei einer Neuinstallation zu behalten, exportiere sie im Reiter Einstellungen (**Sicherung**).

### Eine Taste umbenennen und löschen

Jede Kachel trägt oben den Namen ihrer Taste. Bei einer Taste, die der STR-Agent gespeichert
hat, stehen daneben zwei kleine Schaltflächen: **✎** benennt die Taste um, **✕** löscht sie
nach Rückfrage. Umbenennen ändert nur den angezeigten Namen: Sender, Bild und die Playlist
einer Spotify-Taste bleiben. Ein Name hat höchstens 64 Zeichen. Die Schaltfläche **Zweimal**
zeigt, wie viele Tasten der zweiten Reihe einen Sender tragen.

Eine Taste, die nur die Firmware des Lautsprechers kennt, und eine leere Taste haben diese
Schaltflächen nicht: Der Agent hätte nichts umzubenennen oder zu löschen.

### Tasten ordnen

Mit dem STR-Agenten 1.8.0 oder neuer ändert sich die Reihenfolge der Tasten direkt im Raster: eine Taste lange drücken, dann auf eine andere ziehen, und die beiden tauschen. Beim Ziehen bekommt die Zieltaste einen blauen Rahmen und zeigt „Bel RTL hierher“, und die Ausgangstaste zeigt, was sie im Tausch erhält (oder „Leere Taste“). **Tasten ordnen** unter dem Raster fügt ◀ und ▶ hinzu, um eine Taste um einen Platz zu verschieben. Bel RTL auf 1 und Classic 21 auf 2: ▶ auf Bel RTL, und Classic 21 rückt auf 1. Eine Taste kann auch auf eine leere Taste gehen. Die Tasten 1 bis 6 und 7 bis 12 (zweimal gedrückt) werden jeweils in ihrer Reihe geordnet; wechsle von **Einmal** zu **Zweimal**, um die andere zu ordnen. Jede Verschiebung wird sofort gesendet: Die Taste behält Namen, Logo, Spotify-Konto oder Ordner, und die Tasten des Lautsprechers folgen. Während des Ordnens startet ein Tippen die Taste nicht; **Fertig** kehrt zum gewohnten Raster zurück. Eine Taste, die nur der Lautsprecher kennt (vor STR gespeichert, ohne Namen im Agenten), bleibt an ihrem Platz: Speichere sie neu, um sie zu ordnen.

Die Tasten werden alle 20 Sekunden von selbst neu gelesen, solange der Reiter Presets oder Wiedergabe zu sehen ist: Eine Taste, die auf einem anderen Telefon verschoben, umbenannt oder gespeichert wurde, erscheint hier, ohne dass du etwas tun musst. Während eines Ziehens oder einer Änderung wird nichts gelesen, ebenso wenig, wenn die App im Hintergrund ist.

### Tasten auf einen anderen Lautsprecher kopieren

Die Karte **Tasten kopieren** kopiert alle Tasten des gewählten Lautsprechers auf einen
anderen STR-Lautsprecher oder auf alle. Tippe auf **Kopieren nach…**, wähle das Ziel und
bestätige. Jede hier belegte Taste ersetzt die des Ziels; die übrigen Tasten des Ziels
bleiben. Beide Reihen gehen an ein Ziel, das zwei hat. Gehört eine Spotify-Taste zur
Kopie, wird das Spotify-Konto dieses Lautsprechers an das Ziel übertragen: Die Rückfrage
weist darauf hin. Das Ergebnis erscheint pro Lautsprecher.

Das Kopieren braucht den STR-Agenten 1.6.5 oder neuer auf dem gewählten Lautsprecher.

### STR-Favoriten

Mit einem neuen STR-Agenten zeigt die Schaltfläche **★ STR**, rechts neben **Lokal**
(Reiter Wiedergabe und Presets), anstelle der Tasten die mit Stern markierten Sender der
STR-App am Computer. Sie sind auf allen STR-Lautsprechern dieselben: ein hier
hinzugefügter oder entfernter Favorit wird es einige Sekunden später auch auf den anderen
Lautsprechern und am Computer. **Einmal** oder **Zweimal** holt die Tasten zurück.

- Antippen spielt den Favoriten auf dem ausgewählten Lautsprecher.
- **⋯** bietet **Auf eine Taste legen…**, **Zu Lokal hinzufügen** und **Aus STR-Favoriten
  entfernen** (nach Bestätigung).
- **★ Laufendes hinzufügen** übernimmt das Radio, das der Lautsprecher spielt; in der Suche
  bietet **⋯ Tasten, Local…** **★ Zu STR-Favoriten**.
- Ein Pandora-Sender wird angezeigt, startet aber über die STR-App.
- **Liste ordnen** (ab zwei Favoriten) oder langes Drücken auf einen Favoriten und Ziehen auf einen anderen ändert die Reihenfolge, wie bei **Lokal**. Die Reihenfolge geht an den Lautsprecher, der sie an die anderen STR-Lautsprecher und die App am Computer weitergibt.
- Die Plakette auf der Schaltfläche **★ STR** zeigt die Zahl der Favoriten.

### Einen Sender finden

Das Suchfeld fragt **radio-browser.info** ab, ein offenes, von Freiwilligen gepflegtes
Verzeichnis. Die Suche folgt der der STR-Desktop-App:

- **Land** (alle in alphabetischer Reihenfolge, Überseegebiete eingeschlossen:
  Martinique, Réunion, Guadeloupe…) und **Sprache** grenzen die Suche ein; **Sortieren** ordnet nach Beliebtheit
  (Stimmen), Aufrufen, Trend, Name oder Bitrate. Eine Änderung startet die letzte Suche
  neu.
- Die **Genre-Chips** (Alle, Pop, Rock, Hits, Jazz, 80er…) filtern nach Genre; die ersten
  beiden hängen vom Land ab (Schlager und Deutschrap für Deutschland). **Mehr Genres**
  fügt die häufigsten Genres des Verzeichnisses hinzu. Ohne Eingabe durchstöbert ein Chip
  das Verzeichnis, wie die Top-Liste.
- **Top-Liste** zeigt die Sender mit den meisten Stimmen, mit diesen Filtern.
- Eine Suche aus mehreren Wörtern sucht diese Wörter auch in den Genres („rock belge“) und
  findet einen Namen mit anderer Zeichensetzung („Mi Soul“ findet „Mi-Soul“).
- Eine ins Feld eingefügte Stream-Adresse (http://… oder https://…) findet den Sender des
  Verzeichnisses, der sie sendet; eine unbekannte erscheint als **Eingefügte Adresse**,
  die du wie jeden anderen Sender abspielen oder ablegen kannst.
- **Mehr anzeigen** unter den Ergebnissen hängt die nächste Seite an.

**Nur erreichbare** (standardmäßig gesetzt) blendet die Sender aus, die das Verzeichnis bei
der letzten Prüfung nicht erreicht hat. Ein gerade eingetragener, noch nicht geprüfter
Sender bleibt sichtbar. Findet ein Name nur als nicht erreichbar gemeldete Sender, werden
sie trotzdem gezeigt, mit einem Hinweis: Das Verzeichnis prüft vom Ausland aus, und ein
Sender, der nur im eigenen Land sendet, wirkt dort tot, spielt bei dir aber einwandfrei.

**Nur Bose-kompatible** (standardmäßig gesetzt, so lassen) filtert die Formate heraus, die
SoundTouch-Lautsprecher nicht decodieren (Ogg, Opus, FLAC) und die zu Stille ohne
Fehlermeldung führen würden. **Bitrate** blendet Sender unter einer gewählten Bitrate aus;
Sender ohne bekannte Bitrate bleiben. Beide Filter wirken auf die erhaltene Liste, ohne
neue Suche, und die Zahl der ausgeblendeten Sender steht unter der Ergebnisüberschrift.

**Fehlt ein Sender?** Der Link unter den Ergebnissen öffnet radio-browser.info, wo jeder
ihn eintragen kann: Dann findest du ihn hier, und alle anderen auch.

Tippe auf ein Ergebnis: Die Zeile öffnet sich und bietet drei eindeutige Möglichkeiten.

- **📱 ▶ Auf diesem Telefon anhören** (oder **diesem Tablet**): Der Sender spielt auf dem
  Gerät, damit du ihn hörst, bevor er auf den Lautsprecher geht. Der Knopf wird zu
  **📱 ■ Stoppen**; eine Leiste über den Ergebnissen zeigt, was spielt, mit **■ Stoppen**
  und **🔊 Auf … abspielen**. Immer nur ein Sender; das Anhören endet beim Verlassen des
  Tabs oder der App und wenn der Sender auf den Lautsprecher geht. Ohne WLAN nutzt es
  mobile Daten (etwa 1 MB pro Minute bei 128 kbit/s). Ein Sender, der auf dem Gerät
  nicht spielt, kann auf dem Lautsprecher trotzdem laufen: Der STR-Agent wandelt Formate
  um, die der Android-Player nicht liest.
- **🔊 Auf Küche abspielen**: mit dem vollen Namen des gewählten Lautsprechers; der Sender
  startet dort, ohne etwas zu speichern.
- **⋯ Tasten, Local…** öffnet ein Auswahlblatt mit **Auf Küche abspielen**, **★ Zu STR-Favoriten** (neuer Agent), **Zu Local
  hinzufügen**, dann **① Dieser Taste zuweisen**, wenn die Taste frei ist, oder
  **① Bel RTL ersetzen**, wenn sie belegt ist — der Name des bereits gespeicherten Senders
  wird angezeigt, damit du keinen überschreibst, an dem dir lag.

**Das Zuweisen setzt den STR-Agenten voraus.** Ohne ihn ist nur sofortiges Anhören
möglich; gespeichert wird dann durch Gedrückthalten der Taste am Lautsprecher selbst oder
über die STR-Desktop-App.

Mit der zweiten Reihe bietet das Menü zwölf Tasten an: **①** bis **⑥**, dann **①×2**
bis **⑥×2**. Ein Sender liegt immer nur auf einer Taste: Ist er schon woanders
gespeichert, lehnt der Agent ab, und die App nennt die Taste, auf der er liegt.

---

## 6. Der Reiter Quellen

![Quellen](../images/04-sources.jpg)

**Bluetooth**, **AUX** und **Standby** oben: drei direkte Verknüpfungen.

**Bluetooth** (auf einem Lautsprecher mit Bluetooth): **Gerät koppeln** versetzt den Lautsprecher in den Kopplungsmodus; wähle ihn dann in den Bluetooth-Einstellungen von Handy, Tablet oder Computer. Sobald das Gerät gekoppelt ist, schaltet der Lautsprecher von selbst auf Bluetooth. **Geräte vergessen** löscht nach einer Rückfrage alle gekoppelten Geräte: Jedes muss danach neu gekoppelt werden.

**Spotify** wird nicht aus dieser App gesteuert. Öffne Spotify auf dem Telefon und wähle
den Lautsprecher in der Geräteauswahl (Spotify Connect): Er erscheint dort, sobald der
STR-Agent läuft.

**Quellen des Lautsprechers** listet auf, was der Lautsprecher meldet, mit Zustand:
`READY` heißt verfügbar, `UNAVAILABLE`, dass die Quelle zwar existiert, aber nicht nutzbar
ist — typischerweise ein Streamingdienst, dessen Konto seit der Cloud-Abschaltung nicht
mehr erreichbar ist.

**Einen Stream abspielen** nimmt die Adresse eines direkten Audiostreams entgegen — eine
`.mp3` oder eine `.m3u8` — und startet ihn auf dem Lautsprecher. Nützlich für ein
Webradio, das im Verzeichnis fehlt. Dafür ist der STR-Agent nötig.

**Musikbibliothek** (STR-Agent nötig) öffnet die Musik deiner Server im Netzwerk — ein Synology-NAS, eine FRITZ!Box, Plex… — und des USB-Sticks im Lautsprecher. Der Agent findet sie und liest ihre Ordner: Die Liste zeigt die auf dem Lautsprecher aktivierten Server. **Server hinzufügen** zeigt die, die der Lautsprecher im Netzwerk sieht: **Aktivieren** macht einen davon zur Musikquelle dieses Lautsprechers, und er lässt sich sofort durchsuchen; die Wiedergabe auf dem Lautsprecher kann beim ersten Mal einige Minuten dauern. Ist kein Server aktiviert, erscheint diese Liste von selbst. Tippe auf einen Server, dann auf einen Ordner; **Nach oben** oder die Zurück-Taste von Android geht eine Ebene zurück, **Mehr anzeigen** liest Ordner mit mehr als 200 Einträgen.

Bei jedem Titel spielt das **Lautsprecher**-Symbol ihn auf dem Lautsprecher, der **Kopfhörer** auf diesem Handy oder Tablet, direkt vom Server gelesen: Du musst im selben WLAN sein. **Ordner auf dem Lautsprecher abspielen** startet den ganzen Ordner in Titelreihenfolge oder die Alben eines Künstlerordners; **Weiter** springt zum nächsten Titel. Um das Gespielte auf einer Taste zu behalten: Tab Wiedergabe, **Laufendes auf eine Taste legen**. In einem Ordner mit mehreren Titeln spielt das Lautsprecher-Symbol diesen Titel und danach den Rest des Ordners: Weiter, Zurück, Zufall und Wiederholen funktionieren (für die angezeigten Titel).

Während der Wiedergabe auf dem Gerät zeigt eine Leiste unten auf der Seite den Titel, seinen Fortschritt und die Tasten Zurück, Pause, Weiter und Stopp; am Ende eines Titels folgt der nächste aus dem Ordner. Schiebe die kleine Kugel auf der Leiste, um im Stück vor- oder zurückzuspringen. Die Wiedergabe endet, wenn du die Seite verlässt. Der Lautsprecher spielt keine FLAC- oder WAV-Dateien über 48 kHz: Die App sagt es, und sie lassen sich auf dem Gerät hören. Ein ausgeschalteter Server wird gemeldet.

**Aufnehmen** speichert einen Ausschnitt des Internetradios, das der Lautsprecher
spielt, auf dem Telefon – zum erneuten Anhören oder zum Versenden (WhatsApp, E-Mail…).
Tippe auf **Aufnehmen**: Die Aufnahme endet, wenn du **Stoppen** tippst, oder von selbst
nach 5 Minuten. Sie läuft bei ausgeschaltetem Bildschirm weiter: Eine Benachrichtigung
„Aufnahme läuft“ zeigt den Zähler und eine Taste **Stoppen**. Bei der ersten Aufnahme fragt
Android 13 und neuer, ob Benachrichtigungen erlaubt sind; lehnst du ab, wird trotzdem
aufgenommen, nur ohne Benachrichtigung.

Aufgenommen werden nur Internetradios, deren Stream erreichbar ist: STR-Speicherplätze,
im Verzeichnis gefundene Sender, von Hand gestartete Streams. Spotify, Deezer, Bluetooth
und AUX laufen nicht über das Telefon und lassen sich nicht aufnehmen, HLS-Streams
(`.m3u8`) ebenfalls nicht. Das Telefon öffnet den Stream des Senders parallel zum
Lautsprecher: Die Wiedergabe wird nicht gestört, aber die Aufnahme verbraucht Daten, etwa
1 MB pro Minute.

Die Liste behält die letzten 10 Aufnahmen mit Sender, Datum und Dauer. ▶ spielt sie auf dem
Telefon ab, ⤴ öffnet das Teilen-Menü von Android, der Papierkorb löscht nach Rückfrage. Bei
10 Aufnahmen verweigert die App eine neue: Lösche zuerst die, die du nicht mehr brauchst.
Die Aufnahmen bleiben in der App und verschwinden, wenn du sie deinstallierst. Die Liste bleibt verfügbar, auch wenn kein Lautsprecher antwortet: Nur das Aufnehmen ist dann nicht möglich.

Während eine Aufnahme läuft, erscheinen darunter ein Schieberegler und ein Zähler:
„01:23 / 04:50“, Position und Dauer. Zieh den Regler, um dich in der Aufnahme zu bewegen.

**Zuletzt gehört** zeigt den vom Agenten geführten Verlauf: Tippe auf eine Zeile, um
erneut zu starten. Eine Spotify-Playlist, ein Album oder ein Interpret aus der Liste startet ebenfalls neu, mit dem STR-Agenten 1.15.0 auf dem Lautsprecher.

Ein Album oder Ordner aus der Bibliothek wird vollständig erneut abgespielt, nicht nur
der erste Titel. Ist der Medienserver ausgeschaltet, sagt die App das, statt eine
Wiedergabe anzukündigen, die nie startet.

---

## 7. Der Reiter Gruppen

![Gruppen](../images/05-groupes.jpg)

**Master-Lautsprecher** nennt den, der tatsächlich wiedergibt — von den Lautsprechern
selbst gelesen, nicht als der angenommen, den du ausgewählt hast.

**Zu gruppierende Lautsprecher**: Hake die an, die folgen sollen, dann **Gruppieren**.
**Auflösen** löst die ganze Gruppe auf.

Ein Lautsprecher gehört immer nur zu einer Gruppe, und der Master stellt sie zusammen.
Folgt der ausgewählte Lautsprecher einem anderen, ist **Gruppieren** ausgegraut und eine
Meldung verweist auf den Master.

Die Option **Dauerhafte Gruppe** bittet den Agenten, die Gruppe bei der nächsten
Wiedergabe neu zu bilden, statt sie zerfallen zu lassen, wenn die Musik endet. Die App
liest dieses Kennzeichen jetzt zurück, bevor sie eine bestehende Gruppe erweitert, und
gibt es unverändert weiter: Einen Lautsprecher hinzuzufügen macht aus einer dauerhaften
Gruppe keine gewöhnliche mehr.

**Gruppenlautstärke** wirkt auf alle Lautsprecher zugleich und verschiebt die Werte,
ohne die Abstände anzutasten. Küche auf 60, Wohnzimmer auf 30 — die Gruppe um 10
angehoben ergibt 70 und 40, nicht 70 und 35. Unter dem Regler hat jeder Lautsprecher der
Gruppe seinen eigenen. **Auf die ganze Gruppe anwenden** setzt alle auf denselben Wert,
genau wie die Taste **=** im Reiter Wiedergabe. Dieser Block erscheint nur, wenn eine Gruppe besteht.

Eine permanente Gruppe bleibt so, wie du sie zusammengestellt hast. Einen ihrer
Lautsprecher in den Standby zu schicken nimmt ihn aus der laufenden Gruppe, ohne ihn aus
der gespeicherten Gruppe zu entfernen: Bei der nächsten Wiedergabe ist er wieder dabei.
Und wartet eine permanente Gruppe auf ihre nächste Wiedergabe, weist die App darauf hin
und fragt nach, bevor sie an ihrer Stelle eine andere bildet.

Spielt keine Gruppe, ist eine normale Gruppe gespeichert und du setzt das Häkchen bei
**Dauerhafte Gruppe**, fragt die App ebenfalls nach: Eine dauerhafte Gruppe, die der Agent
dahinter zurückhält, würde ersetzt.

**Stereopaar**: Zwei SoundTouch 10 spielen zusammen in Stereo, der ausgewählte Lautsprecher links, der andere rechts. Die Karte erscheint nur auf einem SoundTouch 10 mit STR-Agent, der auch auf dem anderen Lautsprecher laufen muss. Wähle den **Rechten Lautsprecher**, gib bei Bedarf einen Namen ein, dann **Paar erstellen**: Beide Lautsprecher schalten sich ein, und das Paar wird auf jedem geprüft, bevor es gemeldet wird; das kann eine Minute dauern. Ein Lautsprecher in einer Multiroom-Gruppe kann kein Paar bilden: Löse zuerst die Gruppe auf.

Gehört der Lautsprecher zu einem Paar, zeigt die Karte dessen Namen. **Umbenennen** schickt den neuen Namen an beide Lautsprecher (STR-Agent 1.16.0). **Paar auflösen** macht nach einer Rückfrage jeden Lautsprecher wieder unabhängig. **Auflösen** weiter oben löst nur die Multiroom-Gruppe auf und lässt das Paar bestehen.

---

## 8. Der Reiter Einstellungen

![Lautsprecher-Einstellungen](../images/07-reglages-enceintes.jpg)

Die Abschnitte **Sprache** (mit dem Thema), **Steuerung vom Telefon**, **Bildschirmmodus**, **Startlautstärke**, **Lautsprecher-Display**, **Wecker**, **Spotify & Deezer**, **Bibliothek – Tasten** und **Sicherung** sind eingeklappt: Ein Tippen auf den Titel oder den Pfeil rechts klappt sie auf oder zu. Bei jedem Start der App sind alle wieder eingeklappt.

**Ausgewählter Lautsprecher**: Name, Adresse und Modell. Das ist der Lautsprecher, den
du gewählt hast — nicht zwingend der, der die Befehle erhält. Folgt er einer Gruppe,
sagt eine bernsteinfarbene Zeile, wohin die Befehle tatsächlich gehen und warum.

**Lautsprecher umbenennen**: der neue Name des ausgewählten Lautsprechers, der hier, in Spotify und in anderen Apps erscheint. „&“ wird zu „+“, „<“ und „>“ werden entfernt: Mit diesen Zeichen spielt der Lautsprecher weder Spotify noch die Musikbibliothek. Mit STR-Agent läuft der Name über ihn.

**Sprache**: Deutsch, Französisch, Englisch, Niederländisch, Spanisch, Italienisch. Die Umstellung
gilt sofort, ohne Neustart, und wird gemerkt.

**Thema**: System, Hell oder Dunkel. „System" folgt der Anzeigeeinstellung des Telefons,
einschließlich der automatischen Umschaltung am Abend.

**Steuerung vom Telefon**: zwei Kästchen, anfangs angehakt. **Lautstärketasten**: Bei offener App regeln die Tasten des Telefons den Lautsprecher. **Wiedergabe-Benachrichtigung**: Wenn du die App während der Wiedergabe verlässt, übernimmt die Benachrichtigung, mit den Lautstärketasten (siehe [Außerhalb der App](#außerhalb-der-app-benachrichtigung-und-widget)). Das Widget wird vom Startbildschirm aus hinzugefügt.

**Bildschirmmodus**: **Bildschirm schwarz nach**: ohne Berührung während 1 bis 15 Minuten (anfangs 5) wird der Bildschirmmodus schwarz; ein Tippen weckt ihn wieder. **Großer Lautstärkeregler bleibt**: ohne Berührung während 3 bis 30 Sekunden (anfangs 5) wird der große Regler wieder klein und das Kreuz zum Schließen verschwindet. **Titel und Tasten im Querformat**: links, in der Mitte (anfangs) oder rechts im Bereich neben dem Cover; im Hochformat bleibt alles mittig. **Uhrzeit anzeigen** und **Namen des Lautsprechers anzeigen**: ohne beides nutzen Cover und Titel die ganze Bildschirmhöhe. Siehe [Bildschirmmodus](#bildschirmmodus).

**Startlautstärke**: die Lautstärke, die der Lautsprecher beim Einschalten annimmt, sobald
er spielt. Häkchen setzen, Lautstärke wählen, dann **Startlautstärke speichern**. Eine
während des Hörens eingestellte Lautstärke wird nie geändert. Seit STR 1.11.0 merkt sich der Lautsprecher außerdem für jeden Sender, wie weit du die Lautstärke kurz nach dem Start hoch- oder runterdrehst, und startet ihn beim nächsten Mal dort (höchstens 8 Stufen, nie über die Maximallautstärke, nicht in einer Gruppe). Die Startlautstärke hat Vorrang: Wenn eine Wiedergabe den Lautsprecher einschaltet, gilt sie, und ein Wecker behält seine eigene Lautstärke.

**Lautsprecher-Display**: auf einem Lautsprecher, auf dessen Display STR zeichnen kann
(SoundTouch 20, 30, Portable), dieselben Einstellungen wie in der STR-Desktop-App:
**Aktueller Titel** (mit **Interpret**, **Titel** oder **Beides**), **Uhrzeit bei
Wiedergabe, Bluetooth und AUX**, **Hinweise, wenn eine Taste nicht spielen kann**,
**Meldungen (Taste gespeichert, Taste leer)** und **STR-Logo beim Start**. Nur die Zeilen,
die der Lautsprecher kann, erscheinen; ein Lautsprecher ohne Display zeigt keine Karte.
Jedes Kästchen wird gespeichert, sobald du es antippst. **Hallo sagen** zeigt HELLO und den
Namen des Lautsprechers für ein paar Sekunden auf seinem Display: praktisch, um die
Lautsprecher auseinanderzuhalten.

Mit dem STR-Agenten 1.15.0 wählen zwei Chips unter **Aktueller Titel**, wann der Titel erscheint: **Immer** oder **10 s bei jedem Wechsel** (der Titel erscheint bei jedem neuen Stück zehn Sekunden lang, danach geht das Display aus; ist **Uhrzeit bei Wiedergabe, Bluetooth und AUX** angehakt, zeigt es stattdessen die Uhrzeit).

**Wecker**: die des ausgewählten Lautsprechers — ein Wecker klingelt nur auf dem
Lautsprecher, auf dem er gespeichert ist, auch in einer Gruppe. Jeder Wecker spielt eine
Taste (1 bis 6, oder 1 bis 6 zweimal gedrückt) zur gewählten Zeit an den gewählten Tagen (die Kurzwahlen **Mo → Fr**, **Wochenende** und **Täglich** setzen die Tage auf einmal; jedes Kästchen bleibt einzeln änderbar).
Dazu stellst du seine Lautstärke ein (oder behältst die des Lautsprechers), das
automatische Ausschalten und die Schlummerdauer. Die Karte zeigt den nächsten Wecker so,
wie ihn der Lautsprecher plant, und warnt, wenn seine Uhr noch nicht gestellt ist. Ist die
Zeitzone des Lautsprechers leer (UTC), wird die des Telefons mit dem nächsten Wecker
gespeichert. Anderswo geänderte Wecker — STR-Telefonseite, Desktop-App — werden nicht
überschrieben: Die App speichert nur, was du geändert hast. Erfordert den STR-Agenten. Die Uhrzeit wird auf dem Ziffernblatt des Telefons eingestellt. Der Papierkorb einer Zeile löscht den Wecker nach Bestätigung.

**Langsam lauter** (STR-Agent 1.13.0 oder neuer): Mit gewählter Lautstärke lässt das Kästchen den Wecker leise beginnen; er erreicht seine Lautstärke in einer Minute. Wer die Lautstärke währenddessen ändert, beendet das Lauterwerden.

**Tage ohne Wecker** (in der Wecker-Karte): An diesen Tagen klingelt kein Wecker dieses Lautsprechers. Wähle ein Datum oder einen Zeitraum **Vom** … **Bis** …; bei einem Zeitraum entfernst du die Häkchen der Wochentage, die nicht zählen sollen (zum Beispiel nur die Mittwoche im Juli). Jedes Datum wird mit seinem Wochentag angezeigt, aufeinanderfolgende Tage bilden eine Zeile. **Feiertage des Landes** fügt die landesweiten Feiertage der nächsten zwölf Monate für das gewählte Land hinzu (standardmäßig das des Telefons): Belgien, Frankreich, Luxemburg, Schweiz, Niederlande, Deutschland, Österreich, Spanien, Italien, Vereinigtes Königreich (England und Wales) oder Vereinigte Staaten. Die App hält sie bei jedem Öffnen der Wecker aktuell und entfernt vergangene Tage; ein aus der Liste entfernter Feiertag kommt nicht zurück. Regionale Feiertage sind nicht dabei: Füge sie von Hand hinzu. Der Lautsprecher speichert höchstens 120 Tage (60 bei einem älteren Agenten).

**Schlummertaste** (in der Weckerkarte): hake die Taste der Fernbedienung an, die einen
klingelnden Wecker schlummern lässt — **AUX**, **Daumen hoch** oder **Daumen runter** —,
dann **Schlummertaste speichern**. Außerhalb eines Weckers tut eine Daumentaste nichts, und
AUX schaltet wie gewohnt auf den AUX-Eingang. Eine Daumentaste mit einer anderen Aktion
(Einschlaftimer, Bass…) zeigt diese an; das Anhaken ersetzt sie, und die App sagt es
vorher. Nur geänderte Kästchen werden geschrieben: eine anderswo gesetzte Aktion auf einer
anderen Taste bleibt. Eine Taste mit gespeicherter Gruppe lehnt der Lautsprecher ab und
nennt den Grund. Ein hier angehakter Daumen fügt keine Spotify-Songs mehr zu deinen Lieblingssongs hinzu.

**Spotify & Deezer**: **Öffnen** zeigt eine Seite für den Lautsprecher, der die Befehle
erhält. In der App gibt es keine Anmeldung: Das Spotify-Konto kommt auf den Lautsprecher,
wenn du ihn in Spotify auswählst (der Eintrag mit „(STR)“ am Ende), und eine neue
Deezer-Anmeldung ist ohne die Bose-Cloud nicht möglich. Die Seite zeigt, welches
Spotify-Konto auf dem Lautsprecher ist (und ob Spotify es sperrt), öffnet Spotify, zeigt
den Deezer-Zustand (**Neu prüfen**, **Trennen** nach Rückfrage), spielt einen Deezer-Link
ab — eingefügt oder aus der Deezer-App mit **Teilen → SoundReborn Remote** geteilt — und
legt Laufendes auf eine Taste, Spotify- und Deezer-Playlists eingeschlossen. Deezer
braucht STR 1.9.0 oder neuer; bei STR ist es noch Beta. Die Seite nennt auch die Daumentasten der Fernbedienung: Während das Spotify von STR spielt, fügt Daumen hoch den Song zu deinen Lieblingssongs hinzu, Daumen runter entfernt ihn. In der Deezer-Karte öffnet **Bei Deezer abstimmen** die ST-Reborn-Idee in der Deezer-Community, mit den Schritten zum Abstimmen und Kommentieren: Nur Deezer kann neue Anmeldungen wieder ermöglichen.

Mit STR 1.10.0 oder neuer zeigt die Karte **Deezer im Haus** jeden STR-Lautsprecher und seine Deezer-Anmeldung: Sie funktioniert, fehlt, wird von Deezer abgelehnt, oder der Lautsprecher antwortet nicht; und ob er dasselbe Konto wie der Lautsprecher der Seite nutzt. **Hierher kopieren** schickt die Anmeldung, die dieser Lautsprecher aufbewahrt, an einen Lautsprecher desselben Kontos, auf dem Deezer nicht funktioniert; **Auf alle kopieren, die sie brauchen** tut das für alle. Lehnt Deezer die aktuelle Anmeldung ab und bewahrt STR eine ältere desselben Kontos auf, spielt **Ältere Anmeldung verwenden** sie zurück.

**Akku** (SoundTouch Portable, STR-Agent 1.10.2 oder neuer): der Ladestand des gewählten Lautsprechers, das Kästchen **Signalton bei schwachem Akku** (der Lautsprecher piept bei 20 % und bei 10 %, nur eingeschaltet), gespeichert, sobald du es antippst, und **Signalton testen**, das die Warnung zeigt und sofort piept.

**Bibliothek – Tasten** (STR-Agent 1.17.0): Eine Taste, auf der ein Ordner der Musikbibliothek oder eine Playlist liegt, macht normalerweise dort weiter, wo sie aufgehört hat. Mit **Immer beim ersten Titel beginnen** beginnt jeder Druck von vorn (bei Zufallswiedergabe mit einem zufälligen Titel). Die Einstellung gilt für den ausgewählten Lautsprecher und wird gespeichert, sobald man das Kästchen antippt.

**Suche**: der Netzwerk-Scan und die manuelle Eingabe einer IP-Adresse. Die Suche fragt
zuerst mDNS und durchsucht das Subnetz nur, wenn dabei nichts gefunden wird. Der
Durchlauf ist auf private Adressbereiche beschränkt und erreicht damit nie ein Mobilnetz
oder einen VPN-Tunnel.

**Bekannte Lautsprecher**: die gemerkte Liste. **Verwenden** wechselt zu einem, **✕**
vergisst ihn. Ein Lautsprecher mit dem Hinweis **„Kein STR — bereit zur Installation"**
antwortet einwandfrei, hat aber keinen Agenten; weiter unten erscheint dann ein
erklärender Block mit einem Link zur Seite des STR-Projekts.

Ein Lautsprecher, dessen Agent älter als Version 1.8.0 ist, zeigt einen ähnlichen Block,
**STR-Agent zu alt**, und seine Karte im Tab Wiedergabe trägt den Hinweis „zu alt".

**STR-Agent: neue Version**: höchstens einmal am Tag, beim Öffnen der Einstellungen, liest
die App auf GitHub die neueste Version des STR-Agenten. Haben bekannte Lautsprecher einen
älteren Agenten, nennt eine Karte sie, mit **Neuigkeiten** und **Später** (die Karte kommt
mit der nächsten Version wieder), und ihre Karte im Tab Wiedergabe zeigt „1.9.1
verfügbar“. Der Agent wird mit der STR-App am Computer aktualisiert. Das Kästchen
**Automatisch prüfen** der Karte **Aktualisierung** schaltet auch dies ab.

**Diagnose**: *Lautsprecher abfragen* betrifft den **ausgewählten** Lautsprecher — Name,
Modell, Geräte-ID, Firmware-Version, den Agenten mit Port und live auf 17008 und 8888
gelesener Version, den Zustand der Benachrichtigungen, den Bassbereich, die Liste der
erkannten API-Endpunkte und das, was jeder bekannte Lautsprecher über die aktuelle Zone
sagt. Das sind die Angaben, die in eine Fehlermeldung gehören. *Logo-Cache leeren*
erzwingt das erneute Laden der Senderbilder.

**Lautsprecher neu starten** (unter *Lautsprecher abfragen*, STR-Agent 1.15.0): Nach Bestätigung startet der Agent den ganzen Lautsprecher neu — etwa eine Minute ohne Ton — oder, wenn der Lautsprecher nicht gefahrlos neu starten kann, nur sich selbst, in wenigen Sekunden. Die Frage sagt, was geschieht. Während einer Aktualisierung des Agenten abgelehnt.

**Sicherung**: eine einzige Datei mit allem, was verloren gehen kann. Zuerst, was nur auf
dem Telefon lebt — die lokalen Presets, die gespeicherten Texte der Sprachnachricht und die
App-Einstellungen (Sprache, Design, **Automatisch prüfen**, Nachrichtenlautstärke, bekannte
Lautsprecher); ein Update behält sie, eine Deinstallation löscht sie, auch die, die Android
vor der Installation eines mit einem anderen Schlüssel signierten APK verlangt. Dann, was
der STR-Agent für den ausgewählten Lautsprecher bewahrt — die Tasten 1 bis 12 (eine
Spotify-Taste mit ihrer Playlist), die Wecker, Start- und Höchstlautstärke, die
Schlummertaste und die Display-Einstellungen. Die Karte nennt den enthaltenen Lautsprecher;
ohne Lautsprecher mit STR-Agent wird nur die App gesichert.

Die Szenen gehören zu den gesicherten Einstellungen; beim Wiederherstellen werden die fehlenden hinzugefügt (höchstens acht).

**In eine Datei sichern** erstellt die Datei und öffnet das Teilen (Drive, E-Mail,
Dateien…). **Aus einer Datei wiederherstellen…** sagt zuerst, was geschehen wird, und nach
Bestätigung: Fehlende Presets und Texte der Datei werden hinzugefügt, ohne etwas zu ersetzen
oder zu löschen; ihre Einstellungen ersetzen die der App, und ihre Lautsprecher kommen zur
Liste hinzu; der Lautsprecher-Teil geht auf den ausgewählten Lautsprecher — so lässt sich
auch ein Lautsprecher auf einen anderen übertragen. Die Tasten der Datei ersetzen die des
Lautsprechers, die anderen bleiben; seine Wecker werden ersetzt; ohne zweite Reihe auf dem
Ziel werden die Tasten 7 bis 12 übersprungen; Höchstlautstärke und Display werden nur
geschrieben, wenn der Ziel-Lautsprecher sie beherrscht. Der Bericht sagt, was
wiederhergestellt wurde und was der Lautsprecher abgelehnt hat. Die feste Gruppe wird nicht
gesichert. Eine Spotify-Taste spielt nur, wenn der Lautsprecher mit demselben Spotify-Konto
verbunden ist. Dateien früherer Versionen (nur Favoriten oder nur Lautsprecher) lassen sich
ebenfalls wiederherstellen.

**Aktualisierung** (von GitHub installierte Version): Bei jedem Start fragt die App bei GitHub, ob eine neuere Version veröffentlicht ist; das Kästchen **Automatisch
prüfen** schaltet das ab. **Jetzt prüfen** tut es auf Wunsch. Gibt es eine, erscheint auch
im Tab Wiedergabe ein Hinweis (**Neuigkeiten**, **Später**, **Installieren**). **Später** blendet ihn bis zum nächsten Start aus.
**Installieren** lädt die APK, prüft, dass Größe und SHA-256-Prüfsumme genau denen auf
GitHub entsprechen, und öffnet dann den Android-Installer, in dem du bestätigst. Beim
ersten Mal fragt Android, ob SoundReborn Remote Apps installieren darf. Android lehnt es
ab, über eine mit einem anderen Schlüssel signierte APK zu installieren: Eine aus Visual
Studio gestartete Testversion wird so nicht aktualisiert.

**SoundReborn Remote unterstützen**: **Einen Kaffee auf Ko-fi spendieren** öffnet die
Seite [ko-fi.com/bnoitdev](https://ko-fi.com/bnoitdev) im Browser. Die Spende erfolgt auf
der Ko-fi-Website; dafür wird nichts freigeschaltet, die App bleibt für alle gleich. Diese
Karte gibt es in der Google-Play-Version nicht.

**Über**: Logo und Version der App, der Entwickler (Name und Kontaktadresse, die sich in
der Mail-App öffnet); ein Tippen auf ein Logo zeigt es groß, der Dank an das STR-Projekt mit einem Link zu dessen
Seite in der gewählten Sprache, und die rechtlichen Hinweise. Der Text zum STR-Projekt klappt mit einem Tippen auf seinen Titel auf. Rechts neben dem Entwickler öffnet ein QR-Code auf einem anderen Gerät die GitHub-Seite der neuesten Version, um dort die APK herunterzuladen; ein Tippen zeigt ihn groß. In der Google-Play-Version gibt es ihn nicht.

---

## 9. Gesten

**Waagerechtes Wischen** wechselt zum nächsten oder vorherigen Reiter: Wiedergabe →
Presets → Quellen → Gruppen → Einstellungen. Die Geste muss zügig sein; ein langsames
Ziehen wird nicht als Reiterwechsel gelesen.

Ein Wischen, das **auf einem Regler** beginnt, gehört dem Regler: Das ist gewollt, sonst
ließe sich die Lautstärke nicht mehr einstellen. Beginne die Geste auf einer freien
Fläche.

**Langes Drücken auf das App-Symbol** (Android-Launcher): **Alle Standby** setzt jeden
bekannten Lautsprecher mit STR-Agent in Standby — ein Lautsprecher ohne Agent wird nicht
angetastet, denn sein einziger Standby-Befehl würde ihn einschalten, wenn er aus wäre —,
danach folgen die ersten zwei **Szenen** und **Taste 1** bis **Taste 3** (auf dem
ausgewählten Lautsprecher), insgesamt vier Verknüpfungen; ohne Szenen die drei Tasten. Die
App öffnet sich im Tab Wiedergabe und sagt, was getan wurde. Diese Verknüpfungen lassen
sich auf den Startbildschirm legen.

---

## 10. Was tun, wenn…

**Der Suchlauf findet keinen Lautsprecher.**
Prüfe, ob das Telefon im selben WLAN ist wie die Lautsprecher und nicht im Gastnetz oder
im Mobilfunk. Manche Router schotten Geräte voneinander ab — die Einstellung heißt
meist *AP-Isolation* oder *Client-Modus*. Kennst du die IP-Adresse, trage sie in den
Einstellungen von Hand ein.

**Der Lautsprecher erscheint, reagiert aber nicht.**
Wahrscheinlich ist er im Tiefschlaf. Wecke ihn mit der Ein-/Aus-Schaltfläche im Reiter
Wiedergabe oder drücke eine Taste am Gerät.

**Ein Preset bewirkt nichts.**
Eine leere Taste hat nichts zu starten. Prüfe außerdem, ob der Lautsprecher aus ist.

**Es werden keine Senderlogos angezeigt.**
Leere den Logo-Cache in der Diagnose. Bleibt es bei einem bestimmten Sender, liegt es an
dessen eigenem Bildserver.

**Bei einem Lautsprecher fehlt die Agentenversion.**
Entweder ist der Agent dort nicht installiert, oder er ist zu alt, um seine Versionsnummer
zu veröffentlichen. Starte den Suchlauf erneut.

**Die Gruppe bildet sich nicht.**
Beide Lautsprecher müssen eingeschaltet und erreichbar sein. Fehlt einem der STR-Agent,
läuft das Gruppieren über die Firmware — weniger zuverlässig und mitunter ohne Meldung
abgelehnt.

**Die App ist in der falschen Sprache.**
Einstellungen → Sprache. Die Wahl hat Vorrang vor der Sprache des Telefons.

**Die Taste Aufnehmen ist ausgegraut.**
Die Meldung unter dem Titel nennt den Grund: Es läuft nichts, die Quelle ist kein
Internetradio, oder die Stream-Adresse dieses Senders ist unbekannt. Starte den Sender
erneut über einen Speicherplatz oder das Verzeichnis und öffne dann den Reiter Quellen neu.

**Der Lautsprecher spielt die Sprachnachricht nicht.**
Die Meldung unter der Karte nennt den Grund. Hat der Lautsprecher sie nicht abgeholt,
isoliert das WLAN wahrscheinlich die Geräte (Gastnetz). Ein zu kurzes Antippen sendet
nichts: Lass den Finger auf der Taste, während du sprichst. Der vorgelesene Text verlangt
Internetzugang am Lautsprecher. Ist eine Nachricht nicht angekommen, sendet **Erneut versuchen** neben dem Grund sie
unverändert noch einmal, ohne neue Aufnahme.

**Meine lokalen Presets sind nach einem Update verschwunden.**
Ein normales Update behält sie. Sie verschwinden, wenn die App deinstalliert wurde — Android
verlangt das beim Wechsel zu einer mit einem anderen Schlüssel signierten Version, etwa von
einer aus Visual Studio gestarteten Testversion zur veröffentlichten Version. Exportiere sie
vorher unter Einstellungen → **Sicherung** und importiere dann die Datei.

---

## 11. Bekannte Grenzen

- **Keine Höhenregelung.** Die API des Lautsprechers bietet keine.
- **Die App installiert den STR-Agenten nicht.** Das verlangt Systemzugriff auf den
  Lautsprecher und einen Neustart; dafür ist das STR-Werkzeug für PC oder Mac da.
- **Agent-Version: 1.15.0 empfohlen, mindestens 1.8.0.** Unter 1.15.0 sagt das Banner im Tab Wiedergabe, was fehlt.
- **Spotify wird aus Spotify gesteuert**, über Spotify Connect.
- **Die Wiedergabe der Bibliothek auf dem Gerät** endet, wenn du ihre Seite verlässt: bislang keine Wiedergabe bei ausgeschaltetem Bildschirm und keine Steuerung auf dem Sperrbildschirm.
- **Nur Android.** Eine iOS-Fassung gibt es nicht.
- **Zweite Reihe, Sleeptimer und „Laufendes auf eine Taste legen“ erfordern einen
  aktuellen STR-Agenten.** Mit einem älteren Agenten erscheinen diese Befehle nicht oder
  werden abgelehnt.
- **Stereopaare.** Die App bildet und löst keine Stereopaare. Ein Paar kann keine Gruppe
  leiten; mit einem STR-Agenten 1.6.3 oder neuer kann es einer Gruppe beitreten, die auf
  einem anderen Lautsprecher gestartet wurde.
- **Aufnahme: nur Internetradios**, höchstens 5 Minuten pro Aufnahme, 10 Aufnahmen
  werden behalten.
- **Tasten kopieren: STR-Agent 1.6.5 oder neuer** auf dem Quell-Lautsprecher.
- **„Gefällt mir“ und „Gefällt mir nicht“: STR-Agent 1.8.1 oder neuer.** Der Titel landet
  im Spotify-Konto, mit dem der Lautsprecher angemeldet ist.
- **Tasten umbenennen und löschen: STR-Agent 1.8.0 oder neuer; der Titel einer
  Spotify-Taste: 1.8.2 oder neuer.**
- **Sprachnachricht in der ganzen Gruppe: STR-Agent 1.15.0 oder neuer.** Der vorgelesene
  Text läuft über die Google-Stimme: Er verlässt dein Netz, und der Lautsprecher braucht
  Internetzugang.
- **Lokale Presets: nur Sender**, auf diesem Telefon gespeichert.
- **Spotify: kein Springen im Titel.** Der Fortschrittsbalken lässt sich ablesen, aber
  weder der STR-Agent noch die Bose-Firmware erlauben es, in einem Spotify-Titel vor- oder
  zurückzuspringen. Zurück und Weiter bleiben unter **Steuerung**.
- **Zufallswiedergabe und Wiederholen: STR-Agent 1.10.0 oder neuer**, und nur, während das Spotify von STR spielt.
- **Feiertage: nur landesweite**, von der App berechnet; Tage eines Bundeslands, Kantons oder einer Region fügst du von Hand hinzu.
- **Zufallswiedergabe und Wiederholen für einen Ordner:** nur, während ein Ordner der Musikbibliothek auf dem Lautsprecher spielt. **Im Stück springen:** ein Stück der Musikbibliothek, während es spielt.
- **Deezer im Haus: STR-Agent 1.10.0 oder neuer.**
- **Akku der Portable: STR-Agent 1.10.2 oder neuer.**
- **Stereopaar: zwei SoundTouch 10, mit STR-Agent auf beiden.** Ein Paar umbenennen braucht Agent 1.16.0; **Immer beim ersten Titel beginnen** Agent 1.17.0.
- **Geteilte Dateien**: Das Telefon stellt sie selbst bereit. Beendet Android die App (Wiedergabe-Benachrichtigung ausgeschaltet, aggressives Akkusparen), stoppt die Wiedergabe im laufenden Titel.
- **Widget**: Es aktualisiert sich nicht von selbst; Änderungen von anderswo (Fernbedienung, anderes Telefon) erscheinen erst beim nächsten Lesen.
- **Szenen: höchstens acht**, auf diesem Telefon gespeichert (und in der Sicherung); ein anderes Telefon sieht sie nicht.
- **Spotify-Links, eine Spotify-Playlist in einer Szene oder beim Wechsel auf einen anderen Lautsprecher: STR-Agent 1.15.0 oder neuer**, mit einem Spotify-Premium-Konto auf dem Lautsprecher. Ein einzelner Titel lässt sich so nicht starten.
- **Kachel der Schnelleinstellungen**: nur Wiedergabe/Pause.

---

## 12. Hinweise

SoundReborn Remote ist ein privates Projekt unter MIT-Lizenz.

Es wird **weder von der Bose Corporation hergestellt noch von ihr unterstützt**. „Bose"
und „SoundTouch" sind Marken der Bose Corporation und werden hier nur genannt, um die
Kompatibilität anzugeben.

Es ist **unabhängig vom STR-Projekt**: von ihm weder entwickelt noch gepflegt noch
unterstützt. Probleme mit dieser App bitte
[im eigenen Repository](https://github.com/ben240374/SoundRebornRemote/issues) melden,
nicht beim STR-Projekt.

Der Agent **STR (SoundTouch Reborn)** stammt von Jens Roggenfelder
([JRpersonal](https://github.com/JRpersonal/streborn)) — <https://st-reborn.de>. Ohne ihn
hätte diese App nichts zu steuern.

Das Senderverzeichnis stellt [radio-browser.info](https://www.radio-browser.info) bereit.

Der Code wurde mit Claude (Anthropic) geschrieben.

Um die App zu unterstützen: <https://ko-fi.com/bnoitdev>.
