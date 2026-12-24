using System;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;
using Kings.B17;

static class Program
{
    // Compare the ordered triangles, including actual UVs on cropped limbs, depth
    // and the blend mode. Ignore only explicitly collapsed (hidden) indices.
    struct Corner
    {
        public Vector3 p;
        public Vector2 uv;
        public uint rgba;
        public int blend;
    }

    sealed class Capture : IDisposable
    {
        public readonly B17Stage stage=new B17Stage();
        public readonly Corner[] stream=new Corner[4096];
        public readonly GameObject[] draws;
        public int n;
        public long writes, bounds, enabled, attributes, indices;

        public Capture(bool packed)
        {
            GameObject.list.Clear();
            var host=new B17Location();
            stage.Build(host,packed);
            draws=GameObject.list.Where(g=>g.renderer!=null).OrderBy(g=>g.renderer.sortingOrder).ToArray();
            foreach (var go in draws)
            {
                int order=go.renderer.sortingOrder;
                var sheet=order==0 ? host.room : (order==194 && host.foreground ? host.foreground : host.atlas);
                Check(go.renderer.sharedMaterial.mainTexture==sheet,"Wrong sheet for order "+order);
            }
        }
        public void Dispose() => stage.Dispose();
        public void Read(B17Playback state, float eye, float light, bool smoke, B17Cast cast)
        {
            Mesh.Reset();
            stage.Present(state,eye,light,smoke,cast);
            writes+=Mesh.uploads; bounds+=Mesh.bounds; attributes+=Mesh.attributes; indices+=Mesh.indexUpdates;
            n=0;
            foreach (var go in draws)
            {
                if (!go.renderer.enabled) continue;
                enabled++;
                var m=go.filter.sharedMesh;
                int blend=go.renderer.sortingOrder==0 ? -1 : go.renderer.sharedMaterial.blend;
                for (int j=0; j<m.ids.Length; j+=3)
                {
                    if (m.ids[j]==m.ids[j+1] && m.ids[j+1]==m.ids[j+2]) continue;
                    for (int k=j; k<j+3; k++)
                    {
                        int id=m.ids[k];
                        stream[n++]=new Corner {p=m.vv[id], uv=blend<0?default:m.tex[id],
                            rgba=blend<0?0:m.tint[id].rgba, blend=blend};
                    }
                }
            }
        }
        public void Reset() { writes=bounds=enabled=attributes=indices=0; }
    }

    static void Check(bool ok,string detail) { if (!ok) throw new Exception(detail); }
    static void Compare(Capture a,Capture b,string name,int frame)
    {
        if (a.n!=b.n) throw new Exception($"{name} frame {frame} corner count {a.n} != {b.n}");
        for (int i=0;i<a.n;i++)
        {
            ref var x=ref a.stream[i]; ref var y=ref b.stream[i];
            if (x.p.x!=y.p.x || x.p.y!=y.p.y || x.p.z!=y.p.z || x.uv.x!=y.uv.x || x.uv.y!=y.uv.y ||
                x.blend!=y.blend || x.rgba!=y.rgba) throw new Exception($"{name} frame {frame} corner {i}");
        }
    }

