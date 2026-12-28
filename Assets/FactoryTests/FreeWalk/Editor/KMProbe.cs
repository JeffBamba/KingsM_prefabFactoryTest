using System;
using System.IO;
using System.Collections;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Profiling;
using Unity.Profiling;
using Object=UnityEngine.Object;

namespace Kings.Factory.FreeWalk.Editor
{
    // All entry points are explicit menu commands. Test copies never target the designer's assets.
    public static class KMProbe
    {
        static void Require(bool ok,string detail)
        {
            if(!ok)throw new InvalidOperationException("Collaudo Factory · "+detail);
        }

        [MenuItem(KMExport.Menu+"1 - Prova salvataggio e modifiche su copie")]
        public static void Copies()
        {
            Require(!EditorApplication.isPlayingOrWillChangePlaymode && PrefabStageUtility.GetCurrentPrefabStage()==null,
                "Salva e chiudi il Prefab Mode prima del test.");
            string token="KM_Prova_"+Guid.NewGuid().ToString("N").Substring(0,8);
            string folder=AssetDatabase.GUIDToAssetPath(AssetDatabase.CreateFolder("Assets/FactoryTests",token));
            Require(!string.IsNullOrEmpty(folder),"Cartella della prova.");
            var scenePath=folder+"/Test_Modifiche.unity";
            string sceneText=File.ReadAllText("Assets/Scenes/Test_Runtime.unity");
            foreach(string id in new[]{"B05","B17"})
            {
                string a=folder+"/"+id+"_Authoring.prefab",r=folder+"/"+id+"_Runtime.prefab";
                Require(AssetDatabase.CopyAsset(KMExport.Source(id),a) && AssetDatabase.CopyAsset(KMExport.Output(id),r),"Copia "+id);
                var root=PrefabUtility.LoadPrefabContents(a);
                try
                {
                    bool hall=id=="B17";
                    var elements=root.GetComponentsInChildren<KMElement>(true);
                    var table=elements.Single(e=>e.slots!=null && e.slots.Contains(hall?82:1));
                    var lamp=elements.First(e=>e.kind==KMElement.Kind.Light && !e.transform.IsChildOf(table.transform));
                    var walker=elements.Single(e=>e.slots!=null && e.slots.Contains(hall?84:139));
                    var path=walker.GetComponentsInChildren<KMElement>().Where(e=>e.kind==KMElement.Kind.Waypoint).OrderBy(e=>e.secondo).ToArray();
                    var before=root.GetComponent<KMLayout>().Compile(true);
                    table.transform.localPosition+=Vector3.right*12;
                    lamp.transform.localPosition+=Vector3.right*20;
                    path[path.Length/2].transform.localPosition+=Vector3.up*12;
                    var after=root.GetComponent<KMLayout>().Compile(true);
                    Require(after.lamps.Zip(before.lamps,(x,y)=>x.x-y.x).Any(x=>Mathf.Abs(x-20)<.01f),"Luce scollegata.");
                    if(hall)Require(Mathf.Abs(after.Map(true).Find(ActionId.Table).X-before.Map(true).Find(ActionId.Table).X-12)<.01f,"Seduta scollegata.");
                    Require(after.layers.Any(e=>e.slot==(hall?84:139) && e.path!=null),"Deviazione assente.");
                    PrefabUtility.SaveAsPrefabAsset(root,a,out bool saved);
                    Require(saved,"Salvataggio della copia.");
                }
                finally{PrefabUtility.UnloadPrefabContents(root);}
                KMExport.Process(a,r,true);
                string first=JsonUtility.ToJson(AssetDatabase.LoadAssetAtPath<GameObject>(r).GetComponent<KMLayout>().baked);
                KMExport.Process(a,r,true);
                KMExport.Process(a,r,false);
                var again=AssetDatabase.LoadAssetAtPath<GameObject>(r).GetComponent<KMLayout>().baked;
                Require(first==JsonUtility.ToJson(again),"Seconda generazione diversa.");
                sceneText=sceneText.Replace(AssetDatabase.AssetPathToGUID(KMExport.Output(id)),AssetDatabase.AssetPathToGUID(r));
            }
            var prior=SceneManager.GetActiveScene();
            var scene=default(Scene);
            string test=folder+"/Modifiche.prefab";
            try
            {
                File.WriteAllText(scenePath,sceneText);
                AssetDatabase.ImportAsset(scenePath,ImportAssetOptions.ForceSynchronousImport);
                scene=EditorSceneManager.OpenScene(scenePath,OpenSceneMode.Additive);
                Require(EditorSceneManager.SaveScene(scene,scenePath),"Scena di prova non salvata.");
                EditorSceneManager.CloseScene(scene,true);
                scene=EditorSceneManager.OpenScene(scenePath,OpenSceneMode.Additive);
                var director=scene.GetRootGameObjects().Select(g=>g.GetComponent<WalkDirector>()).Single(d=>d);
                Require(director.room && director.street && director.eye,"Riferimento perso dopo la riapertura.");
                foreach(var component in new Component[]{director.street,director.room})
                {
                    var copy=component.GetComponent<KMLayout>();
                    Require(copy.runtime && copy.baked.layers.Any(e=>e.path!=null && e.path.Length>0),"Percorso perso dopo la riapertura.");
                }
                var roots=scene.GetRootGameObjects();
                var container=new GameObject("Modifiche");
                SceneManager.MoveGameObjectToScene(container,scene);
                foreach(var go in roots)go.transform.SetParent(container.transform,false);
                var result=PrefabUtility.SaveAsPrefabAsset(container,test,out bool ok);
                Require(ok && result && result.GetComponentInChildren<WalkDirector>(true),"Copia di confronto incompleta.");
            }
            finally
            {
                if(scene.IsValid() && scene.isLoaded)EditorSceneManager.CloseScene(scene,true);
                if(prior.IsValid())SceneManager.SetActiveScene(prior);
                if(File.Exists(scenePath))Require(AssetDatabase.DeleteAsset(scenePath),"Rimuovi la scena temporanea "+scenePath);
            }
            Selection.activeObject=AssetDatabase.LoadAssetAtPath<GameObject>(test);
            Debug.Log("Copia salvata, riaperta ed esportata due volte. Usa Authoring → Apri confronto su copie con il prefab selezionato. Per eliminare la prova cancella solo "+folder);
        }

