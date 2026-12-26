using System.Collections.Generic;
using UnityEngine;
using static Potato.Words;
using static Potato.Models;

namespace Potato
{
    // The hall behind the garage. It is always one bay longer than needed: in the free one the outline of the
    // next belt waits on the floor. A new belt comes down onto it and the back wall moves away to make room for
    // another. Passages run along both ends of all belts, so one can walk between any two of them.
    // All belts work in step with the first one, so each of them is a copy that repeats every movement further north.
    public sealed partial class Yard
    {
        const float Bay=6.2f, FirstWall=8.1f, HallHalf=11.1f, Eaves=4.7f, Slope=13, Rise=.2309f, Flat=.9744f, HallNorth=FirstWall+Bay*(Farm.MaxBelts-1),
            FeederY=3.15f, CollectorX=6.38f, CollectorY=3.15f, HallSight=42;
        // From the first belt to the one in this bay.
        static float BayShift(int bay) => BayStart(bay)+4-BeltZ;
        static float BayStart(int bay) => FirstWall+Bay*(bay-1);

        sealed class Echo
        {
            public Transform root, slats;
            public Transform[] drums;
            public float drop;
            public readonly List<(Transform from,Transform to,MeshRenderer paint,MeshRenderer copy)> parts=new List<(Transform,Transform,MeshRenderer,MeshRenderer)>();
            public readonly List<(TextMesh from,TextMesh to)> texts=new List<(TextMesh,TextMesh)>();
            public readonly List<RowView> rows=new List<RowView>();
            public readonly RowView[] falls=new RowView[4];
        }
        // A conveyor of its own between two points. Its slats slide along the local z axis.
        const float TrackStep=.24f;
        readonly List<Transform> tracks=new List<Transform>();
        readonly List<Echo> echoes=new List<Echo>();
        readonly List<Transform> fed=new List<Transform>();
        readonly List<RowView> collected=new List<RowView>();
        readonly List<Vector3> feederWay=new List<Vector3>(), collectorWay=new List<Vector3>();
        // From the end of a belt up to the conveyor under the roof.
        const int Risen=5;
        readonly List<(Vector3 low,Vector3 high)> risers=new List<(Vector3,Vector3)>();
        readonly List<RowView> risen=new List<RowView>();
        public Target hallSign;
        Transform hallEnd, hallPlot;
        TextMesh hallPrice, hallTitle;
        int shownHall=-99, hallTold=-1, hallBays;
        bool hallReady;
        float hallShift, wallAt;
        Vector3 viewer;

