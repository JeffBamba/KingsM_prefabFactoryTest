using UnityEngine;
using Kings.Factory.Actors;
using static Kings.B17.A2Atlas;
namespace Kings.B17
{
    internal sealed partial class A2Figure
    {
        static readonly Cut letter=new Cut(966,624,92,110,0,0,0,0,page:TavernHeight);
        static readonly Cut pipe=new Cut(1066,624,128,46,0,0,0,0,page:TavernHeight);
        static readonly Cut mist=new Cut(1204,624,56,128,0,0,0,0,page:TavernHeight);
        Vector2 grip;
        static Vector2 Spin(Vector2 p,float a)
        {
            float s=Mathf.Sin(a),c=Mathf.Cos(a);
            return new Vector2(p.x*c-p.y*s,p.x*s+p.y*c);
        }
        // Calibrated to the two side sleeves. Shoulder leads, wrist follows.
        void Hold(Cut c,float angle,float elbow)
        {
            var g=pose.Gesture;
            float side=pose.Side;
            float a=angle+(side*.51f-angle)*g.Reach;
            float b=angle+elbow+(side*.77f-angle-elbow)*g.Reach;
            float hand=Performance.Ease((g.Lift-.09f)/.91f);
            a+=(-side*(g.Smoking ? 1.23f:.82f)-a)*g.Lift;
            // Small changes of grip while scanning the lines of the document.
            if(!g.Smoking)a+=.034f*side*pose.Breath*g.Lift;
            b+=(-side*(g.Smoking ? 2.37f:1.69f)-b)*hand;
            var arm=new Vector2(c.X,c.Y);
            var pivot=new Vector2(skin.Center,151);
            var origin=BodyOffset(c.X,c.Y)-new Vector2(skin.Center,Sole);
            var joint=arm+origin+Spin(pivot-arm,a);
            grip=joint+Spin(new Vector2(14*side,46),b);
            for(int j=0;j<6;j++)
            {
                Row(j==0);
                float y=j switch {0=>c.Top,1=>99,2=>120,3=>133,4=>157,_=>c.Bottom};
                float fore=Blend(128,168,y);
                for(int k=0;k<2;k++)
                {
                    var q=new Vector2(k==0?c.Left:c.Right,y);
                    Vector2 upper=arm+origin+Spin(q-arm,a);
                    Vector2 point=Vector2.Lerp(upper,joint+Spin(q-pivot,b),fore);
                    point=Vector2.Lerp(q+origin,point,Blend(c.Top,116,y));
                    Vertex(c,k,(y-c.Top)/(c.Bottom-c.Top),point.x,point.y);
                }
            }
        }
        void Item(Cut sprite,Vector2 anchor,float w,float h,float px,float py,float tilt,float visible)
        {
            byte opacity=(byte)(255*Mathf.Clamp01(visible));
            if(opacity==0)w=h=0;
            for(int j=0;j<2;j++)
            {
                Row(j==0);
                for(int k=0;k<2;k++)
                {
                    Vector2 q=anchor+Spin(new Vector2((k-px)*w,(j-py)*h),tilt);
                    Vertex(sprite,k,j,q.x,q.y,opacity);
                }
            }
        }
        // Reuse only the two accessory quads. A2's painted limbs and costume
        // are never submitted in this mode. Restore the full topology on F2.
        static readonly int[] items={86,87,89,86,89,88,90,91,93,90,93,92};
        bool propsOnly;
        public void DrawItems(Vector2 anchor,float size,Performance.Gesture gesture)
        {
            pose=new A2Stride.Pose { X=anchor.x,Y=anchor.y,Gesture=gesture,
                Side=gesture.Facing==A2Facing.W ? -1 : 1 };
            depth=1;
            scale=Unit*size;
            grip=default;
            cursor=2*Pairs-8;
            first=false;
            turn=true;
            Props(true);
            mesh.vertices=vertices;
            mesh.uv=uv;
            mesh.colors32=colors;
            if(!propsOnly)mesh.triangles=items;
            mesh.RecalculateBounds();
            first=propsOnly=true;
        }
        void Props(bool rig=false)
        {
            var g=pose.Gesture;
            float sign=pose.Side;
            bool smokeOnly=rig && g.Authored && g.Smoking;
            if(smokeOnly)
                Item(pipe,grip,0,0,0,0,0,0);
            else if(g.Smoking)
                Item(pipe,grip,sign*55*g.Visible,18*g.Visible,.76f,.79f,sign*(.11f+.39f*(1-g.Lift)),g.Visible);
            else
                Item(letter,grip,sign*38*g.Visible,48*g.Visible,.18f,.82f,sign*(.39f+.18f*g.Dip),g.Visible);
            float rise=g.Drift;
            Vector2 start=smokeOnly ? new Vector2(sign*11*rise,-44*rise) :
                                        new Vector2(sign*(6+9*rise),-13-42*rise);
            Item(mist,grip+start,sign*(12+13*rise),37+29*rise,
                 .52f,1,sign*(rise-.43f)*.51f,g.Puff*.66f);
        }
    }
}
