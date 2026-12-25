using Potato;
using System;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Nodes;

// Saves of earlier versions, rebuilt without the fields they did not have yet.
static class MigrationTests
{
    static readonly JsonSerializerOptions Options=new() {IncludeFields=true,IgnoreReadOnlyProperties=true};
    static readonly string[] Newer={"land","extra","mission","dug","rawSold","fed","droneBag","droneGrades","rainCycle","guardCycle","cargoCycle",
        "pestTimer","pestWave","brushed","contracts","contractSeed","contractsDone","peels","peelsSold","starchTimer",
        "hopper","hopperGrades","line","work","outCount","outGrades","outFlavor","momentum","flow","groszy","sincePrize",
        "truckGoods","truckPacks","truckRaw","truckValue","truckWait","truckTrip"};
    static Farm Read(Farm old,params string[] missing)
    {
        var doc=JsonSerializer.SerializeToNode(old,Options).AsObject();
        foreach(string name in Newer.Concat(missing)) doc.Remove(name);
        return doc.Deserialize<Farm>(Options);
    }
    static Farm Old(int version,int beds)
    {
        var f=new Farm {version=version,workshop=true,steps=6,plots=new Plot[beds],plantingPlan=new int[4],manualField=new bool[4]};
        for(int i=0;i<beds;i++) f.plots[i]=new Plot();
        return f;
    }

