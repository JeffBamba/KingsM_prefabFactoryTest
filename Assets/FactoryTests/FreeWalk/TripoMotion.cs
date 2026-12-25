using System;
using Kings.B17;
using Kings.Factory.Actors;

namespace Kings.Factory.FreeWalk
{
    // One gait clock across both floors. Units are the height of Tripo's bind mesh.
    // The exported walk covers FOUR steps (56 intervals), not one left/right pair.
    public sealed class TripoMotion
    {
        public const float Travel=1.476f,Pitch=15;
        // Use the same foreshortening for the motor, legs and cast shadow.
        public static readonly float UnitScale=1/(.992f*(float)Math.Cos(Pitch*Math.PI/180));
        public static readonly float DepthRatio=1/(float)Math.Sin(Pitch*Math.PI/180);
        public float Cycle { get; private set; }
        public float Weight => Performance.Ease(mix);
        public float Yaw { get; private set; }
        float x,y,heading,mix;
        int revision;
        Phase previous;
        static float Facing(A2Facing face) => (90+45*(int)face)%360;
        static float Clamp(float v,float max) => Math.Max(-max,Math.Min(max,v));

        public void Step(WalkTrial trial,Performance.Gesture idle,float dt)
        {
            bool spawn=trial.Revision!=revision;
            if(spawn)
            {
                revision=trial.Revision;
                x=trial.X;y=trial.Y;
                heading=Yaw=Facing(trial.Face);
                mix=trial.Entering || trial.Mode==Phase.Descend ? 1:0;
                Cycle=0;
            }
            float dx=trial.X-x;
            float dy=trial.Y-trial.Map.YAt(trial.X,trial.Map.Fraction(x,y));
            if(spawn)dy=0;
            x=trial.X;y=trial.Y;
            bool steps=trial.Mode==Phase.Climb || trial.Mode==Phase.Descend;
            float dz=-dy*trial.DepthRatio;
            float distance=(float)Math.Sqrt(dx*dx+dz*dz);
            bool moving=steps || distance>.01f || (spawn && trial.Entering);
            if(steps)
            {
                // One transfer of weight per visible rise. Keep the two feet
                // moving through the briefly level sections of the stair path.
                Cycle=trial.Time/WalkTrial.StairSeconds;
                heading=Facing(trial.Face);
            }
            else if(moving)
            {
                Cycle+=distance/(480*trial.Scale*UnitScale*Travel);
                if(distance>.01f)heading=(float)(Math.Atan2(dx,dz)*180/Math.PI);
            }
            if((trial.Mode!=Phase.Free && trial.Mode!=Phase.Approach) || (previous==Phase.Descend && !steps))
                heading=Facing(trial.Face);
            else if(!trial.WalkingTo && trial.AtMarker && trial.Mode==Phase.Free)
                heading=Facing(trial.Face);
            previous=trial.Mode;
            Cycle-=(float)Math.Floor(Cycle);
            mix=Math.Max(0,Math.Min(1,mix+(moving ? dt/.112f : -dt/.165f)));
            float target=idle.Reach>0 || idle.Facing!=trial.Face ? Facing(idle.Facing) : heading;
            if(trial.Selected.Id==ActionId.Tessa && (trial.Mode==Phase.Letter || trial.Mode==Phase.Panel))
                target=56;
            float gap=((target-Yaw)%360+540)%360-180;
            if(dt>0)Yaw=(Math.Abs(gap)<=dt*815 ? target+360 : Yaw+Clamp(gap,dt*815)+360)%360;
        }
    }
}
