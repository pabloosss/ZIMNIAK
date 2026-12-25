using Potato;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;

// The core of the play: carrying, big fields picked by hand, things worth chasing and the streak.
static class VacuumTests
{
    static readonly JsonSerializerOptions Options=new() {IncludeFields=true,IgnoreReadOnlyProperties=true};
    static Farm Restore(Farm f) => JsonSerializer.Deserialize<Farm>(JsonSerializer.Serialize(f,Options),Options);
    static Farm Loaded(int count,int grade=90)
    {
        var f=new Farm {plots=Goods.Bare(),workshop=true,steps=6,cash=1000,hand=new Batch(count,grade)};
        f.owns[Farm.Pail]=true; f.extra[Farm.Pail]=3;
        f.Identify(ref f.hand);
        return f;
    }
    static void Wait(Business g,float seconds) { for(float t=0;t<seconds;t+=.05f) g.Tick(.05f); }

    public static void Run(Rules rules,Action<bool,string> check)
    {
        Tank(rules,check);
        Beds(rules,check);
        Zeal(rules,check);
        Harvest(rules,check);
        Hunt(rules,check);
        OldSave(rules,check);
    }

    static void Tank(Rules rules,Action<bool,string> check)
    {
        int top=rules.machines[Farm.Pail].max;
        check(Enumerable.Range(0,top).All(i => Farm.TankAt(i+1)>Farm.TankAt(i)) && Enumerable.Range(0,rules.machines[Farm.Rake].max).All(i => Farm.SpeedAt(i+1)>Farm.SpeedAt(i)),
            "Każdy poziom noszenia i zwinnych rąk coś daje");

        // Potatoes sold one by one bring as much as a whole tank at once.
        var f=Loaded(60,87); var g=new Business(f,rules);
        double exact=f.GoodsPrice(rules,Stage.Raw,87)*60;
        int cash=f.cash, shots=0;
        while(!f.hand.Empty) { g.Shoot(Into.Sale,1); shots++; if(shots>99) break; f.zeal=0; }
        check(shots==60 && Math.Abs(f.cash-cash-exact)<=1 && f.rawSold==60 && f.Valid() && Restore(f).change==f.change,"Sprzedaż po jednym ziemniaku nie gubi groszy");

        f=Loaded(80); g=new Business(f,rules);
        var ids=f.hand.items.Select(t => t.id).ToHashSet();
        int into=g.Shoot(Into.Hopper,25);
        check(into==25 && f.hopper==25 && f.hand.count==55 && g.Shoot(Into.Hopper,500)==Math.Min(55,f.HopperLimit-25) && f.hopper==Math.Min(80,f.HopperLimit) && f.Valid(),"Lej przyjmuje strzały tylko do pełna");
        f=Loaded(80); g=new Business(f,rules);
        check(g.Shoot(Into.Cellar,30)==30 && f.rawStock.count==30 && g.Draw(12)==12 && f.hand.count==62 && f.rawStock.items.Concat(f.hand.items).Select(t => t.id).ToHashSet().SetEquals(ids) && f.Valid(),
            "Skrzynia na plony oddaje te same ziemniaki");
        check(g.Shoot(Into.Goods,10)==10 && f.DepotCount==10 && g.Shoot(Into.Basket,99,0)==0 && g.Shoot(Into.Town,5)==0 && f.hand.count==52 && f.Valid(),"Skrzynia na towary przyjmuje ziemniaki, a kosza i umowy bez zgody nie ma");
        g.Shoot(Into.Cellar,999);
        f.Store((int)Stage.Packed,2,15,15*95);
        f.Store((int)Stage.Washed,0,5,400);
        check(f.hand.Empty && g.DrawGoods(8)==8 && f.hand.stage==Stage.Packed && f.hand.flavor==2 && f.hand.count==8 && g.DrawGoods(99)==7 && g.DrawGoods(99)==0 && f.Valid(),
            "Ze skrzyni najpierw wychodzi najdroższy towar i nic się nie miesza");

        f=Loaded(3); g=new Business(f,rules);
        int first=f.hand.items[f.hand.items.Length-1].id;
        bool all=true;
        for(int i=0;i<3;i++) all&=g.Eject(new Loose {x=0,y=1,z=-5,vx=3});
        check(all && !g.Eject(new Loose {x=0,y=1,z=-5}) && f.hand.Empty && f.loose.Count==3 && f.loose.Any(p => p.item.id==first) && f.Valid(),"Wystrzelone ziemniaki leżą na ziemi");
        f.hand=new Batch(4,95,Stage.Packed);
        check(!g.Eject(new Loose {x=0,y=1,z=-5}) && f.hand.count==4,"Paczek nie rozsypuje się po podwórku");
    }

