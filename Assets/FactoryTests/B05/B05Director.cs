using UnityEngine;
using UnityEngine.InputSystem;

namespace Kings.B05.Factory
{
    // All session state, hit testing, comparison and mock UI belong to Test_B05.
    public sealed class B05Director : MonoBehaviour
    {
        public B05Location location;
        public Camera eye;
        public Texture2D masterLeft,masterRight,hudMask;
        public Shader hudShader;

        enum Sheet { None, Paper, Rear, Closed, Threshold, Pozzo, Mura, Map, Help }
        Sheet page;
        bool open=true,hud=true,master,wipe,pause;
        float scale;
        Vector2 origin;
        Material material;
        Mesh mesh;
        GameObject overlay;
        MeshRenderer display;
        GUIStyle heading,body,caption;
        B05Playback Clock => location.Playback;

        void OnEnable()
        {
            if (!location || !location.Ready || !eye || !masterLeft || !masterRight || !hudMask || !hudShader)
            {
                Debug.LogError("B05 · Riferimenti della prova incompleti.",this);enabled=false;return;
            }
            Clock.Reached+=OnCue;
            material=new Material(hudShader){hideFlags=HideFlags.HideAndDontSave,mainTexture=masterLeft};
            material.SetTexture("_East",masterRight);material.SetTexture("_Mask",hudMask);
            overlay=new GameObject("B05 · confronto"){hideFlags=HideFlags.HideAndDontSave};
            overlay.transform.SetParent(eye.transform,false);
            const float half=3f*1182/(2*870), height=half*9/16;
            mesh=new Mesh{name="B05 · HUD di prova",hideFlags=HideFlags.HideAndDontSave};
            mesh.vertices=new[]{new Vector3(-half,height,3),new Vector3(half,height,3),
                new Vector3(half,-height,3),new Vector3(-half,-height,3)};
            mesh.uv=new[]{Vector2.up,Vector2.one,Vector2.right,Vector2.zero};
            mesh.triangles=new[]{0,1,2,0,2,3};
            overlay.AddComponent<MeshFilter>().sharedMesh=mesh;
            display=overlay.AddComponent<MeshRenderer>();display.sharedMaterial=material;
            display.sortingOrder=100;
            display.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
            ResetTrial();
        }
        void OnDisable()
        {
            if (location) Clock.Reached-=OnCue;
            if (overlay) Destroy(overlay);
            if (mesh) Destroy(mesh);
            if (material) Destroy(material);
        }
        void ResetTrial()
        {
            page=Sheet.None;open=hud=true;master=wipe=pause=false;
            location.Lighting=location.Hero=location.Locals=true;
            location.Reference=false;
            Clock.Paused=false;Clock.StartArrival();
        }
        void OnCue(B05Playback.Cue cue)
        {
            switch (cue)
            {
                case B05Playback.Cue.Threshold: page=Sheet.Threshold;break;
                case B05Playback.Cue.Rear: page=Sheet.Rear;break;
                case B05Playback.Cue.Paper: page=Sheet.Paper;break;
            }
        }
        void Back()
        {
            if (master || wipe) { master=wipe=false;return; }
            if (page==Sheet.Threshold) Clock.Return();
            if (page!=Sheet.None) { page=Sheet.None;return; }
            if (Clock.InTransit || Clock.Target!=B05Playback.Cue.Street) Clock.Return();
            else if (!hud) hud=true;
            else page=Sheet.Map;
        }
        void Visit(B05Playback.Cue destination)
        {
            if (destination==B05Playback.Cue.Threshold && !open)
            {
                if (!Clock.InTransit) page=Sheet.Closed;
                return;
            }
            location.Hero=true;
            switch (destination)
            {
                case B05Playback.Cue.Threshold: Clock.Enter();break;
                case B05Playback.Cue.Rear: Clock.GoToRear();break;
                case B05Playback.Cue.Paper: Clock.GoToPaper();break;
            }
            // Reopen the sheet without replaying a walk when already at the sign.
            if (!Clock.InTransit) OnCue(destination);
        }
        void Keys(Keyboard k)
        {
            if (k.rKey.wasPressedThisFrame) { ResetTrial();return; }
            if (k.escapeKey.wasPressedThisFrame) { Back();return; }
            if (k.mKey.wasPressedThisFrame) {master=!master;wipe=false;}
            if (k.vKey.wasPressedThisFrame) {wipe=!wipe;master=false;}
            if (master) return;
            if (k.hKey.wasPressedThisFrame) hud=!hud;
            if (k.lKey.wasPressedThisFrame) location.Lighting=!location.Lighting;
            if (k.pKey.wasPressedThisFrame) location.Reference=!location.Reference;
            if (k.spaceKey.wasPressedThisFrame) pause=!pause;
            if (k.nKey.wasPressedThisFrame) location.Locals=!location.Locals;
            if (k.aKey.wasPressedThisFrame) location.Hero=!location.Hero;
            if (k.bKey.wasPressedThisFrame && (page==Sheet.Rear || page==Sheet.Paper))
            {
                page=Sheet.None;
                Clock.Return();
                return;
            }
            if (page!=Sheet.None)
            {
                if (k.enterKey.wasPressedThisFrame || k.gKey.wasPressedThisFrame && page==Sheet.Paper
                    || k.tKey.wasPressedThisFrame && page==Sheet.Rear
                    || k.f1Key.wasPressedThisFrame && page==Sheet.Help || k.bKey.wasPressedThisFrame) Back();
                return;
            }
            if (k.bKey.wasPressedThisFrame) Clock.Return();
            if (k.eKey.wasPressedThisFrame) Visit(B05Playback.Cue.Threshold);
            else if (k.gKey.wasPressedThisFrame) Visit(B05Playback.Cue.Paper);
            else if (k.tKey.wasPressedThisFrame) Visit(B05Playback.Cue.Rear);
            if (Clock.InTransit) return;
            if (k.cKey.wasPressedThisFrame) open=!open;
            if (k.f1Key.wasPressedThisFrame) page=Sheet.Help;
        }
        void Click(Vector2 p)
        {
            if (wipe) return;
            if (master || page!=Sheet.None) {Back();return;}
            if (p.y>650 && p.x<303 && hud && !Clock.InTransit) {page=Sheet.Map;return;}
            if (new Rect(534,277,141,245).Contains(p) || hud && p.y>545 && p.y<641 && p.x>263 && p.x<519)
            { Visit(B05Playback.Cue.Threshold);return; }
            if (new Rect(823,282,172,236).Contains(p) || hud && p.y>545 && p.y<641 && p.x>=519 && p.x<763)
                Visit(B05Playback.Cue.Paper);
            else if (new Rect(112,349,128,196).Contains(p) || hud && p.y>545 && p.y<641 && p.x>=763 && p.x<1017)
                Visit(B05Playback.Cue.Rear);
            else if (Clock.InTransit) return;
            else if (hud && new Rect(21,548,216,62).Contains(p)) page=Sheet.Pozzo;
            else if (hud && new Rect(1043,548,216,62).Contains(p)) page=Sheet.Mura;
        }

#if UNITY_EDITOR
        // Only the Editor host opens the existing independent room. Build Settings stay intact.
        const string RoomPath="Assets/Scenes/Test_field.unity";
        UnityEngine.SceneManagement.Scene room;
        bool loading,visiting;

