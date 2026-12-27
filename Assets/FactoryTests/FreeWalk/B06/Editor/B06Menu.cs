using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using System.IO;
using System.Diagnostics;
using System;

namespace Kings.Factory.FreeWalk.Editor {
    public static class B06Menu {
        const string Menu="Kings/Factory/B06/";
        [MenuItem(Menu+"Prepara originale 4K")]
        public static void Decode(){
            if(EditorApplication.isPlayingOrWillChangePlaymode)return;
            var info=new ProcessStartInfo("node","Tools/B06/read.cjs"){
                UseShellExecute=false,CreateNoWindow=true,RedirectStandardError=true,
                WorkingDirectory=Path.GetFullPath(".")
            };
            try{
                using var process=Process.Start(info);
                string err=process.StandardError.ReadToEnd();
                process.WaitForExit();
                if(process.ExitCode!=0 || !File.Exists(B06View.Cache))throw new IOException(err);
                UnityEngine.Debug.Log("B06 · Originale 4K verificato. Apri la prova Authoring o Runtime.");
            }catch(Exception e){
                UnityEngine.Debug.LogError("B06 · Occorrono Node 24 e sharp. Nella radice Factory esegui npm install --prefix Tools/B17 e poi node Tools/B06/read.cjs. "+e.Message);
            }
        }
        [MenuItem(Menu+"Apri Authoring")]
        public static void Edit(){PrefabStageUtility.OpenPrefab(KMExport.Source("B06"));}
        [MenuItem(Menu+"Prova Authoring")]
        public static void PlaySource()=>Open("Authoring");
        [MenuItem(Menu+"Prova Runtime")]
        public static void PlayRuntime()=>Open("Runtime");
        static void Open(string which){
            if(EditorApplication.isPlayingOrWillChangePlaymode)return;
            if(!File.Exists(B06View.Cache))Decode();
            if(File.Exists(B06View.Cache)&&EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                EditorSceneManager.OpenScene("Assets/Scenes/Test_B06_"+which+".unity");
        }
    }
}
