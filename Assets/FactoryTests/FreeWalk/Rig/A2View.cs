using System;
using Kings.Factory.Actors;
using UnityEngine;
using UnityEngine.Rendering;

namespace Kings.B17
{
    // This extension only exists in Factory. The room still owns its authored
    // animation, foreground, props, lamps, customers, waitress and camera.
    internal sealed partial class B17Stage
    {
        internal MeshRenderer BuildPlayer(B17Location donor,Transform root,bool inside,
                                         Texture2D texture,out Mesh mesh,ActorProfile profile,Shader shader)
        {
            if (inside)
            {
                Build(donor,true);
                // The native alpha batch ends with the foreground table. Lift its
                // exact strip out once, so it occludes the new material as well.
                Part table=parts[Tables];
                int count=0;
                foreach(int i in table.indices) count=Math.Max(count,i+1);
                var positions=new Vector3[count];
                var coords=new Vector2[count];
                var colors=new Color32[count];
                Array.Copy(table.batch.vertices,table.firstVertex,positions,0,count);
                Array.Copy(table.batch.uv,table.firstVertex,coords,0,count);
                Array.Copy(table.batch.colors,table.firstVertex,colors,0,count);
                var front=BuildMesh("Tavolo e sedie",root,table.material,table.order).mesh;
                front.vertices=positions;
                front.uv=coords;
                front.colors32=colors;
                front.triangles=table.indices;
                front.RecalculateBounds();
                table.Show(false);
            }
            if (inside && profile!=null)
            {
                // Remove the native waitress quad from its shared alpha run. Keep its
                // original animation, atlas, shadow track and transform in Present.
                var old=parts[Waitress];
                old.Show(false);
                var card=BuildMesh("Cameriera · profondità",root,old.material,profile.PlayerOrder+1);
                card.mesh.MarkDynamic();
                card.mesh.vertices=new Vector3[4];
                card.mesh.triangles=Triangles;
                parts[Waitress]=card;
            }
            var material=Own(new Material(profile!=null ? shader : donor.layers)
                             {mainTexture=texture,name="A2 · otto viste"});
            if(profile==null)material.SetInt("_Destination",(int)BlendMode.OneMinusSrcAlpha);
            var actor=BuildMesh("A2 · otto viste",root,material,profile?.PlayerOrder ?? (inside ? TableOrder-1 : 45));
            mesh=actor.mesh;
            mesh.MarkDynamic();
            return actor.renderer;
        }

        internal ActorShadow BuildShadow(Transform root,Shader shader,ActorProfile profile,bool inside)
        {
            var ink=Own(new Material(shader){name="A2 · ombra sul pavimento"});
            // In B17 the native exchange is still drawn in the alpha batch beginning
            // with the far arm and track 59. Keep its shadow underneath this batch as well.
            var floor=BuildMesh("A2 · ombra",root,ink,inside ? 114 : profile.PlayerOrder-2);
            return new ActorShadow(floor.mesh,ink,Focal,EyeHeight,1080);
        }

        internal void SortServer(ActorProfile profile,float playerY,float clock)
        {
            var contact=motion.At(WaitressShadow,clock);
            var server=parts[Waitress].renderer;
            float y=contact.origin.y+contact.down.y*.5f;
            if(layout?[Waitress]!=null)y=ServiceFoot(ServiceClock(clock)).y;
            server.sortingOrder=profile.OtherOrder(playerY,y,
                                                   server.sortingOrder);
        }

        internal Vector2 Receiver(float seconds)
        {
            var palm=motion.At(LastArm,seconds);
            Vector2 target=palm.origin+(palm.across+palm.down)*.5f;
            return layout?.Point(LastArm,target.x,target.y) ?? target;
        }

        internal void CastAction(ActorShadow floor,B17Walk pose)
        {
            void CastPart(Part p,int count=4) =>
                floor.Cast(p.batch.vertices,p.batch.uv,p.firstVertex,count,p.indices);
            if(pose.Active)
            {
                // The native seat rig already has two animated boot contacts.
                CastPart(legs,joints.Length);
                foreach(var arm in farArm)CastPart(arm);
            }
            else
            {
                floor.Contact(2590,1498,112,22,.35f,6.27f);
                floor.Contact(2547,1489,53,12,.73f,6.27f);
                floor.Contact(2619,1499,53,12,.73f,6.27f);
            }
            CastPart(parts[ActorBody]);
            CastPart(parts[ActorHead]);
            for(int i=FirstArm;i<=LastArm;i++)CastPart(parts[i]);
        }
    }

    // The test can supply a skinned character. The room still owns its animation
    // tracks and ink pass, and never needs to know which FBX is playing.
    public interface ISceneActor
    {
        Vector2 Grip { get; }
        void Project(ActorShadow shadow,ActorProfile.Sample light);
    }

