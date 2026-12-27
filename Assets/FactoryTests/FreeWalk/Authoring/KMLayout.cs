using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Kings.Factory.Actors;
using Kings.B05;
using Kings.B17;

namespace Kings.Factory.FreeWalk
{
    // A new location supplies its presentation and checks without inheriting the
    // tavern exit, cast count or animation format. The same Inspector and export remain.
    public interface IKMView
    {
        IDisposable Preview(KMLayout owner);
        void Check(KMLayout owner,KMPlan plan);
    }

    [Serializable] public sealed class KMLesson
    {
        public string titolo,istruzioni;
        public Transform oggetto;
    }

    [Serializable] public sealed class KMPlan
    {
        [Serializable] public struct Floor { public float x,back,front; }
        [Serializable] public struct Stop
        {
            public ActionId action;
            public string label;
            public float x,y,r,mx,my,w,h;
            public A2Facing face;
        }
        [Serializable] public struct Light
        {
            public float x,y,r,power,red,green,blue,speed,phase;
            public SourceKind kind;
        }
        public Floor[] floor;
        public Stop[] stops;
        public Light[] lamps;
        public LayerEdit[] layers;
        public WalkMap Map(bool hall)
        {
            return new WalkMap(hall?"Sala della Taverna":"Facciata della Taverna",hall?1:.8f,hall?1499:1680,
                floor.Select(f=>new WalkMap.Section(f.x,f.back,f.front)).ToArray(),
                stops.Select(p=>new Place(p.action,p.label,p.x,p.y,p.r,p.face,p.mx,p.my,p.w,p.h)).ToArray());
        }
        public ActorProfile Profile(KMLayout owner,bool mercante03=false) =>
            (mercante03 && owner.hall && owner.GetComponent<B17SalaA>()
                ? WalkLighting.SalaA03 : WalkLighting.For(owner.hall,mercante03)).Customize(
                lamps.Select(l=>new ActorProfile.Lamp(l.x,l.y,l.r,l.power,l.kind,l.red,l.green,l.blue,l.speed,l.phase)).ToArray(),
                owner.ambiente,owner.ombra,owner.lunghezzaOmbra,owner.scalaA2);
    }

    [DisallowMultipleComponent]
    public sealed class KMLayout : MonoBehaviour
    {
        [HideInInspector] public string id;
        [HideInInspector] public bool hall,runtime;
        [HideInInspector] public Transform frame;
        [HideInInspector] public KMLesson[] guida=Array.Empty<KMLesson>();
        public MonoBehaviour vistaSpecifica;
        public bool Benchmark => id=="B05" || id=="B17";
        public IKMView Adapter => vistaSpecifica as IKMView ??
            throw new InvalidOperationException("Assegna il componente della location a Vista specifica.");
        [HideInInspector] public KMPlan baked;
        [HideInInspector] public int[] requiredSlots=Array.Empty<int>();
        [HideInInspector] public Texture2D figure,atlanteVita;
        [HideInInspector] public TextAsset vita;
        [HideInInspector] public Shader figuraShader;
        [HideInInspector] public Shader sguardi;
        [HideInInspector] public Shader proiettore;
        [Min(0)] public float ambiente=1,ombra=1,lunghezzaOmbra=1;
        [Min(.1f)] public float scalaA2=1;
        [Range(0,30)] public float tempoAnteprima=3;
        public KMPlan Read() => runtime ? baked : Compile(false);

        static float Axis(float v) => Mathf.Abs(v-Mathf.Round(v))<.000001f?Mathf.Round(v):v;
        static float Snap(float v)
        {
            float n=Mathf.Round(v);
            return Mathf.Abs(n-v)<.001f?n:v;
        }

