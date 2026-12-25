using System;
using Kings.Factory.Actors;
using UnityEngine;
using static Kings.B17.A2Atlas;

namespace Kings.B17
{
    internal static partial class A2Atlas
    {
        internal readonly struct Cut
        {
            public readonly float U,V,W,H,Left,Top,Right,Bottom,X,Y,Rest;
            public Cut(float u,float v,float width,float height,float l,float t,float r,float b,
                       float x=0,float y=0,float rest=0,float page=Height)
            {
                U=u/Width; V=1-v/page; W=width/Width; H=height/page;
                Left=l;Top=t;Right=r;Bottom=b;X=x;Y=y;Rest=rest;
            }
        }
        internal readonly struct Skin
        {
            public readonly float Center;
            public readonly Cut Coat,NearBoot,NearSleeve,FarBoot,FarSleeve;
            public Skin(float center,Cut coat,Cut nearBoot,Cut nearSleeve,Cut farBoot,Cut farSleeve)
            {
                Center=center;Coat=coat;NearBoot=nearBoot;NearSleeve=nearSleeve;
                FarBoot=farBoot;FarSleeve=farSleeve;
            }
        }
    }

    // One dynamic mesh in painter's order. Each strip has a fixed number of
    // horizontal sections. Only a change of heading needs new texture coordinates.
    internal sealed partial class A2Figure
    {
        const float Sole=343, Unit=480f/335;
        const int Pairs=6+2*8+2*6+9+4;
        readonly Mesh mesh;
        readonly Vector3[] vertices=new Vector3[2*Pairs];
        readonly Vector2[] uv=new Vector2[2*Pairs];
        readonly Color32[] colors=new Color32[2*Pairs];
        readonly int[] indices=new int[(Pairs-10)*6];
        readonly Cut shadow=new Cut(4,Height-44,192,40,-1,-1,1,1);
        int cursor,index;
        bool first=true,turn;
        Skin skin;
        A2Stride.Pose pose;
        float depth,scale,shift,lean;
        readonly bool revised;
        public A2Figure(Mesh target,bool tavernCostume=false){mesh=target;revised=tavernCostume;}

        public void Draw(A2Stride.Pose sample)
        {
            propsOnly=false;
            bool action=sample.Gesture.Visible>0 || pose.Gesture.Visible>0;
            bool glance=Head(sample)!=Head(pose);
            turn=first || pose.Heading!=sample.Heading || action || glance;
            pose=sample;
            skin=(revised ? Tavern : Skins)[(int)pose.Heading];
            depth=6.27f/pose.Scale;
            scale=Unit*pose.Scale;
            shift=pose.Depth*pose.Sway*.55f+pose.Breath*.95f;
            lean=pose.Side*pose.Walk*.038f+pose.Breath*.006f;
            cursor=index=0;
            Shade(0,-3,79,16,112);
            Footprint(skin.FarBoot,pose.Far,false);
            Footprint(skin.NearBoot,pose.Near,true);
            Leg(skin.FarBoot,pose.Far,false);
            Leg(skin.NearBoot,pose.Near,true);
            Arm(skin.FarSleeve,false);
            Body();
            Arm(skin.NearSleeve,true);
            Props();
            mesh.vertices=vertices;
            if (turn) mesh.uv=uv;
            if (first || action)mesh.colors32=colors;
            if (first)
            {
                // The new pass draws all contact shadows below the depth-sorted actors.
                if (revised)
                {
                    var body=new int[indices.Length-18];
                    Array.Copy(indices,18,body,0,body.Length);
                    mesh.triangles=body;
                }
                else mesh.triangles=indices;
                first=false;
            }
            mesh.RecalculateBounds();
        }

        public void Project(ActorShadow floor)
        {
            floor.Contact(pose.X,pose.Y-3*scale,79*scale,16*scale,.36f,depth);
            BootContact(floor,skin.FarBoot,pose.Far,false);
            BootContact(floor,skin.NearBoot,pose.Near,true);
            // Skip the three floor contacts and the final translucent plume.
            floor.Cast(vertices,uv,12,vertices.Length-16,indices,18,indices.Length-24,12);
        }
        void BootContact(ActorShadow floor,Cut cut,A2Stride.Step boot,bool near)
        {
            var p=Contact(cut,boot,near);
            float size=scale*(1-.018f*boot.Lift);
            floor.Contact(pose.X+(p.x+pose.Side*10)*scale,pose.Y+(p.y-1)*scale,
                          39*size,9*size,.76f/(1+.08f*boot.Lift),depth);
        }

