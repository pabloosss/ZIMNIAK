using UnityEngine;
using static Potato.Models;

namespace Potato
{
    // Shop pages for the long game: repeatable levels, recipes and a fresh farm.
    public sealed partial class Ranch
    {
        bool starConfirm;

        void Bought(int key)
        {
            Celebrate(key);
            sound.Store();
            Save(false);
        }
        string Effect(int i,int level)
        {
            switch(i)
            {
                case Farm.Brand: return "+"+8*level+"%";
                case Farm.Tuning: return "+"+10*level+"%";
                case Farm.Compost: return "+"+8*level+"%";
                case Farm.Grid: return 10+5*level+" szt.";
                case Farm.Orders: return "+"+15*level+"%";
                default: return 10+5*level+"%, "+(2+level)+" h";
            }
        }
        void LevelItems(float x,float y)
        {
            for(int i=0;i<Farm.LevelCount;i++)
            {
                var d=rules.levels[i];
                int level=f.levels[i], cost=game.LevelCost(i), key=(int)Icon.Level+i;
                bool locked=!f.workshop && Farm.LevelNeedsWorkshop(i), full=level>=d.max, afford=!full && !locked && f.cash>=cost;
                float left=CardX(x,i), top=CardY(y,i);
                float text=Picture(left,top,key,key,d.label,tabTints[LevelPage],afford?leaf:line,locked,20);
                Chip(left+14,top+14,"Poziom "+level,level>0?yellow:cream,bark);
                if(full) Symbol(Icon.Check,left+CardWidth-45,top+11,34);
                Bar(left+18,top+88,CardWidth-36,12,(float)level/d.max,yellow);
                Paragraph(left+10,text,CardWidth-20,38,d.description,13,soft,TextAnchor.UpperCenter);
                // What the player has now and what the next level gives.
                string now=Effect(i,level), next=Effect(i,level+1);
                Paint.Box(left+12,top+173,CardWidth-24,28,Hex("F0D9A8"),8);
                if(full) Text(left+16,top+173,CardWidth-32,27,now,16,bark,true,TextAnchor.MiddleCenter);
                else
                {
                    Text(left+16,top+173,78,27,now,15,soft,true,TextAnchor.MiddleCenter);
                    Symbol(Icon.Next,left+CardWidth/2-12,top+175,24);
                    Text(left+CardWidth-94,top+173,78,27,next,16,Hex("3F7F24"),true,TextAnchor.MiddleCenter);
                }
                if(full)
                {
                    Paint.Box(left+12,top+206,CardWidth-24,42,Hex("DCEBBE"),10);
                    Text(left+16,top+206,CardWidth-32,41,"Maksymalny poziom",15,Hex("3F7F24"),true,TextAnchor.MiddleCenter);
                }
                else if(locked)
                {
                    if(Button(left+12,top+206,CardWidth-24,44,"Chipsownia",true,Hex("8A6A48"),(int)Icon.Lock)) { shopPage=1; sound.Click(); return; }
                }
                else if(Price(left,top,cost,afford) && game.Raise(i)) Bought(key);
            }
        }
        void FlavorItems(float x,float y)
        {
            for(int i=0;i<Farm.FlavorCount;i++)
            {
                var d=rules.flavors[i];
                int key=(int)Icon.Flavor+i;
                bool owned=f.recipes[i], chosen=f.flavor==i, afford=!owned && f.cash>=d.cost;
                float left=CardX(x,i), top=CardY(y,i);
                float text=Picture(left,top,key,key,d.label,Color.Lerp(Hex(d.color),cream,.55f),chosen?yellow:afford?leaf:line,false);
                if(i>0 && f.Trend==i) Chip(left+14,top+14,"Moda +50%",brick,Color.white);
                if(owned) Symbol(Icon.Check,left+CardWidth-45,top+11,34);
                Text(left+12,text-1,CardWidth-24,26,f.PackPrice(rules,100,i).ToString("0.0",digits)+" zł za paczkę",16,Hex("3F7F24"),true,TextAnchor.MiddleCenter);
                Paragraph(left+12,text+25,CardWidth-24,44,i==0?"Klasyczne chipsy bez dodatkowych kosztów.":
                    "+"+d.price+" zł do ceny bazowej. Przyprawy: "+d.spice+" zł za 5 szt.",13,soft,TextAnchor.UpperCenter);
                if(chosen)
                {
                    Paint.Box(left+12,top+206,CardWidth-24,42,Hex("F6DC93"),10);
                    Text(left+16,top+206,CardWidth-32,41,"Produkujesz",16,bark,true,TextAnchor.MiddleCenter);
                }
                else if((owned?Button(left+12,top+206,CardWidth-24,44,"Wybierz",true,true):Price(left,top,d.cost,afford)) && game.ChooseFlavor(i)) Bought(key);
            }
            float nx=CardX(x,5), ny=CardY(y,5);
            Paint.Box(nx,ny,CardWidth,CardHeight,new Color(.7f,.5f,.25f,.16f),12);
            Symbol(4,nx+CardWidth/2-48,ny+22,96);
            Text(nx+10,ny+122,CardWidth-20,28,"Smak dodaje solenie",17,bark,true,TextAnchor.MiddleCenter);
            Paragraph(nx+16,ny+152,CardWidth-32,80,"Gotowe paczki zachowują swój smak, nawet gdy zmienisz przepis.",14,soft,TextAnchor.UpperCenter);
        }
        void MarketPanel(float x,float y)
        {
            Heading((int)Icon.Star,x,y,"Moda dnia");
            Paint.Box(x,y+44,250,108,Hex("F0D9A8"),11);
            Symbol((int)Icon.Flavor+f.Trend,x+4,y+50,96);
            Text(x+100,y+54,144,32,rules.flavors[f.Trend].label,20,bark,true);
            Paragraph(x+100,y+84,144,60,f.recipes[f.Trend]?"Te paczki sprzedasz o 50% drożej.":"Nie masz jeszcze tego przepisu.",14,soft);
            Text(x,y+158,250,24,"Moda zmienia się codziennie o 7:00.",13.5f,soft);
            Divider(x,y+194);
            Heading((int)Icon.Order,x,y+206,"Zamówienia");
            for(int i=0;i<5;i++)
            {
                int n=f.order+i;
                float top=y+252+i*50;
                Paint.Box(x,top,250,44,i==0?Hex("F6DC93"):Hex("F0D9A8"),9);
                Text(x+12,top+2,130,24,"Nr "+(n+1),16,i==0?bark:soft,true);
                Text(x+12,top+21,130,20,Farm.OrderSize(n)+" paczek",13,soft,true);
                Text(x+110,top,96,43,"+"+Zl(f.OrderReward(n)),18,i==0?Hex("3F7F24"):soft,true,TextAnchor.MiddleRight);
                Symbol(Icon.Coin,x+211,top+7,30);
            }
            Bar(x,y+510,250,18,(float)f.orderDone/Farm.OrderSize(f.order),yellow);
            Text(x,y+532,250,24,"Bieżące: "+f.orderDone+" / "+Farm.OrderSize(f.order)+" paczek",14,soft,true,TextAnchor.MiddleCenter);
        }
        void StarPanel(float x,float y)
        {
            int gain=f.StarsAvailable;
            Heading((int)Icon.Golden,x,y,"Złote ziemniaki");
            Paint.Box(x,y+44,250,100,Hex("F6DC93"),11);
            Symbol(Icon.Golden,x+6,y+48,92);
            Text(x+108,y+50,136,54,f.stars.ToString(),46,bark,true);
            Text(x+108,y+102,136,28,"Ceny i nagrody +"+10*f.stars+"%",15,soft,true);
            Divider(x,y+158);
            Heading((int)Icon.Farm,x,y+166,"Nowa farma");
            Paragraph(x,y+206,250,58,"Zaczynasz od zera, ale na stałe zyskujesz +10% za każdy złoty ziemniak.",14,soft);
            double from=6000.0*gain*gain, to=6000.0*(gain+1)*(gain+1);
            Text(x,y+264,160,30,"Czekają na Ciebie",16,bark,true);
            Text(x+150,y+264,100,30,"+"+gain,23,gain>0?Hex("3F7F24"):soft,true,TextAnchor.MiddleRight);
            Bar(x,y+298,250,18,(float)((f.earned-from)/(to-from)),yellow);
            Text(x,y+319,250,24,"Następny za "+Zl(System.Math.Max(0,to-f.earned))+" przychodu",13.5f,soft);
            if(Button(x,y+350,250,48,gain==0?"Jeszcze za wcześnie":starConfirm?"Na pewno? Kliknij":"Załóż nową farmę",gain>0,
                starConfirm?brick:yellow,gain>0?(int)Icon.Golden:(int)Icon.Lock))
            {
                if(!starConfirm) starConfirm=true;
                else
                {
                    var next=f.Successor();
                    Enter(next);
                    Save(false);
                    Notify("Nowa farma!   Złote ziemniaki: "+f.stars+"   •   ceny +"+10*f.stars+"%");
                    return;
                }
                sound.Click();
            }
            Divider(x,y+414);
            Heading((int)Icon.Moon,x,y+422,"Gdy nie grasz");
            Paragraph(x,y+464,250,90,f.SellsAlone?"Farma zarabia "+(f.autoRate*f.AwayShare*60).ToString("0.0",digits)+
                " zł na minutę, najwyżej przez "+f.AwayLimit/3600+" h.":"Kup skup nadwyżek, stały odbiór paczek albo automat z chipsami, a farma zarobi bez Ciebie.",14,soft);
        }
    }
}
