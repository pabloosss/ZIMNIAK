using System.Collections.Generic;
using UnityEngine;
using static Potato.Models;

namespace Potato
{
    // The driver's van, its parking place, the gate in the northern fence and the road to the town.
    public sealed partial class Yard
    {
        const float TrackZ=.6f, TrackX=22.4f, GateWest=TrackX-1.6f, GateEast=TrackX+1.6f;
        public Target truck;
        public Vector3 TruckSpot => parking;
        static readonly Vector3 parking=new Vector3(12.2f,0,TrackZ);
        readonly List<Vector3> wayOut=new List<Vector3>(), wayBack=new List<Vector3>();
        readonly List<float> milesOut=new List<float>(), milesBack=new List<float>();
        readonly Transform[] wheels=new Transform[4], load=new Transform[10];
        Transform van, driver, gateLeaf, vanSign;
        TextMesh vanText;
        BoxCollider vanBlock;
        float gateSwing, vanSpin;
        int shownLoad=-1;

        // Ground under the track beyond the fence: how far a point lies inside the road.
        static float TrackDepth(float x,float z)
        {
            float yard=Mathf.Min(3.3f-Mathf.Abs(x-12.9f),2.6f-Mathf.Abs(z+.7f));
            float gate=Mathf.Min(x-10,Mathf.Min(TrackX+1.1f-x,1.1f-Mathf.Abs(z-TrackZ)));
            float north=Mathf.Min(1.1f-Mathf.Abs(x-TrackX),Mathf.Min(z-TrackZ+1.1f,90-z));
            return Mathf.Max(yard,Mathf.Max(gate,north));
        }
        // A smooth line through the given points, with the distance from its start.
        static void Lay(List<Vector3> line,List<float> miles,params float[] at)
        {
            int n=at.Length/2;
            Vector3 P(int i) { i=Mathf.Clamp(i,0,n-1); return new Vector3(at[2*i],0,at[2*i+1]); }
            for(int i=0;i<n-1;i++) for(int j=0;j<(i==n-2?9:8);j++)
            {
                float t=j/8f;
                Vector3 a=P(i-1), b=P(i), c=P(i+1), d=P(i+2);
                var p=.5f*(2*b+(c-a)*t+(2*a-5*b+4*c-d)*(t*t)+(3*b-a-3*c+d)*(t*t*t));
                p.y=Mathf.Max(0,Relief(p.x,p.z)+.05f);
                miles.Add(line.Count==0?0:miles[miles.Count-1]+(p-line[line.Count-1]).magnitude);
                line.Add(p);
            }
        }
        static void Follow(List<Vector3> line,List<float> miles,float along,out Vector3 at,out Vector3 ahead)
        {
            along=Mathf.Clamp(along,0,miles[miles.Count-1]);
            int i=1;
            while(i<line.Count-1 && miles[i]<along) i++;
            at=Vector3.Lerp(line[i-1],line[i],Mathf.InverseLerp(miles[i-1],miles[i],along));
            ahead=(line[i]-line[i-1]).normalized;
        }

