using UnityEngine;
using static Potato.Models;

namespace Potato
{
    // Golden beds, the hives with their bees, the bell by the lane and the old fence behind the sixth field.
    public sealed partial class Yard
    {
        const int Bees=16, HiveCount=3, GoldSparks=4;
        static readonly Vector3 BellAt=new Vector3(6.75f,0,-8.05f), HivesAt=new Vector3(-12.3f,0,-1.6f);
        static readonly Vector3[] bellBeams={new Vector3(-.78f,0,0),new Vector3(.78f,0,0)};
        public Target bell;
        Transform bellSwing, oldFence;
        readonly Transform[] hives=new Transform[HiveCount], bees=new Transform[Bees];
        // Frames of single golden patches. On golden soil every patch is one, so there the flowers are enough.
        readonly Transform[] goldBeds=new Transform[Farm.OldLand*Farm.Patches];
        Mesh goldFrame;
        readonly Transform[] goldSparks=new Transform[24];
        float beeTrip=-1, bellMove;
        int seenFlights;
        Vector3 beeGoal;

        void BuildBoosts()
        {
            BuildBell();
            BuildHives();
            BuildOldFence();
            var frame=new Sculpt();
            Color low=new Color(.72f,.72f,.72f,0), high=new Color(1,1,1,0);
            for(int s=-1;s<=1;s+=2)
            {
                frame.Tube(new Vector3(-PatchX,.17f,s*(PatchZ-.06f)),new Vector3(PatchX,.17f,s*(PatchZ-.06f)),.05f,.05f,8,low,high);
                frame.Tube(new Vector3(s*(PatchX-.06f),.17f,-PatchZ),new Vector3(s*(PatchX-.06f),.17f,PatchZ),.05f,.05f,8,low,high);
                for(int j=-1;j<=1;j+=2)
                {
                    var corner=new Vector3(s*(PatchX-.06f),0,j*(PatchZ-.06f));
                    frame.Tube(corner,corner+Vector3.up*.3f,.06f,.06f,10,low,high);
                    frame.Lump(corner+Vector3.up*.36f,Vector3.one*.1f,8,12,low,high,0,1);
                }
            }
            goldFrame=m.Own(frame.Build("Złote pole"));
            for(int i=0;i<goldSparks.Length;i++) goldSparks[i]=m.Round(root,0,0,0,.05f,.05f,.05f,Lamp);
        }

        void BuildBell()
        {
            bell=Hit(Kind.Bell,0,BellAt+Vector3.up*1.1f,new Vector3(1.9f,2.2f,.5f));
            Ground(BellAt+Vector3.up*.5f,new Vector3(2,1,.6f),1);
            var t=m.Group(bell.transform,"Dzwonnica",Vector3.down*1.1f);
            foreach(var at in bellBeams)
            {
                m.Box(t,at.x,.06f,0,.34f,.12f,.62f,"9B9284");
                m.Box(t,at.x,1.15f,0,.15f,2.2f,.15f,Wood);
                m.Box(t,at.x*.79f,1.98f,0,.09f,.52f,.1f,Wood,Mathf.Sign(at.x)*-45);
            }
            m.Box(t,0,2.26f,0,2.02f,.15f,.2f,Oak);
            for(int s=-1;s<=1;s+=2) m.Box(t,0,2.52f,s*.24f,2.3f,.06f,.62f,Pine).localEulerAngles=Vector3.right*(s*32);
            m.Box(t,0,2.69f,0,2.36f,.08f,.12f,Gold);
            m.Weld(t);
            bellSwing=m.Group(bell.transform,"Dzwon",Vector3.up*1.08f);
            m.Can(bellSwing,0,-.08f,0,.07f,.16f,Dark);
            var shape=new Sculpt();
            Color dark=new Color(.6f,.6f,.6f,0), light=new Color(1,1,1,0);
            float[] level={-.12f,-.18f,-.3f,-.48f,-.62f,-.7f}, wide={.06f,.17f,.21f,.25f,.33f,.36f};
            for(int i=1;i<level.Length;i++) shape.Tube(new Vector3(0,level[i],0),new Vector3(0,level[i-1],0),wide[i],wide[i-1],24,Color.Lerp(light,dark,(i-1)/6f),Color.Lerp(light,dark,(i-2)/6f));
            m.Piece(bellSwing,m.Own(shape.Build("Dzwon")),m.Paint(Gold),Vector3.zero);
            m.Can(bellSwing,0,-.6f,0,.03f,.26f,Dark);
            m.Round(bellSwing,0,-.75f,0,.13f,.13f,.13f,Dark);
            // The rope that the player pulls.
            m.Can(bellSwing,.3f,-.72f,-.02f,.028f,.72f,"E8D9B0");
            m.Round(bellSwing,.3f,-1.09f,-.02f,.07f,.1f,.07f,Red);
        }

