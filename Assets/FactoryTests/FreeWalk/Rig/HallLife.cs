using Kings.Factory.Actors;
using UnityEngine;
using UnityEngine.Rendering;

namespace Kings.B17
{
    // Test-only adaptation of the B17 motion tracks. The production package stays untouched.
    internal sealed partial class B17Stage
    {
        LifeClip service;
        Vector3[] serverPoints;
        Vector2[] serverUV;
        Color32[] serverColors;
        int[] serverIndices;
        bool serviceReady,lifeReady,lastEffects;
        B17Cast previousCast;
        internal void Service(B17Location room,LifeClip clip,Texture2D texture)
        {
            service=clip;
            var mat=Own(new Material(room.layers){mainTexture=texture});
            mat.SetInt("_Destination",(int)BlendMode.OneMinusSrcAlpha);
            parts[Waitress].renderer.sharedMaterial=Override(layout?[Waitress],mat);
            int n=service.Parts.Length;
            serverPoints=new Vector3[4*n];serverUV=new Vector2[4*n];
            serverColors=new Color32[4*n];serverIndices=new int[6*n];
            for(int j=0;j<n;j++)
            {
                var a=service.Parts[j];
                for(int k=0;k<4;k++)
                {
                    serverUV[4*j+k]=new Vector2((a.U+(k==1||k==2?a.W:0))/(float)texture.width,
                                        1-(a.V+(k>=2?a.H:0))/(float)texture.height);
                    serverColors[4*j+k]=new Color32(255,255,255,255);
                }
                for(int k=0;k<6;k++)serverIndices[6*j+k]=4*j+Triangles[k];
            }
        }
        void Tray(float time)
        {
            // Derive the step phase from the actual travel of the shadow.
            var p=motion.At(WaitressShadow,time);
            float x=p.origin.x+p.across.x*.5f,y=p.origin.y+p.down.y*.5f;
            var edit=layout?[Waitress];
            if(edit!=null)
            {
                parts[Waitress].Show(!edit.hidden && edit.gain>0);
                if(edit.hidden || edit.gain==0)return;
            }
            float size=1.287f+(y-1618)*.00067f;
            float phase=(4113-x)/(1.287f*315.4f);
            var offset=edit?.Offset(time) ?? default;
            if(edit?.path!=null)phase=(4113-x-offset.x)/(1.287f*315.4f);
            for(int i=0;i<service.Parts.Length;i++)
            {
                var m=service.At(i,Mathf.Max(0,phase));var rect=service.Parts[i];
                float c=Mathf.Cos(m.R),s=Mathf.Sin(m.R);
                for(int k=0;k<4;k++)
                {
                    float u=k==1 || k==2 ? rect.W*m.Sx : 0,v=k>=2 ? rect.H*m.Sy : 0;
                    var pixel=new Vector2(x+size*(m.X-191+u*c-v*s),y+size*(m.Y-425+u*s+v*c));
                    if(edit!=null)
                    {
                        pixel=edit.Map(pixel.x,pixel.y)+offset;
                        serverColors[4*i+k]=new Color32(255,255,255,(byte)(255*Mathf.Clamp01(edit.gain)));
                    }
                    serverPoints[4*i+k]=Point(pixel,5.38f+(edit?.Depth(x,y)??0));
                }
            }
            var mesh=parts[Waitress].mesh;
            mesh.vertices=serverPoints;
            if(!serviceReady)
            {
                mesh.uv=serverUV;mesh.colors32=serverColors;mesh.triangles=serverIndices;
                serviceReady=true;
            }
            mesh.RecalculateBounds();
        }
        static float Beat(float seconds,float tempo,float delay)
        {
            // Shift whole actors, never shift an arm away from its mug or split the eye tracks.
            float t=(seconds*tempo+delay)%10;
            return t+.086f*Mathf.Sin(t*.62831853f);
        }
        float ActorTime(int i,float clock,float loop,float counter)
        {
            if(i>=59 && i<=69)return counter;
            if(i>=7 && i<=38)
            {
                int seat=(i-7)/8;
                return performance!=null ? performance.Guests[seat].Seconds%10 : Beat(clock,1.22f+seat*.041f,seat*.39f);
            }
            if(i>=70 && i<=75)return Beat(clock+.058f*Mathf.Sin(3.1f*clock),1.25f,.13f);
            if(i>=76 && i<=81)return Beat(clock+.17f*Mathf.Sin(1.37f*clock),1.11f,.31f);
            if(i==WaitressShadow && performance!=null)return performance.ServiceTime%10;
            if(i>=41 && i<=49)return (clock*1.14f+.16f*Mathf.Sin(clock*2))%10;
            if(i>=50 && i<=57)return (clock*1.23f+.29f*Mathf.Sin(clock*1.37f)+i*.17f)%10;
            return loop;
        }
        static void Illuminate(int i,float t,ref B17Motion.Pose p,LayerEdit edit)
        {
            bool fire=i==39 || i==85 || i==95, high=i==58 || i==86;
            var kind=fire?SourceKind.Hearth:high?SourceKind.Chandelier:SourceKind.Candle;
            float x=p.origin.x+.5f*p.across.x;
            if(fire)x=361;
            if(high)x=1722;
            if(edit!=null)x=edit.Map(x,p.origin.y+.5f*p.down.y).x;
            float response=LightRhythm.Value(kind,x,t);
            float power=i==39 ? .20f:i==58 ? .13f:i==85 ? .205f:i==86 ? .108f:i==94 ? .191f:i==95 ? .095f:.153f;
            p.alpha=power*response*(fire?1.26f:high?1.1f:1.55f);
            if(!high && !fire)p.origin.x+=14*LightRhythm.Draft(false,x,t);
            float dx=p.across.x*(response-1)*.34f,dy=p.down.y*(response-1)*.49f;
            p.origin.x-=dx*.5f;p.across.x+=dx;
            p.origin.y-=dy*(fire ? .77f:.51f);p.down.y+=dy;
        }
        static void Air(int i,float t,ref B17Motion.Pose p)
        {
            // Alternating narrow hot plume and slower, wider spill. Preserve the
            // original start behind the pot and the alpha at recycle.
            float high=Mathf.Clamp01((1045-p.origin.y)/237);
            float push=LightRhythm.Gust(t+.98f);
            float draft=LightRhythm.Gust(t+3.42f);
            float offset=high*((push-draft)*72+Mathf.Sin(t*3.1f+i*1.63f)*14);
            float span=1+high*(.65f*push-.18f*draft);
            p.origin.x+=offset-.5f*p.across.x*(span-1);
            p.across.x*=span;
            p.down.x-=.33f*offset;
            p.alpha*=1.08f+.73f*push-.24f*draft;
        }
        internal void LivingRoom(float clock,float time,float counter,bool letter,B17Walk walk,bool fx,B17Cast cast)
        {
            bool same=lifeReady && previousCast==cast;
            DrawMerchant(walk,counter,(cast&B17Cast.Merchant)!=0,false);
            float sway=(6.1f+10*LightRhythm.Gust(clock))*Mathf.Sin(clock*1.43f)+1.4f*Mathf.Sin(clock*2.7f);
            for(int i=0;i<parts.Length;i++)
            {
                if(i==Tables || (FixedProjection && (i==Furniture || i==Foreground)))continue;
                if(i==Waitress && service!=null){Tray(ServiceClock(time));continue;}
                bool pool=i==39 || i==58 || (i>=85 && i<=95);
                bool reacting=performance!=null && i>=7 && i<=38;
                if(!reacting && same && fx==lastEffects && !pool && i!=Lamp && !Player(i) && i!=Scroll && motion.Constant(i))continue;
                // The exchange belongs to Tessa even when the recipient is the 3D player.
                var member=i==Scroll && letter ? B17Cast.Tessa : Actor(i);
                if((cast&member)!=member || (i==Scroll && !letter) || (!fx && (motion.IsLight(i) || i>=50&&i<=57)))
                {parts[i].Show(false);continue;}
                if(walk.Active && Player(i))continue;
                float sample=ActorTime(i,clock,time,counter);
                var edit=layout?[i];
                float local=clock;
                if(i==WaitressShadow)sample=ServiceClock(time);
                else if(edit!=null && (i<59 || i>69))
                {
                    local=edit.Clock(clock);
                    sample=(i>=7 && i<=38?edit.Clock(performance.Guests[(i-7)/8].Seconds):ActorTime(i,local,local%10,counter))%10;
                }
                var p=motion.At(i,sample);
                if(reacting)Respond(i,ref p);
                if(pool)Illuminate(i,local,ref p,edit);
                if(i>=50 && i<=57)Air(i,local,ref p);
                if(i>=41 && i<=49)p.alpha*=.62f+.88f*LightRhythm.Gust(local+1.6f);
                if(i==Lamp)
                {
                    if(edit!=null)sway=(6.1f+10*LightRhythm.Gust(local))*Mathf.Sin(local*1.43f)+1.4f*Mathf.Sin(local*2.7f);
                    p.origin.x+=.07f*sway;p.down.x+=sway;
                }
                if(i==58||i==86)p.origin.x+=.8f*sway;
                if(edit!=null)
                {
                    if(edit.hidden){parts[i].Show(false);continue;}
                    Apply(edit,ref p,sample);
                }
                Draw(parts[i],p);
            }
            for(int i=0;i<batches.Count;i++)batches[i].Flush();
            lifeReady=true;lastEffects=fx;previousCast=cast;
        }
    }
}
