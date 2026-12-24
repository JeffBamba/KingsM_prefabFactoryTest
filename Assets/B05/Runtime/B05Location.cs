using UnityEngine;

namespace Kings.B05
{
    [ExecuteAlways, DisallowMultipleComponent]
    public sealed class B05Location : MonoBehaviour
    {
        public Texture2D left, right, atlas;
        public TextAsset geometry, movement;
        public Shader projector, layers, screen;
        public Transform house, props, crowd, merchant, front, effects;
        public bool Hero = true, Locals = true, Lighting = true;
        public bool Reference;
        [Range(0,2.8f)] public float Preview;

        public B05Playback Playback { get; } = new B05Playback();
        public bool Ready => left && right && atlas && geometry && movement && projector && layers &&
            screen && house && props && crowd && merchant && front && effects;
        public bool FixedProjection { get; private set; }
        B05Stage stage;
        bool attempted, previewing, started;

        void OnEnable()
        {
            attempted=false;
            if (Application.IsPlaying(gameObject) && (!started || previewing))
            {
                Playback.StartArrival();
                started=true;
            }
            previewing=false;
        }
        void LateUpdate()
        {
            if (!Ready) { if (stage!=null) OnDisable(); return; }
            bool playing=Application.IsPlaying(gameObject);
            bool packed=playing && !Reference && Aligned(house) && Aligned(props) &&
                Aligned(merchant) && Aligned(crowd) && Aligned(front) && Aligned(effects);
            if (playing) Playback.Tick(Time.deltaTime);
            // Preview is independent of the simulation. Play starts from the street.
            if (!playing) { Playback.RestorePreview(Preview); previewing=true; }
            if (packed!=FixedProjection) OnDisable();
            if (stage==null && !attempted)
            {
                attempted=true;FixedProjection=packed;
                stage=new B05Stage(this,packed);
            }
            else stage?.Draw();
        }

        static bool Aligned(Transform group) => group.localPosition==Vector3.zero &&
            group.localRotation==Quaternion.identity && group.localScale==Vector3.one;

        void OnDisable()
        {
            stage?.Dispose();stage=null;attempted=false;
        }
    }
}
