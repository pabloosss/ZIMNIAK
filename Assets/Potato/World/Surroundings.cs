using UnityEngine;
using static Potato.Models;

namespace Potato
{
    // Light, fence, meadow and everything that can be seen beyond the farm.
    public sealed partial class Yard
    {
        void Landscape()
        {
            Random.InitState(385);
            BuildAtmosphere();
            const float midX=Map.MidX, midZ=Map.MidZ,
                width=Map.East-Map.West, depth=Map.North-Map.South;
            Wall(midX,-.15f,midZ,width+6,.3f,depth+6);
            // The yard with the western fields, then the land south and east of the shop.
            const float left=Map.FarmWest+1, right=Map.FarmEast-1, door=7, south=Map.South+1.6f;
            Ground(new Vector3((left+door)*.5f,-.12f,(5+south)*.5f),new Vector3(door-left,.24f,5-south),0);
            Ground(new Vector3((right+door-.2f)*.5f,-.12f,(-8.5f+south)*.5f),new Vector3(right-door+.2f,.24f,-8.5f-south),0);
            FarmGround();
            Countryside();
            Fence();
            Meadow();
            Orchard();
            Pond();
            Road();
            Windmill(-16,15);
            Farmhouse(29,13);
            Tractor(new Vector3(12.9f,0,4.9f));
            Scarecrow(new Vector3(14.6f,0,-8.95f));
            // Lamps along the middle lane show the way to the far fields.
            for(int j=0;j<=FieldLayout.Lines;j++) LaneLamp(4.75f,FieldLayout.First+FieldLayout.Step*(.5f-j));
            Woods();
            Forest();
            BackYard();
            Yardware();
            BuildAmbience();
        }

        // The painted sheet under the farm and the pebbles on its paths.
        void FarmGround()
        {
            const float x=Map.MidX, z=Map.MidZ, w=SheetX, d=SheetZ;
            var sheet=new Sculpt();
            for(int j=0;j<2;j++) for(int i=0;i<2;i++)
                sheet.Add(new Vector3((i-.5f)*w,0,(j-.5f)*d),Vector3.up,Color.white,new Vector2(i,j));
            sheet.Quad(0,1,2,3);
            var ground=m.Land("Ziemia",1024,x,z,w,d,GroundMap,true);
            ground.SetFloat("_Turf",1);
            foreach(var (part,color) in new[]{("_GrassLow",grassA),("_GrassMid",grassB),("_GrassTop",grassC),("_Lip",lip),("_Rut",rut),
                ("_EarthLow",earthA),("_EarthMid",earthB),("_EarthTop",earthC),("_Meadow",meadow)}) ground.SetColor(part,color);
            m.Piece(root,m.Own(sheet.Build("Ziemia")),ground,new Vector3(x,.004f,z),0,1,false);
            var dice=new System.Random(3);
            var stones=new Sculpt();
            for(int j=0;j<7600;j++)
            {
                float px=Between(dice,Map.West,Map.East), pz=Between(dice,Map.South,Map.North);
                float path=Bare(px,pz);
                if(path<.06f || path>.7f && j%4!=0 || OnField(px,pz) || Mathf.Abs(px)<7.5f && pz>2.6f && pz<FirstWall || Mathf.Abs(px)<HallHalf+.2f && pz>=FirstWall && pz<HallNorth+.3f) continue;
                float size=Between(dice,.018f,.05f);
                var grey=Tone(j%3==0?"B5A68C":j%3==1?"8E8474":"C9BC9F");
                stones.Lump(new Vector3(px,size*.12f,pz),new Vector3(size*1.3f,size*.7f,size),4,6,Fade(grey,.65f),grey,.12f,j);
            }
            m.Piece(root,m.Own(stones.Build("Kamyki")),m.MeshPaint,Vector3.zero,0,1,false);
        }
        static float Between(System.Random dice,float low,float high) => low+(high-low)*(float)dice.NextDouble();
        static bool OnField(float x,float z)
        {
            for(int i=0;i<Farm.Rows;i++) if(FieldLayout.Inside(i,x,z)>-.15f) return true;
            return false;
        }

