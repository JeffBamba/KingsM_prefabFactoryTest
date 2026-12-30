using Kings.Factory.Actors;
using System;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using Kings.B05;
using Kings.B17;

namespace Kings.Factory.FreeWalk.Editor
{
    public static class WalkValidation
    {
        static void Check(bool valid,string message)
        {
            if (!valid) throw new InvalidOperationException("Movimento · "+message);
        }

        [MenuItem("Kings/Factory/Verifica movimento libero")]
        public static void Verify()=>CheckWalk(SceneManager.GetActiveScene());

        [MenuItem("Kings/Factory/Verifica quattro scene")]
        public static void VerifyScenes()
        {
            Check(!EditorApplication.isPlayingOrWillChangePlaymode && PrefabStageUtility.GetCurrentPrefabStage()==null,
                  "Esci da Play e dal Prefab Mode.");
            var paths=new[]{"Test_Runtime","Test_B06_Runtime","Test_Authoring","Test_B06_Authoring"}
                .Select(s=>"Assets/Scenes/"+s+".unity").ToArray();
            var build=EditorBuildSettings.scenes;
            Check(build.Select(s=>s.path).SequenceEqual(paths) && build[0].enabled && build.Skip(1).All(s=>!s.enabled),
                  "Controlla le quattro voci delle Build Settings e la scena iniziale.");
            foreach(var path in paths)
            {
                var scene=EditorSceneManager.OpenPreviewScene(path);
                try
                {
                    var all=scene.GetRootGameObjects().SelectMany(o=>o.GetComponentsInChildren<Transform>(true)).ToArray();
                    Check(all.All(t=>GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(t.gameObject)==0),
                          "Script mancante in "+path);
                    Check(all.Count(t=>t.GetComponent<Camera>()!=null)==1,"Camera in "+path);
                    if(path.Contains("Test_B06_"))
                    {
                        var layout=all.Select(t=>t.GetComponent<KMLayout>()).Single(l=>l);
                        bool runtime=path.EndsWith("_Runtime.unity",StringComparison.Ordinal);
                        string expected=runtime ? KMExport.Output("B06") : KMExport.Source("B06");
                        Check(layout.id=="B06" && layout.runtime==runtime &&
                              PrefabUtility.GetPrefabAssetPathOfNearestInstanceRoot(layout)==expected,"Collegamento "+path);
                        layout.Adapter.Check(layout,layout.Read());
                    }
                    else CheckWalk(scene,path);
                }
                finally{EditorSceneManager.ClosePreviewScene(scene);}
            }
            Debug.Log("Factory · quattro scene verificate in Edit Mode. Prova interazioni e resa in Play.");
        }

