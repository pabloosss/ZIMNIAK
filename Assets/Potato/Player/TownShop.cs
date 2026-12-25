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
            if(bed>=0 && !f.Active(Farm.Guard) && noticeLeft<1) Notify("Stonka na polu "+(bed/3+1)+"!   Wciągnij ją, zanim zje plon");
        }
        void UseBoard()
        {
            int slot=game.HandOffer;
            if(slot>=0) Ship(slot);
            else
            {
                Open(Panel.Store);
                ShowPage(TownPage);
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

        const float OfferWidth=(LeftWidth-2*Gap)/3, OfferHeight=262;
        void TownItems(float x,float y)
        {
            PageTitle(x,y,TownPage,"Miasto zamawia","Płaci po zebraniu całej dostawy. Paczki wysyłasz ze skrzyni i ze zbiornika.");
            for(int i=0;i<Farm.ContractCount;i++) OfferCard(i,x+i*(OfferWidth+Gap),y+46);
            y+=318;
            const float w=OfferWidth, h=202;
            Sheet(x,y,w,h,sheet,line);
            Heading(Farm.Fame,x+14,y+8,"Zaufanie miasta");
            Text(x+18,y+54,130,24,"Wykonane umowy",15,soft,true);
            Text(x+18,y+78,120,50,f.contractsDone.ToString(),36,bark,true);
            Text(x+w-134,y+54,116,24,"Dopłata do cen",15,soft,true,TextAnchor.MiddleRight);
            Text(x+w-134,y+78,116,50,"+"+Mathf.RoundToInt((float)(f.ContractFactor(0)-1)*100)+"%",36,green,true,TextAnchor.MiddleRight);
            Paragraph(x+18,y+132,w-36,64,"Większa oferta to dopłata wyższa o kolejne 10%.",14,soft);

            x+=w+Gap;
            Sheet(x,y,w,h,sheet,line);
            Heading((int)Icon.Star,x+14,y+8,"Moda dnia");
            Symbol((int)Icon.Flavor+f.Trend,x+12,y+54,92);
            Text(x+110,y+60,w-122,32,rules.flavors[f.Trend].label,19,bark,true);
            Paragraph(x+110,y+92,w-122,64,f.recipes[f.Trend]?"Te paczki sprzedasz dzisiaj o 50% drożej.":"Nie masz jeszcze tego przepisu.",14,soft);
            Text(x+18,y+168,w-36,22,"Moda zmienia się codziennie o 7:00.",13.5f,soft,true);

            x+=w+Gap;
            Sheet(x,y,w,h,sheet,line);
            Heading((int)Icon.Order,x+14,y+8,"Zamówienia");
            Bar(x+16,y+50,w-32,14,(float)f.orderDone/Farm.OrderSize(f.order),yellow);
            for(int i=0;i<3;i++)
            {
                float top=y+72+i*42;
                Paint.Box(x+14,top,w-28,37,i==0?Hex("F6DC93"):Hex("F0D9A8"),9);
                Text(x+26,top,120,36,i==0?f.orderDone+" / "+Farm.OrderSize(f.order)+" paczek":Farm.OrderSize(f.order+i)+" paczek",14.5f,i==0?bark:soft,true);
                Text(x+w-140,top,114,36,"+"+Zl(f.OrderReward(f.order+i)),16.5f,i==0?green:soft,true,TextAnchor.MiddleRight);
            }
        }
        void OfferCard(int slot,float x,float y)
        {
            var c=f.contracts[slot];
            Sheet(x,y,OfferWidth,OfferHeight,sheet,line);
            if(c.Empty) { Text(x,y,OfferWidth,OfferHeight,"Czekamy na klienta",16,soft,true,TextAnchor.MiddleCenter); return; }
            int packs=game.PacksFor(slot);
            var tone=Hex(rules.flavors[c.flavor].color);
            Paint.Box(x+8,y+8,OfferWidth-16,74,Color.Lerp(tone,line,.28f),9);
            Paint.Box(x+10,y+10,OfferWidth-20,70,Color.Lerp(tone,cream,.55f),8);
            Symbol((int)Icon.Flavor+c.flavor,x+12,y+13,64);
            Text(x+80,y+13,OfferWidth-92,34,Farm.Clients[c.client],20,bark,true);
            Text(x+80,y+44,OfferWidth-92,28,rules.flavors[c.flavor].label,14.5f,soft,true);
            Text(x+14,y+87,90,28,c.done+" / "+c.size,19,bark,true);
            Text(x+84,y+87,OfferWidth-96,28,"+"+Zl(game.ContractReward(slot)),19,Hex("3F7F24"),true,TextAnchor.MiddleRight);
            Bar(x+14,y+118,OfferWidth-28,14,(float)c.done/c.size,yellow);
            string state=c.flavor==f.flavor?"Ten smak właśnie produkujesz":
                "Robisz inny smak. Oferta zniknie za "+Mathf.CeilToInt((Farm.Patience-c.wait)/60)+" min";
            Paragraph(x+12,y+137,OfferWidth-24,36,state,12.5f,c.flavor==f.flavor?Hex("3F7F24"):brick,TextAnchor.UpperCenter);
            if(Button(x+12,y+176,OfferWidth-24,40,packs>0?"Wyślij "+packs+" szt.":"Brak paczek",packs>0,leaf,(int)Icon.Packed)) { Ship(slot); return; }
            int refund=game.ContractRefund(slot);
            if(Button(x+12,y+220,OfferWidth-24,32,refund>0?"Inna oferta, zwrot "+Zl(refund):"Inna oferta",true,Hex("8A6A48")) && game.SwapContract(slot))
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
            Paragraph(x,y+136,250,64,"Każdy obrany ziemniak zostawia jedną obierkę. Beczka stoi w garażu, obok leja.",14,soft);
            if(Button(x,y+204,250,42,"Oddaj rolnikowi",game.PeelValue>0,true,(int)Icon.Coin) && game.SellPeels()) { sound.Store(); Save(false); }
            Divider(x,y+266);
            Paragraph(x,y+278,250,110,f.owns[Farm.Starch]?"Skrobiarnia sama skupuje obierki: "+f.StarchPrice+" zł za 10 szt.":"Skrobiarnia z drzewka zrobi to za Ciebie i zapłaci więcej.",15,soft);
        }

        string FleetState(int id)
        {
            switch(id)
            {
                case Farm.Drone: return "W powietrzu "+game.FlyingDrones+" z "+f.Collectors;
                case Farm.Guard: return game.guardBed>=0?"Goni stonkę":"Patroluje pola";
                default: return game.cargoSlot>=0?"Wozi do: "+Farm.Clients[f.contracts[game.cargoSlot].client]:"Brak paczek na umowy";
            }
        }
    }
}
