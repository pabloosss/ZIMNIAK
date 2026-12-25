using System;
using System.Linq;
using System.Text.Json;
using Potato;

public static class FieldMachineTests
{
    public static void Run(Rules rules, Action<bool,string> check)
    {
        float plant=rules.machines[Farm.Planter].seconds;
        var f=new Farm {workshop=true,land=3,cash=30};
        var game=new Business(f,rules);
        f.autoPlant=f.autoFeed=true;
        f.plots[0].soil=Soil.Wet;
        game.TickFieldMachines(plant,-1);
        check(!f.FieldMachinesValid() && f.expenses==0 && !f.plots[0].enriched && f.plots[1].soil==Soil.Grass,
            "Sam przełącznik bez zakupionej maszyny nie uruchamia sadzenia ani nawożenia");
        f.owns[Farm.Planter]=f.owns[Farm.Feeder]=true;
        f.autoPlant=f.autoFeed=false;
        game.TickFieldMachines(plant,-1);
        check(f.FieldMachinesValid() && f.plots[1].soil==Soil.Grass && !f.plots[0].enriched,
            "Wyłączone urządzenia zostawiają pole graczowi");

        f.autoPlant=f.autoFeed=true;
        game.TickFieldMachines(plant/2,0);
        check(f.plots[1].soil==Soil.Grass && !f.plots[0].enriched && f.plantCycle==.5f,
            "Sadzarka czeka na pełny cykl, dozownik omija zajętą grządkę");
        var options=new JsonSerializerOptions{IncludeFields=true,IgnoreReadOnlyProperties=true};
        f=JsonSerializer.Deserialize<Farm>(JsonSerializer.Serialize(f,options),options);
        game=new Business(f,rules);
        game.TickFieldMachines(plant/2,0);
        check(f.autoFeed && f.autoPlant && f.plots[1].soil==Soil.Planted && f.plots[2].soil==Soil.Grass && f.cash==29,
            "Po wczytaniu sadzarka kończy przejazd: jedna grządka przekopana i obsadzona za złotówkę");
        f.plots[2].soil=Soil.Dug;
        game.TickFieldMachines(plant,2);
        check(f.plots[0].enriched && f.plots[2].soil==Soil.Dug && f.cash==28,
            "Dozownik nalicza złotówkę, a sadzarka omija pracującego gracza");
        game.TickFieldMachines(plant,-1);
        check(f.plots[2].soil==Soil.Planted && f.cash==27 && f.expenses==3,"Przekopana wcześniej ziemia też zostaje obsadzona");
        f.cash=3;
        f.plots[1].soil=Soil.Wet;
        f.plots[2].Clear();
        game.TickFieldMachines(plant,-1);
        check(f.cash==2 && f.plots[1].enriched && f.plots[2].soil==Soil.Grass,
            "Dwa urządzenia współdzielą budżet i zostawiają 2 zł");

        f.cash=20;
        f.plots[0].enriched=false;
        f.rawStock=new Batch(20);
        f.Identify(ref f.rawStock);
        f.washedStock=new Batch(f.CellarLimit-20,90,Stage.Washed);
        f.Identify(ref f.washedStock);
        game.TickFieldMachines(plant,-1);
        check(f.cash==20 && !f.plots[0].enriched && f.plots[2].soil==Soil.Grass,"Pełny magazyn wstrzymuje automaty na polu");
        game.FromCellar(0);
        game.TickFieldMachines(plant,-1);
        check(f.cash==18 && f.plots[0].enriched && f.plots[2].soil==Soil.Planted,
            "Zwolnienie miejsca w magazynie wznawia pracę pola");

        f=new Farm {workshop=true,land=3,cash=50,autoPlant=true};
        f.owns[Farm.Planter]=true;
        f.extra[Farm.Planter]=5;
        game=new Business(f,rules);
        game.TickFieldMachines(plant/2+.01f,-1);
        check(f.plots[0].soil==Soil.Planted,"Poziom 6 sadzarki to dwukrotna szybkość");
        f.land=9;
        check(f.FieldRate==1.5f,"Maszyny polowe przyspieszają z każdym kolejnym polem");

        f=new Farm {workshop=true,land=3,cash=50, autoPlant=true, autoFeed=true};
        f.owns[Farm.Planter]=f.owns[Farm.Feeder]=f.owns[Farm.Sprinkler]=true;
        game=new Business(f,rules);
        for(int i=0;i<60;i++) { game.Tick(.25f); game.TickFieldMachines(.25f,-1); }
        check(f.cash==44 && f.expenses==6 && f.plots.Take(3).All(p=>p.enriched && p.soil==Soil.Wet)
            && f.plots.Skip(3).All(p=>!p.enriched && p.soil==Soil.Grass),
            "Sadzarka, zraszacze i dozownik obsługują trzy wykupione grządki");
        f.land=6;
        for(int i=0;i<60;i++) { game.Tick(.25f); game.TickFieldMachines(.25f,-1); }
        check(f.expenses==12 && f.plots.Take(f.Area).All(p=>p.enriched) && f.plots[0].soil==Soil.Ripe &&
            game.Field(0) && f.loose.Count==5 && f.loose.All(item=>item.item.grade==100),
            "Drugie pole korzysta z automatów. Dojrzały plon daje pięć osobnych sztuk jakości 100");
        f.feedCycle=float.NaN;
        check(!f.FieldMachinesValid(),"Odrzucenie uszkodzonego zegara urządzenia");
    }
}
