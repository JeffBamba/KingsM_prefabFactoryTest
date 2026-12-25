using System;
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
    static void Scenario(int fps)
    {
        float dt=1f/fps;
        var trial=new WalkTrial();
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
        trial.Reset();
        Check(!trial.Received && trial.Entering,"reset");
        for(int i=0;i<fps*18;i++) trial.Tick(dt,1,-1);
        Check(trial.X==trial.Map.Max && trial.Map.ClampY(trial.X,-1)==trial.Y,"top right bound");
        for(int i=0;i<fps*16;i++) trial.Tick(dt,-1,1);
        Check(trial.X==trial.Map.Min && trial.Map.ClampY(trial.X,3000)==trial.Y,"bottom left bound");
        Console.WriteLine("OK "+fps+" Hz · B05 → B17 → B05, eight stops, keyboard, click, pause, bounds");
    }
    static void Directions(bool indoors)
    {
        const float dt=1f/60;
        for(int i=0;i<8;i++)
        {
            var f=(A2Facing)i;
            float dx=(float)Math.Round(Math.Cos(i*Math.PI/4)),dy=(float)Math.Round(Math.Sin(i*Math.PI/4));
            foreach(bool manual in new[]{true,false})
            {
                var sim=new WalkTrial();
                for(int j=0;j<420;j++)sim.Tick(dt);
                if (indoors)
                {
                    sim.Interact();
                    for(int j=0;j<180;j++)sim.Tick(dt);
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
    static void Main()
    {
        foreach(int fps in new[]{24,30,60,120,165}) Scenario(fps);
        Directions(false);Directions(true);Gait();Render(false);Render(true);
    }
}
