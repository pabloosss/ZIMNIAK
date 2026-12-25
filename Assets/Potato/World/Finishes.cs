using System.Collections.Generic;
using UnityEngine;

namespace Potato
{
    // Materials: every paint colour gets a surface with its own grain, gloss and glow.
    public sealed partial class Models
    {
        enum Finish { Enamel, Wood, Metal, Soil, Tuber, Skin, Cloth, Glass, Glow }
        static readonly Dictionary<string,Finish> finishes=new Dictionary<string,Finish>();
        // The world uses calmer shades than the interface, which shares these names.
        static readonly Dictionary<string,string> calmer=new Dictionary<string,string>
        {
            {Wood,"9A6844"}, {Oak,"CF9C64"}, {Dark,"3A3740"}, {Milk,"F3E6CA"}, {Tin,"8699A5"},
            {Pine,"23766A"}, {Red,"B0443A"}, {Gold,"F2AE38"}, {Blue,"2F7A90"}
        };
        static Models()
        {
            void Set(Finish kind,params string[] colors) { foreach(var color in colors) finishes[color]=kind; }
            Set(Finish.Wood,Wood,Oak,"A75A32","805236","5A4135","71472E","684430","714933","BB7546","A9713F","9A6338",
                "6C5033","784E32","B98A5A","8C6239");
            Set(Finish.Metal,Tin,"A5CBD3","CAE4EA","5B6670");
            Set(Finish.Soil,"845132","966141","674231","493029","965434","5F3927","A16843","643723","8D9A4C","7F8F42",
                "755135","503122","74482B","C6A06B","9B9284","B3A998","7D776D","6E6A63","8C4133","A85A40","3F5A66");
            Set(Finish.Tuber,"B66B32","C4803A","E8AF59","FFE8A1","CB8537","D59244","CD8B42","FFCF5C");
            Set(Finish.Skin,"E58C6C","EBAB76","F0B27F","F4B886",
                "E9A270","EEAB77","F3B77F","E8A175","F2B282");
            Set(Finish.Cloth,"974548","EFE2C6","6F568F");
            Set(Finish.Glass,"70ACBA","71CAD0");
            Set(Finish.Glow,"FFFFBA","ADFF99","94F869","90ED7D","9BEC6C","8DF486","85E78F","6FDBF8","87DC76","FFE9A8","F2553D","F28C28");
        }
        static bool Grainy(string color) => finishes.TryGetValue(color,out var kind) && (kind==Finish.Wood || kind==Finish.Soil);

        public const string Lamp="FFFFBA", Window="70ACBA";
        Material sample, leafPaint, grassPaint;
        Texture2D wood, metal, soil, detail;

        void PrepareFinishes()
        {
            var shader=Resources.Load<Shader>("World");
            // Without the farm shader everything falls back to the standard URP material.
            sample=shader && shader.isSupported?new Material(shader):new Material(paint);
            sample.name="Wzór";
            owned.Add(sample);
            wood=Tile("Słoje",(u,v)=>
            {
                float bend=Wrapped(u*3,v*3,3,3)*.10f;
                float line=Wrapped(u*4,(v+bend)*46,4,46)*.6f+Wrapped(u*7+3,(v+bend)*90,7,90)*.4f;
                float broad=Wrapped(u*2+5,v*7,2,7);
                return .70f+.22f*line+.10f*broad;
            },false);
            metal=Tile("Blacha",(u,v)=>.88f+.07f*Wrapped(u*5,v*110,5,110)+.05f*Wrapped(u*6,v*6,6,6),false);
            soil=Tile("Grudki",(u,v)=>.66f+.2f*Wrapped(u*22,v*22,22,22)+.16f*Wrapped(u*60,v*60,60,60)+.05f*Wrapped(u*5,v*5,5,5),false);
            // Centred on one half: the shader multiplies two scales of it.
            detail=Tile("Podłoże",(u,v)=>.5f+.17f*(Wrapped(u*30,v*30,30,30)-.5f)+.17f*(Wrapped(u*74,v*74,74,74)-.5f)+
                .14f*(Wrapped(u*8,v*8,8,8)-.5f)-.10f*Mathf.Clamp01((Wrapped(u*17+4,v*17,17,17)-.74f)*5),true);
        }

