// Narrow, headless stand-ins for Unity's mesh API. They record the submitted
// streams and counters. No graphics driver, scene, native timing or FPS here.
using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;

namespace UnityEngine.Rendering
{
    public enum LightProbeUsage { Off }
    public enum ReflectionProbeUsage { Off }
    public enum ShadowCastingMode { Off }
    public enum BlendMode { OneMinusSrcAlpha, OneMinusSrcColor }
}

namespace UnityEngine
{
    public struct Vector2
    {
        public float x, y;
        public Vector2(float x, float y) { this.x=x; this.y=y; }
        public static Vector2 right => new Vector2(1,0);
        public static Vector2 up => new Vector2(0,1);
        public static Vector2 operator +(Vector2 a,Vector2 b) => new Vector2(a.x+b.x,a.y+b.y);
        public static Vector2 operator -(Vector2 a,Vector2 b) => new Vector2(a.x-b.x,a.y-b.y);
        public static Vector2 operator *(Vector2 a,float b) => new Vector2(a.x*b,a.y*b);
        public static Vector2 operator *(float a,Vector2 b) => b*a;
        public static Vector2 Lerp(Vector2 a,Vector2 b,float x) => a+(b-a)*Mathf.Clamp01(x);
        public float sqrMagnitude => x*x+y*y;
        public Vector2 normalized => sqrMagnitude<1E-10f ? new Vector2() : this*(1/(float)Math.Sqrt(sqrMagnitude));
    }

    public partial struct Vector3
    {
        public float x,y,z;
        public Vector3(float x,float y,float z) { this.x=x; this.y=y; this.z=z; }
    }

    public struct Rect
    {
        public float xMin,xMax,yMin,yMax,width,height;
        public Rect(float x,float y,float w,float h)
        { xMin=x; xMax=x+w; yMin=y; yMax=y+h; width=w; height=h; }
    }

    public readonly struct Color32
    {
        public readonly uint rgba;
        public Color32(byte r, byte g, byte b, byte a) { rgba=(uint)(r|(g<<8)|(b<<16)|(a<<24)); }
    }

    public static partial class Mathf
    {
        public const float PI=(float)Math.PI;
        public static int Clamp(int x,int a,int b) => Math.Clamp(x,a,b);
        public static float Clamp(float x,float a,float b) => Math.Clamp(x,a,b);
        public static float Clamp01(float x) => Math.Clamp(x,0f,1f);
        public static float Abs(float x) => Math.Abs(x);
        public static float Sin(float x) => MathF.Sin(x);
        public static float Cos(float x) => MathF.Cos(x);
        public static long squareRoots;
        public static float Sqrt(float x) { squareRoots++; return MathF.Sqrt(x); }
        public static float Max(float x,float y) => Math.Max(x,y);
        public static int RoundToInt(float x) => (int)Math.Round(x);
    }

