// Extend the shared recording sink only for this simulation. No Unity package changes.
namespace UnityEngine
{
    public readonly struct Vector4
    {
        public readonly float x,y,z,w;
        public Vector4(float a,float b,float c,float d){x=a;y=b;z=c;w=d;}
    }
    public static class MaterialMock
    {
        public static Vector4 Foot,Key,Grade;
        public static void SetVector(this Material mat,string name,Vector4 value)
        {
            switch(name)
            {
                case "_LocalLight":break;
                case "_Foot":Foot=value;break;
                case "_Key":Key=value;break;
                case "_Grade":Grade=value;break;
                default:throw new System.ArgumentException(name);
            }
        }
    }
}
