using UnityEngine;
using static Potato.Models;

namespace Potato
{
    // The page for the long game: a fresh farm with a lasting bonus.
    public sealed partial class Ranch
    {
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
