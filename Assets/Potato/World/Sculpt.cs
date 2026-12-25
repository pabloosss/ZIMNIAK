using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace Potato
{
    // Collects vertices for one mesh. The alpha of a colour is the freedom to sway in the wind.
    public sealed class Sculpt
    {
        readonly List<Vector3> points, normals;
        readonly List<Color> colors;
        readonly List<Vector2> uvs;
        readonly List<int> triangles;
        public int Count => points.Count;

        public Sculpt()
        {
            points=new List<Vector3>(); normals=new List<Vector3>(); colors=new List<Color>();
            uvs=new List<Vector2>(); triangles=new List<int>();
        }
        public Sculpt(Mesh mesh)
        {
            points=new List<Vector3>(mesh.vertices); normals=new List<Vector3>(mesh.normals);
            colors=new List<Color>(mesh.colors); uvs=new List<Vector2>(mesh.uv);
            triangles=new List<int>(mesh.triangles);
        }
        public int Add(Vector3 point,Vector3 normal,Color color,Vector2 uv=default)
        {
            points.Add(point); normals.Add(normal); colors.Add(color); uvs.Add(uv);
            return points.Count-1;
        }
        public void Triangle(int a,int b,int c)
        {
            triangles.Add(a); triangles.Add(b); triangles.Add(c);
        }
        // Orders the corners so that the visible side agrees with the normals.
        public void Face(int a,int b,int c)
        {
            var side=Vector3.Cross(points[b]-points[a],points[c]-points[a]);
            if(Vector3.Dot(side,normals[a]+normals[b]+normals[c])<0) Triangle(a,c,b);
            else Triangle(a,b,c);
        }
        public void Quad(int a,int b,int c,int d) { Face(a,b,c); Face(b,d,c); }

        public void Append(Sculpt other,Matrix4x4 place,float tint,Vector2 shift,bool grounded=true)
        {
            int start=points.Count;
            var turn=place.inverse.transpose;
            for(int i=0;i<other.points.Count;i++)
            {
                var point=place.MultiplyPoint3x4(other.points[i]);
                float shade=grounded?tint*Mathf.Lerp(.74f,1,Mathf.Clamp01(point.y/.42f)):tint;
                var color=other.colors[i];
                points.Add(point);
                normals.Add(turn.MultiplyVector(other.normals[i]).normalized);
                colors.Add(new Color(color.r*shade,color.g*shade,color.b*shade,color.a));
                uvs.Add(other.uvs[i]+shift);
            }
            foreach(int index in other.triangles) triangles.Add(index+start);
        }

        // Paints everything that was added after the given point.
        public void Dye(int from,Color tint)
        {
            for(int i=from;i<colors.Count;i++) colors[i]=new Color(colors[i].r*tint.r,colors[i].g*tint.g,colors[i].b*tint.b,colors[i].a);
        }
        // A tube with a changing radius, such as a trunk, a branch or a finger.
        public void Tube(Vector3 from,Vector3 to,float start,float end,int sides,Color bottom,Color top)
        {
            var axis=(to-from).normalized;
            var across=Vector3.Cross(axis,Mathf.Abs(axis.y)>.9f?Vector3.right:Vector3.up).normalized;
            var other=Vector3.Cross(axis,across);
            float length=(to-from).magnitude;
            int first=points.Count;
            for(int i=0;i<=sides;i++)
            {
                float a=i*2*Mathf.PI/sides;
                var dir=across*Mathf.Cos(a)+other*Mathf.Sin(a);
                Add(from+dir*start,dir,bottom,new Vector2(0,a*start));
                Add(to+dir*end,dir,top,new Vector2(length,a*start));
            }
            for(int i=0;i<sides;i++) Quad(first+i*2,first+i*2+1,first+i*2+2,first+i*2+3);
        }

        // A shape turned on a lathe around a line. Rings carry the distance along it, the radius
        // and the colour. The same ring given twice makes a sharp edge or a clean change of colour.
        public void Lathe(Vector3 from,Vector3 axis,int sides,params (float at,float radius,Color color)[] rings)
        {
            axis=axis.normalized;
            var across=Vector3.Cross(axis,Mathf.Abs(axis.y)>.9f?Vector3.right:Vector3.up).normalized;
            var other=Vector3.Cross(axis,across);
            bool Same(int a,int b) => Mathf.Abs(rings[a].at-rings[b].at)+Mathf.Abs(rings[a].radius-rings[b].radius)<1e-5f;
            int first=points.Count, last=rings.Length-1;
            for(int i=0;i<=last;i++)
            {
                int before=i>0 && !Same(i-1,i)?i-1:i, after=i<last && !Same(i,i+1)?i+1:i;
                // At a clean change of colour the surface stays smooth: look past the twin ring.
                if(before==i && i>1 && Same(i-1,i) && Smooth(i-2,i-1,i,after)) before=i-2;
                if(after==i && i<last-1 && Same(i,i+1) && Smooth(before,i,i+1,i+2)) after=i+2;
                float along=rings[after].at-rings[before].at, grow=rings[after].radius-rings[before].radius;
                for(int j=0;j<=sides;j++)
                {
                    float a=j*2*Mathf.PI/sides;
                    var dir=across*Mathf.Cos(a)+other*Mathf.Sin(a);
                    Add(from+axis*rings[i].at+dir*rings[i].radius,(dir*along-axis*grow).normalized,rings[i].color,
                        new Vector2(rings[i].at,a*rings[i].radius));
                }
            }
            bool Smooth(int a,int b,int c,int d)
            {
                if(b==a || d==c) return false;
                var one=new Vector2(rings[b].at-rings[a].at,rings[b].radius-rings[a].radius);
                var two=new Vector2(rings[d].at-rings[c].at,rings[d].radius-rings[c].radius);
                return one.x*two.x+one.y*two.y>.8f*Mathf.Sqrt((one.x*one.x+one.y*one.y)*(two.x*two.x+two.y*two.y));
            }
            for(int i=0;i<last;i++)
            {
                if(Same(i,i+1)) continue;
                for(int j=0;j<sides;j++)
                {
                    int o=first+i*(sides+1)+j;
                    Quad(o,o+1,o+sides+1,o+sides+2);
                }
            }
        }

        // A lumpy ball. Rows and columns set its detail, the bump changes its outline.
        public void Lump(Vector3 centre,Vector3 radius,int rows,int columns,Color low,Color high,float bump=0,float seed=0)
        {
            int first=points.Count;
            for(int j=0;j<=rows;j++) for(int i=0;i<=columns;i++)
            {
                float a=j*Mathf.PI/rows, b=(i%columns)*2*Mathf.PI/columns;
                var dir=new Vector3(Mathf.Sin(a)*Mathf.Cos(b),Mathf.Cos(a),Mathf.Sin(a)*Mathf.Sin(b));
                float r=1+bump*(Mathf.Sin(3*b+seed)*Mathf.Sin(a)+.7f*Mathf.Sin(5*a+2*b+seed*1.7f)*Mathf.Sin(a));
                var normal=new Vector3(dir.x/radius.x,dir.y/radius.y,dir.z/radius.z).normalized;
                Add(centre+Vector3.Scale(dir,radius)*r,normal,Color.Lerp(low,high,dir.y*.5f+.5f),
                    new Vector2(i*3f/columns,j*1.5f/rows));
            }
            for(int j=0;j<rows;j++) for(int i=0;i<columns;i++)
            {
                int o=first+j*(columns+1)+i, below=o+columns+1;
                if(j>0) Face(o,o+1,below);
                if(j<rows-1) Face(o+1,below+1,below);
            }
        }

        public Mesh Build(string title)
        {
            var mesh=new Mesh {name=title};
            if(points.Count>65000) mesh.indexFormat=IndexFormat.UInt32;
            mesh.vertices=points.ToArray();
            mesh.normals=normals.ToArray();
            mesh.colors=colors.ToArray();
            mesh.uv=uvs.ToArray();
            mesh.triangles=triangles.ToArray();
            mesh.RecalculateBounds();
            return mesh;
        }
    }
}
