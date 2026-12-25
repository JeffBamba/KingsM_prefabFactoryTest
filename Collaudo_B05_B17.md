# Prova di A2 tra la facciata e la sala

Apri [Test_B05_B17.unity](Assets/Scenes/Test_B05_B17.unity) nella Factory con Unity 6000.6.3f1. Premi **Play** e dai il focus alla Game view. La scena usa due istanze dei prefab, una sola camera e un solo controller. Le azioni e la pergamena restano in memoria fino al reset.

## Giro di prova

1. Aspetta che A2 arrivi da sinistra e si fermi di spalle alla porta. Premi **E**. Osserva gli scarponi sugli scalini e gli stipiti durante il passaggio. All'ingresso in B17 lascia i comandi liberi. A2, visto da dietro, deve avanzare dal bordo inferiore verso la sala con le braccia raccolte. Ripeti correggendo subito la direzione con la tastiera.
2. In sala usa **WASD**, le frecce o il clic a terra. Prova anche le diagonali e rilascia i tasti. A2 deve respirare nell'ultima direzione di marcia. **H** nasconde gli indicatori, **L** commuta le luci animate e il loro contributo sul costume.
3. Attraversa la sala dal camino al bancone. Controlla il lato illuminato, il bordo del cappello, il contatto di ciascun piede e l'ombra sul pavimento. Al centro passa prima dietro e poi davanti alla cameriera. Alla stessa profondità la sommità del cappello dovrebbe superare di poco la sua testa.
4. Clicca il rombo di Tessa da lontano. All'arrivo A2 attende. Premi **E** per parlarle e di nuovo **E** per chiedere la pergamena. Confronta la posa libera con quella originale al bancone, soprattutto borsa, spalle e stivali. Il contatto avviene a 5,3 secondi. Chiudi con **Esc**. Prova anche la seduta al tavolo di sinistra e alzati con **E**.
5. Con gli indicatori visibili, clicca il rombo **Torna alla facciata** in basso al centro della sala. Da vicino premi **E** o clicca il suggerimento. A2 scende gli scalini. Rientra subito per controllare che rimanga un solo Mercante. Puoi provare anche il Gazzettino e il retro, che restano interazioni simulate.

**F1** apre i comandi, **Spazio** mette in pausa, **R** riparte dalla strada. Ripeti in 16:9 e ultrawide. In Modifica e in Play usa **Kings → Factory → Verifica movimento libero**. Per confrontare la versione precedente apri [Test_Movimento.unity](Assets/Scenes/Test_Movimento.unity).

## Regia da controllare

