using Kings.Factory.Actors;
using Kings.B05;
using Kings.B17;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Kings.Factory.FreeWalk
{
    // One host, two linked prefab instances. No other input scripts run in this scene.
    [DefaultExecutionOrder(-100),DisallowMultipleComponent]
    public sealed class WalkDirector : MonoBehaviour
    {
        public Camera eye;
        public B05Location street;
        public B17Location room;
        public Texture2D directions;
        public bool revised;
        public Shader actorShader;
        public Shader tripoShader;
        public Texture2D tripoColor,tripoNormal;
        TripoPlayer tripo;
        bool compare;
        public bool TripoReady => tripo!=null;
        public bool UsingTripo => tripo!=null && tripo.Visible;
        public static void CheckTripo(WalkDirector host) => TripoPlayer.Validate(host);
        public Texture2D streetAtlas;
        public TextAsset streetMotion;
        public Texture2D trayAtlas;
        public TextAsset trayMotion;
        LifeClip clip,service;
        FacadeLife life;
        KMLayout outside,insideRoom;
        B17SalaA sala;
        B17SalaA.Visit visit;
        KMPlan exterior,interior;
        B05Stage facade;
        KMDraw design;
        public WalkTrial Trial => trial;
        public TourRoute Route { get; } = new TourRoute();
#if UNITY_EDITOR
        // Explicit Play probe only. No hooks or validation at Editor startup.
        public bool Probing { get; private set; }
        public void SetProbe(bool active)
        {
            Probing=active;
            if(active) {street.Playback.ResetAmbient();ResetTrial();hud=false;helpUntil=0;}
            else ResetTrial();
        }
#endif
        Performance scene;

        WalkTrial trial;
        A2View view;
        MeshRenderer jamb;
        WalkOverlay overlay;
        int revision;
        bool guide,hud=true,lights=true;
        float clock,scale,helpUntil;
        Vector2 topLeft,pointer;
        bool InsideGate => pointer.x>=0 && pointer.x<1280 && pointer.y>=0 && pointer.y<720;
        public bool Ready => view!=null;
        public bool Inside => trial!=null && trial.Indoors;

        void OnEnable()
        {
            if (!eye || !room || !street || !street.Ready || !A2View.Valid(directions,revised) || (revised && (!actorShader || !streetAtlas || !streetMotion || !trayAtlas || !trayMotion)))
            {
                Debug.LogError("Controlla la camera, i prefab, lo shader e l’atlante di A2.",this);
                enabled=false;return;
            }
            outside=street.GetComponent<KMLayout>();
            insideRoom=room.GetComponent<KMLayout>();
            sala=room.GetComponent<B17SalaA>();
            if(sala && !insideRoom)throw new System.InvalidOperationException("B17 · manca KMLayout.");
            if(outside || insideRoom)
            {
                if(!insideRoom || !revised || room.enabled || (outside ? street.enabled : !sala))
                    throw new System.InvalidOperationException("Usa le due location della stessa prova, con la regia singola.");
                exterior=outside ? outside.Read() : null;
                interior=insideRoom.Read();
                if(outside){streetMotion=outside.vita;streetAtlas=outside.atlanteVita;}
                trayMotion=insideRoom.vita;trayAtlas=insideRoom.atlanteVita;
            }
            if(revised)clip=new LifeClip(streetMotion.bytes,streetAtlas.width,streetAtlas.height);
            if(revised && !sala)service=new LifeClip(trayMotion.bytes,trayAtlas.width,trayAtlas.height);
            if(revised)
            {
                try
                {
                    tripo=new TripoPlayer(this);
                }
                catch(System.Exception ex)
                {
                    // A broken FBX import must be visible to the tester, never a frozen T pose.
                    Debug.LogError("Mercante 03 non disponibile. Confronto 2D attivo. "+ex,this);
                }
            }
            compare=false;guide=false;hud=lights=true;Route.Cancel();
            trial=new WalkTrial(revised,tripo!=null,exterior?.Map(false),interior?.Map(true),
                exterior?.Profile(outside,tripo!=null),interior?.Profile(insideRoom,tripo!=null),scriptedHall:true);
            overlay=new WalkOverlay();
            revision=0;clock=0;helpUntil=8;
            // Keep the original camera and gate. The outdoor rig uses B17 eye coordinates.
            transform.localPosition=Vector3.down*(1050f/870);
            room.enabled=false;
            street.Hero=false;
            street.Playback.RestorePose(false);
            eye.fieldOfView=B17Location.VerticalFov;
            Resize();
        }
        void Resize()
        {
            eye.rect=B17Location.Viewport(Screen.width,Screen.height);
            eye.aspect=16f/9;
            scale=Mathf.Max(.001f,Mathf.Min(Screen.width/1280f,Screen.height/720f));
            topLeft=new Vector2((Screen.width-1280*scale)*.5f,(Screen.height-720*scale)*.5f);
        }
        void Bind()
        {
            visit?.Dispose();visit=null;
            life?.Dispose();life=null;
            view?.Dispose();view=null;
            facade?.Dispose();facade=null;
            design?.Dispose();design=null;
            jamb=null;
            bool inside=trial.Indoors;
            street.gameObject.SetActive(!inside);
            room.gameObject.SetActive(inside);
            street.Hero=false;
            street.Playback.RestorePose(false);
            if(revised)
            {
                street.Locals=false;street.Lighting=false;
                scene=new Performance(inside,clock,tripo!=null);
                var current=inside?insideRoom:outside;
                if(current)
                {
                    directions=current.figure;actorShader=current.figuraShader;
                    design=new KMDraw(current,inside?interior:exterior);
                    var plan=design.plan;
                    if(!inside)facade=new B05Stage(street,true,design);
                    if(inside && sala)visit=sala.Open(interior,plan);
                    else KMPreview.Tables(scene,plan);
                    tripo?.Dress(plan[800],tripoShader,tripoColor,tripoNormal);
                }
                if(!inside)life=new FacadeLife(street,streetAtlas,clip,design?.plan);
            }
            if (inside) room.PoseCamera(eye);
            else eye.transform.SetPositionAndRotation(Vector3.zero,Quaternion.identity);
            view=visit!=null
                ? new A2View(room,false,room.transform,directions,trial.Profile,actorShader,
                    scene:scene,layout:design.plan,counter:visit.Hand)
                : new A2View(room,inside,transform,directions,trial.Profile,actorShader,service,trayAtlas,scene,design?.plan,inside?insideRoom?.sguardi:outside?.sguardi);
            revision=trial.Revision;
        }
        void OnDisable()
        {
            if (jamb) jamb.enabled=false;
            jamb=null;
            visit?.Dispose();visit=null;
            life?.Dispose();life=null;
            view?.Dispose();view=null;
            facade?.Dispose();facade=null;
            design?.Dispose();design=null;
            tripo?.Dispose();tripo=null;
            scene=null;
            if(revised && street && !outside){street.Locals=true;street.Lighting=true;street.Playback.Paused=false;}
            overlay?.Dispose();overlay=null;
            trial=null;Route.Cancel();
        }
        void ResetTrial()
        {
            compare=false;
            guide=false;hud=lights=true;clock=0;helpUntil=8;
            trial.Reset();
        }
        void ToggleGuide()
        {
            guide=!guide;trial.Paused=guide;
        }

        void Click()
        {
            if (!InsideGate) return;
            if (guide || trial.Paused) { guide=trial.Paused=false;return; }
            if (hud && WalkOverlay.Help.Contains(pointer)) {ToggleGuide();return;}
            if(trial.DirectedHall)
            {
                // Screen clicks never move the player in B17. Only real UI choices are accepted.
                var command=WalkOverlay.HallHit(pointer);
                if(command!=HallCommand.None)trial.RequestHall(command);
                return;
            }
            if (trial.Mode==Phase.Panel)
            {
                if (trial.Selected.Id==ActionId.Tessa && WalkOverlay.Choice.Contains(pointer))
                    trial.TakeLetter();
                else if (WalkOverlay.Close.Contains(pointer) || !WalkOverlay.Panel.Contains(pointer))
                    trial.Back();
                return;
            }
            if (trial.Mode==Phase.Seated)
            {
                if (WalkOverlay.Stand.Contains(pointer)) trial.Interact();
                return;
            }
            if (trial.Mode!=Phase.Free) return;
            Place nearest=trial.Nearby;
            if (hud && nearest.Id!=ActionId.None && WalkOverlay.Prompt(nearest).Contains(pointer))
            {
                trial.Interact(nearest.Id);return;
            }
            if (hud)
            {
                foreach (var p in trial.Map.Places)
                {
                    if (!WalkOverlay.Badge(p).Contains(pointer)) continue;
                    trial.Point(p.MarkX,p.MarkY);
                    return;
                }
            }
            trial.Point(pointer.x*3,pointer.y*3);
        }

        void Update()
        {
            if (trial==null) return;
            Resize();
#if UNITY_EDITOR
            if(Probing){Present(1f/60,0,0);return;}
#endif
            var mouse=Mouse.current;
            bool click=mouse!=null && mouse.leftButton.wasPressedThisFrame;
            Vector2 point=mouse==null ? new Vector2(-1,-1) : mouse.position.ReadValue();
            var touch=Touchscreen.current;
            if (touch!=null && touch.primaryTouch.press.isPressed)
            {
                point=touch.primaryTouch.position.ReadValue();
                click=touch.primaryTouch.press.wasPressedThisFrame;
            }
            pointer=(new Vector2(point.x,Screen.height-point.y)-topLeft)/scale;
            var keyboard=Keyboard.current;
            float dx=0,dy=0;
            if (keyboard!=null)
            {
                if (keyboard.rKey.wasPressedThisFrame) {ResetTrial();click=false;}
                else if (keyboard.f1Key.wasPressedThisFrame) {ToggleGuide();click=false;}
                else if (keyboard.f2Key.wasPressedThisFrame && tripo!=null)
                { compare=!compare;click=false; }
                else if (keyboard.f3Key.wasPressedThisFrame && visit!=null)
                { visit.Toggle();click=false; }
                else if (keyboard.escapeKey.wasPressedThisFrame)
                {
                    if (guide) ToggleGuide(); else trial.Back();
                    click=false;
                }
                else if (keyboard.spaceKey.wasPressedThisFrame && !guide)
                { trial.Paused=!trial.Paused;click=false; }
                else if (!trial.Paused)
                {
                    if (keyboard.hKey.wasPressedThisFrame) hud=!hud;
                    if(revised && scene!=null && trial.Mode==Phase.Free && !trial.WalkingTo)
                    {
                        if(keyboard.digit1Key.wasPressedThisFrame)scene.Preview(Performance.Action.Look);
                        if(keyboard.digit2Key.wasPressedThisFrame)scene.Preview(Performance.Action.Ledger);
                        if(keyboard.digit3Key.wasPressedThisFrame)scene.Preview(Performance.Action.Pipe);
                    }
                    if (keyboard.lKey.wasPressedThisFrame) lights=!lights;
                    if (!trial.DirectedHall && (keyboard.eKey.wasPressedThisFrame || keyboard.enterKey.wasPressedThisFrame))
                    {
                        if (trial.Mode==Phase.Panel)
                        {
                            if (!trial.TakeLetter()) trial.Back();
                        }
                        else trial.Interact();
                        click=false;
                    }
                    if(!trial.DirectedHall)
                    {
                        if (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed) dx--;
                        if (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed) dx++;
                        if (keyboard.wKey.isPressed || keyboard.upArrowKey.isPressed) dy--;
                        if (keyboard.sKey.isPressed || keyboard.downArrowKey.isPressed) dy++;
                    }
                }
            }
            if(click || dx!=0 || dy!=0 || (keyboard!=null &&
               (keyboard.rKey.wasPressedThisFrame || keyboard.eKey.wasPressedThisFrame ||
                keyboard.enterKey.wasPressedThisFrame || keyboard.escapeKey.wasPressedThisFrame)))
                Route.Cancel();
            if (click) {Click();dx=dy=0;}
            Route.Tick(trial,Mathf.Min(.08f,Time.unscaledDeltaTime));
            Present(trial.Paused ? 0 : Mathf.Min(.08f,Time.unscaledDeltaTime),dx,dy);
        }
        void Present(float dt,float dx,float dy)
        {
            bool redraw=revision!=trial.Revision || view==null;
            clock+=dt;
            trial.Tick(dt,dx,dy);
            if (redraw || revision!=trial.Revision)
            {
                try { Bind(); }
                catch (System.Exception ex) {Debug.LogException(ex,this);enabled=false;return;}
                redraw=true;
            }
            street.Playback.Paused=trial.Paused;
            if(revised && !trial.Indoors && !trial.Paused)
            {
                // In the linked test we own the horse and notice-board clock.
                street.Playback.Tick(dt*(1.06f+.47f*LightRhythm.Gust(clock)+.18f*Mathf.Sin(clock*.94f)));
                street.Playback.Paused=true;
            }
            street.Lighting=!revised && lights;
            bool changedModel=tripo!=null && tripo.Visible==compare;
            visit?.Draw(clock,lights,hud && !guide,trial.Y);
            if (dt==0 && !redraw && !changedModel) return;
            bool free=(trial.Mode==Phase.Free || (trial.DirectedHall && trial.Mode==Phase.Panel)) && !trial.WalkingTo && !trial.Entering;
            scene?.Step(dt,clock,trial.X,trial.Y,trial.Face,free,
                trial.Mode==Phase.Free || (trial.DirectedHall && trial.Mode!=Phase.Letter));
            facade?.Draw();
            life?.Draw(clock,lights,scene);
            bool seated=trial.Mode==Phase.Sit || trial.Mode==Phase.Seated || trial.Mode==Phase.Rise;
            float size=trial.Scale;
            if (seated) size=1;
            tripo?.Draw(trial,view,scene.MerchantIdle,dt,!compare);
            view.Draw(trial.X,trial.Y,size,trial.Face,dt,clock,
                trial.Mode==Phase.Letter ? trial.Time : -1,trial.Seat,seated,lights,
                revised && trial.Mode==Phase.Panel && trial.Selected.Id==ActionId.Tessa,
                compare ? null : tripo);
        }

        void LateUpdate()
        {
            // B05 normally ties the door frame to its built-in actor. Reuse that
            // same foreground strip for this player on the two upper steps only.
            if (!revised || !Ready || Inside) return;
            bool crossing=trial.Y<trial.Map.Find(ActionId.Door).Y-80 && (trial.Mode==Phase.Climb || trial.Mode==Phase.Descend);
            if (crossing && !jamb)
                foreach (var piece in street.front.GetComponentsInChildren<MeshRenderer>())
                    if (piece.sortingOrder==(design?.Order(6,60)??60)) {jamb=piece;break;}
            if (jamb && jamb.enabled!=crossing) jamb.enabled=crossing;
        }

        void OnGUI()
        {
#if UNITY_EDITOR
            if(Probing)return;
#endif
            if (Event.current.type!=EventType.Repaint || overlay==null || !Ready) return;
            string version=!revised ? null : tripo==null ? "Errore 3D · A2 2D" :
                compare ? "A2 2D   ·   F2" : "Mercante 03 · Walk D   ·   F2";
            overlay.Paint(trial,topLeft,scale,pointer,guide,hud && !Route.Active,clock<helpUntil,clock,version);
        }
    }
}
