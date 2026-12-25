using UnityEngine;
using static Potato.Models;

namespace Potato
{
    // Shop pages for the long game: recipes and a fresh farm.
    public sealed partial class Ranch
    {
        bool starConfirm;

        void Bought(int key)
        {
            Celebrate(key);
            sound.Store();
            Save(false);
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
                if(IsGoal(key)) Chip(left+CardWidth-12,top+14,"Cel",brick,Color.white,true,(int)Icon.Goal);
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
            Heading((int)Icon.Golden,x,y,"Złote ziemniaki");
            Paint.Box(x,y+44,250,100,Hex("F6DC93"),11);
            Symbol(Icon.Golden,x+6,y+48,92);
            Text(x+108,y+50,136,54,f.stars.ToString(),46,bark,true);
            Text(x+108,y+102,136,28,"Ceny i nagrody +"+10*f.stars+"%",15,soft,true);
            Divider(x,y+158);
            Heading((int)Icon.Moon,x,y+170,"Gdy nie grasz");
            Paragraph(x,y+214,250,110,f.SellsAlone?"Farma zarabia "+(f.autoRate*f.AwayShare*60).ToString("0.0",digits)+
                " zł na minutę, najwyżej przez "+f.AwayLimit/3600+" h.":"Kup skup z magazynu, kuriera albo automat z chipsami, a farma zarobi bez Ciebie.",14,soft);
        }
        void FreshFarm(float x,float y)
        {
            int gain=f.StarsAvailable;
            Sheet(x,y,439,CardHeight,sheet,line);
            Heading((int)Icon.Farm,x+16,y+10,"Nowa farma");
            Paragraph(x+20,y+52,399,44,"Zaczynasz od jednej grządki, ale na stałe zyskujesz +10% do cen i nagród za każdy złoty ziemniak.",14,soft);
            double from=Farm.StarIncome*gain*gain, to=Farm.StarIncome*(gain+1)*(gain+1);
            Text(x+20,y+104,260,30,"Czekają na Ciebie",17,bark,true);
            Text(x+299,y+104,120,30,"+"+gain,24,gain>0?Hex("3F7F24"):soft,true,TextAnchor.MiddleRight);
            Bar(x+20,y+140,399,18,(float)((f.earned-from)/(to-from)),yellow);
            Text(x+20,y+162,399,24,"Następny za "+Zl(System.Math.Max(0,to-f.earned))+" przychodu",13.5f,soft);
            if(!Button(x+20,y+198,399,50,gain==0?"Jeszcze za wcześnie":starConfirm?"Na pewno? Kliknij":"Załóż nową farmę",gain>0,
                starConfirm?brick:yellow,gain>0?(int)Icon.Golden:(int)Icon.Lock)) return;
            if(!starConfirm) { starConfirm=true; sound.Click(); return; }
            Enter(f.Successor());
            Save(false);
            Notify("Nowa farma!   Złote ziemniaki: "+f.stars+"   •   ceny +"+10*f.stars+"%");
        }
    }
}
