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
    static Farm Ready(int land) => new Farm {workshop=true,steps=6,land=land,cash=100000};

    public static void Run(Rules rules,Action<bool,string> check)
    {
        Land(rules,check);
        Golden(rules,check);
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
        check(f.land==54 && f.Fields==18 && rising && all<Farm.MaxCash/10 && !g.BuyLand() && f.Valid(),"54 grządki w 18 polach, każda droższa od poprzedniej, i ani jednej więcej");
        int east=Enumerable.Range(0,Farm.Rows).Count(FieldLayout.East);
        check(east==8 && Enumerable.Range(0,Farm.Rows).All(i=>FieldLayout.Z(i*3)>Map.South+3 && LaneLayout.BasketZ(i)>Map.South+2) &&
            Enumerable.Range(0,Farm.Rows).Select(i=>(FieldLayout.East(i),FieldLayout.Z(i*3))).Distinct().Count()==Farm.Rows,"Każde pole i kosz mają własne miejsce wewnątrz płotu");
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
                g.Field(0); g.Field(0);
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
        game.Field(1);
        check(twice==2*plain && farm.loose.Count==twice && farm.harvested==twice && !farm.plots[1].golden && Restore(farm).Valid(),"Grządka z podwójnym plonem daje dwa razy więcej, a potem znowu jest zwykła");
        farm.levels[Farm.Compost]=10;
        farm.plots[0]=new Plot {soil=Soil.Ripe,growth=1,golden=true,enriched=true,variety=2};
        farm.loose.Clear(); farm.harvested=0;
        game.Field(0);
        bool apart=true;
        for(int i=0;i<farm.loose.Count;i++) for(int j=0;j<i;j++)
        {
            var a=farm.loose[i]; var b=farm.loose[j];
            apart&=Math.Abs(a.x-b.x)+Math.Abs(a.y-b.y)+Math.Abs(a.z-b.z)>.02f;
        }
        check(farm.loose.Count==34 && apart && farm.loose.All(p=>Math.Abs(p.x-FieldLayout.X(0))<1 && Math.Abs(p.z-FieldLayout.Z(0))<.75f) && farm.Valid(),"34 ziemniaki z najlepszej grządki mają każdy własne miejsce");
        // Every farmer can take a golden crop home, whatever is already in the barrow.
        bool room=true;
        for(int v=0;v<3;v++)
        {
            farm.plantingPlan[0]=v;
            room&=2*farm.YieldFor(0,true)<=farm.BarrowSize(0);
        }
        check(room && farm.BarrowSize(0)<=Farm.BarrowLimit,"Podwójny plon mieści się w taczce");
    }

    static void Bees(Rules rules,Action<bool,string> check)
    {
        var f=Ready(9);
        Give(f,Farm.Hives,1);
        for(int i=0;i<9;i++) f.plots[i]=new Plot {soil=Soil.Wet,growth=i<3?.5f:i<6?.05f:.3f,variety=2};
        var g=new Business(f,rules);
        f.beeTimer=Farm.BeeSeconds-.05f;
        g.Tick(.1f);
        check(g.BeeFlights==1 && g.beeField==1 && f.plots.Skip(3).Take(3).All(p=>p.soil==Soil.Ripe) &&
            !f.plots.Take(3).Any(p=>p.soil==Soil.Ripe) && f.beeTimer<1 && Restore(f).Valid(),"Pszczoły lecą na pole, które ma najdłużej rosnąć, i całe od razu dojrzewa");
        for(int i=0;i<9;i++) f.plots[i].Clear();
        for(int i=0;i<400;i++) g.Tick(.1f);
        check(g.BeeFlights==1 && f.beeTimer==Farm.BeeSeconds && f.Valid(),"Bez rosnących ziemniaków pszczoły czekają w ulu");
        f.plots[0]=new Plot {soil=Soil.Wet};
        g.Tick(.1f);
        check(g.BeeFlights==2 && f.plots[0].soil==Soil.Ripe && f.BeeInterval(15)<6 && f.BeeInterval(1)==20,"Wylatują, gdy tylko coś urośnie, a z poziomem coraz częściej");
        f.disabled[Farm.Hives]=true;
        f.plots[1]=new Plot {soil=Soil.Wet};
        f.beeTimer=Farm.BeeSeconds;
        g.Tick(.1f);
        check(g.BeeFlights==2 && f.plots[1].soil==Soil.Wet,"Zamknięte ule nie robią nic");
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
        f.plots[0]=new Plot {soil=Soil.Wet};
        g.Tick(1);
        float fast=f.plots[0].growth;
        for(int i=0;i<16;i++) g.Tick(1);
        check(!f.Ringing && f.bellRest>0 && !g.Ring() && Restore(f).Valid(),"Po piętnastu sekundach dzwon cichnie i odpoczywa");
        f.plots[0]=new Plot {soil=Soil.Wet};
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
            for(int i=0;i<steps;i++) Give(f,i,18);
            Give(f,Farm.Depot,4);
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
        check(before==1000 && one==1100 && ten==1250 && a.Valid() && b.Valid(),"Tysiąc ziemniaków daje 1100 paczek na pierwszym poziomie, a skrzynia nigdy się nie przepełnia");
        Give(b,Farm.Depot,12);
        check(Packed(3,5,out _)==1250 && peeled==1000 && new Farm {steps=2}.SliceBonus(Stage.Peeled)==0,"Zysk dotyczy wszystkiego, co przeszło przez krajalnicę");
        check(new Business(new Farm {workshop=true,steps=2,cash=9999},rules).MissingRequirement(Farm.Slices)=="Krajalnica","Cieńsze plasterki dopiero z krajalnicą");
    }

    // A farm from 0.9.1 that had bought everything there was.
    static void OldSave(Rules rules,Action<bool,string> check)
    {
        var old=new Farm {version=20,workshop=true,steps=6,land=30,cash=500};
        Array.Resize(ref old.owns,75); Array.Resize(ref old.disabled,75); Array.Resize(ref old.extra,75);
        Array.Resize(ref old.plots,30); Array.Resize(ref old.plantingPlan,10); Array.Resize(ref old.manualField,10);
        Array.Resize(ref old.baskets,10); Array.Resize(ref old.basketGrades,10);
        Give(old,Farm.Lane,8); Give(old,Farm.Worker,10); Give(old,0,18);
        for(int i=0;i<30;i++) old.plots[i]=new Plot {soil=Soil.Wet,growth=.01f*i,variety=i/3%3};
        for(int i=0;i<10;i++) { old.plantingPlan[i]=i%3; old.manualField[i]=i==9; old.baskets[i]=i; old.basketGrades[i]=90*i; }
        old.parcels.Add(new Parcel {field=9,count=5,grades=450,left=12});
        var f=Restore(old);
        check(f.Upgrade() && f.Upgrade() && f.Valid() && f.version==Farm.SaveVersion && f.land==30 && f.plots.Length==54 && f.baskets.Length==18 && f.plots[29].growth==.29f &&
            f.plantingPlan[8]==2 && f.manualField[9] && f.baskets[9]==9 && f.parcels.Count==1 && f.Rank(Farm.Lane)==8 && f.Rank(0)==18,"Zapis z 0.9.1 z całą starą farmą otwiera się bez strat");
        var g=new Business(f,rules);
        f.cash=Farm.MaxCash;
        check(g.BuyLand() && f.Fields==11 && g.Improve(Farm.Lane) && f.Linked==11 && g.Improve(0) && f.Valid(),"Po starej farmie można od razu kupić grządkę za płotem i podłączyć ją do taśmy");
    }
}
