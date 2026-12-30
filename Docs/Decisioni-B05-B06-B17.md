# B05, B06 e B17 · Decisioni della Prefab Factory

Aggiornato il 30 dicembre 2026. Giro unico su base `2db1afb` di `JeffBamba/KingsM_prefabFactoryTest`. [Versione Unity](../ProjectSettings/ProjectVersion.txt) **6000.6.3f1**.

**Unica linea di lavoro per tutte le location della Factory · `main`.** Controlla repository, branch e modifiche locali prima di intervenire. Preserva i file non tracciati. Evita cambi di branch forzati. La repository del gioco `JeffBamba/kingsmarchant` ha il proprio flusso di integrazione. Un intervento sui benchmark della Factory non autorizza modifiche alla mappa del gioco, al sito HUD 3.0, ai pacchetti distribuiti o al `main` del gioco.

Questa pagina raccoglie le scelte del designer. Per queste tre location prevale sulle istruzioni storiche in conflitto. Segui [AGENTS.md](../AGENTS.md) e la [guida di produzione](HUD3-Prefab.md) per Authoring, esportazione e collaudo. Aggiorna questa pagina quando cambia una scelta. Distingui sempre la decisione, la versione presente nel branch e il risultato osservato in Unity.

## Dove si trova il lavoro

Apri `JeffBamba/KingsM_prefabFactoryTest` su **`main`**. B05, B06, B17, Authoring, Runtime, Mercante 03 e Sala A sono insieme. Per recuperare una versione precedente consulta i commit. I nomi dei rami nelle vecchie schede indicano esclusivamente la provenienza delle prove.

### Registro del consolidamento del 28 dicembre 2026

