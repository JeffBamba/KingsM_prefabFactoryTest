using UnityEngine;

namespace Kings.B17
{
    // Cut-out rig for A2. Texture coordinates and joints are measured on the counter figure.
    // All parts share a depth and keep their original UVs while the joints move.
    internal sealed partial class B17Stage
    {
        const int Tables=82;
        static readonly Vector2 Hip=new Vector2(2590,1293), Neck=new Vector2(2599,1089);
        static readonly Vector2 Shoulder=new Vector2(2628,1140), Elbow=new Vector2(2654,1184),
                                Wrist=new Vector2(2695,1184);

        struct Band
        {
            public float y, left, axis, right;
            public Band(float y, float l, float a, float r)
            {
                this.y=y; left=l; axis=a; right=r;
            }
        }

        // Scanlines on the 168 x 412 body tile. Stop inside the trouser outline at
        // the crotch and follow the boot leather, excluding the painted bar behind it.
        static readonly Band[] FarLeg = {
            new Band(239,38,63,85), new Band(253,35,62,85), new Band(274,33,60,85),
            new Band(292,30,56,82), new Band(309,28,53,77), new Band(322,26,50,68),
            new Band(351,21,45,59), new Band(369,21,43,59), new Band(375,21,43,64),
            new Band(382,21,43,82), new Band(403,21,43,82)
        };
        static readonly Band[] NearLeg = {
            new Band(239,85,118,147), new Band(253,85,117,149), new Band(274,85,116,148),
            new Band(292,86,116,146), new Band(310,88,116,144), new Band(325,90,115,140),
            new Band(356,94,115,134), new Band(374,93,115,134), new Band(381,93,115,137),
            new Band(388,93,115,168), new Band(412,93,115,168)
        };

        Part legs, farShade, nearShade;
        readonly Part[] farArm=new Part[3];
        readonly Vector3[] joints=new Vector3[(FarLeg.Length+NearLeg.Length)*2];

        void SetStrip(Part part, Vector3[] vertices, Vector2[] uv, int split=0)
        {
            // A strip is made of pairs of vertices. Optional split separates the two legs.
            var colors=new Color32[vertices.Length];
            for (int i=0;i<colors.Length;i++) colors[i]=new Color32(255,255,255,255);
            int[] indices=new int[(vertices.Length/2-(split==0 ? 1 : 2))*6];
            for (int i=0,t=0;i<vertices.Length-2;i+=2)
            {
                if (i+2==split) continue;
                indices[t++]=i; indices[t++]=i+1; indices[t++]=i+2;
                indices[t++]=i+2; indices[t++]=i+1; indices[t++]=i+3;
            }
            if (Packed)
            {
                part.initial=vertices;
                part.uv=uv;
                part.color=colors;
                part.indices=indices;
                return;
            }
            Mesh mesh=part.mesh;
            mesh.vertices=vertices;
            mesh.uv=uv;
            mesh.colors32=colors;
            mesh.triangles=indices;
            mesh.RecalculateBounds();
        }

        static Vector2 UV(Rect r, float u, float v) => new Vector2(r.xMin+u*r.width,r.yMax-v*r.height);

        void BuildMerchant(Transform parent, Material material)
        {
            farShade=Card("A2 · ombra sinistra",parent,material,111);
            nearShade=Card("A2 · ombra destra",parent,material,113);
            for (int j=0;j<farArm.Length;j++)
                farArm[j]=Card("A2 · braccio lontano "+j,parent,material,115+2*j);
            legs=Layer("A2 · gambe e stivali",parent,material,123);
            if (!Packed) legs.mesh.MarkDynamic();
            var uv=new Vector2[joints.Length];
            var r=motion.Regions[motion.At(ActorBody,0).tile];
            int i=0;
            foreach (var leg in new[]{FarLeg,NearLeg})
            {
                foreach (var row in leg)
                {
                    uv[i++]=UV(r,row.left/168,row.y/412);
                    uv[i++]=UV(r,row.right/168,row.y/412);
                }
            }
            SetStrip(legs,joints,uv,FarLeg.Length*2);
        }

