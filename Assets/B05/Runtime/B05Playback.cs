using System;

namespace Kings.B05
{
    // Street position is measured in strides relative to the foot of the stairs.
    // The host owns the newspaper, closed-door message and any actual scene load.
    public sealed class B05Playback
    {
        public const double Duration = 2.8;
        public const double StepTime = .34;
        internal const int Entry = -13, Rear = -8, Door = 0, Paper = 6;
        public enum Cue { Threshold, Street, Rear, Paper }
        public event Action<Cue> Reached;

        public double Seconds { get; private set; }
        public double Ambient { get; private set; }
        public double Step { get; private set; }
        public bool FacingLeft { get; private set; }
        public bool Paused { get; set; }
        public bool Arriving { get; private set; }
        public Cue Target { get; private set; } = Cue.Street;
        public bool Entering => Target==Cue.Threshold;
        public bool Inside => Seconds==Duration;
        double hold;
        int Destination => Target==Cue.Rear ? Rear : Target==Cue.Paper ? Paper : Door;
        public bool InTransit => Arriving || hold>0 || Step!=Destination || Seconds!=(Entering ? Duration : 0);

        public void ResetAmbient() => Ambient=0;

        public void StartArrival()
        {
            RestorePose(false);
            Step=Entry;
            Arriving=true;
        }

        // Reissuing the same intent never resets a step. Only the last destination is kept.
        public void Enter() => Target=Cue.Threshold;
        public void Return() => Target=Cue.Street;
        public void GoToRear() => Target=Cue.Rear;
        public void GoToPaper() => Target=Cue.Paper;

        public void RestorePose(bool inside) => RestorePose(inside ? Cue.Threshold : Cue.Street);
        public void RestorePose(Cue stop)
        {
            Target=stop;
            Step=Destination;
            Seconds=Entering ? Duration : 0;
            FacingLeft=stop==Cue.Rear;
            Arriving=false;
            hold=0;
        }
        internal void RestorePreview(float seconds)
        {
            RestorePose(false);
            Seconds=Math.Min(Duration,Math.Max(0,seconds));
        }

        static double Advance(double value,double goal,double unitTime,ref double dt)
        {
            double cost=Math.Abs(goal-value)*unitTime;
            if (dt>=cost) { dt-=cost; return goal; }
            double next=value+Math.Sign(goal-value)*(dt/unitTime);
            dt=0;
            return next;
        }

        public void Tick(double dt)
        {
            if (Paused || dt<=0 || double.IsInfinity(dt) || double.IsNaN(dt)) return;
            Ambient=(Ambient+dt)%10;
            if (!InTransit) return;

            // Always finish the first entrance at the door, even if a sign was tapped early.
            if (Arriving)
            {
                Step=Advance(Step,Door,StepTime,ref dt);
                if (Step!=Door) return;
                Arriving=false;
                if (Target!=Cue.Street) hold=.32;
            }
            if (hold>0)
            {
                hold=Advance(hold,0,1,ref dt);
                if (hold>0) return;
            }
            // Leave the steps before crossing the street. Carry unused time into the
            // next leg so progress is independent of the frame rate.
            if (!Entering && Seconds>0)
            {
                Seconds=Advance(Seconds,0,1,ref dt);
                if (Seconds>0) return;
            }
            if (Step!=Destination)
            {
                if (dt<=0) return;
                FacingLeft=Destination<Step;
                Step=Advance(Step,Destination,StepTime,ref dt);
                if (Step!=Destination) return;
            }
            FacingLeft=Target==Cue.Rear;
            if (Entering)
            {
                Seconds=Advance(Seconds,Duration,1,ref dt);
                if (Seconds!=Duration) return;
            }
            Reached?.Invoke(Target);
        }
    }
}
