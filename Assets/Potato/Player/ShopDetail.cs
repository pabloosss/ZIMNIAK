using UnityEngine;
using static Potato.Models;

namespace Potato
{
    // The panel on the right of the shop: what the chosen tile does, what the next level changes,
    // the price, and the switch of a thing that works on its own.
    public sealed partial class Ranch
    {
        static readonly string[] goodsNames={"Wszystko","Towar","Ziemniaki"};

        void Detail(int key,float x,float y)
        {
            if(key<0) return;
            const float w=290, inner=258;
            int rank=RankOf(key), max=MaxOf(key), page=PageFor(key);
            bool full=rank>=max, station=IsStation(key), flavor=IsFlavor(key);
            string need=NeedOf(key);
            float left=x+16;
            Paint.Box(left,y+14,inner,124,Color.Lerp(tabTints[page],cream,.3f),12);
            Symbol(key,x+w/2-58,y+18,116);
            Text(left,y+142,inner,32,TitleOf(key),22,bark,true,TextAnchor.MiddleCenter);
            Paragraph(left,y+173,inner,44,AboutOf(key),15,soft,TextAnchor.UpperCenter);

            // Now and after, in the biggest letters of the panel.
            float box=y+218;
            Paint.Box(left,box,inner,92,Hex("F4E2B8"),11);
            string now=station?Money(f.MadePrice(rules,95)):Effect(key,rank), then=station?key==f.steps?Money(f.MadePrice(rules,95)+game.StationGain):"":flavor || full?"":Effect(key,rank+1);
            if(flavor) now=Effect(key,1);
            if(then=="")
                Text(left+8,box+22,inner-16,36,now,25,green,true,TextAnchor.MiddleCenter);
            else
            {
                Text(left+8,box+5,108,18,"TERAZ",12,soft,true,TextAnchor.MiddleCenter);
                Text(left+142,box+5,108,18,"PO ZAKUPIE",12,green,true,TextAnchor.MiddleCenter);
                Text(left+6,box+24,108,34,now,21,soft,true,TextAnchor.MiddleCenter);
                Symbol(Icon.Next,left+inner/2-15,box+26,30);
                Text(left+144,box+24,108,34,then,23,green,true,TextAnchor.MiddleCenter);
            }
            Text(left+8,box+64,inner-16,22,Measure(key),13.5f,soft,true,TextAnchor.MiddleCenter);

            float at=y+318;
            if(max>1 && !station)
            {
                Text(left,at,120,22,key==LandCard?"Grządki":"Poziom",14,soft,true);
                Text(left+120,at,inner-120,22,rank+" z "+max,14,bark,true,TextAnchor.MiddleRight);
                Bar(left,at+22,inner,13,(float)rank/max,full?leaf:tabTints[page]);
                string gift=Milestone(key,out int level);
                if(gift!="")
                {
                    Symbol(Icon.Star,left-2,at+40,24);
                    Text(left+25,at+40,inner-25,24,(level==1?"":"Poziom "+level+": ")+gift,13.5f,bark,true);
                }
            }
            else if(flavor) Text(left,at,inner,40,f.Trend==key-FirstFlavor && key>FirstFlavor?"Dzisiaj ten smak jest o 50% droższy":"",15,brick,true,TextAnchor.MiddleCenter);

            float buy=y+388;
            if(flavor && f.flavor==key-FirstFlavor) Tag2(left,buy,inner,"Produkujesz ten smak",Hex("F6DC93"),bark);
            else if(flavor && f.recipes[key-FirstFlavor])
            {
                if(Button(left,buy,inner,58,"Produkuj ten smak",true,true) && game.ChooseFlavor(key-FirstFlavor)) { sound.Store(); Save(false); }
            }
            else if(full) Tag2(left,buy,inner,max==1?"Kupione":"Najwyższy poziom",Hex("CFE3AF"),green);
            else if(need!="")
            {
                if(Button(left,buy,inner,58,"Najpierw: "+need,true,button,(int)Icon.Lock)) Jump(need);
            }
            else if(CanBuy(key))
            {
                string verb=station?"Postaw za ":rank==0 || key==LandCard || flavor?"Kup za ":"Ulepsz za ";
                if(Button(left,buy,inner,58,verb+Zl(CostOf(key)),true,leaf,(int)Icon.Coin))
                {
                    if(station) { if(BuyStation()) UpdateEquipment(0); }
                    else if(BuyCard(key)) Purchased(key);
                    return;
                }
            }
            else Savings(left,buy,inner,56,CostOf(key));
            Extras(key,left,y+458,inner);
        }
        static void Tag2(float x,float y,float w,string label,Color color,Color text)
        {
            Paint.Box(x,y,w,54,color,11);
            Text(x+8,y,w-16,53,label,18,text,true,TextAnchor.MiddleCenter);
        }
        // Takes the player to the thing that has to be bought first.
        void Jump(string need)
        {
            sound.Click();
            if(need=="Rolnik") { ShowPage(StaffPage); return; }
            for(int page=0;page<catalog.Length;page++)
                foreach(int key in catalog[page])
                    if(TitleOf(key)==need || key<Farm.Machines && rules.recipes[key].station==need)
                    {
                        if(shopPage!=page) ShowPage(page);
                        chosen[page]=key;
                        return;
                    }
            ShowPage(need.StartsWith("Pole ")?FieldPage:MachinePage);
        }
        void Extras(int key,float x,float y,float w)
        {
            if(key==LandCard)
            {
                if(Button(x,y,w,44,sowing?"Wróć do ulepszeń":"Co sadzić na polach",true,button,sowing?-1:(int)Icon.Level+Farm.Compost)) { sowing=!sowing; sound.Click(); }
                return;
            }
            if(key<0 || key>=FirstLevel || !f.owns[key]) return;
            if(key==Farm.Driver)
            {
                for(int i=0;i<goodsNames.Length;i++)
                    if(Button(x+i*(w+4)/3,y+8,(w-8)/3,36,goodsNames[i],true,f.truckGoods==i?yellow:button) && game.ChooseGoods(i))
                    { sound.Click(); Save(false); }
                Text(x,y-14,w,20,"Co wozi do miasta",13,soft,true,TextAnchor.MiddleCenter);
                return;
            }
            if(System.Array.IndexOf(switched,key)<0) return;
            bool on=key==Farm.Courier?f.autoCourier:key==Farm.Intake?f.autoIntake:f.Active(key);
            Paint.Box(x,y,w,46,Hex("F4E2B8"),10);
            Text(x+12,y,w-86,45,on?DeviceLabel(key):"Pauza",14.5f,on?green:soft,true);
            if(Toggle(x+w-68,y+8,on) && game.ToggleDevice(key)) { sound.Click(); Save(false); }
        }
        // Things that can be paused.
        static readonly int[] switched={Farm.Lane,Farm.Intake,Farm.Courier,Farm.Surplus,Farm.Kiosk,Farm.Starch,Farm.Drone,Farm.Guard,Farm.Cargo,Farm.Hives};

