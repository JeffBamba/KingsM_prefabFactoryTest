using System;
using Kings.Factory.Actors;
using System.IO;
using System.Linq;
using Kings.Factory.FreeWalk;
using Kings.B17;
using UnityEngine;

static class Program
{
    static void Check(bool ok,string detail)
    {
        if (!ok) throw new Exception(detail);
    }
    static void Walk(WalkTrial trial,ActionId id,float dt)
    {
        var p=trial.Map.Find(id);
        Check(p.Id==id,"missing destination "+id);
        trial.Point(p.MarkX,p.MarkY);
        for(int frame=0;frame<16/dt && trial.WalkingTo;frame++)
        {
            trial.Tick(dt);
            Check(trial.Map.ClampY(trial.X,trial.Y)==trial.Y,"off floor");
        }
        Check(!trial.WalkingTo && trial.Mode==Phase.Free,"unsolicited action "+id);
        Check(trial.Nearby.Id==id,"nearest "+id+" at "+trial.X+", "+trial.Y+" got "+trial.Nearby.Id);
        Check(trial.Face==p.Look,"arrival "+id);
        Check(trial.Interact(id),"interaction "+id);
        Check(!trial.Interact(id),"repeat accepted during alignment");
        trial.Tick(dt);
    }
    static void Scenario(int fps,bool revised=false)
    {
        float dt=1f/fps;
        var trial=new WalkTrial(revised);
        Check(trial.X<0 && !trial.Interact(),"spawn");
        for (int i=0;i<fps*7;i++) trial.Tick(dt);
        Check(trial.Nearby.Id==ActionId.Door && trial.X==1750 && trial.Face==A2Facing.N && !trial.WalkingTo,"intro");
        Check(!trial.Interact(ActionId.Paper),"out-of-range key");
        trial.Point(2700,1340);
        trial.Tick(dt);
        Check(trial.Mode==Phase.Free && trial.WalkingTo,"far click started action");
        trial.Paused=true;
        float hold=trial.X;
        trial.Tick(10,1,1);
        Check(trial.X==hold && !trial.Interact(),"pause");
        trial.Back();
        trial.Tick(dt,-1,0);
        Check(!trial.WalkingTo && trial.X<hold,"manual override");
        Walk(trial,ActionId.Paper,dt);
        Check(trial.Mode==Phase.Panel && !trial.TakeLetter(),"paper");
        trial.Back();
        Walk(trial,ActionId.Rear,dt);
        Check(trial.Mode==Phase.Panel && trial.Selected.Id==ActionId.Rear,"rear");
        trial.Back();
        Walk(trial,ActionId.Door,dt);
        Check(trial.Mode==Phase.Climb,"stairs");
        for(int i=0;i<fps*2;i++) trial.Tick(dt);
        if(revised)
        {
            Check(trial.Indoors && trial.Entering && trial.Face==A2Facing.N && trial.WalkingTo && trial.Y<1794,"walking in");
            float y=trial.Y;
            trial.Paused=true;trial.Tick(2);Check(trial.Y==y,"arrival pause");trial.Back();
            for(int i=0;i<fps*2;i++)trial.Tick(dt);
            Check(!trial.Entering && trial.Y==1550 && !trial.WalkingTo,"arrival finished");
        }
        Check(trial.Indoors && trial.Mode==Phase.Free && !trial.Interact(ActionId.Tessa),"indoor spawn");
        Walk(trial,ActionId.Tessa,dt);
        Check(trial.Mode==Phase.Panel && trial.TakeLetter() && !trial.TakeLetter(),"Tessa");
        trial.Tick(5.2f);
        Check(!trial.Received,"early transfer");
        trial.Tick(.11f);
        Check(trial.Received && trial.Mode==Phase.Letter,"contact");
        trial.Tick(5);
        Check(trial.Mode==Phase.Panel,"end of letter");
        trial.Back();
        Walk(trial,ActionId.BackRoom,dt);trial.Back();
        Walk(trial,ActionId.Musician,dt);trial.Back();
        Walk(trial,ActionId.Table,dt);
        trial.Tick(.8f);
        Check(trial.Mode==Phase.Seated && trial.Seat==1,"sit");
        Check(trial.Interact(),"rise");
        trial.Tick(.8f);
        Walk(trial,ActionId.Street,dt);
        trial.Tick(.36f);
        Check(!trial.Indoors && trial.Mode==Phase.Descend,"return");
        trial.Tick(2);
        Check(trial.Face==A2Facing.S && trial.Nearby.Id==ActionId.Door && trial.Received,"door restore");
        if(revised) for(int cycle=0;cycle<4;cycle++)
        {
            int previous=trial.Revision;
            Check(trial.Interact(ActionId.Door),"re-enter");
            for(int i=0;i<fps*4;i++)trial.Tick(dt);
            Check(trial.Indoors && trial.Profile==WalkLighting.Hall && !trial.WalkingTo,"switch to room");
            Walk(trial,ActionId.Street,dt);
            for(int i=0;i<fps*3;i++)trial.Tick(dt);
            Check(!trial.Indoors && trial.Profile==WalkLighting.Street && trial.Received &&
                  trial.Revision==previous+2 && trial.Nearby.Id==ActionId.Door &&
                  trial.Face==A2Facing.S && trial.Fade==0,"repeat visit "+cycle);
        }
        trial.Reset();
        Check(!trial.Received && trial.Entering,"reset");
        for(int i=0;i<fps*18;i++) trial.Tick(dt,1,-1);
        Check(trial.X==trial.Map.Max && trial.Map.ClampY(trial.X,-1)==trial.Y,"top right bound");
        for(int i=0;i<fps*16;i++) trial.Tick(dt,-1,1);
        Check(trial.X==trial.Map.Min && trial.Map.ClampY(trial.X,3000)==trial.Y,"bottom left bound");
        Console.WriteLine("OK "+fps+" Hz · B05 → B17 → B05, eight stops, keyboard, click, pause, bounds");
    }
    static void Directions(bool indoors,bool revised=false)
    {
        const float dt=1f/60;
        for(int i=0;i<8;i++)
        {
            var f=(A2Facing)i;
            float dx=(float)Math.Round(Math.Cos(i*Math.PI/4)),dy=(float)Math.Round(Math.Sin(i*Math.PI/4));
            foreach(bool manual in new[]{true,false})
            {
                var sim=new WalkTrial(revised);
                for(int j=0;j<420;j++)sim.Tick(dt);
                if (indoors)
                {
                    sim.Interact();
                    for(int j=0;j<240;j++)sim.Tick(dt);
                }
                Check(sim.Indoors==indoors,"spawn");
                if (!indoors) for(int j=0;j<51;j++)sim.Tick(dt,0,1);
                var map=sim.Map;
                float x=sim.X+dx*115;
                float y=map.YAt(x,map.Fraction(sim.X,sim.Y))+dy*115/1.9f;
                if(manual)sim.Tick(dt,dx,dy);
                else
                {
                    sim.Point(x,y);
                    for(int j=0;j<90 && sim.WalkingTo;j++)sim.Tick(dt);
                }
                Check(sim.Face==f,"heading "+f+" got "+sim.Face+" "+manual+" "+indoors);
                for(int j=0;j<120;j++)sim.Tick(dt);
                Check(sim.Face==f && !sim.WalkingTo,"lost idle "+f);
            }
        }
        Console.WriteLine("OK · 8 manual + 8 pointer headings, stop and retain facing in "+(indoors?"B17":"B05"));
    }