    static void Beds(Rules rules,Action<bool,string> check)
    {
        var f=new Farm {plots=Goods.Bare(),cash=20}; var g=new Business(f,rules);
        var seen=new List<Soil>();
        for(int i=0;i<12000 && f.plots[0].soil!=Soil.Ripe;i++)
        {
            var soil=f.plots[0].soil;
            if(seen.Count==0 || seen[^1]!=soil) seen.Add(soil);
            g.Tend(0);
            g.Tick(.05f);
        }
        seen.Add(f.plots[0].soil);
        check(seen.SequenceEqual(new[]{Soil.Grass,Soil.Dug,Soil.Planted,Soil.Wet,Soil.Ripe}) && !g.Tend(0) && !g.BedReady(0) && f.fed==1 && f.Valid(),"Jeden przycisk robi na polu wszystko od trawy do dojrzałych ziemniaków");
        f=new Farm {plots=Goods.Bare(),cash=0}; g=new Business(f,rules);
        check(g.Tend(0) && f.plots[0].soil==Soil.Dug && g.BedReady(0) && g.Tend(0) && f.cash==0,"Bez pieniędzy gracz sadzi własne ziemniaki"); f.cash=0; g.Tend(0);
        check(f.plots[0].soil==Soil.Wet && !g.BedReady(0) && !g.Tend(0) && !g.BedReady(99),"Rosnąca grządka czeka, gdy nie ma na nawóz");
        f.owns[Farm.Rake]=true; float before=new Farm {plots=Goods.Bare()}.BedSeconds;
        check(f.BedSeconds<before,"Mocniejszy odkurzacz szybciej uprawia");
    }

    static void Zeal(Rules rules,Action<bool,string> check)
    {
        var f=new Farm {plots=Goods.Bare()}; var g=new Business(f,rules);
        double calm=f.GoodsPrice(rules,Stage.Raw,90);
        g.Cheer(-1); g.Cheer(float.NaN);
        check(f.zeal==0 && f.ZealStep==0 && f.ZealFactor==1,"Bez pracy nie ma serii");
        g.Cheer(5);
        check(f.zeal==1 && f.ZealStep==Farm.ZealSteps && Math.Abs(f.GoodsPrice(rules,Stage.Raw,90)/calm-(1+Farm.ZealBonus*Farm.ZealSteps))<1e-6 && f.Valid(),"Pełna seria podnosi wszystkie ceny o połowę");
        Wait(g,6.5f);
        check(f.zeal==1 && !g.ZealCools,"Seria trzyma kilka sekund bez pracy");
        Wait(g,62);
        check(f.zeal==0 && Restore(f).Valid(),"Seria stygnie do zera w minutę");
        f.zeal=1.2f; bool bad=!f.Valid(); f.zeal=float.NaN;
        check(bad && !f.Valid(),"Uszkodzona seria nie przechodzi walidacji");
    }

    static void Harvest(Rules rules,Action<bool,string> check)
    {
        // A new farm: one big field full of potatoes and two empty hands.
        var f=new Farm(); var g=new Business(f,rules);
        int whole=Enumerable.Range(0,f.Area).Sum(f.CropLeft);
        check(f.Fields==1 && f.Gear==Gear.Hands && f.PailLimit==5 && whole>=200 && f.Valid(),"Na start jest jedno pole z setkami ziemniaków i puste ręce");
        int crop=f.CropSize(0);
        check(g.Gather(0,3)==3 && g.Gather(0,99)==2 && g.Gather(0,1)==0 && f.hand.count==5 && f.CropLeft(0)==crop-5 && f.plots[0].soil==Soil.Ripe && f.Valid() && Restore(f).CropLeft(0)==crop-5,"W ręce mieści się pięć ziemniaków, reszta zostaje na polu");
        int trips=0;
        while(f.plots[0].soil==Soil.Ripe && trips++<99) { g.Shoot(Into.Sale,99); g.Gather(0,99); }
        check(trips<99 && f.plots[0].soil!=Soil.Ripe && f.rawSold+f.hand.count==crop && f.Valid(),"Zebrany kawałek pola jest pusty i nic nie ginie");
        check(g.Gather(-1,5)==0 && g.Gather(f.Area,5)==0 && g.Gather(0,5)==0,"Nie da się zbierać poza polem");
        // A bucket, a wheelbarrow, and the vacuum at the end.
        var order=Enumerable.Range(0,rules.machines[Farm.Pail].max+1).Select(Farm.GearAt).ToArray();
        check(order[0]==Gear.Hands && order[1]==Gear.Bucket && order[2]==Gear.Barrow && order[Farm.VacuumGear]==Gear.Vacuum && order.Zip(order.Skip(1)).All(p => p.Second>=p.First),"Najpierw ręce, potem wiadro, taczka i odkurzacz");
        // Fields do not touch the lane, the fence or each other.
        bool clear=true;
        for(int i=0;i<Farm.Rows;i++)
        {
            float x=FieldLayout.Middle(i), z=FieldLayout.Centre(i);
            clear&=x-FieldLayout.FieldWidth/2>Map.West && x+FieldLayout.FieldWidth/2<Map.East && z-FieldLayout.FieldDepth/2>Map.South;
            for(int n=0;n<Farm.Rows;n++) clear&=FieldLayout.Inside(i,LaneLayout.BasketX(n),LaneLayout.BasketZ(n))<0;
        }
        check(clear,"Wielkie pola mieszczą się na mapie i nie wchodzą na drogę");
    }

