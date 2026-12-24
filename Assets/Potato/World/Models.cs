using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace Potato
{
    // Dimensions are metres. Static scenery is merged by paint colour after construction.
    public sealed class Models
    {
        public const string Wood="AC6741", Oak="E4A75D", Dark="332F38", Milk="FFF0CD",
            Tin="668595", Pine="197566", Red="B84332", Gold="FFB52D", Blue="277689", Leaf="78A33D";
        readonly Dictionary<string,Material> palette = new Dictionary<string,Material>();
        readonly List<Mesh> customMeshes = new List<Mesh>();
        readonly Material paint;
        readonly Mesh stone, cube, drum, soft;
        readonly Font font;
        readonly Material signPaint;
        readonly List<Object> owned = new List<Object>();
        public readonly Transform scenery;
        public Models(Transform root, Material paint)
        {
            this.paint=paint;
            scenery=Group(root,"Otoczenie",Vector3.zero);
            font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            cube=Primitive(PrimitiveType.Cube);
            drum=Primitive(PrimitiveType.Cylinder);
            stone=Faceted();
            soft=Smooth();
            // The built-in font shader ignores depth, so every sign showed through walls,
            // hands and its own back face. This one is hidden by anything in front of it.
            var shader=Resources.Load<Shader>("Sign");
            if(shader && shader.isSupported)
            {
                signPaint=new Material(shader) {name="Napisy"};
                signPaint.mainTexture=font.material.mainTexture;
                owned.Add(signPaint);
                Font.textureRebuilt+=FontRebuilt;
            }
        }
        void FontRebuilt(Font changed)
        {
            if(changed==font && signPaint) signPaint.mainTexture=font.material.mainTexture;
        }
        // A rounded shape with gentle bumps for potatoes, hands and clouds.
        Mesh Smooth()
        {
            const int rows=9, columns=14;
            var v=new List<Vector3>();
            var t=new List<int>();
            for(int j=0;j<=rows;j++) for(int i=0;i<columns;i++)
            {
                float a=j*Mathf.PI/rows, b=i*2*Mathf.PI/columns;
                float bump=1+.045f*Mathf.Sin(3*b+1.3f)*Mathf.Sin(a)+.035f*Mathf.Sin(2*a+b);
                v.Add(new Vector3(Mathf.Sin(a)*Mathf.Cos(b),Mathf.Cos(a),Mathf.Sin(a)*Mathf.Sin(b))*(.5f*bump));
            }
            for(int j=0;j<rows;j++) for(int i=0;i<columns;i++)
            {
                int a=j*columns+i, b=j*columns+(i+1)%columns, c=a+columns, d=b+columns;
                if(j>0) { t.Add(a); t.Add(b); t.Add(c); }
                if(j<rows-1) { t.Add(b); t.Add(d); t.Add(c); }
            }
            // Give each pole one shared vertex, otherwise the cap gets uneven shading.
            for(int n=0;n<t.Count;n++)
                t[n]=t[n]<columns?0:t[n]>=rows*columns?rows*columns:t[n];
            for(int i=0;i<columns;i++)
            {
                v[i]=v[0];
                v[rows*columns+i]=v[rows*columns];
            }
            return Build("Obła bryła",v,t);
        }
        Mesh Build(string title,List<Vector3> v,List<int> t)
        {
            var mesh=new Mesh {name=title,vertices=v.ToArray(),triangles=t.ToArray()};
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            customMeshes.Add(mesh);
            return mesh;
        }
        // Six bushes of bent leaves. Both sides are modelled, so no special shader is needed.
        public Mesh Foliage(int leaves,float reach,float height,float width,float turn)
        {
            var v=new List<Vector3>();
            var t=new List<int>();
            void Side(Vector3 a,Vector3 b,Vector3 c)
            {
                t.Add(v.Count); t.Add(v.Count+1); t.Add(v.Count+2);
                v.Add(a); v.Add(b); v.Add(c);
                t.Add(v.Count); t.Add(v.Count+1); t.Add(v.Count+2);
                v.Add(a); v.Add(c); v.Add(b);
            }
            for(int plant=0;plant<6;plant++)
            {
                var root=new Vector3((plant%3-1)*.61f,0,plant<3?-.32f:.32f);
                for(int i=0;i<leaves;i++)
                {
                    float a=i*2.39996f+plant*1.1f+turn, k=(i+.5f)/leaves;
                    var dir=new Vector3(Mathf.Cos(a),0,Mathf.Sin(a));
                    var side=new Vector3(-dir.z,0,dir.x)*(width*(.72f+.28f*Mathf.Sin(i*1.7f)));
                    float r=reach*(1.08f-.62f*k), h=height*(.30f+.70f*k);
                    var heel=root+dir*(r*.12f)+Vector3.up*(h*.42f);
                    var middle=root+dir*(r*.62f)+Vector3.up*h;
                    var tip=root+dir*(r*1.12f)+Vector3.up*(h*.80f);
                    var sag=Vector3.up*(width*.24f);
                    Side(heel,middle,middle+side+sag);
                    Side(middle,tip,middle+side+sag);
                    Side(heel,middle-side+sag,middle);
                    Side(middle,middle-side+sag,tip);
                }
            }
            return Build("Liście",v,t);
        }
        // A flat, textured sheet. The caller paints pixels in world coordinates.
        public void Ground(Transform p,float x,float z,float w,float d,int size,System.Func<float,float,Color> paintAt)
        {
            var pixels=new Color32[size*size];
            for(int j=0;j<size;j++) for(int i=0;i<size;i++)
                pixels[j*size+i]=paintAt(x+((i+.5f)/size-.5f)*w,z+((j+.5f)/size-.5f)*d);
            var image=new Texture2D(size,size,TextureFormat.RGBA32,true) {name="Ziemia",wrapMode=TextureWrapMode.Clamp};
            image.SetPixels32(pixels);
            image.Apply(true,true);
            var mat=new Material(paint) {name="Ziemia"};
            mat.SetColor("_BaseColor",Color.white);
            mat.SetFloat("_Smoothness",.04f);
            mat.SetTexture("_BaseMap",image);
            var mesh=new Mesh {name="Ziemia",
                vertices=new[]{new Vector3(-w/2,0,-d/2),new Vector3(-w/2,0,d/2),new Vector3(w/2,0,d/2),new Vector3(w/2,0,-d/2)},
                normals=new[]{Vector3.up,Vector3.up,Vector3.up,Vector3.up},
                uv=new[]{new Vector2(0,0),new Vector2(0,1),new Vector2(1,1),new Vector2(1,0)},
                triangles=new[]{0,1,2,0,2,3}};
            mesh.RecalculateBounds();
            customMeshes.Add(mesh);
            owned.Add(image);
            owned.Add(mat);
            var tr=Group(p,"Ziemia",new Vector3(x,.004f,z));
            tr.gameObject.AddComponent<MeshFilter>().sharedMesh=mesh;
            tr.gameObject.AddComponent<MeshRenderer>().sharedMaterial=mat;
        }
        Mesh Primitive(PrimitiveType kind)
        {
            var obj=GameObject.CreatePrimitive(kind);
            var mesh=obj.GetComponent<MeshFilter>().sharedMesh;
            obj.SetActive(false);
            Object.Destroy(obj);
            return mesh;
        }
        Mesh Faceted()
        {
            var v=new List<Vector3>();
            var t=new List<int>();
            Vector3 Ring(int row,int i)
            {
                float a=(i+row*.5f)*Mathf.PI/4;
                float r=row==0||row==4?0:row==2?.5f:.39f;
                return new Vector3(Mathf.Cos(a)*r, (row-2)*(row==2?0:r==0?.25f:.31f), Mathf.Sin(a)*r);
            }
            void Tri(Vector3 a,Vector3 b,Vector3 c)
            {
                if (Vector3.Dot(Vector3.Cross(b-a,c-a),a)<0) (b,c)=(c,b);
                t.Add(v.Count); t.Add(v.Count+1); t.Add(v.Count+2);
                v.Add(a);v.Add(b);v.Add(c);
            }
            for(int j=0;j<4;j++) for(int i=0;i<8;i++)
            {
                var a=Ring(j,i); var b=Ring(j,i+1); var c=Ring(j+1,i); var d=Ring(j+1,i+1);
                if (j!=0) Tri(a,b,c);
                if (j!=3) Tri(c,b,d);
            }
            Mesh m=new Mesh {name="Bryła",vertices=v.ToArray(),triangles=t.ToArray()};
            m.RecalculateNormals();
            customMeshes.Add(m);
            return m;
        }
        public static Color Hex(string hex)
        {
            uint rgba=System.Convert.ToUInt32(hex,16);
            if(hex.Length==6) rgba=(rgba<<8)|255;
            return new Color32((byte)(rgba>>24),(byte)(rgba>>16),(byte)(rgba>>8),(byte)rgba);
        }
        public Material Paint(string color)
        {
            if (palette.TryGetValue(color,out var mat)) return mat;
            mat=new Material(paint){name=color};
            mat.SetColor("_BaseColor",Hex(color));
            mat.SetFloat("_Smoothness",.13f);
            palette.Add(color,mat);
            return mat;
        }
        public Transform Group(Transform parent,string title,Vector3 at)
        {
            var tr=new GameObject(title).transform;
            tr.SetParent(parent,false);
            tr.localPosition=at;
            return tr;
        }
        Transform Shape(Transform p,Mesh mesh,Vector3 pos, Vector3 size,string color)
        {
            var tr=Group(p,mesh.name,pos);
            tr.localScale=size;
            tr.gameObject.AddComponent<MeshFilter>().sharedMesh=mesh;
            tr.gameObject.AddComponent<MeshRenderer>().sharedMaterial=Paint(color);
            return tr;
        }
        public Transform Box(Transform p,float x,float y,float z,float w,float h,float d,string color,float roll=0)
        {
            var tr=Shape(p,cube,new Vector3(x,y,z),new Vector3(w,h,d),color);
            if(roll!=0) tr.localRotation=Quaternion.Euler(0,0,roll);
            return tr;
        }
        public Transform Round(Transform p,float x,float y,float z,float w,float h,float d,string color)
            => Shape(p,stone,new Vector3(x,y,z),new Vector3(w,h,d),color);
        public Transform Soft(Transform p,float x,float y,float z,float w,float h,float d,string color)
            => Shape(p,soft,new Vector3(x,y,z),new Vector3(w,h,d),color);
        // A limb between two points, used for sleeves.
        public Transform Limb(Transform p,Vector3 from,Vector3 to,float width,string color)
        {
            var tr=Shape(p,drum,(from+to)*.5f,new Vector3(width,(to-from).magnitude*.5f,width),color);
            tr.localRotation=Quaternion.LookRotation(to-from)*Quaternion.Euler(90,0,0);
            return tr;
        }
        public Transform Can(Transform p,float x,float y,float z,float w,float h,string color)
            => Shape(p,drum,new Vector3(x,y,z),new Vector3(w,h*.5f,w),color);
        public TextMesh Sign(Transform p,string label,float x,float y,float z,float size,string color=Milk)
        {
            var root=Group(p,label,new Vector3(x,y,z));
            var text=root.gameObject.AddComponent<TextMesh>();
            text.font=font;
            text.fontSize=64;
            text.characterSize=size*.18f;
            text.alignment=TextAlignment.Center;
            text.anchor=TextAnchor.MiddleCenter;
            text.fontStyle=FontStyle.Bold;
            text.color=Hex(color);
            text.text=label;
            var render=root.GetComponent<MeshRenderer>();
            render.sharedMaterial=signPaint?signPaint:font.material;
            render.shadowCastingMode=ShadowCastingMode.Off;
            render.receiveShadows=false;
            return text;
        }
        public void Merge()
        {
            var groups=new Dictionary<Material,List<CombineInstance>>();
            foreach(var mf in scenery.GetComponentsInChildren<MeshFilter>())
            {
                var mr=mf.GetComponent<MeshRenderer>();
                if (!mr || !mf.sharedMesh || !mr.sharedMaterial || mf.GetComponent<TextMesh>()) continue;
                if(!groups.TryGetValue(mr.sharedMaterial,out var items))
                    groups[mr.sharedMaterial]=items=new List<CombineInstance>();
                items.Add(new CombineInstance {mesh=mf.sharedMesh,transform=scenery.worldToLocalMatrix*mf.transform.localToWorldMatrix});
                mr.enabled=false;
                Object.Destroy(mr); Object.Destroy(mf);
            }
            foreach(var pair in groups)
            {
                var m=new Mesh {indexFormat=IndexFormat.UInt32, name="Otoczenie "+pair.Key.name};
                m.CombineMeshes(pair.Value.ToArray());
                customMeshes.Add(m);
                Shape(scenery,m,Vector3.zero,Vector3.one,pair.Key==paint?"A75A32":pair.Key.name);
            }
        }
        public void Dispose()
        {
            Font.textureRebuilt-=FontRebuilt;
            foreach(var item in owned) Object.Destroy(item);
            foreach(var m in palette.Values) Object.Destroy(m);
            foreach(var m in customMeshes) Object.Destroy(m);
        }
    }
}
