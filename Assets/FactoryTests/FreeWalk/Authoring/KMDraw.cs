using System;
using System.Collections.Generic;
using Kings.B05;
using Kings.Factory.Actors;
using UnityEngine;
using Object=UnityEngine.Object;

namespace Kings.Factory.FreeWalk
{
    // One instance per visit. Never writes back to an asset or to the designer's transforms.
    public sealed class KMDraw : IB05Layout,IDisposable
    {
        public readonly LayerPlan plan;
        readonly KMLayout source;
        readonly List<Material> temporary=new List<Material>();
        public KMDraw(KMLayout owner,KMPlan data)
        {
            source=owner;
            plan=new LayerPlan(data.layers){Projection=Project,Override=Override,separate=!owner.runtime};
        }
        Material Copy(Material mat)
        {
            var copy=new Material(mat){hideFlags=HideFlags.HideAndDontSave};
            temporary.Add(copy);
            return copy;
        }
        Material Override(LayerEdit e,Material mat)
        {
            bool tint=e.red!=1 || e.blue!=1 || e.green!=1;
            if(!e.material && !e.texture && !tint)return mat;
            var m=Copy(e.material?e.material:mat);
            if(e.texture)m.mainTexture=e.texture;
            if(tint && m.HasProperty("_Tint"))m.SetColor("_Tint",new Color(e.red,e.green,e.blue,1));
            return m;
        }
        public Material Ink(int slot,Material original)
        {
            var e=plan[slot];
            return e==null?original:Override(e,original);
        }
        public int Order(int slot,int original) => plan[slot]!=null && plan[slot].order!=0 ? plan[slot].order:original;
        public double Time(int slot,double clock) => plan[slot]==null?clock:(clock*plan[slot].speed+plan[slot].phase)%10;
        public bool Split(int slot,int count)
        {
            if(plan.separate)return true;
            for(int i=slot;i<slot+count;i++)
                if(plan[i]!=null && (plan[i].texture || plan[i].material))return true;
            return false;
        }
        public void Apply(int slot,Vector3[] points,Color[] colors,int start,int end)
        {
            var e=plan[slot];
            if(e==null)return;
            for(int i=start;i<end;i++)
            {
                points[i]=e.Project(points[i],0);
                colors[i]=new Color(e.red,e.green,e.blue,e.hidden?0:e.gain);
            }
        }

        // Preserve the locked projector ray separately from the transformed geometry.
        // The unedited gate keeps the original fixed-camera shader and vertex stream.
        public void Project(Mesh mesh,Material original,Transform root)
        {
            if(!plan.Edited(300,source.hall?368:36))return;
            var vertices=mesh.vertices;
            var rays=new List<Vector3>(vertices);
            var triangles=mesh.triangles;
            var groups=new List<List<int>>();
            var materials=new List<Material>();
            var main=Copy(original);
            main.shader=source.proiettore;
            main.SetFloat("_Sala",source.hall?1:0);
            main.mainTexture=original.mainTexture;
            if(!source.hall)main.SetTexture("_Right",original.GetTexture("_Right"));
            var cache=new Dictionary<(Material,Texture2D),Material>();
            for(int q=0;q<vertices.Length/4;q++)
            {
                var e=plan[300+q];
                if(e!=null && e.hidden)continue;
                var m=main;
                if(e!=null)
                {
                    if(e.material || e.texture)
                    {
                        var key=(e.material,e.texture);
                        if(!cache.TryGetValue(key,out m))cache.Add(key,m=Override(e,main));
                    }
                    for(int i=q*4;i<q*4+4;i++)
                        vertices[i]=e.Project(vertices[i],source.hall?1050f/870:0);
                }
                int j=materials.IndexOf(m);
                if(j<0){j=materials.Count;materials.Add(m);groups.Add(new List<int>());}
                for(int i=q*6;i<q*6+6;i++)groups[j].Add(triangles[i]);
            }
            mesh.vertices=vertices;
            mesh.SetUVs(0,rays);
            mesh.subMeshCount=groups.Count;
            for(int j=0;j<groups.Count;j++)mesh.SetTriangles(groups[j],j,false);
            mesh.RecalculateBounds();
            foreach(var filter in root.GetComponentsInChildren<MeshFilter>(true))
                if(filter.sharedMesh==mesh)
                {
                    filter.GetComponent<MeshRenderer>().sharedMaterials=materials.ToArray();
                    return;
                }
            throw new InvalidOperationException("Proiezione senza renderer.");
        }
        public void Dispose()
        {
            foreach(var mat in temporary)
                if(Application.isPlaying)Object.Destroy(mat);else Object.DestroyImmediate(mat);
            temporary.Clear();
        }
    }
}
