using System;
using System.Collections.Generic;
using Kings.B17;

internal static class Program
{
    static int checks;
    static void Check(bool value,string name)
    {
        if (!value) throw new InvalidOperationException(name);
        ++checks;
    }

    static bool Near(float x, float y) => Math.Abs(x-y)<.0002f;

    static bool Planted(B17Walk.Foot a, B17Walk.Foot b)
    {
        return a.Lift==0 && b.Lift==0 && Near(a.X,b.X) && Near(a.Floor,b.Floor) && Near(a.Scale,b.Scale);
    }

    static void Traverse(B17Playback p, int fps, bool outbound)
    {
        var before=p.Walk;
        int pushes=0;
        bool continuous=true, support=true, turned=false, changingHeight=false;
        for (int i=0; i<fps*B17Playback.SeatSeconds+1; i++)
        {
            if (i==fps*2)
            {
                var cursor=p.SeatProgress;
                if (outbound) p.Sit(); else p.Stand();
                p.Paused=true;
                p.Advance(3);
                Check(p.InTransit && Near(cursor,p.SeatProgress),"pausa e comandi ripetuti");
                p.Paused=false;
            }
            p.Advance(1f/fps);
            var w=p.Walk;
            float dx=(w.X-before.X)*(outbound ? -1 : 1);
            continuous &= dx>=-.002f && dx<550f/fps && Math.Abs(w.HipY-before.HipY)<290f/fps &&
                w.Scale>.9f && w.Scale<1.1f && Near(w.Depth*w.Scale,6.27f);
            support &= Planted(before.Near,w.Near) || Planted(before.Far,w.Far);
            if (before.Far.Lift==0 && w.Far.Lift>0) pushes++;
            if (before.Near.Lift==0 && w.Near.Lift>0) pushes++;
            if (w.X>1450 && w.X<1800) turned |= outbound ? w.Facing<-.99f : w.Facing>.99f;
            if (w.Settle>0 && w.Settle<1)
                changingHeight |= p.Current==(outbound ? B17Action.SittingDown : B17Action.StandingUp);
            before=w;
        }
        Check(continuous,"posizione, scala e profondità continue");
        Check(turned,"sguardo nel senso di marcia");
        Check(support && pushes==11,"undici passi con almeno un piede in appoggio");
        Check(changingHeight,"seduta o alzata al tavolo");
        Check(!p.InTransit && p.IsSeated==outbound && p.Current==B17Action.Idle &&
            (outbound ? before.X>840 && before.X<870 && before.HipY>1380 :
            Near(before.X,2590) && !before.Active),"arrivo alla posizione corretta");
    }

    static void TestRoute(int fps)
    {
        var p=new B17Playback();
        var cues=new List<B17Cue>();
        p.Cue+=cues.Add;
        p.Sit();
        Check(p.Current==B17Action.WalkingToTable && p.InTransit,"partenza");
        Traverse(p,fps,true);
        p.Sit(); p.Advance(25);
        Check(cues.Count==1 && cues[0]==B17Cue.Seated && p.IsSeated && !p.LetterPending,"attesa al tavolo");
        p.Stand();
        Check(p.Current==B17Action.StandingUp,"prima si alza");
        Traverse(p,fps,false);
        p.Stand(); p.Advance(25);
        Check(cues.Count==2 && cues[1]==B17Cue.AtCounter && !p.LetterPending,"attesa al banco");
        cues.Clear();
        p.Sit(); p.Advance(2.4f);
        var mid=p.Walk;
        Check(p.TryPlayLetter() && !p.TryPlayLetter() && p.LetterPending && !p.PlayingLetter &&
            Near(p.Walk.X,mid.X),"coda durante un passo");
        p.Advance(.4f);
        Check(p.Walk.X>mid.X && p.Current==B17Action.WalkingToCounter,"inversione a metà percorso");
        p.Sit(); p.Advance(4.1f);
        Check(p.IsSeated && !p.LetterPending && cues.Count==1 && cues[0]==B17Cue.Seated,
            "ripresa della camminata e annullamento della coda");
        cues.Clear();
        p.Stand(); p.Advance(.34f);
        float y=p.Walk.HipY;
        p.Sit(); p.Advance(.18f);
        Check(p.Walk.HipY>y && !p.IsSeated && cues.Count==0,"inversione durante l’alzata");
        p.Stand(); p.Advance(1);
        Check(p.Current==B17Action.WalkingToCounter && p.TryPlayLetter(),"ritorno già iniziato");
        p.Advance(22);
        Check(cues.Count==3 && cues[0]==B17Cue.AtCounter && cues[1]==B17Cue.LetterContact &&
            cues[2]==B17Cue.LetterFinished,"frame lungo dal tragitto alla fine della consegna");
        cues.Clear();
        p.Sit(); p.Advance(2); p.RestorePose(true); p.Stand(); p.Advance(2); p.RestorePose(false);
        Check(!p.InTransit && !p.Walk.Active && cues.Count==0,"ripristino da entrambi i tragitti");
    }

