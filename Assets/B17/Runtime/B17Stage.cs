using System;
using System.IO;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using Object = UnityEngine.Object;

namespace Kings.B17
{
    // Reference modes are selected only by the diagnostic host. Both retain batching.
    public enum B17Profile { Candidate, Reference1464, Reference1464WithTable }

    // Geometry is transient in both Edit and Play. Only the authored parent transforms are saved.
    internal sealed partial class B17Stage : IDisposable
    {
        public const float EyeHeight = 1050f/870f;
        public const float Focal = 870f*3840/1182;
        const int Lamp = 2, ActorBody = 61, ActorHead = 62, Scroll = 63, Foreground = 96;
        const int FirstArm = 67, LastArm = 69;
        static readonly int[] Triangles = {0,1,2, 0,2,3};
        readonly List<Object> owned = new List<Object>();
        readonly Vector3[] corners = new Vector3[4];
        readonly Vector2[] texcoords = new Vector2[4];
        readonly Color32[] tint = new Color32[4];
        B17Motion motion;
        Part[] parts;
        public B17Profile Profile { get; private set; }
        public bool MovingCamera { get; private set; }
        public bool FixedProjection => Packed && Profile==B17Profile.Candidate && !MovingCamera;
        internal const int Furniture=6, WaitressShadow=83, Waitress=84;
        const int TableOrder=2*Waitress+3; // after the last actor, before the candle glows
        bool ReusePose => Packed && Profile==B17Profile.Candidate;

        internal bool HidePreview=false;
        T Own<T>(T obj) where T : Object
        {
            obj.hideFlags = HidePreview && obj is GameObject && !Application.isPlaying ? HideFlags.HideAndDontSave : HideFlags.DontSave;
            owned.Add(obj);
            return obj;
        }

        Part BuildMesh(string label, Transform parent, Material material, int order)
        {
            var mesh = Own(new Mesh {name = label});
            var go = Own(new GameObject(label));
            go.layer=parent.gameObject.layer;
            go.transform.SetParent(parent, false);
            go.AddComponent<MeshFilter>().sharedMesh = mesh;
            var renderer = go.AddComponent<MeshRenderer>();
            renderer.sharedMaterial = material;
            renderer.sortingOrder = order;
            renderer.shadowCastingMode = ShadowCastingMode.Off;
            renderer.receiveShadows = false;
            renderer.lightProbeUsage = LightProbeUsage.Off;
            renderer.reflectionProbeUsage = ReflectionProbeUsage.Off;
            renderer.allowOcclusionWhenDynamic = false;
            return new Part { renderer = renderer, mesh = mesh };
        }

        Part Card(string label, Transform parent, Material material, int order)
        {
            var part = Layer(label, parent, material, order);
            if (Packed) return part;
            part.mesh.MarkDynamic();
            part.mesh.vertices = corners;
            part.mesh.triangles = Triangles;
            return part;
        }

        // The contour atlas is computed offline. No runtime texture readback,
        // new renderer or alpha test. Each kept span samples the original UVs.
        Part Contour(Transform parent,Material material,int track,int[] boxes)
        {
            var p=motion.At(track,0);
            if(!motion.Constant(track) || p.alpha!=1 || p.left!=p.right || p.down.x!=0 || p.across.y!=0)
                throw new InvalidDataException("B17 · sagoma non statica.");
            var part=Layer(parent.name+" · sagoma",parent,material,2*track+2);
            var r=motion.Regions[p.tile];
            var points=part.initial=new Vector3[boxes.Length];
            part.uv=new Vector2[boxes.Length];
            part.color=new Color32[boxes.Length];
            part.indices=new int[boxes.Length/4*6];
            for(int j=0;j<boxes.Length;j+=4)
            {
                for(int k=0;k<4;k++)
                {
                    float x=boxes[j+(k==0 || k==3 ? 0 : 2)];
                    float y=boxes[j+(k<2 ? 1 : 3)];
                    points[j+k]=Point(p.origin+new Vector2(x,y),p.left);
                    part.uv[j+k]=UV(r,x/p.across.x,y/p.down.y);
                    part.color[j+k]=new Color32(255,255,255,255);
                }
                for(int k=0;k<6;k++) part.indices[j/4*6+k]=j+Triangles[k];
            }
            return part;
        }

        // Optional Factory extension. Eliminated at compile time in the location package.
        partial void BeforePack(Mesh background,Material projector,Transform parent);

