using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;
using Kings.Factory.Actors;
namespace Kings.Factory.FreeWalk
{
    public static class Merchant03Model {
        public const string Resource="B06/Mercante03";

        // Usato anche dal controllo manuale in Editor. Nessun accesso ai vertici sulla CPU.
        public static SkinnedMeshRenderer CheckSkin(GameObject model){
            const string error="Mercante 03 · ";
            if(!model)throw new System.InvalidOperationException(error+"risorsa assente: "+Resource);
            var skins=model.GetComponentsInChildren<SkinnedMeshRenderer>(true);
            if(skins.Length!=1)
                throw new System.InvalidOperationException(error+"SkinnedMeshRenderer trovati: "+skins.Length+
                    ", MeshRenderer statici: "+model.GetComponentsInChildren<MeshRenderer>(true).Length+
                    ". Esegui Kings > Factory > Reimporta e verifica Mercante 03.");
            var skin=skins[0];
            if(!skin.sharedMesh)
                throw new System.InvalidOperationException(error+"mesh assente su "+skin.name);
            var bones=skin.bones;
            if(bones.Length==0 || System.Array.TrueForAll(bones,t=>!t))
                throw new System.InvalidOperationException(error+"nessun osso collegato a "+skin.name+
                    ". Verifica Rig Generic e Optimize Game Objects disattivato.");
            var names=new HashSet<string>();
            foreach(var t in model.GetComponentsInChildren<Transform>(true))names.Add(t.name);
            void Require(string name){
                if(!names.Contains(name))throw new System.InvalidOperationException(error+"osso assente: "+name);
            }
            Require("Hips");Require("Chest");Require("UpperChest");Require("Head");
            foreach(string side in new[]{"Left_","Right_"}){
                Require(side+"UpperArm");Require(side+"LowerArm");Require(side+"Hand");Require(side+"MiddleProximal");
                Require(side+"UpperLeg");Require(side+"LowerLeg");Require(side+"Foot");Require(side+"Toes");
            }
            return skin;
        }
    }

