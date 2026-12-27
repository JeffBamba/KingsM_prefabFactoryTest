using System;
using System.IO;
using Kings.Factory.Actors;
using UnityEngine;
using Object=UnityEngine.Object;

namespace Kings.Factory.FreeWalk
{
    // Geometry and its projector are ordinary saved prefab objects. Only the
    // animated shader state and foreground pass live for the duration of a visit.
    [DisallowMultipleComponent]
    public sealed class B17SalaA : MonoBehaviour
    {
        public Transform volumi;
        public Material proiezione;
        public Transform[] clienti;
        public Transform finestraOvest,finestraEst,boccale;
        [Range(0,2)] public float fumoD=1,correnteD=1;
        [Range(.5f,2)] public float ritmo=1.38f;
        [Range(0,1)] public float ampiezza=.48f;
        public bool miniatura=true;

        public void Check()
        {
            if(!volumi || !proiezione || !proiezione.shader || !finestraOvest || !finestraEst ||
               !boccale || clienti==null || clienti.Length!=30 || Array.Exists(clienti,t=>!t))
                throw new InvalidDataException("B17 · riferimenti della sala A incompleti.");
            foreach(var key in new[]{"_MainTex","_Mask","_Tray","_Mug","_Hud","_Clean"}){
                var tex=proiezione.GetTexture(key);
                if(!tex || ((key=="_MainTex" || key=="_Mask") && (tex.width!=3840 || tex.height!=2160)))
                    throw new InvalidDataException("B17 · controlla la texture "+key);
            }
            if(proiezione.GetFloat("_Project")<.5f || volumi.GetComponentsInChildren<MeshFilter>(true).Length==0)
                throw new InvalidDataException("B17 · proiezione o geometria mancante.");
        }

        public void Verify(B17SalaA other)
        {
            other.Check();
            if(proiezione!=other.proiezione || fumoD!=other.fumoD || correnteD!=other.correnteD ||
               ampiezza!=other.ampiezza || ritmo!=other.ritmo || miniatura!=other.miniatura)
                throw new InvalidDataException("B17 · materiali o atmosfera diversi dalla sorgente.");
            void Same(Transform a,Transform b){
                if(a.name!=b.name || a.childCount!=b.childCount || a.localPosition!=b.localPosition ||
                   a.localRotation!=b.localRotation || a.localScale!=b.localScale || a.gameObject.activeSelf!=b.gameObject.activeSelf ||
                   a.GetComponent<MeshFilter>()?.sharedMesh!=b.GetComponent<MeshFilter>()?.sharedMesh ||
                   a.GetComponent<MeshRenderer>()?.sharedMaterial!=b.GetComponent<MeshRenderer>()?.sharedMaterial)
                    throw new InvalidDataException("B17 · verifica il volume o punto "+a.name);
                for(int i=0;i<a.childCount;i++)Same(a.GetChild(i),b.GetChild(i));
            }
            Same(volumi,other.volumi);
            Same(finestraOvest,other.finestraOvest);Same(finestraEst,other.finestraEst);Same(boccale,other.boccale);
            for(int i=0;i<clienti.Length;i++)Same(clienti[i],other.clienti[i]);
        }

        public Visit Open(KMPlan data,LayerPlan plan)
        {
            Check();
            return new Visit(this,data,plan);
        }

        public sealed class Visit : IDisposable
        {
            readonly B17SalaA owner;
            readonly Material back,front;
            readonly MeshRenderer[] surfaces;
            readonly Mesh sheet;
            readonly GameObject overlay;
            readonly Vector4[] guests=new Vector4[30];
            readonly LayerEdit service;
            readonly KMPlan.Light hearth;
            readonly bool playing;
            bool clay;
            public readonly Vector2 Hand;

            static Vector4 Mark(Transform t,float phase=0)
            {
                var p=t.localPosition;
                return new Vector4(p.x*.5f,-p.y*.5f,t.gameObject.activeSelf?t.localScale.x:0,phase);
            }

