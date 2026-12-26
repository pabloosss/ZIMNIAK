using UnityEngine;
using static Potato.Models;
using static Potato.Words;

namespace Potato
{
    // What shows under the crosshair. Every thing on the farm uses the same three pieces:
    // a plate with a picture and a bar, a price tag with the key, and for beginners a line about the mouse.
    public sealed partial class Ranch
    {
        const float PlateWide=300;
        // Until the first few coins the game says which button to use. Later the pictures are enough.
        bool Learning => f.stars==0 && f.earned<400;

        // All of these return where the next piece goes.
        float Plate(float cx,float y,int icon,string title,string right,float part=-1,bool alarm=false)
        {
            float x=cx-PlateWide/2, h=part<0?44:54;
            Pill(x,y,PlateWide,h);
            Symbol(icon,x+10,y+h/2-20,40);
            float side=right==""?0:Mathf.Min(140,Paint.Width(right,18,true)+4), room=PlateWide-82-side;
            Text(x+58,y+(part<0?0:3),room,part<0?h-1:28,title,17.5f,cream,true);
            if(side>0) Text(x+PlateWide-side-16,y+(part<0?0:3),side,part<0?h-1:28,right,18,alarm?bad:yellow,true,TextAnchor.MiddleRight);
            if(part>=0) Bar(x+58,y+32,PlateWide-74,12,part,alarm?bad:yellow);
            return y+h+6;
        }
        // Green when there is enough money, otherwise it fills up like a piggy bank.
        float PriceTag(float cx,float y,string what,int price,string need="")
        {
            const float h=42;
            bool rich=need=="" && f.cash>=price;
            string cost=need==""?Zl(price):"";
            float money=cost==""?0:Paint.Width(cost,19,true)+34, text=Paint.Width(what,16.5f,true), wide=Mathf.Clamp(money+text+76,PlateWide,420), x=cx-wide/2;
            if(rich) { float beat=2+2*Mathf.Sin(Time.unscaledTime*5); Paint.Box(x-beat,y-beat,wide+2*beat,h+2*beat,Fade(good,.5f),22); }
            Paint.Box(x,y+3,wide,h,shade,20);
            Paint.Box(x,y,wide,h,line,20);
            Paint.Box(x+3,y+3,wide-6,h-6,rich?Hex("4E9A2B"):Hex("4B3527"),18);
            if(!rich && need=="") { float part=(float)f.cash/price*(wide-6); if(part>30) Paint.Box(x+3,y+3,part,h-6,Hex("7A5A22"),18); }
            Prompt(x+12,y,28,h-1,"E",16.5f,cream);
            Text(x+48,y,wide-64-money,h-2,need==""?what:L("Najpierw: ")+L(need),16.5f,rich?Color.white:need==""?cream:muted,true);
            if(cost=="") return y+h+6;
            Symbol(Icon.Coin,x+wide-money-10,y+7,27);
            Text(x+wide-money+18,y,money-32,h-2,cost,19,rich?Color.white:yellow,true,TextAnchor.MiddleRight);
            return y+h+6;
        }
        // The next level of an upgrade: what it gives now and what it will give.
        float Tag(int key,float cx,float y) => RankOf(key)>=MaxOf(key)?y:
            PriceTag(cx,y,RankOf(key)==0?TitleOf(key):L(Effect(key,RankOf(key)))+"  →  "+L(Effect(key,RankOf(key)+1)),CostOf(key),NeedOf(key));
        // A key and one word for things without a price.
        static void KeyTag(float cx,float y,string text)
        {
            float wide=PromptWidth(Pieces(text),17.5f)+36;
            Pill(cx-wide/2,y,wide,42);
            Prompt(cx-wide/2+18,y,wide-30,41,text,17.5f,cream);
        }
        static void Hint(float cx,float y,string text)
        {
            if(text=="") return;
            float wide=PromptWidth(Pieces(text),15.5f)+32;
            Pill(cx-wide/2,y,wide,34,.8f);
            Prompt(cx-wide/2+16,y,wide-28,33,text,15.5f,cream);
        }

