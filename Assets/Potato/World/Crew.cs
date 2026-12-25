using UnityEngine;
using UnityEngine.AI;
using static Potato.Models;

namespace Potato
{
    // The hired people. The rules decide what each of them does and when it is finished,
    // the figures only walk there and show the work.
    public sealed partial class Yard
    {
        sealed class Person
        {
            public Transform root, unit, legL, legR, armR, load;
            public Walker walker;
            public Barrow barrow;
            public float stride, work;
        }
        // Walks along the NavMesh. When there is no path, or something blocks it, the figure goes
        // straight ahead to the end of this walk instead of standing still.
        sealed class Walker
        {
            readonly Transform who;
            readonly NavMeshAgent agent;
            Vector3 goal, seen;
            bool sent, straight;
            float stuck;

            public Walker(Transform figure,bool mesh)
            {
                who=figure;
                seen=who.position;
                if(!mesh || !NavMesh.SamplePosition(who.position,out var spot,3,NavMesh.AllAreas)) return;
                who.position=spot.position;
                agent=who.gameObject.AddComponent<NavMeshAgent>();
                agent.radius=.24f; agent.height=1.84f; agent.acceleration=16; agent.angularSpeed=420;
                // Nobody waits in a queue and nobody is pushed off the path by the others.
                agent.obstacleAvoidanceType=ObstacleAvoidanceType.NoObstacleAvoidance;
            }
            public void Stop()
            {
                if(sent && agent && agent.isOnNavMesh) agent.ResetPath();
                sent=false;
                stuck=0;
                if(!straight || !agent) return;
                straight=false;
                if(NavMesh.SamplePosition(who.position,out _,1,NavMesh.AllAreas)) agent.enabled=true;
            }
            // True while the figure is still on its way.
            public bool Go(Vector3 to,float near,float speed,float dt)
            {
                var gap=to-who.position;
                gap.y=0;
                if(gap.sqrMagnitude<=near*near) { Stop(); return false; }
                if(!straight && agent && agent.isOnNavMesh)
                {
                    agent.speed=speed;
                    if(!sent || (goal-to).sqrMagnitude>.01f)
                    {
                        goal=to;
                        sent=true;
                        stuck=0;
                        agent.SetDestination(to);
                    }
                    var step=who.position-seen;
                    step.y=0;
                    seen=who.position;
                    stuck=step.magnitude<.15f*speed*dt?stuck+dt:0;
                    if(stuck<.7f) return true;
                    straight=true;
                    agent.enabled=false;
                }
                var next=Vector3.MoveTowards(who.position,new Vector3(to.x,who.position.y,to.z),speed*dt);
                who.rotation=Quaternion.LookRotation(gap);
                who.position=next;
                return true;
            }
        }
        readonly Person[] crew=new Person[Farm.Hires];

