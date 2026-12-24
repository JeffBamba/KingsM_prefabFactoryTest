using System;

namespace Kings.B05
{
    // Commands accepted by the host. Completion is a cue, never a scene load.
    public sealed class B05Playback
    {
        public const double Duration = 2.8;
        public enum Cue { Threshold, Street }
        public event Action<Cue> Reached;
        public double Seconds { get; private set; }
        public double Ambient { get; private set; }
        public bool Paused { get; set; }
        public bool Entering { get; private set; }
        public bool InTransit => Seconds != (Entering ? Duration : 0);
        public bool Inside => Seconds == Duration;

        public void Enter() => Entering = true;
        public void Return() => Entering = false;
        public void RestorePose(bool inside)
        {
            Entering = inside;
            Seconds = inside ? Duration : 0;
        }
        internal void RestorePreview(float seconds)
        {
            Entering=false; Seconds=Math.Min(Duration,Math.Max(0,seconds));
        }
        public void Tick(double dt)
        {
            if (Paused || dt <= 0 || double.IsInfinity(dt) || double.IsNaN(dt)) return;
            Ambient = (Ambient + dt) % 10;
            if (!InTransit) return;
            Seconds = Entering ? Math.Min(Duration, Seconds + dt) : Math.Max(0, Seconds - dt);
            if (!InTransit) Reached?.Invoke(Entering ? Cue.Threshold : Cue.Street);
        }
    }
}
