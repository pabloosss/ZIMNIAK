using UnityEngine;
using System.Collections.Generic;
using static Potato.Models;

namespace Potato
{
    // What the player carries potatoes in before the vacuum: two cupped hands, a bucket and a wheelbarrow.
    // The load can be seen in all of them, and one hand reaches out while the player is picking.
    public sealed partial class Yard
    {
        // Potatoes, slices or packets that lie in one of the containers.
        sealed class Load
        {
            public readonly Transform root;
            readonly Heap[] kinds;
            public Load(Models m,Transform parent,Vector3 at,List<Vector3> places,float size)
            {
                root=m.Group(parent,"Ładunek",at);
                kinds=new[]{new Heap(m,root,Vector3.zero,m.Tuber,places,size,m.Paint(stagePaint[0])),new Heap(m,root,Vector3.zero,m.Chip,places,size,m.Paint(stagePaint[4])),
                    new Heap(m,root,Vector3.zero,m.Bag,places,size*1.1f,m.Paint(Red),true)};
                foreach(var heap in kinds) heap.shape.GetComponent<MeshRenderer>().shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
            }
            public void Fill(Batch b,int limit,Material paint)
            {
                int kind=b.stage==Stage.Packed?2:b.stage>=Stage.Sliced?1:0;
                for(int i=0;i<kinds.Length;i++) kinds[i].Fill(i==kind?b.count:0,limit);
                if(b.count>0) kinds[kind].Dye(paint);
            }
        }
        Transform cup, cupLeft, cupRight, pail, cart, picker;
        Barrow playerBarrow;
        Load cupLoad, pailLoad, cartLoad;
        int shownGear=-1;
        float pickTime, cartRoll, pourAngle, pourHold;
        readonly Transform[] bucketCrop=new Transform[Farm.TankAt(1)];
        public void TipBucket() => pourHold=.16f;

        // Four staggered rings. All meshes are reused, even during rapid pickup.
        void BuildBucketCrop()
        {
            for(int i=0;i<bucketCrop.Length;i++)
            {
                var t=m.Piece(pail,m.Tuber,m.Paint(i%2==0?"B66B32":"C4803A"),Vector3.zero,0,.052f,false);
                int layer=i/5;
                float angle=i*1.256637f+layer*.63f;
                float radius=.045f+layer*.005f;
                t.localPosition=new Vector3(radius*Mathf.Cos(angle),.055f+layer*.043f,radius*Mathf.Sin(angle));
                t.localRotation=Quaternion.Euler(i*37,i*23,i*17);
                bucketCrop[i]=t;
                SetVisible(t,false);
            }
        }
        Vector3 lastEye;

