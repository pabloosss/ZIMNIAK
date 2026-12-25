using System.Collections.Generic;
using UnityEngine;
using static Potato.Models;

namespace Potato
{
    // The belt above the lane between the fields. It hangs high enough to walk under it.
    public sealed partial class Yard
    {
        const float LinkStep=.3f, BeltY=LaneLayout.Height, LiftX=.31f;
        // How far south the belt reaches depends on the fields that are linked to it.
        sealed class Basket
        {
            public Target target;
            public Transform heap;
            public TextMesh text;
            public int shown=-1;
            public float height, knock;
        }
        struct Hop { public Vector3 from, to; public float time, wait; }

        readonly Basket[] baskets=new Basket[Farm.Rows];
        readonly Transform[] stretches=new Transform[2*FieldLayout.Blocks];
        readonly List<Transform> sliders=new List<Transform>(), slideOwner=new List<Transform>();
        readonly List<Vector3> slideFrom=new List<Vector3>(), slideWay=new List<Vector3>();
        readonly List<MeshFilter> riders=new List<MeshFilter>();
        readonly Transform[] hops=new Transform[36];
        readonly Hop[] flying=new Hop[36];
        MeshRenderer laneLamp;
        readonly Mesh[] clumps=new Mesh[Clump+1];
        // Bigger portions look like a heap of this many potatoes.
        const int Clump=9;
        int nextHop;
        float lanePace, laneShift;

        static Vector3 BasketAt(int field) => new Vector3(LaneLayout.BasketX(field),0,LaneLayout.BasketZ(field));
        public Vector3 BasketMouth(int field) => BasketAt(field)+Vector3.up*LaneLayout.BasketLip;

        // Where Maja stands to empty her pail.
        static Vector3 BasketSide(int field) => BasketAt(field)+Vector3.forward*(LaneLayout.BasketZ(field)<FieldLayout.Z(field*3)?-.85f:.85f);

        // A point on the way of a parcel, measured in metres from the store.
        static Vector3 LanePoint(int field,float left)
        {
            float slope=LaneLayout.Slope, run=LaneLayout.Run, lane=Mathf.Abs(LaneLayout.BasketZ(field)-LaneLayout.TurnZ), spur=LaneLayout.Spur(field);
            var turn=new Vector3(LaneLayout.EndX,BeltY,LaneLayout.TurnZ);
            if(left<slope) return Vector3.Lerp(new Vector3(LaneLayout.EndX,BeltY-LaneLayout.Drop,LaneLayout.StoreZ),turn,left/slope);
            left-=slope;
            if(left<run) return turn+Vector3.right*left;
            left-=run;
            float side=Mathf.Sign(LaneLayout.BasketZ(field)-LaneLayout.TurnZ);
            if(left<lane) return new Vector3(LaneLayout.X,BeltY,LaneLayout.TurnZ+side*left);
            left-=lane;
            var top=new Vector3(LaneLayout.X,BeltY,LaneLayout.BasketZ(field));
            // The lift climbs beside the basket, on the side that faces the lane.
            float out_=FieldLayout.East(field)?1:-1;
            if(left<spur) return top+Vector3.right*(out_*Mathf.Min(left,spur-LiftX));
            return BasketAt(field)+new Vector3(-out_*LiftX,Mathf.Max(LaneLayout.BasketLip-.3f,BeltY-(left-spur)),0);
        }

        // Every stretch after the first one ends at the first field of the next row, counted from the garage.
        static int StretchField(int i) => i/2*4+(i%2==1?3:2);

