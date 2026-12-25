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
    static void Settle(Farm f)
    {
        foreach(var p in f.loose) { p.y=.25f; p.vx=p.vy=p.vz=0; }
    }

    public static void Run(Rules rules, Action<bool,string> check)
    {
        float dig=rules.machines[Farm.Digger].seconds, flight=rules.machines[Farm.Drone].seconds;
        var f=new Farm {workshop=true,steps=6,land=3,cash=0};
        var game=new Business(f,rules);
        f.owns[Farm.Digger]=f.owns[Farm.Drone]=true;
        f.plots[0].soil=f.plots[1].soil=Soil.Ripe;
        game.TickAgriculture(dig,0);
        check(f.plots[0].soil==Soil.Ripe && f.plots[1].soil==Soil.Grass && f.loose.Count==4 &&
            f.loose.All(p=>p.item.grade==90 && p.vy>0 && p.wx!=0) && f.Valid() && f.cash==0,
            "Kopaczka omija gracza i wyrzuca cztery niezależne bulwy");
        game.ToggleDevice(Farm.Digger);
        game.TickAgriculture(dig,-1);
        check(f.loose.Count==4 && f.rawStock.Empty && f.plots[0].soil==Soil.Ripe,
            "Dron czeka na lądowanie, wyłączona kopaczka zostawia plon");
        Settle(f);
        game.TickAgriculture(flight,1);
        check(f.rawStock.Empty,"Dron nie zabiera bulw z grządki podczas pracy gracza");
        game.TickAgriculture(flight/2,-1);
        int target=f.droneTargets[0];
        check(target>0 && game.Pick(target,false) && f.Valid(),"Gracz może pierwszy podnieść cel drona");
        game.TickAgriculture(flight/2,-1);
        check(f.rawStock.Empty && f.droneTargets[0]!=target && f.droneCycles[0]==.5f,
            "Zmiana celu drona wymaga ponownego podejścia");
        f=Restore(f);
        game=new Business(f,rules);
        int second=f.droneTargets[0];
        game.TickAgriculture(flight/2,-1);
        check(f.grip.id==target && f.rawStock.count==1 && f.rawStock.items[0].id==second &&
            f.loose.Count==2 && f.Valid(),"Dron kończy lot po wczytaniu bez duplikacji sztuk");
        game.Pocket();
        f.loose[0].z=FieldLayout.Z(1)-1.4f;
        f.loose[1].x=7;
        game.TickAgriculture(flight,-1);
        check(f.loose.Count==1 && f.loose[0].x==7 && f.hand.count==1 && f.rawStock.count==2 && f.Valid(),
            "Dron sięga na ścieżkę przy polu, omijając wiadro i odległe sztuki");

        f=new Farm {workshop=true,steps=6,land=3};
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
        f.owns[Farm.Drone]=true;
        f.extra[Farm.Drone]=3;
        Settle(f);
        f.rawStock=new Batch(f.CellarLimit-5);
        f.Identify(ref f.rawStock);
        game.TickAgriculture(flight,-1);
        check(f.rawStock.count==f.CellarLimit-1 && f.loose.Count==16 && f.Valid(),"Dron z poziomem 4 zabiera cztery sztuki");
        game.TickAgriculture(flight,-1);
        game.TickAgriculture(dig,-1);
        check(f.rawStock.count==f.CellarLimit && f.loose.Count==15 && f.plots[0].soil==Soil.Ripe && f.Valid(),
            "Ostatnie miejsce w magazynie przyjmuje jedną sztukę i zatrzymuje obie maszyny");
        f.droneCycles[0]=float.NaN;
        check(!f.Valid(),"Uszkodzony zegar drona unieważnia zapis");

        f=new Farm {workshop=true,steps=6,land=3,cash=40};
        game=new Business(f,rules);
        f.owns[Farm.Worker]=f.owns[Farm.Digger]=true;
        f.plots[0].soil=f.plots[1].soil=Soil.Ripe;
        int workerBed=game.WorkerTarget();
        game.TickAgriculture(dig,-1);
        check(workerBed==0 && game.WorkerTarget()==workerBed && f.plots[1].soil==Soil.Grass &&
            f.loose.Count==4 && game.WorkerAction(workerBed) && f.workerLoad.count==4 && f.Valid(),
            "Kopaczka omija cel Mai, pracownica i automat zbierają dwa osobne plony");

        f=new Farm {workshop=true,steps=6,land=3,cash=3,xp=2};
        game=new Business(f,rules);
        f.owns[Farm.Worker]=true;
        f.extra[Farm.Worker]=5;
        f.plots[0].soil=Soil.Dug;
        check(f.WorkerPace==2 && game.WorkerAction(0) && f.cash==2,"Maja z poziomem 6 pracuje dwa razy szybciej");
        f.plots[0].soil=Soil.Ripe;
        check(game.WorkerAction(0) && game.WorkerAction(Farm.StoreJob) && f.cash==1 && f.rest==6 && f.Valid(),
            "Za zbiór płaci się złotówkę, a przerwa po trzeciej dostawie jest o połowę krótsza");
    }
}
