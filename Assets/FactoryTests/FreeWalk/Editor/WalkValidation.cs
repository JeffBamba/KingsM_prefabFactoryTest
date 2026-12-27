using Kings.Factory.Actors;
using System;
using System.Linq;
using UnityEditor;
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
        public static void Verify()
        {
            var scene=SceneManager.GetActiveScene();
            bool linked=scene.path=="Assets/Scenes/Test_B05_B17.unity";
            Check(linked || scene.path=="Assets/Scenes/Test_Movimento.unity","Apri Test_B05_B17 o Test_Movimento.");
            var roots=scene.GetRootGameObjects();
            T Only<T>() where T:Component =>
                roots.SelectMany(g=>g.GetComponentsInChildren<T>(true)).Single();
            var host=Only<WalkDirector>();
            Check(host.revised==linked && (!linked || host.actorShader && host.actorShader.isSupported),"Shader del personaggio.");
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
            Check(PrefabUtility.GetPrefabAssetPathOfNearestInstanceRoot(host.street)=="Assets/B05/Prefabs/B05_Facciata.prefab" &&
                  PrefabUtility.GetPrefabAssetPathOfNearestInstanceRoot(host.room)==(linked ? KMExport.Output("B17") : "Assets/B17/Prefabs/B17_Taverna.prefab"),
                  "Collegamenti ai prefab.");
            Check(!host.room.enabled && !host.street.Hero && host.street.Ready,
                  "La prova deve controllare un solo A2.");
            var hall=linked ? host.room.GetComponent<KMLayout>().Read().Map(true) : WalkMap.Room;
            if(linked)host.room.GetComponent<B17SalaA>().Check();
            foreach(var map in new[]{WalkMap.Facade,hall})
                foreach(var p in map.Places)
                {
                    Check(map.Nearest(p.X,p.Y).Id==p.Id,"Distanza per "+p.Name);
                    Check(map.Hit(p.MarkX,p.MarkY).Id==p.Id,"Clic per "+p.Name);
                }
            if (Application.isPlaying)
            {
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