    static void Gait()
    {
        var seen=new System.Collections.Generic.HashSet<float>();
        for(int direction=0;direction<8;direction++)
        {
            var stride=new A2Stride();
            var mesh=new Mesh();
            var rig=new A2Figure(mesh);
            float min=float.MaxValue,max=float.MinValue;
            bool left=false,right=false;
            float stance=0;
            int plants=0;
            float step=460f/60;
            var face=(A2Facing)direction;
            for(int i=0;i<420;i++)
            {
                float distance=Math.Max(0,Math.Min(180,i-90))*step;
                float x=1700+distance*(float)Math.Cos(direction*Math.PI/4);
                float y=1500+distance*(float)Math.Sin(direction*Math.PI/4)/1.9f;
                var pose=stride.Sample(x,y,1,face,1f/60,i/60f);
                rig.Draw(pose);
                Check(pose.Far.Lift==0 || pose.Near.Lift==0,"both boots airborne");
                if(i==0)Check(seen.Add(A2Atlas.Skins[direction].Coat.U+10*A2Atlas.Skins[direction].Coat.V),"reused art");
                if(i>110 && i<=270)
                {
                    if(pose.Near.Lift>20)left=true;
                    if(pose.Far.Lift>20)right=true;
                    if(pose.Near.Lift==0)
                    {
                        if(stance>0)
                        {
                            Check(Math.Abs(distance+pose.Near.Advance-stance)<.01f,"stance drift");
                            plants++;
                        }
                        stance=distance+pose.Near.Advance;
                    }
                    else stance=0;
                }
                if(i>290)
                {
                    Check(pose.Walk==0 && pose.Near.Lift==0 && pose.Far.Lift==0,"boots at rest");
                    min=Math.Min(min,pose.Breath);max=Math.Max(max,pose.Breath);
                }
                foreach(var uv in mesh.tex)Check(uv.x>0 && uv.x<1 && uv.y>0 && uv.y<1,"atlas UV");
                foreach(var v in mesh.vv)Check(float.IsFinite(v.x+v.y) && v.z>0,"invalid vertex");
            }
            Check(left && right && plants>50 && max-min>1.8f,"gait "+face);
        }
        Console.WriteLine("OK · 3360 poses, 8 distinct skins, stance contact, alternating boots and idle");
    }
    static void Render(bool interior)
    {
        GameObject.list.Clear();
        var room=new B17Location();
        Check(!A2View.Valid(null) && !A2View.Valid(new Texture2D{width=1,height=1}),"missing atlas");
        using var view=new A2View(room,interior,room.transform,
            new Texture2D{width=A2Atlas.Width,height=A2Atlas.Height});
        var draws=GameObject.list.Where(g=>g.renderer!=null).ToArray();
        Check(draws.Length==(interior?10:1),"batches "+draws.Length);
        if (!interior) Check(draws[0].renderer.sortingOrder==45,"street layer");
        for(int i=0;i<1200;i++)
        {
            float t=i/60f;
            float x=i<300 ? 900+1690*(i/300f) : 2590;
            view.Draw(x,1499,1,(A2Facing)((i/30)%8),1f/60,t,i>=360 && i<960 ? t-6 : -1,
                i>1000?1:0,i>1000,true);
            var actor=draws.Single(g=>g.renderer.sortingOrder==(interior ? 170 : 45));
            Check(actor.renderer.enabled==(!interior || i<360 || (i>=960 && i<=1000)),"double rig");
            if(interior)Check(draws.Single(g=>g.renderer.sortingOrder==171).filter.sharedMesh.ids.Length==30,"table");
            foreach(var go in draws)
            {
                if (!go.renderer.enabled) continue;
                var mesh=go.filter.sharedMesh;
                Check(mesh.ids.Length>0,"empty draw");
                for(int j=0;j<mesh.ids.Length;j++)
                {
                    int triangle=j-j%3;
                    if (mesh.ids[triangle]==mesh.ids[triangle+1] && mesh.ids[triangle]==mesh.ids[triangle+2]) continue;
                    int id=mesh.ids[j];
                    var p=mesh.vv[id];
                    if (!float.IsFinite(p.x+p.y+p.z) || p.z<=0) throw new Exception($"position {i} {go.name} {id} {p.z}");
                    if (go.renderer.sortingOrder==0) continue;
                    var uv=mesh.tex[id];
                    Check(float.IsFinite(uv.x+uv.y) && uv.x>=0 && uv.x<=1 && uv.y>=0 && uv.y<=1,"UV");
                }
            }
        }
        Console.WriteLine("OK · "+draws.Length+" batches, 1200 frames "+(interior?"B17":"B05 player"));
    }
    static void Presentation()
    {
        var a=WalkLighting.Hall;
        var b=WalkLighting.Street;
        Check(a.HeightAt(1499)==483 && a.HeightAt(1618)==565 && a.HeightAt(1466)==445,"B17 marks");
        Check(b.HeightAt(1660)==383 && b.HeightAt(1497)==321,"door marks");
        foreach(var floor in new[]{a,b})
        {
            for(int y=1380;y<=2050;y++)
                Check(floor.HeightAt(y)>=floor.HeightAt(y-1),"scale discontinuity");
            Check(floor.OtherOrder(1617,1619,floor.PlayerOrder-1)==floor.PlayerOrder-1,"depth jitter");
            Check(floor.OtherOrder(1617,1619,floor.PlayerOrder+1)==floor.PlayerOrder+1,"depth jitter");
            Check(floor.OtherOrder(1600,1640,0)>floor.PlayerOrder,"other in front");
            Check(floor.OtherOrder(1720,1640,0)<floor.PlayerOrder,"player in front");
        }
        Check(a.Evaluate(790,1450,0,true).Strength>a.Evaluate(3550,1500,0,true).Strength,"fire falloff");
        Check(b.Evaluate(1820,1610,0,true).Strength>b.Evaluate(3490,1910,0,true).Strength,"street falloff");
        Check(a.Evaluate(900,1500,0,false).Strength==0,"lighting off");
        Check(a.Evaluate(900,1500,0,true).CastX!=a.Evaluate(900,1500,1,true).CastX,"fire pulse");
        var atlas=new Texture2D{width=A2Atlas.Width,height=A2Atlas.TavernHeight};
        var shader=new Shader();
        Check(A2View.Valid(atlas,true) && !A2View.Valid(atlas),"mixed atlas");
        GameObject.list.Clear();
        var parent=new GameObject("Third floor").transform;
        using(var free=new A2View(parent,atlas,new Kings.Factory.Actors.ActorProfile(
            new[]{new Kings.Factory.Actors.ActorProfile.Mark(900,240),new Kings.Factory.Actors.ActorProfile.Mark(1500,420)},
            Array.Empty<Kings.Factory.Actors.ActorProfile.Lamp>(),27,1,0,1,.4f,.3f,.2f),shader))
        {
            free.Draw(1000,1200,1,A2Facing.S,.016f,1,-1,0,false,true);
            Check(MaterialMock.Foot.z==330 && GameObject.list.Any(g=>g.renderer?.sortingOrder==27),"custom prefab");
        }
        foreach(bool hall in new[]{false,true})
        {
            GameObject.list.Clear();
            var room=new B17Location();
            var profile=hall?a:b;
            var service=Clip("Vassoio",512,352);
            using var view=new A2View(room,hall,room.transform,atlas,profile,shader,service,new Texture2D{width=512,height=352});
            var objects=GameObject.list.Where(g=>g.renderer!=null).ToArray();
            var actor=objects.Single(g=>g.name=="A2 · otto viste");
            var floor=objects.Single(g=>g.name=="A2 · ombra");
            var server=objects.SingleOrDefault(g=>g.name.StartsWith("Cameriera ·"));
            Check(objects.Length==(hall ? 12 : 2),"revised renderer count");
            var skins=new System.Collections.Generic.HashSet<float>();
            for(int j=0;j<1200;j++)
            {
                float t=j/60f;
                bool letter=hall && j>=500 && j<850;
                bool seat=hall && j>=900 && j<1020;
                bool talk=hall && (j==499 || j==850);
                bool special=letter || seat || talk;
                float y=seat?1466:special?1499:hall?(j%160<80?1550:1700):1800;
                float x=seat?899:special?2590:1750;
                var dir=(A2Facing)(j/18%8);
                view.Draw(x,y,1,dir,1f/60,t,letter?(j-500)/60f:-1,seat?(j-900)/120f:0,seat,true,talk);
                Check(actor.renderer.enabled!=special && floor.renderer.enabled,"single actor and shadow");
                Check(floor.renderer.sharedMaterial.mainTexture==(special?room.atlas:atlas),"caster source");
                Check(floor.renderer.sortingOrder<actor.renderer.sortingOrder,"shadow order");
                if(!special)
                {
                    var tex=actor.filter.sharedMesh.tex[56];
                    skins.Add(tex.x+tex.y*10);
                    Check(Math.Abs(MaterialMock.Foot.z-profile.HeightAt(y))<.001f,"renderer height");
                    Check(MaterialMock.Foot.x==x && MaterialMock.Foot.y==y,"light position");
                }
                if(hall)
                {
                    Check(server.renderer.enabled && server.renderer.sortingOrder<171,"foreground lost");
                    Check((server.renderer.sortingOrder>169)==(y<1600),"waitress depth");
                    Check(server.filter.sharedMesh.vv.Length==28,"waitress geometry");
                }
                foreach(var obj in objects)
                {
                    if(!obj.renderer.enabled) continue;
                    var m=obj.filter.sharedMesh;
                    for(int i=0;i<m.ids.Length;i++)
                    {
                        int start=i-i%3;
                        // Hidden tracks in native batches are degenerate triangles.
                        if (m.ids[start]==m.ids[start+1] && m.ids[start+1]==m.ids[start+2])continue;
                        int id=m.ids[i];
                        var v=m.vv[id];
                        if(!(v.z>0 && float.IsFinite(v.x+v.y+v.z)))
                            throw new Exception($"caster vertex {obj.name} frame {j} id {id}");
                        if(obj.renderer.sortingOrder==0)continue;
                        var uv=m.tex[id];
                        Check(uv.x>=0 && uv.x<=1 && uv.y>=0 && uv.y<=1,"caster UV");
                    }
                }
            }
            Check(skins.Count==8,"eight revised poses");
            Console.WriteLine("OK · "+objects.Length+" renderers, 1200 revised frames "+(hall?"B17":"B05 player"));
        }
    }

