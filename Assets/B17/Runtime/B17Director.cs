using System;
using UnityEngine;
using UnityEngine.InputSystem;
using Sheet = Kings.B17.TavernSession.Sheet;

namespace Kings.B17
{
    [ExecuteAlways, DisallowMultipleComponent]
    public sealed class B17Director : MonoBehaviour
    {
        [Header("B17 · Proiezione")]
        public Camera eye;
        public Transform architecture;
        [NonSerialized] public Texture2D master, room, atlas, hudMask;
        [NonSerialized] public TextAsset geometry, animationData;
        public Shader projector, layers, hudShader;
        [HideInInspector] public Transform[] anchors;

        [Header("Regia · anteprima anche in modalità Modifica")]
        [Range(0,10)] public float previewTime = 5.3f;
        [Range(-6.15f,6.15f)] public float previewCm;
        [Range(0,1.5f)] public float brightness = 1;
        public bool parallax = true, smoke = true, people = true, cat = true;
        public float Seconds { get; private set; }
        public bool Paused { get; private set; }
        public bool ShowHud { get; private set; } = true;
        public bool ShowMaster { get; private set; }
        public TavernSession Session { get; private set; }
        public bool Ready => stage != null && !failed;
        public float EyeCentimetres => eyeX*100;

        B17Stage stage;
        B17Hud hud;
        float eyeX;
        bool failed, lightOn=true;
        int previousWidth, previousHeight;

        void OnEnable()
        {
            failed=warned=false;
            Seconds=0; eyeX=0; Paused=false; ShowHud=true; ShowMaster=false; lightOn=true;
            previousWidth=previousHeight=-1;
            Session = new TavernSession();
        }

        bool warned;
        float retryTime;

        bool Prepare()
        {
            if (warned && Time.realtimeSinceStartup<retryTime) return false;
            const string root="KingsB17/";
            master=Resources.Load<Texture2D>(root+"Art/Master");
            room=Resources.Load<Texture2D>(root+"Art/Sala");
            atlas=Resources.Load<Texture2D>(root+"Art/Atlante0");
            hudMask=Resources.Load<Texture2D>(root+"Art/MascheraHUD");
            geometry=Resources.Load<TextAsset>(root+"Data/Proiezione");
            animationData=Resources.Load<TextAsset>(root+"Data/Movimenti");
            if (!master || !room || !atlas || !hudMask || !geometry || !animationData)
            {
                if (!warned) Debug.LogWarning("B17 · in attesa dei sei asset in Assets/B17/Resources/KingsB17.",this);
                warned=true;
                retryTime=Time.realtimeSinceStartup+1;
                return false;
            }
            stage = new B17Stage();
            stage.Build(this);
            return true;
        }

        void FrameCamera(float x)
        {
            if (previousWidth!=Screen.width || previousHeight!=Screen.height)
            {
                previousWidth=Screen.width; previousHeight=Screen.height;
                float relative = (float)Mathf.Max(1,previousWidth)/Mathf.Max(1,previousHeight)*9f/16f;
                eye.rect = relative>1
                    ? new Rect((1-1/relative)*.5f,0,1/relative,1)
                    : new Rect(0,(1-relative)*.5f,1,relative);
                eye.aspect=16f/9f;
                eye.fieldOfView=2*Mathf.Atan(1080f/B17Stage.Focal)*Mathf.Rad2Deg;
                hud?.Resize();
            }
            eye.transform.position = new Vector3(x,B17Stage.EyeHeight,0);
        }

        void Update()
        {
            if (failed) return;
            try
            {
                if (stage==null && !Prepare()) return;
                bool play = Application.IsPlaying(gameObject);
                if (play)
                {
                    if (hud==null) hud = new B17Hud(this);
                    FrameCamera(eyeX);
                    Controls();
                }
                else eyeX = previewCm*.01f;
                FrameCamera(eyeX);
                stage.Present(play?Seconds:previewTime, eyeX, play && Session.Seated,
                    lightOn?brightness:0, smoke, people, cat);
            }
            catch (Exception ex)
            {
                failed = true;
                Debug.LogException(ex,this);
            }
        }