- Premi **R**, poi **H**. Per circa 18 secondi resta fuori. Al tavolo l'uomo in blu porta il boccale alla bocca, lo abbassa e conversa. L'altro risponde e assaggia il pane attorno al settimo secondo. Controlla il contatto fra mani, oggetti e viso a 1:1.
- La donna esamina i fogli, si gira dopo circa 5 secondi, passa davanti al cavallo ed esce a destra intorno al decimo secondo. Esce una sola volta per prova. Il tempo della strada continua anche in sala. **R** la riporta alla bacheca.
- Guarda in fondo all'arco a sinistra. I passanti entrano ed escono dietro la muratura. Sulla destra controlla il getto, gli spruzzi e i cerchi nella vasca. Le fronde alte rispondono alla brezza con ritardi diversi. Acqua e fronde sono dettagli mobili sovrapposti al dipinto.
- Premi **L** nelle due location. Le finestre sono quasi ferme, le lanterne risentono del vento. In sala il camino ha variazioni più ampie delle candele e il lampadario oscilla appena. La luce sul costume segue le sorgenti vicine.
- Segui la cameriera per un attraversamento completo. Verifica gli appoggi, il ritardo della gonna e la stabilità del vassoio. Gli avventori, il menestrello e il gatto seguono tempi distinti. Tessa e il Mercante condividono il tempo della pergamena.
- Confronta [B05 · Play 4K](https://kings-merchant-mvp5-workspace.ceruleandart.chatgpt.site/#luoghi/b05) e [B17 · Demo Play](https://kings-merchant-mvp5-workspace.ceruleandart.chatgpt.site/#luoghi/b17/7). Il movimento libero e il cambio di stanza si provano in Unity.

## Scheda della prova

| Campo | Valore |
|---|---|
| ID e ambito | B05 Facciata e B17 Sala, ingresso e uscita dalla Taverna. Otto punti di interazione nel simulatore. Nessun salvataggio |
| Sito HUD 3.0 | Base del sito v48. Scene di lavoro 4K a livelli, atlanti e tracce condivisi con il sito. Riferimento B17 della prova `80953f3fc0ebce54d972e08e3c80c23832fbbc7c03354f5ea57ca430274a8082`. Originali appiattiti e pareri conservati. Il rig richiede controllo manuale |
| Ricostruzione | Inquadratura fissa 3840 × 2160. In B05 la statura passa da 321 px sulla soglia a 383 alla base degli scalini. In B17, 483 al banco e 565 accanto alla cameriera di circa 539, cappello incluso. Valori di prova, da valutare in Play |
| Comportamento | Un solo A2 visibile. Otto direzioni in cammino e a riposo. Dialogo con Tessa, pergamena e seduta usano il rig originale, con luce già dipinta. Il cambio di disegno di borsa e maniche può restare percepibile. La proiezione dell'ombra segue il rig attivo |
| Factory | Base `e54b907e9ac058ca73a82fdbb40d7e04d226c250` su `codex/movimento-libero`. Istanze di `Assets/B05/Prefabs/B05_Facciata.prefab` e `Assets/B17/Prefabs/B17_Taverna.prefab`. Codice in `Kings.Factory.FreeWalk` con estensione di `Kings.B17` via asmref. Pacchetti invariati |
| Gioco | Nessuna integrazione. Restano invariati il gioco, gli export e la guida. Attesa la valutazione del designer |
| Quinte | B05, passanti 31, ombra 43, A2 45, stipiti 60 e primo piano 61. B17, ombra di A2 114, A2 libero 169, cameriera con vassoio 168 o 170 secondo i piedi con tolleranza 5 px, tavolo e sedie 171 prima dei bagliori. Controllare l'incrocio nelle due direzioni e la seduta |
| Sagomatura | Sagome e maschere dei prefab invariate. Cinque parti per direzione, stivali e maniche separati. Arti nascosti nelle viste di profilo ricostruiti dall'arto visibile. Mesh del corpo di 64 triangoli in cammino. Controllare bordi e articolazioni in Play |
| Riuso delle pose | UV del corpo aggiornate al cambio di direzione. Indici dell'ombra aggiornati al cambio di geometria. Durante la pausa il controller interrompe gli aggiornamenti di posa |
| Compressione | Animazione per articolazioni, senza sequenze di immagini. KML1 a 12 byte per campione con interpolazione. 70 tracce esterne (211.536 byte) e 7 per la cameriera (4.356 byte). Importazione sRGB senza mipmap né lettura CPU degli atlanti |
| Proiezione | Shader URP `Kings/Factory/Actor`. Profili 2,5D con sorgenti calibrate sulle luci dipinte, contrasto, luce di bordo, contatti e sagoma proiettata sul pavimento. Le fonti non vengono rilevate automaticamente dalle Light di Unity. Parallasse disattivato |
| Consegna Full HD | Nessun export in questa fase. Atlante del test 1536 × 768, circa 4,5 MiB in RGBA32. Palette comune alla scena esterna al crepuscolo e alla luce calda interna, con risposta distinta per profilo |
| Collaudo | Simulati cinque giri per frequenza a 24, 30, 60, 120 e 165 Hz, mantenendo la pergamena nei rientri. Testati input logici, prossimità, reset, otto direzioni, ordine della cameriera, sorgenti e ombre. Controllate le mesh per 1200 fotogrammi in ciascun ambiente e un profilo sintetico senza istanza di B17 |
| Prestazioni | Due renderer per A2 in strada. Due gruppi sostituiscono le comparse e le luci esterne, 140 e 18 triangoli. In sala il conteggio simulato rimane di dodici renderer. I due atlanti aggiuntivi 2048 × 928 e 512 × 352 richiedono circa 7,94 MiB in RGBA32. Tempi CPU/GPU, memoria effettiva, import, compilazione URP, Play e build da verificare in Unity |
| Decisioni | Guida comune e passaggio nel gioco subordinati a una successiva decisione. Per il confronto sono disponibili anche Test_B05 e Test_field. Nessun merge |

## Riproducibilità

Per i nuovi livelli esegui `node Tools/FreeWalk/bake-life.cjs` dalla radice con Node e sharp 0.35.6. I tagli della facciata e le aree di riferimento vengono da B05. In `SourceArt/FreeWalk`, Arco contiene il fondo ricostruito, Bacheca le due viste della lettrice e Servizio la posa di partenza della cameriera di B17. I dati sono già inclusi nella scena. Le tracce sono state campionate in simulazione per 30 secondi a 120 Hz, compresa l'uscita della lettrice. Controllata la posizione delle maniche in vista frontale e posteriore durante il passo e a riposo. Verificate in proiezione software le otto viste e due fasi del passo per vista. Controllare ancora in Play le giunzioni dei ritagli, il passaggio di profilo e il peso percepito dei passi.

Dalla radice del progetto esegui `dotnet run -c Release --project Tools/FreeWalk/FreeWalkChecks.csproj` con .NET 8. La verifica C# preliminare usa moduli di riferimento UnityEngine e sostituti per input ed Editor. Il controllo HLSL autonomo e la ricostruzione software dei fotogrammi non coprono l'importazione in Unity.

Il profilo e la proiezione sono in [ActorProfile](Assets/FactoryTests/FreeWalk/Rig/ActorProfile.cs) e [ActorShadow](Assets/FactoryTests/FreeWalk/Rig/ActorShadow.cs). La configurazione delle due location è in [WalkLighting](Assets/FactoryTests/FreeWalk/WalkLighting.cs). Per provare un altro prefab si può istanziare `A2View(parent, atlas, profile, shader)` con un parent allineato alla stessa proiezione. Ogni ambiente richiede riferimenti di statura, luci e livelli delle quinte propri. Per gli attori mobili si collega il contatto con il terreno a `OtherOrder`.

L'atlante e i pivot sono già inclusi. Per rigenerarli usa Node con sharp 0.35.6 e `node Tools/FreeWalk/bake-tavern.cjs`. Due generazioni consecutive hanno prodotto gli stessi hash.

| File | SHA-256 |
|---|---|
| `SourceArt/FreeWalk/MercanteB17.png` | `318ab47e84537e1fe9692dd4c095279ba568aac8b129e54447dae13e8798323c` |
| `Assets/FactoryTests/FreeWalk/A2_Taverna.png` | `9b3f48119c5cbb6dc8b1b6edb44d90f477eac213f2747c8c10723fa144dc11e7` |