        void BuildGear()
        {
            // Five potatoes on two open hands.
            cup=m.Group(arms,"Dwie ręce",Vector3.zero);
            cupLeft=m.Piece(cup,m.Own(CupGlove(-1)),m.ClayPaint,Vector3.zero,0,1,false);
            cupRight=m.Piece(cup,m.Own(CupGlove(1)),m.ClayPaint,Vector3.zero,0,1,false);
            cupLoad=new Load(m,cup,Vector3.zero,new List<Vector3> {new Vector3(-.046f,.012f,.004f),new Vector3(.046f,.012f,.004f),new Vector3(0,.022f,.040f),new Vector3(0,.022f,-.034f),new Vector3(.002f,.066f,.004f)},.082f);

            // A tin bucket with a coloured band. The fist holds the bow above it.
            pail=m.Group(arms,"Wiadro",Vector3.zero);
            Color tin=Tone("9FC9D6"), shade=Tone("5E8C9E"), band=Tone(Gold), inside=Tone("4A6A78"), ink=Tone("2E2A38");
            var s=new Sculpt();
            s.Lathe(Vector3.zero,Vector3.up,30,(0,0,shade),(0,.078f,shade),(.006f,.084f,tin),(.060f,.095f,tin),(.060f,.0985f,band),(.092f,.1045f,band),(.092f,.1015f,tin),(.158f,.114f,tin),(.158f,.120f,shade),(.170f,.121f,shade),
                (.172f,.115f,shade),(.168f,.110f,inside),(.030f,.082f,inside),(.030f,0,inside));
            Vector3 last=new Vector3(-.118f,.150f,0);
            for(int i=1;i<=12;i++)
            {
                float a=Mathf.PI*(1-i/12f);
                var next=new Vector3(.118f*Mathf.Cos(a),.150f+.135f*Mathf.Sin(a),0);
                s.Tube(last,next,.0052f,.0052f,8,ink,ink);
                last=next;
            }
            for(int e=-1;e<=1;e+=2) s.Lump(new Vector3(.119f*e,.150f,0),new Vector3(.012f,.016f,.016f),8,10,ink,ink,0,1);
            m.Piece(pail,m.Own(s.Build("Wiadro")),m.ClayPaint,Vector3.zero,0,1,false);
            m.Piece(pail,m.Own(FreeGlove(false,-1)),m.ClayPaint,new Vector3(0,.302f,-.030f),0,1,false);
            BuildBucketCrop();
            pailLoad=new Load(m,pail,Vector3.zero,Heap.Pack(new Vector3(-.12f,.05f,-.12f),new Vector3(.12f,.235f,.12f),.0225f,
                p => p.x*p.x+p.z*p.z<(p.y<.16f?.0068f:.0068f-.10f*(p.y-.16f)),4),.054f);

            // The same wheelbarrow that the farmers push.
            cart=m.Group(arms,"Taczka gracza",Vector3.zero);
            playerBarrow=MakeBarrow(cart);
            SetVisible(playerBarrow.root,true);
            cartLoad=new Load(m,playerBarrow.root,Vector3.zero,Heap.Pack(new Vector3(-.29f,.47f,.45f),new Vector3(.29f,.98f,1.11f),.052f,
                p => p.y<.68f || Sq(p.x/.29f)+Sq((p.z-.78f)/.33f)<1-(p.y-.68f)/.30f,5),.125f);
            for(int e=-1;e<=1;e+=2)
                m.Piece(playerBarrow.root,m.Own(FreeGlove(false,e<0?1:-1)),m.ClayPaint,new Vector3(e*.31f,.80f,.10f),0,1.5f,false).localRotation=Quaternion.Euler(14,0,0);

            // The hand that reaches for potatoes while the other one carries.
            picker=m.Piece(arms,m.Own(FreeGlove(false)),m.ClayPaint,Vector3.zero,0,1,false);
            GearView(0);
        }
        static float Sq(float x) => x*x;

        // An open hand with the palm up and bent fingers. Side is -1 for the left one, whose thumb points left.
        static Mesh CupGlove(int side)
        {
            Color knit=Tone(Knit), rubber=Tone(Rubber);
            Vector3 V(float x,float y,float z) => new Vector3(x*side,y,z);
            var c=new Clay();
            var wrist=V(.052f,-.030f,-.052f);
            c.Blob(V(.046f,-.026f,0),new Vector3(.046f,.020f,.046f),rubber,.014f);
            for(int i=0;i<4;i++)
            {
                // The little finger lies next to the other hand.
                float x=.013f+.0225f*i, thick=i==0?.0125f:.0140f;
                Vector3 knuckle=V(x,-.022f,.038f), one=V(x,-.010f,.066f), two=V(x*.96f,.014f,.080f);
                c.Bone(V(.03f+x*.35f,-.028f,-.02f),knuckle,.019f,thick+.003f,knit,.012f);
                c.Bone(knuckle,one,thick+.0018f,thick+.0008f,rubber,.006f);
                c.Bone(one,two,thick+.0008f,thick-.001f,rubber,.004f);
            }
            c.Bone(V(.070f,-.026f,-.03f),V(.100f,-.008f,.002f),.021f,.0175f,knit,.014f);
            c.Bone(V(.100f,-.008f,.002f),V(.104f,.018f,.024f),.0168f,.0140f,rubber,.007f);
            c.Bone(wrist+Vector3.forward*.02f,wrist-Vector3.forward*.012f,.029f,.032f,knit,.014f);
            var s=new Sculpt();
            c.Into(s,.0033f);
            Sleeve(s,wrist-Vector3.forward*.004f,V(.34f,-.42f,-.84f).normalized,.42f);
            return s.Build(side<0?"Lewa dłoń":"Prawa dłoń");
        }