    static void Hunt(Rules rules,Action<bool,string> check)
    {
        var f=new Farm {plots=Goods.Bare()}; var g=new Business(f,rules);
        Wait(g,120);
        check(g.chance==Chance.None,"Okazje czekają, aż gracz nauczy się sprzedawać");
        f.rawSold=4;
        Wait(g,Business.FirstChance+1);
        check(g.chance!=Chance.None && g.ChanceLeft>0,"Potem pierwsza okazja przychodzi po niecałej minucie");
        var kinds=new HashSet<Chance>(); int starts=0; bool open=true, apart=true; Chance last=Chance.None, now=g.chance;
        for(int i=0;i<20*3600;i++)
        {
            g.Tick(.05f);
            f.loose.Clear();
            if(g.chance==now) continue;
            now=g.chance;
            if(now==Chance.None) continue;
            starts++; kinds.Add(now); apart&=now!=last; last=now;
            open&=g.ChanceX>Map.West && g.ChanceX<Map.East && g.ChanceZ>Map.South;
        }
        check(kinds.Count==4 && starts>=20 && starts<=80 && open && apart && f.Valid(),"W godzinie jest kilkadziesiąt okazji, każdego rodzaju, nigdy dwa razy ta sama");

        f=new Farm {plots=Goods.Bare(),rawSold=9}; g=new Business(f,rules);
        g.Begin(Chance.Runner);
        int cash=f.cash, prize=g.ChancePrize;
        for(int i=0;i<200 && g.chance==Chance.Runner;i++) { g.Pull(.05f); g.Tick(.05f); }
        check(g.chance==Chance.None && prize>0 && g.ChanceWon==prize && f.cash==cash+prize && f.chances==1 && f.zeal>.3f && f.Valid(),"Uciekinier wciągnięty przez chwilę wypłaca nagrodę");
        g.Begin(Chance.Giant);
        cash=f.cash; prize=g.ChancePrize;
        for(int i=0;i<400 && g.chance==Chance.Giant;i++) { g.Pull(.05f); g.Tick(.05f); }
        check(g.chance==Chance.None && f.cash==cash+prize && f.chances==2 && f.loose.Count>10 && f.Valid(),"Olbrzym wyskakuje razem z ziemniakami");

        f=Loaded(10); f.rawSold=9; g=new Business(f,rules);
        g.Begin(Chance.Mole);
        cash=f.cash; prize=g.ChancePrize;
        check(!g.HitMole() && f.hand.count==10,"Schowanego kreta nie da się trafić");
        int hits=0;
        for(int i=0;i<600 && g.chance==Chance.Mole;i++) { bool up=g.MoleUp; if(up) hits++; g.HitMole(); g.Tick(.05f); }
        check(hits==Business.MoleHits && f.hand.count==10-hits && f.cash==cash+prize && f.Valid(),"Trzy trafienia przeganiają kreta");

        f=Loaded(20); f.rawSold=9; f.Store((int)Stage.Packed,0,40,40*90); g=new Business(f,rules);
        double each=f.GoodsPrice(rules,Stage.Raw,90);
        int stock=g.StockQuote(out int count);
        g.Begin(Chance.Rush);
        cash=f.cash;
        check(g.StockQuote(out _)==stock*3 && count==40 && g.SellStock()==stock*3 && f.cash==cash+stock*3 && f.DepotCount==0 && g.SellStock()==0,"W szale zakupów cała skrzynia idzie za potrójną cenę");
        f.zeal=0; cash=f.cash; g.Shoot(Into.Sale,20);
        check(Math.Abs(f.cash-cash-each*60)<=1.01 && f.Valid(),"Strzały do skupu też płacą trzy razy więcej");
        Wait(g,40);
        check(g.chance==Chance.None && g.StockQuote(out _)==0,"Szał zakupów mija sam");
    }

    static void OldSave(Rules rules,Action<bool,string> check)
    {
        // The new fields are simply missing in a file from 0.10.0.
        var f=new Farm {plots=Goods.Bare(),version=22,cash=77,land=6,mission=9};
        string text=JsonSerializer.Serialize(f,Options);
        foreach(string field in new[]{"zeal","chances","change"}) text=System.Text.RegularExpressions.Regex.Replace(text,",\""+field+"\":[^,}]+","");
        var old=JsonSerializer.Deserialize<Farm>(text,Options);
        check(!text.Contains("zeal") && old.Upgrade() && old.Valid() && old.cash>=77 && old.Fields==1 && old.zeal==0 && old.chances==0 && old.change==0,"Zapis 0.10.0 wczytuje się i dostaje wielkie pole");
        old.carrying=false; old.bucketX=1; old.bucketZ=-3;
        check(old.Valid(),"Wiadro odstawione w starej wersji nie psuje zapisu");
    }
}
