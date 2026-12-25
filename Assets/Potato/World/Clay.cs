using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

namespace Potato
{
    // Soft shapes that grow together, such as gloves, potatoes and animals. Every piece adds to
    // a field of distances with a soft seam, then a grid is laid over the field and the surface
    // is drawn out of it. Meshes are made once while the farm is built.
    public sealed class Clay
    {
        enum Form { Blob, Bone, Slab }
        struct Piece
        {
            public Form form;
            public Vector3 a, b, size;
            public Quaternion back;
            public float ra, rb, seam, reach;
            public Vector3 middle;
            public Color color;
        }
        struct Stroke { public Vector3 a, b; public float width, soft; public Color color; }
        readonly List<Piece> pieces=new List<Piece>();
        readonly List<Stroke> strokes=new List<Stroke>();

        // An egg with three radii.
        public Clay Blob(Vector3 at,Vector3 radius,Color color,float seam=.01f,Quaternion? turn=null)
        {
            pieces.Add(new Piece {form=Form.Blob,middle=at,size=radius,back=Quaternion.Inverse(turn??Quaternion.identity),
                seam=seam,color=color,reach=Mathf.Max(radius.x,Mathf.Max(radius.y,radius.z))});
            return this;
        }
        // A round bone between two points, thicker at one end.
        public Clay Bone(Vector3 a,Vector3 b,float ra,float rb,Color color,float seam=.01f)
        {
            pieces.Add(new Piece {form=Form.Bone,a=a,b=b,ra=ra,rb=rb,middle=(a+b)*.5f,
                seam=seam,color=color,reach=(b-a).magnitude*.5f+Mathf.Max(ra,rb)});
            return this;
        }
        // A box with rounded edges. The size is measured from the middle to the side.
        public Clay Slab(Vector3 at,Vector3 half,float round,Color color,float seam=.01f,Quaternion? turn=null)
        {
            pieces.Add(new Piece {form=Form.Slab,middle=at,size=half-Vector3.one*round,ra=round,back=Quaternion.Inverse(turn??Quaternion.identity),
                seam=seam,color=color,reach=half.magnitude});
            return this;
        }
        // Paint on the finished surface.
        public Clay Draw(Vector3 a,Vector3 b,float width,Color color,float soft=.0012f)
        {
            strokes.Add(new Stroke {a=a,b=b,width=width,soft=soft,color=color});
            return this;
        }

        static float Away(in Piece p,Vector3 at)
        {
            if(p.form==Form.Bone)
            {
                Vector3 way=p.b-p.a, from=at-p.a;
                float length=way.sqrMagnitude, shrink=p.ra-p.rb, a2=length-shrink*shrink;
                float y=Vector3.Dot(from,way), z=y-length;
                float x2=(from*length-way*y).sqrMagnitude, y2=y*y*length, z2=z*z*length;
                float k=Mathf.Sign(shrink)*shrink*shrink*x2;
                if(Mathf.Sign(z)*a2*z2>k) return Mathf.Sqrt(x2+z2)/length-p.rb;
                if(Mathf.Sign(y)*a2*y2<k) return Mathf.Sqrt(x2+y2)/length-p.ra;
                return (Mathf.Sqrt(x2*a2/length)+y*shrink)/length-p.ra;
            }
            var q=p.back*(at-p.middle);
            if(p.form==Form.Blob)
            {
                float one=new Vector3(q.x/p.size.x,q.y/p.size.y,q.z/p.size.z).magnitude;
                float two=new Vector3(q.x/(p.size.x*p.size.x),q.y/(p.size.y*p.size.y),q.z/(p.size.z*p.size.z)).magnitude;
                return two<1e-5f?-Mathf.Min(p.size.x,Mathf.Min(p.size.y,p.size.z)):one*(one-1)/two;
            }
            float dx=Mathf.Abs(q.x)-p.size.x, dy=Mathf.Abs(q.y)-p.size.y, dz=Mathf.Abs(q.z)-p.size.z;
            float outside=Mathf.Sqrt(Square(Mathf.Max(dx,0))+Square(Mathf.Max(dy,0))+Square(Mathf.Max(dz,0)));
            return outside+Mathf.Min(Mathf.Max(dx,Mathf.Max(dy,dz)),0)-p.ra;
        }
        static float Square(float x) => x*x;
        float Field(Vector3 at)
        {
            float d=float.MaxValue;
            for(int i=0;i<pieces.Count;i++)
            {
                var p=pieces[i];
                // Too far to change anything.
                if((at-p.middle).magnitude-p.reach>d+p.seam) continue;
                float next=Away(p,at);
                if(d==float.MaxValue) { d=next; continue; }
                float h=Mathf.Max(p.seam-Mathf.Abs(d-next),0)/p.seam;
                d=Mathf.Min(d,next)-h*h*p.seam*.25f;
            }
            return d;
        }
        Color Shade(Vector3 at)
        {
            float d=float.MaxValue;
            Color color=Color.white;
            for(int i=0;i<pieces.Count;i++)
            {
                var p=pieces[i];
                float next=Away(p,at);
                if(d==float.MaxValue) { d=next; color=p.color; continue; }
                // Colours meet in a narrower strip than shapes.
                float mix=Mathf.Clamp01(.5f+.5f*(d-next)/Mathf.Max(.0004f,p.seam*.16f));
                color=Color.Lerp(color,p.color,mix);
                float h=Mathf.Max(p.seam-Mathf.Abs(d-next),0)/p.seam;
                d=Mathf.Min(d,next)-h*h*p.seam*.25f;
            }
            foreach(var s in strokes)
            {
                var way=s.b-s.a;
                float t=way.sqrMagnitude<1e-9f?0:Mathf.Clamp01(Vector3.Dot(at-s.a,way)/way.sqrMagnitude);
                float off=(at-s.a-way*t).magnitude-s.width;
                color=Color.Lerp(s.color,color,Mathf.Clamp01(.5f+.5f*off/s.soft));
            }
            color.a=0;
            return color;
        }
        Vector3 Slope(Vector3 at,float step)
        {
            // Four samples of a tetrahedron instead of six along the axes.
            Vector3 a=new Vector3(1,-1,-1), b=new Vector3(-1,-1,1), c=new Vector3(-1,1,-1), d=new Vector3(1,1,1);
            return (a*Field(at+a*step)+b*Field(at+b*step)+c*Field(at+c*step)+d*Field(at+d*step)).normalized;
        }

