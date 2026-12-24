# King's Merchant · Prefab Factory

Per ogni location leggi [la guida HUD 3.0 → Factory → gioco](Docs/HUD3-Prefab.md). Parti dalla scheda di consegna in fondo, registrando la revisione del sito e la fase richiesta. La [prova rapida B17](B17.md) documenta il caso di riferimento.

- Lavora sul branch della location. Mantieni intatti i test delle altre location. Controlla che la guida sia aggiornata anche se il branch parte da una base diversa.
- Conserva gli originali approvati in `SourceArt/<ID>`. Mantieni in Factory le tavole 4K. Per la consegna genera un export Full HD autonomo da `Assets/<ID>` con i metadati. Segui il [§ 7.1 della guida](Docs/HUD3-Prefab.md#71-ottimizzazione-del-prefab-e-consegna-full-hd). Per B17 usa `node Tools/B17/build-fhd.cjs`. La copia diretta di `Assets/B17` riporterebbe le texture ad alta risoluzione nel gioco. Il prefab contiene la vista, le animazioni idle e i comandi visivi. Scena di test, HUD e stato simulato restano in Factory.
- Prima della consegna verifica dipendenze, posa ripristinata, comandi ripetuti, uscita e prestazioni. Distingui sempre i controlli automatici dalle prove in Unity.
- Dopo il test del designer in Factory, usa la revisione approvata per l’integrazione autorizzata su un branch di `JeffBamba/kingsmarchant`. Includi il pacchetto sotto `KingsMarchant/Packages/` e confronta l’albero pubblicato con l’export generato. Evita dipendenze Git private a carico di Unity.
- Il gioco possiede HUD, input, dialoghi, azioni, dati e salvataggi. Mantieni il percorso di ritorno alla vista precedente. Consegna un checkpoint ripetibile e attendi conferma esplicita per il merge su `main`.

**B17** è stata provata dal designer nella Factory e nel gioco sul branch di integrazione, versione 1.462. La 1.464 usa il pacchetto 0.4.0 con camera fissa e texture Full HD. Mantieni il parallasse disattivato. Eventuali movimenti futuri saranno comandati dal gioco. Distingui l’equivalenza verificata automaticamente dalle misure sul dispositivo.