    public enum HideFlags { DontSave,HideAndDontSave }
    public enum MeshTopology { Triangles }
    public class Application { public static bool isPlaying=true; }
    public class Object
    {
        public string name;
        public HideFlags hideFlags;
        public static implicit operator bool(Object obj) => obj!=null;
        public static void Destroy(Object obj) {}
        public static void DestroyImmediate(Object obj) {}
    }
    public class TextAsset : Object { public string text; public byte[] bytes; }
    public class Texture2D : Object { public int width,height; }
    public class Shader : Object {}
    public partial class Material : Object
    {
        public Material(Shader s) {}
        public Texture2D mainTexture;
        public bool fixedProjection;
        public void EnableKeyword(string keyword)
        {
            if(keyword=="B05_RADIAL" || keyword=="B05_FIXED_CAMERA")return;
            if (keyword!="B17_FIXED_CAMERA") throw new ArgumentException(keyword);
            fixedProjection=true;
        }
        public int blend;
        public void SetInt(string key,int value) { blend=value; }
    }
    public partial class Mesh : Object
    {
        public int subMeshCount;
#if AUTHORING_TEST
        static int boundCount;
#else
        static ref int boundCount=>ref bounds;
        public static int bounds;
#endif
        public static int uploads,attributes,indexUpdates;
        public static void Reset() { uploads=boundCount=attributes=indexUpdates=0; }
        public Vector3[] vv;
        public int[] ids;
        public Vector2[] tex;
        public Color32[] tint;
        static void Copy<T>(T[] data,ref T[] dst)
        {
            if (dst==null || dst.Length!=data.Length) dst=new T[data.Length];
            Array.Copy(data,dst,data.Length);
        }
        public Vector3[] vertices { get=>vv; set { uploads++; Copy(value,ref vv); } }
        public int[] triangles { get=>ids; set { Copy(value,ref ids); } }
        public Vector2[] uv { set { attributes++; Copy(value,ref tex); } }
        public Color32[] colors32 { set { attributes++; Copy(value,ref tint); } }
        public void SetIndices(int[] values, MeshTopology type, int submesh, bool recalc)
        { indexUpdates++; Copy(values,ref ids); }
        public void RecalculateBounds() { boundCount++; }
        public void MarkDynamic() {}
    }
    public partial class Transform : Object
    {
        public void SetParent(Transform tr,bool w) {}
        public GameObject gameObject;
    }
    public partial class MeshFilter { public Mesh sharedMesh; }
    public partial class MeshRenderer
    {
        public bool enabled=true,receiveShadows,allowOcclusionWhenDynamic;
        public int sortingOrder;
        public Material sharedMaterial;
        public Rendering.LightProbeUsage lightProbeUsage;
        public Rendering.ShadowCastingMode shadowCastingMode;
        public Rendering.ReflectionProbeUsage reflectionProbeUsage;
    }
    public class GameObject : Object
    {
        public static List<GameObject> list=new List<GameObject>();
        public Transform transform=new Transform();
        public int layer;
        public bool activeSelf=true;
        public GameObject(string n) { name=n; transform.gameObject=this; transform.name=n; list.Add(this); }
        public MeshFilter filter;
        public MeshRenderer renderer;
        public T AddComponent<T>() where T:class,new()
        {
            var v=new T();
            if (v is MeshFilter f) filter=f;
            if (v is MeshRenderer r) renderer=r;
            return v;
        }
        public void SetActive(bool a) {}
    }
}

namespace Kings.B17
{
    [Flags] public enum B17Cast { None=0, Merchant=1, Tessa=2, Guest1=4, Minstrel=64, Cat=128, Waitress=256, All=511 }
    public class B17Location
    {
        public static string Export;
        public Texture2D room, atlas, foreground;
        public TextAsset animationData, geometry;

        static Texture2D ReadTexture(string name)
        {
            var bytes=File.ReadAllBytes(Path.Combine(Export,"Art",name+".png"));
            int Read(int n) => System.Buffers.Binary.BinaryPrimitives.ReadInt32BigEndian(bytes.AsSpan(n,4));
            return new Texture2D {width=Read(16),height=Read(20)};
        }

        public B17Location()
        {
            string dir=Export==null ? AppContext.BaseDirectory : Path.Combine(Export,"Data");
            room=Export==null ? new Texture2D{width=3840,height=2160} : ReadTexture("Sala");
            atlas=Export==null ? new Texture2D{width=4088,height=2980} : ReadTexture("Atlante0");
            foreground=Export==null ? null : ReadTexture("PrimoPiano");
            animationData=new TextAsset{bytes=File.ReadAllBytes(Path.Combine(dir,"Movimenti.bytes"))};
            geometry=new TextAsset{bytes=File.ReadAllBytes(Path.Combine(dir,"Proiezione.bytes"))};
        }
        public Shader layers=new Shader(),projector=new Shader();
        public Transform transform=new GameObject("Root").transform;
        public Transform architecture=new GameObject("Room").transform;
        public Transform[] anchors=Enumerable.Range(0,97).Select(i=>new GameObject("track "+i).transform).ToArray();
    }
}
