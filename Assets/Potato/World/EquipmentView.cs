using UnityEngine;
using static Potato.Models;

namespace Potato
{
    public sealed partial class Yard
    {
        Transform dispatchCart;
        MeshRenderer pickupBeacon;
        float cartTime;

        void BuildExtras()
        {
            // A loading cart at the scales moves out along the dispatch lane.
            var van=dispatchCart=m.Group(root,"Wózek kuriera",Vector3.zero);
            m.Box(van,0,.34f,0,1.14f,.146f,1.178f,Dark);
            m.Box(van,0,.62f,.077f,1.116f,.524f,1.126f,Blue);
            m.Box(van,0,.906f,.077f,1.149f,.077f,1.149f,Gold);
            m.Box(van,0,.558f,-.508f,.955f,.251f,.046f,Pine);
            for(int s=-1;s<=1;s+=2) m.Piece(van,m.Bag,m.Paint(s<0?Red:Gold),new Vector3(s*.2f,.56f,-.55f),0,.3f);
            for(int s=-1;s<=1;s+=2)
            {
                for(int j=-1;j<=1;j+=2) m.Round(van,s*.55f,.192f,j*.393f,.146f,.377f,.377f,Dark);
                m.Box(van,s*.248f,1.12f,0,.458f,.365f,.727f,Oak);
                m.Box(van,s*.248f,1.128f,0,.075f,.374f,.734f,Milk);
                m.Box(van,s*.486f,1.147f,-.457f,.033f,.631f,.048f,Tin);
            }
            m.Box(van,0,1.476f,-.457f,1.11f,.08f,.077f,Tin);
            pickupBeacon=m.Can(van,0,1.58f,-.457f,.14f,.126f,Gold).GetComponent<MeshRenderer>();
        }

        public void CourierDeparture()
        {
            ShowShipment();
            cartTime=4.8f;
        }
        void ExtrasView(float dt)
        {
            VanView(dt);
            dispatchCart.gameObject.SetActive(f.owns[Farm.Courier]);
            if(!f.owns[Farm.Courier]) return;
            cartTime=Mathf.Max(0,cartTime-dt);
            float run=Mathf.SmoothStep(0,1,1-Mathf.Abs(cartTime-1.6f)/1.6f);
            dispatchCart.position=new Vector3(8.63f,0,3.83f+run*2.7f);
            pickupBeacon.sharedMaterial=m.Paint(cartTime>0 && Mathf.Sin(Time.time*16)>0?Milk:f.autoCourier?Gold:Red);
        }
    }
}
