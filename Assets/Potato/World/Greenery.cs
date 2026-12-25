using System.Collections.Generic;
using UnityEngine;

namespace Potato
{
    // Plants are built from single leaves. Normals follow the whole crown rather than each
    // leaf, so a tree is shaded as one soft shape.
    public sealed partial class Models
    {
        public enum Wild { Oak, Birch, Spruce, Apple, Bush }
        readonly Dictionary<int,(Mesh wood,Mesh leaves)> trees=new Dictionary<int,(Mesh,Mesh)>();

        static float Between(System.Random dice,float low,float high) => low+(high-low)*(float)dice.NextDouble();
        static Vector3 Direction(System.Random dice)
        {
            float y=Between(dice,-1,1), a=Between(dice,0,2*Mathf.PI), r=Mathf.Sqrt(1-y*y);
            return new Vector3(r*Mathf.Cos(a),y,r*Mathf.Sin(a));
        }

        // A pointed leaf folded along its middle.
        static void Leaflet(Sculpt s,Vector3 heel,Vector3 along,Vector3 side,Vector3 normal,Color low,Color high)
        {
            var middle=heel+along*.5f-normal*(along.magnitude*.06f);
            int a=s.Add(heel,normal,low), l=s.Add(middle-side,(normal-side.normalized*.35f).normalized,high),
                r=s.Add(middle+side,(normal+side.normalized*.35f).normalized,high), t=s.Add(heel+along,normal,high);
            s.Triangle(a,l,t);
            s.Triangle(a,t,r);
        }

        void Crown(Sculpt s,System.Random dice,List<Vector4> blobs,int count,float leaf,Color low,Color high,float sway)
        {
            float bottom=99, top=-99;
            var centre=Vector3.zero;
            foreach(var b in blobs)
            {
                bottom=Mathf.Min(bottom,b.y-b.w); top=Mathf.Max(top,b.y+b.w);
                centre+=(Vector3)b/blobs.Count;
                // A dark core closes the gaps between leaves.
                s.Lump(b,Vector3.one*(b.w*.84f),6,9,Fade(low,.6f,sway*.7f),Fade(Color.Lerp(low,high,.3f),1,sway*.7f),.06f,b.x);
            }
            float total=0;
            foreach(var b in blobs) total+=b.w*b.w;
            foreach(var b in blobs)
            {
                int share=Mathf.RoundToInt(count*b.w*b.w/total);
                for(int i=0;i<share;i++)
                {
                    var dir=Direction(dice);
                    var p=(Vector3)b+dir*(b.w*Between(dice,.80f,1.04f));
                    bool hidden=false;
                    foreach(var other in blobs)
                        if(other!=b && (p-(Vector3)other).sqrMagnitude<other.w*other.w*.62f) hidden=true;
                    if(hidden) continue;
                    var normal=(dir*.8f+(p-centre).normalized*.5f+Vector3.up*.25f).normalized;
                    var along=(Direction(dice)+Vector3.down*.35f+dir*.45f).normalized;
                    var side=Vector3.Cross(along,(normal+Direction(dice)*.5f).normalized).normalized;
                    float size=leaf*Between(dice,.75f,1.3f);
                    float light=.18f+.62f*Mathf.InverseLerp(bottom,top,p.y)+.22f*dir.y+Between(dice,-.13f,.16f);
                    var tint=Color.LerpUnclamped(low,high,Mathf.Clamp(light,-.1f,1.15f));
                    Leaflet(s,p-along*(size*.5f),along*size,side*(size*.34f),normal,Fade(tint,.82f,sway),Fade(tint,1,sway));
                }
            }
        }

