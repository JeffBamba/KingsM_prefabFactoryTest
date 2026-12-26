using Kings.Factory.Actors;
using UnityEngine;
using UnityEngine.Rendering;

namespace Kings.B17
{
    internal sealed partial class B17Stage
    {
        Performance performance;
        Part gazes;
        Vector3[] headPoints;
        Vector2[] headUV;
        Color32[] headAlpha;
        int[] headIndices;
        bool sent;
        internal void PrepareGaze(Transform root,Shader shader,Texture2D atlas,Performance script)
        {
            performance=script;
            var layer=Own(new Material(shader){mainTexture=atlas});
            layer.SetInt("_Destination",(int)BlendMode.OneMinusSrcAlpha);
            gazes=BuildMesh("Sguardi ai tavoli",root,layer,script.Interior?81:32);
            gazes.mesh.MarkDynamic();
            gazes.Show(false);
            int count=script.Interior?4:2;
            headPoints=new Vector3[count*4];headUV=new Vector2[count*4];
            headAlpha=new Color32[count*4];headIndices=new int[count*6];
            for(int i=0;i<count;i++)
            {
                int slot=i+(script.Interior?2:0);
                for(int j=0;j<4;j++)
                    headUV[4*i+j]=new Vector2((966+94*slot+((j==1||j==2)?88:0))/1536f,
                                              1-(520+(j>=2?96:0))/768f);
                for(int j=0;j<6;j++)headIndices[i*6+j]=4*i+Triangles[j];
            }
        }
        internal void Gaze(float t)
        {
            bool visible=false;
            for(int i=0;i<headPoints.Length/4;i++)
            {
                var guest=performance.Guests[i];
                float a=guest.Face;
                visible|=a>0;
                bool left=i%2==0;
                float side=left?1:-1;
                float x=left?939:1221,y=left?1429:1430,h=left?69:65;
                if(performance.Interior)
                {
                    var p=motion.At(9+i*8,0);
                    x=p.origin.x+p.across.x*.44f;
                    y=p.origin.y+p.down.y*.98f;
                    h=p.down.y*.96f;
                }
                var edit=layout?[performance.Interior?9+i*8:102+i*4];
                if(edit!=null)
                {
                    if(edit.hidden)a=0;
                    var point=edit.Map(x,y);x=point.x;y=point.y;
                    h*=Mathf.Sqrt(edit.xy*edit.xy+edit.yy*edit.yy);
                }
                x+=side*(4-4*a)+guest.Follow*4;
                y-=3.5f*a-guest.Nod*2;
                float angle=-.045f*guest.Follow+.072f*side*guest.Nod+.016f*Mathf.Sin(t*4+i);
                float c=Mathf.Cos(angle),s=Mathf.Sin(angle);
                for(int j=0;j<4;j++)
                {
                    float u=((j==1||j==2) ? .5f:-.5f)*h*.92f*(.81f+.19f*a);
                    u*=(guest.Outward?-1:1)*(1-.14f*guest.Turning);
                    float v=(j>=2 ? .045f:-.955f)*h;
                    headPoints[4*i+j]=Point(new Vector2(x+c*u-s*v,y+s*u+c*v),performance.Interior?10.4f:8.55f);
                    headAlpha[4*i+j]=new Color32(255,255,255,(byte)(255*a));
                }
            }
            gazes.Show(visible);
            if(!visible)return;
            var mesh=gazes.mesh;
            mesh.vertices=headPoints;mesh.colors32=headAlpha;
            if(!sent){mesh.uv=headUV;mesh.triangles=headIndices;sent=true;}
            mesh.RecalculateBounds();
        }
        void Respond(int i,ref B17Motion.Pose p)
        {
            int seat=(i-7)/8,part=(i-7)%8;
            var guest=performance.Guests[seat];
            float a=guest.Weight;
            if(a<=0||part==0)return;
            // Put down the drink with its forearm and hand. Never stop a toast at the lips.
            var rest=motion.At(i,0);
            p.origin=Vector2.Lerp(p.origin,rest.origin,a);
            p.across=Vector2.Lerp(p.across,rest.across,a);
            p.down=Vector2.Lerp(p.down,rest.down,a);
            p.alpha+=(rest.alpha-p.alpha)*a;
            if(part==1)
            {
                float offset=(guest.Follow*5+(seat%2==0?-3:3))*a;
                p.origin.x+=offset;p.down.x-=offset;
                p.origin.y-=3*a;p.down.y+=3*a;
            }
            if(part==2 || part==3)p.alpha*=1-guest.Face;
        }
    }
}
