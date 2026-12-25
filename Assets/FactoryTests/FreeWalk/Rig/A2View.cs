using System;
using UnityEngine;
using UnityEngine.Rendering;

namespace Kings.B17
{
    // This extension only exists in Factory. The room still owns its authored
    // animation, foreground, props, lamps, customers, waitress and camera.
    internal sealed partial class B17Stage
    {
        internal MeshRenderer BuildPlayer(B17Location donor,Transform root,bool inside,
                                         Texture2D texture,out Mesh mesh)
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
                var front=BuildMesh("Tavolo e sedie",root,table.material,TableOrder).mesh;
                front.vertices=positions;
                front.uv=coords;
                front.colors32=colors;
                front.triangles=table.indices;
                front.RecalculateBounds();
                table.Show(false);
            }
            var material=Own(new Material(donor.layers){mainTexture=texture,name="A2 · otto viste"});
            material.SetInt("_Destination",(int)BlendMode.OneMinusSrcAlpha);
            var actor=BuildMesh("A2 · otto viste",root,material,inside ? TableOrder-1 : 45);
            mesh=actor.mesh;
            mesh.MarkDynamic();
            return actor.renderer;
        }
    }

    public sealed class A2View : IDisposable
    {
        readonly A2Stride gait=new A2Stride();
        readonly B17Stage stage=new B17Stage();
        readonly A2Figure figure;
        readonly MeshRenderer actor;
        readonly bool interior;

        public static bool Valid(Texture2D atlas) =>
            atlas && atlas.width==A2Atlas.Width && atlas.height==A2Atlas.Height;

        public A2View(B17Location donor,bool indoors,Transform streetRoot,Texture2D atlas)
        {
            if (!Valid(atlas)) throw new ArgumentException("Atlante A2 assente o ridimensionato.");
            interior=indoors;
            try
            {
                actor=stage.BuildPlayer(donor,indoors ? donor.transform : streetRoot,indoors,atlas,out var mesh);
                figure=new A2Figure(mesh);
            }
            catch {Dispose();throw;}
        }

        public void Draw(float x,float y,float scale,A2Facing face,float dt,float clock,
                         float letter,float seat,bool seated,bool effects)
        {
            bool exchange=letter>=0;
            bool special=interior && (exchange || seated);
            actor.enabled=!special;
            if (special) gait.Reset();
            else figure.Draw(gait.Sample(x,y,scale,face,dt,clock));
            if (!interior) return;

            float loop=clock%B17Playback.LoopSeconds;
            B17Walk pose=seated ?
                B17Walk.Sample((B17Walk.WalkSeconds+B17Walk.SitSeconds*seat)/B17Walk.Duration,0) :
                default;
            stage.Present(loop,exchange ? letter : B17Playback.RestTime(loop),exchange,pose,
                          0,effects ? 1 : 0,effects,special ? B17Cast.All : B17Cast.All & ~B17Cast.Merchant);
        }
        public void Dispose() => stage.Dispose();
    }
}
