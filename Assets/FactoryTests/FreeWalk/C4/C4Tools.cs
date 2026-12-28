#if UNITY_EDITOR
using System;
using System.IO;
using System.Collections;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using Process=System.Diagnostics.Process;
using StartInfo=System.Diagnostics.ProcessStartInfo;
namespace Kings.Factory.FreeWalk.Editor
{
    [CustomEditor(typeof(C4Stage))]
    public sealed class C4Tools : UnityEditor.Editor
    {
        const int Width=3840,Height=2160;
        const string Menu="Kings/Factory/B17 Taverna/";
        const string Folder="Assets/FactoryTests/FreeWalk/C4/";
        const string Source=Folder+"C4_Authoring.prefab",Output=Folder+"C4_Runtime.prefab";
        [MenuItem(Menu+"Apri Authoring")]
        static void Edit()=>PrefabStageUtility.OpenPrefab(Source);

        [MenuItem(Menu+"Genera e verifica Runtime")]
        static void Export(){
            if(EditorApplication.isPlayingOrWillChangePlaymode)return;
            var stage=PrefabStageUtility.GetCurrentPrefabStage();
            if(stage!=null&&stage.scene.isDirty)throw new IOException("Salva prima il prefab in modifica.");
            string data=File.ReadAllText(Source);
            if(!data.Contains("m_Name: C4_Authoring")||!data.StartsWith("%YAML"))
                throw new IOException("Atteso C4_Authoring in testo Unity.");
            string derived=data.Replace("m_Name: C4_Authoring","m_Name: C4_Runtime");
            string backup=File.ReadAllText(Output);
            string guid=AssetDatabase.AssetPathToGUID(Output);
            try{
                if(backup!=derived)File.WriteAllText(Output,derived);
                AssetDatabase.ImportAsset(Output,ImportAssetOptions.ForceSynchronousImport);
                if(File.ReadAllText(Output)!=derived || guid!=AssetDatabase.AssetPathToGUID(Output))
                    throw new IOException("Contenuto o GUID diverso.");
                var go=PrefabUtility.LoadPrefabContents(Output);
                try{
                    var a=go.GetComponent<C4Stage>();
                    if(!a||!a.fondoBrindisi||!a.finestraOvest||!a.finestraEst||
                        !a.partenza||!a.arrivo||!a.bancoOstessa||!a.walkD||!a.sala||!a.miniatura||!a.vassoio||!a.quinte||!a.brindisi||!a.composizione||
                        !a.mercante||!a.abito||!a.GetComponentInChildren<Camera>()||a.clienti.Length!=30||
                        Array.Exists(a.clienti,x=>!x))throw new IOException("B17 Taverna · riferimenti incompleti.");
                    if(a.quinte.width!=Width||a.quinte.height!=Height||
                       a.fondoBrindisi.width!=224||a.fondoBrindisi.height!=224||
                       a.sala.width!=Width||a.sala.height!=Height||!a.composizione.isSupported)
                        throw new IOException("B17 A + D · verifica sala e quinte a 3840 × 2160, fondo brindisi a 224 × 224 e compilazione dello shader.");
                }finally{PrefabUtility.UnloadPrefabContents(go);}
                Debug.Log("B17 Taverna · Runtime riletto e verificato.");
            }catch{File.WriteAllText(Output,backup);AssetDatabase.ImportAsset(Output);throw;}
        }
        [MenuItem(Menu+"Prova Authoring")]
        static void Author()=>Test(Source);
        [MenuItem(Menu+"Prova Runtime")]
        static void Play()=>Test(Output);
        static void Test(string path){
            if(EditorApplication.isPlayingOrWillChangePlaymode||!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
            StageUtility.GoToMainStage();
            var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
            PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(path),scene);
            EditorApplication.isPlaying=true;
        }
        [MenuItem(Menu+"Registra MP4 in Play")]
        static void Record(){
            if(!Application.isPlaying)return;
            var s=UnityEngine.Object.FindFirstObjectByType<C4Stage>();
            if(s&&!s.Recording)s.StartCoroutine(Capture(s));
        }
        static IEnumerator Capture(C4Stage s){
            string dir=Path.GetFullPath("Recordings");
            Directory.CreateDirectory(dir);
            string file=Path.Combine(dir,"B17_C4_Unity_"+DateTime.Now.ToString("yyyyMMdd_HHmmss_fff")+".mp4");
            var start=new StartInfo("ffmpeg","-v error -n -f rawvideo -pix_fmt rgb24 -s "+Width+"x"+Height+" -framerate 60 -i - -vf vflip -an -c:v libx264 -preset veryfast -crf 15 -pix_fmt yuv420p -movflags +faststart \""+file+"\""){
                UseShellExecute=false,CreateNoWindow=true,RedirectStandardInput=true
            };
            using var enc=Process.Start(start);
            Camera eye=s.Eye;
            var old=eye.targetTexture;
            var rt=new RenderTexture(Width,Height,24,RenderTextureFormat.ARGB32);
            var pixels=new Texture2D(Width,Height,TextureFormat.RGB24,false);
            var end=new WaitForEndOfFrame();
            s.Recording=true;
            try{
                eye.targetTexture=rt;
                for(int f=0;f<C4Stage.Frames;f++){
                    s.Sample(f);
                    yield return end;
                    var prev=RenderTexture.active;
                    try{
                        RenderTexture.active=rt;
                        pixels.ReadPixels(new Rect(0,0,Width,Height),0,0,false);
                    }finally{RenderTexture.active=prev;}
                    byte[] data=pixels.GetRawTextureData();
                    enc.StandardInput.BaseStream.Write(data,0,data.Length);
                    if(f+1<C4Stage.Frames)yield return null;
                }
            }finally{
                if(eye)eye.targetTexture=old;
                if(s)s.Recording=false;
                rt.Release();Destroy(rt);Destroy(pixels);
                enc.StandardInput.Close();
            }
            enc.WaitForExit();
            if(enc.ExitCode!=0)throw new IOException("FFmpeg non ha completato il video.");
            Debug.Log(file);
        }
        public override void OnInspectorGUI(){
            DrawDefaultInspector();
            var a=(C4Stage)target;
            void Help(string title,Transform point,string note){
                EditorGUILayout.Space();
                EditorGUILayout.LabelField(title,EditorStyles.boldLabel);
                EditorGUILayout.HelpBox(note,MessageType.Info);
                if(point&&GUILayout.Button("Seleziona "+point.name))Selection.activeGameObject=point.gameObject;
            }
            Help("1  Sala A · atmosfera D",a.fondale,"Master A 3840 × 2160. Quadro fisso 16:9 a scala 1. Fumo D regola la foschia fredda, Corrente D la velocità. Prova 0,5 e 1. Sulle finestre sposta i raggi con Posizione e regola la loro intensità con Scala X. A zero rimane la luce dipinta.");
            if(a.finestraOvest && GUILayout.Button("Seleziona finestra ovest"))Selection.activeGameObject=a.finestraOvest.gameObject;
            if(a.finestraEst && GUILayout.Button("Seleziona finestra est"))Selection.activeGameObject=a.finestraEst.gameObject;
            Help("2  Quinte",a.primoPiano,"Quinte A+D usa rosso per il primo piano, verde per panca e sgabelli davanti alla cameriera, blu per il fondo del brindisi. Controlla il tavolo a sinistra a 2 s, la cameriera durante la svolta a 4 s e il cappello al banco a 10 s.");
            Help("3  Mercante 03",a.partenza,"Scala X 1 mantiene il 135% indoor. Per confrontare il 115% usa 0,851852. Per il 100% usa 0,740741. La statura e l’ombra seguono la profondità.");
            Help("4  Percorso",a.versoOstessa?a.bancoOstessa:a.arrivo,"Verso Ostessa attivo porta al banco. Sul punto del banco, regola posizione, Scala X relativa (0,745) e rotazione Y di arrivo (−12° oltre al saluto). Tienilo sopra e a destra della partenza. Prova Raggio Svolta 180 sulla radice. Disattiva Verso Ostessa per la traversata. R ripete, Spazio ferma.");
            Help("5  Avventori",a.boccale,"Ampiezza 0,48 e ritmo 1,38 sulla radice. I 30 controlli indicano il centro del gesto. Il boccale usa un arco breve separato.");
            Help("6  Cameriera",a.servizio,"Percorso indipendente fino a Tavolo. Prova X meno 0,10 sul punto finale e verifica il vassoio vicino ai dadi.");
            Help("7  Focolare",a.fuoco,"Intensità 1 sulla radice. Riduci a 0,7 per confrontare la luce presso la pentola.");
            Help("8  HUD e prova",a.hud,"HUD Miniatura in sovraimpressione. I bordi nascosti dalle barre sono ricostruiti. Salva, genera Runtime due volte e usa Prova Runtime. In Play avvia Registra MP4 con FFmpeg disponibile.");
        }
    }
}
#endif
