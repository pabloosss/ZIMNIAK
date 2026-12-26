using System.Collections.Generic;
using UnityEngine;
using static Potato.Words;
using static Potato.Models;

namespace Potato
{
    // The hall behind the garage. Every belt bought after the first one adds a bay with a whole line in it,
    // and the back wall moves away to make room. All belts work in step with the first one, so each of them
    // is a copy that repeats every movement a few metres further north.
    public sealed partial class Yard
    {
        const float Bay=4.1f, FirstWall=7.6f, FeederY=2.75f, CollectorX=6.38f, CollectorY=.62f, HallSight=34;
        // From the first belt to the one in this bay.
        static float BayShift(int bay) => FirstWall+Bay*bay-1-BeltZ;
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
        public Target hallSign;
        Transform hallEnd, hallPlot;
        TextMesh hallPrice, hallTitle;
        int shownHall=-99, hallTold=-1;
        bool hallReady;
        float hallShift, wallAt;
        Vector3 viewer;

        // The back wall, its windows and whatever stands along it. All of it moves when the hall grows.
        void BuildHallEnd()
        {
            hallEnd=m.Group(root,"Tylna ściana",Vector3.zero);
            m.Box(hallEnd,0,1.85f,7.6f,14.8f,3.7f,.2f,Red);
            Wall(hallEnd,0,2,7.55f,15,4,.3f);
            for(int i=-18;i<=18;i++) m.Box(hallEnd,i*.4f,1.85f,7.47f,.055f,3.7f,.06f,"962F25");
            for(int side=-1;side<=1;side+=2)
            {
                for(int j=0;j<18;j++)
                {
                    float peak=1.9f-j*.092f;
                    m.Box(hallEnd,side*(j+.5f)*.4f,3.42f+.5f*peak,7.6f,.41f,peak,.16f,Red);
                }
                for(int j=0;j<3;j++)
                {
                    float x=side*(1+j*2);
                    m.Box(hallEnd,x,2.48f,7.3f,1.48f,1.09f,.08f,"70ACBA");
                    for(int t=-1;t<=1;t++)
                    {
                        m.Box(hallEnd,x+t*.73f,2.48f,7.21f,.065f,1.13f,.08f,Milk);
                        m.Box(hallEnd,x,2.48f+t*.54f,7.21f,1.5f,.07f,.08f,Milk);
                    }
                }
            }
            for(int i=0;i<3;i++)
            {
                if(i<2) m.Soft(hallEnd,-3.65f+.5f*i,.24f,7.06f,.56f,.44f,.5f,i%2==0?"EFE2C6":"D9C49A");
                m.Can(hallEnd,2.15f+.42f*i,.36f,7.1f,.38f,.68f,i==1?Gold:"5B6670");
                m.Can(hallEnd,2.15f+.42f*i,.71f,7.1f,.4f,.04f,Dark);
                m.Can(hallEnd,5.02f+.3f*i,.36f,7.1f,.27f,.66f,i==0?Red:i==1?Gold:Blue);
                m.Can(hallEnd,5.02f+.3f*i,.36f,7.1f,.09f,.72f,Milk);
            }
            for(int i=0;i<2;i++)
            {
                m.Can(hallEnd,0,1.27f+.13f*i,7.36f,.07f,13.8f,i==0?Tin:Blue).localEulerAngles=Vector3.forward*90;
                for(int j=-3;j<=3;j++) m.Box(hallEnd,j*2.05f,1.335f,7.4f,.06f,.3f,.1f,Dark);
            }
            m.Weld(hallEnd);
            // The gauge hangs from the roof, because the wall behind it may go.
            for(int s=-1;s<=1;s+=2) m.Can(set,-2+s*.3f,4.75f,7.32f,.04f,1.2f,Dark);
        }

