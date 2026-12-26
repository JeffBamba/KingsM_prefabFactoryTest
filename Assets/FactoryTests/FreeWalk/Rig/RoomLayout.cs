using Kings.Factory.Actors;
using UnityEngine;

namespace Kings.B17
{
    internal sealed partial class B17Stage
    {
        internal LayerPlan layout;

        Material Override(LayerEdit e,Material source) =>
            e==null || layout.Override==null ? source : layout.Override(e,source);

        void Bind(Part part,int slot)
        {
            var e=layout[slot];
            if(part==null)return;
            // Preserve the two material runs that straddle the independent gaze (81)
            // and shadow (114) passes. The waitress shadow must precede both 168 and 170.
            if(layout.separate && (part.order<80 || part.order>=118 && part.order<162 || part.order>=172))
                part.separate=true;
            if(e==null)return;
            part.material=Override(e,part.material);
            if(e.order!=0){part.order=e.order;part.separate=true;}
            if(part.initial==null)return;
            for(int i=0;i<part.initial.Length;i++)
            {
                part.initial[i]=e.Project(part.initial[i],EyeHeight);
                part.color[i]=new Color32(255,255,255,e.hidden?(byte)0:(byte)(255*Mathf.Clamp01(e.gain)));
            }
        }

        // A contour can span unrelated objects. When one moves, partition only
        // its original non-overlapping spans. Each vertex keeps its authored UV.
        void Islands(int track,int[] boxes,int[] channels)
        {
            bool changed=false;
            foreach(int slot in channels)if(layout[slot]!=null)changed=true;
            if(!changed)return;
            var original=parts[track];
            layersToPack.Remove(original);
            foreach(int slot in channels)
            {
                int Group(int index)
                {
                    int x=boxes[index],y=boxes[index+1];
                    if(track==Foreground)return x<2000?96:120;
                    if(y<192)return x<500?6:x<800?110:x<1400?111:112;
                    return x<1200?113:x<1780?114:115;
                }
                int count=0;
                for(int j=0;j<boxes.Length;j+=4)if(Group(j)==slot)count+=4;
                if(count==0)throw new System.InvalidOperationException("Profilo della quinta cambiato.");
                var part=new Part{material=original.material,order=original.order,initial=new Vector3[count],
                    uv=new Vector2[count],color=new Color32[count],indices=new int[count/4*6]};
                for(int j=0,dst=0;j<boxes.Length;j+=4)
                {
                    if(Group(j)!=slot)continue;
                    System.Array.Copy(original.initial,j,part.initial,dst,4);
                    System.Array.Copy(original.uv,j,part.uv,dst,4);
                    System.Array.Copy(original.color,j,part.color,dst,4);
                    for(int i=0;i<6;i++)part.indices[dst/4*6+i]=dst+Triangles[i];
                    dst+=4;
                }
                Bind(part,slot);
                layersToPack.Add(part);
            }
        }

        partial void BeforePack(Mesh background,Material projector,Transform parent)
        {
            if(layout==null)return;
            layout.Projection?.Invoke(background,projector,parent);
            foreach(var p in layersToPack)
            {
                if(p.order==107)Bind(p,97); // stool for A2
                if(p.order==109)Bind(p,98); // rear stools
            }
            for(int i=0;i<parts.Length;i++)
                if(i!=Furniture && i!=Foreground)Bind(parts[i],i);
            Islands(Furniture,B17Contours.Furniture,new[]{6,110,111,112,113,114,115});
            Islands(Foreground,B17Contours.Foreground,new[]{96,120});
        }

        static void Apply(LayerEdit e,ref B17Motion.Pose p,float time)
        {
            Vector2 a=p.origin;
            p.left+=e.Depth(a.x,a.y);
            p.right+=e.Depth(a.x+p.across.x,a.y+p.across.y);
            p.origin=e.Map(a.x,a.y)+e.Offset(time);
            p.across=e.Direction(p.across);
            p.down=e.Direction(p.down);
            if(e.radius!=1)
            {
                p.origin-=(p.across+p.down)*(.5f*(e.radius-1));
                p.across*=e.radius;p.down*=e.radius;
            }
            p.alpha*=e.gain;
        }
        float ServiceClock(float fallback)
        {
            float t=performance==null?fallback:performance.ServiceTime;
            return (layout?[Waitress]?.Clock(t) ?? t)%10;
        }
        Vector2 ServiceFoot(float time)
        {
            var p=motion.At(WaitressShadow,time);
            var e=layout[Waitress];
            return e.Map(p.origin.x+p.across.x*.5f,p.origin.y+p.down.y*.5f)+e.Offset(time);
        }
    }
}