        // What grows on every field, and whether the farmers may work there.
        void SowingPlan(float x,float y)
        {
            PageTitle(x,y,FieldPage,"Co sadzić na polach","Od następnego sadzenia");
            if(f.Fields>1)
            {
                Text(x+LeftWidth-374,y,86,34,"Wszędzie",15,bark,true,TextAnchor.MiddleRight);
                for(int j=0;j<Farm.Varieties;j++)
                {
                    if(!Button(x+LeftWidth-280+j*94,y+1,90,34,Farm.Cultivar(j),true,button)) continue;
                    for(int r=0;r<f.Fields;r++) game.PlanCrop(r,j);
                    sound.Click();
                    Save(false);
                }
            }
            // More than twelve fields need smaller cards.
            int across=f.Fields>12?4:3;
            bool small=across==4;
            float w=(LeftWidth-(across-1)*Gap)/across, h=small?88:110;
            for(int r=0;r<f.Fields;r++)
            {
                float left=x+r%across*(w+Gap), top=y+46+r/across*(h+(small?6:Gap-1));
                Sheet(left,top,w,h,sheet,line);
                Text(left+12,top+5,90,30,"Pole "+(r+1),18,bark,true);
                int v=f.plantingPlan[r];
                if(!small) Text(left+98,top+5,w-172,30,f.manualField[r]?"tylko Ty":"rolnicy",14,f.manualField[r]?soft:green,true,TextAnchor.MiddleRight);
                if(Toggle(left+w-68,top+6,!f.manualField[r]) && game.ToggleField(r)) { sound.Click(); Save(false); }
                float each=(w-24)/Farm.Varieties;
                for(int j=0;j<Farm.Varieties;j++)
                    if(Button(left+12+each*j,top+(small?37:40),each-4,small?28:34,Farm.Cultivar(j),true,v==j?yellow:button) && game.PlanCrop(r,j))
                    { sound.Click(); Save(false); }
                int yield=Farm.BaseYield(v)+f.levels[Farm.Compost];
                Text(left+12,top+(small?65:78),w-24,small?20:24,(small?yield+1+" szt., ":yield+" szt., "+(yield+1)+" z nawozem, ")+
                    (Farm.BaseGrowth(v)/f.GrowthRate).ToString("0.#",digits)+" s",small?12.5f:14,soft,true);
            }
        }
    }
}
