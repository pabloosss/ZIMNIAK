using UnityEngine;
using static Potato.Models;

namespace Potato
{
    // Shop pages for the long game: recipes and a fresh farm.
    public sealed partial class Ranch
    {
        // Below the recipes: what sells best today and the next orders.
        void MarketBoards(float x,float y)
        {
            const float w=LeftWidth/2-Gap/2, h=220;
            Sheet(x,y,w,h,sheet,line);
            Heading((int)Icon.Star,x+16,y+10,"Moda dnia");
            Symbol((int)Icon.Flavor+f.Trend,x+16,y+54,104);
            Text(x+132,y+62,w-146,32,rules.flavors[f.Trend].label,21,bark,true);
            Paragraph(x+132,y+96,w-150,60,f.recipes[f.Trend]?"Te paczki sprzedasz dzisiaj o 50% drożej.":"Nie masz jeszcze tego przepisu.",15,soft);
            Text(x+18,y+178,w-36,24,"Moda zmienia się codziennie o 7:00.",13.5f,soft,true);
            x+=w+Gap;
            Sheet(x,y,w,h,sheet,line);
            Heading((int)Icon.Order,x+16,y+10,"Zamówienia");
            Text(x+w-190,y+10,174,38,f.orderDone+" / "+Farm.OrderSize(f.order)+" paczek",15,soft,true,TextAnchor.MiddleRight);
            Bar(x+16,y+52,w-32,16,(float)f.orderDone/Farm.OrderSize(f.order),yellow);
            for(int i=0;i<3;i++)
            {
                int n=f.order+i;
                float top=y+78+i*46;
                Paint.Box(x+16,top,w-32,41,i==0?Hex("F6DC93"):Hex("F0D9A8"),9);
                Text(x+28,top,70,40,"Nr "+(n+1),16,i==0?bark:soft,true);
                Text(x+100,top,140,40,Farm.OrderSize(n)+" paczek",14.5f,soft,true);
                Text(x+w-180,top,118,40,"+"+Zl(f.OrderReward(n)),18,i==0?green:soft,true,TextAnchor.MiddleRight);
                Symbol(Icon.Coin,x+w-54,top+6,29);
            }
        }
        void StarBoard(float x,float y)
        {
            const float w=LeftWidth/2-Gap/2, h=234;
            Sheet(x,y,w,h,sheet,line);
            Heading((int)Icon.Golden,x+16,y+10,"Złote ziemniaki");
            Symbol(Icon.Golden,x+30,y+66,110);
            Text(x+166,y+72,w-180,60,f.stars.ToString(),50,bark,true);
            Text(x+166,y+132,w-180,28,"Ceny i nagrody +"+10*f.stars+"%",16,soft,true);
            x+=w+Gap;
            Sheet(x,y,w,h,sheet,line);
            Heading((int)Icon.Moon,x+16,y+10,"Gdy nie grasz");
            Paragraph(x+18,y+62,w-36,130,f.SellsAlone?"Farma zarabia "+(f.autoRate*f.AwayShare*60).ToString("0.0",digits)+
                " zł na minutę, najwyżej przez "+f.AwayLimit/3600+" h. Nocna zmiana podnosi jedno i drugie.":"Kup nadwyżkę do skupu, kuriera albo automat z chipsami, a farma zarobi bez Ciebie.",16,soft);
        }
        void FreshFarm(float x,float y)
        {
            int gain=f.StarsAvailable;
            PageTitle(x,y,FreshPage,"Nowa farma",tabHints[FreshPage]);
            y+=44;
            const float w=LeftWidth, inner=LeftWidth-40;
            Sheet(x,y,w,232,sheet,line);
            Paragraph(x+20,y+14,inner,44,"Zaczynasz od jednej grządki, ale na stałe zyskujesz +10% do cen i nagród za każdy złoty ziemniak.",14,soft);
            double from=Farm.StarIncome*gain*gain, to=Farm.StarIncome*(gain+1)*(gain+1);
            Text(x+20,y+66,260,30,"Czekają na Ciebie",17,bark,true);
            Text(x+w-140,y+66,120,30,"+"+gain,24,gain>0?Hex("3F7F24"):soft,true,TextAnchor.MiddleRight);
            Bar(x+20,y+102,inner,18,(float)((f.earned-from)/(to-from)),yellow);
            Text(x+20,y+124,inner,24,"Następny za "+Zl(System.Math.Max(0,to-f.earned))+" przychodu",13.5f,soft);
            if(!Button(x+20,y+162,inner,54,gain==0?"Jeszcze za wcześnie":starConfirm?"Na pewno? Kliknij":"Załóż nową farmę",gain>0,
                starConfirm?brick:yellow,gain>0?(int)Icon.Golden:(int)Icon.Lock)) return;
            if(!starConfirm) { starConfirm=true; sound.Click(); return; }
            Enter(f.Successor());
            Save(false);
            Notify("Nowa farma!   Złote ziemniaki: "+f.stars+"   •   ceny +"+10*f.stars+"%");
        }
    }
}
