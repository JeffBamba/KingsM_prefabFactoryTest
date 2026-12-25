using Kings.B17;
using System;

namespace Kings.Factory.FreeWalk
{
    // Floor positions and screen hits use the unletterboxed Master, with Y pointing down.
    public enum ActionId { None, Door, Paper, Rear, Tessa, Table, Musician, BackRoom, Street }
    public readonly struct Place
    {
        public readonly ActionId Id;
        public readonly string Name;
        public readonly float X,Y,Radius;
        public readonly A2Facing Look;
        public readonly float MarkX,MarkY;
        readonly float width,height;
        public Place(ActionId id,string name,float x,float y,float radius,A2Facing look,
                     float mx,float my,float w,float h)
        {
            Id=id;Name=name;X=x;Y=y;Radius=radius;Look=look;
            MarkX=mx;MarkY=my;width=w;height=h;
        }
        public bool Hit(float x,float y) =>
            Math.Abs(x-MarkX)<=width*.5f && Math.Abs(y-MarkY)<=height*.5f;
    }

    public sealed class WalkMap
    {
        public readonly struct Section
        {
            public readonly float X,Back,Front;
            public Section(float x,float back,float front) { X=x;Back=back;Front=front; }
        }

        public readonly string Name;
        public readonly Place[] Places;
        readonly Section[] slices;
        readonly float size,baseline;
        public float Min => slices[0].X;
        public float Max => slices[slices.Length-1].X;
        public WalkMap(string name,float scale,float baseY,Section[] floor,Place[] spots)
        {
            Name=name;size=scale;baseline=baseY;slices=floor;Places=spots;
            if (floor.Length<2) throw new ArgumentException("Floor");
            for (int i=0;i<floor.Length;i++)
                if (floor[i].Back>=floor[i].Front || (i>0 && floor[i-1].X>=floor[i].X))
                    throw new ArgumentException("Floor order");
            foreach (var p in spots)
                if (p.X<Min || p.X>Max || ClampY(p.X,p.Y)!=p.Y || p.Radius<=0)
                    throw new ArgumentException("Unreachable "+p.Id);
        }

        public static float Clamp(float x,float min,float max) => x<min ? min : x>max ? max : x;
        public float ScaleAt(float y) => Clamp(size+(y-baseline)*.00053f,size-.09f,size+.22f);
        public void Limits(float x,out float back,out float front)
        {
            int j=1;
            while(j<slices.Length-1 && x>slices[j].X) j++;
            var l=slices[j-1];var r=slices[j];
            float f=Clamp((x-l.X)/(r.X-l.X),0,1);
            back=l.Back+(r.Back-l.Back)*f;
            front=l.Front+(r.Front-l.Front)*f;
        }
        public float ClampY(float x,float y)
        {
            Limits(x,out float back,out float front);
            return Clamp(y,back,front);
        }
        public float Fraction(float x,float y)
        {
            Limits(x,out float back,out float front);
            return Clamp((y-back)/(front-back),0,1);
        }
        public float YAt(float x,float ratio)
        {
            Limits(x,out float back,out float front);
            return back+(front-back)*Clamp(ratio,0,1);
        }
        public static float DistanceSquared(float x,float y)
        {
            y*=1.7f;
            return x*x+y*y;
        }
        public Place Find(ActionId id)
        {
            foreach(var p in Places) if(p.Id==id) return p;
            return default;
        }
        public Place Nearest(float x,float y)
        {
            Place best=default;
            float closest=float.MaxValue;
            foreach(var p in Places)
            {
                float d=DistanceSquared(p.X-x,p.Y-y);
                if (d<=p.Radius*p.Radius && d<closest) {best=p;closest=d;}
            }
            return best;
        }
        public Place Hit(float x,float y)
        {
            foreach(var p in Places) if(p.Hit(x,y)) return p;
            return default;
        }

        // Traverse in front of the occupied table, the two passers-by and the trough.
        public static readonly WalkMap Facade=new WalkMap("Facciata della Taverna",.80f,1680,
            new[]{
                new Section(145,1640,2020),new Section(375,1700,2010),new Section(576,1686,2010),
                new Section(810,1718,2020),new Section(1340,1718,2030),new Section(1580,1650,2030),
                new Section(1740,1634,2040),new Section(1940,1650,2040),new Section(2090,1734,2040),
                new Section(2390,1734,2040),new Section(2592,1684,2040),new Section(2830,1748,2040),
                new Section(3100,1748,2020),new Section(3675,1728,2000)
            },
            new[]{
                new Place(ActionId.Rear,"Retro della Taverna",576,1714,278,A2Facing.N,548,1390,380,505),
                new Place(ActionId.Door,"Entra in Taverna",1750,1660,288,A2Facing.N,1820,1310,396,612),
                new Place(ActionId.Paper,"Leggi il Gazzettino",2592,1700,285,A2Facing.NE,2700,1340,500,504)
            });

        // The tall table at the left is a foreground occluder. Stop behind it.
        // Narrow the lane near the bar stool and casks. Leave room to pass the front.
        public static readonly WalkMap Room=new WalkMap("Sala della Taverna",1,1499,
            new[]{
                new Section(770,1430,1490),new Section(899,1420,1530),new Section(1210,1430,1565),
                new Section(1420,1405,1710),new Section(1850,1400,1810),new Section(2160,1440,1760),
                new Section(2280,1490,1720),new Section(2470,1450,1710),new Section(2590,1440,1695),
                new Section(2820,1480,1680),new Section(3170,1510,1660),new Section(3510,1450,1590),
                new Section(3640,1440,1550)
            },
            new[]{
                new Place(ActionId.Musician,"Ascolta il menestrello",775,1450,110,A2Facing.NW,660,1210,280,300),
                new Place(ActionId.Table,"Siediti al tavolo",899,1466,142,A2Facing.E,957,1414,700,245),
                new Place(ActionId.Tessa,"Parla con Tessa",2590,1499,268,A2Facing.NE,2890,1115,365,376),
                new Place(ActionId.BackRoom,"Retrobottega",3520,1492,216,A2Facing.NE,3605,1130,350,600),
                new Place(ActionId.Street,"Torna alla facciata",1800,1770,215,A2Facing.S,1800,1880,430,185)
            });
    }
}
