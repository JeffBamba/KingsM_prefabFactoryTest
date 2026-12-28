using System;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Kings.Factory.FreeWalk.Editor
{
    // These controls are Editor-only. Keep the location prefab links intact.
    public static class FactoryTrials
    {
        const string Menu="Kings/Factory/Confronti/";
        const string Folder="Assets/FactoryTests/";

        [MenuItem(Menu+"B05 isolata")]
        static void Street()=>Open("B05/Editor/Facciata");
        [MenuItem(Menu+"B17 storica")]
        static void Hall()=>Open("B17/Editor/Taverna");
        [MenuItem(Menu+"Movimento A2")]
        static void Movement()=>Open("FreeWalk/Editor/MovimentoA2");
        [MenuItem(Menu+"Facciata originale e Sala A")]
        static void Reference()=>Open("FreeWalk/Editor/Confronto03");

        [MenuItem(KMExport.Menu+"Apri confronto su copie")]
        static void Copies()
        {
            string path=AssetDatabase.GetAssetPath(Selection.activeObject);
            if(string.IsNullOrEmpty(path) || !path.StartsWith(Folder+"KM_Prova_",StringComparison.Ordinal) ||
               !path.EndsWith("/Modifiche.prefab",StringComparison.Ordinal))
                throw new InvalidOperationException("Seleziona Modifiche.prefab nella cartella della prova.");
            OpenPrefab(path);
        }

        static void Open(string name)=>OpenPrefab(Folder+name+".prefab");

        static void OpenPrefab(string path)
        {
            if(EditorApplication.isPlayingOrWillChangePlaymode)return;
            var prefab=AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if(!prefab)throw new InvalidOperationException("Prova mancante: "+path);
            if(!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
            StageUtility.GoToMainStage();
            var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
            var root=(GameObject)PrefabUtility.InstantiatePrefab(prefab,scene);
            Selection.activeGameObject=root;
            Debug.Log("Confronto temporaneo. Premi Play. Al termine riapri la scena di lavoro senza salvare il confronto.",root);
        }
    }
}
