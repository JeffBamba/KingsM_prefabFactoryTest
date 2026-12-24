using System;

namespace Kings.B17
{
    // One reversible path, in the coordinates of the painted floor (3840 x 2160).
    // Both directions use the same footprints. A planted heel is independent of the pelvis.
    internal struct B17Walk
    {
        const int Steps = 11;
        const float Turn = .35f;
        const float StrideTime = 4.7f;
        public const float WalkSeconds = Turn + StrideTime + .25f;
        public const float SitSeconds = .7f;
        public const float Duration = WalkSeconds + SitSeconds;
        const float Bar = 2590, Table = 899;
        const float Pi = (float)Math.PI;

        public struct Foot
        {
            public float X, Floor, Lift, Roll, Scale;
        }

        public Foot Far, Near;
        public float X, HipY, Scale, Depth, Facing, Lean, Swing, Settle, Release;
        public bool Active;

        static float Unit(float x) => Math.Max(0, Math.Min(1, x));
        static float Smooth(float x) { x=Unit(x); return x*x*(3-2*x); }
        static float Ease(float x) => x*x*(2-x);

        // A small arc in front of the bar stool, then behind the near table.
        static float Ground(float x)
        {
            float t=Unit((Bar-x)/(Bar-Table));
            return 1499-33*Smooth(t)+19*(float)Math.Sin(2*Pi*t)*(1-t);
        }

        // Ten evenly spaced contacts between the first and last supporting foot.
        // The lead-in and closing step bring the boots together at the two marks.
        const float First = Bar-43, Last = Table+4;
        const float Spacing = (First-Last)/(Steps-1);

        static float Footprint(int landing, bool near)
        {
            if (landing<=0) return Bar+(near ? 29 : -43);
            if (landing>=Steps-1) return near ? Table+42 : Last;
            return First-Spacing*landing;
        }

        static Foot PlaceFoot(float step, bool near, float heading)
        {
            // Alternating swing and support. Begin and end each swing in double support.
            int first=near ? 0 : 1;
            int beat=first+2*(int)Math.Floor((step-first)/2);
            float a=Footprint(beat-1,near), b=Footprint(beat+1,near);
            float t=Unit((step-beat-.06f)/.88f);
            float x=t==1 ? b : a+(b-a)*Smooth(t);
            float floor=Ground(x);
            float arc=a==b || t>=1 ? 0 : (float)Math.Sin(Pi*t);
            float scale=(floor-1080)/419;
            return new Foot {
                X=x, Scale=scale, Floor=floor-(near ? 0 : 10*scale),
                Lift=scale*arc*arc*(36+9*heading*(float)Math.Cos(Pi*t)),
                Roll=arc*(.10f+heading*.38f*(float)Math.Cos(Pi*t))
            };
        }

        // returning blends the change of direction if Stand or Sit interrupts a step.
        public static B17Walk Sample(float progress, float returning)
        {
            float time=Unit(progress)*Duration;
            float beat=Steps*Unit((time-Turn)/StrideTime);
            float step=beat<1 ? Ease(beat) : beat>Steps-1 ? Steps-Ease(Steps-beat) : beat;
            float closing=Unit(step-Steps+1);
            float settle=Smooth((time-WalkSeconds)/SitSeconds);
            float release=Smooth(time/Turn);
            float heading=2*Unit(returning)-1;
            float stride=Smooth(step)*Smooth(Steps-step);
            float turn=release*(1-Smooth((time-Turn-StrideTime)/.25f));
            float facing=1+(heading-1)*turn;
            // Match the speed of the central steps at the end of each shorter step.
            float x=First-Spacing*(step-.5f);
            if (step<1) x-=(First+.5f*Spacing-Bar)*(1-step)*(1-step);
            if (step>Steps-1) x+=(Table-Last+.5f*Spacing)*closing*closing;
            float floor=Ground(x);
            float scale=(floor-1080)/419;
            float pass=(float)Math.Sin(Pi*step);
            float bend=(float)Math.Sin(Pi*settle);
            float drop=stride*(19-16*pass*pass)+settle*122;
            return new B17Walk {
                Active=progress>0, X=x-scale*(50*settle-6*bend),
                HipY=floor+(drop-206)*scale,
                Scale=scale, Depth=6.27f/scale,
                Facing=facing, Settle=settle, Release=release,
                Lean=(.047f*stride+.19f*bend+.044f*settle)*Math.Abs(facing),
                Swing=-stride*(float)Math.Cos(Pi*step),
                Far=PlaceFoot(step,false,heading), Near=PlaceFoot(step,true,heading)
            };
        }
    }
}
