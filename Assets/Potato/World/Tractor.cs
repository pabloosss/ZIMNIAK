using System.Collections.Generic;
using UnityEngine;
using static Potato.Models;

namespace Potato
{
    // Tractors. Grandpa's old one waits by the first field until the player can drive it. Farmers with better
    // tools get smaller ones. All of them share the same few meshes.
    public sealed partial class Yard
    {
        sealed class Rig
        {
            public Transform root, rear, front, trailer, trailerWheel, reel;
            public readonly Transform[] wings=new Transform[2];
            public Load load;
            public Vector3 last;
            public float open;
        }
        public Target tractor;
        Rig own;
        // Pieces that every tractor copies: the body, both axles, the trailer, its wheels and the harvester in front.
        Transform bodyShape, rearShape, frontShape, trailerShape, trailerWheels, wingShape, reelShape;
        BoxCollider tractorHull;
        static readonly Vector3 TractorHome=new Vector3(19,0,-6.3f);
        // The harvester works this far in front of the middle of the tractor.
        public const float HarvestReach=2.5f, SeatBack=.62f;
        const float RearWheel=1.44f, FrontWheel=.84f, WingLong=3.4f;
        List<Vector3> trailerPlaces;

        void BuildTractor()
        {
            var shapes=m.Group(root,"Części traktora",Vector3.zero);
            bodyShape=TractorBody(m.Group(shapes,"Kadłub",Vector3.zero));
            rearShape=m.Group(shapes,"Tylne koła",Vector3.zero);
            frontShape=m.Group(shapes,"Przednie koła",Vector3.zero);
            trailerWheels=m.Group(shapes,"Koła przyczepy",Vector3.zero);
            for(int s=-1;s<=1;s+=2)
            {
                Wheel(rearShape,new Vector3(s*.78f,0,0),RearWheel,.4f,s);
                Wheel(frontShape,new Vector3(s*.6f,0,0),FrontWheel,.27f,s);
                Wheel(trailerWheels,new Vector3(s*.86f,0,0),FrontWheel,.27f,s);
            }
            trailerShape=m.Group(shapes,"Przyczepa",Vector3.zero);
            m.Box(trailerShape,0,.62f,0,1.42f,.1f,2.3f,Wood);
            for(int s=-1;s<=1;s+=2)
            {
                m.Box(trailerShape,s*.72f,.92f,0,.08f,.56f,2.3f,Pine);
                m.Box(trailerShape,s*.72f,1.22f,0,.12f,.06f,2.36f,Gold);
                m.Box(trailerShape,0,.92f,s*1.13f,1.42f,.56f,.08f,Pine);
                m.Box(trailerShape,0,1.22f,s*1.15f,1.5f,.06f,.12f,Gold);
            }
            m.Limb(trailerShape,new Vector3(0,.58f,1.1f),new Vector3(0,.58f,1.95f),.1f,Dark);
            // A wing of the harvester points to the right. Its teeth lift the plants.
            wingShape=m.Group(shapes,"Skrzydło kombajnu",Vector3.zero);
            for(int j=0;j<2;j++) m.Box(wingShape,(j+.5f)*WingLong/2,.3f,0,WingLong/2,.16f,.2f,Red);
            m.Box(wingShape,WingLong,.3f,.02f,.1f,.42f,.6f,Gold);
            for(int j=0;j<9;j++) m.Limb(wingShape,new Vector3(.2f+j*.38f,.26f,.05f),new Vector3(.2f+j*.38f,.03f,.46f),.05f,Tin);
            reelShape=m.Group(shapes,"Nagarniacz",Vector3.zero);
            for(int j=0;j<6;j++)
            {
                float a=j*Mathf.PI/3;
                m.Box(reelShape,0,.2f*Mathf.Sin(a),.2f*Mathf.Cos(a),2.1f,.05f,.05f,j%2==0?Gold:Milk);
            }
            for(int s=-1;s<=1;s+=2) m.Can(reelShape,s*1.02f,0,0,.46f,.06f,Dark).localEulerAngles=Vector3.forward*90;
            foreach(var part in new[]{rearShape,frontShape,trailerWheels,trailerShape,wingShape,reelShape}) m.Weld(part);
            shapes.gameObject.SetActive(false);
            trailerPlaces=Heap.Pack(new Vector3(-.62f,.72f,-1.02f),new Vector3(.62f,1.62f,1.02f),.105f,
                p => p.y<1.16f || Sq(p.x/.64f)+Sq(p.z/1.04f)<1-(p.y-1.16f)/.44f,7);

            tractor=Hit(Kind.Tractor,0,TractorHome,new Vector3(1.9f,2,3));
            tractor.transform.localRotation=Quaternion.Euler(0,166,0);
            tractorHull=tractor.GetComponent<BoxCollider>();
            tractorHull.center=Vector3.up;
            Ground(TractorHome+Vector3.up*.5f,new Vector3(2.6f,1,3.4f),1);
            own=MakeMachine(tractor.transform,true);
        }

