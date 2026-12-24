using UnityEngine;
using static Potato.Models;

namespace Potato
{
    public sealed partial class Yard
    {
        readonly Transform[] modules=new Transform[6], moduleParts=new Transform[6],
            rackArms=new Transform[3], rackJoints=new Transform[3], sensors=new Transform[6];
        readonly MeshRenderer[] moduleLights=new MeshRenderer[6], rackLights=new MeshRenderer[3],
            sensorLights=new MeshRenderer[6], filmMarks=new MeshRenderer[2];
        readonly int[] rackDevices={Farm.ShelfLoader,Farm.Consolidator,Farm.DispatchArm};
        Transform jets, bridgeRail, bridgeHead, craneRail, craneHook;
        MeshRenderer bridgeLight, craneLight;
        float factoryPulse, craneStart;
        int lastFactoryAction=-1;

        public void BuildFactory()
        {
            for(int i=0;i<6;i++)
            {
                var mount=modules[i]=m.Group(motors[i],game.rules.machines[Farm.PressureWash+i].label,
                    new Vector3(.59f,.627f,-.328f));
                m.Box(mount,0,.033f,0,.327f,.066f,.32f,Dark);
                moduleLights[i]=m.Box(mount,0,.033f,-.165f,.2f,.032f,.018f,Gold).GetComponent<MeshRenderer>();
                var part=moduleParts[i]=m.Group(mount,"Mechanizm",Vector3.up*.21f);
                switch(i)
                {
                    case 0:
                        m.Can(mount,.067f,.194f,0,.108f,.285f,Blue);
                        m.Box(mount,-.045f,.34f,0,.303f,.084f,.075f,Tin);
                        m.Box(part,-.181f,.09f,0,.089f,.072f,.237f,Blue);
                        jets=m.Group(part,"Strumienie wody",Vector3.zero);
                        for(int j=-1;j<=1;j++)
                        {
                            m.Can(part,-.18f,.04f,j*.084f,.055f,.051f,Milk);
                            m.Round(jets,-.18f,-.047f,j*.084f,.034f,.113f,.034f,"77DAF8");
                        }
                        break;
                    case 1:
                        m.Can(part,0,0,0,.144f,.286f,Wood);
                        for(int j=0;j<6;j++)
                            m.Box(part,0,0,0,.31f,.218f,.032f,j%2==0?Oak:Gold).localEulerAngles=Vector3.up*j*30;
                        m.Can(part,0,.146f,0,.205f,.046f,Pine);
                        break;
                    case 2:
                        for(int side=-1;side<=1;side+=2)
                        {
                            m.Box(mount,side*.138f,.211f,0,.032f,.305f,.067f,Dark);
                            m.Box(part,0,0,side*.068f,.257f,.178f,.031f,Milk);
                            m.Box(part,0,-.089f,side*.068f,.257f,.031f,.034f,Tin);
                        }
                        m.Box(part,0,.114f,0,.289f,.06f,.216f,Red);
                        break;
                    case 3:
                        m.Can(mount,0,.2f,0,.216f,.266f,Gold);
                        m.Can(mount,0,.35f,0,.278f,.048f,Dark);
                        m.Can(part,0,0,0,.235f,.045f,Milk);
                        for(int s=-1;s<=1;s+=2) m.Can(mount,s*.13f,.2f,0,.038f,.263f,Tin);
                        break;
                    case 4:
                        m.Can(mount,0,.114f,0,.25f,.095f,Red);
                        m.Can(mount,0,.182f,0,.147f,.09f,Wood);
                        m.Round(part,0,.089f,0,.237f,.21f,.237f,Oak);
                        m.Box(part,.063f,.218f,0,.184f,.036f,.043f,Tin);
                        m.Round(part,.149f,.251f,0,.065f,.072f,.065f,Red);
                        break;
                    case 5:
                        m.Can(part,0,0,0,.256f,.225f,Milk).localEulerAngles=Vector3.right*90;
                        for(int j=0;j<3;j++) m.Box(part,0,0,-.116f,.218f,.026f,.018f,Blue,j*60);
                        for(int j=0;j<2;j++)
                            filmMarks[j]=m.Box(mount,-.059f+j*.118f,.399f,.05f,.089f,.054f,.045f,Tin)
                                .GetComponent<MeshRenderer>();
                        m.Box(mount,0,.385f,.097f,.275f,.101f,.045f,Dark);
                        m.Box(mount,0,.218f,.13f,.056f,.32f,.048f,Dark);
                        break;
                }
                if(i==0) continue;
                var sensor=sensors[i]=m.Group(motors[i],"Fotokomórka",new Vector3(-.675f,.627f,-.45f));
                m.Can(sensor,0,.086f,0,.07f,.174f,Dark);
                sensorLights[i]=m.Can(sensor,0,.19f,0,.096f,.11f,Gold).GetComponent<MeshRenderer>();
                m.Can(sensor,0,.254f,0,.107f,.029f,Tin);
            }
            BuildRackArms();
            // The rails are staggered in depth so the two trolleys can pass each other.
            craneRail=m.Group(root,"Suwnica buforowa",new Vector3(0,3.16f,5.84f));
            m.Box(craneRail,0,0,0,12.76f,.096f,.183f,Tin);
            m.Box(craneRail,0,.046f,-.098f,12.76f,.042f,.027f,Gold);
            for(int s=-1;s<=1;s+=2) m.Box(craneRail,6.21f*s,.38f,0,.095f,.8f,.118f,Tin);
            craneHook=m.Group(craneRail,"Hak",Vector3.zero);
            m.Box(craneHook,0,0,0,.49f,.265f,.328f,Gold);
            craneLight=m.Box(craneHook,0,0,-.17f,.36f,.063f,.028f,Milk).GetComponent<MeshRenderer>();
            m.Can(craneHook,0,-.223f,0,.051f,.262f,Dark);
            m.Box(craneHook,0,-.36f,0,.39f,.061f,.134f,Gold);
            for(int s=-1;s<=1;s+=2) m.Box(craneHook,s*.148f,-.414f,0,.048f,.159f,.117f,Tin,-s*28);

            bridgeRail=m.Group(root,"Robot zastępczy",new Vector3(0,2.88f,6.49f));
            m.Box(bridgeRail,0,0,0,6.72f,.123f,.154f,Blue);
            for(int s=-1;s<=1;s+=2) m.Box(bridgeRail,s*3.23f,-.479f,0,.101f,.958f,.125f,Tin);
            bridgeHead=m.Group(bridgeRail,"Ramię robota",Vector3.zero);
            m.Box(bridgeHead,0,0,0,.51f,.226f,.251f,Pine);
            m.Can(bridgeHead,0,-.204f,0,.093f,.263f,Tin);
            m.Box(bridgeHead,0,-.355f,-.119f,.377f,.196f,.355f,Milk);
            m.Box(bridgeHead,0,-.347f,-.301f,.318f,.123f,.021f,Dark);
            bridgeLight=m.Box(bridgeHead,0,-.347f,-.317f,.207f,.048f,.024f,Gold).GetComponent<MeshRenderer>();
            for(int s=-1;s<=1;s+=2) m.Box(bridgeHead,s*.122f,-.505f,-.13f,.061f,.151f,.105f,Gold,s*19);
        }

