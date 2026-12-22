# Changelog - Quantum RedCompShifht

## v0.1.0

- Creato il progetto di port con Xbox XBE Recomp (TGP482) per Quantum Redshift (XDK 4721).
- Ricompilazione del gioco funzionante (33 file) e avvio del runtime con Direct3D 12 e XAudio2.
- Aggiunto il launcher `Quantum RedCompShifht.exe`: scelta ISO/cartella, avvio e ricompilazione del gioco, scorciatoia sul Desktop, impostazioni grafiche, cartella salvataggi, lingua del gioco e del launcher (it/en/fr/de/es), controllo aggiornamenti da GitHub.
- Aggiunte al runtime: cartella salvataggi personalizzata e avvio automatico del gioco a fine compilazione.
- Aggiunta la mappatura DSOUND e D3D8 per XDK 4721 e alcuni hook; il gioco supera il caricamento e arriva in gara.
- Preparato il pacchetto `dist/`.
- Launcher: opzione per usare ISO/cartella dove si trova (default, nessuna copia) o copiarla in `assets/` (circa 4 GB). La sorgente "dove si trova" viene passata al runtime con `assets_dir` in `settings.toml`: nessuna giunzione e nessuna copia in `assets/`.
- "Ricompila codice gioco" ora esegue solo la compilazione (`QR_BUILD_ONLY=1`), senza avviare il gioco.
- Icona del launcher, dell'eseguibile `Quantum RedCompShifht.exe` e del collegamento Desktop da `assets/icon.ico`.
- Aggiunto il supporto tastiera (porta controller 1): frecce o WASD per sterzo, accelera e frena; Invio = A (conferma); Spazio = X; Shift sinistro = Y; Ctrl sinistro = grilletto destro; Q/E = nero/bianco; P = Start; Esc/Backspace = Back.
- Collegamento sul Desktop: si chiama "Quantum Redshift", avvia direttamente il gioco e non il launcher.
- "Avvia gioco" e creazione del collegamento sono disabilitati finché il codice del gioco non è compilato.
- Casella "Texture HD (in development)" disabilitata; messaggio "Impostazioni salvate" senza il nome del file.
- Contatore FPS e ms in gioco (tab Gioco del launcher e casella dentro l'overlay impostazioni): si mostra da solo in alto a sinistra e si accende/spegne con la sua casella, senza aprire l'overlay.
- Overlay impostazioni in gioco, separato dal contatore: si apre e si chiude solo con il tasto tastiera (default F4) e la combinazione di tasti controller (default L3 + R3), configurabili nel tab Gioco. Mostra le impostazioni grafiche attuabili in gioco (VSync, HDR, limite FPS, risoluzione interna, filtro anisotropico, renderer, modalità schermo, risoluzione), salvate subito in settings.toml.