        // The big one carries a harvester with two wings that fold on the way, the small ones a short bar.
        Rig MakeMachine(Transform parent,bool wide)
        {
            var t=new Rig {root=m.Group(parent,"Traktor",Vector3.zero),last=parent.position};
            Copy(bodyShape,m.Group(t.root,"Kadłub",Vector3.zero));
            Copy(rearShape,t.rear=m.Group(t.root,"Tylne koła",new Vector3(0,RearWheel/2,-.5f)));
            Copy(frontShape,t.front=m.Group(t.root,"Przednie koła",new Vector3(0,FrontWheel/2,1.2f)));
            t.trailer=m.Group(t.root,"Przyczepa",new Vector3(0,0,-3.1f));
            Copy(trailerShape,m.Group(t.trailer,"Skrzynia",Vector3.zero));
            Copy(trailerWheels,t.trailerWheel=m.Group(t.trailer,"Koła",new Vector3(0,FrontWheel/2,-.2f)));
            t.load=new Load(m,t.trailer,Vector3.zero,trailerPlaces,.24f);
            Copy(reelShape,t.reel=m.Group(t.root,"Nagarniacz",new Vector3(0,.42f,HarvestReach)));
            for(int s=0;s<2;s++)
            {
                t.wings[s]=m.Group(t.root,"Skrzydło",new Vector3(s==0?-1.1f:1.1f,0,HarvestReach-.1f));
                Copy(wingShape,t.wings[s]);
                t.wings[s].localScale=new Vector3((wide?1:.42f)*(s==0?-1:1),1,1);
            }
            return t;
        }
        // Wheels turn with the way, wings go down for work and the reel spins.
        void MachineView(Rig t,bool works,float dt)
        {
            var way=t.root.position-t.last;
            t.last=t.root.position;
            float roll=Vector3.Dot(way,t.root.forward)*Mathf.Rad2Deg*2;
            if(way.sqrMagnitude<9)
            {
                t.rear.Rotate(roll/RearWheel,0,0);
                t.front.Rotate(roll/FrontWheel,0,0);
                t.trailerWheel.Rotate(roll/FrontWheel,0,0);
            }
            t.open=Mathf.MoveTowards(t.open,works?1:0,dt*2.6f);
            float up=1-Mathf.SmoothStep(0,1,t.open);
            t.wings[0].localRotation=Quaternion.Euler(0,0,-82*up);
            t.wings[1].localRotation=Quaternion.Euler(0,0,82*up);
            t.reel.localPosition=new Vector3(0,.42f+.25f*up,HarvestReach);
            if(works) t.reel.Rotate(dt*430,0,0);
        }

