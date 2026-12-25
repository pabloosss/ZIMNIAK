using Potato;
using System;
using System.Linq;
using System.Text.Json;

// The drone fleet, beetles, contracts with the town and potato peels.
static class DroneTests
{
    static readonly JsonSerializerOptions Options=new() {IncludeFields=true,IgnoreReadOnlyProperties=true};
    static Farm Restore(Farm f) => JsonSerializer.Deserialize<Farm>(JsonSerializer.Serialize(f,Options),Options);
    static Farm Open(int land=3) => new Farm {workshop=true,steps=6,land=land,cash=1000};

    public static void Run(Rules rules, Action<bool,string> check)
    {
        var top=new Farm {workshop=true,steps=6,land=6,cash=Farm.MaxCash};
        var boss=new Business(top,rules);
        boss.Purchase(Farm.Drone);
        while(boss.Improve(Farm.Drone)) {}
        for(int i=0;i<100;i++) { boss.Tick(.1f); boss.TickAgriculture(.1f,-1); }
        check(boss.Maxed(Farm.Drone) && top.Collectors==Farm.MaxCollectors && top.Valid(),"Na ostatnim poziomie dronów lata pięć, a gra działa dalej");

        Fleet(rules,check);
        Beetles(rules,check);
        Town(rules,check);
        Peels(rules,check);
    }

    static void Fleet(Rules rules, Action<bool,string> check)
    {
        var f=Open();
        var g=new Business(f,rules);
        f.cash=Farm.MaxCash;
        check(!g.Purchase(Farm.Squad) &&
            g.Purchase(Farm.Drone) && f.Collectors==1 && g.Improve(Farm.Drone) && f.Collectors==2 && g.Improve(Farm.Drone) && f.Collectors==2 && g.Improve(Farm.Drone) && f.Collectors==3,
            "Co dwa poziomy przybywa zbieracz");
        f.extra[Farm.Drone]=0;
        for(int i=0;i<5;i++) f.loose.Add(new Loose {item=new Tuber {id=f.nextId++,grade=90},x=FieldLayout.X(0)+i*.1f,y=.24f,z=FieldLayout.Z(0)});
        for(int i=0;i<5;i++) f.loose[i].x=FieldLayout.X(i<2?0:i<4?1:2)+(i%2)*.1f;
        g.TickAgriculture(.05f,-1);
        check(g.droneTarget.Take(3).Distinct().Count()==3 && g.droneTarget.Take(3).All(x=>x!=null) && g.droneTarget[3]==null && f.Valid(),
            "Trzy drony lecą do trzech różnych miejsc");
        float x=g.droneX[0], z=g.droneZ[0];
        g.TickAgriculture(.1f,-1);
        double way=Math.Sqrt(Math.Pow(g.droneX[0]-x,2)+Math.Pow(g.droneZ[0]-z,2));
        check(Math.Abs(way-f.DroneSpeed*.1f)<.01f && f.loose.Count==5,"Dron leci ze swoją prędkością i nic nie zabiera z daleka");
        for(int i=0;i<60 && f.DroneCrop==0;i++) g.TickAgriculture(.05f,-1);
        f=Restore(f); g=new Business(f,rules);
        for(int i=0;i<400;i++) g.TickAgriculture(.05f,-1);
        check(f.rawStock.count==5 && f.loose.Count==0 && f.DroneCrop==0 && f.Valid(),
            "Po wczytaniu cała eskadra kończy lot i nic nie ginie");
        f.droneGrades[0]=5;
        check(!f.Valid(),"Jakość bez ziemniaków w ładunku nie przechodzi kontroli");

        f=Open(); g=new Business(f,rules);
        f.owns[Farm.Drone]=true;
        float slow=f.DroneRate;
        f.extra[Farm.Drone]=9;
        check(Math.Abs(f.DroneRate/slow-1.45f)<.001f,"Drony z każdym poziomem latają też trochę szybciej");
    }

    static void Beetles(Rules rules, Action<bool,string> check)
    {
        var f=Open(5);
        var g=new Business(f,rules);
        foreach(var p in f.plots.Take(5)) p.soil=Soil.Wet;
        g.TickPests(500);
        check(f.Swarms==0,"Na małej farmie nie ma stonki");
        f=Open(6); g=new Business(f,rules);
        foreach(var p in f.plots.Take(6)) p.soil=Soil.Wet;
        g.TickPests(Farm.PestTime-1);
        bool early=f.Swarms>0;
        g.TickPests(1.1f);
        int bed=g.attackedBed;
        check(!early && f.Swarms==1 && f.Infested(bed) && f.CropSize(bed)==1 && f.YieldFor(bed,false)==4 && f.Valid() && Restore(f).Infested(bed),
            "Od dwóch pól co minutę nadlatuje stonka i zjada trzy ziemniaki z jednej grządki");
        int cash=f.cash;
        check(g.Brush(bed) && !g.Brush(bed) && f.cash==cash+3 && f.CropSize(bed)==4 && f.brushed==3,
            "Strząśnięcie ratuje cały plon i daje złotówkę za owada");
        f.plots[bed].pests=3; f.plots[bed].growth=1; f.plots[bed].soil=Soil.Ripe;
        check(!g.Brush(bed) && f.Valid() && g.Field(bed) && f.loose.Count==1 && f.plots[bed].pests==0,"Spóźniony ratunek to mniejszy zbiór");
        f.plots[0].soil=Soil.Wet; f.plots[0].pests=3;
        f.owns[Farm.Guard]=true;
        g.TickDrones(rules.machines[Farm.Guard].seconds);
        check(f.Swarms==0 && g.guardedBed==0 && f.brushed==6,"Dron strażnik przepędza stonkę sam");
        f.plots[0].pests=4;
        check(!f.Valid(),"Zbyt duży rój nie przechodzi walidacji");
    }

