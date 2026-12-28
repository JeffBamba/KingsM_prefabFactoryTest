using System;
using System.IO;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;

namespace Kings.Factory.FreeWalk
{
    // B17 Taverna. Separate blocking test, leaving the playable B05 <> B17 pair intact.
    public sealed class C4Stage : MonoBehaviour
    {
        public Texture2D sala,quinte,miniatura,vassoio,brindisi,abito;
        public Texture2D fondoBrindisi;
        public Transform finestraOvest,finestraEst;
        [Range(0,2)] public float fumoD=1;
        [Range(0,2)] public float correnteD=1;
        public Shader composizione,mercante;
        public TextAsset walkD;
        public Transform fondale,primoPiano,partenza,arrivo,servizio,tavolo,fuoco,boccale,hud;
        public Transform bancoOstessa, cameraPoint;
        public bool versoOstessa=true;
        [Min(1)] public float raggioSvolta=200f;
        public Transform[] clienti;
        [Range(0,1)] public float ampiezza=.48f;
        [Range(.5f,2)] public float ritmo=1.38f;
        [Range(0,2)] public float intensita=1;
        public const int Frames=690;
        public const int Rate=60;
        const float Duration=Frames/(float)Rate;
        readonly string[] names={"Hips","Chest","Head","Left_UpperLeg","Left_LowerLeg","Left_Foot","Left_UpperArm","Left_LowerArm","Left_Hand","Right_UpperLeg","Right_LowerLeg","Right_Foot","Right_UpperArm","Right_LowerArm","Right_Hand"};
        readonly Transform[] bones=new Transform[15];
        readonly Quaternion[] bind=new Quaternion[15];
        readonly Vector4[] guests=new Vector4[30];
        Quaternion[] rotation;
        Vector3[] displacement;
        Vector3 hipRest;
        struct Key { public float x,y,size,yaw; public int pose; }
        readonly Key[] keys=new Key[Frames];
        Transform pivot;
        Material back,front,cloth;
        Mesh screen;
        float clock;
        bool paused;
        public Camera Eye {get;private set;}
        public bool Recording {get;set;}

        void ReadMotion()
        {
            using var reader=new BinaryReader(new MemoryStream(walkD.bytes));
            int n=reader.ReadInt32();
            if(n<1||n>Frames||reader.ReadInt32()!=Frames)throw new InvalidDataException("Walk D 1,2×");
            displacement=new Vector3[n];rotation=new Quaternion[15*n];
            float F()=>reader.ReadSingle();
            for(int i=0;i<n;++i){
                displacement[i]=new Vector3(F(),F(),F());
                for(int j=0;j<15;++j)rotation[i*15+j]=new Quaternion(F(),F(),F(),F()).normalized;
            }
            for(int i=0;i<Frames;i++){
                keys[i]=new Key{x=F(),y=F(),size=F(),yaw=F(),pose=(int)F()};
                if(keys[i].pose<0||keys[i].pose>=n)throw new InvalidDataException("Indice posa D");
            }
        }

        Material Layer(Transform node,int order)
        {
            var mat=new Material(composizione){renderQueue=order};
            mat.SetTexture("_MainTex",sala);
            mat.SetTexture("_Mask",quinte);
            mat.SetTexture("_Clean",fondoBrindisi);
            mat.SetTexture("_Hud",miniatura);
            mat.SetTexture("_Tray",vassoio);
            mat.SetTexture("_Mug",brindisi);
            mat.SetFloat("_Front",order>2500?1:0);
            node.gameObject.AddComponent<MeshFilter>().sharedMesh=screen;
            var draw=node.gameObject.AddComponent<MeshRenderer>();
            draw.sharedMaterial=mat;draw.shadowCastingMode=ShadowCastingMode.Off;draw.receiveShadows=false;
            return mat;
        }

