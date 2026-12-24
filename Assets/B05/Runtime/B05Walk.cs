using System;

namespace Kings.B05
{
    // All coordinates are in the 3840 x 2160 gate. X is the pelvis, L/R are
    // local boot identities. A change of facing exchanges the boots at their contacts.
    internal readonly struct B05Walk
    {
        internal readonly float LX,LY,RX,RY,X,Y,Scale,Opacity,LiftL,LiftR,Facing;
        internal const int DoorX=1728, Stride=144;
        static float Smooth(float v) => v<=0 ? 0 : v>=1 ? 1 : v*v*(3-2*v);
        static float Lift(float v) => v<=0 || v>=1 ? 0 : 4*v*(1-v);

        // Route along the street in front of the occupied table and the two passers-by.
        // Both soles land on the same level at the three interaction points.
        static float Ground(float step)
        {
            float stairs=1-Smooth((Math.Abs(step)-.5f)/2.3f);
            float board=1-Smooth((Math.Abs(step-B05Playback.Paper)-.5f)/2);
            return 1714-92*stairs-16*board;
        }

        // Sample below the hem. Recenter each strip on the painted thigh, shin or
        // ankle before bending it. The boot keeps its shape when the legs cross.
        internal void LegVertex(bool left,int row,float u,out float x,out float y)
        {
            float swing=left ? LiftL : LiftR;
            float hipX=X+(left ? -17 : 17)*Facing*Scale;
            float hipY=Y-117*Scale;
            float ankleX=(left ? LX : RX)-7*Scale*Facing;
            float ankleY=(left ? LY : RY)-23*Scale;
            float t=row>=3 ? 1 : row/3f;
            float pivot=left ? (row==0 ? 59 : row==1 ? 46 : row==2 ? 34 : 23)
                             : (row==0 ? 154 : row==1 ? 164 : row==2 ? 174 : 187);
            float bend=4*t*(1-t)*(3+20*swing);
            x=hipX+(ankleX-hipX)*t+Facing*Scale*(u-pivot+bend);
            y=hipY+(ankleY-hipY)*t;
            if (row==4) y+=29*Scale;
        }

        // Bring the boots closer together at rest without sliding the supporting foot.
        static float Foot(int n)
        {
            int stop=(n&1)==0 ? n : n+1;
            int side=(n&1)==0 ? 1 : -1;
            int half=stop==0 || stop==B05Playback.Rear || stop==B05Playback.Paper ? 40 : Stride/2;
            return DoorX+Stride*stop+side*half;
        }

        internal B05Walk(B05Playback state)
        {
            if (state.Seconds>0) { this=new B05Walk(state.Seconds);return; }
            int i=(int)Math.Floor(state.Step);
            float f=(float)(state.Step-i);
            float lift=Lift(f);
            float mid=Foot(i),start=Foot(i-1),end=Foot(i+1);
            float free=start+(end-start)*Smooth(f);
            float supportY=Ground(i+.5f);
            float from=Ground(i-.5f),to=Ground(i+1.5f);
            float freeY=from+(to-from)*Smooth(f)-26*lift;
            bool leftFree=((i&1)==0)!=state.FacingLeft;
            LX=leftFree ? free : mid;
            RX=leftFree ? mid : free;
            LY=leftFree ? freeY : supportY;
            RY=leftFree ? supportY : freeY;
            LiftL=leftFree ? lift : 0;
            LiftR=leftFree ? 0 : lift;
            Facing=state.FacingLeft ? -1 : 1;
            X=(mid+start+(end-start)*f)*.5f;
            float floor=(supportY+freeY+26*lift)*.5f;
            Y=floor-8*lift;
            Scale=1+(floor-1622)*.0004f;
            Opacity=1;
        }

        // The ascent starts at the same pair of sole contacts as the street stop.
        internal B05Walk(double seconds)
        {
            float t=(float)seconds;
            float a=(t-.08f)/.66f,b=(t-.74f)/.54f,c=(t-1.28f)/.53f,d=(t-1.81f)/.55f;
            float k=Smooth(t/2.5f);
            Facing=1;
            LiftL=Lift(a)+Lift(c);
            LiftR=Lift(b)+Lift(d);
            LX=DoorX-40+48*Smooth(a)+61*Smooth(c);
            RX=DoorX+40+52*Smooth(b)+28*Smooth(d);
            LY=1622-43*Smooth(a)-61*Smooth(c)-26*LiftL;
            RY=1622-78*Smooth(b)-47*Smooth(d)-28*LiftR;
            Scale=1-.18f*k;
            X=DoorX+38*Smooth(t/.73f)+23*Smooth((t-.58f)/.75f)+
              20*Smooth((t-1.16f)/.78f)+17*Smooth((t-1.8f)/.74f);
            Y=1622-41*Smooth((t-.27f)/.53f)-37*Smooth((t-.84f)/.53f)-
              26*Smooth((t-1.4f)/.52f)-21*Smooth((t-1.96f)/.50f)-5*(LiftL+LiftR);
            Opacity=1-Smooth((t-2.27f)/.52f);
        }
    }
}
