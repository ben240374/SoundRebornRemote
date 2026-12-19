# SoundReborn Remote — User manual

Version 1.20.0 · Android 7 and later

> Languages: [Français](fr.md) · **English** · [Deutsch](de.md) · [Nederlands](nl.md) · [Español](es.md) · [Italiano](it.md)

---

## Contents

1. [What you need first](#1-what-you-need-first)
2. [Installing](#2-installing)
3. [First run](#3-first-run)
4. [The Play tab](#4-the-play-tab)
5. [The Presets tab](#5-the-presets-tab)
6. [The Sources tab](#6-the-sources-tab)
7. [The Groups tab](#7-the-groups-tab)
8. [The Settings tab](#8-the-settings-tab)
9. [Gestures](#9-gestures)
10. [What to do if…](#10-what-to-do-if)
11. [Known limits](#11-known-limits)
12. [Notices](#12-notices)

---

## 1. What you need first

SoundReborn Remote controls **Bose SoundTouch** speakers from an Android phone or
tablet. Everything happens on your local network: no account, no online service, no data
leaving your home.

Four conditions:

- **Phone and speakers on the same Wi-Fi.** Beware of guest networks and routers that
  isolate devices from each other — nothing will be found in that case.
- **The STR agent installed on the speakers.** It replaces what the Bose cloud provided
  until it was shut down on 6 May 2026. Without it the app still works, but is reduced
  to what the firmware alone exposes: volume, bass, presets already stored. Station
  search, assigning presets and reliable grouping all go through the agent.
  Installation is done with the STR tool for PC or Mac — <https://st-reborn.de>.
  **This app does not install it**; it only flags the speakers that lack it.
- **An STR agent 1.8.0 or later to change groups.** With an older agent, the app says
  so and leaves groups alone; everything else works.
- **Android 7 or later.**

---

## 2. Installing

The app is not distributed through the Play Store. Download it from the project's
*Releases* page: <https://github.com/ben240374/SoundRebornRemote/releases>

1. Download the `.apk` onto the phone.
2. Open it. Android will ask permission to install from an unknown source — grant it to
   whichever app did the downloading, usually the browser.
3. Install, then open.

After that, the app itself tells you about new versions and can install them (Settings
tab, **Update**).

No special permission is requested on first launch: the app touches neither contacts,
nor location, nor storage.

---

## 3. First run

The app starts in the phone's language when it knows it — French, English, German,
Dutch, Spanish, Italian — and in English otherwise. You can change this at any time.

At start-up, a short opening page shows the logo, the app's name and "By BNoIT", then gives way to the tabs; a tap skips it.

On first launch no speaker is known. Go to **Settings**, then **Scan the local network**.

![Settings](../images/06-reglages.jpg)

The search works in two stages. It first asks devices to announce themselves (mDNS),
which is the fast path, two or three seconds. If nobody answers, it queries all 254
addresses of the subnet on port 8090 one by one — a few seconds longer, but it works
even where multicast is filtered.

Speakers found appear under **KNOWN SPEAKERS**. Tap **Use** on the one you want to
control. It is remembered: on the next launch the app reconnects to it on its own.

If the scan finds nothing but you know the speaker's IP address, type it in the field
provided and tap **Add**.

---

## 4. The Play tab

The main screen, the one you open to act quickly.

![Play](../images/01-lecture.jpg)

### Choosing the speaker

At the top, one card per known speaker, with its model and STR agent version. The card
outlined in blue is the one being controlled; tap another card to switch, without going
through the settings.

Under the small speaker icon of each card, a dot shows the speaker's state: **green**, it is on (playing, paused or waiting for a source); **grey**, it is in standby; no dot, it does not answer. Each speaker is read again about every 30 seconds, the controlled one at once. The link with the speaker (live or polling) is shown in Settings, **Diagnostics**. Next to it, arcs show the speaker's **Wi-Fi**: four for an excellent signal, three good, two fair (in orange), one weak (in red); a **network socket (RJ45)** means it is connected by a cable. Nothing when it is not known. The signal is read on the speaker itself about every five minutes.

A speaker that is part of a stereo pair shows the pair's name on its card. When the app goes to the background (minimised, or screen off), it stops asking the speakers; when it comes back, it reads everything again at once. When a newer STR agent version exists, it shows in dark red next to the version ("1.10.2 available"). A SoundTouch Portable also shows its charge ("🔋 62 %", "charging", "on mains" or the time left), in red at 20 % or less on battery (STR agent 1.10.2 or later).

**STR agent behind.** This version of the app is made for STR agent 1.15.0. When a known speaker has an older agent, an amber banner at the top of the Play tab names it with its version and says what will not work on it. Nothing is blocked for all that: features that are too recent hide or are refused with a message (only groups and keys need agent 1.8.0 at least). **How to update** explains the update from the STR desktop app and opens the ST Reborn page; the cross hides the banner until a version changes. A version the app could not read does not count.

### Now playing

The artwork, title and source of what is playing. For a radio station, its logo and
name; for Spotify, the album cover.

When the speaker knows the length of the track (the speaker's own Spotify entry, a library
track), a progress bar appears below the title with the elapsed time and the length. No
bar for a radio station or an STR Spotify key: the agent does not give the length of its
tracks yet.

For a music-library track the speaker fetches itself, the bar has a small ball: slide it to move forward or back in the track. The STR agent allows it only while the track plays, not while paused; for a radio or Spotify, the bar stays a plain bar.

When Spotify plays and the STR agent is version 1.8.1 or later, two buttons appear under
the title: **Like** adds the current song to Liked Songs, **Dislike** removes it, like the
thumbs keys of the remote. The song goes to the Spotify account the **speaker** is logged
in with, which is not necessarily the one on your phone. A speaker with a display shows
"LIKED" or "REMOVED".

During a Spotify key (a preset that plays a Spotify playlist), the speaker itself only knows
the playlist name. With STR agent 1.8.2 or later, the app shows the song, the artist and the
cover instead, with "Spotify · playlist" as the source; the song is read again every five seconds or so. With STR 1.11.0 or later, a playlist or album started from the Spotify app shows its name too, instead of "Spotify".

For an internet radio, the app also shows the song the station announces, as the
speaker's display does: the title in large type, the artist below, and "station ·
Internet radio" as the source. A station that sends nothing, or only its own name, keeps
the usual display; a text without an artist (a programme, an advert) is shown as it is.
The song is read again every five seconds or so.

**♪ What was that song?**, at the bottom of the card, opens the list of songs the radios announced while the app (or its playback notification) was following the speaker, newest first, with the time and the station. Only titles that give an artist are kept: a show or an advert does not go in, and a song the station repeats within three quarters of an hour is noted once. A tap on a song offers **Search in Spotify** (the app if installed, otherwise the website), Deezer or YouTube, **Copy "artist – title"** or **Remove from the list**; **Clear the list** erases everything. The list stays on the phone (200 songs at most) and the app sends nothing to these services.

When nothing is announced (a silent radio, the AUX input, Bluetooth), **Identify with Shazam** opens the Shazam app, which listens to the speaker through the phone's microphone; without Shazam, its Play Store page opens.

### Screen mode

The **Screen mode** button, at the top of the **Right now** card, shows what the speaker plays full screen, without Android's bars: for a phone or tablet standing on a shelf. It shows the time and the speaker's name (either can be hidden), the cover or station logo, and beside it (landscape) or below it (portrait) the title, the artist, the source, and the track's progress when the source gives it. In landscape, titles and buttons are centred in the area beside the cover, or aligned left or right as set.

Under the titles:

- a small **volume dial**. A tap makes it large: put your finger on the ring and turn, clockwise to go up; a short tap in the centre mutes or unmutes. It shrinks back after a few seconds without a touch (5 by default, adjustable), or at once with a tap beside it. In a group it sets the whole group;
- **previous**, **play/pause** and **next**. On Spotify, Deezer, the music library or Bluetooth, previous and next change track. Otherwise (radio, nothing playing) they start the previous or next preset that holds something, from 1 to 12 (1 to 6 without the second row), going round. For a particular station, close screen mode and use the presets.

A tap on the screen, away from the buttons, shows a cross at the top right that closes screen mode; it goes away on its own after the same time as the dial. Android's back button closes it too. The screen stays on while the mode is open. With no touch for the time chosen in **Settings → Screen mode** (1 to 15 minutes, 5 by default) it goes black; a tap brings it back without starting anything. A swipe from the edge of the screen shows Android's bars for a moment.

### Controls

Four keys: stop, previous, play/pause, next. Depending on the source some have no
effect — a live radio stream cannot be rewound.

The green **Standby** bar turns the speaker off; once off, it reads **Turn on**.

Below the bar, **Sleep timer** sends the speaker to standby after 15 to 120 minutes.
While it runs, the link shows the time left; tap it to change the duration or cancel. In
a group, the app asks whether to switch off the whole group or only the selected
speaker. The timer lives in the speaker's STR agent: it keeps running if you close the
app, but a speaker restart cancels it. The link only appears when the agent knows the
timer. With STR agent 1.11.1 or later, the music fades out over the last two minutes instead of stopping abruptly.

While STR's Spotify plays (STR agent 1.10.0 or later), two more buttons appear: **shuffle** turns it on or off for the playlist, **repeat** steps from no repeat to the whole playlist, then to the one song, then back to none. A button that is on is coloured; the repeat icon changes for the one song.

While a music-library folder plays on the speaker (started from the **Music library** page, a Recently played card or a key that holds a folder), the same two buttons appear: **shuffle** mixes the folder, **repeat** steps from no repeat to the whole folder, then to the one track, then back to none. The STR agent keeps this setting for the next folders, keys included. Nothing for a radio, Spotify (its own buttons above) or Bluetooth.

**Move to another speaker**, under the sleep timer, carries on with what is playing on another speaker: pick it in the list, it takes over the station or the library folder, then the first speaker goes to standby and the app controls the new one. The button only shows when another speaker has the STR agent. It works for a radio and for the music library (a folder, or a single track); not for Bluetooth or the AUX input, nor for a speaker leading a group (dissolve the group first). A radio restarts live, a folder starts again from its beginning. A Spotify playlist, album or artist moves too when the target speaker has STR agent 1.15.0: it picks the playlist up with its own Spotify account; if its Spotify engine cannot, the first speaker keeps playing and the app says why.

### Volume

Mute, level, minus, slider, plus. The percentage is shown on the right. In a group, mute notes the level of every speaker in the group, the main speaker included, then sets their volume to 0; a second tap gives each one its earlier level back (even if the app was closed in between; a volume raised in between is kept). A speaker that did not follow is named. A speaker on its own keeps its own mute.

For a stereo pair, the slider is titled "Volume of the stereo pair" followed by the pair's name, and sets both speakers together; there are no **Per speaker** lines.

When the speaker is part of a group, this slider becomes **the volume of the whole
group**: moving it shifts every speaker by the same amount, which preserves the balance
you set between them. If the kitchen is at 60 and the living room at 30, raising the
group by 10 gives 70 and 40, not 70 and 35.

The **=** key, between mute and minus, does the opposite: it sets *every* speaker in the
group to the displayed value. Group at 25, everyone at 25. It only appears while a group
is active — on its own, a speaker has nothing to level.

Below the slider, **Per speaker** lists each member of the group with its own slider and
its own − and + keys, so you can turn the kitchen down without touching the living room.
A speaker that is switched off is dimmed and does not react: sending it a command would
only make the app wait for nothing.

**Phone volume keys**: with the app open, they set the controlled speaker, in steps of 2. The phone keeps its keys when it plays sound itself (station preview, recording), during a call, or when the speaker is on standby. The setting is in **Settings → Control from the phone**.

With STR agent 1.15.0, muting a group goes through the agent in a single request: each speaker mutes or unmutes itself. A speaker that did not follow is handled the usual way (volume to 0, then back to its previous level).

### Bass and presets

![Bass and presets](../images/02-lecture-graves.jpg)

Bass ranges from -10 to +10 depending on the model. **There is no treble control**: the
speaker's API exposes none — this is not an omission in the app.

The six presets are repeated here to save a tab change. The tile outlined in green is
the one playing.

When the STR agent handles the second row, two chips, **Once** and **Twice**, appear
above the tiles: the second shows the six stations the speaker starts when a key is
pressed twice. The choice applies to both tabs. Each tile shows the name of its key at the top ("Key 1" to "Key 6", in both rows), and the
**Twice** chip carries a small number: how many keys of the second row hold a station.

To the right of the chips, **Local** replaces the tiles with your local presets, kept
on the phone (see the Presets tab); **Once** brings back the speaker's keys. These chips show a drawing rather
than a word: one raised finger for **Once**, two fingers for **Twice**, a phone for
**Local**, a star for **★ STR**. A long press shows their name.

The **Once** chip also carries a small number: how many keys of the first row hold a
station.

**Keep what's playing on a key**, below the tiles, stores what the speaker is playing
right now — station, album or library track — on the key you pick. A Spotify or Deezer
playlist or album is kept too (Spotify keys need Spotify Premium); AUX and Bluetooth
cannot be kept this way.

### Scenes

Under the presets, the **Scenes** card recalls a listening situation in one tap: which speakers play, what they play and at what volume. For example “Kitchen morning”: the kitchen alone, Bel RTL, volume 25; “Evening”: living room and kitchen grouped, a playlist, 20 and 15, the other speakers on standby, off in 60 minutes.

- **＋ New scene** offers **What's playing now** — the speakers of the current group, what plays and the volumes are read, you only name the scene — or **Build it myself**.
- In the editor: the name and a colour; the speakers to tick, one of them the **main** one (it plays; the others follow it as a group); **Set each speaker's volume**, with a slider per speaker (without this box, volumes do not change); what plays — a **Key** of the main speaker, a **Station** from “Local” or “★ STR”, a **Spotify** playlist, album or artist (paste its link), or **Change nothing**; finally **Put the other speakers on standby** and a **Sleep timer**. **Try** starts the scene without keeping it, **Save** keeps it.
- A tap on a tile starts the scene: the main speaker leaves the group it was following, starts, the group forms around it (or is dissolved if it is alone), each speaker takes its volume, then the others go to standby and the sleep timer starts. A bar shows the progress; the tile gets a green border for a few seconds when done, and the main speaker becomes the one the app controls. A speaker that cannot be found or did not follow is named.
- **Edit**: a tap on a tile opens the editor, the cross deletes the scene after confirmation; **Done** goes back to the tiles.

Eight scenes at most, kept on the phone and in the backup. The first two also appear in the app icon shortcuts (see [Gestures](#9-gestures)). A scene's group is an ordinary group: a remembered permanent group stays remembered. A group, a station, Spotify, the sleep timer or keys 7 to 12 need the STR agent on the main speaker; Spotify needs agent 1.15.0 and a Spotify Premium account on the speaker.

### Voice message

The **Voice message** card makes the speaker talk, then lets it go back to what it was
playing.

- **Your voice**: hold the round microphone button while you speak, release it to send
  (1 minute at most). The button turns red while recording. The phone keeps the message
  until the speaker comes to fetch it, then deletes it.
- **A text**: type it below the button, then **Read**. The speaker reads it with Google's
  voice, in the app's language; it needs internet access, and the text goes through
  Google.
- **Keep** adds the typed text to the list of kept texts (ten at most). Tap a kept text to
  have it read; **✎** edits it, **✕** deletes it after confirmation.

A short vibration tells you the microphone is running: speak from then on. The app adds a
little silence before and after your message, so that the speaker, which opens its
amplifier with a delay, does not swallow its beginning. A text is 200 characters at most.

The **Announcement volume** slider sets the volume of the message, voice and text: all the
way to the left, the speaker keeps its volume; otherwise it switches to that volume for the
message, then goes back to the previous one. The phone's microphone cannot be adjusted: for
a louder message, raise this slider.

The message goes to the speaker that receives the commands. In a group, with STR agent 1.15.0 on that speaker, the **On the whole group** box (ticked at first) plays it on every speaker of the group, which then goes back to what it was playing; unticked, only the speaker that receives the commands speaks. The first time, Android asks for access to the microphone. The card only appears with the STR agent.

With STR agent 1.10.0 or later, the confirmation for a text also says how many seconds the message lasts.

### Group with

One chip per speaker, other than the one the commands go to. Tap a chip to add that
speaker to the group; a tick and a green outline appear. Tap it again to remove it.

Grouping takes a few seconds: meanwhile the block shows *Grouping with …*, then the result — or the error, in red.

**The master is found, not assumed.** In a group, one speaker streams and the others
follow it. If you select a speaker that is following, the app says so — *Grouped with …*
in amber — and sends transport, presets and volume to the master, because the
master is what is playing. Selecting a speaker therefore never interrupts what you are
listening to. Standby and the sleep timer are the exception: they act on the selected
speaker.

On a speaker that follows, the ticked chip is that speaker itself: tapping it leaves the
group. Extending the group is done from the master, since it is the master that composes
it.

**Turning a speaker off takes it out of the group** first, and dissolves the group if it
was the last member. Turning it back on gives you a speaker on its own, playing what it
plays, which you can group again.

The **Refresh** link at the bottom re-reads everything: current title, artwork, volume,
group state. It also re-reads the STR agent version of every speaker: after an update made from the computer, the cards at the top show the new version.

If the speaker you add is playing something else, or is paused, the app says so before
grouping: "Salon is playing Radio Contact. Adding it to the group stops that to play Bel
RTL." Nothing changes until you tap **Add**. A speaker in standby, or already playing the
same thing, is added without a question.

---

### Outside the app: notification and widget

**Playback notification.** When you leave the app while the speaker plays, a notification shows what is playing, with the artwork, **previous**, **play/pause**, **next** and a cross to close it, in the notification shade and on the lock screen. While it is there, the phone's volume keys set the speaker, screen off included, and Android's volume slider shows the speaker's volume. It refreshes about every eight seconds and goes away by itself when the speaker goes to standby, stays paused for more than three minutes, stops answering, or when you come back to the app. Tapping the notification reopens the app. Songs the radio announces meanwhile go to **What was that song?**.

**Widget.** Long press on the home screen → **Widgets** → **SoundReborn Remote**. It shows the controlled speaker, what it plays and its artwork, its keys 1 to 6 with their names, volume − and +, and play/pause. It works without opening the app; a tap on the title opens it. It does not poll the speaker by itself: it updates when the app or the notification reads the speaker, and after each tap.

Both are set in **Settings → Control from the phone**.

**Quick Settings tile.** Swipe down twice from the top of the screen, tap the pencil (**Edit**) and drop the **SoundReborn** tile into the panel. It shows the name of the controlled speaker and, below, what it plays; it is lit while playing. A tap plays or pauses without opening the app (on standby, it switches the speaker on); with no speaker chosen, it opens the app. It reads the speaker again when the panel opens, unless the app has just done so.

### Share to the speaker

In a file or music app, **Share → SoundReborn Remote** plays one or more audio files from the phone on the speaker, over Wi-Fi, without Bluetooth. The phone serves the files and the STR agent hands them to the speaker as music library tracks: title, artist and artwork come from the file's tags. Several files make a queue, where **previous** and **next** work (with an older agent without a play queue, only the first file plays). With several speakers running STR, the app asks which one should play. A new share replaces the previous one.

The phone must stay on the same Wi-Fi as the speaker, and the app must stay alive while you listen: the playback notification takes care of that when you leave it.

The address of a stream (radio, podcast) shared as a link plays the same way, as a station. A Spotify link — playlist, album or artist, shared from the Spotify app (**Share → SoundReborn Remote**) — starts straight away on the controlled speaker, with the Spotify account already on it (STR agent 1.15.0, Spotify Premium); a single song cannot be started this way. A Deezer link goes, as before, to the **Spotify & Deezer** page.

## 5. The Presets tab

![Presets](../images/03-preselections.jpg)

### The six keys

The same six as the physical keys on the speaker. Each tile shows the station logo and
its bitrate. Tap to start playback; the green outline marks the one playing.

Logos are downloaded and then kept locally. When one is missing, the station publishes no
usable image, or its server is not answering.

### Once, twice

With a recent STR agent (v1.6 and later), each key of the speaker holds two stations:
one press starts the first, two quick presses the second. The **Once** and **Twice**
chips choose the row shown; the tiles keep their key number, ① to ⑥.

The second row exists only in the agent: the chips do not appear on a speaker without
the agent, or with an older one.

A key that has a station only on its second row shows as empty under **Once**: a single
press on the speaker then starts the second-row station (STR agent 1.6.3 and later).

**Listen on the phone**: in this tab, every tile that holds a radio, under **Once** as under **Twice**, has a small speaker, like every line of **Local** and **★ STR**. It plays the station on the phone, to hear it before starting it on the speaker, and turns into **■** while it plays. A bar below the keys says what is playing, with **■ Stop** and **Play on …**. One listening at a time; it stops when you change row or tab. A Spotify key, or a station without an address the phone can play, has no speaker. If the phone's player fails, the app tries again by itself, up to three times; from the second try, it opens the stream itself and hands it to the player ready to play (useful for some AAC stations). If the station still does not play, the message shows in that bar, with the cause in small print; it goes away as soon as a listening starts.

### Local presets

The **Local** chip, on the right, shows presets kept on the phone, on top of the speaker's
keys, as many as you like (100 at most). Tap a line to start the radio on the selected
speaker; **✎** renames it, **✕** removes it after confirmation. The line of the radio that
is playing is green.

**✎** also offers **Edit the address**, to fix a station's stream address: it must start with http or https, and must not already be another station's address in the list.

To change the order, long-press a station, then drag it onto another one: it takes its
place. While you drag, a blue line shows where it will land. **Reorder the list** (below the list, from two stations) replaces **✎** and **✕** with **▲**
and **▼**: each tap moves the station up or down one place. **Done** leaves reordering.
The order is kept on the phone and in the backup.

To add some:

- **Add what is playing** keeps the radio the speaker is playing right now, with the
  stream's original address and its logo;
- **Add an address** asks for the stream's http or https address, then a name;
- in the search, tap a station, then **Add to Local**.

These presets stay on this phone: the speaker's keys do not know them, and another phone
does not see them. A Spotify playlist cannot be kept there: the STR agent only starts a
playlist from one of its keys. To keep them across a reinstall, export them from the Settings tab (**Backup**).

### Renaming and clearing a key

Each tile shows the name of its key at the top. On a key stored by the STR agent, two small
buttons sit next to it: **✎** renames the key and **✕** clears it, after confirmation.
Renaming changes only the name shown: the station, its picture and the playlist of a Spotify
key stay. Names are limited to 64 characters. The **Twice** chip shows how many keys of the
second row hold a station.

A key that only the speaker's firmware knows, and an empty key, have no buttons: there is
nothing the agent could rename or clear.

### Reordering the keys

With STR agent 1.8.0 or later, the order of the keys changes right in the grid: long-press a key, then drag it onto another, and the two swap. While dragging, the key aimed at gets a blue frame and shows "Bel RTL here", and the starting key shows what it will get in exchange (or "Empty key"). **Reorder the keys**, under the grid, adds ◀ and ▶ to move a key by one place. Bel RTL on 1 and Classic 21 on 2: ▶ on Bel RTL, and Classic 21 moves to 1. A key can also go onto an empty key. Keys 1 to 6 and 7 to 12 (pressed twice) are each reordered within their own row; switch from **Once** to **Twice** to reorder the other one. Each move is sent at once: the key keeps its name, logo, Spotify account or folder, and the speaker's keys follow. While reordering, a tap does not start the key; **Done** goes back to the usual grid. A key only the speaker knows (saved before STR, with no name in the agent) stays where it is: save it again to reorder it.

The keys are read again by themselves every 20 seconds while the Presets tab or the Play tab is on screen: a key moved, renamed or saved from another phone shows here without touching anything. Nothing is read during a drag or an edit, nor while the app is in the background.

### Copy the keys to another speaker

The **Copy the keys** card copies all the keys of the selected speaker to another STR
speaker, or to all of them. Tap **Copy to…**, choose the target, then confirm. Each key
set here replaces the target's; the target's other keys stay. Both rows go to a target
that keeps two. When a Spotify key is part of the copy, this speaker's Spotify account is
handed on to the target: the confirmation question says so. The result is shown per
speaker.

Copying needs STR agent 1.6.5 or later on the selected speaker.

### STR favourites

With a recent STR agent, the **★ STR** button, to the right of **Local** (Play and Presets
tabs), shows the starred stations of the STR app on a computer in place of the keys. They
are the same on every STR speaker: a favourite added or removed here is added or removed
on the other speakers and on the computer too, a few seconds later. **Once** or **Twice**
brings the keys back.

- Tap a favourite to play it on the selected speaker.
- **⋯** offers **Put on a key…**, **Add to Local** and **Remove from STR favourites**
  (after confirmation).
- **★ Add what's playing** keeps the radio the speaker is playing; in the search,
  **⋯ Keys, Local…** offers **★ Add to STR favourites**.
- A Pandora station is listed, but plays from the STR app.
- **Reorder the list** (from two favourites), or a long press on a favourite then dragging it onto another, changes the order, as for **Local**. The order is sent to the speaker, which passes it on to the other STR speakers and to the desktop app.
- The badge on the **★ STR** button shows how many favourites there are.

### Find a station

The search box queries **radio-browser.info**, an open directory maintained by
volunteers. The search follows the one of the STR desktop app:

- **Country** (all in alphabetical order, overseas territories included: Martinique,
  Réunion, Guadeloupe…) and **Language** narrow the search; **Sort** orders stations by popularity
  (votes), plays, trend, name or bitrate. Changing one of these runs the last search
  again.
- The **genre chips** (All, Pop, Rock, Hits, Jazz, 80s…) filter by genre; the first two
  depend on the country (Chanson and Levenslied for Belgium). **More genres** adds the
  directory's most frequent genres. With nothing typed, a chip browses the directory,
  like the Top list.
- **Top list** shows the most-voted stations, with these filters.
- A search of several words also looks for those words among the genres ("rock belge"),
  and finds a name written with other punctuation ("Mi Soul" finds "Mi-Soul").
- A stream address pasted in the box (http://… or https://…) finds the directory station
  that broadcasts it; an unknown one shows as **Pasted address**, which you can play or
  store like any other.
- **Show more**, below the results, adds the next page.

**Working stations only** (ticked by default) leaves out the stations the directory found
down at its last check. A station just added to the directory, not yet checked, stays
visible. If a name only finds stations reported as down, they are shown anyway, with a
warning: the directory checks from abroad, and a station limited to its own country looks
dead there while it plays fine at home.

**Bose-compatible only** (ticked by default, best left that way) filters out the formats
SoundTouch speakers cannot decode (Ogg, Opus, FLAC), which would produce silence with no
error message. **Bitrate** hides the stations below a chosen bitrate; those with an
unknown bitrate stay. Both filters act on the list already received, without a new
search, and the number of hidden stations shows below the results header.

**A station is missing?** The link below the results opens radio-browser.info, where
anyone can add it: it then turns up here, and for everyone.

Tap a result: the line opens and offers three choices that cannot be mistaken.

- **📱 ▶ Listen on this phone** (or **this tablet**): the station plays on the device, so
  you can hear it before playing it on the speaker. The button becomes **📱 ■ Stop**; a
  bar above the results says what is playing, with **■ Stop** and **🔊 Play on …**. One
  station at a time; it stops when you leave the tab or the app, and when you play the
  station on the speaker. Away from Wi-Fi it uses mobile data (about 1 MB per minute at
  128 kbit/s). A station that does not play on the device may still play on the speaker:
  the STR agent converts formats Android's player cannot read.
- **🔊 Play on Kitchen**: with the full name of the selected speaker, the station starts
  on the speaker, storing nothing.
- **⋯ Keys, Local…** opens an action sheet with **Play on Kitchen**, **★ Add to STR favourites** (recent agent), **Add to Local**, then
  **① Assign to this key** if the key is free, or **① Replace Bel RTL** if it is taken —
  the name of the station already there is shown, so you do not overwrite one you cared
  about.

**Assigning requires the STR agent.** Without it only immediate listening is possible;
storing is then done by holding the key on the speaker itself, or from the STR desktop
app.

With the second row, the sheet offers twelve keys: **①** to **⑥**, then **①×2** to
**⑥×2**. A station lives on one key only: if it is already stored elsewhere, the agent
refuses and the app says which key holds it.

---

## 6. The Sources tab

![Sources](../images/04-sources.jpg)

**Bluetooth**, **AUX** and **Standby** at the top: three direct shortcuts.

**Bluetooth** (on a speaker that has Bluetooth): **Pair a device** puts the speaker in pairing mode; then pick it in the Bluetooth settings of the phone, tablet or computer. Once the device is paired, the speaker switches to Bluetooth by itself. **Forget devices** erases, after confirmation, every paired device: each one will have to be paired again.

**Spotify** is not driven from this app. Open Spotify on your phone and pick the speaker
in the device selector (Spotify Connect): it appears there as soon as the STR agent is
running.

**Speaker sources** lists what the speaker declares, with its state: `READY` means
available, `UNAVAILABLE` that the source exists but cannot be used — typically a
streaming service whose account is no longer reachable since the cloud shutdown.

**Play a stream** accepts the address of a direct audio stream — an `.mp3` or an
`.m3u8` — and starts it on the speaker. Useful for a web radio missing from the
directory. This needs the STR agent.

**Music library** (STR agent needed) opens the music on your network servers — a Synology NAS, a FRITZ!Box, Plex… — and on the USB stick in the speaker. The agent finds them and reads their folders: the list shows the servers enabled on the speaker. **Add a server** shows the ones the speaker sees on the network: **Enable** makes one a music source of this speaker, and it can be browsed at once; playing on the speaker can take a few minutes the first time. When no server is enabled, that list shows by itself. Tap a server, then a folder; **Up**, or Android's back button, goes back one level, and **Show more** reads folders of more than 200 items.

On each track, the **speaker** icon plays it on the speaker, the **headphones** play it on this phone or tablet, read straight from the server: you need to be on the same Wi-Fi. **Play the folder on the speaker** starts the whole folder in track order, or the albums of an artist folder; **Next** goes to the next track. To keep what plays on a key: Now playing tab, **Keep what's playing on a key**. In a folder of several tracks, the speaker icon plays this track and then the rest of the folder: next, previous, shuffle and repeat work (for the tracks shown).

While listening on the device, a bar at the bottom of the page shows the track, its progress and the previous, pause, next and stop buttons; at the end of a track, the next one in the folder follows. Slide the small ball on the bar to move forward or back in the track. Listening stops when you leave the page. The speaker cannot play FLAC or WAV files above 48 kHz: the app says so, and they can be heard on the device. A server that is off is reported.

**Record** keeps an extract of the internet radio the speaker is playing on your phone,
to listen to it again or send it (WhatsApp, e-mail…). Tap **Record**: recording stops when
you tap **Stop**, or on its own after 5 minutes. It goes on with the screen off: a
"Recording" notification shows the counter and a **Stop** button. On the first recording,
Android 13 and later ask you to allow notifications; if you refuse, recording still works,
without the notification.

Only internet radios whose stream can be reached are recorded: STR presets, stations found
in the directory, streams started by hand. Spotify, Deezer, Bluetooth and AUX do not go
through the phone and cannot be recorded, nor can HLS streams (`.m3u8`). The phone opens
the station's stream alongside the speaker: listening is not disturbed, but recording uses
data, about 1 MB per minute.

The list keeps the last 10 recordings, with the station, date and length. ▶ plays them on
the phone, ⤴ opens Android's share menu, the bin deletes after confirmation. Beyond 10, the
app will not make a new one: first delete the one you no longer need. Recordings stay
inside the app and are removed if you uninstall it. The list stays available even when no speaker answers: only recording is then impossible.

While a recording plays, a slider and a counter appear under it: "01:23 / 04:50", position
and length. Drag the slider to move within the recording.

**Recently played** shows the history kept by the agent: tap a line to start it again. A Spotify playlist, album or artist in the list starts again too, with STR agent 1.15.0 on the speaker.

A library album or folder is replayed in full, not just its first track. If the media
server is switched off, the app says so instead of announcing playback that never
starts.

---

## 7. The Groups tab

![Groups](../images/05-groupes.jpg)

**Master speaker** states which one actually streams — read from the speakers
themselves, not assumed to be the one you selected.

**Speakers to group**: tick those that should follow, then **Group**. **Dissolve**
breaks up the whole group.

A speaker belongs to only one group at a time, and it is the master that composes it. If
the speaker you selected is following another, **Group** is greyed out and a message
points you to the master.

The **Sticky group** option asks the agent to re-form the group at the next playback,
rather than letting it fall apart when the music stops. The app now reads this flag back
before extending an existing group and hands it in unchanged, so adding one speaker no
longer turns a sticky group into an ordinary one.

**Group volume** acts on every speaker at once, shifting volumes while keeping the gaps.
If the kitchen is at 60 and the living room at 30, raising the group by 10 gives 70 and
40 — not 70 and 35. Below that slider, each speaker in the group has its own. **Apply to
the whole group** sets everyone to the same value, which is what the **=** key does in
the Play tab. This block appears only when a group exists.

A permanent group stays the way you built it. Putting one of its speakers in standby
takes it out of the group that is playing without removing it from the saved group: it
joins again on the next play. And when a permanent group is waiting for its next play,
the app says so and asks before forming a different one in its place.

If no group is playing, an ordinary group is saved and you tick **Permanent group**, the
app also asks first: a permanent group the agent keeps aside behind it would be replaced.

**Stereo pair**: two SoundTouch 10 play together in stereo, the selected speaker on the left, the other on the right. The card only appears on a SoundTouch 10 with the STR agent, which must also run on the other speaker. Pick the **Right speaker**, give a name if you like, then **Create the pair**: both speakers switch on and the pair is checked on each before it is reported, which can take a minute. A speaker in a multi-room group cannot join a pair: undo the group first.

When the speaker is part of a pair, the card shows its name. **Rename** sends the new name to both speakers (STR agent 1.16.0). **Undo the pair**, after confirmation, makes each speaker independent again. **Dissolve**, further up, only undoes the multi-room group and leaves the pair in place.

---

## 8. The Settings tab

![Speaker settings](../images/07-reglages-enceintes.jpg)

The **Language** (with the theme), **Control from the phone**, **Screen mode**, **Start volume**, **Speaker display**, **Alarms**, **Spotify & Deezer**, **Library – keys** and **Backup** sections are folded: tap their title or the arrow on the right to open or fold them. All of them are folded again each time the app starts.

**Selected speaker**: name, address and model. This is the speaker you picked — not
necessarily the one receiving the commands. When it is following a group, a line in
amber says where the commands actually go, and why.

**Rename the speaker**: the new name of the selected speaker, the one shown here, in Spotify and in other apps. "&" becomes "+", "<" and ">" are removed: with these characters, the speaker no longer plays Spotify or the music library. With the STR agent, the name goes through it.

**Language**: English, French, German, Dutch, Spanish, Italian. The change is immediate, with no
restart, and is remembered.

**Theme**: System, Light or Dark. "System" follows the phone's display setting,
including its automatic switch in the evening.

**Control from the phone**: two boxes, ticked by default. **Volume keys**: with the app open, the phone's keys set the speaker. **Playback notification**: when you leave the app during playback, the notification takes over, with the volume keys (see [Outside the app](#outside-the-app-notification-and-widget)). The widget is added from the home screen.

**Screen mode**: **Screen goes black after**: with no touch for 1 to 15 minutes (5 by default), screen mode goes black; a tap brings it back. **Large volume dial stays for**: with no touch for 3 to 30 seconds (5 by default), the large dial shrinks back and the closing cross goes away. **Titles and buttons in landscape**: left, centre (default) or right of the area beside the cover; in portrait everything stays centred. **Show the time** and **Show the speaker's name**: with neither, the cover and titles use the full height of the screen. See [Screen mode](#screen-mode).

**Start volume**: the level the speaker takes when it is switched on and starts playing.
Tick the box, pick the level, then **Save the start volume**. A volume set while
listening is never changed. Since STR 1.11.0 the speaker also remembers, for each station, how much you turn the volume up or down right after starting it, and starts it there next time (8 steps at most, never above the maximum volume, not in a group). The start volume comes first: when a play switches the speaker on, the start volume applies, and an alarm keeps its own volume.

**Speaker display**: on a speaker whose display STR can draw on (SoundTouch 20, 30,
Portable), the same settings as in the STR desktop app: **Current track** (with
**Artist**, **Title** or **Both**), **Time during playback, on Bluetooth and AUX**,
**Notes when a key cannot play**, **Notices (key saved, key empty)** and **STR logo at
start-up**. Only the rows the speaker can do appear, and a speaker without a display shows
no card. Each box is saved as soon as you tap it. **Say hello** shows HELLO and the
speaker's name on its display for a few seconds: handy to tell which speaker is which.

With STR agent 1.15.0, two chips under **Current track** choose when the title shows: **Always**, or **10 s at each change** (the title shows for ten seconds at each new song, then the display goes dark; with **Time during playback, on Bluetooth and AUX** ticked, it shows the time instead).

**Alarms**: those of the selected speaker — an alarm rings only the speaker it is saved
on, even in a group. Each alarm plays a key (1 to 6, or 1 to 6 pressed twice) at the time
and on the days you choose (the **Mon → Fri**, **Weekend** and **Every day** shortcuts tick the days in one go; each box can still be changed). You also set its volume (or keep the speaker's), the
automatic switch-off and the snooze length. The card shows the next alarm as the speaker
plans it, and warns when its clock is not set yet. If the speaker's time zone is empty
(UTC), the phone's is saved with the next alarm. Alarms changed elsewhere — the STR phone
page, the desktop app — are not overwritten: the app saves only what you changed. Needs
the STR agent. The time is set on the phone's clock dial. The bin on a line deletes the alarm, after confirmation.

**Fade in** (STR agent 1.13.0 or later): with a volume chosen, the box makes the alarm start quietly; it reaches its volume in one minute. Changing the volume during the fade stops it.

**Days without alarms** (in the alarms card): no alarm of this speaker rings on these days. Pick a date, or a period **From** … **To** …; for a period, untick the days of the week to leave out (for example, only the Wednesdays of July). Each date is shown with its day, and consecutive days form a single line. **Public holidays of the country** adds the national public holidays of the next twelve months for the chosen country (by default the phone's): Belgium, France, Luxembourg, Switzerland, Netherlands, Germany, Austria, Spain, Italy, United Kingdom (England and Wales) or United States. The app keeps them up to date each time the alarms open and removes past dates; a holiday removed from the list is not put back. Regional days are not included: add them by hand. The speaker keeps 120 days at most (60 on an older agent).

**Snooze key** (in the alarms card): tick the remote key that snoozes a ringing alarm —
**AUX**, **Thumbs up** or **Thumbs down** — then **Save the snooze key**. Outside an alarm,
a thumbs key does nothing and AUX switches to the AUX input as usual. A thumbs key that
already carries another action (sleep timer, bass…) says so; ticking it replaces that
action, and the app says so first. Only the boxes you change are written: an action set
elsewhere on another key stays. A key that carries a saved group is refused by the
speaker, which says why. A thumb ticked here no longer adds Spotify songs to your Liked Songs.

**Spotify & Deezer**: **Open** shows a page for the speaker that receives the commands.
There is no sign-in in the app: the Spotify account reaches the speaker when you pick it in
Spotify (the entry ending in "(STR)"), and a new Deezer sign-in is not possible without the
Bose cloud. The page says which Spotify account is on the speaker (and whether Spotify
refuses it), opens Spotify, shows the Deezer state (**Check again**, **Disconnect**, after a
confirmation), plays a Deezer link — pasted, or shared from the Deezer app with **Share →
SoundReborn Remote** — and keeps what's playing on a key, Spotify or Deezer playlists
included. Deezer needs STR 1.9.0 or later; it is still in beta in STR. The page also mentions the remote's thumbs keys: while STR's Spotify plays, thumbs up adds the song to your Liked Songs and thumbs down removes it. In the Deezer card, **Vote at Deezer** opens the ST Reborn idea in the Deezer Community, with the steps to vote and comment: only Deezer can open new sign-ins again.

With STR 1.10.0 or later, the **Deezer around the home** card shows every STR speaker and its Deezer login: it works, has none, Deezer refuses it, or the speaker does not answer; and whether it uses the same account as the page's speaker. **Copy here** sends the login this speaker keeps to a speaker on the same account whose Deezer does not work; **Copy to all that need it** does it for all of them. When Deezer refuses the current login and STR keeps an older one for the same account, **Use the older login** puts it back.

**Battery** (SoundTouch Portable, STR agent 1.10.2 or later): the selected speaker's charge, the **Beep when the battery is low** box (the speaker beeps at 20 % and again at 10 %, only while on), saved as soon as you tap it, and **Try the beep**, which shows the warning and beeps at once.

**Library – keys** (STR agent 1.17.0): a key holding a music-library folder or a playlist usually resumes where it stopped. With **Always start at the first track**, every press starts from the beginning (a random track with shuffle on). The setting applies to the selected speaker and is saved as soon as the box is touched.

**Search**: the network scan, and manual entry by IP address. Discovery asks mDNS first
and only sweeps the subnet if that finds nothing. The sweep is restricted to private
address ranges, so it never reaches a mobile network or a VPN tunnel.

**Known speakers**: the remembered list. **Use** switches to one, **✕** forgets it. A
speaker marked **"No STR — ready for installation"** answers fine but has no agent; an
explanatory block then appears further down, with a link to the STR project site.

A speaker whose agent is older than version 1.8.0 brings up a similar block, **STR
agent too old**, and its card in the Play tab reads "too old".

**STR agent: new version**: at most once a day, when Settings opens, the app reads the
latest STR agent version from GitHub. When known speakers have an older agent, a card
names them, with **What's new** and **Later** (the card comes back with the next version),
and their card in the Play tab shows "1.9.1 available". The agent is updated with the STR
app on a computer. The **Check automatically** box of the **Update** card also turns this
off.

**Diagnostics**: *Query the speaker* reports on the **selected** speaker — name, model,
device ID, firmware version, the agent with its port and its version read live on both
17008 and 8888, the state of notifications, the bass range, the list of recognised API
endpoints, and what each known speaker declares about the current zone. This is the
information to attach to a problem report. *Clear the logo cache* forces station images
to be downloaded again.

**Restart the speaker** (under *Query the speaker*, STR agent 1.15.0): after confirmation, the agent restarts the whole speaker — about a minute without sound — or, when the speaker cannot restart safely, only the agent, in a few seconds. The question says which. Refused while the agent is updating.

**Backup**: one file with everything that can be lost. First what only lives on the
phone — the local presets, the kept texts of the voice message and the app settings
(language, theme, **Check automatically**, message volume, known speakers); an update keeps
them, an uninstall erases them, including the one Android requires before installing an
APK signed with another key. Then what the STR agent keeps for the selected speaker — keys
1 to 12 (a Spotify key with its playlist), alarms, start and maximum volumes, the snooze key
and the display settings. The card names the speaker included; without a speaker with the
STR agent, only the app is backed up.

Scenes are part of the saved settings; on restore, the missing ones are added (eight at most).

**Save to a file** creates the file and opens sharing (Drive, e-mail, Files…). **Restore
from a file…** first says what it will do, then, after confirmation: the file's presets and
texts that are missing are added, without replacing or deleting anything; its settings
replace the app's, and its speakers are added to the list; the speaker part goes onto the
selected speaker — which also copies one speaker onto another. The keys in the file replace
the speaker's, the others stay; its alarms are replaced; without a second row on the target,
keys 7 to 12 are skipped; maximum volume and display are only written if the target speaker
handles them. The report says what was restored and what the speaker refused. The permanent
group is not saved. A Spotify key only plays if the speaker is signed in to the same Spotify
account. Files from earlier versions (favourites only or speaker only) restore too.

**Update** (version installed from GitHub): at every launch, the app asks GitHub
whether a newer version is published; the **Check automatically** box turns that off.
**Check now** does it on request. When there is one, a banner also appears in the Play
tab (**What's new**, **Later**, **Install**). **Later** hides it until the next launch. **Install** downloads the APK, checks that it
has exactly the size and SHA-256 fingerprint published on GitHub, then opens Android's
installer, where you confirm. The first time, Android asks you to allow SoundReborn Remote
to install apps. Android refuses to install over an APK signed with another key: a test
build started from Visual Studio is not updated this way.

**Support SoundReborn Remote**: **Buy a coffee on Ko-fi** opens the page
[ko-fi.com/bnoitdev](https://ko-fi.com/bnoitdev) in the browser. The donation is made on the
Ko-fi website; nothing is unlocked in return, the app stays the same for everyone. This
card is not in the Google Play version.

**About**: the app's logo and version, the developer (name and contact address, which
opens in the mail app); tapping a logo shows it in large, credit to the STR project with a link to its site in
the chosen language, and the legal notices. The text about the STR project unfolds when you tap its title. To the right of the developer, a QR code opens the latest version's GitHub page on another device, to download the APK there; a tap shows it large. It is not in the Google Play version.

---

## 9. Gestures

**Swiping horizontally** moves to the next or previous tab: Play → Presets → Sources →
Groups → Settings. The gesture must be brisk; a slow drag is not read as a tab change.

A swipe that starts **on a slider** is taken by the slider: that is deliberate, otherwise
the volume would become impossible to set. Start the gesture on a neutral area.

**Long press on the app icon** (Android launcher): **All standby** puts every known speaker
with the STR agent on standby — a speaker without the agent is left alone, because its
only standby command would switch it on if it were off —, then come the first two
**scenes** and **Key 1** to **Key 3** (on the selected speaker), four shortcuts in all;
without scenes, the three keys. The app opens on the Play tab and says what was done.
These shortcuts can be dropped on the home screen.

---

## 10. What to do if…

**The scan finds no speaker.**
Check that the phone is on the same Wi-Fi as the speakers, not on the guest network nor
on mobile data. Some routers isolate devices from one another — the setting is usually
called *AP isolation* or *client mode*. If you know the IP address, enter it by hand in
Settings.

**The speaker appears but nothing responds.**
It is probably in deep standby. Wake it with the power button on the Play tab, or press a
physical key on the speaker.

**A preset does nothing.**
An empty key has nothing to start. Check too that the speaker is not switched off.

**No station logos are shown.**
Clear the logo cache in the diagnostics. If it persists for one particular station, its
own image server is the cause.

**The agent version is missing on a speaker.**
Either the agent is not installed there, or it is too old to publish its version number.
Run the scan again.

**The group will not form.**
Both speakers must be on and reachable. If one of them has no STR agent, grouping falls
back to the firmware, which is less reliable and sometimes refuses without a message.

**The app is in the wrong language.**
Settings → Language. Your choice overrides the phone's language.

**The Record button is greyed out.**
The message under the title gives the reason: nothing is playing, the source is not an
internet radio, or the stream address of this station is unknown. Start the station again
from a preset or the directory, then reopen the Sources tab.

**The speaker does not play the voice message.**
The message under the card says why. If the speaker did not come to fetch it, the Wi-Fi
probably isolates devices (guest network). A press that is too short sends nothing: keep
your finger on the button while you speak. The read text needs internet access on the
speaker. When a message did not go out, **Try again**, next to the reason, sends it again as it is,
without recording it again.

**My local presets disappeared after an update.**
A normal update keeps them. They disappear when the app has been uninstalled — Android
requires it to go from a version signed with another key, for example from a test build
started from Visual Studio to the published version. Export them first in Settings →
**Backup**, then import the file.

---

## 11. Known limits

- **No treble control.** The speaker's API exposes none.
- **The app does not install the STR agent.** That requires system access to the speaker
  and a reboot; it is the job of the STR tool for PC or Mac.
- **Agent version: 1.15.0 recommended, 1.8.0 at least.** Below 1.15.0, the banner in the Play tab says what is missing.
- **Spotify is driven from Spotify**, through Spotify Connect.
- **Listening to the library on the device** stops when you leave its page: no listening with the screen off, and no lock-screen controls, yet.
- **Android only.** There is no iOS version.
- **The second row, the sleep timer and “keep what's playing” need a recent STR agent.**
  On an older agent these commands do not appear or are refused.
- **Stereo pairs.** The app neither creates nor undoes a stereo pair. A pair cannot
  lead a group; with an STR agent 1.6.3 or later it can join one started on another
  speaker.
- **Recording: internet radios only**, 5 minutes at most per recording, 10 recordings
  kept.
- **Copying the keys: STR agent 1.6.5 or later** on the source speaker.
- **Like and Dislike: STR agent 1.8.1 or later.** The song goes to the Spotify account the
  speaker is logged in with.
- **Renaming and clearing keys: STR agent 1.8.0 or later; the song of a Spotify key: 1.8.2
  or later.**
- **Voice message on a whole group: STR agent 1.15.0 or later.** The read text goes
  through Google's voice: it leaves your network, and the speaker needs internet access.
- **Local presets: radios only**, kept on this phone.
- **Spotify: no moving within the track.** The progress bar can be read, but neither the
  STR agent nor the Bose firmware can skip forward or back within a Spotify track.
  Previous and next stay under **Controls**.
- **Shuffle and repeat: STR agent 1.10.0 or later**, and only while STR's Spotify plays.
- **Public holidays: national only**, worked out by the app; days of a region, canton or state are added by hand.
- **Shuffle and repeat for a folder:** only while a music-library folder plays on the speaker. **Moving within a track:** a music-library track, while it plays.
- **Deezer around the home: STR agent 1.10.0 or later.**
- **Portable battery: STR agent 1.10.2 or later.**
- **Stereo pair: two SoundTouch 10, with the STR agent on both.** Renaming a pair needs agent 1.16.0; **Always start at the first track**, agent 1.17.0.
- **Shared files**: the phone serves them itself. If Android stops the app (playback notification turned off, aggressive battery saving), playback stops during the current track.
- **Widget**: it does not update by itself; changes made elsewhere (remote control, another phone) only show at the next read.
- **Scenes: eight at most**, kept on this phone (and in the backup); another phone does not see them.
- **Spotify links, a Spotify playlist in a scene or moved to another speaker: STR agent 1.15.0 or later**, with a Spotify Premium account on the speaker. A single song cannot be started this way.
- **Quick Settings tile**: play/pause only.

---

## 12. Notices

SoundReborn Remote is a personal project, released under the MIT licence.

It is **neither produced nor endorsed by Bose Corporation**. "Bose" and "SoundTouch" are
trademarks of Bose Corporation, named here only to indicate compatibility.

It is **independent of the STR project**: not built, maintained or supported by it.
Problems with this app should be reported
[on its own repository](https://github.com/ben240374/SoundRebornRemote/issues), not to
the STR project.

The **STR (SoundTouch Reborn)** agent is the work of Jens Roggenfelder
([JRpersonal](https://github.com/JRpersonal/streborn)) — <https://st-reborn.de>. Without
it, this app would have nothing to control.

The station directory is provided by [radio-browser.info](https://www.radio-browser.info).

The code was written with Claude (Anthropic).

To support the app: <https://ko-fi.com/bnoitdev>.
