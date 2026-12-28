# A2 · Movimento libero in Factory

**Archivio storico al commit `2db1afb`.** Le voci Confronti e i prefab indicati sotto appartengono alla [versione archiviata](https://github.com/JeffBamba/KingsM_prefabFactoryTest/blob/2db1afbcdf8e866a8701f1bd7118d721bd4b3906/Movimento.md). Per il giro attuale apri [Test_Runtime](Assets/Scenes/Test_Runtime.unity) e premi Play. F7 porta alla facciata, F8 alla sala e F9 alla prova guidata.

Prova storica A2 disponibile su `main`. In Unity 6000.6.3f1 scegli **Kings → Factory → Confronti → Movimento A2**, premi Play e dai il focus alla Game view. Il menu **Kings → Factory → Verifica movimento libero** controlla i collegamenti in Modifica e il disegno di A2 in Play.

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
- [A2Stride](Assets/FactoryTests/FreeWalk/Rig/A2Stride.cs) gestisce l'appoggio e l'oscillazione degli arti. [A2Figure](Assets/FactoryTests/FreeWalk/Rig/A2Figure.cs) compone gli elementi di A2 in una sola mesh dinamica. [A2View](Assets/FactoryTests/FreeWalk/Rig/A2View.cs) inserisce il personaggio tra le quinte e passa alle animazioni originali durante la seduta e lo scambio. Verifica visivamente il raccordo con le due animazioni in Play.
- Per aggiungere un luogo si configurano il terreno, le interazioni e l'ordine di disegno. La scena riusa lo shader di B17 tramite il riferimento di assembly nella cartella Rig. Prima di un eventuale passaggio al gioco, rendere autonomo il materiale e collegare le azioni al dominio del gioco.

## Mercante A2 in otto direzioni

Nella parte ampia della strada o al centro della sala premi **W** per vedere il dorso e **S** per vedere il fronte. **A** e **D** mostrano i profili. Combina una direzione verticale con una orizzontale per i tre quarti. Ripeti con il clic sul pavimento. Quando lasci i tasti o raggiungi una destinazione libera, A2 continua a respirare nella direzione di arrivo. Il clic su un rombo lontano orienta A2 verso il punto una volta raggiunto. L'ingresso automatico termina davanti alla porta, di spalle. Per interagire serve sempre un comando.

| Vista sullo schermo | Comandi | Tavola HUD 3.0 |
|---|---|---|
| Destra | D | Principali_2 |
| Giù a destra | S + D | TreQuarti_1 |
| Fronte | S | Principali_1 |
| Giù a sinistra | S + A | TreQuarti_4 |
| Sinistra | A | Principali_4 |
| Su a sinistra | W + A | TreQuarti_3 |
| Dorso | W | Principali_3 |
| Su a destra | W + D | TreQuarti_2 |

### Scheda della prova condivisa

| Campo | Valore |
|---|---|
| ID e ambito | B05 e B17, cammino e riposo del Mercante A2 nel confronto Movimento A2. Ingresso, otto punti e ritorno |
| Sito HUD 3.0 | Personaggi → Mercante A2 → Blueprint, revisione 48, `6240dec3102b20fc0b7b7e5c53150ff3c8ab6999`. Otto originali 640 × 887 copiati da `public/mercante/blueprint` in [SourceArt/FreeWalk](SourceArt/FreeWalk) con SHA-256. Master, pareri e approvazioni invariati |
| Ricostruzione | Cinque parti per vista con pivot calibrati. Nei profili l'arto coperto deriva dall'arto visibile in ombra. Per le zone dietro le maniche si usano le pieghe della veste, il dorso e la borsa. Controllare queste zone da vicino |
| Comportamento | Un solo A2. Selezione a settori con isteresi e correzione della profondità. Fase del passo legata alla distanza percorsa, oscillazione contrapposta di braccia e gambe, ritorno al respiro. Il bordo del camminamento ferma il passo quando blocca il personaggio |
| Factory | Estensione di `448f456bdb6d2e298085c6686c18bb77b2d985e9` su `codex/movimento-libero`. Assembly Kings.Factory.FreeWalk e riferimento a Kings.B17. Istanze di `Assets/B05/Prefabs/B05_Facciata.prefab` e `Assets/B17/Prefabs/B17_Taverna.prefab` senza modifiche ai pacchetti |
| Gioco e consegna Full HD | Fuori ambito. Nessuna integrazione nel gioco o modifica degli export |
| Quinte | Esterno con A2 all'ordine 45 tra passanti e primo piano. Interno con A2 a 170, piano del tavolo e sedie a 171 prima dei bagliori. Stessi vertici e UV originali del tavolo. La relativa striscia nel gruppo nativo è nascosta. Verificare che il piano copra A2, ombre, borsa e cameriera |
| Sagomatura | Un atlante 1536 × 1204 RGBA, margini trasparenti, filtraggio bilineare, nessun accesso CPU alla texture in Play. Una mesh di 86 vertici e 70 triangoli, incluse le tre ombre. Copertura a 1080p e 4K da verificare |
| Riuso delle pose | Buffer riutilizzati. Aggiornamento UV al cambio di vista, colori e indici una volta sola. In pausa la presentazione si ferma. In idle rimane attivo il respiro |
| Compressione | Nessuna sequenza di fotogrammi precalcolati. PNG da 1.679.819 byte. Nessuna modifica alle tracce delle location |
| Proiezione | Camera originale, parallasse disattivato. Lo shader Kings/B17/Livelli applica la trasparenza |
| Prestazioni | Il simulatore conta un gruppo aggiuntivo per A2 in strada. In sala sono predisposti dieci gruppi invece di otto, inclusi il nuovo materiale e il tavolo separato. CPU, GPU e memoria effettive da misurare in Unity |
| Collaudo e decisioni | Controlli automatici sotto. Prova del designer in Editor e build da verificare. B05 isolata e B17 storica rimangono disponibili. Per tornare al rig laterale usare il commit di partenza della prova. Integrazione e merge richiedono una decisione successiva |

## Verifiche

Con .NET 8 dalla radice della Factory esegui `dotnet run -c Release --project Tools/FreeWalk/FreeWalkChecks.csproj`. Il programma riusa il simulatore di mesh della B17 con le tracce effettive della Factory.

Sono stati verificati andata e ritorno a 24, 30, 60, 120 e 165 Hz, clic a distanza, comandi ripetuti, pausa, limiti, seduta, consegna della pergamena, direzione e arresto con mouse e tastiera nei due ambienti, 3.360 pose e 2.400 fotogrammi di geometria. La compilazione preliminare usa riferimenti UnityEngine e sostituti per input ed Editor. Importazione, resa degli shader, comportamento in Play e prestazioni hardware restano da verificare in Unity. Confronta la stessa posa in 16:9 e ultrawide.

L'atlante è già incluso. Per ricostruirlo con Node e sharp 0.35.6 esegui `sha256sum -c SourceArt/FreeWalk/SHA256SUMS` e `node Tools/FreeWalk/bake.cjs`. Il convertitore rigenera insieme `Assets/FactoryTests/FreeWalk/A2.png` e `Rig/A2Atlas.cs`. SHA-256 del PNG verificato con due generazioni consecutive sullo stesso sistema `b4bf9abad0b75940b2101ea657c85432184159c044dae2b46271470992ddaffd`.
