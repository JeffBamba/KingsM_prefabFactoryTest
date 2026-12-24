using UnityEngine;
using UnityEngine.InputSystem;
using Sheet = Kings.B17.TavernSession.Sheet;

namespace Kings.B17
{
    // Test_field adapter. This is the only owner of the input devices and fake session.
    // Update delivers commands before B17Location samples the rig. The host poses its camera last.
    [ExecuteAlways, DefaultExecutionOrder(100), DisallowMultipleComponent]
    public sealed class B17Director : MonoBehaviour
    {
        public B17Location location;
        public Camera eye;
        public Texture2D master, hudMask;
        public Shader hudShader;

        public bool Paused { get; private set; }
        public bool ShowHud { get; private set; } = true;
        public bool ShowMaster { get; private set; }
        public TavernSession Session { get; private set; }

        // Keep the floor and boot contacts visible. The same guard protects keyboard replies.
        public bool DialogueVisible => Session.InDialogue && !location.Playback.InTransit &&
            Session.Seated==location.Playback.IsSeated;

        B17Hud hud;
        int previousWidth, previousHeight;

        void OnEnable()
        {
            previousWidth=previousHeight=-1;
            if (!Application.IsPlaying(gameObject)) return;
            if (!location || !eye || !master || !hudMask || !hudShader ||
                master.width!=3840 || master.height!=2160 || hudMask.width!=3840 || hudMask.height!=2160)
            {
                Debug.LogError("Test_field · controlla prefab, camera, Master 4K e maschera HUD.",this);
                enabled=false;
                return;
            }
            StartSession();
        }

        void StartSession()
        {
            if (Session!=null) Session.PoseRequested-=RequestPose;
            Session=new TavernSession();
            Session.Stand();
            Session.PoseRequested+=RequestPose;
            Paused=ShowMaster=false;
            ShowHud=true;
        }

        void RequestPose(bool seated)
        {
            if (seated) location.Playback.Sit();
            else location.Playback.Stand();
        }

        void Update()
        {
            if (!Application.IsPlaying(gameObject) || !location || !eye) return;
            if (Session==null) StartSession();
            if (hud==null) hud=new B17Hud(this);
            if (previousWidth!=Screen.width || previousHeight!=Screen.height) hud.Resize();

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
                if (!ShowMaster) Keys(k);
            }

            var mouse=Mouse.current;
            Vector2 point=mouse==null ? new Vector2(Screen.width*.5f,Screen.height*.5f) : mouse.position.ReadValue();
            bool click=mouse!=null && mouse.leftButton.wasPressedThisFrame;
            var touch=Touchscreen.current;
            if (touch!=null && touch.primaryTouch.press.isPressed)
            {
                point=touch.primaryTouch.position.ReadValue();
                click |= touch.primaryTouch.press.wasPressedThisFrame;
            }
            Vector2 local=hud.ToLayout(point);
            hud.Tick(local,click);
            location.SetLook(local.x/670-1);
            location.Playback.Paused=Paused || ShowMaster || Session.Panel!=Sheet.None;
        }

        void LateUpdate()
        {
            if (!location || !eye || !location.isActiveAndEnabled) return;
            if (previousWidth!=Screen.width || previousHeight!=Screen.height)
            {
                previousWidth=Screen.width; previousHeight=Screen.height;
                eye.rect=B17Location.Viewport(previousWidth,previousHeight);
                eye.aspect=B17Location.Aspect;
                eye.fieldOfView=B17Location.VerticalFov;
            }
            location.PoseCamera(eye);
        }

        void Keys(Keyboard k)
        {
            if (k.rKey.wasPressedThisFrame) { ResetDemo(); return; }
            if (k.iKey.wasPressedThisFrame)
            {
                Session.Stand();
                ShowHud=Paused=false;
                return;
            }
            if (k.gKey.wasPressedThisFrame) { InspectLetter(); return; }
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
            if (k.pKey.wasPressedThisFrame) { location.Parallax=!location.Parallax; location.CenterView(); }
            if (k.lKey.wasPressedThisFrame) location.Lights=!location.Lights;
            if (k.fKey.wasPressedThisFrame) location.Smoke=!location.Smoke;
            if (Session.Panel!=Sheet.None) return;
            if (k.tKey.wasPressedThisFrame && !location.Playback.LetterPending)
            {
                Session.Stand();
                location.Playback.TryPlayLetter();
                Paused=false;
            }
            if (k.eKey.wasPressedThisFrame) Session.Talk(0);
            if (k.digit3Key.wasPressedThisFrame) Session.Stand();
            if (!ShowHud) return;
            if (k.digit1Key.wasPressedThisFrame) Reply(0);
            if (k.digit2Key.wasPressedThisFrame) Reply(1);
        }

        public void Reply(int option)
        {
            if (!DialogueVisible || !Session.Choose(option)) return;
            location.Playback.TryPlayLetter();
            Paused=false;
        }

        public void InspectLetter()
        {
            Session.Stand();
            location.Playback.PreviewLetter(B17Playback.ContactSeconds);
            location.CenterView();
            Paused=true; ShowMaster=ShowHud=false;
        }

        public void ResetDemo()
        {
            StartSession();
            location.Playback.Reset();
            location.CenterView();
            location.Parallax=location.Lights=location.Smoke=true;
            location.Cast=B17Cast.All;
        }

        void OnDisable()
        {
            if (Session!=null) Session.PoseRequested-=RequestPose;
            hud?.Dispose(); hud=null;
            if (location && Application.IsPlaying(gameObject))
            {
                location.Playback.Paused=false;
                location.SetLook(0);
            }
            if (eye && !Application.isPlaying)
            {
                eye.rect=new Rect(0,0,1,1);
                eye.ResetAspect();
            }
        }
    }
}
