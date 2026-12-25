using System;
using UnityEngine;
using UnityEngine.Rendering;

namespace Kings.B17
{
    // Factory-only extension compiled via the asmref. The two distributable packages
    // and both existing test scenes keep their own source, imports and controllers.
    internal sealed partial class B17Stage
    {
        internal void BuildPlayer(B17Location donor,Transform root,int order)
        {
            Packed=true;
            motion=new B17Motion(donor.animationData,donor.atlas,donor.foreground,donor.room.width==1920);
            var cards=Own(new Material(donor.layers){mainTexture=donor.atlas,name="A2 · cammino"});
            cards.SetInt("_Destination",(int)BlendMode.OneMinusSrcAlpha);
            parts=new Part[motion.Count];
            for (int i=0;i<parts.Length;i++)
                if (Player(i)) parts[i]=Card("A2",root,cards,2*i+2);
            BuildMerchant(root,cards);
            // The one player batch follows all street figures and precedes door jambs and lights.
            farShade.order=order;
            Pack(root);
        }

        internal void PlayerFrame(B17Walk pose,float clock)
        {
            DrawMerchant(pose,B17Playback.RestTime(clock),true,false);
            for (int i=0;i<batches.Count;i++) batches[i].Flush();
        }
    }

    public sealed class A2View : IDisposable
    {
        readonly A2Stride gait=new A2Stride();
        readonly B17Stage stage=new B17Stage();
        readonly bool interior;
        public A2View(B17Location donor,bool indoors,Transform streetRoot)
        {
            interior=indoors;
            try
            {
                if (interior)
                {
                    // Submit the same pose into the native table/actors/foreground draw order.
                    stage.Build(donor,true);
                }
                else
                {
                    stage.BuildPlayer(donor,streetRoot,45);
                }
            }
            catch {Dispose();throw;}
        }

        public void Draw(float x,float y,float scale,float face,float dt,float clock,
                         float letter,float seat,bool seated, bool effects)
        {
            float loop=clock%B17Playback.LoopSeconds;
            if (!interior)
            {
                stage.PlayerFrame(gait.Sample(x,y,scale,face,dt,clock),loop);
                return;
            }
            bool exchange=letter>=0;
            B17Walk pose;
            if (exchange)
            {
                gait.Reset();
                pose=default; // original hand, wrist and parchment tracks at the bar
            }
            else if (seated)
            {
                gait.Reset();
                pose=B17Walk.Sample((B17Walk.WalkSeconds+B17Walk.SitSeconds*seat)/B17Walk.Duration,0);
            }
            else pose=gait.Sample(x,y,scale,face,dt,clock);
            stage.Present(loop,exchange ? letter : B17Playback.RestTime(loop),exchange,pose,
                          0,effects ? 1 : 0,effects,B17Cast.All);
        }

        public void Dispose()
        {
            stage.Dispose();
        }
    }
}
