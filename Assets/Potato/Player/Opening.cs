using UnityEngine;
using static Potato.Models;

namespace Potato
{
    // The way from selling raw potatoes to making chips, one machine at a time.
    public sealed partial class Ranch
    {
        // The garage opens with its first machine. The other five are bought one by one.
        bool BuyStation()
        {
            bool first=!f.workshop;
            if(!game.BuildStation()) return false;
            sound.Store();
            yard.StationArrived();
            RefreshTips();
            goalNow=game.Advice();
            Save(false);
            Notify(first?"Garaż otwarty!   Wsyp ziemniaki do żółtego leja":rules.recipes[f.steps-1].station+" stoi przy taśmie   •   "+rules.products[f.steps].label+" po "+Money(f.MadePrice(rules,95)));
            noticeLeft=5;
            return true;
        }
        // The next machine in the bottom right corner, until orders for packets take its place.
        void StationGoal(float x,float y)
        {
            int cost=game.StationCost;
            bool ready=f.cash>=cost;
            Card(x,y,310,88,dark);
            Symbol(f.steps,x+8,y+11,64);
            Text(x+78,y+7,146,30,f.workshop?rules.recipes[f.steps].station:"Garaż z myjką",18,cream,true);
            Text(x+206,y+7,90,30,Zl(cost),17,yellow,true,TextAnchor.MiddleRight);
            Bar(x+78,y+42,218,16,(float)f.cash/cost,ready?good:yellow);
            Text(x+78,y+59,218,23,ready?f.workshop?"Podejdź do skrzyni przy taśmie":"Otwórz bramę garażu":"brakuje "+Zl(cost-f.cash),14,ready?good:muted,true);
        }
        static string Money(double n) => n.ToString("0.0",digits)+" zł";

        // The whole ladder from a raw potato to a packet, shown until the page has the machine it needs.
        void StationOffer(float x,float y)
        {
            PageTitle(x,y,shopPage,shopTabs[shopPage],"Czeka na maszynę: "+rules.recipes[StepFor(shopPage)-1].station.ToLower());
            Sheet(x,y+44,LeftWidth,PageHeight-44,sheet,line);
            Text(x+20,y+52,LeftWidth-40,38,"Od ziemniaka do paczki chipsów",24,bark,true,TextAnchor.MiddleCenter);
            Paragraph(x+90,y+88,LeftWidth-180,42,"Każda maszyna podnosi cenę tego samego ziemniaka. Kupujesz je po kolei, a towar sprzedajesz już od pierwszej.",14.5f,soft,TextAnchor.UpperCenter);
            double best=f.PackPrice(rules,95);
            for(int i=0;i<=Farm.Machines;i++)
            {
                // Steps of a staircase: the higher, the more expensive.
                double price=f.GoodsPrice(rules,(Stage)i,95);
                float left=x+16+i*115, tall=62+128*(float)(price/best), top=y+402-tall;
                bool have=i<=f.steps, next=i==f.steps+1;
                Paint.Box(left,top,110,tall+34,next?yellow:line,11);
                Paint.Box(left+3,top+3,104,tall+28,have?Hex("DCEBBE"):next?Hex("FFF3CF"):Hex("EAD9B4"),9);
                Paint.Symbol((int)Icon.Raw+i,left+25,top+5,60,have || next?Color.white:new Color(1,1,1,.55f));
                Text(left+2,top+63,106,24,Money(price),16.5f,have?Hex("3F7F24"):bark,true,TextAnchor.MiddleCenter);
                Text(left+2,y+409,106,22,i==0?"z pola":rules.recipes[i-1].station,13,have?bark:soft,true,TextAnchor.MiddleCenter);
                if(have && i>0) Symbol(Icon.Star,left+84,top-12,26);
            }
            Text(x+20,y+434,LeftWidth-40,22,"Cena za sztukę o jakości od 95. Olej, przyprawy i folia kosztują razem 1,6 zł.",13,soft,false,TextAnchor.MiddleCenter);
            int cost=game.StationCost;
            bool ready=f.cash>=cost;
            if(!ready) Bar(x+218,y+460,400,12,(float)f.cash/cost,yellow);
            string name=f.workshop?"Postaw: "+rules.recipes[f.steps].station:"Otwórz garaż z myjką";
            if(Button(x+218,y+(ready?460:476),400,ready?50:38,name+"   "+(ready?Zl(cost):"brakuje "+Zl(cost-f.cash)),ready,yellow,ready?(int)Icon.Coin:(int)Icon.Lock) && BuyStation())
                UpdateEquipment(0);
        }
    }
}
