using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using static Potato.Models;

namespace Potato
{
    // The beds and what grows in them. Every stage of growth is one mesh shared by the whole farm, in three
    // versions for three distances, with thick leaves and an ink line up close. A bed jumps from stage to stage with a small bounce.
    public sealed partial class Yard
    {
        // How a patch can look: bare, three stages of growth and ripe with four colours of flowers.
        const int Fallow=0, Sprouts=1, Ripe=4, Bloomings=3, Looks=Ripe+Bloomings+1, Shrubs=24;
        // Leaves and flowers can be made out only from up close. Farther away a plant is a few round shapes,
        // and at the other end of the farm a single one.
        const int Close=0, Midway=1, Distant=2, Details=3;
        const float CloseReach=15, MidwayReach=42, WildReach=48;
        readonly Mesh[,] cropMeshes=new Mesh[Looks,Details], quarterMeshes=new Mesh[Bloomings+1,Details];
        readonly Mesh[] soilMeshes=new Mesh[Details], wildMeshes=new Mesh[Details];
        readonly MeshFilter[] plants=new MeshFilter[Farm.MaxBeds], soils=new MeshFilter[Farm.MaxBeds], overgrown=new MeshFilter[Farm.MaxBeds];
        readonly MeshRenderer[] soilPaints=new MeshRenderer[Farm.MaxBeds], plantSkins=new MeshRenderer[Farm.MaxBeds];
        readonly int[] cropShown=new int[Farm.MaxBeds], soilShown=new int[Farm.MaxBeds], detailShown=new int[Farm.MaxBeds];
        readonly float[] cropJump=new float[Farm.MaxBeds], bedPulse=new float[Farm.MaxBeds];
        // Quarters that still stand on a patch that the player has begun to pick. They come from a common pool.
        readonly int[] standAt=System.Array.ConvertAll(new int[Farm.MaxBeds*Farm.Quarters],_ => -1);
        readonly bool[] parted=new bool[Farm.MaxBeds];
        readonly List<MeshFilter> stands=new List<MeshFilter>();
        readonly Stack<int> spareStands=new Stack<int>();
        static readonly string[] soilPaint={"966141","5A3423","493029"};

        const float Furrow=FieldLayout.Width/6, PatchX=FieldLayout.Width/2, PatchZ=FieldLayout.Depth/2;
        // Six plants in each quarter, on top of the ridges. All four quarters look alike.
        static Vector3 PlantAt(int n)
        {
            int q=n/6;
            return new Vector3((q%2*2-1)*PatchX/2,0,(1-q/2*2)*PatchZ/2)+InQuarter(n%6);
        }
        static Vector3 InQuarter(int n) => new Vector3((n%3-1)*Furrow,.13f,(n/3-.5f)*PatchZ/2);
        static int LookOf(Plot p,int field) => p.soil==Soil.Empty?Fallow:p.soil==Soil.Ripe?Ripe+(p.golden?Bloomings:field%Bloomings):
            p.growth<.24f?Sprouts:p.growth<.6f?Sprouts+1:Sprouts+2;

        void Field()
        {
            for(int row=0;row<RowCount;row++) BuildFieldFrame(row);
            BuildCrops();
            for(int k=0;k<Details;k++) soilMeshes[k]=m.Own(SoilRows(k));
            for(int i=0;i<beds.Length;i++)
            {
                beds[i]=Hit(Kind.Plot,i,new Vector3(FieldLayout.X(i),.08f,FieldLayout.Z(i)),new Vector3(FieldLayout.Width,.19f,FieldLayout.Depth));
                var t=beds[i].transform;
                soils[i]=m.Piece(t,soilMeshes[Distant],m.Paint(soilPaint[0]),Vector3.zero,0,1,false).GetComponent<MeshFilter>();
                plants[i]=m.Piece(t,cropMeshes[Fallow,Distant],m.CropPaint,Vector3.zero,0,1,false).GetComponent<MeshFilter>();
                soilPaints[i]=soils[i].GetComponent<MeshRenderer>();
                plantSkins[i]=plants[i].GetComponent<MeshRenderer>();
                cropShown[i]=detailShown[i]=-1;
                beds[i].gameObject.SetActive(false);
            }
            BuildRain();
        }

