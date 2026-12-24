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
Console.WriteLine("B05 OK · 5 frame rates, 2,801 walk poses, 36,000 motion samples, 6 corrupt streams.");
