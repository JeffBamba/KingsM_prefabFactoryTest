using System;
using UnityEngine;
using Kings.B05;
using Kings.B17;
using Kings.Factory.Actors;

namespace Kings.Factory.FreeWalk
{
    // One static frame on request. Only the transient render buffers are disposable.
    public sealed class KMPreview : IDisposable
    {
        readonly KMDraw draw;
        readonly FacadeLife crowd;
        readonly A2View view;
        readonly B05Stage facade;
        readonly GameObject pivot;
        readonly B17SalaA.Visit visit;

        public static void Tables(Performance scene,LayerPlan plan)
        {
            scene.TableA=scene.Interior?plan.Point(7,1445,1370)-new Vector2(1445,1370)
                                       :plan.Point(1,1083,1690)-new Vector2(1083,1690);
            scene.TableB=plan.Point(23,2040,1380)-new Vector2(2040,1380);
        }

        public KMPreview(KMLayout owner)
        {
            var data=owner.Read();
            var profile=data.Profile(owner);
            bool inside=owner.hall;
            float time=owner.tempoAnteprima;
            var scene=new Performance(inside,time,true);
            var anim=new LifeClip(owner.vita.bytes,owner.atlanteVita.width,owner.atlanteVita.height);
            try
            {
                draw=new KMDraw(owner,data);
                if(inside && owner.TryGetComponent<B17SalaA>(out var sala)){
                    visit=sala.Open(data,draw.plan);
                    visit.Draw(time,true,false,1800);
                    return;
                }
                Tables(scene,draw.plan);
                pivot=new GameObject("Anteprima · posa A2"){hideFlags=HideFlags.HideAndDontSave};
                pivot.transform.SetParent(owner.transform,false);
                pivot.transform.localPosition=Vector3.down*(1050f/870);
                if(!inside)
                {
                    var street=owner.GetComponent<B05Location>();
                    facade=new B05Stage(street,true,draw);
                    crowd=new FacadeLife(street,owner.atlanteVita,anim,draw.plan);
                }
                var donor=inside?owner.GetComponent<B17Location>():null;
                view=new A2View(donor,inside,pivot.transform,owner.figure,profile,owner.figuraShader,
                    inside?anim:null,inside?owner.atlanteVita:null,scene,draw.plan,owner.sguardi);
                var a=draw.plan.Point(800,inside?1900:1750,inside?1600:1660);
                scene.Step(1/60f,time,a.x,a.y,A2Facing.E,false,false);
                crowd?.Draw(time,true,scene);
                view.Draw(a.x,a.y,1,A2Facing.E,1/60f,time,-1,0,false,true);
            }
            catch {Dispose();throw;}
        }

        public void Dispose()
        {
            visit?.Dispose();view?.Dispose();crowd?.Dispose();facade?.Dispose();draw?.Dispose();
            if(pivot)
            {
                if(Application.isPlaying)UnityEngine.Object.Destroy(pivot);
                else UnityEngine.Object.DestroyImmediate(pivot);
            }
        }
    }
}
