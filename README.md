# SoundReborn Remote

*English below · [Version française](#version-française)*

Android remote for Bose SoundTouch speakers, written in C# with .NET MAUI.
It talks to the speaker directly over the local network: no account, no cloud,
no service in between.

<p align="center">
  <a href="https://github.com/ben240374/SoundRebornRemote/releases/latest/download/SoundRebornRemote.apk"><img src="https://img.shields.io/badge/Download-APK%20for%20Android-2f7ff0?style=for-the-badge&logo=android&logoColor=white" alt="Download the APK for Android" /></a>
  <a href="https://github.com/ben240374/SoundRebornRemote/releases/latest"><img src="https://img.shields.io/github/v/release/ben240374/SoundRebornRemote?label=version&color=2f7ff0" alt="Latest version" /></a>
  <a href="https://github.com/ben240374/SoundRebornRemote/releases"><img src="https://img.shields.io/github/downloads/ben240374/SoundRebornRemote/total?label=downloads&color=2f7ff0" alt="Downloads" /></a>
</p>

**Just want the app?** [Download the APK](https://github.com/ben240374/SoundRebornRemote/releases/latest/download/SoundRebornRemote.apk) (the latest release, always), open it on
an Android 7.0 or newer phone or tablet and allow the installation when Android asks. No need
for the source code. Release notes and the manuals in PDF are on the
[latest release page](https://github.com/ben240374/SoundRebornRemote/releases/latest). Once installed, the app checks GitHub for new versions itself.

> A personal project, unaffiliated with Bose Corporation. "Bose" and "SoundTouch" are
> trademarks of Bose Corporation, named here only to state what hardware this works with.
>
> **This application is independent of the STR project**: it is not developed, maintained
> or supported by it. Report problems with this app
> [here](https://github.com/ben240374/SoundRebornRemote/issues), not to the STR project.

## Features

**Play tab**
- Volume, mute, standby and bass; play, pause, next and previous track; what is playing, with its artwork — during a Spotify key, the song, the artist and the cover (STR agent 1.8.2 or later), and the name of a playlist started from the Spotify app (STR agent 1.11.0 or later); on an internet radio, the song the station announces.
- The six presets with their station logos and key names, and the second row of six (a key pressed twice), with the number of keys it holds.
- Keep what is playing on a key; sleep timer for the speaker or the whole group.
- *Group with*: one tap adds a speaker to the group or removes it, with the progress shown in place; asks first when the speaker you add is playing something else.
- Like or dislike the Spotify song that is playing (STR agent 1.8.1 or later); shuffle and repeat while STR's Spotify plays (STR agent 1.10.0 or later).
- Mute in a group: every speaker, the main one included, goes to volume 0 and gets its own level back on the second tap; with STR agent 1.15.0, one request to the agent mutes the whole group. A stereo pair shows under its own name.
- Speaker cards: a dot under the speaker icon shows whether each speaker is on (green) or in standby (grey); a newer STR agent version shows in dark red; a SoundTouch Portable shows its battery charge, in red when low (STR agent 1.10.2 or later). The Wi-Fi signal of each speaker shows as one to four arcs, or an RJ45 network socket for a cable, read on the speaker's own firmware.
- Voice message: hold the round button to talk and release it to send, or type a text the speaker reads with Google's voice (up to ten texts kept), at an announcement volume of your choice; the speaker plays it, then goes back to what it was playing. In a group, with STR agent 1.15.0, the message can play on every speaker of the group.
- *What was that song?*: the songs the radios announced (artist and title), with the time and the station, kept on the phone; a tap searches Spotify, Deezer or YouTube, or copies the title. When nothing is announced, a button opens Shazam.
- *Move to another speaker*: a radio, a music-library folder or a Spotify playlist (STR agent 1.15.0 on the target) carries on on another STR speaker, and the first one goes to standby.
- Scenes, under the presets: one tap recalls which speakers play, what they play (a key, a station, a Spotify playlist, or what was playing) and at what volume, with the other speakers on standby and a sleep timer if wanted; kept from what is playing now or built in an editor; eight at most, the first two also in the app icon shortcuts.
- The phone's volume keys set the speaker while the app is open.
- Screen mode: what the speaker plays, full screen, for a phone or tablet standing on a shelf: the time, cover, title, artist and source; under the titles, a small volume dial (a tap makes it large to turn it) and previous, play/pause and next (track on Spotify, Deezer, the library or Bluetooth; preset 1 to 12 otherwise). A tap away from the buttons shows the closing cross for a few seconds. The screen stays on and goes black after 1 to 15 minutes without a touch; a tap wakes it. In Settings: both delays, titles left, centred or right in landscape, and the time and speaker name shown or hidden.
- A known speaker whose STR agent is older than 1.15.0 (the version this release is made for) gets an amber banner naming it, what will not work on it and how to update; nothing is blocked above 1.8.0.

**Presets tab**
- Internet station search (radio-browser.info), as in the STR desktop app: name, country, language, genre chips (two of them chosen for the country), sort (popularity, plays, trend, name, bitrate), minimum bitrate, working stations only, streams the speaker can play, pasted stream address, "Show more", and a link to add a missing station to the directory.
- Listen to a station on the phone or tablet before playing it on the speaker: an open result line offers "📱 ▶ Listen on this phone" and "🔊 Play on <speaker>", which cannot be mistaken for one another.
- A small speaker on the keys (*Once*, *Twice*), on *Local* and *★ STR* plays the station on the phone first, with Media3 (ExoPlayer); up to three tries if it fails — the later ones through a local relay that opens the stream itself — and the message shows right in the listening bar.
- Assign a station to any of the twelve keys.
- Rename or clear a key; reorder the keys of each row (1 to 6, 7 to 12): long-press a key and drag it onto another, each key showing what it will hold, or use arrows; the speaker's own keys follow (STR agent 1.8.0 or later). The keys are read again every 20 seconds while they are on screen, so a change made from another phone shows by itself.
- *Local* presets kept on the phone, as many as you like, in the order you choose (drag and drop, or arrows): the radio that is playing, a station from the search or a pasted address, whose name and address can be changed; started on any STR speaker.
- Copy all the keys to another STR speaker, or to all of them (STR agent 1.6.5 or later).
- STR favourites (*★ STR* button next to *Local*, also in the Play tab), the starred stations of the STR desktop app, shared by every STR speaker: play one, put it on a key or in *Local*, add a station from the search or what is playing, remove one (recent STR agent). Reorder them by drag and drop or arrows; the order reaches every STR speaker and the desktop app.

**Sources tab**
- Bluetooth, AUX and the speaker's own sources; play any stream address.
- Bluetooth pairing mode in one tap, and forgetting every paired device after confirmation (on a speaker with Bluetooth).
- Listening history, replayed the right way: a station, a library track, a whole album, or a Spotify playlist, album or artist (STR agent 1.15.0).
- Music library: the music on your network servers (Synology, FRITZ!Box, Plex…) or on the speaker's USB stick, browsed through the STR agent, with the servers the speaker sees enabled in one tap; a track or a whole folder on the speaker, or a track on the phone itself, with pause, progress and the next track of the folder. Shuffle and repeat (folder, track) while a folder plays on the speaker; a slider to move within a library track, on the speaker and on the phone. A track in a folder plays that track and then the rest of the folder.
- Record the internet radio that is playing (up to 5 minutes) on the phone; keep the last 10, play them back with a counter and a slider to move within them, share them (WhatsApp, e-mail…) or delete them, even when no speaker is reachable.

**Groups tab**
- Multi-room groups, including permanent groups that re-form on the next play.
- Whole-group volume, per-speaker volume, levelling in one tap.
- Safeguards: asks before replacing a saved permanent group; a stereo pair is never asked to lead a group.
- Stereo pair of two SoundTouch 10 (the selected one on the left, the other on the right): create it with a name, rename it on both speakers (STR agent 1.16.0), undo it; checked on both speakers before it is reported.

**Settings tab**
- The selected speaker first, then language and theme, control from the phone, then its start volume, display and alarms; the longer sections (language and theme, control from the phone, start volume, display, alarms, Spotify & Deezer, backup) fold away behind an arrow and are all folded again at every launch.
- Alarms of each speaker: time on the phone's clock dial, days (with Mon → Fri, Weekend and Every day shortcuts), key, volume, automatic switch-off, snooze. Changes made in other STR apps are kept. Fade in (STR agent 1.13.0 or later). Days without alarms: a date, a period with chosen weekdays, and the national public holidays of eleven countries, kept up to date.
- Snooze key: choose which remote key (AUX, thumbs up, thumbs down) snoozes a ringing alarm; actions set elsewhere on other keys are kept.
- Start volume: the level the speaker takes when it is switched on.
- Rename the selected speaker; "&", "<" and ">" are replaced, since the speaker's firmware cannot handle them.
- Library – keys: a key holding a music-library folder or a playlist starts at the first track at every press, instead of where it stopped (STR agent 1.17.0).
- Battery of a SoundTouch Portable: charge, low-battery beep on or off, and a test of the warning (STR agent 1.10.2 or later).
- Spotify & Deezer page: the Spotify account on the speaker, Deezer state (check again, disconnect), play a Deezer link, keep what plays on a key; with STR 1.10.0 or later, the Deezer login of every speaker around the home, copied to another speaker on request, and the older login put back when Deezer refuses the new one; a reminder of the remote's thumbs keys (Liked Songs), and a link to vote for the ST Reborn idea in the Deezer Community.
- One backup file: the local presets, kept texts and app settings (language, theme, update check, message volume, known speakers, scenes), plus the selected speaker's keys 1 to 12, alarms, start and maximum volumes, snooze key and display settings; restored after one confirmation, on the same speaker or onto another one.
- Update from GitHub: at every launch the app looks for a newer release (can be turned off; *Later* hides the banner until the next launch); *Install* downloads the APK, checks its size and SHA-256 fingerprint against GitHub, then opens Android's installer. Not in the Google Play build.
- In About, a QR code to the latest release on GitHub: another device scans it and downloads the APK. Not in the Google Play build.
- Speaker discovery (mDNS, then a network sweep) or manual address; flags speakers without the STR agent or with an agent older than 1.8.0, and those whose agent is older than the latest STR release on GitHub (read at most once a day).
- Speaker display: the current track always, or for 10 s at each change (STR agent 1.15.0).
- Restart the speaker (or only its agent, when a full restart is not safe), after confirmation (STR agent 1.15.0).
- Interface in English, French, German, Dutch, Spanish and Italian; light or dark theme; diagnostics.

**Outside the app**
- Playback notification when you leave the app while the speaker plays: what is playing with its artwork, previous, play/pause, next, also on the lock screen; the phone's volume keys then set the speaker, screen off included (`MediaSession` with remote volume).
- Home-screen widget: the controlled speaker, what it plays, keys 1 to 6 with their names, volume − and +, play/pause; works without opening the app.
- *Share → SoundReborn Remote* from a file or music app: one or more audio files of the phone play on the speaker over Wi-Fi (the phone serves them, the STR agent plays them as a queue); a shared stream address plays as a station; a shared Spotify playlist, album or artist starts on the speaker with its own Spotify account (STR agent 1.15.0).
- Quick Settings tile: play/pause of the controlled speaker, lit while it plays.
- App icon shortcuts (long press): all standby, the first two scenes, keys 1 to 3.

**Everywhere**
- Commands follow the group's master, because the master is what plays.
- Swipe between tabs. No account, no cloud.
- Long press on the app icon: *All standby* (every speaker with the STR agent) and keys 1 to 3 of the selected speaker.

## Thanks to STR

When Bose shut down its cloud on 6 May 2026, SoundTouch speakers lost most of what made
them useful. **[STR — SoundTouch Reborn](https://st-reborn.de/)**, by
**Jens Roggenfelder ([JRpersonal](https://github.com/JRpersonal/streborn))**, is the agent
that runs on the speaker itself and gives back what the cloud provided. This application
does nothing more than talk to it: without his work it would have nothing to control.

The agent is not redistributed here, and this application does not install it — that is
done with the STR tool for PC or Mac. It simply flags speakers that do not have it yet.

## Screens

<p align="center">
  <img src="docs/images/01-lecture.jpg" width="30%" alt="Play tab" />
  <img src="docs/images/03-preselections.jpg" width="30%" alt="Presets tab" />
  <img src="docs/images/05-groupes.jpg" width="30%" alt="Groups tab" />
</p>
<p align="center">
  <img src="docs/images/07-reglages-enceintes.jpg" width="30%" alt="Speaker settings" />
  <img src="docs/images/04-sources.jpg" width="30%" alt="Sources tab" />
  <img src="docs/images/06-reglages.jpg" width="30%" alt="Settings tab" />
</p>
<p align="center"><em>IP addresses and account names replaced with example values.</em></p>

## User manual

**[Project site →](https://ben240374.github.io/SoundRebornRemote/)** — the manual reads
better there.

In the repository: [English](docs/manual/en.md) · [Français](docs/manual/fr.md) ·
[Deutsch](docs/manual/de.md) · [Nederlands](docs/manual/nl.md) · [Español](docs/manual/es.md) · [Italiano](docs/manual/it.md)

Installation, screen by screen, gestures, troubleshooting and known limits. PDF versions,
attached to the latest release: [English](https://github.com/ben240374/SoundRebornRemote/releases/latest/download/SoundRebornRemote-manual-en.pdf) · [Français](https://github.com/ben240374/SoundRebornRemote/releases/latest/download/SoundRebornRemote-manual-fr.pdf) ·
[Deutsch](https://github.com/ben240374/SoundRebornRemote/releases/latest/download/SoundRebornRemote-manual-de.pdf) · [Nederlands](https://github.com/ben240374/SoundRebornRemote/releases/latest/download/SoundRebornRemote-manual-nl.pdf) · [Español](https://github.com/ben240374/SoundRebornRemote/releases/latest/download/SoundRebornRemote-manual-es.pdf) · [Italiano](https://github.com/ben240374/SoundRebornRemote/releases/latest/download/SoundRebornRemote-manual-it.pdf).

## What the application controls

| Feature | Where | How it is done |
|---|---|---|
| Volume, mute, standby/power | Play tab | `POST :8090/volume`, `MUTE` / `POWER` keys, or `PUT :8888/api/box/volume` |
| Play / pause / next / previous | Play tab | `POST :8888/api/pause` `…/resume` `…/next` `…/prev`, falling back to `POST :8090/key` |
| Bass | Play tab | `POST :8090/bass`, range read from `/bassCapabilities` |
| Presets 1 to 6 | Presets tab | `POST :8888/api/play/<slot>`, falling back to the `PRESET_n` key; a key the agent marks `row2Key` in `GET :8888/api/box/presets` (station on the double press only) shows as empty |
| Second preset row (keys pressed twice, slots 7 to 12) | Play and Presets tabs | `POST :8888/api/play/<slot>` — agent only, shown when `/api/agent/version` reports `presetRows` |
| Keeping what is playing on a key | Play tab | `POST :8888/api/box/save-playing` |
| Like / Dislike the Spotify song that is playing | Play tab | `POST :8888/api/spotify/liked` — shown only when `/api/agent/version` reports `spotifyLiked` and Spotify plays |
| Song, artist and cover during a Spotify key | Play tab | `GET :8888/api/stream/title` — `track`, `artist`, `art` (agent 1.8.2), read again every 5 s while the key plays |
| Song of an internet radio | Play tab | `GET :8888/api/stream/title` — `title` split at the first " - " into artist and song, read again every 5 s |
| Voice message (recorded clip or text read aloud) | Play tab | `POST :8888/api/announce` — `url` of an AAC clip (with silent lead-in) the phone serves over HTTP for the time the agent fetches it, or `text` and `lang` (Google voice); optional `volume` |
| Voice message on the whole group | Play tab | `POST :8888/api/announce` with `"group": true` (agent 1.15.0) |
| Group mute in one request | Play tab | `POST :8888/api/box/zone/mute` `{"muted": …}` (agent 1.15.0); members that did not follow are muted through their volume |
| Spotify playlist, album or artist (shared link, scene, move, history) | Play and Sources tabs | `POST :8888/api/spotify/play` `{"uri": …}`, then `GET /api/spotify/play` for the outcome (agent 1.15.0) |
| Scenes | Play tab | the calls above in order: key or `POST /api/play` or `/api/spotify/play`, `POST /api/box/zone` (not permanent), `PUT /api/box/volume`, `POST /api/box/power`, `POST /api/box/sleep`; kept on the phone |
| Restart the speaker or its agent | Settings tab | `GET/POST :8888/api/box/restart` (agent 1.15.0) |
| Track on the display: always, or 10 s at each change | Settings tab | `POST :8888/api/box/display-track` with `brief` (agent 1.15.0) |
| *Local* presets kept on the phone | Play and Presets tabs | stored in the app's preferences; started with `POST :8888/api/play` |
| Battery of a SoundTouch Portable, low-battery beep | Play and Settings tabs | `GET :8888/api/box/battery`, `PUT :8888/api/box/battery` `{"warnTone"}` / `{"test":true}` (agent 1.10.2) |
| Shuffle and repeat of STR's Spotify | Play tab | `GET/POST :8888/api/spotify/playmode` — shown when `/api/agent/version` reports `spotifyPlayModes` and STR's Spotify plays |
| Deezer around the home, copying a login, older login | Spotify & Deezer page | `GET :8888/api/deezer/household`, `POST :8888/api/deezer/copy`, `POST :8888/api/deezer/use-older` (agent 1.10.0) |
| Asking before grouping a speaker that plays something else | Play tab | its `GET :8090/now_playing`, compared by source and stream address |
| Sleep timer | Play tab | `GET/POST/DELETE :8888/api/box/sleep` |
| Alarms of the selected speaker (time, days, key, volume, fade in, switch-off, snooze, days without alarms) | Settings tab | `GET/PUT :8888/api/alarms` with `rev`; on `409` the user's change is applied again to the current document |
| Start volume | Settings tab | `GET/POST :8888/api/box/start-volume` |
| Snooze key (AUX, thumbs up, thumbs down) | Settings tab | `GET/PUT :8888/api/keyactions` — the document is read again just before saving and only the keys the user changed are written |
| Speaker backup and restore (keys, alarms, start and maximum volumes, snooze key, display) | Settings tab | `GET :8888/api/presets`, `/api/alarms`, `/api/box/start-volume`, `/api/box/max-volume`, `/api/keyactions`, `/api/box/display-*`; restore with `PUT :8888/api/presets` (whole set), `PUT /api/alarms` with the target's `rev`, then the others |
| Shortcuts on the app icon (*All standby*, keys 1 to 3) | Android launcher | `POST :8888/api/box/power` `{"on":false}` on each speaker with the agent; `POST :8888/api/play/<slot>` |
| Now playing, artwork, source | everywhere | WebSocket `:8080` (subprotocol `gabbo`), falling back to `GET /now_playing` |
| Sources, Bluetooth, AUX | Sources tab | `GET :8090/sources`, `POST :8090/select`, `PUT :8888/api/box/source` |
| Bluetooth pairing mode, forgetting paired devices | Sources tab | `GET :8090/enterBluetoothPairing`, `GET :8090/clearBluetoothPaired` |
| Stereo pair (create, rename, undo) | Groups tab | `POST :8888/api/box/zone` with `"stereo": true` and `"name"`, `POST :8888/api/box/zone/stereo-name` on both speakers (agent 1.16.0), `DELETE :8888/api/box/zone?stereo=1`; the pair document is relayed to the partner with `POST/DELETE :8888/api/marge/group` when the agent could not reach it |
| Renaming the speaker | Settings tab | `PUT :8888/api/box/name`, falling back to `POST :8090/name` without the agent |
| Library keys from the first track | Settings tab | `GET/PUT :8888/api/box/folder-keys-from-top` (agent 1.17.0) |
| Playing an arbitrary URL | Sources tab | `POST :8888/api/play` |
| Recording the internet radio that plays (5 min, last 10 kept, play, share, delete) | Sources tab | stream address from `GET :8888/api/recent`, the STR presets or `now_playing`; the phone opens the station's own stream, never the agent's relay; Android foreground service |
| Listening history, replayed by kind (station, library track, whole album) | Sources tab | `GET :8888/api/recent`, then `POST :8888/api/play` or `POST :8888/api/queue/replay-card` |
| Music library: servers, folders, a track or a folder on the speaker | Library page (Sources tab) | `GET/POST :8888/api/box/mediaservers` (servers the speaker sees, enable one), `GET :8888/api/library/servers`, `GET :8888/api/library/browse?udn=&id=&start=`, `POST :8888/api/play` with `mime`, `POST :8888/api/library/play-folder`, `POST :8888/api/queue` (a track of the folder, then the rest) |
| Music library on the phone | Library page | the track's own address on the media server, played with Media3 (ExoPlayer), moved with its own seek |
| Shuffle and repeat of a library folder playing on the speaker | Play tab | `GET :8888/api/queue` (shown while `active`), `POST :8888/api/queue/shuffle {"on"}`, `POST :8888/api/queue/repeat {"mode":"off"/"all"/"one"}` |
| Moving within a library track on the speaker | Play tab | `GET :8888/api/position` (slider only when `seekable`), `POST :8888/api/seek {"positionSec"}` |
| Speaker on or in standby | Play tab | `GET :8090/now_playing` of each known speaker, about every 30 s |
| Wi-Fi or cable of each speaker | Play tab | `GET :8090/networkInfo`, and `GET :8090/netStats` for a coprocessor speaker (newer SoundTouch 20, 30, Portable), about every 5 minutes |
| Multi-room groups | Groups tab | `POST :8888/api/box/zone`, falling back to `POST :8090/setZone` |
| Per-speaker volume in a group | Play and Groups tabs | `GET/POST :8888/api/box/zone/volume` |
| Speaker discovery | Settings tab | mDNS (`_streborn._tcp`, `_soundtouch._tcp`), falling back to a `/24` sweep on `GET :8090/info` |
| Switching speakers | Play tab | cards at the top of the screen, with model and agent version |
| STR agent version | Play and Settings tabs | `GET :8888/api/agent/version` — below 1.8.0 the agent is flagged "too old" and group changes are refused |
| Station search | Presets tab | radio-browser.info, queried by the application itself |
| Assigning a station to a key (1 to 12) | Presets tab | `PUT :8888/api/presets/{slot}` |
| Renaming or clearing a key | Presets tab | `PATCH :8888/api/presets/{slot}` with `{"name"}`, `DELETE :8888/api/presets/{slot}` |
| Copying all keys to another speaker, or to all | Presets tab | `POST :8888/api/box/preset-copy` (agent 1.6.5 or later) |
| STR favourites | Presets tab | `GET`, `POST`, `DELETE :8888/api/favorites`, `POST :8888/api/favorites/order` (never `PUT`, which is the desktop app's sync) |
| Latest STR agent release | Settings and Play tabs | `GET https://api.github.com/repos/JRpersonal/streborn/releases/latest`, at most once a day |
| Interface language | Settings tab | EN, FR, DE, NL, ES, IT — applied immediately, no restart |
| Light or dark theme | Settings tab | System, Light or Dark — switches immediately |
| Swipe navigation | everywhere | horizontal gesture recognised in `MainActivity`, without touching scrolling |
| Speakers without the STR agent | Settings tab | flagged, pointing to the official installer |

Two APIs are used, and the application picks on its own:

- **The native firmware API, port 8090, XML.** Always present. It remains the reference
  for bass, sources and keys.
- **The STR agent API (SoundTouch Reborn), port 8888 or 17008, JSON.** Present only if
  you installed the agent. It is preferred whenever it answers: it wakes the speaker, it
  can play an arbitrary URL, and it replaces what the Bose cloud did before it shut down
  on 6 May 2026.

Port 17008 is tried first: on BCO chassis (SoundTouch Portable, some ST20s), the network
chipset accepts incoming connections only on that port, redirected internally to 8888.

### What the API does not allow

- **No treble control.** The SoundTouch firmware exposes only `/bass`. There is no
  `/treble` equivalent on any model. The Play tab says so.
- **`POST :8090/speaker` is dead.** That endpoint (announcements, text to speech)
  validated an application key against the Bose cloud and now returns `403 unsupported
  device`. The application uses the agent's `POST /api/play` instead.
- **Spotify cannot be browsed from here.** With the STR agent the speaker is a Spotify
  Connect endpoint again: you pick the speaker in the Spotify app, and transport (pause,
  next) then answers from the Play tab. Browsing your Spotify catalogue would need the
  Spotify API and a developer account, which is another project.

## Requirements

- **Visual Studio 2022** (17.12 or newer) with the *.NET Multi-platform App UI
  development* workload. It installs the Android SDK and OpenJDK.
- **.NET 10 SDK**. If you only have 9 or 8, change these lines:
  - `src/SoundReborn.Core/SoundReborn.Core.csproj` → `<TargetFramework>net9.0</TargetFramework>`
  - `src/SoundRebornRemote.App/SoundRebornRemote.App.csproj` → `<TargetFrameworks>net9.0-android</TargetFrameworks>`
  - and in the same file, `Microsoft.Extensions.Logging.Debug` at version `9.0.0`.
- An Android 7.0 or newer phone, **on the same Wi-Fi as the speakers**.

From the command line, if you prefer:

```powershell
dotnet workload install maui-android
dotnet restore
dotnet build src\SoundRebornRemote.App\SoundRebornRemote.App.csproj -f net10.0-android
```

## Building the APK

From Visual Studio: pick the **Release** configuration, your phone over USB debugging or
an emulator, then `Build > Publish`.

From the command line:

```powershell
dotnet publish src\SoundRebornRemote.App\SoundRebornRemote.App.csproj -f net10.0-android -c Release
```

The debug-signed APK lands in
`src\SoundRebornRemote.App\bin\Release\net10.0-android\publish\`.
For sideloading, that file is enough: copy it to the phone and allow installation from
an unknown source. The APKs of the GitHub releases are signed with the project's own key,
so a self-built debug APK cannot update over them (and the other way round): uninstall
first.

To sign with your own key, pass the keystore on the command line rather than writing it
into the `.csproj` — passwords do not belong in a versioned file:

```powershell
dotnet publish src\SoundRebornRemote.App\SoundRebornRemote.App.csproj -f net10.0-android -c Release `
  -p:AndroidKeyStore=true `
  -p:AndroidSigningKeyStore=mykey.keystore `
  -p:AndroidSigningKeyAlias=soundreborn `
  -p:AndroidSigningKeyPass='<password>' `
  -p:AndroidSigningStorePass='<password>'
```

Single quotes matter in PowerShell: `$` is expanded inside a bare or double-quoted string.

**Google Play build.** Add `-p:Store=play -p:AndroidPackageFormat=aab`: the bundle leaves out the
update from GitHub and the `REQUEST_INSTALL_PACKAGES` permission, which Google Play forbids
for an app that updates itself. See [docs/google-play.md](docs/google-play.md).

## First run

1. Start the app, go to **Settings**, tap **Scan the local network**.
   Discovery asks mDNS first and only sweeps the subnet if that finds nothing. A few
   seconds either way.
2. Tap **Use** on the speaker you want. It is remembered: next time the app reconnects
   on its own.
3. If nothing is found, type the IP address by hand (field just below). Usual causes:
   phone on mobile data, isolated guest network, or client isolation enabled on the router.
4. **Diagnostics** shows the model, the firmware version, the STR agent and its version,
   the WebSocket state, the real bass range of the model, and what each speaker says
   about the current zone.

## Code layout

```
SoundRebornRemote.sln
├── src/SoundReborn.Core/                 headless library, reusable
│   ├── BoseApiClient.cs                  firmware API :8090 (XML)
│   ├── StrApiClient.cs                   STR agent API :8888 / :17008 (JSON)
│   ├── GabboSocket.cs                    WebSocket :8080, real-time notifications
│   ├── SpeakerDiscovery.cs               mDNS first, subnet sweep as fallback
│   ├── MdnsProbe.cs                      raw DNS-SD probe, QU bit set
│   ├── RadioBrowserClient.cs             radio-browser.info directory, mirrors and filters
│   ├── SpeakerDevice.cs                  façade: picks STR or firmware, handles fallbacks
│   ├── RemoteKey.cs                      key enumeration and protocol names
│   ├── QuickRemote.cs                    one-shot commands for the widget, notification and tile
│   ├── PlaybackTransfer.cs               moving what plays to another speaker
│   ├── PresetReorder.cs                  reordering the keys in the agent's store
│   ├── Sharing/                          files shared from the phone, served over HTTP
│   ├── Internal/XmlParsing.cs            reading and building XML bodies
│   ├── Recording/                        radio recording: stream address, copy, file library
│   └── Models/                           data models
└── src/SoundRebornRemote.App/            MAUI Android application
    ├── MauiProgram.cs                    dependency injection
    ├── AppShell.xaml                     the five tabs
    ├── Services/                         SpeakerManager, ZoneLocator, ArtworkCache,
    │                                     ThemeService, Localization, Debouncer,
    │                                     RecordingService
    ├── ViewModels/                       one per tab, plus alarms, recordings, key copy
    │                                     and Spotify like; MVVM with CommunityToolkit
    ├── Views/                            the XAML pages
    └── Platforms/Android/                manifest, permissions, cleartext traffic,
                                          recording foreground service and player,
                                          playback notification, widget, Quick Settings
                                          tile, share target
```

`SoundReborn.Core` depends on nothing but the framework. You can reference it as-is from
a WinForms, WPF or console project to drive the speakers from a PC — it is the same code.

## Implementation notes worth a word

**The WebSocket requires the `gabbo` subprotocol.** Without it the firmware refuses the
handshake with no usable error. It also closes an idle connection after about five
minutes, hence `KeepAliveInterval`, `KeepAliveTimeout` and the backing-off reconnect in
`GabboSocket`.

**A key press takes two requests.** `POST /key` expects `state="press"` then
`state="release"`. Sending only the first leaves the key held down on the speaker.

**Sliders are debounced.** A drag produces dozens of values per second and the firmware's
HTTP server locks up if you send them all. `Debouncer` keeps only the last after 220 ms of
silence, and `PlayerViewModel` ignores volume notifications for 1.5 s after a local action
— otherwise the slider jumps under your finger when the echo comes back.

**A timeout is never treated as a refusal.** Every fallback from the agent to a firmware
key press is guarded by `catch (Exception ex) when (IsDefiniteRefusal(ex))`, which admits
only `SpeakerException` and `HttpRequestException`. `POWER` and `PLAY_PAUSE` are toggles:
a request that arrived but whose answer was lost would otherwise switch the speaker off
instead of on.

**Every call carries its own budget.** The shared `HttpClient` runs on
`Timeout.InfiniteTimeSpan`, and each call sets its own deadline through a linked
`CancellationTokenSource` — 8 seconds for ordinary calls, 25 for those that wake a
speaker. One client-wide timeout cannot serve both, and the shorter always wins.

**The master of a zone is found, not assumed.** The app used to take the speaker it was
connected to for the master of its group. That holds for a group you just formed and
fails as soon as you switch to a slave. `ZoneLocator` asks the speaker itself, then the
other known speakers if it says nothing, because whoever leads a group always describes
it. Commands then follow the master, since the master is what is playing.

**`/api/box/zone/volume` describes the zone only from the master's side**, and the
firmware's `/getZone` member list varies by chassis — on a slave the `master` attribute
can be present with an empty member list. Membership is therefore keyed on the `master`
attribute, with the member list as a supplement.

**`/api/status` returns XML, not JSON.** The agent relays the firmware's `now_playing`
body as-is behind a micro-cache. That is deliberate on the agent side, which is why
`StrApiClient.GetStatusAsync` parses XML where the rest of the class parses JSON.

**Logos are downloaded by the application, not by the Image control.** That is
`Services/ArtworkCache.cs`. These images are hosted by the stations themselves: expired or
self-signed certificates, cascading redirects, servers that refuse a request without a
browser User-Agent, dead hosts. Android's image loader then fails silently — no error, no
image, an empty tile. Downloading them ourselves gives control over the header, the
timeout, the maximum size and certificate tolerance; we check the file's magic number,
because a server that announces `image/png` and returns an HTML error page is common; and
the image stays available offline on the next start. The second, more tolerant HTTP client
is used only after a TLS failure of the first: what goes through it is a public logo, no
user data.

**Preset artwork is remembered, and never wiped by a failed read.** A call that times out
returned an empty list and the grid went blank although it had just displayed correctly.
`PresetsViewModel` replaces an image only with another image — never with nothing — keeps
the last known URL per key in the preferences, and distinguishes "nothing came back" from
"both reads failed", leaving the grid alone in the second case.

**Station search queries radio-browser directly.** The STR agent no longer serves
`/api/radio/*`: since v0.8 it does not even compile the radio-browser client, the desktop
application queries the service. `RadioBrowserClient` does the same, with the same
hard-coded mirror list and the same switch on first error — the official server discovery
itself goes through a mirror, so it falls over at the same time. The "Bose-compatible"
filter follows the desktop client's rule: HLS accepted (the agent converts it), MP3 / AAC
/ AAC+ / MPEG accepted, unknown codec allowed through, Ogg / Opus / FLAC excluded.

**Both themes live in the styles.** No view references a raw colour: everything goes
through a style or an `AppThemeBinding`, and `ThemeService` only sets `UserAppTheme`. That
is what makes the light/dark switch immediate, without reloading a single page.

**Translations are a C# table, not .resx files.** No designer-generated file to keep in
sync, and adding a language is one more column in the `Add()` calls of
`Services/Localization.cs`. Labels are pushed into the application's resource dictionary
and consumed with `{DynamicResource L_...}`, so a language change is immediate. Code uses
`Localization.Get("key")`.

**Source comments are in French.** The author's working language. The public API names,
the models and this document are in English.

## Possible extensions

- Listening to the music library on the phone with the screen off, with controls on the lock screen.
- Storing a preset from the phone (`POST :8090/storePreset`).
- Announcements with playback resume (the agent's `POST :17008/api/announce`).

## Sources

- Native firmware API: the Bose SoundTouch Web API documentation and the
  community-maintained endpoint inventory.
- Agent API, ports, firmware behaviour: `docs/CONTROL-API.md`, `docs/AUTOMATION.md` and
  `docs/ARCHITECTURE.md` in the `JRpersonal/streborn` repository.

## Support

The app is free, with no ads and no data collection. If it is useful to you, a coffee helps
it keep improving: <https://ko-fi.com/bnoitdev>. Nothing is unlocked in return.

## Licence

MIT — see [LICENSE](LICENSE).

Trademark notices, the credit to STR and the support scope are in [NOTICE.md](NOTICE.md).

---
---

# Version française

Télécommande Android pour enceintes Bose SoundTouch, écrite en C# avec .NET MAUI.
Elle parle directement à l'enceinte sur le réseau local : aucun compte, aucun cloud,
aucun service intermédiaire.

<p align="center">
  <a href="https://github.com/ben240374/SoundRebornRemote/releases/latest/download/SoundRebornRemote.apk"><img src="https://img.shields.io/badge/T%C3%A9l%C3%A9charger-l%27APK%20Android-2f7ff0?style=for-the-badge&logo=android&logoColor=white" alt="Télécharger l'APK pour Android" /></a>
  <a href="https://github.com/ben240374/SoundRebornRemote/releases/latest"><img src="https://img.shields.io/github/v/release/ben240374/SoundRebornRemote?label=version&color=2f7ff0" alt="Dernière version" /></a>
</p>

**Tu veux juste l'application ?** [Télécharge l'APK](https://github.com/ben240374/SoundRebornRemote/releases/latest/download/SoundRebornRemote.apk) (toujours la dernière version),
ouvre-le sur un téléphone ou une tablette Android 7.0 ou plus récent et autorise
l'installation quand Android le demande. Pas besoin du code source. Les notes de version et
les manuels en PDF sont sur la [page de la dernière version](https://github.com/ben240374/SoundRebornRemote/releases/latest). Une fois installée,
l'application cherche elle-même les nouvelles versions sur GitHub.

> Projet personnel, sans lien avec Bose Corporation. « Bose » et « SoundTouch » sont des
> marques de Bose Corporation, citées ici uniquement pour indiquer la compatibilité.
>
> **Cette application est indépendante du projet STR** : elle n'est ni développée, ni
> maintenue, ni prise en charge par lui. Signalez les problèmes rencontrés avec elle
> [ici](https://github.com/ben240374/SoundRebornRemote/issues), pas au projet STR.

## Fonctions

**Onglet Lecture**
- Volume, sourdine, marche/veille et graves ; lecture, pause, piste suivante et précédente ; ce qui joue, avec sa pochette — pendant une touche Spotify, le morceau, l'artiste et la pochette (agent STR 1.8.2 ou plus récent), et le nom d'une playlist lancée depuis l'application Spotify (agent STR 1.11.0 ou plus récent) ; sur une radio internet, le morceau que la station annonce.
- Les six présélections avec le logo des stations et le nom des touches, et la seconde rangée de six (touche pressée deux fois), avec le nombre de touches qu'elle porte.
- Garder ce qui joue sur une touche ; minuterie de sommeil pour l'enceinte ou tout le groupe.
- *Grouper avec* : un appui ajoute une enceinte au groupe ou l'en retire, avec l'avancement affiché sur place ; demande d'abord quand l'enceinte ajoutée joue autre chose.
- « J'aime » ou « Je n'aime pas » sur le titre Spotify en cours (agent STR 1.8.1 ou plus récent) ; lecture aléatoire et répétition pendant que le Spotify de STR joue (agent STR 1.10.0 ou plus récent).
- Sourdine en groupe : chaque enceinte, la principale comprise, passe à un volume de 0 et retrouve son propre niveau au second appui ; avec l'agent STR 1.15.0, une seule demande à l'agent coupe tout le groupe. Une paire stéréo s'affiche sous son nom.
- Cartes des enceintes : une pastille sous le haut-parleur dit si chaque enceinte est allumée (verte) ou en veille (grise) ; une version plus récente de l'agent STR s'affiche en rouge foncé ; une SoundTouch Portable montre sa charge, en rouge quand elle est faible (agent STR 1.10.2 ou plus récent). Le signal Wi-Fi de chaque enceinte s'affiche en un à quatre arcs, ou une prise réseau RJ45 pour un câble, lu sur le firmware de l'enceinte.
- Message vocal : maintenir le bouton rond pour parler et le relâcher pour envoyer, ou un texte que l'enceinte lit avec la voix de Google (dix textes gardés au plus), au volume d'annonce choisi ; l'enceinte le joue, puis reprend ce qu'elle jouait. Dans un groupe, avec l'agent STR 1.15.0, le message peut passer sur chaque enceinte du groupe.
- *C'était quoi cette chanson ?* : les morceaux annoncés par les radios (artiste et titre), avec l'heure et la station, gardés dans le téléphone ; un appui cherche dans Spotify, Deezer ou YouTube, ou copie le titre. Quand rien n'est annoncé, un bouton ouvre Shazam.
- *Passer à une autre enceinte* : une radio, un dossier de la bibliothèque ou une playlist Spotify (agent STR 1.15.0 sur l'enceinte d'arrivée) continue sur une autre enceinte STR, et la première se met en veille.
- Ambiances, sous les présélections : un appui rappelle quelles enceintes jouent, ce qu'elles jouent (une touche, une station, une playlist Spotify, ou ce qui jouait) et à quel volume, avec les autres enceintes en veille et une minuterie si on le veut ; gardées depuis ce qui joue ou composées dans un éditeur ; huit au plus, les deux premières aussi dans les raccourcis de l'icône.
- Les touches de volume du téléphone règlent l'enceinte quand l'application est ouverte.
- Mode écran : ce que joue l'enceinte, en plein écran, pour un téléphone ou une tablette posé sur un meuble : l'heure, la pochette, le titre, l'artiste et la source ; sous les titres, une petite molette de volume (un appui l'agrandit pour la tourner) et précédent, lecture/pause et suivant (morceau sur Spotify, Deezer, la bibliothèque ou le Bluetooth ; présélection de 1 à 12 sinon). Un appui hors boutons montre quelques secondes la croix qui ferme. L'écran reste allumé et passe au noir après 1 à 15 minutes sans toucher ; un appui le rallume. Dans Réglages : les deux délais, les titres à gauche, au centre ou à droite en paysage, l'heure et le nom de l'enceinte affichés ou non.
- Une enceinte connue dont l'agent STR est antérieur à 1.15.0 (la version pour laquelle cette version est faite) est signalée par un bandeau ambre : son nom, ce qui ne marchera pas et comment mettre à jour ; rien n'est bloqué au-dessus de 1.8.0.

**Onglet Présélections**
- Recherche de stations internet (radio-browser.info), comme dans l'application PC de STR : nom, pays, langue, pastilles de genres (dont deux choisies pour le pays), tri (popularité, écoutes, tendance, nom, débit), débit minimal, stations en service uniquement, flux que l'enceinte sait lire, adresse de flux collée, « Voir plus », et un lien pour ajouter à l'annuaire une station qui manque.
- Écoute d'une station sur le téléphone ou la tablette avant de la diffuser sur l'enceinte : une ligne de résultat ouverte propose « 📱 ▶ Écouter sur ce téléphone » et « 🔊 Diffuser sur <enceinte> », impossibles à confondre.
- Un petit haut-parleur sur les touches (*Une fois*, *Deux fois*), sur *Local* et *★ STR* fait d'abord jouer la station sur le téléphone, avec Media3 (ExoPlayer) ; jusqu'à trois essais en cas d'échec — les derniers par un relais local qui ouvre lui-même le flux — et le message s'affiche dans la barre d'écoute même.
- Affectation d'une station à l'une des douze touches.
- Renommer ou effacer une touche ; ranger les touches de chaque rangée (1 à 6, 7 à 12) : appui long sur une touche puis glisser sur une autre, chaque touche disant ce qu'elle portera, ou par flèches ; les touches de l'enceinte suivent (agent STR 1.8.0 ou plus récent). Les touches se relisent toutes les 20 secondes tant qu'elles sont à l'écran : un changement fait depuis un autre téléphone apparaît de lui-même.
- Présélections *Local* gardées dans le téléphone, en nombre libre et dans l'ordre choisi (glisser-déposer ou flèches) : la radio qui joue, une station de la recherche ou une adresse collée, dont le nom et l'adresse se modifient ; lancées sur n'importe quelle enceinte STR.
- Copie de toutes les touches vers une autre enceinte STR, ou vers toutes (agent STR 1.6.5 ou plus récent).
- Favoris STR (bouton *★ STR* à côté de *Local*, aussi dans l'onglet Lecture), les stations étoilées de l'application STR sur ordinateur, partagés par toutes les enceintes STR : en lancer un, le mettre sur une touche ou dans *Local*, ajouter une station de la recherche ou ce qui joue, en retirer un (agent STR récent). Rangés par glisser-déposer ou flèches ; l'ordre arrive sur toutes les enceintes STR et dans l'application sur ordinateur.

**Onglet Sources**
- Bluetooth, AUX et les sources de l'enceinte ; lecture de n'importe quelle adresse de flux.
- Mode appairage Bluetooth d'un appui, et oubli de tous les appareils appairés après confirmation (sur une enceinte qui a le Bluetooth).
- Historique d'écoute, relancé comme il faut : une station, une piste de bibliothèque, un album entier, ou une playlist, un album ou un artiste Spotify (agent STR 1.15.0).
- Bibliothèque musicale : la musique de tes serveurs du réseau (Synology, FRITZ!Box, Plex…) ou de la clé USB de l'enceinte, parcourue par l'agent STR, avec les serveurs que l'enceinte voit activés d'un appui ; une piste ou tout un dossier sur l'enceinte, ou une piste sur le téléphone même, avec pause, avancement et morceau suivant du dossier. Aléatoire et répétition (dossier, morceau) pendant qu'un dossier joue sur l'enceinte ; une boule pour avancer ou reculer dans un morceau de la bibliothèque, sur l'enceinte et sur le téléphone. Une piste d'un dossier joue cette piste puis la suite du dossier.
- Enregistrement sur le téléphone de la radio internet qui joue (5 minutes au plus) ; les 10 derniers enregistrements se réécoutent, avec un compteur et une barre pour s'y déplacer, se partagent (WhatsApp, e-mail…) ou se suppriment, même sans enceinte joignable.

**Onglet Groupes**
- Groupes multi-pièces, y compris les groupes permanents qui se reforment à la lecture suivante.
- Volume de tout le groupe, volume par enceinte, mise à niveau en un appui.
- Garde-fous : confirmation avant de remplacer un groupe permanent enregistré ; une paire stéréo n'est jamais appelée à diriger un groupe.
- Paire stéréo de deux SoundTouch 10 (la sélectionnée à gauche, l'autre à droite) : création avec un nom, renommage sur les deux enceintes (agent STR 1.16.0), suppression ; vérifiée sur les deux enceintes avant d'être annoncée.

**Onglet Réglages**
- L'enceinte sélectionnée d'abord, puis la langue et le thème, le contrôle depuis le téléphone, puis son volume de départ, son écran et ses réveils ; les rubriques longues (langue et thème, contrôle depuis le téléphone, volume de départ, écran, réveils, Spotify & Deezer, sauvegarde) se replient derrière une flèche et sont toutes repliées à chaque lancement.
- Réveils de chaque enceinte : heure sur le cadran du téléphone, jours (raccourcis Lun → Ven, Week-end, Tous les jours), touche, volume, arrêt automatique, répétition. Les modifications faites dans les autres applications STR sont conservées. Montée progressive (agent STR 1.13.0 ou plus récent). Jours sans réveil : une date, une période avec les jours de la semaine choisis, et les jours fériés nationaux de onze pays, tenus à jour.
- Touche de répétition : la touche de la télécommande (AUX, pouce levé, pouce baissé) qui répète un réveil qui sonne ; les actions réglées ailleurs sur les autres touches sont gardées.
- Volume de départ : le niveau que prend l'enceinte quand on l'allume.
- Renommer l'enceinte sélectionnée ; « & », « < » et « > » sont remplacés, car le firmware de l'enceinte ne les supporte pas.
- Bibliothèque – touches : une touche qui porte un dossier de la bibliothèque musicale ou une liste de lecture repart du premier morceau à chaque appui, au lieu de reprendre là où elle s'était arrêtée (agent STR 1.17.0).
- Batterie d'une SoundTouch Portable : charge, bip de batterie faible activé ou non, et essai de l'avertissement (agent STR 1.10.2 ou plus récent).
- Page Spotify & Deezer : le compte Spotify présent sur l'enceinte, l'état de Deezer (vérifier à nouveau, déconnecter), un lien Deezer à faire jouer, garder ce qui joue sur une touche ; avec STR 1.10.0 ou plus récent, la connexion Deezer de chaque enceinte de la maison, copiée vers une autre enceinte à la demande, et l'ancienne connexion remise quand Deezer refuse la nouvelle ; un rappel des touches pouce de la télécommande (Titres likés), et un lien pour voter pour l'idée ST Reborn dans la communauté Deezer.
- Une seule sauvegarde : les présélections *Local*, les textes gardés et les réglages de l'application (langue, thème, vérification des mises à jour, volume des messages, enceintes connues, ambiances), plus, pour l'enceinte sélectionnée, les touches 1 à 12, les réveils, les volumes de départ et maximum, la touche de répétition et les réglages de l'écran ; restaurée après une seule confirmation, sur la même enceinte ou sur une autre.
- Mise à jour depuis GitHub : à chaque lancement, l'application cherche une version plus récente (désactivable ; *Plus tard* cache la bannière jusqu'au prochain lancement) ; *Installer* télécharge l'APK, vérifie sa taille et son empreinte SHA-256 auprès de GitHub, puis ouvre l'installateur d'Android. Absent de la version Google Play.
- Dans À propos, un QR code vers la dernière version sur GitHub : un autre appareil le scanne et télécharge l'APK. Absent de la version Google Play.
- Découverte des enceintes (mDNS, puis balayage du réseau) ou adresse manuelle ; signale les enceintes sans agent STR ou avec un agent antérieur à 1.8.0, et celles dont l'agent est plus ancien que la dernière version de STR sur GitHub (lue au plus une fois par jour).
- Écran de l'enceinte : le titre en cours toujours, ou 10 s à chaque changement (agent STR 1.15.0).
- Redémarrer l'enceinte (ou son agent seul, quand un redémarrage complet n'est pas sûr), après confirmation (agent STR 1.15.0).
- Interface en français, anglais, allemand, néerlandais, espagnol et italien ; thème clair ou foncé ; diagnostic.

**Hors de l'application**
- Notification de lecture quand tu quittes l'application pendant que l'enceinte joue : ce qui joue avec sa pochette, précédent, lecture/pause, suivant, aussi sur l'écran verrouillé ; les touches de volume du téléphone règlent alors l'enceinte, écran éteint compris (`MediaSession` avec volume à distance).
- Widget de l'écran d'accueil : l'enceinte pilotée, ce qu'elle joue, les touches 1 à 6 avec leur nom, volume − et +, lecture/pause ; il marche sans ouvrir l'application.
- *Partager → SoundReborn Remote* depuis une application de fichiers ou de musique : un ou plusieurs fichiers audio du téléphone jouent sur l'enceinte en Wi-Fi (le téléphone les sert, l'agent STR les joue en file) ; l'adresse d'un flux partagée joue comme une station ; une playlist, un album ou un artiste Spotify partagé démarre sur l'enceinte avec son propre compte Spotify (agent STR 1.15.0).
- Tuile des réglages rapides : lecture/pause de l'enceinte pilotée, allumée pendant la lecture.
- Raccourcis de l'icône (appui long) : tout en veille, les deux premières ambiances, touches 1 à 3.

**Partout**
- Les commandes suivent le maître du groupe, puisque c'est lui qui diffuse.
- Navigation par glissement entre les onglets. Aucun compte, aucun cloud.
- Appui long sur l'icône de l'application : *Tout en veille* (chaque enceinte avec l'agent STR) et touches 1 à 3 de l'enceinte sélectionnée.

## Grâce à STR

Quand Bose a coupé son cloud le 6 mai 2026, les enceintes SoundTouch ont perdu
l'essentiel de leur usage. **[STR — SoundTouch Reborn](https://st-reborn.de/fr/)**, de
**Jens Roggenfelder ([JRpersonal](https://github.com/JRpersonal/streborn))**, est l'agent
qui tourne sur l'enceinte elle-même et lui rend ce que le cloud assurait. Cette
application ne fait que lui parler : sans son travail, elle n'aurait rien à piloter.

L'agent n'est pas redistribué ici, et cette application ne l'installe pas — l'installation
se fait avec l'outil STR pour PC ou Mac. Elle signale simplement les enceintes qui ne
l'ont pas encore.

## Aperçu

<p align="center">
  <img src="docs/images/01-lecture.jpg" width="30%" alt="Page Lecture" />
  <img src="docs/images/03-preselections.jpg" width="30%" alt="Page Présélections" />
  <img src="docs/images/05-groupes.jpg" width="30%" alt="Page Groupes" />
</p>
<p align="center">
  <img src="docs/images/07-reglages-enceintes.jpg" width="30%" alt="Réglages des enceintes" />
  <img src="docs/images/04-sources.jpg" width="30%" alt="Page Sources" />
  <img src="docs/images/06-reglages.jpg" width="30%" alt="Page Réglages" />
</p>
<p align="center"><em>Adresses IP et noms de comptes remplacés par des valeurs d'exemple.</em></p>

## Manuel d'utilisation

**[Site du projet →](https://ben240374.github.io/SoundRebornRemote/)** — le manuel s'y lit
plus confortablement.

Dans le dépôt : [Français](docs/manual/fr.md) · [English](docs/manual/en.md) ·
[Deutsch](docs/manual/de.md) · [Nederlands](docs/manual/nl.md) · [Español](docs/manual/es.md) · [Italiano](docs/manual/it.md)

Installation, écran par écran, gestes, dépannage et limites connues. Les versions PDF,
jointes à la dernière release : [Français](https://github.com/ben240374/SoundRebornRemote/releases/latest/download/SoundRebornRemote-manual-fr.pdf) · [English](https://github.com/ben240374/SoundRebornRemote/releases/latest/download/SoundRebornRemote-manual-en.pdf) ·
[Deutsch](https://github.com/ben240374/SoundRebornRemote/releases/latest/download/SoundRebornRemote-manual-de.pdf) · [Nederlands](https://github.com/ben240374/SoundRebornRemote/releases/latest/download/SoundRebornRemote-manual-nl.pdf) · [Español](https://github.com/ben240374/SoundRebornRemote/releases/latest/download/SoundRebornRemote-manual-es.pdf) · [Italiano](https://github.com/ben240374/SoundRebornRemote/releases/latest/download/SoundRebornRemote-manual-it.pdf).

## Ce que l'application pilote

| Fonction | Où | Comment c'est obtenu |
|---|---|---|
| Volume, sourdine, marche/veille | onglet Lecture | `POST :8090/volume`, touches `MUTE` / `POWER`, ou `PUT :8888/api/box/volume` |
| Lecture / pause / suivant / précédent | onglet Lecture | `POST :8888/api/pause` `…/resume` `…/next` `…/prev`, repli sur `POST :8090/key` |
| Graves | onglet Lecture | `POST :8090/bass`, plage lue dans `/bassCapabilities` |
| Présélections 1 à 6 | onglet Présélections | `POST :8888/api/play/<slot>`, repli sur la touche `PRESET_n` ; une touche que l'agent marque `row2Key` dans `GET :8888/api/box/presets` (station sur le double appui seulement) s'affiche vide |
| Seconde rangée de touches (pressées deux fois, emplacements 7 à 12) | onglets Lecture et Présélections | `POST :8888/api/play/<slot>` — agent seul, affichée quand `/api/agent/version` annonce `presetRows` |
| Garder ce qui joue sur une touche | onglet Lecture | `POST :8888/api/box/save-playing` |
| « J'aime » / « Je n'aime pas » sur le titre Spotify en cours | onglet Lecture | `POST :8888/api/spotify/liked` — affiché seulement quand `/api/agent/version` annonce `spotifyLiked` et que Spotify joue |
| Morceau, artiste et pochette pendant une touche Spotify | onglet Lecture | `GET :8888/api/stream/title` — `track`, `artist`, `art` (agent 1.8.2), relu toutes les 5 s tant que la touche joue |
| Morceau d'une radio internet | onglet Lecture | `GET :8888/api/stream/title` — `title` coupé au premier « - » en artiste et morceau, relu toutes les 5 s |
| Message vocal (clip enregistré ou texte lu) | onglet Lecture | `POST :8888/api/announce` — `url` d'un clip AAC (précédé de silence) que le téléphone sert en HTTP le temps que l'agent le télécharge, ou `text` et `lang` (voix de Google) ; `volume` facultatif |
| Message vocal sur tout le groupe | onglet Lecture | `POST :8888/api/announce` avec `"group": true` (agent 1.15.0) |
| Sourdine d'un groupe en une demande | onglet Lecture | `POST :8888/api/box/zone/mute` `{"muted": …}` (agent 1.15.0) ; les membres qui n'ont pas suivi passent par leur volume |
| Playlist, album ou artiste Spotify (lien partagé, ambiance, passage, historique) | onglets Lecture et Sources | `POST :8888/api/spotify/play` `{"uri": …}`, puis `GET /api/spotify/play` pour le résultat (agent 1.15.0) |
| Ambiances | onglet Lecture | les appels ci-dessus, dans l'ordre : touche, ou `POST /api/play`, ou `/api/spotify/play`, `POST /api/box/zone` (non permanent), `PUT /api/box/volume`, `POST /api/box/power`, `POST /api/box/sleep` ; gardées dans le téléphone |
| Redémarrer l'enceinte ou son agent | onglet Réglages | `GET/POST :8888/api/box/restart` (agent 1.15.0) |
| Titre sur l'écran : toujours, ou 10 s à chaque changement | onglet Réglages | `POST :8888/api/box/display-track` avec `brief` (agent 1.15.0) |
| Présélections *Local* gardées dans le téléphone | onglets Lecture et Présélections | rangées dans les préférences de l'application ; lancées par `POST :8888/api/play` |
| Batterie d'une SoundTouch Portable, bip de batterie faible | onglets Lecture et Réglages | `GET :8888/api/box/battery`, `PUT :8888/api/box/battery` `{"warnTone"}` / `{"test":true}` (agent 1.10.2) |
| Lecture aléatoire et répétition du Spotify de STR | onglet Lecture | `GET/POST :8888/api/spotify/playmode` — proposées quand `/api/agent/version` annonce `spotifyPlayModes` et que le Spotify de STR joue |
| Deezer dans la maison, copie d'une connexion, ancienne connexion | page Spotify & Deezer | `GET :8888/api/deezer/household`, `POST :8888/api/deezer/copy`, `POST :8888/api/deezer/use-older` (agent 1.10.0) |
| Question avant de grouper une enceinte qui joue autre chose | onglet Lecture | son `GET :8090/now_playing`, comparé par source et adresse du flux |
| Minuterie de sommeil | onglet Lecture | `GET/POST/DELETE :8888/api/box/sleep` |
| Réveils de l'enceinte sélectionnée (heure, jours, touche, volume, montée progressive, arrêt, répétition, jours sans réveil) | onglet Réglages | `GET/PUT :8888/api/alarms` avec `rev` ; sur un `409`, la modification de l'utilisateur est refaite sur le document actuel |
| Volume de départ | onglet Réglages | `GET/POST :8888/api/box/start-volume` |
| Touche de répétition (AUX, pouce levé, pouce baissé) | onglet Réglages | `GET/PUT :8888/api/keyactions` — le document est relu juste avant l'enregistrement et seules les touches changées par l'utilisateur sont écrites |
| Sauvegarde et restauration d'une enceinte (touches, réveils, volumes de départ et maximum, touche de répétition, écran) | onglet Réglages | `GET :8888/api/presets`, `/api/alarms`, `/api/box/start-volume`, `/api/box/max-volume`, `/api/keyactions`, `/api/box/display-*` ; restauration par `PUT :8888/api/presets` (jeu entier), `PUT /api/alarms` avec la `rev` de la cible, puis le reste |
| Raccourcis de l'icône (*Tout en veille*, touches 1 à 3) | lanceur d'Android | `POST :8888/api/box/power` `{"on":false}` sur chaque enceinte avec agent ; `POST :8888/api/play/<slot>` |
| Titre en cours, pochette, source | partout | WebSocket `:8080` (sous-protocole `gabbo`), repli sur `GET /now_playing` |
| Sources, Bluetooth, AUX | onglet Sources | `GET :8090/sources`, `POST :8090/select`, `PUT :8888/api/box/source` |
| Mode appairage Bluetooth, oubli des appareils appairés | onglet Sources | `GET :8090/enterBluetoothPairing`, `GET :8090/clearBluetoothPaired` |
| Paire stéréo (création, renommage, suppression) | onglet Groupes | `POST :8888/api/box/zone` avec `"stereo": true` et `"name"`, `POST :8888/api/box/zone/stereo-name` sur les deux enceintes (agent 1.16.0), `DELETE :8888/api/box/zone?stereo=1` ; le document de la paire est relayé à la partenaire par `POST/DELETE :8888/api/marge/group` quand l'agent n'a pas pu la joindre |
| Renommer l'enceinte | onglet Réglages | `PUT :8888/api/box/name`, sinon `POST :8090/name` sans agent |
| Touches de la bibliothèque au premier morceau | onglet Réglages | `GET/PUT :8888/api/box/folder-keys-from-top` (agent 1.17.0) |
| Lecture d'une URL quelconque | onglet Sources | `POST :8888/api/play` |
| Enregistrement de la radio internet qui joue (5 min, 10 derniers gardés, écoute, partage, suppression) | onglet Sources | adresse du flux tirée de `GET :8888/api/recent`, des présélections STR ou de `now_playing` ; le téléphone ouvre le flux de la station elle-même, jamais le relais de l'agent ; service Android au premier plan |
| Historique d'écoute, relancé selon sa nature (station, piste, album entier) | onglet Sources | `GET :8888/api/recent`, puis `POST :8888/api/play` ou `POST :8888/api/queue/replay-card` |
| Bibliothèque musicale : serveurs, dossiers, une piste ou un dossier sur l'enceinte | page Bibliothèque (onglet Sources) | `GET/POST :8888/api/box/mediaservers` (serveurs vus par l'enceinte, en activer un), `GET :8888/api/library/servers`, `GET :8888/api/library/browse?udn=&id=&start=`, `POST :8888/api/play` avec `mime`, `POST :8888/api/library/play-folder`, `POST :8888/api/queue` (une piste du dossier, puis la suite) |
| Bibliothèque musicale sur le téléphone | page Bibliothèque | l'adresse même du morceau sur le serveur, lue par Media3 (ExoPlayer), déplacée par son propre seek |
| Aléatoire et répétition d'un dossier de la bibliothèque qui joue sur l'enceinte | onglet Lecture | `GET :8888/api/queue` (proposées pendant `active`), `POST :8888/api/queue/shuffle {"on"}`, `POST :8888/api/queue/repeat {"mode":"off"/"all"/"one"}` |
| Avancer ou reculer dans un morceau de la bibliothèque sur l'enceinte | onglet Lecture | `GET :8888/api/position` (boule seulement si `seekable`), `POST :8888/api/seek {"positionSec"}` |
| Enceinte allumée ou en veille | onglet Lecture | `GET :8090/now_playing` de chaque enceinte connue, environ toutes les 30 s |
| Wi-Fi ou câble de chaque enceinte | onglet Lecture | `GET :8090/networkInfo`, et `GET :8090/netStats` pour une enceinte à coprocesseur (SoundTouch 20 récente, 30, Portable), environ toutes les 5 minutes |
| Groupes multi-pièces | onglet Groupes | `POST :8888/api/box/zone`, repli sur `POST :8090/setZone` |
| Volume par enceinte du groupe | onglets Lecture et Groupes | `GET/POST :8888/api/box/zone/volume` |
| Découverte des enceintes | onglet Réglages | mDNS (`_streborn._tcp`, `_soundtouch._tcp`), repli sur le balayage du `/24` sur `GET :8090/info` |
| Bascule d'une enceinte à l'autre | onglet Lecture | cartes en haut de l'écran, avec modèle et version de l'agent |
| Version de l'agent STR | onglets Lecture et Réglages | `GET :8888/api/agent/version` — sous 1.8.0, l'agent est signalé « trop ancien » et les modifications de groupe sont refusées |
| Recherche de stations | onglet Présélections | radio-browser.info, interrogé directement par l'application |
| Affectation à une touche (1 à 12) | onglet Présélections | `PUT :8888/api/presets/{slot}` |
| Renommer ou effacer une touche | onglet Présélections | `PATCH :8888/api/presets/{slot}` avec `{"name"}`, `DELETE :8888/api/presets/{slot}` |
| Copie de toutes les touches vers une autre enceinte, ou vers toutes | onglet Présélections | `POST :8888/api/box/preset-copy` (agent 1.6.5 ou plus récent) |
| Favoris STR | onglet Présélections | `GET`, `POST`, `DELETE :8888/api/favorites`, `POST :8888/api/favorites/order` (jamais `PUT`, réservé à la synchronisation de l'application sur ordinateur) |
| Dernière version de l'agent STR | onglets Réglages et Lecture | `GET https://api.github.com/repos/JRpersonal/streborn/releases/latest`, au plus une fois par jour |
| Langue de l'interface | onglet Réglages | FR, EN, DE, NL, ES, IT — changement immédiat, sans redémarrage |
| Thème clair ou foncé | onglet Réglages | Système, Clair ou Foncé — bascule immédiate |
| Navigation par balayage | partout | geste horizontal reconnu dans `MainActivity`, sans toucher au défilement |
| Enceintes sans agent STR | onglet Réglages | signalées, avec renvoi vers l'outil d'installation officiel |

Deux API sont utilisées, et l'application choisit toute seule :

- **L'API native du firmware, port 8090, en XML.** Toujours présente. C'est elle qui
  reste la référence pour les graves, les sources et les touches.
- **L'API de l'agent STR (SoundTouch Reborn), port 8888 ou 17008, en JSON.** Présente
  seulement si tu as installé l'agent. Elle est préférée quand elle répond : elle gère
  le réveil de l'enceinte, elle sait jouer une URL arbitraire, et elle remplace ce que
  le cloud Bose faisait avant son arrêt le 6 mai 2026.

Le port 17008 est testé en premier : sur les châssis BCO (SoundTouch Portable, certaines
ST20), le chipset réseau n'accepte de connexion entrante que sur ce port, redirigé vers
le 8888 en interne.

### Ce que l'API ne permet pas

- **Pas de réglage d'aigus.** Le firmware SoundTouch n'expose que `/bass`. Il n'y a pas
  d'équivalent `/treble`, sur aucun modèle. L'onglet Lecture le signale.
- **`POST :8090/speaker` est mort.** Ce point de terminaison (annonces, synthèse vocale)
  validait une clé applicative auprès du cloud Bose et renvoie désormais `403 unsupported
  device`. L'application passe par `POST /api/play` de l'agent à la place.
- **Spotify ne se pilote pas depuis ici.** Avec l'agent STR, l'enceinte redevient un point
  Spotify Connect : tu choisis l'enceinte dans l'application Spotify, et le transport
  (pause, suivant) répond ensuite depuis l'onglet Lecture. Parcourir ton catalogue Spotify
  demanderait l'API Spotify et un compte développeur, ce qui est un autre projet.

## Prérequis

- **Visual Studio 2022** (17.12 ou plus récent) avec la charge de travail
  *Développement .NET Multiplateforme pour applications mobiles (.NET MAUI)*.
  Elle installe le SDK Android et OpenJDK.
- **SDK .NET 10**. Si tu n'as que le 9 ou le 8, change les deux lignes suivantes :
  - `src/SoundReborn.Core/SoundReborn.Core.csproj` → `<TargetFramework>net9.0</TargetFramework>`
  - `src/SoundRebornRemote.App/SoundRebornRemote.App.csproj` → `<TargetFrameworks>net9.0-android</TargetFrameworks>`
  - et dans le même fichier, `Microsoft.Extensions.Logging.Debug` en version `9.0.0`.
- Un téléphone Android 7.0 ou plus récent, **sur le même Wi-Fi que les enceintes**.

En ligne de commande, si tu préfères :

```powershell
dotnet workload install maui-android
dotnet restore
dotnet build src\SoundRebornRemote.App\SoundRebornRemote.App.csproj -f net10.0-android
```

## Construire l'APK

Depuis Visual Studio : sélectionne la configuration **Release**, ton téléphone en débogage
USB ou un émulateur, puis `Générer > Publier`.

En ligne de commande :

```powershell
dotnet publish src\SoundRebornRemote.App\SoundRebornRemote.App.csproj -f net10.0-android -c Release
```

L'APK signé en debug sort dans
`src\SoundRebornRemote.App\bin\Release\net10.0-android\publish\`.
Pour une installation hors Play Store, ce fichier suffit : transfère-le sur le téléphone
et autorise l'installation depuis une source inconnue. Les APK des releases GitHub sont
signés avec la clé du projet : un APK de débogage compilé soi-même ne peut pas les mettre
à jour (ni l'inverse), il faut d'abord désinstaller.

Pour signer avec ta propre clé, passe le keystore en ligne de commande plutôt que de
l'écrire dans le `.csproj` — un mot de passe n'a rien à faire dans un fichier versionné :

```powershell
dotnet publish src\SoundRebornRemote.App\SoundRebornRemote.App.csproj -f net10.0-android -c Release `
  -p:AndroidKeyStore=true `
  -p:AndroidSigningKeyStore=macle.keystore `
  -p:AndroidSigningKeyAlias=soundreborn `
  -p:AndroidSigningKeyPass='<mot de passe>' `
  -p:AndroidSigningStorePass='<mot de passe>'
```

Les guillemets simples comptent : en PowerShell, `$` est développé dans une chaîne nue ou
entre guillemets doubles.

**Version Google Play.** Ajoute `-p:Store=play -p:AndroidPackageFormat=aab` : le bundle ne contient
ni la mise à jour depuis GitHub ni la permission `REQUEST_INSTALL_PACKAGES`, que Google Play
interdit à une application qui se met à jour elle-même. Voir [docs/google-play.md](docs/google-play.md).

## Première utilisation

1. Lance l'application, va dans **Réglages**, touche **Balayer le réseau local**.
   La découverte interroge d'abord le mDNS et ne balaie le sous-réseau que si elle ne
   trouve rien. Quelques secondes dans les deux cas.
2. Touche **Utiliser** sur l'enceinte voulue. Elle est mémorisée : au prochain lancement
   l'application s'y reconnecte seule.
3. Si rien n'est trouvé, saisis l'adresse IP à la main (champ juste en dessous). Les causes
   habituelles : téléphone en 4G, réseau invité isolé, ou isolation des clients activée
   sur la box.
4. **Diagnostic** affiche le modèle, la version du firmware, l'agent STR et sa version,
   l'état du WebSocket, la plage de graves réelle du modèle, et ce que chaque enceinte
   déclare de la zone en cours.

## Organisation du code

```
SoundRebornRemote.sln
├── src/SoundReborn.Core/                 bibliothèque sans interface, réutilisable
│   ├── BoseApiClient.cs                  API firmware :8090 (XML)
│   ├── StrApiClient.cs                   API agent STR :8888 / :17008 (JSON)
│   ├── GabboSocket.cs                    WebSocket :8080, notifications temps réel
│   ├── SpeakerDiscovery.cs               mDNS d'abord, balayage du sous-réseau en repli
│   ├── MdnsProbe.cs                      sonde DNS-SD brute, bit QU posé
│   ├── RadioBrowserClient.cs             annuaire radio-browser.info, miroirs et filtres
│   ├── SpeakerDevice.cs                  façade : choisit STR ou firmware, gère les replis
│   ├── RemoteKey.cs                      énumération des touches et leur nom protocolaire
│   ├── QuickRemote.cs                    commandes ponctuelles du widget, de la notification et de la tuile
│   ├── PlaybackTransfer.cs               passage de ce qui joue à une autre enceinte
│   ├── PresetReorder.cs                  rangement des touches dans le magasin de l'agent
│   ├── Sharing/                          fichiers partagés du téléphone, servis en HTTP
│   ├── Internal/XmlParsing.cs            lecture et construction des corps XML
│   ├── Recording/                        enregistrement radio : adresse du flux, copie, fichiers
│   └── Models/                           modèles de données
└── src/SoundRebornRemote.App/            application MAUI Android
    ├── MauiProgram.cs                    injection de dépendances
    ├── AppShell.xaml                     les cinq onglets
    ├── Services/                         SpeakerManager, ZoneLocator, ArtworkCache,
    │                                     ThemeService, Localization, Debouncer,
    │                                     RecordingService
    ├── ViewModels/                       un par onglet, plus réveils, enregistrements,
    │                                     copie des touches et « J'aime » ; MVVM
    ├── Views/                            les pages XAML
    └── Platforms/Android/                manifeste, autorisations, trafic en clair,
                                          service d'enregistrement et lecteur,
                                          notification de lecture, widget, tuile des
                                          réglages rapides, partage
```

`SoundReborn.Core` ne dépend de rien d'autre que du framework. Tu peux la référencer telle
quelle depuis un projet WinForms, WPF ou console si tu veux piloter les enceintes depuis
le PC — c'est le même code.

## Points d'implémentation qui méritent un mot

**Le WebSocket exige le sous-protocole `gabbo`.** Sans lui, le firmware refuse la poignée
de main sans message d'erreur exploitable. Il ferme aussi une connexion inactive au bout
d'environ cinq minutes, d'où le `KeepAliveInterval`, le `KeepAliveTimeout` et la
reconnexion avec attente croissante dans `GabboSocket`.

**Une touche demande deux requêtes.** `POST /key` attend un `state="press"` puis un
`state="release"`. N'envoyer que le premier laisse la touche enfoncée côté enceinte.

**Les curseurs sont temporisés.** Un glissement produit des dizaines de valeurs par
seconde ; le serveur HTTP du firmware se bloque si on les lui envoie toutes. `Debouncer`
ne garde que la dernière après 220 ms de silence, et `PlayerViewModel` ignore les
notifications de volume pendant 1,5 s après une action locale — sinon le curseur saute
sous le doigt quand l'écho revient.

**Un délai dépassé n'est jamais pris pour un refus.** Chaque repli de l'agent vers une
touche du firmware est gardé par `catch (Exception ex) when (IsDefiniteRefusal(ex))`, qui
n'admet que `SpeakerException` et `HttpRequestException`. `POWER` et `PLAY_PAUSE` sont des
bascules : une requête arrivée mais dont la réponse s'est perdue éteindrait sinon
l'enceinte au lieu de l'allumer.

**Chaque appel porte son propre budget.** Le `HttpClient` partagé tourne en
`Timeout.InfiniteTimeSpan`, et chaque appel pose son échéance par un
`CancellationTokenSource` lié — 8 secondes pour un appel ordinaire, 25 pour ceux qui
réveillent l'enceinte. Un délai unique ne peut pas servir les deux, et le plus court
l'emporterait toujours.

**Le maître d'une zone se cherche, il ne se suppose pas.** L'application prenait
l'enceinte à laquelle elle était connectée pour le maître de son groupe. C'est vrai d'un
groupe qu'on vient de former, faux dès qu'on bascule sur une suivante. `ZoneLocator`
interroge l'enceinte, puis les autres si elle ne déclare rien, car celle qui mène un
groupe le décrit toujours. Les commandes suivent ensuite le maître, puisque c'est lui qui
diffuse.

**`/api/box/zone/volume` ne décrit la zone que vu du maître**, et la liste des membres de
`/getZone` varie selon le châssis — sur une suivante, l'attribut `master` peut être
présent avec une liste vide. L'appartenance se teste donc sur l'attribut `master`, la
liste des membres ne servant que de complément.

**`/api/status` renvoie du XML, pas du JSON.** L'agent relaie le corps `now_playing` du
firmware tel quel, derrière un micro-cache. C'est volontaire côté agent, et c'est pour ça
que `StrApiClient.GetStatusAsync` parse du XML là où le reste de la classe fait du JSON.

**Les logos sont téléchargés par l'application, pas par le contrôle Image.** C'est
`Services/ArtworkCache.cs`. Ces images sont hébergées par les stations elles-mêmes :
certificats périmés ou auto-signés, redirections en cascade, serveurs qui refusent une
requête sans User-Agent de navigateur, hôtes morts. Le chargeur d'images d'Android
échoue alors en silence — pas d'erreur, pas d'image, une tuile vide. En téléchargeant
nous-mêmes on maîtrise l'en-tête, le délai d'attente, la taille maximale et la tolérance
aux certificats ; on vérifie le nombre magique du fichier, parce qu'un serveur qui
annonce `image/png` et renvoie une page HTML d'erreur est monnaie courante ; et l'image
reste disponible hors ligne au lancement suivant. Le second client HTTP, plus tolérant,
ne sert qu'après un échec TLS du premier : ce qui y transite est un logo public, aucune
donnée de l'utilisateur.

**Les pochettes de présélections sont mémorisées, et une lecture ratée ne les efface
pas.** Un appel qui expire renvoyait une liste sans image et la grille se vidait alors
qu'elle s'était affichée correctement juste avant. `PresetsViewModel` ne remplace donc une
image que par une autre image — jamais par du vide — garde la dernière URL connue par
touche dans les préférences, et distingue « rien n'est revenu » de « les deux lectures ont
échoué », laissant la grille en place dans le second cas.

**La recherche de stations interroge radio-browser directement.** L'agent STR ne sert
plus `/api/radio/*` : depuis la v0.8 il ne compile même plus le client radio-browser,
c'est l'application de bureau qui interroge le service. `RadioBrowserClient` fait pareil,
avec la même liste de miroirs codée en dur et la même bascule à la première erreur — la
découverte officielle des serveurs passe elle-même par un miroir, donc elle tombe en
même temps que lui. Le filtre « compatibles Bose » reprend la règle du client de bureau :
HLS accepté (l'agent le convertit), MP3/AAC/AAC+/MPEG acceptés, codec inconnu laissé
passer, Ogg/Opus/FLAC écartés.

**Les deux thèmes vivent dans les styles.** Aucune vue ne référence une couleur brute :
tout passe par un style ou un `AppThemeBinding`, et `ThemeService` se contente de poser
`UserAppTheme`. C'est ce qui rend la bascule clair/foncé immédiate, sans recharger une
seule page.

**Les traductions sont une table C#, pas des fichiers .resx.** Pas de fichier généré par
le concepteur à garder synchronisé, et ajouter une langue tient en une colonne de plus
dans les appels `Add()` de `Services/Localization.cs`. Les libellés sont poussés dans le
dictionnaire de ressources de l'application et consommés par `{DynamicResource L_...}` :
le changement de langue est donc immédiat. Le code passe par `Localization.Get("clé")`.

**Les commentaires du code sont en français.** C'est la langue de travail de l'auteur. Les
noms publics, les modèles et ce document sont en anglais.

## Pistes d'extension

- Écoute de la bibliothèque sur le téléphone écran éteint, avec les commandes sur l'écran de verrouillage.
- Enregistrement d'une présélection depuis le téléphone (`POST :8090/storePreset`).
- Annonces avec reprise de la lecture (`POST :17008/api/announce` de l'agent).

## Sources

- API native du firmware : documentation Bose SoundTouch Web API et l'inventaire des
  points de terminaison maintenu par la communauté.
- API de l'agent, ports, comportements du firmware : `docs/CONTROL-API.md`,
  `docs/AUTOMATION.md` et `docs/ARCHITECTURE.md` du dépôt `JRpersonal/streborn`.

## Soutenir

L'application est gratuite, sans publicité ni collecte de données. Si elle te rend service,
un café aide à la faire évoluer : <https://ko-fi.com/bnoitdev>. Rien n'est débloqué en
échange.

## Licence

MIT — voir [LICENSE](LICENSE).

Les mentions de marques, le crédit à STR et le périmètre de support sont dans
[NOTICE.md](NOTICE.md).
