using System;
using UnityEngine;

namespace Kings.Factory.Actors
{
    // One profile per floor. All coordinates refer to the unletterboxed art gate.
    // No names, prefab types, animation tracks or character atlas layout in this layer.
    public sealed class ActorProfile
    {
        public readonly struct Mark
        {
            public readonly float Y,Height;
            public Mark(float y,float height){Y=y;Height=height;}
        }
        public readonly struct Lamp
        {
            public readonly float X,Y,Radius,Power,Pulse;
            public Lamp(float x,float y,float radius,float power,float pulse=0)
            { X=x; Y=y; Radius=radius; Power=power; Pulse=pulse; }
        }
        public readonly struct Sample
        {
            // Light direction is positive for a key on the right of the frame.
            public readonly float Key,Strength,Ambient,Warmth,Contrast,Rim,CastX,CastY,Opacity;
            internal Sample(float side,float light,float ambient,float warmth,float contrast,float rim,
                            float span,float slope,float opacity)
            {
                Key=side; Strength=light; Ambient=ambient; Warmth=warmth;
                Contrast=contrast; Rim=rim;
                CastX=-side*span;
                CastY=slope;
                Opacity=opacity;
            }
        }

        readonly Mark[] marks;
        readonly Lamp[] lamps;
        readonly float ambient,warmth,contrast,sky,span,slope;
        public readonly int PlayerOrder;
        public ActorProfile(Mark[] calibration,Lamp[] sources,int playerOrder,
                            float ambient,float warmth,float contrast,float sky,float span,float slope)
        {
            if (calibration==null || calibration.Length<2 || sources==null)
                throw new ArgumentException("Floor calibration");
            for(int i=0;i<calibration.Length;i++)
                if(!(calibration[i].Height>0) || i>0 && !(calibration[i].Y>calibration[i-1].Y))
                    throw new ArgumentException("Floor marks must be ordered");
            foreach(var lamp in sources) if(!(lamp.Radius>0) || lamp.Power<0)
                throw new ArgumentException("Lamp falloff");
            marks=(Mark[])calibration.Clone(); lamps=(Lamp[])sources.Clone();
            PlayerOrder=playerOrder;
            this.ambient=ambient; this.warmth=warmth; this.contrast=contrast;
            this.sky=sky; this.span=span; this.slope=slope;
        }

        public float HeightAt(float y,float relativeHeight=1)
        {
            int j=1;
            while(j<marks.Length-1 && y>marks[j].Y)j++;
            Mark a=marks[j-1],b=marks[j];
            return relativeHeight*(a.Height+(b.Height-a.Height)*Mathf.Clamp01((y-a.Y)/(b.Y-a.Y)));
        }

        // Stable in the overlap band. Use the ground track, never a bobbing head or lifted toe.
        public int OtherOrder(float playerFoot,float otherFoot,int previous,float tolerance=5)
        {
            if (Math.Abs(playerFoot-otherFoot)<=tolerance &&
                (previous==PlayerOrder-1 || previous==PlayerOrder+1))return previous;
            return playerFoot>otherFoot ? PlayerOrder-1 : PlayerOrder+1;
        }

        public Sample Evaluate(float x,float foot,float time,bool effects)
        {
            float chest=foot-HeightAt(foot)*.61f;
            float amount=0,axis=sky;
            if(effects) foreach(var lamp in lamps)
            {
                float dx=(lamp.X-x)/lamp.Radius,dy=(lamp.Y-chest)/lamp.Radius;
                float r=Mathf.Clamp01(1-dx*dx-dy*dy);
                if (r==0) continue;
                float power=r*r*lamp.Power;
                if(lamp.Pulse>0)
                {
                    float t=time*lamp.Pulse+lamp.X;
                    power*=1+.04f*Mathf.Sin(t)+.024f*Mathf.Sin(t*2.37f);
                }
                amount+=power;
                axis+=power*dx*2.7f;
            }
            float strength=amount<=.82f ? amount : .82f+.62f*(1-(float)Math.Exp(-((amount-.82f)/.62f)));
            float side=(float)Math.Tanh(axis/(1+.43f*strength));
            return new Sample(side,strength,ambient,warmth,contrast,.18f+.36f*strength,
                    span,slope*(1-.18f*strength),.19f+.15f*strength);
        }

        public static void Apply(Material mat,Sample s,float x,float y,float height)
        {
            mat.SetVector("_Foot",new Vector4(x,y,height,0));
            mat.SetVector("_Key",new Vector4(s.Key,s.Strength,s.Ambient,s.Rim));
            mat.SetVector("_Grade",new Vector4(s.Warmth,s.Contrast,0,0));
        }
    }
}
