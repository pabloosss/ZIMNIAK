using UnityEngine;
using static Potato.Models;

namespace Potato
{
    // Contracts with the town, peels and the drone fleet: shop pages and actions in the yard.
    public sealed partial class Ranch
    {
        void WatchBeetles()
        {
            int bed=game.attackedBed;
            // With a guard on duty nobody has to run.
            if(bed>=0 && !f.Active(Farm.Guard) && noticeLeft<1) Notify("Stonka na polu "+(bed/3+1)+"!   Strząśnij ją, zanim zje plon");
        }
        void UseBoard()
        {
            int slot=game.HandOffer;
            if(slot>=0) Ship(slot);
            else
            {
                Open(Panel.Store);
                shopPage=TownPage;
            }
        }
        void Ship(int slot)
        {
            string client=Farm.Clients[f.contracts[slot].client];
            int cash=f.cash, done=f.contractsDone, packs=game.PacksFor(slot), orders=f.order;
            if(!game.ShipContract(slot)) return;
            sound.Store();
            Notify((f.contractsDone>done?"Umowa wykonana!   ":"Wysłano "+packs+" paczek   •   ")+client+
                (f.order>orders?"   •   i zamówienie":"")+(f.cash>cash?"   +"+Zl(f.cash-cash):""));
            Save(false);
        }

        void TownItems(float x,float y)
        {
            for(int i=0;i<Farm.ContractCount;i++) OfferCard(i,CardX(x,i),CardY(y,0));
            for(int n=0;n<catalog[TownPage].Length;n++) if(Item(catalog[TownPage][n],CardX(x,n),CardY(y,3))) return;
            float nx=CardX(x,2), ny=CardY(y,3);
            Paint.Box(nx,ny,CardWidth,CardHeight,new Color(.7f,.5f,.25f,.16f),12);
            Symbol(Farm.Cargo,nx+CardWidth/2-46,ny+16,92);
            Text(nx+10,ny+110,CardWidth-20,28,"Jak to działa",17,bark,true,TextAnchor.MiddleCenter);
            Paragraph(nx+14,ny+140,CardWidth-28,116,"Klient płaci po zebraniu całej dostawy. Wyślij paczki z wiadra i regału albo kup drona dostawczego.",14,soft,TextAnchor.UpperCenter);
        }
        void OfferCard(int slot,float x,float y)
        {
            var c=f.contracts[slot];
            Sheet(x,y,CardWidth,CardHeight,sheet,line);
            if(c.Empty) { Text(x,y,CardWidth,CardHeight,"Czekamy na klienta",16,soft,true,TextAnchor.MiddleCenter); return; }
            int packs=game.PacksFor(slot);
            var tone=Hex(rules.flavors[c.flavor].color);
            Paint.Box(x+8,y+8,CardWidth-16,74,Color.Lerp(tone,line,.28f),9);
            Paint.Box(x+10,y+10,CardWidth-20,70,Color.Lerp(tone,cream,.55f),8);
            Symbol((int)Icon.Flavor+c.flavor,x+12,y+13,64);
            Text(x+80,y+13,CardWidth-92,34,Farm.Clients[c.client],20,bark,true);
            Text(x+80,y+44,CardWidth-92,28,rules.flavors[c.flavor].label,14.5f,soft,true);
            Text(x+14,y+87,90,28,c.done+" / "+c.size,19,bark,true);
            Text(x+84,y+87,CardWidth-96,28,"+"+Zl(game.ContractReward(slot)),19,Hex("3F7F24"),true,TextAnchor.MiddleRight);
            Bar(x+14,y+118,CardWidth-28,14,(float)c.done/c.size,yellow);
            string state=c.flavor==f.flavor?"Ten smak właśnie produkujesz":
                "Robisz inny smak. Oferta zniknie za "+Mathf.CeilToInt((Farm.Patience-c.wait)/60)+" min";
            Paragraph(x+12,y+137,CardWidth-24,36,state,12.5f,c.flavor==f.flavor?Hex("3F7F24"):brick,TextAnchor.UpperCenter);
            if(Button(x+12,y+176,CardWidth-24,40,packs>0?"Wyślij "+packs+" szt.":"Brak paczek",packs>0,leaf,(int)Icon.Packed)) { Ship(slot); return; }
            int refund=game.ContractRefund(slot);
            if(Button(x+12,y+220,CardWidth-24,32,refund>0?"Inna oferta, zwrot "+Zl(refund):"Inna oferta",true,Hex("8A6A48")) && game.SwapContract(slot))
            {
                sound.Click();
                Save(false);
            }
        }