        // Pegs and a rope around the next bay, and a board where it can be bought.
        void BuildHallPlot()
        {
            hallPlot=m.Group(root,"Miejsce na taśmę",Vector3.zero);
            var rope=new Sculpt();
            Color wood=Tone(Oak), line=Tone(Milk);
            void Side(Vector3 a,Vector3 b,int count)
            {
                for(int j=0;j<count;j++)
                {
                    Vector3 one=Vector3.Lerp(a,b,(float)j/count), two=Vector3.Lerp(a,b,(j+1f)/count), mid=(one+two)*.5f+Vector3.up*.33f;
                    rope.Tube(one,one+Vector3.up*.5f,.05f,.045f,8,wood,wood);
                    rope.Tube(one+Vector3.up*.44f,mid,.018f,.018f,6,line,line);
                    rope.Tube(mid,two+Vector3.up*.44f,.018f,.018f,6,line,line);
                }
            }
            const float half=7.35f, near=.25f, far=Bay+.1f;
            Side(new Vector3(-half,0,near),new Vector3(-half,0,far),2);
            Side(new Vector3(-half,0,far),new Vector3(half,0,far),7);
            Side(new Vector3(half,0,far),new Vector3(half,0,near),2);
            m.Piece(hallPlot,m.Own(rope.Build("Sznur wokół hali")),m.MeshPaint,Vector3.zero);
            hallSign=Hit(Kind.Hall,0,Vector3.zero,Vector3.one,true);
            var box=hallSign.GetComponent<BoxCollider>();
            box.center=Vector3.up*1.05f;
            box.size=new Vector3(2.1f,2.1f,.4f);
            var t=hallSign.transform;
            for(int s=-1;s<=1;s+=2) m.Can(t,s*.8f,.85f,.03f,.09f,1.7f,Wood);
            m.Box(t,0,1.4f,0,2,.94f,.08f,Pine);
            for(int s=-1;s<=1;s+=2) m.Box(t,0,1.4f+s*.5f,0,2.1f,.08f,.13f,Gold);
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

        void BuildBay(int bay,bool fresh)
        {
            float z0=BayStart(bay), mid=z0+Bay*.5f, belt=BayShift(bay)+BeltZ;
            var shell=m.Group(root,"Hala "+(bay+1),Vector3.zero);
            m.Box(shell,0,.015f,mid,14.8f,.05f,Bay,"BAA080");
            for(int i=0;i<24;i++) for(int j=0;j<7;j++)
                m.Box(shell,-6.95f+i*.605f,.042f,z0+(j+.5f)*Bay/7,.595f,.02f,Bay/7-.01f,(i+j)%2==0?"C9BFA8":"8FA39B");
            for(int i=0;i<44;i++) m.Box(shell,-6.62f+i*.3f,.058f,belt-1.04f,.3f,.012f,.09f,i%2==0?Gold:Dark);
            // The eastern wall is closed. The western side stays open, so one can walk between the belts.
            m.Box(shell,7.35f,1.85f,mid,.2f,3.7f,Bay,Red);
            for(int i=0;i<10;i++) m.Box(shell,7.47f,1.85f,z0+(i+.5f)*Bay/10,.06f,3.7f,.055f,"962F25");
            m.Box(shell,7.23f,2.5f,mid,.08f,1.09f,1.9f,"70ACBA");
            for(int i=-1;i<=1;i++) { m.Box(shell,7.18f,2.5f,mid+i*.95f,.07f,1.13f,.065f,Milk); m.Box(shell,7.18f,2.5f+i*.54f,mid,.07f,.07f,1.95f,Milk); }
            Wall(shell,7.35f,2,mid,.23f,4,Bay);
            m.Box(shell,-7.26f,1.89f,z0+Bay,.3f,3.78f,.3f,Milk);
            m.Box(shell,-7.3f,3.52f,mid,.24f,.26f,Bay,Milk);
            m.Box(shell,0,3.56f,z0+Bay-.16f,14.6f,.2f,.2f,"5A4135");
            Wall(shell,-7.26f,1.9f,z0+Bay,.3f,3.8f,.3f);
            for(int side=-1;side<=1;side+=2)
            {
                var slope=m.Group(shell,"Połać",new Vector3(3.93f*side,4.57f,8.22f+Bay*(bay-.5f)));
                slope.localRotation=Quaternion.Euler(0,0,-side*13);
                m.Box(slope,0,0,0,8.2f,.19f,Bay,"5A4135");
                Tiles(slope,8.2f,Bay,.1f,17,10,side,"3F5A66");
            }
            var board=m.Group(shell,"Numer",new Vector3(-7.52f,2.96f,mid+.4f));
            board.localRotation=Quaternion.Euler(0,90,0);
            m.Box(board,0,0,0,1.9f,.52f,.08f,Pine);
            for(int s=-1;s<=1;s+=2) m.Box(board,0,s*.28f,0,2,.07f,.12f,Gold);
            for(int i=-1;i<=1;i++)
            {
                m.Can(shell,i*4.4f,3.35f,belt-1.3f,.04f,1.1f,Dark);
                m.Can(shell,i*4.4f,2.86f,belt-1.3f,.58f,.16f,Pine);
                m.Can(shell,i*4.4f,2.75f,belt-1.3f,.4f,.1f,"FFFFBA");
            }
            m.Weld(shell);
            m.Sign(board,"TAŚMA "+(bay+1),0,0,-.05f,.32f);
            var light=m.Group(shell,"Lampa",new Vector3(0,2.7f,belt-1.3f)).gameObject.AddComponent<Light>();
            light.type=LightType.Point; light.color=Hex("FFEBC8"); light.range=8.5f; light.intensity=5;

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

            // Overhead: potatoes from the hopper. By the eastern wall: goods on their way to the chest.
            var way=m.Group(shell,"Podajniki",Vector3.zero);
            float before=bay==1?FirstWall+.9f:BayShift(bay-1)+BeltZ;
            if(bay==1)
            {
                feederWay.Add(new Vector3(Handling.HopperX,1.42f,BeltZ+.45f));
                feederWay.Add(new Vector3(Handling.HopperX,FeederY,before));
                Track(way,feederWay[0],feederWay[1],.44f,Gold);
                collectorWay.Add(new Vector3(CollectorX,1.16f,6.62f));
                collectorWay.Add(new Vector3(CollectorX,CollectorY,FirstWall+1.9f));
                Track(way,collectorWay[1],collectorWay[0],.8f,Gold);
            }
            var head=new Vector3(Handling.HopperX,FeederY,belt);
            Track(way,feederWay[feederWay.Count-1],head,.44f,Gold);
            feederWay.Add(head);
            var tail=new Vector3(CollectorX,CollectorY,belt+.45f);
            Track(way,tail,collectorWay[collectorWay.Count-1],.8f,Gold);
            collectorWay.Add(tail);
            var hangers=m.Group(way,"Wieszaki",Vector3.zero);
            for(int s=-1;s<=1;s+=2) m.Can(hangers,Handling.HopperX+s*.22f,3.35f,belt-.2f,.035f,1.2f,Dark);
            for(int s=-1;s<=1;s+=2) for(int j=0;j<2;j++) m.Box(hangers,CollectorX+s*.36f,.27f,belt+.3f-j*2,.07f,.54f,.07f,Dark);
            m.Weld(hangers);
            Wall(shell,CollectorX,.4f,mid,.86f,.8f,Bay);
            while(fed.Count<Mathf.FloorToInt(Miles(feederWay)/.42f)) fed.Add(m.Soft(root,0,0,0,.19f,.145f,.155f,fed.Count%2==0?"B66B32":"C4803A"));
            while(collected.Count<Mathf.FloorToInt(Miles(collectorWay)/.55f)) collected.Add(NewRow());
        }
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
            while(echoes.Count<bays)
            {
                BuildBay(echoes.Count+1,fresh);
                if(!fresh) wallAt=Bay*echoes.Count;
                else Sparkle(new Vector3(-6.5f,2,BayStart(echoes.Count)+1),1.4f);
            }
            if(wallAt!=Bay*bays || !fresh)
            {
                wallAt=fresh?Mathf.MoveTowards(wallAt,Bay*bays,dt*3):Bay*bays;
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
                    hallPlot.localPosition=Vector3.forward*BayStart(bays+1);
                    hallSign.transform.SetPositionAndRotation(new Vector3(-8.7f,0,BayStart(bays+1)+1.5f),Quaternion.Euler(0,52,0));
                    hallTitle.text=L("TAŚMA "+(bays+2));
                    hallPrice.text=cost.ToString("#,0",System.Globalization.CultureInfo.InvariantCulture).Replace(',',' ')+" zł";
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
            float ax=viewer.x, az=viewer.z-14;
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
        // Potatoes overhead and goods by the wall.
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