        (Mesh wood,Mesh leaves) Grow(Wild kind,int form)
        {
            int key=(int)kind*10+form;
            if(trees.TryGetValue(key,out var made)) return made;
            var dice=new System.Random(700+key*13);
            var trunk=new Sculpt();
            // Forms from three up are the same trees with fewer, larger leaves for the distance.
            bool far=form>=3;
            form%=3;
            float Leaf(float size) => far?size*1.75f:size;
            int Leaves(int count) => far?count/4:count;
            var crown=new Sculpt();
            var blobs=new List<Vector4>();
            Color dark=Tone(kind==Wild.Birch?"B9B4A6":"5C4230"), pale=Tone(kind==Wild.Birch?"E9E4D6":"8A6647");
            Vector3 Bend(float y) => new Vector3(.16f*Mathf.Sin(y*.9f+form),y,.13f*Mathf.Sin(y*.7f+form*2));
            void Trunk(float height,float girth,int pieces)
            {
                for(int i=0;i<pieces;i++)
                {
                    float a=(float)i/pieces, b=(i+1f)/pieces;
                    float Width(float t) => girth*(1-.62f*t)*(1+.75f*Mathf.Pow(1-t,9));
                    trunk.Tube(Bend(height*a)-Bend(0),Bend(height*b)-Bend(0),Width(a),Width(b),9,
                        Fade(Color.Lerp(dark,pale,a),1),Fade(Color.Lerp(dark,pale,b),1));
                }
            }
            void Branch(float y,float angle,float reach,float rise,float girth)
            {
                var from=Bend(y)-Bend(0);
                var to=from+new Vector3(Mathf.Cos(angle)*reach,rise,Mathf.Sin(angle)*reach);
                trunk.Tube(from,to,girth,girth*.45f,6,Fade(dark,1),Fade(pale,1));
            }
            switch(kind)
            {
                case Wild.Oak:
                    Trunk(3.1f,.24f,5);
                    blobs.Add(new Vector4(0,4.35f,0,1.5f));
                    for(int i=0;i<5;i++)
                    {
                        float a=i*1.257f+form, r=Between(dice,1.05f,1.35f), y=Between(dice,3.2f,3.9f);
                        blobs.Add(new Vector4(Mathf.Cos(a)*r,y,Mathf.Sin(a)*r,Between(dice,.95f,1.25f)));
                        Branch(2.1f,a,r*.9f,y-2.2f,.10f);
                    }
                    blobs.Add(new Vector4(.35f,5.25f,-.2f,.95f));
                    Crown(crown,dice,blobs,Leaves(2300),Leaf(.3f),Tone(form==1?"2F5F2C":"34652A"),Tone(form==1?"92B548":"86AE45"),.55f);
                    break;
                case Wild.Birch:
                    Trunk(4.6f,.13f,6);
                    for(int i=0;i<7;i++)
                        trunk.Tube(Bend(.5f+i*.52f)-Bend(0),Bend(.56f+i*.52f)-Bend(0),.13f*(1-.075f*i)*1.03f,.13f*(1-.075f*i)*1.03f,7,Tone("3B3531"),Tone("3B3531"));
                    for(int i=0;i<7;i++)
                    {
                        float a=i*2.4f+form, y=2.7f+i*.5f, r=.62f-.05f*i;
                        blobs.Add(new Vector4(Mathf.Cos(a)*r,y,Mathf.Sin(a)*r,.92f-.06f*i));
                        Branch(y-.7f,a,r,.6f,.04f);
                    }
                    Crown(crown,dice,blobs,Leaves(1500),Leaf(.23f),Tone("5D8430"),Tone("BFCB5A"),.8f);
                    break;
                case Wild.Spruce:
                    Trunk(5.4f,.17f,4);
                    // Rows of drooping boughs, wide below and short at the top.
                    Color deep=Tone("21483A"), tip=Tone("5F8F56");
                    for(int row=0;row<13;row++)
                    {
                        float k=row/12f, y=.75f+4.9f*k, reach=Mathf.Lerp(1.65f,.22f,Mathf.Pow(k,.85f));
                        int boughs=Mathf.RoundToInt(Mathf.Lerp(17,6,k));
                        for(int i=0;i<boughs;i++)
                        {
                            float a=(i+row*.5f)*2*Mathf.PI/boughs+Between(dice,-.12f,.12f), r=reach*Between(dice,.86f,1.12f);
                            var dir=new Vector3(Mathf.Cos(a),0,Mathf.Sin(a));
                            var side=new Vector3(-dir.z,0,dir.x);
                            var heel=new Vector3(0,y+.18f,0)+dir*.05f;
                            var normal=(dir*.75f+Vector3.up*.65f).normalized;
                            var c=Color.Lerp(deep,tip,.12f+.5f*k+Between(dice,0,.25f));
                            Leaflet(crown,heel,dir*r+Vector3.down*(r*.42f),side*(r*.27f+.05f),normal,Fade(deep,.6f,.05f),Fade(c,1,.3f));
                            // A second, shorter layer keeps the tree from looking thin.
                            Leaflet(crown,heel+Vector3.up*.16f,dir*(r*.72f)+side*(r*.2f)+Vector3.down*(r*.22f),side*(r*.2f+.04f),normal,Fade(deep,.7f,.05f),Fade(c,1.12f,.25f));
                        }
                    }
                    Leaflet(crown,new Vector3(0,5.45f,0),Vector3.up*.6f,Vector3.right*.1f,Vector3.up,Fade(deep,1,.2f),Fade(tip,1,.4f));
                    break;
                case Wild.Apple:
                    Trunk(1.5f,.12f,4);
                    for(int i=0;i<4;i++)
                    {
                        float a=i*1.571f+form*.7f;
                        blobs.Add(new Vector4(Mathf.Cos(a)*.62f,Between(dice,1.85f,2.1f),Mathf.Sin(a)*.62f,.78f));
                        Branch(.95f,a,.6f,.85f,.055f);
                    }
                    blobs.Add(new Vector4(0,2.55f,0,.86f));
                    Crown(crown,dice,blobs,Leaves(1500),Leaf(.19f),Tone("3F6E2C"),Tone("A3BE4E"),.5f);
                    for(int i=0;i<26;i++)
                    {
                        var b=blobs[dice.Next(blobs.Count)];
                        var dir=Direction(dice);
                        dir.y=-Mathf.Abs(dir.y)*.5f+.1f;
                        var red=Tone(i%4==0?"E8B33B":"C9382F");
                        crown.Lump((Vector3)b+dir.normalized*(b.w*1.02f),Vector3.one*.075f,5,7,Fade(red,.75f,.5f),Fade(red,1.1f,.5f));
                    }
                    break;
            }
            if(kind==Wild.Bush)
            {
                for(int i=0;i<4;i++)
                    blobs.Add(new Vector4(Mathf.Cos(i*1.7f+form)*.42f*(i%4),.34f+.16f*(i%2),Mathf.Sin(i*1.7f+form)*.3f,.52f-.05f*i));
                Crown(crown,dice,blobs,520,.17f,Tone("36632B"),Tone(form==1?"A9BC4B":"8BB148"),.45f);
            }
            made=(Own(trunk.Build("Pień "+kind)),Own(crown.Build("Korona "+kind)));
            trees.Add(key,made);
            return made;
        }
        public void Tree(Transform p,Wild kind,int form,float x,float z,float size,float turn)
        {
            var shape=Grow(kind,form);
            Piece(p,shape.wood,MeshPaint,new Vector3(x,-.03f,z),turn,size);
            Piece(p,shape.leaves,LeafPaint,new Vector3(x,-.03f,z),turn,size);
        }

