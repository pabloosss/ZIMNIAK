using UnityEngine;
using static Potato.Models;

namespace Potato
{
    // Every farmer has a wheelbarrow. It is pushed on the way and stands beside the bed during work.
    // The tool rides on top of it and gets bigger with the levels of the upgrade.
    public sealed partial class Yard
    {
        sealed class Barrow
        {
            public Transform root, wheel, heap, holder;
            public readonly Transform[] tools=new Transform[3], turning=new Transform[3];
            public Vector3 last;
            public float fill, side, push;
        }

        Barrow MakeBarrow(Transform owner)
        {
            var b=new Barrow {root=m.Group(owner,"Taczka",Vector3.zero),last=owner.position};
            var body=m.Group(b.root,"Skrzynia",Vector3.zero);
            for(int s=-1;s<=1;s+=2)
            {
                m.Box(body,s*.31f,.6f,.5f,.044f,.048f,.9f,Wood).localEulerAngles=Vector3.right*27;
                m.Box(body,s*.33f,.56f,.78f,.045f,.27f,.72f,Pine,s*-10);
                m.Box(body,s*.24f,.2f,.5f,.05f,.4f,.05f,Wood);
            }
            m.Box(body,0,.43f,.78f,.6f,.05f,.7f,Tin);
            m.Box(body,0,.56f,1.13f,.66f,.27f,.043f,Pine);
            m.Box(body,0,.56f,.43f,.62f,.25f,.043f,Pine);
            m.Weld(body);
            b.wheel=m.Group(b.root,"Koło",new Vector3(0,.209f,1.02f));
            m.Can(b.wheel,0,0,0,.411f,.117f,Dark).localEulerAngles=Vector3.forward*90;
            m.Can(b.wheel,0,0,0,.237f,.13f,Gold).localEulerAngles=Vector3.forward*90;
            m.Box(b.wheel,0,0,0,.133f,.038f,.229f,Tin);
            b.heap=m.Piece(b.root,heap.GetComponent<MeshFilter>().sharedMesh,m.Paint("C4803A"),new Vector3(0,.5f,.78f));
            MakeTools(b,owner);
            b.root.gameObject.SetActive(false);
            b.heap.gameObject.SetActive(false);
            return b;
        }
        Vector3 BarrowTop(Barrow b) => b.heap.position+Vector3.up*.2f;
        void BarrowView(Barrow b,bool shown,int load,int size,bool walking,bool digging,float dt)
        {
            SetVisible(b.root,shown);
            ToolView(b,shown,walking,digging,dt);
            if(!shown) return;
            b.side=Mathf.MoveTowards(b.side,walking?0:1,dt*3.5f);
            float t=Mathf.SmoothStep(0,1,b.side);
            b.root.localPosition=new Vector3(.86f*t,0,-.95f*t);
            b.root.localRotation=Quaternion.Euler(walking?-5:0,0,0);
            b.fill=Mathf.MoveTowards(b.fill,Mathf.Clamp01((float)load/size),dt*1.8f);
            SetVisible(b.heap,load>0);
            b.heap.localScale=new Vector3(.4f+.34f*b.fill,.4f+.5f*b.fill,.5f+.4f*b.fill);
            var at=b.root.position;
            b.wheel.Rotate(Vector3.right,Vector3.Distance(b.last,at)*277);
            b.last=at;
        }

