using UnityEngine;
using static Potato.Models;

namespace Potato
{
    public sealed partial class Yard
    {
        readonly Transform[] tunnels=new Transform[RowCount], lamps=new Transform[RowCount], seedBins=new Transform[RowCount],
            compostBins=new Transform[RowCount], qualityFlags=new Transform[RowCount], ploughs=new Transform[Farm.MaxBeds],
            diggers=new Transform[Farm.MaxBeds], fans=new Transform[4];
        readonly Light[] growLights=new Light[RowCount];
        readonly MeshRenderer[] compostMeters=new MeshRenderer[RowCount];
        static readonly Vector3 DroneHome=new Vector3(-6.62f,2.18f,-5.25f);
        Transform copter, scanner, claws, wheelbarrow, cartWheel, thermos;
        MeshRenderer droneLed;
        Vector3 cartLast, droneLeave;
        int lifting=-1;
        float forkTime, shipment;

        static void SetVisible(Transform part,bool shown)
        {
            if(part.gameObject.activeSelf!=shown) part.gameObject.SetActive(shown);
        }

        public void BuildAgriculture()
        {
            // Each row of equipment inherits visibility from its central bed.
            for(int row=0;row<RowCount;row++) BuildTunnel(row,beds[row*3+1].transform);
            for(int i=0;i<beds.Length;i++) BuildDiggers(i);
            BuildDrone();
            BuildCart();
            AgricultureView(0);
        }

        void BuildTunnel(int row,Transform at)
        {
            var roof=tunnels[row]=m.Group(at,"Tunel szklarniowy",Vector3.zero);
            var light=lamps[row]=m.Group(at,"Lampy nocne",Vector3.zero);
            for(int s=-1;s<=1;s+=2)
            {
                m.Box(roof,s*3.51f,2.1f,0,.08f,.1f,1.84f,Pine);
                m.Box(roof,s*1.76f,2.52f,0,3.63f,.048f,1.85f,"8DB8AC",-s*13);
                for(int j=-1;j<=1;j+=2)
                {
                    m.Can(roof,s*3.51f,1.025f,j*.84f,.064f,2.2f,Tin);
                    m.Can(roof,s*3.51f,.18f,j*.84f,.108f,.49f,Pine);
                    m.Box(roof,s*1.76f,2.526f,j*.9f,3.69f,.099f,.08f,Milk,-s*13);
                }
                m.Box(light,s*3.36f,1.03f,.795f,.046f,2.06f,.045f,Dark);
                m.Box(light,s*2.88f,2.06f,.795f,1,.082f,.16f,Tin);
                m.Box(light,s*2.88f,2.006f,.795f,.87f,.035f,.138f,Milk);
            }
            m.Box(roof,0,2.927f,0,.119f,.102f,1.94f,Pine);
            m.Box(light,0,2.062f,.795f,5.08f,.032f,.037f,Dark);
            m.Box(light,0,2.006f,.795f,.96f,.075f,.146f,Milk);
            var glow=growLights[row]=m.Group(light,"Światło",new Vector3(0,1.83f,.38f)).gameObject.AddComponent<Light>();
            glow.type=LightType.Point;
            glow.color=Hex("FFF0A3");
            glow.intensity=2.7f;
            glow.range=4.8f;
            glow.shadows=LightShadows.None;

            var bin=seedBins[row]=m.Group(at,"Skrzynka sadzeniaków",new Vector3(3.69f,0,-.28f));
            m.Box(bin,0,.08f,0,.38f,.27f,.53f,Wood);
            m.Box(bin,0,.207f,0,.4f,.067f,.56f,Oak);
            for(int i=0;i<6;i++)
            {
                float x=(i%2-.5f)*.16f,z=(i/2-1)*.16f;
                m.Round(bin,x,.25f,z,.169f,.135f,.15f,"B66B32");
                m.Round(bin,x+.02f,.319f,z,.092f,.06f,.049f,Leaf);
            }

            var compost=compostBins[row]=m.Group(at,"Kompostownik",new Vector3(-3.7f,0,-.22f));
            m.Can(compost,0,.194f,0,.43f,.55f,Pine);
            m.Can(compost,0,.48f,0,.47f,.049f,Oak);
            m.Round(compost,0,.505f,0,.428f,.141f,.433f,"643723");
            m.Box(compost,.06f,.545f,0,.158f,.055f,.1f,Leaf,35);
            m.Box(compost,-.09f,.564f,0,.178f,.058f,.095f,"98B954",-21);
            compostMeters[row]=m.Box(compost,0,.27f,-.21f,.134f,.044f,.039f,Dark).GetComponent<MeshRenderer>();

            var flag=qualityFlags[row]=m.Group(at,"Selekcja odmian",new Vector3(3.48f,0,-.66f));
            m.Can(flag,0,.33f,0,.042f,.71f,Wood);
            m.Box(flag,-.14f,.614f,0,.352f,.2f,.033f,Pine);
            m.Round(flag,-.14f,.614f,-.013f,.151f,.151f,.035f,Gold);
            m.Box(flag,-.15f,.613f,-.03f,.058f,.021f,.02f,Milk,-43);
            m.Box(flag,-.11f,.626f,-.03f,.084f,.021f,.02f,Milk,51);
        }