        void VisitRoom()
        {
            if (page!=Sheet.Threshold || loading || visiting || master || wipe) return;
            if (UnityEngine.SceneManagement.SceneManager.GetSceneByPath(RoomPath).isLoaded)
            {
                Debug.LogWarning("B17 è già aperta. Avvia la prova dalla sola Test_B05.",this);
                return;
            }
            loading=true;
            try
            {
                var parameters=new UnityEngine.SceneManagement.LoadSceneParameters(
                    UnityEngine.SceneManagement.LoadSceneMode.Additive);
                var operation=UnityEditor.SceneManagement.EditorSceneManager.LoadSceneAsyncInPlayMode(RoomPath,parameters);
                operation.completed+=_=>{
                    if (!this) return;
                    loading=false;
                    room=UnityEngine.SceneManagement.SceneManager.GetSceneByPath(RoomPath);
                    if (!room.isLoaded) return;
                    visiting=true;
                    eye.gameObject.SetActive(false);
                    location.gameObject.SetActive(false);
                };
            }
            catch (System.Exception ex) {loading=false;Debug.LogException(ex,this);}
        }

        void ResumeStreet()
        {
            loading=visiting=false;
            eye.gameObject.SetActive(true);
            location.gameObject.SetActive(true);
            page=Sheet.None;
            Clock.Return();
        }

        bool RoomControls(Keyboard keyboard)
        {
            if (loading) return true;
            bool toggle=keyboard!=null && keyboard.f5Key.wasPressedThisFrame;
            if (!visiting)
            {
                if (toggle) VisitRoom();
                return loading;
            }
            if (!room.isLoaded) {ResumeStreet();return true;}
            if (toggle)
            {
                var unload=UnityEngine.SceneManagement.SceneManager.UnloadSceneAsync(room);
                if (unload!=null)
                {
                    loading=true;
                    unload.completed+=_=>{if(this) ResumeStreet();};
                }
            }
            return true;
        }
#endif