        void BuildRackArms()
        {
            string[] labels={"PODAJNIK","B3 + B2","WYSYŁKA"};
            for(int j=0;j<rackDevices.Length;j++)
            {
                int side=j==2?1:-1;
                var frame=rackArms[j]=m.Group(root,labels[j],new Vector3(side*6.982f,1.475f,j==1?2.06f:3.29f));
                frame.localEulerAngles=Vector3.up*side*90;
                m.Box(frame,0,0,0,.907f,.248f,.116f,Dark);
                m.Sign(frame,labels[j],-.063f,0,-.066f,.113f);
                rackLights[j]=m.Round(frame,.35f,0,-.068f,.084f,.084f,.051f,Gold).GetComponent<MeshRenderer>();
                for(int s=-1;s<=1;s+=2) m.Box(frame,s*.385f,.237f,0,.072f,.435f,.086f,Tin);
                var joint=rackJoints[j]=m.Group(frame,"Chwytak",new Vector3(0,-.149f,0));
                string accent=j==0?Blue:j==1?Gold:Pine;
                m.Box(joint,0,0,-.123f,.081f,.074f,.303f,Tin);
                m.Box(joint,0,0,-.281f,.38f,.067f,.096f,accent);
                for(int s=-1;s<=1;s+=2)
                    m.Box(joint,s*.17f,-.057f,-.29f,.05f,.126f,.11f,accent);
            }
        }

