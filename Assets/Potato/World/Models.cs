using System.Collections.Generic;
using UnityEngine;
using static Potato.Words;
using UnityEngine.Rendering;

namespace Potato
{
    // Dimensions are metres. Static scenery is merged by paint colour after construction.
    public sealed partial class Models
    {
        public const string Wood="AC6741", Oak="E4A75D", Dark="332F38", Milk="FFF0CD",
            Tin="668595", Pine="197566", Red="B84332", Gold="FFB52D", Blue="277689", Leaf="78A33D";
        readonly Dictionary<string,Material> palette = new Dictionary<string,Material>();
        readonly List<Mesh> customMeshes = new List<Mesh>();
        readonly Material paint;
        readonly Mesh ball, soft;
        readonly Font font;
        readonly Material signPaint;
        readonly List<Object> owned = new List<Object>();
        public readonly Transform scenery;
        public Models(Transform root, Material paint)
        {
            this.paint=paint;
            scenery=Group(root,"Otoczenie",Vector3.zero);
            font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            PrepareFinishes();
            ball=Sphere("Kula",10,18,false);
            soft=Sphere("Obła bryła",12,18,true);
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
        public static Color Hex(string hex)
        {
            uint rgba=System.Convert.ToUInt32(hex,16);
            if(hex.Length==6) rgba=(rgba<<8)|255;
            return new Color32((byte)(rgba>>24),(byte)(rgba>>16),(byte)(rgba>>8),(byte)rgba);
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
            var tr=Shape(p,Block(w,h,d),new Vector3(x,y,z),new Vector3(w,h,d),color);
            if(roll!=0) tr.localRotation=Quaternion.Euler(0,0,roll);
            return tr;
        }
        public Transform Round(Transform p,float x,float y,float z,float w,float h,float d,string color)
            => Shape(p,ball,new Vector3(x,y,z),new Vector3(w,h,d),color);
        public Transform Soft(Transform p,float x,float y,float z,float w,float h,float d,string color)
            => Shape(p,soft,new Vector3(x,y,z),new Vector3(w,h,d),color);
        // A limb between two points, used for sleeves.
        public Transform Limb(Transform p,Vector3 from,Vector3 to,float width,string color)
        {
            float length=(to-from).magnitude;
            var tr=Shape(p,Drum(width,length),(from+to)*.5f,new Vector3(width,length*.5f,width),color);
            tr.localRotation=Quaternion.LookRotation(to-from)*Quaternion.Euler(90,0,0);
            return tr;
        }
        public Transform Can(Transform p,float x,float y,float z,float w,float h,string color)
            => Shape(p,Drum(w,h),new Vector3(x,y,z),new Vector3(w,h*.5f,w),color);
        // Any other mesh. Leaves, soil and water keep their own material.
        public Transform Piece(Transform p,Mesh mesh,Material material,Vector3 at,float turn=0,float size=1,bool shadow=true)
        {
            var tr=Group(p,mesh.name,at);
            tr.localRotation=Quaternion.Euler(0,turn,0);
            tr.localScale=Vector3.one*size;
            tr.gameObject.AddComponent<MeshFilter>().sharedMesh=mesh;
            var render=tr.gameObject.AddComponent<MeshRenderer>();
            render.sharedMaterial=material;
            if(!shadow) render.shadowCastingMode=ShadowCastingMode.Off;
            return tr;
        }
        // Signs with a fixed text. After a change of the language they are written again.
        readonly List<(TextMesh text,string label)> signs=new List<(TextMesh,string)>();
        public void Retell()
        {
            foreach(var sign in signs) if(sign.text && sign.label!="") sign.text.text=L(sign.label);
        }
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
            text.text=L(label);
            signs.Add((text,label));
            var render=root.GetComponent<MeshRenderer>();
            render.sharedMaterial=signPaint?signPaint:font.material;
            render.shadowCastingMode=ShadowCastingMode.Off;
            render.receiveShadows=false;
            return text;
        }
        // Writes on a sign in letters as large as fit in the given width, so a long number never
        // runs under the picture beside it.
        public static void Caption(TextMesh sign,string words,float size,float width)
        {
            float wide=0;
            foreach(char c in words) wide+=c==' '?.2f:c=='/'?.34f:c=='1'?.42f:c>='0' && c<='9'?.6f:c=='z' || c=='ł'?.5f:.7f;
            sign.text=words;
            sign.characterSize=.18f*Mathf.Min(size,width/(1.22f*Mathf.Max(.1f,wide)));
        }
        public static string Thousands(long n) => n.ToString("#,0",System.Globalization.CultureInfo.InvariantCulture).Replace(',',' ');
        // Every static piece gets its own slight tint and darkens near the ground, so rows
        // of planks do not look like one flat sheet.
        public void Merge()
        {
            var groups=new Dictionary<string,Sculpt>();
            var sources=new Dictionary<Mesh,Sculpt>();
            int piece=0;
            foreach(var mf in scenery.GetComponentsInChildren<MeshFilter>())
            {
                var mr=mf.GetComponent<MeshRenderer>();
                if (!mr || !mf.sharedMesh || !mr.sharedMaterial || mf.GetComponent<TextMesh>()) continue;
                string color=mr.sharedMaterial==paint?"A75A32":mr.sharedMaterial.name;
                if(!groups.TryGetValue(color,out var merged)) groups[color]=merged=new Sculpt();
                var mesh=mf.sharedMesh;
                // Boards of the crate prefab use the built-in cube.
                if(mr.sharedMaterial==paint)
                {
                    var size=mf.transform.localScale;
                    mesh=Block(size.x,size.y,size.z);
                }
                if(!sources.TryGetValue(mesh,out var source)) sources[mesh]=source=new Sculpt(mesh);
                piece++;
                float spread=Grainy(color)?.13f:.045f;
                float tint=1+(Hash(piece,17)-.5f)*2*spread;
                merged.Append(source,scenery.worldToLocalMatrix*mf.transform.localToWorldMatrix,tint,
                    new Vector2(Hash(piece,5)*7,Hash(piece,11)*7));
                mr.enabled=false;
                Object.Destroy(mr); Object.Destroy(mf);
            }
            foreach(var pair in groups)
                Shape(scenery,Own(pair.Value.Build("Otoczenie "+pair.Key)),Vector3.zero,Vector3.one,pair.Key);
        }
        // Joins the pieces of one moving part, one mesh for each colour.
        public Transform Weld(Transform part)
        {
            var groups=new Dictionary<Material,Sculpt>();
            foreach(var mf in part.GetComponentsInChildren<MeshFilter>())
            {
                var mr=mf.GetComponent<MeshRenderer>();
                if(!mr || !mf.sharedMesh || mf.GetComponent<TextMesh>()) continue;
                if(!groups.TryGetValue(mr.sharedMaterial,out var merged)) groups[mr.sharedMaterial]=merged=new Sculpt();
                merged.Append(new Sculpt(mf.sharedMesh),part.worldToLocalMatrix*mf.transform.localToWorldMatrix,1,Vector2.zero,false);
                mr.enabled=false;
                Object.Destroy(mr); Object.Destroy(mf);
            }
            foreach(var pair in groups) Piece(part,Own(pair.Value.Build(part.name)),pair.Key,Vector3.zero);
            return part;
        }
        // Joins small pieces into a single mesh with their colours painted on it. The grain of wood
        // and the shine of metal are lost, so this is for crumbs, bees and seed packets.
        public Transform Fuse(Transform part)
        {
            var s=new Sculpt();
            foreach(var mf in part.GetComponentsInChildren<MeshFilter>())
            {
                var mr=mf.GetComponent<MeshRenderer>();
                if(!mr || !mr.enabled || !mf.sharedMesh || mf.GetComponent<TextMesh>()) continue;
                int first=s.Count;
                s.Append(new Sculpt(mf.sharedMesh),part.worldToLocalMatrix*mf.transform.localToWorldMatrix,1,Vector2.zero,false);
                // Grain makes a surface darker, so without it the paint has to be darker by itself.
                var tint=Tone(mr.sharedMaterial.GetColor("_BaseColor"));
                s.Dye(first,mr.sharedMaterial.GetTexture("_BaseMap")?tint*.74f:tint);
                mr.enabled=false;
                Object.Destroy(mr); Object.Destroy(mf);
            }
            Piece(part,Own(s.Build(part.name)),ClayPaint,Vector3.zero);
            return part;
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
