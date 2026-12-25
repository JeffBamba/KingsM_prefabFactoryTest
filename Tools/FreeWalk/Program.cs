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
        Check(trial.Nearby.Id==ActionId.Door && trial.X==1750 && !trial.WalkingTo,"intro");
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
        Check(trial.Nearby.Id==ActionId.Door && trial.Received,"door restore");
        trial.Reset();
        Check(!trial.Received && trial.Entering,"reset");
        for(int i=0;i<fps*18;i++) trial.Tick(dt,1,-1);
        Check(trial.X==trial.Map.Max && trial.Map.ClampY(trial.X,-1)==trial.Y,"top right bound");
        for(int i=0;i<fps*16;i++) trial.Tick(dt,-1,1);
        Check(trial.X==trial.Map.Min && trial.Map.ClampY(trial.X,3000)==trial.Y,"bottom left bound");
        Console.WriteLine("OK "+fps+" Hz · B05 → B17 → B05, eight stops, keyboard, click, pause, bounds");
    }
    static void Gait()
    {
        var stride=new A2Stride();
        B17Walk prev=default;float minHip=float.MaxValue,maxHip=float.MinValue;
        for(int i=0;i<900;i++)
        {
            int n=Math.Min(i,340);
            float x=550+Math.Min(n,170)*7-Math.Max(0,n-170)*7;
            var pose=stride.Sample(x,1550,1,i<171?1:-1,1f/60,i/60f);
            if(i>0)
                Check((prev.Near.X==pose.Near.X && prev.Near.Floor==pose.Near.Floor) ||
                      (prev.Far.X==pose.Far.X && prev.Far.Floor==pose.Far.Floor),"no planted boot "+i);
            if(i>480)
                {
                    Check(pose.Far.Lift==0 && pose.Near.Lift==0,"boots at rest");
                    minHip=Math.Min(minHip,pose.HipY);maxHip=Math.Max(maxHip,pose.HipY);
                }
            prev=pose;
        }
        Check(maxHip-minHip>4 && maxHip-minHip<5,"breathing at rest");
        Console.WriteLine("OK · 900 rig samples, planted feet, turn and idle");
    }
    static void Render(bool interior)
    {
        GameObject.list.Clear();
        var room=new B17Location();
        using var view=new A2View(room,interior,room.transform);
        var draws=GameObject.list.Where(g=>g.renderer!=null).ToArray();
        Check(draws.Length==(interior?8:1),"batches "+draws.Length);
        if (!interior) Check(draws[0].renderer.sortingOrder==45,"street layer");
        for(int i=0;i<1200;i++)
        {
            float t=i/60f;
            float x=i<300 ? 900+1690*(i/300f) : 2590;
            view.Draw(x,1499,1,1,1f/60,t,i>=360 && i<960 ? t-6 : -1,
                i>1000?1:0,i>1000,true);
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
        Gait();Render(false);Render(true);
    }
}
