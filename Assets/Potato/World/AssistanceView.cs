using UnityEngine;
using static Potato.Models;

namespace Potato
{
    public sealed partial class Yard
    {
        Transform boots,tongs,thermostat,needle;

        public void BuildAssistance()
        {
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
            thermostat=m.Group(root,"Termostat",new Vector3(MachineX(3)+.42f,1.78f,BeltZ-.42f));
            m.Round(thermostat,0,0,0,.29f,.29f,.082f,Dark);
            m.Round(thermostat,0,0,-.038f,.241f,.241f,.048f,Milk);
            m.Box(thermostat,0,.085f,-.062f,.068f,.026f,.011f,Leaf);
            needle=m.Group(thermostat,"Temperatura",new Vector3(0,0,-.075f));
            m.Box(needle,0,.044f,0,.018f,.099f,.02f,Red);
            AssistanceView(0,null);
        }

        public void AssistanceView(float dt,Target aim)
        {
            SetVisible(boots,f.Active(Farm.Boots));
            SetVisible(tongs,f.Rank(Farm.Rake)>1 && !f.grip.Present && aim && aim.kind==Kind.Potato);
            SetVisible(thermostat,f.workshop && f.owns[Farm.Thermostat]);
            needle.localRotation=Quaternion.Euler(0,0,70-140*f.Rank(Farm.Thermostat)/5f+(machines[3].run>0?4*Mathf.Sin(Time.time*9):0));
        }
    }
}
