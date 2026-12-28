# B05 e B17 · Prova di Authoring in Factory

26 dicembre 2026 · Base Factory `894c288b045ddf9f2dfa31bb05ad3802fd2e6299` · Branch di prova `codex/authoring-b05-b17`

**Stato della prova** — Superati i controlli esterni. Restano aperti importazione, salvataggio, confronto visivo, verifica funzionale e misure in Unity 6000.6.3f1. L’ambiente di sviluppo usato per questa prova non disponeva dell’Editor. I quattro prefab e le due scene di test sono stati preparati come asset serializzati fuori da Unity. L’esportazione tramite il pulsante dell’Inspector deve ancora essere eseguita nell’Editor.

## Prima modifica

1. Apri **Kings → Factory → Authoring → Apri B05** oppure **Apri B17**. Sulla radice espandi la categoria e premi **Seleziona**. Per rientrare premi **Torna alla guida**.
2. Scegli **Mostra anteprima** e modifica il Transform di un oggetto nella Hierarchy. Nel Quadro 4K un’unità locale corrisponde a un pixel. Prova a sommare 12 alla X del tavolo. Premi **Aggiorna anteprima**. La posa in Scene è statica, il Mercante 3D e le animazioni si vedono in Play.
3. Salva il prefab con **Ctrl+S**. Prova la sorgente in `Assets/Scenes/Test_Authoring.unity`. Torna al prefab salvato e premi **Genera Runtime**, poi **Verifica**. Ripeti per ogni ambiente modificato.
4. Apri `Assets/Scenes/Test_Runtime.unity` e premi Play. Confronta con Test_Authoring. Le sole modifiche a un’istanza in scena non entrano nell’esportazione. Applica quelle da conservare alla sorgente.

Le [istruzioni di produzione](Docs/HUD3-Prefab.md#51-authoring-per-ogni-location) descrivono i comandi e le dipendenze. I prefab di partenza e i master restano invariati. Alcuni script e shader sono condivisi e richiedono anche un controllo della scena originale in Play.

## Controlli eseguiti fuori da Unity

| Verifica | B05 | B17 |
|---|---:|---:|
| GameObject salvati nella sorgente, inclusi gruppi e controlli | 99 | 116 |
| Associazioni univoche ai canali artistici | 125 | 475 |
| Sezioni con istruzioni e oggetto collegato | 8 | 8 |
| Campioni concordanti su 10 s fra riferimento, Authoring e Runtime | 61 su 61 | 61 su 61 |
| Campioni concordanti tra sorgente modificata e piano ottimizzato | 61 su 61 | 61 su 61 |

- `python3 Tools/Authoring/check.py` ha letto le gerarchie YAML, i riferimenti e i piani iniziali. In cinque esecuzioni ha confrontato le impronte delle sequenze ordinate di vertici, UV e colori prodotte in una simulazione .NET. La prova non rasterizza i pixel.
- In entrambe le location ho simulato tavolo +12 in X, prima luce +20 in X e punto intermedio del percorso +12 in Y. Il piano è rimasto uguale dopo una seconda compilazione e una rilettura JSON. Verificati cambiamento della geometria, posizione della luce, deviazione, indicatori, attraversamento della porta, raggiungibilità e allineamento della seduta. In B17 ho controllato gli ordini di disegno di cameriera e tavolo. Ho spostato separatamente anche una parte ritagliata per ambiente.
- Superate le quattro suite B05Checks, B17Checks, RenderChecks e FreeWalkChecks. B05 copre 6.461 pose in strada e 2.801 sulle scale. B17Checks esegue 180 controlli. La prova del movimento include andata e ritorno a cinque frequenze fra 24 e 165 Hz.
- Blender 4.3.2 ha controllato il Mercante A2 originale, 69 ossa, 62 gruppi di pesi e le tre animazioni relax, wait e walk. Modelli e clip sono invariati.
- La compilazione di controllo C# con riferimenti UnityEngine e sostituti per Editor e input ha chiuso con zero errori e avvisi. Sono passati 16 controlli HLSL su quattro shader con glslang e funzioni URP simulate. La compilazione nativa Unity e URP rimane da verificare.

## Costi osservati nella simulazione

Mediana di cinque esecuzioni .NET 8 Release con `DOTNET_TieredCompilation=0`. Ogni intervallo misura 1.200 passi. I conteggi comprendono i renderer creati dal simulatore, inclusi quelli disattivati, e le assegnazioni di vertici alle mesh. I tempi riguardano il processo di prova senza GPU.

| Ambiente | Modalità | Renderer | Assegnazioni | Tempo totale mediano |
|---|---|---:|---:|---:|
| B05 | Riferimento | 14 | 6.000 | 32,95 ms |
| B05 | Authoring | 95 | 100.800 | 28,57 ms |
| B05 | Runtime | 14 | 6.000 | 22,64 ms |
| B17 | Riferimento | 13 | 10.800 | 28,14 ms |
| B17 | Authoring | 84 | 48.360 | 34,79 ms |
| B17 | Runtime | 13 | 10.800 | 35,64 ms |

Il Runtime iniziale recupera i conteggi del riferimento. La dispersione dei tempi è elevata, soprattutto in B17. Da questi dati non si possono dedurre gli FPS, le chiamate di disegno o un guadagno di tempo in Unity. Cambiare materiali o spostare parti che condividevano una mesh può aumentare i gruppi di disegno. Nella prova aggiuntiva di B05 lo spostamento della singola parte ha portato il conteggio a 84 renderer. Misurare anche questa configurazione prima di approvarla.

## Verifiche aperte in Unity

1. Importare su `main` della Factory, controllare la Console, l’apertura di entrambi gli Authoring e i pulsanti della guida. Provare anche rotazione, scala, visibilità, cambio di materiale e texture. Verificare che il salvataggio non includa l’anteprima.
2. Fuori da Play e da Prefab Mode, scegliere **Kings → Factory → Authoring → 1 - Prova salvataggio e modifiche su copie**. Il comando usa una cartella dedicata e verifica doppia esportazione, salvataggio e riapertura di una scena temporanea, poi la rimuove. Seleziona `Modifiche.prefab` e aprilo con **Kings → Factory → Authoring → Apri confronto su copie**.
3. Misurare Test_Authoring, Test_Runtime e la copia. Per aggiungere il confronto storico, misurare prima **Kings → Factory → Confronti → Facciata originale e Sala A**. In ogni scena avviare Play, attendere Tripo 03 e scegliere **Kings → Factory → Authoring → 2 - In Play misura e confronta la scena attiva**. Mantenere visibile Game alla stessa risoluzione. Il comando registra 240 frame per ambiente e salva PNG e misure in `Library/KM-Authoring`.
4. Confrontare inquadratura, luce su A2, contorni e stile dei campioni iniziali al 100%. Controllare in movimento occlusione del tavolo, cameriera nei due versi, seduta, consegna con Tessa, ritorno e zone cliccabili dopo le modifiche. Confrontare Full HD, 4K e ultrawide ripartendo dal riferimento. Registrare hardware, tempi CPU/GPU, GC e batch nel Profiler. Segnare i dati indisponibili.
5. Gli elementi separati conservano ritagli e UV degli atlanti. Alcuni dettagli e aloni sono dipinti nella stessa superficie. Per muoverli singolarmente occorre separare il livello e ricostruire il fondo prima dell’approvazione. Controllare le parti scoperte quando si spostano le quinte.

**Approvazione in sospeso.** La prova riguarda esclusivamente la Factory. Nessuna integrazione nel gioco.