        [MenuItem(KMExport.Menu+"2 - In Play misura e confronta la scena attiva")]
        static void Play()
        {
            Require(EditorApplication.isPlaying,"Entra in Play nella scena da misurare.");
            var scene=SceneManager.GetActiveScene();
            var host=scene.GetRootGameObjects().SelectMany(o=>o.GetComponentsInChildren<WalkDirector>(true)).SingleOrDefault();
            Require(host && host.TripoReady && host.Ready && !host.Probing,"Attendi l’avvio di Mercante 03. Controlla la Console.");
            string name=scene.name;
            if(string.IsNullOrEmpty(scene.path) && host.transform.parent)
                name=host.transform.root.name;
            Require(new[]{"Confronto03","Test_Authoring","Test_Runtime","Modifiche"}.Contains(name),"Scena non prevista.");
            host.StartCoroutine(Measure(host,name));
        }

        const string LogFolder="Library/KM-Authoring";
        static void Capture(string scene,string id)
        {
            var image=ScreenCapture.CaptureScreenshotAsTexture();
            var reference=new Texture2D(2,2);
            try
            {
                var png=image.EncodeToPNG();
                File.WriteAllBytes($"{LogFolder}/{scene}_{id}.png",png);
                if(scene=="Confronto03")return;
                if(scene!="Test_Authoring")Compare("Test_Authoring",true);
                Compare("Confronto03",false);

                void Compare(string baseline,bool required)
                {
                    string master=$"{LogFolder}/{baseline}_{id}.png";
                    if(!File.Exists(master)){
                        if(required)Debug.LogWarning("Per il confronto diretto misura prima Test_Authoring.");
                        return;
                    }
                    if(!reference.LoadImage(File.ReadAllBytes(master)) || reference.width!=image.width || reference.height!=image.height)
                    {
                        Debug.LogWarning("Ripeti "+baseline+" alla stessa risoluzione per confrontare "+id+".");
                        return;
                    }
                    var original=reference.GetPixels32();var current=image.GetPixels32();
                    long sum=0;int peak=0,different=0;
                    for(int i=0;i<original.Length;i++)
                    {
                        var a=original[i];var b=current[i];
                        int r=Math.Abs(a.r-b.r),g=Math.Abs(a.g-b.g),blue=Math.Abs(a.b-b.b);
                        int high=Math.Max(Math.Max(r,g),blue);
                        sum+=r+g+blue;peak=Math.Max(peak,high);if(high>0)different++;
                    }
                    Debug.Log($"{scene} vs {baseline} {id} · scarto RGB medio {sum/(3.0*original.Length):F4}/255, massimo {peak}, pixel diversi {different}/{original.Length}. Esamina i PNG a 1:1.");
                }
            }
            finally {Object.Destroy(image);Object.Destroy(reference);}
        }