        void Awake()
        {
            Eye=cameraPoint.gameObject.AddComponent<Camera>();
            if(!fondoBrindisi || !sala || !quinte || !finestraOvest || !finestraEst)
                throw new InvalidDataException("B17 A + D · mancano fondale, quinte, fondo del brindisi o finestre");
            if(!Eye||clienti==null||clienti.Length!=30)throw new InvalidDataException("B17 Taverna · camera o gruppi mancanti");
            Eye.orthographic=true;Eye.orthographicSize=5.4f;Eye.nearClipPlane=.1f;Eye.farClipPlane=50;
            Eye.allowHDR=false;Eye.allowMSAA=false;Eye.clearFlags=CameraClearFlags.SolidColor;
            Eye.backgroundColor=Color.black;
            ReadMotion();
            screen=new Mesh{name="B17 Taverna · proiezione fissa"};
            screen.vertices=new[]{new Vector3(-9.6f,5.4f),new Vector3(9.6f,5.4f),new Vector3(9.6f,-5.4f),new Vector3(-9.6f,-5.4f)};
            screen.uv=new[]{Vector2.zero,Vector2.right,Vector2.one,Vector2.up};
            screen.triangles=new[]{0,1,2,2,3,0};
            screen.RecalculateBounds();
            back=Layer(fondale,1000);front=Layer(primoPiano,3100);
            cloth=new Material(mercante){mainTexture=abito};
            var model=Instantiate(Resources.Load<GameObject>("B06/Mercante03"),transform,false);
            var rig=new Merchant03Rig(model,cloth,null,null);
            pivot=rig.Heading;
            var all=model.GetComponentsInChildren<Transform>(true);
            for(int i=0;i<names.Length;i++){
                bones[i]=Array.Find(all,b=>b.name==names[i]);
                if(!bones[i])throw new InvalidDataException(names[i]);
                bind[i]=Quaternion.Inverse(pivot.rotation)*bones[i].rotation;
            }
            hipRest=pivot.InverseTransformPoint(bones[0].position);
            Sample(0);
        }

        Vector2 Pixels(Transform node){
            Vector3 p=transform.InverseTransformPoint(node.position);
            return new Vector2(960+100*p.x,540-100*p.y);
        }
        static Vector4 V(Vector2 p,float a=0,float b=0)=>new Vector4(p.x,p.y,a,b);
        Vector4 Window(Transform node) =>
            V(Pixels(node),node.gameObject.activeSelf ? Mathf.Abs(node.localScale.x) : 0);

        // Reconstruct a walk on the floor, then project both feet and stature.
        // The clip's distance drives the approach, turn and final straight.
        void Approach(Vector2 from,float u,ref Vector2 p,ref float yaw,ref float scale)
        {
            Vector2 to=Pixels(bancoOstessa);
            float ratio=Mathf.Clamp(bancoOstessa.localScale.x,.1f,1f);
            float depth=(from.y-to.y)*TripoMotion.DepthRatio/ratio;
            float across=960+(to.x-960)/ratio-from.x;
            if(depth<=0 || across<=0)return; // Invalid marker, retain the lateral test.
            float radius=Mathf.Min(Mathf.Max(1f,raggioSvolta),Mathf.Min(across,depth));
            float straight=across-radius, arc=radius*Mathf.PI*.5f;
            float distance=u*(straight+arc+depth-radius);
            float turn=Mathf.Clamp01((distance-straight)/arc);
            float angle=turn*Mathf.PI*.5f;
            float x=from.x+Mathf.Min(straight,distance)+radius*Mathf.Sin(angle);
            float z=radius*(1-Mathf.Cos(angle))+Mathf.Max(0,distance-straight-arc);
            float v=Mathf.Clamp01(z/depth);
            float perspective=ratio/Mathf.Lerp(ratio,1f,v);
            p=new Vector2(960+(x-960)*perspective,Mathf.Lerp(from.y,to.y,v*perspective/ratio));
            scale*=perspective;
            // Keep the original greeting relative to the new heading.
            yaw-=keys[0].yaw*turn;
            float face=Mathf.DeltaAngle(0,bancoOstessa.localEulerAngles.y);
            yaw+=face*Mathf.SmoothStep(0f,1f,Mathf.InverseLerp(.86f,1f,v));
        }

