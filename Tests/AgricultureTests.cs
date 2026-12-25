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
        var f=new Farm {plots=Goods.Bare(),workshop=true,steps=6,land=6,cash=0}.Bucket();
        var game=new Business(f,rules);
        f.owns[Farm.Drone]=true;
        f.plots[1].soil=Soil.Ripe;
        game.Dig(1);
        f.loose.RemoveRange(4,f.loose.Count-4);
        foreach(var p in f.loose) { p.x=FieldLayout.X(1); p.z=FieldLayout.Z(1); p.vy=1; }
        check(f.loose.All(p=>p.item.grade==90) && f.Valid() && f.cash==0,"Ręczny zbiór to osobne ziemniaki tej samej jakości");
        game.TickAgriculture(.05f,-1);
        check(f.DroneCrop==0 && game.droneTarget[0]==null,"Dron czeka, aż ziemniaki spadną na ziemię");
        Settle(f);
        // Ticks until something happens, or for ten seconds.
        void Fly(Func<bool> until,int bed=-1) { for(int i=0;i<200 && !until();i++) game.TickAgriculture(.05f,bed); }
        Fly(() => f.DroneCrop>0,1);
        check(f.DroneCrop==0 && f.loose.Count==4,"Dron nie zabiera bulw z grządki podczas pracy gracza");
        game.TickAgriculture(.05f,-1);
        int target=game.droneTarget[0].item.id;
        check(game.Pick(target,false) && f.Valid(),"Gracz może pierwszy podnieść cel drona");
        Fly(() => f.DroneCrop>0);
        check(f.DroneCrop==3 && f.loose.Count==0 && f.rawStock.Empty && Restore(f).DroneCrop==3 && f.Valid(),
            "Dron dolatuje, zabiera resztę plonu i dopiero wtedy leci do magazynu");
        f=Restore(f);
        game=new Business(f,rules);
        Fly(() => f.rawStock.count>0);
        check(f.grip.id==target && f.rawStock.count==3 && f.rawStock.items.All(p=>p.grade==90) && f.DroneCrop==0 && f.Valid(),"Dron kończy lot po wczytaniu, nic nie ginie");
        // Every place where a potato may come to rest, except the garage and a field kept by hand.
        foreach(var (x,y,z) in new[]{(FieldLayout.X(1),.25f,FieldLayout.Z(1)-1.4f),(7f,.25f,-3f),(FieldLayout.X(0),.41f,FieldLayout.Z(0)),(FieldLayout.X(0),.62f,FieldLayout.Z(0)),(-5f,1.1f,1f),(9f,.1f,-25f)})
            f.loose.Add(new Loose {item=new Tuber {id=f.nextId++,grade=90},x=x,y=y,z=z});
        f.loose.Add(new Loose {item=new Tuber {id=f.nextId++,grade=90},x=0,y=.1f,z=4});
        for(int i=0;i<800;i++) game.TickAgriculture(.05f,-1);
        check(f.loose.Count==1 && f.loose[0].z==4 && f.rawStock.count==9 && f.Valid(),
            "Dron znajduje ziemniaki na stosie, na ścieżce i w kącie farmy, a garaż zostawia graczowi");

        f=new Farm {plots=Goods.Bare(),workshop=true,steps=6,land=6}.Bucket();
        game=new Business(f,rules);
        for(int i=0;i<40;i++) f.loose.Add(new Loose {item=new Tuber {id=f.nextId++,grade=100},x=FieldLayout.X(0)+.1f*(i%8),y=.25f,z=FieldLayout.Z(0)+.1f*(i/8)});
        f.plots[0].soil=Soil.Ripe;
        f.owns[Farm.Drone]=true;
        f.extra[Farm.Drone]=3;
        Settle(f);
        f.rawStock=new Batch(f.CellarLimit-12);
        f.Identify(ref f.rawStock);
        Fly(() => f.CellarCount==f.CellarLimit-2);
        check(f.loose.Count==30 && f.DroneCrop==0 && f.plots[0].soil==Soil.Ripe && f.Valid(),"Dron z poziomem 4 zabiera dziesięć sztuk naraz");
        int sold=f.rawSold;
        Fly(() => f.rawSold>sold);
        check(f.CellarCount==f.CellarLimit-2 && f.rawSold==sold+10 && f.Valid(),"Przy pełnym magazynie dron oddaje ładunek w skupie, zamiast stać");
        f.droneBag[0]=-1;
        check(!f.Valid(),"Uszkodzony ładunek drona unieważnia zapis");

        f=new Farm {plots=Goods.Bare(),workshop=true,steps=6,land=6,cash=3}.Bucket();
        game=new Business(f,rules);
        f.owns[Farm.Worker]=true;
        f.extra[Farm.Worker]=5;
        f.plots[0].soil=Soil.Dug;
        check(f.WorkerPace==2 && game.WorkerAction(0) && f.cash==2,"Maja z poziomem 6 pracuje dwa razy szybciej");
        f.plots[0].soil=Soil.Ripe;
        check(game.WorkerAction(0) && f.cash==1 && f.wagesToday==1 && f.Valid(),
            "Za zbiór płaci się Mai złotówkę");
    }
}
