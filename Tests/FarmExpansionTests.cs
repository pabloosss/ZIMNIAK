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
        var f=new Farm {workshop=true,land=3,cash=100000};
        var g=new Business(f,rules);
        check(f.Area==3 && !g.PlanCrop(1,2) && !g.ToggleField(1) && !g.Purchase(8) && !g.Field(3) && !g.Field(11) &&
            f.cash==100000,"Zamknięte pola nie przyjmują pracy ani opłat");
        while(f.land<12) if(!g.BuyLand()) throw new Exception("Ziemia");
        check(f.Fields==4 && f.FieldRate==1.75f && !g.ToggleField(4) && !g.PlanCrop(3,3) && f.Valid(),
            "Cztery pola po trzy grządki i niezależne tryby pracy");
        check(g.PlanCrop(3,2) && g.Field(11) && g.Field(11) && g.PlanCrop(3,1) && g.Field(11) &&
            g.Field(11) && f.VarietyName(11)=="Olbrzym" && f.VarietyName(10)=="Wczesna" &&
            f.GrowthFor(10)==15 && f.GrowthFor(11)==34,"Zmiana odmiany dotyczy następnego sadzenia");
        g.Tick(17);
        f.playerX=14; f.playerZ=-26.3f; f.bucketX=13; f.bucketZ=-24; f.workerX=11; f.workerZ=-25;
        f=Reload(f); g=new Business(f,rules);
        check(f.Valid() && f.plots[11].growth==.5f && f.Variety(11)==2 && f.plantingPlan[3]==1,
            "Południowy wschód mapy zapamiętuje zasiew, gracza, wiadro i pracownicę");
        f.pestTimer=0;
        g.Tick(17);
        f.levels[Farm.Compost]=6;
        check(g.Field(11) && f.loose.Count==13 &&
            f.loose.All(p=>f.loose.Count(q=>Math.Abs(p.x-q.x)<.3f && Math.Abs(p.z-q.z)<.3f)==1) &&
            f.loose.All(p=>Math.Abs(p.x-FieldLayout.X(11))<1 && Math.Abs(p.z-FieldLayout.Z(11))<.7f && p.item.grade==97) && f.Valid(),
            "Trzynaście bulw z jednej grządki, każda na swoim miejscu");
        f.loose.RemoveRange(8,5);
        f.levels[Farm.Compost]=0;
        f.nextId=9;
        foreach(var p in f.loose) { p.vx=p.vy=p.vz=0; p.y=.25f; }
        f.owns[Farm.Drone]=true;
        f.extra[Farm.Drone]=3;
        f.owns[Farm.Sprinkler]=f.owns[Farm.Worker]=f.owns[Farm.Digger]=true;
        f.owns[Farm.Planter]=f.autoPlant=f.owns[Farm.Feeder]=f.autoFeed=true;
        g.ToggleField(3);
        f.plots[9].soil=Soil.Ripe;
        f.plots[10].soil=Soil.Planted;
        for(int i=0;i<80;i++)
        {
            g.Tick(.1f); g.TickFieldMachines(.1f,-1); g.TickAgriculture(.1f,-1);
        }
        check(f.plots[9].soil==Soil.Ripe && f.plots[10].soil==Soil.Planted && f.plots[11].soil==Soil.Grass &&
            f.loose.Count==8 && f.CellarCount==0 && g.WorkerTarget()<9 && Reload(f).manualField[3],
            "Tryb ręczny chroni cały rząd przed Mają, maszynami, zraszaczem i dronem");
        check(g.ToggleField(3) && g.ToggleField(0) && g.ToggleField(1) && g.ToggleField(2) &&
            g.WorkerTarget()==9 && g.WorkerAction(9) && g.WorkerTarget()==Farm.StoreJob && g.WorkerAction(Farm.StoreJob),
            "Maja odróżnia nowe grządki od celu dostawy");
        g.TickAgriculture(2,-1);
        check(f.rawStock.count==8 && f.loose.Count==4 && f.Valid(),"Dron zbiera po wznowieniu pola 4");

        // Beds must not overlap each other, the yard buildings or the fence.
        bool room=true;
        for(int i=0;i<Farm.MaxBeds;i++)
        {
            float x=FieldLayout.X(i),z=FieldLayout.Z(i);
            room&=Map.Inside(x,z,-1.5f);
            for(int j=0;j<i;j++) room&=Math.Abs(x-FieldLayout.X(j))>2.2f || Math.Abs(z-FieldLayout.Z(j))>1.9f;
        }
        check(room,"Trzydzieści grządek mieści się w ogrodzeniu i nie nachodzi na siebie");

        f=new Farm {workshop=true,land=6,cash=300};
        g=new Business(f,rules);
        f.owns[Farm.Digger]=true;
        g.ToggleField(0);
        for(int i=0;i<5;i++)
        {
            f.plots[0].soil=Soil.Ripe;
            if(!g.Field(0)) throw new Exception("Ręczny zbiór");
        }
        f.plots[0].soil=f.plots[3].soil=Soil.Ripe;
        g.TickAgriculture(3,-1);
        check(f.loose.Count==24 && g.dugBed==3 && !g.Field(0,true) && f.Valid(),
            "Bulwy pozostawione na ręcznym polu nie wstrzymują kopaczki na sąsiedniej działce");

        f=new Farm {workshop=true,land=3,cash=1500}; g=new Business(f,rules);
        g.Purchase(0);
        f.hand=new Batch(20,95){done=5};
        f.Identify(ref f.hand);
        check(g.UseStation(0) && Math.Abs(g.SecondsLeft(0)-3*1.6*.75)<.001,
            "Pełne wiadro potrzebuje więcej czasu, praca ręczna skraca cykl o zrobione sztuki");
        int before=f.cash;
        g.Tick(5); g.Tick(18);
        check(f.powerBill==1 && f.energyRemainder==5 && f.cash==before-1 && f.Valid(),
            "Maszyna rozlicza tylko pozostałe 15 sztuk i nie pobiera opłat w bezruchu");
        f=Reload(f); g=new Business(f,rules);
        g.Tick(Farm.Day-f.time+.01f);
        check(g.UseStation(0) && g.ToCellar()==20 && f.powerBill==0 && f.energyRemainder==5,
            "Niepełna złotówka za prąd przechodzi przez zapis i północ");
        f.hand=new Batch(5);
        g.UseStation(0); g.Tick(4);
        check(f.powerBill==1 && f.energyRemainder==0 && f.cash==before-2 && f.Valid(),"Podział partii nie obchodzi opłaty");
        Legacy(check,rules);
        int prev=0;
        foreach(int rows in new[]{1,2,4,7,10})
        {
            var result=Simulate(rules,rows);
            check(result.sales>prev && result.profit>0,"Więcej sprzedaży po rozbudowie do "+(rows*3)+" grządek");
            prev=result.sales;
        }
    }

    static void Legacy(Action<bool,string> check,Rules rules)
    {
        var old=new Farm {workshop=true,land=3,version=5,cash=43,autoWash=true,workerToCellar=false,plots=new Plot[6]};
        old.plantingPlan=new int[4]; old.manualField=new bool[4];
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
        foreach(string name in new[]{"bins","manualField","plantingPlan","transferQueue","powerBill","energyRemainder","land","extra","mission"})
            doc.Remove(name);
        var f=doc.Deserialize<Farm>(Options);
        check(f.Upgrade() && f.Upgrade() && f.cash==465 && f.income==0 && f.Area==6 &&
            f.plots[3].growth==.72f && f.plots.Length==Farm.MaxBeds && !f.owns.Skip(36).Take(4).Any(x=>x) &&
            !f.disabled[37] && f.owns[0] && !f.autoWash && f.rawStock.count==100,
            "Zapis 0.1.4 zachowuje pole i oddaje dokładnie raz 422 zł za cztery usunięte urządzenia");
        check(f.transferQueue.Length==3 && f.Stock(0).count==12 && f.Stock(1).count==5 && f.Stock(2).count==15 &&
            f.transferQueue[0].items[0].id==101 && f.transferQueue[1].done==3 && f.Valid(),
            "Sześć pełnych miejsc ze starej gry i pełny magazyn bez utraty partii");
        f=Reload(f); var g=new Business(f,rules);
        check(g.Dispatch()>0 && g.Dispatch()==0,"Kolejka migracji nie jest dodatkowym regałem sprzedaży");
        g.Tick(.05f);
        check(g.Retrieve(0) && f.hand.count==7 && f.hand.items[0].id==101 && f.transferQueue.Length==2,
            "Pierwsze wolne miejsce odbiera towar z dawnego B1");
        g.Tick(.05f);
        check(f.Stock(0).done==3 && f.Stock(0).items[5].id==113 && f.transferQueue.Length==1 &&
            g.UseStation(0) && g.Retrieve(2),"Częściowa obróbka i tożsamość bulw przetrwały przeniesienie");
        f=Reload(f); g=new Business(f,rules);
        g.Tick(.05f); g.Tick(.05f);
        check(f.Stock(2).done==12 && f.Stock(2).count==16 && f.transferQueue.Length==0 && f.Valid(),
            "Ostatnia partia przechodzi do regału raz, także po wczytaniu w trakcie przenosin");
        f.plantingPlan[2]=8;
        check(!f.Valid(),"Odrzucenie uszkodzonej odmiany w planie zasiewów");
    }

    // Same setup, seed choice and time horizon. Isolate the land purchase.
    static (int sales,int profit) Simulate(Rules rules,int rows)
    {
        const float dt=.0625f;
        var f=new Farm {workshop=true,land=rows*3,cash=5000000,workerPaused=true};
        var g=new Business(f,rules);
        for(int i=0;i<Farm.EquipmentCount;i++)
        {
            if(Farm.Retired(i)) continue;
            if(!g.Purchase(i)) throw new Exception("Nieudany zakup "+i);
            // The same improved line on every farm, so that only the land differs.
            for(int n=0;n<14 && !g.Maxed(i) && (i<6 || n<6 && ( i==Farm.Courier || i==Farm.Drone || i==Farm.Digger));n++) g.Improve(i);
        }
        g.LinkDocks();
        int cash=f.cash,excess=0,energy=0,harvested=0;
        int[] yields=new int[Farm.MaxBeds];
        for(int i=0;i<rows;i++) g.PlanCrop(i,0);
        for(int step=0;step<2*Farm.Day/dt;step++)
        {
            // Headless fixture. Settle the physical objects for pickup by the drone.
            foreach(var p in f.loose) {p.y=.26f; p.vx=p.vy=p.vz=0;}
            int day=f.day, bill=f.powerBill;
            g.Tick(dt);
            if(day!=f.day) energy+=bill;
            g.TickFieldMachines(dt,-1);
            g.TickAgriculture(dt,-1);
            if(g.dugBed>=0) yields[g.dugBed]++;
            harvested+=g.gatheredCount;
            g.TickDocks(dt); g.TickIntake(dt);
            int raw=f.rawStock.count;
            g.TickTrade(dt); g.TickCourier(dt);
            excess+=raw-f.rawStock.count;
            if((step%64)==0 && !f.Valid()) throw new Exception("Błąd stanu pola w kroku "+step);
        }
        int count=f.CellarCount+f.loose.Count+f.slots.Sum(s=>s.batch.count)+f.bins.Sum(b=>b.count)+f.sold+excess;
        if(!f.Valid() || f.nextId-1!=count || yields.Take(f.Area).Any(n=>n==0) || yields.Skip(f.Area).Any(n=>n>0))
            throw new Exception("Bilans plonów lub grządki bez obsługi");
        Console.WriteLine($"Pola {f.Area} • zebrano {harvested}, sprzedano {f.sold} paczek, {excess} surowych, prąd {energy+f.powerBill} zł, wynik {f.cash-cash} zł.");
        return (f.sold,f.cash-cash);
    }
}