        void BuildLane()
        {
            for(int count=1;count<clumps.Length;count++)
            {
                var s=new Sculpt();
                for(int i=0;i<count;i++)
                {
                    float turned=i*1.7f+.5f, r=count==1?0:i<4?.095f:i<8?.165f:0, light=.9f+.16f*Hash(i,count+20);
                    var tone=new Color(light,light,light,0);
                    s.Lump(new Vector3(r*Mathf.Cos(turned),i<8?.07f:.15f,r*Mathf.Sin(turned)),new Vector3(.088f,.066f,.072f),8,12,Fade(tone,.8f),tone,.05f,i*1.7f);
                }
                clumps[count]=m.Own(s.Build("Porcja"));
            }
            var a=stretches[0]=m.Group(root,"Taśma z pola",Vector3.zero);
            var turn=new Vector3(LaneLayout.X,BeltY,LaneLayout.TurnZ);
            var corner=new Vector3(LaneLayout.EndX,BeltY,LaneLayout.TurnZ);
            Belt(a,new Vector3(LaneLayout.X,BeltY,LaneLayout.BasketZ(1)),turn);
            Belt(a,new Vector3(LaneLayout.X,BeltY,LaneLayout.BasketZ(2)),turn);
            Belt(a,turn,corner);
            Belt(a,corner,new Vector3(LaneLayout.EndX,BeltY-LaneLayout.Drop,LaneLayout.StoreZ));
            for(int i=1;i<stretches.Length;i++)
            {
                int field=StretchField(i), before=i==1?2:StretchField(i-1);
                stretches[i]=m.Group(root,"Taśma do pola "+(field+1),Vector3.zero);
                Belt(stretches[i],new Vector3(LaneLayout.X,BeltY,LaneLayout.BasketZ(field)),new Vector3(LaneLayout.X,BeltY,LaneLayout.BasketZ(before)));
            }
            // Boxes over the corners hide where one belt hands over to the next.
            foreach(var at in new[]{turn,corner})
            {
                m.Box(a,at.x,at.y+.03f,at.z,.62f,.26f,.62f,Pine);
                m.Box(a,at.x,at.y+.175f,at.z,.68f,.04f,.68f,Gold);
            }
            foreach(float z in new[]{-1.9f,-6.9f}) Pole(a,z);
            for(int i=1;i<stretches.Length;i++)
            {
                float block=-10*(i/2);
                if(i%2==1) Pole(stretches[i],-12.15f+block);
                else { Pole(stretches[i],-6.4f+block); Pole(stretches[i],-8.6f+block); }
            }
            Pole(stretches[stretches.Length-1],LaneLayout.BasketZ(StretchField(stretches.Length-1))-.65f);
            for(int i=0;i<3;i++) Leg(a,new Vector3(-.4f-i*2.9f,0,LaneLayout.TurnZ),true);
            Leg(a,new Vector3(-7.12f,0,LaneLayout.TurnZ),true);
            foreach(var part in stretches) m.Weld(part);
            laneLamp=m.Round(a,turn.x,turn.y+.25f,turn.z,.14f,.14f,.14f,Gold).GetComponent<MeshRenderer>();
            for(int i=0;i<baskets.Length;i++) baskets[i]=BuildBasket(i);
            // Slats move, so they join their belt only after its still parts are one mesh.
            for(int i=0;i<sliders.Count;i++) sliders[i].SetParent(slideOwner[i],true);
            for(int i=0;i<hops.Length;i++)
            {
                hops[i]=m.Soft(root,0,0,0,.19f,.145f,.155f,i%2==0?"B66B32":"C4803A");
                hops[i].gameObject.SetActive(false);
            }
            SetLane();
        }
        void Pole(Transform t,float z) => Leg(t,new Vector3(LaneLayout.X,0,z),false);
        void Leg(Transform t,Vector3 at,bool across)
        {
            m.Box(t,at.x,.05f,at.z,.26f,.1f,.26f,"9B9284");
            m.Box(t,at.x,BeltY*.5f-.05f,at.z,.09f,BeltY-.1f,.09f,Dark);
            m.Box(t,at.x,BeltY-.14f,at.z,across?.09f:.56f,.07f,across?.56f:.09f,Dark);
            for(int s=-1;s<=1;s+=2)
                m.Limb(t,new Vector3(at.x,BeltY-.5f,at.z),new Vector3(at.x+(across?0:s*.22f),BeltY-.16f,at.z+(across?s*.22f:0)),.045f,Dark);
        }
        // Rails with a set of slats that slides by one step and starts again.
        void Belt(Transform parent,Vector3 from,Vector3 to)
        {
            float length=(to-from).magnitude;
            var way=(to-from)/length;
            // The ends are points in the world, also for a belt that belongs to a basket.
            var t=m.Group(parent,"Odcinek",Vector3.zero);
            t.position=(from+to)*.5f;
            t.rotation=Quaternion.LookRotation(way);
            m.Box(t,0,-.09f,0,.44f,.05f,length,"3E4C55");
            for(int s=-1;s<=1;s+=2)
            {
                m.Box(t,.255f*s,-.02f,0,.05f,.16f,length+.06f,Gold);
                m.Box(t,.255f*s,.07f,0,.07f,.025f,length+.06f,Milk);
            }
            Slide(parent,from,way,length);
        }
        void Slide(Transform parent,Vector3 from,Vector3 way,float length,float thick=.035f,float along=LinkStep*.78f)
        {
            var links=new Sculpt();
            int count=Mathf.Max(1,Mathf.FloorToInt(length/LinkStep));
            var size=new Vector3(.4f,thick,along);
            var link=new Sculpt(m.Block(size.x,size.y,size.z));
            for(int i=0;i<count;i++) links.Append(link,Matrix4x4.TRS(Vector3.forward*(i*LinkStep),Quaternion.identity,size),1,Vector2.zero,false);
            var t=m.Piece(root,m.Own(links.Build("Listwy")),m.Paint("5B6A73"),from,0,1,false);
            t.rotation=Quaternion.LookRotation(way,Mathf.Abs(way.y)>.9f?Vector3.right:Vector3.up);
            sliders.Add(t);
            slideOwner.Add(parent);
            slideFrom.Add(from+way*(LinkStep*.4f));
            slideWay.Add(way);
        }

