using System;
using Kings.B05;
using Kings.Factory.Actors;
using UnityEngine;
using UnityEngine.Rendering;
using Object=UnityEngine.Object;

namespace Kings.Factory.FreeWalk
{
    // The test owns two transient passes. B05 still owns its horse, paper and occluders.
    sealed class FacadeLife : IDisposable
    {
        readonly LifeClip clip;
        readonly Strip art,light;
        readonly struct Pool
        {
            public readonly float X,Y,W,H,Intensity;
            public readonly SourceKind Kind;
            public Pool(float x,float y,float w,float h,float intensity,SourceKind kind)
            {X=x;Y=y;W=w;H=h;Intensity=intensity;Kind=kind;}
        }
        static readonly Pool[] pools={
            new Pool(1554,1218,134,168,.128f,SourceKind.Lantern),
            new Pool(2085,1215,145,169,.128f,SourceKind.Lantern),
            new Pool(1820,1362,220,171,.106f,SourceKind.Door),
            new Pool(1095,1466,86,88,.146f,SourceKind.Candle),
            new Pool(456,1580,80,100,.10f,SourceKind.Lantern),
            new Pool(85,1125,84,108,.086f,SourceKind.Lantern),
            new Pool(922,841,198,150,.055f,SourceKind.Window),
            new Pool(1814,790,222,127,.069f,SourceKind.Window),
            new Pool(2680,846,135,125,.05f,SourceKind.Window)
        };
        sealed class Strip
        {
            readonly GameObject go;
            readonly Material mat;
            readonly Mesh mesh;
            readonly Vector3[] xyz;
            readonly Vector2[] uv;
            readonly Color[] color;
            readonly int[] ids;
            readonly MeshRenderer renderer;
            bool first=true;
            public Strip(Transform parent,string name,int order,int count,Shader shader,Texture2D atlas)
            {
                go=new GameObject(name){hideFlags=HideFlags.HideAndDontSave,layer=parent.gameObject.layer};
                go.transform.SetParent(parent,false);
                mat=new Material(shader){hideFlags=HideFlags.HideAndDontSave};
                if(atlas)mat.mainTexture=atlas;
                mesh=new Mesh{name=name,hideFlags=HideFlags.HideAndDontSave};
                mesh.MarkDynamic();
                go.AddComponent<MeshFilter>().sharedMesh=mesh;
                renderer=go.AddComponent<MeshRenderer>();renderer.sharedMaterial=mat;
                renderer.sortingOrder=order;renderer.shadowCastingMode=ShadowCastingMode.Off;
                renderer.receiveShadows=false;renderer.lightProbeUsage=LightProbeUsage.Off;
                renderer.reflectionProbeUsage=ReflectionProbeUsage.Off;
                xyz=new Vector3[count*4];uv=new Vector2[xyz.Length];color=new Color[xyz.Length];
                ids=new int[count*6];
                for(int i=0;i<count;i++)
                {
                    int k=6*i,v=i*4;
                    ids[k]=ids[k+3]=v;ids[k+1]=v+1;ids[k+2]=ids[k+4]=v+2;ids[k+5]=v+3;
                }
            }
            public void Rect(int i,float u,float v,float w,float h)
            {
                int k=4*i;
                uv[k]=new Vector2(u,1-v);uv[k+1]=new Vector2(u+w,1-v);
                uv[k+2]=new Vector2(u+w,1-v-h);uv[k+3]=new Vector2(u,1-v-h);
            }
            public void Quad(int i,float x,float y,float w,float h,float angle,Color tint)
            {
                const float z=7.4f,scale=z*1182/(870*3840);
                float c=Mathf.Cos(angle),s=Mathf.Sin(angle);
                var a=new Vector3((x-1920)*scale,(1080-y)*scale,z);
                var across=new Vector3(w*c*scale,-w*s*scale,0);
                var down=new Vector3(-h*s*scale,-h*c*scale,0);
                int k=i*4;
                xyz[k]=a;xyz[k+1]=a+across;xyz[k+2]=a+across+down;xyz[k+3]=a+down;
                color[k]=color[k+1]=color[k+2]=color[k+3]=tint;
            }
            public void Flush(bool on=true)
            {
                renderer.enabled=on;
                if(!on)return;
                mesh.vertices=xyz;mesh.colors=color;
                if(first){mesh.uv=uv;mesh.triangles=ids;first=false;}
                mesh.bounds=new Bounds(new Vector3(0,0,7.4f),new Vector3(14,9,1));
            }
            public void Release()
            {
                go.SetActive(false);Object.Destroy(go);Object.Destroy(mesh);Object.Destroy(mat);
            }
        }
        public FacadeLife(B05Location street,Texture2D atlas,LifeClip data)
        {
            clip=data;
            try
            {
                art=new Strip(street.crowd,"B05 · vita della strada",31,clip.Parts.Length,street.layers,atlas);
                light=new Strip(street.effects,"B05 · lanterne e finestre",70,pools.Length,street.screen,null);
                for(int i=0;i<clip.Parts.Length;i++)
                {
                    var r=clip.Parts[i];
                    art.Rect(i,r.U/(float)atlas.width,r.V/(float)atlas.height,r.W/(float)atlas.width,r.H/(float)atlas.height);
                }
                for(int i=0;i<pools.Length;i++)light.Rect(i,0,0,1,1);
            }
            catch {Dispose();throw;}
        }
        public void Draw(float time,bool effects,Performance scene)
        {
            for(int i=0;i<clip.Parts.Length;i++)
            {
                var a=clip.Street(i,time,scene);var r=clip.Parts[i];
                art.Quad(i,a.X,a.Y,a.Sx*r.W,a.Sy*r.H,a.R,new Color(1,1,1,a.Alpha));
            }
            art.Flush();
            if(effects)for(int i=0;i<pools.Length;i++)
            {
                var p=pools[i];
                float gain=LightRhythm.Value(p.Kind,p.X,time),v=p.Intensity*gain;
                float w=p.W*(.63f+.37f*gain),h=p.H*(.57f+.43f*gain);
                float offset=12*LightRhythm.Draft(true,p.X,time);
                if(p.Kind!=SourceKind.Window)v*=1.51f;
                light.Quad(i,p.X+offset-w,p.Y-h,2*w,2*h,0,new Color(v,.46f*v,.12f*v,1));
            }
            light.Flush(effects);
        }
        public void Dispose(){art?.Release();light?.Release();}
    }
}
