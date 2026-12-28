using UnityEngine;
using UnityEngine.InputSystem;

namespace Kings.Factory.FreeWalk
{
    [DefaultExecutionOrder(-200),DisallowMultipleComponent]
    public sealed class FactoryTour : MonoBehaviour
    {
        public WalkDirector walk;
        public B06View gates;
        [Tooltip("B06, dialogo con l'esploratore, facciata, ingresso e arrivo al banco.")]
        public bool automatic=true;
        public bool AtGates => gates && gates.gameObject.activeSelf;
        public bool Guided => clip!=null;
        C4Stage clip;
        bool playThrough,departing;
        float wait,fade,hint;
        const float Dissolve=.36f;
        GUIStyle caption;

        void OnEnable()
        {
            gates.FineDialogo+=LeaveGates;
            Begin(automatic);
        }

        void OnDisable()
        {
            if(gates)gates.FineDialogo-=LeaveGates;
            if(walk && walk.eye && walk.street && walk.room && gates)Clear();
        }

        void Clear()
        {
            if(clip){clip.gameObject.SetActive(false);Destroy(clip.gameObject);clip=null;}
            walk.enabled=false;
            walk.street.gameObject.SetActive(false);
            walk.room.gameObject.SetActive(false);
            gates.gameObject.SetActive(false);
            var camera=walk.eye;
            camera.enabled=true;
            camera.transform.SetPositionAndRotation(Vector3.zero,Quaternion.identity);
            camera.rect=Kings.B17.B17Location.Viewport(Screen.width,Screen.height);
            camera.aspect=16f/9;
            departing=false;
            playThrough=false;
            wait=fade=hint=0;
        }

        void Begin(bool through)
        {
            Clear();
            playThrough=through;
            hint=5;
            gates.gameObject.SetActive(true);
        }

        void LeaveGates()
        {
            if(AtGates && playThrough)departing=true;
        }

        void Street(bool through,bool inside=false)
        {
            Clear();
            walk.enabled=true;
            if(!walk.enabled || walk.Trial==null)return;
            if(inside)walk.Trial.EnterHall();
            if(through){walk.Route.Start();fade=1;}
        }

        void GuidedTake()
        {
            var template=walk.room.GetComponentInChildren<C4Stage>(true);
            if(!template){Debug.LogError("B17 · manca la prova guidata.");return;}
            Clear();
            walk.eye.enabled=false;
            clip=Instantiate(template);
            clip.gameObject.SetActive(true);
        }

        void Update()
        {
#if UNITY_EDITOR
            if(walk.Probing){walk.Route.Cancel();fade=0;return;}
#endif
            if(clip && clip.Recording)return;
            var k=Keyboard.current;
            if(k!=null)
            {
                if(k.f6Key.wasPressedThisFrame){Begin(false);return;}
                if(k.f7Key.wasPressedThisFrame){Street(false);return;}
                if(k.f8Key.wasPressedThisFrame){Street(false,true);return;}
                if(k.f9Key.wasPressedThisFrame){GuidedTake();return;}
                if(k.f10Key.wasPressedThisFrame){Begin(true);return;}
            }
            float dt=Mathf.Min(.08f,Time.unscaledDeltaTime);
            if(AtGates)
            {
                if(gates.Paused)return;
                hint=Mathf.Max(0,hint-dt);
                if(departing)
                {
                    fade=Mathf.Min(1,fade+dt/Dissolve);
                    if(fade>=1)Street(true);
                }
                else if(playThrough && gates.Ready && (wait+=dt)>=.65f)
                    gates.Interagisci();
                return;
            }
            if(!walk.enabled || walk.Trial==null || walk.Trial.Paused)return;
            fade=Mathf.Max(0,fade-dt/Dissolve);
        }

        void OnGUI()
        {
            if(Event.current.type!=EventType.Repaint || Guided)return;
            int depth=GUI.depth;
            GUI.depth=-100;
            if(hint>0 && AtGates)
            {
                if(caption==null)caption=new GUIStyle(GUI.skin.box){alignment=TextAnchor.MiddleCenter};
                caption.fontSize=Mathf.Clamp(Screen.width/105,11,26);
                string title=playThrough ? "Giro automatico" : "Fuori le Mura";
                GUI.Box(new Rect(0,Screen.height*.035f,Screen.width,caption.fontSize*2.35f),
                    title+"    ·    F6 Mura    F7 Facciata    F8 Sala    F9 Ostessa    F10 Giro",caption);
            }
            if(fade>0)
            {
                Color old=GUI.color;
                GUI.color=new Color(0,0,0,fade);
                GUI.DrawTexture(new Rect(0,0,Screen.width,Screen.height),Texture2D.whiteTexture);
                GUI.color=old;
            }
            GUI.depth=depth;
        }
    }
}