    public static void Run(Rules rules, Action<bool,string> check)
    {
        var old=Old(4,6);
        old.owns=new bool[18];
        old.cash=71; old.autoCourier=true; old.courierTimer=8; old.workerToCellar=false;
        old.rawStock=new Batch(92,93); old.washedStock=new Batch(8,97,Stage.Washed);
        old.owns[7]=old.owns[17]=true;
        old.Identify(ref old.rawStock);
        old.Identify(ref old.washedStock);
        old.rack=new Batch(16,93,Stage.Packed);
        var f=Read(old,"disabled","digCycle","basketRaised","surplusTimer","kioskTimer");
        check(f.Upgrade() && f.Upgrade() && f.version==Farm.SaveVersion && f.owns.Length==Farm.EquipmentCount && f.disabled.Length==Farm.EquipmentCount &&
            !f.disabled.Any(x=>x) && f.owns[7] && f.owns[17] && !f.owns.Skip(18).Any(x=>x) && f.land==3 &&
            f.autoCourier && f.courierTimer==8 && f.workerToCellar && f.cash==71 && f.Stock(0).count==16 &&
            f.rawStock.items[91].id==92 && f.rawStock.items[99].id==100 && f.rawStock.items[99].stage==Stage.Raw && f.washedStock.Empty && f.Valid(),
            "Migracja 0.1.3 zachowuje 100 ID, kuriera, trasę Mai, gotówkę i ładunek na A");
        f.disabled=new bool[53];
        check(!f.Valid(),"Niekompletna lista przełączników nie przechodzi walidacji");

        // Format 8 with everything bought, the largest farm of version 0.1.8.
        old=Old(8,12);
        old.cash=1000;
        for(int i=0;i<54;i++) old.owns[i]=true;
        for(int i=0;i<12;i++) old.plots[i]=new Plot {soil=Soil.Wet,growth=i*.05f,variety=i%3};
        old.plantingPlan=new[]{0,1,2,0};
        old.manualField[3]=true;
        old.disabled[26]=old.disabled[Farm.Drone]=true;
        old.levels=new[]{3,1,2,0,0,0};
        old.nextDig=11;
        old.rawStock=new Batch(400,92); old.rawStock=default;
        old.sold=60;
        f=Read(old);
        check(f.Upgrade() && f.Upgrade() && f.Valid() && f.version==Farm.SaveVersion && f.land==12 && f.Fields==4 && f.plots.Length==Farm.MaxBeds &&
            f.plantingPlan.SequenceEqual(new[]{0,1,2,0,0,0,0,0,0,0}) && f.manualField[3] && f.manualField.Length==Farm.Rows,
            "Zapis w formacie 8 zachowuje cztery pola, plan zasiewów i tryb ręczny");
        // Every crop stays at the same place in the world although beds are numbered differently.
        bool crops=true;
        for(int i=0;i<12;i++)
        {
            var bed=Enumerable.Range(i/3*3,3).Single(n=>Math.Abs(f.plots[n].growth-i*.05f)<.001f);
            crops&=Math.Abs(FieldLayout.X(bed)-(-2.4f+(i%3-1)*2.4f))<.001f && f.plots[bed].variety==i%3;
        }
        check(crops,"Każda uprawa zostaje dokładnie w tym samym miejscu pola");
        int refund=310+38+175+46+225+155+42+295+85+55+65+110+85+155+120+95+165+150+235+245+255+105+52+82+60+78;
        check(f.cash==1000+refund && f.expenses==old.expenses && f.income==old.income &&
            Enumerable.Range(0,54).All(i=>f.owns[i]!=Farm.Retired(i)) && f.CellarLimit==400 && f.disabled[Farm.Drone] && !f.disabled[26],
            "Wycofane ulepszenia wracają do kasy w pełnej cenie, reszta zakupów i pojemność 400 zostają");
        check(f.levels[0]==3 && f.levels[2]==2 && f.mission>0 && !f.Done(Campaign.At(f.mission)),
            "Kampania starej farmy zaczyna się od pierwszego kroku, którego jeszcze nie wykonano");

        old=Old(8,12);
        old.workshop=false;
        old.cash=9;
        f=Read(old);
        check(f.Upgrade() && f.land==3 && f.cash==9 && !f.workshop && Campaign.At(f.mission).id==Farm.Rake,
            "Świeży zapis 0.1.8 zachowuje trzy grządki i dostaje pierwszy zakup z kampanii");
        old.owns[36]=old.owns[8]=true;
        f=Read(old);
        check(f.Upgrade() && f.land==9,"Trzy pola z zapisu 0.1.8 to dziewięć grządek");

        // Format 9 knew 54 catalog entries and one collecting drone caught in flight.
        old=new Farm {version=9,workshop=true,steps=6,land=9,cash=500,dug=90,rawSold=80,fed=20,sold=70,order=4,mission=31};
        foreach(int i in new[]{0,1,2,3,4,5,Farm.Sprinkler,Farm.Rake,Farm.Boots,Farm.Triple,Farm.Thermostat,Farm.Worker,Farm.Intake,Farm.Courier,Farm.Planter,Farm.Feeder,Farm.Digger,Farm.Drone}) old.owns[i]=true;
        old.extra[Farm.Drone]=2;
        old.disabled[Farm.Digger]=true;
        old.levels[Farm.Brand]=old.levels[Farm.Compost]=1;
        old.recipes[1]=true;
        old.plots[4]=new Plot {soil=Soil.Wet,growth=.5f};
        var doc=JsonSerializer.SerializeToNode(old,Options).AsObject();
        foreach(string name in Newer.SkipWhile(n => n!="droneBag")) doc.Remove(name);
        foreach(string name in new[]{"owns","extra","disabled"})
        {
            var list=doc[name].AsArray();
            while(list.Count>54) list.RemoveAt(54);
        }
        foreach(var plot in doc["plots"].AsArray()) plot.AsObject().Remove("pests");
        doc["droneTargetId"]=0; doc["droneCycle"]=0;
        f=doc.Deserialize<Farm>(Options);
        check(f.owns.Length==54 && f.Upgrade() && f.Upgrade() && f.Valid() && f.version==Farm.SaveVersion && f.cash==500 && f.land==9 && f.Rank(Farm.Drone)==3 &&
            f.Collectors==1 && !f.owns[Farm.Squad] && !f.Active(Farm.Digger) && f.plots[4].growth==.5f && f.order==4 && f.recipes[1],
            "Zapis 0.1.9 zachowuje zakupy, poziomy i uprawy, a nowe pozycje katalogu są puste");
        check(Campaign.At(f.mission).id==Farm.Pail,"Kampania zapisu 0.1.9 wraca do pierwszego nowego kroku");

        // Format 10: lots at six separate stations, some of them half done.
        old=new Farm {version=10,workshop=true,steps=6,land=6,cash=100,hand=new Batch(6,80,Stage.Fried){done=2},mission=20};
        old.owns[0]=old.owns[3]=old.owns[Farm.Worker]=true;
        old.slots=Enumerable.Range(0,6).Select(_=>new Slot()).ToArray();
        old.slots[0].batch=new Batch(4,90,Stage.Washed); old.Identify(ref old.slots[0].batch);
        old.slots[0].belt=.5f;
        old.slots[3].batch=new Batch(7,90,Stage.Sliced);
        old.rawStock=new Batch(3,90); old.Identify(ref old.rawStock);
        old.washedStock=new Batch(2,95,Stage.Washed); old.Identify(ref old.washedStock);
        old.bins[0]=new Batch(5,92,Stage.Peeled){done=3}; old.Identify(ref old.bins[0]);
        old.bins[1]=new Batch(8,88,Stage.Packed){flavor=1};
        old.grip=new Tuber {id=old.nextId++,grade=91,stage=Stage.Peeled};
        doc=JsonSerializer.SerializeToNode(old,Options).AsObject();
        foreach(string name in Newer.SkipWhile(n => n!="hopper")) doc.Remove(name);
        foreach(string name in new[]{"owns","extra","disabled"}) while(doc[name].AsArray().Count>61) doc[name].AsArray().RemoveAt(61);
        f=doc.Deserialize<Farm>(Options);
        check(f.Upgrade() && f.Upgrade() && f.Valid() && f.cash==100+4+35 && f.slots.Length==0 && f.OnLine==0 && f.hand.stage==Stage.Packed &&
            f.hand.count==6 && f.hand.done==0 && f.rawStock.count==5 && f.rawStock.quality==92 && f.Stock(0).stage==Stage.Raw && f.Stock(0).done==0 &&
            f.Stock(1).flavor==1 && f.grip.stage==Stage.Raw && f.owns[3] && !f.owns[Farm.Width] && f.owns.Length==Farm.EquipmentCount,
            "Zapis 0.2 zamienia półprodukty na ziemniaki i paczki, a zawartość starych maszyn wypłaca");
        doc["slots"].AsArray().RemoveAt(5);
        check(!doc.Deserialize<Farm>(Options).Upgrade(),"Niekompletna stara linia nie przechodzi migracji");

        // Format 18 knew no wheelbarrows, and its drones were counted down by a clock.
        old=new Farm {version=18,workshop=true,steps=6,land=9,cash=700,workerLoad=new Batch(14,90)};
        old.owns[Farm.Worker]=old.owns[Farm.Olek]=old.owns[Farm.Drone]=true;
        old.Identify(ref old.workerLoad);
        old.loose.Add(new Loose {item=new Tuber {id=old.nextId++,grade=90},x=FieldLayout.X(0),y=.41f,z=FieldLayout.Z(0)});
        doc=JsonSerializer.SerializeToNode(old,Options).AsObject();
        foreach(string name in new[]{"staffLoad","staffGrades","droneBag","droneGrades"}) doc.Remove(name);
        doc["droneCycles"]=new JsonArray(.5f,0f,0f,0f,0f); doc["droneTargets"]=new JsonArray(15,0,0,0,0);
        f=doc.Deserialize<Farm>(Options);
        check(f.Upgrade() && f.Upgrade() && f.Valid() && f.cash==700 && f.workerLoad.count==14 && f.loose.Count==1 && f.staffLoad.Length==Farm.Hires && f.DroneCrop==0,
            "Zapis 0.8.0 przechodzi na taczki i nowe loty dronów bez straty ziemniaków");
    }
}
