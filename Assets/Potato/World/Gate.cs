using UnityEngine;
using static Potato.Models;

namespace Potato
{
    // Wooden shutter across the garage until the workshop is bought.
    // The shelf on the right closes the rest of the opening.
    public sealed partial class Yard
    {
        const float GateLeft=-7.1f, GateRight=5.62f, GateTop=3.4f;
        public Target gate;
        Transform shutter;
        TextMesh gatePrice;
        float gateLift;
        int shownMissing=-1;

        void BuildGate()
        {
            float wide=GateRight-GateLeft, middle=(GateLeft+GateRight)*.5f;
            gate=Hit(Kind.Gate,0,new Vector3(middle,GateTop*.5f,2.98f),new Vector3(wide,GateTop,.24f));
            shutter=m.Group(root,"Brama",new Vector3(middle,GateTop,2.98f));
            const int planks=11;
            float tall=GateTop/planks;
            for(int i=0;i<planks;i++)
                m.Box(shutter,0,-tall*(i+.5f),0,wide,tall-.025f,.1f,i%2==0?"A9713F":"9A6338");
            for(int i=-2;i<=2;i++) m.Box(shutter,i*wide*.235f,-GateTop*.5f,-.07f,.17f,GateTop-.06f,.05f,Dark);
            // A big padlock and the price. The pictures say what waits behind the door.
            m.Box(shutter,0,-1.5f,-.12f,3.9f,1.1f,.08f,Pine);
            for(int s=-1;s<=1;s+=2) m.Box(shutter,0,-1.5f+s*.57f,-.13f,4.02f,.08f,.11f,Gold);
            PotatoPicture(shutter,-1.25f,-1.52f,-.17f,.92f);
            Arrow(shutter,-.02f,-1.5f,-.18f,.72f,Milk);
            BagPicture(shutter,1.12f,-1.47f,-.17f,.86f,Red);
            BagPicture(shutter,1.46f,-1.53f,-.23f,.76f,Gold);
            Padlock(shutter,-.95f,-2.6f,-.22f,.78f);
            m.Box(shutter,.42f,-2.62f,-.12f,1.9f,.62f,.07f,Dark);
            m.Box(shutter,.42f,-2.62f,-.11f,2.02f,.74f,.05f,Gold);
            gatePrice=m.Sign(shutter,"",.42f,-2.62f,-.165f,.42f,Gold);
            gateLift=f.workshop?1:0;
            GateView(0);
        }
        void GateView(float dt)
        {
            if(gate.gameObject.activeSelf==f.workshop) gate.gameObject.SetActive(!f.workshop);
            if(f.workshop) gateLift=Mathf.Min(1,gateLift+dt*.75f);
            bool visible=gateLift<1;
            if(shutter.gameObject.activeSelf!=visible) shutter.gameObject.SetActive(visible);
            if(!visible) return;
            // Roll up towards the beam.
            shutter.localScale=new Vector3(1,Mathf.Max(.02f,1-Mathf.SmoothStep(0,1,gateLift)),1);
            int missing=f.workshop?-2:f.cash>=game.rules.workshop?1:0;
            if(missing==shownMissing) return;
            shownMissing=missing;
            Caption(gatePrice,Thousands(game.rules.workshop)+" zł",.42f,1.7f);
            gatePrice.color=Hex(missing==0?Gold:"B8FF7A");
        }
    }
}