        void Controls()
        {
            Keyboard k=Keyboard.current;
            if (k!=null)
            {
                if (k.mKey.wasPressedThisFrame) ShowMaster=!ShowMaster;
                if (k.escapeKey.wasPressedThisFrame)
                {
                    if (ShowMaster) ShowMaster=false;
                    else if (!ShowHud) ShowHud=true;
                    else Session.Back();
                }
                if (!ShowMaster)
                {
                    if (k.hKey.wasPressedThisFrame)
                    {
                        ShowHud=!ShowHud;
                        if (!ShowHud) Session.Open(Sheet.None);
                    }
                    if (k.f1Key.wasPressedThisFrame)
                    {
                        ShowHud=true;
                        Session.Open(Session.Panel==Sheet.Help ? Sheet.None : Sheet.Help);
                    }
                    if (k.spaceKey.wasPressedThisFrame) Paused=!Paused;
                    if (k.pKey.wasPressedThisFrame) { parallax=!parallax; eyeX=0; }
                    if (k.lKey.wasPressedThisFrame) lightOn=!lightOn;
                    if (k.fKey.wasPressedThisFrame) smoke=!smoke;
                    if (k.rKey.wasPressedThisFrame) ResetDemo();
                    if (k.gKey.wasPressedThisFrame) InspectLetter();
                    if (ShowHud && Session.Panel==Sheet.None)
                    {
                        if (k.eKey.wasPressedThisFrame) Session.Talk(0);
                        if (k.digit1Key.wasPressedThisFrame) Reply(0);
                        if (k.digit2Key.wasPressedThisFrame) Reply(1);
                        if (k.digit3Key.wasPressedThisFrame) Reply(2);
                    }
                }
            }

            var mouse = Mouse.current;
            Vector2 point = mouse==null ? new Vector2(Screen.width*.5f,Screen.height*.5f) : mouse.position.ReadValue();
            bool click=mouse!=null && mouse.leftButton.wasPressedThisFrame;
            var touch=Touchscreen.current;
            if (touch!=null && touch.primaryTouch.press.isPressed)
            {
                point=touch.primaryTouch.position.ReadValue();
                click |= touch.primaryTouch.press.wasPressedThisFrame;
            }
            Vector2 local=hud.ToLayout(point);
            hud.Tick(local,click);
            if (!Paused && !ShowMaster && Session.Panel==Sheet.None)
            {
                float dt=Mathf.Min(.1f,Time.unscaledDeltaTime);
                Seconds = Mathf.Repeat(Seconds+dt,10);
                float horizontal = Mathf.Clamp(local.x/670-1,-1,1);
                float target = parallax ? horizontal*.045f + .0165f*Mathf.Sin(Seconds*Mathf.PI/5) : 0;
                eyeX = Mathf.Clamp(Mathf.Lerp(eyeX,target,1-Mathf.Exp(-5*dt)),-.0615f,.0615f);
            }
        }

        public void Reply(int option)
        {
            if (Session.Choose(option))
            {
                Seconds=1.48f;
                Paused=false;
                people=true;
            }
        }

        public void InspectLetter()
        {
            Session.Stand();
            Seconds=5.3f;
            Paused=true; ShowMaster=false; ShowHud=false; people=true; eyeX=0;
        }

        public void ResetDemo()
        {
            Session = new TavernSession();
            Paused=false; ShowMaster=false; ShowHud=true;
            parallax=lightOn=smoke=people=cat=true;
            eyeX=Seconds=0;
        }

        void OnDisable()
        {
            hud?.Dispose(); hud=null;
            stage?.Dispose(); stage=null;
            if (!Application.isPlaying && eye)
            {
                eye.transform.position = new Vector3(0,B17Stage.EyeHeight,0);
                eye.rect = new Rect(0,0,1,1);
                eye.ResetAspect();
            }
        }
    }
}
