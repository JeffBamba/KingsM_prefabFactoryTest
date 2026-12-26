using System;
using UnityEngine;
using Kings.B17;
using Kings.Factory.Actors;

namespace Kings.Factory.FreeWalk
{
    internal sealed partial class TripoPlayer
    {
        sealed class Side
        {
            public Transform arm,elbow,wrist,finger,thigh,knee,ankle,toe;
        }
        Transform hips,chest,head,bowl,pouch;
        Side left,right;
        Transform[] edits;
        Quaternion[] rotations;
        Vector3 hipRest;
        bool posed;

        Vector3 Local(Transform bone) => heading.InverseTransformPoint(bone.position);

        void BindBones(GameObject model)
        {
            var bones=model.GetComponentsInChildren<Transform>(true);
            Transform Find(string name)
            {
                foreach(var t in bones)if(t.name==name)return t;
                throw new InvalidOperationException("A2 · osso assente "+name);
            }
            Side Limb(string prefix) => new Side {
                arm=Find(prefix+"UpperArm"),elbow=Find(prefix+"LowerArm"),
                wrist=Find(prefix+"Hand"),finger=Find(prefix+"MiddleProximal"),
                thigh=Find(prefix+"UpperLeg"),knee=Find(prefix+"LowerLeg"),
                ankle=Find(prefix+"Foot"),toe=Find(prefix+"Toes")
            };
            hips=Find("Hips");chest=Find("UpperChest");head=Find("Head");
            left=Limb("Left_");right=Limb("Right_");
            bowl=Find("Pipe");pouch=Find("Pouch");
            var direction=Local(left.toe)-Local(left.ankle)+Local(right.toe)-Local(right.ankle);
            direction.y=0;
            float shin=(Local(left.ankle)-Local(left.knee)).magnitude;
            if(shin<.00001f || direction.sqrMagnitude<1e-10f)
                throw new InvalidOperationException("A2 · orientamento FBX non valido.");
            alignment.localRotation=Quaternion.Inverse(Quaternion.LookRotation(direction,Vector3.up));
            alignment.localScale=Vector3.one*(.2194f/shin);
            edits=new[]{chest,head,right.wrist,left.arm,left.elbow,left.thigh,left.knee,left.ankle,
                        right.arm,right.elbow,right.thigh,right.knee,right.ankle};
            rotations=new Quaternion[edits.Length];
        }

        // Restore the clean sample before the next manual graph evaluation.
        // Includes constant channels which Unity may not write every frame.
        void Restore()
        {
            if(!posed)return;
            for(int i=0;i<edits.Length;i++)edits[i].localRotation=rotations[i];
            hips.localPosition=hipRest;
        }

        // Analytic two-link IK with a pole in actor space. Preserve limb lengths
        // and blend rotations instead of translating a wrist through its sleeve.
        void Reach(Transform upper,Transform joint,Transform end,Vector3 target,Vector3 pole,float weight)
        {
            if(weight<=0)return;
            var p=Local(upper);
            var u=Local(joint)-p;
            var v=Local(end)-Local(joint);
            var to=target-p;
            float a=u.magnitude,b=v.magnitude;
            float d=Mathf.Clamp(to.magnitude,Mathf.Abs(a-b)+.0001f,a+b-.0001f);
            var ray=to.normalized;
            float along=(d*d+a*a-b*b)/(2*d);
            var bend=Vector3.ProjectOnPlane(pole,ray).normalized;
            var elbow=ray*along+bend*Mathf.Sqrt(Mathf.Max(0,a*a-along*along));
            var first=Quaternion.FromToRotation(u,elbow);
            var second=Quaternion.FromToRotation(first*v,ray*d-elbow);
            void Turn(Transform bone,Quaternion delta)
            {
                var full=heading.rotation*delta*Quaternion.Inverse(heading.rotation)*bone.rotation;
                bone.rotation=Quaternion.Slerp(bone.rotation,full,weight);
            }
            Turn(upper,first);
            Turn(joint,second);
        }

        void Sit(Side limb,float sign,float sit)
        {
            var rotation=limb.ankle.rotation;
            var foot=Local(limb.ankle);
            var target=Vector3.Lerp(foot,new Vector3(sign*.085f,.078f,.155f+sign*.026f),sit);
            Reach(limb.thigh,limb.knee,limb.ankle,target,new Vector3(sign*.14f,0,1),Performance.Ease(sit/.21f));
            limb.ankle.rotation=rotation;
            Reach(limb.arm,limb.elbow,limb.wrist,new Vector3(sign*.122f,.42f,.14f),
                  new Vector3(sign*.45f,-1,0),sit);
        }

        Vector2 Pixel(Vector3 point)
        {
            var p=mount.parent.InverseTransformPoint(point);
            return new Vector2(1920+p.x*(Focal/Depth),1080-p.y*(Focal/Depth));
        }

