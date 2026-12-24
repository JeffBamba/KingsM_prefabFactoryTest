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
        public long writes, bounds, enabled, attributes, indices, squareRoots;

        public Capture(bool packed,B17Profile profile=B17Profile.Reference1464WithTable,bool moving=false)
        {
            GameObject.list.Clear();
            var host=new B17Location();
            stage.Build(host,packed,profile,moving);
            draws=GameObject.list.Where(g=>g.renderer!=null).OrderBy(g=>g.renderer.sortingOrder).ToArray();
            Check(draws[0].renderer.sharedMaterial.fixedProjection ==
                (profile==B17Profile.Candidate && packed && !moving),"wrong projection variant");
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
            Mathf.squareRoots=0;
            stage.Present(state,eye,light,smoke,cast);
            squareRoots+=Mathf.squareRoots;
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
        public void Reset() { writes=bounds=enabled=attributes=indices=squareRoots=0; }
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

    // Compare every unchanged triangle exactly. Check all new contour vertices
    // against the old affine surface, including UV, blend, colour and depth.
    static readonly int[] corners={0,1,2,0,2,3};
    static void CompareCut(Capture before,Capture after,string mode,int frame)
    {
        if (!after.stage.FixedProjection) { Compare(before,after,mode,frame); return; }
        int j=0;
        for(int i=0;i<before.n;)
        {
            bool furniture=i==368*6+6*6, front=i==before.n-6;
            if(!furniture && !front)
            {
                var a=before.stream[i++];
                var b=after.stream[j++];
                if(!a.p.x.Equals(b.p.x) || a.p.y!=b.p.y || a.p.z!=b.p.z ||
                   a.uv.x!=b.uv.x || a.uv.y!=b.uv.y || a.rgba!=b.rgba || a.blend!=b.blend)
                    throw new Exception($"{mode} {frame} changed corner {i-1}");
                continue;
            }
            var boxes=furniture ? B17Contours.Furniture : B17Contours.Foreground;
            float w=furniture ? 1972 : 3840, h=furniture ? 464 : 738;
            var first=before.stream[i]; var last=before.stream[i+2];
            for(int r=0;r<boxes.Length;r+=4) foreach(int k in corners)
            {
                float u=boxes[r+(k==0 || k==3 ? 0 : 2)]/w, v=boxes[r+(k<2 ? 1 : 3)]/h;
                var b=after.stream[j++];
                bool Near(float x,float y,float t,float z,float tolerance) => Math.Abs(x+(y-x)*t-z)<tolerance;
                if(!Near(first.p.x,last.p.x,u,b.p.x,.000002f) || !Near(first.p.y,last.p.y,v,b.p.y,.000002f) ||
                   !Near(first.uv.x,last.uv.x,u,b.uv.x,.0000002f) || !Near(first.uv.y,last.uv.y,v,b.uv.y,.0000002f) ||
                   first.rgba!=b.rgba || first.blend!=b.blend || first.p.z!=b.p.z)
                    throw new Exception($"{mode} {frame} contour vertex {j-1}");
            }
            i+=6;
        }
        Check(j==after.n,"contour length");
    }

    static void CheckReferenceSwitch()
    {
        var p=new B17Playback();
        int seated=0,returned=0;
        p.Cue+=cue=>{if(cue==B17Cue.Seated) seated++; if(cue==B17Cue.AtCounter) returned++;};
        p.Sit(); p.Advance(4.5f);
        using var candidate=new Capture(true,B17Profile.Candidate);
        candidate.Read(p,0,1,true,B17Cast.All);
        float pose=p.SeatProgress, clock=p.IdleTime;
        p.Paused=true;
        using(var reference=new Capture(true,B17Profile.Reference1464))
            reference.Read(p,0,1,true,B17Cast.All);
        using(var same=new Capture(true,B17Profile.Candidate))
        {
            same.Read(p,0,1,true,B17Cast.All);
            Compare(candidate,same,"held profile switch",0);
        }
        Check(seated==0 && returned==0 && pose==p.SeatProgress && clock==p.IdleTime,"profile changed playback");
        p.Paused=false; p.Advance(1.5f); p.Stand(); p.Advance(6);
        Check(seated==1 && returned==1,"lost or repeated arrival");
    }

    static void CheckTable()
    {
        using var historical=new Capture(false,B17Profile.Reference1464);
        using var corrected=new Capture(false,B17Profile.Candidate);
        int Order(Capture c,string label) => c.draws.Single(g=>g.name==label).renderer.sortingOrder;
        const string front="Tavolo e sedie";
        Check(Order(historical,front)==166,"missing 1.464 reference");
        int table=Order(corrected,front);
        Check(Order(corrected,"Sgabelli sul fondo")==109 && Order(corrected,"Sgabello A2")==107,"rear moved");
        foreach(var go in corrected.draws)
        {
            string label=go.name;
            if (label==front) continue;
            if (label.StartsWith("track "))
            {
                int i=int.Parse(label.Split(' ')[1]);
                Check(i>=85 ? go.renderer.sortingOrder>table : go.renderer.sortingOrder<table,
                    "table order "+label);
            }
            else Check(go.renderer.sortingOrder<table,"table order "+label);
        }
        Check(table==171 && Order(corrected,"track 83 · 83")==168 && Order(corrected,"track 84 · 84")==170,
            "waitress or shadow in front of table");
    }

    static void Run(string mode,int frames)
    {
        using var a=new Capture(false);
        using var b=new Capture(true);
        using var candidate=new Capture(true,B17Profile.Candidate,mode=="cast");
        var p=new B17Playback();
        if (mode=="walk" || mode=="reverse") p.Sit();
        if (mode=="letter") p.TryPlayLetter();
        if (mode=="seated") p.RestorePose(true);
        if (mode.StartsWith("pause")) p.Paused=true;
        var cast=mode=="empty"?(B17Cast)451:B17Cast.All;
        float light=1; bool smoke=true;
        Check(a.draws.Length==106 && b.draws.Length==8 && candidate.draws.Length==8,"unexpected renderer count");
        for (int i=-1;i<frames;i++)
        {
            if (i==0) { a.Reset(); b.Reset(); candidate.Reset(); }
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
            long previous=candidate.squareRoots;
            candidate.Read(p,eye,light,smoke,cast);
            if(mode=="walk" && p.InTransit)
                Check(candidate.squareRoots-previous==2,"walking legs skipped");
            CompareCut(b,candidate,mode,i);
        }
        Check(b.writes<a.writes && b.bounds<a.bounds && b.enabled<a.enabled,"missing reduction");
        if (mode=="pause") Check(b.writes+b.bounds+b.attributes+b.indices==0,"paused stream not idle");
        // Both knees are solved on the initial pose. Thereafter the standing
        // and seated profiles must still animate the head and the rest of the room.
        if (mode=="seated") Check(b.squareRoots==2*frames && candidate.squareRoots==0,"seated leg cache");
        if (mode=="walk") Check(b.squareRoots==frames*2 && candidate.squareRoots>0,"empty walking test");
        Check(candidate.writes<=b.writes && candidate.bounds<=b.bounds && candidate.enabled==b.enabled &&
            candidate.indices<=b.indices && candidate.attributes<=b.attributes,"regression on "+mode);
        Console.WriteLine($"{mode},{frames},{a.writes},{b.writes},{a.bounds},{b.bounds},{a.enabled},{b.enabled},{a.attributes},{b.attributes},{b.indices},{candidate.writes},{candidate.bounds},{candidate.enabled},{candidate.attributes},{candidate.indices},{b.squareRoots},{candidate.squareRoots}");
    }

    static void VerifyFhd(string path)
    {
        B17Location.Export=path;
        var host=new B17Location();
        var original=System.IO.File.ReadAllBytes(System.IO.Path.Combine(AppContext.BaseDirectory,"Movimenti.bytes"));
        var actual=host.animationData.bytes;
        const int start=(6+168*5)*4;
        var baseline=new B17Motion(host.animationData,host.atlas,host.foreground,true,true);
        var field=typeof(B17Motion).GetField("data",System.Reflection.BindingFlags.NonPublic |
            System.Reflection.BindingFlags.Instance);
        var raw=(float[])field.GetValue(baseline);
        var restored=new byte[raw.Length*4];
        Buffer.BlockCopy(raw,0,restored,0,restored.Length);
        Check(restored.AsSpan(start).SequenceEqual(original.AsSpan(start)),"rig changed");
        Check(!baseline.Compact && actual.Length<restored.Length && BitConverter.ToSingle(restored,4)==2,"reference");
        Check(host.geometry.bytes.AsSpan().SequenceEqual(System.IO.File.ReadAllBytes(
            System.IO.Path.Combine(AppContext.BaseDirectory,"Proiezione.bytes"))),"projection changed");
        var motion=new B17Motion(host.animationData,host.atlas,host.foreground,true);
        Check(motion.Compact && motion.ValueBytes<baseline.ValueBytes && actual.Length==493846,"V3 expected");
        for (int i=0;i<97;i++) for (int step=0;step<=1200;step++)
        {
            float t=step/120f;
            Check(motion.At(i,t).Equals(baseline.At(i,t)) && motion.IsLight(i)==baseline.IsLight(i),"pose mismatch");
        }
        foreach(var bad in new[]{actual[..^1],actual[..^4],actual.Concat(new byte[4]).ToArray(),(byte[])actual.Clone()})
        {
            bad[start+1]|=(byte)(bad.Length==actual.Length ? 128 : 0);
            try
            {
                new B17Motion(new TextAsset{bytes=bad},host.atlas,host.foreground,true);
                throw new Exception("invalid V3 accepted");
            }
            catch(System.IO.InvalidDataException) {}
        }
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
        CheckTable();
        CheckReferenceSwitch();
        Console.WriteLine("case,frames,writesSingle,writes1464,boundsSingle,bounds1464,activeSingle,active1464,attributesSingle,attributes1464,index1464,writes1465,bounds1465,active1465,attributes1465,index1465,kneeSolves1464,kneeSolves1465");
        Run("idle",600); Run("empty",600); Run("walk",360); Run("seated",600);
        Run("letter",620); Run("pause",600); Run("pause-edits",60);
        Run("reverse",1600); Run("cast",1536);
    }
}
