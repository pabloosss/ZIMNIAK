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
            // Stand clear of the sign over the roof line and at the player's eye level.
            m.Box(shutter,0,-1.62f,-.13f,4.5f,1.36f,.08f,Pine);
            m.Box(shutter,0,-.92f,-.14f,4.62f,.08f,.11f,Gold);
            m.Box(shutter,0,-2.32f,-.14f,4.62f,.08f,.11f,Gold);
            m.Sign(shutter,"PRZETWÓRNIA",0,-1.36f,-.18f,.46f);
            gatePrice=m.Sign(shutter,"",0,-1.94f,-.18f,.27f,Gold);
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
            int missing=f.workshop?-2:Mathf.Max(0,game.rules.workshop-f.cash);
            if(missing==shownMissing) return;
            shownMissing=missing;
            gatePrice.text=f.workshop?"Otwarte":missing>0?"Brakuje "+missing+" zł":"Otwórz za "+game.rules.workshop+" zł";
        }
    }
}
