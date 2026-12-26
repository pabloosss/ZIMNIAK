using Potato;
using System;
using System.Linq;
using System.Text.Json;

// The larger farm of 0.10.0 and what came with it: golden beds, bees, the bell and thinner slices.
static class BoostTests
{
    static readonly JsonSerializerOptions Options=new() {IncludeFields=true,IgnoreReadOnlyProperties=true};
    static Farm Restore(Farm f) => JsonSerializer.Deserialize<Farm>(JsonSerializer.Serialize(f,Options),Options);
    static void Give(Farm f,int id,int rank) { f.owns[id]=true; f.extra[id]=rank-1; }
    static Farm Ready(int land) => new Farm {plots=Goods.Bare(),workshop=true,steps=6,land=(land+5)/6*Farm.Patches,cash=100000}.Bucket();

    public static void Run(Rules rules,Action<bool,string> check)
    {
        Land(rules,check);
        Golden(rules,check);
        Soils(rules,check);
        Bees(rules,check);
        Bell(rules,check);
        Slices(rules,check);
        OldSave(rules,check);
    }

    static void Land(Rules rules,Action<bool,string> check)
    {
        var f=Ready(1);
        var g=new Business(f,rules);
        long all=0, last=0;
        bool rising=true;
        while(f.land<Farm.MaxBeds)
        {
            rising&=g.LandCost>last;
            all+=last=g.LandCost;
            f.cash=g.LandCost;
            if(!g.BuyLand()) break;
        }
        check(f.land==Farm.MaxBeds && f.Fields==Farm.Rows && rising && all<Farm.MaxCash/10 && !g.BuyLand() && f.Valid(),"Dwadzieścia wielkich pól, każde droższe od poprzedniego, i ani jednego więcej");
        int east=Enumerable.Range(0,Farm.Rows).Count(FieldLayout.East);
        check(east==Farm.Rows/2 && Enumerable.Range(0,Farm.Rows).All(i=>FieldLayout.Centre(i)>Map.South+3 && LaneLayout.BasketZ(i)>Map.South+2) &&
            Enumerable.Range(0,Farm.Rows).Select(i=>(FieldLayout.Middle(i),FieldLayout.Centre(i))).Distinct().Count()==Farm.Rows,"Każde pole i kosz mają własne miejsce wewnątrz płotu");
    }

    // Behind the fence every patch gives twice as much, and every field raises all prices.
    static void Soils(Rules rules,Action<bool,string> check)
    {
        var f=Ready(36);
        var g=new Business(f,rules);
        double price=f.PackPrice(rules,90);
        f.cash=Farm.MaxCash;
        check(g.BuyLand() && Enumerable.Range(144,24).All(i=>f.plots[i].golden && f.CropSize(i)==2*f.YieldOf(6)) && f.Valid(),"Siódme pole leży na złotej ziemi i daje dwa razy więcej");
        check(Math.Abs(f.PackPrice(rules,90)/price-(1+6*Farm.FieldBonus)/(1+5*Farm.FieldBonus))<1e-9,"Każde pole podnosi wszystkie ceny");
        f.plots[144]=new Plot();
        g.Sow(144,true);
        check(f.plots[144].golden && f.plots[144].soil==Soil.Growing,"Złota ziemia zostaje złota po posadzeniu od nowa");
        var old=Restore(f);
        old.version=23; old.land=42; old.owns[61]=true; old.extra[61]=3; old.levels[Farm.Tuning]=15;
        for(int i=0;i<6;i++) Give(old,i,24);
        foreach(var p in old.plots) p.golden=false;
        check(old.Upgrade() && old.Valid() && !old.owns[61] && old.RowSize*old.MachineRate(0)>=6*5*2.5f && old.plots[145].golden && !old.plots[1].golden,"Zapis 0.13.0: silniki i szersza taśma łączą się w linię, która nie jest wolniejsza");
    }
    static void Golden(Rules rules,Action<bool,string> check)
    {
        int Planted(int rank,out Farm f)
        {
            f=Ready(1);
            if(rank>0) Give(f,Farm.Golden,rank);
            var g=new Business(f,rules);
            int golden=0;
            for(int i=0;i<4000;i++)
            {
                f.cash=1000;
                f.plots[0].Clear();
                g.Sow(0);
                if(f.plots[0].golden) golden++;
            }
            return golden;
        }
        int none=Planted(0,out _), some=Planted(1,out _), half=Planted(10,out var last);
        check(none==0 && some>120 && some<290 && half>1800 && half<2200,"Grządka z podwójnym plonem trafia się tak często, jak mówi sklep: 5% na poziom");

        var farm=Ready(2);
        var game=new Business(farm,rules);
        for(int i=0;i<2;i++) farm.plots[i]=new Plot {soil=Soil.Ripe,growth=1,golden=i==1};
        int plain=farm.CropSize(0), twice=farm.CropSize(1);
        game.Dig(1);
        check(twice==2*plain && farm.loose.Count==twice && farm.harvested==twice && !farm.plots[1].golden && Restore(farm).Valid(),"Grządka z podwójnym plonem daje dwa razy więcej, a potem znowu jest zwykła");
        farm.levels[Farm.Compost]=10; farm.fieldLevels[0]=Farm.FieldLevels;
        farm.plots[0]=new Plot {soil=Soil.Ripe,growth=1,golden=true};
        farm.loose.Clear(); farm.harvested=0;
        check(farm.CropSize(0)==378 && game.Dig(0) && farm.harvested==378 && farm.Valid(),"Najlepszy kawałek pola daje prawie czterysta ziemniaków");
        // Every farmer can take a golden crop home, whatever is already in the barrow.
        check(2*farm.BestYield<=farm.BarrowSize && farm.BarrowSize<=Farm.BarrowLimit,"Podwójny plon mieści się w taczce");
    }