        // A wall across the hall with a gate at each end, where the passages run. Above it the gable.
        void Across(Transform t,float z,bool middle)
        {
            const float gate=9.05f, open=1.5f, high=3.5f, inner=gate-open, outer=gate+open;
            m.Box(t,0,(high+Eaves)*.5f,z,2*HallHalf,Eaves-high,.2f,Red);
            if(middle)
            {
                m.Box(t,0,high*.5f,z,2*inner,high,.2f,Red);
                Wall(t,0,2,z,2*inner,4,.3f);
            }
            for(int side=-1;side<=1;side+=2)
            {
                float edge=(outer+HallHalf)*.5f;
                m.Box(t,side*edge,high*.5f,z,HallHalf-outer,high,.2f,Red);
                Wall(t,side*edge,2,z,HallHalf-outer,4,.3f);
                for(int s=-1;s<=1;s+=2) m.Box(t,side*gate+s*open,high*.5f,z,.2f,high,.32f,Milk);
                m.Box(t,side*gate,high,z,2*open+.34f,.22f,.34f,Milk);
                for(int j=0;j<28;j++)
                {
                    float x=(j+.5f)*HallHalf/28, peak=(HallHalf-x)*Rise;
                    m.Box(t,side*x,Eaves+peak*.5f,z,HallHalf/28+.01f,peak,.16f,Red);
                }
            }
            m.Box(t,0,Eaves,z,2*HallHalf,.14f,.3f,Milk);
        }
        // The front of the hall and the wall at its far end, which moves when the hall grows.
        void BuildHallEnd()
        {
            var front=m.Group(set,"Front hali",Vector3.zero);
            Across(front,FirstWall,false);
            for(int side=-1;side<=1;side+=2)
            {
                m.Box(front,7.35f*side,1.85f,7.85f,.2f,3.7f,.6f,Red);
                Wall(7.35f*side,2,7.85f,.23f,4,.6f);
                // Three windows in the gable and a round one on top.
                for(int j=0;j<2;j++) m.Box(front,side*(2.1f+j*2),5.35f,FirstWall-.1f,1.2f,.62f-.2f*j,.06f,"FFDF9A");
            }
            m.Can(front,0,6.05f,FirstWall-.09f,1.5f,.1f,Milk).localEulerAngles=Vector3.right*90;
            m.Can(front,0,6.05f,FirstWall-.12f,1.24f,.1f,"FFDF9A").localEulerAngles=Vector3.right*90;
            for(int j=0;j<2;j++) m.Box(front,0,6.05f,FirstWall-.18f,j==0?1.3f:.09f,j==0?.09f:1.3f,.05f,Milk);

            hallEnd=m.Group(root,"Tylna ściana",Vector3.zero);
            Across(hallEnd,FirstWall,true);
            for(int i=-18;i<=18;i++) m.Box(hallEnd,i*.41f,1.75f,FirstWall-.13f,.055f,3.5f,.06f,"962F25");
            for(int i=-2;i<=2;i++)
            {
                m.Box(hallEnd,i*2.7f,2.6f,FirstWall-.18f,1.9f,1.3f,.08f,"70ACBA");
                for(int t=-1;t<=1;t++)
                {
                    m.Box(hallEnd,i*2.7f+t*.93f,2.6f,FirstWall-.26f,.07f,1.36f,.08f,Milk);
                    m.Box(hallEnd,i*2.7f,2.6f+t*.64f,FirstWall-.26f,1.93f,.07f,.08f,Milk);
                }
            }
            for(int i=0;i<3;i++)
            {
                if(i<2) m.Soft(hallEnd,-3.65f+.5f*i,.24f,FirstWall-.54f,.56f,.44f,.5f,i%2==0?"EFE2C6":"D9C49A");
                m.Can(hallEnd,2.15f+.42f*i,.36f,FirstWall-.5f,.38f,.68f,i==1?Gold:"5B6670");
                m.Can(hallEnd,2.15f+.42f*i,.71f,FirstWall-.5f,.4f,.04f,Dark);
                m.Can(hallEnd,5.02f+.3f*i,.36f,FirstWall-.5f,.27f,.66f,i==0?Red:i==1?Gold:Blue);
                m.Can(hallEnd,5.02f+.3f*i,.36f,FirstWall-.5f,.09f,.72f,Milk);
            }
            for(int i=0;i<2;i++)
            {
                m.Can(hallEnd,0,1.27f+.13f*i,FirstWall-.24f,.07f,14.6f,i==0?Tin:Blue).localEulerAngles=Vector3.forward*90;
                for(int j=-3;j<=3;j++) m.Box(hallEnd,j*2.05f,1.335f,FirstWall-.2f,.06f,.3f,.1f,Dark);
            }
            m.Weld(hallEnd);
            // The gauge hangs from the roof, because there is no wall behind it.
            for(int s=-1;s<=1;s+=2) m.Can(set,-2+s*.3f,4.75f,7.32f,.04f,1.2f,Dark);
        }

        // The outline of the next belt on the floor of the free bay, and a board where it can be bought.
        // All of it has the coordinates of the first belt.
        void BuildHallPlot()
        {
            hallPlot=m.Group(root,"Miejsce na taśmę",Vector3.zero);
            const float half=6.9f, deep=.95f, dash=.46f;
            for(int s=-1;s<=1;s+=2)
            {
                for(int i=0;i<15;i++) m.Box(hallPlot,-half+(i+.5f)*2*half/15,.062f,BeltZ+s*deep,dash,.014f,.12f,Gold);
                for(int i=0;i<2;i++) m.Box(hallPlot,s*half,.062f,BeltZ+(i-.5f)*deep,.12f,.014f,dash,Gold);
            }
            for(int i=0;i<Farm.Machines;i++) m.Box(hallPlot,BeltStart+Farm.Gate(i),.06f,BeltZ,1.1f,.012f,1.2f,"DDB65A");
            m.Weld(hallPlot);
            hallSign=Hit(Kind.Hall,0,Vector3.zero,Vector3.one,true);
            var box=hallSign.GetComponent<BoxCollider>();
            box.center=Vector3.up*1.05f;
            box.size=new Vector3(2.5f,2.1f,.4f);
            var t=hallSign.transform;
            for(int s=-1;s<=1;s+=2) m.Can(t,s,.85f,.03f,.09f,1.7f,Wood);
            m.Box(t,0,1.4f,0,2.4f,.94f,.08f,Pine);
            for(int s=-1;s<=1;s+=2) m.Box(t,0,1.4f+s*.5f,0,2.5f,.08f,.13f,Gold);
            hallTitle=m.Sign(t,"",0,1.62f,-.06f,.21f);
            hallPrice=m.Sign(t,"",0,1.24f,-.06f,.32f,Gold);
        }

