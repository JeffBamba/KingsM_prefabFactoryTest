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
        p.Sit(); p.Advance(1);
        Check(p.IsSeated && cues[1]==B17Cue.Seated,"seduto");
        cues.Clear();
        float start=p.IdleTime;
        Check(p.TryPlayLetter() && !p.TryPlayLetter(),"una sola richiesta in coda");
        p.Advance(.3f);
        Check(!p.PlayingLetter && p.LetterPending,"rientro al banco");
        p.Advance(.6f);
        Check(p.PlayingLetter && !p.TryPlayLetter() && Near(p.LetterTime,.25f),"nessun riavvio");
        Check(Near(p.IdleTime,start+.9f),"orologi indipendenti");
        p.Paused=true; p.Advance(12);
        Check(Near(p.IdleTime,start+.9f) && Near(p.LetterTime,.25f),"pausa");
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
        foreach (int fps in new[]{24,30,60,144}) RunAt(fps);
        var s=new TavernSession();
        var p=new B17Playback();
        s.PoseRequested+=sit=>{ if (sit) p.Sit(); else p.Stand(); };
        Check(!p.LetterPending && !s.HasLetter && s.Trust[0]==42,"avvio");
        s.Talk(0); p.Advance(1); Check(s.Seated && p.IsSeated,"comando da test");
        s.Open(TavernSession.Sheet.Gazette); Check(!s.Choose(0) && !s.HasLetter,"finestra modale");
        s.Back(); Check(s.Choose(0) && p.TryPlayLetter(),"risposta di Tessa");
        p.Advance(15);
        Check(!s.Seated && !p.IsSeated && s.HasLetter && s.Trust[0]==44,"scambio");
        Check(s.Choose(0) && s.Trust[0]==44,"rilettura senza premio");
        s.Talk(1); p.Advance(1); Check(!s.Choose(0) && p.IsSeated && !p.LetterPending,"altro avventore");
        s.Advance(); p.Advance(1); Check(!p.IsSeated && !s.InDialogue,"uscita da seduta");
        p.TryPlayLetter(); p.Advance(30);
        Check(s.Trust[0]==44 && !s.InDialogue && s.TimeLabel=="19:40","nessun effetto di gioco dal prefab");
        Console.WriteLine(checks+" controlli superati");
    }
}
