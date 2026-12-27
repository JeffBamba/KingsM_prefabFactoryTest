using System;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using K=Kings.Factory.FreeWalk.KMElement.Kind;

namespace Kings.Factory.FreeWalk.Editor
{
    [CustomEditor(typeof(KMLayout))]
    public sealed class KMInspector : UnityEditor.Editor
    {
        static IDisposable preview;
        static KMLayout active;
        bool[] sections;
        bool advanced;
        static void Saving(GameObject root) => Clear();
        static void Closing(PrefabStage stage) => Clear();
        static void Playing(PlayModeStateChange state) => Clear();
        public static void Clear()
        {
            PrefabStage.prefabSaving-=Saving;
            PrefabStage.prefabStageClosing-=Closing;
            EditorApplication.playModeStateChanged-=Playing;
            AssemblyReloadEvents.beforeAssemblyReload-=Clear;
            preview?.Dispose();preview=null;active=null;
            SceneView.RepaintAll();
        }

        static void Show(KMLayout owner)
        {
            Clear();
            preview=owner.Benchmark?new KMPreview(owner):owner.Adapter.Preview(owner);
            active=owner;
            PrefabStage.prefabSaving+=Saving;
            PrefabStage.prefabStageClosing+=Closing;
            EditorApplication.playModeStateChanged+=Playing;
            AssemblyReloadEvents.beforeAssemblyReload+=Clear;
            SceneView.RepaintAll();
        }

        public static void Select(Transform t)
        {
            if(!t)return;
            Selection.activeGameObject=t.gameObject;
            EditorGUIUtility.PingObject(t.gameObject);
            EditorApplication.RepaintHierarchyWindow();
        }
        internal static void Buttons(KMLayout layout)
        {
            var stage=PrefabStageUtility.GetCurrentPrefabStage();
            if(stage==null || stage.prefabContentsRoot!=layout.gameObject)
            {
                EditorGUILayout.HelpBox("Apri la sorgente in modalità Prefab. Le modifiche alle sole istanze di scena restano locali.",MessageType.Info);
                if(GUILayout.Button("Apri Authoring "+layout.id))
                    PrefabStageUtility.OpenPrefab(KMExport.Source(layout.id));
                return;
            }
            using(new EditorGUI.DisabledScope(EditorApplication.isPlayingOrWillChangePlaymode))
            {
                EditorGUILayout.BeginHorizontal();
                if(GUILayout.Button(active==layout?"Aggiorna anteprima":"Mostra anteprima"))Show(layout);
                if(active==layout && GUILayout.Button("Chiudi"))Clear();
                EditorGUILayout.EndHorizontal();
                if(active==layout)EditorGUILayout.HelpBox(layout.GetComponent<B17SalaA>() ? "Sala A · proiezione sui volumi 3D. Per il Mercante 03 usa Play. F3 alterna volumi e pittura." : "Posa statica in Scene con A2 dipinto. Aggiorna dopo le modifiche. Per il rig 3D e la camera esatta usa Play.",MessageType.None);
                EditorGUILayout.BeginHorizontal();
                if(GUILayout.Button("Genera Runtime"))KMExport.Run(layout,true);
                if(GUILayout.Button("Verifica"))KMExport.Run(layout,false);
                EditorGUILayout.EndHorizontal();
            }
        }
        public override void OnInspectorGUI()
        {
            var l=(KMLayout)target;
            if(l.runtime)
            {
                EditorGUILayout.HelpBox(l.id+" · Copia ottimizzata. Salva le modifiche nella sorgente.",MessageType.Info);
                if(GUILayout.Button("Apri Authoring"))PrefabStageUtility.OpenPrefab(KMExport.Source(l.id));
                return;
            }
            EditorGUILayout.LabelField(l.id+"  ·  Guida alla location",EditorStyles.boldLabel);
            EditorGUILayout.HelpBox("Apri una sezione e scegli Seleziona. Nel quadro 4K un’unità locale vale un pixel, X verso destra e Y verso l’alto. Salva il prefab con Ctrl+S prima di esportare.",MessageType.Info);
            Buttons(l);
            serializedObject.Update();
            foreach(string name in new[]{"tempoAnteprima","ambiente","ombra","lunghezzaOmbra","scalaA2"})
                EditorGUILayout.PropertyField(serializedObject.FindProperty(name));
            serializedObject.ApplyModifiedProperties();
            if(sections==null || sections.Length!=l.guida.Length)sections=new bool[l.guida.Length];
            for(int i=0;i<sections.Length;i++)
            {
                var g=l.guida[i];
                EditorGUILayout.Space();
                sections[i]=EditorGUILayout.Foldout(sections[i],g.titolo,true,EditorStyles.foldoutHeader);
                if(!sections[i])continue;
                using(new EditorGUILayout.VerticalScope(EditorStyles.helpBox))
                {
                    if(g.oggetto && GUILayout.Button("Seleziona · "+g.oggetto.name))Select(g.oggetto);
                    EditorGUILayout.LabelField(g.istruzioni,EditorStyles.wordWrappedLabel);
                    EditorGUILayout.Space();
                    EditorGUILayout.LabelField("Aggiorna l’anteprima. Salva, genera Runtime e prova in Test_Runtime.",EditorStyles.wordWrappedMiniLabel);
                }
            }
            advanced=EditorGUILayout.Foldout(advanced,"Modifica la guida della location",true);
            if(advanced)
            {
                serializedObject.Update();
                if(!l.Benchmark)
                    foreach(string property in new[]{"id","frame","vistaSpecifica","requiredSlots"})
                        EditorGUILayout.PropertyField(serializedObject.FindProperty(property),true);
                EditorGUILayout.PropertyField(serializedObject.FindProperty("guida"),true);
                serializedObject.ApplyModifiedProperties();
            }
        }
    }