        Transform TractorBody(Transform t)
        {
            // Bonnet, grille and cab floor.
            m.Box(t,0,.92f,.78f,.72f,.56f,1.5f,Red);
            m.Can(t,0,1.17f,.78f,.7f,1.48f,Red).localEulerAngles=Vector3.right*90;
            m.Box(t,0,.98f,1.53f,.6f,.62f,.06f,Dark);
            for(int j=-3;j<=3;j++) m.Box(t,j*.075f,.98f,1.57f,.02f,.56f,.03f,Tin);
            for(int s=-1;s<=1;s+=2) for(int j=0;j<4;j++) m.Box(t,s*.365f,.95f,.5f+j*.16f,.02f,.3f,.06f,Dark);
            m.Box(t,0,.72f,-.35f,.8f,.3f,1.5f,Dark);
            m.Box(t,0,1.02f,.0f,.7f,.5f,.16f,Red);
            var wheel=m.Can(t,0,1.42f,-.14f,.42f,.035f,Dark);
            wheel.localEulerAngles=Vector3.right*-28;
            m.Limb(t,new Vector3(0,1.2f,0),new Vector3(0,1.42f,-.14f),.045f,Tin);
            m.Soft(t,0,1.14f,-.66f,.56f,.16f,.5f,"805236");
            m.Soft(t,0,1.42f,-.94f,.54f,.5f,.14f,"805236");
            m.Can(t,.24f,1.75f,1.05f,.08f,.95f,Tin);
            m.Can(t,.24f,1.6f,1.05f,.14f,.4f,Dark);
            for(int s=-1;s<=1;s+=2)
            {
                m.Can(t,s*.3f,1.2f,1.56f,.19f,.1f,Tin).localEulerAngles=Vector3.right*90;
                m.Can(t,s*.3f,1.2f,1.6f,.15f,.06f,Lamp).localEulerAngles=Vector3.right*90;
                for(int e=0;e<2;e++) m.Limb(t,new Vector3(s*.56f,1.3f,-1f+e*.95f),new Vector3(s*.52f,2.72f,-.95f+e*.85f),.055f,Dark);
                // Arms that carry the harvester.
                m.Limb(t,new Vector3(s*.34f,.62f,1.3f),new Vector3(s*.6f,.36f,HarvestReach-.1f),.1f,Dark);
                // Bent mudguards over the rear wheels.
                for(int j=0;j<7;j++)
                {
                    float a=(28+j*21)*Mathf.Deg2Rad;
                    var plate=m.Box(t,s*.78f,.72f+Mathf.Sin(a)*.82f,-.5f+Mathf.Cos(a)*.82f,.46f,.035f,.33f,Red);
                    plate.localEulerAngles=Vector3.right*(90-a*Mathf.Rad2Deg);
                }
            }
            m.Box(t,0,.34f,HarvestReach-.1f,2.2f,.16f,.2f,Red);
            m.Box(t,0,2.75f,-.52f,1.3f,.08f,1.35f,Red);
            m.Box(t,0,2.8f,-.52f,1.1f,.05f,1.1f,Milk);
            return m.Weld(t);
        }
        void Wheel(Transform t,Vector3 at,float size,float width,int side)
        {
            var hub=m.Group(t,"Koło",at);
            hub.localEulerAngles=Vector3.forward*90;
            m.Can(hub,0,0,0,size*.94f,width,Dark);
            // Tread blocks give the tyre a grip.
            for(int j=0;j<20;j++)
            {
                float a=j*Mathf.PI/10;
                for(int e=-1;e<=1;e+=2)
                    m.Box(hub,Mathf.Cos(a+e*.08f)*size*.47f,e*width*.24f,Mathf.Sin(a+e*.08f)*size*.47f,size*.07f,width*.44f,size*.07f,Dark)
                        .localRotation=Quaternion.Euler(0,-a*Mathf.Rad2Deg,0)*Quaternion.Euler(e*22,0,0);
            }
            m.Can(hub,0,-side*width*.46f,0,size*.56f,.09f,Gold);
            m.Can(hub,0,-side*width*.52f,0,size*.2f,.09f,Dark);
            for(int j=0;j<6;j++) m.Can(hub,Mathf.Cos(j*1.047f)*size*.19f,-side*width*.56f,Mathf.Sin(j*1.047f)*size*.19f,.045f,.05f,Tin);
        }

        // The player's tractor stands where it was left. While it is ridden it follows the driver.
        public void Drive(Vector3 seat,float yaw,bool works)
        {
            var turn=Quaternion.Euler(0,yaw,0);
            tractor.transform.SetPositionAndRotation(seat+turn*Vector3.forward*SeatBack,turn);
            harvesting=works;
        }
        bool harvesting;
        public Vector3 TractorSeat => tractor.transform.position-tractor.transform.forward*SeatBack;
        public float TractorYaw => tractor.transform.eulerAngles.y;
        public Vector3 HarvestPoint => tractor.transform.TransformPoint(0,0,HarvestReach);
        void TractorView(float dt)
        {
            bool rides=f.Gear==Gear.Tractor;
            if(tractorHull.enabled==rides) tractorHull.enabled=!rides;
            MachineView(own,rides && harvesting,dt);
            SetVisible(own.trailer,f.HasTractor);
            if(!f.HasTractor) return;
            var paint=m.Paint(f.hand.stage==Stage.Packed?game.rules.flavors[f.hand.flavor].color:stagePaint[(int)f.hand.stage]);
            own.load.Fill(f.hand,f.PailLimit,paint);
        }
        public Vector3 TrailerTop => own.trailer.TransformPoint(0,1.35f,0);
        // A driver holds the wheel.
        static void Sit(Figure who)
        {
            who.legL.localRotation=Quaternion.Euler(-78,0,0);
            who.legR.localRotation=Quaternion.Euler(-78,0,0);
            who.armL.localRotation=who.armR.localRotation=Quaternion.Euler(-58,0,0);
        }
    }
}
