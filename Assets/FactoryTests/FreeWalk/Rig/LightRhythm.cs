using UnityEngine;

namespace Kings.Factory.Actors
{
    public enum SourceKind { Still, Hearth, Candle, Chandelier, Lantern, Window, Door }
    public static class LightRhythm
    {
        // A reproducible schedule for animation review. No random draw depends on frame count.
        public static float Hash(int key)
        {
            unchecked
            {
                uint x=(uint)key+0x9e3779b9u;
                x=(x^(x>>16))*0x7feb352du;
                x=(x^(x>>15))*0x846ca68bu;
                return ((x^(x>>16))&0x00ffffff)*(1f/16777216);
            }
        }
        static float Signal(float t,float seed)=>
            .54f*Mathf.Sin(1.63f*t+seed+.47f*Mathf.Sin(.71f*t+seed))+
            .29f*Mathf.Sin(3.41f*t+seed*3.1f)+.17f*Mathf.Sin(6.23f*t+seed*.8f);
        public static float Gust(float t)
        {
            if(t<0)return 0;
            int k=(int)(t/5.15f);
            float local=t-5.15f*k-.31f-1.42f*Hash(k+237);
            return Performance.Pulse(local,0,.54f,.79f,2.25f+Hash(k+71));
        }
        static readonly float[] lanterns={1554,2085,456,85,1095};
        static readonly float[] candles={851,1296,2524,3077,2420,1462,2047,770};
        // One local draft at a time. Restrict its timing to the interior of its slot.
        public static float Draft(bool outdoors,float x,float t)
        {
            var set=outdoors?lanterns:candles;
            int k=(int)(t/3.65f),seed=k+(outdoors?41:83);
            int pick=(int)(Hash(seed)*set.Length);
            if(Mathf.Abs(set[pick]-x)>5)return 0;
            float age=t-k*3.65f-.21f-1.37f*Hash(seed+93);
            if(age<0 || age>1.8f)return 0;
            float bend=Performance.Pulse(age,0,.13f,.19f,.44f);
            float returnFlame=Performance.Pulse(age,.18f,.39f,.48f,.89f);
            float second=Performance.Pulse(age,.7f,.86f,1,1.63f);
            return -bend+.73f*returnFlame+(Hash(seed+11)<.55f?-.53f:.48f)*second;
        }
        public static float Value(SourceKind source,float x,float t)
        {
            float v=Sample(source,x,t);
            // Compress only the tails of a gust. Avoid both blackout and clipped white highlights.
            float high=Mathf.Max(0,v-1.31f),low=Mathf.Max(0,.70f-v);
            return v-high+low+high/(1+7*high)-low/(1+7*low);
        }
        static float Sample(SourceKind source,float x,float t)
        {
            float s=x*.077f;
            switch(source)
            {
                case SourceKind.Hearth:
                    return 1+.26f*Signal(t*1.72f,.45f)+.11f*Signal(t*.51f,2)+.066f*Signal(t*5,4)+.26f*Gust(t+1.6f);
                case SourceKind.Chandelier:return 1+.065f*Signal(t*.89f,2)+.036f*Signal(t*2.7f,3);
                case SourceKind.Candle:return 1+.14f*Signal(t*2.4f,s)+.058f*Signal(t*4.6f,s+2)+.54f*Draft(Mathf.Abs(x-1095)<5,x,t);
                case SourceKind.Lantern:return 1+.094f*Signal(t*1.75f,s)-.13f*Gust(t-x/2500)+.5f*Draft(true,x,t);
                case SourceKind.Window:return 1+.017f*Signal(t*.39f,s);
                case SourceKind.Door:return 1+.12f*Signal(t*.95f,1)+.09f*Gust(t);
                default:return 1;
            }
        }
    }
}
