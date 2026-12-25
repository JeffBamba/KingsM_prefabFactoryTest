# Prova di A2 tra la facciata e la sala

Apri [Test_B05_B17.unity](Assets/Scenes/Test_B05_B17.unity) nella Factory con Unity 6000.6.3f1. Premi **Play** e dai il focus alla Game view. La scena usa due istanze dei prefab, una sola camera e un solo controller. Le azioni e la pergamena restano in memoria fino al reset.

## Giro di prova

1. Aspetta che A2 arrivi da sinistra e si fermi di spalle alla porta. Premi **E**. Osserva gli scarponi sugli scalini e gli stipiti durante il passaggio. All'ingresso in B17 lascia i comandi liberi. A2, visto da dietro, deve avanzare dal bordo inferiore verso la sala con le braccia raccolte. Ripeti correggendo subito la direzione con la tastiera.
2. In sala usa **WASD**, le frecce o il clic a terra. Prova anche le diagonali e rilascia i tasti. A2 deve respirare nell'ultima direzione di marcia. **H** nasconde gli indicatori, **L** commuta le luci animate e il loro contributo sul costume.
3. Attraversa la sala dal camino al bancone. Controlla il lato illuminato, il bordo del cappello, il contatto di ciascun piede e l'ombra sul pavimento. Al centro passa prima dietro e poi davanti alla cameriera. Alla stessa profondità la sommità del cappello dovrebbe superare di poco la sua testa.
4. Clicca il rombo di Tessa da lontano. All'arrivo A2 attende. Premi **E** per parlarle e di nuovo **E** per chiedere la pergamena. Confronta la posa libera con quella originale al bancone, soprattutto borsa, spalle e stivali. Il contatto avviene a 5,3 secondi. Chiudi con **Esc**. Prova anche la seduta al tavolo di sinistra e alzati con **E**.
5. Con gli indicatori visibili, clicca il rombo **Torna alla facciata** in basso al centro della sala. Da vicino premi **E** o clicca il suggerimento. A2 scende gli scalini. Rientra subito per controllare che rimanga un solo Mercante. Puoi provare anche il Gazzettino e il retro, che restano interazioni simulate.

**F1** apre i comandi, **Spazio** mette in pausa, **R** riparte dalla strada. Ripeti in 16:9 e ultrawide. In Modifica e in Play usa **Kings → Factory → Verifica movimento libero**. Per confrontare la versione precedente apri [Test_Movimento.unity](Assets/Scenes/Test_Movimento.unity).

## Regia di prova · da valutare in Play

Questi valori sono un punto di partenza per la revisione artistica di **Test_B05_B17**. La guida di produzione resta in attesa dell'esito. Ripeti il giro dopo **R** per confrontare gli stessi eventi. Con **H** nascondi gli indicatori, con **Spazio** controlla un appoggio. I tre tasti numerici della fila superiore richiamano i gesti a comando quando A2 è libero e fermo.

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
2. **Piedi a distanza percorsa.** Alla statura di riferimento di 480 px la velocità orizzontale passa da 460 a 505 px/s. Il passo passa da 154 a 201 px, circa 2,51 appoggi al secondo. In profondità il fattore prospettico è 1,9. L'ampiezza sale in circa 111 ms e cala in 167 ms. La salita dura 1,53 s. Verifica prima l'appoggio e solo dopo le oscillazioni di busto e braccia.
3. **Gesti sopra il respiro.** Dopo 2,2–3,1 s di quiete parte una variazione. Sguardo 2,45 s, consultazione 4,8 s, pipa 5,35 s con due sbuffi. Tra due gesti intercorrono 1,6–3,15 s. La rotazione usa le viste dipinte adiacenti. Foglio e pipa sono gesti cosmetici e non modificano l'inventario.
4. **Un tempo per azione condivisa.** Mantieni mano, oggetto e volto sullo stesso tempo locale. Per la cameriera deriva il passo dalla traslazione del contatto a terra. Le velocità di base rispetto alle tracce sono 1,42× fuori, 1,34× e 1,26× per i tavoli in sala, 1,16× per il servizio. Il secondo commensale usa il 95% della cadenza, con variazioni individuali. Alterna gesto deciso, tenuta e rilascio.
5. **Attenzione locale.** Dopo 180 ms di presenza, primo sguardo con 30–110 ms di ritardo, secondo con 250–510 ms. Entrata morbida di 330 ms, attenzione di 1,3–2,9 s, uscita di 470 ms. Il tempo del gesto rallenta fino a fermarsi e riprende dalla fase sospesa. Per ripetere servono uscita, rientro e almeno 4,8 s dall'inizio della risposta precedente. La fascia d'uscita più ampia evita continui cambi sul confine.
6. **Luci ed effetti locali.** In ogni intervallo di 3,65 s una sorgente viene scelta con ritardo variabile fra 0,21 e 1,58 s. Al calo e alla ripresa segue una seconda variazione in uno dei due versi. Finestra quasi stabile, camino più ampio, lampadario con inerzia. Il fumo si stringe o si allarga cambiando direzione. La sequenza è riproducibile e indipendente dai fotogrammi. Il gioco conserva la lettura delle sagome anche nel minimo di luce.