        // Resolve once on explicit preview/export or on entering a test. No polling.
        public KMPlan Compile(bool validate)
        {
            if(runtime || !frame || frame.parent!=transform)throw new InvalidOperationException("Apri la sorgente Authoring.");
            var layers=new List<LayerEdit>();
            var floor=new List<KMPlan.Floor>();
            var stops=new List<KMPlan.Stop>();
            var lamps=new SortedDictionary<int,KMPlan.Light>();
            var used=new HashSet<int>();
            var inv=frame.worldToLocalMatrix;
            Vector2 Point(Transform t)
            {
                if(!t || !t.IsChildOf(frame))throw new InvalidOperationException("Riferimento fuori dalla location.");
                var v=inv.MultiplyPoint3x4(t.position);
                return new Vector2(Snap(v.x),Snap(-v.y));
            }
            bool Visible(Transform t)
            {
                for(;t!=frame;t=t.parent)
                {
                    if(!t.gameObject.activeSelf)return false;
                    if(t.TryGetComponent<KMElement>(out var parent) && (!parent.enabled || !parent.visibile))return false;
                }
                return true;
            }
            foreach(var e in frame.GetComponentsInChildren<KMElement>(true))
            {
                var t=e.transform;
                var p=Point(t);
                bool show=Visible(t);
                var m=inv*t.localToWorldMatrix;
                float xx=Axis(m.m00),xy=Axis(-m.m01),yx=Axis(-m.m10),yy=Axis(m.m11);
                float zx=Axis(m.m20)*.002f,zy=-Axis(m.m21)*.002f;
                var o=e.origin;
                float dx=p.x-xx*o.x-xy*o.y,dy=p.y-yx*o.x-yy*o.y;
                float dz=Snap(m.m23)*.002f-zx*o.x-zy*o.y;
                if(!float.IsFinite(dx+dy+dz+e.intensita+e.velocita+e.raggio+e.ritardo) || e.velocita<0 ||
                    e.intensita<0 || e.raggio<=0 || e.ritardo<0 || e.potenza<0)
                    throw new InvalidOperationException("Parametri non validi: "+e.name);
                if(e.kind==KMElement.Kind.Floor)
                {
                    if(show)floor.Add(new KMPlan.Floor{x=p.x,back=p.y,front=p.y+yy*e.ampiezza});
                    continue;
                }
                if(e.kind==KMElement.Kind.Action)
                {
                    if(!show)continue;
                    var a=Point(e.indicatore);
                    stops.Add(new KMPlan.Stop{action=e.azione,label=e.etichetta,x=p.x,y=p.y,r=e.raggio,
                        face=e.orientamento,mx=a.x,my=a.y,w=e.areaClic.x,h=e.areaClic.y});
                    continue;
                }
                if(e.kind==KMElement.Kind.Waypoint)continue;
                bool lamp=e.kind==KMElement.Kind.Light;
                if(lamp && show)
                    lamps.Add(e.indiceLuce,new KMPlan.Light{x=p.x,y=p.y,r=e.raggio,power=e.potenza*e.intensita,
                        kind=e.sorgente,red=e.colore.r,green=e.colore.g,blue=e.colore.b,speed=e.velocita,phase=e.ritardo});
                var points=new List<LayerEdit.Waypoint>();
                foreach(Transform child in t)
                {
                    if(!child.TryGetComponent<KMElement>(out var w) || w.kind!=KMElement.Kind.Waypoint || !Visible(child))continue;
                    var at=Point(child)-new Vector2(xx*w.origin.x+xy*w.origin.y+dx,yx*w.origin.x+yy*w.origin.y+dy);
                    points.Add(new LayerEdit.Waypoint{time=w.secondo,x=at.x,y=at.y});
                }
                points.Sort((a,b)=>a.time.CompareTo(b.time));
                for(int i=1;i<points.Count;i++)if(points[i-1].time>=points[i].time)
                    throw new InvalidOperationException("Due punti allo stesso secondo: "+e.name);
                float radius=lamp ? e.raggio/e.initialRadius : 1;
                // Unchanged paths are already in the lossless animation file.
                var path=points.Any(w=>w.x!=0 || w.y!=0)?points.ToArray():null;
                bool changed=!show || xx!=1 || xy!=0 || yx!=0 || yy!=1 || zx!=0 || zy!=0 || dx!=0 || dy!=0 || dz!=0 ||
                    e.velocita!=1 || e.ritardo!=0 || e.intensita!=1 || e.ordine!=0 || e.materiale || e.texture ||
                    e.colore!=Color.white || radius!=1 || path!=null;
                foreach(int slot in e.slots??Array.Empty<int>())
                {
                    if(!used.Add(slot))throw new InvalidOperationException("Canale duplicato: "+e.name);
                    if(!changed)continue;
                    layers.Add(new LayerEdit{slot=slot,xx=xx,xy=xy,yx=yx,yy=yy,zx=zx,zy=zy,dx=dx,dy=dy,dz=dz,
                        speed=e.velocita,phase=e.ritardo,gain=e.intensita,order=e.ordine,hidden=!show,
                        radius=radius,material=e.materiale,texture=e.texture,path=path,
                        red=e.colore.r,green=e.colore.g,blue=e.colore.b});
                }
            }
            var plan=new KMPlan{floor=floor.OrderBy(f=>f.x).ToArray(),lamps=lamps.Values.ToArray(),
                stops=stops.OrderBy(s=>s.action).ToArray(),layers=layers.OrderBy(l=>l.slot).ToArray()};
            if(validate)
            {
                if(!used.SetEquals(requiredSlots))throw new InvalidOperationException("Livelli mancanti o nuovi canali privi di associazione. Per nascondere usa Visibile.");
                if(guida==null || guida.Length!=8 || guida.Any(g=>!g.oggetto || string.IsNullOrWhiteSpace(g.istruzioni)))
                    throw new InvalidOperationException("Completa le otto sezioni della guida.");
                if(Benchmark && (!figure || !atlanteVita || !vita || !figuraShader || !sguardi || !proiettore))
                    throw new InvalidOperationException("Controlla atlanti, movimenti, materiali e proiezione.");
                if(frame.localScale!=Vector3.one*.002f || frame.localRotation!=Quaternion.identity ||
                    (frame.localPosition-FrameOrigin(hall)).sqrMagnitude>.000001f ||
                    transform.localScale!=Vector3.one || transform.localRotation!=Quaternion.identity || transform.localPosition!=Vector3.zero)
                    throw new InvalidOperationException("Ripristina origine, scala e orientamento della radice e del quadro.");
                if(!Benchmark)
                {
                    if(!vistaSpecifica || vistaSpecifica.transform!=transform)
                        throw new InvalidOperationException("La vista specifica va collegata sulla radice.");
                    Adapter.Check(this,plan);
                    return plan;
                }
                var map=plan.Map(hall);
                if(stops.Select(s=>s.action).Distinct().Count()!=stops.Count)
                    throw new InvalidOperationException("Azioni duplicate.");
                foreach(var s in stops)
                    if(s.action==ActionId.None || map.Nearest(s.x,s.y).Id!=s.action || map.Hit(s.mx,s.my).Id!=s.action ||
                       s.w<=0 || s.h<=0 || string.IsNullOrWhiteSpace(s.label))
                        throw new InvalidOperationException("Controlla area, accesso e indicatore: "+s.label);
                if(map.Find(hall?ActionId.Street:ActionId.Door).Id==ActionId.None)
                    throw new InvalidOperationException("L’accesso fra i due ambienti è necessario.");
                plan.Profile(this);
                _=new LayerPlan(plan.layers);
            }
            return plan;
        }

        public static Vector3 FrameOrigin(bool inside) =>
            new Vector3(-3.84f,2.16f+(inside?1050f/870:0),.002f*870*3840/1182);
    }
}