        // How far a point lies outside the flat land of the farm.
        static float Beyond(float x,float z)
        {
            float dx=Mathf.Max(0,Mathf.Abs(x-Map.MidX)-SheetX*.5f), dz=Mathf.Max(0,Mathf.Abs(z-Map.MidZ)-SheetZ*.5f-2);
            return Mathf.Sqrt(dx*dx+dz*dz);
        }
        // Size of the painted sheet: the land and a few metres of meadow around it.
        const float SheetX=98, SheetZ=148;
        static float Relief(float x,float z)
        {
            float away=Beyond(x,z);
            float rise=Ramp(0,70,away)*6.5f*Noise(x*.021f+40,z*.021f+40)+Ramp(35,210,away)*34*Noise(x*.0085f+90,z*.0085f+17);
            // The road runs through a flat valley.
            return -.05f+rise*Ramp(5,42,Mathf.Abs(z-Map.Road));
        }
        static readonly Color[] crops=System.Array.ConvertAll(
            new[]{"8FAE4B","C9B45A","6E963F","A9B95A","D8C173","5E8A3E","9C8A55","B4C267"},Hex);
        static readonly Color balk=Hex("55793A");
        // Strips of fields as far as the eye can see, with dark balks between them.
        static Color CountryColor(float x,float z)
        {
            float away=Beyond(x,z);
            var near=Color.Lerp(meadow,grassB,.35f*Noise(x*.09f,z*.09f)*Ramp(2,14,away));
            float a=.35f+.9f*Mathf.Floor(Noise(x*.007f+3,z*.007f+8)*3)/3;
            float along=x*Mathf.Cos(a)+z*Mathf.Sin(a), over=z*Mathf.Cos(a)-x*Mathf.Sin(a);
            float strip=over/15+Noise(along*.02f,over*.02f)*.5f, block=along/58;
            int i=Mathf.FloorToInt(strip), j=Mathf.FloorToInt(block);
            var crop=crops[(int)(Hash(i+300,j+200)*7.99f)];
            crop=Color.Lerp(crop,meadow,.28f+.2f*Noise(x*.12f,z*.12f));
            float edge=Mathf.Min(Mathf.Min(strip-i,1-strip+i)*15,Mathf.Min(block-j,1-block+j)*58);
            crop=Color.Lerp(balk,crop,Ramp(.3f,1.5f,edge));
            var land=Color.Lerp(near,crop,Ramp(7,24,away));
            return z>0?Color.Lerp(land,earthA,Ramp(-.5f,.4f,TrackDepth(x,z))*.8f):land;
        }
        void Countryside()
        {
            const float x=3, z=-10, w=660;
            const int around=120, rings=46;
            var s=new Sculpt();
            for(int j=0;j<=rings;j++) for(int i=0;i<=around;i++)
            {
                float a=(i%around)*2*Mathf.PI/around, r=325*Mathf.Pow((float)j/rings,1.55f);
                float px=x+Mathf.Cos(a)*r, pz=z+Mathf.Sin(a)*r;
                s.Add(new Vector3(px,Relief(px,pz),pz),
                    new Vector3(Relief(px-2,pz)-Relief(px+2,pz),4,Relief(px,pz-2)-Relief(px,pz+2)).normalized,
                    Color.white,new Vector2((px-x)/w+.5f,(pz-z)/w+.5f));
            }
            for(int j=0;j<rings;j++) for(int i=0;i<around;i++)
            {
                int o=j*(around+1)+i;
                s.Quad(o,o+1,o+around+1,o+around+2);
            }
            m.Piece(root,m.Own(s.Build("Okolica")),m.Land("Okolica",900,x,z,w,w,CountryColor),Vector3.zero,0,1,false);

            // Woods gather in patches on the hills and along the balks.
            var dice=new System.Random(21);
            var forest=new Sculpt();
            Color pineLow=Tone("274E3D"), pineHigh=Tone("5C8A57"), leafLow=Tone("3B6231"), leafHigh=Tone("8DAE4C");
            for(int j=0;j<5200;j++)
            {
                float a=Between(dice,0,2*Mathf.PI), r=Mathf.Sqrt(Between(dice,.03f,.8f))*300;
                float px=x+Mathf.Cos(a)*r, pz=z+Mathf.Sin(a)*r;
                if(Beyond(px,pz)<16 || pz>0 && Mathf.Abs(px-TrackX)<6 || Mathf.Abs(pz-Map.Road)<12) continue;
                float thick=Noise(px*.018f+11,pz*.018f+5);
                if(thick<.60f && dice.Next(26)!=0) continue;
                bool needles=Noise(px*.03f+50,pz*.03f)>.5f;
                float light=Between(dice,.85f,1.12f);
                Models.FarTree(forest,new Vector3(px,Relief(px,pz)-.3f,pz),Between(dice,4.5f,8.5f)*(needles?1.15f:1),needles,
                    Fade(needles?pineLow:leafLow,light),Fade(needles?pineHigh:leafHigh,light));
            }
            // A village with a church tower on the skyline.
            for(int j=0;j<9;j++)
            {
                float px=-92+j*8.5f+Between(dice,-2,2), pz=96+Between(dice,-9,9);
                Cottage(forest,new Vector3(px,Relief(px,pz)-.2f,pz),Between(dice,0,3),Between(dice,.9f,1.2f));
            }
            var spire=new Vector3(-60,Relief(-60,104)-.3f,104);
            forest.Tube(spire,spire+Vector3.up*13,2.1f,1.9f,4,Tone("D9CFBB"),Tone("F2EADB"));
            forest.Tube(spire+Vector3.up*13,spire+Vector3.up*21,2.5f,.05f,4,Tone("7A3B33"),Tone("A85A4B"));
            m.Piece(root,m.Own(forest.Build("Lasy")),m.MeshPaint,Vector3.zero,0,1,false);
        }
        static void Cottage(Sculpt s,Vector3 at,float turn,float size)
        {
            var along=new Vector3(Mathf.Cos(turn),0,Mathf.Sin(turn))*(4*size);
            var side=new Vector3(-along.z,0,along.x)*.7f;
            var up=Vector3.up*(3*size);
            Color wall=Tone("EDE3CE"), roof=Tone("A5513F");
            void Sheet(Vector3 a,Vector3 b,Vector3 c,Vector3 d,Vector3 normal,Color color)
            {
                normal=normal.normalized;
                s.Quad(s.Add(a,normal,Fade(color,.85f)),s.Add(b,normal,Fade(color,.85f)),s.Add(c,normal,color),s.Add(d,normal,color));
            }
            for(int k=-1;k<=1;k+=2)
            {
                Sheet(at-along+side*k,at+along+side*k,at-along+side*k+up,at+along+side*k+up,side*k,wall);
                Sheet(at-side+along*k,at+side+along*k,at-side+along*k+up,at+side+along*k+up,along*k,wall);
                var eave=at+side*(k*1.2f)+up*.92f;
                Sheet(eave-along*1.1f,eave+along*1.1f,at-along*1.1f+up*1.9f,at+along*1.1f+up*1.9f,side*k+up*.8f,roof);
                int a=s.Add(at+along*k-side+up,along*k,wall), b=s.Add(at+along*k+side+up,along*k,wall), c=s.Add(at+along*k+up*1.85f,along*k,wall);
                s.Face(a,b,c);
            }
        }

