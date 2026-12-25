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

        const float CardWidth=(LeftWidth-2*Gap)/3, CardHeight=262;
        void TownItems(float x,float y)
        {
            PageTitle(x,y,TownPage,"Miasto zamawia","Płaci po zebraniu całej dostawy. Paczki wysyłasz ze skrzyni i z wiadra.");
            for(int i=0;i<Farm.ContractCount;i++) OfferCard(i,x+i*(CardWidth+Gap),y+46);
            y+=320;
            Sheet(x,y,LeftWidth,200,sheet,line);
            Heading(Farm.Fame,x+16,y+12,"Zaufanie miasta");
            Text(x+24,y+64,240,30,"Wykonane umowy",16,soft,true);
            Text(x+24,y+92,240,60,f.contractsDone.ToString(),44,bark,true);
            Text(x+284,y+64,240,30,"Dopłata do cen",16,soft,true);
            Text(x+284,y+92,240,60,"+"+Mathf.RoundToInt((float)(f.ContractFactor(0)-1)*100)+"%",44,green,true);
            Paragraph(x+544,y+60,LeftWidth-568,110,"Większa oferta to dopłata wyższa o kolejne 10%. Paczki z umów liczą się też do zwykłego zamówienia.",15,soft);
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
            Paragraph(x,y+136,250,64,"Każdy obrany ziemniak zostawia jedną obierkę. Beczka stoi w garażu, obok leja.",14,soft);
            if(Button(x,y+204,250,42,"Oddaj rolnikowi",game.PeelValue>0,true,(int)Icon.Coin) && game.SellPeels()) { sound.Store(); Save(false); }
            Divider(x,y+266);
            Paragraph(x,y+278,250,110,f.owns[Farm.Starch]?"Skrobiarnia sama skupuje obierki: "+f.StarchPrice+" zł za 10 szt.":"Skrobiarnia z działu Sprzedaż zrobi to za Ciebie i zapłaci więcej.",15,soft);
        }

        void FleetBoard(float x,float y)
        {
            const float w=LeftWidth/2-Gap/2, h=220;
            Sheet(x,y,w,h,sheet,line);
            Heading(Farm.Drone,x+16,y+10,"Co teraz robią");
            int n=0;
            foreach(int id in catalog[DronePage])
            {
                if(!Unlocked(id)) continue;
                float top=y+58+n++*52;
                Symbol(id,x+16,top,40);
                Text(x+66,top-2,w-80,24,rules.machines[id].label,15.5f,bark,true);
                Text(x+66,top+19,w-80,22,f.owns[id]?DeviceLabel(id):"Do kupienia",14,f.Active(id)?green:soft,true);
            }
            x+=w+Gap;
            Sheet(x,y,w,h,sheet,line);
            Heading((int)Icon.Beetle,x+16,y+10,"Stonka");
            int swarms=f.Swarms;
            Text(x+18,y+60,w-150,30,"Zaatakowane grządki",16,soft,true);
            Text(x+w-130,y+60,112,30,swarms.ToString(),22,swarms>0?brick:bark,true,TextAnchor.MiddleRight);
            Text(x+18,y+96,w-150,30,"Przegnane chrząszcze",16,soft,true);
            Text(x+w-130,y+96,112,30,f.brushed.ToString(),22,bark,true,TextAnchor.MiddleRight);
            Paragraph(x+18,y+140,w-36,60,!f.PestsAround?"Pojawi się przy dwóch polach.":"Każdy owad zjada jednego ziemniaka. Przegonisz go ręką, rolnik i dron strażnik też to potrafią.",14.5f,soft);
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
