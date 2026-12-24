using System;
using System.IO;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using Object = UnityEngine.Object;

namespace Kings.B17
{
    // Geometry is transient in both Edit and Play. Only the authored parent transforms are saved.
    internal sealed class B17Stage : IDisposable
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
        Part seatedLegs;

        sealed class Part
        {
            public MeshRenderer renderer;
            public Mesh mesh;
            public int tile = -1, alpha = -1;
        }

        T Own<T>(T obj) where T : Object
        {
            obj.hideFlags = HideFlags.DontSave;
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
            var part = BuildMesh(label, parent, material, order);
            part.mesh.MarkDynamic();
            part.mesh.vertices = corners;
            part.mesh.triangles = Triangles;
            return part;
        }

        public void Build(B17Location d)
        {
            if (!d.room || !d.atlas || !d.projector || !d.layers || !d.architecture ||
                d.room.width!=3840 || d.room.height!=2160)
                throw new InvalidDataException("B17 · riferimenti visivi incompleti o risoluzione della sala errata.");
            motion = new B17Motion(d.animationData, d.atlas);
            if (d.anchors == null || d.anchors.Length != motion.Count) throw new InvalidDataException("B17 · gerarchia incompleta.");
            var walls = Own(new Material(d.projector) {name="Sala · proiezione fissa", mainTexture=d.room});
            var cards = Own(new Material(d.layers) {name="Figure · alpha", mainTexture=d.atlas});
            cards.SetInt("_Destination", (int)BlendMode.OneMinusSrcAlpha);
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
                parts[i] = Card(d.anchors[i].name+" · "+i, d.anchors[i], motion.IsLight(i)?lights:cards, 2*i+2);
            }
            seatedLegs = Card("Seduta · gambe", d.anchors[ActorBody], cards, 2*ActorBody+1);
        }

        static Vector3 Point(Vector2 px, float depth)
        {
            return new Vector3((px.x-1920)*depth/Focal, EyeHeight+(1080-px.y)*depth/Focal, depth);
        }

        void Draw(Part part, B17Motion.Pose p, float crop = 1)
        {
            int alpha = Mathf.Clamp(Mathf.RoundToInt(255*p.alpha),0,255);
            part.renderer.enabled = alpha>0;
            if (alpha==0) return;
            corners[0] = Point(p.origin, p.left);
            corners[1] = Point(p.origin + p.across, p.right);
            corners[2] = Point(p.origin + p.across + p.down*crop, p.right);
            corners[3] = Point(p.origin + p.down*crop, p.left);
            part.mesh.vertices = corners;
            part.mesh.RecalculateBounds();
            int key = crop<1 ? -2-p.tile : p.tile;
            if (part.tile!=key)
            {
                Rect r = motion.Regions[p.tile];
                float bottom = r.yMax - r.height*crop;
                texcoords[0] = new Vector2(r.xMin,r.yMax);
                texcoords[1] = new Vector2(r.xMax,r.yMax);
                texcoords[2] = new Vector2(r.xMax,bottom);
                texcoords[3] = new Vector2(r.xMin,bottom);
                part.mesh.uv = texcoords;
                part.tile = key;
            }
            if (part.alpha!=alpha)
            {
                Color32 color = new Color32(255,255,255,(byte)alpha);
                for (int k=0;k<4;++k) tint[k]=color;
                part.mesh.colors32 = tint;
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
            if (i==83 || i==84) return B17Cast.Waitress;
            return B17Cast.None;
        }

        // Two independent time sources. Only tracks 59..69 can play the letter sequence.
        public void Present(float time, float counter, bool letter, float seatProgress, float eye,
            float light, bool smoke, B17Cast cast)
        {
            // The master has two marked positions but no walk cycle between them. Fade only
            // the merchant at the cut, then lower the figure behind the painted table edge.
            bool atTable=seatProgress>=.5f;
            float opacity=atTable ? Mathf.SmoothStep(0,1,(seatProgress-.5f)*4)
                                  : Mathf.SmoothStep(0,1,1-seatProgress*2);
            float settle=Mathf.SmoothStep(0,1,(seatProgress-.5f)*2);
            float rise=59*(1-settle);
            if (atTable && (cast & B17Cast.Merchant)!=0)
            {
                var seat=motion.At(7,0);
                seat.origin=new Vector2(783,1300-rise);
                seat.across*=1.17f;
                seat.down=seat.down*1.17f + Vector2.up*rise;
                seat.left=seat.right=6.78f;
                seat.alpha*=opacity;
                Draw(seatedLegs,seat);
            }
            else seatedLegs.renderer.enabled=false;

            float sway=4.2f*Mathf.Sin(time*Mathf.PI*.4f);
            for (int i=0; i<parts.Length; ++i)
            {
                B17Cast actor=Actor(i);
                bool hide=(!smoke && i>=50 && i<=57) || (cast & actor)!=actor || (i==Scroll && !letter);
                if (hide) { parts[i].renderer.enabled=false; continue; }

                var p=motion.At(i, i>=59 && i<=69 ? counter : time);
                if (Player(i)) p.alpha*=opacity;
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
                if (atTable && Player(i))
                {
                    p.origin = new Vector2(857,1305-rise) + (p.origin-new Vector2(2597,1190))*.92f;
                    p.across *= .92f; p.down *= .92f;
                    p.left = p.right = 6.78f;
                }
                Draw(parts[i],p,atTable && i==ActorBody ? .54f : 1);
            }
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
