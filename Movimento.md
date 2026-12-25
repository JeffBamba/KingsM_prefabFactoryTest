# A2 · Movimento libero in Factory

Prova su **codex/movimento-libero**, dalla revisione `a91dac3e98539e0f518874881f4f7ebd302f8bee` della Prefab Factory. Apri **[Assets/Scenes/Test_Movimento.unity](Assets/Scenes/Test_Movimento.unity)** in Unity 6000.6.3f1 e premi Play. Dai il focus alla Game view. Il menu **Kings → Factory → Verifica movimento libero** controlla i collegamenti in Modifica e il disegno di A2 in Play.

## Giro di prova

1. A2 entra da sinistra e si dirige verso la Taverna. Prova a deviare con le frecce o cliccando sul selciato. Smetti di muoverti per controllare respiro, testa e appoggio dei piedi.
2. Clicca il rombo della bacheca da lontano. Arrivato al foglio, A2 attende. Usa **E** o clicca **Premi E per interagire** per leggere. Chiudi con Esc e allontanati. Verifica che il suggerimento sparisca.
3. Raggiungi l’ingresso centrale e interagisci. A2 sale gli scalini. Nella sala muoviti verso il bancone a destra, fermati vicino a Tessa e premi **E**. Scegli **Chiedi la pergamena**. Lo scambio dura 10 secondi, il contatto avviene a 5,3 secondi. Esc interrompe la prova.
4. Cammina verso il tavolo a sinistra. Prova a fermarti tra tavolo e menestrello. Il suggerimento identifica il punto più vicino. Siediti e premi di nuovo **E** per alzarti. Osserva la borsa e le ombre dietro il tavolo.
5. Vai verso il rombo in basso al centro della sala e usa **E**. A2 ridiscende sulla strada. Ripeti cambiando destinazione durante la camminata. Il retro rimane in sviluppo.

| Comando | Comportamento |
|---|---|
| WASD o frecce | Movimento orizzontale, in profondità e in diagonale entro il pavimento. La tastiera interrompe il percorso richiesto col mouse |
| Clic o tocco a terra | Cammina fino al punto raggiungibile |
| Clic o tocco su un rombo lontano | Si avvicina e attende un comando |
| E, Invio, suggerimento o punto vicino | Interagisce con il punto attivo. L’ultimo breve tratto allinea A2 alla posa di contatto |
| Esc | Chiude il pannello, ferma il percorso o interrompe l’allineamento |
| F1, H, L | Guida, indicatori e luce animata |
| Spazio, R | Pausa e ripresa, nuova prova |

## Come estendere la prova

- [WalkMap](Assets/FactoryTests/FreeWalk/WalkMap.cs) contiene le sezioni del terreno in coordinate 3840 × 2160, la scala di riferimento, i raggi, i punti di contatto e le zone cliccabili. Una sezione indica la coordinata X e i limiti superiore e inferiore del camminamento. La prova copre il tratto di strada e la corsia interna tra gli arredi. I limiti sono tarati a mano. Non è prevista la navigazione dietro al bancone.
- [WalkTrial](Assets/FactoryTests/FreeWalk/WalkTrial.cs) gestisce un solo movimento e una sola selezione di prossimità nelle due location. La distanza è calcolata sui piedi di A2, con correzione della profondità. La velocità diagonale è normalizzata. Occorre un comando esplicito per avviare un’azione. Gli otto punti sono porta, retro, Gazzettino, Tessa, tavolo, menestrello, retrobottega e uscita.
- [WalkDirector](Assets/FactoryTests/FreeWalk/WalkDirector.cs) e [WalkOverlay](Assets/FactoryTests/FreeWalk/WalkOverlay.cs) appartengono alla simulazione. La scena collega due istanze dei prefab, una sola camera e un solo controller. La simulazione non scrive salvataggi.
- [A2Stride](Assets/FactoryTests/FreeWalk/Rig/A2Stride.cs) fornisce al medesimo rig respirazione, trasferimento del peso, fase di appoggio, oscillazione, direzione e movimento degli stivali. [A2View](Assets/FactoryTests/FreeWalk/Rig/A2View.cs) usa i pezzi dell’atlante B17 e la sua animazione per entrambi gli ambienti. La vista è di profilo anche quando varia la profondità. La borsa conserva il lato del corpo.
- Il riferimento di assembly nella cartella Rig permette alla sola Factory di estendere la classe parziale di B17 e riusarne il disegno. Nella strada A2 ha un solo gruppo di disegno fra figure e quinte. In sala usa gli otto gruppi originali, comprese le quinte che coprono braccia, borsa e ombre. Camera centrale, materiali, sagome e dati di movimento originali rimangono in uso. Il movimento libero mantiene il rig in animazione anche durante il respiro.
- Per aggiungere un luogo si configura il terreno, si registrano le interazioni e si collega l’ordine di disegno. Prima dell’eventuale passaggio al gioco, rendere autonomi i dati artistici del personaggio ora letti dall’atlante di B17 e collegare le azioni al dominio del gioco. Questa è una prova separata. Gli export delle singole location rimangono quelli esistenti.

## Verifiche

Con .NET 8 dalla radice della Factory esegui `dotnet run -c Release --project Tools/FreeWalk/FreeWalkChecks.csproj`. Il programma riusa il simulatore di mesh della B17 con le tracce effettive della Factory.

Sono stati verificati andata e ritorno a 24, 30, 60, 120 e 165 Hz, clic a distanza, comandi ripetuti, pausa, limiti, cambio di direzione, seduta, consegna della pergamena, 900 pose di A2 e 2.400 fotogrammi di geometria. La compilazione preliminare usa riferimenti UnityEngine e sostituti per input ed Editor. L’importazione, la resa degli shader, il comportamento in Play e le prestazioni hardware restano da verificare in Unity. Confronta la stessa posa in 16:9 e ultrawide.

I due test precedenti rimangono disponibili in **Test_B05** e **Test_field**. Nessun aggiornamento del gioco o del sito è incluso in questo branch.