    // Movimento in assi anatomici. Nessuna modifica alle pose salvate sul file FBX.
    sealed class Merchant03Rig {
        // Ogni piede resta in appoggio per il 52% del proprio ciclo.
        const float Contact=1.04f, SwingTime=2-Contact;
        internal const float MidContact=Contact*.5f;
        sealed class Limb {
            public Transform upper,lower,tip;
            public Quaternion foot,upperBind,lowerBind;
            public Vector3 rest;
            public void Reach(Vector3 goal,Vector3 pole){
                upper.localRotation=upperBind;lower.localRotation=lowerBind;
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
        internal Transform Heading => root;
        internal SkinnedMeshRenderer Skin {get;}
        readonly Transform root,hips,head,chest,shadow;
        readonly Material mat;
        readonly KMLayout owner;
        readonly Limb[] arms=new Limb[2],legs=new Limb[2];
        readonly Vector3 hipRest;
        readonly Quaternion chestRest,headRest,hipRot;
        readonly Color dye;
        public Merchant03Rig(GameObject model,Material material,Transform contact,KMLayout o){
            Skin=Merchant03Model.CheckSkin(model);
            owner=o;mat=material;shadow=contact;dye=owner?mat.color:Color.white;
            var pivot=new GameObject("Mercante 03 · orientamento");
            pivot.hideFlags=HideFlags.HideAndDontSave;
            // Calibrazione in assi neutri anche se la camera è inclinata.
            var parent=model.transform.parent;
            root=pivot.transform;root.SetParent(parent,false);
            var view=root.rotation;
            root.rotation=Quaternion.identity;
            var bone=new Dictionary<string,Transform>();
            foreach(var t in model.GetComponentsInChildren<Transform>(true))bone[t.name]=t;
            foreach(var anim in model.GetComponentsInChildren<Animator>())anim.enabled=false;
            model.transform.SetParent(root,false);
            hips=bone["Hips"];head=bone["Head"];chest=bone["Chest"];
            var front=bone["Left_Toes"].position+bone["Right_Toes"].position-bone["Left_Foot"].position-bone["Right_Foot"].position;
            model.transform.rotation=Quaternion.Inverse(Quaternion.LookRotation(Vector3.ProjectOnPlane(front,Vector3.up),Vector3.up))*model.transform.rotation;
            var skin=Skin;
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
            model.transform.position+=root.position-new Vector3(hips.position.x,min.y,hips.position.z);
            model.transform.localScale*=1/(max.y-min.y);
            model.transform.localPosition/=max.y-min.y;
            hipRest=hips.localPosition;hipRot=hips.localRotation;headRest=head.localRotation;chestRest=chest.localRotation;
            for(int i=0;i<2;i++){
                string side=i==0?"Left_":"Right_";
                Limb Make(string part,string tip){
                    var h=bone[side+tip];
                    return new Limb{upper=bone[side+"Upper"+part],lower=bone[side+"Lower"+part],
                        upperBind=bone[side+"Upper"+part].localRotation,lowerBind=bone[side+"Lower"+part].localRotation,
                        tip=h,rest=root.InverseTransformPoint(h.position),foot=h.rotation};
                }
                arms[i]=Make("Arm","Hand");legs[i]=Make("Leg","Foot");
                BindFingers(bone,side,i==0?-1:1);
            }
            root.rotation=view;
        }
        static float Beat(float t,float a,float b)=>Pow(Sin(PI*Clamp01((t-a)/(b-a))),2);
        static float Gate(float t,float a,float b)=>SmoothStep(0,1,InverseLerp(a,b,t));
        static float Pulse(float t,float a,float b,float c,float d)=>Gate(t,a,b)*(1-Gate(t,c,d));

        // Le ossa ripartono dalla posa locale di importazione anche dopo R o un salto di tempo.
        readonly List<(Transform joint,Quaternion rest,Vector3 axis,float angle)> fingers=
            new List<(Transform,Quaternion,Vector3,float)>();
        void BindFingers(Dictionary<string,Transform> bone,string prefix,int side){
            foreach(string finger in new[]{"Index","Middle","Ring","Pinky"}){
                foreach(string part in new[]{"Proximal","Intermediate","Distal"}){
                    if(!bone.TryGetValue(prefix+finger+part,out var joint))continue;
                    float angle=part=="Proximal"?50:part=="Intermediate"?57:30;
                    fingers.Add((joint,joint.localRotation,joint.InverseTransformDirection(root.forward),-side*angle));
                }
            }
        }

        public void Draw(Vector2 pos,float step,float strideLength,float t,float arrival,float talk,KMPlan.Light sun,LayerEdit edit){
            float stature=Lerp(289,306,InverseLerp(1550,1600,pos.y))*owner.scalaA2;
            float size=stature*.002f;
            root.localPosition=new Vector3((pos.x-1920)*.002f,(1080-pos.y)*.002f,(.002f*870*3840/1182));
            root.localScale=new Vector3(size*Abs(edit.xx),size*Abs(edit.yy),size*Abs(edit.xx));

            root.localRotation=Quaternion.Euler(0,90-24*Gate(arrival,-.17f,.23f),0);
            Sample(step,strideLength/stature,1-Gate(arrival,-.32f,.06f),t,false,arrival,talk);
            Shade(pos,size,sun);
        }

        void Shade(Vector2 pos,float size,KMPlan.Light sun){
            if(shadow){
                shadow.localPosition=new Vector3(root.localPosition.x+.017f,root.localPosition.y,0);
                shadow.localScale=new Vector3(owner.lunghezzaOmbra*size/.58f,1,1);
            }
            var dir=new Vector3(sun.x-pos.x,pos.y-sun.y,-630);
            float power=sun.power*Clamp01(1-dir.magnitude/Max(1,sun.r));
            mat.SetVector("_Sun",dir.normalized);
            mat.color=dye*owner.ambiente*new Color(.82f+.39f*power*sun.red,.81f+.38f*power*sun.green,.84f+.32f*power*sun.blue,1);
        }

        // Il passo si misura in stature. Il tempo locale serve solo per respiro e gesti.
        internal void Sample(float step,float strideRatio,float run,float t,bool stairs,
                             float arrival=-1,float talk=-1){
            float size=root.TransformVector(Vector3.up).magnitude;
            float a=PI*step,swing=Cos(a-.13f)*run,twist=Cos(a-.08f)*run;
            float explain=Pulse(talk,.22f,.52f,.78f,1.3f),nod=Beat(talk,2.14f,2.75f);
            float tip=Pulse(arrival,-.03f,.22f,.39f,.69f)*(1-Gate(talk,0,.22f));
            float wait=Repeat(Max(0,arrival),24),still=(1-run)*(talk<0?1:0);
            float belt=Beat(wait,10.5f,14)*still,look=Beat(wait,16,20)*still;
            float land=Beat(arrival,-.20f,.12f),recover=Beat(arrival,.09f,.38f);
            float bounce=Cos(2*a-.48f);
            float lean=(stairs?9:4)*run-4*land+2*recover+5*explain;
            hips.localPosition=hipRest;hips.localRotation=hipRot;head.localRotation=headRest;chest.localRotation=chestRest;
            Vector3 f=root.forward,r=root.right,u=root.up;
            float height=-.012f+(-.013f-.014f*bounce)*run-.027f*land+.006f*recover+.004f*Sin(t*3.1f)*(1-run);
            hips.position+=size*(u*height+r*(-.018f*Sin(a)*run+.008f*Sin(t*1.35f)*(1-run)));
            hips.rotation=Quaternion.AngleAxis(5*twist,u)*hips.rotation;
            chest.rotation=Quaternion.AngleAxis(-13*twist+9*explain+8*tip,u)
                *Quaternion.AngleAxis(lean+1.1f*Sin(t*2.35f)+.9f*run*Sin(2*a),r)*chest.rotation;
            head.rotation=Quaternion.AngleAxis(6*twist+18*look-4*explain-13*Beat(arrival,-.58f,.05f),u)
                *Quaternion.AngleAxis(-.72f*lean+9*nod+12*belt+11*Beat(arrival,.13f,.54f)+1.3f*run*Cos(2*a-.9f),r)*head.rotation;
            for(int i=0;i<2;i++){
                var leg=legs[i];var arm=arms[i];int side=i==0?-1:1;
                // In appoggio la suola arretra rispetto al bacino di quanto avanza il corpo.
                float k=Repeat(step+i,2);
                float q=Clamp01((k-Contact)/SwingTime);
                float stride=MidContact-k+2*Gate(q,.024f,.98f);
                float lift=(stairs ? .153f : .092f)*Pulse(q,0,.32f,.41f,1);
                float pitch=25*Pulse(q,0,.25f,.38f,.67f)-13*Beat(q,.57f,1);
                float legWeight=owner ? 1-(i==1?Gate(arrival,-.19f,.12f):Gate(arrival,-.13f,.05f)) : run;
                var offset=new Vector3(-side*.021f*legWeight,lift*legWeight,
                    stride*strideRatio*legWeight+side*.035f*(1-legWeight));
                leg.Reach(root.TransformPoint(leg.rest+offset),f+r*side*.12f);
                leg.tip.rotation=Quaternion.AngleAxis(pitch*legWeight,r)*root.rotation*leg.foot;
                float drive=side*swing,front=Max(0,drive),back=Max(0,-drive);
                float dx=.051f,dz=.068f-.048f*run+.133f*drive;
                float dy=-.201f-.009f*run+.052f*front*front+.023f*back*back;
                if(i==1){
                    dx-=.041f*tip+.024f*explain;
                    dz+=.069f*tip+.122f*explain;
                    dy+=.319f*tip+.160f*explain+.05f*Beat(talk,.49f,.93f);
                }else{
                    dx-=.083f*belt;
                    dz+=.08f*belt+.034f*tip;
                    dy+=.085f*belt+.04f*tip;
                }
                var wrist=arm.upper.position+size*(r*side*dx+f*dz+u*dy);
                arm.Reach(wrist,-f+r*side*(.40f+.25f*tip)-u*.44f);
            }
            foreach(var finger in fingers)
                finger.joint.localRotation=finger.rest*Quaternion.AngleAxis(finger.angle*(.06f+.24f*run),finger.axis);
        }
    }
}
