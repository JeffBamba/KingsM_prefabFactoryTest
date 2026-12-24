using System;
using System.IO;
using Kings.B05;

static void Require(bool ok,string detail)
{
    if (!ok) throw new Exception(detail);
}
static void Invalid(byte[] data)
{
    try { _=new B05Motion(data); }
    catch (IOException) { return; }
    catch (InvalidDataException) { return; }
    throw new Exception("Invalid stream accepted");
}
var src=File.ReadAllBytes("Assets/B05/Data/Movimenti.bytes");
var anim=new B05Motion(src);
Invalid(src[..^1]); Invalid(src[..8]); Invalid(new byte[src.Length+1]);
var bad=(byte[])src.Clone();bad[24]=0xff;Invalid(bad);
bad=(byte[])src.Clone();bad[4]=4;Invalid(bad);
bad=(byte[])src.Clone();BitConverter.GetBytes(float.NaN).CopyTo(bad,25);Invalid(bad);
for(int i=0;i<12;i++)
{
    for(int k=0;k<5;k++)
    {
        Require(anim.Sample(i,k,0)==anim.Sample(i,k,10),"loop");
        for(int frame=0;frame<600;frame++)
            Require(float.IsFinite(anim.Sample(i,k,frame/60d)),"sample");
    }
}
foreach (var fps in new[]{24,30,60,120,165})
{
    var clock=new B05Playback();
    int street=0,threshold=0;
    clock.Reached+=cue=>{ if(cue==B05Playback.Cue.Threshold) threshold++;else street++; };
    clock.Tick(1);
    Require(clock.Seconds==0 && clock.Ambient==1,"idle");
    clock.Enter();
    for(int i=0;i<fps;i++) {clock.Enter();clock.Tick(1d/fps);}
    var t=clock.Seconds; var idle=clock.Ambient;
    clock.Paused=true;clock.Tick(34);clock.Return();
    Require(clock.Seconds==t && clock.Ambient==idle && clock.InTransit,"hold/reverse");
    clock.Paused=false;clock.Tick(.1);Require(clock.Seconds<t,"reverse");
    clock.Tick(100);Require(street==1 && threshold==0,"interruption");
    for(int i=0;i<fps*4;i++) {clock.Enter();clock.Tick(1d/fps);}
    Require(threshold==1 && clock.Inside && !clock.InTransit,"single cue");
    clock.Return();clock.Tick(.83);clock.Enter();clock.Tick(.12);
    Require(clock.Seconds>2.08 && clock.Seconds<2.10,"reverse on stairs");
    clock.Return();clock.Tick(3);clock.Tick(3);
    Require(threshold==1 && street==2 && !clock.Inside,"return");
    clock.RestorePose(true);clock.Tick(20);clock.RestorePose(false);
    Require(threshold==1 && street==2 && !clock.InTransit,"silent restore");
}
var prev=new B05Walk(0);
for(int i=1;i<=2800;i++)
{
    var pose=new B05Walk(i/1000d);
    Require(pose.Opacity>=0 && pose.Opacity<=prev.Opacity && pose.Scale<=prev.Scale,"opacity / scale");
    Require(pose.LX==prev.LX && pose.LY==prev.LY || pose.RX==prev.RX && pose.RY==prev.RY,"sliding support");
    Require(Math.Abs(pose.X-prev.X)<.3 && Math.Abs(pose.Y-prev.Y)<.3,"jump");
    prev=pose;
}
Require(prev.Opacity==0 && prev.RY==1497,"landing");
// Walk-in, each clickable destination, retargeting and all hand-offs to the stairs.
foreach (int fps in new[]{24,30,60,120,165})
{
    var clock=new B05Playback();
    var cues=new System.Collections.Generic.List<B05Playback.Cue>();
    clock.Reached+=cue=>{
        Require(!clock.InTransit && clock.Target==cue,"early arrival");
        cues.Add(cue);
    };
    void Finish(B05Playback.Cue expected,int x)
    {
        int n=0;
        while (clock.InTransit && n++<fps*10) clock.Tick(1d/fps);
        var end=new B05Walk(clock);
        Require(cues.Count==1 && cues[0]==expected && !clock.InTransit,"only the last sign should activate");
        Require(end.X==x && (expected==B05Playback.Cue.Threshold || end.Y==(expected==B05Playback.Cue.Rear ? 1714 : expected==B05Playback.Cue.Paper ? 1698 : 1622)),"stop position");
        clock.Tick(.25);
        Require(cues.Count==1,"repeat arrival");
        cues.Clear();
    }

    clock.StartArrival();
    Require(clock.Arriving && new B05Walk(clock).X < -125,"must start outside the gate");
    Finish(B05Playback.Cue.Street,1728);
    var road=new B05Walk(clock);
    var step=new B05Walk(0);
    Require(road.LX==step.LX && road.RX==step.RX && road.Y==step.Y && road.X==step.X,"stair handoff");
    clock.GoToRear();
    for(int i=0;i<fps;i++) {clock.GoToRear();clock.Tick(1d/fps);}
    var last=clock.Step;
    Require(last<0 && clock.FacingLeft && cues.Count==0,"rear heading");
    clock.Paused=true;clock.GoToPaper();clock.Tick(12);
    Require(clock.Step==last && cues.Count==0,"paused redirect");
    clock.Paused=false;clock.Tick(.1);
    Require(clock.Step>last && !clock.FacingLeft,"reverse in place");
    Finish(B05Playback.Cue.Paper,2592);
    clock.GoToPaper();clock.Tick(2);
    Require(!clock.InTransit && cues.Count==0,"no duplicate walk");
    clock.GoToRear();Finish(B05Playback.Cue.Rear,576);
    Require(clock.FacingLeft,"face rear door");
    clock.Enter();
    clock.Tick(1);
    Require(clock.Seconds==0 && clock.Step<0,"do not climb away from the door");
    Finish(B05Playback.Cue.Threshold,1826);
    clock.GoToPaper();clock.Tick(.8);
    Require(clock.Step==0 && clock.Seconds>0,"descend before crossing");
    Finish(B05Playback.Cue.Paper,2592);
    clock.Return();Finish(B05Playback.Cue.Street,1728);
    clock.Enter();clock.Tick(1.2);clock.GoToRear();
    Finish(B05Playback.Cue.Rear,576);
    clock.StartArrival();clock.GoToPaper();clock.GoToRear();clock.Tick(13*.34+.15);
    Require(clock.Step==0 && clock.InTransit && cues.Count==0,"stop at door before queued visit");
    Finish(B05Playback.Cue.Rear,576);
    clock.StartArrival();clock.GoToRear();clock.Return();
    Finish(B05Playback.Cue.Street,1728);
    clock.RestorePose(B05Playback.Cue.Paper);clock.Tick(1);
    Require(!clock.InTransit && new B05Walk(clock).X==2592 && cues.Count==0,"silent paper restore");
    clock.RestorePose(B05Playback.Cue.Rear);clock.Enter();clock.Tick(10);
    Require(clock.Inside && cues.Count==1,"long frame across door");
}
var path=new B05Playback();
path.StartArrival();
var before=new B05Walk(path);
for(int i=1;i<=6460;i++)
{
    if(i==4421) path.GoToPaper();
    path.Tick(.001);
    var pose=new B05Walk(path);
    Require(pose.X>=before.X && pose.X-before.X<.51f && Math.Abs(pose.Y-before.Y)<.4f,"continuous street");
    Require(pose.LX==before.LX && pose.LY==before.LY || pose.RX==before.RX && pose.RY==before.RY,"sliding boot");
    for(int l=0;l<=1;l++)
    {
        float lastY=float.MinValue;
        for(int j=0;j<=4;j++)
        {
            pose.LegVertex(l==0,j,30,out float x,out float y);
            Require(float.IsFinite(x) && y>lastY,"inverted leg");
            lastY=y;
        }
    }
    before=pose;
}
Console.WriteLine("B05 OK · 5 frame rates, 6,461 street poses, 2,801 stair poses, all routes, motion data and interruptions.");
