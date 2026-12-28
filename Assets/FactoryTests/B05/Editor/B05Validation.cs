using System;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Kings.B05.Factory.Editor
{
    public static class B05Validation
    {
        const string Prefab="Assets/B05/Prefabs/B05_Facciata.prefab";
        static void Check(bool condition,string detail)
        {
            if (!condition) throw new InvalidOperationException("B05 · "+detail);
        }

        [MenuItem("Kings/Factory/Verifica B05")]
        public static void Validate()
        {
            var model=AssetDatabase.LoadAssetAtPath<GameObject>(Prefab);
            Check(model && PrefabUtility.GetPrefabAssetType(model)==PrefabAssetType.Regular,"Prefab non valido.");
            var location=model.GetComponent<B05Location>();
            Check(location && location.Ready,"Riferimenti visivi incompleti.");
            Check(model.GetComponentsInChildren<MonoBehaviour>(true).Length==1 &&
                  !model.GetComponentInChildren<Camera>(true) && !model.GetComponentInChildren<Canvas>(true) &&
                  !model.GetComponentInChildren<AudioListener>(true),"Oggetto della simulazione incluso nella vista.");
            foreach (string p in AssetDatabase.GetDependencies(Prefab,true))
                Check(!p.StartsWith("Assets/") || p.StartsWith("Assets/B05/"),p);
            Check(location.projector.isSupported && location.layers.isSupported && location.screen.isSupported,
                  "Shader non disponibile.");
            var roots=SceneManager.GetActiveScene().GetRootGameObjects();
            var live=roots.SelectMany(r=>r.GetComponentsInChildren<B05Director>(true)).SingleOrDefault();
            var fixture=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/FactoryTests/B05/Editor/Facciata.prefab");
            Check(fixture,"Prova B05 mancante.");
            var director=live ? live : fixture.GetComponentsInChildren<B05Director>(true).Single();
            var view=director.location;
            Check(view && director.eye && director.hudShader && director.hudShader.isSupported,
                  "Controlla collegamento, camera e HUD.");
            if (!Application.isPlaying || !live)
                Check(PrefabUtility.GetCorrespondingObjectFromOriginalSource(view)==location,"Collegamento B05.");
            void Texture(Texture2D t,int w,int h)
            {
                Check(t && t.width==w && t.height==h && !t.isReadable && t.mipmapCount==1,
                    "Dimensioni, mipmap o lettura CPU della texture.");
                var importer=AssetImporter.GetAtPath(AssetDatabase.GetAssetPath(t)) as TextureImporter;
                Check(importer && importer.npotScale==TextureImporterNPOTScale.None &&
                    importer.textureCompression==TextureImporterCompression.Uncompressed &&
                    importer.sRGBTexture==(t!=director.hudMask),t.name);
            }
            Texture(view.left,1924,2160);Texture(view.right,1924,2160);
            Texture(view.atlas,2048,1088);Texture(director.masterLeft,1924,2160);
            Texture(director.masterRight,1924,2160);Texture(director.hudMask,3840,2160);
            Check(view.movement.bytes.Length==14676,"Tracce V3.");
            if (Application.isPlaying && live && view.isActiveAndEnabled)
                Check(view.GetComponentsInChildren<MeshRenderer>(true).Length==9,"Controlla le superfici della vista.");
            Debug.Log("B05 · prefab isolato, sorgenti 4K e collegamenti verificati. Per la resa in Play usa Confronti → B05 isolata.");
        }
    }
}