        Texture2D Tile(string title,System.Func<float,float,float> value,bool linear)
        {
            const int size=256;
            var pixels=new Color32[size*size];
            for(int j=0;j<size;j++) for(int i=0;i<size;i++)
            {
                byte b=(byte)(Mathf.Clamp01(value((i+.5f)/size,(j+.5f)/size))*255);
                pixels[j*size+i]=new Color32(b,b,b,255);
            }
            var image=new Texture2D(size,size,TextureFormat.RGBA32,true,linear) {name=title,wrapMode=TextureWrapMode.Repeat,anisoLevel=6};
            image.SetPixels32(pixels);
            image.Apply(true,true);
            owned.Add(image);
            return image;
        }
        static float Hash(int x,int y)
        {
            unchecked
            {
                uint h=(uint)(x*374761393+y*668265263);
                h=(h^(h>>13))*1274126177;
                return ((h^(h>>16))&0xffff)/65535f;
            }
        }
        // Smooth noise that repeats after the given number of cells.
        static float Wrapped(float x,float y,int across,int down)
        {
            int i=Mathf.FloorToInt(x), j=Mathf.FloorToInt(y);
            float u=x-i, v=y-j;
            u*=u*(3-2*u); v*=v*(3-2*v);
            int Wrap(int n,int size) => (n%size+size)%size;
            float At(int a,int b) => Hash(Wrap(a,across)+across*31,Wrap(b,down)+down*17);
            return Mathf.Lerp(Mathf.Lerp(At(i,j),At(i+1,j),u),Mathf.Lerp(At(i,j+1),At(i+1,j+1),u),v);
        }

        // Vertex colours reach the shader unconverted, unlike colours of materials.
        public static Color Tone(string hex) => Tone(Hex(hex));
        public static Color Tone(Color color) => QualitySettings.activeColorSpace==ColorSpace.Linear?color.linear:color;
        public static Color Fade(Color color,float light,float freedom=0) =>
            new Color(color.r*light,color.g*light,color.b*light,freedom);

        public Material Paint(string color)
        {
            if (palette.TryGetValue(color,out var mat)) return mat;
            finishes.TryGetValue(color,out var kind);
            mat=new Material(sample){name=color};
            var tint=Hex(calmer.TryGetValue(color,out var calm)?calm:color);
            float gloss=kind==Finish.Wood?.2f:kind==Finish.Metal?.58f:kind==Finish.Soil?.04f:kind==Finish.Tuber || kind==Finish.Skin?.28f:
                kind==Finish.Cloth?.1f:kind==Finish.Glass?.9f:.42f;
            var grain=kind==Finish.Wood?wood:kind==Finish.Metal?metal:kind==Finish.Soil || kind==Finish.Tuber?soil:null;
            // The grain only darkens, so lift the paint by the same amount.
            if(grain) tint*=kind==Finish.Metal?1.06f:1.12f;
            tint.a=1;
            mat.SetColor("_BaseColor",tint);
            mat.SetFloat("_Smoothness",gloss);
            mat.SetFloat("_Metallic",kind==Finish.Metal?.35f:0);
            if(grain) mat.SetTexture("_BaseMap",grain);
            if(kind==Finish.Skin) mat.SetFloat("_Leaf",.25f);
            if(kind==Finish.Glow) SetGlow(mat,color,.9f);
            palette.Add(color,mat);
            return mat;
        }
        static void SetGlow(Material material,string color,float power)
        {
            material.EnableKeyword("_EMISSION");
            material.SetColor("_EmissionColor",Hex(color)*power);
        }
        public void Glow(string paintColor,string light,float power) => SetGlow(Paint(paintColor),light,power);

