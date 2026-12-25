using UnityEngine;
using static Potato.Models;

namespace Potato
{
    // The beds and what grows in them. Every stage of growth is one mesh shared by the whole farm,
    // with thick leaves and an ink line. A bed jumps from stage to stage with a small bounce.
    public sealed partial class Yard
    {
        const int Weeds=0, Planted=1, Sprouts=2, Ripe=5, Bloomings=3, Shares=8, Shrubs=20;
        // The last stage comes in three colours of flowers, one for each field in turn, and in eight
        // sizes: the more potatoes have been picked from a patch, the fewer plants are left on it.
        readonly Mesh[] cropMeshes=new Mesh[Ripe+(Bloomings+1)*Shares];
        readonly MeshFilter[] plants=new MeshFilter[Farm.MaxBeds];
        readonly MeshRenderer[] soils=new MeshRenderer[Farm.MaxBeds];
        readonly Transform[] sprinklers=new Transform[Farm.MaxBeds], sprays=new Transform[Farm.MaxBeds], pellets=new Transform[Farm.MaxBeds];
        readonly int[] cropShown=new int[Farm.MaxBeds], soilShown=new int[Farm.MaxBeds];
        readonly float[] cropJump=new float[Farm.MaxBeds], bedPulse=new float[Farm.MaxBeds];
        static readonly string[] soilPaint={"8D9A4C","966141","966141","493029","493029"};

        const float Furrow=FieldLayout.Width/5, PatchX=FieldLayout.Width/2, PatchZ=FieldLayout.Depth/2;
        // Twenty plants in five rows, on top of the ridges.
        static Vector3 PlantAt(int n) => new Vector3((n%5-2)*Furrow,.13f,(n/5-1.5f)*FieldLayout.Depth/4);
        // How many eighths of a ripe crop still stand.
        int ShareOf(int i) => Mathf.Clamp(Mathf.CeilToInt(Shares*(float)f.CropLeft(i)/f.CropSize(i)),1,Shares);
        // -1 is bare soil.
        static int StageOf(Plot p) => p.soil==Soil.Grass?Weeds:p.soil==Soil.Dug?-1:p.soil==Soil.Planted?Planted:
            p.soil==Soil.Ripe?Ripe:p.growth<.24f?Sprouts:p.growth<.6f?Sprouts+1:Sprouts+2;

        void Field()
        {
            for(int row=0;row<RowCount;row++) { BuildFieldFrame(row); BuildFieldSign(row); }
            BuildCrops();
            var ground=m.Own(SoilRows());
            Mesh sprinkler=m.Own(SprinklerShape()), spray=m.Own(SprayShape()), specks=m.Own(PelletShape());
            for(int i=0;i<beds.Length;i++)
            {
                float x=FieldLayout.X(i), z=FieldLayout.Z(i);
                beds[i]=Hit(Kind.Plot,i,new Vector3(x,.08f,z),new Vector3(FieldLayout.Width,.19f,FieldLayout.Depth));
                var t=beds[i].transform;
                soils[i]=m.Piece(t,ground,m.Paint(soilPaint[0]),Vector3.zero).GetComponent<MeshRenderer>();
                plants[i]=m.Piece(t,cropMeshes[Weeds],m.CropPaint,Vector3.zero,i%2*180).GetComponent<MeshFilter>();
                pellets[i]=m.Piece(t,specks,m.ClayPaint,Vector3.zero,i%2*180,1,false);
                sprinklers[i]=m.Piece(t,sprinkler,m.ClayPaint,new Vector3(Furrow*.5f,.1f,0),0,1.5f);
                sprays[i]=m.Piece(sprinklers[i],spray,m.Paint("83DBF4"),Vector3.zero,0,1.25f,false);
                SetVisible(pellets[i],false);
                SetVisible(sprays[i],false);
                cropShown[i]=Weeds;
            }
        }