        Transform basketPlates;
        Basket BuildBasket(int field)
        {
            var at=BasketAt(field);
            bool east=FieldLayout.East(field);
            var b=new Basket {target=Hit(Kind.Basket,field,at+Vector3.up*.6f,new Vector3(1.05f,1.2f,1.05f),true)};
            var hull=b.target.gameObject.AddComponent<BoxCollider>();
            hull.center=Vector3.down*.16f;
            hull.size=new Vector3(.78f,.88f,.78f);
            Ground(at+Vector3.up*.5f,new Vector3(.9f,1,.9f),1);
            var t=m.Group(b.target.transform,"Kosz",Vector3.down*.6f);
            for(int x=-1;x<=1;x+=2) for(int z=-1;z<=1;z+=2) m.Box(t,x*.3f,.24f,z*.3f,.075f,.48f,.075f,Dark);
            m.Box(t,0,.43f,0,.56f,.07f,.56f,Wood);
            for(int side=0;side<4;side++)
            {
                var wall=m.Group(t,"Ścianka",Vector3.zero);
                wall.localRotation=Quaternion.Euler(0,side*90,0);
                for(int j=0;j<3;j++)
                    m.Box(wall,0,.52f+.135f*j,-.31f-.035f*j,.6f+.07f*j,.128f,.04f,j%2==0?Oak:"D7954F").localRotation=Quaternion.Euler(-14,0,0);
                m.Box(wall,0,LaneLayout.BasketLip-.03f,-.415f,.88f,.05f,.07f,rowColors[field]);
            }
            // An open lift climbs along the side that faces the belt, so the basket stays in view.
            float side_=east?-1:1;
            for(int s=-1;s<=1;s+=2)
            {
                m.Box(t,side_*.47f,BeltY*.5f+.12f,s*.23f,.05f,BeltY-.1f,.045f,Pine);
                m.Box(t,side_*.46f,BeltY+.17f,s*.24f,.1f,.04f,.1f,Gold);
            }
            m.Box(t,side_*.44f,BeltY+.17f,0,.42f,.05f,.56f,Pine);
            Belt(t,new Vector3(at.x+side_*LiftX,BeltY,at.z),new Vector3(LaneLayout.X,BeltY,at.z));
            Slide(t,at+new Vector3(side_*.43f,.45f,0),Vector3.up,BeltY-.6f,.13f,.03f);
            m.Weld(t);
            var label=m.Group(b.target.transform,"Napis kosza",new Vector3(0,-.6f,0));
            var plates=m.Group(label,"Tabliczki",Vector3.zero);
            if(field>0) Copy(basketPlates,plates);
            for(int s=-1;s<=1;s+=2)
            {
                var face=m.Group(plates,"Tabliczka",new Vector3(0,.63f,s*-.405f));
                face.localRotation=Quaternion.Euler(-14,s>0?0:180,0);
                if(field==0) m.Box(face,0,0,.012f,.5f,.2f,.02f,Dark);
                if(s>0) b.text=m.Sign(face,"",0,0,-.012f,.15f,Gold);
                else if(field==0) PotatoPicture(face,0,0,-.01f,.2f);
            }
            if(field==0) basketPlates=m.Fuse(plates);
            b.heap=m.Piece(b.target.transform,heap.GetComponent<MeshFilter>().sharedMesh,m.Paint("C4803A"),Vector3.zero);
            return b;
        }

