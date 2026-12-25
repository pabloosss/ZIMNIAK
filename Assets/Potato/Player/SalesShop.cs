using UnityEngine;
using static Potato.Models;

namespace Potato
{
    // The driver and the van.
    public sealed partial class Ranch
    {
        string GoodsOnBoard()
        {
            string all="";
            void Add(int count,string unit) { if(count>0) all+=(all==""?"":" i ")+count+unit; }
            Add(f.truckPacks," pacz.");
            Add(f.truckHalf," tow.");
            Add(f.truckRaw," ziemn.");
            return all;
        }
        string DriverState()
        {
            if(!f.TruckHome) return f.truckTrip<.5f?"Jedzie do miasta":"Wraca za "+Mathf.CeilToInt((1-f.truckTrip)*game.TripTime)+" s";
            if(!f.Active(Farm.Driver)) return "Pauza";
            return f.TruckCount==0?"Czeka na towar":"Ładuje "+f.TruckCount+" / "+f.TruckLoad;
        }

        // At the van: pour the pail in, or send the driver off early.
        (string label,float duration) TruckLabel()
        {
            int put=game.PreviewLoad();
            if(put>0) return ("Wsyp do auta   × "+put+"   •   miasto płaci o 20% więcej",.01f);
            return f.TruckCount>0?("Wyślij auto   "+GoodsOnBoard()+"   +"+Zl(game.TruckQuote),.35f):("Kierowca   •   "+DriverState().ToLower(),0);
        }
        void UseTruck()
        {
            int put=game.LoadFromPail();
            if(put>0) { sound.Bucket(put); return; }
            if(!game.SendTruck()) return;
            sound.Store();
            Notify("Kierowca ruszył do miasta");
        }
        void DriverTick(float dt)
        {
            int orders=f.order, loaded=game.TruckLoaded, income=game.TickDriver(dt);
            if(game.TruckLoaded!=loaded && (body.transform.position-yard.TruckSpot).sqrMagnitude<60) sound.Store();
            if(income<=0) return;
            sound.Click();
            if(f.order>orders) Notify("Kierowca zrealizował zamówienie    +"+Zl(income));
        }
    }
}
