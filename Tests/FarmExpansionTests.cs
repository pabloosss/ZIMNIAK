using Potato;
using System;
using System.Linq;
using System.Text.Json;

static class FarmExpansionTests
{
    static readonly JsonSerializerOptions Options=new JsonSerializerOptions{IncludeFields=true,IgnoreReadOnlyProperties=true};
    static Farm Reload(Farm f) => JsonSerializer.Deserialize<Farm>(JsonSerializer.Serialize(f,Options),Options);

    public static void Run(Rules rules,Action<bool,string> check)
    {
        var f=new Farm {plots=Goods.Bare(),workshop=true,steps=6,land=6,cash=100000}.Bucket();
        var g=new Business(f,rules);
        check(f.Area==6 && !g.Purchase(8) && !g.Field(6) && !g.Field(11) &&
            f.cash==100000,"Zamknięte pola nie przyjmują pracy ani opłat");
        while(f.land<12) if(!g.BuyLand()) throw new Exception("Ziemia");
        check(f.Fields==2 && Math.Abs(f.FieldRate-1.35f)<.001f && f.Valid(),"Dwa pola po sześć kawałków");
        f.plots[11].Clear();
        check(g.Field(11) && g.Field(11) && g.Field(11) && f.plots[11].soil==Soil.Wet && f.GrowthTime==Farm.BaseGrowth,"Trzy ruchy: kopanie, sadzenie i podlewanie");
        g.Tick(Farm.BaseGrowth/2);
        f.playerX=14; f.playerZ=-26.3f; f.bucketX=13; f.bucketZ=-24; f.workerX=11; f.workerZ=-25;
        f=Reload(f); g=new Business(f,rules);
        check(f.Valid() && Math.Abs(f.plots[11].growth-.5f)<.001f,"Południowy wschód mapy zapamiętuje zasiew, gracza i pracownicę");
        g.Tick(Farm.BaseGrowth/2+.1f);
        check(g.Dig(11) && f.loose.Count==40 && f.loose.All(p=>p.item.grade==90) && f.Valid(),"Czterdzieści ziemniaków z jednego kawałka pola");
        f.loose.RemoveRange(8,32);
        f.nextId=9;
        foreach(var p in f.plots) if(p.soil==Soil.Ripe) p.Clear();
        foreach(var p in f.loose) { p.vx=p.vy=p.vz=0; p.y=.25f; }
        f.owns[Farm.Drone]=f.owns[Farm.Intake]=true;
        f.extra[Farm.Drone]=3;
        f.owns[Farm.Sprinkler]=f.owns[Farm.Worker]=true;
        f.plots[9].soil=Soil.Ripe;
        f.plots[10].soil=Soil.Planted;
        g.Tick(.1f);
        check(f.plots[10].soil==Soil.Wet && g.WorkerTarget()==9 && g.WorkerAction(9) && BarrowTests.Unloads(g,Farm.StoreJob),
            "Zraszacz podlewa, a Maja odróżnia grządki od celu dostawy");
        foreach(var p in f.loose) { p.vx=p.vy=p.vz=0; p.y=.25f; }
        for(int i=0;i<60 && f.DroneCrop==0;i++) g.TickAgriculture(.05f,-1);
        for(int i=0;i<800 && (f.DroneCrop>0 || f.loose.Count>0);i++) g.TickAgriculture(.05f,-1);
        check(f.rawStock.count==49 && f.loose.Count==0 && f.Valid(),"Drony zbierają to, co leży na ziemi");

        // Beds must not overlap each other, the yard buildings or the fence.
        bool room=true;
        for(int i=0;i<Farm.MaxBeds;i++)
        {
            float x=FieldLayout.X(i),z=FieldLayout.Z(i);
            room&=Map.Inside(x,z,-1.5f);
            for(int j=0;j<i;j++) room&=Math.Abs(x-FieldLayout.X(j))>FieldLayout.Width-.01f || Math.Abs(z-FieldLayout.Z(j))>FieldLayout.Depth-.01f;
        }
        check(room,"Wszystkie kawałki pól mieszczą się w ogrodzeniu i nie nachodzą na siebie");

        f=new Farm {plots=Goods.Bare(),workshop=true,steps=6,land=6,cash=1500}.Bucket(); g=new Business(f,rules);
        g.Purchase(0); f.levels[Farm.Tuning]=1;
        f.hand=new Batch(15,95);
        f.Identify(ref f.hand);
        g.PourIn();
        int before=f.cash;
        g.Tick(18); g.Tick(18);
        check(f.powerBill==1 && f.energyRemainder==5 && f.cash==before-1 && f.Queue(1)>0 && f.Valid(),
            "Silnik myjki rozlicza piętnaście sztuk i nie pobiera opłat w bezruchu");
        f=Reload(f); g=new Business(f,rules);
        g.Tick(Farm.Day-f.time+.01f);
        check(f.powerBill==0 && f.energyRemainder==5,"Niepełna złotówka za prąd przechodzi przez zapis i północ");
        f.line.Clear();
        f.hand=new Batch(5);
        f.Identify(ref f.hand);
        g.PourIn(); g.Tick(10);
        check(f.powerBill==1 && f.energyRemainder==0 && f.cash==before-2 && f.Valid(),"Podział partii nie obchodzi opłaty");
        Legacy(check,rules);
        int prev=0;
        foreach(int rows in new[]{1,2,4,7})
        {
            var result=Simulate(rules,rows);
            check(result.profit>prev,"Większy zysk po rozbudowie do "+rows+" pól");
            prev=result.profit;
        }
    }