        void BuildCrew()
        {
            // skin, hair, shirt, trousers, hat
            var looks=new[]{
                new[]{"E3A071","4A2F20","C7792E","4B5B73","D8452F"},
                new[]{"F0B78C","B9722E","5E9A45","5A4A3A","DAA03A"},
                new[]{"D99468","2F2320","2F9A86","37485C","FFC23C"},
                new[]{"F2BE98","8A3B24","B84B7A","6A4B5E","F2EFE4"},
                new[]{"E8AE84","2E221C","3F6FA8","4A4038","E2B455"},
                new[]{"F4C6A0","D9A441","D9733B","4E6B4A","EAC36A"},
                new[]{"DB9C74","B9B4AA","7A5C9A","3F4A55","C98F2E"}};
            for(int i=0;i<crew.Length;i++) crew[i]=MakePerson(i,looks[i]);
        }
        Person MakePerson(int i,string[] look)
        {
            string skin=look[0], hair=look[1], shirt=look[2], cloth=look[3], hat=look[4];
            bool woman=i==2 || i==3 || i==5, farmer=Farm.Talent(i)==Post.Field;
            var p=new Person {root=m.Group(root,"Pracownik "+(i+1),Resting(i))};
            var unit=p.unit=m.Group(p.root,"Postać",Vector3.zero);
            p.legL=m.Group(unit,"L",new Vector3(-.115f,.73f,0));
            p.legR=m.Group(unit,"P",new Vector3(.115f,.73f,0));
            foreach(var leg in new[]{p.legL,p.legR})
            {
                m.Can(leg,0,-.24f,0,.185f,.56f,cloth);
                m.Can(leg,0,-.58f,0,.165f,.24f,Dark);
                m.Soft(leg,0,-.665f,.05f,.18f,.13f,.32f,Dark);
                m.Weld(leg);
            }
            var torso=m.Group(unit,"Tułów",Vector3.zero);
            m.Soft(torso,0,1.03f,0,woman?.45f:.51f,.66f,.33f,shirt);
            m.Soft(torso,0,.83f,0,.455f,.34f,.34f,cloth);
            m.Can(torso,0,1.3f,0,.13f,.14f,skin);
            m.Soft(torso,0,1.485f,.005f,.31f,.36f,.32f,skin);
            m.Soft(torso,0,1.55f,-.045f,.35f,.32f,.33f,hair);
            for(int s=-1;s<=1;s+=2)
            {
                m.Round(torso,s*.063f,1.5f,.155f,.032f,.046f,.022f,Dark);
                m.Soft(torso,s*.1f,1.445f,.135f,.06f,.035f,.03f,"E58C6C");
                m.Soft(torso,s*.225f,1.225f,0,.17f,.16f,.17f,shirt);
                if(woman) for(int j=0;j<3;j++) m.Soft(torso,s*(.15f+.006f*j),1.42f-.07f*j,-.03f,.1f,.11f,.12f,hair);
            }
            m.Limb(torso,new Vector3(-.225f,1.22f,0),new Vector3(-.285f,.99f,.06f),.125f,shirt);
            m.Limb(torso,new Vector3(-.285f,1.0f,.055f),new Vector3(-.3f,.83f,.2f),.085f,skin);
            m.Soft(torso,0,1.46f,.172f,.04f,.045f,.045f,"E58C6C");
            for(int j=-2;j<=2;j++) m.Round(torso,j*.017f,1.392f+.0045f*j*j,.158f-.002f*j*j,.021f,.013f,.014f,Red);
            if(i==0 || i==6) m.Soft(torso,0,1.385f,.105f,.24f,.13f,.15f,hair);
            if(farmer)
            {
                m.Soft(torso,0,1.655f,-.02f,.7f,.06f,.68f,hat);
                m.Soft(torso,0,1.715f,-.02f,.36f,.27f,.35f,hat);
            }
            else
            {
                m.Soft(torso,0,1.665f,-.02f,.36f,.19f,.35f,hat);
                if(i!=3) m.Soft(torso,0,1.645f,.19f,.27f,.04f,.2f,hat);
            }
            // An apron for the stall, braces for everyone else.
            if(i==3) m.Box(torso,0,.93f,.172f,.32f,.5f,.03f,Milk);
            else for(int s=-1;s<=1;s+=2) m.Limb(torso,new Vector3(s*.115f,.95f,.17f),new Vector3(s*.13f,1.29f,-.02f),.05f,cloth);
            m.Weld(torso);
            // The right arm turns the crank and swings the spade.
            p.armR=m.Group(unit,"Ręka",new Vector3(.225f,1.22f,0));
            m.Limb(p.armR,Vector3.zero,new Vector3(.06f,-.23f,.06f),.125f,shirt);
            m.Limb(p.armR,new Vector3(.06f,-.22f,.055f),new Vector3(.075f,-.39f,.2f),.085f,skin);
            m.Soft(p.armR,.077f,-.415f,.225f,.095f,.1f,.11f,skin);
            m.Weld(p.armR);
            p.load=m.Group(unit,"Skrzynka",new Vector3(0,.93f,.36f));
            m.Box(p.load,0,0,0,.5f,.26f,.34f,Oak);
            m.Box(p.load,0,.13f,0,.42f,.05f,.27f,Gold);
            m.Weld(p.load);
            p.load.gameObject.SetActive(false);
            p.barrow=MakeBarrow(p.root);
            p.walker=new Walker(p.root,instance.valid);
            p.root.gameObject.SetActive(false);
            return p;
        }
        static Vector3 Resting(int i) => new Vector3(-8.2f+.8f*(i%4),0,.9f-.9f*(i/4));
        Vector3 BySide(int bed) => beds[bed].transform.position+Vector3.back*1.44f;
        // With every bed looked after, a farmer walks from one to the next instead of standing still.
        int Round(int person) => (int)((3*person+5*(long)((f.played+2.3*person)/9))%f.Area);
        static readonly Vector3 customer=new Vector3(7.1f,0,1.7f), stallTop=new Vector3(8.4f,1.05f,1.7f);