        void AimHud(float cx,float cy)
        {
            if(!aim) return;
            float y=cy+64;
            int here=BuyableHere();
            // A chest, a hopper, a basket or the van: how full it is, the next level and how to use it.
            void Store(int icon,string title,int count,int limit,string hint)
            {
                float at=Plate(cx,y,icon,title,Number(count)+" / "+Number(limit),(float)count/limit,count>=limit);
                if(here>=0) at=Tag(here,cx,at);
                if(Learning) Hint(cx,at,hint);
            }
            switch(aim.kind)
            {
                case Kind.Plot: FieldHud(cx,y); return;
                case Kind.Station:
                    if(MachineHere>=0) MachineHud(aim.index,cx,y);
                    else if(near && aim.index>=f.steps)
                        PriceTag(cx,y,rules.recipes[aim.index].station,game.StationCost,aim.index>f.steps?rules.recipes[f.steps].station:"");
                    return;
                case Kind.Gate: if(near) PriceTag(cx,y,"Garaż z myjką",rules.workshop); return;
                case Kind.Field:
                {
                    int i=aim.index, level=f.fieldLevels[i];
                    float at=Plate(cx,y,LandCard,L("Pole ")+(i+1),L("poziom ")+level+" / "+Farm.FieldLevels,(float)level/Farm.FieldLevels);
                    if(near) Tag(FirstField+i,cx,at);
                    return;
                }
                case Kind.Tractor:
                    if(!near) return;
                    if(f.HasTractor) KeyTag(cx,y,"E   Wsiądź na traktor");
                    else { float at=Plate(cx,y,(int)Icon.Gear,"Traktor dziadka",""); Hint(cx,at,L("Ruszy, gdy Noszenie będzie na poziomie ")+Farm.TractorGear); }
                    return;
                case Kind.Land: if(near) PriceTag(cx,y,TitleOf(LandCard),game.LandCost); return;
                case Kind.Hall:
                {
                    float at=Plate(cx,y,Farm.Belts,"Hala",f.BeltCount+L(" z ")+Farm.MaxBelts,(float)f.BeltCount/Farm.MaxBelts);
                    if(here>=0) Tag(here,cx,at);
                    else Hint(cx,at,L("Najpierw: ")+game.MissingRequirement(Farm.Belts));
                    return;
                }
                case Kind.Sale:
                {
                    int worth=f.Quote(rules)*(game.chance==Chance.Rush?(int)Business.RushFactor:1), ready=near?game.StockQuote(out int count):0;
                    float at=Plate(cx,y,(int)Icon.Coin,"SKUP",worth>0?"+"+Zl(worth):"");
                    if(ready>0) KeyTag(cx,at,L("E   Cała skrzynia towarów   •   +")+Zl(ready));
                    else if(Learning) Hint(cx,at,f.hand.Empty?"Najpierw zbierz ziemniaki":"PPM   Trzymaj, żeby sprzedać");
                    return;
                }
                case Kind.Cellar: Store(Farm.Silo,"Plony",f.CellarCount,f.CellarLimit,"PPM   Wrzucaj        LPM   Bierz"); return;
                case Kind.Hopper: Store((int)Icon.Raw,"Lej na taśmę",f.hopper,f.HopperLimit,"PPM   Wrzucaj surowe ziemniaki"); return;
                case Kind.Basket: Store(Farm.Lane,"Kosz na plony",f.baskets[aim.index],Farm.BasketLimit,"PPM   Wrzucaj, taśma zawiezie do skrzyni"); return;
                case Kind.Truck:
                    if(!f.owns[Farm.Driver]) return;
                    if(f.TruckHome) Store(Farm.Driver,"Auto do miasta",f.TruckCount,f.TruckLoad,"PPM   Wrzucaj towar");
                    return;
                case Kind.Outbox:
                {
                    if(!f.workshop) return;
                    float at=Plate(cx,y,Farm.Depot,"Towary",Number(f.DepotCount)+" / "+Number(f.DepotLimit),(float)f.DepotCount/f.DepotLimit,f.DepotFree<=0);
                    if(near) KeyTag(cx,at,"E   Otwórz");
                    return;
                }
                case Kind.Board:
                    if(!f.hand.Empty && game.HandOffer>=0) { float at=Plate(cx,y,Farm.Fame,"Miasto czeka na paczki","× "+game.Room(Into.Town)); Hint(cx,at,"PPM   Wrzucaj"); }
                    else if(near) KeyTag(cx,y,"E   Umowy z miastem");
                    return;
                case Kind.Prize: KeyTag(cx,y,L("LPM   Rekordowa bulwa!   •   +")+Zl(game.PrizeValue)); return;
                case Kind.Keepsake: if(near) KeyTag(cx,y,"E   "+L(Keepsakes.At(aim.index).name)); return;
                case Kind.Vault: if(near) KeyTag(cx,y,game.CanOpenVault?"E   Otwórz piwnicę":f.vault?"E   List dziadka":L("E   Piwnica   •   pamiątki ")+f.KeepsakeCount+L(" z ")+Keepsakes.Count); return;
                case Kind.Bell:
                    if(!near) return;
                    if(game.CanRing) KeyTag(cx,y,"E   Zadzwoń   •   pole 2 × szybciej");
                    else Plate(cx,y,Farm.Bell,f.Ringing?"Dzwoni":"Odpoczywa",Mathf.CeilToInt(f.Ringing?f.bellTime:f.bellRest)+" s",f.Ringing?f.bellTime/Farm.BellSeconds(f.Rank(Farm.Bell)):1-f.bellRest/Farm.BellRest);
                    return;
            }
        }

        // A growing bed shows its bar and the seconds that are left. What the others need can be seen on them.
        void FieldHud(float cx,float y)
        {
            int i=aim.index;
            var p=f.plots[i];
            if(p.soil==Soil.Growing)
            {
                const float w=212;
                float x=cx-w/2;
                Pill(x,y,w,40);
                Symbol(FirstLevel+Farm.Compost,x+8,y+3,34);
                Bar(x+48,y+14,w-112,12,p.growth,good);
                Text(x+w-58,y,44,39,Mathf.CeilToInt((1-p.growth)*f.GrowthTime)+" s",16.5f,cream,true,TextAnchor.MiddleRight);
                return;
            }
            if(p.soil==Soil.Ripe)
            {
                // How much still lies on this patch.
                const float w=176;
                float x=cx-w/2;
                int left=f.CropLeft(i);
                Pill(x,y,w,40);
                Symbol(Icon.Raw,x+8,y+3,34);
                Bar(x+48,y+14,w-108,12,(float)left/f.CropSize(i),yellow);
                Text(x+w-56,y,44,39,left.ToString(),17,cream,true,TextAnchor.MiddleRight);
                if(Learning) Hint(cx,y+50,"LPM   Trzymaj i zbieraj");
                return;
            }
            if(Learning) Hint(cx,y,"LPM   Posadź nowe ziemniaki");
        }
    }
}