        // All lengths up to here are in blueprint units. Both locations use
        // the same projection, corrected by the exterior host's transform.
        void Vertex(Cut piece,float u,float v,float x,float y,byte alpha=255)
        {
            float px=pose.X+x*scale,py=pose.Y+y*scale;
            vertices[cursor]=new Vector3((px-1920)*depth/B17Stage.Focal,
                B17Stage.EyeHeight+(1080-py)*depth/B17Stage.Focal,depth);
            if (turn) uv[cursor]=new Vector2(piece.U+u*piece.W,piece.V-v*piece.H);
            if (first || cursor>=2*Pairs-8) colors[cursor]=new Color32(255,255,255,alpha);
            cursor++;
        }
        void Row(bool start)
        {
            if (!first || start) return;
            int k=cursor-2;
            indices[index++]=k;indices[index++]=k+1;indices[index++]=k+3;
            indices[index++]=k;indices[index++]=k+3;indices[index++]=k+2;
        }
        void Shade(float x,float y,float width,float height,byte opacity)
        {
            Row(true);
            Vertex(shadow,0,0,x-width,y-height,opacity);
            Vertex(shadow,1,0,x+width,y-height,opacity);
            Row(false);
            Vertex(shadow,0,1,x-width,y+height,opacity);
            Vertex(shadow,1,1,x+width,y+height,opacity);
        }
        static float Blend(float a,float b,float x)
        {
            float t=Mathf.Clamp01((x-a)/(b-a));
            return t*t*(3-2*t);
        }
        Vector2 BodyOffset(float x,float y)
        {
            float chest=1-Blend(82,160,y);
            float cloth=Blend(150,236,y);
            float crown=1-Blend(42,72,y);
            float dx=shift+(158-y)*lean+cloth*pose.Side*(pose.Swing*3-3*pose.Walk);
            float dy=pose.Bob/Unit-pose.Breath*chest*1.72f;
            dy+=(x-skin.Center)*(crown*(pose.Swing*.019f+pose.Breath*.014f)+cloth*pose.Swing*.027f);
            if(revised)
            {
                var idle=pose.Gesture;
                float look=1-Blend(51,99,y);
                dx+=look*(6*idle.Scan+pose.Side*5*idle.Dip)+idle.Scan*chest*2.5f;
                dy+=look*((x-skin.Center)*(.039f*idle.Scan+.14f*idle.Dip*pose.Side)+3*idle.Dip);
                dy+=cloth*(pose.Bob*.14f+pose.Swing*1.1f);
            }
            return new Vector2(dx,dy);
        }
        static int Head(A2Stride.Pose p) =>
            ((int)p.Heading+(p.Gesture.Scan>.53f?1:p.Gesture.Scan<-.53f?-1:0)+8)%8;
        void Body()
        {
            var c=skin.Coat;
            for(int j=0;j<9;j++)
            {
                Row(j==0);
                // Two rows at the neck separate head UVs from the tunic. Pick an
                // adjacent painted view at the peak of the turn, feet unchanged.
                if(revised)c=j<4 ? Tavern[Head(pose)].Coat : skin.Coat;
                float y=revised ?
                    j switch {0=>c.Top,1=>36,2=>55,3=>71,4=>71,5=>115,6=>170,7=>211,_=>c.Bottom} :
                    j switch {0=>c.Top,1=>36,2=>59,3=>76,4=>110,5=>140,6=>172,7=>211,_=>c.Bottom};
                for(int k=0;k<2;k++)
                {
                    float x=k==0 ? c.Left : c.Right;
                    if(revised && j==3)x=k==0 ? skin.Coat.Left : skin.Coat.Right;
                    var d=BodyOffset(x,y);
                    Vertex(c,k,(y-c.Top)/(c.Bottom-c.Top),x-skin.Center+d.x,y-Sole+d.y);
                }
            }
        }
        Vector2 Contact(Cut c,A2Stride.Step boot,bool near)
        {
            float idleX=c.X-skin.Center, idleY=c.Y-Sole;
            if (pose.Heading==A2Facing.E || pose.Heading==A2Facing.W)
            {
                idleX+=pose.Side*(near ? 12 : -13);
                idleY=near ? 0 : -6;
            }
            float narrow=1-.48f*pose.Walk;
            return new Vector2(idleX*narrow+pose.Side*boot.Advance/Unit,
                idleY+pose.Depth*boot.Advance/(1.9f*Unit));
        }
        void Footprint(Cut c,A2Stride.Step boot,bool near)
        {
            Vector2 floor=Contact(c,boot,near);
            float size=1-.018f*boot.Lift;
            Shade(floor.x+pose.Side*10,floor.y-1,36*size,9*size,188);
        }
        void Leg(Cut c,A2Stride.Step boot,bool near)
        {
            var floor=Contact(c,boot,near);
            float pitch=boot.Roll*pose.Side;
            float sin=Mathf.Sin(pitch),cos=Mathf.Cos(pitch);
            float stride=floor.x-(c.X-skin.Center);
            float rise=floor.y-(c.Y-Sole)-boot.Lift/Unit;
            float bend=pose.Side*(boot.Lift*.87f+pose.Walk*3);
            // Separate upper leg, hinged knee and rigid boot. Depth motion is
            // absorbed under the tunic so it cannot change the length of the boot.
            float kneeX=shift*.51f+.49f*stride+pose.Side*(.57f*boot.Lift+pose.Walk*2);
            float kneeY=.5f*(pose.Bob/Unit+rise)-Mathf.Abs(pose.Side)*boot.Lift*.09f;
            for(int j=0;j<8;j++)
            {
                Row(j==0);
                float y=j switch {0=>c.Top,1=>230,2=>245,3=>258,4=>278,5=>298,6=>316,_=>c.Bottom};
                float reach=Blend(216,316,y),knee=Blend(218,258,y)*(1-Blend(258,316,y));
                float dx=shift*(1-reach)+stride*reach+bend*knee;
                float dy=pose.Bob/Unit*(1-reach)+rise*reach;
                float shoe=Blend(285,316,y);
                if(revised)
                {
                    float shin=Blend(245,302,y);
                    float thigh=Mathf.Clamp01((y-193)/58);
                    float midX=shift+(kneeX-shift)*thigh;
                    float midY=pose.Bob/Unit+(kneeY-pose.Bob/Unit)*thigh;
                    dx=midX+(stride-midX)*shin;
                    dy=midY+(rise-midY)*shin;
                    shoe=Blend(272,300,y);
                }
                for(int k=0;k<2;k++)
                {
                    float x=k==0 ? c.Left : c.Right;
                    float a=x-c.X,b=y-c.Y+17;
                    float flex=revised ? Mathf.Sin(pitch)*a*(1-shoe)*Blend(245,280,y) : 0;
                    Vertex(c,k,(y-c.Top)/(c.Bottom-c.Top),
                        x-skin.Center+dx+shoe*((cos-1)*a-sin*b),
                        y-Sole+dy+flex+shoe*(sin*a+(cos-1)*b));
                }
            }
        }
        void Arm(Cut c,bool near)
        {
            float sign=near ? 1 : -1;
            float swing=pose.Swing*sign;
            // The eight source views are painted with clearance for the bag.
            // Close the arm at the shoulder before adding the step and elbow arc.
            bool bag=revised && !near && (pose.Heading==A2Facing.N || pose.Heading==A2Facing.S);
            float rest=revised ? c.Rest*(bag ? .71f : 1.46f-.12f*pose.Walk) : c.Rest;
            float angle=rest+pose.Side*swing*(revised ? .286f:.33f)+sign*(.024f*pose.Breath+(bag ? .023f:.065f)*pose.Depth*swing);
            float elbow=-pose.Side*((revised ? .034f : .065f)+.12f*pose.Walk-.065f*swing);
            if(near && pose.Gesture.Reach>0)
            {
                Hold(c,angle,elbow);
                return;
            }
            float sin=Mathf.Sin(angle),cos=Mathf.Cos(angle);
            float bendX=sin-Mathf.Sin(angle+elbow);
            float bendY=Mathf.Cos(angle+elbow)-cos;
            Vector2 origin=BodyOffset(c.X,c.Y);
            for(int j=0;j<6;j++)
            {
                Row(j==0);
                float y=j switch {0=>c.Top,1=>99,2=>120,3=>133,4=>157,_=>c.Bottom};
                // Keep the shoulder seam sewn under the mantle. Let the
                // rotation reach full strength before the elbow.
                float free=Blend(c.Top,116,y);
                float b=y-c.Y,lower=Mathf.Max(0,y-126);
                float fore=Blend(96,185,y);
                float foreshorten=fore*(pose.Depth*swing*13-8*pose.Walk*pose.Depth*pose.Depth);
                for(int k=0;k<2;k++)
                {
                    float x=k==0 ? c.Left : c.Right,a=x-c.X;
                    Vertex(c,k,(y-c.Top)/(c.Bottom-c.Top),
                        x-skin.Center+origin.x+free*((cos-1)*a-sin*b)+bendX*lower,
                        y-Sole+origin.y+free*(sin*a+(cos-1)*b)+bendY*lower+foreshorten);
                }
            }
        }
    }
}