        // The bed as the player sees it now. Meshes and colours change only together with the stage.
        void BedsView(float dt)
        {
            for(int i=0;i<beds.Length;i++)
            {
                bool here=i<f.Area;
                SetVisible(beds[i].transform,here);
                SetVisible(overgrown[i],!here);
                if(!here) continue;
                var p=f.plots[i];
                int stage=StageOf(p), soil=(int)p.soil;
                if(soilShown[i]!=soil)
                {
                    soilShown[i]=soil;
                    soils[i].sharedMaterial=m.Paint(soilPaint[soil]);
                }
                int look=stage<Ripe?stage:Ripe+(f.plots[i].golden?Bloomings:Farm.FieldOf(i)%Bloomings)*Shares+ShareOf(i)-1;
                if(cropShown[i]!=look)
                {
                    // Time zero means a farm that has just been opened: everything stands still.
                    cropJump[i]=dt<=0?0:stage==Ripe && cropShown[i]>=Ripe?.3f:1;
                    cropShown[i]=look;
                    SetVisible(plants[i].transform,look>=0);
                    if(look>=0) plants[i].sharedMesh=cropMeshes[look];
                }
                SetVisible(sprinklers[i],f.owns[Farm.Sprinkler]);
                SetVisible(pellets[i],p.enriched);
                if(stage<0) continue;
                cropJump[i]=Mathf.Max(0,cropJump[i]-dt*2.6f);
                float tall=1, wide=1;
                if(stage>=Sprouts && stage<Ripe)
                {
                    float part=stage==Sprouts?p.growth/.24f:stage==Sprouts+1?(p.growth-.24f)/.36f:(p.growth-.6f)/.4f;
                    tall=.84f+.2f*part;
                    wide=.96f+.06f*part;
                }
                else if(stage==Ripe)
                {
                    // A ripe bed cannot wait to be picked.
                    float sway=Mathf.Sin(Time.time*4.2f+i*1.9f);
                    tall=1+.05f*sway;
                    wide=1-.018f*sway;
                }
                if(cropJump[i]>0)
                {
                    float back=-cropJump[i], spring=1+back*back*(2.7f*back+1.7f);
                    tall*=.35f+.65f*spring;
                }
                plants[i].transform.localScale=new Vector3(wide,tall,wide);
            }
        }

        // Low boards around a whole field, cut into short pieces.
        void BuildFieldFrame(int field)
        {
            var t=fieldFrames[field]=m.Group(root,"Rama pola "+(field+1),new Vector3(FieldLayout.Middle(field),0,FieldLayout.Centre(field)));
            if(field>0) { Copy(fieldFrames[0],t); return; }
            const float w=FieldLayout.FieldWidth/2, d=FieldLayout.FieldDepth/2;
            for(int s=-1;s<=1;s+=2)
            {
                for(int j=0;j<6;j++) m.Box(t,-w+(j+.5f)*w/3,.07f,s*(d+.05f),w/3-.02f,.2f,.09f,j%2==0?Oak:"D7954F");
                for(int j=0;j<4;j++) m.Box(t,s*(w+.05f),.07f,-d+(j+.5f)*d/2,.09f,.2f,d/2-.02f,j%2==0?"D7954F":Oak);
                for(int e=-1;e<=1;e+=2) m.Box(t,s*(w+.05f),.16f,e*(d+.05f),.2f,.44f,.2f,Wood);
            }
            m.Weld(t);
        }
        readonly Transform[] fieldFrames=new Transform[RowCount];

        // Flat furrows with five heaped rows between them, in a single mesh. Patches of a field join without a gap.
        Mesh SoilRows()
        {
            var s=new Sculpt();
            var dark=new Color(.62f,.62f,.62f,0);
            int first=s.Add(new Vector3(-PatchX,.08f,-PatchZ),Vector3.up,dark,new Vector2(-PatchX,-PatchZ));
            s.Add(new Vector3(PatchX,.08f,-PatchZ),Vector3.up,dark,new Vector2(PatchX,-PatchZ));
            s.Add(new Vector3(-PatchX,.08f,PatchZ),Vector3.up,dark,new Vector2(-PatchX,PatchZ));
            s.Add(new Vector3(PatchX,.08f,PatchZ),Vector3.up,dark,new Vector2(PatchX,PatchZ));
            s.Quad(first,first+1,first+2,first+3);
            var ridge=new Sculpt(m.Ridge(.74f,.16f,FieldLayout.Depth/2));
            for(int j=-2;j<=2;j++) for(int e=-1;e<=1;e+=2)
                s.Append(ridge,Matrix4x4.TRS(new Vector3(j*Furrow,.072f,e*PatchZ/2),Quaternion.Euler(0,(j+e)%2*180,0),Vector3.one),1,new Vector2(j*.37f,j*.21f+e),false);
            return s.Build("Ziemia na polu");
        }

