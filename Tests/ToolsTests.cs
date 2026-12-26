using System;
using System.Linq;
using System.Text.Json;
using Potato;

// Farmers do all the work in the field and the tools only make them better at it.
public static class ToolsTests
{
    static readonly JsonSerializerOptions Options=new() {IncludeFields=true,IgnoreReadOnlyProperties=true};
    static Farm Restore(Farm f) => JsonSerializer.Deserialize<Farm>(JsonSerializer.Serialize(f,Options),Options);

    public static void Run(Rules rules, Action<bool,string> check)
    {
        var f=new Farm {plots=Goods.Bare(),land=24,cash=10000000}.Bucket();
        var g=new Business(f,rules);
        check(!g.Purchase(Farm.Tools) && g.MissingRequirement(Farm.Tools)=="Rolnik" && f.cash==10000000,"Narzędzia bez rolników nie mają sensu, więc sklep ich nie sprzedaje");
        g.Purchase(Farm.Worker); g.Purchase(Farm.Olek);
        float maja=f.WorkerPace, olek=f.StaffPace(1), store=f.StaffPace(1,Post.Store);
        check(g.Purchase(Farm.Tools) && Math.Abs(f.WorkerPace/maja-1.2f)<.001f && Math.Abs(f.StaffPace(1)/olek-1.2f)<.001f && f.StaffPace(1,Post.Store)==store,
            "Każdy poziom narzędzi przyspiesza wszystkich rolników o jedną piątą, ale nie magazyniera");

        // The first tools do one thing at a time.
        f.plots[0].soil=Soil.Ripe;
        g.WorkerAction(0);
        check(f.workerLoad.count==14 && f.plots[0].soil==Soil.Growing && f.plots[1].soil==Soil.Empty && !f.Tractors,"Zwykłe narzędzia: jeden kawałek pola na jedno podejście");
        f.workerLoad=default;
        g.Improve(Farm.Tools); g.Improve(Farm.Tools);
        f.owns[Farm.Sprinkler]=true;
        foreach(var p in f.plots.Take(6)) p.soil=Soil.Ripe;
        int cash=f.cash;
        g.WorkerAction(0);
        check(f.Tractors && f.workerLoad.count==42 && f.plots.Take(3).All(p=>p.soil==Soil.Growing) && f.plots.Skip(3).Take(3).All(p=>p.soil==Soil.Ripe) && f.cash==cash-3*(Business.WorkerPay+Farm.SeedPrice) && f.Valid(),
            "Od trzeciego poziomu mały traktor zbiera i obsadza pół pasa pola naraz");
        g.Improve(Farm.Tools); g.Improve(Farm.Tools); g.Improve(Farm.Tools);
        foreach(var p in f.plots.Take(7)) { p.Clear(); p.soil=Soil.Ripe; }
        f.workerLoad=default;
        g.WorkerAction(g.WorkerTarget());
        check(f.workerLoad.count==84 && f.plots.Take(6).All(p=>p.soil==Soil.Growing) && f.plots[6].soil==Soil.Ripe && f.Valid() && Restore(f).Valid(),
            "Od szóstego poziomu duży traktor bierze cały pas pola");
        f.workerPaused=true;
        foreach(var p in f.plots.Take(24)) { p.Clear(); p.soil=Soil.Growing; }
        foreach(var p in f.plots.Take(6)) p.soil=Soil.Ripe;
        for(int i=0;i<400 && f.staffLoad[1]==0;i++) g.TickStaff(.05f,3);
        check(f.staffLoad[1]==70 && f.plots[3].soil==Soil.Ripe && f.plots[4].soil==Soil.Growing && f.plots[5].soil==Soil.Growing,"Rolnik omija miejsce, przy którym pracuje gracz");
        f.staffLoad[1]=f.staffGrades[1]=0;
        f.cash=1;
        foreach(var p in f.plots.Take(6)) { p.Clear(); p.soil=Soil.Ripe; }
        for(int i=0;i<400 && f.staffLoad[1]==0;i++) g.TickStaff(.05f,-1);
        check(f.staffLoad[1]>0 && f.cash>=0 && f.Valid(),"Bez pieniędzy na sadzeniaki rolnik nadal zbiera i nie robi długu");

        // The drones find what the farmers have missed.
        int Extra(bool drone)
        {
            var farm=new Farm {plots=Goods.Bare(),land=24,cash=5000}.Bucket();
            farm.owns[Farm.Worker]=true; farm.owns[Farm.Drone]=drone;
            var b=new Business(farm,rules);
            for(int i=0;i<9;i++) { farm.plots[0].Clear(); farm.plots[0].soil=Soil.Ripe; b.WorkerAction(0); farm.workerLoad=default; }
            if(!farm.Valid()) throw new Exception("Przeoczone ziemniaki");
            return farm.loose.Count;
        }
        check(Extra(false)==0 && Extra(true)==4,"Z dronem na każde trzydzieści zebranych ziemniaków znajduje się jeden przeoczony");

        // Format 19 had a planter, a feeder and a digger that worked on their own, a rain drone and a landing station.
        var old=new Farm {plots=Goods.Bare(),version=19,workshop=true,steps=6,land=12,cash=40};
        foreach(int id in new[]{9,10,24,25,55,58,Farm.Sprinkler}) old.owns[id]=true;
        old.extra[9]=2; old.extra[24]=1; old.extra[55]=1; old.extra[58]=2; old.disabled[24]=true;
        var next=Restore(old);
        check(next.Upgrade() && next.Upgrade() && next.Valid() && next.cash==40 && next.Rank(Farm.Tools)==6 && next.owns[Farm.Worker] && next.Rank(Farm.Drone)==4 && next.Rank(Farm.Sprinkler)==3 &&
            !next.owns[10] && !next.owns[24] && !next.owns[55] && !next.owns[58] && !next.disabled[24] && Restore(next).Valid(),
            "Zapis 0.8.1 zamienia maszyny polowe na narzędzia, drona deszczowego na zraszacze, a stację na drony");
    }
}