        static void CheckWalk(Scene scene,string path=null)
        {
            path??=scene.path;
            var roots=scene.GetRootGameObjects();
            T Only<T>() where T:Component =>
                roots.SelectMany(g=>g.GetComponentsInChildren<T>(true)).Single();
            Check(roots.SelectMany(r=>r.GetComponentsInChildren<WalkDirector>(true)).Count()==1,
                  "Apri Test_Authoring o Test_Runtime.");
            var host=Only<WalkDirector>();
            Check(host.eye && host.room && host.street,"Riferimenti del movimento libero.");
            var exterior=host.street.GetComponent<KMLayout>();
            var interior=host.room.GetComponent<KMLayout>();
            bool linked=interior!=null;
            bool author=path=="Assets/Scenes/Test_Authoring.unity";
            bool current=author || path=="Assets/Scenes/Test_Runtime.unity";
            Check(exterior && interior && exterior.runtime!=author && interior.runtime!=author &&
                  (current || string.IsNullOrEmpty(path)), "Apri Test_Authoring, Test_Runtime o Modifiche.");
            Check(exterior.id=="B05" && interior.id=="B17" && !host.street.enabled,"Regia B05 e B17.");
            Check(host.revised && host.actorShader && host.actorShader.isSupported,"Shader del personaggio.");
            C4Tools.Check(host.room.gameObject);
            var tour=host.GetComponent<FactoryTour>();
            if(!author)
            {
                Check(tour && tour.walk==host && tour.gates && Only<B06View>()==tour.gates,"Regia del giro B06, B05, B17.");
                var gates=tour.gates.GetComponent<KMLayout>();
                Check(gates && gates.runtime && gates.id=="B06" &&
                    PrefabUtility.GetPrefabAssetPathOfNearestInstanceRoot(gates)==KMExport.Output("B06"),"Prefab B06 Runtime.");
                gates.Adapter.Check(gates,gates.Read());
                if(!Application.isPlaying)Check(!host.enabled && !gates.gameObject.activeSelf,"La regia avvia le location.");
                if(Application.isPlaying && (tour.AtGates || tour.Guided)){
                    Check(!host.enabled && !host.room.gameObject.activeSelf && !host.street.gameObject.activeSelf &&
                        tour.AtGates!=tour.Guided,"Due location attive.");
                    Debug.Log("Giro · una sola location attiva. F7: B05 libera; F8: B17 regia UI.");
                    return;
                }
            }
            if(linked)
            {
                WalkDirector.CheckTripo(host);
                Check(host.streetAtlas && host.streetMotion,"Dati di animazione B05.");
                var data=new LifeClip(host.streetMotion.bytes,host.streetAtlas.width,host.streetAtlas.height);
                Check(data.Parts.Length==70,"Livelli della strada.");
                Check(host.trayAtlas && host.trayMotion,"Dati di animazione B17.");
                var tray=new LifeClip(host.trayMotion.bytes,host.trayAtlas.width,host.trayAtlas.height);
                Check(tray.Parts.Length==7,"Livelli della cameriera.");
            }
            Check(A2View.Valid(host.directions,linked),"Atlante del Mercante A2.");
            Check(Only<Camera>()==host.eye && Only<B05Location>()==host.street &&
                  Only<B17Location>()==host.room,"Riferimenti della prova.");
            if(!Application.isPlaying)
            {
                string Source(Component c)=>AssetDatabase.GetAssetPath(PrefabUtility.GetCorrespondingObjectFromOriginalSource(c));
                string Expected(string id)=>author ? KMExport.Source(id) : KMExport.Output(id);
                Check(!current || (Source(host.street)==Expected("B05") && Source(host.room)==Expected("B17")),
                      "Collegamenti ai prefab.");
            }
            Check(!host.room.enabled && !host.street.Hero && host.street.Ready,
                  "La prova deve controllare un solo Mercante.");
            var hall=linked ? interior.Read().Map(true) : WalkMap.Room;
            var street=exterior ? exterior.Read().Map(false) : WalkMap.Facade;
            Check(street.Places.Length==3 && hall.Places.Length==5,"Punti di interazione.");
            if(linked)host.room.GetComponent<B17SalaA>().Check();
            foreach(var map in new[]{street,hall})
                foreach(var p in map.Places)
                {
                    Check(map.Nearest(p.X,p.Y).Id==p.Id,"Distanza per "+p.Name);
                    Check(map.Hit(p.MarkX,p.MarkY).Id==p.Id,"Clic per "+p.Name);
                }
            if (Application.isPlaying)
            {
                Check(host.Trial.DirectedHall==host.Inside,"Regia UI esclusiva della sala.");
                Check(host.Ready && host.street.gameObject.activeSelf!=host.room.gameObject.activeSelf &&
                      host.room.gameObject.activeSelf==host.Inside,"Visibilità delle location.");
                int actors=host.GetComponentsInChildren<MeshRenderer>().Count(r=>r.enabled);
                if(linked)
                {
                    Check(host.TripoReady,"Avvio del rig 03. Vedi la Console.");
                    int skins=host.eye.GetComponentsInChildren<SkinnedMeshRenderer>().Count(r=>r.enabled);
                    Check(skins==(host.UsingTripo?1:0),"Numero di Mercanti in 3D.");
                }
                Check(host.Inside ? actors==0 : host.UsingTripo ? actors==1 || actors==2 :
                      linked ? actors==2 || actors==3 : actors==1,"Disegno esterno di A2.");
                if(host.Inside) Check(linked ? host.room.GetComponent<B17SalaA>().volumi.gameObject.activeInHierarchy : host.room.GetComponentsInChildren<MeshRenderer>().Length==10,
                                      "Gruppi della sala.");
            }
            Debug.Log(linked ? "B05 e B17 · Mercante 03, Walk D, 186 passi/min e otto punti raggiungibili." :
                               "Movimento libero · due prefab, un controller, otto direzioni, otto punti raggiungibili.");
        }
    }
}
