using UnityEngine;

namespace Kings.Factory.Actors
{
    // Wind and fire affect both the lit costume and the pools painted over the room.
    public enum SourceKind { Still, Hearth, Candle, Chandelier, Lantern, Window, Door }
    public static class LightRhythm
    {
        static float Signal(float t,float seed)=>
            .54f*Mathf.Sin(1.63f*t+seed+.47f*Mathf.Sin(.71f*t+seed))+
            .29f*Mathf.Sin(3.41f*t+seed*3.1f)+.17f*Mathf.Sin(6.23f*t+seed*.8f);
        public static float Value(SourceKind source,float x,float t)
        {
            float s=x*.077f;
            switch(source)
            {
                case SourceKind.Hearth:
                    return 1+.24f*Signal(t*1.52f,.45f)+.12f*Signal(t*.51f,2)+.052f*Signal(t*5,4);
                case SourceKind.Chandelier:
                    return 1+.037f*Signal(t*.76f,2)+.018f*Signal(t*2.7f,3);
                case SourceKind.Candle:
                    return 1+.105f*Signal(t*2.1f,s)+.043f*Signal(t*4.6f,s+2);
                case SourceKind.Lantern:
                    float gust=Mathf.Max(0,Signal((t-x/2500)*.62f,4));
                    return 1+.055f*Signal(t*1.6f,s)-.14f*gust*gust;
                case SourceKind.Window:
                    return 1+.017f*Signal(t*.39f,s);
                case SourceKind.Door:
                    return 1+.066f*Signal(t*.83f,1);
                default:return 1;
            }
        }
    }
}
