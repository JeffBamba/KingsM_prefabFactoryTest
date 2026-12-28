using Kings.B17;
using Kings.Factory.Actors;
using System;

namespace Kings.Factory.FreeWalk
{
    // One motor, one interaction gate. No input polling, renderer or gameplay state here.
    public enum Phase { Free, Approach, Climb, Descend, Leaving, Panel, Letter, Sit, Seated, Rise }

    public sealed class WalkTrial
    {
        public WalkMap Map { get; private set; }
        public Phase Mode { get; private set; }
        public Place Selected { get; private set; }
        public Place Nearby => Mode==Phase.Free && !Entering && !Paused ? Map.Nearest(X,Y) : default;
        public float X { get; private set; }
        public float Y { get; private set; }
        public A2Facing Face { get; private set; }
        public float Time { get; private set; }
        public float DestinationX { get; private set; }
        public float DestinationY { get; private set; }
        public bool WalkingTo { get; private set; }
        public bool Entering { get; private set; }
        public bool Paused { get; set; }
        public bool Received { get; private set; }
        public bool Indoors => Map==roomMap;
        public int Revision { get; private set; }
        public const float ClimbTime=1.84f;
        public const float StairSeconds=1.53f;
        readonly bool tripo;
        public float Stairs => tripo ? TripoMotion.CycleSeconds : revised ? StairSeconds : ClimbTime;
        public float StartScale {get;private set;}
        public const float SeatTime=.7f;
        public const float LetterTime=10;
        public const float ExchangeAt=5.3f;
        public float Seat => Mode==Phase.Seated ? 1 : Mode==Phase.Rise ? 1-Time/SeatTime :
                               Mode==Phase.Sit ? Time/SeatTime : 0;
        float reveal;
        A2Facing? arrival;
        public bool AtMarker => arrival.HasValue && X==DestinationX && Y==DestinationY;
        public float Fade => Math.Max(reveal, Mode==Phase.Climb ? Unit((Time-Stairs+.34f)/.34f) :
                                             Mode==Phase.Leaving ? Unit(Time/.34f) : 0);
        static float Unit(float v) => WalkMap.Clamp(v,0,1);
        static float Smooth(float v) { v=Unit(v);return v*v*(3-2*v); }
        readonly bool revised;
        readonly WalkMap streetMap,roomMap;
        readonly ActorProfile streetProfile,roomProfile;
        public ActorProfile Profile => !revised ? null : Indoors ? roomProfile : streetProfile;
        public float Scale => Profile==null ? Map.ScaleAt(Y) : Profile.HeightAt(Y)/480;
        public readonly float DepthRatio;
        public WalkTrial(bool newCostume=false,bool spatial=false,WalkMap street=null,WalkMap room=null,
                         ActorProfile outside=null,ActorProfile inside=null)
        {
            streetMap=street??WalkMap.Facade; roomMap=room??WalkMap.Room;
            revised=newCostume;
            tripo=revised && spatial;
            streetProfile=outside??WalkLighting.For(false,tripo);
            roomProfile=inside??WalkLighting.For(true,tripo);
            DepthRatio=spatial ? TripoMotion.DepthRatio : 1.9f;
            Reset();
        }
        public void Reset()
        {
            Paused=Received=false;
            Spawn(streetMap,-155,1714,A2Facing.E);
            Entering=true;
            var door=Map.Find(ActionId.Door);
            Aim(door.X,door.Y,door.Look);
            reveal=0;
        }
        void Spawn(WalkMap map,float x,float y,A2Facing face)
        {
            Map=map;X=x;Y=y;Face=face;StartScale=Scale;
            Entering=WalkingTo=false;
            Selected=default;
            Switch(Phase.Free);
            reveal=1;
            Revision++;
        }
        void Switch(Phase next)
        {
            Mode=next;
            Time=0;
            if (next==Phase.Free) Selected=default;
        }
        void Aim(float x,float y,A2Facing? look=null)
        {
            arrival=look;
            DestinationX=WalkMap.Clamp(x,Map.Min,Map.Max);
            DestinationY=Map.ClampY(DestinationX,y);
            WalkingTo=true;
        }
        public void Point(float x,float y)
        {
            if (Mode!=Phase.Free || Paused || x<0 || x>3840 || y<0 || y>2160) return;
            var spot=Map.Hit(x,y);
            if (spot.Id!=ActionId.None)
            {
                if (Interact(spot.Id)) return;
                Entering=X<Map.Min;
                Aim(spot.X,spot.Y,spot.Look);
                return;
            }
            // Distant clicks only walk. Arrival never consumes a pending interaction.
            if (y<1150 && spot.Id==ActionId.None) return;
            Entering=X<Map.Min;
            Aim(x,y);
        }
        public bool Interact(ActionId requested=ActionId.None)
        {
            if (Paused) return false;
            if (Mode==Phase.Seated) { Switch(Phase.Rise);return true; }
            if (Mode!=Phase.Free) return false;
            var nearby=Nearby;
            if (nearby.Id==ActionId.None || (requested!=ActionId.None && nearby.Id!=requested)) return false;
            Selected=nearby;
            Aim(nearby.X,nearby.Y);
            Switch(Phase.Approach);
            return true;
        }

        public bool TakeLetter()
        {
            if (Paused || Mode!=Phase.Panel || Selected.Id!=ActionId.Tessa) return false;
            Switch(Phase.Letter);return true;
        }

        public void Back()
        {
            if (Paused) {Paused=false;return;}
            if (Mode==Phase.Seated) {Switch(Phase.Rise);return;}
            if (Mode==Phase.Panel || Mode==Phase.Approach || Mode==Phase.Letter)
            {
                WalkingTo=false;Switch(Phase.Free);return;
            }
            if (Mode==Phase.Free && !Entering) WalkingTo=false;
        }

