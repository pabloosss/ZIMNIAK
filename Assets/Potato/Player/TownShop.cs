using UnityEngine;
using static Potato.Models;
using static Potato.Words;

namespace Potato
{
    // The page about the town: three clients who wait for packets, and the chain of orders.
    public sealed partial class Ranch
    {
        void Ship(int slot)
        {
            string client=Farm.Clients[f.contracts[slot].client];
            int cash=f.cash, done=f.contractsDone, packs=game.PacksFor(slot);
            if(!game.ShipContract(slot)) return;
            bool complete=f.contractsDone>done;
            if(complete) sound.Fanfare(); else sound.Store();
            Notify((complete?L("Umowa wykonana!   "):L("Wysłano ")+packs+L(" paczek   •   "))+L(client)+(f.cash>cash?"   +"+Zl(f.cash-cash):""));
            Save(false);
        }

        void TownItems(float x,float y)
        {
            PageTitle(x,y,TownPage,"Miasto zamawia chipsy");
            Text(x+PageWidth-420,y,420,34,(f.ContractFactor(0)-1<.995?L("Płaci o ")+Mathf.RoundToInt((float)(f.ContractFactor(0)-1)*100)+L("% więcej niż skup"):L("Płaci ")+Mathf.RoundToInt((float)f.ContractFactor(0)*100)+L("% ceny w skupie")),16.5f,green,true,TextAnchor.MiddleRight);
            const float w=(PageWidth-2*Gap)/3;
            for(int i=0;i<Farm.ContractCount;i++) OfferCard(i,x+i*(w+Gap),y+46,w,306);
            // The orders come one after another, each larger than the one before.
            y+=364;
            Sheet(x,y,PageWidth,156,sheet,line);
            Symbol(Icon.Order,x+14,y+8,40);
            Text(x+62,y+10,500,34,"Zamówienia. Liczy się każda sprzedana paczka",18,bark,true);
            const int ahead=4;
            float each=(PageWidth-32-(ahead-1)*34)/ahead;
            for(int i=0;i<ahead;i++)
            {
                float left=x+16+i*(each+34), top=y+56;
                Paint.Box(left,top,each,84,i==0?Hex("E8B93E"):Hex("DCC79B"),14);
                Paint.Box(left+3,top+3,each-6,78,i==0?Hex("FFE9A8"):Hex("F3E4BF"),12);
                Paint.Symbol((int)Icon.Packed,left+8,top+12,58,new Color(1,1,1,i==0?1:.55f));
                Text(left+72,top+8,each-80,30,(i==0?f.orderDone+" / ":"")+Farm.OrderSize(f.order+i),20,i==0?bark:soft,true);
                Text(left+72,top+(i==0?32:36),each-80,28,"+"+Zl(f.OrderReward(f.order+i)),18,i==0?green:soft,true);
                if(i==0) Bar(left+72,top+62,each-86,12,(float)f.orderDone/Farm.OrderSize(f.order),yellow);
                if(i<ahead-1) Symbol(Icon.Next,left+each+3,top+28,28);
            }
        }
        static readonly Color[] clientTints={Hex("6BB7E8"),Hex("F08A5C"),Hex("8CC663")};
        void OfferCard(int slot,float x,float y,float w,float h)
        {
            var c=f.contracts[slot];
            Sheet(x,y,w,h,sheet,line);
            if(c.Empty) { Text(x,y,w,h,"Czekamy na klienta",17,soft,true,TextAnchor.MiddleCenter); return; }
            int packs=game.PacksFor(slot);
            var tone=clientTints[slot];
            Paint.Box(x+9,y+9,w-18,130,line,14);
            Paint.Box(x+12,y+12,w-24,124,tone,12);
            Symbol(Farm.Fame,x+20,y+18,112);
            Symbol(Icon.Packed,x+112,y+66,62);
            Outlined(x+148,y+20,w-172,44,Farm.Clients[c.client],27,cream,TextAnchor.MiddleRight);
            Outlined(x+168,y+80,w-192,44,"+"+Zl(game.ContractReward(slot)),25,yellow,TextAnchor.MiddleRight);
            Text(x+18,y+149,w-36,38,c.done+" / "+c.size+L(" paczek"),21,bark,true,TextAnchor.MiddleCenter);
            Bar(x+20,y+190,w-40,20,(float)c.done/c.size,good);
            if(Button(x+18,y+230,w-36,56,packs>0?L("Wyślij ")+packs+L(" szt."):"Brak paczek",packs>0,leaf,(int)Icon.Packed)) Ship(slot);
        }
    }
}