        // The frame, slats and drums of one belt, with coordinates of the first one.
        Transform BeltFrame(Transform frame,Transform parent,Transform[] ends)
        {
            float middle=(BeltStart+BeltEnd)*.5f, length=Farm.Length;
            m.Box(frame,middle,.76f,BeltZ,length+.16f,.1f,.66f,Dark);
            for(int s=-1;s<=1;s+=2)
            {
                m.Box(frame,middle,.85f,BeltZ+s*.425f,length+.34f,.17f,.07f,Gold);
                m.Box(frame,middle,.945f,BeltZ+s*.425f,length+.36f,.035f,.09f,Milk);
                for(int i=0;i<=6;i++)
                    m.Box(frame,BeltStart+.12f+i*(length-.24f)/6,.39f,BeltZ+s*.4f,.09f,.78f,.09f,Dark);
                m.Box(frame,middle,.2f,BeltZ+s*.4f,length-.2f,.05f,.05f,Tin);
            }
            // The slats are one mesh that slides by a single step and starts again.
            var moving=m.Group(parent,"Taśma",new Vector3(BeltStart,.872f,BeltZ));
            int count=Mathf.RoundToInt(length/SlatStep);
            for(int i=0;i<count;i++) m.Box(moving,(i+.5f)*SlatStep,0,0,SlatStep-.018f,.045f,.76f,i%8==0?"4B5F69":"3E4C55");
            m.Weld(moving);
            for(int i=0;i<2;i++)
            {
                var drum=ends[i]=m.Group(parent,"Walec",new Vector3(i==0?BeltStart:BeltEnd,.80f,BeltZ));
                m.Can(drum,0,0,0,.18f,.76f,Tin).localEulerAngles=Vector3.right*90;
                for(int j=0;j<3;j++) m.Box(drum,0,0,0,.19f,.03f,.74f,Dark,j*60);
                m.Weld(drum);
            }
            return moving;
        }

        void Track(Transform parent,Vector3 from,Vector3 to,float wide,string rail)
        {
            var t=m.Group(parent,"Podajnik",from);
            t.localRotation=Quaternion.LookRotation(to-from);
            float length=(to-from).magnitude;
            var frame=m.Group(t,"Rama",Vector3.zero);
            m.Box(frame,0,-.09f,length*.5f,wide-.06f,.07f,length,Dark);
            for(int s=-1;s<=1;s+=2) m.Box(frame,s*wide*.5f,-.02f,length*.5f,.05f,.17f,length,rail);
            m.Weld(frame);
            var moving=m.Group(t,"Listwy",Vector3.zero);
            int count=Mathf.Max(1,Mathf.FloorToInt(length/TrackStep)-1);
            float step=TrackStep;
            for(int i=0;i<count;i++) m.Box(moving,0,-.035f,(i+.5f)*step,wide-.07f,.035f,step-.03f,"3E4C55");
            m.Weld(moving);
            tracks.Add(moving);
        }