        // Where to stand and what to look at.
        (Vector3 stand,Vector3 look,bool carries) Workplace(int i)
        {
            int job=game.staffJob[i];
            bool half=f.shifts[i]>=.45f;
            if(job<0 && f.Working(i) && f.PostOf(i)==Post.Field) job=Round(i);
            if(job<0) return (Resting(i),Resting(i)+Vector3.back,false);
            var crates=new Vector3(-6.45f,0,Handling.CellarZ(1));
            switch(game.staffAt[i])
            {
                case Post.Field:
                    var spot=FarmSpot(job);
                    return (spot.stand,spot.look,false);
                case Post.Belt:
                    float x=Handling.BeltStart+Farm.Gate(job);
                    return (new Vector3(x+.66f,0,4.72f),new Vector3(x,0,Handling.LineZ),false);
                case Post.Store:
                    var store=(crates,new Vector3(Handling.CellarX,0,Handling.CellarZ(1)),false);
                    if(job==Business.FillHopper) return half?(new Vector3(-5.6f,0,4.5f),new Vector3(Handling.HopperX,0,Handling.LineZ),true):store;
                    if(job==Business.SellSpare) return half?(customer,stallTop,true):store;
                    if(job==Business.SellBags) return half?(customer,stallTop,true):(new Vector3(-6.05f,0,3.7f),barrelModel.position,false);
                    if(job==Business.PickLoose)
                    {
                        var lost=game.LooseLot();
                        if(half || lost==null) return (crates,store.Item2,true);
                        var at=new Vector3(lost.x,0,lost.z);
                        return (at+Vector3.back*.35f,at,false);
                    }
                    return half?(new Vector3(5.45f,0,Handling.Z(1)),new Vector3(Handling.X(1),0,Handling.Z(1)),true):
                        (new Vector3(5.5f,0,4.75f),new Vector3(Handling.OutboxX,0,Handling.LineZ),false);
                default: return (new Vector3(9.72f,0,1.35f),new Vector3(7,0,1.35f),false);
            }
        }
        void CrewView(float dt)
        {
            for(int i=0;i<crew.Length;i++)
            {
                var p=crew[i];
                bool here=f.owns[Farm.HireId(i)];
                SetVisible(p.root,here);
                if(!here || dt<=0) continue;
                var place=Workplace(i);
                float speed=2.6f*Mathf.Min(2.2f,f.StaffPace(i,game.staffAt[i]));
                bool walking=p.walker.Go(place.stand,.3f,speed,dt);
                if(walking) p.stride+=dt*4.4f*speed;
                else
                {
                    var look=place.look-p.root.position;
                    look.y=0;
                    if(look.sqrMagnitude>.01f) p.root.rotation=Quaternion.Slerp(p.root.rotation,Quaternion.LookRotation(look),Mathf.Clamp01(dt*9));
                }
                bool busy=!walking && game.staffJob[i]>=0;
                p.work=busy?p.work+dt*7:0;
                p.unit.localEulerAngles=Vector3.right*(busy && game.staffAt[i]==Post.Field?16+Mathf.Sin(p.work)*11:0);
                p.legL.localEulerAngles=Vector3.right*(walking?Mathf.Sin(p.stride)*28:0);
                p.legR.localEulerAngles=-p.legL.localEulerAngles;
                p.armR.localEulerAngles=Vector3.right*(busy?-28+Mathf.Sin(p.work)*32:walking?Mathf.Sin(p.stride)*20:0);
                SetVisible(p.load,place.carries);
                if(game.staffDropped[i]>0) PourOut(BarrowTop(p.barrow),game.staffDrop[i],game.staffDropped[i]);
                BarrowView(p.barrow,f.Working(i) && game.staffAt[i]==Post.Field,f.staffLoad[i],f.BarrowSize(0),walking,dt);
            }
        }
    }
}