        public void Build(B17Location d, bool packed = true, B17Profile profile=B17Profile.Candidate, bool movingCamera=false)
        {
            Profile=profile;
            MovingCamera=movingCamera;
            Packed = packed;
            if (!d.room || !d.atlas || !d.projector || !d.layers || !d.architecture)
                throw new InvalidDataException("B17 · riferimenti visivi incompleti.");
            bool fullHD=d.room.width==1920 && d.room.height==1080;
            if (!fullHD && (d.room.width!=3840 || d.room.height!=2160))
                throw new InvalidDataException("B17 · risoluzione della sala errata.");
            motion = new B17Motion(d.animationData,d.atlas,d.foreground,fullHD,profile!=B17Profile.Candidate);
            if (d.anchors == null || d.anchors.Length != motion.Count) throw new InvalidDataException("B17 · gerarchia incompleta.");
            var walls = Own(new Material(d.projector) {name="Sala · proiezione fissa", mainTexture=d.room});
            if (FixedProjection) walls.EnableKeyword("B17_FIXED_CAMERA");
            var cards = Own(new Material(d.layers) {name="Figure · alpha", mainTexture=d.atlas});
            cards.SetInt("_Destination", (int)BlendMode.OneMinusSrcAlpha);
            var front = cards;
            if (fullHD)
            {
                front = Own(new Material(d.layers) {name="Quinta · alpha", mainTexture=d.foreground});
                front.SetInt("_Destination", (int)BlendMode.OneMinusSrcAlpha);
            }
            var lights = Own(new Material(d.layers) {name="Bagliori · screen", mainTexture=d.atlas});
            lights.SetInt("_Destination", (int)BlendMode.OneMinusSrcColor);
            float[] geometry = B17Motion.Read(d.geometry);
            if (geometry.Length==0 || geometry.Length%12 != 0) throw new InvalidDataException("B17 · geometria incompleta.");
            var vertices = new Vector3[geometry.Length/3];
            var indices = new int[vertices.Length/4*6];
            for (int i=0, p=0; i<vertices.Length; ++i,p+=3)
                vertices[i] = new Vector3(geometry[p],geometry[p+1],geometry[p+2]);
            for (int i=0; i<indices.Length; ++i) indices[i] = 4*(i/6)+Triangles[i%6];
            var background = BuildMesh("Volumi · Blender", d.architecture, walls, 0).mesh;
            background.vertices = vertices;
            background.triangles = indices;
            background.RecalculateBounds();
            parts = new Part[motion.Count];
            for (int i=0; i<parts.Length; ++i)
            {
                if (!d.anchors[i]) throw new InvalidDataException("B17 · manca il gruppo " + i);
                if (i==Tables) { BuildTables(d.anchors[i],cards); continue; }
                Material material = i==Foreground ? front : motion.IsLight(i) ? lights : cards;
                if (FixedProjection && (i==Furniture || i==Foreground))
                    parts[i]=Contour(d.anchors[i],material,i,i==Furniture ? B17Contours.Furniture : B17Contours.Foreground);
                else
                    parts[i] = Card(d.anchors[i].name+" · "+i, d.anchors[i], material, 2*i+2);
            }
            BuildMerchant(d.anchors[ActorBody],cards);
            if (Packed) { BeforePack(background,walls,d.architecture); Pack(d.transform); }
        }

        static Vector3 Point(Vector2 px, float depth)
        {
            return new Vector3((px.x-1920)*depth/Focal, EyeHeight+(1080-px.y)*depth/Focal, depth);
        }

        void Draw(Part part, B17Motion.Pose p, float crop = 1)
        {
            int alpha = Mathf.Clamp(Mathf.RoundToInt(255*p.alpha),0,255);
            part.Show(alpha>0);
            if (alpha==0) return;
            if (part.NeedsCorners(p,crop))
            {
                corners[0] = Point(p.origin, p.left);
                corners[1] = Point(p.origin + p.across, p.right);
                corners[2] = Point(p.origin + p.across + p.down*crop, p.right);
                corners[3] = Point(p.origin + p.down*crop, p.left);
                part.Positions(corners);
            }
            if (part.tile!=p.tile || part.crop!=crop)
            {
                Rect r = motion.Regions[p.tile];
                float bottom = r.yMax - r.height*crop;
                texcoords[0] = new Vector2(r.xMin,r.yMax);
                texcoords[1] = new Vector2(r.xMax,r.yMax);
                texcoords[2] = new Vector2(r.xMax,bottom);
                texcoords[3] = new Vector2(r.xMin,bottom);
                part.UVs(texcoords);
                part.tile = p.tile;
                part.crop = crop;
            }
            if (part.alpha!=alpha)
            {
                Color32 color = new Color32(255,255,255,(byte)alpha);
                for (int k=0;k<4;++k) tint[k]=color;
                part.Colors(tint);
                part.alpha = alpha;
            }
        }

