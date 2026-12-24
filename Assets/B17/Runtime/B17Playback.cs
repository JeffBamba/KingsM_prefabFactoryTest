using System;

namespace Kings.B17
{
    public enum B17Action { Idle, SittingDown, StandingUp, LetterExchange, WalkingToTable, WalkingToCounter }
    public enum B17Cue { Seated, AtCounter, LetterContact, LetterFinished }

    // Visual state only. The host chooses the actions and owns their gameplay consequences.
    // Time on the bar rig never drives the rest of the room.
    public sealed class B17Playback
    {
        public const float LoopSeconds = 10f;
        public const float LetterSeconds = 10f;
        public const float ContactSeconds = 5.3f;
        public const float SeatSeconds = B17Walk.Duration;

        public event Action<B17Cue> Cue;
        public bool Paused { get; set; }
        public B17Action Current { get; private set; }
        double idle, letter, route;
        float returning;
        public float IdleTime => (float)idle;
        public float LetterTime => (float)letter;
        public float SeatProgress => (float)(route/SeatSeconds);
        public bool IsSeated => route>=SeatSeconds;
        public bool InTransit => ToTable || ToCounter;
        public bool LetterPending => queued || PlayingLetter;
        public bool PlayingLetter => Current==B17Action.LetterExchange;
        internal float CounterTime => PlayingLetter ? LetterTime : RestTime(IdleTime);
        internal float Returning => returning;
        internal B17Walk Walk => B17Walk.Sample(SeatProgress,returning);

        bool queued;
        bool ToTable => Current==B17Action.WalkingToTable || Current==B17Action.SittingDown;
        bool ToCounter => Current==B17Action.StandingUp || Current==B17Action.WalkingToCounter;

        // The first 1.51 s of the source contain no paper. Sample a gentle, periodic nod.
        internal static float RestTime(float time) => .65f + .58f*(float)Math.Sin(time*Math.PI*.6);

        public void Sit()
        {
            queued=false;
            letter=0;
            Current=IsSeated ? B17Action.Idle : route>=B17Walk.WalkSeconds ?
                B17Action.SittingDown : B17Action.WalkingToTable;
        }

        public void Stand()
        {
            queued=false;
            letter=0;
            Current=route<=0 ? B17Action.Idle : route>B17Walk.WalkSeconds ?
                B17Action.StandingUp : B17Action.WalkingToCounter;
        }

        public bool TryPlayLetter()
        {
            if (LetterPending) return false;
            Stand();
            if (ToCounter) queued=true;
            else Current=B17Action.LetterExchange;
            return true;
        }

        // Use on entry, cancellation or load. No cue or action is replayed.
        public void RestorePose(bool seated)
        {
            queued=false;
            Current=B17Action.Idle;
            route=seated ? SeatSeconds : 0;
            returning=seated ? 1 : 0;
            letter=0;
        }

        public void Reset()
        {
            RestorePose(false);
            Paused=false;
            idle=0;
        }

#if UNITY_EDITOR || DEVELOPMENT_BUILD
        // The A/B host aligns the ambient loop without replaying seat or letter cues.
        internal void SeekIdle(float time)
        {
            if (!Paused && Current==B17Action.Idle && time>=0 && time<LoopSeconds) idle=time;
        }
#endif

        // Explicit visual scrubbing. Seeking past the contact never synthesizes a cue.
        public void PreviewLetter(float seconds)
        {
            if (float.IsNaN(seconds) || seconds<0 || seconds>LetterSeconds)
                throw new ArgumentOutOfRangeException(nameof(seconds));
            Reset();
            Current=B17Action.LetterExchange;
            letter=idle=seconds;
            Paused=true;
        }

        internal void Advance(float dt)
        {
            if (Paused || !(dt>0) || float.IsInfinity(dt)) return;
            idle=(idle+dt)%LoopSeconds;
            if (ToTable)
            {
                returning=Math.Max(0,returning-dt/.24f);
                route=Math.Min(SeatSeconds,route+dt);
                if (IsSeated)
                {
                    Current=B17Action.Idle;
                    Cue?.Invoke(B17Cue.Seated);
                }
                else if (route>=B17Walk.WalkSeconds) Current=B17Action.SittingDown;
                return;
            }
            if (ToCounter)
            {
                returning=Math.Min(1,returning+dt/.24f);
                if (dt<route)
                {
                    route-=dt;
                    if (route<=B17Walk.WalkSeconds) Current=B17Action.WalkingToCounter;
                    return;
                }
                dt-=(float)route;
                route=returning=0;
                Current=queued ? B17Action.LetterExchange : B17Action.Idle;
                queued=false;
                Cue?.Invoke(B17Cue.AtCounter);
            }
            if (!PlayingLetter || Paused) return;
            float previous=LetterTime;
            letter=Math.Min(LetterSeconds,letter+dt);
            if (previous<ContactSeconds && LetterTime>=ContactSeconds)
                Cue?.Invoke(B17Cue.LetterContact);
            if (PlayingLetter && LetterTime>=LetterSeconds)
            {
                letter=0;
                Current=B17Action.Idle;
                Cue?.Invoke(B17Cue.LetterFinished);
            }
        }
    }
}