    static void Legacy(Action<bool,string> check,Rules rules)
    {
        var old=new Farm {workshop=true,steps=6,land=6,version=5,cash=43,plots=new Plot[6]};
        for(int i=0;i<6;i++) old.plots[i]=new Plot();
        old.owns[0]=old.owns[8]=true;
        old.plots[4].soil=Soil.Wet; old.plots[4].growth=.72f;
        old.rawStock=new Batch(100,96); old.Identify(ref old.rawStock);
        old.rack=new Batch(12,99,Stage.Packed);
        old.crate=new Batch(7,94); old.Identify(ref old.crate);
        old.shelves[0]=new Batch(5,87,Stage.Sliced);
        old.shelves[1]=new Batch(6,89,Stage.Washed){done=3}; old.Identify(ref old.shelves[1]);
        old.shelves[2]=new Batch(15,100,Stage.Fried);
        old.shelves[3]=new Batch(16,87,Stage.Salted){done=12};
        for(int i=36;i<=39;i++) old.owns[i]=true;
        old.disabled[37]=true;
        var doc=JsonSerializer.SerializeToNode(old,Options).AsObject();
        foreach(string name in new[]{"powerBill","energyRemainder","land","extra","mission"})
            doc.Remove(name);
        var f=doc.Deserialize<Farm>(Options);
        check(f.Upgrade() && f.Upgrade() && f.cash==465 && f.income==0 && f.Area==6 &&
            f.plots[3].soil==Soil.Ripe && f.plots.Length==Farm.MaxBeds && !f.owns.Skip(36).Take(4).Any(x=>x) &&
            !f.disabled[37] && f.owns[0] && f.rawStock.count==113,
            "Zapis 0.1.4 zachowuje pole i oddaje dokładnie raz 422 zł za cztery usunięte urządzenia");
        check(f.DepotKinds==1 && f.Stored()==48 && f.OnLine==48 && Reload(f).Valid(),
            "Sześć pełnych miejsc ze starej gry wchodzi do jednej skrzyni na towary");
    }

    // Same setup, seed choice and time horizon. Isolate the land purchase.
    static (int sales,int profit) Simulate(Rules rules,int rows)
    {
        const float dt=.0625f;
        var f=new Farm {plots=Goods.Bare(),workshop=true,steps=6,land=rows*Farm.Patches,cash=500000000,workerPaused=true}.Bucket();
        var g=new Business(f,rules);
        for(int i=0;i<Farm.EquipmentCount;i++)
        {
            // Thinner slices would sell more than was harvested.
            if(!Farm.ForSale(i) || i==Farm.Slices || i==Farm.Pail) continue;
            if(!g.Purchase(i)) throw new Exception("Nieudany zakup "+i);
            // The same improved line on every farm, so that only the land differs.
            f.levels[Farm.Tuning]=12;
            for(int n=0;n<14 && !g.Maxed(i) && (n<6 && (i==Farm.Courier || i==Farm.Drone || i==Farm.Tools));n++) g.Improve(i);
        }
        int cash=f.cash, energy=0;
        var worked=new bool[Farm.MaxBeds];
        for(int step=0;step<2*Farm.Day/dt;step++)
        {
            // Headless fixture. Settle the physical objects for pickup by the drone.
            foreach(var p in f.loose) {p.y=.26f; p.vx=p.vy=p.vz=0;}
            int day=f.day, bill=f.powerBill;
            g.Tick(dt);
            if(day!=f.day) energy+=bill;
            g.TickAgriculture(dt,-1);
            g.TickStaff(dt,-1);
            g.TickIntake(dt);
            g.TickTrade(dt); g.TickCourier(dt); g.TickDriver(dt);
            for(int i=0;i<Farm.MaxBeds;i++) worked[i]|=f.plots[i].soil==Soil.Ripe || f.plots[i].enriched;
            if((step%64)==0 && !f.Valid()) throw new Exception("Błąd stanu pola w kroku "+step);
        }
        if(!f.Valid() || f.harvested!=f.Everywhere() || worked.Take(f.Area).Any(x=>!x) || worked.Skip(f.Area).Any(x=>x))
            throw new Exception("Bilans plonów lub grządki bez obsługi");
        Console.WriteLine($"Pola {f.Area} • zebrano {f.harvested}, sprzedano {f.sold} paczek, {f.rawSold} surowych, prąd {energy+f.powerBill} zł, wynik {f.cash-cash} zł.");
        return (f.sold,f.cash-cash);
    }
}
