using UnityEngine;
using static Potato.Models;

namespace Potato
{
    public sealed partial class Yard
    {
        Transform boots;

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
            AssistanceView(0);
        }

        public void AssistanceView(float dt)
        {
            SetVisible(boots,f.Active(Farm.Boots));
        }
    }
}
