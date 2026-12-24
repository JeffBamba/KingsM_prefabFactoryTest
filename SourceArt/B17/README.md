# B17 · Sala della Taverna

Questa cartella raccoglie i 128 file originali dedicati alla B17 nella versione 43 di [Slice MVP 5.0](https://kings-merchant-mvp5-workspace.ceruleandart.chatgpt.site/#luoghi/b17). I percorsi corrispondono alla cartella degli asset del sito. La copia è datata 24 dicembre 2026 e non si aggiorna automaticamente.

Per giocare apri [Test_field.unity](../../Assets/Scenes/Test_field.unity) e premi **Play**. La scena legge le [risorse del prefab](../../Assets/B17) già presenti nel progetto. Puoi consultare la [guida per Codex](../../Docs/HUD3-Prefab.md) e i [comandi](../../B17.md) per fermare lo scambio della pergamena o confrontare la scena con il Master.

## Riferimenti da usare

| Elemento | File |
| --- | --- |
| Master approvato 3840 × 2160 con HUD | [uhd/b17.avif](uhd/b17.avif) |
| Modello e camera di riferimento | [guida/taverna/4k/B17.blend](guida/taverna/4k/B17.blend) |
| Geometria del proiettore | [mesh.json](guida/taverna/4k/mesh.json) |
| Livelli di composizione | [Sala vuota](guida/taverna/4k/vuoto.avif), [arredi](guida/taverna/4k/arredi.avif), [scena](guida/taverna/4k/scena.avif) |
| Zone ricostruite per il parallasse | [retro.webp](guida/taverna/4k/retro.webp) e [uv.png](guida/taverna/4k/uv.png) |
| Personaggi e proporzioni | [Cast](b17-cast) e [Mercante A2](guida/taverna/pose/A2_0.png) |
| Sequenze e pose | [Cameriera](guida/taverna/4k/sala), [pose 4K](guida/taverna/4k/pose) e [pose ed effetti](guida/taverna/pose) |

Il modello nella cartella **4k** contiene le proprie texture. La versione 1920 × 1080 nella cartella superiore e le tavole in `luoghi`, `refs`, `hud3` e `revisione` restano disponibili come riferimenti storici. Usa la versione 4K per allineamento e proiezione.

Unity ignora questa cartella esterna ad `Assets`. Modificare un originale qui non cambia la demo finché non vengono aggiornate le risorse corrispondenti.

Revisione del sito `2b2314402a27018688ef0245467326ba482095e3`.