        void PeelPanel(float x,float y)
        {
            Heading((int)Icon.Peels,x,y,"Obierki");
            Paint.Box(x,y+44,250,84,Hex("F0D9A8"),11);
            Text(x+14,y+50,130,34,f.peels+" szt.",24,bark,true);
            Text(x+104,y+50,134,34,"warte "+Zl(game.PeelValue),15,Hex("3F7F24"),true,TextAnchor.MiddleRight);
            Bar(x+14,y+96,222,18,(float)f.peels/Farm.PeelLimit,yellow);
            Paragraph(x,y+136,250,64,"Każdy obrany ziemniak zostawia jedną obierkę. Beczka stoi w garażu, na lewo od zlewu.",14,soft);
            if(Button(x,y+204,250,42,"Oddaj rolnikowi",game.PeelValue>0,true,(int)Icon.Coin) && game.SellPeels()) { sound.Store(); Save(false); }
            if(f.owns[Farm.Starch]) FleetRow(Farm.Starch,x,y+256,f.peels>=Farm.PeelBag?"Płaci "+f.StarchPrice+" zł za 10 szt.":"Czeka na obierki");
            Divider(x,y+344);
            Heading(Farm.Fame,x,y+354,"Miasto");
            Row(x,y+398,"Wykonane umowy",f.contractsDone.ToString(),bark);
            Row(x,y+424,"Dopłata do cen","+"+Mathf.RoundToInt((float)(f.ContractFactor(0)-1)*100)+"%",bark);
            Paragraph(x,y+456,250,86,"Większa oferta to dopłata wyższa o kolejne 10%. Paczki z umów liczą się też do zwykłego zamówienia.",14,soft);
        }

        void FleetPanel(float x,float y)
        {
            Heading(Farm.Drone,x,y,"Eskadra");
            Text(x+120,y,130,38,"szybkość +"+10*f.Rank(Farm.Station)+"%",14,soft,true,TextAnchor.MiddleRight);
            for(int i=0;i<flyers.Length;i++) FleetRow(flyers[i],x,y+46+i*88,FleetState(flyers[i]));
            Divider(x,y+406);
            Heading((int)Icon.Beetle,x,y+416,"Stonka");
            Row(x,y+460,"Przegnana",f.brushed+" szt.",bark);
            int swarms=f.Swarms;
            Row(x,y+486,"Zaatakowane grządki",swarms.ToString(),swarms>0?brick:bark);
            Text(x,y+516,250,40,!f.PestsAround?"Pojawi się przy dwóch polach":"Każdy owad zjada jednego ziemniaka",13.5f,soft);
        }
        string FleetState(int id)
        {
            switch(id)
            {
                case Farm.Drone: return "W powietrzu "+System.Array.FindAll(f.droneTargets,n=>n>0).Length+" z "+f.Collectors;
                case Farm.Rain: return game.rainBed>=0?"Podlewa pole "+(game.rainBed/3+1):"Czeka na uprawy";
                case Farm.Guard: return game.guardBed>=0?"Goni stonkę":"Patroluje pola";
                default: return game.cargoSlot>=0?"Wozi do: "+Farm.Clients[f.contracts[game.cargoSlot].client]:"Brak paczek na umowy";
            }
        }
        void FleetRow(int id,float x,float y,string state)
        {
            bool owned=f.owns[id], on=f.Active(id);
            Sheet(x,y,250,80,sheet,line);
            Paint.Box(x+8,y+11,54,56,owned?tabTints[PageFor(id)]:Hex("D9CDB8"),9);
            Paint.Symbol(id,x+11,y+15,48,owned?Color.white:new Color(1,1,1,.5f));
            Text(x+70,y+9,owned?110:176,28,rules.machines[id].label,15.5f,bark,true);
            Paragraph(x+70,y+35,owned?110:172,40,!owned?"Do kupienia":on?state:"Pauza",12.5f,owned && on?Hex("3F7F24"):soft);
            if(owned && Toggle(x+184,y+25,on) && game.ToggleDevice(id)) { sound.Click(); Save(false); }
        }
    }
}