        // A hand tiller, a red machine with a seed hopper, and one as wide as a bed that serves a whole field.
        void MakeTools(Barrow b,Transform owner)
        {
            b.holder=m.Group(owner,"Narzędzie",Vector3.zero);
            for(int kind=0;kind<3;kind++)
            {
                float wide=kind==0?.3f:kind==1?.62f:1.6f;
                var tool=b.tools[kind]=m.Group(b.holder,kind==0?"Kultywator":kind==1?"Siewnik":"Szeroka maszyna",Vector3.zero);
                var still=m.Group(tool,"Rama",Vector3.zero);
                for(int s=-1;s<=1;s+=2)
                {
                    m.Limb(still,new Vector3(s*.1f,.2f,.05f),new Vector3(s*.2f,.86f,-.58f),.04f,Dark);
                    m.Round(still,s*.205f,.87f,-.62f,.055f,.055f,.13f,Red);
                }
                if(kind==0) m.Box(still,0,.2f,.02f,wide,.05f,.09f,Tin);
                else
                {
                    m.Box(still,0,.3f,.02f,wide,.17f,.36f,Red);
                    m.Box(still,0,.39f,.02f,wide+.03f,.03f,.38f,Gold);
                    m.Box(still,0,.5f,.05f,wide*.86f,.22f,.27f,kind==1?Pine:Blue);
                    m.Box(still,0,.61f,.05f,wide*.92f,.03f,.32f,Gold);
                    int seeds=kind==1?3:8;
                    for(int j=0;j<seeds;j++) m.Round(still,((j+.5f)/seeds-.5f)*wide*.8f,.63f,.05f+.05f*(j%2*2-1),.14f,.1f,.12f,j%2==0?"B66B32":"C4803A");
                    for(int s=-1;s<=1;s+=2)
                    {
                        m.Can(still,s*(wide*.5f+.05f),.17f,-.02f,.34f,.08f,Dark).localEulerAngles=Vector3.forward*90;
                        m.Can(still,s*(wide*.5f+.06f),.17f,-.02f,.17f,.09f,Gold).localEulerAngles=Vector3.forward*90;
                    }
                    if(kind==2) for(int j=-2;j<=2;j++) m.Box(still,j*.32f,.2f,-.2f,.06f,.22f,.06f,Tin);
                }
                m.Weld(still);
                // The digging roller in front.
                var roll=b.turning[kind]=m.Group(tool,"Wał",new Vector3(0,.13f,.2f));
                m.Can(roll,0,0,0,.07f,wide,Dark).localEulerAngles=Vector3.forward*90;
                int rings=kind==0?2:kind==1?4:9;
                for(int j=0;j<rings;j++)
                    for(int k=0;k<3;k++) m.Box(roll,((j+.5f)/rings-.5f)*wide*.95f,0,0,.03f,.26f,.045f,Tin).localEulerAngles=Vector3.right*(k*60+j*25);
                m.Weld(roll);
                tool.gameObject.SetActive(false);
            }
        }
        void ToolView(Barrow b,bool shown,bool walking,bool digging,float dt)
        {
            int rank=f.Rank(Farm.Tools), kind=!shown || rank==0?-1:rank<Farm.OnePass?0:rank<Farm.WholeField?1:2;
            for(int i=0;i<3;i++) SetVisible(b.tools[i],i==kind);
            if(kind<0) return;
            // On the way it lies on the barrow, at a bed the farmer pushes it to and fro.
            b.push=digging && !walking?b.push+dt*2.6f:0;
            float t=Mathf.SmoothStep(0,1,b.side), far=.62f+.8f*(.5f-.5f*Mathf.Cos(b.push));
            b.holder.localPosition=Vector3.Lerp(new Vector3(0,.62f,.75f),new Vector3(0,0,far),t);
            b.holder.localScale=Vector3.one*Mathf.Lerp(kind==2?.5f:.75f,1,t);
            b.holder.localRotation=Quaternion.Euler(0,kind==2?90*(1-t):0,0);
            if(digging && !walking) b.turning[kind].Rotate(dt*620,0,0);
        }

        // Where a farmer stands for a job and what they look at: a bed, or a place that takes the load.
        (Vector3 stand,Vector3 look) FarmSpot(int job)
        {
            if(job<Farm.MaxBeds) return (BySide(job),beds[job].transform.position);
            if(job==Farm.StoreJob) return (new Vector3(-6.4f,0,Handling.CellarZ),CellarMouth);
            if(job==Farm.WashJob) return (new Vector3(-5.95f,0,4.35f),hopper.transform.position);
            if(job==Farm.SellJob) return (customer,stallTop);
            return (BasketSide(job-Farm.BasketJob),BasketMouth(job-Farm.BasketJob));
        }
        void PourOut(Vector3 from,int job,int count)
        {
            if(job==Farm.StoreJob) { Toss(from,CellarMouth,count); sound.Store(); }
            else if(job==Farm.WashJob) PourIntoHopper(from,count);
            else if(job==Farm.SellJob) { Toss(from,stallTop,count); Bought(count); }
            else PourIntoBasket(from,job-Farm.BasketJob,count);
        }
    }
}
