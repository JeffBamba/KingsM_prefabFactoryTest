using System;
using UnityEngine;
using Kings.B17;

namespace Kings.Factory.Actors
{
    // One instance per visit. Gameplay owns the floor position and all interactions.
    public sealed class Performance
    {
        public enum Action { Rest, Look, Ledger, Pipe }
        public struct Gesture
        {
            public float Scan, Reach, Lift, Visible, Puff, Drift, Dip;
            public bool Smoking, Authored;
            public float TakeTime;
            public A2Facing Facing;
        }
        public sealed class Guest
        {
            public float Seconds, Attention, Nod, Follow;
            internal float wait,hold,offset;
            internal bool watching;
            public bool Outward {get;private set;}
            public float Turning {get;private set;}
            float sideChange;
            internal void Invite(float delay,float duration)
            {
                wait=delay;hold=duration;watching=true;offset=0;
            }
            internal void Advance(float dt,bool near,float x,float t,float pace,int i)
            {
                if(!near)watching=false;
                if(watching)
                {
                    if(wait>0)wait-=dt;
                    else {offset+=dt;if(offset>=hold)watching=false;}
                }
                bool attend=watching && wait<=0;
                Attention=Approach(Attention,attend?1:0,dt/(attend ? .33f:.47f));
                float a=Ease(Attention);
                Nod=a*(.78f*Pulse(offset,.13f,.29f,.31f,.54f)+.21f*Mathf.Sin(3.2f*offset+i));
                Follow+=Mathf.Clamp(x-Follow,-dt*4,dt*4);
                // Follow across the individual seat, with hysteresis at the centre of the glance.
                float outside=(i%2==0?-Follow:Follow)-.38f;
                bool turn=outside>(Outward?-.115f:.115f);
                sideChange=Approach(sideChange,turn?1:0,dt/.19f);
                Outward=sideChange>=.5f;
                Turning=4*sideChange*(1-sideChange);
                Nod+=.52f*Turning*a;
                // The whole actor, drink included, winds down at the same rate.
                Seconds+=dt*pace*(1-a)*(1+.17f*Mathf.Sin(t*2.35f+i*1.25f)+.10f*Mathf.Sin(t*.85f+i*2));
            }
            public float Weight => Ease(Attention);
            public float Face => Ease((Attention-.3f)/.5f);
        }
        sealed class Table
        {
            bool near;
            float dwell,cooldown;
            int visit;
            public void Step(float dt,float t,float dx,float dy,bool allow,Guest a,Guest b,int idx,float rate)
            {
                float distance=dx*dx+dy*dy;
                bool inside=allow && distance<(near?1.54f:1);
                cooldown=Mathf.Max(0,cooldown-dt);
                if(!inside){near=false;dwell=0;}
                else if(!near)
                {
                    dwell+=dt;
                    if(dwell>=.18f && cooldown<=0)
                    {
                        near=true;cooldown=4.8f;
                        float z=LightRhythm.Hash(++visit*83+idx*149+13);
                        bool left=dx<-.18f || (dx<.18f && z<.5f);
                        (left?a:b).Invite(.03f+.08f*z,2.1f+.8f*z);
                        (left?b:a).Invite(.25f+.26f*z,1.3f+1.1f*(1-z));
                    }
                }
                a.Advance(dt,near,Mathf.Clamp(dx,-1,1),t,rate,idx);
                b.Advance(dt,near,Mathf.Clamp(dx,-1,1),t,rate*.95f,idx+1);
            }
        }
        public readonly Guest[] Guests={new Guest(),new Guest(),new Guest(),new Guest()};
        readonly Table first=new Table(),second=new Table();
        public readonly bool Interior;
        public float ServiceTime {get;private set;}
        public float StreetTime {get;private set;}
        public float WalkerTime {get;private set;}
        public float TownTime {get;private set;}
        public float WindTime {get;private set;}
        public Action Current {get;private set;}
        public Gesture Idle {get;private set;}
        public const float RelaxDuration=8f,WaitDuration=16f;
        readonly bool takes;
        A2Facing direction;