            internal Visit(B17SalaA sala,KMPlan data,LayerPlan plan)
            {
                owner=sala;
                playing=Application.IsPlaying(owner.gameObject);
                service=plan[84];
                foreach(var lamp in data.lamps)if(lamp.kind==SourceKind.Hearth){hearth=lamp;break;}
                Hand=plan.Point(62,1940,1186);
                surfaces=Array.FindAll(owner.volumi.GetComponentsInChildren<MeshRenderer>(true),
                    r=>r.sharedMaterial==owner.proiezione);
                back=new Material(owner.proiezione){hideFlags=HideFlags.HideAndDontSave};
                back.SetFloat("_Live",1);
                back.SetVector("_Feet",new Vector4(-500,-500,0,0));
                if(playing)foreach(var r in surfaces)r.sharedMaterial=back;
                front=new Material(owner.proiezione){hideFlags=HideFlags.HideAndDontSave,renderQueue=3100};
                front.SetFloat("_Front",1);front.SetFloat("_Write",0);
                front.SetFloat("_Test",8);front.SetFloat("_Project",0);
                const float f=870f*3840/1182,z=2.3f,x=1920*z/f,y=1080*z/f;
                sheet=new Mesh{name="B17 · quinte A",hideFlags=HideFlags.HideAndDontSave};
                sheet.vertices=new[]{new Vector3(-x,y,z),new Vector3(x,y,z),new Vector3(x,-y,z),new Vector3(-x,-y,z)};
                sheet.uv=new[]{Vector2.zero,Vector2.right,Vector2.one,Vector2.up};
                sheet.triangles=new[]{0,1,2,2,3,0};
                overlay=new GameObject("B17 · quinte e servizio"){hideFlags=HideFlags.HideAndDontSave};
                overlay.transform.SetParent(owner.transform,false);
                overlay.transform.localPosition=Vector3.up*(1050f/870);
                overlay.AddComponent<MeshFilter>().sharedMesh=sheet;
                var render=overlay.AddComponent<MeshRenderer>();
                render.sharedMaterial=front;render.sortingOrder=210;
                render.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
            }

            public void Toggle(){clay=!clay;}

            public void Draw(float t,bool lights,bool hud,float footY)
            {
                if(overlay.activeSelf==clay)overlay.SetActive(!clay);
                back.SetFloat("_Clay",clay?1:0);
                for(int i=0;i<guests.Length;i++)guests[i]=Mark(owner.clienti[i],i*4.793f);
                var clock=new Vector4(t,owner.ritmo,owner.ampiezza,0);
                var fire=new Vector4(hearth.x/2,hearth.y/2,lights?hearth.power/1.58f:0,0);
                var haze=new Vector4(lights?owner.fumoD:0,owner.correnteD,0,0);
                // Reciprocal trip. The same 24 tray frames play forward on both legs.
                float cycle=Mathf.Repeat(service?.Clock(t)??t,20);
                bool returning=cycle>10;
                float local=returning?20-cycle:cycle;
                float u=Mathf.Clamp01((local-.97f)/4.3f),r=.055f;
                float k=(u<r?u*u/(2*r):u>1-r?1-r-(1-u)*(1-u)/(2*r):u-r/2)/(1-r);
                var p=Vector2.Lerp(new Vector2(2384,1490),new Vector2(1640,1580),k);
                if(service!=null)p=service.Map(p.x,p.y)+service.Offset(local);
                var wait=new Vector4(p.x/2,p.y/2,Mathf.Floor((returning?1-k:k)*120)%24,service?.hidden==true?0:1);
                float above=p.y>footY?1:0;
                front.SetVector("_UI",new Vector4(0,0,hud && owner.miniatura?1:0,0));
                front.SetVector("_Clock",clock);front.SetVector("_Wait",wait);
                front.SetFloat("_TrayFront",above);front.SetFloat("_Return",returning?1:0);
                back.SetVectorArray("_Guests",guests);
                back.SetVector("_Clock",clock);back.SetVector("_Wait",wait);
                back.SetFloat("_TrayFront",above);back.SetFloat("_Return",returning?1:0);
                back.SetVector("_MugAt",Mark(owner.boccale));back.SetVector("_Fire",fire);
                back.SetVector("_West",Mark(owner.finestraOvest)*(lights?1:0));
                back.SetVector("_East",Mark(owner.finestraEst)*(lights?1:0));
                back.SetVector("_Haze",haze);
                if(!playing){
                    var block=new MaterialPropertyBlock();
                    block.SetFloat("_Live",1);block.SetVectorArray("_Guests",guests);
                    block.SetVector("_Clock",clock);block.SetVector("_Wait",wait);
                    block.SetVector("_Fire",fire);block.SetVector("_Haze",haze);
                    block.SetVector("_MugAt",Mark(owner.boccale));
                    block.SetVector("_West",Mark(owner.finestraOvest));block.SetVector("_East",Mark(owner.finestraEst));
                    block.SetFloat("_TrayFront",above);block.SetFloat("_Return",returning?1:0);
                    foreach(var mr in surfaces)mr.SetPropertyBlock(block);
                }
            }

            public void Dispose()
            {
                foreach(var mr in surfaces)if(mr){
                    if(!playing)mr.SetPropertyBlock(null);
                    else if(mr.sharedMaterial==back)mr.sharedMaterial=owner.proiezione;
                }
                if(overlay)overlay.SetActive(false);
                void Release(Object item){
                    if(!item)return;
                    if(playing)Object.Destroy(item);else Object.DestroyImmediate(item);
                }
                Release(overlay);Release(sheet);Release(front);Release(back);
            }
        }
    }
}