        static IEnumerator Measure(WalkDirector host,string name)
        {
            Directory.CreateDirectory(LogFolder);
            var end=new WaitForEndOfFrame();
            var timings=new FrameTiming[1];
            using var calls=ProfilerRecorder.StartNew(ProfilerCategory.Render,"Draw Calls Count");
            host.SetProbe(true);
            try
            {
                var t=host.Trial;
                foreach(string id in new[]{"B05","B17"})
                {
                    for(int i=0;i<1500 && (t.Indoors!=(id=="B17") || t.WalkingTo || t.Entering || t.Mode!=Phase.Free);i++)yield return end;
                    Require(t.Indoors==(id=="B17") && t.Mode==Phase.Free && !t.WalkingTo && host.UsingTripo,"Ingresso "+id);
                    for(int i=0;i<60;i++)yield return end;
                    Capture(name,id);
                    for(int i=0;i<30;i++)yield return end;
                    double cpu=0,gpu=0,draws=0;
                    int cpuSamples=0,gpuSamples=0;
                    double start=Time.realtimeSinceStartupAsDouble;
                    for(int i=0;i<240;i++)
                    {
                        FrameTimingManager.CaptureFrameTimings();
                        yield return end;
                        if(calls.Valid)draws+=calls.LastValue;
                        if(FrameTimingManager.GetLatestTimings(1,timings)>0)
                        {
                            if(timings[0].cpuFrameTime>0){cpu+=timings[0].cpuFrameTime;cpuSamples++;}
                            if(timings[0].gpuFrameTime>0){gpu+=timings[0].gpuFrameTime;gpuSamples++;}
                        }
                    }
                    double ms=(Time.realtimeSinceStartupAsDouble-start)*1000/240;
                    string Value(double x,int n)=>n==0?"n.d.":(x/n).ToString("F3");
                    string result=$"{name} {id} · {Screen.width}×{Screen.height} · 240 frame · reale {ms:F3} ms · CPU {Value(cpu,cpuSamples)} ms · GPU {Value(gpu,gpuSamples)} ms · draw {Value(draws,calls.Valid?240:0)} · memoria globale {Profiler.GetTotalAllocatedMemoryLong()/1048576.0:F1} MiB";
                    Debug.Log(result);File.AppendAllText(LogFolder+"/misure.txt",result+Environment.NewLine);
                    if(id=="B05")Require(t.Interact(ActionId.Door),"Porta non raggiungibile.");
                }
                foreach(var action in new[]{ActionId.Table,ActionId.Tessa,ActionId.Street})
                {
                    var p=t.Map.Find(action);
                    Require(p.Id==action && t.Map.Hit(p.MarkX,p.MarkY).Id==action,"Indicatore "+action);
                    t.Point(p.MarkX,p.MarkY);
                    for(int i=0;i<1300 && t.WalkingTo;i++)yield return end;
                    if(t.Mode==Phase.Free)Require(t.Interact(action),"Interazione "+action);
                    for(int i=0;i<250 && (t.Mode==Phase.Approach || t.Mode==Phase.Sit);i++)yield return end;
                    if(action==ActionId.Table)
                    {
                        Require(t.Mode==Phase.Seated,"Seduta");Capture(name,"Seduta");
                        t.Back();for(int i=0;i<60;i++)yield return end;
                    }
                    if(action==ActionId.Tessa)
                    {
                        Require(t.TakeLetter(),"Tessa");for(int i=0;i<320;i++)yield return end;
                        Require(t.Received,"Pergamena");Capture(name,"Scambio");t.Back();
                    }
                }
                for(int i=0;i<220;i++)yield return end;
                Require(!host.Inside && t.Mode==Phase.Free,"Rientro B05");
                Debug.Log("Giro concluso. Esamina immagini e misure in "+LogFolder);
            }
            finally {if(host)host.SetProbe(false);}
        }
    }
}
