using UnityEngine;

namespace Potato
{
    // Shop pages for the long game: repeatable levels, recipes and a fresh farm.
    public sealed partial class Ranch
    {
        bool starConfirm;

        void ShopRow(float x,float top,string title,string stats,string text,Color stripe)
        {
            Card(x,top,714,72,ink);
            Stripe(x,top,4,72,stripe);
            Text(x+20,top+3,330,27,title,18,cream,true);
            Text(x+330,top+3,196,26,stats,14,muted,true,TextAnchor.MiddleRight);
            Text(x+20,top+31,506,34,text,14,muted);
        }
        void Bought()
        {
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
                int level=f.levels[i], cost=game.LevelCost(i);
                float top=y+i*77;
                bool full=level>=d.max, afford=!full && f.cash>=cost;
                ShopRow(x,top,d.label+"   "+level,full?Effect(i,level):Effect(i,level)+"   →   "+Effect(i,level+1),
                    d.description,full?green:afford?yellow:dark);
                if(Button(x+538,top+7,168,36,full?"Maksimum":Zl(cost),afford,afford) && game.Raise(i)) Bought();
                Text(x+530,top+44,184,25,full?"":afford?"Kup poziom "+(level+1):"Brakuje "+Zl(cost-f.cash),13,muted,true,TextAnchor.MiddleCenter);
            }
        }
        void FlavorItems(float x,float y)
        {
            for(int i=0;i<Farm.FlavorCount;i++)
            {
                var d=rules.flavors[i];
                float top=y+i*77;
                bool owned=f.recipes[i], chosen=f.flavor==i, afford=owned || f.cash>=d.cost;
                ShopRow(x,top,d.label+(i>0 && f.Trend==i?"   •   MODA DNIA +50%":""),
                    f.PackPrice(rules,100,i).ToString("0.0",digits)+" zł za paczkę",
                    i==0?"Klasyczne chipsy bez dodatkowych kosztów.":"+"+d.price+" zł do ceny bazowej. Przyprawy kosztują "+d.spice+" zł za każde 5 szt.",
                    chosen?Models.Hex("ADFF99"):owned?green:afford?yellow:dark);
                Fill(x+538,top+52,168,6,Models.Hex(d.color));
                if(Button(x+538,top+9,168,36,chosen?"Produkujesz":owned?"Wybierz":Zl(d.cost),!chosen && afford,!owned && afford)
                    && game.ChooseFlavor(i)) Bought();
            }
            Text(x,y+392,714,28,"Smak dodaje się przy soleniu. Gotowe paczki zachowują swój smak.",15,muted);
        }
        void MarketPanel(float x,float y)
        {
            Text(x,y,300,34,"Rynek",23,cream,true);
            Text(x,y+40,300,26,"Dzisiaj w modzie",15,muted);
            Text(x,y+64,300,34,rules.flavors[f.Trend].label,22,yellow,true);
            Text(x,y+98,300,26,f.recipes[f.Trend]?"Te paczki sprzedasz o 50% drożej.":"Nie masz jeszcze tego przepisu.",14,muted);
            Text(x,y+136,300,26,"Moda zmienia się codziennie o 7:00.",14,muted);
            Fill(x,y+174,296,2,green);
            Text(x,y+186,300,34,"Zamówienia",23,cream,true);
            for(int i=0;i<4;i++)
            {
                int n=f.order+i;
                Text(x,y+228+i*32,190,30,"Nr "+(n+1)+"   •   "+Farm.OrderSize(n)+" paczek",16,i==0?cream:muted,i==0);
                Text(x+176,y+228+i*32,120,30,"+"+Zl(f.OrderReward(n)),16,i==0?yellow:muted,true,TextAnchor.MiddleRight);
            }
            Text(x,y+364,300,28,"Liczy się każda sprzedana paczka.",14,muted);
        }
        void StarPanel(float x,float y)
        {
            int gain=f.StarsAvailable;
            Text(x,y,300,34,"Złote ziemniaki",23,cream,true);
            Text(x,y+36,300,48,f.stars.ToString(),40,yellow,true);
            Text(x,y+84,300,26,"Ceny i nagrody   +"+10*f.stars+"%",16,muted);
            Fill(x,y+122,296,2,green);
            Text(x,y+134,300,30,"Nowa farma",20,cream,true);
            Text(x,y+166,300,26,"Zaczynasz od zera, ale na stałe",14,muted);
            Text(x,y+186,300,26,"zyskujesz +10% za każdy ziemniak.",14,muted);
            double from=6000.0*gain*gain, to=6000.0*(gain+1)*(gain+1);
            Text(x,y+224,180,28,"Czekają na Ciebie",15,muted);
            Text(x+176,y+224,120,28,"+"+gain,20,yellow,true,TextAnchor.MiddleRight);
            Fill(x,y+258,296,7,green);
            Fill(x,y+258,Mathf.Max(7,296*Mathf.Clamp01((float)((f.earned-from)/(to-from)))),7,yellow);
            Text(x,y+268,300,26,"Następny za "+Zl(System.Math.Max(0,to-f.earned))+" przychodu",14,muted);
            if(Button(x,y+306,296,44,gain==0?"Jeszcze za wcześnie":starConfirm?"Na pewno? Kliknij ponownie":"Załóż nową farmę",gain>0,starConfirm))
            {
                if(!starConfirm) starConfirm=true;
                else
                {
                    var next=f.Successor();
                    Enter(next);
                    Save(false);
                    Notify("Nowa farma!   Złote ziemniaki   "+f.stars+"   •   ceny +"+10*f.stars+"%");
                    return;
                }
                sound.Click();
            }
            Fill(x,y+376,296,2,green);
            Text(x,y+388,300,30,"Gdy nie grasz",20,cream,true);
            Text(x,y+420,300,26,f.SellsAlone?"Linia zarabia "+(f.autoRate*f.AwayShare*60).ToString("0.0",digits)+" zł na minutę,":"Kup stały odbiór paczek albo",14,muted);
            Text(x,y+440,300,26,f.SellsAlone?"najwyżej przez "+f.AwayLimit/3600+" h.":"automat z chipsami.",14,muted);
        }
    }
}
