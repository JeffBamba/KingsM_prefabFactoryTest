# HUD 3.0 → prefab Unity → King's Merchant

**Guida operativa per Codex e per chi prepara gli ambienti.** La B17 è il primo caso di prova. Il risultato di questa fase è una location visuale riutilizzabile nella Factory. Il gioco principale resta separato fino alla prova e alla conferma del designer.

[Prova rapida](../B17.md) · [Prefab B17](../Assets/B17/Prefabs/B17_Taverna.prefab) · [Scena di collaudo](../Assets/Scenes/Test_field.unity) · [Indice delle sorgenti](../SourceArt/B17/README.md) · [B17 sul sito](https://kings-merchant-mvp5-workspace.ceruleandart.chatgpt.site/#luoghi/b17)

## 1. Identifica la consegna

| Oggetto | Riferimento B17 |
| --- | --- |
| Sito e revisione usata | King's Merchant — Slice MVP 5.0, versione 43, commit `2b2314402a27018688ef0245467326ba482095e3` |
| Location | **B17, Sala della Taverna**. La facciata B05 e il retro B18 hanno flussi distinti |
| Factory | `JeffBamba/KingsM_prefabFactoryTest`, branch `codex/b17-taverna` |
| Unity | 6000.6.3f1, URP 17.6.0. Test_field usa Input System 1.20.0 e uGUI 2.6.0 |
| Consegna visuale | [Assets/B17](../Assets/B17), pacchetto `com.kingsmerchant.location.b17` versione 0.2.0, assembly `Kings.B17` |
| Prova locale | [Assets/FactoryTests/B17](../Assets/FactoryTests/B17) e Test_field. Eventi e dati fittizi valgono solo per la prova |
| Destinazione futura | `JeffBamba/kingsmarchant`, progetto Unity sotto `KingsMarchant/`. La sezione 9 descrive un lavoro successivo |

Per ogni nuova location crea una scheda con ID, nome, pagina approvata, revisione del sito, Master, area giocabile, scala, camera, occlusioni, personaggi, azioni, condizioni di ingresso e uscita, dipendenze della scena e referente della prova. Registra separatamente cosa è stato controllato con script, cosa si è visto in Play e cosa è stato approvato. Un’immagine del sito approvata non implica che il relativo prefab sia già stato provato.

## 2. Prendi le sorgenti dalla scheda unificata

1. Apri **Luoghi del Gioco** in HUD 3.0, seleziona l’ID e leggi stato, commenti e revisione pubblicata. Annota anche la revisione del codice associato. Per la riproduzione della B17 usa la v43. Per una nuova modifica verifica prima se esiste un aggiornamento approvato.
2. Confronta [Blockout](https://kings-merchant-mvp5-workspace.ceruleandart.chatgpt.site/#luoghi/b17/1), [Paintover](https://kings-merchant-mvp5-workspace.ceruleandart.chatgpt.site/#luoghi/b17/2), [Livelli](https://kings-merchant-mvp5-workspace.ceruleandart.chatgpt.site/#luoghi/b17/3), [Animazioni](https://kings-merchant-mvp5-workspace.ceruleandart.chatgpt.site/#luoghi/b17/4), [Luci](https://kings-merchant-mvp5-workspace.ceruleandart.chatgpt.site/#luoghi/b17/5), [Unity](https://kings-merchant-mvp5-workspace.ceruleandart.chatgpt.site/#luoghi/b17/6) e [Play](https://kings-merchant-mvp5-workspace.ceruleandart.chatgpt.site/#luoghi/b17/7). Sulla B17 il gesto di riferimento è la consegna della pergamena visibile in Play. Una precedente descrizione del boccale è superata.
3. Tramite l’accesso autorizzato al sito leggi la revisione pubblicata e le sole risorse della location. Mantieni intatti commenti, approvazioni e pubblicazione. Conserva gli originali in `SourceArt/<ID>/` mantenendo i percorsi relativi alla cartella degli asset del sito. Confronta dimensioni effettive e identificativi Git dei file con quelli della revisione. Evita credenziali, indirizzi firmati e dati di altre schermate.
4. Se l’ambiente di Codex vede solo GitHub, la Factory contiene già gli originali B17 e i dati pronti per Unity. Puoi provare o integrare il prefab da Git. Per cambiare il rig di origine serve anche l’accesso ai moduli della revisione del sito. Una modifica pubblicata sul sito non cambia da sola un prefab in uso.
5. Mantieni un solo riferimento di composizione. Per B17 è [uhd/b17.avif](../SourceArt/B17/uhd/b17.avif), 3840 × 2160. La copia PNG di confronto è [Master.png](../Assets/FactoryTests/B17/Art/Master.png). Prima di aggiornare gli asset confronta i pixel RGB decodificati. Due PNG con compressioni diverse possono avere hash diversi e pixel identici.

### Mappa delle sorgenti B17

I percorsi della seconda colonna sono relativi a [SourceArt/B17](../SourceArt/B17).

| Lavoro | Sorgente | Risultato |
| --- | --- | --- |
| Camera e volumi | `guida/taverna/4k/B17.blend`, `mesh.json` nella stessa cartella | `Data/Proiezione.bytes` |
| Parti nascoste | `guida/taverna/4k/vuoto.avif`, `retro.webp`, `uv.png` | `Art/Sala.png` |
| Arredi, cast e quinte | `arredi.avif`, `scena.avif`, Master, `4k/sala/0.png`…`7.png` e `guida/taverna/pose/` | `Art/Atlante0.png` e `Data/Movimenti.bytes` |
| Controllo di scala | `b17-cast/` e `guida/taverna/pose/A2_0.png` | Confronta le proporzioni con A2, mantenendo appoggi e profondità |
| Immagine di confronto e interfaccia di prova | Master, maschere del rig nel sito | `FactoryTests/B17/Art/Master.png` e `MascheraHUD.png` |

La cartella 4K contiene il modello con le tre texture incorporate. Le versioni storiche nella cartella superiore servono da confronto. Mantieni Blender e le immagini originali fuori da `Assets` per evitare importazioni doppie.

## 3. Prepara la scena visiva

### Camera e architettura

Apri il modello 4K, conserva camera, ingombri, inquadratura e punti di fuga. A camera centrale sovrapponi la proiezione alla sala vuota. Controlla le travi, la finestra, gli spigoli del camino, il bordo del bancone e il gancio del lampadario. Un errore uniforme su tutto il quadro suggerisce un problema di camera. Un errore locale richiede un controllo del volume o della maschera interessata.

Il proiettore è fisso. Il punto di osservazione si muove lungo X. La B17 usa una focale di `870 × 3840 / 1182` pixel, un’altezza di `1050 / 870` metri e un campo verticale di circa 41,825°. Il convertitore passa dagli assi Blender `(x, profondità, quota)` agli assi Unity `(x, quota corretta, profondità)` e incorpora lo scarto verticale del quadro. Non correggere una seconda volta la camera. Il prefab va mantenuto a scala unitaria.

Il modello di riferimento contiene 552 quadrilateri. Il convertitore separa camino, lampadario e bancone dalla parte fissa. I 368 quadrilateri restanti ricevono la proiezione Unlit. Le sagome in primo piano sono distribuite su cinque porzioni con profondità ai due estremi. Dietro di esse la maschera `uv.png` seleziona i pixel ricostruiti di `retro.webp`. L’obiettivo è evitare duplicazioni e buchi quando cambia il punto di osservazione.

### Livelli, personaggi ed effetti

- Fissa l’origine dei ritagli in pixel del Master, partendo dall’angolo in alto a sinistra. Ritaglia i margini trasparenti conservando gli offset. Verifica il punto di appoggio dei piedi, del boccale e dei polsi prima di animare.
- Mantieni separati ambiente, arredi, figure, parti mobili, effetti, quinte e UI. La cameriera passa davanti al banco e dietro alle sedie vicine. Il tavolo copre le gambe del mercante quando è seduto. Il ritratto di Tessa è un elemento del Canvas di prova.
- Usa il movimento del puntatore fino a ±4,5 cm e l’oscillazione di ±1,65 cm. Controlla il centro e i due limiti di ±6,15 cm in modalità Modifica. Evita zoom correttivi e stiramenti su schermi ultrawide.
- I bagliori di B17 usano composizione Screen. Fuoco, scintille e lampade seguono sorgenti con fasi diverse. Il fumo rimane presso il camino. Con **L** si spengono i contributi animati. La luce già dipinta resta nel fondale.
- Controlla il risultato con post-processing disattivato. In Unity preserva dimensione massima 4096, scala NPOT disattivata, nessuna compressione e nessun mipmap per queste tavole. Colore sRGB per la pittura, canali lineari per la maschera. Mantieni l’alpha dell’atlante.

### Tempi da verificare

| Tempo della sequenza al banco | Verifica visiva |
| --- | --- |
| 1,51–2,55 s | Tessa apre il foglio |
| 3,40–4,80 s | Il braccio avanza sopra il banco |
| 5,08–5,45 s | Il punto di presa passa ad A2. A 5,30 s entrambe le mani toccano la pergamena |
| 6,44–7,26 s | A2 legge il foglio |
| 8,00–8,70 s | Il foglio viene riposto e sparisce |
| 10,00 s | Fine dell’azione, ritorno all’idle senza nuova consegna |

Questi tempi decorrono dall’arrivo al banco. Se A2 è seduto, il rientro precede la sequenza. Non riutilizzare i valori di camera, tempi o indici di B17 per una nuova location senza misurarli.

## 4. Riproduci la conversione della B17

Questa sezione serve a chi cambia l’arte o il rig. Per aprire la demo bastano i file già nel branch. Esegui i comandi dalla radice della Factory.

Il [convertitore](../Tools/B17/export.cjs) usa gli originali sotto `SourceArt/B17` e cinque moduli della copia autorizzata del sito. Usa Node 24, `sharp` 0.35.6 e `@napi-rs/canvas` 0.1.100. Il percorso dell’ultimo comando deve indicare la cartella che contiene `app/` nella revisione v43. Codex può usare una copia temporanea letta direttamente dal sito.

```sh
npm install --prefix Tools/B17 --no-package-lock
node Tools/B17/export.cjs "<checkout-del-sito>" --verify
```

L’esportatore controlla gli hash di `tavern-lab.jsx`, `b17-play.js`, `b17-guests.js`, `b17-hearth.js` e `b17-exchange.js` prima di eseguirne le funzioni di disegno. Se un hash cambia, esamina la differenza nella nuova revisione e adatta i ritagli e il lettore. Aggiorna gli hash solo dopo aver verificato il codice. Il comando produce una nuova cartella in `Temp/B17-…` e confronta i sei risultati con il progetto. Non sovrascrive i file di lavoro.

Il campionamento a camera centrale e a +5 cm recupera le profondità. Ogni parte conserva rettangolo di atlante, trasformazione affine, alpha, tipo di composizione e profondità ai due estremi. L’atlante ha 168 regioni e misura 4088 × 2980. I dati contengono 301 campioni inclusi gli estremi, a 30 Hz, con 97 tracce. Il runtime interpola i movimenti e commuta le pose discrete senza fondere due ritagli differenti.

La verifica a parità di versione deve stampare sei righe **OK**. Per un aggiornamento intenzionale esamina ogni **DIFF**, confronta le immagini e le pose, poi sostituisci solo i file generati approvati nei rispettivi percorsi, mantenendo i `.meta`. La cartella temporanea contiene anche `groups.json`, `tiles.json` e `frames.json` per la diagnosi. Non inserirla nel progetto.

Per un’altra location crea un convertitore dedicato quando cambiano maschere, gesti o profondità. Riusa la struttura della verifica e del pacchetto. Il convertitore B17 è specifico della Taverna.

## 5. Costruisci il prefab e la scena di prova

1. Crea una cartella per la location sotto `Assets/<ID>/`. Prepara `Art`, `Data`, `Prefabs`, `Runtime`, `Shaders` e un manifest di pacchetto. Per l’esempio vedi [package.json](../Assets/B17/package.json) e [Kings.B17.asmdef](../Assets/B17/Runtime/Kings.B17.asmdef). Usa nomi distinti per location diverse. Mantieni i GUID dei file spostati e genera nuovi GUID per i nuovi asset.
2. Crea una radice a posizione zero, rotazione identità e scala uno. Sotto la radice separa **Sala**, **Arredi**, **Personaggi** ed **Effetti**. Crea gruppi stabili per i soggetti che il gioco deve poter mostrare o nascondere.
3. Sul componente di presentazione assegna direttamente shader, texture, geometria e dati di movimento. Evita ricerche globali per nome. La B17 serializza 97 riferimenti di gruppo in ordine di disegno. Più parti dello stesso corpo condividono il gruppo. Se cambi l’ordine, aggiorna insieme dati, riferimenti, codice e test.
4. Salva la radice come prefab regolare. In `Test_field` mantieni una sola istanza collegata. Posa la camera della scena e crea un oggetto esterno con il controller di prova. Assegna nel controller l’istanza, la camera, la texture del Master, la maschera HUD e lo shader dell’interfaccia. Non applicare al prefab le modifiche della simulazione.
5. Verifica le dipendenze in Unity. La B17 deve poter essere distribuita con la sola cartella `Assets/B17`. Camera, AudioListener, input, Canvas, testi, fiducia e cronologia della prova restano fuori. Non serve Blender sul computer che esegue il gioco.

| File | Responsabilità |
| --- | --- |
| [B17Location.cs](../Assets/B17/Runtime/B17Location.cs) | Punto di ingresso. Cast, parallasse, luci, anteprima e sincronizzazione della vista |
| [B17Playback.cs](../Assets/B17/Runtime/B17Playback.cs) | Stato visivo, tempi indipendenti, comandi e segnali di animazione |
| [B17Walk.cs](../Assets/B17/Runtime/B17Walk.cs) | Traiettoria di A2, appoggi dei piedi, orientamento, scala e abbassamento del bacino |
| [B17Merchant.cs](../Assets/B17/Runtime/B17Merchant.cs) | Articolazioni, stivali, ombre di contatto, seduta e separazione dei piani del tavolo |
| [B17Motion.cs](../Assets/B17/Runtime/B17Motion.cs) | Lettura e interpolazione dei campioni |
| [B17Stage.cs](../Assets/B17/Runtime/B17Stage.cs) | Volumi, piani, maschere, ordine e materiali temporanei. Li rilascia quando la location viene disattivata |
| [B17Director.cs](../Assets/FactoryTests/B17/B17Director.cs) | Collega soltanto Test_field a mouse, tasti, tocco e camera |
| [B17Hud.cs](../Assets/FactoryTests/B17/B17Hud.cs) e [TavernSession.cs](../Assets/FactoryTests/B17/TavernSession.cs) | Canvas e stato fittizio della prova. Da escludere dalla consegna al gioco |

Gli oggetti che vedi comparire sotto i gruppi durante l’anteprima sono temporanei. Per correggere una posa modifica il dato sorgente o il campionamento. Non salvare quei figli come ulteriori oggetti del prefab.

## 6. Distingui idle, azioni e regole del gioco

Il tempo ambientale si ripete ogni dieci secondi. Anima gli avventori, il menestrello, il gatto, la cameriera, il lampadario e il focolare. Il tempo del banco è indipendente. Quando manca un comando, le tracce 59–69 usano solo la porzione iniziale del rig e la traccia 63 è nascosta. La pergamena può comparire durante una richiesta esplicita o un’anteprima.

| Richiesta del chiamante | Comportamento della location |
| --- | --- |
| `view.Playback.Sit()` | A2 si volta, cammina fino al tavolo e si siede. Ripetere il comando conserva il progresso |
| `view.Playback.Stand()` | A2 si alza e torna a piedi al banco. Interrompe anche una consegna in corso o in attesa |
| `view.Playback.TryPlayLetter()` | Avvia una sola sequenza. Se il mercante è seduto prenota prima il rientro. Restituisce `false` se la richiesta è già attiva o in coda |
| `view.Playback.RestorePose(seated)` | Applica subito la posa della partita e annulla eventuali azioni. Nessuna notifica e nessuna nuova consegna |
| `view.Playback.InTransit` | Vero durante rotazione, passi, seduta e alzata. La prova nasconde dialogo e relative aree di clic per tutto il tragitto |
| `view.Playback.IsSeated` | Vero quando A2 ha completato la seduta. `SeatProgress` misura l’intera transizione da 0 al banco a 1 al tavolo |
| `view.Playback.Paused = true` | Blocca i tempi della sala e dell’azione. Il chiamante decide quando riprendere |
| `view.Playback.Cue` | Evento con valori `Seated`, `AtCounter`, `LetterContact` e `LetterFinished`. Il contatto scatta al superamento di 5,3 s |
| `view.SetLook(x)` | Imposta lo spostamento orizzontale normalizzato fra −1 e +1. Il chiamante legge il dispositivo e tiene conto delle bande dello schermo |
| `view.Cast` | Maschera di visibilità per Merchant, Tessa, Guest1–4, Minstrel, Cat e Waitress. Il gioco associa gli ID reali ai posti visivi |
| `view.Parallax`, `view.Lights`, `view.Smoke`, `view.Brightness` | Controlli di resa. Per una verifica neutra disattiva il parallasse e chiama `CenterView()` |

### Movimento di A2 nella Factory

La camminata è una lavorazione della Factory a partire dai ritagli del Master. Il sito v43 resta il riferimento per lo scambio al bancone. La conversione degli asset conserva le 97 tracce. Il prefab costruisce il movimento tra i due posti in fase di esecuzione.

| Comando da fermo | Fase | Tempo dal comando | Risultato |
| --- | --- | --- | --- |
| Siedi | `WalkingToTable` | 0–5,3 s | A2 si stacca dal banco, percorre il corridoio in undici passi e si gira |
| Siedi | `SittingDown` | 5,3–6 s | Flette le gambe, abbassa il bacino e appoggia la mano al tavolo. Emette `Seated` |
| Alzati | `StandingUp` | 0–0,7 s | Si inclina, si solleva e libera il posto |
| Alzati | `WalkingToCounter` | 0,7–6 s | Torna al bancone e riprende la posa originale. Emette `AtCounter` |

- Usa i segnali oppure leggi lo stato. I tempi indicati valgono a percorso completo. Un comando opposto inverte il tragitto dal punto raggiunto. Pausa e ripresa conservano il passo. `RestorePose` serve per ingresso o caricamento, perché applica direttamente la destinazione.
- `TryPlayLetter()` durante uno spostamento prenota un solo scambio. Al rientro riparte l’orologio della pergamena. Il contatto avviene **5,3 secondi dopo l’arrivo al banco**. `Stand()` o `Sit()` espliciti cancellano la richiesta in attesa.
- In `B17Walk` misura gli appoggi nel quadro originale a 3840 × 2160. La curva del pavimento guida altezza, profondità e scala. Tieni fermo il piede di sostegno mentre l’altro si solleva. In `B17Merchant` il ginocchio deriva da bacino e caviglia. La borsa rimane sullo stesso fianco durante la rotazione.
- Se aggiorni l’atlante, controlla il corpo di A2 sulla traccia 61, la testa sulla 62 e il braccio sulle tracce 67–69. Rimisura i profili degli stivali e le articolazioni se cambia la sagoma. La traccia 82 contiene tavolo e sgabelli. Il taglio lungo il bordo posteriore mette gli sgabelli lontani dietro la figura e il tavolo davanti. La traccia 83 fornisce la sfumatura per le ombre dei piedi. Prova la visuale centrale ed entrambi gli estremi del parallasse.
- Per ispezionare un passo nell’Editor usa le anteprime **To Table** e **To Counter**. Scorri da 0 a 6 s. L’anteprima non modifica lo stato della partita.

**Posti disponibili.** Ci sono quattro avventori dipinti e un posto per A2. Selezionare un altro interlocutore nella HUD cambia il colloquio. Per aggiungere altri posti definisci con il designer un punto di arrivo, un percorso, una posa e le occlusioni per ciascuno.

## 7. Collauda in Factory

### Controlli ripetibili fuori dall’Editor

Con Python 3 e PyYAML verifica file, riferimenti, separazione, campioni e geometria. Con .NET SDK 8 puoi eseguire le prove della logica senza Unity.

```sh
python Tools/B17/verify.py
dotnet run --project Tools/B17/Checks/B17Checks.csproj
```

Le prove simulano 24, 30, 60 e 144 fps. Verificano continuità del percorso, appoggi, direzione, ordine dei segnali, comandi duplicati, pausa, inversione, coda della pergamena, salto di più fotogrammi e caricamento di una posa. Il progetto di test usa gli stessi file C# del prefab e della sessione di prova. Non serve installare questi strumenti per premere Play.

### Controlli in Unity

Apri Test_field. Esegui **Kings → Factory → Verifica B17** in modalità Modifica e di nuovo dopo il primo fotogramma in Play. Il [controllo dell’Editor](../Assets/FactoryTests/B17/Editor/B17Validation.cs) esamina prefab, dipendenze, shader, collegamento e riferimenti importati. Completa la [prova manuale](../B17.md).

| Prova | Risultato da ottenere |
| --- | --- |
| I e almeno due cicli completi | Ambiente animato, nessuna pergamena automatica, nessuna UI sovrapposta |
| T ripetuto a metà azione | Una sola consegna. Movimento di cameriera, gatto e luci continuo |
| Clic sul tavolo, poi Alzati | A2 percorre tutta la sala, si siede e apre il dialogo. Alzati chiude il dialogo e riporta A2 al banco. Una sola sagoma visibile |
| E, 3 a metà cammino, E, T | Cambio di direzione dalla posizione raggiunta e rientro prima dello scambio |
| G e Spazio | Presa leggibile al centro. La ripresa non ripete il contatto |
| R, boccale, prima scelta, rilettura | Il test assegna due punti di Fiducia una sola volta. La sola animazione non assegna punti |
| Master, confronto, HUD, pausa | Nessuna deriva della HUD e nessun salto al ritorno dalla pausa |
| 1920 × 1080, 3840 × 2160 e ultrawide | Rapporto 16:9 preservato, clic allineati e bande esterne corrette nella scena di prova |
| Disattivazione e riattivazione della location | Nessun doppio gruppo di renderer. Riapertura coerente dopo aver riassegnato lo stato |
| Profiler sul PC di destinazione | Misura caricamento, memoria texture, chiamate di disegno e allocazioni a regime. Registra i risultati prima di scalare ad altre location |

Se vedi una schermata nera controlla Console, collegamento alla camera e riferimenti del componente. Se i materiali sono rosa controlla pipeline URP e shader. Se la figura scivola rispetto al banco controlla focale, scala e profondità. Se il gesto riparte dopo ogni risposta, verifica che il chiamante non ricrei la location durante il refresh.

## 8. Consegna al designer

Registra commit della Factory, versione del sito, controlli superati, limiti osservati e verifiche ancora da fare. Invita il designer ad aggiornare il branch della Factory e provare Test_field. Conserva il commit provato. Prima della sua conferma fermati qui per B17. Non cambiare il progetto principale né i suoi manifest.

## 9. Integrazione futura in King's Merchant, dopo approvazione

Questa sezione è una procedura per il prossimo incarico. Il pacchetto è predisposto nella Factory. Il progetto di gioco non lo ha ancora installato.

### 9.1 Collega la versione provata

1. Leggi le istruzioni della repo del gioco e verifica il suo stato corrente. Crea un branch di lavoro dedicato all’integrazione. Mantieni la vecchia rappresentazione raggiungibile durante la prova.
2. Nel commit approvato della Factory verifica `Assets/B17/package.json` e l’assembly `Kings.B17`. Usa il **commit completo di 40 caratteri**. Ottienilo con `git rev-parse HEAD` sul checkout provato. Non usare l’ultimo commit del branch se nel frattempo è cambiato.
3. Unity Package Manager può installare il pacchetto dalla sottocartella Git privata. Usa l’accesso Git già autorizzato sulla macchina di sviluppo, senza inserire credenziali nell’URL. Esempio di indirizzo da completare con il commit reale secondo la [sintassi di Unity 6.6](https://docs.unity3d.com/6000.6/Documentation/Manual/upm-git.html).

```text
https://github.com/JeffBamba/KingsM_prefabFactoryTest.git?path=/Assets/B17#<SHA_COMPLETO_APPROVATO>
```

4. Nel progetto `KingsMarchant/` verifica `Packages/manifest.json` e `Packages/packages-lock.json`. Controlla che il pacchetto sia risolto al commit approvato e che il prefab sia disponibile sotto `Packages/com.kingsmerchant.location.b17/Prefabs/B17_Taverna.prefab`. Verifica che il gioco e gli altri sviluppatori possano risolvere la dipendenza da un checkout pulito.
5. Collega il prefab con una reference serializzata in un catalogo di location del progetto ospite o in un adattatore già caricato. Se la presentazione del gioco usa un assembly esplicito, aggiungi il riferimento a `Kings.B17`. Evita `AssetDatabase` nel player, la ricerca per stringa nella scena e una seconda copia manuale delle texture.

### 9.2 Trova il punto corretto nella navigazione

La mappa seguente riflette la revisione del gioco `50d2789ca612a20f7136a5743616040858612b27`. Verifica i nomi nel branch effettivo prima di intervenire.

| File sotto `KingsMarchant/Assets/` | Operazione |
| --- | --- |
| `Presentation/GameApp.Preparation.cs` | Distingui `BuildTavernFacade()` da `BuildTavern()`. Mantieni l’accesso, gli orari, il tutorial e i passaggi a Gazzettino e retro. Monta B17 soltanto quando la sala interna è effettivamente visibile |
| `Presentation/GameApp.cs` | `ClearScreen()` elimina la radice della UI. Mantieni la location sotto un contenitore persistente esterno a `_screen` e `_screenRoot`. Verifica anche il refresh quando cambiano le presenze |
| `Domain/Intel/TavernHall.cs` e classi collegate | Leggi `PresentIds`, `Seated`, fiducia e risposte dal dominio. Non replicare la simulazione della Factory |
| `Presentation/Hud3View.cs` e `GameApp.Preparation.cs` | Mantieni nel gioco HUD, ritratto, testo, scelte, tooltip, orologio e input. Rendi trasparente la parte del vecchio pannello che coprirebbe il mondo 3D |

**Ciclo di vita.** All’ingresso istanzia una sola volta. Configura la camera, la visibilità e la posa iniziale. Dopo una risposta aggiorna i dati della UI e invia soltanto l’eventuale nuovo comando visivo. Se si apre un pannello temporaneo decidi esplicitamente se congelare la sala. All’uscita rimuovi i callback e rilascia l’istanza e la camera dedicata, oppure disattiva il contenitore. Rientrando, applica nuovamente lo stato corrente senza ripetere una ricompensa o una consegna.

### 9.3 Esempio di adattatore del gioco

Questo frammento mostra il lato presentazione. Il chiamante fornisce un prefab tipizzato, un contenitore a scala uno e una camera prospettica dedicata dietro alla UI. I nomi dei metodi dell’adattatore sono proposte. Non sono oggi metodi della repo principale.

```csharp
using Kings.B17;
using UnityEngine;

[DefaultExecutionOrder(100)]
public sealed class TavernVisualHost : MonoBehaviour
{
    [SerializeField] B17Location prefab;
    [SerializeField] Transform worldRoot;
    [SerializeField] Camera sceneCamera;
    B17Location view;

    public void Enter(bool alreadySeated, B17Cast cast)
    {
        if (view) return;
        view = Instantiate(prefab, worldRoot, false);
        view.Cast = cast;
        view.Playback.RestorePose(alreadySeated);
        view.Playback.Cue += OnCue;
        sceneCamera.orthographic = false;
        sceneCamera.fieldOfView = B17Location.VerticalFov;
        sceneCamera.aspect = B17Location.Aspect;
        sceneCamera.enabled = true;
    }

    public void OnSeatAccepted(bool seated)
    {
        if (!view) return;
        if (seated) view.Playback.Sit();
        else view.Playback.Stand();
    }

    public bool OnLetterAccepted()
    {
        if (!view) return false;
        const B17Cast pair = B17Cast.Merchant | B17Cast.Tessa;
        return (view.Cast & pair) == pair && view.Playback.TryPlayLetter();
    }

    public void Look(float normalizedX)
    {
        if (view) view.SetLook(normalizedX);
    }

    // Eseguire dopo il LateUpdate della location.
    void LateUpdate()
    {
        if (!view) return;
        sceneCamera.rect = B17Location.Viewport(Screen.width, Screen.height);
        view.PoseCamera(sceneCamera);
    }

    void OnCue(B17Cue cue)
    {
        if (cue == B17Cue.LetterContact)
        {
            // Solo sincronizzazione visiva del pannello già autorizzato dal dominio.
        }
    }

    public void Exit()
    {
        if (!view) return;
        view.Playback.Cue -= OnCue;
        view.gameObject.SetActive(false);
        Destroy(view.gameObject);
        view = null;
        sceneCamera.enabled = false;
    }

    void OnDisable() => Exit();
}
```

Configura l’ordine di esecuzione dell’adattatore dopo `B17Location`, come fa il controller di Test_field. Verifica maschera di rendering, bande esterne, precedenza della UI, controlli della mappa, AudioListener unico e ripristino dell’inquadratura all’uscita. Il prefab non cerca `Camera.main` e non legge mouse o tastiera.

### 9.4 Collega azioni e testi reali

- Il pulsante **Siedi** chiama prima `_run.TrySitAtTavern(id)`. Solo se l’azione riesce comunica la seduta alla vista. Per **Alzati** usa `_run.TryStandFromTavern()` con la stessa regola. Se il gioco rifiuta l’azione, mostra il messaggio esistente e conserva la posa.
- Durante la transizione tieni nascosti il dialogo e le sue aree di clic. Dopo `Seated` mostra la conversazione richiesta solo se il relativo interlocutore è ancora attivo. Un aggiornamento della HUD deve conservare l’istanza e il tempo del passo.
- In `BuildTavernChoices` mantieni disponibilità e costi delle scelte. Usa l’esito di `ChooseTavernCommitment(choiceId)`. Avvia la pergamena solo quando una scelta reale identifica espressamente la consegna. La prima risposta di Tessa è una scorciatoia della demo. Non associare il gesto all’indice del pulsante, al testo tradotto o a ogni risposta positiva.
- Se il design non ha ancora assegnato un evento reale allo scambio, lascia l’azione disponibile ma inattiva nel gioco. Se Tessa o A2 sono assenti, non mostrare l’azione. La disponibilità dei comandi e l’assegnazione dei posti dipendono dalla partita.
- Mantieni salvataggio, costi, diario, reputazione e Fiducia nel dominio. Un segnale di animazione può allineare una rivelazione visiva. Non assegnare oggetti o Fiducia dal segnale. Quando ricarichi una partita ripristina la posa da `hall.Seated` senza eseguire una nuova scelta.
- Lascia testi, ritratto, voce e macchina da scrivere nel gioco. Leggi la battuta da `hall.LastReplyFor(...)` o dal ramo speciale già presente e conserva `BindEncounterSpeech`. Non copiare le stringhe della prova nella partita.

### 9.5 Collaudo e ritorno alla versione precedente

Prova accesso a locale chiuso, primo ingresso, uscita e rientro, tutorial, contatti presenti e assenti, risposte non accessibili, seduta, cambio interlocutore, Gazzettino, cambio orario e caricamento durante un colloquio. Verifica che l’istanza sopravviva ai refresh e che un’azione interrotta non duplici gli effetti. Dopo più ingressi controlla numero di camere, gruppi renderizzati, listener e memoria. Esegui i test del progetto ospite e una build di prova secondo le istruzioni di quel repository.

Se la prova fallisce, ripristina la rappresentazione precedente nel branch d’integrazione e riporta manifest e lock alla revisione già verificata. Non modificare la cronologia della Factory né i salvataggi del giocatore.

## 10. Scheda da allegare alla prossima location

| Campo | Valore da registrare |
| --- | --- |
| ID, ambiente, varianti | Location interna o esterna, stati e transizioni consentite |
| Origine | Pagina, revisione, Master, dimensioni, stato di approvazione e differenze rispetto alla versione precedente |
| Deliverable | Percorso prefab, assembly, ID e versione pacchetto, hash completo del commit provato |
| Vista | Camera, scala, maschere, occlusori, profondità e limiti del movimento |
| Idle | Elenco delle animazioni spontanee, tempi e soggetti disattivabili |
| Comandi | Chiamante, condizioni, segnale, interrompibilità e comportamento al ricaricamento |
| Confine con il gioco | Dati letti dal dominio, UI e testi esclusi, gestione della camera e della visibilità |
| Verifiche | Conversione, controlli del codice, Editor, Play, build, misure e difetti ancora aperti |
| Decisione | Esito della prova del designer, commit autorizzato per il passaggio al gioco, eventuale ripristino |
