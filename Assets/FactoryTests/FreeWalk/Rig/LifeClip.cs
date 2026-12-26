using System;
using System.IO;
using UnityEngine;

namespace Kings.Factory.Actors
{
    // One UV rectangle per bone, one 12-byte transform per sample. No runtime image decoding.
    public sealed class LifeClip
    {
        public struct Key { public float X,Y,R,Sx,Sy,Alpha; }
        public readonly struct Track
        {
            public readonly int U,V,W,H,Group,Frames,Hz,Start;
            public readonly bool Once;
            internal Track(BinaryReader b,int width,int height)
            {
                U=b.ReadInt32(); V=b.ReadInt32(); W=b.ReadInt32(); H=b.ReadInt32();
                Group=b.ReadInt32(); Frames=b.ReadInt32(); Hz=b.ReadInt32();
                int mode=b.ReadInt32(); Once=mode==1;
                Start=(int)b.BaseStream.Position;
                if(U<0 || V<0 || W<1 || H<1 || W>width-U || H>height-V ||
                   Group<0 || Group>4 || Frames<0 || Frames>2048 || Hz<1 || Hz>120 || mode<0 || mode>1)
                    throw new InvalidDataException("B05 · traccia non valida");
                b.BaseStream.Position+=12*(Frames+1);
            }
        }
        public readonly Track[] Parts;
        readonly byte[] data;
        public LifeClip(byte[] raw,int width,int height)
        {
            using var b=new BinaryReader(new MemoryStream(raw,false));
            if(!BitConverter.IsLittleEndian || b.ReadInt32()!=0x314c4d4b || b.ReadInt32()!=width || b.ReadInt32()!=height)
                throw new InvalidDataException("B05 · atlante o formato errato");
            int count=b.ReadInt32();
            if(count<1 || count>256)throw new InvalidDataException("B05 · numero di parti");
            Parts=new Track[count]; data=raw;
            for(int i=0;i<count;i++) Parts[i]=new Track(b,width,height);
            if(b.BaseStream.Position!=raw.Length)throw new InvalidDataException("B05 · lunghezza dei movimenti");
        }
        static LifeClip.Key Blend(LifeClip.Key a,LifeClip.Key b,float w)
        {
            a.X+=(b.X-a.X)*w;a.Y+=(b.Y-a.Y)*w;a.R+=(b.R-a.R)*w;
            a.Sx+=(b.Sx-a.Sx)*w;a.Sy+=(b.Sy-a.Sy)*w;a.Alpha+=(b.Alpha-a.Alpha)*w;
            return a;
        }
        public LifeClip.Key Street(int i,float t,Performance scene,LayerEdit edit=null)
        {
            var r=Parts[i];
            float Local(float value)=>edit?.Clock(value)??value;
            if(r.Group==0 && i<10)
            {
                if(i==0)return At(0,0);
                bool left=i<=4;
                var guest=scene.Guests[left?0:1];
                var m=At(i,Local(guest.Seconds));
                float w=guest.Weight;
                if(w>0)
                {
                    m=Blend(m,At(i,left?4.1f:3.3f),w);
                    if(i==2 || i==6)m.Alpha*=1-guest.Face;
                    if(i==1 || i==5)
                    {
                        m.Y-=3*w;m.Sy+=.023f*w;
                        m.X+=w*(guest.Follow*3+(left?-2:2));
                    }
                }
                return m;
            }
            if(r.Group==0)return At(i,Local(scene.TownTime));
            if(r.Group==1)return At(i,Local(scene.StreetTime));
            if(r.Group==2)return At(i,Local(scene.WalkerTime));
            if(r.Group==3)return At(i,Local(scene.WindTime));
            // Fast water, with little bursts on the impact ripples. Keep each drop
            // on its own trajectory rather than moving the whole painted stream.
            t=Local(t);
            var drop=At(i,t*1.19f);
            drop.Alpha=Mathf.Clamp01(drop.Alpha*(1.12f+.31f*Mathf.Sin(3.7f*t+i*1.72f)));
            return drop;
        }
        public Key At(int part,float time)
        {
            var a=Parts[part];
            float frame=a.Frames==0 ? 0 : a.Once ? Math.Min(time*a.Hz,a.Frames) : time*a.Hz%a.Frames;
            int k=(int)frame,l=a.Start+12*k,r=k==a.Frames?l:l+12;
            float t=frame-k;
            float Pos(int i)=>BitConverter.ToUInt16(data,l+i)*(1-t)+BitConverter.ToUInt16(data,r+i)*t;
            float Axis(int i)=>BitConverter.ToInt16(data,l+i)*(1-t)+BitConverter.ToInt16(data,r+i)*t;
            return new Key { X=Pos(0)/14-64,Y=Pos(2)/14-64,R=Axis(4)/16000,
                Sx=Axis(6)/12000,Sy=Axis(8)/12000,Alpha=Pos(10)/65535 };
        }
    }
}
