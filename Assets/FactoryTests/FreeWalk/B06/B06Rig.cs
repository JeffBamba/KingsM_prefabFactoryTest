using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;
using Kings.Factory.Actors;
namespace Kings.Factory.FreeWalk
{
    // Movimento in assi anatomici. Nessuna modifica alle pose salvate sul file FBX.
    sealed class B06Rig {
        sealed class Limb {
            public Transform upper,lower,tip;
            public Quaternion foot;
            public Vector3 rest;
            public void Reach(Vector3 goal,Vector3 pole){
                Vector3 x=upper.position,y=lower.position,z=tip.position;
                float a=(x-y).magnitude,b=(y-z).magnitude;
                Vector3 axis=(goal-x).normalized;
                float d=Clamp((goal-x).magnitude,Abs(a-b)+.0001f,a+b-.0001f);
                float mid=(a*a-b*b+d*d)/(2*d);
                Vector3 bend=Vector3.ProjectOnPlane(pole,axis).normalized;
                Vector3 joint=x+axis*mid+bend*Sqrt(Max(0,a*a-mid*mid));
                upper.rotation=Quaternion.FromToRotation(y-x,joint-x)*upper.rotation;
                lower.rotation=Quaternion.FromToRotation(tip.position-lower.position,x+axis*d-lower.position)*lower.rotation;
            }
        }
        readonly Transform root,hips,head,chest,shadow;
        readonly Material mat;
        readonly KMLayout owner;
        readonly Limb[] arms=new Limb[2],legs=new Limb[2];
        readonly Vector3 hipRest;
        readonly Quaternion chestRest,headRest,hipRot;
        readonly Color dye;
        public B06Rig(GameObject model,Material material,Transform contact,KMLayout o){
            owner=o;mat=material;shadow=contact;dye=mat.color;
            var pivot=new GameObject("Mercante 03 · orientamento");
            pivot.hideFlags=HideFlags.HideAndDontSave;
            root=pivot.transform;root.SetParent(model.transform.parent,false);
            var bone=new Dictionary<string,Transform>();
            foreach(var t in model.GetComponentsInChildren<Transform>(true))bone[t.name]=t;
            foreach(var anim in model.GetComponentsInChildren<Animator>())anim.enabled=false;
            model.transform.SetParent(root,false);
            hips=bone["Hips"];head=bone["Head"];chest=bone["Chest"];
            var front=bone["Left_Toes"].position+bone["Right_Toes"].position-bone["Left_Foot"].position-bone["Right_Foot"].position;
            model.transform.rotation=Quaternion.Inverse(Quaternion.LookRotation(Vector3.ProjectOnPlane(front,Vector3.up),Vector3.up))*model.transform.rotation;
            var skin=model.GetComponentInChildren<SkinnedMeshRenderer>();
            skin.sharedMaterial=mat;skin.updateWhenOffscreen=true;
            skin.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
            // Bind mesh bounds in model coordinates, independent of Unity animation culling.
            var bounds=skin.sharedMesh.bounds;
            Vector3 min=Vector3.positiveInfinity,max=Vector3.negativeInfinity;
            for(int i=0;i<8;i++){
                var p=skin.transform.TransformPoint(bounds.center+Vector3.Scale(bounds.extents,
                    new Vector3((i&1)==0?-1:1,(i&2)==0?-1:1,(i&4)==0?-1:1)));
                min=Vector3.Min(min,p);max=Vector3.Max(max,p);
            }
            model.transform.position-=new Vector3(hips.position.x,min.y,hips.position.z);
            model.transform.localScale*=1/(max.y-min.y);
            model.transform.localPosition/=max.y-min.y;
            hipRest=hips.localPosition;hipRot=hips.localRotation;headRest=head.localRotation;chestRest=chest.localRotation;
            for(int i=0;i<2;i++){
                string side=i==0?"Left_":"Right_";
                Limb Make(string part,string tip){
                    var h=bone[side+tip];
                    return new Limb{upper=bone[side+"Upper"+part],lower=bone[side+"Lower"+part],
                        tip=h,rest=root.InverseTransformPoint(h.position),foot=h.rotation};
                }
                arms[i]=Make("Arm","Hand");legs[i]=Make("Leg","Foot");
            }
        }
        static float Beat(float t,float a,float b)=>Pow(Sin(PI*Clamp01((t-a)/(b-a))),2);
        public void Draw(Vector2 pos,float weight,float step,float t,float idle,float talk,KMPlan.Light sun,LayerEdit edit){
            float stature=Lerp(289,306,InverseLerp(1550,1600,pos.y))*owner.scalaA2;
            float size=stature*.002f;
            root.localPosition=new Vector3((pos.x-1920)*.002f,(1080-pos.y)*.002f,(.002f*870*3840/1182));
            root.localScale=new Vector3(size*Abs(edit.xx),size*Abs(edit.yy),size*Abs(edit.xx));
            float a=PI*step,swing=Sin(a)*weight;
            float explain=Beat(talk,.12f,1.88f), nod=Beat(talk,2.25f,3.2f);
            float wait=Repeat(idle,24),still=(1-weight)*(talk<0?1:0);
            float belt=Beat(wait,10.5f,14)*still,look=Beat(wait,16,20)*still;
            root.localRotation=Quaternion.Euler(0,90-24*(1-weight)+3*swing,0);
            hips.localPosition=hipRest;hips.localRotation=hipRot;head.localRotation=headRest;chest.localRotation=chestRest;
            Vector3 f=root.forward,r=root.right,u=root.up;
            hips.position+=size*(u*(-.016f+(.018f*Cos(2*a)-.017f)*weight)+r*(.022f*swing+.009f*Sin(t*1.35f)*(1-weight)));
            chest.rotation=Quaternion.AngleAxis(-6*swing+7*explain,u)*Quaternion.AngleAxis(2*Sin(t*2.35f)+5*explain,r)*chest.rotation;
            head.rotation=Quaternion.AngleAxis(18*look-4*explain,u)*Quaternion.AngleAxis(8*nod+12*belt,r)*head.rotation;
            for(int i=0;i<2;i++){
                var leg=legs[i];var arm=arms[i];int side=i==0?-1:1;
                float k=Repeat(step*.5f+i*.5f,1);
                float lift=Max(0,Sin(2*PI*(k-.5f)));
                float stride=k<.5f?.5f-k*2:SmoothStep(-.5f,.5f,(k-.5f)*2);
                Vector3 target=root.TransformPoint(leg.rest+new Vector3(0,lift*.084f*weight,stride*110.93333f/stature*weight));
                leg.Reach(target,f+r*side*.17f);
                leg.tip.rotation=Quaternion.AngleAxis(lift*weight*11,r)*root.rotation*leg.foot;
                float offer=i==1?explain:0,rest=i==0?belt:0;
                var wrist=arm.upper.position+size*(r*side*(.08f-.098f*rest)+
                    f*(.078f+side*.119f*swing+.153f*offer+.081f*rest)+u*(-.202f+.19f*offer+.085f*rest));
                arm.Reach(wrist,-f+r*side*.65f-u*.66f);
            }
            if(shadow){
                shadow.localPosition=new Vector3(root.localPosition.x+.017f,root.localPosition.y,0);
                shadow.localScale=new Vector3(owner.lunghezzaOmbra*size/.58f,1,1);
            }
            var dir=new Vector3(sun.x-pos.x,pos.y-sun.y,-630);
            float power=sun.power*Clamp01(1-dir.magnitude/Max(1,sun.r));
            mat.SetVector("_Sun",dir.normalized);
            mat.color=dye*owner.ambiente*new Color(.82f+.39f*power*sun.red,.81f+.38f*power*sun.green,.84f+.32f*power*sun.blue,1);
        }
    }
}