        // Tile 66 contains furniture on BOTH sides of the aisle. Cut along the back
        // edge of the tabletop once, so the two distant stools never cover A2's face.
        void BuildTables(Transform parent, Material material)
        {
            var p=motion.At(Tables,0);
            Rect r=motion.Regions[p.tile];
            float[] x={0,406,406,488,810,864}, y={0,0,146,148,172,175};
            // Sample the legs of a matching stool underneath the empty seat.
            var seat=Layer("Sgabello A2",parent,material,107);
            SetStrip(seat,new[]{Point(new Vector2(791,1386),6.87f), Point(new Vector2(902,1386),6.87f),
                Point(new Vector2(787,1464),6.87f), Point(new Vector2(906,1464),6.87f)},
                new[]{UV(r,450f/864,48f/565),UV(r,575f/864,48f/565),
                    UV(r,450f/864,149f/565),UV(r,575f/864,149f/565)});
            for (int layer=0;layer<2;layer++)
            {
                bool rear=layer==0;
                var part=Layer(rear ? "Sgabelli sul fondo" : "Tavolo e sedie",parent,material,
                    rear ? 109 : (Profile==B17Profile.Reference1464 ? 2*Tables+2 : TableOrder));
                if (!rear) parts[Tables]=part;
                var vertices=new Vector3[x.Length*2];
                var uv=new Vector2[vertices.Length];
                for (int j=0;j<vertices.Length;j++)
                {
                    float u=x[j/2]/864;
                    float cut=y[j/2]/565;
                    float v=j%2==0 ? (rear ? 0 : cut) : (rear ? cut : 1);
                    vertices[j]=Point(p.origin+u*p.across+v*p.down,p.left);
                    uv[j]=UV(r,u,v);
                }
                SetStrip(part,vertices,uv);
            }
        }

        static Vector2 Rotate(Vector2 v, float angle)
        {
            float s=Mathf.Sin(angle), c=Mathf.Cos(angle);
            return new Vector2(c*v.x-s*v.y,s*v.x+c*v.y);
        }

        static Vector2 Axis(Vector2 v, float angle, float sign, float scale)
        {
            Vector2 d=Rotate(v,angle);
            return new Vector2(d.x*sign,d.y)*scale;
        }

        // The elbow, cuff and hand are attached in sequence, without scaling sleeves.
        void Limb(int i, float t, B17Walk w, Vector2 from, Vector2 to, float angle, float sign, float crop=1, bool far=false)
        {
            var part=motion.At(i,t);
            part.origin=to+Axis(part.origin-from,angle,sign,w.Scale);
            part.across=Axis(part.across,angle,sign,w.Scale);
            part.down=Axis(part.down,angle,sign,w.Scale);
            part.left=part.right=w.Depth;
            Draw(far ? farArm[i-FirstArm] : parts[i],part,crop);
        }

        void DrawMerchant(B17Walk w, float counter, bool visible,bool sameRig)
        {
            // At rest the joint solution, contact shadows, sleeves and torso are
            // invariant. Head animation remains tied to the counter clock.
            if (sameRig && (!visible || !w.Active)) return;
            legs.Show(visible && w.Active);
            if (!visible || !w.Active)
            {
                farShade.Show(false);
                nearShade.Show(false);
                foreach (var arm in farArm) arm.Show(false);
                return;
            }

            float sign=w.Facing<0 ? -1 : 1;
            var hip=new Vector2(w.X,w.HipY);
            float pivot=1-Mathf.Abs(w.Facing);
            float lean=-w.Lean;
            if (!sameRig)
            {
                Leg(w,false,hip,sign);
                Leg(w,true,hip,sign);
                legs.Positions(joints);
                Limb(ActorBody,0,w,Hip,hip,lean*sign,1,(254-46*w.Settle)/412);
            }
            var neck=hip+Axis(Neck-Hip,lean,sign,w.Scale);
            neck.x-=sign*pivot*19*w.Scale;
            Limb(ActorHead,counter,w,Neck,neck,.3f*lean+.24f*pivot,sign);

            if (sameRig) return;
            // The satchel stays on the same side of the coat as the shoulders turn.
            Arm(w,hip,sign,false);
            Arm(w,hip,-sign,true);
        }

