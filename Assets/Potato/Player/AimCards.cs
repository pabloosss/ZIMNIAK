using UnityEngine;
using static Potato.Models;

namespace Potato
{
    // The card under the crosshair. It has the same shape for everything on the farm:
    // a picture, a name, how full it is, what the buttons do and the price tag of the next level.
    public sealed partial class Ranch
    {
        const float CardWide=400;
        // A price tag. Green when the player can afford it.
        void Tag(int key,float x,float y,float w,string verb=null)
        {
            bool full=game.Maxed(key), rich=!full && f.cash>=CostOf(key);
            string need=full?"":NeedOf(key);
            if(need!="") rich=false;
            float beat=rich?1.5f+1.5f*Mathf.Sin(Time.unscaledTime*5):0;
            if(rich) Paint.Box(x-beat,y-beat,w+2*beat,40+2*beat,Fade(good,.5f),14);
            Paint.Box(x,y,w,40,line,12);
            Paint.Box(x+3,y+3,w-6,34,full?Hex("4B3527"):rich?Hex("4E9A2B"):Hex("6B4A34"),10);
            if(full) { Text(x+10,y,w-20,39,"Najwyższy poziom",15.5f,muted,true,TextAnchor.MiddleCenter); return; }
            if(need!="") { Text(x+10,y,w-20,39,"Najpierw: "+need,15.5f,muted,true,TextAnchor.MiddleCenter); return; }
            string price=Zl(CostOf(key));
            float cost=Mathf.Min(120,Paint.Width(price,19,true)+4);
            Prompt(x+10,y,28,39,"F",16,cream);
            Text(x+44,y+1,w-62-cost,20,verb??TitleOf(key),14.5f,rich?Color.white:cream,true);
            string now=RankOf(key)==0?"":Effect(key,RankOf(key))+"  →  ";
            Text(x+44,y+18,w-62-cost,19,now+Effect(key,RankOf(key)+1),13.5f,rich?Hex("E2FFC2"):muted,true);
            Text(x+w-cost-10,y,cost,39,price,19,rich?Color.white:yellow,true,TextAnchor.MiddleRight);
        }
        // Returns the height below the title, where more can be drawn.
        float AimCard(float x,float y,float h,int icon,string title,string right,float part=-1,bool alarm=false)
        {
            Card(x,y,CardWide,h,dark);
            Symbol(icon,x+9,y+7,44);
            float side=right==""?0:Mathf.Min(150,Paint.Width(right,18,true)+6);
            Text(x+62,y+6,CardWide-80-side,part<0?46:26,title,19,cream,true);
            if(side>0) Text(x+CardWide-side-14,y+6,side,part<0?46:26,right,18,alarm?bad:yellow,true,TextAnchor.MiddleRight);
            if(part>=0) Bar(x+62,y+35,CardWide-76,13,part,alarm?bad:yellow);
            return y+58;
        }
        void Hint(float x,float y,string text) => Prompt(x+12,y,CardWide-24,26,text,15.5f,cream,true);

