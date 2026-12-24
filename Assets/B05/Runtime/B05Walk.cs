using System;

namespace Kings.B05
{
    // Calibrated at the boot soles. Only the free foot can change contact point.
    internal readonly struct B05Walk
    {
        internal readonly float LX,LY,RX,RY,X,Y,Scale,Opacity,LiftL,LiftR;
        static float Smooth(float v) => v<=0 ? 0 : v>=1 ? 1 : v*v*(3-2*v);
        static float Lift(float v) => v<=0 || v>=1 ? 0 : 4*v*(1-v);
        internal B05Walk(double seconds)
        {
            float t=(float)seconds;
            float a=(t-.08f)/.66f,b=(t-.74f)/.54f,c=(t-1.28f)/.53f,d=(t-1.81f)/.55f;
            float k=Smooth(t/2.5f);
            LiftL=Lift(a)+Lift(c);
            LiftR=Lift(b)+Lift(d);
            LX=1522+167*Smooth(a)+108*Smooth(c);
            RX=1686+66*Smooth(b)+96*Smooth(d);
            LY=1622-43*Smooth(a)-61*Smooth(c)-26*LiftL;
            RY=1622-78*Smooth(b)-47*Smooth(d)-28*LiftR;
            // Shift weight before liftoff. Stairs rise from 1622 to 1497.
            Scale=1-.18f*k;
            X=1613+83*Smooth(t/.73f)+44*Smooth((t-.58f)/.75f)+
              47*Smooth((t-1.16f)/.78f)+39*Smooth((t-1.8f)/.74f);
            Y=1622-41*Smooth((t-.27f)/.53f)-37*Smooth((t-.84f)/.53f)-
              26*Smooth((t-1.4f)/.52f)-21*Smooth((t-1.96f)/.50f)-5*(LiftL+LiftR);
            Opacity=1-Smooth((t-2.27f)/.52f);
        }
    }
}
