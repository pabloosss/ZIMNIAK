using UnityEngine;
using static Potato.Models;
using static Potato.Words;

namespace Potato
{
    // The driver and the van.
    public sealed partial class Ranch
    {
        string DriverState()
        {
            if(!f.TruckHome) return f.truckTrip<.5f?"Jedzie do miasta":L("Wraca za ")+Mathf.CeilToInt((1-f.truckTrip)*game.TripTime)+" s";
            if(!f.Active(Farm.Driver)) return "Pauza";
            return f.TruckCount==0?"Czeka na towar":L("Ładuje ")+f.TruckCount+" / "+f.TruckLoad;
        }
        void DriverTick(float dt)
        {
            int orders=f.order, loaded=game.TruckLoaded, income=game.TickDriver(dt);
            if(game.TruckLoaded!=loaded && (body.transform.position-yard.TruckSpot).sqrMagnitude<60) sound.Store();
            if(income<=0) return;
            sound.Click();
            if(f.order>orders) Notify(L("Kierowca zrealizował zamówienie    +")+Zl(income));
        }
    }
}