        void BuildVan()
        {
            Lay(wayOut,milesOut,12.2f,TrackZ,14,TrackZ,18,TrackZ,20.6f,TrackZ,22,1.4f,TrackX,3.6f,TrackX,14,TrackX,28,TrackX,46,TrackX,64);
            Lay(wayBack,milesBack,TrackX,64,TrackX,46,TrackX,28,TrackX,14,TrackX,3.6f,22,1.4f,20.6f,TrackZ,17.4f,.4f,14.9f,-.2f,13.4f,-1.9f,11.8f,-2.6f,10.5f,-1.4f,10.8f,.2f,12.2f,TrackZ);

            // The van faces +z in its own space.
            van=m.Group(root,"Auto kierowcy",parking);
            var body=m.Group(van,"Nadwozie",Vector3.zero);
            m.Box(body,0,.42f,-.1f,1.2f,.16f,3f,Dark);
            m.Box(body,0,.8f,.95f,1.34f,.66f,.95f,Leaf);
            m.Box(body,0,.74f,1.5f,1.22f,.46f,.34f,Leaf);
            m.Box(body,0,.78f,1.68f,.86f,.24f,.04f,Dark);
            for(int j=-2;j<=2;j++) m.Box(body,j*.15f,.78f,1.71f,.03f,.2f,.02f,Tin);
            m.Box(body,0,.46f,1.72f,1.36f,.14f,.12f,Tin);
            m.Box(body,0,1.76f,.82f,1.3f,.1f,.98f,Leaf);
            m.Box(body,0,1.45f,.46f,1.26f,.62f,.06f,Leaf);
            for(int s=-1;s<=1;s+=2)
            {
                m.Box(body,s*.61f,1.42f,1.26f,.07f,.62f,.07f,Leaf);
                m.Box(body,s*.48f,.8f,1.69f,.2f,.2f,.05f,Lamp);
                m.Box(body,s*.56f,.62f,-1.62f,.16f,.12f,.04f,Red);
                m.Box(body,s*.76f,1.22f,1.2f,.14f,.18f,.05f,Dark);
                m.Box(body,s*.68f,1.0f,.95f,.02f,.05f,.2f,Tin);
                // Sides of the wooden bed.
                for(int h=0;h<3;h++) m.Box(body,s*.68f,.68f+h*.17f,-.62f,.06f,.14f,2f,h%2==0?Oak:Wood);
                for(int j=-1;j<=1;j++) m.Box(body,s*.72f,.84f,-.62f+j*.85f,.05f,.56f,.09f,Dark);
                m.Box(body,s*.62f,.66f,1.18f,.2f,.1f,.86f,Pine);
                m.Box(body,s*.62f,.66f,-.95f,.2f,.1f,.86f,Pine);
            }
            m.Box(body,0,.53f,-.62f,1.34f,.07f,2.02f,Wood);
            for(int h=0;h<3;h++) m.Box(body,0,.68f+h*.17f,-1.61f,1.34f,.14f,.06f,h%2==0?Oak:Wood);
            m.Box(body,0,1.4f,.4f,1.34f,.1f,.06f,Dark);
            // The seat and the steering wheel.
            m.Box(body,0,1.12f,.62f,1.1f,.5f,.12f,"805236");
            m.Can(body,-.3f,1.26f,1.12f,.3f,.03f,Dark).localEulerAngles=Vector3.right*-60;
            // A large packet of chips on the roof.
            m.Box(body,0,2.12f,.72f,.5f,.6f,.16f,Red);
            m.Box(body,0,2.4f,.72f,.54f,.06f,.18f,Gold);
            m.Box(body,0,1.84f,.72f,.54f,.06f,.18f,Gold);
            for(int s=-1;s<=1;s+=2) m.Soft(body,0,2.12f,.72f+s*.09f,.3f,.24f,.05f,Gold);
            m.Weld(body);

            driver=m.Group(van,"Kierowca",new Vector3(-.3f,1.1f,.8f));
            m.Soft(driver,0,.16f,0,.4f,.5f,.3f,Blue);
            m.Soft(driver,0,.52f,.02f,.28f,.3f,.28f,"F2B282");
            m.Can(driver,0,.64f,.01f,.31f,.1f,Red);
            m.Box(driver,0,.6f,.17f,.24f,.03f,.14f,Red);
            for(int s=-1;s<=1;s+=2)
            {
                m.Round(driver,s*.06f,.54f,.15f,.03f,.045f,.03f,Dark);
                m.Limb(driver,new Vector3(s*.18f,.28f,.02f),new Vector3(s*.12f,.18f,.3f),.09f,Blue);
            }
            m.Soft(driver,0,.47f,.16f,.13f,.04f,.04f,"805236");
            m.Weld(driver);

            for(int i=0;i<4;i++)
            {
                var hub=wheels[i]=m.Group(van,"Koło auta",new Vector3(i%2==0?-.64f:.64f,.31f,i<2?1.18f:-.95f));
                m.Can(hub,0,0,0,.62f,.22f,Dark).localEulerAngles=Vector3.forward*90;
                m.Can(hub,(i%2==0?-1:1)*.1f,0,0,.34f,.05f,Gold).localEulerAngles=Vector3.forward*90;
                for(int j=0;j<3;j++) m.Box(hub,(i%2==0?-1:1)*.13f,0,0,.02f,.3f,.05f,Tin).localRotation=Quaternion.Euler(j*60,0,0);
                m.Weld(hub);
            }
            // Crates that fill the bed as the goods come in.
            for(int i=0;i<load.Length;i++)
            {
                var crate=load[i]=m.Group(van,"Skrzynka",new Vector3((i%2-.5f)*.62f,.82f+(i/6)*.3f,.08f-(i%6/2)*.62f));
                m.Box(crate,0,0,0,.56f,.28f,.54f,Oak);
                for(int j=0;j<4;j++)
                    m.Soft(crate,(j%2-.5f)*.24f,.15f,(j/2-.5f)*.22f,.22f,.13f,.2f,i%3==2?"C99A5B":i%3==1?Gold:Red);
                m.Weld(crate);
            }
            truck=Hit(Kind.Truck,0,parking+Vector3.up*.95f,new Vector3(3.4f,1.9f,1.6f));
            vanBlock=truck.GetComponent<BoxCollider>();

            vanSign=m.Group(root,"Tablica kierowcy",new Vector3(12.2f,0,2.35f));
            for(int s=-1;s<=1;s+=2) m.Can(vanSign,s*.95f,.8f,0,.08f,1.6f,Wood);
            m.Box(vanSign,0,1.35f,0,2.3f,.62f,.07f,Pine);
            BagPicture(vanSign,-.84f,1.36f,-.04f,.46f,Red);
            vanText=m.Sign(vanSign,"",.24f,1.35f,-.05f,.27f);

            gateLeaf=m.Group(root,"Brama wjazdowa",new Vector3(GateEast,0,Map.North));
            for(int h=0;h<3;h++) m.Box(gateLeaf,0,.35f+h*.34f,1.6f,.08f,.13f,3.06f,h==1?Milk:Oak);
            for(int j=0;j<2;j++) m.Box(gateLeaf,0,.69f,.12f+j*2.96f,.1f,.9f,.1f,Wood);
            m.Box(gateLeaf,.02f,.69f,1.6f,.06f,.1f,3.1f,Milk).localEulerAngles=Vector3.right*13;
            m.Weld(gateLeaf);
            gateLeaf.localRotation=Quaternion.Euler(0,-90,0);
            VanView(0);
        }