        static bool Player(int i) => i==ActorBody || i==ActorHead || (i>=FirstArm && i<=LastArm);

        static B17Cast Actor(int i)
        {
            if (i>=7 && i<=38) return (B17Cast)((int)B17Cast.Guest1 << ((i-7)/8));
            if (i==Scroll) return B17Cast.Merchant | B17Cast.Tessa;
            if (Player(i)) return B17Cast.Merchant;
            if (i>=59 && i<=66) return B17Cast.Tessa;
            if (i>=70 && i<=75) return B17Cast.Minstrel;
            if (i>=76 && i<=81) return B17Cast.Cat;
            if (i==WaitressShadow || i==Waitress) return B17Cast.Waitress;
            return B17Cast.None;
        }

        // A paused clock can still receive a restored pose, a cast change or a new
        // lighting setting. Include all visual inputs when reusing the last frame.
        bool presented, lastLetter, lastSmoke;
        float lastIdle, lastCounter, lastSeat, lastReturning, lastEye, lastLight;
        B17Cast lastCast;
        B17Walk cachedWalk;

        public bool Present(B17Playback state, float eye, float light, bool smoke, B17Cast cast)
        {
            float idle=state.IdleTime, counter=state.CounterTime;
            if (Packed && presented && idle==lastIdle && counter==lastCounter &&
                state.SeatProgress==lastSeat && state.Returning==lastReturning &&
                state.PlayingLetter==lastLetter && eye==lastEye && light==lastLight &&
                smoke==lastSmoke && cast==lastCast) return false;

            bool reuse=ReusePose && presented;
            bool rest=reuse && (state.SeatProgress==0 || state.SeatProgress==1) &&
                state.SeatProgress==lastSeat && state.Returning==lastReturning;
            if (!rest) cachedWalk=state.Walk;
            bool unchanged=reuse && eye==lastEye && cast==lastCast && smoke==lastSmoke && light==lastLight;
            Present(idle,counter,state.PlayingLetter,cachedWalk,eye,light,smoke,cast,
                rest && lastCast==cast,unchanged);
            presented=true;
            lastIdle=idle; lastCounter=counter; lastSeat=state.SeatProgress;
            lastReturning=state.Returning; lastLetter=state.PlayingLetter;
            lastEye=eye; lastLight=light; lastSmoke=smoke; lastCast=cast;
            return true;
        }

        // Two independent time sources. Only tracks 59..69 can play the letter sequence.
        public void Present(float time, float counter, bool letter, B17Walk walk, float eye,
            float light, bool smoke, B17Cast cast,bool sameRig=false,bool sameScene=false)
        {
            DrawMerchant(walk,counter,(cast & B17Cast.Merchant)!=0,sameRig);

            float sway=4.2f*Mathf.Sin(time*Mathf.PI*.4f);
            for (int i=0; i<parts.Length; ++i)
            {
                if (i==Tables || (FixedProjection && (i==Furniture || i==Foreground))) continue;
                // The lamp has procedural sway even though its recorded track is constant.
                if (sameScene && i!=Lamp && i!=58 && i!=86 && !Player(i) && i!=Scroll && motion.Constant(i)) continue;
                B17Cast actor=Actor(i);
                bool hide=(!smoke && i>=50 && i<=57) || (cast & actor)!=actor || (i==Scroll && !letter);
                if (hide) { parts[i].Show(false); continue; }

                if (walk.Active && Player(i)) continue;
                var p=motion.At(i, i>=59 && i<=69 ? counter : time);
                if (motion.IsLight(i)) p.alpha *= light;
                if (i==Lamp)
                {
                    p.origin.x += .07f*sway;
                    p.down.x += sway;
                }
                if (i==58 || i==86) p.origin.x += .8f*sway;
                // Pin outside edges without zooming the reference at rest.
                if (i==0 || i==Foreground)
                {
                    float leftShift = eye*Focal/p.left;
                    p.origin.x += leftShift;
                    p.across.x -= leftShift;
                    if (i==Foreground) p.across.x += eye*Focal/p.right;
                }
                Draw(parts[i],p);
            }
            for (int i=0; i<batches.Count; i++) batches[i].Flush();
        }

        public void Dispose()
        {
            for (int i=owned.Count-1;i>=0;--i)
            {
                if (!owned[i]) continue;
                if (Application.isPlaying)
                {
                    if (owned[i] is GameObject go) go.SetActive(false);
                    Object.Destroy(owned[i]);
                }
                else Object.DestroyImmediate(owned[i]);
            }
            owned.Clear();
        }
    }
}