        // Where potatoes fly to and from.
        public Vector3 NozzleMouth
        {
            get
            {
                switch(f.Gear)
                {
                    case Gear.Hands: return cup.TransformPoint(0,.05f,.01f);
                    case Gear.Bucket: return pail.TransformPoint(0,.17f,.095f*pourAngle);
                    case Gear.Barrow: return playerBarrow.root.TransformPoint(0,.72f,.78f);
                    default: return horn.TransformPoint(0,0,.15f);
                }
            }
        }

        void GearView(float dt)
        {
            var gear=f.Gear;
            if(shownGear!=(int)gear)
            {
                shownGear=(int)gear;
                SetVisible(cup,gear==Gear.Hands);
                SetVisible(pail,gear==Gear.Bucket);
                SetVisible(cart,gear==Gear.Barrow);
                SetVisible(right,gear==Gear.Vacuum);
            }
            if(gear==Gear.Vacuum) { SetVisible(picker,false); return; }
            var paint=m.Paint(f.hand.stage==Stage.Packed?game.rules.flavors[f.hand.flavor].color:stagePaint[(int)f.hand.stage]);
            bool bucketRaw=gear==Gear.Bucket && f.hand.stage==Stage.Raw;
            if(gear==Gear.Bucket)
            {
                SetVisible(pailLoad.root,!bucketRaw);
                for(int i=0;i<bucketCrop.Length;i++) SetVisible(bucketCrop[i],bucketRaw && i<f.hand.count);
            }
            if(!bucketRaw) (gear==Gear.Hands?cupLoad:gear==Gear.Bucket?pailLoad:cartLoad).Fill(f.hand,f.PailLimit,paint);
            pourHold=Mathf.Max(0,pourHold-dt);
            pourAngle=Mathf.MoveTowards(pourAngle,pourHold>0?1:0,dt*5);
            pickTime=suction>.02f?pickTime+dt*13:0;
            // Down a little while the left hand is busy at a crank, forward with every throw.
            float push=kick*kick, reach=suction*(.5f-.5f*Mathf.Cos(pickTime)), hop=.022f*gulp;
            var off=new Vector3(.05f*aside,-.16f*aside+hop,.07f*push);
            if(gear==Gear.Hands)
            {
                // Both hands scoop from the ground and come back with the potatoes.
                cup.localPosition=new Vector3(0,-.180f+.012f*suction-.035f*reach,.44f+.09f*reach)+off;
                cup.localRotation=Quaternion.Euler(-13+20*suction+12*reach-22*push,0,0);
                float open=.012f*suction*(1-reach);
                cupLeft.localPosition=new Vector3(-open,0,0);
                cupRight.localPosition=new Vector3(open,0,0);
            }
            else if(gear==Gear.Bucket)
            {
                float load=Mathf.Clamp01((float)f.hand.count/f.PailLimit);
                float tip=Mathf.SmoothStep(0,1,pourAngle);
                pail.localPosition=new Vector3(.215f-.06f*tip,-.39f+.02f*suction-.026f*load+.19f*tip,.60f-.07f*tip)+off;
                pail.localRotation=Quaternion.Euler(-14+94*tip,-14,1.6f*Mathf.Sin(Time.time*1.6f));
            }
            else
            {
                cart.localPosition=new Vector3(0,-.75f,.24f)+off*.5f;
                cart.localRotation=Quaternion.Euler(-3-9*push,0,0);
                cart.localScale=Vector3.one*.66f;
                var at=arms.position;
                cartRoll+=Vector3.Dot(at-lastEye,arms.forward)*277;
                lastEye=at;
                playerBarrow.wheel.localRotation=Quaternion.Euler(cartRoll,0,0);
            }
            bool picks=gear!=Gear.Hands && suction>.02f;
            SetVisible(picker,picks);
            if(!picks) return;
            picker.localPosition=Vector3.Lerp(new Vector3(-.21f,-.31f,.46f),new Vector3(-.13f,-.22f,.74f),reach);
            picker.localRotation=Quaternion.Euler(20-10*reach,16,-8);
        }
    }
}