    [CustomEditor(typeof(KMElement))]
    public sealed class KMElementInspector : UnityEditor.Editor
    {
        void Field(string name,string label) => EditorGUILayout.PropertyField(serializedObject.FindProperty(name),new GUIContent(label));
        public override void OnInspectorGUI()
        {
            var e=(KMElement)target;
            var l=e.GetComponentInParent<KMLayout>(true);
            if(!l)return;
            EditorGUILayout.LabelField(l.id+" · "+e.name,EditorStyles.boldLabel);
            if(GUILayout.Button("Torna alla guida"))KMInspector.Select(l.transform);
            serializedObject.Update();
            Field("visibile",e.kind==K.Action || e.kind==K.Waypoint || e.kind==K.Floor?"Attivo":"Visibile");
            string help;
            switch(e.kind)
            {
                case K.Floor:
                    Field("ampiezza","Profondità percorribile (px)");
                    help="La posizione indica il bordo lontano. Aumenta la profondità di 10 per avvicinare il limite al mercante. Evita sezioni con la stessa X.";
                    break;
                case K.Action:
                    Field("etichetta","Testo del comando");Field("orientamento","Direzione del mercante");
                    Field("raggio","Raggio di azione (px)");Field("areaClic","Area clic (px)");Field("indicatore","Indicatore");
                    if(GUILayout.Button("Seleziona indicatore") && e.indicatore)KMInspector.Select(e.indicatore);
                    help="Posiziona i piedi nel corridoio. Muovi il figlio Indicatore sul bersaglio. Aumenta il raggio di 10 e verifica E e clic, anche vicino agli altri comandi.";
                    break;
                case K.Waypoint:
                    Field("secondo","Secondo locale");
                    help="Sposta il punto con W, per esempio +10 in Y. La deviazione si somma alla traccia fra i punti vicini. Secondi distinti, estremi fissi. Controlla l’ombra e l’incrocio.";
                    break;
                case K.Light:
                    Field("intensita","Intensità");Field("colore","Colore");Field("raggio","Raggio (px)");
                    Field("potenza","Luce sul mercante");Field("velocita","Velocità");Field("ritardo","Fase iniziale (s)");
                    help="Prova 0,7 di intensità. Raggio e posizione spostano bagliore e contributo sul mercante. Ombra e ambiente si regolano sulla radice. L alterna le luci.";
                    break;
                default:
                    if(e.kind==K.Actor || e.kind==K.Effect)
                    {
                        Field("velocita","Velocità");Field("ritardo","Fase iniziale (s)");
                    }
                    if(e.kind!=K.Projection && e.kind!=K.Player)Field("intensita","Opacità");
                    if(e.kind==K.Occluder)Field("ordine","Ordine (0 = originale)");
                    Field("materiale","Materiale locale");Field("texture","Texture sostitutiva");
                    help=e.kind==K.Player?"Il movimento in Play segue i punti del pavimento. Per cambiare statura usa Scala A2 sulla radice. Il 03 applica inoltre il 135% in sala e il 100% in strada. La texture usa le UV di Mercante 03. In Play controlla la Walk D, con F2 il confronto A2.":
                         e.kind==K.Projection?"Muovi il volume di 4 px e controlla i bordi. La proiezione conserva la tavola di partenza. Per un nuovo materiale usa lo shader Proiezione modificata.":
                         e.kind==K.Occluder?"Prova +10 px in X. L’ordine dipende dalla composizione. Verifica il mercante e gli altri personaggi su entrambi i lati.":
                         "Muovi con W, ruota con E, scala con R. Prova +10 in X e controlla i figli. Usa una copia del materiale e una texture con le stesse UV. Disattiva Visibile per escludere l’elemento.";
                    break;
            }
            serializedObject.ApplyModifiedProperties();
            EditorGUILayout.HelpBox(help,MessageType.Info);
            KMInspector.Buttons(l);
        }
        void OnSceneGUI()
        {
            var e=(KMElement)target;
            var t=e.transform;
            using(new Handles.DrawingScope(new Color(1,.75f,.2f,.95f)))
            {
                Handles.Label(t.position,e.name);
                if(e.kind==K.Light || e.kind==K.Action)Handles.DrawWireDisc(t.position,Vector3.forward,e.raggio*.002f);
                if(e.kind==K.Floor)Handles.DrawLine(t.position,t.TransformPoint(new Vector3(0,-e.ampiezza,0)));
                if(e.kind==K.Action && e.indicatore)
                {
                    Handles.DrawLine(t.position,e.indicatore.position);
                    Handles.DrawWireCube(e.indicatore.position,new Vector3(e.areaClic.x*.002f,e.areaClic.y*.002f,0));
                }
                if(e.kind==K.Actor || e.kind==K.Waypoint)
                {
                    Transform before=null;
                    foreach(Transform child in e.kind==K.Actor?t:t.parent)
                        if(child.TryGetComponent<KMElement>(out var point) && point.kind==K.Waypoint)
                        {
                            if(before)Handles.DrawLine(before.position,child.position);
                            Handles.Label(child.position,child.name);before=child;
                        }
                }
            }
        }
    }
}