        void Copy(Transform from,Transform to)
        {
            foreach(var part in from.GetComponentsInChildren<MeshFilter>())
                if(part.sharedMesh && part.GetComponent<MeshRenderer>().enabled)
                    m.Piece(to,part.sharedMesh,part.GetComponent<MeshRenderer>().sharedMaterial,Vector3.zero);
        }
        void BuildCrops()
        {
            var dice=new System.Random(29);
            var up=Vector3.up;
            Color low=Tone("4C8A2B"), high=Tone("9ED24A"), yellow=Tone("FFC93A"), eye=Tone("F08A24");
            var s=new Sculpt();
            // Weeds between two crops: thick tufts and a few dandelions.
            for(int i=0;i<48;i++)
            {
                var at=new Vector3((i%8-3.5f)*FieldLayout.Width/8+Between(dice,-.17f,.17f),.12f,(i/8-2.5f)*FieldLayout.Depth/6+Between(dice,-.2f,.2f));
                Tuft(s,dice,at,Between(dice,.18f,.34f),low,high);
                if(i%6==2) Flower(s,at+new Vector3(.08f,Between(dice,.22f,.32f),.06f),new Vector3(.2f,1,-.3f),.07f,9,yellow,eye,low);
            }
            cropMeshes[Weeds]=m.Own(s.Build("Chwasty"));
            // Planted: pieces of potato look out of the rows and wait for water.
            s=new Sculpt();
            for(int n=0;n<Shrubs;n++)
            {
                var at=PlantAt(n)+up*.08f;
                Tuber(s,dice,at,1.25f);
                for(int e=-1;e<=1;e+=2) Blade(s,at+up*.045f,new Vector3(e*.55f,1,.3f*e).normalized,.1f,.032f,.1f,Tone("8CC63F"),Tone("C6EB6B"),at,.3f);
            }
            cropMeshes[Planted]=m.Own(s.Build("Sadzeniaki"));
            for(int stage=Sprouts;stage<cropMeshes.Length;stage++)
            {
                s=new Sculpt();
                bool ripe=stage>=Ripe;
                int rings=Mathf.Min(3,stage-Sprouts+1), colour=(stage-Ripe)/Shares, share=ripe?(stage-Ripe)%Shares+1:Shares;
                float size=stage==Sprouts?.86f:stage==Sprouts+1?1.12f:!ripe?1.45f:1.62f;
                // The last look belongs to golden patches: yellow flowers and golden potatoes.
                bool gold=colour==Bloomings;
                var petal=Tone(gold?"FFD84A":colour==0?"FFFDF4":colour==1?"E3C4FF":"FFD0DC");
                for(int k=0;k<Mathf.CeilToInt(Shrubs*(float)share/Shares);k++)
                {
                    // Seven steps through twenty places, so gaps open all over the patch. Every plant keeps its shape.
                    int n=k*7%Shrubs;
                    var own=new System.Random(n*31+5);
                    var at=PlantAt(n);
                    float turn=n*1.13f+(ripe?2:stage*.4f), big=size*Between(own,.93f,1.08f);
                    Shrub(s,at,big,turn,rings);
                    if(!ripe) continue;
                    // Flowers on top, and big potatoes that lie on the ground beside the plant.
                    for(int j=0;j<3;j++)
                    {
                        float a=turn+j*2.1f;
                        Flower(s,at+new Vector3(.12f*Mathf.Cos(a),.40f*big+.035f*j,.12f*Mathf.Sin(a)),new Vector3(Mathf.Cos(a)*.5f,1,Mathf.Sin(a)*.5f),.075f,5,petal,yellow,low);
                    }
                    float side=n%2==0?1:-1;
                    Tuber(s,own,at+new Vector3(.30f*side,.03f,-.34f),1.75f,gold);
                    Tuber(s,own,at+new Vector3(-.24f*side,.03f,-.40f),1.5f,gold);
                    Tuber(s,own,at+new Vector3(-.05f*side,.05f,.42f),1.6f,gold);
                }
                cropMeshes[stage]=m.Own(s.Build("Krzaki"));
            }
        }
        // A round bush: broad dark leaves below, smaller and brighter ones on top.
        static void Shrub(Sculpt s,Vector3 root,float size,float turn,int rings)
        {
            Color deep=Tone("2F7D33"), leaf=Tone("5DAE36"), young=Tone("A5DA4E");
            var centre=root+Vector3.up*(.1f*size);
            s.Tube(root-Vector3.up*.02f,root+Vector3.up*(.2f*size),.022f*size,.014f*size,6,Fade(leaf,.6f),Fade(leaf,.9f,.2f));
            void Ring(int count,float height,float rise,float length,float width,float droop,float shift,Color low,Color high)
            {
                for(int i=0;i<count;i++)
                {
                    float a=(i+shift)*2*Mathf.PI/count+turn, own=1+.12f*Mathf.Sin(i*2.7f+turn*3);
                    var way=new Vector3(Mathf.Cos(a),rise,Mathf.Sin(a)).normalized;
                    Blade(s,root+Vector3.up*(height*size)+way*(.015f*size),way,length*size*own,width*size*own,droop,low,high,centre,.55f);
                }
            }
            if(rings==1)
            {
                Ring(2,.13f,.75f,.19f,.062f,.35f,0,leaf,young);
                Ring(2,.18f,1.9f,.13f,.045f,.2f,.25f,leaf,young);
                return;
            }
            Ring(rings>2?7:5,.05f,.42f,.31f,.088f,.42f,0,deep,leaf);
            Ring(rings>2?6:4,.13f,.95f,.27f,.082f,.36f,.5f,Color.Lerp(deep,leaf,.6f),Color.Lerp(leaf,young,.4f));
            Ring(rings>2?4:3,.20f,2.2f,.20f,.062f,.28f,.25f,leaf,young);
        }
        static readonly float[] leafCuts={0,.15f,.38f,.66f,.88f,1}, leafWidth={0,.62f,1,.82f,.42f,0};
        // One thick leaf shaped like a roof, so one half is always in the light. It bends down towards the tip.
        static void Blade(Sculpt s,Vector3 heel,Vector3 way,float length,float width,float droop,Color low,Color high,Vector3 centre,float sway)
        {
            var side=Vector3.Cross(Vector3.up,way).normalized;
            int before=-1;
            for(int i=0;i<leafCuts.Length;i++)
            {
                float t=leafCuts[i], half=width*leafWidth[i], free=sway*(.25f+.75f*t);
                var up=Vector3.Cross((way-Vector3.up*(2*droop*t)).normalized,side).normalized;
                var middle=heel+(way*t-Vector3.up*(droop*t*t))*length;
                // The whole bush is lit like one round shape, each leaf only a little on its own.
                var round=(middle-centre).normalized*.55f+Vector3.up*.2f;
                var tone=Color.Lerp(low,high,.15f+.85f*t);
                Vector3 lift=up*(half*.34f), out_=side*half;
                int first=s.Add(middle-out_,(up*.7f-side*.75f+round).normalized,Fade(tone,1.1f,free));
                s.Add(middle+lift,(up-side*.35f+round).normalized,Fade(tone,1.02f,free));
                s.Add(middle+lift,(up+side*.35f+round).normalized,Fade(tone,.84f,free));
                s.Add(middle+out_,(up*.7f+side*.75f+round).normalized,Fade(tone,.92f,free));
                s.Add(middle-out_,(-up*.7f-side*.75f).normalized,Fade(low,.62f,free));
                s.Add(middle+out_,(-up*.7f+side*.75f).normalized,Fade(low,.62f,free));
                if(before>=0)
                {
                    s.Quad(before,before+1,first,first+1);
                    s.Quad(before+2,before+3,first+2,first+3);
                    s.Quad(before+4,before+5,first+4,first+5);
                }
                before=first;
            }
        }
        // Petals cut from one round sheet, with a yellow button in the middle.
        static void Flower(Sculpt s,Vector3 at,Vector3 facing,float size,int petals,Color petal,Color eye,Color stalk)
        {
            facing=facing.normalized;
            var across=Vector3.Cross(facing,Vector3.right).normalized;
            var other=Vector3.Cross(facing,across);
            const float free=.5f;
            s.Tube(at-Vector3.up*(size*2.6f),at,.007f,.006f,5,Fade(stalk,.9f,free*.6f),Fade(stalk,1.1f,free));
            int steps=petals*4, top=s.Add(at+facing*(size*.1f),facing,Fade(petal,.86f,free)), low=s.Add(at-facing*(size*.12f),-facing,Fade(petal,.6f,free));
            for(int i=0;i<=steps;i++)
            {
                float a=i*2*Mathf.PI/steps, r=size*(.68f+.34f*Mathf.Abs(Mathf.Cos(a*petals*.5f)));
                var dir=across*Mathf.Cos(a)+other*Mathf.Sin(a);
                s.Add(at+dir*r+facing*(size*.2f),(facing+dir*.7f).normalized,Fade(petal,1.04f,free));
                s.Add(at+dir*r+facing*(size*.2f),(dir-facing*.7f).normalized,Fade(petal,.6f,free));
                if(i==0) continue;
                int o=low+1+(i-1)*2;
                s.Face(top,o,o+2);
                s.Face(low,o+1,o+3);
            }
            s.Lump(at+facing*(size*.2f),Vector3.one*(size*.3f),5,8,Fade(eye,.85f,free),Fade(eye,1.1f,free));
        }
        // Thick bent blades that share one root.
        static void Tuft(Sculpt s,System.Random dice,Vector3 at,float height,Color low,Color high)
        {
            for(int i=0;i<5;i++)
            {
                float a=i*1.257f+Between(dice,-.35f,.35f), lean=i==0?.12f:Between(dice,.3f,.65f), h=height*(i==0?1.15f:Between(dice,.65f,1)), w=.017f;
                var dir=new Vector3(Mathf.Cos(a),0,Mathf.Sin(a));
                Vector3 foot=at+dir*.02f, knee=foot+dir*(h*lean*.32f)+Vector3.up*(h*.58f), tip=foot+dir*(h*lean)+Vector3.up*h;
                var middle=Color.Lerp(low,high,.55f);
                s.Tube(foot,knee,w,w*.86f,5,Fade(low,.8f),Fade(middle,1,.35f));
                s.Tube(knee,tip,w*.86f,.002f,5,Fade(middle,1,.35f),Fade(high,1.05f,.9f));
            }
        }
        // A potato half in the ground.
        static void Tuber(Sculpt s,System.Random dice,Vector3 at,float size,bool gold=false)
        {
            var radius=new Vector3(Between(dice,.074f,.092f),Between(dice,.056f,.066f),Between(dice,.060f,.074f))*size;
            s.Lump(at,radius,9,14,Tone(gold?"B86A00":"7E4F28"),Tone(gold?"FFD23C":"C48F54"),.05f,Between(dice,0,6));
        }

