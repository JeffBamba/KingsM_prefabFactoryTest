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
        // The FHD export puts the foreground on its own sheet. The original
        // 4K authoring atlas already contains that layer.
        [SerializeField] internal Texture2D foreground=null;
        [SerializeField] internal TextAsset geometry=null, animationData=null;
        [SerializeField] internal Shader projector=null, layers=null;
        [SerializeField, HideInInspector] internal Transform[] anchors=null;

        [Header("Ambiente")]
        public B17Cast Cast=B17Cast.All;
        public bool Smoke=true, Lights=true;
        [HideInInspector] public bool Parallax;
        [Range(0,1.5f)] public float Brightness=1;
        [Header("Anteprima in modifica")]
        public PreviewPose Preview;
        [Range(0,10)] public float PreviewTime=5.3f;

        public B17Playback Playback { get; } = new B17Playback();
        // Batching is independent of the 1.464 comparison. Both profiles share Playback.
        public bool Optimized { get; set; } = true;
        public bool UsingBatches => stage!=null && stage.Packed;
        public uint VisualRevision { get; private set; }
        public bool Ready => stage!=null && !failed;
        public float EyeCentimetres => eyeX*100;
        public const float Aspect=16f/9f;
        public static float VerticalFov => 2*Mathf.Atan(1080f/B17Stage.Focal)*Mathf.Rad2Deg;
        public Vector3 EyePosition => transform.TransformPoint(new Vector3(eyeX,B17Stage.EyeHeight,0));

        B17Stage stage;
        bool failed, requestedBatches;
        float commandedEye;
        float eyeX => Parallax ? commandedEye : 0f;

        // Only a future host can opt into movement. There is no procedural sway,
        // device polling or automatic camera motion in the prefab.
        public void SetLook(float horizontal) => commandedEye=Parallax ? .0615f*Mathf.Clamp(horizontal,-1,1) : 0;
        public void CenterView() => commandedEye=0;
#if UNITY_EDITOR || DEVELOPMENT_BUILD
        public B17Profile Profile { get; set; }
        public B17Profile ActiveProfile => stage==null ? B17Profile.Candidate : stage.Profile;
        public bool UsingFixedProjection => stage!=null && stage.FixedProjection;
        public float? TrialIdle { get; set; }
        public bool HoldFrame { get; set; }
        public bool MeasurePresentation { get; set; }
        public double LastPresentationMs { get; private set; }
#endif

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

        // Batched layers share the prefab's local coordinates. Preserve authoring
        // overrides with individual renderers if a group has been transformed.
        bool SharedSpace()
        {
            if (anchors==null) return false;
            foreach (Transform anchor in anchors)
            {
                if (!anchor) return false;
                for (Transform t=anchor; t!=transform; t=t.parent)
                {
                    if (!t || !t.gameObject.activeSelf || t.gameObject.layer!=gameObject.layer ||
                        !t.localPosition.Equals(Vector3.zero) || !t.localScale.Equals(Vector3.one) ||
                        !t.localRotation.Equals(Quaternion.identity)) return false;
                }
            }
            return true;
        }

        void LateUpdate()
        {
            if (failed || !gameObject.scene.IsValid()) return;
            try
            {
                bool playing=Application.IsPlaying(gameObject);
                bool pack=playing && Optimized;
                var profile=B17Profile.Candidate;
#if UNITY_EDITOR || DEVELOPMENT_BUILD
                if (playing) profile=Profile;
#endif
                if (stage==null || requestedBatches!=pack || stage.Profile!=profile || stage.MovingCamera!=Parallax)
                {
                    stage?.Dispose();
                    stage=new B17Stage();
                    requestedBatches=pack;
                    stage.Build(this,pack && SharedSpace(),profile,Parallax);
                }
                if (playing)
                {
                    float dt=Time.unscaledDeltaTime;
#if UNITY_EDITOR || DEVELOPMENT_BUILD
                    if (HoldFrame) dt=0;
#endif
                    Playback.Advance(dt);
                    // A cue handler is allowed to close or unload the location.
                    if (stage==null || !isActiveAndEnabled) return;
#if UNITY_EDITOR || DEVELOPMENT_BUILD
                    if (TrialIdle.HasValue) Playback.SeekIdle(TrialIdle.Value);
                    long before=MeasurePresentation ? System.Diagnostics.Stopwatch.GetTimestamp() : 0;
#endif
                    if (stage.Present(Playback,eyeX,Lights?Brightness:0,Smoke,Cast))
                        VisualRevision++;
#if UNITY_EDITOR || DEVELOPMENT_BUILD
                    if (MeasurePresentation)
                        LastPresentationMs=(System.Diagnostics.Stopwatch.GetTimestamp()-before) *
                            (1000.0/System.Diagnostics.Stopwatch.Frequency);
#endif
                }
                else
                {
                    bool exchange=Preview==PreviewPose.Letter;
                    float fraction=Mathf.Clamp01(PreviewTime/B17Playback.SeatSeconds);
                    float position=Preview==PreviewPose.Seated ? 1 : Preview==PreviewPose.ToTable ?
                        fraction : Preview==PreviewPose.ToCounter ? 1-fraction : 0;
                    var walk=B17Walk.Sample(position,Preview==PreviewPose.ToCounter ? 1 : 0);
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
#if UNITY_EDITOR || DEVELOPMENT_BUILD
            Profile=B17Profile.Candidate;
            HoldFrame=MeasurePresentation=false;
            TrialIdle=null;
#endif
            stage?.Dispose();
            stage=null;
            Playback.Reset();
            CenterView();
        }
    }
}
