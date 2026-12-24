# HUD 3.0 → prefab Unity → King's Merchant

**Procedura di riferimento per Codex.** Il designer ha provato la B17 prima in Factory e poi in gioco sulla versione 1.462. Il percorso funzionale è confermato. I risultati prestazionali sul PC di destinazione vanno registrati a parte. Ogni nuova location ha una propria prova e una propria decisione di integrazione.

| Fase | Cosa deve produrre Codex | Quando fermarsi |
| --- | --- | --- |
| HUD 3.0 · §§ 1–2 | Scheda dell’ID, Master approvato e sorgenti verificabili | Se mancano elementi, registra cosa manca e quali parti possono essere prodotte fedelmente |
| Factory · §§ 3–7 | Prefab autonomo, scena giocabile e verifiche su un branch dedicato | Consegna la prova al designer prima di intervenire sul gioco |
| Consegna · § 8 | Commit effettivamente provato, versione pacchetto ed esito della prova | Per l’integrazione usa la revisione approvata |
| Repo del gioco · § 9 | Pacchetto incluso, vista collegata ai dati di gioco, checkpoint e rapporto di verifica | Lascia il branch di test disponibile per la prova in Unity. Il merge richiede una decisione separata |

**Per replicare il processo**, compila subito la scheda del § 10. Sostituisci `<ID>` con il codice della location e `<id>` con lo stesso codice minuscolo. Usa i nomi già presenti nel progetto. Misura nella nuova scena camera, livelli, percorsi, capienza, azioni e UI. I valori e comandi di B17 descrivono soltanto la Taverna.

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
| Factory provata | [2d39eed8fb474024bde12c37fb289474c888e36a](https://github.com/JeffBamba/KingsM_prefabFactoryTest/tree/2d39eed8fb474024bde12c37fb289474c888e36a/Assets/B17) |
| Gioco provato | `JeffBamba/kingsmarchant`, `codex/b17-integration-test`, [45dd448ac31a898ed7e4416262ecdd57e92aedde](https://github.com/JeffBamba/kingsmarchant/commit/45dd448ac31a898ed7e4416262ecdd57e92aedde), DEV0462 · 1.462 |
| Pacchetto incluso | `KingsMarchant/Packages/com.kingsmerchant.location.b17`, 35 file. Albero Git comune `ecaa871d3a95d4162a19336cc2b8afe0cfb255a4` |

Per ogni nuova location crea una scheda con ID, nome, pagina approvata, revisione del sito, Master, area giocabile, scala, camera, occlusioni, personaggi, azioni, condizioni di ingresso e uscita, dipendenze della scena e referente della prova. Registra separatamente cosa è stato controllato con script, cosa si è visto in Play e cosa è stato approvato. Un’immagine del sito approvata non implica che il relativo prefab sia già stato provato.

### Prima di produrre una nuova location

1. Leggi le istruzioni delle repository coinvolte. Registra base, branch e commit. Crea un branch dedicato nella Factory dalla base concordata. Se la guida aggiornata si trova su un altro branch, leggila dalla revisione indicata nella consegna. Evita di trascinare modifiche estranee nella nuova location.
2. Leggi nel gioco il percorso che apre la location, gli stati reali, i dati salvati, i comandi già disponibili e i pannelli che dovranno restare. Annota anche gli stati senza personaggi o con più interazioni degli spazi disegnati. In questa fase la lettura del gioco serve a definire i casi di prova.
3. Disegna una tabella con una riga per azione. Specifica ID stabile, condizione del dominio, esito positivo o rifiuto, oggetto visivo, percorso, segnale di fine, comportamento in caso di interruzione e posa dopo il caricamento. Se la relazione con il gameplay è incerta, esponi il comando visuale e provane l’effetto soltanto nella demo.
4. Definisci un test minimo riproducibile con ingresso, idle, azione, ritorno, uscita e rientro. Aggiungi i casi propri del luogo. Per un ambiente senza camminata sostituisci il percorso con il cambio di stato previsto dal design.

| Percorso nella Factory | Contenuto | Destinazione |
| --- | --- | --- |
| `SourceArt/<ID>/` | Originali e indice di provenienza con revisione, dimensioni e hash | Solo Factory |
| `Tools/<ID>/` | Conversione e controlli ripetibili | Solo Factory |
| `Assets/<ID>/` | `package.json`, assembly `Kings.<ID>`, prefab, runtime, dati, shader, arte e relativi `.meta` | Pacchetto nel gioco |
| `Assets/FactoryTests/<ID>/` e scena di prova | Camera, input, Master di confronto, controlli, HUD e simulazione | Solo Factory |
| `Docs/` e istruzioni di prova | Differenze dal Master, comandi, test, limiti, revisioni | Consultabili in Git |

## 2. Prendi le sorgenti dalla scheda unificata

1. Apri **Luoghi del Gioco** in HUD 3.0, seleziona l’ID e leggi stato, commenti e revisione pubblicata. Annota anche la revisione del codice associato. Per la riproduzione della B17 usa la v43. Per una nuova modifica verifica prima se esiste un aggiornamento approvato.
2. Per B17 confronta [Blockout](https://kings-merchant-mvp5-workspace.ceruleandart.chatgpt.site/#luoghi/b17/1), [Paintover](https://kings-merchant-mvp5-workspace.ceruleandart.chatgpt.site/#luoghi/b17/2), [Livelli](https://kings-merchant-mvp5-workspace.ceruleandart.chatgpt.site/#luoghi/b17/3), [Animazioni](https://kings-merchant-mvp5-workspace.ceruleandart.chatgpt.site/#luoghi/b17/4), [Luci](https://kings-merchant-mvp5-workspace.ceruleandart.chatgpt.site/#luoghi/b17/5), [Unity](https://kings-merchant-mvp5-workspace.ceruleandart.chatgpt.site/#luoghi/b17/6) e [Play](https://kings-merchant-mvp5-workspace.ceruleandart.chatgpt.site/#luoghi/b17/7). Sulla B17 il gesto di riferimento è la consegna della pergamena visibile in Play. Una precedente descrizione del boccale è superata.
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
4. Salva la radice come prefab regolare. Per ciascuna location prepara una scena di collaudo con una sola istanza collegata. Per B17 usa `Test_field` e preservala quando prepari altri ambienti. Posa la camera della scena e crea un oggetto esterno con il controller di prova. Assegna nel controller l’istanza, la camera, la texture del Master, la maschera HUD e lo shader dell’interfaccia. Non applicare al prefab le modifiche della simulazione.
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

Nella B17 il tempo ambientale si ripete ogni dieci secondi. Anima gli avventori, il menestrello, il gatto, la cameriera, il lampadario e il focolare. Il tempo del banco è indipendente. Quando manca un comando, le tracce 59–69 usano solo la porzione iniziale del rig e la traccia 63 è nascosta. La pergamena può comparire durante una richiesta esplicita o un’anteprima.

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
| `view.Cast` | Maschera di visibilità per Merchant, Tessa, Guest1–4, Minstrel, Cat e Waitress. Il gioco imposta il numero delle comparse. Gli ID reali restano nel pannello |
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

## 8. Consegna della Factory e prova del designer

1. Prima di pubblicare il branch verifica il diff rispetto alla base, gli asset aggiunti, i GUID e l’assenza di dati temporanei, credenziali, cache o modifiche ad altre location. Controlla che il prefab funzioni senza risorse collocate nella cartella di test. Salva e verifica il commit remoto.
2. Consegna il link al branch e alla scena, la versione Unity, i comandi e il risultato visivo atteso. In GitHub Desktop il designer seleziona la Factory, esegue **Fetch origin**, seleziona il branch e fa **Pull origin** se necessario. In Unity apre la radice della Factory e la scena indicata, quindi preme **Play**. La B17 usa [Test_field](../Assets/Scenes/Test_field.unity) e la [prova rapida](../B17.md).
3. Registra eventuali difetti con posa, comando e risoluzione. Correggi l’arte e il comportamento del prefab nella Factory. Ripeti i controlli sulle parti cambiate e annota il commit effettivamente provato. Un aggiornamento della documentazione può cambiare il commit senza cambiare l’albero del pacchetto.
4. **Fermati alla prova in Factory** se il designer deve ancora provarla o ha chiesto di parlarne. Per l’integrazione autorizzata usa il commit provato. Il passaggio avviene fra repository senza ZIP, esportazioni manuali di Unity o copie locali da consegnare a Cursor.

## 9. Integrazione nel progetto di gioco

La repo del gioco è [JeffBamba/kingsmarchant](https://github.com/JeffBamba/kingsmarchant). La cartella da aprire in Unity è `KingsMarchant/`. Il branch di integrazione è distinto da `main`. I riferimenti di seguito puntano alla revisione che ha risolto il problema di autenticazione della Taverna.

### 9.1 Includi il pacchetto nella repo del gioco

1. Leggi le istruzioni della repo di destinazione e verifica versione Unity, URP, assembly, dipendenze, percorso di ingresso, test richiesti e stato della base. Parti dalla revisione concordata e usa un branch dedicato, ad esempio `codex/<id>-integration-test`. Conserva la versione precedente della vista per il confronto.
2. Nella Factory leggi `Assets/<ID>/package.json` dal commit approvato. Verifica nome, versione, dipendenze e assembly. Elenca ricorsivamente **tutti i file tracciati dentro** `Assets/<ID>/`. Usa come nome della cartella di destinazione il campo `name` del pacchetto, per B17 `com.kingsmerchant.location.b17`.
3. Trasferisci dal commit l’intero contenuto sotto `KingsMarchant/Packages/<nome-pacchetto>/`. Copia percorsi relativi, modalità dei file, byte e metadati senza riconvertire le immagini o riscrivere i GUID. Il file `package.json` deve trovarsi direttamente alla radice del pacchetto. Il `.meta` esterno della cartella `Assets/<ID>` resta in Factory. Escludi scena, test, Master di confronto, strumenti, sorgenti e cartelle generate da Unity.
4. Con il connettore GitHub leggi gli oggetti sorgente, scrivi i file mancanti nella destinazione e confronta gli identificativi restituiti. Prepara l’albero partendo dalla base del branch di gioco. Verifica il diff e aggiorna il riferimento soltanto se la sua testa coincide ancora con la base verificata. In caso di conflitto rileggi il branch e conserva le modifiche concorrenti.
5. Confronta gli alberi Git dei due pacchetti **dopo** la pubblicazione. Se sono diversi, elenca i file mancanti, aggiunti o alterati prima di consegnare. Cerca anche duplicati nel resto di `Assets` e collisioni tra GUID. I 35 file sono il totale della sola B17 in versione 0.2.0.

Con due checkout disponibili, questi comandi in una shell Git verificano il contenuto della versione di riferimento. Se usi il connettore, confronta direttamente gli stessi oggetti albero nelle due revisioni.

```sh
git -C KingsM_prefabFactoryTest rev-parse 2d39eed8fb474024bde12c37fb289474c888e36a:Assets/B17
git -C kingsmarchant rev-parse 45dd448ac31a898ed7e4416262ecdd57e92aedde:KingsMarchant/Packages/com.kingsmerchant.location.b17
```

Il risultato atteso per entrambi è `ecaa871d3a95d4162a19336cc2b8afe0cfb255a4`. L’uguaglianza verifica anche percorsi, modalità e metadati dei file tracciati.

### 9.2 Verifica il caricamento in Unity Package Manager

La versione 1.461 cercava di scaricare la Factory privata via Git all’apertura. Su un PC dove Unity non aveva credenziali Git disponibili compariva `could not read Username` con `terminal prompts disabled`. La [versione 1.462][report] distribuisce il [pacchetto incluso][pkg] con il normale Pull del gioco.

- Nel [manifest del progetto][manifest] lascia intatte le altre dipendenze. Rimuovi l’eventuale voce Git della location. Il pacchetto è già presente sotto `Packages`. Evita URL privati, token, percorsi assoluti e riferimenti alla macchina di sviluppo.
- Controlla il [lock del progetto][lock]. L’esempio mostra la sola voce B17 dentro `dependencies`. Per una location diversa ricava le dipendenze dal suo `package.json`. Verifica il risultato dopo la risoluzione di Unity e includi nel commit il lock coerente con il progetto.

```json
{
  "com.kingsmerchant.location.b17": {
    "version": "file:com.kingsmerchant.location.b17",
    "depth": 0,
    "source": "embedded",
    "dependencies": {
      "com.unity.render-pipelines.universal": "17.6.0"
    }
  }
}
```

- Verifica l’apertura da un checkout pulito del gioco senza un checkout della Factory. La location deve risolversi dal progetto. Se Unity tenta ancora una connessione alla Factory, confronta branch, manifest, lock e nome della directory con la revisione consegnata. Una sessione aperta con pacchetti mancanti non vale come collaudo.

### 9.3 Collega la vista all’applicazione

Usa i file della B17 come esempio concreto. Per la prossima location individua gli equivalenti nel branch di destinazione prima di scrivere il codice.

| Punto del gioco | Responsabilità |
| --- | --- |
| [KingsMarchant.Presentation.asmdef][asm] | Riferimento a `Kings.B17`. Il runtime del prefab resta indipendente dal dominio e dalla UI del gioco |
| [TavernInterior.asset][cfg] e [TavernInterior.cs][config] | Configurazione con riferimento serializzato al componente del prefab, grafica dei pannelli e opzione **Use B17**. Risoluzione da `Resources` nel player |
| [GameApp.Preparation.cs][prep] e [GameApp.cs][app] | Attivazione all’ingresso nella sala interna, aggiornamenti, pausa e uscita. Conserva facciata, retro, orari, accessi, tutorial e navigazione |
| [TavernInteriorView.cs][view] | Una sola istanza per visita. Camera, ritaglio della vista, parallasse, ripristino della posa e gestione delle risorse |
| [GameApp.TavernB17.cs][adapter] | Stato della partita, elenco delle presenze, comandi, rifiuti, conversazioni e ritorno alla vista precedente |
| [TavernArt.cs][art] | Cornici, cartigli e pulsanti del gioco realizzati con nove ritagli in `Frames.png`. Mantiene testi e contenuti dinamici |
| [TavernHall.cs][hall] | Identità, presenze, interlocutore, scelte e dati di gioco. Nessuna dipendenza dagli oggetti di rendering |

**Ingresso.** Crea l’istanza quando la location è effettivamente aperta. Ripristina la posa da ciò che il dominio ha già registrato. Nella B17 `RestorePose(hall.Seated != null)` evita un secondo tragitto al caricamento. Conserva l’istanza fuori dal contenitore ricreato dai refresh della HUD.

**Rendering.** La B17 usa una camera prospettica isolata sul layer 30 e una RenderTexture 16:9 dimensionata sulla risoluzione del gioco fino a 3840 × 2160. La RawImage della sala ignora i clic e si adatta all’apertura della HUD. Traduci il puntatore in coordinate locali, applica il parallasse e allinea la camera dopo l’aggiornamento della location. Conserva camera principale, Canvas, barre e listener. Prima di riutilizzare un layer verifica le maschere del progetto, la visibilità simultanea di altre camere e il costo del passaggio aggiuntivo.

**Aggiornamento e uscita.** Ricollega la superficie alla UI dopo un refresh. Aggiorna solo i dati che cambiano e preserva il tempo dell’animazione. All’uscita rimuovi i callback, disattiva la vista, scollega il target, rilascia texture temporanee e distruggi istanza, materiali e camera dedicata. Verifica l’assenza di duplicati anche dopo più ingressi. Al rientro rileggi lo stato del dominio.

### 9.4 Collega interazioni, occupazione e dialoghi

| Situazione B17 | Risultato da conservare |
| --- | --- |
| Da zero a sei persone | Il pannello **Chi è in sala** segue tutti gli ID di `PresentIds`. Le comparse visibili sono `min(presenti, 4)`. Con cinque o sei presenti le persone oltre il quarto posto restano selezionabili. Tutti usano lo stesso posto visivo per A2 |
| Siedi e Alzati | Il gioco chiama `TrySitAtTavern(id)` o `TryStandFromTavern()`. Dopo un successo la vista segue il cambio di stato. Un rifiuto lascia invariata la posa e mostra il messaggio previsto dal gioco |
| A2 in movimento | Nascondi conversazione e aree cliccabili incompatibili. All’arrivo rileggi l’interlocutore prima di mostrare le risposte. Un refresh della HUD deve lasciare proseguire il passo |
| Dialoghi | Mantieni battute, condizioni, costi, risposte, eccezioni narrative, voce, scrittura progressiva, ritratto, Fiducia e Diario della partita. Applica la grafica approvata ai pannelli reali |
| Pergamena | Il comando rimane disponibile. Nella revisione provata manca un evento di gioco che richieda lo scambio. La scorciatoia della prima risposta appartiene esclusivamente a Test_field |
| Ricaricamento o interruzione | Ripristina la posa logica senza ripetere scelte, ricompense o notifiche. I segnali del prefab servono a sincronizzare la presentazione |

Per ogni altra location definisci separatamente capacità visiva, elenco reale, associazione fra ID e punti di interazione e azioni reciprocamente incompatibili. Evita associazioni basate su testo tradotto, posizione di un pulsante o identità presunte dei personaggi dipinti.

### 9.5 Prova nel gioco e verifica delle regressioni

1. Esegui le verifiche di compilazione, i test di dominio e presentazione e i controlli richiesti nella repo del gioco. Verifica dipendenze, file mancanti, shader, salvataggi e schema. Segnala separatamente gli eventuali test con simulazioni dell’API Unity, l’import nell’Editor, il Play e la build.
2. Prepara casi ripetibili che usino il dominio reale, inclusi vuoto, pieno, azione rifiutata, ripresa, uscita e rientro. Conserva sessione originale e dati salvati. Registra nel rapporto ID dei checkpoint, come raggiungerli, esito atteso e risultati effettivi.
3. Per la B17 seleziona `JeffBamba/kingsmarchant`, branch `codex/b17-integration-test`, fai Fetch e Pull. Apri **KingsMarchant** in Unity 6000.6.3f1, apri [main_scene.unity][scene], premi **Play**, dai il focus alla Game view e premi **K**. Cerca `b17-taverna`, seleziona il checkpoint e premi **GIOCA / RIPRISTINA CHECKPOINT**. Alla fine usa **K → TORNA ALLA SESSIONE ORIGINALE**.

| Checkpoint B17 | Controllo |
| --- | --- |
| `sala-vuota`, `un-ospite`, `due-ospiti`, `quattro` | Da zero a quattro comparse. Verifica idle, interazioni consentite e rientro al banco |
| `arrivi` | Lascia scorrere la sera dalle 18. Le presenze cambiano da tre a sei senza riavviare la stanza |
| `cinque` e `sei-in-sala` | Scegli Lucia o Marta oltre il quarto posto, attendi la seduta e usa Alzati |
| `al-tavolo` | Riprendi da seduto, prova risposte lunghe, Diario, uscita e ritorno al banco |

Prova anche il percorso ordinario dalla mappa, gli orari di chiusura, il tutorial, la facciata, il Gazzettino e il retro. Controlla gli stessi flussi con la vista precedente. Vedi [casi dettagliati DEV0461][cases] e [consegna corretta DEV0462][report]. Il designer ha confermato il funzionamento in gioco. Questa conferma non documenta tutte le combinazioni hardware o una build distribuita.

### 9.6 Misura le prestazioni prima di estendere il modello

**Confronto ripetibile.** Prima di entrare nella sala annota il valore di **Use B17** in [TavernInterior.asset][cfg]. Confronta due sessioni identiche con l’opzione attiva e disattiva. Esci dalla sala tra le prove, ripristina il valore iniziale e verifica che la prova non abbia lasciato modifiche da committare. Disattivare la vista lascia necessaria l’installazione del pacchetto.

1. Registra hardware, Editor o build, risoluzione effettiva della Game view, qualità, VSync e limite FPS. Misura il primo ingresso separatamente. Dopo il caricamento osserva almeno 20 secondi nello stesso checkpoint. Confronta 1920 × 1080 e 1280 × 720, poi la risoluzione di destinazione. Mantieni identici checkpoint, durata e input.
2. In Profiler annota tempo CPU e GPU per fotogramma, mediana, 95° percentile, allocazioni, memoria, batch e picchi. Se un contatore manca, segnalalo. Usa il Frame Debugger per vedere quali passaggi e materiali vengono realmente disegnati. Ripeti in build sul PC di destinazione quando disponibile.
3. Separa idle, massimo affollamento, camminata, conversazione, pausa e uscita. Controlla che le risorse smettano di essere aggiornate quando la location viene chiusa. Confronta più ingressi prima di concludere che la memoria cresce.
4. Se il costo scende molto a risoluzione inferiore, isola il rendering della sola location e i livelli trasparenti. Se cambia poco, verifica il lavoro sul thread principale, gli aggiornamenti delle mesh, la UI ed eventuali limiti di sincronizzazione. Modifica una variabile per volta e ricontrolla qualità visiva, clic e tempi di animazione.

**Osservazione tecnica sulla B17 0.2.0.** Una simulazione C# di 600 chiamate a `B17Stage.Present` a passi di 1/60 s, con A2 al banco e quattro comparse, ha contato in media 89,6 riscritture di vertici con ricalcolo dei limiti per fotogramma. In media 42,7 avevano vertici identici ai precedenti. In pausa, alla posa iniziale, tutte le 86 riscritture erano identiche. Il conteggio usa i dati del pacchetto con oggetti Unity simulati. Per attribuire un calo di FPS servono i tempi misurati sul dispositivo. Verifica per primi gli aggiornamenti invariati e il costo della camera dedicata. Mantieni separati il Master 4K e la risoluzione di rendering scelta per il dispositivo.

### 9.7 Consegna, aggiornamenti e ripristino

- Consegna branch e commit del gioco, origine Factory, albero del pacchetto, versione, rapporto di sviluppo, limiti e procedura di prova. Registra esito funzionale, prestazioni e decisione sul merge in campi distinti. **Attendi l’autorizzazione al merge su `main`.**
- Per modificare arte o animazioni riparti dalla Factory, aggiorna la versione quando cambia il pacchetto, ricontrolla e ripeti la consegna dal nuovo commit approvato. Controlla i file rimossi rispetto alla versione precedente. Se trovi modifiche locali nel pacchetto del gioco, esaminale prima della sostituzione. Evita aggiornamenti automatici dal sito o dalla testa di un branch.
- Per problemi di presentazione torna alla vista precedente tramite la configurazione della location. Se manca il pacchetto o fallisce la compilazione, ripristina insieme pacchetto, riferimenti, manifest, lock e adattatore dalla revisione funzionante sul branch di test. Ripeti i controlli. Preserva salvataggi e cronologia.

## 10. Scheda da allegare a ogni location

Copia questa tabella nella documentazione della location e aggiornala a ogni consegna. Per un controllo non eseguito scrivi **da verificare**.

| Campo | Valore da registrare |
| --- | --- |
| ID e ambito | Ambiente, varianti, punti di ingresso e uscita, pannelli coinvolti |
| Sito HUD 3.0 | Pagina approvata, revisione, Master, dimensioni, hash, commenti e scostamenti autorizzati |
| Ricostruzione | Camera, scala, livelli, parti nascoste, occlusori, limiti del parallasse, luci e dati generati |
| Comportamento | Idle, capienza, attori disattivabili, ID, azioni, condizioni, segnali, interruzione e posa salvata |
| Factory | Base, branch, scena, percorso prefab, assembly, ID e versione pacchetto, controlli, prova del designer e commit approvato |
| Gioco | Base, branch, commit, cartella embedded, confronto degli alberi Git, configurazione, vista, UI e comandi di dominio |
| Collaudo | Checkpoint, procedura, esiti automatici, Editor, Play, build e difetti aperti |
| Prestazioni | Dispositivo, risoluzione, tempi CPU e GPU, memoria, confronto con vista precedente, interventi da valutare |
| Decisioni | Esito del designer in gioco, rifiniture specifiche, metodo di ripristino e decisione separata sul merge |

[report]: https://github.com/JeffBamba/kingsmarchant/blob/45dd448ac31a898ed7e4416262ecdd57e92aedde/DEV_REPORT_0462.md
[cases]: https://github.com/JeffBamba/kingsmarchant/blob/45dd448ac31a898ed7e4416262ecdd57e92aedde/DEV_REPORT_0461.md
[pkg]: https://github.com/JeffBamba/kingsmarchant/blob/45dd448ac31a898ed7e4416262ecdd57e92aedde/KingsMarchant/Packages/com.kingsmerchant.location.b17/package.json
[manifest]: https://github.com/JeffBamba/kingsmarchant/blob/45dd448ac31a898ed7e4416262ecdd57e92aedde/KingsMarchant/Packages/manifest.json
[lock]: https://github.com/JeffBamba/kingsmarchant/blob/45dd448ac31a898ed7e4416262ecdd57e92aedde/KingsMarchant/Packages/packages-lock.json
[asm]: https://github.com/JeffBamba/kingsmarchant/blob/45dd448ac31a898ed7e4416262ecdd57e92aedde/KingsMarchant/Assets/Presentation/KingsMarchant.Presentation.asmdef
[cfg]: https://github.com/JeffBamba/kingsmarchant/blob/45dd448ac31a898ed7e4416262ecdd57e92aedde/KingsMarchant/Assets/Presentation/Resources/B17/TavernInterior.asset
[config]: https://github.com/JeffBamba/kingsmarchant/blob/45dd448ac31a898ed7e4416262ecdd57e92aedde/KingsMarchant/Assets/Presentation/TavernInterior.cs
[prep]: https://github.com/JeffBamba/kingsmarchant/blob/45dd448ac31a898ed7e4416262ecdd57e92aedde/KingsMarchant/Assets/Presentation/GameApp.Preparation.cs
[app]: https://github.com/JeffBamba/kingsmarchant/blob/45dd448ac31a898ed7e4416262ecdd57e92aedde/KingsMarchant/Assets/Presentation/GameApp.cs
[view]: https://github.com/JeffBamba/kingsmarchant/blob/45dd448ac31a898ed7e4416262ecdd57e92aedde/KingsMarchant/Assets/Presentation/TavernInteriorView.cs
[adapter]: https://github.com/JeffBamba/kingsmarchant/blob/45dd448ac31a898ed7e4416262ecdd57e92aedde/KingsMarchant/Assets/Presentation/GameApp.TavernB17.cs
[art]: https://github.com/JeffBamba/kingsmarchant/blob/45dd448ac31a898ed7e4416262ecdd57e92aedde/KingsMarchant/Assets/Presentation/TavernArt.cs
[hall]: https://github.com/JeffBamba/kingsmarchant/blob/45dd448ac31a898ed7e4416262ecdd57e92aedde/KingsMarchant/Assets/Domain/Intel/TavernHall.cs
[scene]: https://github.com/JeffBamba/kingsmarchant/blob/45dd448ac31a898ed7e4416262ecdd57e92aedde/KingsMarchant/Assets/Scenes/main_scene.unity
