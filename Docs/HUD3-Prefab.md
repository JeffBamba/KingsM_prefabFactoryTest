# HUD 3.0 → prefab Unity → King's Merchant

**Procedura di riferimento per Codex.** Il designer ha confermato il percorso funzionale della B17 nella versione 1.462. La versione 1.464 aggiunge la consegna Full HD al rendering ottimizzato della 1.463. Le verifiche automatiche e la misurazione in Play sono distinte.

**Passaggio chiave per le prossime location.** Consulta [Ottimizzazione del prefab e consegna Full HD](#71-ottimizzazione-del-prefab-e-consegna-full-hd) prima di preparare il pacchetto del gioco. Le istruzioni per la prova sul dispositivo sono al § 9.6.

| Fase | Cosa deve produrre Codex | Quando fermarsi |
| --- | --- | --- |
| HUD 3.0 · §§ 1–2 | Scheda dell’ID, Master approvato e sorgenti verificabili | Se mancano elementi, registra cosa manca e quali parti possono essere prodotte fedelmente |
| Factory · §§ 3–7 | Prefab autonomo, scena giocabile e verifiche su un branch dedicato | Consegna la prova al designer prima di intervenire sul gioco |
| Ottimizzazione · § 7.1 | Pacchetto di gioco Full HD, prove di equivalenza, profilo delle risorse | Se gli appoggi, le quinte, i riferimenti o le animazioni cambiano, correggi l’esportazione |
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
| Consegna visuale | [Assets/B17](../Assets/B17), pacchetto `com.kingsmerchant.location.b17` versione 0.4.0, assembly `Kings.B17` |
| Prova locale | [Assets/FactoryTests/B17](../Assets/FactoryTests/B17) e Test_field. Eventi e dati fittizi valgono solo per la prova |
| Factory provata | [2d39eed8fb474024bde12c37fb289474c888e36a](https://github.com/JeffBamba/KingsM_prefabFactoryTest/tree/2d39eed8fb474024bde12c37fb289474c888e36a/Assets/B17) |
| Gioco provato | `JeffBamba/kingsmarchant`, `codex/b17-integration-test`, [45dd448ac31a898ed7e4416262ecdd57e92aedde](https://github.com/JeffBamba/kingsmarchant/commit/45dd448ac31a898ed7e4416262ecdd57e92aedde), DEV0462 · 1.462 |
| Consegna attuale | [DEV0464 · 1.464][fhd], `KingsMarchant/Packages/com.kingsmerchant.location.b17`, 39 file nell’export Full HD. Albero Git `6bbba4c2c61692e5114dc4c6e6b9b148db25aa29` |
| Provenienza | La prima prova 1.462 copiava 35 file direttamente dalla Factory. La 1.463 introduceva i gruppi e il limite al rendering. Dalla 1.464 il contenuto da trasferire è l’export ridotto |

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
| `Assets/<ID>/` | `package.json`, assembly `Kings.<ID>`, prefab, runtime, dati, shader, arte di lavorazione e relativi `.meta` | Sorgente Factory |
| `Temp/<ID>-FullHD-…/<nome-pacchetto>/` | Esportazione verificata, con sole texture di gioco | Contenuto da includere nel gioco |
| `Assets/FactoryTests/<ID>/` e scena di prova | Camera, input, Master di confronto, controlli, HUD e simulazione | Solo Factory |
| `Docs/` e istruzioni di prova | Differenze dal Master, comandi, test, limiti, revisioni | Consultabili in Git |

## 2. Prendi le sorgenti dalla scheda unificata

1. Apri **Luoghi del Gioco** in HUD 3.0, seleziona l’ID e leggi stato, commenti e revisione pubblicata. Annota anche la revisione del codice associato. Per la riproduzione della B17 usa la v43. Per una nuova modifica verifica prima se esiste un aggiornamento approvato.
2. Per B17 confronta [Blockout](https://kings-merchant-mvp5-workspace.ceruleandart.chatgpt.site/#luoghi/b17/1), [Paintover](https://kings-merchant-mvp5-workspace.ceruleandart.chatgpt.site/#luoghi/b17/2), [Livelli](https://kings-merchant-mvp5-workspace.ceruleandart.chatgpt.site/#luoghi/b17/3), [Animazioni](https://kings-merchant-mvp5-workspace.ceruleandart.chatgpt.site/#luoghi/b17/4), [Luci](https://kings-merchant-mvp5-workspace.ceruleandart.chatgpt.site/#luoghi/b17/5), [Unity](https://kings-merchant-mvp5-workspace.ceruleandart.chatgpt.site/#luoghi/b17/6) e [Play](https://kings-merchant-mvp5-workspace.ceruleandart.chatgpt.site/#luoghi/b17/7). Sulla B17 il gesto di riferimento è la consegna della pergamena visibile in Play. Una precedente descrizione del boccale è superata.
3. Tramite l’accesso autorizzato al sito leggi la revisione pubblicata e le sole risorse della location. Mantieni intatti commenti, approvazioni e pubblicazione. Conserva gli originali in `SourceArt/<ID>/` mantenendo i percorsi relativi alla cartella degli asset del sito. Confronta dimensioni effettive e identificativi Git dei file con quelli della revisione. Evita credenziali, indirizzi firmati e dati di altre schermate.
4. Se l’ambiente di Codex vede solo GitHub, la Factory contiene già gli originali B17 e i dati pronti per Unity. Puoi provare il prefab da Git e generare il pacchetto Full HD direttamente dalla Factory. Per cambiare il rig di origine serve anche l’accesso ai moduli della revisione del sito. Una modifica pubblicata sul sito non cambia da sola un prefab in uso.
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

Il proiettore è fisso. In B17 il punto di osservazione resta al centro. La profondità lungo gli assi della scena resta disponibile per le occlusioni. La B17 usa una focale di `870 × 3840 / 1182` pixel, un’altezza di `1050 / 870` metri e un campo verticale di circa 41,825°. Il convertitore passa dagli assi Blender `(x, profondità, quota)` agli assi Unity `(x, quota corretta, profondità)` e incorpora lo scarto verticale del quadro. Non correggere una seconda volta la camera. Il prefab va mantenuto a scala unitaria.

Il modello di riferimento contiene 552 quadrilateri. Il convertitore separa camino, lampadario e bancone dalla parte fissa. I 368 quadrilateri restanti ricevono la proiezione Unlit. Le sagome in primo piano sono distribuite su cinque porzioni con profondità ai due estremi. Dietro di esse la maschera `uv.png` seleziona i pixel ricostruiti di `retro.webp`. L’obiettivo è evitare duplicazioni e buchi quando cambia il punto di osservazione.

### Livelli, personaggi ed effetti

- Fissa l’origine dei ritagli in pixel del Master, partendo dall’angolo in alto a sinistra. Ritaglia i margini trasparenti conservando gli offset. Verifica il punto di appoggio dei piedi, del boccale e dei polsi prima di animare.
- Mantieni separati ambiente, arredi, figure, parti mobili, effetti, quinte e UI. La cameriera passa davanti al banco e dietro alle sedie vicine. Il tavolo copre le gambe del mercante quando è seduto. Il ritratto di Tessa è un elemento del Canvas di prova.
- Mantieni la camera centrale in Factory e in partita. Il movimento del mouse cambia solo la selezione. Verifica che il fondale resti fermo mentre passano gli attori e sugli schermi ultrawide.
- I bagliori di B17 usano composizione Screen. Fuoco, scintille e lampade seguono sorgenti con fasi diverse. Il fumo rimane presso il camino. Con **L** si spengono i contributi animati. La luce già dipinta resta nel fondale.
- Controlla il risultato con post-processing disattivato. Per i sorgenti della Factory in Unity preserva dimensione massima 4096, scala NPOT disattivata, nessuna compressione e nessun mipmap per queste tavole. Colore sRGB per la pittura, canali lineari per la maschera. Mantieni l’alpha dell’atlante.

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
5. Verifica le dipendenze in Unity. Le dipendenze della vista devono essere interne a `Assets/B17`. Genera la variante da distribuire come indicato al § 7.1. Camera, AudioListener, input, Canvas, testi, fiducia e cronologia della prova restano fuori. Non serve Blender sul computer che esegue il gioco.

| File | Responsabilità |
| --- | --- |
| [B17Location.cs](../Assets/B17/Runtime/B17Location.cs) | Punto di ingresso. Cast, camera fissa, luci, anteprima e sincronizzazione della vista |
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
| `view.SetLook(x)` | Riservato a un’eventuale regia futura del gioco. Con `Parallax` disattivato la camera rimane centrale. Evita chiamate da mouse, tocco e idle |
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
- Se aggiorni l’atlante, controlla il corpo di A2 sulla traccia 61, la testa sulla 62 e il braccio sulle tracce 67–69. Rimisura i profili degli stivali e le articolazioni se cambia la sagoma. La traccia 82 contiene tavolo e sgabelli. Il taglio lungo il bordo posteriore mette gli sgabelli lontani dietro la figura e il tavolo davanti. La traccia 83 fornisce la sfumatura per le ombre dei piedi. Prova la visuale centrale. Il simulatore controlla separatamente gli offset estremi senza spostare la camera di gioco.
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

### 7.1 Ottimizzazione del prefab e consegna Full HD

**Decisione per B17.** La Factory conserva il Master e i dati di lavorazione 4K. Per il gioco genera un pacchetto Full HD completo. La revisione 0.4.0 usa una camera fissa, mantiene le quinte e i comandi di animazione, separa la HUD dal rendering della sala e distribuisce soltanto le texture ridotte. Le misure di fluidità sul dispositivo restano da confermare in Play.

#### Definisci cosa conservare

1. Prima della modifica registra commit, scena, camera, versione del pacchetto e stato del dominio. Usa un fotogramma di riferimento per l’idle, uno con l’attore in cammino e uno con l’attore dietro una quinta. Per la Taverna includi il tavolo, le gambe, la cameriera, la presa della pergamena, la luce del camino e il bordo inferiore.
2. Mantieni in Factory il Master nativo, il fondale ricostruito e l’atlante ad alta risoluzione. Genera sempre dai sorgenti della revisione scelta. Ridurre due volte lo stesso PNG degrada l’immagine.
3. Distingui tre grandezze. **Dimensioni dei file importati** per la memoria delle texture, **dimensioni della RenderTexture** per il costo del rendering e **risoluzione della HUD** per testi e input. Ridurre solo il target lascia caricate le immagini originali. Una scena Full HD su un monitor 4K deve conservare testi alla risoluzione del gioco.
4. Dimensiona la grafica rispetto alla massima dimensione visibile in scena. Per uno zoom futuro misura prima l’ingrandimento effettivo dei soggetti. Se occorre dettaglio aggiuntivo, valutalo sui singoli soggetti interessati. Conserva l’originale intatto in Factory.

#### Riduci il lavoro per fotogramma

- **Camera.** Per B17 mantieni `Parallax` disattivato, senza oscillazione, collegamento al puntatore o zoom. Il mouse e il tocco servono alla UI e alla selezione. Mantieni profondità e punti di appoggio. Una futura regia va comandata dalla presentazione del gioco e verificata contro i margini ricostruiti.
- **Quinte.** Ordina gli elementi secondo l’ordine di disegno originale. Accorpa solo sequenze consecutive con stesso materiale, texture e modalità di fusione nello stesso spazio locale. Mantieni separati i tratti interrotti da fumo o bagliori. Conserva la sequenza dei triangoli anche dentro una mesh. In B17 lo sgabello sul fondo precede A2, il bordo anteriore del tavolo lo copre e la cameriera passa davanti. L’illustrazione della quinta inferiore è un elemento distinto dal tavolo.
- **Gruppi.** [B17Batches.cs](../Assets/B17/Runtime/B17Batches.cs) costruisce sette gruppi trasparenti ordinati, a cui si aggiunge la proiezione della sala. L’Editor in modalità Modifica conserva gli elementi separati. In Play, con ancoraggi trasformati, disattivati o su layer diversi, il prefab torna alla rappresentazione singola. Se la nuova location richiede gruppi mobili, preserva i loro spazi locali e verifica il movimento prima di unirli.
- **Mesh.** Prepara una volta buffer e indici. Conserva per ogni parte l’ultima posa, la regione nell’atlante, il ritaglio e l’opacità. Aggiorna solo i canali variati. Ricalcola i limiti quando cambiano i vertici. Una parte nascosta usa indici degeneri senza spostare gli intervalli delle altre. Disabilita il renderer quando tutte le sue parti sono nascoste. Al ritorno trasferisci anche le modifiche accumulate mentre il gruppo era invisibile.
- **Pausa e ripresa.** [B17Stage.cs](../Assets/B17/Runtime/B17Stage.cs) confronta tempi, posa, direzione, scambio, camera, intensità, fumo e cast. Con gli stessi valori riusa il fotogramma. Una nuova posa o presenza richiede un aggiornamento anche in pausa. La vista del gioco controlla `VisualRevision` e riutilizza il target valido. Disegna di nuovo dopo cambio risoluzione, perdita del target o aggiornamento visuale. Rilascia camera e risorse temporanee all’uscita.
- **Stato.** Lascia al gioco le decisioni. Una nuova texture, il passaggio da parti a gruppi o il ridimensionamento della finestra non devono riavviare il cammino, duplicare un segnale, ricreare una conversazione o cambiare un salvataggio.

#### Genera le texture del gioco

| Risorsa | Factory | Pacchetto Full HD |
| --- | --- | --- |
| Master e maschera di confronto | 3840 × 2160, solo test | Esclusi |
| `Art/Sala.png` | 3840 × 2160 RGB | 1920 × 1080 RGB |
| `Art/Atlante0.png` | 4088 × 2980 RGBA, 168 regioni | 1920 × 960 RGBA, 167 regioni |
| `Art/PrimoPiano.png` | Regione 70 dell’atlante, 3840 × 738 | 1920 × 369 RGBA, pagina 1 |
| `Data/Movimenti.bytes` | Versione 1, coordinate originali | Versione 2, tabella delle regioni rimappata |
| `Data/Proiezione.bytes` | Volumi e profondità | Identico byte per byte |
| `Frames.png` della presentazione | Cornici gestite nella repo del gioco | Rimane 1024 × 1024 fuori dal pacchetto |

Per la B17 usa [build-fhd.cjs](../Tools/B17/build-fhd.cjs) con Node 24 e le dipendenze di [Tools/B17](../Tools/B17/package.json). Il primo comando serve quando le dipendenze mancano. Dalla radice della Factory esegui questi controlli.

```sh
npm install --prefix Tools/B17 --no-package-lock
python Tools/B17/verify.py
dotnet run -c Release --project Tools/B17/Checks/B17Checks.csproj
dotnet run -c Release --project Tools/B17/RenderChecks/RenderChecks.csproj
node Tools/B17/build-fhd.cjs
```

Il programma stampa il percorso di una nuova cartella `Temp/B17-FullHD-…/com.kingsmerchant.location.b17`. Questa è la cartella da distribuire. Rimane fuori da `Assets` per evitare importazioni doppie. Se il sito è invariato, bastano i file della Factory. Il designer non deve esportare nulla né passare file a Cursor.

Il convertitore controlla le dimensioni iniziali, le 97 tracce, i 301 campioni e la posizione della quinta. Riduce il fondale con Lanczos3 e ritaglia ogni regione RGBA **prima** di ridimensionarla. Per le misure dispari usa l’intero superiore della metà. Ricompone l’atlante con due pixel di margine trasparente per lato e rifiuta sovrapposizioni e aree fuori pagina. La regione 70 della traccia 96 occupa una pagina dedicata. L’ultimo gruppo la disegnava già separatamente, perciò il numero di renderer rimane otto.

Mantieni i GUID delle risorse esistenti. Per la quinta usa il GUID stabile generato per la B17 e il riferimento serializzato `foreground` nel prefab esportato. Per un’altra location genera un GUID proprio. Controlla in Unity che le texture di gioco abbiano limite 2048, NPOT disattivato, sRGB, filtro bilineare, Clamp, nessun mipmap, lettura CPU disattivata e alpha conservato per le sagome. Il limite di importazione è un tetto. I PNG del gioco sono già alle dimensioni riportate nella tabella.

In [B17Motion.cs](../Assets/B17/Runtime/B17Motion.cs) ogni rettangolo UV è normalizzato rispetto alla propria pagina. Il formato versione 2 modifica soltanto la versione e la tabella delle regioni. I 29.197 record di posa continuano a usare lo spazio del Master 3840 × 2160. Conserva geometria, focale, scala, ancoraggi, tempi, coordinate del tavolo e articolazioni di A2. Dimezzare anche le coordinate di movimento produrrebbe uno spostamento della scena.

#### Verifica la consegna prima e dopo il trasferimento

Passa come ultimo argomento la cartella completa stampata dall’esportatore. Dopo l’integrazione ripeti il controllo sul pacchetto presente nel gioco. Dai due checkout, il secondo comando rigenera una copia temporanea e confronta inventario e contenuto di ogni file.

```sh
dotnet run -c Release --project Tools/B17/RenderChecks/RenderChecks.csproj -- --fhd "<cartella-pacchetto-generato>"
node Tools/B17/build-fhd.cjs --verify "../kingsmarchant/KingsMarchant/Packages/com.kingsmerchant.location.b17"
```

- [RenderChecks](../Tools/B17/RenderChecks) verifica le dimensioni, le pagine, i rettangoli UV, l’assegnazione della quinta, la proiezione e le pose. Per ciascuna risoluzione confronta i percorsi a parti singole e a gruppi su 6.576 fotogrammi simulati. Controlla vertici, colori, fusione e sequenza dei triangoli. La corrispondenza delle UV va valutata all’interno della stessa risoluzione. Fra risoluzioni diverse la posizione nell’atlante cambia.
- In Play confronta appoggi, mani, capelli, aloni, candele, ritaglio del tavolo e bordo in primo piano a dimensione reale. Prova cambio qualità, interruzione, uscita, rientro e caricamento al tavolo. Un confronto di buffer C# lascia da controllare il rendering effettivo sul dispositivo.
- Se compare una sagoma sbagliata, confronta insieme PNG, tabella delle regioni e versione del lettore. Se sparisce la quinta, verifica GUID, pagina 1, traccia 96, clamp e materiale dell’ultimo gruppo. Se i personaggi sono spostati, controlla spazio del Master, scala e ancoraggi. Se le texture occupano ancora memoria da 4K, verifica nella build da dove vengono caricate e cerca riferimenti duplicati o texture di confronto.
- Per un’altra location genera l’inventario dei livelli reali, misura i loro ingombri e definisci un convertitore dedicato. I sette gruppi, la regione 70, le dimensioni dell’atlante e i numeri delle tracce valgono per la B17. Registra eventuali eccezioni nella scheda della location.

## 8. Consegna della Factory e prova del designer

1. Prima di pubblicare il branch verifica il diff rispetto alla base, gli asset aggiunti, i GUID e l’assenza di dati temporanei, credenziali, cache o modifiche ad altre location. Controlla che il prefab funzioni senza risorse collocate nella cartella di test. Salva e verifica il commit remoto.
2. Consegna il link al branch e alla scena, la versione Unity, i comandi e il risultato visivo atteso. In GitHub Desktop il designer seleziona la Factory, esegue **Fetch origin**, seleziona il branch e fa **Pull origin** se necessario. In Unity apre la radice della Factory e la scena indicata, quindi preme **Play**. La B17 usa [Test_field](../Assets/Scenes/Test_field.unity) e la [prova rapida](../B17.md).
3. Registra eventuali difetti con posa, comando e risoluzione. Correggi l’arte e il comportamento del prefab nella Factory. Ripeti i controlli sulle parti cambiate e annota il commit effettivamente provato. Un aggiornamento della documentazione può cambiare il commit senza cambiare l’albero del pacchetto.
4. **Fermati alla prova in Factory** se il designer deve ancora provarla o ha chiesto di parlarne. Per l’integrazione autorizzata usa il commit provato. Il passaggio avviene fra repository senza ZIP, esportazioni manuali di Unity o copie locali da consegnare a Cursor.

## 9. Integrazione nel progetto di gioco

La repo del gioco è [JeffBamba/kingsmarchant](https://github.com/JeffBamba/kingsmarchant). Apri `KingsMarchant/` in Unity. I riferimenti tecnici seguono il branch `codex/b17-integration-test`. I rapporti [DEV0462][report] e [DEV0464][fhd] distinguono l’introduzione del pacchetto embedded e la successiva consegna Full HD.

### 9.1 Includi il pacchetto nella repo del gioco

1. Leggi le istruzioni della repo di destinazione e verifica versione Unity, URP, assembly, dipendenze, percorso di ingresso, test richiesti e stato della base. Parti dalla revisione concordata e usa un branch dedicato, ad esempio `codex/<id>-integration-test`. Conserva la versione precedente della vista per il confronto.
2. Leggi il campo `name` di `Assets/<ID>/package.json` della revisione approvata. Verifica versione, assembly e dipendenze. Genera l’export secondo il § 7.1. **Non copiare direttamente la cartella di lavorazione 4K nel gioco.**
3. Trasferisci in `KingsMarchant/Packages/<nome-pacchetto>/` tutti i file dell’export con percorsi, modalità, GUID e byte invariati. Il `package.json` deve trovarsi alla radice del pacchetto. Il `.meta` esterno della cartella `Assets/<ID>` rimane nella Factory. Escludi scena, test, Master, converter, cache e sorgenti.
4. Con il connettore GitHub aggiorna l’albero di destinazione a partire dal branch verificato. Confronta gli identificativi Git dei file generati con quelli scritti, inclusi i binari. Verifica diff, eliminazioni previste e collisioni dei GUID. Se la testa è cambiata, rileggi il branch e conserva le modifiche concorrenti.
5. Confronta l’**export generato** e la sottocartella pubblicata anche dopo il push. Con due checkout esegui `build-fhd.cjs --verify` come al § 7.1. Con il connettore confronta l’elenco ricorsivo di percorsi, modalità e hash del pacchetto. L’albero di `Assets/B17` è diverso per progetto, poiché conserva gli originali.

Per verificare la 1.464 con Git, nel checkout del gioco posizionato sul commit da verificare usa il comando seguente.

```sh
git rev-parse HEAD:KingsMarchant/Packages/com.kingsmerchant.location.b17
```

Il riferimento 0.4.0 è `6bbba4c2c61692e5114dc4c6e6b9b148db25aa29`. Registra un nuovo valore per ogni consegna che modifica il pacchetto. La 1.464 include 39 file. I conteggi e gli hash di altre location dipendono dai rispettivi export.

### 9.2 Verifica il caricamento in Unity Package Manager

La versione 1.461 cercava di scaricare la Factory privata via Git all’apertura. Su un PC dove Unity non aveva credenziali Git disponibili compariva `could not read Username` con `terminal prompts disabled`. Dalla [versione 1.462][report] si distribuisce il [pacchetto incluso][pkg] con il normale Pull del gioco.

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
| [TavernInteriorView.cs][view] | Una sola istanza per visita. Camera, ritaglio della vista, camera fissa, ripristino della posa e gestione delle risorse |
| [GameApp.TavernB17.cs][adapter] | Stato della partita, elenco delle presenze, comandi, rifiuti, conversazioni e ritorno alla vista precedente |
| [TavernArt.cs][art] | Cornici, cartigli e pulsanti del gioco realizzati con nove ritagli in `Frames.png`. Mantiene testi e contenuti dinamici |
| [TavernHall.cs][hall] | Identità, presenze, interlocutore, scelte e dati di gioco. Nessuna dipendenza dagli oggetti di rendering |

**Ingresso.** Crea l’istanza quando la location è effettivamente aperta. Ripristina la posa da ciò che il dominio ha già registrato. Nella B17 `RestorePose(hall.Seated != null)` evita un secondo tragitto al caricamento. Conserva l’istanza fuori dal contenitore ricreato dai refresh della HUD.

**Rendering.** La camera della B17 è prospettica e isolata sul layer 30. La RenderTexture segue il formato 16:9 entro 1920 × 1080 oppure 1280 × 720 nella modalità Leggera. La RawImage ignora i clic e si adatta all’apertura della HUD. Mantieni la camera centrata e preserva camera principale, barre, Canvas e listener. Prima di riutilizzare un layer verifica le maschere del progetto, la visibilità simultanea di altre camere e il costo del passaggio aggiuntivo.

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

**Confronta una variabile per volta.** Il flag **Use B17** in [TavernInterior.asset][cfg] confronta la nuova stanza con la vista storica. Per confrontare i renderer della stessa stanza usa F8. Per isolare il costo della risoluzione usa F7. Per confrontare l’occupazione delle texture usa i dati importati in due revisioni diverse.

1. Registra dispositivo, versione, modalità Editor o build, risoluzione della Game view, dimensioni del target, limite FPS e VSync. Misura il primo ingresso separatamente dall’idle. Mantieni identici checkpoint, durata, camera, presenze e qualità.
2. In Editor o build di sviluppo apri **K → b17-taverna → sei-in-sala → GIOCA / RIPRISTINA CHECKPOINT**. Con A2 fermo e Game view attiva premi **F8**. Attendi circa 24 secondi. Il gioco alterna A, B, B, A. Ciascuna fase esclude il primo secondo e misura i cinque successivi. La preparazione resta ferma nella sandbox. Un secondo F8, una pausa, un ridimensionamento o un movimento di A2 interrompono la misura. Alla fine viene ripristinata la modalità ottimizzata.
3. Copia dalla Console FPS, mediana del tempo per fotogramma, P95 e mediana di `B17Stage.Present`. A mostra parti separate, B mostra gruppi. Entrambi usano gli stessi PNG Full HD. Un P95 inferiore indica tempi migliori nei fotogrammi lenti. `Present` misura il lavoro di presentazione sul thread principale. Controlla il tempo GPU separatamente nel Profiler. Ripeti per individuare risultati instabili.
4. **F7** alterna Full HD e Leggera. La modalità Leggera usa due terzi delle dimensioni disponibili, con limite a 1280 × 720. La HUD resta alla risoluzione del gioco. Il cambio dura per la visita. Ripeti F8 a qualità costante. Verifica che camera, testi, aree di clic e posizioni di A2 non cambino.
5. In Profiler e Frame Debugger registra tempi CPU e GPU, allocazioni, memoria delle texture e del target, batch e passaggi effettivi. Per la memoria confronta il pacchetto precedente e quello Full HD a parità di target. Osserva primo ingresso, 20 secondi di idle, cammino, pausa, dialogo, cambi di presenza, uscita e rientri. Ripeti in build dove possibile e segnala i contatori indisponibili.

**Risultati tecnici B17.** Il confronto automatico usa oggetti Unity simulati e il codice C# della location. La tabella riporta operazioni richieste e stime della sola grafica della sala. I tempi del gioco sul PC del designer restano da misurare.

| Metrica | Prima | Con ottimizzazione |
| --- | ---: | ---: |
| Renderer creati | 106 | 8 |
| Scritture dei vertici e ricalcoli dei limiti per frame, media su 600 frame in idle con 4 comparse | 89,6 | 6 |
| Scritture dei vertici per frame in pausa stabile | 86 | 0 |
| Texture del pacchetto, stima senza mipmap | 70,2–78,1 MiB | 15,7–17,6 MiB |

Calcola i byte per tavola moltiplicando larghezza, altezza e byte per pixel, poi dividi per 1.048.576 per avere MiB. La stima usa 3 o 4 byte per pixel per il fondale e 4 per le sagome RGBA. Esclude target, HUD, overhead del driver e copie dell’Editor. Il risparmio teorico delle texture è circa il 77%. Non tradurlo in un aumento percentuale di FPS.

**Criterio per replicare.** Per ciascuna location conserva i dati prima e dopo e i passaggi ripetibili. Controlla la qualità delle occlusioni, l’assenza di doppie azioni, la stabilità del P95 e l’occupazione dopo più visite. Una riduzione di renderer o memoria può essere confermata separatamente. Se il vantaggio di fluidità è incerto, riportalo come da verificare e indaga il collo di bottiglia prima di estendere la tecnica.

### 9.7 Consegna, aggiornamenti e ripristino

- Consegna branch e commit del gioco, origine Factory, albero del pacchetto, versione, rapporto di sviluppo, limiti e procedura di prova. Registra esito funzionale, prestazioni e decisione sul merge in campi distinti. **Attendi l’autorizzazione al merge su `main`.**
- Per modificare arte o animazioni riparti dalla Factory, aggiorna la versione quando cambia il pacchetto, ricontrolla e rigenera il pacchetto Full HD dal nuovo commit approvato e ripeti la consegna. Controlla i file rimossi rispetto alla versione precedente. Se trovi modifiche locali nel pacchetto del gioco, esaminale prima della sostituzione. Evita aggiornamenti automatici dal sito o dalla testa di un branch.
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
| Gioco | Base, branch, commit, cartella embedded, confronto con l’export Full HD e hash dell’albero, configurazione, vista, UI e comandi di dominio |
| Ottimizzazione | Dimensioni e formati importati, costo memoria, quinte, gruppi e modalità di fusione, camera, comandi di verifica e risultati di equivalenza |
| Collaudo | Checkpoint, procedura, esiti automatici, Editor, Play, build e difetti aperti |
| Prestazioni | Dispositivo, risoluzione, tempi CPU e GPU, memoria, confronto con vista precedente, interventi da valutare |
| Decisioni | Esito del designer in gioco, rifiniture specifiche, metodo di ripristino e decisione separata sul merge |

[fhd]: https://github.com/JeffBamba/kingsmarchant/blob/codex/b17-integration-test/DEV_REPORT_0464.md
[report]: https://github.com/JeffBamba/kingsmarchant/blob/45dd448ac31a898ed7e4416262ecdd57e92aedde/DEV_REPORT_0462.md
[cases]: https://github.com/JeffBamba/kingsmarchant/blob/45dd448ac31a898ed7e4416262ecdd57e92aedde/DEV_REPORT_0461.md
[pkg]: https://github.com/JeffBamba/kingsmarchant/blob/codex/b17-integration-test/KingsMarchant/Packages/com.kingsmerchant.location.b17/package.json
[manifest]: https://github.com/JeffBamba/kingsmarchant/blob/codex/b17-integration-test/KingsMarchant/Packages/manifest.json
[lock]: https://github.com/JeffBamba/kingsmarchant/blob/codex/b17-integration-test/KingsMarchant/Packages/packages-lock.json
[asm]: https://github.com/JeffBamba/kingsmarchant/blob/codex/b17-integration-test/KingsMarchant/Assets/Presentation/KingsMarchant.Presentation.asmdef
[cfg]: https://github.com/JeffBamba/kingsmarchant/blob/codex/b17-integration-test/KingsMarchant/Assets/Presentation/Resources/B17/TavernInterior.asset
[config]: https://github.com/JeffBamba/kingsmarchant/blob/codex/b17-integration-test/KingsMarchant/Assets/Presentation/TavernInterior.cs
[prep]: https://github.com/JeffBamba/kingsmarchant/blob/codex/b17-integration-test/KingsMarchant/Assets/Presentation/GameApp.Preparation.cs
[app]: https://github.com/JeffBamba/kingsmarchant/blob/codex/b17-integration-test/KingsMarchant/Assets/Presentation/GameApp.cs
[view]: https://github.com/JeffBamba/kingsmarchant/blob/codex/b17-integration-test/KingsMarchant/Assets/Presentation/TavernInteriorView.cs
[adapter]: https://github.com/JeffBamba/kingsmarchant/blob/codex/b17-integration-test/KingsMarchant/Assets/Presentation/GameApp.TavernB17.cs
[art]: https://github.com/JeffBamba/kingsmarchant/blob/codex/b17-integration-test/KingsMarchant/Assets/Presentation/TavernArt.cs
[hall]: https://github.com/JeffBamba/kingsmarchant/blob/codex/b17-integration-test/KingsMarchant/Assets/Domain/Intel/TavernHall.cs
[scene]: https://github.com/JeffBamba/kingsmarchant/blob/codex/b17-integration-test/KingsMarchant/Assets/Scenes/main_scene.unity