        void Update()
        {
            if (!location || !eye) return;
            scale=Mathf.Max(.001f,Mathf.Min(Screen.width/1280f,Screen.height/720f));
            origin=new Vector2((Screen.width-1280*scale)*.5f,(Screen.height-720*scale)*.5f);
            // Full black clear, centered 16:9 gate even on 32:9 and tall windows.
            eye.aspect=Screen.width/(float)Mathf.Max(1,Screen.height);
            eye.fieldOfView=2*Mathf.Atan(Screen.height/(2*scale*(870f*1280/1182)))*Mathf.Rad2Deg;
            var k=Keyboard.current;
#if UNITY_EDITOR
            if (RoomControls(k)) return;
#endif
            if (k!=null) Keys(k);
            var mouse=Mouse.current;
            bool click=mouse!=null && mouse.leftButton.wasPressedThisFrame;
            Vector2 point=mouse==null ? new Vector2(Screen.width/2f,Screen.height/2f) : mouse.position.ReadValue();
            var touch=Touchscreen.current;
            if (touch!=null && touch.primaryTouch.press.isPressed)
            {
                point=touch.primaryTouch.position.ReadValue();
                click=touch.primaryTouch.press.wasPressedThisFrame;
            }
            point.y=Screen.height-point.y;
            point=(point-origin)/scale;
            if (click && new Rect(0,0,1280,720).Contains(point)) Click(point);
            Clock.Paused=pause || master;
            display.enabled=hud || master || wipe;
            material.SetFloat("_Cut",master ? 2 : wipe ? Mathf.Clamp01(point.x/1280) : -1);
            material.SetFloat("_Hud",hud ? 1 : 0);
        }

        static void Fill(Rect area,Color color)
        {
            var old=GUI.color;GUI.color=color;GUI.DrawTexture(area,Texture2D.whiteTexture);GUI.color=old;
        }
        static readonly Color Gold=new Color(.97f,.78f,.39f);
        static readonly Color Ink=new Color(.035f,.068f,.093f,.97f);
        static GUIStyle Text(int size,Color color)
        {
            var s=new GUIStyle(GUI.skin.label){fontSize=size,alignment=TextAnchor.MiddleCenter,wordWrap=true};
            s.normal.textColor=color;return s;
        }

        void OnGUI()
        {
#if UNITY_EDITOR
            if (visiting || loading) return;
#endif
            if (Event.current.type!=EventType.Repaint || scale<=0 || master || wipe) return;
            if (heading==null) {heading=Text(26,Gold);body=Text(19,Color.white);caption=Text(15,Gold);}
            var old=GUI.matrix;
            GUI.matrix=Matrix4x4.TRS(origin,Quaternion.identity,new Vector3(scale,scale,1));
            if (page!=Sheet.None)
            {
                string title="",message="";
                switch (page)
                {
                    case Sheet.Paper:
                        title="Il Gazzettino · copia di prova";
                        message="Giovedì, terza settimana\n\nLa sera avvolge le mura della Cittadella.\nLa sala della Taverna rimane aperta fino a mezzanotte.";break;
                    case Sheet.Rear:
                        title="Retro della Taverna";message="Sotterfugio · In sviluppo";break;
                    case Sheet.Closed:
                        title="La Taverna è chiusa";message="La sala apre alle 06:00.\nPuoi ancora leggere il Gazzettino sulla bacheca.";break;
                    case Sheet.Threshold:
                        title="Soglia raggiunta · B05";
#if UNITY_EDITOR
                        message="F5   Apri la scena di prova B17.\nPremi di nuovo F5 nella sala per tornare alla facciata.";break;
#else
                        message="Ingresso in B17 simulato.\nTorna alla strada per rivedere la discesa.";break;
#endif
                    case Sheet.Help:
                        title="B05 · Prova della facciata";
                        message="E  Entra     B  Porta     G  Gazzettino     T  Retro     C  Orario\n"+
                            "H  HUD     M  Master     V  Confronto col mouse     L  Luci\n"+
                            "A  Mercante     N  Avventori     P  Profilo di confronto\nSpazio  Pausa     R  Ripristina";break;
                    default:
                        title=page==Sheet.Pozzo ? "Pozzo" : page==Sheet.Mura ? "Fuori le Mura" : "Mappa";
                        message="Uscita simulata dalla Taverna.\nTorna alla facciata per continuare la prova.";break;
                }
                Fill(new Rect(0,0,1280,720),new Color(0,0,0,.32f));
                Fill(new Rect(295,188,690,288),Gold);Fill(new Rect(297,190,686,284),Ink);
                GUI.Label(new Rect(306,215,668,45),title,heading);
                GUI.Label(new Rect(310,261,660,134),message,body);
                GUI.Label(new Rect(310,412,660,34),"Clic · Invio · Esc     /     Torna alla facciata",caption);
            }
            else if (pause || !open || location.Reference)
            {
                Fill(new Rect(452,68,376,32),Ink);
                GUI.Label(new Rect(452,68,376,32),(pause?"Pausa     ":"")+(!open?"Sala chiusa     ":"")+
                    (location.Reference?"Profilo di riferimento":"")+"   F1 · Comandi",caption);
            }
            GUI.matrix=old;
        }
    }
}