        void BuildHives()
        {
            string[] coats={"FFE2A6","CDE8D5","F3C9B4"};
            for(int i=0;i<HiveCount;i++)
            {
                var at=HivesAt+Vector3.back*(1.55f*i);
                var t=hives[i]=m.Group(root,"Ul "+(i+1),at);
                t.localRotation=Quaternion.Euler(0,-90+(i-1)*7,0);
                for(int x=-1;x<=1;x+=2) for(int z=-1;z<=1;z+=2) m.Box(t,x*.3f,.13f,z*.24f,.08f,.26f,.08f,Wood);
                for(int j=0;j<3;j++)
                {
                    m.Box(t,0,.43f+.31f*j,0,.8f,.29f,.68f,coats[i]);
                    m.Box(t,0,.285f+.31f*j,0,.84f,.03f,.72f,Milk);
                }
                m.Box(t,0,1.24f,0,.98f,.08f,.86f,Pine);
                m.Box(t,0,1.3f,0,.7f,.05f,.6f,Oak);
                m.Box(t,0,.34f,-.35f,.4f,.05f,.02f,Dark);
                m.Box(t,0,.29f,-.44f,.5f,.03f,.2f,Oak);
                m.Box(t,.0f,.74f,-.352f,.2f,.17f,.02f,Gold,45);
                m.Weld(t);
                var box=t.gameObject.AddComponent<BoxCollider>();
                box.center=Vector3.up*.65f;
                box.size=new Vector3(.9f,1.3f,.8f);
                Ground(at+Vector3.up*.5f,new Vector3(1,1,1),1);
            }
            for(int i=0;i<Bees;i++)
            {
                var t=bees[i]=m.Group(root,"Pszczoła",Vector3.zero);
                if(i>0) { Copy(bees[0],t); continue; }
                m.Soft(t,0,0,0,.085f,.085f,.14f,Gold);
                m.Soft(t,0,0,-.03f,.09f,.09f,.034f,Dark);
                m.Soft(t,0,0,.085f,.07f,.07f,.07f,Dark);
                for(int s=-1;s<=1;s+=2) m.Box(t,s*.07f,.055f,0,.11f,.008f,.055f,Milk,s*22);
                m.Fuse(t);
            }
        }

        // Grandpa's farm ended here. The fence goes down with the first field bought behind it.
        void BuildOldFence()
        {
            var t=oldFence=m.Group(root,"Stary płot",Vector3.zero);
            // It runs behind the second line of fields by the lane and behind the first line of the outer ones.
            const float inner=FieldLayout.First-FieldLayout.Step*1.5f, outer=FieldLayout.First-FieldLayout.Step*.5f-1, west=-28.9f, east=35.5f;
            void Run(Vector3 from,Vector3 to)
            {
                float length=(to-from).magnitude;
                bool along=Mathf.Abs(to.x-from.x)>.1f;
                int posts=Mathf.RoundToInt(length/1.9f);
                for(int j=0;j<=posts;j++)
                {
                    var at=Vector3.Lerp(from,to,(float)j/posts);
                    m.Box(t,at.x,.5f,at.z,.13f,1+.1f*Hash(j,31),.13f,Wood,(Hash(j,7)-.5f)*7);
                }
                var middle=(from+to)*.5f;
                for(int h=0;h<2;h++) m.Box(t,middle.x-(along?0:.08f),.36f+h*.4f,middle.z-(along?.08f:0),along?length:.05f,.12f,along?.05f:length,"8C7355",along?(Hash(h,(int)to.x+50)-.5f)*.8f:0);
                var wall=m.Group(t,"Kolizja",middle+Vector3.up*.6f);
                wall.gameObject.AddComponent<BoxCollider>().size=new Vector3(along?length:.2f,1.2f,along?.2f:length);
            }
            void Line(float x,float z,float toX,float toZ)
            {
                Vector3 a=new Vector3(x,0,z), b=new Vector3(toX,0,toZ);
                int parts=Mathf.CeilToInt((b-a).magnitude/8);
                for(int j=0;j<parts;j++) Run(Vector3.Lerp(a,b,(float)j/parts),Vector3.Lerp(a,b,(j+1f)/parts));
            }
            Line(Map.FarmWest+.2f,outer,west,outer); Line(west,inner,west,outer); Line(west,inner,1.9f,inner);
            Line(4.7f,inner,east,inner); Line(east,inner,east,outer); Line(east,outer,Map.FarmEast-.2f,outer);
            const float z=inner;
            var board=m.Group(t,"Tablica",new Vector3(5.75f,.95f,z+.1f));
            m.Box(board,0,0,0,1.75f,.72f,.06f,Pine);
            m.Box(board,0,.38f,0,1.85f,.07f,.1f,Oak);
            m.Weld(t);
            // The board is read from the lane, by somebody who walks south.
            var face=m.Group(t,"Napis",new Vector3(5.75f,.95f,z+.1f));
            face.localRotation=Quaternion.Euler(0,180,0);
            m.Sign(face,"ZA PŁOTEM",0,.14f,-.04f,.19f);
            m.Sign(face,"jeszcze "+(Farm.Rows-Farm.OldLand)+" pól",0,-.15f,-.04f,.13f,Gold);
        }

