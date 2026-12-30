using System;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Diagnostics;
using Kings.B05;
using Kings.B17;
using Kings.Factory.Actors;
using Kings.Factory.FreeWalk;
using UnityEngine;

static class Program
{
    record Node(long id,long parent,string name,Vector3 pos,KMElement control,long marker);
    record Fixture(string id,Node[] items,long frame,int[] slots,KMPlan baked);
    static readonly JsonSerializerOptions Options=new(){IncludeFields=true,IgnoreReadOnlyProperties=true};
    static void Check(bool ok,string detail){if(!ok)throw new Exception(detail);}

    // The test only exercises translations. Rotation, perspective and frame costs need Unity.
    static KMLayout Read(Fixture f)
    {
        var t=f.items.ToDictionary(n=>n.id,n=>new GameObject(n.name).transform);
        var l=new KMLayout{id=f.id,hall=f.id=="B17",frame=t[f.frame],transform=t[f.items[0].id],
            requiredSlots=f.slots,figure=new(),atlanteVita=new(),vita=new(),figuraShader=new(),sguardi=new(),proiettore=new()};
        l.guida=Enumerable.Range(0,8).Select(i=>new KMLesson{oggetto=l.frame,istruzioni="verified in check.py"}).ToArray();
        foreach(var n in f.items)
        {
            var tr=t[n.id];
            tr.localPosition=n.pos;
            if(n.id==f.frame)tr.localScale=Vector3.one*.002f;
            if(n.parent!=0){tr.parent=t[n.parent];tr.parent.children.Add(tr);}
            if(n.control==null)continue;
            tr.element=n.control;n.control.transform=tr;n.control.name=n.name;
            if(n.marker!=0)n.control.indicatore=t[n.marker];
        }
        return l;
    }
    static void Position(Transform tr)
    {
        foreach(Transform child in tr)
        {
            child.position=tr.position+child.localPosition;
            Position(child);
        }
    }
    static void Shift(Transform t,float x,float y)=>t.localPosition+=new Vector3(x,y,0);
    static int Stream(GameObject[] draws)
    {
        var hash=new HashCode();
        foreach(var go in draws)
        {
            if(!go.renderer.enabled)continue;
            var m=go.filter.sharedMesh;
            for(int j=0;j<m.ids.Length;j+=3)
            {
                if(m.ids[j]==m.ids[j+1])continue;
                for(int k=j;k<j+3;k++)
                {
                    int i=m.ids[k];
                    var p=m.vv[i];
                    Check(float.IsFinite(p.x+p.y+p.z),"non-finite vertex");
                    hash.Add(p.x);hash.Add(p.y);hash.Add(p.z);
                    if(m.tex!=null){hash.Add(m.tex[i].x);hash.Add(m.tex[i].y);}
                    if(m.tint!=null)hash.Add(m.tint[i].rgba);
                    if(m.colors!=null)hash.Add(m.colors[i]);
                }
            }
        }
        return hash.ToHashCode();
    }
    static byte[] Bytes(string name)=>File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory,name+".bytes"));
    static int[] Record(KMLayout owner,KMPlan plan,string mode)
    {
        GameObject.list.Clear();
        bool hall=owner.hall;
        var scene=new Performance(hall);
        var profile=plan?.Profile(owner)??(hall?WalkLighting.Hall:WalkLighting.Street);
        var location=new B05Location();
        var room=new B17Location();
        owner.runtime=mode=="Runtime" || mode=="Modified";
        using var design=plan==null?null:new KMDraw(owner,plan);
        using var street=hall?null:new B05Stage(location,true,design);
        using var life=hall?null:new FacadeLife(location,new Texture2D{width=2048,height=928},new LifeClip(Bytes("Vita"),2048,928),design?.plan);
        using var view=new A2View(room,hall,room.transform,new Texture2D{width=1536,height=768},profile,
            new Shader(),new LifeClip(Bytes("Vassoio"),512,352),new Texture2D{width=512,height=352},scene,design?.plan);
        int Order(GameObject g)=>g.name.StartsWith("Strada ")?31:g.name.StartsWith("Luce ")?70:g.renderer.sortingOrder;
        var draws=GameObject.list.Where(g=>g.renderer!=null).OrderBy(Order).ThenBy(g=>g.renderer.sortingOrder).ToArray();
        void Frame(int n)
        {
            float t=n/60f;
            scene.Step(1f/60,t,1750,1600,A2Facing.E,false,false);
            location.Playback.Tick(1.0/60);
            street?.Draw();life?.Draw(t,true,scene);
            view.Draw(1750,1600,1,A2Facing.E,1f/60,t,-1,0,false,true);
        }
        var frames=new int[61];
        for(int i=0;i<=600;i++)
        {
            Frame(i);
            if(i%10==0)frames[i/10]=Stream(draws);
            if(hall && i%10==0)
            {
                var bar=draws.Single(g=>g.name=="Tavolo e sedie").renderer;
                var waitress=draws.Single(g=>g.name.Contains("Cameriera")).renderer;
                Check(bar.sortingOrder==171 && waitress.sortingOrder is 168 or 170,"occlusion order");
            }
        }
        Mesh.Reset();
        var clock=Stopwatch.StartNew();
        for(int i=0;i<1200;i++)Frame(i+601);
        clock.Stop();
        Console.WriteLine($"{owner.id} {mode,-10} renderers={draws.Length}, vertex uploads={Mesh.uploads}, host time for 1200 steps={clock.Elapsed.TotalMilliseconds:F2} ms");
        return frames;
    }

    static void Main(string[] args)
    {
        var fixtures=JsonSerializer.Deserialize<Fixture[]>(File.ReadAllText(args[0]),Options);
        var streetPlan=fixtures.Single(f=>f.id=="B05").baked;
        var hallPlan=fixtures.Single(f=>f.id=="B17").baked;
        foreach(int hz in new[]{24,30,60,120,165})
        {
            var walk=new WalkTrial(true,true,streetPlan.Map(false),hallPlan.Map(true),
                                    WalkLighting.For(false,true),WalkLighting.SalaA03);
            var route=new TourRoute();
            float dt=1f/hz;
            route.Start();
            int frames=0;
            while(route.Active && frames<30*hz)
            {
                route.Tick(walk,dt);
                walk.Tick(dt);
                frames++;
            }
            Check(!route.Active && walk.Indoors && !walk.WalkingTo && walk.Mode==Phase.Free &&
                walk.Nearby.Id==ActionId.Tessa && walk.AtMarker,"tour failed at "+hz);
            Check(walk.Interact(ActionId.Tessa),"Tessa not interactive");
            walk.Tick(dt);
            Check(walk.Mode==Phase.Panel,"dialogue");
            walk.Back();
            var exit=walk.Map.Find(ActionId.Street);
            walk.Point(exit.MarkX,exit.MarkY);
            for(int i=0;i<10*hz && walk.WalkingTo;i++)walk.Tick(dt);
            Check(walk.Interact(ActionId.Street),"exit not interactive");
            for(int i=0;i<5*hz;i++)walk.Tick(dt);
            Check(!walk.Indoors && walk.Mode==Phase.Free,"return");
            walk.Reset();route.Start();route.Cancel();
            for(int i=0;i<12*hz;i++){route.Tick(walk,dt);walk.Tick(dt);}
            Check(!walk.Indoors && walk.Nearby.Id==ActionId.Door,"manual override");
            walk.EnterHall();
            for(int i=0;i<4*hz;i++)walk.Tick(dt);
            Check(walk.Indoors && !walk.WalkingTo,"direct entry");
            Console.WriteLine($"Tour OK · {hz} Hz, door, Tessa, return, manual, direct · {frames*dt:F2}s");
        }
        foreach(int hz in new[]{24,30,60,120,165})
        {
            float dt=1f/hz;
            var walk=new WalkTrial(true,true,streetPlan.Map(false),hallPlan.Map(true),
                                    WalkLighting.For(false,true),WalkLighting.SalaA03,scriptedHall:true);
            var baseline=new WalkTrial(true,true,streetPlan.Map(false),hallPlan.Map(true),
                                    WalkLighting.For(false,true),WalkLighting.SalaA03);
            // B05 motor and commands have exactly the legacy behaviour.
            for(int i=0;i<hz*10;i++)
            {
                float dx=i>hz*8 ? -1 : 0;
                walk.Tick(dt,dx,0);baseline.Tick(dt,dx,0);
                Check(walk.X==baseline.X && walk.Y==baseline.Y && walk.Mode==baseline.Mode,"B05 regression");
            }
            void Until(Func<bool> done,string name,int seconds=25)
            {
                for(int i=0;i<hz*seconds && !done();i++)
                {
                    walk.Tick(dt);
                    if(walk.Indoors)Check(walk.Map.ClampY(walk.X,walk.Y)==walk.Y,"B17 off floor");
                }
                Check(done(),name+" at "+hz);
            }
            void Still()
            {
                float x=walk.X,y=walk.Y;
                walk.Point(3300,1900);
                Check(!walk.Interact() && !walk.TakeLetter(),"free interaction in directed B17");
                for(int i=0;i<hz;i++)walk.Tick(dt,1,-1);
                Check(walk.X==x && walk.Y==y,"manual movement in B17");
            }
            walk.EnterHall();
            Check(walk.DirectedHall && walk.HallSelection==HallCommand.Host && walk.WalkingTo &&
                walk.Mode==Phase.Approach && walk.Selected.Id==ActionId.Tessa,"welcome immediately");
            // Choices can redirect the current path without moving the avatar instantly.
            float x0=walk.X,y0=walk.Y;
            Check(walk.RequestHall(HallCommand.Guests) && walk.HallSelection==HallCommand.Guests &&
                walk.Selected.Id==ActionId.Table && walk.X==x0 && walk.Y==y0,"choose during entry");
            walk.Tick(dt);
            float time=walk.Time;
            Check(!walk.RequestHall(HallCommand.Guests) && walk.Time==time,"duplicate resets action");
            Check(walk.RequestHall(HallCommand.Musician) && walk.Selected.Id==ActionId.Musician,"redirect while walking");
            Check(walk.RequestHall(HallCommand.Eavesdrop),"redirect back to table");
            Until(()=>walk.Mode==Phase.Seated,"automatic seated");
            Still();
            Check(walk.RequestHall(HallCommand.Guests) && walk.Mode==Phase.Seated && walk.Seat==1,
                "same authored seat, different dialogue");
            Check(walk.RequestHall(HallCommand.Letter) && walk.Mode==Phase.Rise &&
                  walk.HallSelection==HallCommand.Letter,"rise on letter request");
            Until(()=>walk.Mode==Phase.Letter,"walk to Tessa and perform letter");
            Check(!walk.Received && !walk.RequestHall(HallCommand.Letter),"no early or duplicate transfer");
            walk.Paused=true;time=walk.Time;walk.Tick(5);Check(walk.Time==time &&
                !walk.RequestHall(HallCommand.Exit),"pause");
            walk.Paused=false;
            Check(walk.RequestHall(HallCommand.BackRoom) && walk.HallQueued &&
                walk.HallSelection==HallCommand.BackRoom,"new UI selection during letter");
            Until(()=>walk.Mode==Phase.Panel && walk.Selected.Id==ActionId.BackRoom,"finish gesture then continue");
            Check(walk.Received,"letter contact retained");Still();
            Check(walk.RequestHall(HallCommand.Musician),"listen to minstrel");
            Until(()=>walk.Mode==Phase.Panel && walk.Selected.Id==ActionId.Musician,"minstrel");
            Check(walk.RequestHall(HallCommand.Exit),"leave via UI");
            Until(()=>!walk.Indoors && walk.Mode==Phase.Free,"B05 return");
            Check(!walk.DirectedHall && walk.Nearby.Id==ActionId.Door && walk.HallSelection==HallCommand.None,"B05 restored");
            Check(walk.Interact(ActionId.Door),"B05 door unchanged");
            Until(()=>walk.DirectedHall,"B05 to directed B17");
            Check(walk.HallSelection==HallCommand.Host && walk.WalkingTo,"welcome repeats");
            Until(()=>walk.Mode==Phase.Panel && walk.Selected.Id==ActionId.Tessa,"automatic arrival Tessa");
            Still();
            walk.Reset();Check(!walk.DirectedHall && !walk.Received,"reset");
            Console.WriteLine($"B17 regia UI OK · {hz} Hz, ingresso, scelte durante passo, seduta, pergamena, ritorno");
        }
        foreach(var f in fixtures)
        {
            var l=Read(f);
            Position(l.frame);
            var unedited=l.Compile(true);
            string Json(KMPlan p)=>JsonSerializer.Serialize(p,Options);
            Check(Json(unedited)==Json(f.baked),"initial runtime differs");
            var list=l.frame.GetComponentsInChildren<KMElement>(true);
            KMElement Find(int id)=>list.Single(e=>e.slots.Contains(id));
            var table=Find(l.hall?82:1);
            var lamp=Find(l.hall?39:200);
            var walker=Find(l.hall?84:139);
            var mid=walker.transform.GetComponentsInChildren<KMElement>(true).Where(e=>e.kind==KMElement.Kind.Waypoint).ToArray();
            Shift(table.transform,12,0);Shift(lamp.transform,20,0);Shift(mid[mid.Length/2].transform,0,12);
            Position(l.frame);
            var modified=l.Compile(true);
            Check(Json(modified)==Json(l.Compile(true)),"unstable compile");
            var reread=JsonSerializer.Deserialize<KMPlan>(Json(modified),Options);
            var layers=new LayerPlan(reread.layers);
            Check(layers[l.hall?82:1].dx==12 && layers[l.hall?39:200].dx==20,"furniture/light");
            Check(layers[l.hall?84:139].Offset(mid[mid.Length/2].secondo).y==-12,"NPC detour");
            Check(reread.lamps[0].x==unedited.lamps[0].x+20,"light not moved");
            var map=reread.Map(l.hall);
            foreach(var p in map.Places)Check(map.Hit(p.MarkX,p.MarkY).Id==p.Id && map.Nearest(p.X,p.Y).Id==p.Id,"hit "+p.Id);
            if(l.hall)Check(map.Find(ActionId.Table).X==unedited.Map(true).Find(ActionId.Table).X+12 && layers[97].dx==12 && layers[83].path!=null,"seating/shadow");
            var changedStreet=l.hall?null:map;
            var changedRoom=l.hall?map:null;
            var trial=new WalkTrial(true,true,changedStreet,changedRoom);
            void Advance(int limit,Func<bool> until)
            {
                for(int i=0;i<limit && !until();i++)trial.Tick(1/60f);
                Check(until(),"unreachable interaction on edited floor");
            }
            Advance(1400,()=>!trial.WalkingTo);
            Check(trial.Interact(ActionId.Door),"door after edit");
            Advance(400,()=>trial.Indoors && !trial.WalkingTo);
            var target=trial.Map.Find(ActionId.Table);
            trial.Point(target.MarkX,target.MarkY);
            Advance(900,()=>!trial.WalkingTo);
            Check(trial.Interact(ActionId.Table),"seat after edit");
            Advance(200,()=>trial.Mode==Phase.Seated);
            Check(trial.X==target.X && trial.Y==target.Y,"seat alignment");
            var original=Record(l,null,"Legacy");
            var author=Record(l,unedited,"Authoring");
            var packed=Record(l,f.baked,"Runtime");
            var edited=Record(l,reread,"Modified");
            var editAuthor=Record(l,modified,"EditSource");
            Check(author.SequenceEqual(packed),"authoring vs runtime");
            if(!l.hall)Check(original.SequenceEqual(packed),"legacy street vs runtime");
            Check(!packed.SequenceEqual(edited),"no visible geometry change");
            Check(editAuthor.SequenceEqual(edited),"edits lost during packing");
            var island=Find(l.hall?70:170);
            Shift(island.transform,-10,0);
            Position(l.frame);
            var extra=l.Compile(true);
            Check(!Record(l,extra,"Modified").SequenceEqual(edited),"independent cutout did not move");
            Console.WriteLine(l.id+" OK: 61 sampled streams, edits, markers and repeated compile. No GPU.");
        }
    }
}
