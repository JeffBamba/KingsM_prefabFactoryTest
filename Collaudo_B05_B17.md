# Mercante 03 · Walk D in B05 e B17

Prova del 27 dicembre 2026 in Prefab Factory. Apri `main`. Provenienza storica `codex/b06-fuori-dalle-mura`, base `cb1528dafcdbd1ff7ec2615e294dfe1acaf27fb5`. La prova attuale sostituisce il Mercante 02 nella vista 3D. Le note su A2 in fondo documentano la revisione precedente.

**Scala di riferimento.** B05 outdoor al 100% e B17 indoor al 135%. La prospettiva dipende dalla posizione sul pavimento. Segui la [guida della Factory, § 6.1](Docs/HUD3-Prefab.md#scala-del-mercante-03-per-ambiente) e verifica il ritorno al 100% uscendo dalla taverna.

## B17 · Sala A con atmosfera D nel movimento libero

Apri **Assets/Scenes/Test_Runtime.unity** e premi Play. Alla porta della facciata premi **E**. La scala e il passaggio illuminato si trovano a sinistra, il bancone al centro e il fuoco a destra. Premi **F3** dentro la taverna per alternare volumi e proiezione. **F2** confronta i mercanti. **H** nasconde anche la Miniatura. Fai clic su Tessa e premi E all’arrivo. Per tornare in B05 usa l’uscita in primo piano.

**Test_Authoring** legge B17_Authoring. **Test_Runtime** e **Kings → Factory → Confronti → Facciata originale e Sala A** usano B17_Runtime. La prova cinematica C4 conserva il percorso autonomo. La taverna storica è disponibile in **Kings → Factory → Confronti → B17 storica**.

Per l’editing apri Kings → Factory → Authoring → Apri B17. Nel gruppo **Sala A · blocco 3D** seleziona gli elementi architettonici e gli arredi. **Quadro 4K** contiene i controlli in pixel per le azioni, le luci e i percorsi. La proiezione usa una camera fissa. Il dettaglio fine, gli avventori e le superfici nascoste dipendono dalla pittura. Spostare un volume lascia la pittura sulla linea di vista originale. Per cambiare la composizione serve aggiornare anche il master. Salva, genera Runtime e verifica prima di lanciare Test_Runtime.

## Prova in Unity

Apri `Assets/Scenes/Test_Authoring.unity` e premi Play. Controlla la dicitura **Mercante 03 · Walk D**. Nascondi gli indicatori con H. Dopo la camminata verso le scale premi E. In sala raggiungi prima il tavolo a sinistra e poi Tessa al bancone. Controlla i piedi in diagonale, il sorpasso della cameriera, la rotazione al bancone e il rientro. F2 mantiene A2 dipinto per il confronto. In Scene la posa di anteprima resta quella dipinta. Ripeti in `Test_Runtime` e in **Kings → Factory → Confronti → Facciata originale e Sala A**.

Se compare **Errore 3D · A2 2D**, ferma Play ed esegui **Kings → Factory → Reimporta e verifica Mercante 03**. Il comando riguarda solo l’FBX condiviso con B06 e B17 C4. Ripristina il rig Generic se necessario e verifica la risorsa caricata da Unity, la mesh e i nomi delle ossa. Dopo il messaggio **rig verificato** riprova Play. Il controllo è manuale.

## Scheda di collaudo · § 10

| Ambito | Esito |
|---|---|
| Importazione 03 · base f98ec0d | Il file conservava il rig ma il profilo era None. Configurato Generic con gerarchia esposta e quattro influenze per vertice. Sorgente invariata. In Blender 4.3.2 su Linux verificati una mesh, 10.840 vertici, 67 ossa, 65 gruppi pesati e nessuna clip. Verificati 20 nomi di ossa e il ritorno alla posa iniziale dopo rotazioni di coscia, gamba, braccio, mano e testa. Il numero di vertici Unity può variare. In Editor verificare avvio, F2 due volte e rientro dalla sala. Importazione e Play ancora da confermare. |
| Sala A · base 2798e6b | B17 con 309 volumi, 30 punti per i gesti, servizio, quinte e 10 luci. Il proiettore usa SalaA_D.jpg 3840 × 2160 e lo shader condiviso con C4. Arrivo a Tessa (2012,1456), scala al banco 0,745 della scala indoor al primo piano. Retrobottega e menestrello usano punti di approccio nel corridoio. |
| Verifica esterna | Linux, Blender 4.3.2. 230.400 raggi dal centro ottico sui volumi senza buchi. La misura controlla la copertura della camera. Il dettaglio delle singole forme resta da esaminare con F3. Dalla radice esegui `python3 Tools/B17/check_sala_a.py` con PyYAML per verificare riferimenti e accessi. |
| In sospeso per Sala A | Importazione e shader in Unity, giro B05 → tavolo → Tessa → B05, cambio di profondità della cameriera, presa al banco, due esportazioni su copie e misura dei tempi in Play. |
| Riferimento precedente | B05 v48 e B17 v43. Nessun aggiornamento del sito o del gioco. La D deriva dal prototipo 2D KM_Alle_Guardie a 1,2×. Il rig 03 è quello fornito per B06 con abito proprio. Nessuna clip Walk nel suo FBX. |
| Scala 03 · prima del passaggio al 135% indoor | Revisione sulla base `543d6d5`. Altezza a schermo di B06 come riferimento. In 3D i profili Street03 e Hall03 mantengono una prospettiva leggera e il moltiplicatore del prefab. Il personaggio fa più passi per percorrere la stessa distanza, alla stessa cadenza. Master, NPC, FBX, prefab e B06 invariati in questa revisione. |
| Misure storiche prima della modifica indoor | Linux x86_64 su AMD EPYC 9V74, Blender 4.3.2. Proiezione verticale della mesh prima delle occlusioni in 1920 × 1080. Mediana durante il cammino laterale circa 150 px in B05 e 144 px in B17. Fra gli ultimi e primi fotogrammi a piena luminosità sulla soglia si passa da 136 a 144 px. Il valore varia con orientamento, profondità e posa. |
| Limiti della prova di scala | In B17 la cameriera e il bancone risultano molto grandi rispetto al mercante. Prima della validazione controllare anche la seduta e la presa del foglio con Tessa. Aggiornati i controlli C# sui profili e sui passaggi ripetuti. .NET 8 e Unity assenti su questa macchina. Play, export ripetuto e prestazioni in Editor da verificare. |
| Movimento | Ricostruzione procedurale con IK, circa 11,6 fotogrammi originali a 30 Hz fra appoggi, arrotondati a 186 passi/min a regime dopo la variazione di velocità. Passo pari a 0,292 stature del modello, quattro appoggi per ciclo. Ingresso in camminata in 112 ms, uscita in 165 ms. B06 usa lo stesso campionatore sul proprio percorso. |
| Attori | Una sola istanza 3D condivisa. La pipa e il foglio usano gli accessori separati della Factory e la presa del 03. Le durate di riposo restano 8 e 16 s. Le animazioni NPC mantengono gli orologi esistenti. |
| Authoring | `Assets/FactoryTests/Locations/B05/B05_Authoring.prefab` e corrispondente B17. Verificati 99 e 116 oggetti, 125 e 475 canali e otto sezioni in ciascuna guida. Modificati solo nome del riferimento e testi. I dati dei prefab Runtime sono invariati. Le tre scene della prova usano Abito.jpg del 03 senza la mappa normali di A2. |
| Luce e quinte | Profili di statura e luci locali, ordine 45 in strada e 169 in sala. La scena conserva quinte e ombre. Correzione del rosso del 03 nello shader del test. |
| Prove esterne | Blender 4.3.2 e renderer esterno, Full HD a 60 fps. Percorso dalla facciata al bancone con tavolo e cameriera. L’anteprima usa gli atlanti Full HD e approssima illuminazione, ombre e gesti di contorno. Verificati riferimenti rispetto alla base, cadenza e appoggio teorico in otto direzioni a 24, 30, 60, 120 e 165 Hz. |
| Da verificare | Compilazione, Play e Profiler in Unity 6000.6.3f1, seduta, presa, pipa, F2, arresto e ritorno. Ripetere il collaudo in Collaudo_Authoring.md con variazioni su copie e doppio export manuale. Test .NET aggiornati e da eseguire. |

---

## Archivio · Mercante A2

# Mercante A2 · passo 03 e idle 02 in B05 e B17

Apri **Kings → Factory → Confronti → Facciata originale e Sala A** nella Factory con Unity 6000.6.3f1. Premi **Play** e dai il focus alla Game view. La scena usa due istanze dei prefab, una sola camera e un solo controller. Le azioni e la pergamena restano in memoria fino al reset.

## Prova del modello 3D

Al primo avvio controlla che in alto compaia **Tripo 03**. **F2** alterna il modello e A2 dipinto nella stessa posizione, anche a gioco in pausa. La simulazione mantiene il percorso e il tempo dello scambio. **R** ripristina il 3D e riparte da B05. In caso di errore di importazione il test mostra **Errore 3D** e conserva il confronto 2D. In quel caso controlla la Console e usa **Kings → Factory → Verifica movimento libero** prima di valutare il movimento.

A2 mantiene lo stesso scheletro nei due ambienti. La prova 03 usa quattro passi in 64 intervalli a 30 fps. A piena andatura sono **112,5 passi al minuto**. Dopo l’arresto si alternano gli idle della prova 02. La clip `relax` dura 8 s, poi `wait` dura 16 s. Per vedere la pipa di profilo, fermati rivolto a sinistra e premi **3**. La ricerca nella borsa comincia dopo circa 3 s, la prima boccata dopo 7,5 s. Prova anche a ripartire durante il gesto.

Il documento e la pergamena restano legati alle rispettive interazioni. La pipa e l’apertura della tasca sono nel modello 3D. Per il fumo il test riusa la texture della Factory in corrispondenza delle due espirazioni. Controlla in particolare i seguenti passaggi in Play.

- Cammina di profilo e in diagonale, poi cambia direzione con un clic ravvicinato. Cerca scivolamenti dello stivale in appoggio, soprattutto in salita e all’arresto.
- Entra, esci e rientra. Durante la dissolvenza osserva l’attacco del primo passo e le spalle. Non deve apparire la posa a T.
- Metti in pausa durante la consegna di Tessa e alterna **F2**. Verifica la presa sul bordo della pergamena e il rientro della mano verso la borsa. Riprova il passaggio seduto e in piedi, controllando ginocchia e veste.
- Usa **2** e **3** in entrambi i profili. Verifica polso, foglio e bocchino. Le animazioni di lettura, pipa, seduta e presa sono adattamenti di prova. Restano da rifinire in funzione del riscontro visivo.

## Giro di prova

1. Aspetta che A2 arrivi da sinistra e si fermi di spalle alla porta. Premi **E**. Osserva gli scarponi sugli scalini e gli stipiti durante il passaggio. All'ingresso in B17 lascia i comandi liberi. A2, visto da dietro, deve avanzare dal bordo inferiore verso la sala con le braccia raccolte. Ripeti correggendo subito la direzione con la tastiera.
2. In sala usa **WASD**, le frecce o il clic a terra. Prova anche le diagonali e rilascia i tasti. A2 deve respirare nell'ultima direzione di marcia. **H** nasconde gli indicatori, **L** commuta le luci animate e il loro contributo sul costume.
3. Attraversa la sala dal camino al bancone. Controlla il lato illuminato, il bordo del cappello, il contatto di ciascun piede e l'ombra sul pavimento. Al centro passa prima dietro e poi davanti alla cameriera. Alla stessa profondità la sommità del cappello dovrebbe superare di poco la sua testa.
4. Clicca il rombo di Tessa da lontano. All'arrivo A2 attende. Premi **E** per parlarle e di nuovo **E** per chiedere la pergamena. Confronta la posa libera con quella originale al bancone, soprattutto borsa, spalle e stivali. Il contatto avviene a 5,3 secondi. Chiudi con **Esc**. Prova anche la seduta al tavolo di sinistra e alzati con **E**.
5. Con gli indicatori visibili, clicca il rombo **Torna alla facciata** in basso al centro della sala. Da vicino premi **E** o clicca il suggerimento. A2 scende gli scalini. Rientra subito per controllare che rimanga un solo Mercante. Puoi provare anche il Gazzettino e il retro, che restano interazioni simulate.

**F1** apre i comandi, **Spazio** mette in pausa, **R** riparte dalla strada. Ripeti in 16:9 e ultrawide. In Modifica e in Play usa **Kings → Factory → Verifica movimento libero**. Per confrontare la versione precedente apri **Kings → Factory → Confronti → Movimento A2**.

## Regia di prova e riferimento per le nuove location

Il 25 dicembre 2026 il designer ha scelto di mantenere per ora la camminata 03 e gli idle 02 della [prova 1daa8c7](https://github.com/JeffBamba/KingsM_prefabFactoryTest/commit/1daa8c760293789dccd1eca86247d8e1c168548a). La [guida Codex, § 6.1](Docs/HUD3-Prefab.md#61-personaggi-e-ambiente) descrive cosa riusare e cosa ricalibrare per ogni nuova location.

Ripeti il giro dopo **R** per confrontare gli stessi eventi. Con **H** nascondi gli indicatori, con **Spazio** controlla un appoggio. I tre tasti numerici della fila superiore richiamano i gesti a comando quando A2 è libero e fermo.

| Prova | Cosa osservare | Segnale da correggere |
|---|---|---|
| Percorri il tavolo di B05 nei due versi, poi cambia direzione in diagonale | Lo scarpone in appoggio mantiene il punto sul selciato. L'altro si stacca, passa sotto il ginocchio e torna sul tallone. Il busto segue il carico | Pattinamento, ginocchio elastico, balzo del cappello o stivale che cambia misura |
| Avvicinati all'estremità del tavolo, indugia, attraversa e allontanati | Il più vicino rallenta il gesto, alza la testa verso A2, il compagno lo segue con un piccolo ritardo. Mano e boccale scendono insieme. Riprendono la conversazione anche se rimani lì | Due teste, presa persa, scatti dello sguardo, saluto continuo |
| In B17 prova separatamente le due coppie **sul fondo** | Reagisce il tavolo a cui sei vicino. L'altro prosegue. La seduta giocabile a sinistra conserva il suo comando | Reazione collettiva, attori che si fermano tutti o perdita del controllo di A2 |
| Resta fermo per 30 s. Poi prova **1** sguardo, **2** documento, **3** pipa | Il respiro continua. Lo sguardo precede il busto. Per gli oggetti A2 si gira di profilo, porta la mano alla borsa e poi in alto. Controlla posizione di polso, foglio e bocchino. Riparti durante una boccata | Accessorio sospeso, cambio di posa vistoso, ritardo dell'input o gesto che riparte dopo un'interazione |
| Segui cameriera, gatto, menestrello, lettrice, passanti e cavallo | Prova il sorpasso della cameriera, osserva vassoio e piedi. La lettrice esce una sola volta. I passanti spariscono dietro l'arco | Più comparse che partono e si fermano nello stesso istante, vassoio che scivola |
| Confronta almeno 30 s per ambiente alternando **L** | I colpi d'aria muovono una sorgente alla volta. In B17 osserva fumo, braci, camino e lampadario. In B05 osserva lanterne, fronde e spruzzi in vasca. La luce sul mantello dipende da dove si trova A2 | Lampeggio dell'intera stanza, finestre pulsanti, fumo sempre uguale o variazioni invisibili al normale zoom |

### Come si mescolano i movimenti

1. **Precedenza al gioco.** Il cambio di ambiente, la seduta e lo scambio con Tessa comandano la posa. La consegna resta a 5,3 s. Il movimento prende subito il controllo. Braccio, oggetto e sguardo si rilasciano entro 165 ms. Una pausa ferma anche i tempi secondari.
2. **Piedi e distanza percorsa.** La clip copre 1,476 unità in 2,133 s. Il rig è inclinato di 15°. La velocità alla statura di riferimento di 480 px è circa 346,6 px/s. Il motore calcola la distanza sul pavimento e usa la stessa scala all’inizio di ogni passo di simulazione. La cadenza scende durante il rallentamento finale verso una destinazione e si ferma a riposo. I quattro gradini occupano un ciclo in ciascun verso. La miscelazione sale in 112 ms e cala in 165 ms. F2 mantiene il percorso e la fase del 3D.
3. **Attesa e accessori.** Le due clip di attesa condividono la posa di raccordo. Con **1** riparti da `relax`, con **3** da `wait`. **2** conserva la lettura del documento per 4,8 s. La regia degli idle riparte dopo un movimento o un’interazione. In pausa anche borsa, pipa e fumo si fermano. Il confronto dipinto usa la sua pipa e i suoi gesti. Il modello 3D mostra solo il fumo aggiuntivo dell’atlante durante `wait`.
4. **Un tempo per azione condivisa.** Mantieni mano, oggetto e volto sullo stesso tempo locale. Per la cameriera deriva il passo dalla traslazione del contatto a terra. Le velocità di base rispetto alle tracce sono 1,42× fuori, 1,34× e 1,26× per i tavoli in sala, 1,16× per il servizio. Il secondo commensale usa il 95% della cadenza, con variazioni individuali. Alterna gesto deciso, tenuta e rilascio.
5. **Attenzione locale.** Dopo 180 ms di presenza, primo sguardo con 30–110 ms di ritardo, secondo con 250–510 ms. Entrata morbida di 330 ms, attenzione di 1,3–2,9 s, uscita di 470 ms. Il tempo del gesto rallenta fino a fermarsi e riprende dalla fase sospesa. Per ripetere servono uscita, rientro e almeno 4,8 s dall'inizio della risposta precedente. La fascia d'uscita più ampia evita continui cambi sul confine.
6. **Luci ed effetti locali.** In ogni intervallo di 3,65 s una sorgente viene scelta con ritardo variabile fra 0,21 e 1,58 s. Al calo e alla ripresa segue una seconda variazione in uno dei due versi. Finestra quasi stabile, camino più ampio, lampadario con inerzia. Il fumo si stringe o si allarga cambiando direzione. La sequenza è riproducibile e indipendente dai fotogrammi. Il gioco conserva la lettura delle sagome anche nel minimo di luce.

Per una revisione registra ambiente, posizione, direzione e istante da **R**. Valuta prima la leggibilità a inquadratura intera, poi mani, appoggi e bordi a 1:1. Riporta a parte l’esito di ciascuna interazione e le misure in Unity.

## Scheda della prova

| Campo | Valore |
|---|---|
| ID e ambito | B05 Facciata e B17 Sala, ingresso e uscita dalla Taverna. Otto punti di interazione nel simulatore. Nessun salvataggio |
| Sito HUD 3.0 | Livelli della prova v49 e Mercante A2 fornito dal designer con Tripo. Le variazioni di regia si provano nella Factory. Scene di lavoro 4K a livelli, atlanti e tracce condivisi con il sito. Riferimento B17 della prova `80953f3fc0ebce54d972e08e3c80c23832fbbc7c03354f5ea57ca430274a8082`. Originali appiattiti e pareri conservati. Il rig richiede controllo manuale |
| Ricostruzione | Inquadratura fissa 3840 × 2160. In B05 la statura passa da 321 px sulla soglia a 383 alla base degli scalini. In B17, 483 al banco e 565 accanto alla cameriera di circa 539, cappello incluso. Valori di prova, da valutare in Play |
| Comportamento | Un solo A2 visibile. Rotazione continua, miscelazione di relax, wait e walk con fase del passo calcolata dalla distanza, ingresso e seduta. La mano segue la traccia 69 allo scambio. La traccia 63 conserva la pergamena. F2 abilita il rig dipinto |
| Factory | Base `e389f7b6f705214c135151d0b9df14103602b294` su `codex/movimento-libero`. Istanze di `Assets/B05/Prefabs/B05_Facciata.prefab` e `Assets/B17/Prefabs/B17_Taverna.prefab`. Codice in `Kings.Factory.FreeWalk` con estensione di `Kings.B17` via asmref. Pacchetti invariati |
| Gioco | Nessuna integrazione. Gioco, pacchetti ed export invariati |
| Quinte | B05, passanti 31, ombra 43, A2 45, stipiti 60 e primo piano 61. B17, ombra di A2 114, A2 libero 169, cameriera con vassoio 168 o 170 secondo i piedi con tolleranza 5 px, tavolo e sedie 171 prima dei bagliori. Controllare l'incrocio nelle due direzioni e la seduta |
| Sagomatura | Maschere originali. Modello Tripo con 11.805 vertici sorgente, 12.354 facce e 23.016 triangoli in Blender. 69 ossa, 62 gruppi, massimo quattro influenze per vertice. Il conteggio dei vertici importati in Unity può variare in corrispondenza delle UV e delle normali |
| Riuso delle pose | Un solo FBX istanziato all’avvio, un grafo manuale e tre clip. La pausa congela posa e movimento. La selezione F2 richiede un aggiornamento della vista anche in pausa. Durante il confronto 2D si conserva la fase del passo del 3D |
| Compressione | Animazione per articolazioni, senza sequenze di immagini. KML1 a 12 byte per campione con interpolazione. 70 tracce esterne (211.536 byte) e 7 per la cameriera (4.356 byte). Importazione sRGB senza mipmap né lettura CPU degli atlanti |
| Proiezione | Shader URP Kings/Factory/Mercante Tripo. Colore e normali 2048 × 2048, mipmap, luci locali da WalkLighting. Omettiamo metallicità e rugosità per la resa dipinta. Ombra morbida approssimata da appoggi e articolazioni. Profondità della figura 1,65, accessori 1,0 e distanza minima della geometria opaca B17 2,56. Parallasse disattivato |
| Consegna Full HD | Nessun export in questa fase. Atlante del test 1536 × 768, circa 4,5 MiB in RGBA32. Palette comune alla scena esterna al crepuscolo e alla luce calda interna, con risposta distinta per profilo |
| Verifica Tripo | FBX controllato in Blender 4.3.2 su 241 campioni di relax, 481 di wait e 65 di walk. Spostamento di walk 1,476. Controllati il raccordo degli idle, i quattro appoggi e i controlli Pipe e Pouch. I due idle coincidono con la geometria della prova 02. Il motore compensa lo spostamento importato, conservando le oscillazioni. Simulati rotazione, distanza, accessori, cambio di modello, ingresso, seduta e visibilità della pergamena al contatto. Da verificare in Unity il risultato sul rig, gli appoggi e le prese |
| Collaudo | Simulati cinque giri per frequenza a 24, 30, 60, 120 e 165 Hz, mantenendo la pergamena nei rientri. Verificati 112,5 passi/min a pieno input orizzontale, in profondità e in diagonale nei due ambienti, le due espirazioni, l’arresto e il passaggio F2 con una sola pipa. Testati input logici, prossimità, reset, otto direzioni, ordine della cameriera, sorgenti e ombre. Controllate le mesh per 1200 fotogrammi in ciascun ambiente e un profilo sintetico senza istanza di B17. Altri 30 s per ambiente con gesti, sguardi ai tre tavoli e interruzioni, più 90 s di eventi luminosi |
| Prestazioni | Un renderer con skinning e un passaggio per le ombre, più gli accessori quando visibili. Il renderer degli sguardi resta disattivato a riposo. Due gruppi sostituiscono le comparse e le luci esterne, 140 e 18 triangoli. In sala sono predisposti tredici renderer, incluso quello degli sguardi. I due atlanti aggiuntivi 2048 × 928 e 512 × 352 richiedono circa 7,94 MiB in RGBA32. Tempi CPU/GPU, memoria effettiva, import, compilazione URP, Play e build da verificare in Unity |
| Decisioni | Passo 03 e idle 02 adottati come riferimento di lavoro nella guida della Factory. Restano da valutare le singole interazioni e l’eventuale passaggio al gioco. Per il confronto sono disponibili anche B05 isolata e B17 storica |

## Riproducibilità

L’FBX sotto `Assets/FactoryTests/FreeWalk/Resources` corrisponde a `Mercante_A2_Prova_03.fbx`. È importato come Generic, senza materiali automatici. Il test verifica i nomi e le durate delle tre clip, la presenza di Pipe e Pouch e il movimento della caviglia. La cartella Resources è esclusiva della Factory e il suo contenuto resta nelle build della Factory. Non trasferirla nel pacchetto del gioco.

Dalla radice della Factory esegui `dotnet run --project Tools/FreeWalk/FreeWalkChecks.csproj` con .NET 8 per il collaudo logico. Per verificare mesh, pesi, cicli e distanza dalla geometria opaca esegui `blender --background --factory-startup --python-exit-code 1 --python Tools/FreeWalk/check-tripo.py` dalla radice. Il controllo riguarda l’FBX sorgente. In Unity il comando del menu verifica i riferimenti e la presenza delle clip. All’avvio il controller controlla che l’animazione muova la caviglia rispetto al bacino.

Per i nuovi livelli esegui `node Tools/FreeWalk/bake-life.cjs` dalla radice con Node e sharp 0.35.6. I tagli della facciata e le aree di riferimento vengono da B05. In `SourceArt/FreeWalk`, Arco contiene il fondo ricostruito, Bacheca le due viste della lettrice e Servizio la posa di partenza della cameriera di B17. I dati sono già inclusi nella scena. Le tracce sono state campionate in simulazione per 30 secondi a 120 Hz, compresa l'uscita della lettrice. Controllata la posizione delle maniche in vista frontale e posteriore durante il passo e a riposo. Verificate in proiezione software le otto viste e due fasi del passo per vista. Controllare ancora in Play le giunzioni dei ritagli, il passaggio di profilo e il peso percepito dei passi.

Dalla radice del progetto esegui `dotnet run -c Release --project Tools/FreeWalk/FreeWalkChecks.csproj` con .NET 8. La verifica C# preliminare usa moduli di riferimento UnityEngine e sostituti per input ed Editor. Il controllo HLSL autonomo e la ricostruzione software dei fotogrammi non coprono l'importazione in Unity.

Il profilo e la proiezione sono in [ActorProfile](Assets/FactoryTests/FreeWalk/Rig/ActorProfile.cs) e [ActorShadow](Assets/FactoryTests/FreeWalk/Rig/ActorShadow.cs). La configurazione delle due location è in [WalkLighting](Assets/FactoryTests/FreeWalk/WalkLighting.cs). Per provare un altro prefab si può istanziare `A2View(parent, atlas, profile, shader)` con un parent allineato alla stessa proiezione. Ogni ambiente richiede riferimenti di statura, luci e livelli delle quinte propri. Per gli attori mobili si collega il contatto con il terreno a `OtherOrder`.

L'atlante e i pivot sono già inclusi. Per rigenerarli usa Node con sharp 0.35.6 e `node Tools/FreeWalk/bake-tavern.cjs`. La sorgente Sguardi aggiunge sei volti e gli accessori nell’area libera dell’atlante.

| File | SHA-256 |
|---|---|
| `Assets/FactoryTests/FreeWalk/Resources/KM_Factory_MercanteA2.fbx` | `1fef03569871ed9e94d7360fe6f2f368b123f739aec0f40a606448b02bb9040d` |
| `Assets/FactoryTests/FreeWalk/MercanteA2.jpg` | `6c3b23764c2320d77df475f63fd23f00d334a30d519347aaa880e3e8dfb77443` |
| `Assets/FactoryTests/FreeWalk/MercanteA2_N.jpg` | `9b7a08e45a2e1c7f2b00a2fb370b9d3c453eb2d6eebf5bf5cfa92107e32c8245` |
| `SourceArt/FreeWalk/MercanteB17.png` | `318ab47e84537e1fe9692dd4c095279ba568aac8b129e54447dae13e8798323c` |
| `SourceArt/FreeWalk/Sguardi.png` | `fc1237ce40b3d3cc0ee456b854e00435ddf510be69f8c1351c7486bb79e91935` |
| `Assets/FactoryTests/FreeWalk/A2_Taverna.png` | `5103e68211fc8793cb301c034540fc01cebfb17cfbc6ef3879515f06ef05be1b` |
