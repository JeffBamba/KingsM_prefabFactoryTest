using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using Kings.B05;
using Kings.B17;
using Object=UnityEngine.Object;

namespace Kings.Factory.FreeWalk.Editor
{
    public static class KMExport
    {
        public const string Menu="Kings/Factory/Authoring/";
        public static string Source(string id) => $"Assets/FactoryTests/Locations/{id}/{id}_Authoring.prefab";
        public static string Output(string id) => Source(id).Replace("_Authoring.prefab","_Runtime.prefab");

        [MenuItem(Menu+"Apri B05")]
        static void Outside() => Open("B05");
        [MenuItem(Menu+"Apri B17")]
        static void Inside() => Open("B17");
        static void Open(string id)
        {
            if(EditorApplication.isPlayingOrWillChangePlaymode)return;
            KMInspector.Clear();
            var stage=PrefabStageUtility.OpenPrefab(Source(id));
            if(stage!=null)Selection.activeGameObject=stage.prefabContentsRoot;
        }

        static KMLayout Current()
        {
            var stage=PrefabStageUtility.GetCurrentPrefabStage();
            if(stage==null || !stage.prefabContentsRoot.TryGetComponent<KMLayout>(out var layout) || layout.runtime)
                throw new InvalidOperationException("Apri il prefab Authoring in modalità Prefab.");
            return layout;
        }

        [MenuItem(Menu+"Genera Runtime del prefab aperto")]
        static void ExportCurrent() => Run(Current(),true);
        [MenuItem(Menu+"Verifica Runtime del prefab aperto")]
        static void CheckCurrent() => Run(Current(),false);

        public static void Run(KMLayout owner,bool write)
        {
            KMInspector.Clear();
            if(EditorApplication.isPlayingOrWillChangePlaymode || owner.runtime)
                throw new InvalidOperationException("Esci da Play e seleziona la sorgente.");
            var stage=PrefabStageUtility.GetCurrentPrefabStage();
            string path=Source(owner.id);
            if(stage==null || stage.prefabContentsRoot!=owner.gameObject || stage.assetPath!=path ||
               stage.scene.isDirty)
                throw new InvalidOperationException("Salva il prefab Authoring (Ctrl+S) prima di procedere. Le modifiche nella sola scena non vengono esportate.");
            Process(path,Output(owner.id),write);
        }

        static KMLayout Load(string path,bool runtime,string id)
        {
            var obj=AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if(!obj || !obj.TryGetComponent<KMLayout>(out var l) || l.runtime!=runtime || l.id!=id)
                throw new InvalidOperationException("Prefab non riconosciuto. Nessuna sovrascrittura di "+path);
            return l;
        }

        static void CheckData(KMLayout owner)
        {
            if(!owner.Benchmark)return;
            bool valid=owner.hall?owner.TryGetComponent<B17Location>(out var room) && !room.enabled:
                owner.TryGetComponent<B05Location>(out var street) && !street.enabled && street.Ready;
            if(!valid)throw new InvalidOperationException("Controlla i riferimenti della vista e la regia singola.");
            if(owner.id=="B17"){
                if(!owner.TryGetComponent<B17SalaA>(out var sala))throw new InvalidDataException("B17 · manca Sala A.");
                sala.Check();
                C4Tools.Check(owner.gameObject);
                return;
            }
            var clip=new Actors.LifeClip(owner.vita.bytes,owner.atlanteVita.width,owner.atlanteVita.height);
            if(clip.Parts.Length!=(owner.hall?7:70))throw new InvalidDataException("Numero di tracce errato.");
        }

        // Only a private working copy is reduced. Keep any designer-supplied Unity
        // components and their transform ancestry instead of silently stripping them.
        internal static void Reduce(KMLayout copy,KMPlan plan)
        {
            copy.gameObject.name=copy.id+"_Runtime";
            copy.runtime=true;
            copy.baked=plan;
            copy.guida=Array.Empty<KMLesson>();
            copy.requiredSlots=Array.Empty<int>();
            var frame=copy.frame;
            copy.frame=null;
            bool extra=frame.GetComponentsInChildren<Component>(true).Any(c=>!(c is Transform) && !(c is KMElement));
            if(!extra)Object.DestroyImmediate(frame.gameObject);
            else foreach(var e in frame.GetComponentsInChildren<KMElement>(true))Object.DestroyImmediate(e);
        }

