**English** · Download **`ChestCounter.exe`** below and run it. Nothing to install. Your history and settings are kept. **Every squadmate needs version 1.6.0 or later to sync.**

> **Turn on replays in Fortnite first**: *Settings → Game → Replays → Record Replays: On*. The tool only reads these replay files: no game modification, no access to the game's memory. It goes online to GitHub (new versions, can be turned off, and the treasure pictures once) and, only if you create or join a squad, to the squad relay (encrypted).

**What's new in 1.7.0**
- **Clips tab**: every chest of a chosen match is listed with its number, time, kind and a recorded checkbox. Tick them off as you save their OBS clips: the list keeps the count and dims the recorded ticks on the strip
- **Replay timeline strip**: a transparent, click-through strip over Fortnite's replay timeline marks every chest of the match. Align it once with the replay's start and end, then Ctrl+Shift+T shows or hides it. Nothing is drawn in the game; the counter still only reads replay files
- **Made for per-chest OBS clips**: the numbered, time-stamped list and the strip locate each chest while you scrub the replay; OBS Game Capture keeps the strip out of the recorded clips. A per-match offset handles a replay timeline that starts at the bus instead of the replay's 0:00

**Also new since 1.6.0**
- **Chests per minute, match by match**: a new chart in the report (Report tab and `report.html`) shows your chests per minute for each of your last 100 matches, with a line for the average of the last 5, and the squad's next to it when you are in a synced squad. Hover a match to see its date, chests and time played
- **Squad sync**: create a squad in the new **Squad** tab and give its code to your squadmates. Each counter counts its own player's chests and shares them, so the squad total is exact: your replay alone misses every chest a teammate opens more than 150 m away from you. The squad total becomes the big number of the overlay and the home tab (your own total stays right below), with each member's chests, matches played together and the latest squad matches
- **Private by design**: nothing is sent until you create or join a squad. Match results are encrypted with the squad code before going to the free ntfy.sh relay (no account), which cannot read them and deletes them after 12 hours. A counter that was closed longer asks the others for the matches it missed
- **Chests per minute**: chests divided by the minutes you actually played, from the bus jump to your elimination (time spent eliminated waiting for a reboot does not count). On the home tab, the overlay (last match), the report (overall, and a column in the latest matches) and `matches.csv`
- The replays still on your PC are analyzed again once, to measure the time played
- Updates now come from this squads edition's own releases, so an update never removes squad sync (the treasure hunt data still comes from the original project)

Windows may show *"Windows protected your PC"* (unsigned exe): *More info → Run anyway*.

---

**Français** · Télécharge **`ChestCounter.exe`** ci-dessous et lance-le. Rien à installer. Ton historique et tes réglages sont conservés. **Chaque coéquipier a besoin de la version 1.6.0 ou plus pour se synchroniser.**

> **Active d'abord les rediffusions dans Fortnite** : *Paramètres → Jeu → Rediffusions → Enregistrer les rediffusions : Activé*. L'outil lit uniquement ces fichiers replay : aucune modification du jeu, aucun accès à la mémoire du jeu. Il se connecte à GitHub (nouvelles versions, désactivable, et une fois les images des trésors) et, seulement si tu crées ou rejoins une équipe, au relais de l'équipe (chiffré).

**Nouveautés de la 1.7.0**
- **Onglet Clips** : chaque coffre d'une partie choisie est listé avec son numéro, son heure, son type et une case « enregistré ». Coche-les au fur et à mesure de tes clips OBS : la liste tient le compte et grise les repères enregistrés sur la bande
- **Bande sur la timeline** : une bande transparente, qui laisse passer la souris, au-dessus de la timeline de Fortnite marque chaque coffre de la partie. Aligne-la une fois sur le début et la fin de la rediffusion, puis Ctrl+Maj+T l'affiche ou la masque. Rien n'est dessiné dans le jeu ; le compteur ne lit toujours que les replays
- **Pensé pour les clips OBS par coffre** : la liste numérotée et horodatée et la bande repèrent chaque coffre pendant que tu parcours la rediffusion ; la capture de jeu d'OBS ne filme pas la bande. Un décalage par partie gère une timeline qui commence au bus plutôt qu'à 0:00

