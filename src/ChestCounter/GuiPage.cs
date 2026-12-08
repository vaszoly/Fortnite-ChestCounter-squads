namespace ChestCounter;

/// <summary>
/// The page of the graphical interface: one HTML file (styles and script inside), drawn by the script from the state
/// the counter sends (<see cref="GuiServer"/>). Texts come with the state, in the chosen language.
/// </summary>
public static class GuiPage
{
    /// <summary>Every text of the page, in the chosen language.</summary>
    public static Dictionary<string, string> Texts() => new()
    {
        ["home"] = L.T("Accueil", "Home", "Inicio"),
        ["report"] = L.T("Rapport", "Report", "Informe"),
        ["overlay"] = L.T("Overlay", "Overlay", "Overlay"),
        ["settings"] = L.T("Réglages", "Settings", "Ajustes"),
        ["help"] = L.T("Aide", "Help", "Ayuda"),
        ["clips"] = L.T("Clips", "Clips", "Clips"),
        ["clipsIntro"] = L.T("Choisis une partie, affiche la bande sur la rediffusion, puis coche chaque coffre une fois son clip enregistré.",
            "Pick a match, show the strip over the replay, then tick each chest once its clip is saved.",
            "Elige una partida, muestra la banda sobre la repetición y marca cada cofre cuando hayas guardado su clip."),
        ["clipsMatch"] = L.T("Partie", "Match", "Partida"),
        ["clipsPlacement"] = L.T("Placement de la bande", "Strip placement", "Colocación de la banda"),
        ["clipsShow"] = L.T("Bande sur la rediffusion", "Strip over the replay", "Banda sobre la repetición"),
        ["clipsShowHelp"] = L.T("Une bande transparente au-dessus de la timeline de Fortnite, avec un repère par coffre. Ctrl+Maj+T l'affiche ou la masque.",
            "A transparent strip above Fortnite's replay timeline, with one tick per chest. Ctrl+Shift+T shows or hides it.",
            "Una banda transparente sobre la línea de tiempo de Fortnite, con una marca por cofre. Ctrl+Mayús+T la muestra u oculta."),
        ["clipsCalibrate"] = L.T("Calibrer la bande", "Calibrate the strip", "Calibrar la banda"),
        ["clipsCalibrateHelp"] = L.T("Déverrouille la bande, place-la juste au-dessus de la timeline de Fortnite, puis fais glisser ses deux extrémités sur le début (0:00) et sur la fin. Verrouille-la ensuite.",
            "Unlock the strip, place it just above Fortnite's replay timeline, then drag its two ends onto the start (0:00) and the end. Lock it afterwards.",
            "Desbloquea la banda, colócala justo encima de la línea de tiempo de Fortnite y arrastra sus dos extremos al principio (0:00) y al final. Luego bloquéala."),
        ["clipsCalibratedHelp"] = L.T("Bande placée. Déverrouille-la pour l'ajuster, puis verrouille-la quand les repères sont alignés.",
            "Strip placed. Unlock it to adjust, then lock it when the ticks line up.",
            "Banda colocada. Desbloquéala para ajustarla y bloquéala cuando las marcas estén alineadas."),
        ["clipsLock"] = L.T("Verrouiller la bande", "Lock the strip", "Bloquear la banda"),
        ["clipsReset"] = L.T("Remettre en place", "Reset position", "Restablecer posición"),
        ["clipsOffset"] = L.T("Décalage (secondes)", "Offset (seconds)", "Desfase (segundos)"),
        ["clipsOffsetHelp"] = L.T("0 en temps normal. Si tous les repères sont décalés du même temps (par exemple parce que la timeline de Fortnite commence au bus), entre ici le temps de replay où elle commence.",
            "0 normally. If every tick is shifted by the same time (for example because Fortnite's timeline starts at the bus), enter the replay time it starts at.",
            "0 normalmente. Si todas las marcas están desplazadas el mismo tiempo (por ejemplo, porque la línea de tiempo de Fortnite empieza en el autobús), introduce el tiempo de repetición en el que empieza."),
        ["clipsRecorded"] = L.T("Enregistré", "Recorded", "Grabado"),
        ["clipsProgress"] = L.T("{0} / {1} clips cochés", "{0} / {1} clips ticked", "{0} / {1} clips marcados"),
        ["clipsTime"] = L.T("Heure", "Time", "Hora"),
        ["clipsKind"] = L.T("Type", "Type", "Tipo"),
        ["clipsBroken"] = L.T("Détruit", "Broken", "Destruido"),
        ["clipsChests"] = L.T("coffres", "chests", "cofres"),
        ["clipsNoMatch"] = L.T("Aucune partie comptée pour l'instant.", "No counted match yet.", "Aún no hay ninguna partida contada."),
        ["clipsHotkey"] = L.T("Ctrl+Maj+T affiche ou masque la bande.", "Ctrl+Shift+T shows or hides the strip.", "Ctrl+Mayús+T muestra u oculta la banda."),
        ["clipsNoHotkey"] = L.T("Ctrl+Maj+T est déjà pris par un autre programme : utilise l'interrupteur.", "Ctrl+Shift+T is already used by another program: use the switch.", "Ctrl+Mayús+T ya lo usa otro programa: usa el interruptor."),
        ["clipsUnavailable"] = L.T("Bande indisponible sur ce PC : sa fenêtre n'a pas pu s'ouvrir.", "Strip unavailable on this PC: its window could not open.", "Banda no disponible en este PC: su ventana no se pudo abrir."),
        ["clipsObs"] = L.T("OBS : capture de jeu (pas de capture d'écran) et tampon de relecture. La bande n'apparaît pas dans les clips.",
            "OBS: use Game Capture (not Display Capture) and a replay buffer. The strip is not in the clips.",
            "OBS: captura de juego (no captura de pantalla) y búfer de repetición. La banda no aparece en los clips."),
        ["clipsPremiere"] = L.T("Premiere : importe les clips OBS ; la liste te donne l'ordre et les heures.",
            "Premiere: import the OBS clips; the list gives you the order and the times.",
            "Premiere: importa los clips de OBS; la lista te da el orden y las horas."),
        ["total"] = L.T("Coffres au total", "Chests in total", "Cofres en total"),
        ["totalSub"] = L.T("ouverts ou détruits par toi", "opened or destroyed by you", "abiertos o destruidos por ti"),
        ["byHand"] = L.T("dont {0} ajoutés à la main", "{0} of them added by hand", "de ellos, {0} añadidos a mano"),
        ["session"] = L.T("Session", "Session", "Sesión"),
        ["last"] = L.T("Dernière partie", "Last match", "Última partida"),
        ["squad"] = L.T("Total d'équipe", "Squad total", "Total del equipo"),
        ["squadSub"] = L.T("toi + {0} par tes coéquipiers", "you + {0} by your teammates", "tú + {0} de tus compañeros"),
        ["inaccurate"] = L.T("imprécis", "inaccurate", "impreciso"),
        ["inaccurateWhy"] = L.T("Compté dans TES replays : un coffre ouvert par un coéquipier à plus de 150 m de toi n'y est pas, et rien n'est enregistré après ton départ de la partie. Le vrai total de l'équipe est plus haut.",
            "Counted in YOUR replays: a chest a teammate opens more than 150 m away from you is not in them, and nothing is recorded once you leave the match. The real squad total is higher.",
            "Contado en TUS repeticiones: un cofre que un compañero abre a más de 150 m de ti no está en ellas, y no se graba nada después de que salgas de la partida. El total real del equipo es mayor."),
        ["treasures"] = L.T("Trésors", "Treasures", "Tesoros"),
        ["matches"] = L.T("parties", "matches", "partidas"),
        ["perMatch"] = L.T("{0} par partie", "{0} per match", "{0} por partida"),
        ["openReport"] = L.T("Ouvrir le rapport", "Open the report", "Abrir el informe"),
        ["showOverlay"] = L.T("Afficher l'overlay", "Show the overlay", "Mostrar el overlay"),
        ["hideOverlay"] = L.T("Masquer l'overlay", "Hide the overlay", "Ocultar el overlay"),
        ["lock"] = L.T("Verrouiller l'overlay", "Lock the overlay", "Bloquear el overlay"),
        ["unlock"] = L.T("Déverrouiller pour le déplacer", "Unlock to move it", "Desbloquear para moverlo"),
        ["activity"] = L.T("Activité", "Activity", "Actividad"),
        ["noActivity"] = L.T("Rien pour l'instant.", "Nothing yet.", "Nada por ahora."),
        ["analyzing"] = L.T("Analyse de tes replays…", "Analyzing your replays…", "Analizando tus repeticiones…"),
        ["whatsNew"] = L.T("Nouveautés de la {0}", "What's new in {0}", "Novedades de la {0}"),
        ["newVersion"] = L.T("Nouvelle version {0} disponible", "New version {0} available", "Nueva versión {0} disponible"),
        ["install"] = L.T("Installer", "Install", "Instalar"),
        ["checkUpdate"] = L.T("Rechercher une mise à jour", "Check for updates", "Buscar actualizaciones"),
        ["welcome"] = L.T("Bienvenue !", "Welcome!", "¡Bienvenido!"),
        ["welcomeText"] = L.T("Active d'abord les rediffusions dans Fortnite : Paramètres → Jeu → Rediffusions → Enregistrer les rediffusions. Ensuite, laisse le compteur ouvert : chaque partie est comptée quelques secondes après sa fin. Des coffres ouverts avant ? Le crayon de « Coffres au total » permet de les ajouter.",
            "First turn on replays in Fortnite: Settings → Game → Replays → Record Replays. Then keep the counter open: each match is counted a few seconds after it ends. Chests opened before? The pencil of \"Chests in total\" adds them.",
            "Primero activa las repeticiones en Fortnite: Ajustes → Juego → Repeticiones → Grabar repeticiones. Luego deja el contador abierto: cada partida se cuenta unos segundos después de terminar. ¿Cofres abiertos antes? El lápiz de «Cofres en total» permite añadirlos."),
        ["ok"] = L.T("OK", "OK", "OK"),
        ["moreInfo"] = L.T("En savoir plus", "More info", "Más información"),
        ["wMin"] = L.T("Réduire", "Minimize", "Minimizar"),
        ["wMax"] = L.T("Agrandir", "Maximize", "Maximizar"),
        ["wRestore"] = L.T("Niveau inférieur", "Restore down", "Restaurar"),
        ["wClose"] = L.T("Fermer", "Close", "Cerrar"),
        ["keepOpen"] = L.T("Garder le compteur ouvert", "Keep the counter open", "Mantener el contador abierto"),
        ["autoCloseText"] = L.T("Fortnite est fermé : le compteur, ouvert avec Fortnite, va se fermer tout seul.", "Fortnite is closed: the counter, opened with Fortnite, is about to close by itself.", "Fortnite está cerrado: el contador, abierto con Fortnite, se va a cerrar solo."),
        ["welcomeQuick"] = L.T("Tes premiers réglages (tu les retrouves à tout moment dans Réglages) :", "Your first settings (you find them at any time in Settings):", "Tus primeros ajustes (los encuentras en cualquier momento en Ajustes):"),
        ["welcomeDone"] = L.T("C'est parti !", "Let's go!", "¡Vamos!"),
        ["inGame"] = L.T("Overlay en jeu", "In-game overlay", "Overlay en el juego"),
        ["inGameHelp"] = L.T("Petite fenêtre toujours au premier plan qui affiche tes coffres en jeu (Fortnite en « Plein écran fenêtré »). Ctrl+Maj+O : afficher / masquer, Ctrl+Maj+L : verrouiller.",
            "Small always-on-top window that shows your chests in game (Fortnite in \"Windowed Fullscreen\"). Ctrl+Shift+O: show / hide, Ctrl+Shift+L: lock.",
            "Pequeña ventana siempre visible que muestra tus cofres en el juego (Fortnite en «Pantalla completa en ventana»). Ctrl+Mayús+O: mostrar / ocultar, Ctrl+Mayús+L: bloquear."),
        ["style"] = L.T("Style", "Style", "Estilo"),
        ["hud"] = L.T("HUD (intégré au jeu)", "HUD (blends into the game)", "HUD (integrado en el juego)"),
        ["classic"] = L.T("Classique (carte sombre)", "Classic (dark card)", "Clásico (tarjeta oscura)"),
        ["size"] = L.T("Taille", "Size", "Tamaño"),
        ["opacity"] = L.T("Opacité", "Opacity", "Opacidad"),
        ["squadToggle"] = L.T("Afficher le total d'équipe", "Show the squad total", "Mostrar el total del equipo"),
        ["squadHelp"] = L.T("Tes coffres + ceux de tous tes coéquipiers (même aléatoires), sur l'overlay et l'accueil.",
            "Your chests + those of all your teammates (random ones too), on the overlay and the home tab.",
            "Tus cofres + los de todos tus compañeros (también los aleatorios), en el overlay y el inicio."),
        ["obs"] = L.T("Overlay pour OBS (stream)", "Overlay for OBS (stream)", "Overlay para OBS (directo)"),
        ["obsSteps"] = L.T("Dans OBS : Sources → + → Navigateur, coche « Fichier local », choisis ce fichier. Largeur 360, hauteur 220 (450 × 300 en classique). Pour ne l'avoir que sur le stream, désactive l'overlay en jeu : la page continue d'être mise à jour.",
            "In OBS: Sources → + → Browser, tick \"Local file\", pick this file. Width 360, height 220 (450 × 300 for classic). To have it on the stream only, turn the in-game overlay off: the page keeps being updated.",
            "En OBS: Fuentes → + → Navegador, marca «Archivo local», elige este archivo. Ancho 360, alto 220 (450 × 300 en clásico). Para tenerlo solo en el directo, desactiva el overlay en el juego: la página se sigue actualizando."),
        ["copy"] = L.T("Copier le chemin", "Copy the path", "Copiar la ruta"),
        ["copied"] = L.T("Copié !", "Copied!", "¡Copiado!"),
        ["preview"] = L.T("Aperçu", "Preview", "Vista previa"),
        ["language"] = L.T("Langue", "Language", "Idioma"),
        ["times"] = L.T("Heures affichées", "Times shown in", "Horas mostradas en"),
        ["timesHelp"] = L.T("Dans le rapport et ici : semaines, heures du trésor, parties.", "In the report and here: weeks, Treasure Hours, matches.", "En el informe y aquí: semanas, horas del tesoro, partidas."),
        ["timesLocal"] = L.T("Heure locale ({0})", "Local time ({0})", "Hora local ({0})"),
        ["timesUtc"] = L.T("UTC (heure du jeu)", "UTC (game time)", "UTC (hora del juego)"),
        ["clock"] = L.T("Horloge", "Clock", "Reloj"),
        ["clockAuto"] = L.T("Comme Windows ({0})", "Same as Windows ({0})", "Como Windows ({0})"),
        ["clock12"] = L.T("12 heures (10:54 PM)", "12-hour (10:54 PM)", "12 horas (10:54 PM)"),
        ["clock24"] = L.T("24 heures (22:54)", "24-hour (22:54)", "24 horas (22:54)"),
        ["h12"] = L.T("12 h", "12-hour", "12 h"),
        ["h24"] = L.T("24 h", "24-hour", "24 h"),
        ["tray"] = L.T("Réduire dans la zone de notification", "Minimize to the notification area", "Minimizar al área de notificación"),
        ["trayHelp"] = L.T("Oui : réduire la fenêtre la range à côté de l'horloge, en bas à droite de la barre des tâches (icône du coffre, parfois derrière la petite flèche ^). Non : elle reste dans la barre des tâches comme une fenêtre normale. Dans les deux cas, le compteur continue de compter.",
            "Yes: minimizing the window puts it next to the clock, at the bottom right of the taskbar (chest icon, sometimes behind the small ^ arrow). No: it stays in the taskbar like a normal window. Either way, the counter keeps counting.",
            "Sí: minimizar la ventana la coloca junto al reloj, abajo a la derecha de la barra de tareas (icono del cofre, a veces detrás de la pequeña flecha ^). No: se queda en la barra de tareas como una ventana normal. En ambos casos, el contador sigue contando."),
        ["footerWindow"] = L.T("La croix de la fenêtre ferme le compteur (après confirmation).", "The close button of the window stops the counter (after asking).", "La cruz de la ventana cierra el contador (tras confirmarlo)."),
        ["withFortnite"] = L.T("Ouvrir avec Fortnite", "Open with Fortnite", "Abrir con Fortnite"),
        ["withFortniteHelp"] = L.T("Un petit processus invisible attend Fortnite et ouvre le compteur, qui se ferme après.", "A tiny invisible process waits for Fortnite and opens the counter, which closes afterwards.", "Un pequeño proceso invisible espera a Fortnite y abre el contador, que se cierra después."),
        ["updates"] = L.T("Mises à jour", "Updates", "Actualizaciones"),
        ["upPrompt"] = L.T("Proposées", "Offered", "Propuestas"),
        ["upAuto"] = L.T("Installées automatiquement", "Installed automatically", "Instaladas automáticamente"),
        ["upOff"] = L.T("Désactivées", "Off", "Desactivadas"),
        ["profile"] = L.T("Compte (profil)", "Account (profile)", "Cuenta (perfil)"),
        ["demos"] = L.T("Dossier des replays", "Replays folder", "Carpeta de repeticiones"),
        ["demosMissing"] = L.T("Introuvable : Fortnite le crée à la première partie enregistrée.", "Not found: Fortnite creates it with the first recorded match.", "No encontrada: Fortnite la crea con la primera partida grabada."),
        ["save"] = L.T("Enregistrer", "Save", "Guardar"),
        ["editChests"] = L.T("Modifier mon nombre de coffres", "Edit my number of chests", "Modificar mi número de cofres"),
        ["close"] = L.T("Fermer", "Close", "Cerrar"),
        ["manual"] = L.T("Coffres ajoutés à la main", "Chests added by hand", "Cofres añadidos a mano"),
        ["manualHelp"] = L.T("Les coffres ouverts avant d'utiliser le compteur. Chaque nombre s'ajoute à ce que tu as déjà ajouté (un nombre négatif en retire) ; la croix annule un ajout.", "The chests opened before using the counter. Each number is added to what you already added (a negative number removes some); the cross undoes an addition.", "Los cofres abiertos antes de usar el contador. Cada número se suma a lo que ya añadiste (un número negativo quita cofres); la cruz anula un añadido."),
        ["manualTotal"] = L.T("Ajoutés à la main : {0}", "Added by hand: {0}", "Añadidos a mano: {0}"),
        ["addBtn"] = L.T("Ajouter", "Add", "Añadir"),
        ["removeEntry"] = L.T("Annuler cet ajout", "Undo this addition", "Anular este añadido"),
        ["thisWeek"] = L.T("Ouverts cette semaine", "Opened this week", "Abiertos esta semana"),
        ["thisWeekHelp"] = L.T("comptent aussi pour les trésors hebdo de la semaine {0}", "also count for the weekly treasures of week {0}", "cuentan también para los tesoros semanales de la semana {0}"),
        ["estimate"] = L.T("Ou estimer à partir de tes parties", "Or estimate from your matches", "O estimar a partir de tus partidas"),
        ["estimateHelp"] = L.T("Nombre de parties Battle Royale de la saison, dans Fortnite : Carrière → Statistiques.", "Number of Battle Royale matches this season, in Fortnite: Career → Stats.", "Número de partidas de Battle Royale de la temporada, en Fortnite: Carrera → Estadísticas."),
        ["career"] = L.T("Parties jouées", "Matches played", "Partidas jugadas"),
        ["compute"] = L.T("Calculer", "Compute", "Calcular"),
        ["add"] = L.T("Ajouter {0} coffres", "Add {0} chests", "Añadir {0} cofres"),
        ["estimateTooFew"] = L.T("Il faut au moins {0} parties comptées pour une moyenne fiable.", "At least {0} counted matches are needed for a reliable average.", "Hacen falta al menos {0} partidas contadas para una media fiable."),
        ["estimateNothing"] = L.T("Rien à ajouter : tes parties comptées couvrent déjà ce nombre.", "Nothing to add: your counted matches already cover that number.", "Nada que añadir: tus partidas contadas ya cubren ese número."),
        ["dataFolder"] = L.T("Ouvrir le dossier des données", "Open the data folder", "Abrir la carpeta de datos"),
        ["errorLog"] = L.T("Ouvrir le journal d'erreurs", "Open the error log", "Abrir el registro de errores"),
        ["issue"] = L.T("Signaler un problème (GitHub)", "Report a problem (GitHub)", "Informar de un problema (GitHub)"),
        ["project"] = L.T("Page du projet (GitHub)", "Project page (GitHub)", "Página del proyecto (GitHub)"),
        ["helpText"] = L.T("Le compteur lit les replays que Fortnite enregistre et compte tes coffres quelques secondes après chaque partie (Battle Royale de la saison seulement). Laisse-le ouvert pendant que tu joues : tu peux réduire la fenêtre, il continue de compter.",
            "The counter reads the replays Fortnite saves and counts your chests a few seconds after each match (the season's Battle Royale only). Keep it open while you play: you can minimize the window, it keeps counting.",
            "El contador lee las repeticiones que guarda Fortnite y cuenta tus cofres unos segundos después de cada partida (solo el Battle Royale de la temporada). Déjalo abierto mientras juegas: puedes minimizar la ventana, sigue contando."),
        ["uninstall"] = L.T("Désinstaller ChestCounter", "Uninstall ChestCounter", "Desinstalar ChestCounter"),
        ["keepData"] = L.T("Garder mon historique et mes réglages", "Keep my history and settings", "Conservar mi historial y mis ajustes"),
        ["deleteData"] = L.T("Tout supprimer", "Delete everything", "Borrarlo todo"),
        ["uninstallConfirm"] = L.T("Désinstaller maintenant ? Le compteur se ferme et ChestCounter.exe est supprimé.", "Uninstall now? The counter closes and ChestCounter.exe is deleted.", "¿Desinstalar ahora? El contador se cierra y se borra ChestCounter.exe."),
        ["quit"] = L.T("Quitter le compteur", "Quit the counter", "Salir del contador"),
        ["quitConfirm"] = L.T("Arrêter le compteur ? Les parties jouées ensuite ne seront comptées qu'à sa prochaine ouverture.", "Stop the counter? Matches played afterwards are only counted when it is opened again.", "¿Detener el contador? Las partidas jugadas después solo se cuentan cuando se vuelva a abrir."),
        ["closed"] = L.T("Le compteur est arrêté. Tu peux fermer cette fenêtre.", "The counter is stopped. You can close this window.", "El contador está detenido. Puedes cerrar esta ventana."),
        ["offline"] = L.T("Le compteur ne répond plus (fermé ?). Relance ChestCounter.exe.", "The counter does not answer (closed?). Start ChestCounter.exe again.", "El contador no responde (¿cerrado?). Vuelve a abrir ChestCounter.exe."),
        ["squadTab"] = L.T("Équipe", "Squad", "Equipo"),
        ["pace"] = L.T("Coffres par minute", "Chests per minute", "Cofres por minuto"),
        ["paceSub"] = L.T("de jeu (du saut du bus à l'élimination)", "played (bus jump to elimination)", "de juego (del salto del autobús a la eliminación)"),
        ["paceLast"] = L.T("dernière partie {0} ({1} de jeu)", "last match {0} ({1} played)", "última partida {0} ({1} de juego)"),
        ["paceSession"] = L.T("session {0}", "session {0}", "sesión {0}"),
        ["squadHero"] = L.T("Coffres de l'équipe", "Squad chests", "Cofres del equipo"),
        ["copyCode"] = L.T("Copier le code", "Copy the code", "Copiar el código"),
        ["squadWhen"] = L.T("Partie", "Match", "Partida"),
        ["squadMatchesCol"] = L.T("Parties", "Matches", "Partidas"),
        ["squadIntro"] = L.T("Ton équipe utilise aussi le compteur ? Synchronisez-vous : chacun compte ses propres coffres et les envoie aux autres, et le total de l'équipe devient exact. Sans ça, ton replay ne voit pas les coffres que tes coéquipiers ouvrent à plus de 150 m de toi.",
            "Does your squad use the counter too? Sync up: each of you counts your own chests and sends them to the others, and the squad total becomes exact. Without it, your replay does not see the chests your squadmates open more than 150 m away from you.",
            "¿Tu equipo también usa el contador? Sincronizaos: cada uno cuenta sus propios cofres y los envía a los demás, y el total del equipo pasa a ser exacto. Sin esto, tu repetición no ve los cofres que tus compañeros abren a más de 150 m de ti."),
        ["squadCreate"] = L.T("Créer une équipe", "Create a squad", "Crear un equipo"),
        ["squadCreateHelp"] = L.T("Un code est créé : donne-le à tes coéquipiers.", "A code is created: give it to your squadmates.", "Se crea un código: dáselo a tus compañeros."),
        ["squadJoin"] = L.T("Rejoindre", "Join", "Unirse"),
        ["squadJoinHelp"] = L.T("Un coéquipier a déjà créé l'équipe ? Entre son code.", "A squadmate already created the squad? Enter their code.", "¿Un compañero ya creó el equipo? Introduce su código."),
        ["squadBadCode"] = L.T("Ce n'est pas un code d'équipe (16 lettres et chiffres : XXXX-XXXX-XXXX-XXXX).", "That is not a squad code (16 letters and digits: XXXX-XXXX-XXXX-XXXX).", "Eso no es un código de equipo (16 letras y cifras: XXXX-XXXX-XXXX-XXXX)."),
        ["squadCode"] = L.T("Code de l'équipe", "Squad code", "Código del equipo"),
        ["squadCodeHelp"] = L.T("Donne-le à tes coéquipiers : ils l'entrent dans l'onglet Équipe de leur compteur. Garde-le dans l'équipe : qui a le code voit vos parties.",
            "Give it to your squadmates: they enter it in the Squad tab of their counter. Keep it within the squad: whoever has the code sees your matches.",
            "Dáselo a tus compañeros: lo introducen en la pestaña Equipo de su contador. Guárdalo en el equipo: quien tiene el código ve vuestras partidas."),
        ["squadLeave"] = L.T("Quitter l'équipe", "Leave the squad", "Salir del equipo"),
        ["squadLeaveConfirm"] = L.T("Quitter l'équipe ? Ton compteur arrête de partager tes parties et oublie celles de tes coéquipiers (tes propres coffres restent).",
            "Leave the squad? Your counter stops sharing your matches and forgets your squadmates' ones (your own chests stay).",
            "¿Salir del equipo? Tu contador deja de compartir tus partidas y olvida las de tus compañeros (tus propios cofres se quedan)."),
        ["squadWaiting"] = L.T("En attente de tes coéquipiers : dès qu'ils rejoignent avec le code, ils apparaissent ici, et leurs coffres arrivent à la fin de chaque partie jouée ensemble.",
            "Waiting for your squadmates: as soon as they join with the code they show up here, and their chests arrive at the end of each match played together.",
            "Esperando a tus compañeros: en cuanto se unan con el código aparecen aquí, y sus cofres llegan al final de cada partida jugada juntos."),
        ["squadSession"] = L.T("Session de l'équipe", "Squad session", "Sesión del equipo"),
        ["squadPace"] = L.T("Coffres/min de l'équipe", "Squad chests/min", "Cofres/min del equipo"),
        ["squadMembers"] = L.T("Membres", "Members", "Miembros"),
        ["squadPlayer"] = L.T("Joueur", "Player", "Jugador"),
        ["squadChests"] = L.T("Coffres", "Chests", "Cofres"),
        ["squadOwn"] = L.T("Comptées par lui", "Counted by them", "Contadas por él"),
        ["squadSeen"] = L.T("Dernier message", "Last message", "Último mensaje"),
        ["squadRecent"] = L.T("Dernières parties ensemble", "Latest matches together", "Últimas partidas juntos"),
        ["squadNone"] = L.T("Pas encore de partie ensemble.", "No match together yet.", "Aún no hay partidas juntos."),
        ["squadEstimate"] = L.T("≈ vu dans le replay d'un coéquipier : son compteur n'a rien envoyé pour cette partie, le nombre peut être en dessous du vrai.",
            "≈ seen in a squadmate's replay: their counter sent nothing for this match, the number can be below the real one.",
            "≈ visto en la repetición de un compañero: su contador no envió nada para esta partida, el número puede ser inferior al real."),
        ["squadExact"] = L.T("{0} % du total compté par chaque joueur lui-même", "{0}% of the total counted by each player themselves", "{0} % del total contado por cada jugador"),
        ["squadSynced"] = L.T("Synchronisé {0}", "Synced {0}", "Sincronizado {0}"),
        ["squadNever"] = L.T("Connexion au relais…", "Connecting to the relay…", "Conectando con el relé…"),
        ["squadSending"] = L.T("{0} partie(s) en cours d'envoi", "sending {0} match(es)", "enviando {0} partida(s)"),
        ["squadError"] = L.T("Synchronisation impossible : {0}. Nouvel essai dans un moment.", "Cannot sync: {0}. Trying again in a moment.", "No se puede sincronizar: {0}. Se reintentará en un momento."),
        ["squadHeadline"] = L.T("Total de l'équipe en grand", "Squad total as the main number", "Total del equipo como número principal"),
        ["squadHeadlineHelp"] = L.T("Sur l'overlay et l'accueil. Ton propre total reste affiché juste en dessous.", "On the overlay and the home tab. Your own total stays shown right below.", "En el overlay y el inicio. Tu propio total sigue mostrándose justo debajo."),
        ["squadServer"] = L.T("Relais", "Relay", "Relé"),
        ["squadServerHelp"] = L.T("Les compteurs de l'équipe échangent par ce relais ntfy (le même pour toute l'équipe). Change-le seulement pour un relais auto-hébergé ; vide = ntfy.sh.",
            "Your squad's counters talk through this ntfy relay (the same for the whole squad). Only change it for a self-hosted relay; empty = ntfy.sh.",
            "Los contadores del equipo se comunican por este relé ntfy (el mismo para todo el equipo). Cámbialo solo para un relé propio; vacío = ntfy.sh."),
        ["squadPrivacy"] = L.T("Ce qui est partagé, pour chaque partie : son identifiant, l'heure, le mode, ton pseudo Epic, tes coffres, ton temps de jeu, ta place et les coéquipiers vus dans ton replay. C'est chiffré avec le code de l'équipe avant d'être envoyé au relais (ntfy.sh, gratuit, sans compte), qui ne peut pas le lire et l'efface après 12 heures. Rien n'est envoyé tant que tu n'as ni créé ni rejoint d'équipe.",
            "What is shared, for each match: its id, time, mode, your Epic name, your chests, your time played, your placement and the teammates seen in your replay. It is encrypted with the squad code before it goes to the relay (ntfy.sh, free, no account), which cannot read it and deletes it after 12 hours. Nothing is sent until you create or join a squad.",
            "Lo que se comparte, por cada partida: su identificador, la hora, el modo, tu nombre de Epic, tus cofres, tu tiempo de juego, tu puesto y los compañeros vistos en tu repetición. Se cifra con el código del equipo antes de ir al relé (ntfy.sh, gratuito, sin cuenta), que no puede leerlo y lo borra tras 12 horas. No se envía nada hasta que crees o te unas a un equipo."),
        ["you"] = L.T("toi", "you", "tú"),
        ["squadOpen"] = L.T("Voir l'équipe", "See the squad", "Ver el equipo"),
        ["footer"] = L.T("Fermer cette fenêtre ne coupe pas le compteur.", "Closing this window does not stop the counter.", "Cerrar esta ventana no detiene el contador."),
    };