        void BuildDiggers(int i)
        {
            var plough=ploughs[i]=m.Group(carriages[i],"Pług",new Vector3(0,.15f,-.11f));
            m.Box(plough,0,0,0,1.45f,.046f,.042f,Dark);
            for(int j=-1;j<=1;j++)
                m.Box(plough,j*.61f,-.021f,0,.186f,.136f,.031f,Red).localEulerAngles=Vector3.right*31;
            var fork=diggers[i]=m.Group(beds[i].transform,"Kopaczka",Vector3.zero);
            m.Box(fork,0,0,0,1.43f,.11f,.137f,Red);
            m.Box(fork,0,.052f,-.052f,1.4f,.023f,.042f,Gold);
            for(int j=-3;j<=3;j++)
                m.Box(fork,j*.206f,-.031f,-.226f,.042f,.044f,.42f,Tin).localEulerAngles=Vector3.left*8;
            for(int s=-1;s<=1;s+=2)
                m.Can(fork,s*.713f,.017f,0,.185f,.08f,Dark).localEulerAngles=Vector3.forward*90;
        }

        void BuildDrone()
        {
            copter=m.Group(root,"Dron zbierający",DroneHome);
            m.Round(copter,0,.047f,0,.42f,.231f,.36f,Milk);
            m.Can(copter,0,-.045f,0,.32f,.11f,Pine);
            m.Can(copter,0,-.114f,0,.21f,.058f,Dark);
            droneLed=m.Round(copter,0,.016f,-.158f,.117f,.065f,.054f,Gold).GetComponent<MeshRenderer>();
            scanner=m.Group(copter,"Radar",Vector3.up*.163f);
            m.Can(scanner,0,0,0,.045f,.096f,Tin);
            m.Round(scanner,0,.065f,0,.183f,.05f,.159f,Gold).localEulerAngles=Vector3.right*33;
            m.Round(scanner,0,.11f,-.04f,.039f,.046f,.045f,Red);
            claws=m.Group(copter,"Chwytak",Vector3.down*.087f);
            for(int j=0;j<4;j++)
            {
                var arm=m.Group(copter,"Ramię",Vector3.zero);
                arm.localEulerAngles=Vector3.up*(45+j*90);
                m.Box(arm,0,.04f,.197f,.053f,.049f,.27f,Tin);
                m.Can(arm,0,.055f,.322f,.088f,.1f,Dark);
                fans[j]=m.Box(arm,0,.114f,.322f,.35f,.016f,.038f,j%2==0?Gold:Milk);
                var hook=m.Group(claws,"Pazur",Vector3.zero);
                hook.localEulerAngles=arm.localEulerAngles;
                m.Box(hook,0,-.085f,.133f,.03f,.199f,.045f,Gold).localEulerAngles=Vector3.left*16;
                m.Box(hook,0,-.19f,.113f,.031f,.033f,.112f,Dark);
            }
        }

        void BuildCart()
        {
            cartLast=worker.position;
            wheelbarrow=m.Group(worker,"Taczka",Vector3.zero);
            for(int s=-1;s<=1;s+=2)
            {
                m.Box(wheelbarrow,s*.29f,.595f,.498f,.044f,.048f,.845f,Wood).localEulerAngles=Vector3.right*29;
                m.Box(wheelbarrow,s*.29f,.523f,.689f,.061f,.22f,.55f,Pine,s*-12);
            }
            m.Box(wheelbarrow,0,.422f,.689f,.53f,.055f,.552f,Tin);
            m.Box(wheelbarrow,0,.527f,.95f,.56f,.223f,.043f,Pine);
            m.Box(wheelbarrow,0,.533f,.419f,.56f,.219f,.043f,Pine);
            cartWheel=m.Group(wheelbarrow,"Koło",new Vector3(0,.209f,.855f));
            m.Can(cartWheel,0,0,0,.411f,.117f,Dark).localEulerAngles=Vector3.forward*90;
            m.Can(cartWheel,0,0,0,.237f,.13f,Gold).localEulerAngles=Vector3.forward*90;
            m.Box(cartWheel,0,0,0,.133f,.038f,.229f,Tin);
            thermos=m.Group(unit,"Termos",new Vector3(-.263f,.803f,-.094f));
            m.Can(thermos,0,0,0,.107f,.253f,Red);
            m.Can(thermos,0,.13f,0,.113f,.059f,Milk);
            m.Can(thermos,0,-.112f,0,.113f,.038f,Tin);
        }