        // Outlines around every blade of grass would only be noise, and cost as much as the grass.
        static void NoInk(Material mat)
        {
            mat.SetFloat("_Ink",0);
            mat.SetShaderPassEnabled("SRPDefaultUnlit",false);
        }
        // Leaves take their colour from the mesh and are drawn from both sides.
        Material Leafy(string title,float wind,float through)
        {
            var mat=new Material(sample) {name=title};
            mat.SetColor("_BaseColor",Color.white);
            mat.SetFloat("_Smoothness",.12f);
            mat.SetFloat("_Cull",0);
            mat.SetFloat("_Wind",wind);
            mat.SetFloat("_Leaf",through);
            NoInk(mat);
            owned.Add(mat);
            return mat;
        }
        public Material LeafPaint => leafPaint?leafPaint:leafPaint=Leafy("Liście",.07f,.8f);
        public Material GrassPaint => grassPaint?grassPaint:grassPaint=Leafy("Trawa",.075f,.7f);
        Material solidPaint, clayPaint, cropPaint;
        // Thick leaves of the crop: colour from the mesh, wind, and an ink line, unlike other plants.
        public Material CropPaint
        {
            get
            {
                if(cropPaint) return cropPaint;
                cropPaint=new Material(sample) {name="Plon"};
                cropPaint.SetColor("_BaseColor",Color.white);
                cropPaint.SetFloat("_Smoothness",.3f);
                cropPaint.SetFloat("_Wind",.035f);
                cropPaint.SetFloat("_Leaf",.4f);
                owned.Add(cropPaint);
                return cropPaint;
            }
        }
        // Colour from the mesh with a little gloss, for gloves, tools and figures.
        public Material ClayPaint
        {
            get
            {
                if(clayPaint) return clayPaint;
                clayPaint=new Material(sample) {name="Glina"};
                clayPaint.SetColor("_BaseColor",Color.white);
                clayPaint.SetFloat("_Smoothness",.46f);
                owned.Add(clayPaint);
                return clayPaint;
            }
        }
        // Colour from the mesh, without wind.
        public Material MeshPaint
        {
            get
            {
                if(solidPaint) return solidPaint;
                solidPaint=new Material(sample) {name="Kolor siatki"};
                solidPaint.SetColor("_BaseColor",new Color(1.12f,1.12f,1.12f));
                solidPaint.SetFloat("_Smoothness",.06f);
                solidPaint.SetTexture("_BaseMap",soil);
                owned.Add(solidPaint);
                return solidPaint;
            }
        }
        public Material Special(string shaderName,string fallback)
        {
            var shader=Resources.Load<Shader>(shaderName);
            if(!shader || !shader.isSupported) return fallback==null?null:Paint(fallback);
            var mat=new Material(shader) {name=shaderName};
            owned.Add(mat);
            return mat;
        }
        // A flat sheet or a shaped terrain painted in world coordinates. A map holds numbers for
        // the shader instead of colours.
        public Material Land(string title,int size,float x,float z,float w,float d,System.Func<float,float,Color> paintAt,bool map=false)
        {
            var pixels=new Color32[size*size];
            System.Threading.Tasks.Parallel.For(0,size,j =>
            {
                for(int i=0;i<size;i++) pixels[j*size+i]=paintAt(x+((i+.5f)/size-.5f)*w,z+((j+.5f)/size-.5f)*d);
            });
            var image=new Texture2D(size,size,TextureFormat.RGBA32,true,map) {name=title,wrapMode=TextureWrapMode.Clamp,anisoLevel=8};
            image.SetPixels32(pixels);
            image.Apply(true,true);
            var mat=new Material(sample) {name=title};
            mat.SetColor("_BaseColor",Color.white);
            mat.SetFloat("_Smoothness",.03f);
            mat.SetTexture("_BaseMap",image);
            mat.SetTexture("_DetailMap",detail);
            mat.SetFloat("_Detail",.28f);
            NoInk(mat);
            owned.Add(image);
            owned.Add(mat);
            return mat;
        }
        public Mesh Own(Mesh mesh)
        {
            customMeshes.Add(mesh);
            return mesh;
        }
    }
}
