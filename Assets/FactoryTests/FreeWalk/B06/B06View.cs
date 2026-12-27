using System;
using System.IO;
using System.Collections.Generic;
using Kings.Factory.Actors;
using UnityEngine;
using UnityEngine.InputSystem;
using Obj = UnityEngine.Object;

namespace Kings.Factory.FreeWalk
{
    [RequireComponent(typeof(KMLayout))]
    public sealed class B06View : MonoBehaviour, IKMView
    {
        public Texture2D figure, abito;
        public GameObject mercante;
        GameObject Model => mercante ? mercante : Resources.Load<GameObject>("B06/Mercante03");
        public Shader proiezione, sagome, tessuto;
        public TextAsset geometria;
        public const string Cache="Library/B06/0ed5c455.png";
        public event Action Dialogo;
        public event Action FineDialogo;
        Stage live;
        bool paused;
        public bool Interagisci() {
            if(paused || live==null || !live.Talk())return false;
            Dialogo?.Invoke();
            return true;
        }
        public void Check(KMLayout owner,KMPlan p) {
            if(!figure||!abito||!Model||!proiezione||!sagome||!tessuto||!geometria||
              p.floor.Length<2||p.stops.Length!=1||p.lamps.Length<1||
              JsonUtility.FromJson<World>(geometria.text).faces.Length!=178)
                throw new InvalidDataException("B06 · Controlla volumi, luce, cast e percorso.");
            if(p.floor[p.floor.Length-2].x>=p.stops[0].x || p.floor[p.floor.Length-1].x<p.stops[0].x)
                throw new InvalidDataException("B06 · Arrivo fuori percorso.");
            var layers=new LayerPlan(p.layers);
            for(int i=1;i<p.floor.Length;i++)if(p.floor[i-1].x>=p.floor[i].x)
                throw new InvalidDataException("B06 · Due punti coincidenti.");
        }
        Stage Build() {
            var owner=GetComponent<KMLayout>();
            var plan=owner.Read(); Check(owner,plan);
            var s=new Stage();
            try {s.Build(this,owner,plan);return s;}
            catch {s.Dispose();throw;}
        }
        public IDisposable Preview(KMLayout owner) {
            var s=Build();s.Draw(owner.tempoAnteprima,true);return s;
        }
        void OnEnable() {
            if(!Application.isPlaying)return;
            if(!File.Exists(Cache)) {Debug.LogWarning("B06 · Kings > Factory > B06 > Prepara originale 4K");return;}
            live=Build();live.Draw(0,false);
        }
        void OnDisable(){live?.Dispose();live=null;paused=false;}
        void Update() {
            if(live==null)return;
            var k=Keyboard.current;
            if(k!=null) {
                if(k.spaceKey.wasPressedThisFrame)paused=!paused;
                if(k.rKey.wasPressedThisFrame){paused=false;live.Reset();}
                if(k.eKey.wasPressedThisFrame)Interagisci();
            }
            var cam=Camera.main;
            if(cam){
                float scale=cam.pixelWidth/(float)cam.pixelHeight;
                cam.fieldOfView=2*Mathf.Rad2Deg*Mathf.Atan(Mathf.Max(1080,1920/scale)/Stage.F);
                if(Mouse.current!=null && Mouse.current.leftButton.wasPressedThisFrame){
                    var ray=cam.ScreenPointToRay(Mouse.current.position.ReadValue());
                    var pos=ray.GetPoint((Stage.Z-ray.origin.z)/ray.direction.z);
                    if(live.Hit(1920+pos.x*500,1080-pos.y*500))Interagisci();
                }
            }
            if(!paused && live.Advance(Time.deltaTime))FineDialogo?.Invoke();
        }
        void OnGUI(){
            if(live==null) GUI.Label(new Rect(22,20,660,30),"B06   |   Esci da Play e scegli Kings → Factory → B06 → Prepara originale 4K");
            else if(live.Ready) GUI.Label(new Rect(Screen.width/2-79,Screen.height-58,250,32),"[ E ]   Parla con l’esploratore");
        }
        [Serializable] class Face {public string name;public Vector3[] p;}
        [Serializable] class World {public Face[] faces;}