        // Floor, walls and roof of one bay. The belt in it comes later.
        void BuildShell(int bay)
        {
            float z0=BayStart(bay), mid=z0+Bay*.5f, belt=BayShift(bay)+BeltZ;
            var shell=m.Group(root,"Hala "+(bay+1),Vector3.zero);
            m.Box(shell,0,.015f,mid,2*HallHalf,.05f,Bay,"BAA080");
            const int columns=26, lines=7;
            for(int i=0;i<columns;i++) for(int j=0;j<lines;j++)
            {
                float w=2*HallHalf/columns;
                m.Box(shell,-HallHalf+(i+.5f)*w,.042f,z0+(j+.5f)*Bay/lines,w-.01f,.02f,Bay/lines-.01f,(i+j)%2==0?"C9BFA8":"8FA39B");
            }
            // The passages at both ends of the belts, with arrows to follow.
            for(int side=-1;side<=1;side+=2)
            {
                m.Box(shell,side*9.05f,.056f,mid,2.5f,.012f,Bay,"D8CDB2");
                for(int s=-1;s<=1;s+=2) m.Box(shell,side*9.05f+s*1.3f,.06f,mid,.1f,.012f,Bay,Gold);
                for(int j=0;j<2;j++) for(int s=-1;s<=1;s+=2)
                    m.Box(shell,side*9.05f+s*.2f,.066f,z0+1.4f+j*3.1f,.62f,.012f,.16f,Gold).localEulerAngles=new Vector3(0,s*45,0);
            }
            for(int i=0;i<44;i++) m.Box(shell,-6.62f+i*.3f,.058f,belt-1.24f,.3f,.012f,.09f,i%2==0?Gold:Dark);
            for(int side=-1;side<=1;side+=2)
            {
                float x=side*HallHalf;
                m.Box(shell,x,Eaves*.5f,mid,.2f,Eaves,Bay,Red);
                Wall(shell,x,2,mid,.24f,4,Bay);
                for(int i=0;i<14;i++) m.Box(shell,x+side*.12f,Eaves*.5f,z0+(i+.5f)*Bay/14,.06f,Eaves,.055f,"962F25");
                for(int k=0;k<2;k++)
                {
                    float z=mid+(k-.5f)*3;
                    m.Box(shell,x-side*.12f,2.5f,z,.08f,1.6f,2.1f,"70ACBA");
                    m.Box(shell,x+side*.12f,2.5f,z,.08f,1.6f,2.1f,"FFDF9A");
                    for(int i=-1;i<=1;i++)
                    {
                        m.Box(shell,x-side*.18f,2.5f,z+i*1.05f,.07f,1.66f,.07f,Milk);
                        m.Box(shell,x-side*.18f,2.5f+i*.8f,z,.07f,.07f,2.16f,Milk);
                    }
                }
                m.Box(shell,x-side*.16f,Eaves*.5f,z0+Bay,.3f,Eaves,.3f,"5A4135");
                float length=HallHalf/Flat+.45f;
                var slope=m.Group(shell,"Połać",new Vector3(side*length*.5f*Flat,
                    Eaves+.1f+(HallHalf-length*.5f*Flat)*Rise,mid));
                slope.localRotation=Quaternion.Euler(0,0,-side*Slope);
                m.Box(slope,0,0,0,length,.16f,Bay,"5A4135");
                Tiles(slope,length,Bay,.1f,22,14,side,"3F5A66");
            }
            // The frame of the roof.
            m.Box(shell,0,Eaves+.05f,z0+Bay-.16f,2*HallHalf,.22f,.22f,"5A4135");
            m.Box(shell,0,Eaves+1.2f,z0+Bay-.16f,.2f,2.2f,.2f,"5A4135");
            for(int side=-1;side<=1;side+=2) m.Box(shell,side*3.2f,Eaves+.95f,z0+Bay-.16f,.16f,1.8f,.16f,"5A4135");
            // The number of the belt over both passages.
            var boards=new Transform[2];
            for(int k=0;k<2;k++)
            {
                float x=k==0?-9.05f:9.05f;
                var board=boards[k]=m.Group(shell,"Numer",new Vector3(x,3.55f,z0+.35f));
                m.Box(board,0,0,0,2.3f,.56f,.08f,Pine);
                for(int s=-1;s<=1;s+=2)
                {
                    m.Box(board,0,s*.3f,0,2.4f,.07f,.12f,Gold);
                    m.Can(board,s*.9f,.75f,0,.04f,.95f,Dark);
                }
            }
            for(int i=-1;i<=1;i++)
            {
                m.Can(shell,i*4.4f,4.1f,belt-1.3f,.04f,1.7f,Dark);
                m.Can(shell,i*4.4f,3.3f,belt-1.3f,.7f,.18f,Pine);
                m.Can(shell,i*4.4f,3.18f,belt-1.3f,.5f,.1f,"FFFFBA");
            }
            m.Weld(shell);
            foreach(var board in boards) for(int s=0;s<2;s++)
                m.Sign(board,"TAŚMA "+(bay+1),0,0,s==0?-.05f:.05f,.36f).transform.localRotation=Quaternion.Euler(0,180*s,0);
            for(int s=-1;s<=1;s+=2)
            {
                var light=m.Group(shell,"Lampa",new Vector3(s*5,3.1f,belt-1.3f)).gameObject.AddComponent<Light>();
                light.type=LightType.Point; light.color=Hex("FFEBC8"); light.range=9; light.intensity=4.6f;
            }
        }