    static void Bees(Rules rules,Action<bool,string> check)
    {
        var f=Ready(18);
        Give(f,Farm.Hives,1);
        for(int i=0;i<72;i++) f.plots[i]=new Plot {soil=Soil.Growing,growth=i<24?.5f:i<48?.05f:.3f};
        var g=new Business(f,rules);
        f.beeTimer=Farm.BeeSeconds-.05f;
        g.Tick(.1f);
        check(g.BeeFlights==1 && g.beeField==1 && f.plots.Skip(24).Take(24).All(p=>p.soil==Soil.Ripe) &&
            !f.plots.Take(24).Any(p=>p.soil==Soil.Ripe) && f.beeTimer<1 && Restore(f).Valid(),"Pszczoły lecą na pole, które ma najdłużej rosnąć, i całe od razu dojrzewa");
        for(int i=0;i<72;i++) f.plots[i].Clear();
        for(int i=0;i<4000;i++) g.Tick(.1f);
        check(g.BeeFlights==1 && f.beeTimer==Farm.BeeSeconds && f.Valid(),"Bez rosnących ziemniaków pszczoły czekają w ulu");
        for(int i=0;i<4;i++) f.plots[i]=new Plot {soil=Soil.Growing};
        g.Tick(.1f);
        check(g.BeeFlights==2 && f.plots[0].soil==Soil.Ripe && f.BeeInterval(15)<60 && f.BeeInterval(1)==Farm.BeeSeconds,"Wylatują, gdy tylko kilka grządek coś rośnie, a z poziomem coraz częściej");
        f.disabled[Farm.Hives]=true;
        f.plots[1]=new Plot {soil=Soil.Growing};
        f.beeTimer=Farm.BeeSeconds;
        g.Tick(.1f);
        check(g.BeeFlights==2 && f.plots[1].soil==Soil.Growing,"Zamknięte ule nie robią nic");
    }

    static void Bell(Rules rules,Action<bool,string> check)
    {
        var f=Ready(3);
        var g=new Business(f,rules);
        check(!g.Ring() && g.MissingRequirement(Farm.Bell)=="Rolnik","Dzwon potrzebuje rolnika, który go usłyszy");
        Give(f,Farm.Worker,1);
        Give(f,Farm.Olek,1);
        check(g.Purchase(Farm.Bell) && !f.Ringing,"Zakup dzwonu");
        float walk=f.WorkerPace, pace=f.StaffPace(1), belt=f.StaffPace(1,Post.Belt);
        check(g.Ring() && !g.Ring() && f.WorkerPace==2*walk && f.StaffPace(1)==2*pace && f.StaffPace(1,Post.Belt)==belt,"Dzwon podwaja tempo rolników, ale nie taśmy");
        f.workerPaused=true; f.disabled[Farm.Olek]=true;
        f.plots[0]=new Plot {soil=Soil.Growing};
        g.Tick(1);
        float fast=f.plots[0].growth;
        for(int i=0;i<16;i++) g.Tick(1);
        check(!f.Ringing && f.bellRest>0 && !g.Ring() && Restore(f).Valid(),"Po piętnastu sekundach dzwon cichnie i odpoczywa");
        f.plots[0]=new Plot {soil=Soil.Growing};
        g.Tick(1);
        check(Math.Abs(fast-2*f.plots[0].growth)<.0001f,"Podczas dzwonienia ziemniaki rosną dwa razy szybciej");
        for(int i=0;i<60;i++) g.Tick(1);
        check(g.CanRing && Farm.BellSeconds(8)==50,"Po minucie można zadzwonić znowu, a z poziomem dzwoni dłużej");
    }