    public sealed class A2View : IDisposable
    {
        readonly A2Stride gait;
        readonly Performance scene;
        readonly B17Stage stage=new B17Stage();
        readonly A2Figure figure;
        readonly MeshRenderer actor;
        readonly bool interior;
        readonly Vector2? paintedCounter;
        readonly ActorProfile profile;
        readonly ActorShadow projected;
        readonly Texture2D walking,authored;

        public static bool Valid(Texture2D atlas,bool costume=false) =>
            atlas && atlas.width==A2Atlas.Width && atlas.height==(costume ? A2Atlas.TavernHeight : A2Atlas.Height);

        // Independent entry point for a new floor with its own prefab, no B17 donor.
        // Supply a parent aligned with the 3840 x 2160 art gate and a calibrated profile.
        public A2View(Transform parent,Texture2D atlas,ActorProfile look,Shader shader) :
            this(null,false,parent,atlas,look ?? throw new ArgumentNullException(nameof(look)),shader) {}

        public A2View(B17Location donor,bool indoors,Transform streetRoot,Texture2D atlas,
                      ActorProfile look=null,Shader shader=null,LifeClip service=null,Texture2D serverArt=null,Performance scene=null,LayerPlan layout=null,Shader gazeShader=null,Vector2? counter=null)
        {
            if (!Valid(atlas,look!=null)) throw new ArgumentException("Atlante A2 assente o ridimensionato.");
            if (look!=null && !shader) throw new ArgumentException("Shader A2 assente.");
            interior=indoors;paintedCounter=counter;
            this.scene=scene;
            gait=new A2Stride(look!=null);
            profile=look;
            walking=atlas;
            authored=indoors ? donor.atlas : null;
            var root=indoors ? donor.transform : streetRoot;
            try
            {
                stage.layout=layout;
                stage.HidePreview=layout!=null;
                actor=stage.BuildPlayer(donor,root,indoors,atlas,out var mesh,profile,shader);
                figure=new A2Figure(mesh,profile!=null);
                if(scene!=null && !counter.HasValue)stage.PrepareGaze(root,gazeShader?gazeShader:donor.layers,atlas,scene);
                if(indoors && look!=null && service!=null)stage.Service(donor,service,serverArt);
                if(profile!=null)projected=stage.BuildShadow(root,shader,profile,indoors);
            }
            catch {Dispose();throw;}
        }

        public Vector2 Receiver(float seconds) => paintedCounter ?? stage.Receiver(seconds);

        public void Draw(float x,float y,float scale,A2Facing face,float dt,float clock,
                         float letter,float seat,bool seated,bool effects,bool atCounter=false,ISceneActor model=null)
        {
            bool exchange=letter>=0;
            bool special=model==null && interior && (exchange || seated || atCounter);
            var items=model==null ? default : scene.MerchantIdle;
            // Pipa e foglio sono accessori separati sul modello 03.
            items.Authored=false;
            actor.enabled=model==null ? !special : items.Visible>0;
            float loop=clock%B17Playback.LoopSeconds;
            B17Walk pose=seated && model==null ?
                B17Walk.Sample((B17Walk.WalkSeconds+B17Walk.SitSeconds*seat)/B17Walk.Duration,0) :
                default;
            if (profile!=null)scale=profile.HeightAt(y)/480;
            if(model!=null)
            {
                gait.Reset();
                if(actor.enabled)figure.DrawItems(model.Grip,scale,items);
            }
            else if (special) gait.Reset();
            else
            {
                var move=gait.Sample(x,y,scale,scene!=null ? scene.Idle.Facing:face,dt,clock);
                if(scene!=null)move.Gesture=scene.Idle;
                figure.Draw(move);
            }
            if(scene!=null && !paintedCounter.HasValue)stage.Gaze(clock);
            if (interior)
            {
                var cast=special ? B17Cast.All : B17Cast.All & ~B17Cast.Merchant;
                float counter=exchange ? letter : B17Playback.RestTime(scene==null ? loop : clock*1.28f);
                if(profile==null)stage.Present(loop,counter,exchange,pose,0,effects ? 1 : 0,effects,cast);
                else stage.LivingRoom(clock,loop,counter,exchange,pose,effects,cast);
            }
            if (profile==null)return;
            if(interior)stage.SortServer(profile,y,scene==null ? loop : scene.ServiceTime%10);
            var light=profile.Evaluate(x,y,clock,effects);
            projected.Begin(special ? authored : walking,light,y,480*scale);
            if(model!=null)
            {
                if(actor.enabled)ActorProfile.Apply(actor.sharedMaterial,light,x,y,480*scale);
                model.Project(projected,light);
            }
            else if(special)stage.CastAction(projected,pose);
            else
            {
                ActorProfile.Apply(actor.sharedMaterial,light,x,y,480*scale);
                figure.Project(projected);
            }
            projected.Commit();
        }
        public void Dispose() => stage.Dispose();
    }
}