        public void AgricultureView(float dt)
        {
            for(int row=0;row<f.Area/3;row++)
            {
                SetVisible(tunnels[row],f.Active(Farm.Greenhouse));
                SetVisible(seedBins[row],f.Active(Farm.SeedStore));
                SetVisible(compostBins[row],f.Active(Farm.Composter));
                compostMeters[row].sharedMaterial=m.Paint(f.compostReady?"ADFF99":Dark);
                SetVisible(qualityFlags[row],f.Active(Farm.Selector));
                SetVisible(lamps[row],f.Active(Farm.NightLights));
                growLights[row].enabled=f.NightLightsOn;
            }
            if(dt>0 && game.dugBed>=0)
            {
                DirtBurst(game.dugBed);
                lifting=game.dugBed;
                forkTime=0;
            }
            forkTime+=dt;
            if(forkTime>=.57f) lifting=-1;
            for(int i=0;i<f.Area;i++)
            {
                SetVisible(ploughs[i],f.Active(Farm.SeedDrill));
                SetVisible(diggers[i],f.Automated(i) && f.Active(Farm.Digger) && !(working && focusBed==i));
                if(!f.Active(Farm.Digger)) continue;
                float t=forkTime/.57f;
                float reach=i==lifting?1-Mathf.SmoothStep(0,1,t):i==game.diggingBed?
                    Mathf.SmoothStep(0,1,Mathf.InverseLerp(.73f,1,f.digCycle)):0;
                float pop=i==lifting?Mathf.Sin(t*Mathf.PI):0;
                diggers[i].localPosition=new Vector3(0,.165f+.31f*pop,.886f-.78f*reach);
                diggers[i].localEulerAngles=Vector3.right*(68*(1-reach)+pop*28);
            }
            DroneFlight(dt);
            bool rolling=f.Active(Farm.Wheelbarrow);
            SetVisible(wheelbarrow,rolling);
            SetVisible(thermos,f.Active(Farm.Thermos));
            if(rolling) cartWheel.Rotate(Vector3.right,Vector3.Distance(cartLast,worker.position)*277);
            cartLast=worker.position;
            workerPail.localPosition=rolling?unit.InverseTransformPoint(worker.TransformPoint(0,.492f,.695f)):
                new Vector3(.31f,.59f,.33f);
        }

        void DroneFlight(float dt)
        {
            bool active=f.Active(Farm.Drone);
            SetVisible(copter,active);
            if(!active) { shipment=0; return; }
            SetVisible(scanner,f.Active(Farm.Radar));
            SetVisible(claws,f.Active(Farm.MultiClaw));
            scanner.Rotate(0,dt*225,0);
            for(int j=0;j<fans.Length;j++) fans[j].Rotate(0,dt*(j%2==0?1610:-1610),0);
            droneLed.sharedMaterial=m.Paint(f.CellarCount>=f.CellarLimit?Red:game.droneTarget==null?Gold:"ADFF99");

            // Reuse the physical bodies. Their new destination is resolved by
            // DrawTubers even if the intake has moved the crop to a machine.
            const float flight=.68f;
            if(dt>0 && game.gatheredCount>0)
            {
                shipment=flight;
                droneLeave=copter.position;
                for(int i=0;i<game.gatheredCount;i++)
                {
                    if(!bodies.TryGetValue(game.gathered[i],out var v) || !v.free) continue;
                    v.start=v.body.position;
                    Park(v);
                    v.flight=v.duration=flight+i*.016f;
                    v.arc=1.04f;
                }
            }
            if(shipment>0)
            {
                shipment=Mathf.Max(0,shipment-dt);
                float t=1-shipment/flight;
                copter.position=Vector3.Lerp(droneLeave,CellarMouth(0)+Vector3.up*.5f,Mathf.SmoothStep(0,1,t))+
                    Vector3.up*(1.04f*Mathf.Sin(t*Mathf.PI));
                return;
            }
            var p=game.droneTarget;
            Vector3 dest=p==null?DroneHome:new Vector3(p.x,
                Mathf.Lerp(1.65f,p.y+.35f,Mathf.InverseLerp(.79f,1,f.droneCycle)),p.z);
            dest.y+=Mathf.Sin(Time.time*5)*.032f;
            if(dt<=0) return;
            // Keep the grab aligned with the harvest clock on the longest return from the cellar.
            float speed=7;
            if(p!=null)
            {
                float remaining=(.92f-f.droneCycle)*game.rules.machines[Farm.Drone].seconds/f.FieldRate;
                speed=Mathf.Max(18,Vector3.Distance(copter.position,dest)/Mathf.Max(dt,remaining));
            }
            copter.position=Vector3.MoveTowards(copter.position,dest,dt*speed);
        }
    }
}
