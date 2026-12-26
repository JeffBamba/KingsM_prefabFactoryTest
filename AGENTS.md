# King's Merchant · Prefab Factory

**Regola permanente · Authoring obbligatorio per ogni location della Factory.** Segui [§ 5.1](Docs/HUD3-Prefab.md#51-authoring-per-ogni-location) prima di iniziare. Per ogni nuova location e per ogni revisione di una location migrata consegna insieme i cinque elementi seguenti.

1. Un prefab Authoring con GameObject persistenti e controlli Unity modificabili a mano. È l’unica sorgente delle scelte di scena. Leggi la versione su disco e conserva le modifiche del designer, i riferimenti e i GUID.
2. Una guida in italiano nell’Inspector, specifica della location, con otto sezioni, selezione nella Hierarchy, esempi, parametri, dipendenze e istruzioni di prova.
3. Il prefab Runtime ottimizzato, derivato solo dall’Authoring salvato. Rispetta camera projection, atlanti, ordine dei trasparenti, materiali, luci, interazioni e percorsi.
4. Un comando manuale di esportazione ripetibile, con verifica della copia riletta e protezione degli originali. Vietate rigenerazioni e validazioni pesanti automatiche all’avvio, all’import, in OnValidate, al salvataggio o al passaggio in Play.
5. Prove ripetibili di equivalenza visiva, funzionale e di prestazioni rispetto al riferimento e all’Authoring. Sposta arredo, luce e percorso su copie, salva, riapri, esporta due volte e prova in Play. Registra nel § 10 esiti, dispositivo e limiti. Un test simulato non certifica Unity.

Questa regola prevale sui vecchi esempi che costruiscono le location da codice o sincronizzano direttamente un pacchetto. Gli strumenti artistici possono preparare nuove risorse, senza riscrivere gli Authoring. Su questi benchmark lavora solo sul branch di test della Factory. Ogni trasferimento al gioco e ogni merge richiedono approvazione esplicita separata.

Per ogni location leggi [la guida HUD 3.0 → Factory → gioco](Docs/HUD3-Prefab.md). Parti dalla scheda di consegna in fondo, registrando la revisione del sito e la fase richiesta. La [prova rapida B17](B17.md) documenta il caso di riferimento.

**Personaggi e animazione · riferimento Factory del 25 dicembre 2026.** Prima di lavorare su una location leggi [§ 6.1 · Personaggi e ambiente](Docs/HUD3-Prefab.md#61-personaggi-e-ambiente). Per il movimento libero usa il Mercante A2 3D di [B05 ↔ B17, revisione 1daa8c7](https://github.com/JeffBamba/KingsM_prefabFactoryTest/blob/codex/movimento-libero/Collaudo_B05_B17.md). Conserva la camminata 03 a 112,5 passi/min a pieno regime, la fase legata alla distanza e gli idle 02. Calibra per ciascun ambiente scala, luce, ombre, occlusioni, ritmi degli NPC ed effetti locali. Registra le prove nel § 10. Questa scelta riguarda la Factory. Il modello 3D e il simulatore restano fuori dai pacchetti del gioco.

- Lavora sul branch della location. Mantieni intatti i test delle altre location. Controlla che la guida sia aggiornata anche se il branch parte da una base diversa.
- Conserva gli originali approvati in `SourceArt/<ID>`. Mantieni in Factory le tavole 4K. Per la consegna genera un export Full HD autonomo da `Assets/<ID>` con i metadati. Segui il [§ 7.1 della guida](Docs/HUD3-Prefab.md#71-ottimizzazione-del-prefab-e-consegna-full-hd). Per B17 usa `node Tools/B17/build-fhd.cjs`. La copia diretta di `Assets/B17` riporterebbe le texture ad alta risoluzione nel gioco. Il prefab contiene la vista, le animazioni idle e i comandi visivi. Scena di test, HUD e stato simulato restano in Factory.
- Prima della consegna verifica dipendenze, posa ripristinata, comandi ripetuti, uscita e prestazioni. Distingui sempre i controlli automatici dalle prove in Unity.
- Dopo il test del designer in Factory, usa la revisione approvata per l’integrazione autorizzata su un branch di `JeffBamba/kingsmarchant`. Includi il pacchetto sotto `KingsMarchant/Packages/` e confronta l’albero pubblicato con l’export generato. Evita dipendenze Git private a carico di Unity.
- Il gioco possiede HUD, input, dialoghi, azioni, dati e salvataggi. Mantieni il percorso di ritorno alla vista precedente. Consegna un checkpoint ripetibile e attendi conferma esplicita per il merge su `main`.

**Riferimento approvato.** Il designer ha confermato in Unity le ottimizzazioni di B17 nella 1.465, pacchetto 0.5.0. Per ogni location leggi [quinte per tutti i personaggi](Docs/HUD3-Prefab.md#quinte-per-tutti-i-personaggi) e [le quattro ottimizzazioni](Docs/HUD3-Prefab.md#72-le-quattro-ottimizzazioni-della-1465). Applica dove pertinente la sagomatura delle superfici trasparenti, il riuso delle pose ferme, la compressione senza perdita dei movimenti e la variante shader per camera fissa. Misura i parametri della singola scena. Documenta eccezioni e verifiche nella scheda di consegna.

- Ogni quinta copre tutti i personaggi che passano dietro, inclusi accessori e ombre. Nella B17 separa gli sgabelli lontani dal piano con candela e sedie. La quinta precede i bagliori e copre sia A2 sia la cameriera con il vassoio.
- Mantieni il parallasse di B17 disattivato. La presentazione del gioco deciderà eventuali movimenti futuri. Distingui sempre esito del designer, conteggi simulati e misure hardware.
- Per un [ritocco del Master](Docs/HUD3-Prefab.md#aggiornare-un-dettaglio-del-master) verifica revisione, livelli coinvolti, maschere, rig, profili delle quinte e risultato ricomposto. Preserva GUID e modifiche specifiche della Factory. Rigenera il pacchetto dalla revisione verificata.

**Pilota di sincronizzazione B17.** Per una variazione di sola grafica sul prefab approvato 1.465, segui [la consegna automatica](Docs/HUD3-Prefab.md#sincronizzazione-delle-modifiche-grafiche-b17). La decisione salvata sul sito autorizza la singola revisione sui soli branch di prova. Nessun trasferimento automatico per altre location, modifiche del rig o del codice. Non effettuare merge su `main`.
