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
        Fleet(rules,check);
        Beetles(rules,check);
        Town(rules,check);
        Peels(rules,check);
    }

    static void Fleet(Rules rules, Action<bool,string> check)
    {
        float flight=rules.machines[Farm.Drone].seconds;
        var f=Open();
        var g=new Business(f,rules);
        f.cash=Farm.MaxCash;
        check(!g.Purchase(Farm.Squad) && !g.Purchase(Farm.Station) && g.MissingRequirement(Farm.Squad)=="Dron zbieracz" &&
            g.Purchase(Farm.Drone) && g.Purchase(Farm.Squad) && g.Improve(Farm.Squad) && f.Collectors==3,
            "Eskadra i stacja wymagają pierwszego drona, a każdy poziom dodaje jednego zbieracza");
        for(int i=0;i<5;i++) f.loose.Add(new Loose {item=new Tuber {id=f.nextId++,grade=90},x=FieldLayout.X(0)+i*.1f,y=.24f,z=FieldLayout.Z(0)});
        g.TickAgriculture(flight/2,-1);
        check(f.droneTargets.Take(3).Distinct().Count()==3 && f.droneTargets.Take(3).All(x=>x>0) && f.droneTargets[3]==0 && f.Valid(),
            "Trzy drony lecą po trzy różne ziemniaki");
        f=Restore(f); g=new Business(f,rules);
        g.TickAgriculture(flight/2,-1);
        check(f.rawStock.count==3 && f.loose.Count==2 && g.gatheredCount==3 && g.gatheredBy.Take(3).SequenceEqual(new[]{0,1,2}) && f.Valid(),
            "Po wczytaniu cała eskadra kończy lot i nic nie ginie");
        f.droneTargets[0]=f.droneTargets[1]=f.loose[0].item.id;
        check(!f.Valid(),"Dwa drony nie mogą mieć tego samego celu w zapisie");
        f.droneTargets[1]=0;

        // A full store: one free place must not send the drones back and forth.
        f=Open(); g=new Business(f,rules);
        f.owns[Farm.Drone]=true;
        f.rawStock=new Batch(f.CellarLimit);
        f.Identify(ref f.rawStock);
        f.loose.Add(new Loose {item=new Tuber {id=f.nextId++,grade=90},x=FieldLayout.X(0),y=.24f,z=FieldLayout.Z(0)});
        void Room(int places)
        {
            f.rawStock=default;
            f.rawStock=new Batch(f.CellarLimit-places);
            f.Identify(ref f.rawStock);
        }
        g.TickAgriculture(flight*2,-1);
        Room(9);
        g.TickAgriculture(flight*2,-1);
        check(f.loose.Count==1 && g.droneTarget[0]==null,"Przy pełnym magazynie dron czeka, aż zwolni się więcej miejsc");
        Room(10);
        g.TickAgriculture(flight*2,-1);
        check(f.loose.Count==0 && f.CellarCount==f.CellarLimit-9 && f.Valid(),"Po zwolnieniu miejsc dron wraca do pracy");

        f=Open(); g=new Business(f,rules);
        f.owns[Farm.Drone]=f.owns[Farm.Station]=true;
        f.extra[Farm.Station]=9;
        check(Math.Abs(f.DroneRate-2)<.001f,"Stacja na poziomie 10 podwaja szybkość dronów");

        f=Open(); g=new Business(f,rules);
        f.owns[Farm.Rain]=true; f.extra[Farm.Rain]=1;
        f.plots[0]=new Plot {soil=Soil.Wet,growth=.6f};
        f.plots[1]=new Plot {soil=Soil.Wet,growth=.2f};
        g.TickDrones(rules.machines[Farm.Rain].seconds);
        check(Math.Abs(f.plots[1].growth-.32f)<.001f && f.plots[0].growth==.6f && g.rainedBed==1,
            "Dron deszczowy na poziomie 2 dodaje 12% wzrostu najmłodszej grządce");
        g.ToggleDevice(Farm.Rain);
        g.TickDrones(60);
        check(Math.Abs(f.plots[1].growth-.32f)<.001f && f.Valid(),"Wyłączony dron deszczowy nie lata");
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
        f.bins[1]=new Batch(4,60,Stage.Packed);
        f.hand=new Batch(5,60,Stage.Packed);
        double market=f.PackPrice(rules,90)*6;
        int cash=f.cash;
        check(reward>market && g.PacksFor(0)==6 && g.ShipContract(0) && f.cash==cash+reward && f.contractsDone==1 && f.sold==6 && f.orderDone==6 &&
            f.hand.Empty && f.Stock(1).count==3 && f.contracts[0].size==8 && f.contracts[0].done==0 && f.Valid(),
            "Paczki z wiadra i regału zamykają umowę drożej niż w skupie, a nadwyżka zostaje");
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
        f.bins[0]=new Batch(5,90,Stage.Packed);
        g.TickDrones(rules.machines[Farm.Cargo].seconds);
        check(f.contracts[0].done==3 && f.Stock(0).count==2 && g.CargoFlights==1,"Dron dostawczy zabiera trzy paczki na poziomie 1");
        f.bins[0].flavor=1; f.recipes[1]=true;
        g.TickDrones(60);
        check(f.Stock(0).count==2 && g.CargoFlights==1 && f.Valid(),"Paczki o innym smaku zostają na regale");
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