        public void Bush(Transform p,int form,float x,float z,float size,float turn) =>
            Piece(p,Grow(Wild.Bush,form).leaves,LeafPaint,new Vector3(x,0,z),turn,size);

        // Simple trees for the hills. Hundreds of them share one mesh.
        public static void FarTree(Sculpt s,Vector3 at,float size,bool needles,Color low,Color high)
        {
            if(!needles)
            {
                s.Lump(at+Vector3.up*(size*.62f),new Vector3(size*.42f,size*.5f,size*.42f),5,7,Fade(low,.7f),high,.12f,at.x);
                return;
            }
            for(int k=0;k<3;k++)
            {
                float y=size*(.12f+k*.27f), r=size*(.27f-k*.065f);
                int tip=s.Add(at+Vector3.up*(y+size*.42f),Vector3.up,high), first=s.Count;
                for(int i=0;i<=6;i++)
                {
                    float a=i*Mathf.PI/3;
                    var dir=new Vector3(Mathf.Cos(a),0,Mathf.Sin(a));
                    s.Add(at+dir*r+Vector3.up*y,(dir+Vector3.up*.5f).normalized,Fade(low,.8f));
                }
                for(int i=0;i<6;i++) s.Face(tip,first+i,first+i+1);
            }
        }

        // Narrow bent blades. The root takes the colour of the ground beneath.
        public static void Tuft(Sculpt s,System.Random dice,float x,float z,int blades,float height,float width,Color root,Color tip)
        {
            for(int i=0;i<blades;i++)
            {
                float a=Between(dice,0,2*Mathf.PI), lean=Between(dice,.15f,.6f), h=height*Between(dice,.6f,1.25f);
                var dir=new Vector3(Mathf.Cos(a),0,Mathf.Sin(a));
                var side=new Vector3(-dir.z,0,dir.x)*(width*Between(dice,.7f,1.2f));
                var foot=new Vector3(x+Between(dice,-.09f,.09f),0,z+Between(dice,-.09f,.09f));
                var middle=foot+dir*(h*lean*.35f)+Vector3.up*(h*.6f);
                var end=foot+dir*(h*lean)+Vector3.up*h;
                var normal=(Vector3.up+dir*.35f).normalized;
                var mix=Color.Lerp(root,tip,Between(dice,.35f,.65f));
                int l=s.Add(foot-side,Vector3.up,Fade(root,.86f)), r=s.Add(foot+side,Vector3.up,Fade(root,.86f)),
                    ml=s.Add(middle-side*.7f,normal,Fade(mix,1,.35f)), mr=s.Add(middle+side*.7f,normal,Fade(mix,1,.35f)),
                    t=s.Add(end,normal,Fade(tip,Between(dice,.9f,1.12f),1));
                s.Triangle(l,ml,r); s.Triangle(ml,mr,r); s.Triangle(ml,t,mr);
            }
        }
        // A stalk with a ring of petals around a yellow eye.
        public static void Blossom(Sculpt s,Vector3 foot,float height,float size,int petals,Color petal,Color eye,Vector3 facing,float sway=1,bool stalk=true)
        {
            facing=facing.normalized;
            var head=foot+Vector3.up*height;
            var across=Vector3.Cross(facing,Mathf.Abs(facing.x)>.9f?Vector3.forward:Vector3.right).normalized;
            var other=Vector3.Cross(facing,across);
            if(stalk)
            {
                var green=Tone("5E8A3B");
                var side=across*.007f;
                int a=s.Add(foot-side,Vector3.up,Fade(green,.8f)), b=s.Add(foot+side,Vector3.up,Fade(green,.8f)), c=s.Add(head,Vector3.up,Fade(green,1,sway));
                s.Triangle(a,c,b);
            }
            for(int i=0;i<petals;i++)
            {
                float a=i*2*Mathf.PI/petals;
                var dir=across*Mathf.Cos(a)+other*Mathf.Sin(a);
                var side=(other*Mathf.Cos(a)-across*Mathf.Sin(a))*(size*1.5f/petals);
                int h=s.Add(head,facing,Fade(petal,.8f,sway)), l=s.Add(head+dir*(size*.6f)-side+facing*(size*.14f),facing,Fade(petal,1,sway)),
                    t=s.Add(head+dir*size+facing*(size*.05f),facing,Fade(petal,1.05f,sway)), r=s.Add(head+dir*(size*.6f)+side+facing*(size*.14f),facing,Fade(petal,1,sway));
                s.Triangle(h,l,t); s.Triangle(h,t,r);
            }
            s.Lump(head+facing*(size*.08f),Vector3.one*(size*.27f),4,6,Fade(eye,.8f,sway),Fade(eye,1.1f,sway));
        }

