using System.Collections.Generic;
using UnityEngine;

namespace Potato
{
    // Basic solids. Edges are rounded by the same few millimetres whatever the size of a piece.
    public sealed partial class Models
    {
        static readonly Color Plain=new Color(1,1,1,0);
        readonly Dictionary<(int,int,int),Mesh> blocks=new Dictionary<(int,int,int),Mesh>();
        readonly Dictionary<(int,int),Mesh> drums=new Dictionary<(int,int),Mesh>();
        static int Key(float size) => Mathf.RoundToInt(Mathf.Abs(size)*1000);

        // A unit cube whose bevel allows for the later scale. Each side has four corners with
        // the normal of that side, so the bevel shades like a curve and costs no vertices.
        public Mesh Block(float w,float h,float d)
        {
            var key=(Key(w),Key(h),Key(d));
            if(blocks.TryGetValue(key,out var mesh)) return mesh;
            var size=new Vector3(Mathf.Max(.001f,w),Mathf.Max(.001f,h),Mathf.Max(.001f,d));
            float bevel=Mathf.Min(.02f,.26f*Mathf.Min(size.x,Mathf.Min(size.y,size.z)));
            var s=new Sculpt();
            int Corner(int axis,int x,int y,int z)
            {
                int one=axis==0?y:axis==1?z:x, two=axis==0?z:axis==1?x:y, self=axis==0?x:axis==1?y:z;
                return axis*8+self*4+one*2+two;
            }
            for(int axis=0;axis<3;axis++) for(int self=0;self<2;self++) for(int one=0;one<2;one++) for(int two=0;two<2;two++)
            {
                int a=(axis+1)%3, b=(axis+2)%3;
                var p=Vector3.zero;
                p[axis]=self-.5f;
                p[a]=(one*2-1)*(.5f-bevel/size[a]);
                p[b]=(two*2-1)*(.5f-bevel/size[b]);
                var n=Vector3.zero;
                n[axis]=self*2-1;
                // Grain runs along the longer edge. One texture tile covers one metre.
                bool along=size[a]>=size[b];
                s.Add(p,n,Plain,along?new Vector2(p[a]*size[a],p[b]*size[b]):new Vector2(p[b]*size[b],p[a]*size[a]));
            }
            for(int axis=0;axis<3;axis++) for(int self=0;self<2;self++)
            {
                int o=axis*8+self*4;
                s.Quad(o,o+1,o+2,o+3);
            }
            for(int i=0;i<2;i++) for(int j=0;j<2;j++)
            {
                s.Quad(Corner(0,i,j,0),Corner(0,i,j,1),Corner(1,i,j,0),Corner(1,i,j,1));
                s.Quad(Corner(0,i,0,j),Corner(0,i,1,j),Corner(2,i,0,j),Corner(2,i,1,j));
                s.Quad(Corner(1,0,i,j),Corner(1,1,i,j),Corner(2,0,i,j),Corner(2,1,i,j));
                for(int k=0;k<2;k++) s.Face(Corner(0,i,j,k),Corner(1,i,j,k),Corner(2,i,j,k));
            }
            return blocks[key]=Own(s.Build("Klocek"));
        }

        // Two units tall like the built-in cylinder, with rounded rims.
        public Mesh Drum(float w,float h)
        {
            var key=(Key(w),Key(h));
            if(drums.TryGetValue(key,out var mesh)) return mesh;
            w=Mathf.Max(.001f,Mathf.Abs(w)); h=Mathf.Max(.001f,Mathf.Abs(h));
            float bevel=Mathf.Min(.016f,Mathf.Min(.14f*w,.3f*h));
            int sides=w<.07f?10:w<.3f?16:w<1.2f?26:44;
            float inner=.5f-bevel/w, lift=1-2*bevel/h;
            var s=new Sculpt();
            for(int i=0;i<=sides;i++)
            {
                float a=i*2*Mathf.PI/sides;
                var dir=new Vector3(Mathf.Cos(a),0,Mathf.Sin(a));
                float girth=a*w*.5f;
                s.Add(dir*inner-Vector3.up,Vector3.down,Plain,new Vector2(dir.x*w*.5f,dir.z*w*.5f));
                s.Add(dir*.5f-Vector3.up*lift,dir,Plain,new Vector2(0,girth));
                s.Add(dir*.5f+Vector3.up*lift,dir,Plain,new Vector2(h,girth));
                s.Add(dir*inner+Vector3.up,Vector3.up,Plain,new Vector2(dir.x*w*.5f,dir.z*w*.5f));
            }
            int floor=s.Add(Vector3.down,Vector3.down,Plain), roof=s.Add(Vector3.up,Vector3.up,Plain);
            for(int i=0;i<sides;i++)
            {
                int o=i*4;
                for(int k=0;k<3;k++) s.Quad(o+k,o+k+1,o+k+4,o+k+5);
                s.Face(floor,o,o+4);
                s.Face(roof,o+3,o+7);
            }
            return drums[key]=Own(s.Build("Walec"));
        }

        Mesh Sphere(string title,int rows,int columns,bool uneven)
        {
            var s=new Sculpt();
            for(int j=0;j<=rows;j++) for(int i=0;i<=columns;i++)
            {
                float a=j*Mathf.PI/rows, b=(i%columns)*2*Mathf.PI/columns;
                float bump=uneven?1+.045f*Mathf.Sin(3*b+1.3f)*Mathf.Sin(a)+.035f*Mathf.Sin(2*a+b)*Mathf.Sin(a):1;
                var dir=new Vector3(Mathf.Sin(a)*Mathf.Cos(b),Mathf.Cos(a),Mathf.Sin(a)*Mathf.Sin(b));
                s.Add(dir*(.5f*bump),dir,Plain,new Vector2(i*1f/columns,j*.5f/rows));
            }
            for(int j=0;j<rows;j++) for(int i=0;i<columns;i++)
            {
                int o=j*(columns+1)+i, below=o+columns+1;
                if(j>0) s.Face(o,o+1,below);
                if(j<rows-1) s.Face(o+1,below+1,below);
            }
            return Own(s.Build(title));
        }
    }
}