        void Pose(WalkTrial trial,A2View view,Performance.Gesture g)
        {
            for(int i=0;i<edits.Length;i++)rotations[i]=edits[i].localRotation;
            hipRest=hips.localPosition;
            posed=true;
            float sit=Performance.Ease(trial.Seat);
            float t=trial.Mode==Phase.Letter ? trial.Time : -1;
            float take=Performance.Ease((t-3.55f)/1.07f)*Performance.Ease((9.15f-t)/.72f);
            float lean=12*Mathf.Sin(sit*Mathf.PI)+5*sit+9*take+3*g.Dip;
            chest.rotation=heading.rotation*Quaternion.Euler(lean,8*g.Scan,0)*
                           Quaternion.Inverse(heading.rotation)*chest.rotation;
            head.rotation=heading.rotation*Quaternion.Euler(20*g.Dip+6*take,31*g.Scan,0)*
                          Quaternion.Inverse(heading.rotation)*head.rotation;
            if(sit>0)
            {
                hips.position+=heading.TransformVector(new Vector3(0,-.211f*sit,-.093f*sit));
                Sit(left,-1,sit);Sit(right,1,sit);
            }
            if(take>0)
            {
                // Invert the gate at the painted palm, not the scroll centre.
                // Tessa and the recipient retain their shared authored timeline.
                var pixel=view.Receiver(t);
                var target=new Vector3((pixel.x-trial.X)/size,(trial.Y-pixel.y)/size,0);
                var shoulder=heading.localRotation*Local(right.arm);
                target.z=(mount.localRotation*shoulder).z+.015f;
                target=Quaternion.Inverse(heading.localRotation)*
                       (Quaternion.Inverse(mount.localRotation)*target);
                var dir=(target-Local(right.arm)).normalized;
                Reach(right.arm,right.elbow,right.wrist,target-dir*.043f,
                      new Vector3(.35f,-1,-.15f),take);
                var palm=right.finger.position-right.wrist.position;
                var point=heading.TransformPoint(target)-right.wrist.position;
                var rotate=Quaternion.FromToRotation(palm,point);
                right.wrist.rotation=Quaternion.Slerp(right.wrist.rotation,rotate*right.wrist.rotation,take);
            }
            // Pipe and Pouch are part of the skin. During an interrupted take
            // do not let the mixer drag the bowl from the mouth through the coat.
            if(!g.Authored || !g.Smoking)
                bowl.localScale=pouch.localScale=Vector3.one*.001f;
            if(g.Authored && g.Smoking)
                Grip=Pixel(head.position+heading.TransformVector(new Vector3(0,.001f,.069f)));
            if(g.Reach<=0)return;
            bool west=g.Facing==A2Facing.W;
            var side=west ? left : right;
            float sign=west ? -1:1;
            var pocket=new Vector3(sign*.14f,.506f,.083f);
            var high=g.Smoking ? Local(head)+new Vector3(sign*.049f,.002f,.155f)
                               : new Vector3(sign*.097f,.693f,.222f);
            Reach(side.arm,side.elbow,side.wrist,Vector3.Lerp(pocket,high,g.Lift),
                  new Vector3(sign*.4f,-1,-.21f),g.Reach);
            Grip=Pixel(Vector3.Lerp(side.wrist.position,side.finger.position,.66f));
        }

        // The same analytic floor pass as the other A2. Track the moving boots
        // and cast a soft articulated shadow without a second skinned draw.
        public void Project(ActorShadow shadow,ActorProfile.Sample light)
        {
            if(look!=null && look.hidden)return;
            var basePoint=Pixel(mount.position);
            ActorProfile.Apply(cloth,light,basePoint.x,basePoint.y,size);
            float slope=Mathf.Sin(Pitch*Mathf.Deg2Rad);
            void Shade(Vector3 local,float width,float depth,float opacity)
            {
                var v=heading.localRotation*local;
                shadow.Contact(basePoint.x+size*(v.x+v.y*light.CastX),
                    basePoint.y+size*(v.y*light.CastY-v.z*slope),size*width,size*depth,opacity,Depth);
            }
            void Boot(Side limb)
            {
                var ankle=Local(limb.ankle);
                var toe=Local(limb.toe);
                float rise=Mathf.Max(0,Mathf.Min(ankle.y-.075f,toe.y-.024f));
                var sole=Vector3.Lerp(ankle,toe,.48f);sole.y=0;
                Shade(sole,.092f,.025f,.78f*light.ShadowScale/(1+38*rise));
                Shade(Local(limb.knee),.105f,.041f,light.Opacity*.64f);
            }
            Boot(left);Boot(right);
            Shade(Vector3.zero,.232f,.047f,.29f*light.ShadowScale);
            var pelvis=Local(hips);
            Shade(pelvis*.69f,.175f,.056f,light.Opacity*.81f);
            Shade(pelvis,.19f,.065f,light.Opacity*.74f);
            Shade(Local(chest),.17f,.06f,light.Opacity*.63f);
            Shade(Local(head),.11f,.046f,light.Opacity*.5f);
        }
    }
}