        void Fence()
        {
            void Run(Vector3 a,Vector3 b,bool solid=true)
            {
                bool alongX=Mathf.Abs(b.x-a.x)>.1f;
                float length=(b-a).magnitude;
                var c=(a+b)*.5f;
                if(solid) Wall(c.x,1,c.z,alongX?length:.2f,2,alongX?.2f:length);
                int posts=Mathf.RoundToInt(length/2);
                for(int j=0;j<=posts;j++)
                {
                    var p=Vector3.Lerp(a,b,(float)j/posts);
                    m.Box(set,p.x,.62f,p.z,.16f,1.24f,.16f,Wood);
                    m.Box(set,p.x,1.27f,p.z,.21f,.07f,.21f,Oak);
                }
                for(int h=0;h<2;h++)
                    m.Box(set,c.x,.4f+h*.48f,c.z,alongX?length:.09f,.14f,alongX?.09f:length,Oak);
            }
            Vector3 P(float x,float z) => new Vector3(x,0,z);
            Run(P(Map.West,Map.South),P(Map.East,Map.South));
            Run(P(Map.West,Map.North),P(GateWest,Map.North),false);
            Run(P(GateEast,Map.North),P(Map.East,Map.North),false);
            Run(P(Map.West,Map.South),P(Map.West,Map.North));
            Run(P(Map.East,Map.South),P(Map.East,Map.North));
            // Only the driver passes the gate. For the player the fence has no gaps.
            Wall(Map.MidX,1,Map.North,Map.East-Map.West,2,.2f);
        }
        // Where grass may grow: away from paths, beds, buildings and the pond.
        static bool Grassy(float x,float z)
        {
            if(Bare(x,z)>-.12f || OnField(x,z)) return false;
            if(x>-7.9f && x<7.9f && z>2.2f && z<FirstWall || Mathf.Abs(x)<HallHalf+.5f && z>FirstWall-.4f && z<HallNorth+.4f) return false;
            if(x<-6.7f && x>-9.6f && z>-8.5f && z<1.2f || x>6.4f && x<10.4f && z>-3.4f && z<7.2f) return false;
            if(x>11 && x<15.2f && z>-8.4f && z<-3.4f) return false;
            return !Near(x,z,PondAt.x,PondAt.z,8.4f) && Mathf.Abs(z-Map.Road)>3.3f &&
                !(Mathf.Abs(x-29)<4.2f && Mathf.Abs(z-13)<3.3f) && !Near(x,z,-16,15,2.9f);
        }
        void Meadow()
        {
            var dice=new System.Random(77);
            const float cell=9;
            grass=m.Group(root,"Łąka",Vector3.zero);
            Color[] petals={Tone("FFF6E6"),Tone("F4C63C"),Tone("D94A3A"),Tone("6D86D6"),Tone("E7A6C4")};
            Color eye=Tone("E9A72E"), straw=Tone("C2C465");
            for(float cz=Map.South-13;cz<Map.North+9;cz+=cell) for(float cx=Map.West-14;cx<Map.East+13;cx+=cell)
            {
                var s=new Sculpt();
                int tries=(int)(cell*cell*11);
                for(int j=0;j<tries;j++)
                {
                    float x=cx+Between(dice,0,cell), z=cz+Between(dice,0,cell);
                    bool inside=Map.OnFarm(x,z,-.12f);
                    // Farther from the fence the clumps get fewer and wider.
                    float off=Mathf.Max(Mathf.Max(Map.FarmWest-x,x-Map.FarmEast),Mathf.Max(Map.South-z,z-Map.FarmNorth));
                    if(!inside && dice.NextDouble()<.5f+Mathf.Clamp01(off/22)*.34f) continue;
                    if(!Grassy(x,z)) continue;
                    var ground=Tone(TurfColor(x,z));
                    var tip=Color.Lerp(Color.Lerp(ground,Tone("A7C653"),.6f),straw,inside?.08f:.32f*Noise(x*.3f,z*.3f));
                    float tall=inside?Between(dice,.07f,.15f):Between(dice,.16f,.36f)*(1+.6f*Noise(x*.21f+7,z*.21f));
                    Models.Tuft(s,dice,x,z,inside?5:6,tall,inside?.0115f:.017f+.0006f*off,ground,tip);
                    float patch=Noise(x*.33f+31,z*.33f+12);
                    if(dice.NextDouble()<(inside?.02f:.11f)*(patch>.52f?1:.12f))
                    {
                        int kind=(int)(Noise(x*.17f+70,z*.17f+3)*2.6f+Between(dice,0,2.4f));
                        Models.Blossom(s,new Vector3(x,0,z),inside?Between(dice,.13f,.2f):Between(dice,.3f,.52f),
                            kind==1?.032f:.046f,kind==0?9:kind==2?4:6,petals[Mathf.Min(4,kind)],eye,
                            new Vector3(Between(dice,-.4f,.4f),1,Between(dice,-.6f,.1f)),.9f);
                    }
                }
                if(s.Count>0) m.Piece(grass,m.Own(s.Build("Łąka")),m.GrassPaint,Vector3.zero,0,1,false);
            }
            // Fields that are not bought yet stay overgrown.
            var wild=new Sculpt();
            Color low=Tone(grassA), high=Tone("A7C653");
            for(int j=0;j<330;j++)
                Models.Tuft(wild,dice,Between(dice,-PatchX,PatchX),Between(dice,-PatchZ,PatchZ),5,Between(dice,.12f,.3f),.018f,low,high);
            var mesh=m.Own(wild.Build("Dzikie pole"));
            for(int i=0;i<overgrown.Length;i++)
                overgrown[i]=m.Piece(root,mesh,m.GrassPaint,new Vector3(FieldLayout.X(i),0,FieldLayout.Z(i)),i%2*180,1,false);
        }
        Transform grass;
        readonly Transform[] overgrown=new Transform[Farm.MaxBeds];

        void Woods()
        {
            var dice=new System.Random(12);
            for(int j=0;j<260;j++)
            {
                float a=j*2.4f, r=Between(dice,38,106), s=Between(dice,.85f,1.5f);
                float x=Map.MidX+Mathf.Cos(a)*r, z=Map.MidZ+Mathf.Sin(a)*r;
                // Leave the farm, the road, the pond and the buildings in the open.
                if(Map.Inside(x,z,3.6f) || Mathf.Abs(z-Map.Road)<5.4f || z>-3 && Mathf.Abs(x-TrackX)<3.4f) continue;
                var kind=Noise(x*.06f+4,z*.06f+9)>.56f?Models.Wild.Spruce:j%4==0?Models.Wild.Birch:Models.Wild.Oak;
                m.Tree(root,kind,j%3+(r>62?3:0),x,z,kind==Models.Wild.Spruce?s*1.2f:s,j*47);
            }
            // Bushes along the outer side of the fence.
            for(int j=0;j<150;j++)
            {
                bool east=j%2==0;
                float x=(east?Map.East+1.3f:Map.West-1.3f)+Between(dice,-.3f,.5f), z=Between(dice,Map.South+1,Map.North-1);
                m.Bush(root,j%3,x,z,Between(dice,.75f,1.35f),j*71);
            }
        }
        static bool Near(float x,float z,float px,float pz,float r) => (x-px)*(x-px)+(z-pz)*(z-pz)<r*r;

        void Orchard()
        {
            // Two rows of apple trees with a grassy alley between them and the western fence.
            for(int j=0;j<34;j++)
            {
                float x=OrchardX-(j%2)*3.6f, z=1-(j/2)*4.1f;
                m.Tree(root,Models.Wild.Apple,j%3,x,z,1.12f+.12f*(j%3),j*83);
                Trunk(x,z);
            }
            // Baskets of apples and a ladder left against a tree.
            for(int j=0;j<5;j++)
            {
                float x=OrchardX-1.9f+.25f*(j%2), z=-5.2f-j*12.6f;
                m.Can(set,x,.2f,z,.56f,.38f,Oak);
                m.Can(set,x,.39f,z,.6f,.05f,Wood);
                for(int i=0;i<9;i++) m.Round(set,x+.19f*Mathf.Cos(i*2.4f)*Mathf.Sqrt(i/9f),.42f+.03f*(i%2),z+.19f*Mathf.Sin(i*2.4f)*Mathf.Sqrt(i/9f),.15f,.14f,.15f,i%3==0?"9BBF3B":"D23F31");
                Wall(x,.3f,z,.6f,.6f,.6f);
            }
            for(int s=-1;s<=1;s+=2) m.Limb(set,new Vector3(OrchardX-1.2f,0,-14.5f+s*.28f),new Vector3(OrchardX-.3f,2.6f,-14.5f+s*.17f),.07f,Oak);
            for(int j=0;j<7;j++) m.Box(set,OrchardX-1.2f+.9f*(j+1)/8,2.6f*(j+1)/8,-14.5f,.06f,.05f,.5f,Oak);
            for(int j=0;j<5;j++)
            {
                float x=-5+(j<3?j:j-2.5f)*1.41f, y=j<3?.69f:1.88f, z=Map.South-1.87f;
                m.Can(set,x,y,z,1.38f,1.35f,"DAA03A").localEulerAngles=Vector3.right*90;
                m.Can(set,x,y,z+.681f,1.22f,.035f,"F5CB70").localEulerAngles=Vector3.right*90;
                for(int s=-1;s<=1;s+=2)
                    m.Can(set,x,y,z+s*.36f,1.405f,.064f,Pine).localEulerAngles=Vector3.right*90;
            }
        }
        const float OrchardX=-17;
        // Nobody walks through a trunk.
        void Trunk(float x,float z,float wide=.5f) => Wall(x,1.2f,z,wide,2.4f,wide);

