using System;
using Kings.Factory.Actors;

namespace Kings.B17
{
    // Same clockwise order as the atlas, in screen coordinates (+Y down).
    public enum A2Facing { E, SE, S, SW, W, NW, N, NE }

    internal sealed class A2Stride
    {
        internal struct Step
        {
            public float Advance,Lift,Roll;
        }
        internal struct Pose
        {
            public A2Facing Heading;
            public float X,Y,Scale,Side,Depth,Walk,Breath,Bob,Sway,Swing;
            public Step Near,Far;
            public Performance.Gesture Gesture;
        }

        // Half-cycle in 4K floor units at the reference size.
        readonly bool revised;
        public A2Stride(bool revised=false){this.revised=revised;}
        float Pace => revised ? 201 : 154;
        float oldX,oldY,phase,weight;
        bool started;
        static float Unit(float t)=>Math.Min(1,Math.Max(0,t));
        static float Smooth(float t)=>t*t*(3-2*t);
        Step Boot(float phase,float movement)
        {
            bool swing=phase<1;
            float t=swing ? phase : phase-1;
            // The stance foot travels backwards exactly one pace relative to the hips.
            // Match that derivative on both ends of the airborne return.
            float arc=swing ? (float)Math.Sin(t*Math.PI) : 0;
            float toe=revised ? arc*arc*(1+.29f*(float)Math.Cos(t*Math.PI)) : arc*arc;
            return new Step {
                Advance=(swing ? 2*Smooth(t)-t-.5f : .5f-t)*Pace*movement,
                Lift=(revised ? 27:30)*toe*movement,
                Roll=arc*((revised ? .042f:.10f)+(revised ? .34f:.28f)*(float)Math.Cos(t*Math.PI))*movement
            };
        }
        public void Reset(){ started=false; }
        public Pose Sample(float x,float y,float scale,A2Facing heading,float dt,float time)
        {
            if (!started)
            {
                oldX=x;oldY=y;phase=.5f;weight=0;started=true;
            }
            if (dt>0)
            {
                float dx=x-oldX,dy=(y-oldY)*1.9f;
                float distance=(float)Math.Sqrt(dx*dx+dy*dy)/scale;
                bool moving=distance>dt*2;
                if (moving) phase=(phase+distance/Pace)%2;
                weight=Unit(weight+dt*(moving ? 9 : -6));
                if (weight==0) phase=.5f;
                oldX=x;oldY=y;
            }
            float walk=Smooth(weight);
            float angle=(int)heading*QuarterPi;
            float side=(float)Math.Cos(angle),depth=(float)Math.Sin(angle);
            // Keep the same anatomical foot in stance when crossing a view boundary.
            bool reverse=heading==A2Facing.SW || heading==A2Facing.W || heading==A2Facing.NW;
            float cycle=reverse ? (phase+1)%2 : phase;
            float swing=-(float)Math.Cos(cycle*Math.PI)*walk;
            float passing=(float)Math.Sin(cycle*Math.PI);
            return new Pose{
                Heading=heading,X=x,Y=y,Scale=scale,Side=side,Depth=depth,Walk=walk,
                Near=Boot(cycle,walk),Far=Boot((cycle+1)%2,walk),Swing=swing,
                Breath=(float)Math.Sin(time*Math.PI*.8)*(1-walk*.8f),
                Bob=(revised ? 2.8f+4.4f*(float)Math.Cos((cycle-.095f)*2*Math.PI) : 8-10*passing*passing)*walk,
                Sway=passing*walk*(revised?4.7f:6)
            };
        }
        const float QuarterPi=(float)(Math.PI/4);
    }
}