Per una revisione registra ambiente, posizione, direzione e istante da **R**. Valuta prima la leggibilità a inquadratura intera, poi mani, appoggi e bordi a 1:1. L'approvazione estetica e le misure in Unity restano aperte.

## Scheda della prova

| Campo | Valore |
|---|---|
| ID e ambito | B05 Facciata e B17 Sala, ingresso e uscita dalla Taverna. Otto punti di interazione nel simulatore. Nessun salvataggio |
| Sito HUD 3.0 | Riferimento del sito v49. Le variazioni di regia si provano nella Factory. Scene di lavoro 4K a livelli, atlanti e tracce condivisi con il sito. Riferimento B17 della prova `80953f3fc0ebce54d972e08e3c80c23832fbbc7c03354f5ea57ca430274a8082`. Originali appiattiti e pareri conservati. Il rig richiede controllo manuale |
| Ricostruzione | Inquadratura fissa 3840 × 2160. In B05 la statura passa da 321 px sulla soglia a 383 alla base degli scalini. In B17, 483 al banco e 565 accanto alla cameriera di circa 539, cappello incluso. Valori di prova, da valutare in Play |
| Comportamento | Un solo A2 visibile. Otto direzioni in cammino e a riposo. Dialogo con Tessa, pergamena e seduta usano il rig originale, con luce già dipinta. Il cambio di disegno di borsa e maniche può restare percepibile. La proiezione dell'ombra segue il rig attivo |
| Factory | Base `af9e6b7f0978d3af941eb473c7743e678e88b2d0` su `codex/movimento-libero`. Istanze di `Assets/B05/Prefabs/B05_Facciata.prefab` e `Assets/B17/Prefabs/B17_Taverna.prefab`. Codice in `Kings.Factory.FreeWalk` con estensione di `Kings.B17` via asmref. Pacchetti invariati |
| Gioco | Nessuna integrazione. Restano invariati il gioco, gli export e la guida. Attesa la valutazione del designer |
| Quinte | B05, passanti 31, ombra 43, A2 45, stipiti 60 e primo piano 61. B17, ombra di A2 114, A2 libero 169, cameriera con vassoio 168 o 170 secondo i piedi con tolleranza 5 px, tavolo e sedie 171 prima dei bagliori. Controllare l'incrocio nelle due direzioni e la seduta |
| Sagomatura | Sagome e maschere dei prefab invariate. Cinque parti per direzione, stivali e maniche separati. Arti nascosti nelle viste di profilo ricostruiti dall'arto visibile. Mesh di A2 da 68 triangoli, inclusi due rettangoli per accessorio e fumo. Controllare bordi e articolazioni in Play |
| Riuso delle pose | UV aggiornate al cambio di direzione, durante la rotazione della testa e con gli accessori visibili. Indici dell'ombra aggiornati al cambio di geometria. Durante la pausa il controller interrompe gli aggiornamenti di posa |
| Compressione | Animazione per articolazioni, senza sequenze di immagini. KML1 a 12 byte per campione con interpolazione. 70 tracce esterne (211.536 byte) e 7 per la cameriera (4.356 byte). Importazione sRGB senza mipmap né lettura CPU degli atlanti |
| Proiezione | Shader URP `Kings/Factory/Actor`. Profili 2,5D con sorgenti calibrate sulle luci dipinte, contrasto, luce di bordo, contatti e sagoma proiettata sul pavimento. Le fonti non vengono rilevate automaticamente dalle Light di Unity. Parallasse disattivato |
| Consegna Full HD | Nessun export in questa fase. Atlante del test 1536 × 768, circa 4,5 MiB in RGBA32. Palette comune alla scena esterna al crepuscolo e alla luce calda interna, con risposta distinta per profilo |
| Collaudo | Simulati cinque giri per frequenza a 24, 30, 60, 120 e 165 Hz, mantenendo la pergamena nei rientri. Testati input logici, prossimità, reset, otto direzioni, ordine della cameriera, sorgenti e ombre. Controllate le mesh per 1200 fotogrammi in ciascun ambiente e un profilo sintetico senza istanza di B17. Altri 30 s per ambiente con gesti, sguardi ai tre tavoli e interruzioni, più 90 s di eventi luminosi |
| Prestazioni | Due renderer per A2 in strada e uno per gli sguardi, disattivato a riposo. Due gruppi sostituiscono le comparse e le luci esterne, 140 e 18 triangoli. In sala sono predisposti tredici renderer, incluso quello degli sguardi. I due atlanti aggiuntivi 2048 × 928 e 512 × 352 richiedono circa 7,94 MiB in RGBA32. Tempi CPU/GPU, memoria effettiva, import, compilazione URP, Play e build da verificare in Unity |
| Decisioni | Guida comune e passaggio nel gioco subordinati a una successiva decisione. Per il confronto sono disponibili anche Test_B05 e Test_field. Nessun merge |

