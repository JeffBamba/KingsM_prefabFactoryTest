using System;
using UnityEngine;

namespace Kings.Factory.Actors
{
    // One projected mesh below the walking band. Source and destination use
    // the same camera calibration. The caller supplies the visible skin's triangles.
    public sealed class ActorShadow
    {
        readonly Mesh mesh;
        readonly Material material;
        readonly Vector3[] points;
        readonly Vector2[] tex;
        readonly Color32[] color;
        readonly int[] triangles;
        readonly float focal,eye,center;
        int n,k,last=-1;
        bool dirty;
        ActorProfile.Sample sample;
        float y,height;
        public ActorShadow(Mesh target,Material ink,float focal,float eye,float center,
                           int vertices=112,int indices=282)
        {
            mesh=target;material=ink;
            this.focal=focal; this.eye=eye; this.center=center;
            points=new Vector3[vertices];tex=new Vector2[vertices];
            color=new Color32[vertices];triangles=new int[indices];
            material.SetVector("_Grade",new Vector4(0,1,1,0));
            mesh.MarkDynamic();
        }
        public void Begin(Texture2D atlas,ActorProfile.Sample light,float ground,float stature)
        {
            if(material.mainTexture!=atlas)material.mainTexture=atlas;
            n=k=0;dirty=false;sample=light;y=ground;height=stature;
        }
        void Index(int id)
        {
            if(triangles[k]!=id)dirty=true;
            triangles[k++]=id;
        }
        // Contacts use normalized radial UVs and stay flat, even on a lifted heel.
        public void Contact(float x,float foot,float width,float radius,float opacity,float z)
        {
            int start=n;
            for(int i=0;i<4;i++)
            {
                float u=i==0 || i==3 ? 0 : 1,v=i<2 ? 0 : 1;
                points[n]=new Vector3((x+(2*u-1)*width-1920)*z/focal,
                                      eye+(center-foot-(2*v-1)*radius)*z/focal,z);
                tex[n]=new Vector2(u,v);
                color[n++]=new Color32(0,0,0,(byte)(255*Mathf.Clamp01(opacity)));
            }
            Index(start);Index(start+1);Index(start+2);
            Index(start);Index(start+2);Index(start+3);
        }
        public void Cast(Vector3[] src,Vector2[] uv,int offset,int count,int[] ids,
                         int first=0,int length=-1,int baseVertex=0)
        {
            int start=n-baseVertex;
            for(int j=offset;j<offset+count;j++)
            {
                var a=src[j];
                float ground=eye+(center-y)*a.z/focal;
                float above=Mathf.Max(0,a.y-ground);
                float t=Mathf.Clamp01(above*focal/(a.z*height));
                // Keep the sole anchored, shear towards the side away from the key.
                points[n]=new Vector3(a.x+above*sample.CastX,ground-above*sample.CastY,a.z);
                tex[n]=uv[j];
                color[n++]=new Color32(255,255,255,(byte)(255*Mathf.Clamp01(sample.Opacity*(1-.79f*t))));
            }
            int stop=length<0 ? ids.Length : first+length;
            for(int i=first;i<stop;i++)Index(start+ids[i]);
        }
        public void Commit()
        {
            // Fixed capacity, hide any unused tail on a pose change.
            for(int i=n;i<points.Length;i++)points[i]=points[0];
            mesh.vertices=points;mesh.uv=tex;mesh.colors32=color;
            if(dirty || last!=k)
            {
                Array.Clear(triangles,k,triangles.Length-k);
                mesh.triangles=triangles;
                last=k;
            }
            mesh.RecalculateBounds();
        }
    }
}
