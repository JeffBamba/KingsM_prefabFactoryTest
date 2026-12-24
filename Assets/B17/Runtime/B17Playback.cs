using System;

namespace Kings.B17
{
    public enum B17Action { Idle, SittingDown, StandingUp, LetterExchange }
    public enum B17Cue { Seated, AtCounter, LetterContact, LetterFinished }

    // Visual state only. The host chooses the actions and owns their gameplay consequences.
    // Time on the bar rig never drives the rest of the room.
    public sealed class B17Playback
    {
        public const float LoopSeconds = 10f;
        public const float LetterSeconds = 10f;
        public const float ContactSeconds = 5.3f;
        public const float SeatSeconds = .65f;

        public event Action<B17Cue> Cue;
        public bool Paused { get; set; }
        public B17Action Current { get; private set; }
        double idle, letter;
        public float IdleTime => (float)idle;
        public float LetterTime => (float)letter;
        public float SeatProgress { get; private set; }
        public bool IsSeated => SeatProgress >= 1;
        public bool LetterPending => queued || Current == B17Action.LetterExchange;
        public bool PlayingLetter => Current == B17Action.LetterExchange;
        internal float CounterTime => PlayingLetter ? LetterTime : RestTime(IdleTime);

        bool queued;
        // The first 1.51 s of the source contain no paper. Sample a gentle, periodic nod.
        internal static float RestTime(float time) => .65f + .58f*(float)Math.Sin(time*Math.PI*.6);

        public void Sit()
        {
            queued=false;
            letter=0;
            Current=IsSeated ? B17Action.Idle : B17Action.SittingDown;
        }

        public void Stand()
        {
            queued=false;
            letter=0;
            Current=SeatProgress>0 ? B17Action.StandingUp : B17Action.Idle;
        }

        public bool TryPlayLetter()
        {
            if (LetterPending) return false;
            Stand();
            if (Current==B17Action.StandingUp) queued=true;
            else Current=B17Action.LetterExchange;
            return true;
        }

        // Use on entry, cancellation or load. No cue or action is replayed.
        public void RestorePose(bool seated)
        {
            queued=false;
            Current=B17Action.Idle;
            SeatProgress=seated ? 1 : 0;
            letter=0;
        }

        public void Reset()
        {
            RestorePose(false);
            Paused=false;
            idle=0;
        }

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
            if (Current==B17Action.SittingDown)
            {
                SeatProgress=Math.Min(1,SeatProgress+dt/SeatSeconds);
                if (IsSeated)
                {
                    Current=B17Action.Idle;
                    Cue?.Invoke(B17Cue.Seated);
                }
                return;
            }
            if (Current==B17Action.StandingUp)
            {
                float remaining=SeatProgress*SeatSeconds;
                if (dt<remaining) { SeatProgress-=dt/SeatSeconds; return; }
                SeatProgress=0;
                dt-=remaining;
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