## Riproducibilità

Per i nuovi livelli esegui `node Tools/FreeWalk/bake-life.cjs` dalla radice con Node e sharp 0.35.6. I tagli della facciata e le aree di riferimento vengono da B05. In `SourceArt/FreeWalk`, Arco contiene il fondo ricostruito, Bacheca le due viste della lettrice e Servizio la posa di partenza della cameriera di B17. I dati sono già inclusi nella scena. Le tracce sono state campionate in simulazione per 30 secondi a 120 Hz, compresa l'uscita della lettrice. Controllata la posizione delle maniche in vista frontale e posteriore durante il passo e a riposo. Verificate in proiezione software le otto viste e due fasi del passo per vista. Controllare ancora in Play le giunzioni dei ritagli, il passaggio di profilo e il peso percepito dei passi.

Dalla radice del progetto esegui `dotnet run -c Release --project Tools/FreeWalk/FreeWalkChecks.csproj` con .NET 8. La verifica C# preliminare usa moduli di riferimento UnityEngine e sostituti per input ed Editor. Il controllo HLSL autonomo e la ricostruzione software dei fotogrammi non coprono l'importazione in Unity.

Il profilo e la proiezione sono in [ActorProfile](Assets/FactoryTests/FreeWalk/Rig/ActorProfile.cs) e [ActorShadow](Assets/FactoryTests/FreeWalk/Rig/ActorShadow.cs). La configurazione delle due location è in [WalkLighting](Assets/FactoryTests/FreeWalk/WalkLighting.cs). Per provare un altro prefab si può istanziare `A2View(parent, atlas, profile, shader)` con un parent allineato alla stessa proiezione. Ogni ambiente richiede riferimenti di statura, luci e livelli delle quinte propri. Per gli attori mobili si collega il contatto con il terreno a `OtherOrder`.

L'atlante e i pivot sono già inclusi. Per rigenerarli usa Node con sharp 0.35.6 e `node Tools/FreeWalk/bake-tavern.cjs`. La sorgente Sguardi aggiunge sei volti e gli accessori nell’area libera dell’atlante.

| File | SHA-256 |
|---|---|
| `SourceArt/FreeWalk/MercanteB17.png` | `318ab47e84537e1fe9692dd4c095279ba568aac8b129e54447dae13e8798323c` |
| `SourceArt/FreeWalk/Sguardi.png` | `fc1237ce40b3d3cc0ee456b854e00435ddf510be69f8c1351c7486bb79e91935` |
| `Assets/FactoryTests/FreeWalk/A2_Taverna.png` | `5103e68211fc8793cb301c034540fc01cebfb17cfbc6ef3879515f06ef05be1b` |