        // How closely a patch is seen now. A little slack keeps it from switching to and fro.
        int DetailOf(int i,int now)
        {
            float dx=Mathf.Max(0,Mathf.Abs(viewer.x-FieldLayout.X(i))-PatchX), dz=Mathf.Max(0,Mathf.Abs(viewer.z-FieldLayout.Z(i))-PatchZ), far=dx*dx+dz*dz;
            float near=CloseReach+(now==Close?2:0), middle=MidwayReach+(now>=0 && now<=Midway?3:0);
            return far<near*near?Close:far<middle*middle?Midway:Distant;
        }

        // The bed as the player sees it now. Meshes and colours change only together with the stage or the distance.
        void BedsView(float dt)
        {
            for(int i=0;i<beds.Length;i++)
            {
                bool here=i<f.Area;
                int detail=DetailOf(i,detailShown[i]);
                bool closer=detail!=detailShown[i];
                detailShown[i]=detail;
                WildView(i,!here,detail,closer);
                SetVisible(beds[i].transform,here);
                if(!here) continue;
                var p=f.plots[i];
                int look=LookOf(p,Farm.FieldOf(i)), soil=(int)p.soil;
                if(soilShown[i]!=soil) { soilShown[i]=soil; soilPaints[i].sharedMaterial=m.Paint(soilPaint[soil]); }
                if(closer)
                {
                    soils[i].sharedMesh=soilMeshes[detail];
                    plantSkins[i].shadowCastingMode=detail==Distant?ShadowCastingMode.Off:ShadowCastingMode.On;
                }
                if(cropShown[i]!=look)
                {
                    // Time zero means a farm that has just been opened: everything stands still.
                    cropJump[i]=dt<=0 || cropShown[i]<0?0:1;
                    cropShown[i]=look;
                    closer=true;
                }
                if(closer) plants[i].sharedMesh=cropMeshes[look,detail];
                bool part=look>=Ripe && p.cut!=0;
                if(part || parted[i]) StandView(i,part?p.cut:-1,look-Ripe,detail);
                cropJump[i]=Mathf.Max(0,cropJump[i]-dt*2.6f);
                // Nobody can see leaves move at the other end of the farm.
                if(detail==Distant && cropJump[i]<=0 && !closer) continue;
                float tall=1, wide=1;
                if(look>=Sprouts && look<Ripe)
                {
                    float grown=look==Sprouts?p.growth/.24f:look==Sprouts+1?(p.growth-.24f)/.36f:(p.growth-.6f)/.4f;
                    tall=.84f+.2f*grown;
                    wide=.97f+.03f*grown;
                }
                else if(look>=Ripe && detail<Distant)
                {
                    // A ripe bed cannot wait to be picked.
                    float sway=Mathf.Sin(Time.time*4.2f+i*1.9f);
                    tall=1+.05f*sway;
                    wide=1-.01f*sway;
                }
                if(cropJump[i]>0)
                {
                    float back=-cropJump[i], spring=1+back*back*(2.7f*back+1.7f);
                    tall*=.35f+.65f*spring;
                }
                plants[i].transform.localScale=new Vector3(wide,tall,wide);
            }
        }
        // Shows the standing quarters of a patch, or puts all of them away when cut is negative.
        void StandView(int i,int cut,int colour,int detail)
        {
            parted[i]=cut>=0;
            plantSkins[i].enabled=cut<0;
            for(int q=0;q<Farm.Quarters;q++)
            {
                ref int at=ref standAt[i*Farm.Quarters+q];
                bool shown=cut>=0 && (cut>>q&1)==0;
                if(!shown)
                {
                    if(at<0) continue;
                    SetVisible(stands[at].transform,false);
                    spareStands.Push(at);
                    at=-1;
                    continue;
                }
                if(at<0)
                {
                    if(spareStands.Count==0) { spareStands.Push(stands.Count); stands.Add(m.Piece(root,quarterMeshes[0,0],m.CropPaint,Vector3.zero).GetComponent<MeshFilter>()); }
                    at=spareStands.Pop();
                    stands[at].transform.position=new Vector3(FieldLayout.QuarterX(i,q),.08f,FieldLayout.QuarterZ(i,q));
                    SetVisible(stands[at].transform,true);
                }
                var mesh=quarterMeshes[colour,detail];
                if(stands[at].sharedMesh!=mesh) stands[at].sharedMesh=mesh;
            }
        }
        // Land that is not bought yet is a meadow. From afar the painted ground is enough.
        void WildView(int i,bool wild,int detail,bool closer)
        {
            bool shown=wild && detail<Distant;
            if(shown && !overgrown[i]) { overgrown[i]=m.Piece(root,wildMeshes[detail],m.GrassPaint,new Vector3(FieldLayout.X(i),0,FieldLayout.Z(i)),i%2*180,1,false).GetComponent<MeshFilter>(); }
            if(!overgrown[i]) return;
            SetVisible(overgrown[i].transform,shown);
            if(shown && closer) overgrown[i].sharedMesh=wildMeshes[detail];
        }