        void AimHud(float cx,float cy)
        {
            if(!aim) return;
            float x=cx-CardWide/2, y=cy+58;
            bool empty=f.hand.Empty;
            int tag=near?BuyableHere():-1;
            float below=tag>=0?48:0;
            switch(aim.kind)
            {
                case Kind.Plot: FieldHud(x,y); return;
                case Kind.Station:
                    if(aim.index>=f.steps) break;
                    if(near) MachineHud(aim.index,cx,cy);
                    return;
                case Kind.Sale:
                {
                    int worth=f.Quote(rules), ready=game.StockQuote(out int count);
                    float top=AimCard(x,y,58+(ready>0 && near?72:34),(int)Icon.Coin,game.chance==Chance.Rush?"SKUP płaci potrójnie!":"SKUP",worth>0?"+"+Zl(worth*(game.chance==Chance.Rush?Business.RushFactor:1)):"");
                    Hint(x,top,empty?"Przynieś coś w zbiorniku":"PPM   Strzelaj, żeby sprzedać");
                    if(ready>0 && near) Prompt(x+12,top+30,CardWide-24,30,"F   Sprzedaj całą skrzynię towarów   +"+Zl(ready),15.5f,yellow,true);
                    return;
                }
                case Kind.Cellar:
                {
                    float part=(float)f.CellarCount/f.CellarLimit;
                    float top=AimCard(x,y,90+below,Farm.Silo,"Skrzynia na plony",f.CellarCount+" / "+f.CellarLimit,part,part>=1);
                    Hint(x,top,"LPM   Wciągaj        PPM   Wrzucaj");
                    if(tag>=0) Tag(tag,x+10,top+32,CardWide-20);
                    return;
                }
                case Kind.Outbox:
                {
                    if(!f.workshop) break;
                    int kinds=Mathf.Min(f.DepotKinds,6);
                    float part=(float)f.DepotCount/f.DepotLimit, list=kinds>0?36:0;
                    float top=AimCard(x,y,90+below+list,Farm.Depot,"Skrzynia na towary",f.DepotCount+" / "+f.DepotLimit,part,part>=1);
                    for(int i=0;i<kinds;i++)
                    {
                        var lot=f.DepotLot(i);
                        float left=x+14+i*62;
                        Symbol(lot.stage==Stage.Packed?(int)Icon.Flavor+lot.flavor:(int)Icon.Raw+(int)lot.stage,left,top,30);
                        Text(left+31,top,31,30,lot.count.ToString(),14,cream,true);
                    }
                    Hint(x,top+list,near?"LPM   Wciągaj     PPM   Wrzucaj     E   Lista":"LPM   Wciągaj     PPM   Wrzucaj");
                    if(tag>=0) Tag(tag,x+10,top+list+32,CardWide-20);
                    return;
                }
                case Kind.Hopper:
                {
                    float part=(float)f.hopper/f.HopperLimit;
                    float top=AimCard(x,y,90+below,(int)Icon.Raw,"Lej na taśmę",f.hopper+" / "+f.HopperLimit,part);
                    Hint(x,top,part>=1?"Pełny. Taśma ma co robić":"PPM   Wrzucaj surowe ziemniaki");
                    if(tag>=0) Tag(tag,x+10,top+32,CardWide-20);
                    return;
                }
                case Kind.Basket:
                {
                    int held=f.baskets[aim.index];
                    float top=AimCard(x,y,90+below,Farm.Lane,"Kosz pola "+(aim.index+1),held+" / "+Farm.BasketLimit,(float)held/Farm.BasketLimit);
                    Hint(x,top,"PPM   Wrzucaj, taśma zawiezie do skrzyni");
                    if(tag>=0) Tag(tag,x+10,top+32,CardWide-20);
                    return;
                }
                case Kind.Board:
                    if(game.HandOffer<0) break;
                    float under=AimCard(x,y,90,Farm.Fame,"MIASTO czeka na te paczki","× "+game.Room(Into.Town));
                    Hint(x,under,"PPM   Wystrzel paczki do miasta");
                    return;
            }
            if(!near) return;
            var action=Describe(aim);
            if(action.label=="") return;
            Card(x,y,CardWide,52,dark);
            Prompt(x+10,y,CardWide-20,51,(action.duration>0?aim.kind==Kind.Prize || aim.kind==Kind.Keepsake?"LPM   ":"E   ":"")+action.label,18,action.duration>0?cream:muted,true);
        }

        void FieldHud(float x,float y)
        {
            int i=aim.index;
            var p=f.plots[i];
            bool fresh=f.harvested<60;      // The first few minutes: say which button works.
            string crop=f.CropSize(i)+" szt."+(p.golden?"   × 2":"");
            int icon=p.soil==Soil.Grass?LandCard:p.soil==Soil.Dug?(int)Icon.Raw:p.soil==Soil.Planted?Farm.Sprinkler:p.soil==Soil.Wet?FeedIcon:(int)Icon.Raw;
            float h=near?86:58;
            if(p.soil==Soil.Wet && p.pests==0)
                AimCard(x,y,h,icon,p.enriched?f.VarietyName(i)+" rosną, nawóz jest":f.VarietyName(i)+" rosną",Mathf.CeilToInt((1-p.growth)*f.GrowthFor(i))+" s",p.growth);
            else
            {
                string title=p.pests>0?"Stonka! Wciągnij ją":p.soil==Soil.Grass?"Przekop":p.soil==Soil.Dug?"Posadź   −"+Farm.SeedPrice+" zł":p.soil==Soil.Planted?"Podlej":"Zbierz";
                AimCard(x,y,h,p.pests>0?(int)Icon.Beetle:icon,(fresh?"Przytrzymaj LPM:   ":"")+title,p.soil==Soil.Ripe || p.pests>0?crop:"");
                if(bedWork[i]>0) Bar(x+62,y+43,CardWide-76,9,bedWork[i]/f.BedSeconds,good);
            }
            if(near) Prompt(x+12,y+56,CardWide-24,24,(f.HasFarmers?f.Automated(i)?"F   Zostaw to pole mi        ":"F   Wpuść rolników        ":"")+
                (OwnsVariety?"R   Odmiana: "+Farm.Cultivar(f.plantingPlan[i/3]):""),14,muted,true);
        }
        bool OwnsVariety => f.land>=3;
        void FieldKeys()
        {
            int row=aim.index/3;
            if(!near) return;
            if(f.HasFarmers && Input.GetKeyDown(KeyCode.F) && game.ToggleField(row))
            {
                sound.Click();
                Save(false);
                Notify("Pole "+(row+1)+(f.Automated(aim.index)?"   •   Rolnicy znów tu pracują":"   •   Pracujesz tu tylko Ty"));
            }
            else if(OwnsVariety && Input.GetKeyDown(KeyCode.R) && game.PlanCrop(row,(f.plantingPlan[row]+1)%Farm.Varieties))
            {
                sound.Click();
                Save(false);
                Notify("Pole "+(row+1)+"   •   Następny wysiew:  "+Farm.Cultivar(f.plantingPlan[row])+"   •   "+(f.CropSize(aim.index))+" szt.");
            }
        }
    }
}