Il [commit di unione 9cb988c](https://github.com/JeffBamba/KingsM_prefabFactoryTest/commit/9cb988cdccbd679110a1f909e2de25e72bf94a36) conserva l’intero contenuto di `d25aa10` e la cronologia dei due commit divergenti di sola documentazione. Il confronto con `d25aa10` ha dato zero file modificati. Le istruzioni per la nuova linea di lavoro sono aggiornate separatamente.

| Provenienza storica | Ultima revisione prima del consolidamento |
| --- | --- |
| `codex/authoring-b05-b17` | [5a9552f](https://github.com/JeffBamba/KingsM_prefabFactoryTest/commit/5a9552fcb72b14d64a06c9469901bf6a9ef77fe5) |
| `codex/b05-facciata` | [02dfad4](https://github.com/JeffBamba/KingsM_prefabFactoryTest/commit/02dfad4fc2d4c074241db8000356e6731e71c27c) |
| `codex/b06-fuori-dalle-mura` | [d25aa10](https://github.com/JeffBamba/KingsM_prefabFactoryTest/commit/d25aa1063b3fb426824e27c677bea4e3b67d163a) |
| `codex/b17-taverna` | [0f328a6](https://github.com/JeffBamba/KingsM_prefabFactoryTest/commit/0f328a667a8de810f284ebd198e0bfb25f5d39de) |
| `codex/movimento-libero` | [894c288](https://github.com/JeffBamba/KingsM_prefabFactoryTest/commit/894c288b045ddf9f2dfa31bb05ad3802fd2e6299) |
| `main` | [3bbf709](https://github.com/JeffBamba/KingsM_prefabFactoryTest/commit/3bbf70909fcc931150fa8e342ba063d915153ad6) |

Il consolidamento comprende il lavoro pubblicato su GitHub. Le modifiche locali non pubblicate restano sui singoli computer.

## Prova B17 · Regia UI · 30 dicembre 2026

Esperimento richiesto, non ancora approvato come standard: soltanto la sala B17 passa da navigazione libera a regia automatica guidata dalla UI. **Test_Runtime → Play → F8** (oppure ingresso dalla porta di B05 o giro completo). Il panel di Tessa compare subito, anche durante l’ingresso; non dipende da `Phase.Panel`. WASD, frecce, clic sul pavimento ed E non controllano il Mercante in B17. Le scelte UI instradano i cinque punti già editabili nel prefab e il motore Walk D. Le due scelte al tavolo condividono l’unico posto disponibile; non simulano nuove informazioni, dialoghi o costi reali. Lo scambio della pergamena conserva tempi e contatto; un comando successivo resta selezionabile mentre si completa il gesto, e poi parte. In navigazione automatica un nuovo comando rimpiazza l’approccio immediatamente, senza teleport. F2/F3, pausa, effetti e animazioni ambientali restano. B05 mantiene la navigazione libera, B06 e F9 sono invariati; nessuna modifica al gioco. Per test e limiti vedi [B17](../B17.md#test-regia-ui-30-dicembre-2026).

## Quale prova aprire

| Obiettivo | In Unity | Risultato atteso in Game |
| --- | --- | --- |
| Giro completo | [Test_Runtime.unity](../Assets/Scenes/Test_Runtime.unity) → Play oppure **Kings → Factory → Prova le tre location** | Fuori le Mura, incontro, Fronte Taverna, ingresso e arrivo al banco. dialogo di Tessa già aperto all’ingresso |
| B05 libera → B17 regia UI → B05 | Test_Runtime → F7 | Facciata, ingresso con **E**, Sala A con atmosfera D, ingresso automatico e ritorno via scelta UI |
| Confronto delle modifiche salvate | [Test_Authoring.unity](../Assets/Scenes/Test_Authoring.unity) | Stesso percorso usando i prefab di lavoro |
| B06, incontro con l’Esploratore | **Kings → Factory → B06** → [Prova Authoring](../Assets/Scenes/Test_B06_Authoring.unity) oppure [Prova Runtime](../Assets/Scenes/Test_B06_Runtime.unity) | Arrivo guidato da sinistra e dialogo sul posto |
| B17, camminata guidata verso Tessa | **Kings → Factory → B17 Taverna → Prova Runtime** | Sala A con atmosfera D, HUD Miniatura e **Verso Ostessa** attivo |

Per valutare proporzioni e velocità registra **la scena intera a 16:9**, HUD visibile e stesso percorso tra versioni. Per il dettaglio del master controlla anche a 3840 × 2160 e 1:1. L’anteprima Scene può mostrare A2 dipinto. Giudica il player in Game durante Play. Le Build Settings elencano le quattro scene. Solo Test_Runtime è abilitata per la build. B06 è già inclusa nel giro. La scena B06 isolata e le due scene di lavoro servono al collaudo.

### Un solo Play

F6 ripete Fuori le Mura isolata con interazione E. F7 apre Fronte Taverna e F8 porta alla regia UI della sala. F9 avvia il percorso registrabile verso l’ostessa. F10 ripete il giro completo. Nel giro, l’incontro con l’Esploratore parte da solo. B06 ha un percorso guidato e il cambio verso B05 avviene in dissolvenza. Dalla facciata usa WASD, frecce o clic per prendere il controllo. Spazio mette in pausa. In sala Tessa saluta mentre il Mercante cammina. Per uscire scegli Torna alla facciata dal panel.

Ogni location ha una sola coppia Authoring e Runtime. F2 usa l’atlante dipinto. Il modello A2 storico resta in `SourceArt/FreeWalk/A2`. I confronti precedenti si trovano nella [revisione archiviata](https://github.com/JeffBamba/KingsM_prefabFactoryTest/tree/2db1afbcdf8e866a8701f1bd7118d721bd4b3906).

Per i controlli esterni segui [AGENTS.md](../AGENTS.md). In Edit Mode scegli **Kings → Factory → Verifica quattro scene**. Per confrontare i fotogrammi misura prima Test_Authoring e poi Test_Runtime con F7, alla stessa risoluzione. La [prova su copie](../Collaudo_Authoring.md) usa una cartella locale esclusa da Git.

## Mercante 03 e camminata comune

**Scelta approvata.** Mercante 03 3D sostituisce Mercante 02. La reference del personaggio è la T-pose ufficiale a quattro viste. Mantieni silhouette, costume, rig e proporzioni. Per la camminata usa **D a 1,2×** rispetto a `KM_Alle_Guardie.mp4`. L’obiettivo è un passo rapido, con appoggi leggibili. La prova a 1,5× dava un effetto di marcia militare. La precedente taratura A2 a 112,5 passi/min è superata.

- **Ritmo e avanzamento.** [TripoMotion.cs](../Assets/FactoryTests/FreeWalk/TripoMotion.cs) contiene già la taratura di 186 passi/min a regime, quattro passi per ciclo e passo pari a 0,292 della statura di riferimento. Evita un secondo moltiplicatore 1,2. Mantieni in fase passo e distanza percorsa, anche in diagonale, in frenata e sui gradini. Confronta il tempo di percorrenza a parità di profondità. La velocità apparente in pixel cambia con la prospettiva.
- **Tre esecuzioni.** B05 e B17 usano [movimento libero](../Assets/FactoryTests/FreeWalk/WalkTrial.cs) e [player 3D](../Assets/FactoryTests/FreeWalk/TripoPlayer.cs). [B06](../Assets/FactoryTests/FreeWalk/B06/B06View.cs) calibra il tragitto guidato sulla stessa cadenza. La [prova guidata](../Assets/FactoryTests/FreeWalk/C4/C4Stage.cs) usa `WalkD.bytes` con 176 pose e 690 fotogrammi. Il riferimento visivo è comune. L’FBX non contiene una clip Walk da riprodurre. Verifica gli appoggi in ciascuna prova.
- **Scala.** B06 Fuori dalle Mura è il riferimento outdoor, circa 146–151 px di altezza in cammino a 1080p. B05 e B06 **100%**. B17 e futuri interni **135%** della base originale. Il 115% è superato. [WalkLighting.cs](../Assets/FactoryTests/FreeWalk/WalkLighting.cs) separa il fattore ambiente dal profilo di profondità. Applica il fattore una volta, mantieni piedi e ombra aderenti al pavimento e torna al 100% in B05 senza accumulo.
- **Prospettiva 2,5D.** In Sala A il profilo `SalaA03` passa da 290 alla quota piedi Y 1892 a 290 × 0,745 alla quota Y 1456 del banco, in coordinate del master 4K. Tessa si raggiunge a (2012, 1456). Il 74,5% è il rapporto tra banco e primo piano indoor, già incluso nel profilo. Verifica la riduzione continua all’andata e il recupero al ritorno.

### Se appare ancora il vecchio personaggio

In [WalkDirector.cs](../Assets/FactoryTests/FreeWalk/WalkDirector.cs) **F2** alterna 03 e A2 dipinto nel percorso collegato. Se compare **Errore 3D · A2 2D** o **Mercante 03 non disponibile**, il confronto 2D è un ripiego automatico. Ferma Play, esegui **Kings → Factory → Reimporta e verifica Mercante 03**, attendi la conferma del rig e riprova F2 due volte.

Il [rig condiviso](../Assets/FactoryTests/FreeWalk/B06/B06Rig.cs) carica `B06/Mercante03` da `Assets/FactoryTests/Locations/B06/Resources/B06/Mercante03.fbx`. Il costume usa `Abito.jpg` nella cartella della location B06. Mantieni import Generic, gerarchia esposta e quattro influenze per vertice. Le verifiche esterne sul sorgente riportano una mesh, 67 ossa e 65 gruppi pesati. Se ricompare CS0103 su `KMExport`, controlla il [riferimento assembly di B06](../Assets/FactoryTests/FreeWalk/B06/Editor/Kings.Factory.FreeWalk.Editor.asmref) e la presenza di [KMExport.cs](../Assets/FactoryTests/FreeWalk/Editor/KMExport.cs) nella stessa revisione prima di duplicare codice.

## B05 · Facciata della Taverna

Conserva lo stile pittorico approvato. La variante stagionale D è stata scartata perché appiattiva la scena. La lettera D per la camminata e per l’atmosfera della sala identifica due scelte indipendenti. Mantieni cavallo all’acqua, foglio della bacheca, comparse, passanti, luci e vento con ritmi sfalsati. Una modifica alla velocità del player riguarda solo il player.

Nella [prova collegata](../Collaudo_B05_B17.md) verifica **Entra in Taverna**, **Leggi il Gazzettino** e **Retro della Taverna**. Usa WASD, frecce o clic per muoverti. Vicino al bersaglio usa **E** o **Invio**. Lascia automatica la salita dopo l’interazione alla porta. Controlla gradini, stipiti e ombra in entrambi i sensi. Al rientro deve restare un solo Mercante. I pannelli simulano le interazioni, senza salvataggi di gioco.

## B06 · Fuori dalle Mura

Il [benchmark B06](../B06.md) mette al centro il rapporto fra Mercante ed Esploratore. **Niente pergamena** né mani residue del vecchio personaggio. Le informazioni geografiche sulle zone di ricerca spettano al futuro pannello del gioco. Questa prova non deve spendere oro o iniziare ricerche.

- **Ingresso.** Nel percorso di riferimento il Mercante compie 22 passi, frena negli ultimi 0,42 s, arriva a circa 7,31 s e saluta alla tesa del cappello. Con **E** o clic sull’Esploratore parte uno scambio a mani libere di 3,4 s. Ignora i comandi ripetuti durante ingresso e dialogo. **Spazio** sospende, **R** riparte.
- **Ambiente.** Pastore e gregge a sinistra e figure lontane a destra animano la scena senza interazioni. Mantieni i movimenti locali di chioma e fronde dell’albero in primo piano, stendardo e ali degli uccelli. Camera fissa. Il passaggio di carro, cavallo e carrettiere resta una proposta separata.
- **Fondale 4K.** I due prefab puntano a `Assets/FactoryTests/Locations/B06/Fondo4K.png`. Riesegui la decodifica di `SourceArt/B06/fondo.webp` soltanto se cambia la sorgente. Verifica i pixel RGB e conserva il GUID del PNG.

### Prossimo esperimento richiesto · AnimGen AI

**In attesa delle sequenze PNG.** Provare in B06 Idle, Walk e Run del Mercante 03. Il designer ha indicato una direzione disponibile. Per la prima prova laterale si può specchiare il lato opposto, controllando borsa e accessori. Prima di estendere il movimento alla profondità valutare con il designer se servono anche fronte e retro. Conservare trasparenza, inquadratura, luce, dimensioni e pivot ai piedi coerenti. Verificare ordine, fps e continuità del ciclo.

Prevedere corsa tenendo premuto **Shift** oppure con **doppio clic** verso la destinazione. Conservare il 3D come riferimento confrontabile e il comportamento dell’incontro. Questi comandi e le sequenze sono un test futuro. Nessuna sostituzione automatica in B05 o B17.

## B17 · Sala A con atmosfera D

**Direzione artistica.** Taverna medievale inglese più raccolta, camera più bassa, tavoli ravvicinati, disordine e avventori. Mantieni a sinistra la scala con il passaggio laterale aperto e illuminato sotto i gradini, Tessa al bancone centrale, focolare e menestrello a destra. Evita la scritta RETROBOTTEGA dipinta sulla scena. Il punto interattivo resta disponibile. Conserva luci calde, raggi freddi alle finestre, fumo e corrente D. Per le revisioni dell’ambiente mantieni invariati il Mercante, gli NPC e le animazioni approvate.

**Master e provenienza.** Parti dall’originale A conservato in `SourceArt/B17/SalaA_Originale.png` (1670 × 942). L’obiettivo di produzione è 4K nativo. Il file Unity attuale `Assets/FactoryTests/FreeWalk/C4/SalaA_D.jpg` è una ricomposizione 3840 × 2160 di sei sezioni ridipinte e sovrapposte, JPEG qualità 99, 4:4:4. La sorgente A era di risoluzione inferiore. Registra questa distinzione nelle consegne. Evita fotogrammi estratti dai video o un semplice ingrandimento. La [scheda della prova guidata](../B17_C4.md) conserva i dettagli della lavorazione. La successiva revisione `11b409e` porta la sala anche nel movimento libero.

**3D e paintover.** [B17SalaA.cs](../Assets/FactoryTests/FreeWalk/B17SalaA.cs) usa 309 volumi, 10 luci e [ProiezioneSalaA.mat](../Assets/FactoryTests/Locations/B17/ProiezioneSalaA.mat) con [C4Room.shader](../Assets/FactoryTests/FreeWalk/C4/C4Room.shader). Camera fissa, parallasse disattivato. Il dettaglio fine dipende dal paintover. Spostare un volume lascia la pittura sulla linea di vista originale. Per cambiare composizione aggiorna insieme volumi, pittura, parti coperte, maschere, luci, piano di cammino e punti di interazione. Preserva l’originale. Controlla la corrispondenza con **F3** dentro la sala.

**Personaggi e quinte.** Lo stile e le proporzioni di ostessa, cameriera e clienti seguono Mercante 03. Gli avventori dipinti hanno 30 punti per gesti rapidi e poco teatrali, ritmo 1,38 e ampiezza 0,48. Non sono 30 rig indipendenti. In `QuinteA_D.png` il rosso governa le quinte, il verde maschera il servizio e il blu ripulisce il braccio dipinto con `FondoBrindisiA.png` prima del brindisi animato. Controlla sorpassi, vassoio, boccale, accessori e ombre. Mantieni la **HUD Miniatura di HUD 3.0** in sovraimpressione sulla scena intera, senza cornice interna. **H** nasconde anche la Miniatura nella sala collegata. Non dare per scontata la stessa HUD in tutte le prove.

**Percorso.** Prova dal panel tavolo e seduta a sinistra, avvicinamento automatico a Tessa, menestrello, retrobottega e uscita in primo piano. Verifica a parte il gesto di consegna al banco. La rimozione della pergamena riguarda B06. Nella prova guidata disattiva **Verso Ostessa** e premi **R** per confrontare la traversata laterale. **Spazio** sospende e riprende la prova.

## Prima di dichiarare conclusa una modifica

1. **Salva la sorgente.** Usa **Kings → Factory → Authoring → Apri B05** o **Apri B17**. Per B06 usa **Kings → Factory → B06 → Apri Authoring**. I prefab in `Assets/FactoryTests/Locations/<ID>/` conservano gerarchia, controlli manuali e guida in otto sezioni. Preserva i GUID e le modifiche del designer. In B17 distingui **Sala A · blocco 3D** dai controlli nel **Quadro 4K**. La prova guidata è un gruppo inattivo nella stessa coppia di prefab B17.
2. **Esporta a richiesta.** Salva il prefab Authoring, riaprilo, esegui **Genera Runtime** e **Verifica**. Ripeti su copie con modifiche a oggetti, luci e percorsi. Confronta due esportazioni e la stessa inquadratura in Play. Evita rigenerazioni e verifiche pesanti automatiche all’avvio, all’import, in OnValidate, al salvataggio o in Play.
3. **Distingui le prove.** I controlli esterni [B06](../Tools/B06/check.py), [Sala A](../Tools/B17/check_sala_a.py) e [prova guidata](../Tools/C4Check.py) aiutano a verificare dati e riferimenti. I 230.400 raggi senza buchi riportati nel collaudo di Sala A misurano la copertura della camera. Restano da verificare in Editor la corrispondenza visiva, la compilazione degli shader, il rig e la resa in movimento.
4. **Registra gli esiti.** Ripeti ingresso e uscita B05 ↔ B17, dialogo B06, pausa e reset. Nel percorso libero controlla **F2**, **F3** in sala, **H**, **L** per le luci e **R** per ricominciare. Annota nel § 10 della guida revisione, dispositivo, errori Console, CPU, GPU e memoria nel Profiler, prove rimaste aperte e approvazioni effettive. L’approvazione B17 1.465 riguarda il pacchetto storico. La Sala A richiede il proprio collaudo.
