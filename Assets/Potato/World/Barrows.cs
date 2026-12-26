using UnityEngine;
using static Potato.Models;

namespace Potato
{
    // Every farmer has a wheelbarrow. It is pushed on the way and stands beside the bed during work, and the
    // tool rides on top of it. From the third level of the tools on a tractor takes the place of both.
    public sealed partial class Yard
    {
        sealed class Barrow
        {
            public Transform root, wheel, heap, holder, tool, turning;
            public Rig tractor;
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
        Vector3 BarrowTop(Barrow b) => b.tractor!=null?b.tractor.trailer.position+Vector3.up*1.4f:b.heap.position+Vector3.up*.2f;
        void BarrowView(Barrow b,Transform driver,bool shown,int load,int size,bool walking,bool digging,float dt)
        {
            bool drives=shown && f.Tractors;
            driver.localPosition=drives?new Vector3(0,.33f,-.5f):Vector3.zero;
            if(drives && b.tractor==null)
            {
                b.tractor=MakeMachine(b.root.parent,false);
                b.tractor.root.localScale=Vector3.one*.8f;
            }
            if(b.tractor!=null) SetVisible(b.tractor.root,drives);
            SetVisible(b.root,shown && !drives);
            ToolView(b,shown && !drives,walking,digging,dt);
            if(drives)
            {
                MachineView(b.tractor,digging,dt);
                b.tractor.load.Fill(new Batch {stage=Stage.Raw,count=load},size,m.Paint(stagePaint[0]));
            }
            if(!shown || drives) return;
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

        // A hand tiller. It lies on the barrow on the way, at a bed the farmer pushes it to and fro.
        void MakeTools(Barrow b,Transform owner)
        {
            const float wide=.3f;
            b.holder=m.Group(owner,"Narzędzie",Vector3.zero);
            var tool=b.tool=m.Group(b.holder,"Kultywator",Vector3.zero);
            var still=m.Group(tool,"Rama",Vector3.zero);
            for(int s=-1;s<=1;s+=2)
            {
                m.Limb(still,new Vector3(s*.1f,.2f,.05f),new Vector3(s*.2f,.86f,-.58f),.04f,Dark);
                m.Round(still,s*.205f,.87f,-.62f,.055f,.055f,.13f,Red);
            }
            m.Box(still,0,.2f,.02f,wide,.05f,.09f,Tin);
            m.Weld(still);
            // The digging roller in front.
            var roll=b.turning=m.Group(tool,"Wał",new Vector3(0,.13f,.2f));
            m.Can(roll,0,0,0,.07f,wide,Dark).localEulerAngles=Vector3.forward*90;
            for(int j=0;j<2;j++)
                for(int k=0;k<3;k++) m.Box(roll,((j+.5f)/2-.5f)*wide*.95f,0,0,.03f,.26f,.045f,Tin).localEulerAngles=Vector3.right*(k*60+j*25);
            m.Weld(roll);
            tool.gameObject.SetActive(false);
        }
        void ToolView(Barrow b,bool shown,bool walking,bool digging,float dt)
        {
            shown&=f.Rank(Farm.Tools)>0;
            SetVisible(b.tool,shown);
            if(!shown) return;
            b.push=digging && !walking?b.push+dt*2.6f:0;
            float t=Mathf.SmoothStep(0,1,b.side), far=.62f+.8f*(.5f-.5f*Mathf.Cos(b.push));
            b.holder.localPosition=Vector3.Lerp(new Vector3(0,.62f,.75f),new Vector3(0,0,far),t);
            b.holder.localScale=Vector3.one*Mathf.Lerp(.75f,1,t);
            if(digging && !walking) b.turning.Rotate(dt*620,0,0);
        }

        // One pass of a tractor along its part of the strip, there and back on the next one.
        Vector3 PassSpot(int bed,float done)
        {
            int first=bed-bed%f.Swath, last=first+f.Swath-1;
            var a=beds[first].transform.position;
            var b=beds[last].transform.position;
            return bed/FieldLayout.Across%2==0?Vector3.Lerp(a,b,done):Vector3.Lerp(b,a,done);
        }
        // Where a farmer stands for a job and what they look at: a bed, or a place that takes the load.
        (Vector3 stand,Vector3 look) FarmSpot(int job)
        {
            if(job<Farm.MaxBeds) return f.Tractors?(PassSpot(job,0),PassSpot(job,1)):(BySide(job),beds[job].transform.position);
            if(job==Farm.StoreJob) return (new Vector3(-6.4f,0,Handling.CellarZ),CellarMouth);
            if(job==Farm.WashJob) return (new Vector3(-5.95f,0,4.35f),hopper.transform.position);
            if(job==Farm.SellJob) return (customer,stallTop);
            return (BasketSide(job-Farm.BasketJob),BasketMouth(job-Farm.BasketJob));
        }
        void PourOut(Vector3 from,int job,int count)
        {
            if(job==Farm.StoreJob) { Toss(from,CellarMouth,count); sound.Drop(); }
            else if(job==Farm.WashJob) PourIntoHopper(from,count);
            else if(job==Farm.SellJob) { Toss(from,stallTop,count); Bought(count); }
            else PourIntoBasket(from,job-Farm.BasketJob,count);
        }
    }
}