        // The 2D comparison still uses its own arm and prop quads. On the FBX
        // the search, pouch, pipe and head are already part of the take.
        public Gesture RigIdle
        {
            get
            {
                if(!Idle.Authored)return Idle;
                var g=new Gesture {Authored=true,TakeTime=elapsed,Smoking=Current==Action.Pipe,Facing=direction};
                if(g.Smoking)
                {
                    float t=elapsed;
                    g.Drift=Mathf.Clamp01((t<10.5f?t-8.50f:t-11.13f)/1.3f);
                    g.Puff=Pulse(t,8.50f,8.82f,9.12f,9.80f)+Pulse(t,11.13f,11.45f,11.78f,12.43f);
                    g.Visible=g.Puff;
                }
                return g;
            }
        }
        // Il 03 usa i gesti del banco di prova e conserva i tempi di relax e attesa.
        public Gesture MerchantIdle
        {
            get
            {
                var g=Idle;
                if(g.Authored)
                {
                    g.TakeTime=elapsed;
                    if(g.Smoking)
                    {
                        var take=RigIdle;
                        g.Puff=take.Puff;
                        g.Drift=take.Drift;
                    }
                }
                return g;
            }
        }
        float delay=2.2f,elapsed,oldX,oldY;
        int choice,attending;
        bool started;
        Action request;
        Gesture leaving;
        float release;
        public Performance(bool hall,float worldTime=0,bool pairedIdles=false)
        {
            Interior=hall;takes=pairedIdles;
            StreetTime=worldTime*1.23f;
            WalkerTime=worldTime*1.13f;
            TownTime=worldTime*1.38f;
            WindTime=worldTime;
            ServiceTime=worldTime*1.16f;
            if(hall)for(int j=0;j<4;j++)Guests[j].Seconds=j*1.57f;
        }
        // Preview the same gestures from the keyboard. Never enqueue actions behind gameplay.
        public void Preview(Action action){request=action;}
        public static float Ease(float x){x=Mathf.Clamp01(x);return x*x*(3-2*x);}
        public static float Pulse(float t,float a,float b,float c,float d)=>
            Ease((t-a)/(b-a))*Ease((d-t)/(d-c));
        static float Approach(float x,float target,float step)=>x+Mathf.Clamp(target-x,-step,step);
        static A2Facing Turn(A2Facing origin,int delta)=>(A2Facing)(((int)origin+delta+8)%8);
        static int Steps(A2Facing face,A2Facing goal)
        {
            int n=((int)goal-(int)face+8)%8;
            return n>4?n-8:n;
        }
        void Stand(float delta,bool free,A2Facing face)
        {
            direction=face;
            var g=new Gesture { Facing=face };
            if(Current!=Action.Rest && (!free || request!=Action.Rest))
            {
                leaving=Idle.Authored ? default : Idle;
                release=leaving.Reach>0 || Mathf.Abs(leaving.Scan)>.01f ? .165f : 0;
                Current=Action.Rest;elapsed=0;
            }
            if(!free)request=Action.Rest;
            if(release>0)
            {
                // Yield control immediately. Wind the upper layer down over the first stride.
                delay=2.2f;
                release=Mathf.Max(0,release-delta);
                float r=release/.165f;
                if(r>0)
                {
                    g=leaving;
                    g.Dip*=Ease(r);g.Scan*=Ease(r);
                    g.Reach*=Ease(r);g.Lift*=Ease((r-.21f)/.79f);
                    g.Visible*=Ease((r-.26f)/.74f);g.Puff*=Ease((r-.55f)/.45f);
                    Idle=g;return;
                }
            }
            if(!free)
            {
                elapsed=0;Current=Action.Rest;delay=2.2f+.9f*LightRhythm.Hash(choice+8);
                request=Action.Rest;Idle=g;return;
            }
            if(takes && Current!=Action.Ledger && request!=Action.Ledger)
            {
                // A new stop starts at the shared pose, with both props hidden.
                if(request!=Action.Rest || Current==Action.Rest)
                {
                    Current=request==Action.Pipe ? Action.Pipe : Action.Look;
                    elapsed=0;
                }
                request=Action.Rest;
                elapsed+=delta;
                float length=Current==Action.Pipe ? WaitDuration : RelaxDuration;
                if(elapsed>=length)
                {
                    elapsed-=length;
                    Current=Current==Action.Pipe ? Action.Look : Action.Pipe;
                }
                g.Authored=true;
            }
            else if(request!=Action.Rest || (Current==Action.Rest && (delay-=delta)<=0))
            {
                if(request!=Action.Rest)Current=request;
                else
                {
                    int slot=choice++%4;
                    Current=slot==1?Action.Ledger:slot==3?Action.Pipe:Action.Look;
                }
                request=Action.Rest;elapsed=0;
            }
            if(Current==Action.Rest){Idle=g;return;}
            if(!g.Authored)elapsed+=delta;
            float duration=Current==Action.Look?2.45f:Current==Action.Ledger?4.8f:5.35f;
            // Keep the 2D comparison on the same broad beats (F2).
            float t=g.Authored ? elapsed*duration/(Current==Action.Pipe ? WaitDuration : RelaxDuration) : elapsed;
            if(!g.Authored && t>=duration)
            {
                delay=1.6f+1.55f*LightRhythm.Hash(choice+4);
                Current=Action.Rest;Idle=g;return;
            }
            if(Current==Action.Look)
            {
                g.Scan=(choice%4==1?1:-1)*(Pulse(t,.03f,.37f,.94f,1.29f)-.86f*Pulse(t,1.24f,1.6f,2,2.42f));
                g.Dip=.25f*Pulse(t,.98f,1.19f,1.23f,1.49f);
            }
            else
            {
                bool pipe=Current==Action.Pipe;
                bool west=face==A2Facing.W || face==A2Facing.NW || face==A2Facing.SW ||
                    ((face==A2Facing.N || face==A2Facing.S) && pipe);
                var target=west ? A2Facing.W : A2Facing.E;
                int count=Steps(face,target);
                float left=duration-t;
                int changes=Math.Min(Math.Abs(count),(int)(Math.Min(t,left)/.145f));
                g.Facing=Turn(face,Math.Sign(count)*changes);
                g.Smoking=pipe;
                g.Reach=Pulse(t,.34f,.78f,duration-.76f,duration-.33f);
                g.Visible=Pulse(t,.74f,.99f,duration-1.0f,duration-.74f);
                g.Lift=Pulse(t,.8f,1.47f,duration-1.5f,duration-.82f);
                g.Dip=.67f*(g.Reach-g.Lift)+(pipe ? .06f: .75f+.16f*Mathf.Sin(t*5))*g.Lift;
                if(pipe)
                {
                    g.Puff=Pulse(t,1.76f,2.13f,2.33f,2.98f)+Pulse(t,2.98f,3.37f,3.59f,4.27f);
                    g.Drift=Mathf.Clamp01((t<2.98f?t-1.76f:t-2.98f)/1.29f);
                }
            }
            Idle=g;
        }
        public Vector2 TableA,TableB;
        public void Step(float dt,float clock,float x,float y,A2Facing facing,bool free,bool visible)
        {
            if(dt<=0)return;
            bool still=started && Math.Abs(oldX-x)+Math.Abs(oldY-y)<.01f;
            oldX=x;oldY=y;started=true;
            Stand(dt,still && free,facing);
            if(Interior)
            {
                // The two ellipses overlap near the aisle. Keep one owner until the other
                // table is appreciably closer. The previous pair still blends back out.
                float ax=(x-1445-TableA.x)/364,ay=(y-1370-TableA.y)/218,bx=(x-2040-TableB.x)/350,by=(y-1380-TableB.y)/210;
                float a=ax*ax+ay*ay,b=bx*bx+by*by;
                if(!visible || (a>1.54f && b>1.54f))attending=0;
                else if(attending==0)attending=a<=b?1:2;
                else if(a+.18f<b)attending=1;
                else if(b+.18f<a)attending=2;
                first.Step(dt,clock,ax,ay,attending==1,Guests[0],Guests[1],0,1.34f);
                second.Step(dt,clock,bx,by,attending==2,Guests[2],Guests[3],2,1.26f);
                ServiceTime+=dt*(1.16f+.065f*Mathf.Sin(clock*1.38f)+.046f*Mathf.Sin(clock*.52f));
            }
            else
            {
                first.Step(dt,clock,(x-1083-TableA.x)/372,(y-1690-TableA.y)/236,visible,Guests[0],Guests[1],0,1.42f);
                StreetTime+=dt*1.23f;
                WalkerTime+=dt*(1.13f+.09f*Mathf.Sin(clock*1.26f));
                TownTime+=dt*(1.38f+.25f*Mathf.Sin(clock*1.2f)+.14f*Mathf.Sin(clock*2.34f));
                WindTime+=dt*(1.09f+.58f*LightRhythm.Gust(clock)+.17f*Mathf.Sin(clock*.92f));
            }
        }
    }
}