        static void Verify(KMLayout input,KMPlan expected,string path)
        {
            var actual=Load(path,true,input.id);
            CheckData(actual);
            if(actual.hall!=input.hall || actual.sguardi!=input.sguardi || actual.frame || actual.figuraShader!=input.figuraShader ||
               actual.vita!=input.vita || actual.figure!=input.figure || actual.proiettore!=input.proiettore ||
               actual.atlanteVita!=input.atlanteVita || actual.ambiente!=input.ambiente || actual.ombra!=input.ombra ||
               actual.lunghezzaOmbra!=input.lunghezzaOmbra || actual.scalaA2!=input.scalaA2 ||
               JsonUtility.ToJson(expected)!=JsonUtility.ToJson(actual.baked))
                throw new InvalidDataException("Runtime diverso dalla sorgente. Controlla i riferimenti e rigenera.");
            if(!actual.Benchmark){
                actual.Adapter.Check(actual,actual.baked);
                if(input.id=="B06" && input.GetComponent<B06View>().fondo!=actual.GetComponent<B06View>().fondo)
                    throw new InvalidDataException("B06 · fondale diverso dalla sorgente.");
                return;
            }
            if(input.id=="B17")
                input.GetComponent<B17SalaA>().Verify(actual.GetComponent<B17SalaA>());
            actual.baked.Map(actual.hall);
            actual.baked.Profile(actual);
            _=new Actors.LayerPlan(actual.baked.layers);
        }

        // Stable paths protect existing prefab GUIDs. This method is never invoked by an importer.
        internal static void Process(string source,string destination,bool write)
        {
            if(source==destination || !source.EndsWith("_Authoring.prefab",StringComparison.Ordinal) ||
               destination!=source.Replace("_Authoring.prefab","_Runtime.prefab"))
                throw new ArgumentException("Percorsi di origine e destinazione non ammessi.");
            var temp=PrefabUtility.LoadPrefabContents(source);
            try
            {
                var layout=temp.GetComponent<KMLayout>();
                if(!layout || layout.runtime || Path.GetFileName(source)!=layout.id+"_Authoring.prefab")
                    throw new InvalidOperationException("Sorgente non valida.");
                CheckData(layout);
                var plan=layout.Compile(true);
                if(write)
                {
                    bool exists=File.Exists(destination);
                    if(exists)Load(destination,true,layout.id);
                    var backup=exists?File.ReadAllBytes(destination):null;
                    var guid=exists?AssetDatabase.AssetPathToGUID(destination):null;
                    Reduce(layout,plan);
                    try
                    {
                        var result=PrefabUtility.SaveAsPrefabAsset(temp,destination,out bool saved);
                        if(!saved || !result)throw new IOException("Salvataggio del Runtime fallito.");
                        if(exists && guid!=AssetDatabase.AssetPathToGUID(destination))throw new IOException("GUID cambiato.");
                        Verify(layout,plan,destination);
                    }
                    catch
                    {
                        if(backup!=null)
                        {
                            File.WriteAllBytes(destination,backup);
                            AssetDatabase.ImportAsset(destination,ImportAssetOptions.ForceSynchronousImport);
                        }
                        else if(File.Exists(destination))AssetDatabase.DeleteAsset(destination);
                        throw;
                    }
                }
                else Verify(layout,plan,destination);
                Debug.Log(layout.id+" · "+(write?"Runtime generato e riletto":"Runtime verificato")+
                    $" · {plan.layers.Length} livelli modificati, {plan.lamps.Length} sorgenti, {plan.stops.Length} azioni.");
            }
            finally {PrefabUtility.UnloadPrefabContents(temp);}
        }
    }
}