        void FactoryTransfer()
        {
            int from=game.factoryFrom, to=game.factoryTo;
            lastFactoryAction=game.factoryEvent;
            factoryPulse=.72f;
            Vector3 start=from<Business.FirstBin?new Vector3(-5+2*from,1.7f,5.92f):Mouth(from-Business.FirstBin);
            if(lastFactoryAction==Farm.FactoryCrane) craneStart=start.x;
            if(to>=Business.FirstBin || from>=Business.FirstBin)
            {
                flashBin=(to>=Business.FirstBin?to:from)-Business.FirstBin;
                flash=.52f;
            }
            TransferEffect(game.factoryLoad,true,start,to<Business.FirstBin?goods[to]:stockViews[to-Business.FirstBin]);
            if(game.factoryLoad.items==null || lastFactoryAction==Farm.Consolidator) return;
            // Keep individual tubers above the other trays while the grabber crosses the line.
            foreach(var item in game.factoryLoad.items)
                if(bodies.TryGetValue(item.id,out var v)) v.arc=lastFactoryAction==Farm.Bypass?.58f:1.04f;
        }

        public void FactoryView(float dt)
        {
            factoryPulse=Mathf.Max(0,factoryPulse-dt);
            if(dt>0 && game.factoryEvent>=0) FactoryTransfer();
            float pulse=Mathf.Sin(factoryPulse*Mathf.PI/.72f);
            for(int i=0;i<6;i++)
            {
                if(i>0)
                {
                    sensors[i].gameObject.SetActive(f.owns[Farm.FlowSensor]);
                    sensorLights[i].sharedMaterial=m.Paint(!f.Active(Farm.FlowSensor)?Red:
                        f.Jammed(i) && Mathf.Sin(Time.time*23)>0?Gold:"82EABA");
                }
                int id=Farm.PressureWash+i;
                modules[i].gameObject.SetActive(f.owns[id]);
                if(!f.owns[id]) continue;
                var slot=f.slots[i];
                bool run=f.Active(id) && !slot.batch.Empty && !slot.Ready(i) && (i!=2 || slot.batch.count>=10);
                moduleLights[i].sharedMaterial=m.Paint(!f.Active(id)?Red:run?"94F869":Gold);
                if(i==0) jets.gameObject.SetActive(run);
                if(i==5)
                    for(int j=0;j<2;j++) filmMarks[j].sharedMaterial=m.Paint(j<f.filmScraps?Gold:Tin);
                if(!run) continue;
                var part=moduleParts[i];
                if(i==1 || i==4) part.Rotate(0,360*dt*f.MachineRate(i),0);
                else if(i==5) part.Rotate(0,0,240*dt*f.MachineRate(i));
                else part.localPosition=Vector3.up*(.21f+(i==0?.021f:i==2?.048f:.091f)*
                    Mathf.Sin(slot.elapsed*(i==3?6:15)));
            }

            for(int j=0;j<rackDevices.Length;j++)
            {
                int id=rackDevices[j];
                rackArms[j].gameObject.SetActive(f.owns[id]);
                if(!f.owns[id]) continue;
                float swing=lastFactoryAction==id?pulse:0;
                rackJoints[j].localEulerAngles=new Vector3(-22*swing,(j==1?67:-55)*swing,0);
                rackLights[j].sharedMaterial=m.Paint(!f.Active(id)?Red:swing>0?Milk:"90ED7D");
            }
            craneRail.gameObject.SetActive(f.owns[Farm.FactoryCrane]);
            float ride=lastFactoryAction==Farm.FactoryCrane?factoryPulse/.72f:0;
            craneHook.localPosition=Vector3.right*Mathf.SmoothStep(-6,craneStart,ride);
            craneLight.sharedMaterial=m.Paint(!f.Active(Farm.FactoryCrane)?Red:ride>0?Milk:Pine);
            bridgeRail.gameObject.SetActive(f.owns[Farm.Bypass]);
            int gap=game.robotStation;
            float target=gap<0?bridgeHead.localPosition.x:-5+2*gap;
            float x=Mathf.MoveTowards(bridgeHead.localPosition.x,target,dt*6);
            bridgeHead.localPosition=new Vector3(x,gap<0?0:-.16f*Mathf.Sin(f.robotCycle*Mathf.PI),0);
            bridgeLight.sharedMaterial=m.Paint(!f.Active(Farm.Bypass)?Red:gap<0?Gold:"9BEC6C");
        }
    }
}