    static void RunAt(int fps)
    {
        var p=new B17Playback();
        var cues=new List<B17Cue>();
        p.Cue+=cues.Add;
        float dt=1f/fps;
        bool cleanIdle=true;
        for (int i=0;i<35*fps;i++)
        {
            p.Advance(dt);
            cleanIdle &= p.Current==B17Action.Idle && !p.LetterPending && p.CounterTime<1.51f;
        }
        Check(cleanIdle && cues.Count==0 && Near(p.IdleTime,5),"idle senza pergamena");
        p.Sit(); p.Advance(.22f);
        Check(p.SeatProgress>0 && !p.IsSeated,"seduta intermedia");
        p.Stand(); p.Advance(1);
        Check(p.SeatProgress==0 && cues.Count==1 && cues[0]==B17Cue.AtCounter,"inversione");
        p.Sit(); p.Advance(B17Playback.SeatSeconds);
        Check(p.IsSeated && cues[1]==B17Cue.Seated,"seduto");
        cues.Clear();
        float start=p.IdleTime;
        Check(p.TryPlayLetter() && !p.TryPlayLetter(),"una sola richiesta in coda");
        p.Advance(.3f);
        Check(!p.PlayingLetter && p.LetterPending,"rientro al banco");
        p.Advance(B17Playback.SeatSeconds-.4f);
        Check(p.Current==B17Action.WalkingToCounter && p.LetterTime==0 && cues.Count==0,
            "nessuna pergamena prima del banco");
        p.Advance(.35f);
        Check(p.PlayingLetter && !p.TryPlayLetter() && Near(p.LetterTime,.25f),"nessun riavvio");
        Check(Near(p.IdleTime,(start+B17Playback.SeatSeconds+.25f)%B17Playback.LoopSeconds),"orologi indipendenti");
        p.Paused=true; p.Advance(12);
        Check(Near(p.IdleTime,(start+B17Playback.SeatSeconds+.25f)%B17Playback.LoopSeconds) && Near(p.LetterTime,.25f),"pausa");
        p.Paused=false;
        for (int i=0;i<32*fps;i++) p.Advance(dt);
        Check(cues.Count==3 && cues[0]==B17Cue.AtCounter && cues[1]==B17Cue.LetterContact &&
            cues[2]==B17Cue.LetterFinished && !p.LetterPending,"ordine e singola esecuzione");
        cues.Clear();
        p.TryPlayLetter(); p.Advance(5); p.Stand(); p.Advance(20);
        Check(cues.Count==0 && !p.LetterPending,"annullamento");
        p.TryPlayLetter(); p.Advance(5.299f);
        Check(cues.Count==0,"nessun contatto anticipato");
        p.Advance(.002f); p.Advance(.1f);
        Check(cues.Count==1 && cues[0]==B17Cue.LetterContact,"soglia di contatto");
        p.RestorePose(true); p.Advance(30);
        Check(cues.Count==1 && p.IsSeated,"ripristino senza notifiche");
        cues.Clear();
        p.PreviewLetter(5.3f); p.Advance(7);
        Check(p.Paused && Near(p.IdleTime,5.3f) && Near(p.LetterTime,5.3f) && cues.Count==0,"anteprima");
        p.Paused=false; p.Advance(6);
        Check(cues.Count==1 && cues[0]==B17Cue.LetterFinished,"ripresa dopo anteprima");
        cues.Clear();
        p.TryPlayLetter(); p.Advance(11);
        Check(cues.Count==2 && cues[0]==B17Cue.LetterContact && cues[1]==B17Cue.LetterFinished,"frame lungo");
        p.Reset(); p.Advance(-1); p.Advance(float.NaN); p.Advance(float.PositiveInfinity);
        Check(p.IdleTime==0 && !p.Paused && !p.LetterPending,"reset");
    }

    public static void Main()
    {
        foreach (int fps in new[]{24,30,60,144}) { RunAt(fps); TestRoute(fps); }
        var s=new TavernSession();
        var p=new B17Playback();
        s.PoseRequested+=sit=>{ if (sit) p.Sit(); else p.Stand(); };
        Check(!p.LetterPending && !s.HasLetter && s.Trust[0]==42,"avvio");
        s.Talk(0); p.Advance(B17Playback.SeatSeconds);
        Check(s.Seated && p.IsSeated,"comando da test");
        Check(!s.Choose(2) && !s.InDialogue && p.Current==B17Action.StandingUp,"pulsante Alzati");
        p.Advance(2);
        Check(p.Current==B17Action.WalkingToCounter && p.InTransit,"cammino dopo Alzati");
        p.Advance(B17Playback.SeatSeconds);
        Check(!p.IsSeated && !p.InTransit && !p.LetterPending && !s.HasLetter && s.Trust[0]==42,
            "rientro senza ricompense");
        s.Talk(0); p.Advance(B17Playback.SeatSeconds);
        s.Open(TavernSession.Sheet.Gazette); Check(!s.Choose(0) && !s.HasLetter,"finestra modale");
        s.Back(); Check(s.Choose(0) && p.TryPlayLetter(),"risposta di Tessa");
        p.Advance(B17Playback.SeatSeconds+B17Playback.LetterSeconds);
        Check(!s.Seated && !p.IsSeated && s.HasLetter && s.Trust[0]==44,"scambio");
        Check(s.Choose(0) && s.Trust[0]==44,"rilettura senza premio");
        s.Talk(1); p.Advance(B17Playback.SeatSeconds); Check(!s.Choose(0) && p.IsSeated && !p.LetterPending,"altro avventore");
        s.Advance(); p.Advance(B17Playback.SeatSeconds); Check(!p.IsSeated && !s.InDialogue,"uscita da seduta");
        p.TryPlayLetter(); p.Advance(30);
        Check(s.Trust[0]==44 && !s.InDialogue && s.TimeLabel=="19:40","nessun effetto di gioco dal prefab");
        Console.WriteLine(checks+" controlli superati");
    }
}
