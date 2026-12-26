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
            public Transform root, unit, load;
            public Figure body;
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
            // A tractor at work rolls straight along its strip.
            public void Glide(Vector3 to,float speed,float dt)
            {
                Stop();
                var gap=to-who.position;
                gap.y=0;
                if(gap.sqrMagnitude<.0001f) return;
                var step=Vector3.ClampMagnitude(gap,speed*dt);
                if(agent && agent.enabled && agent.isOnNavMesh) agent.Move(step);
                else who.position+=step;
                who.rotation=Quaternion.Slerp(who.rotation,Quaternion.LookRotation(gap),Mathf.Clamp01(dt*6));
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

        static readonly Look[] looks={
            new Look {skin="E3A071",hair="4A2F20",shirt="E07A2F",cloth="4B5B73",hat="D8452F",cap=true,beard=true},
            new Look {skin="F0B78C",hair="B9722E",shirt="6DAA4C",cloth="7A5A3C",hat="E9B44C"},
            new Look {skin="D99468",hair="2F2320",shirt="2F9A86",cloth="3F5268",hat="FFC23C",cap=true,woman=true},
            new Look {skin="F2BE98",hair="9A4B2C",shirt="C9528A",cloth="6A4B5E",hat="F2EFE4",cap=true,woman=true,apron=true},
            new Look {skin="E8AE84",hair="2E221C",shirt="3F7FC2",cloth="5C4A3E",hat="E2B455",moustache=true},
            new Look {skin="F4C6A0",hair="E0AE48",shirt="E8823E",cloth="4E7A52",hat="F0CC74",woman=true},
            new Look {skin="DB9C74",hair="C9C4BA",shirt="8A66B0",cloth="3F4A55",hat="D29A3A",beard=true,stout=1.14f}};
        // Modelled when they are hired, so nobody waits for them while the farm loads.
        Person MakePerson(int i)
        {
            var p=new Person {root=m.Group(root,"Pracownik "+(i+1),Resting(i))};
            var unit=p.unit=m.Group(p.root,"Postać",Vector3.zero);
            p.body=MakeFigure(unit,looks[i]);
            p.load=m.Group(unit,"Skrzynka",new Vector3(0,.93f,.36f));
            m.Box(p.load,0,0,0,.5f,.26f,.34f,Oak);
            m.Box(p.load,0,.13f,0,.42f,.05f,.27f,Gold);
            m.Weld(p.load);
            p.load.gameObject.SetActive(false);
            p.barrow=MakeBarrow(p.root);
            p.walker=new Walker(p.root,instance.valid);
            return p;
        }
        // Legs and arms of a walking or working figure.
        static void Step(Figure who,bool walking,bool busy,bool pushing,float stride,float work,float dt)
        {
            float leg=walking?Mathf.Sin(stride)*30:0, ease=Mathf.Clamp01(dt*14);
            who.legL.localRotation=Quaternion.Euler(leg,0,0);
            who.legR.localRotation=Quaternion.Euler(-leg,0,0);
            float left=busy?-42+Mathf.Sin(work)*26:walking && !pushing?-leg*.8f:pushing && walking?-6:4*Mathf.Sin(Time.time*1.8f);
            float right=busy?-42-Mathf.Sin(work+.6f)*26:walking && !pushing?leg*.8f:pushing && walking?-6:-4*Mathf.Sin(Time.time*1.8f);
            who.armL.localRotation=Quaternion.Slerp(who.armL.localRotation,Quaternion.Euler(left,0,0),ease);
            who.armR.localRotation=Quaternion.Slerp(who.armR.localRotation,Quaternion.Euler(right,0,0),ease);
        }
        static Vector3 Resting(int i) => new Vector3(-8.2f+.8f*(i%4),0,.9f-.9f*(i/4));
        Vector3 BySide(int bed) => beds[bed].transform.position+Vector3.back*1.1f;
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
            var crates=new Vector3(-6.45f,0,Handling.CellarZ+.7f);
            switch(game.staffAt[i])
            {
                case Post.Field:
                    var spot=FarmSpot(job);
                    return (spot.stand,spot.look,false);
                case Post.Belt:
                    float x=Handling.BeltStart+Farm.Gate(job);
                    return (new Vector3(x+.66f,0,4.72f),new Vector3(x,0,Handling.LineZ),false);
                case Post.Store:
                    var store=(crates,new Vector3(Handling.CellarX,0,Handling.CellarZ+.7f),false);
                    if(job==Business.FillHopper) return half?(new Vector3(-5.6f,0,4.5f),new Vector3(Handling.HopperX,0,Handling.LineZ),true):store;
                    if(job==Business.SellSpare) return half?(customer,stallTop,true):store;
                    if(job==Business.PickLoose)
                    {
                        var lost=game.LooseLot();
                        if(half || lost==null) return (crates,store.Item2,true);
                        var at=new Vector3(lost.x,0,lost.z);
                        return (at+Vector3.back*.35f,at,false);
                    }
                    return store;
                default: return (new Vector3(9.72f,0,1.35f),new Vector3(7,0,1.35f),false);
            }
        }
        void CrewView(float dt)
        {
            for(int i=0;i<crew.Length;i++)
            {
                bool here=f.owns[Farm.HireId(i)];
                if(here && crew[i]==null) crew[i]=MakePerson(i);
                var p=crew[i];
                if(p==null) continue;
                SetVisible(p.root,here);
                if(!here || dt<=0) continue;
                var place=Workplace(i);
                float speed=2.6f*Mathf.Min(2.2f,f.StaffPace(i,game.staffAt[i]));
                bool field=f.Working(i) && game.staffAt[i]==Post.Field, drives=field && f.Tractors;
                if(field) speed=game.FarmerSpeed(i);
                int job=game.staffJob[i];
                // Once on the strip a tractor goes along it as the work gets done.
                bool sweeps=drives && job>=0 && job<Farm.MaxBeds && f.shifts[i]>0 && (PassSpot(job,f.shifts[i])-p.root.position).sqrMagnitude<64;
                if(sweeps) p.walker.Glide(PassSpot(job,f.shifts[i]),12,dt);
                bool walking=!sweeps && p.walker.Go(place.stand,drives?.8f:.3f,speed,dt);
                if(sweeps) p.stride=0;
                else if(walking) p.stride+=dt*4.4f*speed;
                else
                {
                    var look=place.look-p.root.position;
                    look.y=0;
                    if(look.sqrMagnitude>.01f) p.root.rotation=Quaternion.Slerp(p.root.rotation,Quaternion.LookRotation(look),Mathf.Clamp01(dt*9));
                }
                bool busy=!walking && game.staffJob[i]>=0;
                p.work=busy?p.work+dt*7:0;
                p.unit.localEulerAngles=Vector3.right*(busy && field && !drives?16+Mathf.Sin(p.work)*11:0);
                if(drives) Sit(p.body); else Step(p.body,walking,busy,field,p.stride,p.work,dt);
                SetVisible(p.load,place.carries);
                if(game.staffDropped[i]>0) PourOut(BarrowTop(p.barrow),game.staffDrop[i],game.staffDropped[i]);
                BarrowView(p.barrow,p.unit,field,f.staffLoad[i],f.BarrowSize,walking,busy && field && job<Farm.MaxBeds,dt);
            }
        }
    }
}
