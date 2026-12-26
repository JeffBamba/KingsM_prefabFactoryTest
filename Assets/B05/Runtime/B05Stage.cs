using System;
using System.Collections.Generic;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Kings.B05
{
    // One fixed, perspective projector in Master pixel coordinates. Transparent batches
    // are emitted in painter order. Only moving batches write to the GPU after setup.
    // Optional adapter. Hosts can place the original cutouts without unpacking the atlas.
    public interface IB05Layout
    {
        void Project(Mesh mesh,Material original,Transform root);
        void Apply(int slot,Vector3[] points,Color[] colors,int start,int end);
        Material Ink(int slot,Material original);
        int Order(int slot,int original);
        double Time(int slot,double clock);
        bool Split(int slot,int count);
    }

    public sealed class B05Stage : IDisposable
    {
        #pragma warning disable 0649 // Unity JsonUtility writes these serialized fields.
        [Serializable] sealed class Layout { public int width,height; public Region[] items; }
        [Serializable] sealed class Region { public string id; public int x,y,w,h,u,v; public Box[] boxes; }
        [Serializable] sealed class Box { public int x,y,r,b; }
        #pragma warning restore 0649

        sealed class Batch
        {
            public MeshRenderer renderer;
            public Mesh mesh;
            public Vector3[] xyz;
            public Vector2[] uv;
            public Color[] rgba;
            public int index;
            public void Quad(float x,float y,float right,float bottom,float z,
                             float u,float v,float u1,float v1,Color tint)
            {
                Add(x,y,z,u,v,tint); Add(right,y,z,u1,v,tint);
                Add(right,bottom,z,u1,v1,tint); Add(x,bottom,z,u,v1,tint);
            }
            public void Add(float x,float y,float z,float u,float v,Color tint)
            {
                xyz[index]=Project(x,y,z);
                uv[index]=new Vector2(u,1-v);
                rgba[index++]=tint;
            }
            public void Commit(bool initial=false)
            {
                if (index!=xyz.Length) throw new InvalidOperationException("B05 geometry");
                mesh.vertices=xyz;
                mesh.colors=rgba;
                if (initial)
                {
                    mesh.uv=uv;
                    var tri=new int[6*index/4];
                    for (int i=0,k=0;i<index;i+=4)
                    {
                        tri[k++]=i;tri[k++]=i+1;tri[k++]=i+2;
                        tri[k++]=i;tri[k++]=i+2;tri[k++]=i+3;
                    }
                    mesh.triangles=tri;
                }
                mesh.bounds=new Bounds(new Vector3(0,0,9),new Vector3(22,14,12));
                index=0;
            }
        }

        // Focal length corresponds to vertical FOV 41.82492 degrees at a 2160px gate.
        const float Focal=870f*3840/1182;
        static Vector3 Project(float x,float y,float z) =>
            new Vector3((x-1920)*z/Focal,(1080-y)*z/Focal,z);

        readonly List<Batch> batches=new List<Batch>();
        readonly List<Material> materials=new List<Material>();
        readonly Dictionary<string,Region> regions=new Dictionary<string,Region>();
        readonly B05Location view;
        readonly Layout layout;
        readonly B05Motion motion;
        readonly bool optimized;
        readonly Batch motionBatch, hero, shadows, locals, lights, jamb;
        readonly IB05Layout edits;
        readonly Batch[] splitMotion;
        readonly Region head,tail,sheet,a2;
        readonly Material paint,ink,shade,glow;
        double lastWalk=-1,lastIdle=-1,lastStep=double.NaN;
        bool lastFacing;
        bool lastHero,lastLight,lastLocals;

        Material Make(Shader shader,Texture texture)
        {
            var mat=new Material(shader){hideFlags=HideFlags.HideAndDontSave};
            if (texture) mat.mainTexture=texture;
            materials.Add(mat);
            return mat;
        }

        Batch Create(Transform parent,string label,Material mat,int size,int order,bool animated=false)
        {
            var go=new GameObject(label){hideFlags=HideFlags.HideAndDontSave,layer=parent.gameObject.layer};
            go.transform.SetParent(parent,false);
            var mesh=new Mesh{name=label,hideFlags=HideFlags.HideAndDontSave};
            if (animated) mesh.MarkDynamic();
            go.AddComponent<MeshFilter>().sharedMesh=mesh;
            var renderer=go.AddComponent<MeshRenderer>();
            renderer.sharedMaterial=mat;
            renderer.sortingOrder=order;
            renderer.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
            renderer.receiveShadows=false;
            renderer.lightProbeUsage=UnityEngine.Rendering.LightProbeUsage.Off;
            renderer.reflectionProbeUsage=UnityEngine.Rendering.ReflectionProbeUsage.Off;
            var batch=new Batch {mesh=mesh,renderer=renderer,xyz=new Vector3[size*4],
                               uv=new Vector2[size*4],rgba=new Color[size*4]};
            batches.Add(batch);
            return batch;
        }

        public B05Stage(B05Location source,bool packed,IB05Layout design=null)
        {
            edits=design;
            view=source; optimized=packed;
            layout=JsonUtility.FromJson<Layout>(source.geometry.text);
            motion=new B05Motion(source.movement.bytes);
            foreach (var item in layout.items) regions.Add(item.id,item);
            head=regions["head"]; tail=regions["tail"]; sheet=regions["sheet"]; a2=regions["hero"];
            try
            {
                paint=Make(view.projector,view.left);
                paint.SetTexture("_Right",view.right);
                if (optimized) paint.EnableKeyword("B05_FIXED_CAMERA");
                ink=Make(view.layers,view.atlas);
                shade=Make(view.layers,view.atlas);
                shade.EnableKeyword("B05_RADIAL");
                glow=Make(view.screen,null);
                Architecture();
                if(edits!=null && edits.Split(0,3))
                {
                    Static(view.props,"Bacheca",10,8.8f,"board");
                    Static(view.props,"Tavolo",11,8.8f,"table");
                    Static(view.props,"Cavallo",12,8.8f,"horse");
                }
                else Static(view.props,"Bacheca · tavolo · cavallo",10,8.8f,"board","table","horse");
                if(edits!=null && edits.Split(3,3))
                {
                    splitMotion=new Batch[3];
                    for(int i=0;i<3;i++)splitMotion[i]=Create(view.props,"Movimento "+i,edits.Ink(i+3,ink),16,20+i,true);
                }
                else motionBatch=Create(view.props,"Coda · testa · foglio",ink,3*16,20,true);
                locals=Static(view.crowd,"Avventori · passanti · lettrice",30,8.55f,"guests","locals","reader");
                shadows=Create(view.merchant,"Ombre di contatto",shade,3,40,true);
                hero=Create(view.merchant,"A2 · busto e appoggi",ink,Hem.Length+2*(Rows.Length-1),50,true);
                jamb=Static(view.front,"Stipiti della soglia",60,7.6f,"jamb");
                Static(view.front,"Bordo dell’abbeveratoio",61,7.55f,"stone");
                lights=Create(view.effects,"Luci al crepuscolo",glow,B05Motion.Tracks-3,70,true);
                Draw(true);
            }
            catch { Dispose(); throw; }
        }

        // Trace the three gables on the projected Master. Points are in the 1280x720
        // working gate. The sky fills the roof silhouette without a second full-screen layer.
        void Architecture()
        {
            // x, ridge line y, eave y. The pitched wings recede toward the roof ridge.
            int[] xs={0,180,308,358,489,607,728,871,902,994,1280};
            int[] ridge={235,235,112,154,154,77,151,154,175,264,264};
            var m=Create(view.house,"Tetti · facciata · soglia · strada",paint,2*(xs.Length-1)+16,0);
            void Point(float x,float y,float z) => m.Add(3*x,3*y,z,x/1280,1-y/720,Color.white);
            void Slab(float x,float y,float r,float b,float z,float end)
            {
                Point(x,y,z);Point(r,y,z);Point(r,b,end);Point(x,b,end);
            }
            for (int i=1;i<xs.Length;i++)
            {
                int l=xs[i-1],r=xs[i];
                Point(l,0,14);Point(r,0,14);Point(r,ridge[i],14);Point(l,ridge[i-1],14);
                Point(l,ridge[i-1],12.2f);Point(r,ridge[i],12.2f);
                Point(r,270,10.6f);Point(l,270,10.6f);
            }
            Slab(0,270,191,512,12,12);
            Slab(191,270,410,512,10.45f,10.45f);
            Slab(410,270,483,512,10.9f,10.9f);
            Slab(483,270,732,380,10.1f,10.1f);
            Slab(483,380,558,512,10.1f,10.1f);
            Slab(558,380,655,512,11.8f,11.8f);
            Slab(655,380,732,512,10.1f,10.1f);
            Slab(732,270,838,512,10.9f,10.9f);
            Slab(838,270,991,512,10.5f,10.5f);
            Slab(991,270,1280,512,12,12);
            Slab(0,512,489,560,10.2f,9.3f);
            Slab(489,512,697,528,9.92f,9.78f);
            Slab(489,528,697,543,9.72f,9.58f);
            Slab(489,543,697,560,9.51f,9.37f);
            Slab(697,512,1280,560,10.2f,9.3f);
            Slab(0,560,1280,720,9.3f,7.9f);
            m.Commit(true);
            edits?.Project(m.mesh,paint,view.house);
        }

        Batch Static(Transform parent,string name,int order,float z,params string[] ids)
        {
            int count=0;
            foreach (var id in ids) count+=optimized ? regions[id].boxes.Length : 1;
            int Slot(string id) => id=="board"?0:id=="table"?1:id=="horse"?2:id=="jamb"?6:id=="stone"?7:-1;
            int first=Slot(ids[0]);
            var mat=ink;
            if(edits!=null && first>=0)
            {
                mat=edits.Ink(first,ink);
                order=edits.Order(first,order);
            }
            var batch=Create(parent,name,mat,count,order);
            foreach (var id in ids)
            {
                var item=regions[id];
                int start=batch.index;
                void Add(int x,int y,int r,int b) => batch.Quad(item.x+x,item.y+y,item.x+r,item.y+b,z,
                    (item.u+x)/(float)layout.width,(item.v+y)/(float)layout.height,
                    (item.u+r)/(float)layout.width,(item.v+b)/(float)layout.height,Color.white);
                if (optimized) foreach (var box in item.boxes) Add(box.x,box.y,box.r,box.b);
                else Add(0,0,item.w,item.h);
                if(Slot(id)>=0)edits?.Apply(Slot(id),batch.xyz,batch.rgba,start,batch.index);
            }
            batch.Commit(true);
            return batch;
        }

        void AtlasVertex(Batch m,Region r,float u,float v,float x,float y,float z,Color color) =>
            m.Add(x,y,z,(r.u+u)/layout.width,(r.v+v)/layout.height,color);

        // A weighted lattice leaves the poll, saddle seam, tail root and two pins stationary.
        void Deform(Region part,int track,double clock)
        {
            int slot=track==1?3:track==0?4:5;
            var target=splitMotion==null?motionBatch:splitMotion[slot-3];
            int start=target.index;
            if(edits!=null)clock=edits.Time(slot,clock);
            float cx=motion.Sample(track,0,clock),cy=motion.Sample(track,1,clock);
            float value=motion.Sample(track,2,clock);
            void Vertex(int i,int j)
            {
                float u=i*.25f*part.w,v=j*.25f*part.h,x=part.x+u,y=part.y+v;
                if (track==2)
                {
                    float curl=value*(i*.25f)*(j*j/16f);
                    x-=curl*.6f; y-=curl;
                }
                else
                {
                    float dx=x-cx,dy=y-cy;
                    float weight=track==0 ? Mathf.SmoothStep(0,1,(dx-14)/145) : Mathf.SmoothStep(0,1,dy/215);
                    float angle=weight*value;
                    float c=Mathf.Cos(angle),s=Mathf.Sin(angle);
                    x=cx+dx*c-dy*s; y=cy+dx*s+dy*c;
                }
                AtlasVertex(target,part,u,v,x,y,8.7f,Color.white);
            }
            for (int j=0;j<4;j++) for (int i=0;i<4;i++)
            {
                Vertex(i,j);Vertex(i+1,j);Vertex(i+1,j+1);Vertex(i,j+1);
            }
            edits?.Apply(slot,target.xyz,target.rgba,start,target.index);
        }

        // Both legs are behind the entire coat. Trace the curved hem to keep the red
        // fabric together instead of stretching it with the legs on the opposite stride.
        static readonly float[] Rows={285,307,330,351,380};
        static readonly Vector2[] Hem={
            new Vector2(0,260),new Vector2(23,260),new Vector2(44,272),
            new Vector2(52,269),new Vector2(84,281),new Vector2(121,286),
            new Vector2(130,271),new Vector2(137,278),new Vector2(165,266),
            new Vector2(178,260),new Vector2(242,260)
        };
        void Merchant(B05Walk walk,bool first)
        {
            var color=new Color(1,1,1,walk.Opacity);
            float scale=walk.Scale, horizontal=scale*walk.Facing;
            void Boot(bool left,int row,float u)
            {
                walk.LegVertex(left,row,u,out float x,out float y);
                AtlasVertex(hero,a2,u,Rows[row],x,y,8.1f,color);
            }
            for (int leg=0;leg<2;leg++)
            {
                bool left=leg==0;
                float lo=left ? 0 : 126,hi=left ? 126 : 242;
                for (int j=0;j<Rows.Length-1;j++)
                {
                    Boot(left,j,lo);Boot(left,j,hi);Boot(left,j+1,hi);Boot(left,j+1,lo);
                }
            }
            void Body(float u,float v)
            {
                float x=walk.X+(u-121)*horizontal,y=walk.Y+(v-374)*scale;
                AtlasVertex(hero,a2,u,v,x,y,8.1f,color);
            }
            Body(0,0);Body(242,0);Body(242,254);Body(0,254);
            for (int j=1;j<Hem.Length;j++)
            {
                var a=Hem[j-1];var b=Hem[j];
                Body(a.x,254);Body(b.x,254);Body(b.x,b.y);Body(a.x,a.y);
            }
            hero.Commit(first);
            void Shadow(float x,float y,float radius,float height,float alpha)
            {
                shadows.Quad(x-radius,y-height,x+radius,y+height,8.2f,0,0,1,1,
                    new Color(.018f,.007f,.003f,alpha*walk.Opacity));
            }
            Shadow(walk.X,walk.Y,139*scale,21*scale,.45f);
            Shadow(walk.LX,walk.LY,49*scale,10*scale,.7f*(1-walk.LiftL));
            Shadow(walk.RX,walk.RY,49*scale,10*scale,.7f*(1-walk.LiftR));
            shadows.Commit(first);
        }

        public void Draw(bool first=false)
        {
            var state=view.Playback;
            double time=state.Ambient;
            bool animate=first || time!=lastIdle;
            bool poseChanged=first || state.Seconds!=lastWalk || state.Step!=lastStep ||
                state.FacingLeft!=lastFacing || view.Hero!=lastHero;
            if (!animate && !poseChanged &&
                view.Lighting==lastLight && view.Locals==lastLocals) return;
            if (animate)
            {
                Deform(tail,1,time);Deform(head,0,time);Deform(sheet,2,time);
                if(splitMotion==null)motionBatch.Commit(first);
                else foreach(var b in splitMotion)b.Commit(first);
            }
            if (first || view.Lighting && (animate || !lastLight))
            {
                for (int i=3;i<B05Motion.Tracks;i++)
                {
                    float x=motion.Sample(i,0,time),y=motion.Sample(i,1,time),s=motion.Sample(i,2,time);
                    float w=motion.Sample(i,3,time),h=motion.Sample(i,4,time);
                    lights.Quad(x-w,y-h,x+w,y+h,7.2f,0,0,1,1,new Color(s,.46f*s,.12f*s,1));
                }
                lights.Commit(first);
            }
            if (poseChanged)
            {
                bool visible=view.Hero && !state.Inside;
                if (first || visible) Merchant(new B05Walk(state),first);
                hero.renderer.enabled=shadows.renderer.enabled=visible;
                jamb.renderer.enabled=visible && state.Seconds>=2.05;
            }
            if (first || lastLight!=view.Lighting) lights.renderer.enabled=view.Lighting;
            if (first || lastLocals!=view.Locals) locals.renderer.enabled=view.Locals;
            lastStep=state.Step;lastFacing=state.FacingLeft;
            lastLocals=view.Locals;lastHero=view.Hero;lastLight=view.Lighting;lastWalk=state.Seconds;lastIdle=time;
        }

        static void Release(Object item)
        {
            if (!item) return;
            if (Application.isPlaying) Object.Destroy(item);
            else Object.DestroyImmediate(item);
        }
        public void Dispose()
        {
            foreach (var item in batches)
            {
                if (item.renderer)
                {
                    item.renderer.enabled=false;
                    Release(item.renderer.gameObject);
                }
                Release(item.mesh);
            }
            foreach (var mat in materials) Release(mat);
            batches.Clear();materials.Clear();
        }
    }
}