        // The first part of a trip is the drive that can be seen, then the van is behind the hills.
        const float Seen=.86f;
        void VanView(float dt)
        {
            bool owned=f.owns[Farm.Driver];
            SetVisible(vanSign,owned);
            bool home=f.TruckHome, leaving=f.truckTrip<.5f;
            float part=leaving?f.truckTrip*2:(f.truckTrip-.5f)*2, shown=leaving?part/Seen:(part-1+Seen)/Seen;
            bool visible=owned && (home || shown>=0 && shown<=1);
            SetVisible(van,visible);
            bool free=owned && home && (vanBlock.enabled ||
                Mathf.Abs(f.playerX-parking.x)>2.1f || Mathf.Abs(f.playerZ-parking.z)>1.2f);
            if(vanBlock.enabled!=free) vanBlock.enabled=free;
            Vector3 at=parking, ahead=Vector3.right;
            if(!home && visible)
            {
                var line=leaving?wayOut:wayBack;
                var miles=leaving?milesOut:milesBack;
                // Starts and stops gently at the farm, at full speed behind the hill.
                float far=leaving?shown*shown*(2-shown):1-(1-shown)*(1-shown)*(1+shown);
                Follow(line,miles,far*miles[miles.Count-1],out at,out ahead);
                Follow(line,miles,far*miles[miles.Count-1]+1.2f,out _,out var next);
                ahead=(ahead+next).normalized;
                vanSpin+=(at-van.position).magnitude/.31f*Mathf.Rad2Deg;
                foreach(var wheel in wheels) wheel.localRotation=Quaternion.Euler(vanSpin%360,0,0);
                at.y+=.012f*Mathf.Abs(Mathf.Sin(vanSpin*.03f));
            }
            if(visible)
            {
                van.position=at;
                van.rotation=Quaternion.LookRotation(ahead);
                driver.localScale=new Vector3(1,1+.03f*Mathf.Sin(Time.time*2.4f),1);
            }
            bool near=!home && visible && Mathf.Abs(at.z-Map.North)<6;
            float swing=Mathf.MoveTowards(gateSwing,near?1:0,dt*2.2f);
            if(swing!=gateSwing || dt==0)
            {
                gateSwing=swing;
                gateLeaf.localRotation=Quaternion.Euler(0,Mathf.SmoothStep(0,1,swing)*95-90,0);
            }
            if(!owned) return;
            int crates=f.TruckCount==0?0:Mathf.Clamp(Mathf.CeilToInt((float)load.Length*f.TruckCount/f.TruckLoad),1,load.Length);
            for(int i=0;i<load.Length;i++) SetVisible(load[i],i<crates);
            int key=home?f.Active(Farm.Driver)?f.TruckCount*1000+f.TruckLoad:-2:-3;
            if(key==shownLoad) return;
            shownLoad=key;
            Caption(vanText,key==-3?"• • •":key==-2?"II":Thousands(f.TruckCount)+" / "+Thousands(f.TruckLoad),.27f,1.6f);
        }
    }
}