        // Six potato bushes: arched stalks with pairs of leaflets that grow towards the tip.
        public Mesh Foliage(int stalks,float reach,float height,float leaf,float turn,string low,string high)
        {
            var s=new Sculpt();
            var dice=new System.Random(41+stalks);
            Color dark=Tone(low), bright=Tone(high);
            for(int plant=0;plant<6;plant++)
            {
                var root=new Vector3((plant%3-1)*.61f,0,plant<3?-.32f:.32f);
                for(int i=0;i<stalks;i++)
                {
                    float a=i*2.39996f+plant*1.1f+turn, k=(i+.5f)/stalks;
                    var dir=new Vector3(Mathf.Cos(a),0,Mathf.Sin(a));
                    var side=new Vector3(-dir.z,0,dir.x);
                    float r=reach*(1.06f-.6f*k)*Between(dice,.88f,1.12f), h=height*(.38f+.62f*k);
                    Vector3 Arc(float t) => root+dir*(r*t)+Vector3.up*(h*(1.75f*t-.95f*t*t)+.02f);
                    var tone=Color.Lerp(dark,bright,.15f+.55f*k+Between(dice,0,.28f));
                    // The stalk itself, then leaflets in pairs and one at the end.
                    int b0=s.Add(Arc(0)-side*.008f,Vector3.up,Fade(dark,.7f)), b1=s.Add(Arc(0)+side*.008f,Vector3.up,Fade(dark,.7f)), b2=s.Add(Arc(1),Vector3.up,Fade(tone,.9f,.35f));
                    s.Triangle(b0,b2,b1);
                    for(int pair=0;pair<3;pair++)
                    {
                        float t=.42f+.26f*pair, size=leaf*(.72f+.2f*pair);
                        for(int hand=-1;hand<=1;hand+=2)
                        {
                            var along=(side*hand*.85f+dir*.5f+Vector3.up*.12f).normalized*size;
                            var normal=(Vector3.up*.9f+dir*.35f+side*(hand*.2f)).normalized;
                            var across=Vector3.Cross(along,normal).normalized*(size*.33f);
                            Leaflet(s,Arc(t),along,across,normal,Fade(tone,.72f,.2f+.15f*pair),Fade(tone,Between(dice,.94f,1.1f),.3f+.2f*pair));
                        }
                    }
                    var end=(dir+Vector3.down*.15f).normalized*(leaf*1.3f);
                    Leaflet(s,Arc(1),end,side*(leaf*.42f),(Vector3.up+dir*.45f).normalized,Fade(tone,.78f,.5f),Fade(tone,1.08f,.8f));
                }
            }
            return s.Build("Liście ziemniaka");
        }
        // Flowers stand in small groups over the same six bushes. White, so the paint can tint them.
        public Mesh Flowers(float height,float size,int perPlant)
        {
            var s=new Sculpt();
            var dice=new System.Random(8);
            for(int plant=0;plant<6;plant++) for(int i=0;i<perPlant;i++)
            {
                float a=i*2.1f+plant;
                var foot=new Vector3((plant%3-1)*.61f+Mathf.Cos(a)*.075f,0,(plant<3?-.32f:.32f)+Mathf.Sin(a)*.075f);
                var facing=new Vector3(Mathf.Cos(a)*.55f,1,Mathf.Sin(a)*.55f);
                Blossom(s,foot,height+Between(dice,-.03f,.04f),size,5,Color.white,Tone("F2AE38"),facing,.5f,false);
            }
            return s.Build("Kwiaty ziemniaka");
        }
        // A heaped row of soil with clods.
        public Mesh Ridge(float width,float height,float length)
        {
            var s=new Sculpt();
            const int across=8, down=22;
            for(int j=0;j<=down;j++) for(int i=0;i<=across;i++)
            {
                float u=(float)i/across*2-1, v=(float)j/down*2-1;
                float edge=(1-Mathf.Pow(Mathf.Abs(v),7))*Mathf.Cos(u*Mathf.PI*.5f);
                float lump=Wrapped(i*1.3f+9,j*.9f,64,64)*.45f+Wrapped(i*2.9f,j*2.3f+5,64,64)*.3f;
                float y=height*edge*(.62f+lump);
                s.Add(new Vector3(u*width*.5f+(lump-.37f)*.03f,y,v*length*.5f),Vector3.up,
                    new Color(1,1,1,0)*Mathf.Lerp(.68f,1.12f,edge*(.4f+lump)),new Vector2(u*width*.5f,v*length*.5f));
            }
            for(int j=0;j<down;j++) for(int i=0;i<across;i++)
            {
                int o=j*(across+1)+i;
                s.Quad(o,o+1,o+across+1,o+across+2);
            }
            var mesh=s.Build("Redlina");
            mesh.RecalculateNormals();
            return Own(mesh);
        }
    }
}
