using System;
using UnityEngine;
using UnityEngine.Rendering;
using Kings.B17;
using Kings.Factory.Actors;
using Object=UnityEngine.Object;

namespace Kings.Factory.FreeWalk
{
    // Un solo Mercante 03 per il percorso continuo fra facciata e sala.
    internal sealed partial class TripoPlayer : ISceneActor,IDisposable
    {
        const string Resource="B06/Mercante03";
        // B17's opaque floor reaches Z=2.561 near the camera. Reserve a
        // separate depth band for the figure and retain all painted occluders.
        const float Focal=870f*3840/1182,Depth=1.65f,Pitch=TripoMotion.Pitch;
        readonly Transform mount,heading;
        readonly SkinnedMeshRenderer skin;
        readonly Material cloth;
        readonly TripoMotion motion=new TripoMotion();
        readonly Merchant03Rig rig;
        float clock;
        int visit=-1;
        float size;
        public bool Visible => skin && skin.enabled;
        public Vector2 Grip { get; private set; }

        static Transform Child(string name,Transform parent)
        {
            var obj=new GameObject(name){hideFlags=HideFlags.DontSave};
            obj.transform.SetParent(parent,false);
            return obj.transform;
        }

        static GameObject Source(WalkDirector host)
        {
            var model=Resources.Load<GameObject>(Resource);
            if(!model || !host.tripoShader || !host.tripoShader.isSupported || !host.tripoColor)
                throw new InvalidOperationException("Mercante 03 · modello, shader o abito assente.");
            var skins=model.GetComponentsInChildren<SkinnedMeshRenderer>(true);
            if(skins.Length!=1 || !skins[0].sharedMesh || skins[0].bones.Length==0)
                throw new InvalidOperationException("Mercante 03 · mesh o scheletro non valido.");
            return model;
        }

        public static void Validate(WalkDirector host) => Source(host);

        public TripoPlayer(WalkDirector host)
        {
            var asset=Source(host);
            mount=Child("Mercante 03 · Walk D",host.eye.transform);
            try
            {
                var model=Object.Instantiate(asset,mount,false);
                skin=model.GetComponentInChildren<SkinnedMeshRenderer>(true);
                cloth=new Material(host.tripoShader){name="Abito · Mercante 03",mainTexture=host.tripoColor,
                                                    hideFlags=HideFlags.DontSave};
                cloth.SetFloat("_Depth",Depth);
                skin.receiveShadows=false;
                skin.lightProbeUsage=LightProbeUsage.Off;
                skin.reflectionProbeUsage=ReflectionProbeUsage.Off;
                skin.allowOcclusionWhenDynamic=false;
                skin.quality=SkinQuality.Bone4;
                rig=new Merchant03Rig(model,cloth,null,null);
                heading=rig.Heading;
                BindBones(model);
                mount.localRotation=Quaternion.Euler(-Pitch,0,0);
                skin.enabled=false;
            }
            catch {Dispose();throw;}
        }

        LayerEdit look;
        internal void Dress(LayerEdit edit,Shader shader,Texture2D texture,Texture2D normal)
        {
            look=edit;
            cloth.shader=edit?.material ? edit.material.shader:shader;
            if(edit?.material)cloth.CopyPropertiesFromMaterial(edit.material);
            cloth.mainTexture=edit?.texture ? edit.texture:edit?.material ? edit.material.mainTexture:texture;
            cloth.SetTexture("_NormalMap",normal);
            cloth.SetFloat("_Depth",Depth);
        }

        public void Draw(WalkTrial trial,A2View view,Performance.Gesture idle,float dt,bool visible)
        {
            motion.Step(trial,idle,dt);
            if(visit!=trial.Revision){visit=trial.Revision;clock=0;}
            else clock+=dt;
            visible&=look==null || !look.hidden;
            skin.enabled=visible;
            if(!visible)return;
            skin.sortingOrder=trial.Profile.PlayerOrder;
            // Tilt only the 3D figure. Stage position, props and contacts share
            // the same 3840 x 2160 gate and never depend on the screen aspect.
            mount.localPosition=new Vector3((trial.X-1920)*Depth/Focal,(1080-trial.Y)*Depth/Focal,Depth);
            size=trial.Profile.HeightAt(trial.Y)*TripoMotion.UnitScale*WalkLighting.PlayerScale03(trial.Indoors);
            if(look!=null)
            {
                var point=look.Map(trial.X,trial.Y);
                mount.localPosition=new Vector3((point.x-1920)*Depth/Focal,(1080-point.y)*Depth/Focal,Depth);
                size*=Mathf.Sqrt(look.xy*look.xy+look.yy*look.yy);
            }
            mount.localScale=Vector3.one*(size*Depth/Focal);
            heading.localRotation=Quaternion.Euler(0,motion.Yaw,0);
            Restore();
            rig.Sample(motion.Cycle*TripoMotion.StepsPerCycle,TripoMotion.StepRatio,
                       motion.Weight,clock,trial.Mode==Phase.Climb || trial.Mode==Phase.Descend);
            Pose(trial,view,idle);
        }

        public void Dispose()
        {
            if(mount){mount.gameObject.SetActive(false);Object.Destroy(mount.gameObject);}
            if(cloth)Object.Destroy(cloth);
        }
    }
}
