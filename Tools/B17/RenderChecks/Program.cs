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
            stage.Build(new B17Location(),packed);
            draws=GameObject.list.Where(g=>g.renderer!=null).OrderBy(g=>g.renderer.sortingOrder).ToArray();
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

    static void Main()
    {
        Console.WriteLine("case,frames,writesA,writesB,boundsA,boundsB,activeA,activeB,attributesA,attributesB,indexB");
        Run("idle",600); Run("empty",600); Run("walk",360); Run("seated",600);
        Run("letter",620); Run("pause",600); Run("pause-edits",60);
        Run("reverse",1600); Run("cast",1536);
    }
}
