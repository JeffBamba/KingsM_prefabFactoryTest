using System;

namespace Kings.B17
{
    // Shared distance-driven gait. The only art-specific inputs are the A2 joints.
    internal sealed class A2Stride
    {
        float oldX,oldY,turn,move,swingTime,duration,velocityX,velocityY;
        bool started,nearSwing,stepping,closing;
        B17Walk.Foot far,near,from,to;
        static float Unit(float t)=>Math.Max(0,Math.Min(1,t));
        static float Smooth(float t) {t=Unit(t);return t*t*(3-2*t);}
        static float Mix(float a,float b,float t)=>a+(b-a)*t;
        static float Length(float x,float y)=>(float)Math.Sqrt(x*x+3.61f*y*y);
        static B17Walk.Foot Plant(float x,float y,float scale,bool front) =>
            new B17Walk.Foot{X=x,Floor=y-(front ? 0 : 10*scale),Scale=scale};
        static B17Walk.Foot Rest(float x,float y,float scale,float face,bool front) =>
            Plant(x+(front ? 29 : -43)*face*scale,y,scale,front);

        public void Reset() {started=false;}
        public B17Walk Sample(float x,float y,float scale,float look,float dt,float time)
        {
            if (!started)
            {
                started=true;
                far=Rest(x,y,scale,look,false);near=Rest(x,y,scale,look,true);
                oldX=x;oldY=y;turn=look;
                nearSwing=stepping=closing=false;
                swingTime=move=velocityX=velocityY=0;
            }
            if (dt<=0) dt=0;
            float dx=x-oldX,dy=y-oldY;
            float speed=dt>0 ? Length(dx,dy)/dt : 0;
            bool walking=speed>2;
            if (dt>0)
            {
                oldX=x;oldY=y;
                turn+=Math.Max(-dt*11,Math.Min(dt*11,look-turn));
                move=Unit(move+(walking ? 7 : -5)*dt);
                velocityX=dx/dt;velocityY=dy/dt;
                if (walking && closing) {stepping=closing=false;}
                if (!stepping)
                {
                    float errorFar=Length(far.X-x+43*look*scale,far.Floor-y+10*scale);
                    float errorNear=Length(near.X-x-29*look*scale,near.Floor-y);
                    if (walking || errorFar>.1f || errorNear>.1f)
                    {
                        if (!walking) nearSwing=errorNear>errorFar;
                        else if (move<.25f) nearSwing=(near.X-far.X)*dx<0;
                        closing=!walking;
                        duration=closing ? .135f : Math.Max(.23f,Math.Min(.40f,139*scale/speed));
                        from=nearSwing ? near : far;
                        stepping=true;swingTime=0;
                    }
                }
                if (stepping)
                {
                    swingTime+=dt;
                    float t=Unit(swingTime/duration);
                    if (!walking) to=Rest(x,y,scale,look,nearSwing);
                    else
                    {
                        float lead=(1.48f-t)*duration;
                        float ahead=velocityX*lead;
                        float side=Math.Abs(velocityX)<60 ? (nearSwing ? 15 : -15)*scale : 0;
                        to=Plant(x+ahead+side,y+velocityY*lead,scale,nearSwing);
                    }
                    float arc=t>=1 ? 0 : (float)Math.Sin(Math.PI*t);
                    float swing=Smooth(t);
                    var foot=new B17Walk.Foot{
                        X=Mix(from.X,to.X,swing),Floor=Mix(from.Floor,to.Floor,swing),
                        Scale=Mix(from.Scale,to.Scale,swing),
                        Lift=from.Lift*(1-swing)+arc*arc*scale*(closing ? 9 : 34),
                        Roll=arc*(.10f+.34f*(float)Math.Cos(Math.PI*t))*(closing ? .3f : 1)
                    };
                    if (nearSwing) near=foot; else far=foot;
                    if (t>=1) {stepping=false;nearSwing=!nearSwing;}
                }
            }
            float phase=stepping ? Unit(swingTime/duration) : 0;
            float wave=(float)Math.Sin(phase*Math.PI);
            float arms=(float)Math.Cos(phase*Math.PI)*(nearSwing ? -1 : 1);
            float breath=(float)Math.Sin(time*Math.PI*.8);
            float rise=move*(16-13*wave*wave)+(1-move)*2.1f*breath;
            return new B17Walk{
                Active=true,X=x,HipY=y+(rise-206)*scale,Scale=scale,Depth=6.27f/scale,
                Near=near,Far=far,Facing=turn,Release=1,Settle=0,
                Lean=.043f*move+.006f*breath,Swing=move*arms+(1-move)*breath*.033f
            };
        }
    }
}
