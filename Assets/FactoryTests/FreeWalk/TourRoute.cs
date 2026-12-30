namespace Kings.Factory.FreeWalk
{
    // B05 guided arrival. The B17 directed hall owns its own dialogue and choreography.
    public sealed class TourRoute
    {
        enum Step { Manual, Door, Stairs, Counter }
        Step step;
        float dwell;
        public bool Active => step!=Step.Manual;
        public void Start(){ step=Step.Door; dwell=0; }
        public void Cancel(){ step=Step.Manual; }
        public void Tick(WalkTrial trial,float dt)
        {
            // The directed hall owns entry and its immediately visible dialogue.
            if(trial.DirectedHall){Cancel();return;}
            if(!Active || trial.Paused || dt<=0)return;
            if(step==Step.Door)
            {
                if(trial.WalkingTo || trial.Entering || trial.Mode!=Phase.Free)return;
                dwell+=dt;
                if(dwell>=.75f)
                {
                    if(trial.Interact(ActionId.Door))step=Step.Stairs;
                    else Cancel();
                }
            }
            else if(step==Step.Stairs)
            {
                if(!trial.Indoors || trial.WalkingTo || trial.Entering || trial.Mode!=Phase.Free)return;
                trial.WalkToCounter();
                step=Step.Counter;
            }
            else if(!trial.WalkingTo)Cancel();
        }
    }
}
