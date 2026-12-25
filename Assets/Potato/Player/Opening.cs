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

        // An empty place on the page of machines. True when the click has bought the machine.
        bool StationCard(int i,float x,float y)
        {
            const float w=104;
            bool next=i==f.steps, afford=next && f.cash>=game.StationCost, wanted=next && goalNow!=null && goalNow.goal==Goal.Station;
            Sheet(x,y,w,138,next?Hex("FFF3CF"):Hex("E6D3AC"),wanted?yellow:afford?leaf:line,wanted||afford?4:2.6f);
            Paint.Symbol(i,x+25,y+5,54,new Color(1,1,1,next?.85f:.3f));
            Text(x+4,y+57,w-8,20,rules.recipes[i].station,14.5f,next?bark:soft,true,TextAnchor.MiddleCenter);
            if(!next) { Symbol(Icon.Lock,x+w/2-15,y+88,30); return false; }
            Text(x+4,y+75,w-8,18,"+"+Money(game.StationGain)+"/szt.",12.5f,Hex("3F7F24"),true,TextAnchor.MiddleCenter);
            if(afford) return Button(x+8,y+98,w-16,31,Zl(game.StationCost),true,leaf) && BuyStation();
            Paint.Box(x+8,y+98,w-16,29,Hex("B99763"),9);
            Paint.Box(x+10,y+100,w-20,25,fold,7);
            float part=Mathf.Clamp01((float)f.cash/game.StationCost)*(w-20);
            if(part>8) Paint.Box(x+10,y+100,part,25,Hex("F2CE77"),7);
            Text(x+12,y+98,w-24,28,Zl(game.StationCost),14.5f,bark,true,TextAnchor.MiddleCenter);
            return false;
        }

        // The whole ladder from a raw potato to a packet, shown until the page has the machine it needs.
        void StationOffer(float x,float y)
        {
            Sheet(x,y+44,664,533,sheet,line);
            Text(x+20,y+54,624,38,"Od ziemniaka do paczki chipsów",24,bark,true,TextAnchor.MiddleCenter);
            Paragraph(x+50,y+92,564,42,"Każda maszyna podnosi cenę tego samego ziemniaka. Kupujesz je po kolei, a towar sprzedajesz już od pierwszej.",14.5f,soft,TextAnchor.UpperCenter);
            double best=f.PackPrice(rules,95);
            for(int i=0;i<=Farm.Machines;i++)
            {
                // Steps of a staircase: the higher, the more expensive.
                double price=f.GoodsPrice(rules,(Stage)i,95);
                float left=x+15+i*91, tall=62+128*(float)(price/best), top=y+430-tall;
                bool have=i<=f.steps, next=i==f.steps+1;
                Paint.Box(left,top,86,tall+34,next?yellow:line,11);
                Paint.Box(left+3,top+3,80,tall+28,have?Hex("DCEBBE"):next?Hex("FFF3CF"):Hex("EAD9B4"),9);
                Paint.Symbol((int)Icon.Raw+i,left+13,top+5,60,have || next?Color.white:new Color(1,1,1,.55f));
                Text(left+2,top+63,82,24,Money(price),16.5f,have?Hex("3F7F24"):bark,true,TextAnchor.MiddleCenter);
                Text(left+2,y+437,82,22,i==0?"z pola":rules.recipes[i-1].station,13,have?bark:soft,true,TextAnchor.MiddleCenter);
                if(have && i>0) Symbol(Icon.Star,left+58,top-12,26);
            }
            Text(x+20,y+470,624,22,"Cena za sztukę o jakości od 95. Olej, przyprawy i folia kosztują razem 1,6 zł.",13,soft,false,TextAnchor.MiddleCenter);
            int cost=game.StationCost;
            bool ready=f.cash>=cost;
            if(!ready) Bar(x+132,y+500,400,14,(float)f.cash/cost,yellow);
            string name=f.workshop?"Postaw: "+rules.recipes[f.steps].station:"Otwórz garaż z myjką";
            if(Button(x+132,y+(ready?500:520),400,ready?58:46,name+"   "+(ready?Zl(cost):"brakuje "+Zl(cost-f.cash)),ready,yellow,ready?(int)Icon.Coin:(int)Icon.Lock) && BuyStation())
                UpdateEquipment(0);
        }
    }
}