        public void Sample(int index)
        {
            int frame=Mathf.Clamp(index,0,Frames-1);
            float t=frame/(float)Rate;
            var key=keys[frame];
            float u=(key.x-keys[0].x)/(keys[Frames-1].x-keys[0].x);
            var from=Pixels(partenza);
            var p=Vector2.Lerp(from,Pixels(arrivo),u);
            float yaw=key.yaw;
            float playerScale=partenza.localScale.x*WalkLighting.PlayerScale03(indoors:true);
            if(versoOstessa && bancoOstessa)Approach(from,u,ref p,ref yaw,ref playerScale);
            pivot.localPosition=new Vector3((p.x-960)*.01f,(540-p.y)*.01f,0);
            pivot.localRotation=Quaternion.AngleAxis(-TripoMotion.Pitch,Vector3.right)*Quaternion.AngleAxis(yaw,Vector3.up);
            pivot.localScale=Vector3.one*(key.size*.01f*playerScale);
            bones[0].position=pivot.TransformPoint(hipRest+displacement[key.pose]);
            for(int j=0;j<15;j++)
                bones[j].rotation=pivot.rotation*rotation[15*key.pose+j]*bind[j];
            for(int j=0;j<30;j++){
                var node=clienti[j];
                guests[j]=V(Pixels(node),node.gameObject.activeSelf?node.localScale.x:0,j*4.793f);
            }
            float q=Mathf.Clamp01((t-.97f)/4.3f),r=.055f;
            float k=(q<r?q*q/(2*r):q>1-r?1-r-(1-q)*(1-q)/(2*r):q-r/2)/(1-r);
            var foot=Vector2.Lerp(Pixels(servizio),Pixels(tavolo),k);
            float travel=Mathf.Clamp01(1-Mathf.Abs((t-6.95f)/1.44f));
            var lift=Mathf.SmoothStep(0,1,Mathf.Min(travel*1.6f,1));
            foot+=new Vector2(-4,2)*lift;
            back.SetVectorArray("_Guests",guests);
            back.SetVector("_Wait",V(foot,Mathf.Floor(k*120)%24,servizio.gameObject.activeSelf?1:0));
            back.SetVector("_MugAt",V(Pixels(boccale),boccale.gameObject.activeSelf?1:0));
            back.SetVector("_Fire",V(Pixels(fuoco),fuoco.gameObject.activeSelf?intensita:0));
            back.SetVector("_West",Window(finestraOvest));
            back.SetVector("_East",Window(finestraEst));
            back.SetVector("_Haze",new Vector4(fumoD,correnteD,0,0));
            back.SetVector("_Clock",new Vector4(t,ritmo,ampiezza,0));
            back.SetVector("_Feet",V(p,Mathf.Abs(playerScale)));
            front.SetVector("_Clock",new Vector4(t,ritmo,ampiezza,0));
            front.SetVector("_UI",V(Pixels(hud)-new Vector2(960,540),hud.gameObject.activeSelf?1:0));
            cloth.SetFloat("_Warm",.15f+.55f*Mathf.Exp(-Mathf.Pow((p.x-780)/240,2))+.53f*Mathf.Exp(-Mathf.Pow((p.x-1550)/240,2)));
        }
        void Update(){
            if(Recording)return;
            var kb=Keyboard.current;
            if(kb!=null && kb.spaceKey.wasPressedThisFrame)paused=!paused;
            if(kb!=null && kb.rKey.wasPressedThisFrame)clock=0;
            else if(!paused)clock=Mathf.Min(Duration,clock+Time.deltaTime);
            Sample((int)(clock*Rate));
        }
        void OnDestroy(){
            if(pivot)Destroy(pivot.gameObject);
            if(screen)Destroy(screen);
            if(back)Destroy(back);
            if(front)Destroy(front);
            if(cloth)Destroy(cloth);
        }
    }
}
