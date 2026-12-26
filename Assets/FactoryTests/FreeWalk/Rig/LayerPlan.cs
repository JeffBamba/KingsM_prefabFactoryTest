using System;
using UnityEngine;

namespace Kings.Factory.Actors
{
    // One affine frame per edited plate. Coordinates in the original 3840 x 2160 gate.
    // Identity plates use the original math verbatim (no projection round trip).
    [Serializable]
    public sealed class LayerEdit
    {
        public int slot;
        public float xx=1,xy,yx,yy=1,dx,dy,zx,zy,dz;
        public float speed=1,phase,gain=1,radius=1;
        public bool hidden;
        public int order;
        public Material material;
        public Texture2D texture;
        public float red=1,green=1,blue=1;
        public Waypoint[] path;
        [Serializable] public struct Waypoint { public float time,x,y; }

        public float Clock(float t) => t*speed+phase;
        public Vector2 Offset(float t)
        {
            if(path==null || path.Length==0)return default;
            int k=1;
            while(k<path.Length && t>path[k].time)k++;
            var a=path[k-1];
            if(k==path.Length)return new Vector2(a.x,a.y);
            var b=path[k];
            float u=Mathf.Clamp01((t-a.time)/(b.time-a.time));
            return new Vector2(a.x+(b.x-a.x)*u,a.y+(b.y-a.y)*u);
        }
        public Vector2 Map(float x,float y) => new Vector2(xx*x+xy*y+dx,yx*x+yy*y+dy);
        public Vector2 Direction(Vector2 v) => new Vector2(xx*v.x+xy*v.y,yx*v.x+yy*v.y);
        public float Depth(float x,float y) => zx*x+zy*y+dz;
        public Vector3 Project(Vector3 p,float eye)
        {
            const float f=870f*3840/1182;
            float x=1920+p.x*f/p.z,y=1080-(p.y-eye)*f/p.z;
            var a=Map(x,y);
            float z=p.z+Depth(x,y);
            return new Vector3((a.x-1920)*z/f,eye+(1080-a.y)*z/f,z);
        }
    }

    public sealed class LayerPlan
    {
        // Slots 0–99 native plates, 100–170 street actors, 200–209 lights,
        // 300–667 projection faces. 800 is the shared player.
        public const int Limit=801;
        public Action<Mesh,Material,Transform> Projection;
        public Func<LayerEdit,Material,Material> Override;
        public bool separate;
        readonly LayerEdit[] entries=new LayerEdit[Limit];
        public LayerEdit this[int index] => entries[index];
        public LayerPlan(LayerEdit[] changes)
        {
            foreach(var e in changes)
            {
                if(e.slot<0 || e.slot>=Limit || entries[e.slot]!=null)
                    throw new ArgumentException("Canale duplicato o fuori intervallo: "+e.slot);
                entries[e.slot]=e;
            }
        }
        public bool Edited(int start,int count)
        {
            for(int i=start;i<start+count;i++)if(entries[i]!=null)return true;
            return false;
        }
        public Vector2 Point(int index,float x,float y) => entries[index]?.Map(x,y) ?? new Vector2(x,y);
    }
}