        int shownLinks=-1;
        void SetLane()
        {
            int linked=f.Linked;
            if(linked==shownLinks) return;
            shownLinks=linked;
            for(int i=0;i<stretches.Length;i++) SetVisible(stretches[i],linked>=(i==0?1:StretchField(i)+1));
            for(int i=0;i<baskets.Length;i++) SetVisible(baskets[i].target.transform,i<linked);
        }
        // Potatoes jump from a pail, a bed or a drone into a basket or the hopper.
        public void Toss(Vector3 from,Vector3 to,int count)
        {
            for(int i=0;i<Mathf.Min(count,10);i++)
            {
                flying[nextHop]=new Hop {from=from+new Vector3(.12f*Mathf.Cos(i*2.4f),0,.12f*Mathf.Sin(i*2.4f)),to=to+new Vector3(.14f*Mathf.Cos(i*2.4f),-.08f,.14f*Mathf.Sin(i*2.4f)),
                    time=.36f+.05f*Vector3.Distance(from,to),wait=i*.03f};
                nextHop=(nextHop+1)%flying.Length;
            }
        }
        public void PourIntoBasket(Vector3 from,int field,int count)
        {
            Toss(from,BasketMouth(field),count);
            baskets[field].knock=1;
        }
        bool CatchBasket(Loose p,Bulb v,ref Vector3 position)
        {
            int field=Handling.BasketCrossing(shownLinks,p.x,p.y,p.z,position.x,position.y,position.z);
            if(field<0) return false;
            if(game.CatchInBasket(field,p.item.id))
            {
                baskets[field].knock=1;
                sound.Store();
                return true;
            }
            position.y=LaneLayout.BasketLip+.05f;
            v.body.position=position;
            v.body.linearVelocity=new Vector3(FieldLayout.East(field)?-1.6f:1.6f,1.7f,0);
            sound.Impact(3);
            return false;
        }
        void Hops(float dt)
        {
            for(int i=0;i<hops.Length;i++)
            {
                ref var h=ref flying[i];
                if(h.time<=0) continue;
                if(h.wait>=0)
                {
                    h.wait-=dt;
                    if(h.wait>=0) continue;
                }
                // The wait below zero is the time in the air.
                h.wait-=dt;
                float t=-h.wait/h.time;
                SetVisible(hops[i],t<1);
                if(t>=1) { h.time=0; continue; }
                hops[i].position=Vector3.Lerp(h.from,h.to,t)+Vector3.up*((.3f+.09f*Vector3.Distance(h.from,h.to))*Mathf.Sin(Mathf.PI*t));
                hops[i].rotation=Quaternion.Euler(t*300,i*50,0);
            }
        }

        void LaneMotion(float dt)
        {
            Hops(dt);
            SetLane();
            if(shownLinks<=0) return;
            lanePace=Mathf.MoveTowards(lanePace,game.laneMoving?Farm.LaneSpeed:0,dt*6);
            laneShift=Mathf.Repeat(laneShift+lanePace*dt,LinkStep);
            if(lanePace>0 || dt<=0)
                for(int i=0;i<sliders.Count;i++) sliders[i].position=slideFrom[i]+slideWay[i]*laneShift;
            bool full=f.CellarCount>=f.CellarLimit;
            laneLamp.sharedMaterial=m.Paint(!f.Active(Farm.Lane)?Red:full?Gold:"90ED7D");
            while(riders.Count<f.parcels.Count)
            {
                var r=m.Piece(root,clumps[1],m.Paint("C4803A"),Vector3.zero,0,1,false);
                riders.Add(r.GetComponent<MeshFilter>());
            }
            for(int i=0;i<riders.Count;i++)
            {
                bool shown=i<f.parcels.Count;
                SetVisible(riders[i].transform,shown);
                if(!shown) continue;
                var p=f.parcels[i];
                var mesh=clumps[p.count<=4?p.count:Mathf.Min(Clump,4+(p.count+2)/6)];
                if(riders[i].sharedMesh!=mesh) riders[i].sharedMesh=mesh;
                riders[i].transform.position=LanePoint(p.field,p.left)+Vector3.up*.02f;
            }
            for(int i=0;i<shownLinks;i++) BasketView(baskets[i],i,dt);
        }
        void BasketView(Basket b,int field,float dt)
        {
            int count=f.baskets[field];
            b.knock=Mathf.Max(0,b.knock-dt*3.2f);
            float full=(float)count/Farm.BasketLimit;
            b.height=Mathf.MoveTowards(b.height,full,dt*1.6f);
            SetVisible(b.heap,count>0);
            float width=.46f+.28f*b.height;
            b.heap.localScale=new Vector3(width,.55f+.3f*b.height+.16f*Mathf.Sin(b.knock*Mathf.PI),width);
            b.heap.localPosition=new Vector3(0,-.1f+.33f*b.height,0);
            int key=!f.Active(Farm.Lane)?-2:count;
            if(key==b.shown) return;
            b.shown=key;
            b.text.text=key==-2?"II":count+" / "+Farm.BasketLimit;
        }
    }
}