    static void Slices(Rules rules,Action<bool,string> check)
    {
        int Packed(int steps,int rank,out Farm f)
        {
            f=Ready(1);
            f.steps=steps;
            for(int i=0;i<steps;i++) Give(f,i,1);
            f.levels[Farm.Tuning]=8;
            Give(f,Farm.Depot,2);
            if(rank>0) Give(f,Farm.Slices,rank);
            var g=new Business(f,rules);
            for(int n=0;n<25;n++)
            {
                if(f.HopperFree>=40) { f.hopper+=40; f.hopperGrades+=40*90; }
                for(int i=0;i<400 && (f.hopper>0 || f.line.Count>0);i++) g.Tick(.1f);
            }
            return f.DepotCount;
        }
        int before=Packed(6,0,out _), one=Packed(6,1,out var a), ten=Packed(6,10,out var b), peeled=Packed(2,0,out _);
        check(before==1000 && one==1100 && ten==1500 && a.Valid() && b.Valid(),"Tysiąc ziemniaków daje 1100 paczek na pierwszym poziomie, a skrzynia nigdy się nie przepełnia");
        Give(b,Farm.Depot,12);
        check(Packed(3,5,out _)==1500 && peeled==1000 && new Farm {plots=Goods.Bare(),steps=2}.Bucket().SliceBonus(Stage.Peeled)==0,"Zysk dotyczy wszystkiego, co przeszło przez krajalnicę");
        check(new Business(new Farm {plots=Goods.Bare(),workshop=true,steps=2,cash=9999}.Bucket(),rules).MissingRequirement(Farm.Slices)=="Krajalnica","Cieńsze plasterki dopiero z krajalnicą");
    }

    // A farm from 0.9.1 that had bought everything there was.
    static void OldSave(Rules rules,Action<bool,string> check)
    {
        var old=new Farm {plots=Goods.Bare(),version=20,workshop=true,steps=6,land=30,cash=500};
        Array.Resize(ref old.owns,75); Array.Resize(ref old.disabled,75); Array.Resize(ref old.extra,75);
        Array.Resize(ref old.plots,30);
        Array.Resize(ref old.baskets,10); Array.Resize(ref old.basketGrades,10);
        Give(old,Farm.Lane,8); Give(old,Farm.Worker,10); Give(old,0,18);
        for(int i=0;i<30;i++) old.plots[i]=new Plot {soil=Soil.Growing,growth=.01f*i};
        for(int i=0;i<10;i++) { old.baskets[i]=i; old.basketGrades[i]=90*i; }
        old.parcels.Add(new Parcel {field=9,count=5,grades=450,left=12});
        var f=Restore(old);
        check(f.Upgrade() && f.Upgrade() && f.Valid() && f.version==Farm.SaveVersion && f.Fields==5 && f.plots.Length==Farm.MaxBeds && f.baskets.Length==Farm.Rows && f.plots[29].soil==Soil.Ripe &&
            f.cash==500+45+5 && f.parcels.Count==0 && f.Rank(Farm.Lane)==8 && f.RowSize*f.MachineRate(0)>=2*3.8f,"Zapis z 0.9.1 z całą starą farmą otwiera się bez strat");
        var g=new Business(f,rules);
        f.cash=Farm.MaxCash;
        check(g.BuyLand() && f.Fields==6 && f.Linked==9 && g.Raise(Farm.Tuning) && f.Valid() && f.plots.Skip(144).All(p=>p.golden==false),"Po starej farmie można od razu kupić następne wielkie pole, a taśma już tam sięga");
    }
}
