# SoundReborn Remote — Manual de uso

Versión 1.20.0 · Android 7 y posteriores

> Idiomas: [Français](fr.md) · [English](en.md) · [Deutsch](de.md) · [Nederlands](nl.md) · **Español** · [Italiano](it.md)

---

## Índice

1. [Lo que hace falta antes de empezar](#1-lo-que-hace-falta-antes-de-empezar)
2. [Instalación](#2-instalación)
3. [Primer arranque](#3-primer-arranque)
4. [La pestaña Reproducción](#4-la-pestaña-reproducción)
5. [La pestaña Presintonías](#5-la-pestaña-presintonías)
6. [La pestaña Fuentes](#6-la-pestaña-fuentes)
7. [La pestaña Grupos](#7-la-pestaña-grupos)
8. [La pestaña Ajustes](#8-la-pestaña-ajustes)
9. [Gestos](#9-gestos)
10. [Qué hacer si…](#10-qué-hacer-si)
11. [Límites conocidos](#11-límites-conocidos)
12. [Avisos](#12-avisos)

---

## 1. Lo que hace falta antes de empezar

SoundReborn Remote controla altavoces **Bose SoundTouch** desde un teléfono o una tableta
Android. Todo ocurre en tu red local: sin cuenta, sin servicio en línea, sin datos que
salgan de casa.

Cuatro condiciones:

- **El teléfono y los altavoces en la misma wifi.** Cuidado con las redes de invitados y
  con los routers que aíslan los aparatos entre sí: en ese caso no se encontrará nada.
- **El agente STR instalado en los altavoces.** Es lo que sustituye a la nube de Bose
  desde que se apagó, el 6 de mayo de 2026. Sin él la aplicación sigue funcionando, pero
  limitada a lo que expone el firmware por sí solo: volumen, graves, teclas ya guardadas.
  La búsqueda de emisoras, la asignación de teclas y la agrupación fiable pasan todas por
  el agente.
  La instalación se hace con la herramienta STR para PC o Mac — <https://st-reborn.de>.
  **Esta aplicación no lo instala**; solo señala los altavoces que no lo tienen.
- **Un agente STR 1.8.0 o posterior para cambiar grupos.** Con un agente más antiguo,
  la aplicación lo indica y no toca los grupos; todo lo demás funciona.
- **Android 7 o posterior.**

---

## 2. Instalación

La aplicación no se distribuye por Play Store. Se descarga en la página *Releases* del
proyecto: <https://github.com/ben240374/SoundRebornRemote/releases>

1. Descarga el archivo `.apk` en el teléfono.
2. Ábrelo. Android pedirá permiso para instalar desde un origen desconocido: concédeselo a
   la aplicación que ha descargado, normalmente el navegador.
3. Instala y abre.

Después, la aplicación avisa ella misma de las nuevas versiones y sabe instalarlas
(pestaña Ajustes, **Actualización**).

En el primer arranque no se pide ningún permiso especial: la aplicación no accede ni a los
contactos, ni a la ubicación, ni al almacenamiento.

---

## 3. Primer arranque

La aplicación se abre en el idioma del teléfono si lo conoce — francés, inglés, alemán,
neerlandés, español, italiano — y en inglés en caso contrario. Podrás cambiarlo cuando quieras.

Al iniciar, una breve página de apertura muestra el logotipo, el nombre de la aplicación y «By BNoIT», y luego deja paso a las pestañas; una pulsación la salta.

En el primer arranque no hay ningún altavoz conocido. Ve a **Ajustes** y luego a
**Escanear la red local**.

![Ajustes](../images/06-reglages.jpg)

La búsqueda se hace en dos tiempos. Primero pide a los aparatos que se anuncien (mDNS):
es la vía rápida, dos o tres segundos. Si nadie responde, consulta una por una las 254
direcciones de la subred en el puerto 8090, lo que tarda unos segundos más pero funciona
incluso donde se filtra el multicast.

Los altavoces encontrados aparecen bajo **ALTAVOCES CONOCIDOS**. Toca **Usar** en el que
quieras controlar. Queda memorizado: en el siguiente arranque la aplicación se reconecta
sola.

Si el escaneo no encuentra nada pero conoces la dirección IP del altavoz, escríbela en el
campo previsto y toca **Añadir**.

---

## 4. La pestaña Reproducción

La pantalla principal, la que se abre para actuar deprisa.

![Reproducción](../images/01-lecture.jpg)

### Elegir el altavoz

Arriba, una tarjeta por altavoz conocido, con su modelo y la versión de su agente STR. La
tarjeta con borde azul es el altavoz que se controla; toca otra tarjeta para cambiar, sin
pasar por los ajustes.

Bajo el pequeño altavoz de cada tarjeta, un punto indica el estado del altavoz: **verde**, está encendido (reproduce, está en pausa o espera una fuente); **gris**, está en reposo; sin punto, no responde. Cada altavoz se vuelve a leer cada 30 segundos aproximadamente, el controlado al momento. El enlace con el altavoz (directo o sondeo) se ve en Ajustes, **Diagnóstico**. Al lado, unos arcos indican el **Wi-Fi** del altavoz: cuatro con una señal excelente, tres buena, dos regular (en naranja), uno débil (en rojo); una **toma de red (RJ45)** significa que está conectado por cable. Nada cuando no se sabe. La señal se lee en el propio altavoz cada cinco minutos aproximadamente.

Un altavoz que forma parte de un par estéreo muestra el nombre del par en su tarjeta. Cuando la aplicación pasa a segundo plano (minimizada o con la pantalla apagada), deja de consultar los altavoces; al volver, lo relee todo enseguida. Cuando existe una versión más reciente del agente STR, aparece en rojo oscuro junto a la versión («1.10.2 disponible»). Un SoundTouch Portable muestra además su carga («🔋 62 %», «cargando», «conectado a la red» o el tiempo restante), en rojo al 20 % o menos con batería (agente STR 1.10.2 o posterior).

**Agente STR atrasado.** Esta versión de la aplicación está hecha para el agente STR 1.15.0. Cuando un altavoz conocido tiene un agente más antiguo, un aviso ámbar en la parte superior de la pestaña Reproducción lo nombra con su versión y dice lo que no funcionará en él. No se bloquea nada por ello: las funciones demasiado recientes se ocultan o se rechazan con un mensaje (solo los grupos y las teclas requieren como mínimo el agente 1.8.0). **Cómo actualizar** explica la actualización desde la aplicación STR del ordenador y abre la página de ST Reborn; la cruz oculta el aviso hasta que cambie una versión. Una versión que la aplicación no pudo leer no cuenta.

### En este momento

La carátula, el título y la fuente de lo que suena. Para una emisora, su logotipo y su
nombre; para Spotify, la portada del álbum.

Cuando el altavoz conoce la duración de la canción (la entrada de Spotify del propio
altavoz, una pista de la biblioteca), aparece bajo el título una barra de progreso con el
tiempo transcurrido y la duración. No hay barra para una emisora ni para una tecla de
Spotify de STR: el agente aún no da la duración de sus canciones.

Para una pista de la biblioteca que el altavoz obtiene por sí mismo, la barra tiene una pequeña bola: deslízala para avanzar o retroceder en la pista. El agente STR solo lo permite mientras suena, no en pausa; para una emisora o Spotify, la barra sigue siendo una barra simple.

Cuando suena Spotify y el agente STR es la versión 1.8.1 o posterior, aparecen dos botones
bajo el título: **Me gusta** añade la canción actual a Tus me gusta, **No me gusta** la
quita, como las teclas de pulgar del mando. La canción va a la cuenta de Spotify con la que
el **altavoz** ha iniciado sesión, que no es necesariamente la de tu teléfono. Un altavoz
con pantalla muestra «LIKED» o «REMOVED».

Durante una tecla de Spotify (una presintonía que reproduce una lista de Spotify), el altavoz
solo conoce el nombre de la lista. Con el agente STR 1.8.2 o posterior, la aplicación muestra
en su lugar la canción, el artista y la carátula, con «Spotify · lista» como fuente; la
canción se vuelve a leer cada cinco segundos aproximadamente. Con STR 1.11.0 o posterior, una lista o un álbum iniciado desde la aplicación Spotify también muestra su nombre, en lugar de «Spotify».

Con una radio por internet, la aplicación muestra también la canción que anuncia la
emisora, como la pantalla del altavoz: el título en grande, el artista debajo y «emisora ·
Radio por Internet» como fuente. Una emisora que no envía nada, o solo su nombre, conserva
la presentación habitual; un texto sin artista (un programa, un anuncio) se muestra tal
cual. La canción se vuelve a leer cada cinco segundos aproximadamente.

**♪ ¿Qué canción era?**, al pie de la tarjeta, abre la lista de canciones que las emisoras anunciaron mientras la aplicación (o su notificación de reproducción) seguía el altavoz, de la más reciente a la más antigua, con la hora y la emisora. Solo se guardan los títulos que indican un artista: un programa o un anuncio no entra, y una canción que la emisora repite en menos de tres cuartos de hora se anota una vez. Al tocar una canción se ofrece **Buscar en Spotify** (la aplicación si está instalada, si no el sitio web), Deezer o YouTube, **Copiar «artista – título»** o **Quitar de la lista**; **Vaciar la lista** lo borra todo. La lista se queda en el teléfono (200 canciones como máximo) y la aplicación no envía nada a esos servicios.

Cuando no se anuncia nada (una emisora muda, la entrada AUX, el Bluetooth), **Identificar con Shazam** abre la aplicación Shazam, que escucha el altavoz por el micrófono del teléfono; sin Shazam, se abre su página de Play Store.

### Modo pantalla

El botón **Modo pantalla**, arriba de la tarjeta **Ahora mismo**, muestra a pantalla completa, sin las barras de Android, lo que suena en el altavoz: para un teléfono o una tableta apoyados en un mueble. Se ve la hora y el nombre del altavoz (ambos se pueden ocultar), la carátula o el logo de la emisora y, al lado (en horizontal) o debajo (en vertical), el título, el artista, la fuente y el avance de la canción cuando la fuente lo da. En horizontal, títulos y botones quedan centrados en la zona junto a la carátula, o alineados a la izquierda o a la derecha según el ajuste.

Bajo los títulos:

- una pequeña **rueda de volumen**. Un toque la agranda: pon el dedo en el anillo y gira, en el sentido de las agujas del reloj para subir; un toque breve en el centro silencia o devuelve el sonido. Vuelve a reducirse tras unos segundos sin tocarla (5 al principio, ajustable), o enseguida con un toque al lado. En un grupo regula todo el grupo;
- **anterior**, **reproducir/pausa** y **siguiente**. Con Spotify, Deezer, la biblioteca musical o el Bluetooth, anterior y siguiente cambian de canción. Si no (radio, nada en reproducción), lanzan la presintonía guardada anterior o siguiente, de 1 a 12 (de 1 a 6 sin segunda fila), dando la vuelta. Para una emisora concreta, cierra el modo pantalla y pasa por las presintonías.

Un toque en la pantalla, fuera de los botones, muestra arriba a la derecha una cruz que cierra el modo pantalla; desaparece sola tras el mismo tiempo que la rueda. El botón atrás de Android también cierra. La pantalla queda encendida mientras el modo está abierto. Sin tocarla durante el tiempo elegido en **Ajustes → Modo pantalla** (de 1 a 15 minutos, 5 al principio) se pone en negro; un toque la vuelve a encender sin lanzar nada. Un deslizamiento desde el borde de la pantalla muestra un momento las barras de Android.

### Mandos

Cuatro teclas: parar, anterior, reproducir/pausar, siguiente. Según la fuente, algunas no
tienen efecto: una radio en directo no se rebobina.

La banda verde **Reposo** apaga el altavoz; una vez apagado, pasa a leerse **Encender**.

Bajo la banda, **Temporizador de apagado** pone el altavoz en reposo tras 15 a 120
minutos. Mientras corre, el enlace muestra el tiempo restante; tócalo para cambiar la
duración o cancelar. En un grupo, la aplicación pregunta si debe apagarse todo el grupo o
solo el altavoz seleccionado. El temporizador vive en el agente STR del altavoz: sigue
corriendo si cierras la aplicación, pero un reinicio del altavoz lo cancela. El enlace
solo aparece si el agente conoce el temporizador. Con el agente STR 1.11.1 o posterior, la música baja poco a poco durante los dos últimos minutos, en lugar de cortarse de golpe.

Mientras suena el Spotify de STR (agente STR 1.10.0 o posterior), aparecen dos botones más: **aleatorio** lo activa o desactiva para la lista, **repetir** pasa de no repetir a toda la lista, luego a la canción sola y vuelve a no repetir. Un botón activado aparece en color; el icono de repetir cambia para la canción sola.

Mientras una carpeta de la biblioteca suena en el altavoz (iniciada desde la página **Biblioteca musical**, una tarjeta de Escuchado recientemente o una tecla que guarda una carpeta), aparecen los mismos dos botones: **aleatorio** mezcla la carpeta, **repetir** pasa de no repetir a toda la carpeta, luego a la pista sola y vuelve a no repetir. El agente STR guarda este ajuste para las carpetas siguientes, teclas incluidas. Nada para una emisora, Spotify (sus propios botones arriba) o el Bluetooth.

**Pasar a otro altavoz**, bajo el temporizador, hace que lo que suena continúe en otro altavoz: elígelo en la lista, retoma la emisora o la carpeta de la biblioteca, luego el altavoz de origen pasa a reposo y la aplicación controla el nuevo. El botón solo aparece si otro altavoz tiene el agente STR. Funciona con una radio y con la biblioteca musical (una carpeta o una pista suelta); no con el Bluetooth o la entrada AUX, ni con un altavoz que dirige un grupo (deshaz el grupo antes). Una radio vuelve al directo, una carpeta vuelve a empezar desde el principio. Una lista, un álbum o un artista de Spotify también pasa cuando el altavoz de llegada tiene el agente STR 1.15.0: retoma la lista con su propia cuenta de Spotify; si su motor de Spotify no lo consigue, el altavoz de origen sigue sonando y la aplicación dice por qué.

### Volumen

Silencio, igualar, menos, control deslizante, más. El porcentaje aparece a la derecha. En un grupo, el silencio anota el nivel de cada altavoz del grupo, el principal incluido, y luego pone su volumen a 0; una segunda pulsación devuelve a cada uno su nivel anterior (aunque la aplicación se haya cerrado entretanto; un volumen subido entretanto se conserva). Se nombra el que no haya seguido. Un altavoz solo conserva su propio silencio.

En un par estéreo, el control se titula «Volumen del par estéreo», seguido del nombre del par, y ajusta los dos altavoces juntos; no hay líneas **Por altavoz**.

Cuando el altavoz forma parte de un grupo, este control pasa a ser **el volumen de todo
el grupo**: moverlo desplaza todos los altavoces en la misma medida, lo que conserva el
equilibrio que has ajustado entre ellos. Cocina a 60 y salón a 30 — subir el grupo 10 da
70 y 40, no 70 y 35.

La tecla **=**, entre silencio y menos, hace lo contrario: pone *todos* los altavoces
del grupo en el valor mostrado. Grupo a 25, todos a 25. Solo aparece mientras hay un
grupo activo — en solitario, un altavoz no tiene nada que igualar.

Debajo del control, **Por altavoz** muestra una línea por miembro del grupo, con su
propio control y sus teclas − y +, para bajar la cocina sin tocar el salón. Un altavoz
apagado aparece atenuado y no responde: enviarle una orden solo haría esperar a la
aplicación para nada.

**Teclas de volumen del teléfono**: con la aplicación abierta, ajustan el altavoz controlado, de 2 en 2. El teléfono conserva sus teclas cuando él mismo reproduce sonido (escucha previa de una emisora, grabación), durante una llamada o cuando el altavoz está en reposo. El ajuste está en **Ajustes → Control desde el teléfono**.

Con el agente STR 1.15.0, silenciar un grupo pasa por el agente, en una sola petición: cada altavoz se silencia o recupera el sonido por sí mismo. Un altavoz que no siguió se trata de la forma habitual (volumen a 0 y luego el nivel anterior).

### Graves y presintonías

![Graves y presintonías](../images/02-lecture-graves.jpg)

Los graves van de -10 a +10 según el modelo. **No hay control de agudos**: la API del
altavoz no ofrece ninguno; no es un olvido de la aplicación.

Las seis presintonías se repiten aquí para ahorrar un cambio de pestaña. La tarjeta con
borde verde es la que suena.

Cuando el agente STR admite la segunda fila, aparecen sobre las tarjetas dos botones,
**Una vez** y **Dos veces**: el segundo muestra las seis emisoras que el altavoz inicia
al pulsar una tecla dos veces. La elección vale para las dos pestañas. Cada tarjeta muestra arriba el nombre de su tecla («Tecla 1» a «Tecla 6», en las dos
filas), y el botón **Dos veces** lleva un pequeño número: cuántas teclas de la segunda fila
tienen una emisora.

A la derecha de los botones, **Local** sustituye las tarjetas por tus presintonías
locales, guardadas en el teléfono (ver la pestaña Presintonías); **Una vez** devuelve las
teclas del altavoz. Estos botones muestran un dibujo en
lugar de una palabra: un dedo levantado para **Una vez**, dos dedos para **Dos veces**, un
teléfono para **Local**, una estrella para **★ STR**. Una pulsación larga muestra su nombre.

El botón **Una vez** también lleva un pequeño número: cuántas teclas de la primera fila
tienen una emisora.

**Guardar lo que suena en una tecla**, bajo las tarjetas, guarda en la tecla que elijas
lo que el altavoz reproduce en este momento — emisora, álbum o pista de la biblioteca.
También se guarda una lista o un álbum de Spotify o Deezer (las teclas de Spotify
necesitan Spotify Premium); AUX y Bluetooth no se pueden guardar así.

### Ambientes

Bajo las presintonías, la tarjeta **Ambientes** recupera con un toque una situación de escucha: qué altavoces suenan, qué reproducen y a qué volumen. Por ejemplo «Cocina mañana»: la cocina sola, Bel RTL, volumen 25; «Noche»: salón y cocina agrupados, una lista, 20 y 15, los demás altavoces en espera, apagado en 60 minutos.

- **＋ Nuevo ambiente** propone **Lo que suena ahora** —se toman los altavoces del grupo actual, lo que suena y los volúmenes, solo queda poner un nombre— o **Crearlo yo mismo**.
- En el editor: el nombre y un color; los altavoces que se marcan, uno de ellos el **principal** (el que reproduce; los demás lo siguen en grupo); **Ajustar el volumen de cada altavoz**, con un control por altavoz (sin esta casilla, los volúmenes no cambian); lo que suena —una **Tecla** del altavoz principal, una **Emisora** de «Local» o de «★ STR», una lista, un álbum o un artista de **Spotify** (pega su enlace) o **No cambiar nada**—; por último **Poner los demás altavoces en espera** y un **Temporizador**. **Probar** inicia el ambiente sin guardarlo, **Guardar** lo guarda.
- Un toque en un mosaico inicia el ambiente: el altavoz principal deja el grupo que seguía, arranca, el grupo se forma a su alrededor (o se deshace si está solo), cada altavoz toma su volumen, luego los demás pasan a espera y arranca el temporizador. Una barra muestra el avance; el mosaico se rodea de verde unos segundos cuando termina, y el altavoz principal pasa a ser el que controla la aplicación. Se nombra el altavoz que no se encuentra o que no siguió.
- **Editar**: un toque en un mosaico abre el editor, la cruz elimina el ambiente tras confirmarlo; **Hecho** vuelve a los mosaicos.

Ocho ambientes como máximo, guardados en el teléfono y en la copia de seguridad. Los dos primeros aparecen también en los accesos directos del icono (ver [Gestos](#9-gestos)). El grupo de un ambiente es un grupo normal: un grupo permanente memorizado sigue memorizado. Un grupo, una emisora, Spotify, el temporizador o las teclas 7 a 12 requieren el agente STR en el altavoz principal; Spotify requiere el agente 1.15.0 y una cuenta de Spotify Premium en el altavoz.

### Mensaje de voz

La tarjeta **Mensaje de voz** hace hablar al altavoz y luego le deja volver a lo que sonaba.

- **Tu voz**: mantén pulsado el botón redondo del micrófono mientras hablas y suéltalo
  para enviar (1 minuto como máximo). El botón se vuelve rojo durante la grabación. El
  teléfono guarda el mensaje hasta que el altavoz viene a buscarlo y luego lo borra.
- **Un texto**: escríbelo bajo el botón y luego **Leer**. El altavoz lo lee con la voz de
  Google, en el idioma de la aplicación; necesita acceso a internet, y el texto pasa por
  Google.
- **Guardar** añade el texto escrito a la lista de textos guardados (diez como máximo).
  Pulsa un texto guardado para que se lea; **✎** lo edita, **✕** lo elimina tras
  confirmar.

Una breve vibración indica que el micrófono está grabando: habla a partir de ahí. La
aplicación añade un poco de silencio antes y después del mensaje, para que el altavoz, que
abre su amplificador con retraso, no se trague el principio. Un texto tiene 200 caracteres
como máximo.

El control **Volumen de los anuncios** ajusta el volumen del mensaje, voz y texto: todo a la
izquierda, el altavoz conserva su volumen; si no, pasa a ese volumen durante el mensaje y
luego vuelve al anterior. El micrófono del teléfono no se puede ajustar: para un mensaje más
fuerte, sube este control.

El mensaje va al altavoz que recibe las órdenes. En un grupo, con el agente STR 1.15.0 en ese altavoz, la casilla **En todo el grupo** (marcada al principio) lo hace sonar en cada altavoz del grupo, que luego vuelve a lo que reproducía; desmarcada, solo habla el altavoz que recibe las órdenes. La primera vez, Android pide acceso al micrófono. La tarjeta solo aparece con el agente STR.

Con el agente STR 1.10.0 o posterior, la confirmación de un texto también dice cuántos segundos dura el mensaje.

### Agrupar con

Una pastilla por altavoz, salvo el que recibe las órdenes. Tócala para añadir ese
altavoz al grupo; aparecen una marca y un contorno verde. Tócala de nuevo para sacarlo.

Agrupar tarda unos segundos: mientras tanto el bloque muestra *Agrupando con …*, y después el resultado — o el error, en rojo.

**El maestro se busca, no se supone.** En un grupo, un altavoz reproduce y los demás lo
siguen. Si seleccionas un altavoz que sigue, la aplicación lo dice — *Agrupado con …*,
en ámbar — y envía el transporte, las presintonías y el volumen al maestro,
porque es él quien reproduce. Seleccionar un altavoz, por tanto, nunca interrumpe lo que
estás escuchando. El reposo y el temporizador son la excepción: actúan sobre el altavoz
seleccionado.

En un altavoz que sigue, la pastilla marcada es ese mismo altavoz: tocarla lo saca del
grupo. Ampliar el grupo se hace desde el maestro, ya que es él quien lo compone.

**Apagar un altavoz lo saca primero del grupo** y disuelve el grupo si era el último. Al
volver a encenderlo tienes un altavoz solo, reproduciendo lo que le toca, que puedes
agrupar de nuevo.

El enlace **Actualizar**, abajo, relee todo: título en curso, carátula, volumen y estado
del grupo. También relee la versión del agente STR de cada altavoz: tras una actualización hecha desde el ordenador, las tarjetas de arriba muestran la nueva versión.

Si el altavoz que añades está reproduciendo otra cosa, o está en pausa, la aplicación lo
dice antes de agrupar: «Salon está reproduciendo Radio Contact. Añadirlo al grupo detiene
eso para reproducir Bel RTL». No cambia nada hasta que tocas **Añadir**. Un altavoz en
reposo, o que ya reproduce lo mismo, se añade sin preguntar.

---

### Fuera de la aplicación: notificación y widget

**Notificación de reproducción.** Cuando sales de la aplicación mientras el altavoz suena, una notificación muestra lo que suena, con la carátula, **anterior**, **reproducir/pausa**, **siguiente** y una cruz para cerrarla, en el panel de notificaciones y en la pantalla de bloqueo. Mientras está ahí, las teclas de volumen del teléfono ajustan el altavoz, incluso con la pantalla apagada, y el control de volumen de Android muestra el del altavoz. Se relee cada ocho segundos aproximadamente y desaparece sola cuando el altavoz pasa a reposo, se queda en pausa más de tres minutos, deja de responder o cuando vuelves a la aplicación. Al tocar la notificación se vuelve a abrir la aplicación. Las canciones que la emisora anuncia mientras tanto van a **¿Qué canción era?**.

**Widget.** Pulsación larga en la pantalla de inicio → **Widgets** → **SoundReborn Remote**. Muestra el altavoz controlado, lo que suena y su carátula, sus teclas 1 a 6 con su nombre, el volumen − y +, y reproducir/pausa. Funciona sin abrir la aplicación; al tocar el título se abre. No consulta el altavoz por sí solo: se actualiza cuando la aplicación o la notificación leen el altavoz, y después de cada toque.

Ambos se ajustan en **Ajustes → Control desde el teléfono**.

**Mosaico de ajustes rápidos.** Desliza dos veces hacia abajo desde la parte superior de la pantalla, toca el lápiz (**Editar**) y coloca el mosaico **SoundReborn** en el panel. Muestra el nombre del altavoz controlado y, debajo, lo que reproduce; se ilumina durante la reproducción. Un toque reproduce o pausa sin abrir la aplicación (en reposo, enciende el altavoz); sin altavoz elegido, abre la aplicación. Vuelve a leer el altavoz al abrir el panel, salvo si la aplicación acaba de hacerlo.

### Compartir con el altavoz

En una aplicación de archivos o de música, **Compartir → SoundReborn Remote** reproduce uno o varios archivos de audio del teléfono en el altavoz, por Wi-Fi, sin Bluetooth. El teléfono sirve los archivos y el agente STR se los pasa al altavoz como pistas de la biblioteca musical: título, artista y carátula vienen de las etiquetas del archivo. Varios archivos forman una cola, donde **anterior** y **siguiente** funcionan (con un agente más antiguo, sin cola de reproducción, solo suena el primer archivo). Con varios altavoces con STR, la aplicación pregunta cuál debe sonar. Un nuevo envío sustituye al anterior.

El teléfono debe seguir en la misma Wi-Fi que el altavoz, y la aplicación debe seguir viva mientras escuchas: la notificación de reproducción se encarga de ello cuando sales.

La dirección de una transmisión (radio, pódcast) compartida como enlace suena igual, como una emisora. Un enlace de Spotify —lista, álbum o artista, compartido desde la aplicación de Spotify (**Compartir → SoundReborn Remote**)— empieza directamente en el altavoz controlado, con la cuenta de Spotify que ya tiene (agente STR 1.15.0, Spotify Premium); una sola canción no se inicia así. Un enlace de Deezer va, como antes, a la página **Spotify y Deezer**.

## 5. La pestaña Presintonías

![Presintonías](../images/03-preselections.jpg)

### Las seis teclas

Las mismas que las teclas físicas del altavoz. Cada tarjeta muestra el logotipo de la
emisora y su tasa de bits. Tócala para empezar la reproducción; el borde verde marca la
que suena.

Los logotipos se descargan y luego se conservan localmente. Si falta alguno, la emisora no
publica una imagen utilizable o su servidor no responde.

### Una vez, dos veces

Con un agente STR reciente (v1.6 y posteriores), cada tecla del altavoz lleva dos
emisoras: una pulsación inicia la primera, dos pulsaciones rápidas la segunda. Los
botones **Una vez** y **Dos veces** eligen la fila mostrada; las tarjetas conservan su
número de tecla, de ① a ⑥.

La segunda fila solo existe en el agente: los botones no aparecen en un altavoz sin
agente, o con uno más antiguo.

Una tecla que solo tiene emisora en su segunda fila aparece vacía en **Una vez**: una
sola pulsación en el altavoz inicia entonces la emisora de la segunda fila (agente STR
1.6.3 y posteriores).

**Escuchar en el teléfono**: en esta pestaña, cada mosaico que lleva una radio, tanto en **Una vez** como en **Dos veces**, tiene un pequeño altavoz, igual que cada línea de **Local** y de **★ STR**. Reproduce la emisora en el teléfono, para oírla antes de lanzarla en el altavoz, y se convierte en **■** mientras suena. Una barra bajo las teclas dice lo que suena, con **■ Detener** y **Reproducir en …**. Una sola escucha a la vez; se detiene al cambiar de fila o de pestaña. Una tecla de Spotify, o una emisora sin dirección que el teléfono pueda reproducir, no tiene altavoz. Si el reproductor del teléfono falla, la aplicación lo vuelve a intentar sola, hasta tres veces; a partir del segundo intento, abre ella misma el flujo y se lo pasa al reproductor listo para sonar (útil para algunas emisoras en AAC). Si la emisora sigue sin sonar, el mensaje aparece en esa barra, con la causa en pequeño; desaparece en cuanto empieza una escucha.

### Presintonías «Local»

El botón **Local**, a la derecha, muestra presintonías guardadas en el teléfono, además de
las teclas del altavoz y en número libre (100 como máximo). Pulsa una línea para iniciar
la radio en el altavoz elegido; **✎** la renombra, **✕** la quita tras confirmar. La línea
de la radio que suena aparece en verde.

**✎** también ofrece **Cambiar la dirección**, para corregir la dirección del flujo de una emisora: debe empezar por http o https y no ser ya la de otra emisora de la lista.

Para cambiar el orden, mantén pulsada una emisora y arrástrala sobre otra: ocupa su
lugar. Mientras la arrastras, una línea azul muestra dónde caerá. **Ordenar la lista** (debajo de la lista, a partir de dos emisoras) sustituye **✎** y **✕**
por **▲** y **▼**: cada pulsación sube o baja la emisora un puesto. **Hecho** termina la
ordenación. El orden se conserva en el teléfono y en la copia.

Para añadir:

- **Añadir lo que suena** guarda la radio que el altavoz reproduce en este momento, con la
  dirección original del flujo y su logotipo;
- **Añadir una dirección** pide la dirección http o https del flujo y luego un nombre;
- en la búsqueda, pulsa una emisora y luego **Añadir a Local**.

Estas presintonías se quedan en este teléfono: las teclas del altavoz no las conocen, y
otro teléfono no las ve. Una lista de Spotify no se puede guardar ahí: el agente STR solo
inicia una lista desde una de sus teclas. Para conservarlas en una reinstalación, expórtalas desde la pestaña Ajustes (**Copia de seguridad**).

### Renombrar y borrar una tecla

Cada tarjeta muestra arriba el nombre de su tecla. En una tecla guardada por el agente STR hay
dos pequeños botones a su lado: **✎** renombra la tecla y **✕** la borra, tras confirmar.
Renombrar solo cambia el nombre mostrado: la emisora, su imagen y la lista de una tecla de
Spotify se mantienen. Un nombre tiene como máximo 64 caracteres. El botón **Dos veces** indica
cuántas teclas de la segunda fila tienen una emisora.

Una tecla que solo conoce el firmware del altavoz, y una tecla vacía, no tienen esos botones:
el agente no tendría nada que renombrar ni borrar.

### Ordenar las teclas

Con el agente STR 1.8.0 o posterior, el orden de las teclas se cambia en la propia cuadrícula: mantén pulsada una tecla, arrástrala sobre otra, y las dos se intercambian. Al arrastrar, la tecla de destino se enmarca en azul y muestra «Bel RTL aquí», y la tecla de origen muestra lo que recibirá a cambio (o «Tecla vacía»). **Ordenar las teclas**, bajo la cuadrícula, añade ◀ y ▶ para mover una tecla un lugar. Bel RTL en la 1 y Classic 21 en la 2: ▶ sobre Bel RTL, y Classic 21 pasa a la 1. Una tecla también puede ir a una tecla vacía. Las teclas 1 a 6 y 7 a 12 (pulsadas dos veces) se ordenan cada una en su fila; pasa de **Una vez** a **Dos veces** para ordenar la otra. Cada movimiento se envía enseguida: la tecla conserva su nombre, su logotipo, su cuenta de Spotify o su carpeta, y las teclas del altavoz siguen. Mientras se ordena, un toque no lanza la tecla; **Hecho** vuelve a la cuadrícula habitual. Una tecla que solo conoce el altavoz (guardada antes de STR, sin nombre en el agente) se queda en su sitio: guárdala de nuevo para ordenarla.

Las teclas se vuelven a leer solas cada 20 segundos mientras la pestaña Presintonías o la pestaña Reproducción está en pantalla: una tecla movida, renombrada o guardada desde otro teléfono aparece aquí sin tocar nada. No se lee nada durante un arrastre o una modificación, ni con la aplicación en segundo plano.

### Copiar las teclas a otro altavoz

La tarjeta **Copiar las teclas** copia todas las teclas del altavoz seleccionado a otro
altavoz STR, o a todos. Toca **Copiar a…**, elige el destino y confirma. Cada tecla
configurada aquí sustituye a la del destino; las demás teclas del destino se mantienen.
Las dos filas van a un destino que tiene dos. Cuando una tecla de Spotify forma parte de
la copia, la cuenta de Spotify de este altavoz se transmite al destino: la pregunta de
confirmación lo recuerda. El resultado se muestra por altavoz.

La copia requiere el agente STR 1.6.5 o posterior en el altavoz seleccionado.

### Favoritos STR

Con un agente STR reciente, el botón **★ STR**, a la derecha de **Local** (pestañas
Reproducción y Presintonías), muestra en lugar de las teclas las emisoras con estrella de
la aplicación STR del ordenador. Son las mismas en todos los altavoces STR: un favorito
añadido o quitado aquí también lo es, unos segundos después, en los demás altavoces y en
el ordenador. **Una vez** o **Dos veces** devuelve las teclas.

- Toca un favorito para ponerlo en el altavoz seleccionado.
- **⋯** ofrece **Poner en una tecla…**, **Añadir a Local** y **Quitar de favoritos STR**
  (tras confirmar).
- **★ Añadir lo que suena** guarda la radio que suena en el altavoz; en la búsqueda,
  **⋯ Teclas, Local…** ofrece **★ Añadir a favoritos STR**.
- Una emisora de Pandora aparece en la lista, pero se pone desde la aplicación STR.
- **Ordenar la lista** (desde dos favoritos), o mantener pulsado un favorito y arrastrarlo sobre otro, cambia el orden, como en **Local**. El orden se envía al altavoz, que lo pasa a los demás altavoces STR y a la aplicación del ordenador.
- La insignia del botón **★ STR** indica el número de favoritos.

### Encontrar una emisora

El campo de búsqueda consulta **radio-browser.info**, un directorio abierto mantenido por
voluntarios. La búsqueda sigue la de la aplicación de escritorio de STR:

- **País** (todos por orden alfabético, territorios de ultramar incluidos: Martinica,
  Reunión, Guadalupe…) e **Idioma** acotan la búsqueda; **Ordenar** clasifica por popularidad (votos),
  escuchas, tendencia, nombre o tasa de bits. Cambiar una de estas opciones repite la
  última búsqueda.
- Las **etiquetas de género** (Todos, Pop, Rock, Éxitos, Jazz, Años 80…) filtran por
  género; las dos primeras dependen del país (Reggaeton y Salsa para España). **Más
  géneros** añade los géneros más frecuentes del directorio. Sin escribir nada, una
  etiqueta recorre el directorio, como la Top lista.
- **Top lista** muestra las emisoras más votadas, con estos filtros.
- Una búsqueda de varias palabras también busca esas palabras en los géneros («rock
  belge»), y encuentra un nombre escrito con otra puntuación («Mi Soul» encuentra
  «Mi-Soul»).
- Una dirección de flujo pegada en el campo (http://… o https://…) encuentra la emisora del
  directorio que la emite; si es desconocida aparece como **Dirección pegada**, que puedes
  escuchar o guardar como cualquier otra.
- **Ver más**, bajo los resultados, añade la página siguiente.

**Solo emisoras activas** (marcada por defecto) descarta las emisoras que el directorio
encontró caídas en su último control. Una emisora recién añadida, aún no controlada, sigue
visible. Si un nombre solo encuentra emisoras marcadas como caídas, se muestran igualmente,
con un aviso: el directorio controla desde el extranjero, y una emisora limitada a su país
parece muerta allí aunque en tu casa suene perfectamente.

**Solo compatibles con Bose** (marcada por defecto, mejor dejarla así) descarta los formatos
que los altavoces SoundTouch no saben decodificar (Ogg, Opus, FLAC), que producirían
silencio sin mensaje de error. **Tasa de bits** oculta las emisoras por debajo de una tasa
elegida; las de tasa desconocida se quedan. Ambos filtros actúan sobre la lista recibida,
sin nueva búsqueda, y el número de emisoras ocultas aparece bajo el título de los
resultados.

**¿Falta una emisora?** El enlace bajo los resultados abre radio-browser.info, donde
cualquiera puede añadirla: aparecerá aquí, y para todos.

Toca un resultado: la línea se abre y ofrece tres opciones que no se pueden confundir.

- **📱 ▶ Escuchar en este teléfono** (o **esta tableta**): la emisora suena en el
  dispositivo, para oírla antes de enviarla al altavoz. El botón pasa a **📱 ■ Detener**;
  una barra encima de los resultados dice qué suena, con **■ Detener** y **🔊 Reproducir
  en …**. Una emisora a la vez; se detiene al salir de la pestaña o de la aplicación, y al
  enviar la emisora al altavoz. Sin Wi-Fi usa datos móviles (alrededor de 1 MB por minuto
  a 128 kbit/s). Una emisora que no suena en el dispositivo puede sonar igualmente en el
  altavoz: el agente STR convierte formatos que el reproductor de Android no lee.
- **🔊 Reproducir en Cocina**: con el nombre completo del altavoz elegido; la emisora
  arranca allí, sin guardar nada.
- **⋯ Teclas, Local…** abre una hoja de acciones con **Reproducir en Cocina**, **★ Añadir a favoritos STR** (agente reciente), **Añadir a
  Local**, y después **① Asignar a esta tecla** si la tecla está libre, o **① Sustituir
  Bel RTL** si está ocupada: se muestra el nombre de la emisora que ya hay, para que no
  sobrescribas una a la que tenías aprecio.

**La asignación exige el agente STR.** Sin él solo es posible la escucha inmediata; el
guardado se hace entonces manteniendo pulsada la tecla en el propio altavoz, o desde la
aplicación STR de escritorio.

Con la segunda fila, el menú ofrece doce teclas: de **①** a **⑥**, y luego de **①×2** a
**⑥×2**. Una emisora solo ocupa una tecla: si ya está guardada en otra, el agente lo
rechaza y la aplicación indica en qué tecla está.

---

## 6. La pestaña Fuentes

![Fuentes](../images/04-sources.jpg)

**Bluetooth**, **AUX** y **Reposo** arriba: tres atajos directos.

**Bluetooth** (en un altavoz con Bluetooth): **Emparejar un dispositivo** pone el altavoz en modo de emparejamiento; luego elígelo en los ajustes Bluetooth del teléfono, la tableta o el ordenador. Una vez emparejado el dispositivo, el altavoz pasa solo a Bluetooth. **Olvidar dispositivos** borra, tras confirmar, todos los dispositivos emparejados: habrá que emparejar cada uno de nuevo.

**Spotify** no se controla desde esta aplicación. Abre Spotify en el teléfono y elige el
altavoz en el selector de dispositivos (Spotify Connect): aparece allí en cuanto el agente
STR está en marcha.

**Fuentes del altavoz** enumera lo que el altavoz declara, con su estado: `READY` significa
disponible, `UNAVAILABLE` que la fuente existe pero no es utilizable — normalmente un
servicio de streaming cuya cuenta ya no es accesible desde el cierre de la nube.

**Reproducir un flujo** acepta la dirección de un flujo de audio directo — un `.mp3` o un
`.m3u8` — y lo lanza en el altavoz. Útil para una radio en línea ausente del directorio.
Requiere el agente STR.

**Biblioteca musical** (requiere el agente STR) abre la música de tus servidores de la red — un NAS Synology, una FRITZ!Box, Plex… — y de la memoria USB conectada al altavoz. Es el agente quien los busca y lee sus carpetas: la lista muestra los servidores activados en el altavoz. **Añadir un servidor** muestra los que el altavoz ve en la red: **Activar** convierte uno en fuente de música de este altavoz, y se puede explorar al momento; la reproducción en el altavoz puede tardar unos minutos la primera vez. Si no hay ningún servidor activado, esa lista aparece sola. Toca un servidor y luego una carpeta; **Subir**, o el botón atrás de Android, vuelve un nivel, y **Mostrar más** lee las carpetas de más de 200 elementos.

En cada pista, el **altavoz** la reproduce en el altavoz, los **auriculares** la escuchan en este teléfono o tableta, leída directamente del servidor: hay que estar en la misma wifi. **Reproducir la carpeta en el altavoz** inicia toda la carpeta en el orden de las pistas, o los álbumes de una carpeta de artista; **Siguiente** pasa a la pista siguiente. Para guardar lo que suena en una tecla: pestaña Reproducción, **Guardar lo que suena en una tecla**. En una carpeta con varias pistas, el altavoz reproduce esta pista y luego el resto de la carpeta: siguiente, anterior, aleatorio y repetir funcionan (para las pistas mostradas).

Mientras se escucha en el dispositivo, una barra en la parte inferior de la página muestra la pista, su avance y los botones anterior, pausa, siguiente y detener; al final de una pista, sigue la siguiente de la carpeta. Desliza la pequeña bola de la barra para avanzar o retroceder en la pista. La escucha se detiene al salir de la página. El altavoz no reproduce archivos FLAC o WAV de más de 48 kHz: la aplicación lo indica, y se pueden escuchar en el dispositivo. Un servidor apagado se señala.

**Grabar** guarda en el teléfono un fragmento de la radio por internet que reproduce el
altavoz, para volver a escucharlo o enviarlo (WhatsApp, correo…). Toca **Grabar**: la
grabación se detiene cuando tocas **Detener**, o sola a los 5 minutos. Continúa con la
pantalla apagada: una notificación «Grabando» muestra el contador y un botón **Detener**.
En la primera grabación, Android 13 y posteriores piden permitir las notificaciones; si te
niegas, se graba igualmente, sin notificación.

Solo se graban las radios por internet cuyo flujo es accesible: presintonías STR, emisoras
del directorio, flujos lanzados a mano. Spotify, Deezer, Bluetooth y AUX no pasan por el
teléfono y no se pueden grabar, como tampoco los flujos HLS (`.m3u8`). El teléfono abre el
flujo de la emisora en paralelo al altavoz: la escucha no se altera, pero la grabación
consume datos, alrededor de 1 MB por minuto.

La lista guarda las últimas 10 grabaciones, con la emisora, la fecha y la duración. ▶ las
reproduce en el teléfono, ⤴ abre el menú de compartir de Android, la papelera elimina tras
confirmar. Con 10 grabaciones, la aplicación no hace una nueva: elimina primero la que ya no
necesites. Las grabaciones se quedan en la aplicación y desaparecen si la desinstalas. La lista sigue disponible aunque ningún altavoz responda: solo la grabación es entonces imposible.

Mientras suena una grabación, aparecen debajo una barra y un contador: «01:23 / 04:50», la
posición y la duración. Desliza la barra para moverte por la grabación.

**Escuchado recientemente** recoge el historial que lleva el agente: toca una línea para
volver a empezar. Una lista, un álbum o un artista de Spotify de la lista también se vuelve a iniciar, con el agente STR 1.15.0 en el altavoz.

Un álbum o una carpeta de la biblioteca se reproduce de nuevo por completo, no solo su
primera pista. Si el servidor multimedia está apagado, la aplicación lo dice en lugar de
anunciar una reproducción que nunca empieza.

---

## 7. La pestaña Grupos

![Grupos](../images/05-groupes.jpg)

**Altavoz maestro** indica cuál reproduce de verdad — leído en los propios altavoces, no
supuesto como el que has seleccionado.

**Altavoces a agrupar**: marca los que deben seguir y pulsa **Agrupar**. **Disolver**
deshace todo el grupo.

Un altavoz pertenece a un solo grupo a la vez, y es el maestro quien lo compone. Si el
altavoz seleccionado sigue a otro, **Agrupar** aparece atenuado y un mensaje te remite
al maestro.

La opción **Grupo permanente** pide al agente que rehaga el grupo en la próxima
reproducción, en lugar de dejar que se deshaga cuando la música para. La aplicación
ahora relee este indicador antes de ampliar un grupo existente y lo devuelve sin
cambios: añadir un altavoz ya no degrada un grupo permanente a grupo corriente.

**Volumen del grupo** actúa sobre todos los altavoces a la vez, desplazando los
volúmenes sin tocar las diferencias. Cocina a 60 y salón a 30 — subir el grupo 10 da 70
y 40, no 70 y 35. Debajo de ese control, cada altavoz del grupo tiene el suyo.
**Aplicar a todo el grupo** pone a todos en el mismo valor, igual que la tecla **=** de
la pestaña Reproducción. Este bloque solo aparece cuando existe un grupo.

Un grupo permanente se queda como lo compusiste. Poner uno de sus altavoces en reposo
lo saca del grupo que suena sin quitarlo del grupo guardado: vuelve a unirse en la
próxima reproducción. Y si un grupo permanente espera su próxima reproducción, la
aplicación lo indica y pide confirmación antes de formar otro en su lugar.

Si no suena ningún grupo, hay un grupo normal guardado y marcas **Grupo permanente**, la
aplicación también pide confirmación: un grupo permanente que el agente guardara aparte
detrás de él sería sustituido.

**Par estéreo**: dos SoundTouch 10 suenan juntos en estéreo, el altavoz seleccionado a la izquierda y el otro a la derecha. La tarjeta solo aparece en un SoundTouch 10 con el agente STR, que también debe funcionar en el otro altavoz. Elige el **Altavoz derecho**, pon un nombre si quieres y pulsa **Crear el par**: los dos altavoces se encienden y el par se comprueba en cada uno antes de anunciarlo, lo que puede tardar un minuto. Un altavoz de un grupo multisala no puede formar un par: deshaz primero el grupo.

Cuando el altavoz forma parte de un par, la tarjeta muestra su nombre. **Renombrar** envía el nuevo nombre a los dos altavoces (agente STR 1.16.0). **Deshacer el par**, tras confirmar, deja cada altavoz independiente. **Disolver**, más arriba, solo deshace el grupo multisala y deja el par como está.

---

## 8. La pestaña Ajustes

![Ajustes del altavoz](../images/07-reglages-enceintes.jpg)

Las secciones **Idioma** (con el tema), **Control desde el teléfono**, **Modo pantalla**, **Volumen de inicio**, **Pantalla del altavoz**, **Alarmas**, **Spotify y Deezer**, **Biblioteca – teclas** y **Copia de seguridad** están plegadas: toca su título o la flecha de la derecha para abrirlas o plegarlas. Todas vuelven a estar plegadas cada vez que se inicia la aplicación.

**Altavoz seleccionado**: nombre, dirección y modelo. Es el altavoz que has elegido — no
necesariamente el que recibe las órdenes. Cuando sigue a un grupo, una línea ámbar
indica adónde van realmente las órdenes, y por qué.

**Renombrar el altavoz**: el nuevo nombre del altavoz seleccionado, el que se ve aquí, en Spotify y en otras aplicaciones. «&» pasa a «+», «<» y «>» se quitan: con esos caracteres, el altavoz ya no reproduce Spotify ni la biblioteca de música. Con el agente STR, el nombre pasa por él.

**Idioma**: español, francés, inglés, alemán, neerlandés, italiano. El cambio es inmediato, sin
reiniciar, y queda memorizado.

**Tema**: Sistema, Claro u Oscuro. «Sistema» sigue el ajuste de pantalla del teléfono,
incluido su cambio automático al anochecer.

**Control desde el teléfono**: dos casillas, marcadas al principio. **Teclas de volumen**: con la aplicación abierta, las teclas del teléfono ajustan el altavoz. **Notificación de reproducción**: al salir de la aplicación durante la reproducción, la notificación toma el relevo, con las teclas de volumen (ver [Fuera de la aplicación](#fuera-de-la-aplicación-notificación-y-widget)). El widget se añade desde la pantalla de inicio.

**Modo pantalla**: **Pantalla negra tras**: sin tocar durante 1 a 15 minutos (5 al principio), el modo pantalla se pone en negro; un toque lo vuelve a encender. **Rueda de volumen grande durante**: sin tocar durante 3 a 30 segundos (5 al principio), la rueda grande vuelve a reducirse y la cruz que cierra desaparece. **Títulos y botones en horizontal**: a la izquierda, en el centro (al principio) o a la derecha de la zona junto a la carátula; en vertical todo queda centrado. **Mostrar la hora** y **Mostrar el nombre del altavoz**: sin ninguno de los dos, la carátula y los títulos ocupan toda la altura de la pantalla. Ver [Modo pantalla](#modo-pantalla).

**Volumen de inicio**: el nivel que toma el altavoz al encenderlo y empezar a sonar.
Marque la casilla, elija el nivel y pulse **Guardar el volumen de inicio**. Un volumen
ajustado durante la escucha nunca se modifica. Desde STR 1.11.0 el altavoz recuerda además, para cada emisora, cuánto subes o bajas el volumen justo después de iniciarla, y la inicia ahí la próxima vez (8 pasos como máximo, nunca por encima del volumen máximo, no en grupo). El volumen de inicio tiene prioridad: cuando una reproducción enciende el altavoz, se aplica él, y una alarma conserva su propio volumen.

**Pantalla del altavoz**: en un altavoz cuya pantalla STR sabe dibujar (SoundTouch 20,
30, Portable), los mismos ajustes que en la aplicación de escritorio de STR: **Canción
actual** (con **Artista**, **Título** o **Ambos**), **Hora durante la reproducción, en
Bluetooth y AUX**, **Aviso cuando una tecla no puede sonar**, **Avisos (tecla guardada,
tecla vacía)** y **Logo de STR al arrancar**. Solo aparecen las filas que el altavoz sabe
hacer, y un altavoz sin pantalla no muestra la tarjeta. Cada casilla se guarda en cuanto
la tocas. **Saludar** muestra HELLO y el nombre del altavoz en su pantalla durante unos
segundos: práctico para saber cuál es cuál.

Con el agente STR 1.15.0, dos botones bajo **Canción actual** eligen cuándo se muestra el título: **Siempre** o **10 s en cada cambio** (el título aparece diez segundos con cada canción nueva y luego la pantalla se apaga; con **Hora durante la reproducción, en Bluetooth y AUX** marcada, muestra la hora).

**Alarmas**: las del altavoz seleccionado — una alarma solo hace sonar el altavoz en el
que está guardada, incluso en un grupo. Cada alarma reproduce una tecla (1 a 6, o 1 a 6
pulsada dos veces) a la hora y los días elegidos (los atajos **Lun → Vie**, **Fin de semana** y **Todos los días** marcan los días de una vez; cada casilla sigue siendo modificable). También se ajusta su volumen (o se
mantiene el del altavoz), el apagado automático y la duración de la repetición. La
tarjeta muestra la próxima alarma tal como la prevé el altavoz, y avisa si su reloj aún
no está en hora. Si la zona horaria del altavoz está vacía (UTC), se guarda la del
teléfono con la siguiente alarma. Las alarmas cambiadas en otro lugar — página de
teléfono de STR, aplicación de escritorio — no se sobrescriben: la aplicación solo guarda
lo que usted cambió. Requiere el agente STR. La hora se ajusta en el reloj del teléfono. La papelera de una línea elimina la alarma, tras confirmación.

**Subida progresiva** (agente STR 1.13.0 o posterior): con un volumen elegido, la casilla hace que la alarma empiece bajo; alcanza su volumen en un minuto. Cambiar el volumen durante la subida la detiene.

**Días sin alarma** (en la tarjeta de alarmas): ninguna alarma de este altavoz suena esos días. Elige una fecha, o un periodo **Del** … **Al** …; en un periodo, desmarca los días de la semana que no deben contar (por ejemplo, solo los miércoles de julio). Cada fecha se muestra con su día, y los días seguidos forman una sola línea. **Festivos del país** añade los festivos nacionales de los próximos doce meses del país elegido (por defecto el del teléfono): Bélgica, Francia, Luxemburgo, Suiza, Países Bajos, Alemania, Austria, España, Italia, Reino Unido (Inglaterra y Gales) o Estados Unidos. La aplicación los actualiza cada vez que se abren las alarmas y quita las fechas pasadas; un festivo quitado de la lista no vuelve. Los días regionales no están incluidos: añádelos a mano. El altavoz guarda 120 días como máximo (60 con un agente más antiguo).

**Tecla de repetición** (en la tarjeta de alarmas): marca la tecla del mando que repite una
alarma que suena — **AUX**, **Pulgar arriba** o **Pulgar abajo** — y luego **Guardar la
tecla de repetición**. Fuera de una alarma, un pulgar no hace nada y AUX cambia como siempre
a la entrada AUX. Un pulgar que ya lleva otra acción (temporizador, graves…) lo indica;
marcarlo la sustituye, y la aplicación lo dice antes. Solo se escriben las casillas que
cambias: una acción puesta en otro sitio sobre otra tecla se queda. Una tecla que lleva un
grupo guardado la rechaza el altavoz, que dice por qué. Un pulgar marcado aquí ya no añade canciones de Spotify a Tus me gusta.

**Spotify y Deezer**: **Abrir** muestra una página para el altavoz que recibe las
órdenes. En la aplicación no hay que iniciar sesión: la cuenta de Spotify llega al altavoz
cuando lo eliges en Spotify (la entrada que termina en «(STR)»), y no es posible iniciar
una nueva sesión en Deezer sin la nube de Bose. La página dice qué cuenta de Spotify hay
en el altavoz (y si Spotify la rechaza), abre Spotify, muestra el estado de Deezer
(**Comprobar de nuevo**, **Desconectar** tras confirmar), reproduce un enlace de Deezer —
pegado, o compartido desde la app de Deezer con **Compartir → SoundReborn Remote** — y
guarda lo que suena en una tecla, listas de Spotify o Deezer incluidas. Deezer necesita
STR 1.9.0 o posterior; en STR aún está en beta. La página recuerda también las teclas de pulgar del mando: mientras suena el Spotify de STR, pulgar arriba añade la canción a Tus me gusta y pulgar abajo la quita. En la tarjeta de Deezer, **Votar en Deezer** abre la idea de ST Reborn en la Comunidad de Deezer, con los pasos para votar y comentar: solo Deezer puede volver a permitir nuevos inicios de sesión.

Con STR 1.10.0 o posterior, la tarjeta **Deezer en casa** muestra cada altavoz STR y su inicio de sesión de Deezer: funciona, no tiene, Deezer lo rechaza o el altavoz no responde; y si usa la misma cuenta que el altavoz de la página. **Copiar aquí** envía el inicio de sesión que guarda este altavoz a un altavoz de la misma cuenta en el que Deezer no funciona; **Copiar a todos los que lo necesitan** lo hace para todos. Cuando Deezer rechaza el inicio de sesión actual y STR guarda uno anterior de la misma cuenta, **Usar el inicio de sesión anterior** lo restaura.

**Batería** (SoundTouch Portable, agente STR 1.10.2 o posterior): la carga del altavoz elegido, la casilla **Pitido cuando la batería está baja** (el altavoz pita al 20 % y al 10 %, solo encendido), guardada en cuanto la tocas, y **Probar el pitido**, que muestra el aviso y pita enseguida.

**Biblioteca – teclas** (agente STR 1.17.0): una tecla con una carpeta de la biblioteca musical o una lista suele seguir donde se quedó. Con **Empezar siempre por la primera pista**, cada pulsación empieza desde el principio (con una pista al azar en aleatorio). El ajuste vale para el altavoz seleccionado y se guarda en cuanto se toca la casilla.

**Búsqueda**: el rastreo de la red y la introducción manual de una dirección IP. El
descubrimiento pregunta primero por mDNS y solo recorre la subred si no encuentra nada.
El recorrido se limita a los rangos de direcciones privadas, así que nunca alcanza una
red móvil ni un túnel VPN.

**Altavoces conocidos**: la lista memorizada. **Usar** cambia a uno, **✕** lo olvida. Un
altavoz marcado **«Sin STR — listo para la instalación»** responde bien pero no tiene el
agente; más abajo aparece entonces un bloque explicativo con un enlace al sitio del
proyecto STR.

Un altavoz cuyo agente es anterior a la versión 1.8.0 muestra un bloque parecido,
**Agente STR demasiado antiguo**, y su tarjeta en la pestaña Reproducción indica
«demasiado antiguo».

**Agente STR: nueva versión**: como mucho una vez al día, al abrir Ajustes, la aplicación
lee en GitHub la última versión del agente STR. Cuando altavoces conocidos tienen un agente
más antiguo, una tarjeta los nombra, con **Novedades** y **Más tarde** (la tarjeta vuelve
con la versión siguiente), y su tarjeta en la pestaña Reproducción muestra «1.9.1
disponible». El agente se actualiza con la aplicación STR del ordenador. La casilla
**Comprobar automáticamente** de la tarjeta **Actualización** también desactiva esto.

**Diagnóstico**: *Consultar el altavoz* se refiere al altavoz **seleccionado** — nombre,
modelo, identificador, versión del firmware, el agente con su puerto y su versión leída
en directo en 17008 y 8888, el estado de las notificaciones, el rango de graves, la
lista de puntos de API reconocidos, y lo que cada altavoz conocido declara sobre la zona
en curso. Esta es la información que debe adjuntarse a un informe de problema. *Vaciar
la caché de logotipos* fuerza la nueva descarga de las imágenes de emisoras.

**Reiniciar el altavoz** (bajo *Consultar el altavoz*, agente STR 1.15.0): tras confirmarlo, el agente reinicia el altavoz entero —alrededor de un minuto sin sonido— o, cuando el altavoz no puede reiniciarse sin riesgo, solo el agente, en unos segundos. La pregunta dice cuál de los dos. Se rechaza durante una actualización del agente.

**Copia de seguridad**: un solo archivo con todo lo que se puede perder. Primero lo que
solo vive en el teléfono — las presintonías «Local», los textos guardados del mensaje de voz
y los ajustes de la aplicación (idioma, tema, **Comprobar automáticamente**, volumen de los
mensajes, altavoces conocidos); una actualización los conserva, una desinstalación los borra,
incluida la que Android exige antes de instalar un APK firmado con otra clave. Después lo que
el agente STR guarda para el altavoz seleccionado — las teclas 1 a 12 (una tecla de Spotify
con su lista), las alarmas, los volúmenes de inicio y máximo, la tecla de repetición y los
ajustes de la pantalla. La tarjeta nombra el altavoz incluido; sin altavoz con el agente
STR, solo se guarda la aplicación.

Los ambientes forman parte de los ajustes guardados; al restaurar, se añaden los que faltan (ocho como máximo).

**Guardar en un archivo** crea el archivo y abre el menú de compartir (Drive, correo,
Archivos…). **Restaurar desde un archivo…** dice primero lo que va a hacer y, tras
confirmar: se añaden las presintonías y textos del archivo que faltan, sin reemplazar ni
borrar nada; sus ajustes sustituyen a los de la aplicación y sus altavoces se añaden a la
lista; la parte del altavoz va al altavoz seleccionado — lo que también sirve para copiar un
altavoz a otro. Las teclas del archivo sustituyen a las del altavoz, las demás se quedan;
sus alarmas se sustituyen; sin segunda fila en el destino, se omiten las teclas 7 a 12;
volumen máximo y pantalla solo se escriben si el altavoz de destino los admite. El informe
dice qué se restauró y qué rechazó el altavoz. El grupo permanente no se guarda. Una tecla
de Spotify solo suena si el altavoz está conectado a la misma cuenta de Spotify. Los
archivos de versiones anteriores (solo favoritos o solo altavoz) también se restauran.

**Actualización** (versión instalada desde GitHub): en cada inicio, la aplicación pregunta a GitHub si hay una versión más reciente; la casilla **Comprobar
automáticamente** lo desactiva. **Comprobar ahora** lo hace a petición. Si la hay, aparece
también un aviso en la pestaña Reproducción (**Novedades**, **Más tarde**, **Instalar**). **Más tarde** lo oculta hasta el próximo inicio.
**Instalar** descarga el APK, comprueba que tiene exactamente el tamaño y la huella SHA-256
publicados en GitHub y abre el instalador de Android, donde confirmas. La primera vez,
Android pide permitir que SoundReborn Remote instale aplicaciones. Android se niega a
instalar encima un APK firmado con otra clave: una versión de prueba lanzada desde Visual
Studio no se actualiza así.

**Apoyar SoundReborn Remote**: **Invitar a un café en Ko-fi** abre la página
[ko-fi.com/bnoitdev](https://ko-fi.com/bnoitdev) en el navegador. La donación se hace en la
web de Ko-fi; no se desbloquea nada a cambio, la aplicación sigue igual para todos. Esta
tarjeta no existe en la versión de Google Play.

**Acerca de**: el logotipo y la versión de la aplicación, el desarrollador (nombre y
dirección de contacto, que se abre en el correo); al pulsar un logotipo se ve en grande, el crédito al proyecto STR con un
enlace a su sitio en el idioma elegido, y los avisos legales. El texto sobre el proyecto STR se despliega al tocar su título. A la derecha del desarrollador, un código QR abre en otro dispositivo la página de GitHub de la última versión, para descargar allí el APK; un toque lo muestra en grande. No existe en la versión de Google Play.

---

## 9. Gestos

**Deslizar horizontalmente** pasa a la pestaña siguiente o anterior: Reproducción →
Presintonías → Fuentes → Grupos → Ajustes. El gesto debe ser franco y rápido; un arrastre
lento no se interpreta como cambio de pestaña.

Un deslizamiento que empieza **sobre un control deslizante** lo capta ese control: es
deliberado, de lo contrario el volumen sería imposible de ajustar. Empieza el gesto en una
zona libre.

**Pulsación larga en el icono de la aplicación** (lanzador de Android): **Todo en espera**
pone en espera cada altavoz conocido con agente STR —un altavoz sin agente no se toca,
porque su única orden de espera lo encendería si estuviera apagado—; después vienen los dos
primeros **ambientes** y **Tecla 1** a **Tecla 3** (en el altavoz seleccionado), cuatro
accesos directos en total; sin ambientes, las tres teclas. La aplicación se abre en la
pestaña Reproducción y dice lo que se hizo. Estos accesos directos se pueden poner en la
pantalla de inicio.

---

## 10. Qué hacer si…

**El escaneo no encuentra ningún altavoz.**
Comprueba que el teléfono está en la misma wifi que los altavoces, y no en la red de
invitados ni en datos móviles. Algunos routers aíslan los aparatos entre sí: ese ajuste
suele llamarse *aislamiento AP* o *modo cliente*. Si conoces la dirección IP, escríbela a
mano en Ajustes.

**El altavoz aparece pero no responde a nada.**
Probablemente está en reposo profundo. Despiértalo con el botón de encendido de la pestaña
Reproducción, o pulsa una tecla física del altavoz.

**Una presintonía no hace nada.**
Una tecla vacía no tiene nada que lanzar. Comprueba también que el altavoz no esté
apagado.

**No se muestra ningún logotipo de emisora.**
Vacía la caché de logotipos en el diagnóstico. Si persiste con una emisora concreta, la
causa es su propio servidor de imágenes.

**Falta la versión del agente en un altavoz.**
O bien el agente no está instalado, o bien es demasiado antiguo para publicar su número de
versión. Repite el escaneo.

**El grupo no se forma.**
Los dos altavoces deben estar encendidos y accesibles. Si a uno le falta el agente STR, la
agrupación pasa por el firmware: menos fiable y a veces rechazada sin mensaje.

**La aplicación está en el idioma equivocado.**
Ajustes → Idioma. Tu elección prevalece sobre el idioma del teléfono.

**El botón Grabar está en gris.**
El mensaje bajo el título indica el motivo: no suena nada, la fuente no es una radio por
internet, o se desconoce la dirección del flujo de esta emisora. Vuelve a lanzar la emisora
desde una presintonía o el directorio y abre de nuevo la pestaña Fuentes.

**El altavoz no reproduce el mensaje de voz.**
El mensaje bajo la tarjeta da el motivo. Si el altavoz no vino a buscarlo, la wifi
probablemente aísla los aparatos (red de invitados). Una pulsación demasiado breve no envía
nada: mantén el dedo en el botón mientras hablas. El texto leído requiere que el altavoz
tenga acceso a internet. Si un mensaje no salió, **Reintentar**, junto al motivo, lo vuelve a enviar tal cual, sin
grabarlo de nuevo.

**Mis presintonías «Local» desaparecieron tras una actualización.**
Una actualización normal las conserva. Desaparecen cuando la aplicación se ha desinstalado —
Android lo exige para pasar a una versión firmada con otra clave, por ejemplo de una versión
de prueba lanzada desde Visual Studio a la versión publicada. Expórtalas antes en Ajustes →
**Copia de seguridad** y luego importa el archivo.

---

## 11. Límites conocidos

- **Sin control de agudos.** La API del altavoz no ofrece ninguno.
- **La aplicación no instala el agente STR.** Eso exige acceso de sistema al altavoz y un
  reinicio; es el trabajo de la herramienta STR para PC o Mac.
- **Versión del agente: 1.15.0 recomendada, 1.8.0 como mínimo.** Por debajo de la 1.15.0, el aviso de la pestaña Reproducción dice lo que falta.
- **Spotify se controla desde Spotify**, mediante Spotify Connect.
- **La escucha de la biblioteca en el dispositivo** se detiene al salir de su página: por ahora no con la pantalla apagada, ni con controles en la pantalla de bloqueo.
- **Solo Android.** No existe versión para iOS.
- **La segunda fila, el temporizador y «guardar lo que suena» requieren un agente STR
  reciente.** Con un agente más antiguo, estos mandos no aparecen o se rechazan.
- **Pares estéreo.** La aplicación no crea ni deshace pares estéreo. Un par no puede
  dirigir un grupo; con un agente STR 1.6.3 o posterior puede unirse a uno iniciado en
  otro altavoz.
- **Grabación: solo radios por internet**, 5 minutos como máximo por grabación,
  10 grabaciones guardadas.
- **Copia de teclas: agente STR 1.6.5 o posterior** en el altavoz de origen.
- **Me gusta y No me gusta: agente STR 1.8.1 o posterior.** La canción va a la cuenta de
  Spotify con la que el altavoz ha iniciado sesión.
- **Renombrar y borrar teclas: agente STR 1.8.0 o posterior; la canción de una tecla de
  Spotify: 1.8.2 o posterior.**
- **Mensaje de voz en todo un grupo: agente STR 1.15.0 o posterior.** El texto leído
  pasa por la voz de Google: sale de tu red, y el altavoz necesita acceso a internet.
- **Presintonías «Local»: solo radios**, guardadas en este teléfono.
- **Spotify: no se puede avanzar dentro de la canción.** La barra de progreso se puede
  leer, pero ni el agente STR ni el firmware de Bose permiten avanzar o retroceder dentro de
  una canción de Spotify. Anterior y siguiente siguen en **Controles**.
- **Aleatorio y repetir: agente STR 1.10.0 o posterior**, y solo mientras suena el Spotify de STR.
- **Festivos: solo nacionales**, calculados por la aplicación; los días de una comunidad, cantón o estado se añaden a mano.
- **Aleatorio y repetir para una carpeta:** solo mientras una carpeta de la biblioteca suena en el altavoz. **Moverse en una pista:** una pista de la biblioteca, mientras suena.
- **Deezer en casa: agente STR 1.10.0 o posterior.**
- **Batería del Portable: agente STR 1.10.2 o posterior.**
- **Par estéreo: dos SoundTouch 10, con el agente STR en ambos.** Renombrar un par requiere el agente 1.16.0; **Empezar siempre por la primera pista**, el agente 1.17.0.
- **Archivos compartidos**: los sirve el propio teléfono. Si Android detiene la aplicación (notificación de reproducción desactivada, ahorro de batería agresivo), la reproducción se detiene durante la pista en curso.
- **Widget**: no se actualiza solo; lo que cambia en otro lugar (mando a distancia, otro teléfono) solo aparece en la siguiente lectura.
- **Ambientes: ocho como máximo**, guardados en este teléfono (y en la copia de seguridad); otro teléfono no los ve.
- **Enlaces de Spotify, una lista de Spotify en un ambiente o pasada a otro altavoz: agente STR 1.15.0 o posterior**, con una cuenta de Spotify Premium en el altavoz. Una sola canción no se inicia así.
- **Mosaico de ajustes rápidos**: solo reproducir/pausar.

---

## 12. Avisos

SoundReborn Remote es un proyecto personal, publicado bajo licencia MIT.

**No está producido ni respaldado por Bose Corporation.** «Bose» y «SoundTouch» son marcas
de Bose Corporation, citadas aquí únicamente para indicar la compatibilidad.

Es **independiente del proyecto STR**: ni desarrollado, ni mantenido, ni respaldado por
él. Los problemas con esta aplicación deben comunicarse
[en su propio repositorio](https://github.com/ben240374/SoundRebornRemote/issues), no al
proyecto STR.

El agente **STR (SoundTouch Reborn)** es obra de Jens Roggenfelder
([JRpersonal](https://github.com/JRpersonal/streborn)) — <https://st-reborn.de>. Sin él,
esta aplicación no tendría nada que controlar.

El directorio de emisoras lo proporciona
[radio-browser.info](https://www.radio-browser.info).

El código se escribió con Claude (Anthropic).

Para apoyar la aplicación: <https://ko-fi.com/bnoitdev>.