        // Adds the surface to a mesh. The cell is the distance between points of the grid. The player
        // waits for all this at the start, so the counting is shared between the cores.
        public void Into(Sculpt target,float cell,bool mirror=false)
        {
            Vector3 low=Vector3.one*float.MaxValue, high=-low;
            foreach(var p in pieces)
            {
                low=Vector3.Min(low,p.middle-Vector3.one*(p.reach+cell*2));
                high=Vector3.Max(high,p.middle+Vector3.one*(p.reach+cell*2));
            }
            int nx=Mathf.CeilToInt((high.x-low.x)/cell)+1, ny=Mathf.CeilToInt((high.y-low.y)/cell)+1, nz=Mathf.CeilToInt((high.z-low.z)/cell)+1;
            var field=new float[nx*ny*nz];
            int At(int x,int y,int z) => (z*ny+y)*nx+x;
            Vector3 Corner(int x,int y,int z) => new Vector3(low.x+x*cell,low.y+y*cell,low.z+z*cell);
            // A coarse grid first: far from the surface the exact distance does not matter.
            const int Step=4;
            float far=cell*Step*1.75f;
            Parallel.For(0,(nz+Step-1)/Step,slab =>
            {
                int z=slab*Step;
                for(int y=0;y<ny;y+=Step) for(int x=0;x<nx;x+=Step)
                {
                    float middle=Field(Corner(x,y,z)+Vector3.one*(cell*(Step-1)*.5f));
                    bool close=Mathf.Abs(middle)<far;
                    for(int k=z;k<Mathf.Min(nz,z+Step);k++) for(int j=y;j<Mathf.Min(ny,y+Step);j++) for(int i=x;i<Mathf.Min(nx,x+Step);i++)
                        field[At(i,j,k)]=close?Field(Corner(i,j,k)):middle;
                }
            });
            var layers=new List<(int cell,Vector3 at,Vector3 normal,Color color)>[nz-1];
            Parallel.For(0,nz-1,z => layers[z]=Layer(z));
            List<(int,Vector3,Vector3,Color)> Layer(int z)
            {
                var found=new List<(int,Vector3,Vector3,Color)>();
                for(int y=0;y<ny-1;y++) for(int x=0;x<nx-1;x++)
                {
                    // The point of a cell lies in the middle of the places where the surface cuts its edges.
                    Vector3 sum=Vector3.zero;
                    int cuts=0;
                    for(int edge=0;edge<12;edge++)
                    {
                        int axis=edge>>2, u=edge&1, v=(edge>>1)&1;
                        int ax=axis==0?0:u, ay=axis==1?0:axis==0?u:v, az=axis==2?0:v;
                        int bx=axis==0?1:ax, by=axis==1?1:ay, bz=axis==2?1:az;
                        float one=field[At(x+ax,y+ay,z+az)], two=field[At(x+bx,y+by,z+bz)];
                        if(one<0==two<0) continue;
                        float t=one/(one-two);
                        sum+=new Vector3(ax+(bx-ax)*t,ay+(by-ay)*t,az+(bz-az)*t);
                        cuts++;
                    }
                    if(cuts==0) continue;
                    var at=Corner(x,y,z)+sum*(cell/cuts);
                    var normal=Slope(at,cell*.5f);
                    at-=normal*Field(at);
                    found.Add((At(x,y,z),at,normal,Shade(at)));
                }
                return found;
            }
            var index=new int[field.Length];
            var flip=new Vector3(mirror?-1:1,1,1);
            foreach(var layer in layers) foreach(var (point,at,normal,color) in layer)
                index[point]=target.Add(Vector3.Scale(at,flip),Vector3.Scale(normal,flip),color,new Vector2(at.x+at.y,at.z))+1;
            // One face for every edge of the grid that goes through the surface.
            for(int z=1;z<nz-1;z++) for(int y=1;y<ny-1;y++) for(int x=1;x<nx-1;x++)
            {
                bool inside=field[At(x,y,z)]<0;
                if(inside!=field[At(x+1,y,z)]<0) target.Quad(index[At(x,y-1,z-1)]-1,index[At(x,y,z-1)]-1,index[At(x,y-1,z)]-1,index[At(x,y,z)]-1);
                if(inside!=field[At(x,y+1,z)]<0) target.Quad(index[At(x-1,y,z-1)]-1,index[At(x,y,z-1)]-1,index[At(x-1,y,z)]-1,index[At(x,y,z)]-1);
                if(inside!=field[At(x,y,z+1)]<0) target.Quad(index[At(x-1,y-1,z)]-1,index[At(x,y-1,z)]-1,index[At(x-1,y,z)]-1,index[At(x,y,z)]-1);
            }
        }
        public Mesh Build(string title,float cell,bool mirror=false)
        {
            var s=new Sculpt();
            Into(s,cell,mirror);
            return s.Build(title);
        }
    }
}