    static LifeClip Clip(string name,int w,int h)=>
        new LifeClip(File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory,name+".bytes")),w,h);
    static void Life()
    {
        var life=Clip("Vita",2048,928);var tray=Clip("Vassoio",512,352);
        Check(life.Parts.Length==70 && tray.Parts.Length==7,"cast counts");
        foreach(var c in new[]{life,tray})
        for(int i=0;i<c.Parts.Length;i++)
        {
            var a=c.Parts[i];
            for(int j=0;j<=120*30;j++)
            {
                var key=c.At(i,j/120f);
                Check(float.IsFinite(key.X+key.Y+key.R) && key.Alpha>=0 && key.Alpha<=1 &&
                      Math.Abs(key.Sx)>.004f && key.Sy>.004f,"invalid joint");
            }
            if(a.Group==1)Check(a.Once && (c.At(i,30).X>3840 || c.At(i,30).Alpha==0),"reader remains");
            if(a.Once || a.Frames==0)continue;
            var first=c.At(i,0);var last=c.At(i,(float)a.Frames/a.Hz-.00001f);
            if(first.Alpha>.001f || last.Alpha>.001f)
                Check(Math.Abs(first.X-last.X)<.2f && Math.Abs(first.Y-last.Y)<.2f,"loop pop");
        }
        var invalid=File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory,"Vita.bytes"));
        invalid[0]=0;
        try{new LifeClip(invalid,2048,928);throw new Exception("bad header accepted");}catch(InvalidDataException){}
        foreach(SourceKind k in Enum.GetValues<SourceKind>())
        {
            float lo=2,hi=0;
            for(int j=0;j<6000;j++)
            {
                float v=LightRhythm.Value(k,1095,j/120f);
                lo=Math.Min(lo,v);hi=Math.Max(hi,v);
            }
            Check(lo>.55f && hi<1.46f && (k!=SourceKind.Window || hi-lo<.04f),"light range");
            Console.WriteLine($"OK · {k} {lo:0.000} to {hi:0.000}");
        }
        Console.WriteLine("OK · street 70 + tray 7, 30 seconds at 120 Hz, exit and clip continuity");
    }
    static void Shoulders()
    {
        foreach(var face in new[]{A2Facing.N,A2Facing.S})
        {
            var mesh=new Mesh();
            var figure=new A2Figure(mesh,true);
            var stride=new A2Stride();
            for(int i=0;i<241;i++)
            {
                float dy=(face==A2Facing.N?-1:1)*Math.Min(i,192)*460/(120*1.9f);
                var p=stride.Sample(1920,1650+dy,1,face,1/120f,i/120f);
                figure.Draw(p);
                // Sleeve strip midpoints in camera pixels. Leave space on the satchel side.
                float End(int n)=>(mesh.vv[n].x+mesh.vv[n+1].x)*.5f*B17Stage.Focal/mesh.vv[n].z;
                float sign=face==A2Facing.N ? 1 : -1;
                float bag=-sign*End(54),other=sign*End(84);
                Check(bag>43 && bag<86 && other>12 && other<67,"arm clearance "+face+" "+bag+" "+other);
            }
        }
        Console.WriteLine("OK · sleeve clearance for entry, walk and stop in both depth views");
    }
    static void Main()
    {
        foreach(int fps in new[]{24,30,60,120,165}) Scenario(fps);
        Directions(false);Directions(true);Gait();Render(false);Render(true);
        foreach(int fps in new[]{24,30,60,120,165}) Scenario(fps,true);
        Directions(false,true);Directions(true,true);
        Presentation();Life();Shoulders();
    }
}
