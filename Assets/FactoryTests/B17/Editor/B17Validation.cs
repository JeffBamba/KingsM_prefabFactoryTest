using System;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Kings.B17.Editor
{
    // Read-only checks on the actual Unity import, including the link to the scene instance.
    public static class B17Validation
    {
        const string PrefabPath="Assets/B17/Prefabs/B17_Taverna.prefab";

        static void Require(bool ok, string detail)
        {
            if (!ok) throw new InvalidOperationException("B17 · "+detail);
        }

        [MenuItem("Kings/Factory/Verifica B17")]
        public static void Validate()
        {
            var asset=AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath);
            Require(asset!=null && PrefabUtility.GetPrefabAssetType(asset)==PrefabAssetType.Regular,
                "Prefab mancante o non importato.");
            var model=asset.GetComponent<B17Location>();
            Require(model!=null,"B17Location assente.");
            Require(asset.GetComponentsInChildren<MonoBehaviour>(true).Length==1 &&
                    !asset.GetComponentInChildren<Camera>(true) && !asset.GetComponentInChildren<Canvas>(true) &&
                    !asset.GetComponentInChildren<AudioListener>(true),"Il prefab contiene componenti estranei.");
            var serialized=new SerializedObject(model);
            foreach (string field in new[]{"architecture","projector","layers","room","atlas","geometry","animationData"})
                Require(serialized.FindProperty(field).objectReferenceValue!=null,"Riferimento assente: "+field);
            var anchors=serialized.FindProperty("anchors");
            Require(anchors.arraySize==97,"Numero di tracce imprevisto.");
            for (int i=0;i<anchors.arraySize;i++)
                Require(anchors.GetArrayElementAtIndex(i).objectReferenceValue!=null,"Traccia senza gruppo: "+i);

            foreach (string path in AssetDatabase.GetDependencies(PrefabPath,true))
                if (path.StartsWith("Assets/",StringComparison.Ordinal))
                    Require(path.StartsWith("Assets/B17/",StringComparison.Ordinal),"Dipendenza fuori dal pacchetto: "+path);
            foreach (string key in new[]{"projector","layers"})
            {
                var shader=(Shader)serialized.FindProperty(key).objectReferenceValue;
                Require(!ShaderUtil.ShaderHasError(shader),"Errore shader: "+shader.name);
            }

            var live=SceneManager.GetActiveScene().GetRootGameObjects()
                .SelectMany(r=>r.GetComponentsInChildren<B17Director>(true)).SingleOrDefault();
            var fixture=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/FactoryTests/B17/Editor/Taverna.prefab");
            Require(fixture,"Prova B17 mancante.");
            var test=live ? live : fixture.GetComponentsInChildren<B17Director>(true).Single();
            var view=test.location;
            Require(view && test.eye && test.master && test.hudMask && test.hudShader,
                "Riferimenti della prova B17 incompleti.");
            Require(!test.transform.IsChildOf(view.transform),"Il banco di prova è dentro al prefab.");
            if (!Application.isPlaying || !live)
                Require(PrefabUtility.GetCorrespondingObjectFromOriginalSource(view)==model,"Istanza scollegata dal prefab.");
            else
            {
                Require(view.Ready,"Apri la sala e attendi il primo fotogramma.");
                Require(!view.Parallax && view.EyeCentimetres==0,"La camera deve restare fissa.");
                Require(view.UsingBatches,"Controlla scala, posa e attivazione degli ancoraggi.");
                Require(view.GetComponentsInChildren<MeshRenderer>().Length==8,
                    "Attesi i volumi e sette gruppi di elementi.");
            }
            Debug.Log("B17 · prefab, dipendenze, 97 tracce e riferimenti verificati. Per la resa in Play usa Confronti → B17 storica.",view);
        }
    }
}