        // A blue post with a golden cross-piece that spins.
        static Mesh SprinklerShape()
        {
            Color post=Tone("2F8FB0"), gold=Tone(Gold), red=Tone("E2452F");
            var s=new Sculpt();
            s.Lathe(Vector3.zero,Vector3.up,12,(-.1f,.036f,post),(.33f,.028f,post),(.33f,.046f,gold),(.37f,.046f,gold),(.37f,.034f,red),(.41f,.028f,red),(.425f,0,red));
            for(int e=-1;e<=1;e+=2)
            {
                var end=new Vector3(e*.15f,.40f,0);
                s.Tube(new Vector3(0,.35f,0),end,.019f,.019f,8,gold,gold);
                s.Lump(end,Vector3.one*.03f,6,8,red,red);
            }
            return s.Build("Zraszacz");
        }
        // Two arcs of drops that turn together with the cross-piece.
        static Mesh SprayShape()
        {
            var s=new Sculpt();
            var white=new Color(1,1,1,0);
            for(int e=-1;e<=1;e+=2) for(int j=0;j<9;j++)
            {
                float t=(j+.6f)/9, a=t*.5f;
                var at=new Vector3(e*Mathf.Cos(a),0,e*Mathf.Sin(a))*(.17f+1.25f*t)+Vector3.up*(.42f+.62f*t-1.12f*t*t);
                s.Lump(at,new Vector3(.030f,.042f,.030f)*(1.15f-.45f*t),5,8,white,white);
            }
            return s.Build("Woda ze zraszacza");
        }
        // Grains of feed on the rows.
        static Mesh PelletShape()
        {
            var s=new Sculpt();
            var dice=new System.Random(17);
            for(int j=0;j<70;j++)
                s.Lump(new Vector3((j%5-2)*Furrow+Between(dice,-.17f,.17f),.22f,(j/5-6.5f)*FieldLayout.Depth/14+Between(dice,-.08f,.08f)),Vector3.one*Between(dice,.024f,.033f),4,6,
                    Tone(j%2==0?"E9A13B":"FFF0C8"),Tone(j%2==0?"FFC765":"FFFFFF"));
            return s.Build("Nawóz");
        }
    }
}
