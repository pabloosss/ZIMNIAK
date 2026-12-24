using UnityEngine;
using static Potato.Models;

namespace Potato
{
    public sealed partial class Yard
    {
        Transform grate,boots,tongs,thermostat,needle;
        MeshRenderer grateLamp;
        readonly Transform[] readers=new Transform[6],pickupArms=new Transform[6];
        readonly MeshRenderer[] readLights=new MeshRenderer[6];

        public void BuildAssistance()
        {
            grate=m.Group(root,"Zsyp do magazynu",new Vector3(Farm.GrateX,.036f,Farm.GrateZ));
            m.Box(grate,0,0,0,1.56f,.034f,1.24f,Gold);
            m.Box(grate,0,.018f,0,1.42f,.02f,1.1f,Dark);
            for(int j=-5;j<=5;j++) m.Box(grate,j*.127f,.033f,0,.054f,.018f,1.05f,Tin);
            for(int s=-1;s<=1;s+=2)
            {
                m.Box(grate,s*.176f,.05f,0,.414f,.014f,.085f,Gold).localEulerAngles=Vector3.up*(s*31);
                m.Box(grate,s*.176f,.05f,-.21f,.414f,.014f,.085f,Gold).localEulerAngles=Vector3.up*(s*31);
            }
            m.Can(grate,.81f,.46f,.58f,.058f,.97f,Dark);
            m.Box(grate,.81f,.94f,.58f,.8f,.25f,.07f,Pine);
            m.Sign(grate,"Z S Y P",.81f,.947f,.541f,.128f);
            grateLamp=m.Round(grate,.81f,1.125f,.58f,.105f,.125f,.105f,Leaf).GetComponent<MeshRenderer>();

            boots=m.Group(root,"Buty terenowe",new Vector3(7.21f,.04f,-2.97f));
            boots.localRotation=Quaternion.Euler(0,51,0);
            for(int s=-1;s<=1;s+=2)
            {
                float x=s*.112f;
                m.Box(boots,x,.032f,0,.179f,.05f,.37f,Dark);
                m.Round(boots,x,.105f,0,.2f,.15f,.407f,Gold);
                m.Can(boots,x,.205f,.077f,.185f,.31f,Gold);
                m.Can(boots,x,.323f,.077f,.19f,.032f,Pine);
                m.Can(boots,x,.362f,.077f,.144f,.014f,Dark);
            }
            tongs=m.Group(right,"Chwytak teleskopowy",new Vector3(0,.044f,.054f));
            tongs.localRotation=Quaternion.Euler(-3,6,0);
            m.Box(tongs,0,0,.08f,.055f,.054f,.18f,Pine);
            m.Box(tongs,0,0,.31f,.031f,.033f,.32f,Tin);
            m.Box(tongs,0,0,.46f,.135f,.04f,.05f,Gold);
            for(int s=-1;s<=1;s+=2)
            {
                m.Box(tongs,s*.076f,0,.524f,.026f,.036f,.129f,Dark);
                m.Box(tongs,s*.061f,0,.58f,.047f,.041f,.029f,Gold);
            }
            thermostat=m.Group(root,"Termostat",new Vector3(1,.79f,5.29f));
            m.Round(thermostat,0,0,0,.29f,.29f,.082f,Dark);
            m.Round(thermostat,0,0,-.038f,.241f,.241f,.048f,Milk);
            m.Box(thermostat,0,.085f,-.062f,.068f,.026f,.011f,Leaf);
            needle=m.Group(thermostat,"Temperatura",new Vector3(0,0,-.075f));
            m.Box(needle,0,.044f,0,.018f,.099f,.02f,Red);
            for(int i=0;i<6;i++)
            {
                var reader=readers[i]=m.Group(motors[i],"Skaner",new Vector3(-.55f,-.24f,-.672f));
                m.Box(reader,0,0,0,.31f,.155f,.088f,Dark);
                readLights[i]=m.Box(reader,0,0,-.048f,.237f,.046f,.024f,Blue).GetComponent<MeshRenderer>();
                var arm=pickupArms[i]=m.Group(motors[i],"Ramię odbiorcze",new Vector3(.571f,-.261f,-.645f));
                m.Box(arm,0,.052f,-.082f,.064f,.078f,.181f,Tin);
                m.Round(arm,0,.051f,-.16f,.108f,.107f,.065f,Gold);
                m.Box(arm,0,.121f,-.16f,.269f,.045f,.141f,Pine);
            }
            AssistanceView(0,null);
        }

        public void AssistanceView(float dt,Target aim)
        {
            SetVisible(grate,f.owns[Farm.Grate]);
            grateLamp.sharedMaterial=m.Paint(!f.Active(Farm.Grate)?Tin:f.CellarCount>=f.CellarLimit?Red:"8AFF9A");
            SetVisible(boots,f.Active(Farm.Boots));
            SetVisible(tongs,f.Active(Farm.Grabber) && !f.grip.Present && aim && aim.kind==Kind.Potato);
            SetVisible(thermostat,f.Active(Farm.Thermostat) || f.basketRaised);
            needle.localRotation=Quaternion.Euler(0,0,90*(1-Mathf.Clamp01(f.slots[3].elapsed/Farm.Perfect)));
            for(int i=0;i<6;i++)
            {
                bool scan=aim && aim.kind==Kind.Station && aim.index==i && game.ScanProgress>0;
                SetVisible(readers[i],f.owns[Farm.AutoLoad]);
                readLights[i].sharedMaterial=m.Paint(!f.Active(Farm.AutoLoad)?Red:
                    scan && game.Loading?"8AFF9A":"59BEC9");
                SetVisible(pickupArms[i],f.Active(Farm.AutoUnload));
                var angle=Quaternion.Euler(scan && !game.Loading?-63*game.ScanProgress:0,0,0);
                pickupArms[i].localRotation=Quaternion.RotateTowards(pickupArms[i].localRotation,angle,dt*320);
            }
        }
    }
}
