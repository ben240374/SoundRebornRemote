# SoundReborn Remote — Manuel d'utilisation

Version 1.20.0 · Android 7 et suivants

> Langues : **Français** · [English](en.md) · [Deutsch](de.md) · [Nederlands](nl.md) · [Español](es.md) · [Italiano](it.md)

---

## Sommaire

1. [Ce qu'il faut avant de commencer](#1-ce-quil-faut-avant-de-commencer)
2. [Installation](#2-installation)
3. [Premier démarrage](#3-premier-démarrage)
4. [L'onglet Lecture](#4-longlet-lecture)
5. [L'onglet Présélections](#5-longlet-présélections)
6. [L'onglet Sources](#6-longlet-sources)
7. [L'onglet Groupes](#7-longlet-groupes)
8. [L'onglet Réglages](#8-longlet-réglages)
9. [Gestes](#9-gestes)
10. [Que faire si…](#10-que-faire-si)
11. [Limites connues](#11-limites-connues)
12. [Mentions](#12-mentions)

---

## 1. Ce qu'il faut avant de commencer

SoundReborn Remote pilote des enceintes **Bose SoundTouch** depuis un téléphone ou une
tablette Android. Tout se passe sur ton réseau local : aucun compte, aucun service en
ligne, aucune donnée qui sort de chez toi.

Quatre conditions :

- **Le téléphone et les enceintes sur le même Wi-Fi.** Attention aux réseaux invités
  et aux box qui isolent les appareils entre eux : dans ce cas, rien ne se verra.
- **L'agent STR installé sur les enceintes.** C'est lui qui remplace ce que le cloud
  Bose assurait avant son arrêt, le 6 mai 2026. Sans lui, l'application fonctionne
  encore, mais réduite à ce que le firmware seul expose : volume, graves, touches déjà
  enregistrées. La recherche de stations, l'affectation des touches et le groupage
  fiable passent tous par l'agent.
  L'installation se fait avec l'outil STR pour PC ou Mac — <https://st-reborn.de>.
  **Cette application ne l'installe pas** ; elle se contente de signaler les enceintes
  qui ne l'ont pas.
- **Un agent STR 1.8.0 ou plus récent pour modifier les groupes.** Avec un agent plus
  ancien, l'application le signale et ne touche pas aux groupes ; le reste fonctionne.
- **Android 7 ou plus récent.**

---

## 2. Installation

L'application n'est pas distribuée par le Play Store. Elle se télécharge depuis la page
du projet, section *Releases* :
<https://github.com/ben240374/SoundRebornRemote/releases>

1. Télécharge le fichier `.apk` sur le téléphone.
2. Ouvre-le. Android demandera l'autorisation d'installer depuis une source inconnue —
   accepte pour l'application qui a servi au téléchargement (le navigateur, en général).
3. Installe, puis ouvre.

Ensuite, l'application signale elle-même les nouvelles versions et sait les installer
(onglet Réglages, **Mise à jour**).

Aucune autorisation particulière n'est demandée au premier lancement : l'application
n'accède ni aux contacts, ni à la position, ni au stockage.

---

## 3. Premier démarrage

L'application s'ouvre dans la langue du téléphone si elle la connaît — français,
anglais, allemand, néerlandais, espagnol, italien — et en anglais sinon. Tu pourras en changer à
tout moment.

Au lancement, une courte page d'ouverture montre le logo, le nom de l'application et « By BNoIT », puis laisse la place aux onglets ; un appui la passe.

Au premier lancement, aucune enceinte n'est connue. Va dans **Réglages**, puis
**Balayer le réseau local**.

![Réglages](../images/06-reglages.jpg)

La recherche procède en deux temps. Elle commence par demander aux appareils de
s'annoncer (mDNS) — c'est la voie rapide, deux à trois secondes. Si personne ne répond,
elle interroge une à une les 254 adresses du sous-réseau sur le port 8090, ce qui prend
quelques secondes de plus mais fonctionne même là où le multicast est filtré.

Les enceintes trouvées apparaissent sous **ENCEINTES CONNUES**. Touche **Utiliser** sur
celle que tu veux piloter. Elle est mémorisée : au prochain lancement, l'application s'y
reconnecte seule.

Si le balayage ne trouve rien alors que tu connais l'adresse IP de l'enceinte, saisis-la
dans le champ prévu et touche **Ajouter**.

---

## 4. L'onglet Lecture

C'est l'écran principal, celui qu'on ouvre pour agir vite.

![Lecture](../images/01-lecture.jpg)

### Le choix de l'enceinte

En haut, une carte par enceinte connue, avec son modèle et la version de son agent STR.
La carte encadrée de bleu est l'enceinte pilotée ; touche une autre carte pour basculer,
sans passer par les réglages.

Sous le petit haut-parleur de chaque carte, une pastille dit l'état de l'enceinte : **verte**, elle est allumée (elle joue, est en pause ou attend une source) ; **grise**, elle est en veille ; pas de pastille, elle ne répond pas. L'état de chaque enceinte est relu toutes les 30 secondes environ, celui de l'enceinte pilotée tout de suite. La liaison avec l'enceinte (direct ou sondage) se lit dans Réglages, **Diagnostic**. À côté, des arcs disent le **Wi-Fi** de l'enceinte : quatre pour un signal excellent, trois bon, deux moyen (en orange), un faible (en rouge) ; une **prise réseau (RJ45)** veut dire qu'elle est reliée par un câble. Rien quand ce n'est pas connu. Le signal est lu sur l'enceinte elle-même toutes les cinq minutes environ.

Une enceinte qui fait partie d'une paire stéréo porte sur sa carte le nom de la paire. Quand l'application passe en arrière-plan (réduite, ou écran éteint), elle cesse d'interroger les enceintes ; à son retour, elle relit tout aussitôt. Quand une version plus récente de l'agent STR existe, elle s'affiche en rouge foncé à côté de la version (« 1.10.2 dispo »). Une SoundTouch Portable montre aussi sa charge (« 🔋 62 % », « en charge », « sur secteur » ou le temps restant), en rouge à 20 % ou moins sur batterie (agent STR 1.10.2 ou plus récent).

**Agent STR en retard.** Cette version de l'application est faite pour l'agent STR 1.15.0. Quand une enceinte connue a un agent plus ancien, un bandeau ambre en haut de l'onglet Lecture la nomme avec sa version et dit ce qui ne marchera pas chez elle. Rien n'est bloqué pour autant : les fonctions trop récentes se cachent ou se refusent en le disant (seuls les groupes et les touches demandent l'agent 1.8.0 au minimum). **Comment mettre à jour** explique la mise à jour depuis l'application STR sur ordinateur et ouvre la page de ST Reborn ; la croix masque le bandeau jusqu'à ce qu'une version change. Une version que l'application n'a pas pu lire ne compte pas.

### En ce moment

La pochette, le titre et la source de ce qui joue. Pour une radio, le logo de la station
et son nom ; pour Spotify, la pochette de l'album.

Quand l'enceinte connaît la durée du morceau (l'entrée Spotify de l'enceinte elle-même,
un morceau de la bibliothèque), une barre d'avancement apparaît sous le titre, avec le
temps écoulé et la durée. Pas de barre pour une radio, ni pour une touche Spotify de STR :
l'agent ne donne pas encore la durée de ses morceaux.

Pour un morceau de la bibliothèque que l'enceinte lit elle-même, la barre porte une petite boule : fais-la glisser pour avancer ou reculer dans le morceau. L'agent STR le permet seulement pendant la lecture, pas en pause ; pour une radio ou Spotify, la barre reste une simple barre.

Quand Spotify joue et que l'agent STR est en version 1.8.1 ou plus récente, deux boutons
apparaissent sous le titre : **J'aime** ajoute le morceau en cours aux Titres likés,
**Je n'aime pas** l'en retire, comme les touches pouce de la télécommande. Le morceau va
dans le compte Spotify avec lequel l'**enceinte** est connectée, qui n'est pas forcément
celui de ton téléphone. Une enceinte avec écran affiche « LIKED » ou « REMOVED ».

Pendant une touche Spotify (une présélection qui joue une playlist Spotify), l'enceinte ne
connaît que le nom de la playlist. Avec l'agent STR 1.8.2 ou plus récent, l'application
affiche à la place le morceau, l'artiste et la pochette, avec « Spotify · playlist » comme
source ; le morceau est relu toutes les cinq secondes environ. Avec STR 1.11.0 ou plus récent, une playlist ou un album lancé depuis l'application Spotify affiche aussi son nom, au lieu de « Spotify ».

Pour une radio internet, l'application affiche aussi le morceau que la station annonce,
comme l'écran de l'enceinte : le titre en grand, l'artiste dessous, et « station · Radio
Internet » comme source. Une station qui n'envoie rien, ou seulement son nom, garde
l'affichage habituel ; un texte sans artiste (une émission, une publicité) s'affiche tel
quel. Le morceau est relu toutes les cinq secondes environ.

**♪ C'était quoi cette chanson ?**, en bas de la carte, ouvre la liste des morceaux que les radios ont annoncés pendant que l'application (ou sa notification de lecture) suivait l'enceinte, du plus récent au plus ancien, avec l'heure et la station. Seuls les titres qui donnent un artiste sont gardés : une émission ou une publicité n'y entre pas, et un morceau que la station répète dans les trois quarts d'heure n'est noté qu'une fois. Un appui sur un morceau propose **Chercher dans Spotify** (l'application si elle est installée, sinon le site), Deezer ou YouTube, **Copier « artiste – titre »** ou **Retirer de la liste** ; **Vider la liste** efface tout. La liste reste sur le téléphone (200 morceaux au plus) et rien n'est envoyé à ces services par l'application.

Quand rien n'est annoncé (une radio muette, l'entrée AUX, le Bluetooth), **Identifier avec Shazam** ouvre l'application Shazam, qui écoute l'enceinte par le micro du téléphone ; sans Shazam, sa page du Play Store s'ouvre.

### Mode écran

Le bouton **Mode écran**, en haut de la carte **En ce moment**, montre ce que joue l'enceinte en plein écran, sans les barres d'Android : pour un téléphone ou une tablette posé sur un meuble. On y voit l'heure et le nom de l'enceinte (l'un et l'autre peuvent être masqués), la pochette ou le logo de la station, et à côté (en paysage) ou dessous (en portrait) le titre, l'artiste, la source, et l'avancement du morceau quand la source le donne. En paysage, titres et boutons sont centrés dans la zone à côté de la pochette, ou alignés à gauche ou à droite selon le réglage.

Sous les titres :

- une petite **molette de volume**. Un appui l'agrandit : pose le doigt sur l'anneau et tourne, dans le sens des aiguilles d'une montre pour monter ; un appui bref au centre coupe ou rend le son. Elle se réduit après quelques secondes sans toucher (5 au départ, réglable), ou tout de suite par un appui à côté. Dans un groupe, elle règle tout le groupe ;
- **précédent**, **lecture/pause** et **suivant**. Sur Spotify, Deezer, la bibliothèque musicale ou le Bluetooth, précédent et suivant changent de morceau. Sinon (radio, rien en lecture), ils lancent la présélection garnie précédente ou suivante, de 1 à 12 (de 1 à 6 sans seconde rangée), en faisant le tour. Pour une station précise, ferme le mode écran et passe par les présélections.

Un appui sur l'écran, en dehors des boutons, fait apparaître en haut à droite une croix qui ferme le mode écran ; elle disparaît seule après le même délai que la molette. Le bouton retour d'Android ferme aussi. L'écran reste allumé tant que le mode est ouvert. Sans toucher pendant le délai choisi dans **Réglages → Mode écran** (de 1 à 15 minutes, 5 au départ), il passe au noir ; un appui le rallume, sans rien lancer. Un glissement depuis le bord de l'écran montre un instant les barres d'Android.

### Commandes

Quatre touches : arrêt, précédent, lecture/pause, suivant. Selon la source, certaines
n'ont pas d'effet — une radio en direct ne se rembobine pas.

Le bandeau vert **Veille** éteint l'enceinte ; une fois éteinte, il devient **Allumer**.

Sous le bandeau, **Minuterie de sommeil** met l'enceinte en veille après 15 à 120
minutes. Tant qu'elle tourne, le lien affiche le temps restant ; touche-le pour changer
la durée ou annuler. En groupe, l'application demande s'il faut éteindre tout le groupe
ou seulement l'enceinte sélectionnée. La minuterie vit dans l'agent STR de l'enceinte :
elle continue si tu fermes l'application, mais un redémarrage de l'enceinte l'annule. Le
lien n'apparaît que si l'agent connaît la minuterie. Avec l'agent STR 1.11.1 ou plus récent, le son baisse progressivement pendant les deux dernières minutes, au lieu de s'arrêter net.

Quand le Spotify de STR joue (agent STR 1.10.0 ou plus récent), deux boutons s'ajoutent : **lecture aléatoire** l'allume ou l'éteint pour la playlist, **répéter** passe d'aucune répétition à toute la playlist, puis au seul titre, puis revient à aucune. Un bouton allumé est en couleur ; l'icône de répétition change pour le seul titre.

Quand un dossier de la bibliothèque joue sur l'enceinte (lancé depuis la page **Bibliothèque musicale**, une carte « Écoutés récemment » ou une touche qui porte un dossier), les mêmes deux boutons apparaissent : **lecture aléatoire** mélange le dossier, **répéter** passe d'aucune répétition à tout le dossier, puis au seul morceau, puis revient à aucune. L'agent STR retient ce réglage pour les dossiers suivants, touches comprises. Rien pour une radio, Spotify (ses propres boutons ci-dessus) ou le Bluetooth.

**Passer à une autre enceinte**, sous la minuterie, fait continuer ce qui joue sur une autre enceinte : choisis-la dans la liste, elle reprend la station ou le dossier de la bibliothèque, puis l'enceinte de départ se met en veille et l'application pilote la nouvelle. Le bouton n'apparaît que si une autre enceinte a l'agent STR. Ça marche pour une radio et pour la bibliothèque musicale (un dossier, ou un morceau seul) ; pas pour le Bluetooth ou l'entrée AUX, ni pour une enceinte qui dirige un groupe (défais le groupe d'abord). Une radio repart du direct, un dossier reprend à son début. Une playlist, un album ou un artiste Spotify passe aussi quand l'enceinte d'arrivée a l'agent STR 1.15.0 : elle reprend la playlist avec son propre compte Spotify ; si son moteur Spotify n'y arrive pas, l'enceinte de départ continue de jouer et l'application dit pourquoi.

### Volume

Sourdine, égaliser, moins, curseur, plus. Le pourcentage s'affiche à droite. Dans un groupe, la sourdine note le niveau de chaque enceinte du groupe, l'enceinte principale comprise, puis met leur volume à 0 ; un second appui rend à chacune son niveau d'avant (même si l'application a été fermée entre-temps ; un volume remonté entre-temps est gardé). Une enceinte qui n'a pas suivi est nommée. Une enceinte seule garde sa propre sourdine.

Pour une paire stéréo, le curseur s'intitule « Volume de la paire stéréo », suivi du nom de la paire, et règle les deux enceintes ensemble ; il n'y a pas de lignes **Par enceinte**.

Quand l'enceinte fait partie d'un groupe, ce curseur devient **le volume de l'ensemble
du groupe** : le déplacer décale toutes les enceintes du même écart, ce qui préserve
l'équilibre que tu as réglé entre elles. Cuisine à 60 et salon à 30, monter le groupe de
10 donne 70 et 40, pas 70 et 35.

La touche **=**, entre la sourdine et le moins, fait l'inverse : elle met *toutes* les
enceintes du groupe à la valeur affichée. Groupe à 25, tout le monde à 25. Elle
n'apparaît que lorsqu'un groupe est actif — seule, une enceinte n'a rien à égaliser.

Sous le curseur, **Par enceinte** donne une ligne par membre du groupe, avec son propre
curseur et ses touches − et +, pour baisser la cuisine sans toucher au salon. Une
enceinte éteinte apparaît estompée et ne réagit pas : lui envoyer une commande ne ferait
qu'attendre pour rien.

**Touches de volume du téléphone** : application ouverte, elles règlent l'enceinte pilotée, de 2 en 2. Le téléphone garde ses touches quand il joue lui-même du son (écoute d'une station, enregistrement), pendant un appel, ou quand l'enceinte est en veille. Le réglage est dans **Réglages → Contrôle depuis le téléphone**.

Avec l'agent STR 1.15.0, la sourdine d'un groupe passe par l'agent, en une seule demande : chaque enceinte se coupe ou se rallume elle-même. Une enceinte qui n'a pas suivi est reprise par la méthode habituelle (volume à 0, puis niveau d'avant).

### Graves et présélections

![Graves et présélections](../images/02-lecture-graves.jpg)

Le réglage des graves va de -10 à +10 selon les modèles. **Il n'y a pas de réglage
d'aigus** : l'API de l'enceinte n'en expose aucun, ce n'est pas un oubli de
l'application.

Les six présélections sont reprises ici pour éviter un changement d'onglet. La tuile
encadrée de vert est celle qui joue.

Quand l'agent STR gère la seconde rangée, deux pastilles **Une fois** et **Deux fois**
apparaissent au-dessus des tuiles : la seconde montre les six stations que l'enceinte
lance quand on presse deux fois une touche. Le choix vaut pour les deux onglets. Chaque tuile porte en haut le nom de sa touche (« Touche 1 » à « Touche 6 », dans les deux
rangées), et la pastille **Deux fois** affiche un petit nombre : combien de touches de la
seconde rangée portent une station.

À droite des pastilles, **Local** remplace les tuiles par tes présélections locales,
gardées dans le téléphone (voir l'onglet Présélections) ; **Une fois** ramène les touches
de l'enceinte. Ces pastilles portent un dessin plutôt
qu'un mot : un doigt levé pour **Une fois**, deux doigts pour **Deux fois**, un téléphone
pour **Local**, une étoile pour **★ STR**. Un appui long affiche leur nom.

La pastille **Une fois** porte elle aussi un petit nombre : combien de touches de la
première rangée portent une station.

**Garder ce qui joue sur une touche**, sous les tuiles, range sur la touche de ton choix
ce que l'enceinte joue en ce moment — station, album ou piste de la bibliothèque.
Une playlist ou un album Spotify ou Deezer se garde aussi (les touches Spotify demandent Spotify
Premium) ; l'AUX et le Bluetooth ne se gardent pas ainsi.

### Ambiances

Sous les présélections, la carte **Ambiances** rappelle d'un appui une situation d'écoute : quelles enceintes jouent, ce qu'elles jouent et à quel volume. Par exemple « Matin cuisine » : la cuisine seule, Bel RTL, volume 25 ; « Soirée » : le salon et la cuisine groupés, une playlist, 20 et 15, les autres enceintes en veille, arrêt dans 60 minutes.

- **＋ Nouvelle ambiance** propose **Ce qui joue maintenant** — les enceintes du groupe en cours, ce qui joue et les volumes sont relevés, il ne reste qu'à nommer l'ambiance — ou **La composer moi-même**.
- Dans l'éditeur : le nom et une couleur ; les enceintes à cocher, dont une **principale** (celle qui joue ; les autres la suivent en groupe) ; **Régler le volume de chaque enceinte**, avec un curseur par enceinte (sans cette case, les volumes ne changent pas) ; ce qui joue — une **Touche** de l'enceinte principale, une **Station** de « Local » ou de « ★ STR », une playlist, un album ou un artiste **Spotify** (colle son lien), ou **Ne rien changer** ; enfin **Mettre les autres enceintes en veille** et une **Minuterie**. **Essayer** lance l'ambiance sans la garder, **Enregistrer** la garde.
- Un appui sur une tuile lance l'ambiance : l'enceinte principale quitte le groupe qu'elle suivait, démarre, le groupe se forme autour d'elle (ou se défait s'il n'y a qu'elle), chaque enceinte prend son volume, puis les autres passent en veille et la minuterie démarre. Une barre montre l'avancement ; la tuile s'entoure de vert quelques secondes quand c'est fait, et l'enceinte principale devient celle que l'application pilote. Une enceinte introuvable ou qui n'a pas suivi est nommée.
- **Modifier** : un appui sur une tuile ouvre l'éditeur, la croix supprime l'ambiance après confirmation ; **Terminé** revient aux tuiles.

Huit ambiances au plus, gardées dans le téléphone et dans la sauvegarde. Les deux premières apparaissent aussi dans les raccourcis de l'icône (voir [Gestes](#9-gestes)). Le groupe d'une ambiance est un groupe ordinaire : un groupe permanent mémorisé le reste. Un groupe, une station, Spotify, la minuterie ou les touches 7 à 12 demandent l'agent STR sur l'enceinte principale ; Spotify demande l'agent 1.15.0 et un compte Spotify Premium sur l'enceinte.

### Message vocal

La carte **Message vocal** fait parler l'enceinte, puis la laisse reprendre ce qu'elle
jouait.

- **Ta voix** : maintiens le bouton rond au micro pendant que tu parles, relâche-le pour
  envoyer (1 minute au plus). Le bouton passe au rouge pendant l'enregistrement. Le
  téléphone garde le message le temps que l'enceinte vienne le chercher, puis l'efface.
- **Un texte** : tape-le sous le bouton, puis **Lire**. L'enceinte le lit avec la voix de
  Google, dans la langue de l'application ; elle doit avoir accès à internet, et le texte
  passe par Google.
- **Garder** range le texte tapé dans la liste des textes gardés (dix au plus). Touche un
  texte gardé pour le faire lire ; **✎** le modifie, **✕** le supprime après confirmation.

Une courte vibration signale que le micro tourne : parle à partir de là. L'application
ajoute un peu de silence avant et après ton message, pour que l'enceinte, qui ouvre son
amplificateur avec un temps de retard, n'en avale pas le début. Un texte compte 200
caractères au plus.

Le curseur **Volume des annonces** règle le volume du message, voix et texte : tout à
gauche, l'enceinte garde son volume ; sinon elle passe à ce volume le temps du message,
puis revient à celui d'avant. Le micro du téléphone ne se règle pas : pour un message plus
fort, monte ce curseur.

Le message part vers l'enceinte qui reçoit les commandes. Dans un groupe, avec l'agent STR 1.15.0 sur cette enceinte, la case **Sur tout le groupe** (cochée au départ) le fait passer sur chaque enceinte du groupe, qui reprend ensuite ce qu'elle jouait ; décochée, seule l'enceinte qui reçoit les commandes parle. La première fois, Android demande l'accès au micro. La carte n'apparaît qu'avec l'agent STR.

Avec l'agent STR 1.10.0 ou plus récent, la confirmation d'un texte lu dit aussi combien de secondes dure le message.

### Grouper avec

Une pastille par enceinte, hors celle qui reçoit les commandes. Touche une pastille pour
joindre cette enceinte au groupe ; une coche et un contour vert apparaissent. Touche-la
de nouveau pour l'en retirer.

Le groupement prend quelques secondes : pendant ce temps, le bloc affiche *Groupement avec … en cours…*, puis le résultat — ou l'erreur, en rouge.

**Le maître se cherche, il ne se suppose pas.** Dans un groupe, une enceinte diffuse et
les autres la suivent. Si tu sélectionnes une enceinte qui suit, l'application le dit —
*Groupé avec …*, en ambre — et adresse le transport, les présélections et le
volume au maître, puisque c'est lui qui diffuse. Sélectionner une enceinte n'interrompt
donc jamais ce que tu es en train d'écouter. La veille et la minuterie de sommeil font
exception : elles visent l'enceinte sélectionnée.

Sur une enceinte qui suit, la pastille cochée est cette enceinte elle-même : la toucher
la fait quitter le groupe. L'extension du groupe se fait depuis le maître, puisque c'est
lui qui le compose.

**Éteindre une enceinte la sort d'abord du groupe**, et dissout le groupe si c'était la
dernière. En la rallumant, tu retrouves une enceinte seule, qui diffuse ce qu'elle a à
diffuser, et que tu peux regrouper.

Le lien **Rafraîchir**, en bas, relit tout : titre en cours, pochette, volume, état du
groupe. Il relit aussi la version de l'agent STR de chaque enceinte : après une mise à jour faite depuis l'ordinateur, les cartes du haut montrent la nouvelle version.

Si l'enceinte que tu ajoutes joue autre chose, ou est en pause, l'application le dit avant
de grouper : « Le Salon joue Radio Contact. L'ajouter au groupe arrête cette écoute pour
jouer Bel RTL. » Rien ne change tant que tu n'as pas touché **Ajouter**. Une enceinte en
veille, ou qui joue déjà la même chose, est ajoutée sans question.

---

### Hors de l'application : notification et widget

**Notification de lecture.** Quand tu quittes l'application pendant que l'enceinte joue, une notification montre ce qui joue, avec la pochette, **précédent**, **lecture/pause**, **suivant** et une croix pour la fermer, dans le volet comme sur l'écran verrouillé. Tant qu'elle est là, les touches de volume du téléphone règlent l'enceinte, écran éteint compris, et le curseur de volume d'Android affiche celui de l'enceinte. Elle se relit toutes les huit secondes environ et s'efface d'elle-même quand l'enceinte se met en veille, quand elle reste en pause plus de trois minutes, quand elle ne répond plus, ou quand tu reviens dans l'application. Un appui sur la notification rouvre l'application. Les morceaux annoncés par la radio pendant ce temps vont dans **C'était quoi cette chanson ?**.

**Widget.** Appui long sur l'écran d'accueil → **Widgets** → **SoundReborn Remote**. Il montre l'enceinte pilotée, ce qu'elle joue et sa pochette, ses touches 1 à 6 avec leur nom, le volume − et +, et lecture/pause. Il marche sans ouvrir l'application ; un appui sur le titre l'ouvre. Il n'interroge pas l'enceinte de lui-même : il se met à jour quand l'application ou la notification la relit, et après chaque appui.

Les deux se règlent dans **Réglages → Contrôle depuis le téléphone**.

**Tuile des réglages rapides.** Glisse deux fois vers le bas depuis le haut de l'écran, touche le crayon (**Modifier**) et pose la tuile **SoundReborn** dans le volet. Elle porte le nom de l'enceinte pilotée et, dessous, ce qu'elle joue ; elle est allumée pendant la lecture. Un appui fait lecture/pause sans ouvrir l'application (en veille, il rallume l'enceinte) ; sans enceinte choisie, il ouvre l'application. Elle relit l'enceinte à l'ouverture du volet, sauf si l'application vient de le faire.

### Partager vers l'enceinte

Dans une application de fichiers ou de musique, **Partager → SoundReborn Remote** fait jouer un ou plusieurs fichiers audio du téléphone sur l'enceinte, en Wi-Fi, sans Bluetooth. Le téléphone sert les fichiers et l'agent STR les donne à l'enceinte comme des morceaux de la bibliothèque : titre, artiste et pochette viennent des étiquettes du fichier. Plusieurs fichiers forment une file, où **précédent** et **suivant** fonctionnent (avec un agent plus ancien, sans file de lecture, seul le premier fichier joue). Avec plusieurs enceintes équipées de STR, l'application demande laquelle doit jouer. Un nouveau partage remplace le précédent.

Le téléphone doit rester sur le même Wi-Fi que l'enceinte, et l'application doit rester en vie pendant l'écoute : la notification de lecture s'en charge quand tu la quittes.

L'adresse d'un flux (radio, podcast) partagée comme lien joue de la même façon, comme une station. Un lien Spotify — playlist, album ou artiste, partagé depuis l'application Spotify (**Partager → SoundReborn Remote**) — démarre directement sur l'enceinte pilotée, avec le compte Spotify qui y est déjà (agent STR 1.15.0, Spotify Premium) ; un morceau seul ne se lance pas ainsi. Un lien Deezer va, comme avant, à la page **Spotify & Deezer**.

## 5. L'onglet Présélections

![Présélections](../images/03-preselections.jpg)

### Les six touches

Les mêmes que les touches physiques de l'enceinte. Chaque tuile montre le logo de la
station et son débit. Touche-la pour lancer la lecture ; le cadre vert indique celle qui
joue.

Les logos sont téléchargés puis conservés localement. S'ils manquent, la station ne
publie pas d'image exploitable, ou son serveur ne répond pas.

### Une fois, deux fois

Avec un agent STR récent (v1.6 et suivants), chaque touche de l'enceinte porte deux
stations : une pression lance la première, deux pressions rapprochées la seconde. Les
pastilles **Une fois** et **Deux fois** choisissent la rangée affichée ; les tuiles
gardent leur numéro de touche, de ① à ⑥.

La seconde rangée n'existe que dans l'agent : les pastilles n'apparaissent pas sur une
enceinte sans agent, ou dont l'agent est plus ancien.

Une touche qui n'a de station que sur sa seconde rangée apparaît vide en **Une fois** :
une seule pression sur l'enceinte lance alors la station de la seconde rangée (agent
STR 1.6.3 et suivants).

**Écouter sur le téléphone** : dans cet onglet, chaque tuile qui porte une radio, sur **Une fois** comme sur **Deux fois**, a un petit haut-parleur, comme chaque ligne de **Local** et de **★ STR**. Il fait jouer la station sur le téléphone, pour l'entendre avant de la lancer sur l'enceinte, et devient **■** pendant l'écoute. Une barre sous les touches dit ce qui joue, avec **■ Arrêter** et **Diffuser sur …**. Une seule écoute à la fois ; elle s'arrête quand on change de rangée ou d'onglet. Une touche Spotify, ou une station sans adresse que le téléphone puisse lire, n'a pas de haut-parleur. Si le lecteur du téléphone échoue, l'application réessaie seule, jusqu'à trois fois ; à partir du deuxième essai, elle ouvre elle-même le flux et le passe au lecteur déjà prêt (utile pour certaines stations en AAC). Si la station ne joue toujours pas, le message s'affiche dans cette barre, avec la cause en petit ; il disparaît dès qu'une écoute démarre.

### Présélections « Local »

La pastille **Local**, à droite, montre des présélections gardées dans le téléphone, en
plus des touches de l'enceinte, et en nombre libre (100 au plus). Touche une ligne pour
lancer la radio sur l'enceinte sélectionnée ; **✎** la renomme, **✕** la retire après
confirmation. La ligne de la radio qui joue est en vert.

**✎** propose aussi **Modifier l'adresse**, pour corriger l'adresse du flux d'une station : elle doit commencer par http ou https, et ne pas être déjà celle d'une autre station de la liste.

Pour changer l'ordre, fais un appui long sur une station, puis glisse-la sur une autre :
elle prend sa place. Pendant le geste, un trait bleu montre où elle tombera. **Ranger la liste** (sous la liste, dès deux stations) remplace **✎** et **✕** par **▲**
et **▼** : chaque appui monte ou descend la station d'un cran. **Terminé** quitte le
rangement. L'ordre est gardé dans le téléphone et dans la sauvegarde.

Pour en ajouter :

- **Ajouter ce qui joue** garde la radio que l'enceinte joue en ce moment, avec l'adresse
  d'origine du flux et son logo ;
- **Ajouter une adresse** demande l'adresse http ou https du flux, puis un nom ;
- dans la recherche, touche une station puis **Ajouter à Local**.

Ces présélections restent dans ce téléphone : les touches de l'enceinte ne les
connaissent pas, et un autre téléphone ne les voit pas. Une playlist Spotify ne peut pas
y être rangée : l'agent STR ne lance une playlist que depuis l'une de ses touches. Pour les garder en cas de réinstallation, exporte-les depuis l'onglet Réglages (**Sauvegarde**).

### Renommer et effacer une touche

Chaque tuile porte en haut le nom de sa touche. Sur une touche rangée par l'agent STR, deux
petits boutons l'accompagnent : **✎** renomme la touche et **✕** l'efface, après
confirmation. Renommer ne change que le nom affiché : la station, son image et la playlist
d'une touche Spotify restent. Un nom compte 64 caractères au plus. La pastille **Deux fois**
indique combien de touches de la seconde rangée portent une station.

Une touche que seul le firmware de l'enceinte connaît, et une touche vide, n'ont pas ces
boutons : l'agent n'aurait rien à renommer ni à effacer.

### Ranger les touches

Avec l'agent STR 1.8.0 ou plus récent, l'ordre des touches se change dans la grille même : appui long sur une touche, puis glisse-la sur une autre, et les deux s'échangent. Pendant le glisser, la touche visée s'entoure de bleu et affiche « Bel RTL ici », et la touche de départ affiche ce qu'elle recevra en échange (ou « Touche vide »). **Ranger les touches**, sous la grille, ajoute ◀ et ▶ pour déplacer une touche d'une place. Bel RTL en 1 et Classic 21 en 2 : ▶ sur Bel RTL, et Classic 21 passe en 1. Une touche peut aussi aller sur une touche vide. Les touches 1 à 6 et 7 à 12 (pressées deux fois) se rangent chacune dans leur rangée ; passe de **Une fois** à **Deux fois** pour ranger l'autre. Chaque déplacement part tout de suite : la touche garde son nom, son logo, son compte Spotify ou son dossier, et les touches de l'enceinte suivent. Pendant le rangement, un appui ne lance pas la touche ; **Terminé** revient à la grille habituelle. Une touche que seule l'enceinte connaît (enregistrée avant STR, sans nom dans l'agent) reste à sa place : enregistre-la à nouveau pour la ranger.

Les touches se relisent d'elles-mêmes toutes les 20 secondes tant que l'onglet Présélections ou l'onglet Lecture est à l'écran : une touche rangée, renommée ou enregistrée depuis un autre téléphone apparaît ici sans rien toucher. Rien n'est relu pendant un glisser ou une modification, ni quand l'application est en arrière-plan.

### Copier les touches vers une autre enceinte

La carte **Copier les touches** copie toutes les touches de l'enceinte sélectionnée vers
une autre enceinte STR, ou vers toutes. Touche **Copier vers…**, choisis la cible, puis
confirme. Chaque touche réglée ici remplace celle de la cible ; les autres touches de la
cible restent. Les deux rangées partent vers une cible qui en a deux. Quand une touche
Spotify fait partie de la copie, le compte Spotify de cette enceinte est transmis à la
cible : la question de confirmation le rappelle. Le résultat s'affiche par enceinte.

La copie demande l'agent STR 1.6.5 ou plus récent sur l'enceinte sélectionnée.

### Favoris STR

Avec un agent STR récent, le bouton **★ STR**, à droite de **Local** (onglets Lecture et
Présélections), montre à la place des touches les stations étoilées de l'application STR
sur ordinateur. Ce sont les mêmes sur toutes les enceintes STR : un favori ajouté ou
retiré ici l'est aussi sur les autres enceintes et sur l'ordinateur, quelques secondes
plus tard. **Une fois** ou **Deux fois** ramène les touches.

- Toucher un favori le lance sur l'enceinte sélectionnée.
- **⋯** propose **Mettre sur une touche…**, **Ajouter à Local** et **Retirer des favoris
  STR** (après confirmation).
- **★ Ajouter ce qui joue** garde la radio que l'enceinte joue ; dans la recherche,
  **⋯ Touches, Local…** propose **★ Ajouter aux favoris STR**.
- Une station Pandora s'affiche, mais se lance depuis l'application STR.
- **Ranger la liste** (dès deux favoris), ou un appui long sur un favori puis le glisser sur un autre, change l'ordre, comme pour **Local**. L'ordre est envoyé à l'enceinte, qui le transmet aux autres enceintes STR et à l'application sur ordinateur.
- La pastille du bouton **★ STR** indique le nombre de favoris.

### Trouver une station

Le champ de recherche interroge **radio-browser.info**, un annuaire ouvert tenu par des
bénévoles. La recherche reprend celle de l'application PC de STR :

- **Pays** (tous par ordre alphabétique, outre-mer compris : Martinique, La Réunion,
  Guadeloupe…) et **Langue** limitent la recherche ; **Trier** range les stations par
  popularité (votes), par écoutes, par tendance, par nom ou par débit. Changer l'un de ces
  choix relance la dernière recherche.
- Les **pastilles de genres** (Tous, Pop, Rock, Tubes, Jazz, Années 80…) filtrent par
  genre ; les deux premières dépendent du pays (Chanson et Levenslied pour la Belgique).
  **Plus de genres** ajoute les genres les plus fréquents de l'annuaire. Sans rien saisir,
  une pastille parcourt l'annuaire, comme la Top liste.
- **Top liste** affiche les stations les plus votées, avec ces filtres.
- Une recherche en plusieurs mots cherche aussi ces mots dans les genres (« rock belge »),
  et trouve un nom écrit avec une autre ponctuation (« Mi Soul » trouve « Mi-Soul »).
- Une adresse de flux collée dans le champ (http://… ou https://…) retrouve la station
  de l'annuaire qui la diffuse ; inconnue, elle s'affiche comme **Adresse collée**, qu'on
  peut écouter ou ranger comme une autre.
- **Voir plus**, sous les résultats, ajoute la page suivante.

**En service uniquement** (coché par défaut) écarte les stations que l'annuaire a trouvées
hors service à son dernier contrôle. Une station qu'on vient d'ajouter à l'annuaire, pas
encore contrôlée, reste visible. Si un nom ne donne que des stations signalées hors
service, elles s'affichent quand même, avec un avertissement : l'annuaire contrôle depuis
l'étranger, et une radio réservée à son pays y paraît morte alors qu'elle joue très bien
chez toi.

**Compatibles Bose uniquement** (coché par défaut, à laisser ainsi) écarte les formats que
les enceintes SoundTouch ne savent pas lire (Ogg, Opus, FLAC), qui produiraient un silence
sans message d'erreur. **Débit** cache les stations sous un débit choisi ; celles dont le
débit est inconnu restent. Ces deux filtres agissent sur la liste reçue, sans nouvelle
recherche, et le nombre de stations masquées s'affiche sous le titre des résultats.

**Une station manque ?** Le lien sous les résultats ouvre radio-browser.info, où chacun
peut l'ajouter : elle devient trouvable ici, et pour tout le monde.

Touche un résultat : la ligne s'ouvre et propose trois choix, sans ambiguïté possible.

- **📱 ▶ Écouter sur ce téléphone** (ou **cette tablette**) : la station joue sur
  l'appareil, pour l'entendre avant de la diffuser. Le bouton devient **📱 ■ Arrêter** ;
  une barre au-dessus des résultats dit ce qui joue, avec **■ Arrêter** et **🔊 Diffuser
  sur …**. Une seule écoute à la fois ; elle s'arrête quand on quitte l'onglet ou
  l'application, et quand on diffuse la station sur l'enceinte. Hors Wi-Fi, elle utilise
  les données mobiles (environ 1 Mo par minute à 128 kbit/s). Si une station ne joue pas
  sur l'appareil, elle peut quand même jouer sur l'enceinte : l'agent STR convertit des
  formats que le lecteur d'Android ne lit pas.
- **🔊 Diffuser sur Cuisine** : avec le nom complet de l'enceinte sélectionnée, la station
  part sur l'enceinte, sans rien enregistrer.
- **⋯ Touches, Local…** ouvre une feuille d'actions avec **Diffuser sur Cuisine**,
  **★ Ajouter aux favoris STR** (agent récent),
  **Ajouter à Local**, puis **① Affecter à cette touche** si la touche est libre, ou
  **① Remplacer Bel RTL** si elle est occupée — le nom de la station déjà présente est
  affiché, pour éviter d'écraser celle à laquelle on tenait.

**L'affectation exige l'agent STR.** Sans lui, seule l'écoute immédiate est possible ;
l'enregistrement se fait alors en maintenant la touche appuyée sur l'enceinte elle-même,
ou depuis l'application STR de bureau.

Avec la seconde rangée, la feuille propose douze touches : **①** à **⑥**, puis **①×2**
à **⑥×2**. Une station ne vit que sur une touche : si elle est déjà rangée ailleurs,
l'agent refuse et l'application dit sur quelle touche elle se trouve.

---

## 6. L'onglet Sources

![Sources](../images/04-sources.jpg)

**Bluetooth**, **AUX** et **Veille** en haut : trois raccourcis directs.

**Bluetooth** (sur une enceinte qui a le Bluetooth) : **Appairer un appareil** met l'enceinte en mode appairage ; choisis-la ensuite dans les réglages Bluetooth du téléphone, de la tablette ou de l'ordinateur. Une fois l'appareil appairé, l'enceinte passe d'elle-même sur Bluetooth. **Oublier les appareils** efface, après confirmation, tous les appareils appairés : chacun devra être appairé de nouveau.

**Spotify** ne se pilote pas depuis cette application. Ouvre Spotify sur ton téléphone et
choisis l'enceinte dans le sélecteur d'appareils (Spotify Connect) : elle y apparaît dès
que l'agent STR tourne.

**Sources de l'enceinte** liste ce que l'enceinte déclare, avec son état : `READY`
signifie disponible, `UNAVAILABLE` que la source existe mais n'est pas utilisable —
typiquement un service de streaming dont le compte n'est plus joignable depuis l'arrêt
du cloud.

**Jouer un flux** accepte l'adresse d'un flux audio direct — un `.mp3` ou un `.m3u8` —
et le lance sur l'enceinte. Utile pour une webradio absente de l'annuaire. Cette
fonction demande l'agent STR.

**Bibliothèque musicale** (agent STR requis) ouvre la musique de tes serveurs du réseau — un NAS Synology, une FRITZ!Box, Plex… — et de la clé USB branchée sur l'enceinte. C'est l'agent qui les cherche et lit leurs dossiers : la liste montre les serveurs activés sur l'enceinte. **Ajouter un serveur** montre ceux que l'enceinte voit sur le réseau : **Activer** en fait une source de musique de cette enceinte, et il se parcourt aussitôt ; la lecture sur l'enceinte peut demander quelques minutes la première fois. Quand aucun serveur n'est activé, cette liste s'affiche d'elle-même. Touche un serveur, puis un dossier ; **Remonter**, ou le bouton retour d'Android, revient d'un cran, et **Afficher la suite** lit les dossiers de plus de 200 éléments.

Sur chaque morceau, le **haut-parleur** le joue sur l'enceinte, le **casque** l'écoute sur ce téléphone ou cette tablette, lu directement sur le serveur : il faut être sur le même Wi-Fi. **Jouer le dossier sur l'enceinte** lance tout le dossier dans l'ordre des pistes, ou les albums d'un dossier d'artiste ; **Suivant** passe au morceau suivant. Pour garder ce qui joue sur une touche : onglet Lecture, **Garder ce qui joue sur une touche**. Dans un dossier de plusieurs morceaux, le haut-parleur joue ce morceau puis la suite du dossier : suivant, précédent, aléatoire et répétition fonctionnent (pour les morceaux affichés).

Pendant l'écoute sur l'appareil, une barre en bas de la page montre le morceau, son avancement et les boutons précédent, pause, suivant et arrêt ; à la fin d'un morceau, le suivant du dossier s'enchaîne. Fais glisser la petite boule de la barre pour avancer ou reculer dans le morceau. L'écoute s'arrête quand tu quittes la page. L'enceinte ne lit pas les fichiers FLAC ou WAV au-delà de 48 kHz : l'application le dit, et ils s'écoutent sur l'appareil. Un serveur éteint est signalé.

**Enregistrer** garde sur le téléphone un extrait de la radio internet que joue
l'enceinte, pour le réécouter ou l'envoyer (WhatsApp, e-mail…). Touche **Enregistrer** :
l'enregistrement s'arrête quand tu touches **Arrêter**, ou tout seul après 5 minutes. Il
continue écran éteint : une notification « Enregistrement en cours » affiche le compteur et
un bouton **Arrêter**. Au premier enregistrement, Android 13 et suivants demandent
d'autoriser les notifications ; si tu refuses, l'enregistrement se fait quand même, sans
notification.

Seules les radios internet dont le flux est accessible s'enregistrent : présélections STR,
stations trouvées dans l'annuaire, flux lancés à la main. Spotify, Deezer, Bluetooth et AUX
ne passent pas par le téléphone et ne peuvent pas être enregistrés, pas plus que les flux
HLS (`.m3u8`). Le téléphone ouvre le flux de la radio en parallèle de l'enceinte : l'écoute
n'est pas perturbée, mais l'enregistrement consomme des données, environ 1 Mo par minute.

La liste garde les 10 derniers enregistrements, avec la station, la date et la durée.
▶ les écoute sur le téléphone, ⤴ ouvre le partage d'Android, la corbeille supprime après
confirmation. Au-delà de 10, l'application refuse d'en faire un nouveau : supprime d'abord
celui dont tu n'as plus besoin. Les enregistrements restent dans l'application et
disparaissent si tu la désinstalles. La liste reste disponible même quand aucune enceinte ne répond : seul l'enregistrement est alors impossible.

Pendant l'écoute d'un enregistrement, une barre et un compteur apparaissent sous lui :
« 01:23 / 04:50 », la position et la durée. Fais glisser la barre pour te déplacer dans
l'enregistrement.

**Écouté récemment** reprend l'historique tenu par l'agent : touche une ligne pour
relancer. Une playlist, un album ou un artiste Spotify de la liste se relance aussi, avec l'agent STR 1.15.0 sur l'enceinte.

Un album ou un dossier de la bibliothèque est relancé en entier, pas seulement sa
première piste. Si le serveur de médias est éteint, l'application le dit au lieu
d'annoncer une lecture qui ne démarre pas.

---

## 7. L'onglet Groupes

![Groupes](../images/05-groupes.jpg)

**Enceinte maître** indique celle qui diffuse réellement — relevée sur les enceintes
elles-mêmes, et non supposée être celle que tu as sélectionnée.

**Enceintes à grouper** : coche celles qui doivent suivre, puis **Grouper**.
**Dissoudre** défait tout le groupe.

Une enceinte n'appartient qu'à un groupe à la fois, et c'est le maître qui le compose.
Si l'enceinte que tu as sélectionnée en suit une autre, **Grouper** est grisé et un
message te renvoie vers le maître.

L'option **Groupe permanent** demande à l'agent de reformer le groupe à la prochaine
lecture, au lieu de le laisser se défaire quand la musique s'arrête. L'application relit
désormais ce drapeau avant d'étendre un groupe existant et le rend tel quel : ajouter une
enceinte ne rétrograde plus un groupe permanent en groupe ordinaire.

**Volume du groupe** agit sur toutes les enceintes à la fois, en décalant les volumes
sans toucher aux écarts. Cuisine à 60 et salon à 30, monter le groupe de 10 donne 70 et
40, pas 70 et 35. Sous ce curseur, chaque enceinte du groupe a le sien. **Appliquer à
tout le groupe** met tout le monde à la même valeur, ce que fait aussi la touche **=**
de l'onglet Lecture. Ce bloc n'apparaît que lorsqu'un groupe existe.

Un groupe permanent reste tel que tu l'as composé. Mettre une de ses enceintes en veille
la sort du groupe qui joue sans la retirer du groupe enregistré : elle le rejoint à la
prochaine lecture. Et si un groupe permanent attend sa prochaine lecture, l'application
le signale et demande confirmation avant d'en former un autre à sa place.

Si aucun groupe ne joue, qu'un groupe ordinaire est enregistré et que tu coches **Groupe
permanent**, l'application demande aussi confirmation : un groupe permanent que l'agent
garderait de côté derrière lui serait remplacé.

**Paire stéréo** : deux SoundTouch 10 jouent ensemble en stéréo, l'enceinte sélectionnée à gauche, l'autre à droite. La carte n'apparaît que sur une SoundTouch 10 avec l'agent STR, qui doit aussi tourner sur l'autre enceinte. Choisis l'**Enceinte de droite**, donne un nom si tu veux, puis **Créer la paire** : les deux enceintes s'allument et la paire est vérifiée sur chacune avant d'être annoncée, ce qui peut prendre une minute. Une enceinte d'un groupe multi-pièces ne peut pas entrer dans une paire : défais d'abord le groupe.

Quand l'enceinte fait partie d'une paire, la carte montre son nom. **Renommer** envoie le nouveau nom aux deux enceintes (agent STR 1.16.0). **Défaire la paire**, après confirmation, rend chaque enceinte indépendante. **Dissoudre**, plus haut, ne défait que le groupe multi-pièces et laisse la paire en place.

---

## 8. L'onglet Réglages

![Réglages de l'enceinte](../images/07-reglages-enceintes.jpg)

Les rubriques **Langue** (avec le thème), **Contrôle depuis le téléphone**, **Mode écran**, **Volume de départ**, **Écran de l'enceinte**, **Réveils**, **Spotify & Deezer**, **Bibliothèque – touches** et **Sauvegarde** sont repliées : un appui sur leur titre ou sur la flèche à droite les ouvre ou les replie. Toutes sont repliées à chaque lancement de l'application.

**Enceinte sélectionnée** : nom, adresse et modèle. C'est l'enceinte que tu as choisie —
pas forcément celle qui reçoit les commandes. Quand elle suit un groupe, une ligne ambre
dit où partent réellement les commandes, et pourquoi.

**Renommer l'enceinte** : le nouveau nom de l'enceinte sélectionnée, celui qu'on voit ici, dans Spotify et dans les autres applications. « & » devient « + », « < » et « > » sont retirés : avec ces caractères, l'enceinte ne joue plus ni Spotify ni la bibliothèque musicale. Avec l'agent STR, le nom passe par lui.

**Langue** : français, anglais, allemand, néerlandais, espagnol, italien. Le changement est
immédiat, sans redémarrage, et il est mémorisé.

**Thème** : Système, Clair ou Foncé. « Système » suit le réglage d'affichage du
téléphone, y compris sa bascule automatique le soir.

**Contrôle depuis le téléphone** : deux cases, cochées au départ. **Touches de volume** : application ouverte, les touches du téléphone règlent l'enceinte. **Notification de lecture** : en quittant l'application pendant la lecture, la notification prend le relais, avec les touches de volume (voir [Hors de l'application](#hors-de-lapplication--notification-et-widget)). Le widget s'ajoute depuis l'écran d'accueil.

**Mode écran** : **Écran noir après** : de 1 à 15 minutes (5 au départ) sans toucher, le mode écran passe au noir ; un appui le rallume. **Molette de volume agrandie pendant** : de 3 à 30 secondes (5 au départ) sans toucher, la molette agrandie se réduit et la croix qui ferme disparaît. **Titres et boutons en paysage** : à gauche, au centre (au départ) ou à droite de la zone à côté de la pochette ; en portrait, tout reste centré. **Afficher l'heure** et **Afficher le nom de l'enceinte** : sans l'un ni l'autre, la pochette et les titres prennent toute la hauteur de l'écran. Voir [Mode écran](#mode-écran).

**Volume de départ** : le niveau que prend l'enceinte quand on l'allume et qu'elle se met
à jouer. Coche la case, choisis le niveau, puis **Enregistrer le volume de départ**. Un
volume réglé pendant l'écoute n'est jamais modifié. Depuis STR 1.11.0, l'enceinte retient aussi, pour chaque station, de combien tu montes ou baisses le volume juste après l'avoir lancée, et la redémarre là la fois suivante (au plus 8 crans, jamais au-delà du volume maximum, pas en groupe). Le volume de départ reste prioritaire : quand une lecture allume l'enceinte, c'est lui qui s'applique, et un réveil garde son propre volume.

**Écran de l'enceinte** : sur une enceinte dont STR sait dessiner l'écran (SoundTouch 20,
30, Portable), les mêmes réglages que dans l'application STR sur ordinateur : **Titre en
cours** (avec **Artiste**, **Titre** ou **Les deux**), **Heure pendant la lecture, en
Bluetooth et AUX**, **Message quand une touche ne peut pas jouer**, **Notifications
(touche enregistrée, touche vide)** et **Logo STR au démarrage**. Seules les lignes que
l'enceinte sait faire apparaissent, et une enceinte sans écran ne montre pas la carte.
Chaque case s'enregistre dès qu'on la touche. **Dire bonjour** affiche HELLO et le nom de
l'enceinte sur son écran pendant quelques secondes : pratique pour savoir laquelle est
laquelle.

Avec l'agent STR 1.15.0, deux pastilles sous **Titre en cours** choisissent quand le titre s'affiche : **Toujours**, ou **10 s à chaque changement** (le titre apparaît dix secondes à chaque nouveau morceau, puis l'écran s'éteint ; avec **Heure pendant la lecture, en Bluetooth et AUX** cochée, c'est l'heure qui s'affiche).

**Réveils** : ceux de l'enceinte sélectionnée — un réveil ne fait sonner que l'enceinte
sur laquelle il est enregistré, même dans un groupe. Chaque réveil joue une touche (1 à 6,
ou 1 à 6 pressée deux fois), à l'heure et les jours choisis (les raccourcis **Lun → Ven**, **Week-end** et **Tous les jours** cochent les jours d'un coup ; chaque case reste modifiable). On règle aussi son volume
(ou on laisse celui de l'enceinte), l'arrêt automatique et la durée de répétition. La
carte affiche le prochain réveil tel que l'enceinte le prévoit, et prévient si son
horloge n'est pas encore à l'heure. Si le fuseau horaire de l'enceinte est vide (UTC),
celui du téléphone est enregistré avec le réveil suivant. Les réveils modifiés ailleurs —
page téléphone STR, application de bureau — ne sont pas écrasés : l'application
n'enregistre que ce que tu as changé. Agent STR requis. L'heure se règle sur le cadran du téléphone. La corbeille d'une ligne supprime le réveil, après confirmation.

**Montée progressive** (agent STR 1.13.0 ou plus récent) : avec un volume choisi, la case fait démarrer le réveil doucement ; il atteint son volume en une minute. Toucher au volume pendant la montée l'arrête.

**Jours sans réveil** (dans la carte des réveils) : aucun réveil de cette enceinte ne sonne ces jours-là. Choisis une date, ou une période **Du** … **Au** … ; sur une période, décoche les jours de la semaine à ne pas prendre (par exemple, seulement les mercredis de juillet). Chaque date s'affiche avec son jour, et des jours qui se suivent forment une seule ligne. **Jours fériés du pays** ajoute les jours fériés nationaux des douze prochains mois pour le pays choisi (par défaut celui du téléphone) : Belgique, France, Luxembourg, Suisse, Pays-Bas, Allemagne, Autriche, Espagne, Italie, Royaume-Uni (Angleterre et pays de Galles) ou États-Unis. L'application les tient à jour à chaque ouverture des réveils et retire les dates passées ; un jour férié retiré de la liste n'est pas remis. Les jours propres à une région n'y sont pas : ajoute-les à la main. L'enceinte garde 120 jours au plus (60 sur un agent plus ancien).

**Touche de répétition** (dans la carte des réveils) : coche la touche de la télécommande
qui répète un réveil qui sonne — **AUX**, **Pouce levé** ou **Pouce baissé** — puis
**Enregistrer la touche de répétition**. Hors réveil, un pouce ne fait rien et AUX passe
sur l'entrée AUX comme d'habitude. Un pouce qui porte déjà une autre action (minuterie de
sommeil, graves…) l'indique ; la cocher la remplace, et l'application le dit avant.
Seules les cases que tu changes sont écrites : une action réglée ailleurs sur une autre
touche reste. Une touche qui porte un groupe enregistré est refusée par l'enceinte, qui
dit pourquoi. Un pouce coché ici n'ajoute plus les titres Spotify aux Titres likés.

**Spotify & Deezer** : **Ouvrir** affiche une page pour l'enceinte qui reçoit les
commandes. Il n'y a pas de connexion à faire dans l'application : le compte Spotify arrive
sur l'enceinte quand on la choisit dans Spotify (l'entrée qui se termine par « (STR) »), et
une nouvelle connexion Deezer n'est pas possible sans le cloud Bose. La page dit quel
compte Spotify est sur l'enceinte (et si Spotify le refuse), ouvre Spotify, montre l'état
de Deezer (**Vérifier à nouveau**, **Déconnecter**, après confirmation), fait jouer un lien
Deezer — collé, ou partagé depuis l'application Deezer avec **Partager → SoundReborn
Remote** — et garde ce qui joue sur une touche, playlist Spotify ou Deezer comprise. Deezer
demande STR 1.9.0 ou plus récent ; il est encore en bêta chez STR. La page rappelle aussi les touches pouce de la télécommande : pendant que le Spotify de STR joue, pouce levé ajoute le titre à tes Titres likés, pouce baissé l'en retire. Dans la carte Deezer, **Voter chez Deezer** ouvre l'idée « ST Reborn » de la communauté Deezer, avec les étapes pour voter et commenter : seul Deezer peut rouvrir une nouvelle connexion.

Avec STR 1.10.0 ou plus récent, la carte **Deezer dans la maison** montre chaque enceinte STR et sa connexion Deezer : elle fonctionne, n'en a pas, Deezer la refuse, ou l'enceinte ne répond pas ; et si elle utilise le même compte que l'enceinte de la page. **Copier ici** envoie la connexion que garde cette enceinte à une enceinte du même compte dont Deezer ne fonctionne pas ; **Copier vers toutes celles qui en ont besoin** le fait pour toutes. Quand Deezer refuse la connexion actuelle et que STR en garde une plus ancienne du même compte, **Utiliser l'ancienne connexion** la remet.

**Batterie** (SoundTouch Portable, agent STR 1.10.2 ou plus récent) : la charge de l'enceinte sélectionnée, la case **Bip quand la batterie est faible** (l'enceinte bipe à 20 % puis à 10 %, seulement allumée), enregistrée dès qu'on la touche, et **Essayer le bip**, qui montre l'avertissement et fait le bip tout de suite.

**Bibliothèque – touches** (agent STR 1.17.0) : une touche sur laquelle tu as gardé un dossier de la bibliothèque musicale ou une liste de lecture reprend d'habitude là où elle s'était arrêtée. Avec **Toujours commencer au premier morceau**, chaque appui repart du début (d'un morceau au hasard en lecture aléatoire). Le réglage vaut pour l'enceinte sélectionnée et s'enregistre dès qu'on touche la case.

**Recherche** : le balayage du réseau, et la saisie manuelle d'une adresse IP. La
découverte interroge d'abord le mDNS et ne balaie le sous-réseau que si elle ne trouve
rien. Le balayage est restreint aux plages d'adresses privées : il n'atteint donc jamais
un réseau mobile ni un tunnel VPN.

**Enceintes connues** : la liste mémorisée. **Utiliser** bascule dessus, **✕** l'oublie.
Une enceinte marquée **« Pas de STR — prête pour l'installation »** répond correctement
mais n'a pas l'agent ; un bloc explicatif apparaît alors plus bas, avec un lien vers le
site du projet STR.

Une enceinte dont l'agent est antérieur à la version 1.8.0 fait apparaître un bloc
semblable, **Agent STR trop ancien**, et sa carte dans l'onglet Lecture porte la mention
« trop ancien ».

**Agent STR : nouvelle version** : au plus une fois par jour, à l'ouverture des Réglages,
l'application lit sur GitHub la dernière version de l'agent STR. Quand des enceintes
connues ont un agent plus ancien, une carte les nomme, avec **Nouveautés** et **Plus
tard** (la carte revient à la version suivante), et leur carte dans l'onglet Lecture porte
« 1.9.1 dispo ». L'agent se met à jour avec l'application STR sur ordinateur. La case
**Vérifier automatiquement** de la carte **Mise à jour** coupe aussi cette lecture.

**Diagnostic** : *Interroger l'enceinte* porte sur l'enceinte **sélectionnée** — nom,
modèle, identifiant, version du firmware, l'agent avec son port et sa version relue en
direct sur 17008 et 8888, l'état des notifications, la plage de graves, la liste des
points d'API reconnus, et ce que chaque enceinte connue déclare de la zone en cours.
C'est l'information à joindre à un signalement de problème. *Vider le cache des logos*
force le retéléchargement des images de stations.

**Redémarrer l'enceinte** (sous *Interroger l'enceinte*, agent STR 1.15.0) : après confirmation, l'agent redémarre l'enceinte entière — environ une minute sans son — ou, quand l'enceinte ne peut pas redémarrer sans risque, l'agent seul, en quelques secondes. La question dit lequel des deux. Refusé pendant une mise à jour de l'agent.

**Sauvegarde** : un seul fichier avec tout ce qui peut se perdre. D'abord ce qui ne vit
que dans le téléphone — les présélections « Local », les textes gardés du message vocal
et les réglages de l'application (langue, thème, **Vérifier automatiquement**, volume des
messages, enceintes connues) ; une mise à jour les garde, une désinstallation les efface,
y compris celle qu'Android impose avant d'installer un APK signé d'une autre clé. Ensuite
ce que l'agent STR garde pour l'enceinte sélectionnée — les touches 1 à 12 (une touche
Spotify avec sa playlist), les réveils, les volumes de départ et maximum, la touche de
répétition et les réglages de l'écran. La carte nomme l'enceinte comprise ; sans enceinte
avec l'agent STR, seule l'application est sauvegardée.

Les ambiances font partie des réglages sauvegardés ; à la restauration, celles qui manquent sont ajoutées (huit au plus).

**Sauvegarder dans un fichier** crée le fichier et ouvre le partage (Drive, e-mail,
Fichiers…). **Restaurer depuis un fichier…** dit d'abord ce qui va être fait, puis, après
confirmation : les présélections et textes du fichier qui manquent sont ajoutés, sans rien
remplacer ni supprimer ; ses réglages remplacent ceux de l'application, et ses enceintes
s'ajoutent à la liste ; la partie enceinte va sur l'enceinte sélectionnée — ce qui sert
aussi à recopier une enceinte sur une autre. Les touches du fichier remplacent celles de
l'enceinte, les autres restent ; ses réveils sont remplacés ; sans seconde rangée sur
l'enceinte visée, les touches 7 à 12 sont passées ; volume maximum et écran ne sont écrits
que si l'enceinte visée les gère. Le compte rendu dit ce qui a été restauré et ce que
l'enceinte a refusé. Le groupe permanent n'est pas sauvegardé. Une touche Spotify ne joue
que si l'enceinte est connectée au même compte Spotify. Les fichiers des versions
précédentes (favoris seuls ou enceinte seule) se restaurent aussi.

**Mise à jour** (version installée depuis GitHub) : l'application regarde à chaque lancement, auprès de GitHub, si une version plus récente est publiée ; la case
**Vérifier automatiquement** le coupe. **Vérifier maintenant** le fait à la demande. Quand
une version existe, une bannière apparaît aussi dans l'onglet Lecture (**Nouveautés**,
**Plus tard**, **Installer**). **Plus tard** la cache jusqu'au prochain lancement. **Installer** télécharge l'APK, vérifie qu'il a exactement
la taille et l'empreinte SHA-256 publiées sur GitHub, puis ouvre l'installateur d'Android,
où tu confirmes. La première fois, Android demande d'autoriser SoundReborn Remote à
installer des applications. Android refuse d'installer par-dessus un APK signé d'une
autre clé : une version de test lancée depuis Visual Studio ne se met pas à jour ainsi.

**Soutenir SoundReborn Remote** : **Offrir un café sur Ko-fi** ouvre la page
[ko-fi.com/bnoitdev](https://ko-fi.com/bnoitdev) dans le navigateur. Le don se fait sur le
site de Ko-fi ; rien n'est débloqué en échange, l'application reste la même pour tout le
monde. Cette carte n'existe pas dans la version Google Play.

**À propos** : le logo et la version de l'application, le développeur (son nom et son
adresse de contact, qui s'ouvre dans la messagerie) ; un appui sur un logo l'affiche en grand, le crédit au projet STR avec un
lien vers son site dans la langue choisie, et les mentions légales. Le texte sur le projet STR se déplie d'un appui sur son titre. À droite du développeur, un QR code ouvre sur un autre appareil la page de la dernière version sur GitHub, pour y télécharger l'APK ; un appui l'affiche en grand. Il n'existe pas dans la version Google Play.

---

## 9. Gestes

**Balayer horizontalement** fait passer d'un onglet au suivant ou au précédent :
Lecture → Présélections → Sources → Groupes → Réglages. Le geste doit être franc et
rapide ; un glissement lent n'est pas interprété comme un changement d'onglet.

Un balayage qui commence **sur un curseur** est capté par le curseur : c'est voulu, sans
quoi le volume deviendrait impossible à régler. Commence le geste sur une zone neutre.

**Appui long sur l'icône de l'application** (lanceur d'Android) : **Tout en veille** met
en veille chaque enceinte connue qui a l'agent STR — une enceinte sans agent n'est pas
touchée, car sa seule commande de veille l'allumerait si elle était éteinte —, puis
viennent les deux premières **ambiances** et **Touche 1** à **Touche 3** (sur l'enceinte
sélectionnée), quatre raccourcis en tout ; sans ambiance, les trois touches. L'application
s'ouvre sur l'onglet Lecture et dit ce qui a été fait. On peut poser ces raccourcis sur
l'écran d'accueil.

---

## 10. Que faire si…

**Le balayage ne trouve aucune enceinte.**
Vérifie que le téléphone est sur le même Wi-Fi que les enceintes, et non sur le réseau
invité ni sur les données mobiles. Certaines box isolent les appareils entre eux : ce
réglage porte souvent le nom d'*isolation AP* ou de *mode client*. Si tu connais
l'adresse IP, saisis-la à la main dans Réglages.

**L'enceinte apparaît, mais rien ne répond.**
Elle est probablement en veille profonde. Réveille-la avec le bouton d'alimentation de
l'onglet Lecture, ou touche une touche physique de l'enceinte.

**Une présélection ne fait rien.**
Une touche vide n'a rien à lancer. Vérifie aussi que l'enceinte n'est pas éteinte.

**Aucun logo de station ne s'affiche.**
Vide le cache des logos dans le diagnostic. Si le problème persiste pour une station
précise, c'est son propre serveur d'images qui est en cause.

**La version de l'agent est absente sur une enceinte.**
Soit l'agent n'y est pas installé, soit il est trop ancien pour publier son numéro de
version. Relance un balayage.

**Le groupe ne se forme pas.**
Les deux enceintes doivent être allumées et joignables. Si l'une d'elles n'a pas l'agent
STR, le groupage passe par le firmware, moins fiable et parfois refusé sans message.

**L'application est dans la mauvaise langue.**
Réglages → Langue. Le choix prime sur la langue du téléphone.

**Le bouton Enregistrer est grisé.**
Le message sous le titre en donne la raison : rien ne joue, la source n'est pas une radio
internet, ou l'adresse du flux de cette station n'est pas connue. Relance la station depuis
une présélection ou l'annuaire, puis rouvre l'onglet Sources.

**L'enceinte ne joue pas le message vocal.**
Le message sous la carte en donne la raison. Si l'enceinte n'est pas venue le chercher, le
Wi-Fi isole sans doute les appareils (réseau invité). Un appui trop bref n'envoie rien :
garde le doigt sur le bouton pendant que tu parles. Le texte lu demande que l'enceinte ait
accès à internet. Quand un message n'est pas parti, **Réessayer**, à côté de la raison, le renvoie tel quel,
sans le réenregistrer.

**Mes présélections « Local » ont disparu après une mise à jour.**
Une mise à jour normale les garde. Elles disparaissent quand l'application a été
désinstallée — Android l'exige pour passer d'une version signée d'une autre clé, par
exemple d'une version de test lancée depuis Visual Studio à la version publiée. Exporte-les
dans Réglages → **Sauvegarde** avant, puis importe le fichier.

---

## 11. Limites connues

- **Pas de réglage des aigus.** L'API de l'enceinte n'en expose aucun.
- **L'application n'installe pas l'agent STR.** Cela demande un accès système à
  l'enceinte et un redémarrage ; c'est le travail de l'outil STR pour PC ou Mac.
- **Version de l'agent : 1.15.0 recommandée, 1.8.0 au minimum.** En dessous de la 1.15.0, le bandeau de l'onglet Lecture dit ce qui manque.
- **Spotify se pilote depuis Spotify**, par Spotify Connect.
- **L'écoute de la bibliothèque sur l'appareil** s'arrête quand on quitte sa page : pas encore d'écoute écran éteint, ni de commandes sur l'écran de verrouillage.
- **Android uniquement.** Il n'existe pas de version iOS.
- **Seconde rangée, minuterie et « garder ce qui joue » demandent un agent STR récent.**
  Sur un agent plus ancien, ces commandes n'apparaissent pas ou sont refusées.
- **Paires stéréo.** L'application ne crée ni ne défait de paire stéréo. Une paire ne
  peut pas diriger un groupe ; avec un agent STR 1.6.3 ou plus récent, elle peut en
  rejoindre un, lancé depuis une autre enceinte.
- **Enregistrement : radios internet seulement**, 5 minutes au plus par enregistrement,
  10 enregistrements gardés.
- **Copie des touches : agent STR 1.6.5 ou plus récent** sur l'enceinte source.
- **« J'aime » et « Je n'aime pas » : agent STR 1.8.1 ou plus récent.** Le titre va dans le
  compte Spotify avec lequel l'enceinte est connectée.
- **Renommer et effacer une touche : agent STR 1.8.0 ou plus récent ; le morceau d'une
  touche Spotify : 1.8.2 ou plus récent.**
- **Message vocal sur tout un groupe : agent STR 1.15.0 ou plus récent.** Le texte lu
  passe par la voix de Google : il quitte ton réseau, et l'enceinte doit avoir accès à
  internet.
- **Présélections « Local » : radios seulement**, gardées dans ce téléphone.
- **Spotify : pas de déplacement dans le morceau.** La barre d'avancement se lit, mais ni
  l'agent STR ni le firmware Bose ne permettent d'avancer ou de reculer dans un titre
  Spotify. Précédent et suivant restent sous **Commandes**.
- **Aléatoire et répétition : agent STR 1.10.0 ou plus récent**, et seulement pendant que le Spotify de STR joue.
- **Jours fériés : nationaux seulement**, calculés par l'application ; les jours d'une région, d'un canton ou d'un Land s'ajoutent à la main.
- **Aléatoire et répétition d'un dossier :** seulement pendant qu'un dossier de la bibliothèque joue sur l'enceinte. **Déplacer la lecture :** un morceau de la bibliothèque, pendant qu'il joue.
- **Deezer dans la maison : agent STR 1.10.0 ou plus récent.**
- **Batterie de la Portable : agent STR 1.10.2 ou plus récent.**
- **Paire stéréo : deux SoundTouch 10, avec l'agent STR sur les deux.** Renommer une paire demande l'agent 1.16.0 ; **Toujours commencer au premier morceau**, l'agent 1.17.0.
- **Fichiers partagés** : le téléphone les sert lui-même. Si Android arrête l'application (notification de lecture coupée, économie de batterie agressive), la lecture s'arrête au fil du morceau en cours.
- **Widget** : il ne se met pas à jour seul ; ce qui change ailleurs (télécommande, autre téléphone) n'y apparaît qu'à la relecture suivante.
- **Ambiances : huit au plus**, gardées dans ce téléphone (et dans la sauvegarde) ; un autre téléphone ne les voit pas.
- **Liens Spotify, playlist Spotify dans une ambiance ou passée à une autre enceinte : agent STR 1.15.0 ou plus récent**, avec un compte Spotify Premium sur l'enceinte. Un morceau seul ne se lance pas ainsi.
- **Tuile des réglages rapides** : lecture/pause seulement.

---

## 12. Mentions

SoundReborn Remote est un projet personnel, publié sous licence MIT.

Il n'est **ni produit ni approuvé par Bose Corporation**. « Bose » et « SoundTouch » sont
des marques de Bose Corporation, citées ici uniquement pour indiquer la compatibilité.

Il est **indépendant du projet STR** : ni développé, ni maintenu, ni pris en charge par
lui. Les problèmes rencontrés avec cette application sont à signaler
[sur son dépôt](https://github.com/ben240374/SoundRebornRemote/issues), et non au projet
STR.

L'agent **STR (SoundTouch Reborn)** est l'œuvre de Jens Roggenfelder
([JRpersonal](https://github.com/JRpersonal/streborn)) — <https://st-reborn.de>. Sans
lui, cette application n'aurait rien à piloter.

L'annuaire de stations est fourni par [radio-browser.info](https://www.radio-browser.info).

Le code a été écrit avec Claude (Anthropic).

Pour soutenir l'application : <https://ko-fi.com/bnoitdev>.