**Aussi nouveau depuis la 1.6.0**
- **Coffres par minute, partie par partie** : un nouveau graphique dans le rapport (onglet Rapport et `report.html`) montre tes coffres par minute pour chacune de tes 100 dernières parties, avec une ligne pour la moyenne des 5 dernières, et celui de l'équipe à côté quand tu es dans une équipe synchronisée. Survole une partie pour voir sa date, ses coffres et le temps joué
- **Synchronisation d'équipe** : crée une équipe dans le nouvel onglet **Équipe** et donne son code à tes coéquipiers. Chaque compteur compte les coffres de son joueur et les partage, donc le total de l'équipe est exact : ton replay seul rate chaque coffre qu'un coéquipier ouvre à plus de 150 m de toi. Le total de l'équipe devient le grand nombre de l'overlay et de l'accueil (ton propre total reste juste en dessous), avec les coffres de chaque membre, les parties jouées ensemble et les dernières parties en équipe
- **Privé par conception** : rien n'est envoyé tant que tu n'as ni créé ni rejoint d'équipe. Les résultats sont chiffrés avec le code de l'équipe avant de partir vers le relais gratuit ntfy.sh (sans compte), qui ne peut pas les lire et les efface après 12 heures. Un compteur fermé plus longtemps demande aux autres les parties qu'il a manquées
- **Coffres par minute** : tes coffres divisés par les minutes vraiment jouées, du saut du bus à ton élimination (le temps passé éliminé en attendant d'être relancé ne compte pas). Dans l'accueil, l'overlay (dernière partie), le rapport (global, et une colonne dans les dernières parties) et `matches.csv`
- Les replays encore sur ton PC sont réanalysés une fois, pour mesurer le temps de jeu
- Les mises à jour viennent désormais des releases de cette édition équipes : une mise à jour ne retire jamais la synchronisation d'équipe (les données de la chasse au trésor viennent toujours du projet d'origine)

Windows peut afficher « Windows a protégé votre ordinateur » (exe non signé) : *Informations complémentaires → Exécuter quand même*.

---

**Español** · Descarga **`ChestCounter.exe`** aquí abajo y ejecútalo. No hay nada que instalar. Tu historial y tus ajustes se conservan. **Cada compañero necesita la versión 1.6.0 o superior para sincronizarse.**

> **Activa primero las repeticiones en Fortnite**: *Ajustes → Juego → Repeticiones → Grabar repeticiones: Activado*. La herramienta solo lee esos archivos de repetición: ninguna modificación del juego, ningún acceso a la memoria del juego. Se conecta a GitHub (nuevas versiones, se puede desactivar, y una vez las imágenes de los tesoros) y, solo si creas o te unes a un equipo, al relé del equipo (cifrado).

**Novedades de la 1.7.0**
- **Pestaña Clips**: cada cofre de una partida elegida aparece con su número, hora, tipo y una casilla de «grabado». Márcalos a medida que guardas sus clips de OBS: la lista lleva la cuenta y atenúa las marcas grabadas de la banda
- **Banda sobre la línea de tiempo**: una banda transparente, que deja pasar el ratón, sobre la línea de tiempo de Fortnite marca cada cofre de la partida. Alinéala una vez con el principio y el final de la repetición y Ctrl+Mayús+T la muestra u oculta. No se dibuja nada en el juego; el contador sigue leyendo solo las repeticiones
- **Pensada para clips de OBS por cofre**: la lista numerada y con horas y la banda localizan cada cofre mientras recorres la repetición; la captura de juego de OBS no graba la banda. Un desfase por partida resuelve una línea de tiempo que empieza en el autobús en lugar de 0:00

**También nuevo desde la 1.6.0**
- **Cofres por minuto, partida por partida**: un nuevo gráfico en el informe (pestaña Informe y `report.html`) muestra tus cofres por minuto en cada una de tus 100 últimas partidas, con una línea para la media de las 5 últimas, y el del equipo al lado cuando estás en un equipo sincronizado. Pasa el ratón sobre una partida para ver su fecha, sus cofres y el tiempo jugado
- **Sincronización del equipo**: crea un equipo en la nueva pestaña **Equipo** y da su código a tus compañeros. Cada contador cuenta los cofres de su jugador y los comparte, así que el total del equipo es exacto: tu repetición sola pierde cada cofre que un compañero abre a más de 150 m de ti. El total del equipo pasa a ser el número grande del overlay y del inicio (tu propio total sigue justo debajo), con los cofres de cada miembro, las partidas jugadas juntos y las últimas partidas en equipo
- **Privado por diseño**: no se envía nada hasta que crees o te unas a un equipo. Los resultados se cifran con el código del equipo antes de ir al relé gratuito ntfy.sh (sin cuenta), que no puede leerlos y los borra tras 12 horas. Un contador que estuvo cerrado más tiempo pide a los demás las partidas que se perdió
- **Cofres por minuto**: tus cofres divididos entre los minutos realmente jugados, del salto del autobús a tu eliminación (el tiempo eliminado esperando un reinicio no cuenta). En el inicio, el overlay (última partida), el informe (global, y una columna en las últimas partidas) y `matches.csv`
- Las repeticiones que siguen en tu PC se analizan de nuevo una vez, para medir el tiempo de juego
- Las actualizaciones vienen ahora de las releases de esta edición equipos: una actualización nunca quita la sincronización del equipo (los datos de la búsqueda del tesoro siguen viniendo del proyecto original)

Windows puede mostrar «Windows protegió tu PC» (exe sin firmar): *Más información → Ejecutar de todas formas*.