        // Low boards around a whole field, cut into short pieces.
        void BuildFieldFrame(int field)
        {
            var t=fieldFrames[field]=m.Group(root,"Rama pola "+(field+1),new Vector3(FieldLayout.Middle(field),0,FieldLayout.Centre(field)));
            if(field>0) { Copy(fieldFrames[0],t); return; }
            const float w=FieldLayout.FieldWidth/2, d=FieldLayout.FieldDepth/2, along=FieldLayout.FieldWidth/12, over=FieldLayout.FieldDepth/8;
            for(int s=-1;s<=1;s+=2)
            {
                for(int j=0;j<12;j++) m.Box(t,-w+(j+.5f)*along,.07f,s*(d+.05f),along-.02f,.2f,.09f,j%2==0?Oak:"D7954F");
                for(int j=0;j<8;j++) m.Box(t,s*(w+.05f),.07f,-d+(j+.5f)*over,.09f,.2f,over-.02f,j%2==0?"D7954F":Oak);
                for(int e=-1;e<=1;e+=2) m.Box(t,s*(w+.05f),.16f,e*(d+.05f),.2f,.44f,.2f,Wood);
            }
            m.Weld(t);
        }
        readonly Transform[] fieldFrames=new Transform[RowCount];

        // Flat furrows with six heaped rows between them, in a single mesh. Patches of a field join without a gap.
        Mesh SoilRows(int detail)
        {
            var s=new Sculpt();
            var dark=detail==Distant?new Color(.84f,.84f,.84f,0):new Color(.62f,.62f,.62f,0);
            int first=s.Add(new Vector3(-PatchX,.08f,-PatchZ),Vector3.up,dark,new Vector2(-PatchX,-PatchZ));
            s.Add(new Vector3(PatchX,.08f,-PatchZ),Vector3.up,dark,new Vector2(PatchX,-PatchZ));
            s.Add(new Vector3(-PatchX,.08f,PatchZ),Vector3.up,dark,new Vector2(-PatchX,PatchZ));
            s.Add(new Vector3(PatchX,.08f,PatchZ),Vector3.up,dark,new Vector2(PatchX,PatchZ));
            s.Quad(first,first+1,first+2,first+3);
            if(detail==Midway)
                for(int j=0;j<6;j++)
                {
                    // A plain roof instead of a heaped row.
                    float x=(j-2.5f)*Furrow;
                    var light=new Color(1,1,1,0);
                    for(int e=-1;e<=1;e+=2)
                    {
                        var up=new Vector3(e*.4f,1,0).normalized;
                        int o=s.Add(new Vector3(x+e*.33f,.08f,-PatchZ),up,dark,new Vector2(x+e*.33f,-PatchZ));
                        s.Add(new Vector3(x,.2f,-PatchZ),up,light,new Vector2(x,-PatchZ));
                        s.Add(new Vector3(x+e*.33f,.08f,PatchZ),up,dark,new Vector2(x+e*.33f,PatchZ));
                        s.Add(new Vector3(x,.2f,PatchZ),up,light,new Vector2(x,PatchZ));
                        s.Quad(o,o+1,o+2,o+3);
                    }
                }
            if(detail==Close)
            {
                var ridge=new Sculpt(m.Ridge(.70f,.16f,FieldLayout.Depth/2));
                for(int j=0;j<6;j++) for(int e=-1;e<=1;e+=2)
                    s.Append(ridge,Matrix4x4.TRS(new Vector3((j-2.5f)*Furrow,.072f,e*PatchZ/2),Quaternion.Euler(0,(j+e)%2*180,0),Vector3.one),1,new Vector2(j*.37f,j*.21f+e),false);
            }
            return s.Build("Ziemia na polu");
        }

