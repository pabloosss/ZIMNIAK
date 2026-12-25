using UnityEngine;
using static Potato.Models;

namespace Potato
{
    public sealed partial class Yard
    {
        Transform rake,dispatchCart;
        MeshRenderer pickupBeacon;
        TextMesh dispatchText;
        int previousPickup=-2;
        float cartTime;

        void BuildExtras()
        {
            // A loading cart at the scales moves out along the dispatch lane.
            var van=dispatchCart=m.Group(root,"Wózek kuriera",Vector3.zero);
            m.Box(van,0,.34f,0,1.14f,.146f,1.178f,Dark);
            m.Box(van,0,.62f,.077f,1.116f,.524f,1.126f,Blue);
            m.Box(van,0,.906f,.077f,1.149f,.077f,1.149f,Gold);
            m.Box(van,0,.558f,-.508f,.955f,.251f,.046f,Pine);
            m.Sign(van,"KURIER",0,.558f,-.542f,.154f);
            for(int s=-1;s<=1;s+=2)
            {
                for(int j=-1;j<=1;j+=2) m.Round(van,s*.55f,.192f,j*.393f,.146f,.377f,.377f,Dark);
                m.Box(van,s*.248f,1.12f,0,.458f,.365f,.727f,Oak);
                m.Box(van,s*.248f,1.128f,0,.075f,.374f,.734f,Milk);
                m.Box(van,s*.486f,1.147f,-.457f,.033f,.631f,.048f,Tin);
            }
            m.Box(van,0,1.476f,-.457f,1.11f,.304f,.077f,Dark);
            dispatchText=m.Sign(van,"",0,1.476f,-.508f,.132f,Gold);
            pickupBeacon=m.Can(van,0,1.698f,-.457f,.14f,.126f,Gold).GetComponent<MeshRenderer>();
        }

        public void MakeRake()
        {
            rake=m.Group(pail,"Zbierak",new Vector3(0,-.14f,.241f));
            m.Box(rake,0,0,0,.386f,.076f,.048f,Pine);
            for(int j=-3;j<=3;j++)
            {
                m.Box(rake,j*.053f,.013f,.069f,.019f,.019f,.15f,Tin);
                m.Box(rake,j*.053f,.031f,.147f,.019f,.055f,.025f,Gold);
            }
        }
        public void CourierDeparture()
        {
            ShowShipment();
            cartTime=4.8f;
        }
        void ExtrasView(float dt)
        {
            VanView(dt);
            rake.gameObject.SetActive(f.owns[Farm.Rake]);
            dispatchCart.gameObject.SetActive(f.owns[Farm.Courier]);
            if(!f.owns[Farm.Courier]) return;
            cartTime=Mathf.Max(0,cartTime-dt);
            float run=Mathf.SmoothStep(0,1,1-Mathf.Abs(cartTime-1.6f)/1.6f);
            dispatchCart.position=new Vector3(8.63f,0,3.83f+run*2.7f);
            pickupBeacon.sharedMaterial=m.Paint(cartTime>0 && Mathf.Sin(Time.time*16)>0?Milk:f.autoCourier?Gold:Red);
            int seconds=!f.autoCourier?-1:f.courierTimer==0?0:
                Mathf.CeilToInt(game.CourierInterval-f.courierTimer);
            if(seconds==previousPickup) return;
            previousPickup=seconds;
            dispatchText.text=seconds<0?"PAUZA":seconds==0?"CZEKA":seconds+" s";
        }
    }
}
