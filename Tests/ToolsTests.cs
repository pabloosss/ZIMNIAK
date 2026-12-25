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
        // Stop pouring halfway and restore the save. Every ID must survive exactly once.
        var bucket=new Farm {plots=Goods.Bare(),land=6}.Bucket();
        var pouring=new Business(bucket,rules);
        bucket.hand=new Batch(20,95);
        bucket.Identify(ref bucket.hand);
        var ids=bucket.hand.items.Select(t=>t.id).OrderBy(id=>id).ToArray();
        for(int i=0;i<9;i++) check(pouring.Eject(new Loose {y=1,vy=-.7f}),"Wysypanie jednej bulwy");
        var loaded=Restore(bucket);
        var after=loaded.hand.items.Concat(loaded.loose.Select(p=>p.item)).ToArray();
        check(loaded.hand.count==11 && loaded.loose.Count==9 && after.All(t=>t.grade==95)
            && ids.SequenceEqual(after.Select(t=>t.id).OrderBy(id=>id)),"Zapis podczas wysypywania zachowuje bulwy i jakość");
        var f=new Farm {plots=Goods.Bare(),land=6,cash=10000000}.Bucket();
        var g=new Business(f,rules);
        check(!g.Purchase(Farm.Tools) && g.MissingRequirement(Farm.Tools)=="Rolnik" && f.cash==10000000,"Narzędzia bez rolników nie mają sensu, więc sklep ich nie sprzedaje");
        g.Purchase(Farm.Worker); g.Purchase(Farm.Olek);
        float maja=f.WorkerPace, olek=f.StaffPace(1), store=f.StaffPace(1,Post.Store);
        check(g.Purchase(Farm.Tools) && Math.Abs(f.WorkerPace/maja-1.2f)<.001f && Math.Abs(f.StaffPace(1)/olek-1.2f)<.001f && f.StaffPace(1,Post.Store)==store,
            "Każdy poziom narzędzi przyspiesza wszystkich rolników o jedną piątą, ale nie magazyniera");

        // The first tools do one thing at a time.
        f.plots[0].soil=Soil.Ripe;
        g.WorkerAction(0);
        check(f.workerLoad.count==40 && f.plots[0].soil==Soil.Grass,"Zwykłe narzędzia: jedna czynność na jedno podejście");
        f.workerLoad=default;
        g.Improve(Farm.Tools); g.Improve(Farm.Tools);
        f.owns[Farm.Sprinkler]=true;
        f.plots[0].soil=f.plots[1].soil=Soil.Ripe;
        int cash=f.cash;
        g.WorkerAction(0);
        check(f.workerLoad.count==40 && f.plots[0].soil==Soil.Wet && f.plots[0].enriched && f.plots[1].soil==Soil.Ripe && f.cash==cash-Business.WorkerPay-Farm.SeedPrice-Farm.FeedPrice && f.Valid(),
            "Od trzeciego poziomu jedno podejście to zbiór, sadzenie i nawóz");
        g.Improve(Farm.Tools); g.Improve(Farm.Tools); g.Improve(Farm.Tools);
        foreach(var p in f.plots.Take(6)) { p.Clear(); p.soil=Soil.Ripe; }
        f.workerLoad=default;
        g.WorkerAction(g.WorkerTarget());
        check(f.workerLoad.count==120 && f.plots.Take(3).All(p=>p.enriched && p.soil==Soil.Wet) && f.plots.Skip(3).Take(3).All(p=>p.soil==Soil.Ripe) && f.Valid() && Restore(f).Valid(),
            "Od szóstego poziomu rolnik obrabia naraz tyle pola, ile mieści taczka");
        f.workerPaused=true;
        for(int i=0;i<400 && f.staffLoad[1]==0;i++) g.TickStaff(.05f,3);
        check(f.staffLoad[1]==80 && f.plots[3].soil==Soil.Ripe && f.plots[4].soil==Soil.Wet && f.plots[5].soil==Soil.Wet,"Rolnik omija miejsce, przy którym pracuje gracz");
        f.staffLoad[1]=f.staffGrades[1]=0;
        f.cash=1;
        foreach(var p in f.plots.Take(6)) { p.Clear(); p.soil=Soil.Ripe; }
        for(int i=0;i<400 && f.staffLoad[1]==0;i++) g.TickStaff(.05f,-1);
        check(f.staffLoad[1]>0 && f.cash>=0 && f.Valid(),"Bez pieniędzy na sadzeniaki rolnik nadal zbiera i nie robi długu");

        // The drones find what the farmers have missed.
        int Extra(bool drone)
        {
            var farm=new Farm {plots=Goods.Bare(),land=6,cash=5000}.Bucket();
            farm.owns[Farm.Worker]=true; farm.owns[Farm.Drone]=drone;
            var b=new Business(farm,rules);
            for(int i=0;i<9;i++) { farm.plots[0].Clear(); farm.plots[0].soil=Soil.Ripe; b.WorkerAction(0); farm.workerLoad=default; }
            if(!farm.Valid()) throw new Exception("Przeoczone ziemniaki");
            return farm.loose.Count;
        }
        check(Extra(false)==0 && Extra(true)==12,"Z dronem na każde trzydzieści zebranych ziemniaków znajduje się jeden przeoczony");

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
