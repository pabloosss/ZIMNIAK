using UnityEngine;
using static Potato.Models;

namespace Potato
{
    // Everyone who sells goods without the player, side by side, so the differences are clear.
    public sealed partial class Ranch
    {
        static readonly int[] sellers={Farm.Driver,Farm.Courier,Farm.Surplus,Farm.Kiosk,Farm.Cargo};
        static readonly string[] sellerRules={
            "Do miasta, o 20% drożej","Cały regał, zwykła cena","Ziemniaki, zwykła cena","Po jednej sztuce, +2 zł","Tylko umowy z miastem"
        };
        static readonly string[] goodsNames={"Wszystko","Towar","Ziemniaki"};

        void SalesPanel(float x,float y)
        {
            Heading(Farm.Driver,x,y,"Kto sprzedaje za Ciebie");
            int n=0;
            for(int i=0;i<sellers.Length;i++) if(Unlocked(sellers[i])) SellerRow(sellers[i],sellerRules[i],x,y+44+n++*82);
            Divider(x,y+460);
            if(!f.owns[Farm.Driver])
            {
                Paragraph(x,y+470,250,90,"Bez pomocników towar sprzedajesz sam w czerwonym stoisku SKUP. Kierowca zdejmie to z Twojej głowy.",14,soft);
                return;
            }
            Text(x,y+468,250,26,"Co wozi kierowca",16,bark,true);
            for(int i=0;i<goodsNames.Length;i++)
                if(Button(x+i*84,y+498,82,36,goodsNames[i],true,f.truckGoods==i?yellow:Hex("8A6A48")) && game.ChooseGoods(i))
                { sound.Click(); Save(false); }
            string load=f.TruckCount>0?"Na aucie: "+GoodsOnBoard()+",  +"+Zl(game.TruckQuote):f.workshop?"Zostawia "+Farm.RawReserve+" ziemniaków dla taśmy":"Zabiera ziemniaki z magazynu";
            Text(x,y+540,250,24,load,13,soft,true);
        }
        string GoodsOnBoard()
        {
            string all="";
            void Add(int count,string unit) { if(count>0) all+=(all==""?"":" i ")+count+unit; }
            Add(f.truckPacks," pacz.");
            Add(f.truckHalf," tow.");
            Add(f.truckRaw," ziemn.");
            return all;
        }
        void SellerRow(int id,string rule,float x,float y)
        {
            bool owned=f.owns[id], on=id==Farm.Courier?f.autoCourier:f.Active(id);
            Sheet(x,y,250,75,sheet,line);
            Paint.Box(x+8,y+10,52,54,owned?tabTints[SalePage]:Hex("D9CDB8"),9);
            Paint.Symbol(id,x+10,y+13,48,owned?Color.white:new Color(1,1,1,.5f));
            Text(x+68,y+4,owned?116:176,26,rules.machines[id].label,15.5f,bark,true);
            Text(x+68,y+27,176,20,rule,12.5f,soft,true);
            Text(x+68,y+47,owned?116:176,22,!owned?"Do kupienia":id==Farm.Cargo && on?FleetState(id):DeviceLabel(id),12.5f,owned && on?Hex("3F7F24"):soft,true);
            if(owned && Toggle(x+186,y+43,on) && game.ToggleDevice(id)) { sound.Click(); Save(false); }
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