    static void Town(Rules rules, Action<bool,string> check)
    {
        var f=new Farm();
        var g=new Business(f,rules);
        g.TickContracts(1);
        check(f.contracts.All(c=>c.Empty) && !g.ShipContract(0) && !g.SwapContract(0),"Przed otwarciem chipsowni miasto nie składa ofert");
        f=Open(); g=new Business(f,rules);
        g.TickContracts(1);
        check(f.contracts.All(c=>c.size>0 && c.flavor==0) && f.contracts.Select(c=>c.client).Distinct().Count()==3 &&
            f.contracts[0].size==6 && f.contracts[2].size==12 && f.Valid(),"Trzech różnych klientów, każdy chce smaku, który znasz");
        int reward=g.ContractReward(0);
        f.Put(new Batch(4,60,Stage.Packed));
        f.hand=new Batch(5,60,Stage.Packed);
        double market=f.PackPrice(rules,90)*6;
        int cash=f.cash;
        check(reward>market && g.PacksFor(0)==6 && g.ShipContract(0) && f.cash==cash+reward && f.contractsDone==1 && f.sold==6 && f.orderDone==6 &&
            f.hand.Empty && f.Stored()==3 && f.contracts[0].size==8 && f.contracts[0].done==0 && f.Valid(),
            "Paczki z wiadra i skrzyni zamykają umowę drożej niż w skupie, a nadwyżka zostaje");
        g.ShipContract(0);
        check(f.contracts[0].done==3 && Restore(f).contracts[0].done==3,"Częściowa dostawa czeka na resztę także po wczytaniu");
        int refund=g.ContractRefund(0);
        cash=f.cash;
        check(refund>0 && g.SwapContract(0) && f.cash==cash+refund && f.contracts[0].done==0,"Zmiana oferty płaci za wysłane paczki jak skup");

        f.recipes[1]=true; f.flavor=1;
        g.TickContracts(Farm.Patience-1);
        bool waits=f.contracts[0].flavor==0;
        g.TickContracts(2);
        check(waits && f.contracts[0].flavor==1 && f.Valid(),"Klient, którego smaku nie produkujesz, po czterech minutach zmienia zdanie");

        f=Open(); g=new Business(f,rules);
        g.TickContracts(1);
        f.owns[Farm.Cargo]=true;
        f.owns[Farm.Courier]=f.autoCourier=true;
        f.Put(new Batch(5,90,Stage.Packed));
        g.TickDrones(rules.machines[Farm.Cargo].seconds);
        check(f.contracts[0].done==3 && f.Stored()==2 && g.CargoFlights==1,"Dron dostawczy zabiera trzy paczki na poziomie 1");
        f.outFlavor=1; f.recipes[1]=true;
        g.TickDrones(60);
        check(f.Stored(1)==2 && g.CargoFlights==1 && f.Valid(),"Paczki o innym smaku zostają w skrzyni");
        f.contracts[0].flavor=3;
        check(!f.Valid(),"Umowa na nieznany przepis unieważnia zapis");
    }

    static void Peels(Rules rules, Action<bool,string> check)
    {
        var f=Open();
        var g=new Business(f,rules);
        f.owns[0]=f.owns[1]=true;
        f.hand=new Batch(12);
        g.PourIn();
        g.Tick(20);
        check(f.Queue(2)>0 && f.peels==12 && g.PeelValue==2,"Każdy obrany ziemniak zostawia obierkę");
        int cash=f.cash;
        check(g.SellPeels() && !g.SellPeels() && f.cash==cash+2 && f.peels==2 && f.peelsSold==10 && f.Valid(),"Rolnik bierze pełne dziesiątki obierek");
        f.owns[Farm.Starch]=true; f.extra[Farm.Starch]=1; f.peels=35;
        cash=f.cash;
        check(g.TickTrade(rules.machines[Farm.Starch].seconds)==18 && f.cash==cash+18 && f.peels==5 && g.StarchSales==1,
            "Skrobiarnia na poziomie 2 płaci 6 zł za każdą dziesiątkę");
        f.peels=Farm.PeelLimit;
        f.hopper=1; f.hopperGrades=90; f.line.Clear();
        g.Tick(20);
        check(f.Queue(2)==1 && f.peels==Farm.PeelLimit && f.Valid(),"Pełna beczka nie blokuje obierania");
    }
}