    public static string Html(string token) => Template.Replace("__TOKEN__", token).Replace("__FONT__", ReportWriter.FontFaceCss).Replace("__PENCIL__", ReportWriter.PencilIcon);

    private const string Template = """
        <!doctype html><html><head><meta charset="utf-8"><meta name="viewport" content="width=device-width,initial-scale=1">
        <title>Chest Counter</title>
        <style>__FONT__
        :root{--bg:#0f1b24;--ink:#efe2c4;--muted:#b8b0a0;--title:#f0c057;--card:#f2e6c9;--cink:#2a1c0f;--cmuted:#6b5a44;--line:#d8c59c;--track:#e4d3ad;--gold:#c9a24f;--team:#1f7f7a;--warn:#a3361f}
        @media (prefers-color-scheme:light){:root{--bg:#efe4c9;--ink:#2a1c0f;--muted:#6b5a44;--title:#7a4a1e;--card:#fffaf0;--line:#e2d2ae;--track:#efe2c4}}
        *{box-sizing:border-box}
        body{margin:0;background:var(--bg);color:var(--ink);font:15px/1.5 "Segoe UI",system-ui,sans-serif}
        main{max-width:1080px;margin:0 auto;padding:24px 16px 40px;display:flex;flex-direction:column;gap:20px}
        .pirate{font-family:"Pirata One","Segoe UI",serif;font-weight:400}
        .num{font-family:Bahnschrift,"Segoe UI",sans-serif;font-stretch:75%;font-variant-numeric:tabular-nums}
        #app{display:flex;flex-direction:column;gap:20px}
        #hdr{display:flex;flex-direction:column;gap:16px}
        #view{display:flex;flex-direction:column;gap:20px}
        #view:empty{display:none}
        #rep{width:100%;min-height:400px;border:0;display:block;background:transparent;overflow:hidden}
        .who{display:flex;align-items:center;gap:10px;flex-wrap:wrap}
        .who select{min-height:32px;padding:2px 8px;font-size:14px;border-color:var(--gold);background:transparent;color:var(--ink)}
        .who select option{color:#2a1c0f;background:#fffaf0}
        header{display:flex;flex-wrap:wrap;align-items:center;justify-content:space-between;gap:12px;border-bottom:2px solid var(--gold);padding-bottom:14px}
        .brand{display:flex;align-items:center;gap:12px}
        h1{margin:0;font-size:38px;line-height:1;color:var(--title)}
        .who{color:var(--muted);font-size:14px}
        .pill{display:inline-flex;align-items:center;gap:8px;padding:6px 12px;border-radius:999px;background:var(--card);color:var(--cink);font-weight:600;font-size:14px}
        .pill i{width:10px;height:10px;border-radius:50%;background:#3a9a5b}
        .pill.live i{background:#ff3b30}.pill.busy i{background:#e0a526}.pill.warn i{background:#c8412f}
        nav{display:flex;gap:6px;flex-wrap:wrap}
        nav button{min-height:44px;padding:8px 18px;border-radius:8px;border:1px solid var(--gold);background:transparent;color:var(--ink);font:600 15px "Segoe UI",system-ui,sans-serif;cursor:pointer}
        nav button.on{background:var(--gold);color:var(--cink)}
        h2{margin:0 0 10px;font-size:24px;color:var(--title)}
        .tiles{display:grid;grid-template-columns:repeat(auto-fit,minmax(170px,1fr));gap:12px}
        .tile{background:var(--card);color:var(--cink);border:1px solid var(--line);border-radius:8px;padding:14px 16px}
        .tile .v{font-size:36px;font-weight:700;line-height:1.1}
        .tile .l{font-size:13px;color:var(--cmuted)}
        .tile.hero{position:relative;background:#7a4a1e;color:#fbecc4;border:2px solid #e7b440}
        .editbtn{position:absolute;top:10px;right:10px;width:36px;height:36px;padding:0;border-radius:8px;border:1px solid #e7b440;background:transparent;color:#ffd36a;cursor:pointer;display:grid;place-items:center}
        .editbtn:hover{background:rgba(231,180,64,.18)}.editbtn:focus-visible{outline:3px solid #ffd36a;outline-offset:2px}
        dialog{width:min(560px,calc(100% - 32px));padding:20px 22px;border:2px solid var(--gold);border-radius:10px;background:var(--card);color:var(--cink)}
        dialog::backdrop{background:rgba(5,10,14,.6)}
        .dhead{display:flex;align-items:center;justify-content:space-between;gap:12px;margin-bottom:6px}
        .dhead h2{margin:0;color:#7a4a1e}
        .dclose{width:40px;height:40px;border-radius:8px;border:1px solid var(--line);background:transparent;color:var(--cink);font-size:22px;line-height:1;cursor:pointer}
        .tile.hero .v{font-size:54px;color:#ffd36a}.tile.hero .l{color:#fbecc4}
        .card{background:var(--card);color:var(--cink);border:1px solid var(--line);border-radius:8px;padding:16px}
        .row{display:flex;align-items:center;justify-content:space-between;gap:16px;padding:12px 0;border-bottom:1px solid var(--line)}
        .row:last-child{border-bottom:none}
        .row .t{font-weight:600}.row .h{font-size:13px;color:var(--cmuted);margin-top:2px}
        .actions{display:flex;flex-wrap:wrap;gap:8px}
        button.b{min-height:40px;padding:8px 16px;border-radius:8px;border:1px solid var(--gold);background:var(--card);color:var(--cink);font:600 14px "Segoe UI",system-ui,sans-serif;cursor:pointer}
        button.b:hover{background:var(--track)}
        button.b.main{background:#7a4a1e;color:#fbecc4;border-color:#e7b440}
        button.b.danger{border-color:var(--warn);color:var(--warn)}
        select,input[type=text],input[type=number]{min-height:40px;padding:6px 10px;border-radius:6px;border:1px solid var(--line);background:#fffaf0;color:var(--cink);font:15px "Segoe UI",system-ui,sans-serif}
        input[type=text]{width:min(520px,100%)}
        .switch{position:relative;display:inline-block;width:52px;height:30px;flex:none;vertical-align:middle}
        .switch input{opacity:0;width:100%;height:100%;margin:0;cursor:pointer;position:absolute;z-index:1}
        .switch span{position:absolute;inset:0;border-radius:15px;background:#c9bc9c;transition:background .15s}
        .switch span:after{content:"";position:absolute;top:3px;left:3px;width:24px;height:24px;border-radius:50%;background:#fff;transition:transform .15s}
        .switch input:checked+span{background:var(--team)}.switch input:checked+span:after{transform:translateX(22px)}
        .switch input:focus-visible+span{outline:3px solid var(--gold)}
        .badge{display:inline-block;margin-left:6px;padding:1px 8px;border-radius:999px;background:#f6d8c9;color:var(--warn);font-size:12px;font-weight:700;vertical-align:1px;cursor:help}
        .log{font:13px/1.55 Consolas,"Cascadia Mono",monospace;max-height:260px;overflow:auto;white-space:pre-wrap}
        .log .err{color:#b3261e}.log .warn{color:#9a5b00}.log .ok{color:#1d7a3c}.log .info{color:#1f6f8b}.log .tre{color:#6c3fb5}.log .mut{color:var(--cmuted)}
        .bar{height:8px;background:var(--line);border-radius:4px;overflow:hidden;margin-top:8px}.bar i{display:block;height:100%;background:#b9821c}
        .path{font:13px Consolas,monospace;word-break:break-all;background:var(--track);padding:6px 8px;border-radius:6px;display:block;margin:6px 0}
        .note{font-size:13px;color:var(--muted)}
        .hidden{display:none!important}
        footer{display:flex;justify-content:space-between;align-items:center;gap:12px;flex-wrap:wrap;border-top:1px dashed var(--gold);padding-top:12px;color:var(--muted);font-size:13px}
        .estimate{margin-top:8px;font-weight:600}
        .tile.squadhero{grid-column:1/-1;background:var(--team);border-color:#7fd3c9;color:#e8fbf8}
        .tile.squadhero .v{color:#fff}.tile.squadhero .l{color:#d4f3ef}
        .chips{display:flex;flex-wrap:wrap;gap:6px;margin-top:8px}
        .chip{display:inline-flex;gap:6px;align-items:baseline;padding:2px 10px;border-radius:999px;background:rgba(255,255,255,.16);font-size:13px}
        .chip b{font-size:15px}
        .code{font:700 26px Consolas,"Cascadia Mono",monospace;letter-spacing:.06em;color:#7a4a1e;user-select:all}
        table.st{width:100%;border-collapse:collapse;font-size:14px}
        table.st th{text-align:left;color:var(--cmuted);font-weight:600;padding:6px 8px;border-bottom:1px solid var(--line)}
        table.st td{padding:6px 8px;border-bottom:1px solid var(--line);vertical-align:top}
        table.st tr:last-child td{border-bottom:none}
        table.st .n{text-align:right;white-space:nowrap}
        .kdot{display:inline-block;width:9px;height:9px;border-radius:50%;margin-right:7px;vertical-align:1px;background:#c9a24f}
        .kdot.k-rare{background:#8b5cf6}.kdot.k-buried{background:#c98a4b}.kdot.k-relic{background:#22d3c8}.kdot.k-broken{background:#c8412f}
        table.st tr.done td{opacity:.5}
        .ck{display:inline-flex;align-items:center;cursor:pointer}
        .ck input{width:20px;height:20px;accent-color:#1f7f7a;cursor:pointer}
        .who2{color:var(--cmuted);font-size:13px}
        .est{color:var(--cmuted)}
        .err{color:var(--warn);font-weight:600}
        .mtotal{font-weight:600;margin-bottom:6px}
        .mweek{display:flex;align-items:center;gap:8px;margin-top:8px;cursor:pointer}
        .mweek b{white-space:nowrap}
        .mweek span{color:var(--cmuted);font-size:13px}
        .mhist{list-style:none;margin:10px 0 0;padding:0;max-height:190px;overflow:auto}
        .mhist li{display:flex;align-items:center;gap:12px;padding:5px 2px;border-top:1px solid var(--line)}
        .mhist b{min-width:70px;text-align:right}
        .mhist span{flex:1;color:var(--cmuted);font-size:13px}
        .mhist .mx{border:0;background:none;color:var(--cmuted);font-size:18px;line-height:1;cursor:pointer;padding:2px 7px;border-radius:4px}
        .mhist .mx:hover{color:var(--warn);background:rgba(163,54,31,.1)}
        .notice{position:relative;display:flex;gap:12px;align-items:flex-start;border-left:6px solid var(--gold)}
        .notice.warning{border-left-color:#c8412f;background:#fbe9d0}
        .notice .ni{flex:none;width:24px;height:24px;border-radius:50%;display:grid;place-items:center;font:700 14px "Segoe UI",system-ui,sans-serif;background:var(--gold);color:#fff;margin-top:1px}
        .notice.warning .ni{background:#c8412f}
        .notice .nb{flex:1;min-width:0}.notice .nt{font-weight:700;margin-bottom:2px}.notice .nx{white-space:pre-line}
        .notice .actions{margin-top:10px}
        .notice .nclose{flex:none;width:32px;height:32px;margin:-6px -8px 0 0;border:0;border-radius:6px;background:transparent;color:var(--cmuted);font-size:20px;line-height:1;cursor:pointer}
        .notice .nclose:hover{background:rgba(0,0,0,.06);color:var(--cink)}
        @media (max-width:640px){.row{flex-direction:column;align-items:flex-start}}
        /* The counter's own window: its title bar is drawn here (drag to move, double click to maximize). */
        .tbar{display:none}
        body.windowed{height:100vh;overflow:hidden}
        body.windowed .tbar{display:flex;justify-content:flex-end;position:fixed;top:0;left:0;right:0;height:34px;background:var(--bg);z-index:20;app-region:drag;user-select:none}
        body.windowed #scroll{position:absolute;top:34px;left:0;right:0;bottom:0;overflow:auto}
        body.windowed header{app-region:drag}
        body.windowed header select,body.windowed header button{app-region:no-drag}
        .wctl{display:flex;app-region:no-drag}
        .wctl button{width:46px;height:34px;padding:0;border:0;border-radius:0;background:transparent;color:var(--muted);display:grid;place-items:center;cursor:pointer;transition:background .12s,color .12s}
        .wctl button:hover{background:rgba(201,162,79,.18);color:var(--title)}
        .wctl button.x:hover{background:#b3261e;color:#fff}
        .wctl button:focus-visible{outline:2px solid var(--gold);outline-offset:-2px}
        .wctl svg{display:block}
        /* Scrollbars in the colors of the tool (no white bar on the side). */
        #scroll::-webkit-scrollbar,html::-webkit-scrollbar{width:12px}
        #scroll::-webkit-scrollbar-track,html::-webkit-scrollbar-track{background:var(--bg)}
        #scroll::-webkit-scrollbar-thumb,html::-webkit-scrollbar-thumb{background:rgba(201,162,79,.32);border-radius:6px;border:3px solid var(--bg)}
        #scroll::-webkit-scrollbar-thumb:hover,html::-webkit-scrollbar-thumb:hover{background:rgba(201,162,79,.6)}
        .log::-webkit-scrollbar{width:10px}
        .log::-webkit-scrollbar-track{background:transparent}
        .log::-webkit-scrollbar-thumb{background:var(--line);border-radius:5px;border:2px solid var(--card)}
        </style></head><body><div class="tbar"><div class="wctl">
          <button type="button" id="wmin"><svg width="10" height="10" viewBox="0 0 10 10" aria-hidden="true"><path d="M0 5.5h10" stroke="currentColor" stroke-width="1.1"/></svg></button>
          <button type="button" id="wmax"><svg width="10" height="10" viewBox="0 0 10 10" aria-hidden="true"><rect id="wmaxicon" x=".55" y=".55" width="8.9" height="8.9" fill="none" stroke="currentColor" stroke-width="1.1"/><path id="wresicon" d="M2.5 2.5V.55h6.95v6.95H7.5M.55 2.5h6.95v6.95H.55z" fill="none" stroke="currentColor" stroke-width="1.1" style="display:none"/></svg></button>
          <button type="button" id="wclose" class="x"><svg width="10" height="10" viewBox="0 0 10 10" aria-hidden="true"><path d="M.5.5l9 9M9.5.5l-9 9" stroke="currentColor" stroke-width="1.2"/></svg></button>
        </div></div><div id="scroll"><main><div id="app"><p class="note">…</p></div><section id="activityPane" class="hidden"><h2 class="pirate"></h2><div class="card log"></div></section><section id="reportPane" class="hidden"><iframe id="rep" title="Report" scrolling="no"></iframe></section><div id="foot"></div></main></div>
        <dialog id="dlg" aria-labelledby="dlgT"><div class="dhead"><h2 class="pirate" id="dlgT"></h2><button type="button" class="dclose" id="dlgX">×</button></div><div id="dlgB"></div></dialog>
        <script>
        const TOKEN='__TOKEN__';let S=null,tab=(()=>{const h=location.hash.slice(1);if(['home','squad','report','clips','overlay','settings','help'].includes(h))return h;try{return localStorage.getItem('cc-gui-tab')||'home'}catch(e){return 'home'}})(),estimate=null,stopped=false,copied=false;
        const $=s=>document.querySelector(s);
        // In the counter's own window (?w=1): the title bar of the page, its buttons sent to the window.
        const host=window.chrome&&window.chrome.webview;let maximized=false;
        if(host&&new URLSearchParams(location.search).get('w')==='1')document.body.classList.add('windowed');
        const scroller=()=>document.body.classList.contains('windowed')?document.getElementById('scroll'):document.scrollingElement;
        function winBtn(a){if(host)host.postMessage({win:a})}
        function winTitles(){if(!S)return;const T=S.txt;$('#wmin').title=T.wMin;$('#wmin').setAttribute('aria-label',T.wMin);const m=maximized?T.wRestore:T.wMax;$('#wmax').title=m;$('#wmax').setAttribute('aria-label',m);$('#wclose').title=T.wClose;$('#wclose').setAttribute('aria-label',T.wClose)}
        if(host)host.addEventListener('message',e=>{const d=e.data;if(d&&typeof d.maximized==='boolean'){maximized=d.maximized;$('#wmaxicon').style.display=maximized?'none':'';$('#wresicon').style.display=maximized?'':'none';winTitles()}});
        const esc=s=>String(s??'').replace(/[&<>"']/g,c=>({'&':'&amp;','<':'&lt;','>':'&gt;','"':'&quot;',"'":'&#39;'}[c]));
        const fmt=(s,...a)=>a.reduce((r,v,i)=>r.replace('{'+i+'}',v),s);
        async function api(action,value){const r=await fetch('/api/action',{method:'POST',headers:{'X-Token':TOKEN,'Content-Type':'application/json'},body:JSON.stringify({action,value})});const j=await r.json();await refresh(true);return j.result}
        async function refresh(force){if(stopped)return;try{const r=await fetch('/api/state',{headers:{'X-Token':TOKEN}});S=await r.json();render(force)}catch(e){if(S){$('#app').innerHTML='<div class="card">'+esc(S.txt.offline)+'</div>';appHtml=null;$('#activityPane').classList.add('hidden')}}}
        function busy(){const a=document.activeElement;return a&&a.closest&&a.closest('#view')&&/INPUT|SELECT|TEXTAREA/.test(a.tagName)}
        function busyHeader(){const a=document.activeElement;return a&&a.closest&&a.closest('#hdr')&&a.tagName==='SELECT'}
        function sw(id,on,act){return `<label class="switch"><input type="checkbox" id="${id}" ${on?'checked':''} onchange="api('${act}',this.checked)"><span></span></label>`}
        function row(title,help,control){return `<div class="row"><div><div class="t">${title}</div>${help?`<div class="h">${help}</div>`:''}</div><div>${control}</div></div>`}
        function sel(act,value,opts){return `<select onchange="api('${act}',this.value)">${opts.map(o=>`<option value="${esc(o[0])}" ${String(o[0])===String(value)?'selected':''}>${esc(o[1])}</option>`).join('')}</select>`}
        function setTab(t){tab=t;try{localStorage.setItem('cc-gui-tab',t)}catch(e){}render(true)}
        function render(force){
          const T=S.txt;document.documentElement.lang=S.lang;
          const head=`<header><div class="brand"><svg width="44" height="44" viewBox="0 0 56 56" aria-hidden="true"><rect x="6" y="20" width="44" height="28" rx="4" fill="#7a4a1e" stroke="#e7b440" stroke-width="3"/><path d="M6 26 Q28 4 50 26" fill="#965d27" stroke="#e7b440" stroke-width="3"/><rect x="24" y="24" width="8" height="10" rx="2" fill="#e7b440"/></svg><div><h1 class="pirate">${esc(S.appName)}</h1><div class="who">${S.profiles.length>1?`<select aria-label="${esc(T.profile)}" title="${esc(T.profile)}" onchange="api('profile',this.value)">${S.profiles.map(p=>`<option value="${esc(p.key)}" ${p.key===S.profileKey?'selected':''}>${esc(p.name)} (${esc(p.matches)})</option>`).join('')}</select>`:`<span>${esc(S.player||'')}</span>`}<span>v${esc(S.version)}</span></div></div></div><span class="pill ${S.status.kind}"><i></i>${esc(S.status.text)}</span></header>
          <nav>${['home','squad','report','clips','overlay','settings','help'].map(t=>`<button class="${t===tab?'on':''}" onclick="setTab('${t}')">${esc(T[t==='squad'?'squadTab':t])}</button>`).join('')}</nav>`;
          if(!force&&busyHeader())return;
          if(!force&&busy()){$('#hdr').innerHTML=head;appHtml=null;return}
          // A click in progress (button pressed, not released yet): rebuilding now would replace its button and the click
          // would be lost. The next refresh, 2 s later, catches up.
          if(!force&&pressedAt&&Date.now()-pressedAt<3000)return;
          let v='';
          if(tab==='home')v=home(T);else if(tab==='squad')v=squadView(T);else if(tab==='clips')v=clipsView(T);else if(tab==='overlay')v=overlay(T);else if(tab==='settings')v=settings(T);else if(tab==='help')v=help(T);
          // Rebuilt only when something changed: the buttons stay the same elements between two refreshes.
          const app=`<div id="hdr">${head}</div>${notices(T)}<div id="view">${v}</div>`;
          if(force||app!==appHtml){$('#app').innerHTML=app;appHtml=app}
          // In the counter's own window the close button asks and stops it: no "quit" button needed.
          const foot=S.settings.windowed?`<footer><span>${esc(T.footerWindow)}</span></footer>`:`<footer><span>${esc(T.footer)}</span><button class="b danger" onclick="quit()">${esc(T.quit)}</button></footer>`;
          if(force||foot!==footHtml){$('#foot').innerHTML=foot;footHtml=foot}
          showActivity(T);showReport();winTitles();
        }
        // pressedAt: when the mouse button went down (0 once released). Forgotten after 3 s in case the release was
        // missed (outside the window), so the page never stops refreshing.
        let appHtml=null,footHtml=null,pressedAt=0;
        document.addEventListener('pointerdown',()=>{pressedAt=Date.now()},true);
        ['pointerup','pointercancel'].forEach(t=>document.addEventListener(t,()=>{pressedAt=0},true));
        let activityHtml=null;
        function showActivity(T){
          const pane=$('#activityPane');
          pane.classList.toggle('hidden',tab!=='home');
          if(tab!=='home')return;
          pane.querySelector('h2').textContent=T.activity;
          // Keep the scrolling element mounted while new log entries arrive.
          const log=pane.querySelector('.log');
          const html=S.activity.length?S.activity.map(l=>l.map(s=>`<span class="${s.c}">${esc(s.t)}</span>`).join('')).join('\n'):esc(T.noActivity);
          if(activityHtml===html)return;
          const top=log.scrollTop;
          log.innerHTML=html;
          log.scrollTop=top;
          activityHtml=html;
        }
        // The report, in the window: loaded once, then again only when the counter rewrote it (new match, setting...).
        let repStamp=null,repObs=null;
        // Height of the report's content (not of its frame: it shrinks again when a list is folded).
        function fitReport(){const f=$('#rep');try{const m=f.contentDocument.querySelector('main');f.style.height=Math.ceil(m.getBoundingClientRect().height)+'px'}catch(e){}}
        function showReport(){
          const pane=$('#reportPane'),f=$('#rep');pane.classList.toggle('hidden',tab!=='report');
          if(tab!=='report'||S.reportStamp===repStamp)return;
          const y=scroller().scrollTop;repStamp=S.reportStamp;
          f.onload=()=>{fitReport();scroller().scrollTop=y;try{if(repObs)repObs.disconnect();repObs=new ResizeObserver(fitReport);repObs.observe(f.contentDocument.querySelector('main'))}catch(e){}};
          f.src='/report?t='+TOKEN+'&v='+encodeURIComponent(repStamp);
        }
        // Messages of content.json (a known problem, a fix to install...): above every tab.
        function notices(T){return (S.notices||[]).map(n=>`<div class="card notice ${n.level==='warning'?'warning':''}" role="${n.level==='warning'?'alert':'status'}"><span class="ni" aria-hidden="true">${n.level==='warning'?'!':'i'}</span><div class="nb">${n.title?`<div class="nt">${esc(n.title)}</div>`:''}<div class="nx">${esc(n.text)}</div>${n.link?`<div class="actions"><button class="b ${n.level==='warning'?'main':''}" onclick="window.open('${esc(n.link)}','_blank')">${esc(T.moreInfo)}</button></div>`:''}</div>${n.level==='info'?`<button class="nclose" title="${esc(T.close)}" aria-label="${esc(T.close)}" onclick="api('dismissNotice','${esc(n.id)}')">×</button>`:''}</div>`).join('')}
        function home(T){
          let h='';
          if(S.autoClose)h+=`<div class="card notice warning"><b>${esc(S.status.text)}</b><br>${esc(T.autoCloseText)}<div class="actions" style="margin-top:10px"><button class="b main" onclick="api('keepOpen')">${esc(T.keepOpen)}</button></div></div>`;
          if(S.firstRun){const s=S.settings;h+=`<div class="card welcome"><h2 class="pirate" style="color:#7a4a1e">${esc(T.welcome)}</h2><p style="margin-top:0">${esc(T.welcomeText)}</p>
            <div class="t" style="font-weight:600;margin-top:14px">${esc(T.welcomeQuick)}</div>
            ${row(esc(T.language),'',sel('language',s.language,s.languages))}
            ${row(esc(T.inGame),esc(T.inGameHelp),sw('wov',S.overlay.show,'showOverlay'))}
            ${s.windowed?row(esc(T.tray),esc(T.trayHelp),sw('wtr',s.minimizeToTray,'minimizeToTray')):''}
            <div class="actions" style="margin-top:12px"><button class="b main" onclick="api('dismissWelcome')">${esc(T.welcomeDone)}</button></div></div>`}
          if(S.progress)h+=`<div class="card"><b>${esc(T.analyzing)} ${S.progress.done} / ${S.progress.total}</b><div class="bar"><i style="width:${Math.round(100*S.progress.done/Math.max(1,S.progress.total))}%"></i></div></div>`;
          if(S.whatsNew&&S.whatsNew.length)h+=`<div class="card"><h2 class="pirate" style="color:#7a4a1e">${esc(fmt(T.whatsNew,S.version))}</h2><ul>${S.whatsNew.map(n=>`<li>${esc(n)}</li>`).join('')}</ul><button class="b main" onclick="api('dismissWhatsNew')">${esc(T.ok)}</button></div>`;
          if(S.update)h+=`<div class="card"><h2 class="pirate">${esc(fmt(T.newVersion,S.update.version))}</h2><ul>${S.update.notes.map(n=>`<li>${esc(n)}</li>`).join('')}</ul><button class="b main" onclick="api('installUpdate')">${esc(T.install)}</button></div>`;
          const sq=S.sync&&S.sync.code?S.sync:null,sqHead=sq&&sq.headline&&sq.mates>0;
          h+=`<section class="tiles">${sqHead?squadHero(T,sq):''}<div class="tile hero"><button type="button" class="editbtn" onclick="openManual()" title="${esc(T.editChests)}" aria-label="${esc(T.editChests)}">__PENCIL__</button><div class="l">${esc(T.total)}</div><div class="v num">${esc(S.total)}</div><div class="l">${esc(T.totalSub)}${S.manual?'<br>'+esc(fmt(T.byHand,S.manualText.replace('+',''))):''}</div></div>
            <div class="tile"><div class="v num">${esc(S.session)}</div><div class="l">${esc(T.session)} · ${esc(S.sessionMatches)} ${esc(T.matches)}</div></div>
            <div class="tile"><div class="v num">${esc(S.last?S.last.chests:'—')}</div><div class="l">${esc(T.last)}${S.last?'<br>'+esc(S.last.when)+' · '+esc(S.last.mode):''}</div></div>
            ${!sq&&S.squad?`<div class="tile"><div class="v num">${esc(S.squad.total)}</div><div class="l">${esc(T.squad)}<span class="badge" title="${esc(T.inaccurateWhy)}">${esc(T.inaccurate)}</span><br>${esc(fmt(T.squadSub,S.squad.team))}</div></div>`:''}
            ${sq&&!sqHead?`<div class="tile" style="cursor:pointer" onclick="setTab('squad')"><div class="v num">${esc(sq.mates>0?sq.total:'…')}</div><div class="l">${esc(T.squadHero)}<br>${esc(sq.mates>0?sq.summary:T.squadOpen)}</div></div>`:''}
            <div class="tile"><div class="v num">${esc(S.pace)}</div><div class="l">${esc(T.pace)} ${esc(T.paceSub)}${S.lastPace?'<br>'+esc(fmt(T.paceLast,S.lastPace,S.lastTime)):''}${S.sessionPace?' · '+esc(fmt(T.paceSession,S.sessionPace)):''}</div></div>
            <div class="tile"><div class="v num">★ ${esc(S.treasures)}</div><div class="l">${esc(T.treasures)} · ${esc(S.matches)} ${esc(T.matches)} · ${esc(fmt(T.perMatch,S.average))}</div></div></section>`;
          h+=`<div class="actions"><button class="b main" onclick="setTab('report')">${esc(T.openReport)}</button>`;
          if(S.overlay.running)h+=`<button class="b" onclick="api('toggleOverlayVisible')">${esc(S.overlay.visible?T.hideOverlay:T.showOverlay)}</button><button class="b" onclick="api('toggleOverlayLock')">${esc(S.overlay.locked?T.unlock:T.lock)}</button>`;
          if(!S.update&&S.updatesOn)h+=`<button class="b" onclick="api('checkUpdate')">${esc(T.checkUpdate)}</button>`;
          h+='</div>';
          return h;
        }
        // The squad: big number of the home tab (members and their chests under it).
        function squadHero(T,sq){
          return `<div class="tile hero squadhero" style="cursor:pointer" onclick="setTab('squad')"><div class="l">${esc(T.squadHero)}</div><div class="v num">${esc(sq.total)}</div><div class="l">${esc(sq.summary)} · ${esc(T.squadPace)} ${esc(sq.pace)}</div>
            <div class="chips">${sq.members.map(m=>`<span class="chip">${esc(m.me?T.you:m.name)} <b class="num">${esc(m.chests)}</b></span>`).join('')}</div></div>`;
        }
        let squadMsg=null,codeCopied=false;
        async function squadJoin(){const i=$('#sqcode');const r=await api('squadJoin',i?i.value:'');squadMsg=r&&r.error?r.error:null;render(true)}
        async function squadCreate(){squadMsg=null;await api('squadCreate');render(true)}
        async function squadLeave(){if(!confirm(S.txt.squadLeaveConfirm))return;squadMsg=null;await api('squadLeave')}
        async function copyCode(){await api('copySquadCode');codeCopied=true;render(true);setTimeout(()=>{codeCopied=false;render(true)},2000)}
        function squadStatus(T,sq){
          if(sq.error)return `<span class="err">${esc(fmt(T.squadError,sq.error))}</span>`;
          let s=sq.lastSync?fmt(T.squadSynced,sq.lastSync):T.squadNever;
          if(sq.waiting)s+=' · '+fmt(T.squadSending,sq.waiting);
          return esc(s);
        }
        function squadPlayers(T,m){return m.players.map(p=>`<span class="${p.exact?'':'est'}" title="${p.exact?'':esc(T.squadEstimate)}">${p.exact?'':'≈'}${esc(p.me?T.you:p.name)} <b class="num">${esc(p.chests)}</b></span>`).join(' · ')}
        function squadView(T){
          const sq=S.sync||{};
          const relay=row(esc(T.squadServer),esc(T.squadServerHelp),`<div class="actions"><input type="text" id="sqserver" style="width:260px" value="${esc(sq.customServer?sq.server:'')}" placeholder="https://ntfy.sh"><button class="b" onclick="api('squadServer',$('#sqserver').value)">${esc(T.save)}</button></div>`);
          if(!sq.code){
            return `<div class="card"><p style="margin-top:0">${esc(T.squadIntro)}</p>
              ${row(esc(T.squadCreate),esc(T.squadCreateHelp),`<button class="b main" onclick="squadCreate()">${esc(T.squadCreate)}</button>`)}
              <div class="row"><div style="flex:1"><div class="t">${esc(T.squadJoin)}</div><div class="h">${esc(T.squadJoinHelp)}</div>
              <div class="actions" style="margin-top:6px"><input type="text" id="sqcode" maxlength="24" style="width:260px;font-family:Consolas,monospace;text-transform:uppercase" placeholder="XXXX-XXXX-XXXX-XXXX" onkeydown="if(event.key==='Enter')squadJoin()"><button class="b main" onclick="squadJoin()">${esc(T.squadJoin)}</button></div>
              ${squadMsg?`<div class="err" style="margin-top:6px">${esc(squadMsg)}</div>`:''}</div></div>
              ${relay}
              <p class="note" style="color:var(--cmuted);margin-bottom:0">${esc(T.squadPrivacy)}</p></div>`;
          }
          let h=`<div class="card"><div class="row"><div><div class="t">${esc(T.squadCode)}</div><div class="code">${esc(sq.code)}</div><div class="h">${esc(T.squadCodeHelp)}</div><div class="h">${squadStatus(T,sq)}</div></div>
            <div class="actions"><button class="b main" onclick="copyCode()">${esc(codeCopied?T.copied:T.copyCode)}</button><button class="b danger" onclick="squadLeave()">${esc(T.squadLeave)}</button></div></div></div>`;
          if(!sq.mates){h+=`<div class="card">${esc(T.squadWaiting)}</div>`}
          h+=`<section class="tiles"><div class="tile hero squadhero"><div class="l">${esc(T.squadHero)}</div><div class="v num">${esc(sq.total)}</div><div class="l">${esc(sq.together)} · ${esc(fmt(T.squadExact,sq.exactShare))}</div></div>
            <div class="tile"><div class="v num">${esc(sq.session)}</div><div class="l">${esc(T.squadSession)} · ${esc(sq.sessionMatches)} ${esc(T.matches)}</div></div>
            <div class="tile"><div class="v num">${esc(sq.last?sq.last.total:'—')}</div><div class="l">${esc(T.last)}${sq.last?'<br>'+esc(sq.last.when)+' · '+esc(sq.last.mode):''}</div></div>
            <div class="tile"><div class="v num">${esc(sq.pace)}</div><div class="l">${esc(T.squadPace)}</div></div></section>`;
          h+=`<section><h2 class="pirate">${esc(T.squadMembers)}</h2><div class="card"><table class="st"><tr><th>${esc(T.squadPlayer)}</th><th class="n">${esc(T.squadChests)}</th><th class="n">${esc(T.squadMatchesCol)}</th><th class="n">${esc(T.squadOwn)}</th><th>${esc(T.squadSeen)}</th></tr>
            ${sq.members.map(m=>`<tr><td>${esc(m.name)}${m.me?` <span class="who2">(${esc(T.you)})</span>`:''}</td><td class="n num"><b>${esc(m.chests)}</b></td><td class="n num">${m.matches}</td><td class="n num">${m.exact} / ${m.matches}</td><td class="who2">${esc(m.me?'':m.seen||'')}</td></tr>`).join('')}</table></div></section>`;
          h+=`<section><h2 class="pirate">${esc(T.squadRecent)}</h2><div class="card">${sq.recent.length?`<table class="st"><tr><th>${esc(T.squadWhen)}</th><th class="n">${esc(T.squadChests)}</th><th class="n">/min</th><th>${esc(T.squadMembers)}</th></tr>
            ${sq.recent.map(m=>`<tr><td class="who2" style="white-space:nowrap">${esc(m.when)}<br>${esc(m.mode)}${m.place?' · '+esc(m.place):''}</td><td class="n num"><b>${esc(m.total)}</b></td><td class="n num">${esc(m.pace||'—')}</td><td>${squadPlayers(T,m)}</td></tr>`).join('')}</table>
            ${sq.recent.some(m=>m.players.some(p=>!p.exact))?`<p class="note" style="color:var(--cmuted);margin-bottom:0">${esc(T.squadEstimate)}</p>`:''}`:esc(T.squadNone)}</div></section>`;
          h+=`<div class="card">${row(esc(T.squadHeadline),esc(T.squadHeadlineHelp),sw('sqh',sq.headline,'squadHeadline'))}${relay}</div>
            <p class="note">${esc(T.squadPrivacy)}</p>`;
          return h;
        }
        function clipsView(T){
          const c=S.clips;
          if(!c||!c.matches.length)return `<div class="card">${esc(T.clipsNoMatch)}</div>`;
          const m=c.selected;
          let h=`<div class="card">
            <div class="row"><div><div class="t">${esc(T.clipsMatch)}</div><div class="h">${esc(T.clipsIntro)}</div></div><div>${sel('clipMatch',m?m.id:c.match,c.matches)}</div></div>
            ${row(esc(T.clipsShow),esc(T.clipsShowHelp),sw('clipsShow',c.show,'showTimeline'))}
            <div class="row"><div><div class="t">${esc(T.clipsPlacement)}</div><div class="h">${esc(c.unlocked?T.clipsCalibrateHelp:c.calibrated?T.clipsCalibratedHelp:T.clipsCalibrateHelp)}</div></div><div class="actions">
              ${c.unlocked?`<button class="b main" onclick="api('lockTimeline')">${esc(T.clipsLock)}</button>`:`<button class="b main" onclick="api('calibrateTimeline')">${esc(T.clipsCalibrate)}</button>`}
              <button class="b" onclick="api('resetTimeline')">${esc(T.clipsReset)}</button>
            </div></div>
            <div class="row"><div><div class="t">${esc(T.clipsOffset)}</div><div class="h">${esc(T.clipsOffsetHelp)}</div></div><div class="actions"><input type="number" id="clioff" step="0.1" style="width:120px" value="${esc(m?m.offset:0)}"><button class="b" onclick="api('clipOffset',parseFloat($('#clioff').value||'0'))">${esc(T.save)}</button></div></div>
            ${!c.running?`<p class="note" style="color:var(--cmuted);margin:0 0 4px">${esc(T.clipsUnavailable)}</p>`:c.hotkey?`<p class="note" style="color:var(--cmuted);margin:0 0 4px">${esc(T.clipsHotkey)}</p>`:`<p class="note" style="color:var(--cmuted);margin:0 0 4px">${esc(T.clipsNoHotkey)}</p>`}
          </div>`;
          if(!m)return h+`<div class="card">${esc(T.clipsNoMatch)}</div>`;
          h+=`<section><h2 class="pirate">${esc(m.when)} · ${esc(m.mode)}</h2><div class="card">
            <div class="row" style="border-bottom:none;padding-top:0"><div class="who2">${esc(m.duration)} · ${esc(m.chests)} ${esc(T.clipsChests)}</div><div class="t num">${esc(fmt(T.clipsProgress,m.recorded,m.total))}</div></div>
            <table class="st"><tr><th class="n">#</th><th class="n">${esc(T.clipsTime)}</th><th>${esc(T.clipsKind)}</th><th>${esc(T.clipsBroken)}</th><th>${esc(T.clipsRecorded)}</th></tr>
            ${m.ticks.map(t=>`<tr class="${t.recorded?'done':''}"><td class="n num">${t.n}</td><td class="n num">${esc(t.time)}</td><td${t.items?` title="${esc(t.items)}"`:''}><span class="kdot ${t.kindClass}"></span>${esc(t.kind)}</td><td>${t.broken?'<span class="err">×</span>':''}</td><td><label class="ck"><input type="checkbox" ${t.recorded?'checked':''} onchange="setRecorded(${t.i},this.checked)" aria-label="${esc(T.clipsRecorded)}"></label></td></tr>`).join('')}</table>
          </div></section>
          <p class="note">${esc(T.clipsObs)}<br>${esc(T.clipsPremiere)}</p>`;
          return h;
        }
        async function setRecorded(i,on){await api('clipRecorded',{index:i,on:on,match:S.clips&&S.clips.match})}
        function overlay(T){
          const o=S.overlay;
          let h=`<div class="card">${row(esc(T.inGame),esc(T.inGameHelp),sw('ov',o.show,'showOverlay'))}
            ${row(esc(T.style),'',sel('overlayStyle',o.style,[['hud',T.hud],['classic',T.classic]]))}
            ${o.show?row(esc(T.size),'',sel('overlaySize',o.size,o.sizes.map(x=>[x,x+' %'])))+row(esc(T.opacity),'',sel('overlayOpacity',o.opacity,o.opacities.map(x=>[x,x+' %']))):''}
            ${S.sync&&S.sync.code&&S.sync.mates>0?row(esc(T.squadHeadline),esc(T.squadHeadlineHelp),sw('sqh2',S.sync.headline,'squadHeadline')):row(esc(T.squadToggle)+`<span class="badge" title="${esc(T.inaccurateWhy)}">${esc(T.inaccurate)}</span>`,esc(T.squadHelp)+'<br>'+esc(T.inaccurateWhy),sw('sq',o.squad,'showSquadTotal'))}</div>
            <section><h2 class="pirate">${esc(T.obs)}</h2><div class="card"><span class="path">${esc(S.paths.overlay)}</span><p class="note" style="color:var(--cmuted)">${esc(T.obsSteps)}</p>
            <div class="actions"><button class="b main" onclick="copyObs()">${esc(copied?T.copied:T.copy)}</button><button class="b" onclick="window.open('/overlay?t='+TOKEN,'_blank')">${esc(T.preview)}</button></div></div></section>`;
          return h;
        }
        function settings(T){
          const s=S.settings;
          let h=`<div class="card">${row(esc(T.language),'',sel('language',s.language,s.languages))}
            ${row(esc(T.times),esc(T.timesHelp),sel('timeZone',s.timeZone,[['local',fmt(T.timesLocal,s.localZone)],['utc',T.timesUtc]]))}
            ${row(esc(T.clock),'',sel('clockFormat',s.clockFormat,[['auto',fmt(T.clockAuto,s.windowsClock==='24'?T.h24:T.h12)],['12',T.clock12],['24',T.clock24]]))}
            ${S.profiles.length>1?row(esc(T.profile),'',sel('profile',S.profileKey,S.profiles.map(p=>[p.key,p.name+' ('+p.matches+' · '+p.chests+')']))):''}
            ${s.windowed?row(esc(T.tray),esc(T.trayHelp),sw('tr',s.minimizeToTray,'minimizeToTray')):''}
            ${s.canStartWithFortnite?row(esc(T.withFortnite),esc(T.withFortniteHelp),sw('wf',s.startWithFortnite,'startWithFortnite')):''}
            ${row(esc(T.updates),'',sel('updateMode',s.updateMode,[['prompt',T.upPrompt],['auto',T.upAuto],['off',T.upOff]]))}
            <div class="row"><div style="flex:1"><div class="t">${esc(T.demos)}</div>${s.demosExists?'':`<div class="h">${esc(T.demosMissing)}</div>`}<div class="actions" style="margin-top:6px"><input type="text" id="demos" value="${esc(s.demos)}"><button class="b" onclick="api('demosFolder',$('#demos').value)">${esc(T.save)}</button></div></div></div></div>`;
          return h;
        }
        // Chests added by hand (and the estimate from the Career matches): p = 's' in the settings, 'd' in the edit box.
        // The box starts empty each time: the number typed is added to what was already added, and each addition can be
        // undone with its cross (issue #27).
        function manualForm(T,p){
          const hist=S.manualHistory||[];
          return `<p class="note" style="color:var(--cmuted);margin-top:0">${esc(T.manualHelp)}</p>
            <div class="mtotal">${esc(fmt(T.manualTotal,S.manualText))}</div>
            <div class="actions"><input type="number" id="${p}manual" step="1" placeholder="0" aria-label="${esc(T.manual)}" onkeydown="if(event.key==='Enter')addManual('${p}')"><button class="b main" onclick="addManual('${p}')">${esc(T.addBtn)}</button></div>
            ${S.manualWeek?`<label class="mweek"><input type="checkbox" id="${p}week"><b>${esc(T.thisWeek)}</b><span>${esc(fmt(T.thisWeekHelp,S.manualWeek))}</span></label>`:''}
            ${hist.length?`<ul class="mhist">${hist.map(e=>`<li><b class="num">${esc(e.chests)}</b><span>${esc([e.what,e.when].filter(Boolean).join(' · '))}</span><button type="button" class="mx" title="${esc(T.removeEntry)}" aria-label="${esc(T.removeEntry)}" onclick="removeManual('${p}','${esc(e.id)}')">×</button></li>`).join('')}</ul>`:''}
            <div class="t" style="margin-top:16px;font-weight:600">${esc(T.estimate)}</div><p class="note" style="color:var(--cmuted)">${esc(T.estimateHelp)}</p>
            <div class="actions"><input type="number" id="${p}career" min="0" placeholder="${esc(T.career)}" aria-label="${esc(T.career)}"><button class="b" onclick="doEstimate('${p}')">${esc(T.compute)}</button></div>
            <div class="estimate" id="${p}est">${estimate&&estimate.p===p?estimateHtml(T,p):''}</div>`;
        }
        function estimateHtml(T,p){if(estimate.error)return esc(estimate.error);return esc(estimate.text)+`<div class="actions" style="margin-top:8px"><button class="b main" onclick="addEstimate('${p}')">${esc(fmt(T.add,estimate.chestsText))}</button></div>`}
        async function doEstimate(p){const r=await api('estimate',parseInt($('#'+p+'career').value||'0',10));estimate=Object.assign({p},r);const e=$('#'+p+'est');if(e)e.innerHTML=estimateHtml(S.txt,p)}
        async function addManual(p){const i=$('#'+p+'manual'),w=$('#'+p+'week'),n=parseInt(i&&i.value||'0',10);if(!n){if(i)i.focus();return}await api('manualAdd',{chests:n,thisWeek:!!(w&&w.checked)});redrawManual(p)}
        async function addEstimate(p){if(!estimate||estimate.error)return;await api('manualEstimate',{chests:estimate.chests,career:estimate.career});redrawManual(p)}
        async function removeManual(p,id){await api('manualRemove',id);redrawManual(p)}
        // After a change the box stays open, with the new total and history, ready for the next number.
        function redrawManual(p){estimate=null;if(p!=='d'){render(true);return}$('#dlgB').innerHTML=manualForm(S.txt,'d');const i=$('#dmanual');if(i)i.focus()}
        // The edit box of "chests in total" (home tab, and the report's pencil through a message).
        function openManual(){const T=S.txt,d=$('#dlg');estimate=null;$('#dlgT').textContent=T.editChests;$('#dlgB').innerHTML=manualForm(T,'d');$('#dlgX').setAttribute('aria-label',T.close);if(!d.open)d.showModal();const i=$('#dmanual');if(i){i.focus();i.select()}}
        $('#dlgX').onclick=()=>$('#dlg').close();
        $('#wmin').onclick=()=>winBtn('min');$('#wmax').onclick=()=>winBtn('max');$('#wclose').onclick=()=>winBtn('close');
        // A click on the dimmed backdrop closes the box, only when it starts there too: selecting the number with the mouse
        // and releasing the button outside the box must not close it.
        let dlgDownOut=false;
        function dlgOutside(e){const r=$('#dlg').getBoundingClientRect();return e.target.id==='dlg'&&(e.clientX<r.left||e.clientX>r.right||e.clientY<r.top||e.clientY>r.bottom)}
        $('#dlg').addEventListener('pointerdown',e=>{dlgDownOut=dlgOutside(e)});
        $('#dlg').addEventListener('click',e=>{if(dlgDownOut&&dlgOutside(e))$('#dlg').close();dlgDownOut=false});
        window.addEventListener('message',e=>{if(e.origin===location.origin&&e.data&&e.data.cc==='editChests'&&S)openManual()});
        async function copyObs(){await api('copyObsPath');copied=true;render(true);setTimeout(()=>{copied=false;render(true)},2000)}
        function help(T){
          return `<div class="card"><p style="margin-top:0">${esc(T.helpText)}</p><div class="actions"><button class="b" onclick="api('openDataFolder')">${esc(T.dataFolder)}</button>${S.paths.errorLog?`<button class="b" onclick="api('openErrorLog')">${esc(T.errorLog)}</button>`:''}<button class="b" onclick="api('openIssues')">${esc(T.issue)}</button><button class="b" onclick="api('openRepo')">${esc(T.project)}</button></div></div>
          ${S.canUninstall?`<section><h2 class="pirate">${esc(T.uninstall)}</h2><div class="card"><span class="path">${esc(S.paths.data)}</span>
          <div class="actions"><button class="b danger" onclick="uninstall(false)">${esc(T.uninstall)} · ${esc(T.keepData)}</button><button class="b danger" onclick="uninstall(true)">${esc(T.uninstall)} · ${esc(T.deleteData)}</button></div></div></section>`:''}`;
        }
        function closedView(){stopped=true;$('#app').innerHTML='<div class="card">'+esc(S.txt.closed)+'</div>';$('#foot').innerHTML='';appHtml=footHtml=null;$('#activityPane').classList.add('hidden');$('#reportPane').classList.add('hidden')}
        async function uninstall(all){if(!confirm(S.txt.uninstallConfirm))return;await api('uninstall',all);closedView()}
        async function quit(){if(!confirm(S.txt.quitConfirm))return;try{await api('quit')}catch(e){}closedView()}
        refresh(true);setInterval(()=>refresh(false),2000);
        </script></body></html>
        """;
}