        // Trees with a winding path between them. In the clearing lies a pile of logs around an old fireplace.
        void Forest()
        {
            var dice=new System.Random(41);
            var stand=new System.Collections.Generic.List<Vector2>();
            for(int j=0;j<900 && stand.Count<76;j++)
            {
                float x=Between(dice,Map.ForestWest,Map.East-.9f), z=Between(dice,Map.South+1.2f,Map.ForestNorth);
                if(Near(x,z,Map.ClearingX,Map.ClearingZ,Map.Clearing) || ForestPath(x,z)>-1.1f || Near(x,z,30,-38,2.4f)) continue;
                if(stand.Exists(p => Near(x,z,p.x,p.y,2.5f))) continue;
                stand.Add(new Vector2(x,z));
                // A spruce is wide down to the ground, so it stays out of the path.
                var kind=j%5==0?Models.Wild.Birch:j%3==0||ForestPath(x,z)>-2.6f?Models.Wild.Oak:Models.Wild.Spruce;
                m.Tree(root,kind,j%3,x,z,Between(dice,1,1.5f),j*47);
                Trunk(x,z,.55f);
            }
            for(int j=0;j<34;j++)
            {
                float x=Between(dice,Map.ForestWest,Map.East-1), z=Between(dice,Map.South+1,Map.ForestNorth+1);
                if(Near(x,z,Map.ClearingX,Map.ClearingZ,Map.Clearing-.6f) || ForestPath(x,z)>-.5f) continue;
                m.Bush(root,j%3,x,z,Between(dice,.55f,.95f),j*71);
            }
            // Toadstools in rings along the path.
            for(int j=0;j<26;j++)
            {
                float x=Between(dice,Map.ForestWest,Map.East-1), z=Between(dice,Map.South+1,Map.ForestNorth), tall=Between(dice,.09f,.2f);
                m.Can(set,x,tall*.5f,z,tall*.42f,tall,Milk);
                m.Round(set,x,tall,z,tall*1.35f,tall*.8f,tall*1.35f,j%3==0?"9A6338":Red);
            }
            const float cx=Map.ClearingX, cz=Map.ClearingZ;
            for(int j=0;j<11;j++)
            {
                float a=j*2*Mathf.PI/11;
                m.Round(set,cx+.72f*Mathf.Cos(a),.08f,cz+.72f*Mathf.Sin(a),.36f,.26f,.32f,j%2==0?"8C8F90":"A39C8C");
            }
            m.Can(set,cx,.02f,cz,1.2f,.05f,"3A2F29");
            for(int j=0;j<5;j++)
            {
                float a=j*1.257f;
                m.Limb(set,new Vector3(cx+.42f*Mathf.Cos(a),.05f,cz+.42f*Mathf.Sin(a)),new Vector3(cx,.42f,cz),.11f,j%2==0?Wood:"5A4135");
            }
            for(int j=0;j<3;j++)
            {
                float a=.6f+j*2.05f;
                Vector3 mid=new Vector3(cx+2.3f*Mathf.Cos(a),.24f,cz+2.3f*Mathf.Sin(a)), along=new Vector3(-Mathf.Sin(a),0,Mathf.Cos(a))*.95f;
                m.Limb(set,mid-along,mid+along,.46f,"7A5638");
                Wall(mid.x,.25f,mid.z,1.2f,.5f,1.2f);
            }
            for(int j=0;j<6;j++)
            {
                float y=.24f+.4f*(j<3?0:j<5?1:2), z=cz+4+(j<3?j-1:j<5?j-3.5f:0)*.46f;
                m.Limb(set,new Vector3(cx-1.3f,y,z),new Vector3(cx+1.3f,y,z),.45f,j%2==0?"7A5638":"8A6540");
            }
            Wall(cx,.6f,cz+4,2.7f,1.2f,1.5f);
        }
        // How deep a point lies inside the path from the lane to the clearing, in metres. It winds a little.
        static float ForestPath(float x,float z)
        {
            float way=-1000;
            if(z<Map.PondZ && z>Map.ClearingZ-2) way=1.1f-Mathf.Abs(x-ForestLine(z));
            return Mathf.Max(way,Map.Clearing-1.6f-Mathf.Sqrt((x-Map.ClearingX)*(x-Map.ClearingX)+(z-Map.ClearingZ)*(z-Map.ClearingZ)));
        }
        static float ForestLine(float z)
        {
            float t=Mathf.Clamp01((Map.PondZ-7-z)/(Map.PondZ-7-Map.ClearingZ));
            return Mathf.Lerp(22.2f,Map.ClearingX,Mathf.SmoothStep(0,1,t))+1.3f*Mathf.Sin(z*.24f)*t;
        }

