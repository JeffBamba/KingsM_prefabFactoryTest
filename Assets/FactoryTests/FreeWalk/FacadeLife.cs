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
        readonly Strip art,light,rightBoots;
        readonly LayerPlan plan;
        readonly Strip[] actors,lamps;
        readonly GameObject crowdGroup,lightGroup;
        static GameObject Group(Transform parent,int order)
        {
            // Different transparent cutouts at identical Z require a stable order even
            // when Unity sorts by material. Reserve the original external sorting slot.
            var group=new GameObject("B05 · ordine "+order){hideFlags=HideFlags.HideAndDontSave,layer=parent.gameObject.layer};
            group.transform.SetParent(parent,false);
            group.AddComponent<SortingGroup>().sortingOrder=order;
            return group;
        }
        static void ReleaseGroup(GameObject group)
        {
            if(!group)return;
            if(Application.isPlaying)Object.Destroy(group);else Object.DestroyImmediate(group);
        }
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
            public Strip(Transform parent,string name,int order,int count,Shader shader,Texture2D atlas,LayerEdit edit=null)
            {
                go=new GameObject(name){hideFlags=HideFlags.HideAndDontSave,layer=parent.gameObject.layer};
                go.transform.SetParent(parent,false);
                mat=edit?.material ? new Material(edit.material) : new Material(shader);
                mat.hideFlags=HideFlags.HideAndDontSave;
                if(atlas && !(edit?.material))mat.mainTexture=atlas;
                if(edit?.texture)mat.mainTexture=edit.texture;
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
            public void Quad(int i,float x,float y,float w,float h,float angle,Color tint,LayerEdit edit=null,Vector2 offset=default)
            {
                const float z=7.4f,scale=z*1182/(870*3840);
                float c=Mathf.Cos(angle),s=Mathf.Sin(angle);
                var a=new Vector3((x-1920)*scale,(1080-y)*scale,z);
                var across=new Vector3(w*c*scale,-w*s*scale,0);
                var down=new Vector3(-h*s*scale,-h*c*scale,0);
                int k=i*4;
                xyz[k]=a;xyz[k+1]=a+across;xyz[k+2]=a+across+down;xyz[k+3]=a+down;
                if(edit!=null)
                {
                    for(int j=k;j<k+4;j++)
                    {
                        var v=edit.Project(xyz[j],0);
                        float unit=v.z*1182/(870*3840);
                        v.x+=unit*offset.x;v.y-=unit*offset.y;xyz[j]=v;
                    }
                    if(edit.hidden)tint=Color.clear;
                    else
                    {
                        tint.r*=edit.red;tint.g*=edit.green;tint.b*=edit.blue;
                        tint.a*=edit.gain;
                    }
                }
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
                if(!go)return;
                go.SetActive(false);
                if(Application.isPlaying){Object.Destroy(go);Object.Destroy(mesh);Object.Destroy(mat);}
                else {Object.DestroyImmediate(go);Object.DestroyImmediate(mesh);Object.DestroyImmediate(mat);}
            }
        }
        public FacadeLife(B05Location street,Texture2D atlas,LifeClip data,LayerPlan design=null)
        {
            clip=data;plan=design;
            bool Split(int start,int count)
            {
                if(plan==null)return false;
                if(plan.separate)return true;
                for(int i=start;i<start+count;i++)
                {
                    var e=plan[i];
                    if(e!=null && (e.material || e.texture))return true;
                }
                return false;
            }
            try
            {
                bool boots=plan?[110]!=null || plan?[170]!=null;
                if(boots || Split(100,clip.Parts.Length)){crowdGroup=Group(street.crowd,31);actors=new Strip[clip.Parts.Length];}
                else art=new Strip(street.crowd,"B05 · vita della strada",31,clip.Parts.Length,street.layers,atlas);
                if(Split(200,pools.Length)){lightGroup=Group(street.effects,70);lamps=new Strip[pools.Length];}
                else light=new Strip(street.effects,"B05 · lanterne e finestre",70,pools.Length,street.screen,null);
                for(int i=0;i<clip.Parts.Length;i++)
                {
                    var r=clip.Parts[i];
                    if(actors!=null)actors[i]=new Strip(crowdGroup.transform,"Strada "+i,2*i,1,street.layers,atlas,plan[100+i]);
                    float width=r.W/(float)atlas.width;
                    if(i==10 && boots)
                    {
                        // The two standing guests share a 262 px tile with a transparent gap.
                        width*=.5f;
                        rightBoots=new Strip(crowdGroup.transform,"Strada 10b",21,1,street.layers,atlas,plan[170]);
                        rightBoots.Rect(0,r.U/(float)atlas.width+width,r.V/(float)atlas.height,width,r.H/(float)atlas.height);
                    }
                    (art??actors[i]).Rect(art!=null?i:0,r.U/(float)atlas.width,r.V/(float)atlas.height,width,r.H/(float)atlas.height);
                }
                for(int i=0;i<pools.Length;i++)
                {
                    if(lamps!=null)lamps[i]=new Strip(lightGroup.transform,"Luce "+i,i,1,street.screen,null,plan[200+i]);
                    (light??lamps[i]).Rect(light!=null?i:0,0,0,1,1);
                }
            }
            catch {Dispose();throw;}
        }
        public void Draw(float time,bool effects,Performance scene)
        {
            for(int i=0;i<clip.Parts.Length;i++)
            {
                var e=plan?[100+i];
                var a=clip.Street(i,time,scene,e);var r=clip.Parts[i];
                float t=r.Group==1?scene.StreetTime:scene.WalkerTime;
                t=e?.Clock(t)??t;
                if(!r.Once && r.Frames>0)t%=r.Frames/(float)r.Hz;
                float width=a.Sx*r.W;
                if(i==10 && rightBoots!=null)
                {
                    width*=.5f;
                    rightBoots.Quad(0,a.X+width,a.Y,width,a.Sy*r.H,a.R,new Color(1,1,1,a.Alpha),plan[170]);
                    rightBoots.Flush();
                }
                (art??actors[i]).Quad(art!=null?i:0,a.X,a.Y,width,a.Sy*r.H,a.R,new Color(1,1,1,a.Alpha),e,e?.Offset(t)??default);
            }
            if(actors==null)art.Flush();else foreach(var a in actors)a.Flush();
            if(effects)for(int i=0;i<pools.Length;i++)
            {
                var p=pools[i];
                var e=plan?[200+i];
                float t=e?.Clock(time)??time;
                float px=e?.Map(p.X,p.Y).x??p.X;
                float radius=e?.radius??1;
                float gain=LightRhythm.Value(p.Kind,px,t),v=p.Intensity*gain*(e?.gain??1);
                float w=p.W*radius*(.63f+.37f*gain),h=p.H*radius*(.57f+.43f*gain);
                float offset=12*LightRhythm.Draft(true,px,t);
                if(p.Kind!=SourceKind.Window)v*=1.51f;
                (light??lamps[i]).Quad(light!=null?i:0,p.X+offset-w,p.Y-h,2*w,2*h,0,new Color(v,.46f*v,.12f*v,1),e);
            }
            if(lamps==null)light.Flush(effects);else foreach(var l in lamps)l.Flush(effects);
        }
        public void Dispose()
        {
            art?.Release();light?.Release();rightBoots?.Release();
            if(actors!=null)foreach(var a in actors)a?.Release();
            if(lamps!=null)foreach(var l in lamps)l?.Release();
            ReleaseGroup(crowdGroup);ReleaseGroup(lightGroup);
        }
    }
}
