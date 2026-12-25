using UnityEngine;
using static Potato.Models;

namespace Potato
{
    // Every farmer has a wheelbarrow. It is pushed on the way and stands beside the bed during work.
    public sealed partial class Yard
    {
        sealed class Barrow
        {
            public Transform root, wheel, heap;
            public Vector3 last;
            public float fill, side;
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
            b.root.gameObject.SetActive(false);
            b.heap.gameObject.SetActive(false);
            return b;
        }
        Vector3 BarrowTop(Barrow b) => b.heap.position+Vector3.up*.2f;
        void BarrowView(Barrow b,bool shown,int load,int size,bool walking,float dt)
        {
            SetVisible(b.root,shown);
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

        // Where a farmer stands for a job and what they look at: a bed, or a place that takes the load.
        (Vector3 stand,Vector3 look) FarmSpot(int job)
        {
            if(job<Farm.MaxBeds) return (BySide(job),beds[job].transform.position);
            if(job==Farm.StoreJob) return (new Vector3(-6.4f,0,Handling.CellarZ(0)),CellarMouth(0));
            if(job==Farm.WashJob) return (new Vector3(-5.95f,0,4.35f),hopper.transform.position);
            if(job==Farm.SellJob) return (customer,stallTop);
            return (BasketSide(job-Farm.BasketJob),BasketMouth(job-Farm.BasketJob));
        }
        void PourOut(Vector3 from,int job,int count)
        {
            if(job==Farm.StoreJob) { Toss(from,CellarMouth(0),count); sound.Store(); }
            else if(job==Farm.WashJob) PourIntoHopper(from,count);
            else if(job==Farm.SellJob) Toss(from,stallTop,count);
            else PourIntoBasket(from,job-Farm.BasketJob,count);
        }
    }
}
