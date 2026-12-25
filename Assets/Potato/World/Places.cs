using UnityEngine;
using static Potato.Models;

namespace Potato
{
    // Empty places at the belt. The next machine waits there in a crate with its price,
    // and comes down from the ceiling once the player pays for it.
    public sealed partial class Yard
    {
        readonly Transform[] places=new Transform[Farm.Machines];
        Transform offer;
        TextMesh offerName, offerPrice, offerGain;
        int shownStep=-1, shownOfferPrice=-1;

        void BuildPlaces()
        {
            for(int i=0;i<places.Length;i++)
            {
                // Corners painted on the floor and a number on a short post.
                var t=places[i]=m.Group(root,"Miejsce "+(i+1),new Vector3(MachineX(i),0,BeltZ-.98f));
                for(int s=-1;s<=1;s+=2) for(int e=-1;e<=1;e+=2)
                {
                    m.Box(t,s*.5f,.062f,e*.3f,.24f,.012f,.06f,Milk);
                    m.Box(t,s*.59f,.062f,e*.23f,.06f,.012f,.2f,Milk);
                }
                m.Box(t,0,.17f,.42f,.07f,.3f,.07f,Dark);
                m.Box(t,0,.42f,.4f,.4f,.3f,.05f,Dark);
                m.Box(t,0,.58f,.4f,.44f,.03f,.08f,Gold);
                m.Weld(t);
                m.Sign(t,(i+1).ToString(),0,.42f,.365f,.22f,Gold);
            }
            offer=m.Group(root,"Następna maszyna",new Vector3(0,0,BeltZ-.95f));
            var crate=m.Group(offer,"Skrzynia",Vector3.zero);
            m.Box(crate,0,.44f,0,1.06f,.74f,.66f,Oak);
            for(int s=-1;s<=1;s+=2)
            {
                m.Box(crate,s*.5f,.44f,-.345f,.09f,.78f,.05f,Pine);
                m.Box(crate,0,.44f+s*.35f,-.345f,1.1f,.09f,.05f,Pine);
                m.Box(crate,s*.36f,.035f,0,.14f,.07f,.7f,Wood);
            }
            m.Box(crate,0,.83f,0,1.12f,.045f,.72f,Wood);
            m.Box(crate,0,.44f,-.365f,.86f,.5f,.03f,Dark);
            // Straps and a red bow, because a new machine is a present.
            for(int s=-1;s<=1;s+=2) m.Box(crate,s*.3f,.855f,0,.07f,.02f,.74f,Red);
            m.Round(crate,-.09f,.92f,0,.17f,.1f,.1f,Red);
            m.Round(crate,.09f,.92f,0,.17f,.1f,.1f,Red);
            m.Weld(crate);
            offerName=m.Sign(offer,"",0,.59f,-.39f,.112f);
            offerPrice=m.Sign(offer,"",0,.435f,-.39f,.13f,Gold);
            offerGain=m.Sign(offer,"",0,.28f,-.39f,.074f,"94F869");
        }
        void PlacesView()
        {
            bool open=f.workshop && !f.FullLine;
            SetVisible(offer,open);
            if(shownStep!=f.steps)
            {
                shownStep=f.steps;
                for(int i=0;i<places.Length;i++) SetVisible(places[i],f.workshop && i>f.steps);
                if(open)
                {
                    offer.localPosition=new Vector3(MachineX(f.steps),0,BeltZ-.95f);
                    offerName.text=game.rules.recipes[f.steps].station.ToUpperInvariant();
                    offerGain.text=((Stage)(f.steps+1)==Stage.Packed?"paczki i zamówienia":"towar droższy o "+(100*game.StationGain/f.MadePrice(game.rules,95)).ToString("0")+"%");
                }
            }
            if(!open) return;
            int missing=Mathf.Max(0,game.StationCost-f.cash);
            if(missing!=shownOfferPrice)
            {
                shownOfferPrice=missing;
                offerPrice.text=missing>0?"brakuje "+missing+" zł":"E    "+game.StationCost+" zł";
                offerPrice.color=Hex(missing>0?Gold:"94F869");
            }
            // Rocks a little as soon as the player can afford it.
            offer.localRotation=missing>0?Quaternion.identity:Quaternion.Euler(0,0,1.6f*Mathf.Sin(Time.time*9)*Mathf.Max(0,Mathf.Sin(Time.time*1.7f)));
        }
        // Shows the machine that has just been bought.
        public void StationArrived()
        {
            var k=machines[f.steps-1];
            k.drop=2.6f;
            shownOfferPrice=-1;
            cargo.Reserve(f.Made,2);
            Place(k);
        }
        void Land(Machine k,float dt)
        {
            k.drop=Mathf.Max(0,k.drop-dt*(1.6f+2.2f*(2.6f-k.drop)));
            Place(k);
            if(k.drop==0) Sparkle(new Vector3(k.still.localPosition.x,1.1f,BeltZ-.5f),1.1f);
        }
        static void Place(Machine k)
        {
            Lift(k.still,k.drop);
            Lift(k.moving,k.drop);
        }
        static void Lift(Transform t,float height)
        {
            var at=t.localPosition;
            at.y=height;
            t.localPosition=at;
        }
    }
}