        void Arm(B17Walk w, Vector2 hip, float sign, bool far)
        {
            float free=Mathf.Clamp01(w.Release*1.65f)*(1-w.Settle);
            float swing=-w.Facing*w.Swing;
            float lean=-w.Lean*(far ? -1 : 1);
            float turn=1-Mathf.Abs(w.Facing);
            float upper=lean+free*(.64f+.40f*swing-.28f*turn)+w.Settle*.22f;
            float lower=lean+free*(1.31f+.46f*swing)+w.Settle*.68f;
            if (sign<0)
            {
                upper=upper*free+(1-free)*.98f;
                lower=lower*free+(1-free)*2;
            }
            var shoulder=hip+Axis(Shoulder-Hip,lean,sign,w.Scale);
            shoulder.x+=sign*w.Scale*((far ? -14-9*(1-free) : 0)+turn*7);
            var elbow=shoulder+Axis(Elbow-Shoulder,upper,sign,w.Scale);
            var wrist=elbow+Axis(Wrist-Elbow,lower,sign,w.Scale);
            Limb(FirstArm,0,w,Shoulder,shoulder,upper,sign,far:far);
            Limb(FirstArm+1,0,w,Elbow,elbow,lower,sign,far:far);
            Limb(LastArm,0,w,Wrist,wrist,lower-.12f*free,sign,far:far);
        }

        void Leg(B17Walk w, bool near, Vector2 hip, float sign)
        {
            var foot=near ? w.Near : w.Far;
            var bands=near ? NearLeg : FarLeg;
            int index=near ? FarLeg.Length*2 : 0;
            float scale=foot.Scale;
            var ankle=new Vector2(foot.X,foot.Floor-foot.Lift-scale*(near ? 31 : 27));
            // Solve two equal segments about the hip-to-ankle line. The knee always
            // bends toward the toe. Blend to the painted stance at the counter.
            hip.x+=w.Facing*scale*(near ? 10 : -10);
            Vector2 line=ankle-hip;
            float length=scale*(near ? 90 : 88);
            float bend=Mathf.Sqrt(Mathf.Max(0,length*length-.25f*line.sqrMagnitude));
            var knee=hip+line*.5f+new Vector2(line.y,-line.x).normalized*(w.Facing*bend);
            float roll=sign*foot.Roll;
            float boot=near ? 381 : 375;
            float rest=Mathf.Clamp01(1-2*w.Release);
            var toe=Axis(Vector2.right,roll,sign,scale);
            for (int j=0;j<bands.Length;j++)
            {
                var row=bands[j];
                float t=Mathf.Clamp01((row.y-292)/(boot-292));
                Vector2 center=row.y<292 ? Vector2.Lerp(hip,knee,(row.y-206)/86) :
                    Vector2.Lerp(knee,ankle,t);
                var axis=Vector2.Lerp(knee-hip,ankle-knee,Mathf.Clamp01((row.y-267)/50)).normalized;
                var right=new Vector2(axis.y,-axis.x)*(sign*scale);
                right=Vector2.Lerp(right,toe,Mathf.Clamp01((row.y-boot+18)/18));
                if (row.y>boot) center+=Axis(new Vector2(0,row.y-boot),roll,sign,scale);
                Vector2 a=center+right*(row.left-row.axis), b=center+right*(row.right-row.axis);
                joints[index++]=Point(Vector2.Lerp(a,new Vector2(2504+row.left,1087+row.y),rest),w.Depth);
                joints[index++]=Point(Vector2.Lerp(b,new Vector2(2504+row.right,1087+row.y),rest),w.Depth);
            }
            var shade=motion.At(WaitressShadow,0);
            shade.origin=new Vector2(foot.X-67*scale,foot.Floor-18*scale);
            shade.across=Vector2.right*(144*scale);
            shade.down=Vector2.up*(-31*scale);
            shade.left=shade.right=w.Depth;
            shade.alpha=w.Release*.72f/(1+foot.Lift*.06f);
            Draw(near ? nearShade : farShade,shade);
        }
    }
}
