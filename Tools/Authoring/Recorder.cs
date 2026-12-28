global using Texture=UnityEngine.Texture2D;
// Stand-ins for the offline test only. Translation-only hierarchy, no GPU or Unity serialization.
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using UnityEngine;
namespace UnityEngine.Rendering { public class SortingGroup { public int sortingOrder; } }
namespace UnityEngine
{
    class DisallowMultipleComponent:Attribute{}
    class HideInInspector:Attribute{}
    class MinAttribute:Attribute{public MinAttribute(float n){}}
    class RangeAttribute:Attribute{public RangeAttribute(float a,float b){}}
    public class MonoBehaviour:Object
    {
        public Transform transform;
        public bool enabled=true;
        public T GetComponent<T>() where T:class =>
            this is Kings.Factory.FreeWalk.KMLayout layout && layout.hall
                ? new Kings.Factory.FreeWalk.B17SalaA() as T : null;
    }
    public partial struct Vector3
    {
        public static Vector3 one=>new(1,1,1);
        public static Vector3 zero=>default;
        public static Vector3 operator*(Vector3 a,float f)=>new(a.x*f,a.y*f,a.z*f);
        public static Vector3 operator+(Vector3 a,Vector3 b)=>new(a.x+b.x,a.y+b.y,a.z+b.z);
        public static Vector3 operator-(Vector3 a,Vector3 b)=>new(a.x-b.x,a.y-b.y,a.z-b.z);
        public static bool operator==(Vector3 a,Vector3 b)=>a.Equals(b);
        public static bool operator!=(Vector3 a,Vector3 b)=>!a.Equals(b);
        public override bool Equals(object obj)=>base.Equals(obj);
        public override int GetHashCode()=>base.GetHashCode();
        public float sqrMagnitude=>x*x+y*y+z*z;
    }
    public static class Quaternion{public const int identity=0;}
    public struct Matrix
    {
        public float m00,m01,m10,m11,m20,m21,m23;
        public static Matrix operator*(Matrix a,Matrix b)=>b;
        public Vector3 MultiplyPoint3x4(Vector3 p)=>p;
    }
    public partial class Transform:IEnumerable
    {
        public Transform parent;
        public int localRotation;
        public Vector3 position,localPosition,localScale=Vector3.one;
        public Matrix worldToLocalMatrix,localToWorldMatrix=new(){m00=1,m11=1};
        public readonly List<Transform> children=new();
        public MonoBehaviour element;
        public bool IsChildOf(Transform t)=>this==t || parent!=null && parent.IsChildOf(t);
        public IEnumerator GetEnumerator()=>children.GetEnumerator();
        public bool TryGetComponent<T>(out T e)where T:class{e=element as T;return e!=null;}
        public T[] GetComponentsInChildren<T>(bool inactive)=>new object[]{element}.OfType<T>()
            .Concat(children.SelectMany(c=>c.GetComponentsInChildren<T>(inactive))).ToArray();
    }
    public record struct Color(float r,float g,float b,float a)
    {
        public static Color white=>new(1,1,1,1);
        public static Color clear=>default;
    }
    public struct Bounds{public Bounds(Vector3 p,Vector3 s){}}
    public partial class Mesh
    {
        public Bounds bounds;
        public Color[] colors;
        public void SetUVs(int i,List<Vector3> t)=>throw new NotSupportedException();
        public void SetTriangles(List<int> t,int j,bool b)=>throw new NotSupportedException();
    }
    public partial class MeshFilter{public T GetComponent<T>()=>throw new NotSupportedException();}
    public partial class MeshRenderer:UnityEngine.Object{ public Material[] sharedMaterials; public GameObject gameObject; }
    public partial class Material
    {
        public Material(Material m){mainTexture=m.mainTexture;}
        public Shader shader;
        public void CopyPropertiesFromMaterial(Material m)=>throw new NotSupportedException();
        public void SetTexture(string k,Texture2D v){}
        public Texture2D GetTexture(string k)=>null;
        public void SetFloat(string k,float v){}
        public bool HasProperty(string k)=>false;
        public void SetColor(string k,Color c)=>throw new NotSupportedException();
    }
    public static class JsonUtility
    {
        public static T FromJson<T>(string text)=>JsonSerializer.Deserialize<T>(text,new JsonSerializerOptions{IncludeFields=true});
    }
    public static partial class Mathf
    {
        public static float Round(float v)=>MathF.Round(v);
        public static float SmoothStep(float a,float b,float v){v=Clamp01(v);return a+(b-a)*v*v*(3-2*v);}
    }
}
namespace Kings.B05
{
    public class B05Location
    {
        public B05Playback Playback=new();
        public bool Hero,Locals,Lighting;
        public Texture2D left=new(),right=new(),atlas=new();
        public Shader projector=new(),layers=new(),screen=new();
        public TextAsset geometry=new(){text=File.ReadAllText("Assets/B05/Data/Scena.json")};
        public TextAsset movement=new(){bytes=File.ReadAllBytes("Assets/B05/Data/Movimenti.bytes")};
        public Transform house,props,crowd,merchant,front,effects;
        public B05Location(){house=props=crowd=merchant=front=effects=new GameObject("Street").transform;}
    }
}

// Presence marker for the indoor height profile. Meshes are checked in check_sala_a.py.
namespace Kings.Factory.FreeWalk { public sealed class B17SalaA : UnityEngine.Object {} }