        void BuildBay(int bay,bool fresh)
        {
            float belt=BayShift(bay)+BeltZ;
            // The line itself: the same frame, copies of the six machines and rows of its own.
            var e=new Echo {root=m.Group(root,"Taśma "+(bay+1),Vector3.forward*BayShift(bay)),drums=new Transform[2],drop=fresh?2.6f:0};
            var frame=m.Group(e.root,"Rama",Vector3.zero);
            e.slats=BeltFrame(frame,e.root,e.drums);
            // Potatoes come down a chute into a small bin at the head of the belt.
            m.Can(frame,Handling.HopperX,2.02f,BeltZ,.3f,1.4f,Tin);
            m.Can(frame,Handling.HopperX,2.68f,BeltZ,.44f,.1f,Gold);
            m.Box(frame,Handling.HopperX,1.12f,BeltZ,.84f,.42f,.86f,Gold);
            m.Box(frame,Handling.HopperX,1.34f,BeltZ,.94f,.06f,.96f,Milk);
            for(int x=-1;x<=1;x+=2) for(int z=-1;z<=1;z+=2) m.Box(frame,Handling.HopperX+x*.36f,.46f,BeltZ+z*.36f,.08f,.92f,.08f,Dark);
            m.Box(frame,Handling.HopperX+.5f,1,BeltZ,.3f,.05f,.62f,Tin,-18);
            m.Weld(frame);
            Wall(e.root,-.1f,.6f,BeltZ,13.5f,1.2f,1.02f);
            foreach(var k in machines)
            {
                var still=Object.Instantiate(k.still.gameObject,e.root).transform;
                var moving=Object.Instantiate(k.moving.gameObject,e.root).transform;
                still.gameObject.SetActive(true);
                moving.gameObject.SetActive(true);
                Grounded(still); Grounded(moving);
                Pair(e,k.still,still,false);
                Pair(e,k.moving,moving,true);
            }
            for(int i=0;i<e.falls.Length;i++) e.falls[i]=NewRow(e.root);
            Lift(e.root,e.drop);
            echoes.Add(e);

            // Overhead: potatoes from the hopper to every belt, and goods from every belt to the chest.
            var way=m.Group(root,"Podajniki",Vector3.zero);
            if(bay==1)
            {
                feederWay.Add(new Vector3(Handling.HopperX,1.42f,BeltZ+.45f));
                feederWay.Add(new Vector3(Handling.HopperX,FeederY,FirstWall+.3f));
                Track(way,feederWay[0],feederWay[1],.44f,Gold);
                collectorWay.Add(new Vector3(CollectorX,1.16f,6.62f));
                collectorWay.Add(new Vector3(CollectorX,CollectorY,FirstWall+.9f));
                Track(way,collectorWay[1],collectorWay[0],.8f,Gold);
            }
            var head=new Vector3(Handling.HopperX,FeederY,belt);
            Track(way,feederWay[feederWay.Count-1],head,.44f,Gold);
            feederWay.Add(head);
            Vector3 low=new Vector3(CollectorX,.8f,belt+.3f), high=new Vector3(CollectorX,CollectorY,belt-2);
            Track(way,low,high,.8f,Gold);
            Track(way,high,collectorWay[collectorWay.Count-1],.8f,Gold);
            collectorWay.Add(high);
            risers.Add((low,high));
            Wall(way,CollectorX,.7f,belt-.35f,.9f,1.4f,1.3f);
            var hangers=m.Group(way,"Wieszaki",Vector3.zero);
            for(int s=-1;s<=1;s+=2)
            {
                m.Can(hangers,Handling.HopperX+s*.22f,4.15f,belt-.2f,.035f,2,Dark);
                m.Can(hangers,CollectorX+s*.4f,4.15f,belt-2,.035f,2,Dark);
                m.Box(hangers,CollectorX+s*.36f,.38f,belt+.1f,.07f,.76f,.07f,Dark);
            }
            m.Weld(hangers);
            while(fed.Count<Mathf.FloorToInt(Miles(feederWay)/.42f)) fed.Add(m.Soft(root,0,0,0,.19f,.145f,.155f,fed.Count%2==0?"B66B32":"C4803A"));
            while(collected.Count<Mathf.FloorToInt(Miles(collectorWay)/.55f)) collected.Add(NewRow());
            while(risen.Count<Risen*risers.Count) risen.Add(NewRow());
        }
        // Whether somebody standing here would be inside one of the belts.
        public bool OnBelt(Vector3 at)
        {
            for(int bay=1;bay<f.BeltCount;bay++) if(Mathf.Abs(at.x)<7.2f && Mathf.Abs(at.z-BeltZ-BayShift(bay))<1.2f) return true;
            return false;
        }
        // The nearest way out: the passage at the closer end of the belts.
        public static Vector3 Passage(Vector3 at) => new Vector3(at.x<0?-8.6f:8.6f,at.y,at.z);
        static void Grounded(Transform t) => Lift(t,0);
        // Remembers which part of the copy follows which part of the first machine.
        static void Pair(Echo e,Transform from,Transform to,bool moves)
        {
            for(int i=0;i<from.childCount && i<to.childCount;i++)
            {
                Transform a=from.GetChild(i), b=to.GetChild(i);
                if(moves) e.parts.Add((a,b,a.GetComponent<MeshRenderer>(),b.GetComponent<MeshRenderer>()));
                var text=a.GetComponent<TextMesh>();
                if(text) e.texts.Add((text,b.GetComponent<TextMesh>()));
                Pair(e,a,b,moves);
            }
        }
        static float Miles(List<Vector3> way)
        {
            float sum=0;
            for(int i=1;i<way.Count;i++) sum+=(way[i]-way[i-1]).magnitude;
            return sum;
        }
        static Vector3 Along(List<Vector3> way,float far)
        {
            for(int i=1;i<way.Count;i++)
            {
                float leg=(way[i]-way[i-1]).magnitude;
                if(far<=leg || i==way.Count-1) return Vector3.Lerp(way[i-1],way[i],far/leg);
                far-=leg;
            }
            return way[0];
        }