        void BoostsView(float dt)
        {
            SetVisible(oldFence,f.Fields<=Farm.OldLand);
            BellView(dt);
            BeesView(dt);
            GoldView();
        }
        public void RingBell() => bellMove=0;
        void BellView(float dt)
        {
            SetVisible(bell.transform,f.owns[Farm.Bell]);
            if(!f.owns[Farm.Bell]) return;
            bellMove+=dt;
            float swing=f.Ringing?1:0;
            bellSwing.localRotation=Quaternion.Slerp(bellSwing.localRotation,Quaternion.Euler(0,0,swing*34*Mathf.Sin(bellMove*5.2f)),Mathf.Clamp01(dt*9));
        }
        int HivesShown => !f.owns[Farm.Hives]?0:Mathf.Min(HiveCount,1+f.extra[Farm.Hives]/4);
        // The swarm hums by the hives, flies to a field in a cloud, works there and comes back.
        void BeesView(float dt)
        {
            int homes=HivesShown;
            for(int i=0;i<HiveCount;i++) SetVisible(hives[i],i<homes);
            if(game.BeeFlights!=seenFlights)
            {
                seenFlights=game.BeeFlights;
                beeTrip=0;
                beeGoal=new Vector3(FieldLayout.Middle(game.beeField),.75f,FieldLayout.Centre(game.beeField));
            }
            const float work=1.7f;
            float away=Vector3.Distance(HivesAt,beeGoal)/14+.3f;
            if(beeTrip>=0) beeTrip+=dt;
            if(beeTrip>2*away+work) beeTrip=-1;
            float part=beeTrip<0?0:beeTrip<away?beeTrip/away:beeTrip<away+work?1:1-(beeTrip-away-work)/away;
            part=part*part*(3-2*part);
            float t=Time.time;
            for(int i=0;i<Bees;i++)
            {
                SetVisible(bees[i],homes>0 && night<.5f);
                if(homes==0) continue;
                var home=HivesAt+new Vector3(.75f,.75f,-1.55f*(i%homes));
                float a=t*(2.1f+.37f*(i%5))+i*2.4f, wide=Mathf.Lerp(.45f,.9f,part);
                var hum=new Vector3(Mathf.Cos(a)*wide*(1+2.2f*part*(.4f+i%3*.3f)),.22f*Mathf.Sin(a*1.7f+i),Mathf.Sin(a*1.3f)*wide);
                var at=Vector3.Lerp(home,beeGoal,part)+hum+Vector3.up*(2.2f*Mathf.Sin(part*Mathf.PI));
                var step=at-bees[i].position;
                bees[i].position=at;
                step.y*=.3f;
                if(step.sqrMagnitude>.000001f) bees[i].rotation=Quaternion.LookRotation(step);
            }
        }
        void GoldView()
        {
            int next=0;
            float t=Time.time;
            for(int i=0;i<f.Area;i++)
            {
                var p=f.plots[i];
                bool gold=p.golden && p.soil!=Soil.Empty;
                if(i<goldBeds.Length)
                {
                    if(gold && !goldBeds[i]) goldBeds[i]=m.Piece(beds[i].transform,goldFrame,m.Paint(Gold),Vector3.down*.02f);
                    if(goldBeds[i]) SetVisible(goldBeds[i],gold);
                }
                if(!gold || detailShown[i]!=Close) continue;
                for(int j=0;j<GoldSparks && next<goldSparks.Length;j++,next++)
                {
                    float k=Mathf.Repeat(t*.45f+j*.25f+i*.37f,1);
                    float a=j*2.4f+i;
                    SetVisible(goldSparks[next],true);
                    goldSparks[next].position=beds[i].transform.position+new Vector3(Mathf.Cos(a)*1.9f,.25f+k*1.2f,Mathf.Sin(a)*1.8f);
                    goldSparks[next].localScale=Vector3.one*(.075f*Mathf.Sin(k*Mathf.PI));
                }
            }
            for(;next<goldSparks.Length;next++) SetVisible(goldSparks[next],false);
        }
    }
}