        sealed class Stage : IDisposable {
            public const float F=870f*3840/1182,Z=F*.002f;
            readonly List<Obj> owned=new List<Obj>();
            GameObject root;
            KMPlan plan;
            KMLayout owner;
            LayerPlan layers;
            B06View view;
            Material field;
            readonly Material[] actor=new Material[6];
            readonly LayerEdit[] edits=new LayerEdit[801];
            Merchant03Rig rig;
            float time, talk=-1, total, distance;
            float[] length;
            public bool Ready=>distance>=total && talk<0 && rig!=null && actor[1]!=null;
            public bool Talk(){if(!Ready)return false;talk=0;return true;}
            public bool Hit(float x,float y){var s=plan.stops[0];return Mathf.Abs(x-s.mx)<s.w/2 && Mathf.Abs(y-s.my)<s.h/2;}
            public void Reset(){time=distance=0;talk=-1;Draw(0,false);}
            public bool Advance(float dt){
                time+=dt;bool done=false;
                if(talk>=0 && (talk+=dt)>=3.4f){talk=-1;done=true;}
                Draw(time,false);return done;
            }
            T Keep<T>(T o) where T:Obj {o.hideFlags=HideFlags.HideAndDontSave;owned.Add(o);return o;}
            GameObject Child(string name){
                var o=new GameObject(name){hideFlags=HideFlags.HideAndDontSave};
                o.transform.SetParent(root.transform,false);return o;
            }
            public void Dispose(){
                if(root)root.SetActive(false);
                foreach(var o in owned)if(o){if(Application.isPlaying)Obj.Destroy(o);else Obj.DestroyImmediate(o);}
                owned.Clear();
            }
            Material Mat(Shader shader,Texture tex,LayerEdit e){
                var m=Keep(e.material?new Material(e.material):new Material(shader));
                m.mainTexture=e.texture?e.texture:tex;
                if(m.HasProperty("_Color"))m.color=new Color(e.red,e.green,e.blue,1)*new Color(e.gain,e.gain,e.gain,1);
                return m;
            }
            Transform Plate(string name,Mesh mesh,Material mat){
                mesh.RecalculateBounds();
                var o=Child(name);o.AddComponent<MeshFilter>().sharedMesh=mesh;
                var r=o.AddComponent<MeshRenderer>();r.sharedMaterial=mat;
                r.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;r.receiveShadows=false;
                return o.transform;
            }
            void Landscape(){
                if(!File.Exists(Cache))throw new FileNotFoundException("Kings → Factory → B06 → Prepara originale 4K");
                var tex=Keep(new Texture2D(2,2,TextureFormat.RGB24,false){wrapMode=TextureWrapMode.Clamp});
                if(!ImageConversion.LoadImage(tex,File.ReadAllBytes(Cache),true)||tex.width!=3840||tex.height!=2160)
                    throw new InvalidDataException("Cache 4K non valida");
                field=Mat(view.proiezione,tex,new LayerEdit());
                var faces=JsonUtility.FromJson<World>(view.geometria.text).faces;
                var v=new List<Vector3>();var rays=new List<Vector3>();
                var colors=new List<Color>();var tri=new List<int>();
                for(int i=0;i<faces.Length;i++){
                    var e=edits[300+i];if(e.hidden)continue;
                    int j=v.Count;
                    foreach(var p in faces[i].p){
                        v.Add(e.Project(p,0));
                        rays.Add(new Vector3(1920*p.z+p.x*F,1080*p.z-p.y*F,p.z));
                        colors.Add(new Color(e.red*e.gain,e.green*e.gain,e.blue*e.gain,1));
                    }
                    tri.AddRange(new[]{j,j+1,j+2,j,j+2,j+3});
                }
                var mesh=Keep(new Mesh());mesh.SetVertices(v);mesh.SetColors(colors);
                mesh.SetUVs(0,rays);mesh.SetTriangles(tri,0);
                Plate("Proiezione B06",mesh,field);
            }
            Transform Cut(int id,string name,int x,int y,int ax,int ay,int w,int h,int nx,int ny,float power=1){
                var e=edits[id];if(e.hidden)return null;
                var m=Mat(view.sagome,view.figure,e);
                bool shade=id>=10;
                m.renderQueue=e.order!=0?Mathf.Clamp(1500+e.order,1100,1990):shade?1250:1500+id;
                if(shade){m.color=new Color(1,1,1,power*owner.ombra);m.SetVector("_Pose",new Vector4(-1,0,0,0));}
                else actor[id]=m;
                int count=(nx+1)*(ny+1);
                var v=new Vector3[count];var uv=new Vector2[count];var pixel=new Vector2[count];var index=new List<int>();
                for(int b=0;b<=ny;b++)for(int a=0;a<=nx;a++){
                    int k=b*(nx+1)+a;float u=(float)a/nx,q=(float)b/ny;
                    Vector2 p=e.Map(x+w*u,y+h*q);
                    v[k]=new Vector3((p.x-1920)*.002f,(1080-p.y)*.002f,Z+e.Depth(x+w*u,y+h*q));
                    uv[k]=shade?new Vector2(u,q):new Vector2((ax+w*u)/1024,1-(ay+h*q)/1024);
                    pixel[k]=id==1?new Vector2(u*w,q*h):new Vector2(u,q);
                    if(a<nx&&b<ny)index.AddRange(new[]{k,k+1,k+nx+1,k+1,k+nx+2,k+nx+1});
                }
                var mesh=Keep(new Mesh{vertices=v,uv=uv,uv2=pixel,triangles=index.ToArray()});
                return Plate(name,mesh,m);
            }
            public void Build(B06View b,KMLayout o,KMPlan p){
                view=b;owner=o;plan=p;layers=new LayerPlan(p.layers);
                for(int i=0;i<801;i++)edits[i]=layers[i]??new LayerEdit();
                root=Keep(new GameObject("B06 · posa temporanea"));root.transform.SetParent(o.transform,false);
                Landscape();
                Cut(1,"Esploratore",1884,1236,324,36,214,320,24,36);
                Cut(2,"Segnavia",2175,1110,665,90,267,387,1,1);
                Cut(3,"Pastore",312,970,102,395,86,158,6,9);
                Cut(4,"Pecora",224,1045,424,470,91,78,6,6);
                Cut(5,"Gregge",390,1045,0,630,210,145,10,8);
                if(actor[1]!=null){edits[11]=edits[1];Cut(11,"Appoggio esploratore",1895,1524,0,0,197,47,1,1,.69f);}
                if(actor[3]!=null){edits[12]=edits[3];Cut(12,"Appoggio pastore",295,1103,0,0,95,25,1,1,.49f);}
                length=new float[p.floor.Length];
                for(int i=1;i<length.Length;i++){
                    var a=Point(i-1);var c=Point(i);
                    total+=Vector2.Distance(a,c);length[i]=total;
                }
                if(!edits[800].hidden){
                    var model=Obj.Instantiate(b.Model,root.transform,false);
                    model.hideFlags=HideFlags.HideAndDontSave;
                    var m=Mat(b.tessuto,b.abito,edits[800]);
                    rig=new Merchant03Rig(model,m,Cut(10,"Contatto",1830,1057,0,0,180,46,1,1,.75f),o);
                }
            }
            Vector2 Point(int i){
                if(i==plan.floor.Length-1)return new Vector2(plan.stops[0].x,plan.stops[0].y);
                return new Vector2(plan.floor[i].x,plan.floor[i].back+6);
            }
            float Gain(int i)=>edits[i].hidden?0:edits[i].gain;
            public void Draw(float t,bool preview){
                field.SetVector("_Wave",new Vector4(edits[6].Clock(t),edits[7].Clock(t),edits[8].Clock(t),edits[9].Clock(t)));
                field.SetVector("_Gain",new Vector4(Gain(6),Gain(7),Gain(8),Gain(9)));
                float reply=talk<0?0:Mathf.Pow(Mathf.Sin(Mathf.PI*Mathf.Clamp01((talk-1.18f)/1.44f)),2);
                for(int i=1;i<6;i++)if(actor[i])actor[i].SetVector("_Pose",new Vector4(i,edits[i].Clock(t),i==1?reply:1,0));
                if(rig==null)return;
                // Tempo dell'ingresso in secondi di animazione locali. Il gesto non accelera il paesaggio.
                var player=edits[800];
                float stride=total/Mathf.Max(1,Mathf.RoundToInt(total/(TripoMotion.StepRatio*292f*owner.scalaA2)));
                float speed=stride*TripoMotion.StepsPerMinute/60f;
                float brake=Mathf.Min(.42f,total/speed);
                float elapsed=t*player.speed;
                float end=total/speed+brake*.5f;
                float arrival=preview?1f:elapsed-end;
                float u=Mathf.Clamp01(1+arrival/brake);
                // Integrale di 1-smoothstep. Velocità continua fino a zero e arrivo esatto.
                distance=arrival>=0?total:Mathf.Min(total,speed*(elapsed-brake*u*u*u*(1-.5f*u)));
                int k=1;while(k<length.Length-1&&distance>length[k])k++;
                float f=Mathf.InverseLerp(length[k-1],length[k],distance);
                var pos=Vector2.Lerp(Point(k-1),Point(k),f);
                var loc=player.Map(pos.x,pos.y);
                rig.Draw(loc,distance/stride+Merchant03Rig.MidContact,stride,t,arrival,talk,plan.lamps[0],player);
            }
        }
    }
}