        void HallView(float dt)
        {
            int bays=f.BeltCount-1;
            // The pieces of the first machines are joined at the end of the frame that built them,
            // so copies can be made from the next one on.
            if(Time.frameCount==builtAt) return;
            bool fresh=hallReady;
            hallReady=true;
            int room=Mathf.Min(bays+1,Farm.MaxBelts-1);
            while(hallBays<room) BuildShell(++hallBays);
            while(echoes.Count<bays)
            {
                BuildBay(echoes.Count+1,fresh);
                if(fresh) Sparkle(new Vector3(-6.5f,2,BayStart(echoes.Count)+1),1.4f);
            }
            if(wallAt!=Bay*room || !fresh)
            {
                wallAt=fresh?Mathf.MoveTowards(wallAt,Bay*room,dt*4):Bay*room;
                hallEnd.localPosition=Vector3.forward*wallAt;
            }
            int offer=f.FullLine && bays<Farm.MaxBelts-1?bays:-2, cost=offer<0?0:game.PriceOf(Farm.Belts), key=offer*2+(f.cash>=cost?1:0);
            if(key!=shownHall || hallTold!=Version)
            {
                hallTold=Version;
                shownHall=key;
                SetVisible(hallPlot,offer>=0);
                SetVisible(hallSign.transform,offer>=0);
                if(offer>=0)
                {
                    hallPlot.localPosition=Vector3.forward*BayShift(bays+1);
                    hallSign.transform.SetPositionAndRotation(new Vector3(-5.6f,0,BayStart(bays+1)+2.2f),Quaternion.Euler(0,24,0));
                    hallTitle.text=L("TAŚMA "+(bays+2));
                    Caption(hallPrice,Thousands(cost)+" zł",.32f,2.2f);
                    hallPrice.color=Hex(f.cash>=cost?"B8FF7A":Gold);
                }
                foreach(var e in echoes) foreach(var (from,to) in e.texts) to.text=from.text;
            }
            if(echoes.Count==0) return;
            foreach(var e in echoes)
            {
                if(e.drop<=0) continue;
                e.drop=Mathf.Max(0,e.drop-dt*(.8f+2.2f*(2.6f-e.drop)));
                Lift(e.root,e.drop);
                if(e.drop==0) { Sparkle(new Vector3(0,1.2f,e.root.localPosition.z+BeltZ-.6f),1.6f); sound.Impact(3); }
            }
            float ax=viewer.x, az=viewer.z-20;
            if(ax*ax+az*az>HallSight*HallSight) return;
            foreach(var e in echoes) Follow(e);
            Ways(dt);
        }
        void Follow(Echo e)
        {
            e.slats.localPosition=slats.localPosition;
            for(int i=0;i<2;i++) e.drums[i].localRotation=drums[i].localRotation;
            foreach(var (from,to,paint,copy) in e.parts)
            {
                bool on=from.gameObject.activeSelf;
                if(to.gameObject.activeSelf!=on) to.gameObject.SetActive(on);
                if(!on) continue;
                to.localPosition=from.localPosition;
                to.localRotation=from.localRotation;
                to.localScale=from.localScale;
                if(paint && copy && !ReferenceEquals(paint.sharedMaterial,copy.sharedMaterial)) copy.sharedMaterial=paint.sharedMaterial;
            }
            while(e.rows.Count<f.line.Count) e.rows.Add(NewRow(e.root));
            for(int i=0;i<e.rows.Count;i++)
            {
                var v=e.rows[i];
                bool on=i<f.line.Count;
                if(v.root.gameObject.activeSelf!=on) v.root.gameObject.SetActive(on);
                if(!on) continue;
                Dress(v,f.line[i]);
                v.root.localPosition=rows[i].root.localPosition;
                v.root.localRotation=rows[i].root.localRotation;
            }
            for(int i=0;i<e.falls.Length;i++)
            {
                var v=e.falls[i];
                bool on=falling[i].root.gameObject.activeSelf;
                if(v.root.gameObject.activeSelf!=on) v.root.gameObject.SetActive(on);
                if(!on) continue;
                Dress(v,fallen[i]);
                v.root.localPosition=falling[i].root.localPosition;
                v.root.localRotation=falling[i].root.localRotation;
            }
        }
        // Potatoes and goods overhead.
        void Ways(float dt)
        {
            hallShift+=beltPace*dt;
            foreach(var t in tracks) t.localPosition=Vector3.forward*Mathf.Repeat(hallShift,TrackStep);
            float feed=Miles(feederWay), goods=Miles(collectorWay);
            bool feeding=f.hopper>0 && beltPace>0, carrying=f.line.Count>0 && f.line[0].at>Farm.Length*.8f || f.flow>0;
            for(int i=0;i<fed.Count;i++)
            {
                SetVisible(fed[i],feeding);
                if(!feeding) continue;
                float far=Mathf.Repeat(hallShift+i*feed/fed.Count,feed);
                fed[i].localPosition=Along(feederWay,far)+new Vector3(.09f*Mathf.Sin(i*2.4f),.07f,0);
                fed[i].localRotation=Quaternion.Euler(far*300,i*40,0);
            }
            for(int i=0;i<collected.Count;i++)
            {
                var v=collected[i];
                SetVisible(v.root,carrying);
                if(!carrying) continue;
                Dress(v,new Row {stage=f.Made,count=f.RowSize,flavor=FlavorOf(i)});
                // The way is stored from the chest outwards, the goods ride towards it.
                float far=Mathf.Repeat(i*goods/collected.Count-hallShift,goods);
                v.root.localPosition=Along(collectorWay,far)+new Vector3(.12f*Mathf.Sin(i*2.4f),.05f,0);
                v.root.localRotation=Quaternion.Euler(0,i*67%50-25,0);
            }
            for(int i=0;i<risen.Count;i++)
            {
                var v=risen[i];
                SetVisible(v.root,carrying);
                if(!carrying) continue;
                Dress(v,new Row {stage=f.Made,count=f.RowSize,flavor=FlavorOf(i)});
                var (low,high)=risers[i/Risen];
                float leg=(high-low).magnitude;
                v.root.localPosition=Vector3.Lerp(low,high,Mathf.Repeat(hallShift+(i%Risen)*leg/Risen,leg)/leg)+Vector3.up*.05f;
                v.root.localRotation=Quaternion.Euler(-40,0,0);
            }
        }
        int FlavorOf(int i)
        {
            int known=0;
            foreach(bool on in f.recipes) if(on) known++;
            i%=known;
            for(int k=0;k<f.recipes.Length;k++) if(f.recipes[k] && i--==0) return k;
            return 0;
        }
    }
}