    static void Run(string mode,int frames)
    {
        using var a=new Capture(false);
        using var b=new Capture(true);
        var p=new B17Playback();
        if (mode=="walk" || mode=="reverse") p.Sit();
        if (mode=="letter") p.TryPlayLetter();
        if (mode=="seated") p.RestorePose(true);
        if (mode.StartsWith("pause")) p.Paused=true;
        var cast=mode=="empty"?(B17Cast)451:B17Cast.All;
        float light=1; bool smoke=true;
        Check(a.draws.Length==106 && b.draws.Length==8,"unexpected renderer count");
        for (int i=-1;i<frames;i++)
        {
            if (i==0) { a.Reset(); b.Reset(); }
            if (mode=="reverse")
            {
                if (i==160 || i==680) p.Stand();
                if (i==240) p.Sit();
                if (i==791) p.TryPlayLetter();
                if (i==357 || i==450) p.Paused=!p.Paused;
            }
            if (mode=="pause-edits" && i>=0)
            {
                if (i==1) p.RestorePose(true);
                if (i==5) p.RestorePose(false);
                if (i==12) p.PreviewLetter(5.3f);
                if (i==14) light=0;
                if (i==16) smoke=false;
                if (i==18) cast=B17Cast.None;
                if (i==20) { cast=B17Cast.All; light=1.5f; smoke=true; }
            }
            if (mode=="cast" && i>=0)
            {
                cast=(B17Cast)(i%512);
                light=i%17<5?0f:1.35f;
                smoke=i%61>12;
                if (i==40) p.Sit();
                if (i==555) p.Stand();
                if (i==909) p.TryPlayLetter();
            }
            p.Advance(mode=="reverse" ? (i%2==0?1f/144:1f/30) : 1f/60);
            float eye=mode=="cast" ? (i%2==0?.0615f:-.0615f) :
                0f;
            a.Read(p,eye,light,smoke,cast);
            b.Read(p,eye,light,smoke,cast);
            Compare(a,b,mode,i);
        }
        Check(b.writes<a.writes && b.bounds<a.bounds && b.enabled<a.enabled,"missing reduction");
        if (mode=="pause") Check(b.writes+b.bounds+b.attributes+b.indices==0,"paused stream not idle");
        Console.WriteLine($"{mode},{frames},{a.writes},{b.writes},{a.bounds},{b.bounds},{a.enabled},{b.enabled},{a.attributes},{b.attributes},{b.indices}");
    }

    static void VerifyFhd(string path)
    {
        B17Location.Export=path;
        var host=new B17Location();
        var original=System.IO.File.ReadAllBytes(System.IO.Path.Combine(AppContext.BaseDirectory,"Movimenti.bytes"));
        var actual=host.animationData.bytes;
        const int start=(6+168*5)*4;
        Check(actual.AsSpan(start).SequenceEqual(original.AsSpan(start)),"rig changed");
        Check(host.geometry.bytes.AsSpan().SequenceEqual(System.IO.File.ReadAllBytes(
            System.IO.Path.Combine(AppContext.BaseDirectory,"Proiezione.bytes"))),"projection changed");
        var motion=new B17Motion(host.animationData,host.atlas,host.foreground,true);
        for (int i=0; i<168; i++)
        {
            int offset=24+i*20;
            var sheet=i==70 ? host.foreground : host.atlas;
            float w=(float)Math.Ceiling(BitConverter.ToSingle(original,offset+12)*.5);
            float h=(float)Math.Ceiling(BitConverter.ToSingle(original,offset+16)*.5);
            var r=motion.Regions[i];
            Check(Math.Abs(r.width*sheet.width-w)<.001f && Math.Abs(r.height*sheet.height-h)<.001f &&
                  Math.Abs(r.xMin*sheet.width-BitConverter.ToSingle(actual,offset+4))<.001f &&
                  Math.Abs((1-r.yMax)*sheet.height-BitConverter.ToSingle(actual,offset+8))<.001f,
                  "Wrong UV rectangle "+i);
        }
        try
        {
            new B17Motion(host.animationData,host.atlas,null,true);
            throw new Exception("missing foreground accepted");
        }
        catch (System.IO.InvalidDataException) {}
    }

    static void Main(string[] args)
    {
        if (args.Length==2 && args[0]=="--fhd") VerifyFhd(args[1]);
        else if (args.Length!=0) throw new ArgumentException("Expected --fhd <package>");
        Console.WriteLine("case,frames,writesA,writesB,boundsA,boundsB,activeA,activeB,attributesA,attributesB,indexB");
        Run("idle",600); Run("empty",600); Run("walk",360); Run("seated",600);
        Run("letter",620); Run("pause",600); Run("pause-edits",60);
        Run("reverse",1600); Run("cast",1536);
    }
}
