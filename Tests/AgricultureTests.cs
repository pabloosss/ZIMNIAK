using System;
using System.Linq;
using System.Text.Json;
using Potato;

public static class AgricultureTests
{
    static Farm Restore(Farm f)
    {
        var options=new JsonSerializerOptions{IncludeFields=true,IgnoreReadOnlyProperties=true};
        return JsonSerializer.Deserialize<Farm>(JsonSerializer.Serialize(f,options),options);
    }

    public static void Run(Rules rules, Action<bool,string> check)
    {
        var f=new Farm {workshop=true,cash=1000};
        var game=new Business(f,rules);
        check(!game.Purchase(Farm.SeedDrill) && !game.Purchase(Farm.Composter) &&
            !game.Purchase(Farm.MultiClaw) && !game.Purchase(Farm.Radar) &&
            !game.Purchase(Farm.Wheelbarrow) && !game.Purchase(Farm.Thermos) && f.cash==1000,
            "Akcesoria wymagają odpowiednich urządzeń lub zatrudnienia Mai");
        game.Purchase(Farm.Planter);
        game.Purchase(Farm.SeedDrill);
        game.Purchase(Farm.SeedStore);
        f.cash=7;
        game.TickFieldMachines(rules.machines[Farm.Planter].seconds,0);
        game.TickFieldMachines(rules.machines[Farm.Planter].seconds,0);
        check(f.plots[1].soil==Soil.Planted && f.plots[2].soil==Soil.Grass && f.cash==6,
            "Siewnik wykonuje obie czynności jednym przejazdem za 1 zł i chroni rezerwę");
        f.autoPlant=false;
        f.owns[Farm.Feeder]=f.owns[Farm.Composter]=f.autoFeed=true;
        f.plots[0].soil=f.plots[1].soil=Soil.Wet;
        f.cash=10;
        int expenses=f.expenses;
        game.TickFieldMachines(rules.machines[Farm.Feeder].seconds,-1);
        f=Restore(f);
        game=new Business(f,rules);
        game.TickFieldMachines(rules.machines[Farm.Feeder].seconds,-1);
        check(f.cash==9 && f.expenses==expenses+1 && !f.compostReady && f.plots[0].enriched &&
            f.plots[1].enriched && f.Valid(),"Kompostownik zwraca koszt co drugiej dawki również po wczytaniu");
        f.owns[Farm.Greenhouse]=f.owns[Farm.NightLights]=true;
        check(f.GrowthSeconds==18,"Tunel skraca wzrost w dzień");
        f.time=Farm.Day/2;
        game.Tick(14.5f);
        check(f.GrowthSeconds==14.4f && f.plots[0].soil==Soil.Ripe &&
            game.ToggleDevice(Farm.NightLights) && f.GrowthSeconds==18 &&
            game.ToggleDevice(Farm.Greenhouse) && f.GrowthSeconds==Farm.Growth,
            "Lampy nocne działają z tunelem i przywracają zwykłe tempo po wyłączeniu");

        float dig=rules.machines[Farm.Digger].seconds, flight=rules.machines[Farm.Drone].seconds;
        f=new Farm {workshop=true,cash=0};
        game=new Business(f,rules);
        f.owns[Farm.Selector]=f.owns[Farm.Digger]=f.owns[Farm.Drone]=true;
        f.plots[0].soil=f.plots[1].soil=Soil.Ripe;
        game.TickAgriculture(dig,0);
        check(f.plots[0].soil==Soil.Ripe && f.plots[1].soil==Soil.Grass && f.loose.Count==4 &&
            f.loose.All(p=>p.item.grade==95 && p.vy>0 && p.wx!=0) && f.Valid() && f.cash==0,
            "Kopaczka omija gracza i wyrzuca cztery niezależne bulwy jakości 95");
        game.ToggleDevice(Farm.Digger);
        game.TickAgriculture(dig,-1);
        check(f.loose.Count==4 && f.rawStock.Empty && f.plots[0].soil==Soil.Ripe,
            "Dron czeka na lądowanie, wyłączona kopaczka zostawia plon");
        foreach(var p in f.loose)
        {
            p.y=.25f;
            p.vx=p.vy=p.vz=0;
        }
        game.TickAgriculture(flight,1);
        check(f.rawStock.Empty,"Dron nie zabiera bulw z grządki podczas pracy gracza");
        game.TickAgriculture(flight/2,-1);
        int target=f.droneTargetId;
        check(target>0 && game.Pick(target,false) && f.Valid(),"Gracz może pierwszy podnieść cel drona");
        game.TickAgriculture(flight/2,-1);
        check(f.rawStock.Empty && f.droneTargetId!=target && f.droneCycle==.5f,
            "Zmiana celu drona wymaga ponownego podejścia");
        f=Restore(f);
        game=new Business(f,rules);
        int second=f.droneTargetId;
        game.TickAgriculture(flight/2,-1);
        check(f.grip.id==target && f.rawStock.count==1 && f.rawStock.items[0].id==second &&
            f.loose.Count==2 && f.Valid(),"Dron kończy lot po wczytaniu bez duplikacji sztuk");
        game.Pocket();
        f.loose[0].z=FieldLayout.Z(1)-1.4f;
        f.loose[1].x=7;
        game.TickAgriculture(flight,-1);
        check(f.rawStock.count==1,"Podstawowy chwytak pomija alejkę");
        f.owns[Farm.Radar]=true;
        game.TickAgriculture(flight,-1);
        check(f.loose.Count==1 && f.loose[0].x==7 && f.hand.count==1 && f.rawStock.count==2 && f.Valid(),
            "Radar obejmuje alejkę, omijając wiadro i odległe sztuki");

        f=new Farm {workshop=true};
        f.owns[Farm.Digger]=true;
        game=new Business(f,rules);
        for(int i=0;i<5;i++)
        {
            f.plots[0].soil=Soil.Ripe;
            f.plots[0].enriched=true;
            game.TickAgriculture(dig,-1);
        }
        check(f.loose.Count==20 && f.plots[0].soil==Soil.Ripe && f.Valid(),
            "Przy dwudziestu sztukach na ziemi kopaczka wstrzymuje pracę");
        f.owns[Farm.Drone]=f.owns[Farm.MultiClaw]=true;
        foreach(var p in f.loose)
        {
            p.y=.25f;
            p.vx=p.vy=p.vz=0;
        }
        f.washedStock=new Batch(f.CellarLimit-5,90,Stage.Washed);
        f.Identify(ref f.washedStock);
        game.TickAgriculture(flight,-1);
        check(f.rawStock.count==4 && f.loose.Count==16 && f.Valid(),"Poczwórny chwytak zabiera cztery sztuki");
        game.TickAgriculture(flight,-1);
        game.TickAgriculture(dig,-1);
        check(f.rawStock.count==5 && f.loose.Count==15 && f.plots[0].soil==Soil.Ripe && f.Valid(),
            "Ostatnie miejsce w magazynie przyjmuje jedną sztukę i zatrzymuje obie maszyny");
        f.droneCycle=float.NaN;
        check(!f.Valid(),"Uszkodzony zegar drona unieważnia zapis");

        f=new Farm {workshop=true,cash=40};
        game=new Business(f,rules);
        f.owns[Farm.Worker]=f.owns[Farm.Digger]=true;
        f.plots[0].soil=f.plots[1].soil=Soil.Ripe;
        int workerBed=game.WorkerTarget();
        game.TickAgriculture(dig,-1);
        check(workerBed==0 && game.WorkerTarget()==workerBed && f.plots[1].soil==Soil.Grass &&
            f.loose.Count==4 && game.WorkerAction(workerBed) && f.workerLoad.count==4 && f.Valid(),
            "Kopaczka omija cel Mai, pracownica i automat zbierają dwa osobne plony");

        f=new Farm {workshop=true,cash=5,xp=2};
        game=new Business(f,rules);
        f.owns[Farm.Worker]=f.owns[Farm.Thermos]=f.owns[Farm.Wheelbarrow]=f.owns[Farm.SeedStore]=true;
        f.plots[0].soil=Soil.Dug;
        check(f.WorkerPace==1.4f && game.WorkerAction(0) && f.cash==4,"Maja używa taczki i tańszych sadzeniaków");
        f.plots[0].soil=Soil.Ripe;
        check(game.WorkerAction(0) && game.WorkerAction(Farm.StoreJob) && f.cash==0 && f.rest==4 && f.Valid(),
            "Po trzeciej dostawie termos skraca przerwę Mai do czterech sekund");
    }
}