        void Copy(Transform from,Transform to)
        {
            foreach(var part in from.GetComponentsInChildren<MeshFilter>(true))
                if(part.sharedMesh && part.GetComponent<MeshRenderer>().enabled)
                    m.Piece(to,part.sharedMesh,part.GetComponent<MeshRenderer>().sharedMaterial,Vector3.zero);
        }
        void BuildCrops()
        {
            Color low=Tone("4C8A2B"), high=Tone("9ED24A"), yellow=Tone("FFC93A"), eye=Tone("F08A24");
            for(int detail=0;detail<Details;detail++)
            {
                // A bare patch: tilled soil with a few weeds that show where to plant.
                var dice=new System.Random(29);
                var s=new Sculpt();
                for(int i=0;i<(detail==Close?18:detail==Midway?8:0);i++)
                {
                    var at=new Vector3((i%6-2.5f)*Furrow+Between(dice,.2f,.5f),.12f,(i/6-1)*FieldLayout.Depth/3+Between(dice,-.4f,.4f));
                    Tuft(s,dice,at,Between(dice,.12f,.24f),low,high);
                }
                cropMeshes[Fallow,detail]=m.Own(s.Build("Chwasty"));
                for(int look=Sprouts;look<Looks;look++)
                {
                    var part=new Sculpt();
                    for(int n=0;n<6;n++) Plant(part,InQuarter(n),n,look,detail);
                    if(look>=Ripe) quarterMeshes[look-Ripe,detail]=m.Own(part.Build("Ćwiartka krzaków"));
                    s=new Sculpt();
                    for(int q=0;q<Farm.Quarters;q++) s.Append(part,Matrix4x4.Translate(PlantAt(q*6)-InQuarter(0)),1,Vector2.zero,false);
                    cropMeshes[look,detail]=m.Own(s.Build("Krzaki"));
                }
                // A meadow that nobody has bought yet.
                var wild=new Sculpt();
                for(int j=0;j<(detail==Close?330:detail==Midway?56:0);j++)
                    Models.Tuft(wild,dice,Between(dice,-PatchX,PatchX),Between(dice,-PatchZ,PatchZ),detail==Close?5:3,Between(dice,.12f,.3f)*(detail==Close?1:1.35f),detail==Close?.018f:.045f,Tone(grassA),Tone("A7C653"));
                wildMeshes[detail]=m.Own(wild.Build("Dzikie pole"));
            }
        }
        // One plant of a quarter at one stage, as closely as it is seen.
        static void Plant(Sculpt s,Vector3 at,int n,int look,int detail)
        {
            bool ripe=look>=Ripe, gold=look==Ripe+Bloomings;
            int rings=Mathf.Min(3,look-Sprouts+1), colour=look-Ripe;
            var own=new System.Random(n*31+5);
            float size=(look==Sprouts?.86f:look==Sprouts+1?1.12f:!ripe?1.40f:1.52f)*Between(own,.93f,1.08f), turn=n*1.13f+(ripe?2:look*.4f);
            // Golden patches have yellow flowers and golden potatoes.
            var petal=Tone(gold?"FFD84A":colour==0?"FFFDF4":colour==1?"E3C4FF":"FFD0DC");
            Color yellow=Tone("FFC93A"), low=Tone("4C8A2B"), deep=Tone("2F7D33"), leaf=Tone("5DAE36"), young=Tone("A5DA4E");
            if(detail==Close)
            {
                Shrub(s,at,size,turn,rings);
                if(!ripe) return;
                // Flowers on top, and big potatoes that lie on the ground beside the plant.
                for(int j=0;j<3;j++)
                {
                    float a=turn+j*2.1f;
                    Flower(s,at+new Vector3(.12f*Mathf.Cos(a),.40f*size+.035f*j,.12f*Mathf.Sin(a)),new Vector3(Mathf.Cos(a)*.5f,1,Mathf.Sin(a)*.5f),.075f,5,petal,yellow,low);
                }
                float side=n%2==0?1:-1;
                Tuber(s,own,at+new Vector3(.28f*side,.03f,-.36f),1.75f,gold);
                Tuber(s,own,at+new Vector3(-.22f*side,.03f,-.44f),1.5f,gold);
                Tuber(s,own,at+new Vector3(-.05f*side,.05f,.44f),1.6f,gold);
                return;
            }
            // The same outline from fewer pieces: a round bush with a few leaves that stick out.
            float wide=(rings==1?.13f:rings==2?.25f:.30f)*size, tall=(rings==1?.12f:rings==2?.17f:.20f)*size;
            var middle=at+Vector3.up*tall*.9f;
            if(detail==Distant)
            {
                s.Lump(middle,new Vector3(wide*1.1f,tall*1.1f,wide*1.1f),3,5,Color.Lerp(deep,leaf,.5f),ripe?Color.Lerp(young,petal,.25f):Color.Lerp(leaf,young,.7f),.1f,turn);
                return;
            }
            s.Lump(middle,new Vector3(wide*.8f,tall,wide*.8f),4,7,Fade(deep,1,.2f),Fade(Color.Lerp(leaf,young,.6f),1,.4f),.16f,turn);
            for(int j=0;j<(rings==1?3:6);j++)
            {
                float a=turn+j*2.4f;
                var way=new Vector3(Mathf.Cos(a),j%2==0?.4f:1.1f,Mathf.Sin(a)).normalized;
                Vector3 side=Vector3.Cross(Vector3.up,way).normalized*(.10f*size), root=at+Vector3.up*(.1f*size), tip=root+way*(.40f*size*(rings==1?.6f:1)), knee=Vector3.Lerp(root,tip,.55f)+Vector3.up*.05f;
                var up=Vector3.Cross(way,side).normalized;
                if(up.y<0) up=-up;
                Color dark=Fade(leaf,.9f,.3f), light=Fade(young,1,.5f);
                int o=s.Add(root,up,dark), l=s.Add(knee-side,up,dark), r=s.Add(knee+side,up,light), e=s.Add(tip,up,light);
                s.Face(o,l,r); s.Face(l,e,r); s.Face(o,r,l); s.Face(l,r,e);
            }
            if(!ripe) return;
            for(int j=0;j<3;j++)
            {
                float a=turn+j*2.1f;
                s.Lump(at+new Vector3(.13f*Mathf.Cos(a),.42f*size+.03f*j,.13f*Mathf.Sin(a)),new Vector3(.075f,.035f,.075f),3,5,petal,petal,0,a);
            }
            for(int j=-1;j<=1;j+=2)
                s.Lump(at+new Vector3(.24f*j,.04f,-.40f*j),new Vector3(.13f,.09f,.11f),3,6,Tone(gold?"B86A00":"7E4F28"),Tone(gold?"FFD23C":"C48F54"),0,j);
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

        // Three tall sprinklers in the middle of every field.
        const int Rains=3;
        readonly Transform[] rains=new Transform[RowCount];
        readonly Transform[,] sprays=new Transform[RowCount,Rains];
        void BuildRain()
        {
            Mesh post=m.Own(SprinklerShape()), drops=m.Own(SprayShape());
            for(int field=0;field<RowCount;field++)
            {
                var t=rains[field]=m.Group(root,"Zraszacze pola "+(field+1),new Vector3(FieldLayout.Middle(field),.1f,FieldLayout.Centre(field)));
                for(int j=0;j<Rains;j++)
                {
                    var at=new Vector3((j-1)*2*FieldLayout.Width,0,0);
                    m.Piece(t,post,m.ClayPaint,at,0,2.8f);
                    sprays[field,j]=m.Piece(t,drops,m.Paint("83DBF4"),at,j*50,1,false);
                }
            }
        }
        // Water falls for a while on whatever has just been planted.
        void RainView(float dt)
        {
            for(int field=0;field<RowCount;field++)
            {
                bool here=field<f.Fields && f.owns[Farm.Sprinkler];
                SetVisible(rains[field],here);
                if(!here) continue;
                bool wet=false;
                for(int i=field*Farm.Patches;i<(field+1)*Farm.Patches && !wet;i++) wet=f.plots[i].soil==Soil.Growing && f.plots[i].growth<.08f;
                for(int j=0;j<Rains;j++)
                {
                    SetVisible(sprays[field,j],wet);
                    if(wet) sprays[field,j].Rotate(0,dt*(j%2==0?150:-150),0);
                }
            }
        }
        // A blue post with a golden cross-piece.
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
            // Two bent jets of small drops that reach far over the field.
            for(int e=-1;e<=1;e+=2) for(int j=0;j<26;j++)
            {
                float t=(j+.6f)/26, a=t*.7f;
                var at=new Vector3(e*Mathf.Cos(a),0,e*Mathf.Sin(a))*(.4f+6.4f*t)+Vector3.up*(1.2f+2.6f*t-3.7f*t*t);
                s.Lump(at,new Vector3(.045f,.06f,.045f)*(1.15f-.5f*t),4,6,white,white);
            }
            return s.Build("Woda ze zraszacza");
        }
    }
}