        // Behind the hall: grandpa's old cart, a well, stacked crates and a heap of straw.
        void BackYard()
        {
            var well=new Vector3(-16.4f,0,33);
            m.Can(set,well.x,.42f,well.z,1.7f,.84f,"9B9284");
            m.Can(set,well.x,.86f,well.z,1.86f,.1f,"7F786C");
            m.Can(set,well.x,.9f,well.z,1.36f,.05f,"26313A");
            for(int s=-1;s<=1;s+=2)
            {
                m.Box(set,well.x+s*.86f,1.35f,well.z,.12f,1.9f,.12f,Wood);
                m.Box(set,well.x,2.5f,well.z+s*.42f,2.3f,.07f,1.02f,Red).localEulerAngles=new Vector3(s*32,0,0);
            }
            m.Can(set,well.x,1.85f,well.z,.16f,1.7f,Oak).localEulerAngles=Vector3.forward*90;
            m.Can(set,well.x,1.5f,well.z,.025f,.7f,Milk);
            m.Can(set,well.x,1.1f,well.z,.34f,.3f,Tin);
            Wall(well.x,1,well.z,1.8f,2,1.8f);
            var cart=m.Group(set,"Stary wóz",new Vector3(4,0,41.1f));
            cart.localRotation=Quaternion.Euler(0,14,0);
            m.Box(cart,0,.78f,0,3,.12f,1.5f,Oak);
            for(int s=-1;s<=1;s+=2)
            {
                m.Box(cart,0,1.02f,s*.75f,3,.36f,.07f,"9A6338");
                for(int j=-1;j<=1;j+=2)
                {
                    m.Can(cart,j*.95f,.55f,s*.92f,1.1f,.09f,Wood).localEulerAngles=Vector3.right*90;
                    m.Can(cart,j*.95f,.55f,s*.98f,.26f,.09f,Dark).localEulerAngles=Vector3.right*90;
                }
                m.Limb(cart,new Vector3(1.5f,.72f,s*.4f),new Vector3(3.1f,.18f,s*.3f),.09f,Wood);
            }
            for(int j=0;j<3;j++) Hay(3.2f+j*.85f,41.2f-.2f*j,14+j*9,.84f);
            Wall(4,.7f,41.1f,3.4f,1.4f,2.2f);
            for(int j=0;j<7;j++)
            {
                float x=12.4f+(j<4?j%2:j<6?j-4:.5f)*1.02f, z=39.4f+(j<4?j/2:.5f)*.98f, y=.4f+(j<4?0:j<6?.78f:1.56f);
                m.Box(set,x,y,z,.92f,.74f,.88f,j%2==0?Oak:"B9824D");
                for(int s=-1;s<=1;s+=2) m.Box(set,x,y+s*.26f,z-.45f,.95f,.1f,.04f,Wood);
            }
            Wall(12.9f,1.1f,39.9f,2.1f,2.2f,2);
            Barrel(-9.4f,40.2f,1,Tin);
            Barrel(-8.7f,40.9f,.85f,Tin);
            for(int j=0;j<5;j++) Hay(-22.6f+(j%3)*1.05f,6.4f+j/3*.1f,3+j*7,j<3?0:.46f);
            Wall(-21.5f,.5f,6.4f,3.2f,1,.9f);
            // The house, the mill and the water stop everybody.
            Wall(29,2,13,7.6f,4,5.7f);
            Wall(24.85f,.12f,13,.9f,.24f,1.7f);
            Wall(-16,2,15,4,4,4);
            for(int j=0;j<12;j++)
            {
                float a=j*Mathf.PI/6, r=Bank(a)-1.1f;
                Wall(PondAt.x+Mathf.Cos(a)*r,1,PondAt.z+Mathf.Sin(a)*r,2.6f,2,2.6f);
            }
        }
        static float Bank(float a) => 6.5f*(1+.09f*Mathf.Sin(2*a+1)+.05f*Mathf.Sin(3*a+.4f)+.02f*Mathf.Sin(7*a));
        void Pond()
        {
            waterPaint=m.Special("Water","4F9FB4");
            const int around=72;
            Vector3 At(float a,float k,float y) => new Vector3(Mathf.Cos(a)*Bank(a)*k,y,Mathf.Sin(a)*Bank(a)*k);
            var water=new Sculpt();
            int middle=water.Add(new Vector3(0,.035f,0),Vector3.up,new Color(0,0,0,0));
            for(int j=1;j<=6;j++) for(int i=0;i<=around;i++)
            {
                float k=j/6f;
                water.Add(At(i*2*Mathf.PI/around,k*1.015f,.035f),Vector3.up,new Color(k*k,k*k,k*k,0));
            }
            for(int i=0;i<around;i++)
            {
                water.Face(middle,1+i,2+i);
                for(int j=0;j<5;j++)
                {
                    int o=1+j*(around+1)+i;
                    water.Quad(o,o+1,o+around+1,o+around+2);
                }
            }
            m.Piece(root,m.Own(water.Build("Woda")),waterPaint,PondAt,0,1,false);
            // A low sandy bank that rises from the water and falls back to the grass.
            var bank=new Sculpt();
            float[] reach={.97f,1.03f,1.09f,1.17f,1.27f}, level={.01f,.075f,.1f,.06f,-.01f};
            Color wet=Tone("8A7350"), sand=Tone("C2A673"), turf=Tone("86A447");
            Color[] tones={wet,sand,sand,Color.Lerp(sand,turf,.6f),turf};
            for(int i=0;i<=around;i++) for(int j=0;j<5;j++)
            {
                float a=i*2*Mathf.PI/around;
                var out_=new Vector3(Mathf.Cos(a),0,Mathf.Sin(a));
                var p=At(a,reach[j],level[j]);
                bank.Add(p,(Vector3.up+out_*(j<2?-.35f:j>2?.2f:0)).normalized,Fade(tones[j],1),new Vector2(p.x,p.z));
            }
            for(int i=0;i<around;i++) for(int j=0;j<4;j++)
            {
                int o=i*5+j;
                bank.Quad(o,o+1,o+5,o+6);
            }
            var dice=new System.Random(6);
            for(int j=0;j<80;j++)
            {
                float a=Between(dice,0,6.283f), size=Between(dice,.1f,.34f)*(j%5==0?1.5f:1);
                var grey=Tone(j%3==0?"8C8F90":j%3==1?"A39C8C":"76797C");
                bank.Lump(At(a,Between(dice,.99f,1.1f),.05f),new Vector3(size*1.2f,size*.62f,size),7,10,Fade(grey,.6f),Fade(grey,1.08f),.1f,j);
            }
            m.Piece(root,m.Own(bank.Build("Brzeg")),m.MeshPaint,PondAt);
            var plants=new Sculpt();
            Color stem=Tone("4C7434"), blade=Tone("93B053"), head=Tone("6B4426");
            for(int j=0;j<17;j++)
            {
                float a=j*.37f+1.6f+Between(dice,-.1f,.1f);
                var foot=At(a,Between(dice,.95f,1.04f),0);
                Models.Tuft(plants,dice,foot.x,foot.z,20,1.05f,.022f,stem,blade);
                for(int n=0;n<4;n++)
                {
                    var p=foot+new Vector3(Between(dice,-.28f,.28f),0,Between(dice,-.28f,.28f));
                    float h=Between(dice,1,1.5f);
                    plants.Tube(p,p+Vector3.up*h,.012f,.008f,5,stem,Fade(blade,1,.5f));
                    plants.Tube(p+Vector3.up*h,p+Vector3.up*(h+.24f),.034f,.03f,7,Fade(head,.9f,.5f),Fade(head,1.2f,.55f));
                }
            }
            for(int j=0;j<13;j++)
            {
                float a=j*.55f+3.4f, k=Between(dice,.5f,.86f), size=Between(dice,.2f,.36f);
                var p=At(a,k,.05f);
                var green=Fade(Tone("5B9146"),Between(dice,.85f,1.15f));
                int c=plants.Add(p,Vector3.up,Fade(green,.8f)), first=plants.Count;
                // A round leaf with a notch.
                for(int n=0;n<=12;n++)
                {
                    float b=a+.25f+n*(2*Mathf.PI-.5f)/12;
                    plants.Add(p+new Vector3(Mathf.Cos(b)*size,.004f,Mathf.Sin(b)*size),Vector3.up,green);
                }
                for(int n=0;n<12;n++) plants.Face(c,first+n,first+n+1);
                if(j%3==0) for(int ring=0;ring<2;ring++)
                    Models.Blossom(plants,p+Vector3.up*(.03f+ring*.03f),0,.15f-.04f*ring,8,Tone(j%2==0?"FBE3EC":"FFF8EC"),Tone("F2AE38"),Vector3.up,0,false);
            }
            m.Piece(root,m.Own(plants.Build("Szuwary")),m.LeafPaint,PondAt);
            // A small jetty on the side of the farm.
            for(int j=0;j<9;j++) m.Box(set,PondAt.x-7.7f+j*.3f,.32f,PondAt.z+.4f,.27f,.05f,1.25f,Wood);
            for(int s=-1;s<=1;s+=2)
            {
                m.Box(set,PondAt.x-6.5f,.25f,PondAt.z+.4f+s*.5f,2.7f,.09f,.09f,Wood);
                for(int j=0;j<2;j++) m.Can(set,PondAt.x-6.9f+j*1.55f,.24f,PondAt.z+.4f+s*.6f,.12f,.9f,"805236");
            }
        }
        // A long flat strip along the road. It is cut every few metres, because one plank of that length
        // is too much for the outline, which gets thicker with the distance of a corner.
        void Strip(float half,float z,float wide,float y,string color)
        {
            var s=new Sculpt();
            int cuts=Mathf.CeilToInt(half/8)*2;
            for(int j=0;j<=cuts;j++)
                for(int e=-1;e<=1;e+=2)
                {
                    float x=Mathf.Lerp(-half,half,(float)j/cuts);
                    int o=s.Add(new Vector3(3+x,y,Map.Road+z+e*wide*.5f),Vector3.up,new Color(1,1,1,0),new Vector2(x,e*wide*.5f));
                    if(j>0 && e>0) s.Quad(o-3,o-2,o-1,o);
                }
            m.Piece(set,m.Own(s.Build("Pas drogi")),m.Paint(color),Vector3.zero,0,1,false);
        }
        void Road()
        {
            Strip(320,0,5,.014f,"6E6A63");
            for(int e=-1;e<=1;e+=2)
            {
                Strip(320,e*2.75f,.7f,.004f,"C6A06B");
                Strip(150,e*2.25f,.09f,.018f,Milk);
            }
            for(int j=-24;j<=24;j++) m.Box(set,3+j*3.6f,.012f,Map.Road,1.7f,.012f,.14f,Milk);
            for(int j=-3;j<=3;j++)
            {
                float x=3+j*11;
                m.Can(set,x,3.2f,Map.Road+3.5f,.2f,6.4f,Wood);
                m.Box(set,x,5.9f,Map.Road+3.5f,.12f,.14f,1.7f,Wood);
                for(int s=-1;s<=1;s+=2)
                {
                    m.Can(set,x,6.06f,Map.Road+3.5f+s*.7f,.1f,.2f,Milk);
                    if(j<3) m.Box(set,x+5.5f,6.08f,Map.Road+3.5f+s*.7f,11,.025f,.025f,Dark);
                }
            }
        }
        void Windmill(float x,float z)
        {
            var tower=new Sculpt();
            var foot=new Vector3(x,0,z);
            tower.Tube(foot,foot+Vector3.up*.9f,2.25f,2.12f,28,Tone("7F786C"),Tone("A79E8E"));
            tower.Tube(foot+Vector3.up*.9f,foot+Vector3.up*6.2f,2.02f,1.45f,28,Tone("E2D6BF"),Tone("FAF2E2"));
            tower.Tube(foot+Vector3.up*6.1f,foot+Vector3.up*6.4f,1.72f,1.72f,28,Tone("5C4230"),Tone("7A5638"));
            tower.Tube(foot+Vector3.up*6.4f,foot+Vector3.up*7.3f,1.72f,1.1f,28,Tone("8A3A30"),Tone("A5483B"));
            tower.Tube(foot+Vector3.up*7.3f,foot+Vector3.up*7.95f,1.1f,.05f,28,Tone("A5483B"),Tone("BC5A4A"));
            m.Piece(root,m.Own(tower.Build("Wieża")),m.MeshPaint,Vector3.zero);
            m.Can(set,x,.88f,z,4.26f,.06f,"9B9284");
            m.Can(set,x,6.12f,z,3.4f,.05f,"5A4135");
            m.Box(set,x,1.05f,z-2.06f,1.15f,2.1f,.5f,"5A4135");
            m.Box(set,x,1.03f,z-2.29f,.92f,1.94f,.1f,Pine);
            m.Round(set,x+.33f,1.02f,z-2.36f,.07f,.07f,.07f,Gold);
            foreach(float y in new[]{3.1f,4.75f})
            {
                float front=z-Mathf.Lerp(2.02f,1.45f,(y-.9f)/5.3f);
                m.Box(set,x+.55f,y,front+.06f,.62f,.78f,.16f,Wood);
                m.Box(set,x+.55f,y,front+.01f,.48f,.64f,.12f,Window);
                m.Box(set,x+.55f,y,front-.05f,.05f,.64f,.05f,Milk);
            }
            m.Can(set,x,5.6f,z-1.75f,.3f,.9f,Dark).localEulerAngles=Vector3.right*90;
            blades=m.Group(root,"Wiatrak",new Vector3(x,5.6f,z-2.25f));
            m.Round(blades,0,0,-.05f,.5f,.5f,.5f,Gold);
            for(int i=0;i<4;i++)
            {
                var arm=m.Group(blades,"Skrzydło",Vector3.zero);
                arm.localEulerAngles=Vector3.forward*i*90;
                m.Box(arm,0,2,0,.13f,4,.13f,Wood);
                m.Box(arm,.42f,2.6f,.03f,.7f,2.6f,.02f,"EFE2C6");
                for(int j=0;j<8;j++) m.Box(arm,.36f,1.32f+j*.366f,0,.86f,.045f,.05f,Wood);
                m.Box(arm,.79f,2.6f,0,.05f,2.65f,.06f,Wood);
            }
            m.Weld(blades);
        }
        // Overlapping rows of tiles. The slope descends along the local X axis of the plane.
        void Tiles(Transform slope,float length,float width,float top,int rows,int columns,int down,string color)
        {
            float step=length/rows, piece=width/columns;
            for(int j=0;j<rows;j++) for(int i=0;i<columns;i++)
            {
                float shift=(j%2)*.5f*piece, z=-width*.5f+(i+.5f)*piece+shift*.6f-.15f*piece;
                m.Box(slope,down*(-length*.5f+(j+.5f)*step),top+.012f,z,step*1.3f,.034f,piece*.965f,color,-down*2.2f);
            }
        }
        void Farmhouse(float x,float z)
        {
            m.Box(set,x,1.7f,z,7.4f,3.4f,5.4f,"EFE2C6");
            m.Box(set,x,.22f,z,7.62f,.5f,5.62f,"9B9284");
            for(int s=-1;s<=1;s+=2) for(int e=-1;e<=1;e+=2)
                m.Box(set,x+s*3.68f,1.9f,z+e*2.68f,.2f,3,.2f,Wood);
            for(int s=-1;s<=1;s+=2)
            {
                var slope=m.Group(set,"Połać",new Vector3(x+s*2.05f,4.25f,z));
                slope.localRotation=Quaternion.Euler(0,0,-s*27);
                m.Box(slope,0,0,0,4.75f,.16f,6.2f,"5A4135");
                Tiles(slope,4.75f,6.2f,.09f,11,15,s,"A85A40");
                // The window side looks at the yard.
                float w=z+s*1.6f;
                m.Box(set,x-3.7f,1.9f,w,.1f,1.42f,1.3f,Milk);
                m.Box(set,x-3.73f,1.9f,w,.1f,1.22f,1.1f,Window);
                m.Box(set,x-3.78f,1.9f,w,.05f,1.24f,.06f,Milk);
                m.Box(set,x-3.78f,1.9f,w,.05f,.06f,1.12f,Milk);
                for(int e=-1;e<=1;e+=2) m.Box(set,x-3.75f,1.9f,w+e*.9f,.07f,1.4f,.48f,Pine);
                FlowerBox(new Vector3(x-3.95f,1.12f,w),1.3f,(int)(s*2+7));
            }
            for(int j=0;j<9;j++)
            {
                float peak=2.05f-j*.225f;
                for(int s=-1;s<=1;s+=2)
                for(int e=-1;e<=1;e+=2)
                    m.Box(set,x+s*(j+.5f)*.41f,3.3f+peak*.5f,z+e*2.62f,.42f,peak,.14f,"EFE2C6");
            }
            m.Box(set,x-3.72f,1.2f,z,.14f,2.3f,1.25f,Milk);
            m.Box(set,x-3.78f,1.15f,z,.1f,2.1f,1.02f,Pine);
            m.Round(set,x-3.86f,1.1f,z+.36f,.08f,.08f,.08f,Gold);
            m.Box(set,x-4.15f,.12f,z,.9f,.24f,1.7f,"9B9284");
            m.Box(set,x+1.5f,5.3f,z+1.2f,.7f,1.9f,.7f,"974548");
            m.Box(set,x+1.5f,6.22f,z+1.2f,.84f,.14f,.84f,"9B9284");
        }
        void FlowerBox(Vector3 at,float length,int seed)
        {
            m.Box(set,at.x,at.y,at.z,.24f,.2f,length,Wood);
            var dice=new System.Random(seed);
            var s=new Sculpt();
            Color low=Tone("4B7B35"), high=Tone("90B04C");
            Color[] petals={Tone("E2503F"),Tone("F7C948"),Tone("F3B5CB")};
            for(int j=0;j<26;j++)
            {
                float z=Between(dice,-.46f,.46f)*length;
                Models.Tuft(s,dice,Between(dice,-.07f,.07f),z,4,.2f,.018f,low,high);
                if(j%2==0) Models.Blossom(s,new Vector3(Between(dice,-.12f,.09f),.06f,z),Between(dice,.08f,.2f),.055f,6,petals[j/2%3],Tone("8A5A22"),new Vector3(-.8f,.8f,Between(dice,-.4f,.4f)),.4f);
            }
            m.Piece(root,m.Own(s.Build("Kwiaty w skrzynce")),m.LeafPaint,at+Vector3.up*.09f);
        }
        void Barrel(float x,float z,float size,string hoop)
        {
            var s=new Sculpt();
            Color low=Tone("6E4A30"), high=Tone("A8794E");
            for(int j=0;j<14;j++)
            {
                float a=j*2*Mathf.PI/14, b=(j+.94f)*2*Mathf.PI/14;
                var stave=Fade(Color.Lerp(low,high,Hash(j,(int)(x*10))),1);
                for(int k=0;k<4;k++)
                {
                    float y0=k*.25f, y1=y0+.25f, r0=.34f+.075f*Mathf.Sin(y0*Mathf.PI), r1=.34f+.075f*Mathf.Sin(y1*Mathf.PI);
                    Vector3 V(float t,float r,float y) => new Vector3(Mathf.Cos(t)*r,y,Mathf.Sin(t)*r)*size;
                    var n=V((a+b)*.5f,1,0).normalized;
                    s.Quad(s.Add(V(a,r0,y0),n,stave,new Vector2(y0,a*.4f)),s.Add(V(b,r0,y0),n,stave,new Vector2(y0,b*.4f)),
                        s.Add(V(a,r1,y1),n,stave,new Vector2(y1,a*.4f)),s.Add(V(b,r1,y1),n,stave,new Vector2(y1,b*.4f)));
                }
            }
            m.Piece(root,m.Own(s.Build("Beczka")),m.MeshPaint,new Vector3(x,0,z));
            m.Can(set,x,size*.93f,z,.66f*size,.05f,"5A4135");
            foreach(float y in new[]{.14f,.4f,.62f,.86f})
                m.Can(set,x,y*size,z,2*size*(.352f+.075f*Mathf.Sin(y*Mathf.PI)),.045f,hoop);
        }
        void Hay(float x,float z,float turn,float y=0)
        {
            var t=m.Group(set,"Kostka słomy",new Vector3(x,y,z));
            t.localRotation=Quaternion.Euler(0,turn,0);
            m.Box(t,0,.23f,0,.95f,.46f,.5f,"DAA03A");
            for(int s=-1;s<=1;s+=2) m.Box(t,s*.25f,.23f,0,.03f,.475f,.515f,"805236");
        }
        // Things that make the yard look lived in. All of them stand clear of the walkways.
        void Yardware()
        {
            Barrel(-8.35f,3.2f,.95f,Tin);
            Barrel(-8.95f,3.9f,.8f,Tin);
            Hay(-8.6f,5.4f,8);
            Hay(-8.5f,6.45f,-6);
            Hay(-8.6f,5.9f,87,.46f);
            Hay(14.7f,7.1f,4); Hay(13.6f,7.2f,-9); Hay(14.2f,7.15f,2,.46f);
            Barrel(10.9f,7.2f,.9f,Dark);
            Wall(-8.6f,.6f,4.9f,1.3f,1.2f,4.6f);
            Wall(14.1f,.23f,7.15f,2.2f,.46f,.8f);
            Wall(14.2f,.69f,7.15f,1,.46f,.6f);
            // A weather vane on the ridge of the garage.
            m.Can(set,0,6.1f,5.2f,.05f,1.3f,Dark);
            m.Box(set,0,6.35f,5.2f,.9f,.035f,.035f,Dark);
            m.Box(set,0,6.35f,5.2f,.035f,.035f,.9f,Dark);
            m.Soft(set,0,6.83f,5.2f,.5f,.27f,.1f,Gold);
            m.Soft(set,.22f,7,5.2f,.17f,.19f,.09f,Gold);
            m.Box(set,-.27f,6.98f,5.2f,.2f,.2f,.04f,Gold,35);
            m.Box(set,.34f,6.99f,5.2f,.09f,.035f,.03f,Red);
            // Lanterns on both sides of the garage opening.
            for(int s=-1;s<=1;s+=2)
            {
                m.Box(set,s*7.26f,2.72f,2.72f,.06f,.06f,.32f,Dark);
                m.Can(set,s*7.26f,2.62f,2.58f,.24f,.05f,Dark);
                m.Can(set,s*7.26f,2.48f,2.58f,.15f,.24f,Lamp);
                m.Can(set,s*7.26f,2.34f,2.58f,.2f,.04f,Dark);
                NightLamp(s*7.1f,2.45f,2.3f,7);
            }
        }
        void Tractor(Vector3 at)
        {
            var t=m.Group(set,"Traktor",at);
            t.localRotation=Quaternion.Euler(0,-152,0);
            // Bonnet, grille and cab floor.
            m.Box(t,0,.92f,.78f,.72f,.56f,1.5f,Red);
            m.Can(t,0,1.17f,.78f,.7f,1.48f,Red).localEulerAngles=Vector3.right*90;
            m.Box(t,0,.98f,1.53f,.6f,.62f,.06f,Dark);
            for(int j=-3;j<=3;j++) m.Box(t,j*.075f,.98f,1.57f,.02f,.56f,.03f,Tin);
            for(int s=-1;s<=1;s+=2) for(int j=0;j<4;j++) m.Box(t,s*.365f,.95f,.5f+j*.16f,.02f,.3f,.06f,Dark);
            m.Box(t,0,.72f,-.35f,.8f,.3f,1.5f,Dark);
            m.Box(t,0,1.02f,.0f,.7f,.5f,.16f,Red);
            var wheel=m.Can(t,0,1.42f,-.14f,.42f,.035f,Dark);
            wheel.localEulerAngles=Vector3.right*-28;
            m.Limb(t,new Vector3(0,1.2f,0),new Vector3(0,1.42f,-.14f),.045f,Tin);
            m.Soft(t,0,1.14f,-.66f,.56f,.16f,.5f,"805236");
            m.Soft(t,0,1.42f,-.9f,.54f,.5f,.14f,"805236");
            m.Can(t,.24f,1.75f,1.05f,.08f,.95f,Tin);
            m.Can(t,.24f,1.6f,1.05f,.14f,.4f,Dark);
            for(int s=-1;s<=1;s+=2)
            {
                m.Can(t,s*.3f,1.2f,1.56f,.19f,.1f,Tin).localEulerAngles=Vector3.right*90;
                m.Can(t,s*.3f,1.2f,1.6f,.15f,.06f,Lamp).localEulerAngles=Vector3.right*90;
                for(int e=0;e<2;e++) m.Limb(t,new Vector3(s*.56f,1.3f,-1f+e*.95f),new Vector3(s*.52f,2.72f,-.95f+e*.85f),.055f,Dark);
                // Bent mudguards over the rear wheels.
                for(int j=0;j<7;j++)
                {
                    float a=(28+j*21)*Mathf.Deg2Rad;
                    var plate=m.Box(t,s*.78f,.72f+Mathf.Sin(a)*.82f,-.5f+Mathf.Cos(a)*.82f,.46f,.035f,.33f,Red);
                    plate.localEulerAngles=Vector3.right*(90-a*Mathf.Rad2Deg);
                }
                Wheel(t,new Vector3(s*.78f,.72f,-.5f),1.44f,.4f,s);
                Wheel(t,new Vector3(s*.6f,.42f,1.2f),.84f,.27f,s);
            }
            m.Box(t,0,2.75f,-.52f,1.3f,.08f,1.35f,Red);
            m.Box(t,0,2.8f,-.52f,1.1f,.05f,1.1f,Milk);
            Wall(at.x,1,at.z,2.5f,2,3);
        }
        void Wheel(Transform t,Vector3 at,float size,float width,int side)
        {
            var hub=m.Group(t,"Koło",at);
            hub.localEulerAngles=Vector3.forward*90;
            m.Can(hub,0,0,0,size*.94f,width,Dark);
            // Tread blocks give the tyre a grip.
            for(int j=0;j<20;j++)
            {
                float a=j*Mathf.PI/10;
                for(int e=-1;e<=1;e+=2)
                    m.Box(hub,Mathf.Cos(a+e*.08f)*size*.47f,e*width*.24f,Mathf.Sin(a+e*.08f)*size*.47f,size*.07f,width*.44f,size*.07f,Dark)
                        .localRotation=Quaternion.Euler(0,-a*Mathf.Rad2Deg,0)*Quaternion.Euler(e*22,0,0);
            }
            m.Can(hub,0,-side*width*.46f,0,size*.56f,.09f,Gold);
            m.Can(hub,0,-side*width*.52f,0,size*.2f,.09f,Dark);
            for(int j=0;j<6;j++) m.Can(hub,Mathf.Cos(j*1.047f)*size*.19f,-side*width*.56f,Mathf.Sin(j*1.047f)*size*.19f,.045f,.05f,Tin);
        }
        void Scarecrow(Vector3 at)
        {
            var t=m.Group(set,"Strach na wróble",at);
            t.localRotation=Quaternion.Euler(0,62,0);
            m.Can(t,0,.95f,0,.09f,1.9f,Wood);
            m.Box(t,0,1.42f,0,1.7f,.08f,.08f,Wood);
            m.Box(t,0,1.2f,0,.52f,.74f,.28f,Blue);
            for(int s=-1;s<=1;s+=2)
            {
                m.Box(t,s*.48f,1.41f,0,.62f,.21f,.22f,Blue);
                m.Box(t,s*.86f,1.4f,0,.16f,.13f,.13f,Gold);
                m.Round(t,s*.08f,1.88f,-.165f,.05f,.06f,.04f,Dark);
            }
            m.Round(t,0,1.84f,0,.36f,.4f,.36f,"DAA03A");
            m.Can(t,0,2.03f,0,.68f,.05f,Pine);
            m.Can(t,0,2.15f,0,.36f,.24f,Pine);
        }
        void LaneLamp(float x,float z)
        {
            m.Can(set,x,1.2f,z,.13f,2.4f,Wood);
            m.Can(set,x,.1f,z,.24f,.2f,"9B9284");
            m.Box(set,x-.2f,2.3f,z,.62f,.08f,.08f,Wood);
            m.Limb(set,new Vector3(x-.02f,1.98f,z),new Vector3(x-.3f,2.28f,z),.06f,Wood);
            m.Can(set,x-.44f,2.19f,z,.05f,.14f,Red);
            m.Can(set,x-.44f,2.1f,z,.3f,.07f,Red);
            m.Round(set,x-.44f,1.97f,z,.21f,.24f,.21f,Lamp);
            m.Can(set,x-.44f,1.84f,z,.2f,.05f,Red);
            NightLamp(x-.44f,1.97f,z,8.5f);
        }
    }
}
