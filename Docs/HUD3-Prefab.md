# HUD 3.0 → prefab Unity → King's Merchant

**Avvio attuale della Factory.** Apri [Test_Runtime](../Assets/Scenes/Test_Runtime.unity) e premi Play per B06 → B05 → B17. Segui [le istruzioni del giro](Decisioni-B05-B06-B17.md#un-solo-play). Le sezioni sul pacchetto storico descrivono il collaudo precedente. Gli export storici richiedono la cronologia Git fino a `2db1afb` e Python 3.

**Factory · Solo `main` per tutte le location.** Segui [AGENTS.md](../AGENTS.md) e le [decisioni su B05, B06 e B17](Decisioni-B05-B06-B17.md). Le indicazioni sui branch di integrazione del gioco riguardano esclusivamente `JeffBamba/kingsmarchant`.

**Prima di lavorare sulla Factory** leggi [§ 5.1 · Authoring per ogni location](#51-authoring-per-ogni-location). I cinque requisiti valgono anche per gli ambienti futuri.

**Mercante 03 · 27 dicembre 2026.** Per il Mercante 03 nella Factory usa il **100% outdoor** e il **135% indoor**. La prospettiva 2,5D varia la statura lungo il percorso. Segui il [§ 6.1 · Scala del Mercante 03 per ambiente](#scala-del-mercante-03-per-ambiente) e registra le misure nel § 10. Il passaggio al gioco resta separato.

**Riferimento approvato · B17, 24 dicembre 2026.** Il designer ha provato in Unity la [versione 1.465][trial] e confermato le quattro ottimizzazioni. Per le prossime location applica le quinte a tutti i personaggi e adatta i parametri al nuovo ambiente. Il merge del gioco su `main` resta una decisione separata.

**Durante la lavorazione** consulta [quinte e occlusioni](#quinte-per-tutti-i-personaggi), [aggiornamento di un dettaglio del Master](#aggiornare-un-dettaglio-del-master), [export Full HD](#71-ottimizzazione-del-prefab-e-consegna-full-hd), [quattro ottimizzazioni](#72-le-quattro-ottimizzazioni-della-1465) e [confronto in Unity](#96-misura-le-prestazioni-prima-di-estendere-il-modello). Registra le scelte nella [scheda di consegna](#10-scheda-da-allegare-a-ogni-location).

| Fase | Cosa deve produrre Codex | Quando fermarsi |
| --- | --- | --- |
| HUD 3.0 · §§ 1–2 | Scheda dell’ID, Master approvato e sorgenti verificabili | Se mancano elementi, registra cosa manca e quali parti possono essere prodotte fedelmente |
| Factory · §§ 3–7 | Prefab autonomo, scena giocabile e verifiche su `main` della Factory | Consegna la prova al designer prima di intervenire sul gioco |
| Ottimizzazione · §§ 7.1–7.2 | Pacchetto di gioco Full HD, prove di equivalenza, profilo delle risorse | Se gli appoggi, le quinte, i riferimenti o le animazioni cambiano, correggi l’esportazione |
| Consegna · § 8 | Commit effettivamente provato, versione pacchetto ed esito della prova | Per l’integrazione usa la revisione approvata |
| Repo del gioco · § 9 | Pacchetto incluso, vista collegata ai dati di gioco, checkpoint e rapporto di verifica | Lascia il branch di test disponibile per la prova in Unity. Il merge richiede una decisione separata |

**Per replicare il processo**, compila subito la scheda del § 10. Sostituisci `<ID>` con il codice della location e `<id>` con lo stesso codice minuscolo. Usa i nomi già presenti nel progetto. Misura nella nuova scena camera, livelli, percorsi, capienza, azioni e UI. I valori e comandi di B17 descrivono soltanto la Taverna.

[Prova rapida](../B17.md) · [Prefab B17](https://github.com/JeffBamba/KingsM_prefabFactoryTest/blob/2db1afbcdf8e866a8701f1bd7118d721bd4b3906/Assets/B17/Prefabs/B17_Taverna.prefab) · [Confronto storico](https://github.com/JeffBamba/KingsM_prefabFactoryTest/blob/2db1afbcdf8e866a8701f1bd7118d721bd4b3906/Assets/FactoryTests/B17/Editor/Taverna.prefab) · [Indice delle sorgenti](../SourceArt/B17/README.md) · [B17 sul sito](https://kings-merchant-mvp5-workspace.ceruleandart.chatgpt.site/#luoghi/b17)

## 1. Identifica la consegna

| Oggetto | Riferimento B17 |
| --- | --- |
| Sito e revisione usata | King's Merchant — Slice MVP 5.0, versione 43, commit `2b2314402a27018688ef0245467326ba482095e3` |
| Location | **B17, Sala della Taverna**. La facciata B05 e il retro B18 hanno flussi distinti |
| Factory | `JeffBamba/KingsM_prefabFactoryTest`, branch `main` |
| Unity | 6000.6.3f1, URP 17.6.0. B17 storica usa Input System 1.20.0 e uGUI 2.6.0 |
| Consegna visuale | [Assets/B17](../Assets/B17), pacchetto `com.kingsmerchant.location.b17` versione 0.5.0, assembly `Kings.B17` |
| Prova locale | [Assets/FactoryTests/B17](https://github.com/JeffBamba/KingsM_prefabFactoryTest/tree/2db1afbcdf8e866a8701f1bd7118d721bd4b3906/Assets/FactoryTests/B17) e B17 storica. Eventi e dati fittizi valgono solo per la prova |
| Prima prova in Factory | [2d39eed8fb474024bde12c37fb289474c888e36a](https://github.com/JeffBamba/KingsM_prefabFactoryTest/tree/2d39eed8fb474024bde12c37fb289474c888e36a/Assets/B17) |
| Prima prova nel gioco | `JeffBamba/kingsmarchant`, `codex/b17-integration-test`, [45dd448ac31a898ed7e4416262ecdd57e92aedde](https://github.com/JeffBamba/kingsmarchant/commit/45dd448ac31a898ed7e4416262ecdd57e92aedde), DEV0462 · 1.462 |
| Factory della 1.465 | [Sorgenti e convertitore 132bb72d](https://github.com/JeffBamba/KingsM_prefabFactoryTest/tree/132bb72d564462cc98a4c8045086022bfacd80f0), pacchetto 0.5.0 |
| Prova approvata nel gioco | [DEV0465 · 1.465][trial], [commit 2e8ba56d](https://github.com/JeffBamba/kingsmarchant/commit/2e8ba56d160d513b6ecc4deb7d90453d97f7f0a6), branch `codex/b17-integration-test` |
| Consegna attuale | `KingsMarchant/Packages/com.kingsmerchant.location.b17`, 41 file nell’export Full HD. Albero Git `ddc1ce33e60a1c6436732471c810c70b619f9f35` |
| Provenienza | La prima prova 1.462 copiava 35 file direttamente dalla Factory. La 1.463 introduceva i gruppi e il limite al rendering. La [1.464][fhd] ha introdotto l’export Full HD. La 1.465 aggiunge le quattro ottimizzazioni e corregge l’ordine del tavolo |

Per ogni nuova location crea una scheda con ID, nome, pagina approvata, revisione del sito, Master, area giocabile, scala, camera, occlusioni, personaggi, azioni, condizioni di ingresso e uscita, dipendenze della scena e referente della prova. Registra separatamente cosa è stato controllato con script, cosa si è visto in Play e cosa è stato approvato. Un’immagine del sito approvata non implica che il relativo prefab sia già stato provato.

### Prima di produrre una nuova location

1. Leggi le istruzioni delle repository coinvolte. Registra base, branch e commit. Lavora direttamente su `main` della Factory. Per i riferimenti storici consulta il commit indicato nella consegna. Evita di trascinare modifiche estranee nella nuova location.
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
5. Mantieni un solo riferimento di composizione. Per B17 è [uhd/b17.avif](../SourceArt/B17/uhd/b17.avif), 3840 × 2160. La copia PNG di confronto è [Master.png](https://github.com/JeffBamba/KingsM_prefabFactoryTest/blob/2db1afbcdf8e866a8701f1bd7118d721bd4b3906/Assets/FactoryTests/B17/Art/Master.png). Prima di aggiornare gli asset confronta i pixel RGB decodificati. Due PNG con compressioni diverse possono avere hash diversi e pixel identici.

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
- Mantieni separati ambiente, arredi, figure, parti mobili, effetti, quinte e UI. La cameriera passa davanti al banco. Il tavolo sinistro copre tutti gli attori che passano dietro, inclusi A2 e la cameriera con il vassoio. Il ritratto di Tessa è un elemento del Canvas di prova.
- Mantieni la camera centrale in Factory e in partita. Il movimento del mouse cambia solo la selezione. Verifica che il fondale resti fermo mentre passano gli attori e sugli schermi ultrawide.
- I bagliori di B17 usano composizione Screen. Fuoco, scintille e lampade seguono sorgenti con fasi diverse. Il fumo rimane presso il camino. Con **L** si spengono i contributi animati. La luce già dipinta resta nel fondale.
- Controlla il risultato con post-processing disattivato. Per i sorgenti della Factory in Unity preserva dimensione massima 4096, scala NPOT disattivata, nessuna compressione e nessun mipmap per queste tavole. Colore sRGB per la pittura, canali lineari per la maschera. Mantieni l’alpha dell’atlante.

### Quinte per tutti i personaggi

**Una quinta nasconde tutto ciò che passa dietro la sua parte dipinta.** Definisci l’ordine nella scena, indipendentemente da chi è selezionato, da chi parla o dal numero di visitatori. Applica la stessa occlusione al protagonista, agli NPC, agli animali e agli oggetti che trasportano. Per le ombre a terra rispetta il piano di contatto. Mantieni visibili le parti che si vedono attraverso aperture e spazi fra le gambe dei mobili.

1. Sul Master individua piano di calpestio, percorsi e oggetti che li intersecano. Per ogni incrocio annota cosa resta sul fondo, cosa si muove e cosa deve coprire il passaggio. Includi almeno un fotogramma prima, uno durante e uno dopo l’incrocio.
2. Se una tavola contiene sia elementi lontani sia una quinta, separali lungo il bordo dipinto. Conserva UV, trasparenze, appoggi e parti ricostruite. Spostare l’intera tavola davanti agli attori rischia di coprire volti e mani con arredi lontani.
3. Disegna prima gli elementi lontani, poi gli attori con le loro parti e infine la quinta. In [Livelli.shader](../Assets/B17/Shaders/Livelli.shader) i trasparenti usano `ZTest Always` e `ZWrite Off`. Cambiare solo la profondità Z lascia invariato il loro ordine di composizione. Con parti separate verifica `sortingOrder`. Nei gruppi verifica anche la sequenza interna dei triangoli, che [Pack](../Assets/B17/Runtime/B17Batches.cs) costruisce ordinando le parti prima di accorpare i materiali consecutivi.
4. Se un percorso può passare anche **davanti** alla stessa quinta, registra esplicitamente le due zone e il punto di cambio. Sposta insieme le parti interessate e prova entrambi i versi. Per il tavolo sinistro di B17 tutti i percorsi attuali restano dietro. Evita eccezioni per singolo personaggio.
5. Se aggiungi un attore, una posa o un accessorio, aggiorna il relativo ordine e il test di regressione. Una parte disattivata, un cambio di cast o un caricamento non devono alterare la relazione fra la quinta e gli altri attori.

#### Caso B17 · tavolo sinistro

[BuildTables](../Assets/B17/Runtime/B17Merchant.cs) divide la traccia **82**, regione **66**. Usa le coordinate locali del ritaglio originale di **864 × 565** pixel, prima della riduzione Full HD. Il bordo passa per `(0,0) → (406,0) → (406,146) → (488,148) → (810,172) → (864,175)`. Se cambia il profilo del tavolo rimisura la linea, la zona da cui si ricava lo sgabello di A2 e l’appoggio della seduta. Una semplice variazione del colore del legno a parità di sagoma lascia validi i punti.

| Parte | Ordine logico in B17 | Risultato atteso |
| --- | ---: | --- |
| Sgabello di A2 e sgabelli distanti | 107 e 109 | Restano dietro A2, senza coprirne il volto |
| A2, altri attori e animali | Prima di 171 | Tutte le parti del corpo e gli accessori rispettano la quinta |
| Ombra della cameriera, traccia 83 | 168 | Resta sul pavimento dietro il mobile |
| Cameriera con vassoio, traccia 84 | 170 | Gonna, mani e vassoio vengono coperti dove si sovrappongono alla sagoma |
| Piano, candela e sedie vicine | **171** | Coprono sia A2 sia la cameriera, in movimento e da fermi |
| Bagliori successivi | 172–192 | Conservano la composizione luminosa prevista |
| Quinta inferiore, traccia 96 | 194 | Livello distinto dal tavolo, ultimo nel disegno |

In [B17Stage](../Assets/B17/Runtime/B17Stage.cs) l’ordine della quinta è `TableOrder = 2 * Waitress + 3`, con `Waitress = 84`. La cameriera è l’ultima figura della sequenza attuale. Se cambia l’ordine delle tracce, ricava di nuovo la posizione della quinta dopo l’ultimo attore interessato e prima degli effetti successivi. L’ordine **166** riproduce il difetto della 1.464 soltanto in `Reference1464`. Il profilo di gioco `Candidate` e il riferimento per le misure `Reference1464WithTable` usano **171**.

**Verifica di regressione.** Esegui `CheckTable` tramite [RenderChecks](../Tools/B17/RenderChecks/Program.cs) e confronta le mesh singole con i gruppi. In Play osserva A2 in andata, seduto, durante l’inversione e al ritorno. Ferma la cameriera al tavolo fra circa 6 e 8 secondi del ciclo ambientale. Controlla candela, vassoio, bordo, gambe, schienale, ombre e vuoti fra gli arredi, anche quando A2 è già seduto. Ripeti dopo un cambio delle presenze e da un salvataggio al tavolo.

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

L’esportatore controlla gli hash di `tavern-lab.jsx`, `b17-play.js`, `b17-guests.js`, `b17-hearth.js` e `b17-exchange.js` prima di eseguirne le funzioni di disegno. Se un hash cambia, esamina la differenza nella nuova revisione e adatta i ritagli e il lettore. Aggiorna gli hash solo dopo aver verificato il codice. Il comando produce una nuova cartella in `Temp/B17-…` e confronta i sei risultati con il progetto. Per i PNG confronta i pixel decodificati, per i due file `.bytes` confronta il contenuto binario. Non sovrascrive i file di lavoro.

Il campionamento a camera centrale e a +5 cm recupera le profondità. Ogni parte conserva rettangolo di atlante, trasformazione affine, alpha, tipo di composizione e profondità ai due estremi. L’atlante ha 168 regioni e misura 4088 × 2980. I dati contengono 301 campioni inclusi gli estremi, a 30 Hz, con 97 tracce. Il runtime interpola i movimenti e commuta le pose discrete senza fondere due ritagli differenti.

La verifica a parità di versione deve stampare sei righe **OK**. Per un aggiornamento intenzionale esamina ogni **DIFF**, confronta le immagini e le pose, poi sostituisci solo i file generati approvati nei rispettivi percorsi, mantenendo i `.meta`. La cartella temporanea contiene anche `groups.json`, `tiles.json` e `frames.json` per la diagnosi. Non inserirla nel progetto.

Per un’altra location crea un convertitore dedicato quando cambiano maschere, gesti o profondità. Riusa la struttura della verifica e del pacchetto. Il convertitore B17 è specifico della Taverna.

### Aggiornare un dettaglio del Master

Per un ritocco a una location già provata, identifica **la revisione approvata e il livello che produce i pixel nel gioco**. Il Master completo serve da riferimento e alimenta anche alcuni ritagli. Per B17 i sorgenti necessari comprendono i file in `public/` e i cinque moduli in `app/`. Nel convertitore attuale la grafica proviene da `SourceArt/B17/` nella Factory e il percorso del checkout del sito fornisce i moduli. Aggiorna i sorgenti della grafica prima di lanciare il convertitore sulla nuova revisione. La scena ricompone sorgenti distinte. Una modifica visibile nel solo `Master.png` della prova potrebbe mancare in partita.

| Ritocco B17 | Sorgenti e controlli |
| --- | --- |
| Parete o arredo fisso del fondale | Verifica `vuoto.avif`, le parti coperte in `retro.webp` e la selezione di `uv.png`. Controlla il risultato in `Sala.png` |
| Tavolo, candela, bancone o quinta inferiore | Verifica `arredi.avif`, maschere in `tavern-lab.jsx`, ritagli dell’atlante e pagina della quinta. Controlla il taglio del tavolo e le occlusioni in Play |
| Avventore, A2, cameriera o animazione | Identifica la sorgente effettiva fra Master, `scena.avif`, fotogrammi e moduli del rig. Verifica le pose coinvolte, le articolazioni e gli ancoraggi |
| HUD o testo dipinto sul riferimento | Verifica chi possiede il componente. La HUD del gioco e i dialoghi si aggiornano nella presentazione e nei contenuti del gioco |

Confronta l’elenco e gli hash delle sorgenti della location con l’ultima consegna. A parità di contenuto ignora i salvataggi di soli commenti. Se cambia il codice di un modulo, esamina la differenza prima di aggiornare gli hash attesi dal convertitore. Per un ritocco a ingombri invariati, rigenera in una cartella temporanea e verifica che la differenza compaia nel livello atteso e nella ricomposizione. Se è cambiato soltanto il riferimento, individua il livello mancante prima di consegnare. Se cambiano sagoma, camera, profondità, percorsi o rig, ricontrolla maschere, parti nascoste, articolazioni, quinte e pose coinvolte. Conserva i ritocchi specifici della Factory, inclusi il percorso di A2 e il taglio del tavolo.

Esegui il controllo dei sorgenti del § 4 e i controlli dei §§ 7.1–7.2. Distingui la verifica della revisione di partenza dal confronto con le variazioni intenzionali. Registra la revisione del sito, il commit Factory e l’albero del pacchetto del gioco. Usa il flusso di consegna esplicito. La procedura storica sotto descrive il pilota precedente al consolidamento.

#### Sincronizzazione delle modifiche grafiche B17

**Archivio del pilota 1.465.** La procedura in sette passi descrive la configurazione precedente. L’autorizzazione di allora copriva le sole variazioni di texture sui rami di prova. Non ricreare il branch della Factory e non reindirizzare automaticamente il pilota su `main`.

1. Nel progetto **Slice MVP 5.0** aggiorna il particolare del Master 4K e i livelli di produzione che lo rappresentano. Lavora sullo stesso allineamento e controlla la prova in pagina. Usa la tabella qui sopra e le istruzioni della B17 nel progetto del sito. Non pubblicare un riferimento isolato come se bastasse a cambiare la parete del gioco.
2. La build del sito calcola un identificatore SHA-256 sui 128 file originali e i cinque moduli, in ordine di percorso. Confrontalo con quello visualizzato in **Sincronizzazione Unity**. Bozze, note e commenti non creano una consegna. Per un nuovo contenuto serve **Approva** e poi **Salva modifiche**, anche se la precedente tavola era approvata. Vale anche l'approvazione salvata da TODO. Il server lega la decisione a quella revisione. La riapertura interrompe una consegna ancora in coda.
3. Il controllo orario, anche a pagina chiusa, usa il sito e le due connessioni GitHub private. Una revisione invariata esce senza commit. Il passaggio è asincrono. Lo stato della scheda distingue l'attesa, la Factory verificata e il gioco pronto. Verifica gli esiti tramite i link ai commit. Il collaudo iniziale registra l'allineamento al pacchetto 0.5.0 senza cambiare la versione 1.465.
4. [Il preparatore](../Tools/B17/sync.cjs) ricostruisce in una cartella temporanea la versione precedente dai blob Git e verifica i file Factory rispetto al branch. Elabora la nuova revisione solo se la scheda pubblicata corrisponde. Ripete export, verifica Python e conversione Full HD. Il confronto sui 41 file protegge anche GUID, dati dei movimenti, runtime, shader, prefab e quinte. Il controllo sui pixel confronta i valori RGB visibili con la precedente esportazione e blocca variazioni di alpha. Il controllo automatico non valuta la resa artistica in Play.
5. [L'adattatore GitHub](../Tools/B17/bridge.js) aggiorna solo gli originali interessati, i PNG 4K rigenerati, il manifest e [la registrazione della consegna](../Tools/B17/delivery.json) su `codex/b17-taverna`. Verifica il commit prima di consegnare a `JeffBamba/kingsmarchant` su `codex/b17-integration-test`. L'unica destinazione ammessa nel gioco è `KingsMarchant/Packages/com.kingsmerchant.location.b17/`. Per una nuova grafica incrementa la patch del pacchetto, per esempio 0.5.0 → 0.5.1. In questa prova di sole texture restano invariati build del gioco, codice, HUD, dialoghi, checkpoint e salvataggi.
6. Il processo ricontrolla l'approvazione e le teste dei branch prima delle scritture. Usa commit separati senza forzare i riferimenti. [Il servizio della scheda](../Tools/B17/service.js) registra gli esiti in ordine, con il commit di origine e l'albero Full HD verificato. Se il secondo passaggio si interrompe, riparti dal commit Factory. Con un pacchetto già presente completa solo la ricevuta mancante. Se la copia del gioco diverge, fermati e risolvi il conflitto senza sovrascriverla.
7. Per provare l'esito aggiorna il branch di test e ripeti il controllo visivo della zona ritoccata, di A2 e della cameriera dietro la quinta. Nessun merge automatico. Se cambiano formato, sagome, rig o coordinate, se manca il livello di produzione oppure se la conversione perde la modifica, ferma la consegna e prepara una nuova revisione da approvare.

**Manutenzione.** Il progetto del sito conserva le istruzioni operative in `scripts/b17/automation.md`. Usa le versioni fissate in `Tools/B17/package.json`, Python 3 con PyYAML e Git. I comandi `node --test Tools/B17/sync.test.cjs` e, nel sito, `node scripts/b17/check.mjs` esercitano i vincoli senza scrivere negli archivi remoti. La modalità `check` del processo riproduce gli export in un ambiente temporaneo. Per cambiare gli strumenti, controlla il diff e aggiorna in modo esplicito le impronte autorizzate.

## 5. Costruisci il prefab e la scena di prova

1. Crea una cartella per la location sotto `Assets/<ID>/`. Prepara `Art`, `Data`, `Prefabs`, `Runtime`, `Shaders` e un manifest di pacchetto. Per l’esempio vedi [package.json](../Assets/B17/package.json) e [Kings.B17.asmdef](../Assets/B17/Runtime/Kings.B17.asmdef). Usa nomi distinti per location diverse. Mantieni i GUID dei file spostati e genera nuovi GUID per i nuovi asset.
2. Crea una radice a posizione zero, rotazione identità e scala uno. Sotto la radice separa **Sala**, **Arredi**, **Personaggi** ed **Effetti**. Crea gruppi stabili per i soggetti che il gioco deve poter mostrare o nascondere.
3. Sul componente di presentazione assegna direttamente shader, texture, geometria e dati di movimento. Evita ricerche globali per nome. La B17 serializza 97 riferimenti di gruppo in ordine di traccia. Il runtime assegna l’ordine di disegno, incluse le eccezioni del tavolo. Più parti dello stesso corpo condividono il gruppo. Se cambi l’ordine, aggiorna insieme dati, riferimenti, codice e test.
4. Salva la radice come prefab regolare. Utilizza le scene Authoring e Runtime della [guida alle prove](Decisioni-B05-B06-B17.md). Per le prove isolate usa prefab di confronto in Editor. Posa la camera della scena e crea un oggetto esterno con il controller di prova. Assegna nel controller l’istanza, la camera, la texture del Master, la maschera HUD e lo shader dell’interfaccia. Non applicare al prefab le modifiche della simulazione.
5. Verifica le dipendenze in Unity. Le dipendenze della vista devono essere interne a `Assets/B17`. Genera la variante da distribuire come indicato ai §§ 7.1–7.2. Camera, AudioListener, input, Canvas, testi, fiducia e cronologia della prova restano fuori. Non serve Blender sul computer che esegue il gioco.

| File | Responsabilità |
| --- | --- |
| [B17Location.cs](../Assets/B17/Runtime/B17Location.cs) | Punto di ingresso. Cast, camera fissa, luci, anteprima e sincronizzazione della vista |
| [B17Playback.cs](../Assets/B17/Runtime/B17Playback.cs) | Stato visivo, tempi indipendenti, comandi e segnali di animazione |
| [B17Walk.cs](../Assets/B17/Runtime/B17Walk.cs) | Traiettoria di A2, appoggi dei piedi, orientamento, scala e abbassamento del bacino |
| [B17Merchant.cs](../Assets/B17/Runtime/B17Merchant.cs) | Articolazioni, stivali, ombre di contatto, seduta e separazione dei piani del tavolo |
| [B17Motion.cs](../Assets/B17/Runtime/B17Motion.cs) | Lettura dei formati V1–V3 e interpolazione dei campioni |
| [B17Stage.cs](../Assets/B17/Runtime/B17Stage.cs) | Volumi, piani, maschere, ordine e materiali temporanei. Li rilascia quando la location viene disattivata |
| [B17Batches.cs](../Assets/B17/Runtime/B17Batches.cs) | Gruppi consecutivi, ordine dei triangoli, visibilità e aggiornamenti selettivi |
| [B17Contours.cs](../Assets/B17/Runtime/B17Contours.cs) | Rettangoli generati per arredi e quinta inferiore, condivisi fra 4K e Full HD |
| [Sala.shader](../Assets/B17/Shaders/Sala.shader) e [Livelli.shader](../Assets/B17/Shaders/Livelli.shader) | Proiezione URP a camera fissa o dinamica e composizione dei piani trasparenti |
| [B17Director.cs](https://github.com/JeffBamba/KingsM_prefabFactoryTest/blob/2db1afbcdf8e866a8701f1bd7118d721bd4b3906/Assets/FactoryTests/B17/B17Director.cs) | Collega soltanto B17 storica a mouse, tasti, tocco e camera |
| [B17Hud.cs](https://github.com/JeffBamba/KingsM_prefabFactoryTest/blob/2db1afbcdf8e866a8701f1bd7118d721bd4b3906/Assets/FactoryTests/B17/B17Hud.cs) e [TavernSession.cs](https://github.com/JeffBamba/KingsM_prefabFactoryTest/blob/2db1afbcdf8e866a8701f1bd7118d721bd4b3906/Assets/FactoryTests/B17/TavernSession.cs) | Canvas e stato fittizio della prova. Da escludere dalla consegna al gioco |

Gli oggetti che vedi comparire sotto i gruppi durante l’anteprima sono temporanei. Per correggere una posa modifica il dato sorgente o il campionamento. Non salvare quei figli come ulteriori oggetti del prefab.

### 5.1 Authoring per ogni location

**Standard permanente della Factory dal 26 dicembre 2026.** Ogni nuova location deve fornire i cinque elementi della tabella. Applica la stessa regola alle revisioni di una location migrata. L’Authoring salvato è l’unica sorgente della composizione. Il Master approvato rimane il riferimento artistico. I passaggi storici che ricostruiscono una gerarchia e la sincronizzazione diretta di B17 non devono riscrivere l’Authoring né trasferire questi benchmark al gioco.

| Consegna obbligatoria | Quando è completa |
|---|---|
| Prefab Authoring | Gli elementi separati sono GameObject salvati, con nomi leggibili, pivot coerenti e parametri modificabili dalla Hierarchy e dall’Inspector. Riaprendo il prefab ritrovi le scelte manuali. |
| Guida integrata per la location | La radice presenta otto sezioni in italiano. Ogni sezione seleziona un oggetto reale, spiega componente, parametro, esempio, dipendenze, anteprima e rigenerazione. Aggiorna i riferimenti se cambia la gerarchia. |
| Prefab Runtime | La versione ottimizzata deriva dall’Authoring. Conserva posa, atlanti, sagomature, proiezione, ordinamento, effetti, interazioni e navigazione, compresi gli interventi del designer. |
| Strumento di rigenerazione | Il comando legge il prefab salvato, modifica solo una copia, conserva il GUID di destinazione e verifica il risultato riaperto. Lancia due export consecutivi e confronta dati e resa. |
| Collaudo | Confronta il riferimento, Authoring e Runtime. Verifica anche una variazione salvata e riaperta di arredo, luce e percorso. Registra immagini, azioni, incroci e misure hardware nel § 10. Indica esplicitamente le prove mancanti. |

#### Come editare B05 e B17

1. Apri **Kings → Factory → Authoring → Apri B05** oppure **Apri B17**. La radice del prefab contiene la guida. Espandi una sezione e premi **Seleziona**. Per ritornare usa **Torna alla guida** sul componente KM Element.
2. Premi **Mostra anteprima** e lavora nella vista Scene. Nel Quadro 4K un’unità locale corrisponde a un pixel, X verso destra, Y verso l’alto. Usa W, E e R per posizione, rotazione e scala. Per disattivare un elemento usa **Visibile**. I figli seguono il genitore. Lascia invariati il Quadro 4K, la radice e la camera. L’anteprima è una posa statica con il confronto dipinto di A2. **Aggiorna anteprima** applica i cambiamenti a richiesta. Al salvataggio la posa temporanea si chiude.
3. Salva il prefab con **Ctrl+S**. Per controllare la sorgente in Play apri `Assets/Scenes/Test_Authoring.unity`. Le modifiche alla sola istanza nella scena di prova restano locali. Applica prima al prefab quelle che vuoi conservare.
4. Nel prefab Authoring salvato premi **Genera Runtime**, poi **Verifica**. Ripeti per ogni location modificata. Apri `Assets/Scenes/Test_Runtime.unity` e premi Play. Confronta il risultato con Test_Authoring. Entrambe le nuove scene usano il collegamento esterno ↔ sala, con un solo Mercante 3D e il confronto F2.
5. Usa **R** per ripartire, **E** per entrare, sederti o parlare, **L** per confrontare le luci, **H** per nascondere le indicazioni e **Spazio** per fermare l’azione. Prova il passaggio della cameriera nei due versi, la seduta e lo scambio con Tessa. Confronta i bordi al 100% e l’intera inquadratura.

#### Oggetti e dipendenze

| Categoria | Esempio B05 | Esempio B17 | Cosa controllare |
|---|---|---|---|
| Architettura e camera projection | Tetto centrale e facciata | Finestre, archi, travi e botti | La mesh spostata mantiene il raggio del proiettore originale. Un grande spostamento può scoprire pixel mancanti. Verifica bordi, fondo e sovrapposizioni. |
| Arredi e oggetti | Tavolo esterno e bacheca | Tavolo sinistro e sgabello | Prova +12 in X. I figli portano con sé luci, sezioni o comandi associati. Usa materiali locali e texture con lo stesso schema UV. |
| Personaggi e animazioni | Lettrice, passanti, avventori, cavallo | Tessa, cameriera, avventori, gatto, menestrello | Regola la velocità e la fase delle tracce ambientali. La consegna e le prese restano legate al tempo di gioco. Mantieni intatti scheletro, clip e passo di A2. |
| Illuminazione e ombre | Lanterna ovest | Luce del camino | Sposta di 20 in X. Intensità, colore, raggio e contributo su A2 sono locali. Sulla radice sono disponibili ambiente, opacità e lunghezza delle ombre. La luce già dipinta resta nel fondale. |
| Effetti ambientali | Acqua, spruzzi e fronde | Fumo e braci | Verifica origine, velocità e opacità. Una modifica al camino sposta anche gli effetti figli. |
| Profondità e occlusioni | Stipiti e vasca | Tavolo, sedie e primo piano | Lo zero nel campo Ordine richiama l’ordine originale. Il tavolo sta a 171, A2 a 169 e il vassoio a 168 o 170. Il contatto della cameriera comprende la deviazione del percorso. |
| Percorsi, navigazione e interazioni | Lettrice, arco, soglia e Gazzettino | Cameriera, seduta, Tessa e ritorno | Sposta un punto intermedio di +12 in Y. Le deviazioni sono interpolate sopra le tracce approvate. Ogni sezione del pavimento ha una X, un bordo lontano e una profondità. I piedi devono rimanere nel corridoio. Muovi l’indicatore figlio per correggere il clic. |
| Esportazione del Runtime | B05_Authoring → B05_Runtime | B17_Authoring → B17_Runtime | Controlla la Console e riapri la scena di prova. Se la verifica segnala una differenza, correggi l’Authoring e rigenera. |

#### Contratto per le nuove location

Usa `Assets/FactoryTests/Locations/<ID>/<ID>_Authoring.prefab` e `<ID>_Runtime.prefab`. La guida e i comandi dei benchmark sono in `Assets/FactoryTests/FreeWalk/Editor`. Per una nuova location prepara i suoi volumi, le associazioni fra oggetti e tracce, gli atlanti, il profilo luminoso e il corridoio di movimento. Adatta l’accesso e il renderer alla location. Per un nuovo ID collega a **Vista specifica** sulla radice un componente che implementi `IKMView`. La sua anteprima deve essere rimovibile e il controllo del piano deve funzionare sia sulla sorgente sia sulla copia ottimizzata. Collega il renderer al piano restituito da `KMLayout.Read()`. Le calibrazioni e i canali dei due esempi sono specifici. Compila le otto sezioni di **Modifica la guida della location** e prova tutti i pulsanti con l’oggetto rinominato. Aggiungi un caso specifico ai test del nuovo ambiente.

Conserva i riferimenti ai dati artistici e ai canali sul prefab. Gli elementi della scena devono rimanere selezionabili anche quando condividono un atlante. Se una parte è già dipinta insieme a un’altra e deve muoversi in modo indipendente, separa sagoma, maschera e retro prima del collaudo. Un materiale diverso può richiedere un gruppo di disegno separato. Mantieni l’ordine fra i gruppi e controlla i costi reali. Con la camera fissa mantieni le varianti ottimizzate. Ricalcola i raggi solo per adattare i volumi editati.

I controlli di modifica restano nella sorgente. In Play i buffer di disegno e la posa animata sono temporanei. Non scrivere valori iniziali sui Transform dell’Authoring. Non modificare i file condivisi per una variante locale. Usa un materiale o una texture in copia. Gli strumenti di importazione possono preparare atlanti e tracce, senza ricreare la gerarchia del designer. Generazione, aggiornamento dell’anteprima e verifiche complete partono su comando. Evita scansioni del progetto all’apertura dell’Editor, alla ricompilazione, in OnValidate e al salvataggio.

#### Collaudo ripetibile dei due benchmark

- **Fuori da Unity** esegui `python3 Tools/Authoring/check.py` dalla radice con PyYAML e .NET 8. Legge gli asset YAML, controlla i collegamenti, esegue il compilatore con una gerarchia simulata per le traslazioni e confronta le sequenze di vertici, UV e colori. I tempi riguardano il processo di prova. Il test esclude rasterizzazione, ordinamento effettivo della GPU, importazione, rig 3D in Play e serializzazione nativa.
- **Su copie**, fuori da Play e da Prefab Mode, scegli **Kings → Factory → Authoring → 1 - Prova salvataggio e modifiche su copie**. Crea una cartella separata sotto `Assets/FactoryTests/KM_Prova_…`, cambia tavolo, luce e punto intermedio in entrambe le location, salva e rilegge le sorgenti, esporta due volte, salva e riapre la scena di prova. Il comando rimuove la scena temporanea e seleziona `Modifiche.prefab`. Usa **Authoring → Apri confronto su copie**. Elimina solo la cartella della singola prova quando non serve più.
- **In Play** misura Test_Authoring, Test_Runtime e la copia. In Test_Runtime e sulla copia premi F7 prima della misura. In ciascuna scena attendi Tripo 03 e scegli **Kings → Factory → Authoring → 2 - In Play misura e confronta la scena attiva**. Tieni visibile Game alla stessa risoluzione. Il giro usa passi di simulazione da 1/60 s, attraversa la porta, misura 240 frame per ambiente, controlla seduta, pergamena e ritorno. Scrive PNG e misure in `Library/KM-Authoring` e stampa lo scarto RGB in Console. Controlla anche i bordi a occhio, l’incrocio e le ombre. Ripeti in ultrawide iniziando dal riferimento. Un contatore non disponibile resta da misurare con il Profiler.
- **Consegna** con il resoconto della [prova Authoring](../Collaudo_Authoring.md). Solo dopo il riscontro del designer può essere autorizzato il passaggio successivo. Il Runtime 4K del laboratorio resta distinto dal pacchetto di gioco Full HD del § 7.1.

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

**B17 dipinta, percorso banco–tavolo.** I tempi seguenti riguardano il prefab originale ricavato dai ritagli del Master. Il sito v43 resta il riferimento per lo scambio al bancone. La conversione conserva le 97 tracce. Per il movimento libero in 3D usa il [§ 6.1](#61-personaggi-e-ambiente).

| Comando da fermo | Fase | Tempo dal comando | Risultato |
| --- | --- | --- | --- |
| Siedi | `WalkingToTable` | 0–5,3 s | A2 si stacca dal banco, percorre il corridoio in undici passi e si gira |
| Siedi | `SittingDown` | 5,3–6 s | Flette le gambe, abbassa il bacino e appoggia la mano al tavolo. Emette `Seated` |
| Alzati | `StandingUp` | 0–0,7 s | Si inclina, si solleva e libera il posto |
| Alzati | `WalkingToCounter` | 0,7–6 s | Torna al bancone e riprende la posa originale. Emette `AtCounter` |

- Usa i segnali oppure leggi lo stato. I tempi indicati valgono a percorso completo. Un comando opposto inverte il tragitto dal punto raggiunto. Pausa e ripresa conservano il passo. `RestorePose` serve per ingresso o caricamento, perché applica direttamente la destinazione.
- `TryPlayLetter()` durante uno spostamento prenota un solo scambio. Al rientro riparte l’orologio della pergamena. Il contatto avviene **5,3 secondi dopo l’arrivo al banco**. `Stand()` o `Sit()` espliciti cancellano la richiesta in attesa.
- In `B17Walk` misura gli appoggi nel quadro originale a 3840 × 2160. La curva del pavimento guida altezza, profondità e scala. Tieni fermo il piede di sostegno mentre l’altro si solleva. In `B17Merchant` il ginocchio deriva da bacino e caviglia. La borsa rimane sullo stesso fianco durante la rotazione.
- Se aggiorni l’atlante, controlla il corpo di A2 sulla traccia 61, la testa sulla 62 e il braccio sulle tracce 67–69. Rimisura i profili degli stivali e le articolazioni se cambia la sagoma. La traccia 82 contiene tavolo e sgabelli. Il taglio lungo il bordo posteriore mette gli sgabelli lontani dietro A2 e il tavolo davanti a tutti gli attori. La traccia 83 fornisce la sfumatura per le ombre dei piedi. Prova la visuale centrale. Il simulatore controlla separatamente gli offset estremi senza spostare la camera di gioco.
- Per ispezionare un passo nell’Editor usa le anteprime **To Table** e **To Counter**. Scorri da 0 a 6 s. L’anteprima non modifica lo stato della partita.

**Posti disponibili.** Ci sono quattro avventori dipinti e un posto per A2. Selezionare un altro interlocutore nella HUD cambia il colloquio. Per aggiungere altri posti definisci con il designer un punto di arrivo, un percorso, una posa e le occlusioni per ciascuno.

### 6.1 Personaggi e ambiente

#### Scala del Mercante 03 per ambiente

Per ogni nuova location scegli la scala di base in funzione dell’ambiente. All’aperto il Mercante lascia più spazio alla lettura della strada e dei percorsi. Negli interni la figura più grande rende leggibili i gesti e le interazioni ravvicinate fra tavoli, arredi e avventori. Il modello e il rig restano gli stessi.

| Ambiente | Scala visiva di base | Riferimenti |
| --- | ---: | --- |
| Outdoor · esterni | **100%** (× 1,00) | B06 Fuori le Mura e B05 davanti alla taverna |
| Indoor · interni | **135%** (× 1,35) | B17 nella sala della taverna |

Il 135% si calcola sulla scala originale al 100%. All’ingresso in B17 si usa il fattore dell’interno. Tornando in B05 si riparte dal fattore dell’esterno. Ricalcola sempre la scala dai valori di riferimento per evitare che i passaggi successivi sommino o moltiplichino gli aumenti.

**Prospettiva 2,5D.** La scala di base identifica l’ambiente. La quota dei piedi sul pavimento determina quanto il Mercante appare vicino o lontano. Calibra il primo piano e almeno un punto in profondità sul Master, confrontando il player con gli NPC e gli arredi sullo stesso piano. Riduci progressivamente la statura quando si allontana dalla camera e ripristinala al ritorno. Mantieni i piedi ancorati al pavimento e adatta l’ombra.

Nella [prova guidata B17 Taverna](../B17_C4.md) il Mercante parte al 135% e raggiunge il banco dell’ostessa con un fattore prospettico di 0,745. Al banco la scala risultante è **1,35 × 0,745 = 1,00575**, circa **100,6%** del riferimento originale. La sala rimane indoor per tutto il tragitto. Il valore 0,745 appartiene a questo percorso e va ricalibrato negli altri ambienti.

**Implementazione.** Applica [`WalkLighting.PlayerScale03(indoors)`](../Assets/FactoryTests/FreeWalk/WalkLighting.cs) una sola volta al pivot del Mercante. Nel movimento libero `ActorProfile.HeightAt` incorpora già la profondità. Nella prova guidata la calcola `C4Stage.Approach`. Usa un solo calcolo della prospettiva per percorso e conserva le regolazioni dell’Authoring. Lascia invariati camera, Master, scala degli NPC, rig, velocità e cadenza della Walk D a 1,2×.

**Confronto storico A2.** I dati della revisione A2 che seguono servono a riprodurre la prova precedente. Per il Mercante 03 usa la tabella sopra e il [collaudo B05 ↔ B17](../Collaudo_B05_B17.md).

**Scena di riferimento A2.** La prova storica è documentata alla revisione `894c288`. Segui il [collaudo B05 ↔ B17][a2-test]. Per riprodurre esattamente il movimento del Mercante usa i [sorgenti FreeWalk della revisione 1daa8c7][a2-code]. In Play verifica la dicitura **Tripo 03**. Con **F2** confronta il rig dipinto nella stessa posizione. **Errore 3D** indica un problema di importazione o di configurazione. Risolvilo prima di valutare il passo.

#### Cosa riusare per A2

Mantieni una sola istanza visibile di A2 e un solo controllo del movimento tra gli ambienti. La location fornisce pavimento, accessi, destinazioni, luci e quinte. Un cambio di interlocutore, pannello o situazione nello stesso ambiente mantiene il prefab e la posa. Per una scena senza movimento libero applica i controlli visivi pertinenti e conserva la regia prevista.

| Componente | Impostazione di riferimento | Controllo in scena |
| --- | --- | --- |
| Rig e importazione | `KM_Factory_MercanteA2.fbx`, Generic, un solo scheletro per `walk`, `relax` e `wait`. Conserva `Pipe` e `Pouch`. Usa il materiale assegnato dalla Factory | Valuta la prima posa prima di mostrare A2. Anche entrando dalla porta deve apparire già in passo, senza posa a T o doppioni |
| Camminata 03 | 4 appoggi in 64 intervalli a 30 fps, 65 campioni compresi gli estremi. Un ciclo dura 2,133 s, un passo 0,533 s. A piena andatura sono **112,5 passi/min** | Prova le otto direzioni, le curve e l’inversione. Il piede in carico resta sullo stesso punto. Bacino e spalle accompagnano il cambio di peso |
| Idle 02 | Da fermo alterna `relax` di 8 s e `wait` di 16 s sulla posa comune. Mantieni respiro, sguardo, ricerca nella borsa e pipa. La lettura del documento dura 4,8 s ed è un gesto separato | Osserva un ciclo completo. Interrompi durante una boccata e riparti. Sul 3D aggiungi solo il fumo delle due espirazioni, perché pipa e borsa sono già animate nel rig |
| Transizioni | Ingresso nel passo in 112 ms, uscita in 165 ms. Inizia il movimento all’input e sfuma la posa precedente. Usa la rotazione continua del modello e conserva l’orientamento all’arresto | Verifica partenza da fermo, clic vicino, cambio di direzione, arresto e ripresa. Escludi scatti di testa, accessori sospesi e passi sul posto |

**Sincronizza appoggi e spostamento.** In `WalkTrial` e `TripoMotion` usa lo stesso fattore di scala all’inizio di ogni aggiornamento. Misura il percorso sul pavimento, correggendo la pendenza del corridoio e lo scorcio della profondità. Normalizza le diagonali. A ogni aggiornamento aggiungi alla fase la distanza percorsa divisa per la lunghezza del ciclo alla scala corrente. A fine ciclo conserva la frazione residua. La fase rallenta con l’arrivo e si ferma a distanza nulla.

In questa prova il ciclo percorre 1,476 unità del rig. Con inclinazione di 15° e statura di riferimento di 480 px corrisponde a circa 346,6 px/s sul piano di riferimento. Usa la statura locale per ricavare la velocità. Sui quattro scalini di B05 sincronizza un appoggio per gradino in entrambi i versi. Per altre scale misura il numero e la posizione delle alzate.

**Mescola le pose una sola volta.** In `TripoPlayer` il motore governa lo spostamento con `applyRootMotion = false`. Misura e compensa la traslazione orizzontale residua del ciclo importato, preservando il movimento verticale e laterale del bacino. Campiona le tre clip con un solo `PlayableGraph` manuale. Assegna a `walk` il peso del movimento e ripartisci il peso residuo fra i due idle. Applica poi le correzioni di seduta e presa in `TripoPose`. In pausa congela anche accessori, fumo e tempi secondari.

**Interazioni.** Un clic lontano porta A2 al punto scelto. A distanza utile mostra **Premi E per interagire** e accetta E o il clic vicino. All’arrivo attendi la conferma. Ingresso, seduta e scambio hanno priorità sugli idle. Per un contatto sincronizza mani e oggetto sul tempo dell’azione. In B17 la mano raggiunge la pergamena a 5,3 s dall’inizio dello scambio. Un’interruzione rilascia la posa senza ripetere l’azione al rientro.

#### Cosa calibrare in ogni prefab

1. **Scala e prospettiva.** In `WalkLighting` definisci un `ActorProfile` per pavimento con almeno due coppie ordinate di quota dei piedi e statura nel quadro del Master. Interpola fra i riferimenti. Confronta A2 con un NPC alla stessa profondità e con un elemento fisso. Nel Master 4K di B17 A2 misura 483 px al banco e 565 accanto alla cameriera di circa 539 px. In B05 passa da 321 px sulla soglia a 383 alla base degli scalini. Rileva le misure di ogni nuova location.
2. **Luce e contrasto.** Prendi come riferimento il Mercante durante lo scambio della pergamena in B17. Confronta volto, bordo del cappello, veste e stivali prima, durante e dopo il gesto. Mantieni lo stesso profilo per tutte le direzioni, per il passo e per gli idle. Imposta ambiente, temperatura, contrasto e sorgenti con posizione, raggio e intensità locali. In `Tripo.shader` il colore e le normali rispondono alla luce calcolata in base alla posizione. Verifica sia la luce calda interna sia la luce esterna.
3. **Ombra e profondità.** Proietta il contatto sotto ciascuna suola e attenualo al distacco. Usa le articolazioni e la direzione luminosa per l’ombra morbida del corpo. In B05/B17 la genera `ActorShadow`. Ordina gli incroci sulle posizioni a terra, mantenendo l’ordine precedente entro una fascia di tolleranza di 5 px nel test 4K. Controlla in entrambi i versi [quinte, oggetti e ombre](#quinte-per-tutti-i-personaggi), incluso il vassoio. Verifica che la geometria opaca lasci spazio alla figura e agli accessori.
4. **NPC.** In `Rig/Performance.cs` assegna tempi individuali. Alterna preparazione, gesto deciso, breve tenuta e rilascio. Sincronizza mano, boccale e volto e lega il passo di chi serve alla distanza percorsa. Al tavolo vicino ad A2 sospendi gradualmente il gesto, sfalsa gli sguardi e riprendi dalla fase sospesa. Nel test la presenza minima è 180 ms, i ritardi sono 30–110 e 250–510 ms e l’attenzione dura 1,3–2,9 s. Per ripetere la reazione servono uscita, rientro e almeno 4,8 s dal primo avvio. Lascia attivi gli altri tavoli.
5. **Luci ed effetti.** In `Rig/LightRhythm.cs` varia una sorgente alla volta con una sequenza ripetibile e indipendente dai fotogrammi. Il test seleziona una fiamma ogni 3,65 s con ritardo variabile. Distingui la risposta di finestra, lanterna, camino e lampadario. Alterna ampiezza e direzione del fumo. All’esterno verifica lo scorrimento dell’acqua, la risposta delle fronde al vento e l’entrata e uscita dei passanti dietro le quinte. Controlla a inquadratura intera che il singolo evento si legga senza far pulsare la stanza.

#### Verifica di una nuova location

- **Mercante 03.** A scena intera confronta la stessa posa in primo piano e al punto d’interazione. Ripeti due volte ingresso e uscita, per esempio B05 → B17 → B05. Verifica che il player recuperi la scala iniziale alla stessa quota, che il piede in appoggio resti a terra e che cappello, mani e ombra rispettino le quinte e il banco.
- **Fuori da Unity.** Su `main` della Factory esegui `dotnet run -c Release --project Tools/FreeWalk/FreeWalkChecks.csproj` per il movimento B05/B17. Per il solo modello storico A2 in `SourceArt/FreeWalk/A2` esegui `blender --background --factory-startup --python-exit-code 1 --python Tools/FreeWalk/check-tripo.py`. Per il nuovo ambiente aggiungi casi specifici per accessi, percorsi, pendenze, incroci, azioni e rientro. Confronta la cadenza a piena andatura a 24, 30, 60, 120 e 165 Hz.
- **In Play.** Ripeti ingresso, otto direzioni, arresto, idle interrotto, interazione, uscita e rientro. Osserva per almeno 30 s ogni ambiente con luci attive e confronta la stessa posizione con **L**. Usa **R** per ripetere e **Spazio** per esaminare appoggio e presa. Controlla il quadro intero e il dettaglio a 1:1, in 16:9 e ultrawide. Annota posizione, direzione e tempo dal reset per ogni difetto.
- **Prima della consegna.** Registra separatamente controlli automatici, riscontro del designer, misure CPU/GPU, memoria e build nel [§ 10](#10-scheda-da-allegare-a-ogni-location). Riusa rig, materiali e grafo tra gli ingressi. Verifica che dopo più passaggi resti una sola istanza del player e che le risorse vengano rilasciate all’uscita dal test. Mantieni `Assets/FactoryTests/FreeWalk/Resources`, comandi e confronto F2 nella Factory. L’integrazione nel gioco richiede una decisione separata.

[a2-test]: ../Collaudo_B05_B17.md
[a2-code]: https://github.com/JeffBamba/KingsM_prefabFactoryTest/tree/1daa8c760293789dccd1eca86247d8e1c168548a/Assets/FactoryTests/FreeWalk

## 7. Collauda in Factory

### Controlli ripetibili fuori dall’Editor

Con Python 3 e PyYAML verifica file, riferimenti, separazione, campioni e geometria. Con .NET SDK 8 puoi eseguire le prove della logica senza Unity.

```sh
python Tools/B17/verify.py
dotnet run --project Tools/B17/Checks/B17Checks.csproj
```

Le prove simulano 24, 30, 60 e 144 fps. Verificano continuità del percorso, appoggi, direzione, ordine dei segnali, comandi duplicati, pausa, inversione, coda della pergamena, salto di più fotogrammi e caricamento di una posa. Il progetto di test usa gli stessi file C# del prefab e della sessione di prova. Non serve installare questi strumenti per premere Play.

### Controlli in Unity

Per la prova storica consulta la [procedura originale](https://github.com/JeffBamba/KingsM_prefabFactoryTest/blob/2db1afbcdf8e866a8701f1bd7118d721bd4b3906/Docs/HUD3-Prefab.md). Su main usa **Kings → Factory → Verifica quattro scene**, poi Play in Test_Runtime e F8 per la Sala A.

| Prova | Risultato da ottenere |
| --- | --- |
| I e almeno due cicli completi | Ambiente animato, nessuna pergamena automatica, nessuna UI sovrapposta |
| T ripetuto a metà azione | Una sola consegna. Movimento di cameriera, gatto e luci continuo |
| Clic sul tavolo, poi Alzati | A2 percorre tutta la sala, si siede e apre il dialogo. Alzati chiude il dialogo e riporta A2 al banco. Una sola sagoma visibile |
| H, Spazio durante il passaggio a sinistra della cameriera, Spazio per riprendere | Tavolo, candela e sedie davanti a tutti. Controlla gonna, vassoio, ombra, piedi di A2 e varchi tra gli arredi. Ripeti con A2 seduto |
| E, 3 a metà cammino, E, T | Cambio di direzione dalla posizione raggiunta e rientro prima dello scambio |
| G e Spazio | Presa leggibile al centro. La ripresa non ripete il contatto |
| R, boccale, prima scelta, rilettura | Il test assegna due punti di Fiducia una sola volta. La sola animazione non assegna punti |
| Master, confronto, HUD, pausa | Nessuna deriva della HUD e nessun salto al ritorno dalla pausa |
| 1920 × 1080, 3840 × 2160 e ultrawide | Rapporto 16:9 preservato, clic allineati e bande esterne corrette nella scena di prova |
| Disattivazione e riattivazione della location | Nessun doppio gruppo di renderer. Riapertura coerente dopo aver riassegnato lo stato |
| Profiler sul PC di destinazione | Misura caricamento, memoria texture, chiamate di disegno e allocazioni a regime. Registra i risultati prima di scalare ad altre location |

Se vedi una schermata nera controlla Console, collegamento alla camera e riferimenti del componente. Se i materiali sono rosa controlla pipeline URP e shader. Se la figura scivola rispetto al banco controlla focale, scala e profondità. Se il gesto riparte dopo ogni risposta, verifica che il chiamante non ricrei la location durante il refresh.

### 7.1 Ottimizzazione del prefab e consegna Full HD

**Decisione per B17.** La Factory conserva il Master e i dati di lavorazione 4K. Per il gioco genera un pacchetto Full HD completo. Il pacchetto **0.5.0** mantiene la camera fissa e le quinte, separa la HUD dal rendering della sala e distribuisce solo le texture ridotte. Applica anche le [quattro ottimizzazioni confermate](#72-le-quattro-ottimizzazioni-della-1465) quando prepari e verifichi il pacchetto.

#### Definisci cosa conservare

1. Prima della modifica registra commit, scena, camera, versione del pacchetto e stato del dominio. Usa un fotogramma di riferimento per l’idle, uno con l’attore in cammino e uno con l’attore dietro una quinta. Per la Taverna includi il tavolo, le gambe, la cameriera, la presa della pergamena, la luce del camino e il bordo inferiore.
2. Mantieni in Factory il Master nativo, il fondale ricostruito e l’atlante ad alta risoluzione. Genera sempre dai sorgenti della revisione scelta. Ridurre due volte lo stesso PNG degrada l’immagine.
3. Distingui tre grandezze. **Dimensioni dei file importati** per la memoria delle texture, **dimensioni della RenderTexture** per il costo del rendering e **risoluzione della HUD** per testi e input. Ridurre solo il target lascia caricate le immagini originali. Una scena Full HD su un monitor 4K deve conservare testi alla risoluzione del gioco.
4. Dimensiona la grafica rispetto alla massima dimensione visibile in scena. Per uno zoom futuro misura prima l’ingrandimento effettivo dei soggetti. Se occorre dettaglio aggiuntivo, valutalo sui singoli soggetti interessati. Conserva l’originale intatto in Factory.

#### Riduci il lavoro per fotogramma

- **Camera.** Per B17 mantieni `Parallax` disattivato, senza oscillazione, collegamento al puntatore o zoom. Il mouse e il tocco servono alla UI e alla selezione. Mantieni profondità e punti di appoggio. Una futura regia va comandata dalla presentazione del gioco e verificata contro i margini ricostruiti.
- **Quinte.** Rispetta l’ordine di disegno approvato per la location. Applica la [regola per tutti gli attori](#quinte-per-tutti-i-personaggi). Accorpa solo sequenze consecutive con stesso materiale, texture e modalità di fusione nello stesso spazio locale. Mantieni separati i tratti interrotti da fumo o bagliori. Conserva la sequenza dei triangoli dentro ciascuna mesh. La quinta inferiore della B17 è distinta dal tavolo di sinistra.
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
| `Data/Movimenti.bytes` | Versione 1, coordinate originali | Versione 3, regioni rimappate e colonne compatte senza perdita |
| `Data/Proiezione.bytes` | Volumi e profondità | Identico byte per byte |
| `Runtime/B17Contours.cs` | Sagome generate in coordinate locali 4K | Stesse sagome, con UV delle pagine Full HD |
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

In [B17Motion.cs](../Assets/B17/Runtime/B17Motion.cs) ogni rettangolo UV è normalizzato rispetto alla propria pagina. Il passaggio V1 → V2 rimappa le regioni. Il passaggio V2 → V3 compatta i canali dei movimenti senza quantizzazione. I 29.197 record di posa continuano a usare lo spazio del Master 3840 × 2160. Conserva geometria, focale, scala, ancoraggi, tempi, coordinate del tavolo e articolazioni di A2. Dimezzare anche le coordinate di movimento produrrebbe uno spostamento della scena.

#### Verifica la consegna prima e dopo il trasferimento

Passa come ultimo argomento la cartella completa stampata dall’esportatore. Dopo l’integrazione ripeti il controllo sul pacchetto presente nel gioco. Dai due checkout, il secondo comando rigenera una copia temporanea e confronta inventario e contenuto di ogni file.

```sh
dotnet run -c Release --project Tools/B17/RenderChecks/RenderChecks.csproj -- --fhd "<cartella-pacchetto-generato>"
node Tools/B17/build-fhd.cjs --verify "../kingsmarchant/KingsMarchant/Packages/com.kingsmerchant.location.b17"
```

- [RenderChecks](../Tools/B17/RenderChecks) verifica le dimensioni, le pagine, i rettangoli UV, l’assegnazione della quinta, la proiezione e le pose. Per ciascuna risoluzione confronta le parti singole, il riferimento a gruppi con tavolo corretto e il profilo ottimizzato su 6.576 fotogrammi simulati. Controlla vertici, colori, fusione e sequenza dei triangoli. La corrispondenza delle UV va valutata all’interno della stessa risoluzione. Fra risoluzioni diverse la posizione nell’atlante cambia.
- In Play confronta appoggi, mani, capelli, aloni, candele, ritaglio del tavolo e bordo in primo piano a dimensione reale. Prova cambio qualità, interruzione, uscita, rientro e caricamento al tavolo. Un confronto di buffer C# lascia da controllare il rendering effettivo sul dispositivo.
- Se compare una sagoma sbagliata, confronta insieme PNG, tabella delle regioni e versione del lettore. Se sparisce la quinta, verifica GUID, pagina 1, traccia 96, clamp e materiale dell’ultimo gruppo. Se i personaggi sono spostati, controlla spazio del Master, scala e ancoraggi. Se le texture occupano ancora memoria da 4K, verifica nella build da dove vengono caricate e cerca riferimenti duplicati o texture di confronto.
- Per un’altra location genera l’inventario dei livelli reali, misura i loro ingombri e definisci un convertitore dedicato. I sette gruppi, la regione 70, le dimensioni dell’atlante e i numeri delle tracce valgono per la B17. Registra eventuali eccezioni nella scheda della location.

### 7.2 Le quattro ottimizzazioni della 1.465

Il designer ha confermato queste quattro ottimizzazioni dopo la prova in Unity della [1.465][trial]. Usale come riferimento per le prossime location e documenta dove sono applicabili. Per ogni ambiente ricava sagome, frequenze, punti di riposo e camera dai suoi dati. Conserva le [quinte per tutti i personaggi](#quinte-per-tutti-i-personaggi) anche quando si usa il percorso di rendering più semplice.

| Intervento | Dove si applica | Verifica decisiva |
| --- | --- | --- |
| Sagomatura | Superfici statiche con ampie zone trasparenti | Ogni campione visibile e il margine del filtro restano coperti, senza doppia composizione |
| Riuso delle pose | Parti ferme tra un comando e il successivo | Il movimento riprende dalla posa corrente. Dettagli animati ed eventi continuano normalmente |
| Compressione senza perdita | Canali costanti del file dei movimenti | La ricostruzione riproduce i dati originali bit per bit |
| Variante shader a camera fissa | Inquadratura centrale senza movimenti | Proiezione e UV rimangono allineate. Il percorso dinamico rimane verificabile |

#### 1. Sagomare le superfici trasparenti

**Obiettivo.** Riduci i frammenti da elaborare lasciando intatte le texture, le trasparenze parziali e l’ordine della scena. Il ritaglio del tavolo per le occlusioni e la sagomatura delle due superfici qui sotto svolgono compiti diversi.

1. In [compact.cjs](../Tools/B17/compact.cjs) seleziona piani con texture RGBA, fusione alpha ordinaria e moltiplicatore di opacità unitario (`alpha = 1`). Verifica che la posa sia identica in tutti i 301 campioni, gli assi siano allineati allo schermo, la profondità sia uniforme e le dimensioni siano coerenti tra le due risoluzioni. Escludi elementi con variazioni procedurali di posa o di sagoma, anche se la traccia campionata risulta costante.
2. Esamina una griglia di **16 × 16 texel Full HD**. Conserva un blocco se almeno un valore alpha è diverso da zero nella versione ridotta **o** in quella originale. Allarga la ricerca di **2 texel Full HD** e **4 texel 4K** intorno al blocco per proteggere il filtro bilineare. Ritaglia il controllo ai limiti della regione. Mantieni i bordi morbidi senza soglia di opacità. Se cambiano filtro, mipmap, zoom o rapporto di scala, ricalcola il margine e ricontrolla la copertura.
3. Unisci i blocchi contigui di ogni riga. Estendi un rettangolo nella riga successiva solo se gli estremi orizzontali coincidono. Verifica assenza di sovrapposizioni e copertura di ogni texel con alpha e del suo margine. Un triangolo sovrapposto in una zona semitrasparente la colorerebbe due volte.
4. [build-fhd.cjs](../Tools/B17/build-fhd.cjs) genera [B17Contours.cs](../Assets/B17/Runtime/B17Contours.cs) in coordinate locali del Master, con limiti destro e inferiore esclusi. `B17Stage.Contour` costruisce i vertici e le UV una volta, con gli stessi materiali, profondità, colore e ordine. I rettangoli restano nei gruppi esistenti. Non occorre rendere le texture leggibili dalla CPU.
5. Se l’export si ferma con `Refresh Factory B17Contours.cs`, esamina il file generato nel percorso indicato e la modifica dell’alpha. Se attesa, aggiorna **solo** il corrispondente sorgente generato della Factory conservandone il `.meta`, quindi ripeti export e test. La cartella della generazione interrotta è incompleta. Se il livello è diventato mobile, togli la sagomatura da quella traccia e adatta generatore, runtime e test.

| Livello B17 | Traccia / regione | Ritaglio Full HD | Rettangoli | Posizioni trasparenti escluse |
| --- | --- | --- | ---: | ---: |
| Arredi | 6 / 6 | 986 × 232 | 13 | 171.568 |
| Quinta inferiore | 96 / 70 | 1920 × 369 | 31 | 342.896 |
| Totale | | | 44 | **514.464** |

A 1920 × 1080 e camera centrale il conteggio somma le posizioni evitate nei due livelli. I triangoli dei due livelli passano da **4 a 88**. I renderer della sala rimangono **8**. Controlla il costo GPU sul dispositivo e verifica giunzioni, aloni, candele e bordo inferiore anche in modalità Leggera. Il numero di posizioni escluse non misura il guadagno di FPS.

#### 2. Riutilizzare le pose a riposo

**Obiettivo.** Evita il calcolo articolare ripetuto e l’interpolazione dei canali invarianti. Mantieni frequenza, fotogrammi, durata e segnali delle animazioni.

- [B17Motion](../Assets/B17/Runtime/B17Motion.cs) memorizza le pose delle tracce interamente costanti. [B17Stage.Present](../Assets/B17/Runtime/B17Stage.cs) distingue una scena identica in pausa, un attore a riposo e una singola traccia statica. Con i gruppi attivi, una scena identica può saltare l’intera presentazione.
- Nel profilo `Candidate` a gruppi, riusa `cachedWalk` dopo la prima presentazione solo agli estremi `SeatProgress = 0` o `1` con progresso e direzione `Returning` invariati. Per riusare l’articolazione deve coincidere anche il cast. A ogni passo o inversione ricalcola piedi, ginocchia, braccia, busto e ombre.
- Al banco continua il campionamento dell’idle e dell’eventuale scambio. Da seduto [DrawMerchant](../Assets/B17/Runtime/B17Merchant.cs) conserva le gambe, le due ombre di contatto, il busto e le braccia. La testa segue ancora il tempo del banco. Su **600 fotogrammi** dopo l’inizializzazione della seduta, i calcoli delle ginocchia scendono da **1.200 a 0**. Durante il cammino il test richiede due calcoli per ogni fotogramma in transito.
- Per saltare una traccia costante devono coincidere anche posizione dell’occhio, presenze, fumo e intensità luminosa. Escludi dal salto il lampadario, le tracce 58 e 86 con oscillazione procedurale, le parti del player e la pergamena. Per una nuova location censisci gli effetti applicati dal codice dopo la lettura delle tracce.
- Verifica pausa con cambio di posa, sparizione e ritorno di un attore, ripristino da salvataggio, comando inverso, cambio profilo durante un passo e scambio richiesto mentre A2 rientra. I segnali di arrivo e contatto devono scattare una volta sola. Conserva `Playback` quando ricrei le mesh. Alla prima presentazione ricostruisci i dati necessari.

#### 3. Comprimere i movimenti senza perdita

**Obiettivo.** Conserva i valori originali a 32 bit. Distribuisci un solo file dei movimenti nel pacchetto del gioco.

| Formato | Uso | Struttura |
| --- | --- | --- |
| V1 | Factory | Atlante di lavorazione 4K e campioni completi |
| V2 | Tabella intermedia Full HD e riferimento 1.464 | Regioni rimappate su due pagine e campioni completi |
| V3 | Gioco dalla 1.465 | Regioni Full HD, maschere per traccia e colonne compatte |

1. `encode` in [compact.cjs](../Tools/B17/compact.cjs) parte dalla tabella V2 normalizzata. I sei valori iniziali sono identificativo `0xB170`, versione, frequenza, campioni, tracce e regioni. Aggiorna la versione a 3, conservando i 168 rettangoli con pagina, x, y, larghezza e altezza. L’intestazione con la tabella occupa **3.384 byte**.
2. Per le **97 tracce**, confronta i bit di ciascuno degli **11 campi** attraverso tutti i **301 campioni**. I campi identificano regione, fusione, opacità, origine XY, due vettori XY e profondità sinistra e destra. Per ogni traccia il bit `k` di una maschera a 16 bit vale 1 se il campo `k` è costante. Il lettore richiede una fusione costante per traccia. Le 97 maschere occupano **194 byte**. Scrivi in ordine di traccia e campo, con byte meno significativo per primo.
3. Per ogni campo costante scrivi un solo valore. Per gli altri conserva tutti i campioni. In B17 **662 dei 1.067 canali** sono costanti e **405** variano. Il file passa da **1.288.052 a 493.846 byte** (−61,7%). La dimensione V3 si verifica con `3384 + 194 + 4 × (662 + 405 × 301)`. Il dato riguarda il file dei movimenti. Misura separatamente memoria residente e caricamento.
4. [B17Motion](../Assets/B17/Runtime/B17Motion.cs) controlla intestazione, maschere, lunghezze e limiti delle pagine. Il profilo B legge direttamente le colonne. Un indice positivo o nullo punta al primo campione variabile. Per i campi costanti il lettore conserva il complemento bit a bit dell’indice e legge un solo valore. I profili di riferimento ricostruiscono la tabella V2 in memoria per la diagnosi. Mantieni interpolazione, cambio discreto del ritaglio e salti delle particelle, senza interpolare una scintilla fino al punto di ripartenza.
5. Con la prova `--fhd` di RenderChecks confronta il blocco di pose ricostruito con i sorgenti, verifica le UV sulle pagine corrette e confronta le pose campionate a 120 Hz con la versione densa. Rifiuta file troncati, maschere non valide, dati in eccesso e pagina della quinta mancante. Se cambia il rig, ricalcola i conteggi e aggiorna le aspettative motivate del test insieme al formato e al lettore. Conserva la revisione precedente come riferimento.

#### 4. Usare la variante dello shader a camera fissa

**Obiettivo.** Conserva il proiettore, le profondità e le zone ricostruite. Il percorso fisso evita il calcolo della compensazione laterale per ogni frammento.

- [B17Location](../Assets/B17/Runtime/B17Location.cs) seleziona la configurazione in base a Play, profilo, compatibilità dei gruppi e `Parallax`. [B17Stage.FixedProjection](../Assets/B17/Runtime/B17Stage.cs) è vera solo con `Packed`, profilo `Candidate` e `MovingCamera` falso. In questa configurazione usa sia le sagome statiche sia la parola chiave locale `B17_FIXED_CAMERA`.
- [Sala.shader](../Assets/B17/Shaders/Sala.shader) mantiene le due varianti con `multi_compile_local`. Quella fissa conserva la proiezione delle UV e il campionamento di `Sala.png`, escludendo il calcolo dello spostamento dell’occhio e della sua attenuazione ai bordi. Evita un secondo fondale o una fusione delle quinte nella sala.
- In Modifica, con ancoraggi incompatibili, nei profili di riferimento o con camera mobile rimangono disponibili superfici intere e variante dinamica. Un cambio di configurazione ricostruisce la vista temporanea preservando lo stato dell’animazione. Il percorso a gruppi può rimanere attivo anche con la variante dinamica.
- **B17 parte a camera centrale con parallasse disattivato.** Un eventuale zoom o movimento è un comando futuro della presentazione del gioco. Prima di introdurlo verifica bordi, focale, appoggi e parti nascoste con la variante appropriata. Il test degli offset nel simulatore lascia immobile la camera di gioco.

#### Criteri di consegna

- Confronta le posizioni, le UV, i colori, la fusione e l’ordine dei triangoli invariati. Sulle superfici sagomate verifica ogni nuovo vertice rispetto al piano originale e la copertura dell’alpha. Nel caso B17, [le prove della 1.465][trial] riportano uno scarto massimo di un livello su 255 nella ricomposizione software di 15 pose a parità di ordine del tavolo. Questo è un risultato del caso B17, senza valore di soglia universale.
- Controlla con [RenderChecks](../Tools/B17/RenderChecks/Program.cs) i percorsi a parti separate, a gruppi con tavolo corretto e ottimizzato. Verifica entrambi i formati con i comandi del § 7.1. Nel CSV `Single` indica le parti separate, `1464` i gruppi di riferimento con tavolo corretto e `1465` i gruppi ottimizzati. Usa i [conteggi della 1.465][render] per distinguere il numero di operazioni dai tempi hardware. In B17 le scritture dei vertici in idle a gruppi restano sei per fotogramma in entrambe le versioni.
- Esegui i controlli in Play del § 9.6. Se compare un difetto, riproducilo a posa bloccata e isola ordine, geometria, campionamento e shader. Correggi la causa in Factory, rigenera e confronta il pacchetto. Per le nuove location annota nel § 10 quali interventi sono stati applicati e gli esiti effettivi.

## 8. Consegna della Factory e prova del designer

1. Prima di pubblicare su `main` della Factory verifica il diff rispetto alla base, gli asset aggiunti, i GUID e l’assenza di dati temporanei, credenziali, cache o modifiche ad altre location. Controlla che il prefab funzioni senza risorse collocate nella cartella di test. Salva e verifica il commit remoto.
2. Consegna il link al branch e alla scena, la versione Unity, i comandi e il risultato visivo atteso. In GitHub Desktop il designer seleziona la Factory, esegue **Fetch origin**, seleziona `main` e fa **Pull origin** se necessario. In Unity apre la radice della Factory e la scena indicata, quindi preme **Play**. Per B05 ↔ B17 usa [Test_Runtime](../Assets/Scenes/Test_Runtime.unity). **B17 storica** e la [prova rapida](../B17.md) riguardano la B17 storica.
3. Registra eventuali difetti con posa, comando e risoluzione. Correggi l’arte e il comportamento del prefab nella Factory. Ripeti i controlli sulle parti cambiate e annota il commit effettivamente provato. Un aggiornamento della documentazione può cambiare il commit senza cambiare l’albero del pacchetto.
4. **Fermati alla prova in Factory** se il designer deve ancora provarla o ha chiesto di parlarne. Per l’integrazione autorizzata usa il commit provato. Il passaggio avviene fra repository senza ZIP, esportazioni manuali di Unity o copie locali da consegnare a Cursor.

## 9. Integrazione nel progetto di gioco

La repo del gioco è [JeffBamba/kingsmarchant](https://github.com/JeffBamba/kingsmarchant). Apri `KingsMarchant/` in Unity. I riferimenti tecnici seguono il branch `codex/b17-integration-test`. Consulta [DEV0462][report] per il pacchetto embedded, [DEV0464][fhd] per la consegna Full HD e [DEV0465][trial] per la correzione del tavolo e le quattro ottimizzazioni. La conferma del designer è successiva al rapporto DEV0465.

### 9.1 Includi il pacchetto nella repo del gioco

1. Leggi le istruzioni della repo di destinazione e verifica versione Unity, URP, assembly, dipendenze, percorso di ingresso, test richiesti e stato della base. Parti dalla revisione concordata e usa un branch dedicato, ad esempio `codex/<id>-integration-test`. Conserva la versione precedente della vista per il confronto.
2. Leggi il campo `name` di `Assets/<ID>/package.json` della revisione approvata. Verifica versione, assembly e dipendenze. Genera l’export secondo i §§ 7.1–7.2. **Non copiare direttamente la cartella di lavorazione 4K nel gioco.**
3. Trasferisci in `KingsMarchant/Packages/<nome-pacchetto>/` tutti i file dell’export con percorsi, modalità, GUID e byte invariati. Il `package.json` deve trovarsi alla radice del pacchetto. Il `.meta` esterno della cartella `Assets/<ID>` rimane nella Factory. Escludi scena, test, Master, converter, cache e sorgenti.
4. Con il connettore GitHub aggiorna l’albero di destinazione a partire dal branch verificato. Confronta gli identificativi Git dei file generati con quelli scritti, inclusi i binari. Verifica diff, eliminazioni previste e collisioni dei GUID. Se la testa è cambiata, rileggi il branch e conserva le modifiche concorrenti.
5. Confronta l’**export generato** e la sottocartella pubblicata anche dopo il push. Con due checkout esegui `build-fhd.cjs --verify` come al § 7.1. Con il connettore confronta l’elenco ricorsivo di percorsi, modalità e hash del pacchetto. L’albero di `Assets/B17` è diverso per progetto, poiché conserva gli originali.

Per verificare la 1.465 con Git, nel checkout del gioco posizionato sul commit da verificare usa il comando seguente.

```sh
git rev-parse HEAD:KingsMarchant/Packages/com.kingsmerchant.location.b17
```

Il riferimento approvato della **1.465** è il pacchetto **0.5.0**, con **41 file** e albero `ddc1ce33e60a1c6436732471c810c70b619f9f35`. Per riprodurre la 1.464 usa il pacchetto 0.4.0, 39 file e albero `6bbba4c2c61692e5114dc4c6e6b9b148db25aa29`. Registra il nuovo valore a ogni modifica del pacchetto. I conteggi e gli hash dipendono dalla revisione e dalla location.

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
| [TavernRenderTrial.cs][timer] | Dimensioni della sala, finestre di misura e confronto in sandbox avviato da `TavernInteriorView` |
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
| Pergamena | Il comando rimane disponibile. Nella revisione provata manca un evento di gioco che richieda lo scambio. La scorciatoia della prima risposta appartiene esclusivamente a B17 storica |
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
| `cinque` e `sei-in-sala` | Scegli Lucia o Marta oltre il quarto posto, controlla la quinta mentre A2 e la cameriera attraversano la sala, attendi la seduta e usa Alzati |
| `al-tavolo` | Riprendi da seduto, prova risposte lunghe, Diario, uscita e ritorno al banco |

Prova anche il percorso ordinario dalla mappa, gli orari di chiusura, il tutorial, la facciata, il Gazzettino e il retro. Controlla gli stessi flussi con la vista precedente. Vedi [casi dettagliati DEV0461][cases] e [consegna corretta DEV0462][report]. Il designer ha confermato il funzionamento in gioco. Questa conferma non documenta tutte le combinazioni hardware o una build distribuita.

### 9.6 Misura le prestazioni prima di estendere il modello

**Prova della B17 confermata sulla 1.465.** Le scorciatoie descritte qui appartengono alla vista del gioco. In Factory usa `B17 storica`, Spazio e i comandi della [prova rapida](../B17.md). Il selettore **Use B17** in [TavernInterior.asset][cfg] serve per tornare alla vista precedente del gioco e resta indipendente da questi profili.

1. Registra versione, dispositivo, Editor o build, risoluzione della Game view, dimensioni del target, limite FPS e VSync. In Editor o build di sviluppo apri **K → b17-taverna → sei-in-sala → GIOCA / RIPRISTINA CHECKPOINT**. Dai il focus alla Game view. La modalità predefinita è **B**.
2. **Confronto visivo.** Attendi la cameriera a sinistra. Tieni premuto **F4** per fermare l’animazione della sala e l’orologio di preparazione nella sandbox. Premi **F6** più volte mantenendo F4 premuto. A riproduce la resa 1.464 incluso il tavolo all’ordine 166. B usa le quattro ottimizzazioni e il tavolo all’ordine 171. Rilascia F4 per riprendere. Con F6 durante il cammino verifica continuità del passo, arrivo e dialogo singoli.
3. **Confronto dei tempi.** Rilascia F4, lascia A2 fermo e premi **F8**. Attendi circa 24 secondi senza interagire. A usa il percorso 1.464 con la sola correzione del tavolo. B usa la 1.465. Entrambi usano gli stessi PNG Full HD, otto renderer, ordine 171, camera, presenze e qualità. La prova isola le quattro ottimizzazioni nel loro insieme. Il confronto fra parti singole e gruppi si esegue con `RenderChecks`.
4. [TavernRenderTrial][timer] alterna **A → B → B → A**. Ciascuna fase esclude il primo secondo e misura i cinque seguenti. Ogni profilo attraversa le stesse due metà del ciclo animato. La preparazione rimane ferma. Un secondo F8, una pausa, la perdita di focus, un cambio di risoluzione o cast e un movimento di A2 interrompono la misura. Alla conclusione o all’annullamento torna B.
5. Registra dalla Console FPS, mediana e P95 del tempo per fotogramma, mediana di `B17Stage.Present`. Il P95 aiuta a individuare i fotogrammi lenti. `Present` misura la presentazione C# della location. Misura il tempo GPU separatamente nel Profiler. Ripeti al banco e da **al-tavolo**. Per isolare un singolo intervento prepara due revisioni di prova che differiscano solo per quello. La 1.465 non espone quattro interruttori indipendenti.
6. **F7** alterna Full HD e Leggera. La modalità Leggera usa due terzi delle dimensioni disponibili, con limite a 1280 × 720. La HUD resta alla risoluzione del gioco. Ripeti F8 a qualità costante. Verifica camera, testi, aree di clic e posizioni di A2. Ripristina la sessione originale da K.
7. Per ingresso e memoria usa avvii puliti delle revisioni [1.464][fhd] e [1.465][trial]. F8 scarta l’avvio e utilizza il file V3 condiviso. Il cambio di profilo ricrea le mesh temporanee e il riferimento espande la tabella V2. Registra separatamente memoria texture, dati dei movimenti, target, allocazioni, batch e passaggi effettivi. Osserva primo ingresso, 20 secondi di idle, cammino, pausa, dialogo, cambi di presenza, uscita e rientri.

**Dati da tenere distinti.** La conferma del designer riguarda la prova della 1.465. Non sono stati comunicati valori hardware di FPS o millisecondi. La tabella seguente riassume i miglioramenti introdotti **prima** della 1.465. Per il confronto con la 1.464 usa le misure specifiche del [§ 7.2](#72-le-quattro-ottimizzazioni-della-1465).

| Metrica delle revisioni precedenti | Prima | Dopo i gruppi o la riduzione Full HD |
| --- | ---: | ---: |
| Renderer creati | 106 | 8 |
| Scritture dei vertici e ricalcoli dei limiti per frame, media su 600 frame in idle con 4 comparse | 89,6 | 6 |
| Scritture dei vertici per frame in pausa stabile | 86 | 0 |
| Texture del pacchetto, stima senza mipmap | 70,2–78,1 MiB | 15,7–17,6 MiB |

Calcola i byte per tavola moltiplicando larghezza, altezza e byte per pixel, poi dividi per 1.048.576 per avere MiB. La stima usa 3 o 4 byte per pixel per il fondale e 4 per le sagome RGBA. Esclude target, HUD, overhead del driver e copie dell’Editor. Il risparmio teorico delle texture è circa il 77%. Non tradurlo in un aumento percentuale di FPS.

**Criterio per replicare.** Per ciascuna location conserva i dati prima e dopo e i passaggi ripetibili. Controlla la qualità delle occlusioni, l’assenza di doppie azioni, la stabilità del P95 e l’occupazione dopo più visite. Una riduzione di renderer o memoria può essere confermata separatamente. Se il vantaggio di fluidità è incerto, riportalo come da verificare e indaga il collo di bottiglia prima di estendere la tecnica.

### 9.7 Consegna, aggiornamenti e ripristino

- Consegna branch e commit del gioco, origine Factory, albero del pacchetto, versione, rapporto di sviluppo, limiti e procedura di prova. Registra esito funzionale, prestazioni e decisione sul merge in campi distinti. **Attendi l’autorizzazione al merge su `main`.**
- Per modificare arte o animazioni riparti dalla Factory, aggiorna la versione quando cambia il pacchetto, ricontrolla e rigenera il pacchetto Full HD dal nuovo commit approvato e ripeti la consegna. Controlla i file rimossi rispetto alla versione precedente. Se trovi modifiche locali nel pacchetto del gioco, esaminale prima della sostituzione. Per un ritocco, segui [Aggiornare un dettaglio del Master](#aggiornare-un-dettaglio-del-master). Usa una revisione immutabile collegata all’approvazione. Una bozza o una modifica successiva della testa del branch non deve sostituire la consegna in esame.
- Per problemi di presentazione torna alla vista precedente tramite la configurazione della location. Se manca il pacchetto o fallisce la compilazione, ripristina insieme pacchetto, riferimenti, manifest, lock e adattatore dalla revisione funzionante sul branch di test. Ripeti i controlli. Preserva salvataggi e cronologia.

## 10. Scheda da allegare a ogni location

Copia questa tabella nella documentazione della location e aggiornala a ogni consegna. Per un controllo non eseguito scrivi **da verificare**.

| Campo | Valore da registrare |
| --- | --- |
| Authoring e guida | Percorso della sorgente, canali selezionabili, otto sezioni con riferimenti, controlli manuali ed eventuali limiti di separazione |
| Runtime derivato | Comando, percorso del prefab, GUID, confronto dei due export, salvataggio, riapertura, copia modificata e risultato in Play |
| ID e ambito | Ambiente, varianti, punti di ingresso e uscita, pannelli coinvolti |
| Sito HUD 3.0 | Pagina approvata, revisione, Master, dimensioni, hash, commenti e scostamenti autorizzati |
| Ricostruzione | Camera, scala, livelli, parti nascoste, occlusori, limiti del parallasse, luci e dati generati |
| Comportamento | Idle, capienza, attori disattivabili, ID, azioni, condizioni, segnali, interruzione e posa salvata |
| Player e appoggi (§ 6.1) | Revisione del rig, clip, cadenza, distanza per ciclo, transizioni, direzioni, fermata, contatti e prova di rientro |
| Mercante 03 (§ 6.1) | Indoor 135% o outdoor 100%, quota dei piedi e altezza a schermo alla risoluzione di prova in primo piano e in profondità, fattore prospettico e verifica al rientro |
| Luce e scala (§ 6.1) | Confronto con NPC e arredi alla stessa profondità, sorgenti, profilo, ombre e incroci |
| Regia locale (§ 6.1) | Tempi dei gesti e delle reazioni, accessori, variazioni di luci ed effetti, punto di osservazione e tempo dal reset |
| Factory | Base, branch, scena, percorso prefab, assembly, ID e versione pacchetto, controlli, prova del designer e commit approvato |
| Gioco | Base, branch, commit, cartella embedded, confronto con l’export Full HD e hash dell’albero, configurazione, vista, UI e comandi di dominio |
| Quinte | Per ciascun incrocio, livelli dietro e davanti, attori, accessori, ombre, ordine dei triangoli e fotogrammi di prova |
| Sagomatura | Tracce ammesse, griglia, margini, copertura alpha alle due risoluzioni, triangoli, renderer e costo GPU |
| Riuso delle pose | Parti ferme e animate, condizioni di ricalcolo, prove di inversione, cast, pausa e ripresa |
| Compressione | Versione del formato e del lettore, canali costanti e variabili, byte prima e dopo, prova di ricostruzione e dati invalidi |
| Proiezione | Camera attiva, shader, condizioni della variante fissa, percorso dinamico, bordi e parti nascoste |
| Consegna Full HD | Dimensioni e formati importati, costo memoria, gruppi e modalità di fusione, risoluzione della sala e della HUD |
| Collaudo | Checkpoint, procedura, esiti automatici, Editor, Play, build e difetti aperti |
| Prestazioni | Dispositivo, risoluzione, tempi CPU e GPU, memoria, confronto con vista precedente, interventi da valutare |
| Decisioni | Esito del designer in gioco, rifiniture specifiche, metodo di ripristino e decisione separata sul merge |

### 10.1 Collaudo delle quattro scene della Factory · B05, B06 e B17

Alla revisione `e88a511` le quattro scene e i rispettivi GUID erano invariati rispetto a `e9d10f7`. Le prove storiche si aprono da **Kings → Factory → Confronti** in una scena temporanea. La build parte da `Test_Runtime`.

[Controlli automatici superati su e88a511](https://github.com/JeffBamba/KingsM_prefabFactoryTest/actions/runs/52364841106). Verificati collegamenti di scene e prefab, geometria e percorso B06, Sala A, prova C4, risorse Full HD e confronto Authoring/Runtime. Le simulazioni .NET coprono il passaggio B05 ↔ B17, la camminata a 186 passi/min, le pause e il confronto F2 con la pipa separata di Mercante 03.

**Prova in Unity** — Dopo l’importazione eseguire **Kings → Factory → Verifica quattro scene** e provare in Play il percorso di andata e ritorno, l’incontro B06, il passaggio F5 nel confronto B05 e la resa visiva. Compilazione in Editor, build e prestazioni su hardware reale restano da verificare.

### 10.2 Pulizia della Factory · B05, B06 e B17

**Prova guidata** — In Unity apri **Kings → Factory → B17 Taverna → Prova Runtime**. Per la prova libera apri `Assets/Scenes/Test_Runtime.unity`. Il percorso guidato usa gli stessi prefab e comandi di prima, compresa la registrazione.

Rispetto a `01cf535`, le quattro scene e tutti i 14 prefab conservano contenuti e GUID. Sono usciti da `Assets` il tutorial URP, il vecchio fondale C4 con le sue quinte e il rig 3D A2 con le due texture. Questi ultimi tre file sono conservati in `SourceArt/FreeWalk/A2`. F2 usa l’atlante dipinto. Il profilo `SampleSceneProfile` serve ancora ai profili grafici PC e mobile e alla prova storica.

[Collaudo automatico su efe9d65](https://github.com/JeffBamba/KingsM_prefabFactoryTest/actions/runs/52401706633) superato su Linux. Verificati GUID e collegamenti, prove guidate e libere, risorse, simulazioni .NET, confronto Authoring/Runtime, integrità dell’archivio e test Blender su A2. Su una copia completa esegui `python3 Tools/check_assets.py` e `python3 Tools/check_scenes.py`. Il primo segnala file da esaminare senza cancellarli. Gli script e gli assembly vanno esaminati anche nel codice.

**Da verificare in Unity 6000.6.3f1** — Compilazione, comando **Verifica quattro scene**, Play in movimento libero e nella prova guidata, dialogo B06, F2, confronti, registrazione, build e prestazioni.

### 10.3 Giro unico · 29 dicembre 2026

**Avvio** — Apri `Assets/Scenes/Test_Runtime.unity` e premi Play, oppure scegli **Kings → Factory → Prova le tre location**. L’incontro guidato con l’Esploratore termina con una dissolvenza. Dalla facciata, la simulazione percorre le scale e arriva al banco di Tessa, dove attende E. F7 e F8 consentono di provare il movimento libero. Per la ripresa dedicata premi F9. F10 ripete il giro.

**Sei prefab** — Ogni location conserva la sua coppia Authoring e Runtime con i GUID originali. B17 contiene anche il gruppo inattivo della prova guidata. I confronti precedenti sono nella cronologia Git alla revisione `2db1afb`. Il PNG di B06 è derivato direttamente dal WebP 3840 × 2160.

[Verifiche esterne sul commit 3182bdf](https://github.com/JeffBamba/KingsM_prefabFactoryTest/actions/runs/52411141711) su Linux. Verificati collegamenti, pixel RGB del fondale B06, geometria Sala A, 690 campioni della prova guidata, export Full HD storici e confronto Authoring/Runtime. Sui dati Runtime la simulazione .NET percorre B05 → Tessa in 16,42–16,47 s a 24, 30, 60, 120 e 165 Hz. Controllati anche dialogo, ritorno, annullamento e ingresso diretto. B06 è verificata separatamente. La stima complessiva di circa 28 s include l’ingresso, la breve attesa, lo scambio e il cambio di location.

**Da verificare in Unity** — Compilazione, importazione 4K e FBX, avvio senza cache su una copia pulita, passaggio B06 → B05, transizioni, movimento, controlli manuali, un solo Mercante visibile, HUD, registrazione, build, CPU, GPU e memoria. Il simulatore non esegue il ciclo Play dell’Editor.

### 10.4 Esperimento regia UI · B17 · 30 dicembre 2026

**Factory main, base 6cf6f25.** Il designer chiede una prova localizzata a B17. `Assets/Scenes/Test_Runtime.unity` → Play → F8 (anche attraversamento da B05 o giro completo). La UI dell’ostessa si apre al primo fotogramma utile; il Mercante 03 entra e cammina automaticamente. Le scelte selezionano gli stessi cinque arrivi del `KMLayout` della Sala A. Il motore conserva la cadenza Walk D, scala indoor, rig, dati di movimento, quinte, camera fissa e tutte le sorgenti. Non si aggiungono prefab, scene, asset, componenti o modifiche al Runtime derivato. Aggiornata solo la guida di utilizzo nella sorgente Authoring. Il comando manuale Genera Runtime rimane invariato.

Il panel dimostrativo non modifica la partita e le due scelte al tavolo usano la sola seduta esistente. `Tools/Authoring/Program.cs` verifica il nuovo percorso con i dati Runtime (24, 30, 60, 120 e 165 Hz), ingresso immediato, reindirizzamento, deduplicazione, pausa, seduta/alzata, scambio e rientro B05. `KMProbe` usa le azioni UI per il confronto in Play. Collaudo operativo, compilazione dell’Editor Unity, verifica visuale della UI e prestazioni (CPU/GPU, memoria), export-rilettura su copie: da verificare su macchina Unity; nessun esito del designer ancora dichiarato. [Procedura](../B17.md#test-regia-ui-30-dicembre-2026).

[trial]: https://github.com/JeffBamba/kingsmarchant/blob/2e8ba56d160d513b6ecc4deb7d90453d97f7f0a6/DEV_REPORT_0465.md
[render]: https://github.com/JeffBamba/kingsmarchant/blob/2e8ba56d160d513b6ecc4deb7d90453d97f7f0a6/Reports/B17/DEV0465/render.csv
[timer]: https://github.com/JeffBamba/kingsmarchant/blob/2e8ba56d160d513b6ecc4deb7d90453d97f7f0a6/KingsMarchant/Assets/Presentation/TavernRenderTrial.cs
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
