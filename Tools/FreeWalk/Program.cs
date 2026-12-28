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
    static void Scenario(int fps,bool revised=false,bool spatial=false)
    {
        float dt=1f/fps;
        var trial=new WalkTrial(revised,spatial);
        Check(trial.X<0 && !trial.Interact(),"spawn");
        for (int i=0;i<fps*(spatial?9:7);i++) trial.Tick(dt);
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
        for(int i=0;i<fps*(spatial?2.45f:2);i++) trial.Tick(dt);
        if(revised)
        {
            Check(trial.Indoors && trial.Entering && trial.Face==A2Facing.N && trial.WalkingTo && trial.Y<1794,"walking in");
            float y=trial.Y;
            trial.Paused=true;trial.Tick(2);Check(trial.Y==y,"arrival pause");trial.Back();
            for(int i=0;i<fps*(spatial?3:2);i++)trial.Tick(dt);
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
        trial.Tick(trial.Stairs+.1f);
        Check(trial.Face==A2Facing.S && trial.Nearby.Id==ActionId.Door && trial.Received,"door restore");
        if(revised) for(int cycle=0;cycle<4;cycle++)
        {
            int previous=trial.Revision;
            Check(trial.Interact(ActionId.Door),"re-enter");
            for(int i=0;i<fps*(spatial?6:4);i++)trial.Tick(dt);
            Check(trial.Indoors && trial.Profile==WalkLighting.For(true,spatial) && !trial.WalkingTo,"switch to room");
            Walk(trial,ActionId.Street,dt);
            for(int i=0;i<fps*3;i++)trial.Tick(dt);
            Check(!trial.Indoors && trial.Profile==WalkLighting.For(false,spatial) && trial.Received &&
                  trial.Revision==previous+2 && trial.Nearby.Id==ActionId.Door &&
                  trial.Face==A2Facing.S && trial.Fade==0,"repeat visit "+cycle);
        }
        trial.Reset();
        Check(!trial.Received && trial.Entering,"reset");
        for(int i=0;i<fps*(spatial?24:18);i++) trial.Tick(dt,1,-1);
        Check(trial.X==trial.Map.Max && trial.Map.ClampY(trial.X,-1)==trial.Y,"top right bound");
        for(int i=0;i<fps*(spatial?22:16);i++) trial.Tick(dt,-1,1);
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

    static void Gait(bool revised=false)
    {
        var seen=new System.Collections.Generic.HashSet<float>();
        for(int direction=0;direction<8;direction++)
        {
            var stride=new A2Stride(revised);
            var mesh=new Mesh();
            var rig=new A2Figure(mesh,revised);
            float min=float.MaxValue,max=float.MinValue;
            bool left=false,right=false;
            float stance=0;
            int plants=0;
            float step=(revised ? 505f:460f)/60;
            var face=(A2Facing)direction;
            for(int i=0;i<420;i++)
            {
                float distance=Math.Max(0,Math.Min(180,i-90))*step;
                float x=1700+distance*(float)Math.Cos(direction*Math.PI/4);
                float y=1500+distance*(float)Math.Sin(direction*Math.PI/4)/1.9f;
                var pose=stride.Sample(x,y,1,face,1f/60,i/60f);
                rig.Draw(pose);
                Check(pose.Far.Lift==0 || pose.Near.Lift==0,"both boots airborne");
                if(i==0)Check(seen.Add((revised?A2Atlas.Tavern:A2Atlas.Skins)[direction].Coat.U+10*(revised?A2Atlas.Tavern:A2Atlas.Skins)[direction].Coat.V),"reused art");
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
        var street03=WalkLighting.For(false,true);
        var hall03=WalkLighting.For(true,true);
        Check(street03.HeightAt(1660)==276 && hall03.HeightAt(1499)==274,"03 door and counter");
        Check(hall03.HeightAt(1794)/street03.HeightAt(1497)<1.09f,"03 entry motion calibration");
        Check(WalkLighting.PlayerScale03(false)==1f && WalkLighting.PlayerScale03(true)==1.35f,
              "03 display scale outdoors / indoors");
        foreach(var floor03 in new[]{street03,hall03})
            for(int y=1400;y<=2040;y++)
                Check(floor03.HeightAt(y)>=268 && floor03.HeightAt(y)<=290 &&
                      floor03.HeightAt(y)>=floor03.HeightAt(y-1),"03 depth and scale");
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
            var stride=new A2Stride(true);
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
    static void DirectionTest(int hz)
    {
        float dt=1f/hz;
        var life=Clip("Vita",2048,928);
        foreach(int spot in new[]{0,1,2})
        {
            bool hall=spot!=0;
            var scene=new Performance(hall);
            int k=spot==2?2:0;
            float x=spot==0?1083:spot==1?1445:2040,y=hall?1475:1780;
            int first=-1,second=-1,faces=0;
            for(int j=0;j<hz*9;j++)
            {
                float t=j*dt;
                scene.Step(dt,t,x,y,A2Facing.N,true,true);
                var a=scene.Guests[k];var b=scene.Guests[k+1];
                if(a.Face>0 && first<0)first=j;
                if(b.Face>0 && second<0)second=j;
                if(a.Face==1 && b.Face==1)faces++;
                if(t>4)Check(a.Weight==0 && b.Weight==0,"repeat or lingering attention");
                if(!hall && a.Face==1)
                {
                    Check(life.Street(2,t,scene).Alpha==0,"double head outside");
                    Check(Math.Abs(life.Street(4,t,scene).R-life.At(4,4.1f).R)<.001f || a.Weight<1,"mug still lifted");
                }
                if(hall)Check(scene.Guests[2-k].Weight==0,"other table reacting");
            }
            Check(first>0&&second>0&&Math.Abs(first-second)>.08*hz&&faces>.4*hz,"no staggered gaze");
            scene.Step(dt,9,x+920,y,A2Facing.E,false,true);
            for(int j=0;j<hz;j++)scene.Step(dt,9+j*dt,x,y,A2Facing.N,true,true);
            Check(scene.Guests[k].Weight>.8f,"return ignored");
            foreach(int side in new[]{-1,1})
            {
                var across=new Performance(hall);
                for(int j=0;j<hz;j++)across.Step(dt,j*dt,x+side*243,y,A2Facing.N,true,true);
                Check(across.Guests[k].Outward==(side<0) && across.Guests[k+1].Outward==(side>0),"guest faces wrong side");
                for(int j=0;j<hz/2;j++)across.Step(dt,1+j*dt,x-side*243,y,A2Facing.N,true,true);
                Check(across.Guests[k].Outward==(side>0) && across.Guests[k+1].Outward==(side<0),"lost crossing");
            }
            float before=scene.Guests[k].Seconds;
            scene.Step(0,20,0,0,A2Facing.W,false,false);
            Check(scene.Guests[k].Seconds==before,"pause advances guest");
        }
        var aisle=new Performance(true);
        for(int j=0;j<hz;j++)
            aisle.Step(dt,j*dt,1748+7*(j%2),1430,A2Facing.N,true,true);
        Check((aisle.Guests[0].Face>0) != (aisle.Guests[2].Face>0),"overlap in the aisle");
        foreach(var face in Enum.GetValues<A2Facing>())
        foreach(var action in new[]{Performance.Action.Look,Performance.Action.Ledger,Performance.Action.Pipe})
        {
            var scene=new Performance(false);
            scene.Step(dt,0,1780,1730,face,true,true);scene.Preview(action);
            bool shown=false;
            for(int j=0;j<hz*2.5f;j++)
            {
                scene.Step(dt,j*dt,1780,1730,face,true,true);
                var g=scene.Idle;
                if(action==Performance.Action.Look)shown|=Math.Abs(g.Scan)>.8f;
                else shown|=g.Visible==1 && g.Lift==1 && (action!=Performance.Action.Pipe || g.Puff>.8f);
                if(g.Reach>0)Check(g.Facing==A2Facing.E || g.Facing==A2Facing.W,"gesture without grip");
            }
            Check(shown,"missing idle");
            for(int j=0;j<hz*.22f;j++)scene.Step(dt,3+j*dt,1790+j,1730,face,false,true);
            Check(scene.Current==Performance.Action.Rest && scene.Idle.Facing==face && scene.Idle.Reach==0 &&
                scene.Idle.Visible==0 && scene.Idle.Puff==0,"stuck prop");
        }
        Console.WriteLine($"OK · {hz} Hz, 3 tables, breaks, return, 3 gestures in 8 views and interruption");
    }
    static void Mix()
    {
        var clip=Clip("Vassoio",512,352);
        foreach(bool hall in new[]{false,true})
        {
            GameObject.list.Clear();
            var scene=new Performance(hall);
            var room=new B17Location();
            using var view=new A2View(room,hall,room.transform,new Texture2D{width=1536,height=768},
                hall?WalkLighting.Hall:WalkLighting.Street,new Shader(),clip,new Texture2D{width=512,height=352},scene);
            var gaze=GameObject.list.Single(g=>g.name=="Sguardi ai tavoli");
            var player=GameObject.list.Single(g=>g.name=="A2 · otto viste");
            int head=0,paper=0,pipe=0;
            float x=hall?1470:1080,y=hall?1495:1775;
            for(int j=0;j<1800;j++)
            {
                float t=j/60f;
                if(j==450 && hall)x=1995;
                scene.Step(1f/60,t,x,y,A2Facing.N,true,true);
                view.Draw(x,y,1,A2Facing.N,1f/60,t,-1,0,false,(j%300)>50);
                if(gaze.renderer.enabled)
                {
                    head++;
                    Check(gaze.renderer.sortingOrder<player.renderer.sortingOrder,"gaze covers merchant");
                }
                var m=player.filter.sharedMesh;
                if((m.tint[86].rgba>>24)==255)
                {
                    if(scene.Idle.Smoking)pipe++;else paper++;
                    Check(Math.Abs(m.tex[86].x-(scene.Idle.Smoking?1066f:966f)/1536f)<.00001f,"prop UV");
                }
                foreach(var v in m.vv)Check(v.z>0 && float.IsFinite(v.x+v.y),"invalid gesture mesh");
            }
            Check(head>60&&paper>60&&pipe>60,"incomplete performance");
        }
        foreach(var outdoor in new[]{false,true})
        {
            var sources=outdoor?new[]{1554,2085,456,85,1095}:new[]{851,1296,2524,3077,2420,1462,2047,770};
            int active=0,selection=0;
            for(int i=0;i<120*90;i++)
            {
                int n=0;
                for(int s=0;s<sources.Length;s++)
                    if(Math.Abs(LightRhythm.Draft(outdoor,sources[s],i/120f))>.2f){n++;selection|=1<<s;}
                Check(n<=1,"synchronised light pulse");active+=n;
            }
            Check(active>300 && (selection&(selection-1))!=0,"no local light changes");
        }
        Console.WriteLine("OK · 30 s each with mixed layers, gaze, UV, occlusion order and 90 s isolated light events");
    }
    sealed class Skin : ISceneActor
    {
        public Vector2 Grip => new Vector2(2530,1177);
        public int Frames;
        public void Project(ActorShadow shadow,ActorProfile.Sample light)
        {
            Frames++;
            shadow.Contact(2590,1499,50,12,.5f,6);
        }
    }

    static void TripoBridge()
    {
        GameObject.list.Clear();
        var room=new B17Location();
        var scene=new Performance(true);
        var skin=new Skin();
        var motion=new B17Motion(room.animationData,room.atlas,null,false);
        using var view=new A2View(room,true,room.transform,new Texture2D{width=1536,height=768},
            WalkLighting.Hall,new Shader(),Clip("Vassoio",512,352),new Texture2D{width=512,height=352},scene);
        var painted=GameObject.list.Single(go=>go.name=="A2 · otto viste");
        var mesh=painted.filter.sharedMesh;
        int cards=0;
        scene.Step(1f/60,0,2590,1499,A2Facing.NE,true,true);
        scene.Preview(Performance.Action.Pipe);
        for(int i=0;i<360;i++)
        {
            float t=i/60f;
            scene.Step(1f/60,t,2590,1499,A2Facing.NE,true,true);
            view.Draw(2590,1499,1,A2Facing.NE,1f/60,t,-1,0,false,true,false,skin);
            Check(painted.renderer.enabled==(scene.Idle.Visible>0),"duplicate painted skin");
            if(painted.renderer.enabled)
            {
                Check(mesh.ids.Length==12 && mesh.ids.All(v=>v>=86 && v<=93),"painted body submitted");
                cards++;
            }
        }
        Check(cards>60 && skin.Frames==360,"3D actor or pipe missing");
        view.Draw(2590,1499,1,A2Facing.NE,0,6,-1,0,false,true);
        Check(painted.renderer.enabled && mesh.ids.Length>12 && mesh.ids.Any(v=>v<86),"F2 restore");
        var hand=view.Receiver(WalkTrial.ExchangeAt);
        Check(Math.Abs(hand.x-2738)<2 && Math.Abs(hand.y-1142)<2,"B17 palm at transfer");
        for(int i=0;i<=300;i++)
        {
            float t=i/30f;
            view.Draw(2590,1499,1,A2Facing.NE,1f/30,t,t,0,false,true,false,skin);
            Check(!painted.renderer.enabled,"old costume at counter");
            if(i!=159)continue;
            var scroll=motion.At(63,t);
            var expected=motion.Regions[scroll.tile];
            bool visible=false;
            foreach(var go in GameObject.list)
            {
                if(go.renderer==null || !go.renderer.enabled)continue;
                var m=go.filter.sharedMesh;
                if(m.tex==null || m.vv==null)continue;
                foreach(int v in m.ids)
                {
                    if(m.vv[v].z<=0)continue;
                    float x=1920+B17Stage.Focal*m.vv[v].x/m.vv[v].z;
                    if(Math.Abs(m.tex[v].x-expected.xMin)<1e-6f &&
                       Math.Abs(m.tex[v].y-expected.yMax)<1e-6f && Math.Abs(x-scroll.origin.x)<.1f)
                        visible=true;
                }
            }
            Check(visible,"B17 scroll hidden with 3D actor");
        }
        view.Draw(899,1466,1,A2Facing.E,1f/60,11,-1,1,true,true,false,skin);
        Check(!painted.renderer.enabled && skin.Frames==662,"seat fallback");
        var outside=new Performance(false,0,true);
        using var outer=new A2View(room,false,room.transform,new Texture2D{width=1536,height=768},
            WalkLighting.Street,new Shader(),null,null,outside);
        var overlay=GameObject.list.Last(go=>go.name=="A2 · otto viste");
        var sprite=overlay.filter.sharedMesh;
        void Render(bool compare)
        {
            outer.Draw(1650,1714,1,A2Facing.W,0,9,-1,0,false,true,false,compare?null:skin);
        }
        outside.Step(.02f,0,1650,1714,A2Facing.W,true,true);
        outside.Preview(Performance.Action.Pipe);
        for(int i=1;i<=450;i++)outside.Step(.02f,i*.02f,1650,1714,A2Facing.W,true,true);
        // Mercante 03 holds one separate painted pipe. Only pipe and mist
        // should be submitted over the 3D model, including after toggling F2.
        bool PipeAndMistOnly() => overlay.renderer.enabled &&
            sprite.ids.SequenceEqual(new[]{86,87,89,86,89,88,90,91,93,90,93,92}) &&
            sprite.tint[86].rgba>>24>0 && sprite.tint[90].rgba>>24>0;
        Render(false);
        Check(PipeAndMistOnly(),"03 needs one pipe and mist");
        Render(true);
        Check(sprite.ids.Length>12 && sprite.ids.Any(v=>v<86) && sprite.tint[86].rgba>>24>0,"F2 needs painted body and pipe");
        Render(false);
        Check(PipeAndMistOnly(),"F2 must restore one pipe and mist on 03");
        Console.WriteLine("OK · Tripo bridge, F2, B17 hand, visible scroll, seat and single pipe");
    }

    static void PairedIdles(int hz)
    {
        float dt=1f/hz,clock=0;
        var trial=new WalkTrial(true,true);
        var pose=new TripoMotion();
        var scene=new Performance(false,0,true);
        void Step(float x=0,float y=0)
        {
            float delta=trial.Paused?0:dt;
            trial.Tick(delta,x,y);
            clock+=delta;
            scene.Step(delta,clock,trial.X,trial.Y,trial.Face,trial.Mode==Phase.Free &&
                        !trial.WalkingTo && !trial.Entering,true);
            pose.Step(trial,scene.RigIdle,delta);
        }
        for(int i=0;i<10*hz && trial.WalkingTo;i++)Step();
        Check(!trial.WalkingTo && trial.Nearby.Id==ActionId.Door,"intro before idle");
        int puffs=0;
        bool smoking=false;
        for(int i=0;i<hz*25;i++)
        {
            Step();
            var g=scene.RigIdle;
            Check(g.Authored && g.Reach==0 && g.Scan==0 && g.Dip==0 && g.Facing==trial.Face,
                  "procedural pose over recorded idle");
            if(i==hz*4)Check(Math.Abs(pose.RelaxTime-4)<2*dt && pose.WaitWeight==0,"relax phase");
            if(i==hz*15)
            {
                Check(Math.Abs(pose.WaitTime-7)<2*dt && pose.WaitWeight==1,"wait phase");
                float freeze=pose.WaitTime;
                trial.Paused=true;
                for(int j=0;j<hz;j++)Step(1,1);
                Check(freeze==pose.WaitTime,"wait moved in pause");
                trial.Paused=false;
            }
            if(g.Puff>0 && !smoking)puffs++;
            smoking=g.Puff>0;
        }
        Check(puffs==2 && !scene.RigIdle.Smoking && pose.WaitWeight==0,"idle seam or smoke");
        scene.Preview(Performance.Action.Pipe);
        for(int i=0;i<9*hz;i++)Step();
        Check(pose.WaitWeight==1 && scene.RigIdle.Puff>.8f,"manual pipe");
        Step(1);
        Check(!scene.RigIdle.Authored && scene.RigIdle.Visible==0 && pose.Weight>0,"interrupt pipe");
        for(int i=0;i<hz/3;i++)Step(1);
        Check(pose.Weight==1 && pose.WaitWeight==0,"idle left in gait");
        for(int i=0;i<hz;i++)Step();
        scene.Preview(Performance.Action.Ledger);
        for(int i=0;i<2*hz;i++)Step();
        Check(!scene.RigIdle.Authored && !scene.RigIdle.Smoking && scene.RigIdle.Visible>.9f,"document");
        scene.Preview(Performance.Action.Look);
        for(int i=0;i<hz;i++)Step();
        Check(scene.RigIdle.Authored && !scene.RigIdle.Smoking && pose.RelaxTime>0,"manual relax");
        Console.WriteLine($"OK · {hz} Hz, 8 s relax + 16 s wait, two puffs, pause, document, release");
    }

    static void TripoPath(int hz)
    {
        var trial=new WalkTrial(true,true);
        var pose=new TripoMotion();
        float dt=1f/hz;
        void Frame(float dx=0,float dy=0)
        {
            trial.Tick(dt,dx,dy);
            pose.Step(trial,new Performance.Gesture{Facing=trial.Face},dt);
            Check(pose.Cycle>=0 && pose.Cycle<1 && pose.Weight>=0 && pose.Weight<=1 &&
                  pose.Yaw>=0 && pose.Yaw<360,"invalid blend");
        }
        void Cadence(float dx,float dy)
        {
            float initial=pose.Cycle;
            for(int i=0;i<hz;i++)Frame(dx,dy);
            float bpm=(pose.Cycle-initial+1)%1*240;
            Check(Math.Abs(bpm-186f)<.05f,$"cadence {bpm} at {hz} Hz, input {dx}/{dy}");
        }
        Check(Math.Abs(trial.Stairs-240f/186)<.00001f,"stairs versus clip");
        for(int i=0;i<hz*9;i++)Frame();
        Check(pose.Weight==0 && pose.Yaw==0,"door orientation");
        float before=pose.Cycle;
        Cadence(1,0);
        float cycles=(pose.Cycle-before+1)%1;
        Check(Math.Abs(cycles-186f/240)<.003f && Math.Abs(pose.Yaw-90)<.05f,
              "stride distance");
        for(int j=0;j<hz/3;j++)Frame(1,.34f);
        Check(pose.Yaw>105 && pose.Yaw<112,"heading snapped to atlas");
        for(int j=0;j<hz/3;j++)Frame();
        Check(pose.Weight==0,"no stop");
        Cadence(0,1);Cadence(-1,1);
        trial.Reset();
        for(int i=0;i<hz*9;i++)Frame();
        Check(trial.Interact(ActionId.Door),"missing door");
        for(int i=0;i<hz*3 && !trial.Indoors;i++)Frame();
        Check(trial.Indoors && pose.Weight==1 && pose.Yaw==0,"no walking pose at B17 spawn");
        for(int i=0;i<hz*4;i++)Frame();
        Check(!trial.WalkingTo && pose.Weight==0,"arrival in hall");
        Cadence(0,1);Cadence(-1,0);Cadence(1,-1);
        Walk(trial,ActionId.Street,dt);
        for(int i=0;i<hz*3;i++)Frame();
        Check(!trial.Indoors && pose.Weight==0 && pose.Yaw==180,"no B05 return");
        Console.WriteLine($"OK · Tripo {hz} Hz, distance, continuous yaw, arrival, reset and return");
    }
    static void Main()
    {
        foreach(int fps in new[]{24,30,60,120,165}) Scenario(fps);
        Directions(false);Directions(true);Gait();Render(false);Render(true);
        foreach(int fps in new[]{24,30,60,120,165}) Scenario(fps,true);
        Directions(false,true);Directions(true,true);
        Presentation();Life();Shoulders();Gait(true);
        foreach(int hz in new[]{24,30,60,120,165})DirectionTest(hz);
        Mix();
        TripoBridge();
        foreach(int hz in new[]{24,30,60,120,165}){Scenario(hz,true,true);TripoPath(hz);PairedIdles(hz);}
    }
}