        void BeginAction()
        {
            Face=Selected.Look;
            switch (Selected.Id)
            {
                case ActionId.Door: Switch(Phase.Climb);break;
                case ActionId.Street: Switch(Phase.Leaving);break;
                case ActionId.Table: Switch(Phase.Sit);break;
                default: Switch(Phase.Panel);break;
            }
        }

        void Orient(float dx,float dy)
        {
            // Recover distance in the floor plane before binning the pointer vector.
            // Ignore small corrections around a 22.5-degree boundary.
            if (Math.Abs(dx)+Math.Abs(dy)<.01f) return;
            double sector=Math.Atan2(dy*DepthRatio,dx)*4/Math.PI;
            double gap=Math.Abs(sector-(int)Face)%8;
            if (Math.Min(gap,8-gap)>.57) Face=(A2Facing)(((int)Math.Round(sector)+8)%8);
        }

        void Move(float dt,float horizontal,float vertical)
        {
            float speed=(tripo ? TripoMotion.ReferenceSpeed : revised ? 505 : 460)*StartScale;
            bool manual=horizontal!=0 || vertical!=0;
            float dx=0,dy=0;
            if (manual && X>=Map.Min)
            {
                if (Mode==Phase.Approach) Switch(Phase.Free);
                Entering=WalkingTo=false;
                float length=Math.Max(1,(float)Math.Sqrt(horizontal*horizontal+vertical*vertical));
                dx=horizontal*speed*dt/length;
                dy=vertical*speed*dt/(DepthRatio*length);
            }
            else if (WalkingTo)
            {
                float remaining=DestinationX-X;
                // Steer in the available lane instead of cutting through the table or casks.
                float newFloor=Map.YAt(X,Map.Fraction(DestinationX,DestinationY));
                float depth=newFloor-Y;
                float distance=(float)Math.Sqrt(remaining*remaining+depth*depth*DepthRatio*DepthRatio);
                if (distance<=speed*dt+.01f)
                {
                    if (arrival.HasValue) Face=arrival.Value;
                    else Orient(remaining,depth);
                    X=DestinationX;Y=DestinationY;Entering=WalkingTo=false;
                    return;
                }
                if(revised && distance<92*Scale)
                {
                    // Ease into a planted foot without changing the speed of the step cycle.
                    speed*=.22f+.78f*(float)Math.Sqrt(distance/(92*Scale));
                }
                dx=remaining*speed*dt/distance;
                dy=depth*speed*dt/distance;
            }
            else return;
            float previous=X;
            float lane=Map.Fraction(X,Y);
            X=WalkMap.Clamp(X+dx,Entering ? -155 : Map.Min,Map.Max);
            float floor=Map.YAt(X,lane);
            Y=Map.ClampY(X,floor+dy);
            // A sloping edge should not turn an eastward walk into a diagonal.
            Orient(X-previous,Y-floor);
            if (!Indoors && X>=Map.Min) Entering=false;
        }
        public void Tick(float dt,float horizontal=0,float vertical=0)
        {
            if (Paused || !(dt>0) || float.IsInfinity(dt)) return;
            StartScale=Scale;
            reveal=Math.Max(0,reveal-dt/.32f);
            Time+=dt;
            switch (Mode)
            {
                case Phase.Free: Move(dt,horizontal,vertical);break;
                case Phase.Approach:
                    // Keep the accepted action until the final short alignment completes.
                    Move(dt,0,0);
                    if (!WalkingTo) BeginAction();
                    break;
                case Phase.Climb:
                    if (Time>=Stairs)
                    {
                        EnterHall();
                    }
                    else Stair(Time/Stairs);
                    break;
                case Phase.Leaving:
                    if (Time>=.34f)
                    {
                        var door=streetMap.Find(ActionId.Door);
                        Spawn(streetMap,door.X+76,door.Y-163,A2Facing.S);
                        Switch(Phase.Descend);
                    }
                    break;
                case Phase.Descend:
                    Stair(1-Time/Stairs);
                    if (Time>=Stairs) Switch(Phase.Free);
                    break;
                case Phase.Sit:
                    if (Time>=SeatTime) Switch(Phase.Seated);
                    break;
                case Phase.Rise:
                    if (Time>=SeatTime) Switch(Phase.Free);
                    break;
                case Phase.Letter:
                    if (Time>=ExchangeAt) Received=true;
                    if (Time>=LetterTime) Switch(Phase.Panel);
                    break;
            }
        }

        public void WalkToCounter()
        {
            if(!Indoors || Mode!=Phase.Free || Paused)return;
            var tessa=Map.Find(ActionId.Tessa);
            Aim(tessa.X,tessa.Y,tessa.Look);
        }

        public void EnterHall()
        {
            if(!revised)Spawn(roomMap,1800,1595,A2Facing.S);
            else
            {
                // Walk away from the viewer, in line with the street stairs.
                // The first stance settles under the fade. Input can steer immediately.
                var entry=roomMap.Find(ActionId.Street);
                Spawn(roomMap,entry.X,roomMap.ClampY(entry.X,entry.Y+24),A2Facing.N);
                Entering=true;
                Aim(entry.X,entry.Y-220,A2Facing.N);
            }
        }

        void Stair(float t)
        {
            t=Unit(t);
            var door=streetMap.Find(ActionId.Door);
            X=door.X+76*Smooth(t);
            Y=door.Y-41*Smooth(4*t)-40*Smooth(4*t-1)-42*Smooth(4*t-2)-40*Smooth(4*t-3);
        }
    }
}
