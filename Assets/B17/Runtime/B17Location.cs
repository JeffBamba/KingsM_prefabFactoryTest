using System;
using UnityEngine;

namespace Kings.B17
{
    [Flags]
    public enum B17Cast
    {
        None=0, Merchant=1, Tessa=2, Guest1=4, Guest2=8, Guest3=16, Guest4=32,
        Minstrel=64, Cat=128, Waitress=256, All=511
    }

    [ExecuteAlways, DisallowMultipleComponent]
    public sealed class B17Location : MonoBehaviour
    {
        public enum PreviewPose { Idle, Seated, Letter, ToTable, ToCounter }

        [Header("B17 · Proiezione e movimenti")]
        [SerializeField] internal Transform architecture=null;
        [SerializeField] internal Texture2D room=null, atlas=null;
        [SerializeField] internal TextAsset geometry=null, animationData=null;
        [SerializeField] internal Shader projector=null, layers=null;
        [SerializeField, HideInInspector] internal Transform[] anchors=null;

        [Header("Ambiente")]
        public B17Cast Cast=B17Cast.All;
        public bool Parallax=true, Smoke=true, Lights=true;
        [Range(0,1.5f)] public float Brightness=1;
        [Header("Anteprima in modifica")]
        public PreviewPose Preview;
        [Range(0,10)] public float PreviewTime=5.3f;
        [Range(-6.15f,6.15f)] public float PreviewCm;

        public B17Playback Playback { get; } = new B17Playback();
        public bool Ready => stage!=null && !failed;
        public float EyeCentimetres => eyeX*100;
        public const float Aspect=16f/9f;
        public static float VerticalFov => 2*Mathf.Atan(1080f/B17Stage.Focal)*Mathf.Rad2Deg;
        public Vector3 EyePosition => transform.TransformPoint(new Vector3(eyeX,B17Stage.EyeHeight,0));

        B17Stage stage;
        bool failed;
        float look,eyeX;

        // The caller supplies normalized horizontal input. The prefab never polls a device.
        public void SetLook(float horizontal) => look=Mathf.Clamp(horizontal,-1,1);
        public void CenterView() { look=eyeX=0; }

        // For a dedicated host camera. The caller owns its lifecycle, viewport and culling mask.
        public void PoseCamera(Camera target)
        {
            if (!target) throw new ArgumentNullException(nameof(target));
            target.transform.SetPositionAndRotation(EyePosition,transform.rotation);
        }

        public static Rect Viewport(int width,int height)
        {
            float ratio=Mathf.Max(1,width)/(Mathf.Max(1,height)*Aspect);
            return ratio>1 ? new Rect((1-1/ratio)*.5f,0,1/ratio,1) : new Rect(0,(1-ratio)*.5f,1,ratio);
        }

        void OnEnable()
        {
            failed=false;
            Playback.Reset();
            CenterView();
        }

        void LateUpdate()
        {
            if (failed || !gameObject.scene.IsValid()) return;
            try
            {
                if (stage==null)
                {
                    stage=new B17Stage();
                    stage.Build(this);
                }
                if (Application.IsPlaying(gameObject))
                {
                    float dt=Time.unscaledDeltaTime;
                    Playback.Advance(dt);
                    // A cue handler is allowed to close or unload the location.
                    if (stage==null || !isActiveAndEnabled) return;
                    if (!Parallax) CenterView();
                    else if (!Playback.Paused)
                    {
                        float target=.045f*look+.0165f*Mathf.Sin(Playback.IdleTime*Mathf.PI/5);
                        eyeX=Mathf.Clamp(Mathf.Lerp(eyeX,target,1-Mathf.Exp(-5*dt)),-.0615f,.0615f);
                    }
                    stage.Present(Playback.IdleTime,Playback.CounterTime,Playback.PlayingLetter,
                        Playback.Walk,eyeX,Lights?Brightness:0,Smoke,Cast);
                }
                else
                {
                    bool exchange=Preview==PreviewPose.Letter;
                    float fraction=Mathf.Clamp01(PreviewTime/B17Playback.SeatSeconds);
                    float position=Preview==PreviewPose.Seated ? 1 : Preview==PreviewPose.ToTable ?
                        fraction : Preview==PreviewPose.ToCounter ? 1-fraction : 0;
                    var walk=B17Walk.Sample(position,Preview==PreviewPose.ToCounter ? 1 : 0);
                    eyeX=Parallax ? PreviewCm*.01f : 0;
                    stage.Present(PreviewTime,exchange?PreviewTime:B17Playback.RestTime(PreviewTime),exchange,
                        walk,eyeX,Lights?Brightness:0,Smoke,Cast);
                }
            }
            catch (Exception ex)
            {
                failed=true;
                stage?.Dispose();
                stage=null;
                Debug.LogException(ex,this);
            }
        }

        void OnDisable()
        {
            stage?.Dispose();
            stage=null;
            Playback.Reset();
            CenterView();
        }
    }
}
