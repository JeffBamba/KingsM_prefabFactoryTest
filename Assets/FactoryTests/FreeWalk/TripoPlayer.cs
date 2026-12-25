using System;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;
using UnityEngine.Rendering;
using Kings.B17;
using Kings.Factory.Actors;
using Object=UnityEngine.Object;

namespace Kings.Factory.FreeWalk
{
    // One instance, one Generic skeleton, even across a door transition.
    // The source FBX stays intact so both original takes can be inspected in Unity.
    internal sealed partial class TripoPlayer : ISceneActor,IDisposable
    {
        const string Resource="KM_Factory_MercanteA2";
        // B17's opaque floor reaches Z=2.561 near the camera. Reserve a
        // separate depth band for the figure and retain all painted occluders.
        const float Focal=870f*3840/1182,Depth=1.65f,Pitch=TripoMotion.Pitch;
        readonly Transform mount,heading,offset,alignment;
        readonly SkinnedMeshRenderer skin;
        readonly Material cloth;
        readonly TripoMotion motion=new TripoMotion();
        readonly AnimationClip wait,walk;
        PlayableGraph graph;
        AnimationMixerPlayable mix;
        AnimationClipPlayable a,b;
        Vector3 travel,origin;
        float size;
        public bool Visible => skin && skin.enabled;
        public Vector2 Grip { get; private set; }

        static Transform Child(string name,Transform parent)
        {
            var obj=new GameObject(name){hideFlags=HideFlags.DontSave};
            obj.transform.SetParent(parent,false);
            return obj.transform;
        }

        static GameObject Source(out AnimationClip idle,out AnimationClip stride)
        {
            idle=stride=null;
            var model=Resources.Load<GameObject>(Resource);
            foreach(var clip in Resources.LoadAll<AnimationClip>(Resource))
            {
                if(clip.name.StartsWith("__preview__",StringComparison.Ordinal))continue;
                if(clip.name.IndexOf("wait",StringComparison.OrdinalIgnoreCase)>=0)idle=clip;
                if(clip.name.IndexOf("walk",StringComparison.OrdinalIgnoreCase)>=0)stride=clip;
            }
            if(!model || !idle || !stride || idle.legacy || stride.legacy || idle.length<=0 || stride.length<=0)
                throw new InvalidOperationException("Mercante A2 · controlla il rig Generic e le clip wait / walk dell’FBX.");
            return model;
        }

        static void Validate(WalkDirector host,GameObject model)
        {
            var mesh=model.GetComponentsInChildren<SkinnedMeshRenderer>(true);
            if(!host.tripoShader || !host.tripoShader.isSupported || !host.tripoColor || !host.tripoNormal ||
                mesh.Length!=1 || !mesh[0].sharedMesh || mesh[0].bones.Length==0)
                throw new InvalidOperationException("Mercante A2 · mesh, ossa, shader o texture mancanti.");
        }

        public static void Validate(WalkDirector host) => Validate(host,Source(out _,out _));

        public TripoPlayer(WalkDirector host)
        {
            var asset=Source(out wait,out walk);
            Validate(host,asset);
            mount=Child("A2 · Tripo",host.eye.transform);
            try
            {
                // Rig coordinates after alignment: Y up, Z forward, height ~1.
                mount.localRotation=Quaternion.Euler(-Pitch,0,0);
                heading=Child("Direzione",mount);
                offset=Child("Passo sul posto",heading);
                alignment=Child("Assi FBX",offset);
                var model=Object.Instantiate(asset,alignment,false);
                skin=model.GetComponentInChildren<SkinnedMeshRenderer>(true);
                cloth=new Material(host.tripoShader){name="A2 · Tripo",mainTexture=host.tripoColor,
                                                    hideFlags=HideFlags.DontSave};
                cloth.SetTexture("_NormalMap",host.tripoNormal);
                cloth.SetFloat("_Depth",Depth);
                skin.sharedMaterial=cloth;
                skin.shadowCastingMode=ShadowCastingMode.Off;
                skin.receiveShadows=false;
                skin.lightProbeUsage=LightProbeUsage.Off;
                skin.reflectionProbeUsage=ReflectionProbeUsage.Off;
                skin.allowOcclusionWhenDynamic=false;
                skin.updateWhenOffscreen=true;
                skin.quality=SkinQuality.Bone4;
                BindBones(model);
                var animator=model.GetComponent<Animator>();
                if(!animator)animator=model.AddComponent<Animator>();
                animator.applyRootMotion=false;
                animator.cullingMode=AnimatorCullingMode.AlwaysAnimate;
                graph=PlayableGraph.Create("A2 · Tripo");
                graph.SetTimeUpdateMode(DirectorUpdateMode.Manual);
                mix=AnimationMixerPlayable.Create(graph,2);
                a=AnimationClipPlayable.Create(graph,wait);
                b=AnimationClipPlayable.Create(graph,walk);
                graph.Connect(a,0,mix,0);
                graph.Connect(b,0,mix,1);
                var output=AnimationPlayableOutput.Create(graph,"Mercante",animator);
                output.SetSourcePlayable(mix);
                graph.Play();
                // Measure the actual imported root excursion, including axis and
                // unit conversion. If Unity has already removed it the delta is zero.
                Sample(0,0,1);
                var start=Local(hips);
                var first=Local(right.ankle);
                Sample(0,.125f,1);
                float swing=(Local(right.ankle)-Local(hips)-first+start).magnitude;
                if(swing<.04f)throw new InvalidOperationException("A2 · l’FBX non muove le gambe. Controlla l’import delle clip.");
                Sample(0,.99999f,1);
                travel=Local(hips)-start;
                travel.y=0;
                if(travel.magnitude<.01f)travel=Vector3.zero;
                Sample(0,0,0);
                origin=new Vector3(start.x,-.005f,start.z);
            }
            catch {Dispose();throw;}
        }

        void Sample(float clock,float cycle,float amount)
        {
            a.SetTime(clock%wait.length);
            b.SetTime(cycle*walk.length);
            mix.SetInputWeight(0,1-amount);
            mix.SetInputWeight(1,amount);
            graph.Evaluate(0);
        }

        public void Draw(WalkTrial trial,A2View view,Performance.Gesture idle,float dt,float clock,bool visible)
        {
            motion.Step(trial,idle,dt);
            skin.enabled=visible;
            if(!visible)return;
            skin.sortingOrder=trial.Profile.PlayerOrder;
            // Tilt only the 3D figure. Stage position, props and contacts share
            // the same 3840 x 2160 gate and never depend on the screen aspect.
            mount.localPosition=new Vector3((trial.X-1920)*Depth/Focal,(1080-trial.Y)*Depth/Focal,Depth);
            size=trial.Profile.HeightAt(trial.Y)*TripoMotion.UnitScale;
            mount.localScale=Vector3.one*(size*Depth/Focal);
            heading.localRotation=Quaternion.Euler(0,motion.Yaw,0);
            Restore();
            Sample(clock,motion.Cycle,motion.Weight);
            offset.localPosition=-origin-travel*(motion.Cycle*motion.Weight);
            Pose(trial,view,idle);
        }

        public void Dispose()
        {
            if(graph.IsValid())graph.Destroy();
            if(mount){mount.gameObject.SetActive(false);Object.Destroy(mount.gameObject);}
            if(cloth)Object.Destroy(cloth);
        }
    }
}
