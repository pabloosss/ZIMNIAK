using Potato;
using System;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Nodes;

// Saves of earlier versions, rebuilt without the fields they did not have yet.
static class MigrationTests
{
    static readonly JsonSerializerOptions Options=new() {IncludeFields=true,IgnoreReadOnlyProperties=true};
    static readonly string[] Newer={"land","extra","mission","dug","rawSold","fed","droneBag","droneGrades","cargoCycle",
        "contracts","contractSeed","contractsDone","peels","peelsSold","peelTimer",
        "hopper","hopperGrades","line","work","outCount","outGrades","outFlavor","momentum","flow","groszy","sincePrize",
        "truckPacks","truckRaw","truckValue","truckWait","truckTrip"};
    static Farm Read(Farm old,params string[] missing)
    {
        var doc=JsonSerializer.SerializeToNode(old,Options).AsObject();
        foreach(string name in Newer.Concat(missing)) doc.Remove(name);
        return Dated(doc).Deserialize<Farm>(Options);
    }
    // Up to format 21 the file also held what the game no longer has: crop varieties, beds kept
    // for the player, beetles, switches of machines and the wishes of clients and of the driver.
    static JsonObject Dated(JsonObject doc)
    {
        int beds=doc["plots"].AsArray().Count, n=0;
        doc["plantingPlan"]=new JsonArray(Enumerable.Range(0,beds/3).Select(i=>(JsonNode)(i%3)).ToArray());
        doc["manualField"]=new JsonArray(Enumerable.Range(0,beds/3).Select(i=>(JsonNode)(i==1)).ToArray());
        foreach(var p in doc["plots"].AsArray()) { p["variety"]=n%3; p["pests"]=n++%4==0?3:0; }
        doc["pestTimer"]=31.5f; doc["pestWave"]=4; doc["brushed"]=12;
        doc["autoIntake"]=true; doc["autoCourier"]=false; doc["workerToCellar"]=true;
        doc["truckGoods"]=2; doc["kioskTimer"]=3.5f; doc["starchTimer"]=1.5f; doc["guardCycle"]=.5f;
        foreach(var c in doc["contracts"]?.AsArray() ?? new JsonArray()) { c["flavor"]=3; c["waited"]=200f; }
        return doc;
    }
    static Farm Old(int version,int beds)
    {
        var f=new Farm {version=version,workshop=true,steps=6,plots=new Plot[beds]};
        for(int i=0;i<beds;i++) f.plots[i]=new Plot();
        return f;
    }

    public static void Run(Rules rules, Action<bool,string> check)
    {
        var old=Old(4,6);
        old.owns=new bool[18];
        old.cash=71; old.courierTimer=8;
        old.rawStock=new Batch(92,93); old.washedStock=new Batch(8,97,Stage.Washed);
        old.owns[7]=old.owns[17]=true;
        old.Identify(ref old.rawStock);
        old.Identify(ref old.washedStock);
        old.rack=new Batch(16,93,Stage.Packed);
        var f=Read(old,"disabled","basketRaised","surplusTimer");
        check(f.Upgrade() && f.Upgrade() && f.version==Farm.SaveVersion && f.owns.Length==Farm.EquipmentCount && f.disabled.Length==Farm.EquipmentCount &&
            !f.disabled.Any(x=>x) && f.owns[7] && f.owns[17] && !f.owns.Where((x,i)=>i>17 && i!=Farm.Pail).Any(x=>x) && f.land==6 &&
            f.Active(Farm.Courier) && f.courierTimer==8 && f.cash==71 && f.Stored()==16 &&
            f.rawStock.items[91].id==92 && f.rawStock.items[99].id==100 && f.rawStock.items[99].stage==Stage.Raw && f.washedStock.Empty && f.Valid(),
            "Migracja 0.1.3 zachowuje 100 ID, kuriera, gotówkę i ładunek na A");
        f.disabled=new bool[53];
        check(!f.Valid(),"Niekompletna lista przełączników nie przechodzi walidacji");

        // Format 8 with everything bought, the largest farm of version 0.1.8.
        old=Old(8,12);
        old.cash=1000;
        for(int i=0;i<54;i++) old.owns[i]=true;
        for(int i=0;i<12;i++) old.plots[i]=new Plot {soil=Soil.Wet,growth=i*.05f};
        old.disabled[26]=old.disabled[Farm.Drone]=true;
        old.levels=new[]{3,1,2,0,0,0};
        old.rawStock=new Batch(400,92); old.rawStock=default;
        old.sold=60;
        f=Read(old);
        check(f.Upgrade() && f.Upgrade() && f.Valid() && f.version==Farm.SaveVersion && f.Fields==2 && f.plots.Length==Farm.MaxBeds,
            "Zapis w formacie 8 zamienia dwanaście grządek na dwa wielkie pola");
        int refund=310+38+175+46+225+155+42+295+85+55+65+110+85+155+120+95+165+150+235+245+255+105+52+82+60+78+16000+400;
        check(f.cash==1000+refund && f.expenses==old.expenses && f.income==old.income &&
            Enumerable.Range(0,54).All(i=>f.owns[i]!=Farm.Retired(i)) && f.CellarLimit>=400 && f.Active(Farm.Drone) && !f.disabled[26],
            "Wycofane ulepszenia wracają do kasy w pełnej cenie, reszta zakupów i zapas miejsca zostają");
        check(f.levels[0]==3 && f.levels[2]==2 && f.mission>0 && !f.Done(Campaign.At(f.mission)),
            "Kampania starej farmy zaczyna się od pierwszego kroku, którego jeszcze nie wykonano");

        old=Old(8,12);
        old.workshop=false;
        old.cash=9;
        f=Read(old);
        check(f.Upgrade() && f.land==6 && f.cash==9 && !f.workshop && f.Rank(Farm.Pail)==1 && f.CropLeft(0)==40,
            "Świeży zapis 0.1.8 dostaje wielkie pole pełne ziemniaków i wiadro");
        old.owns[36]=old.owns[8]=true;
        f=Read(old);
        check(f.Upgrade() && f.Fields==2,"Dziewięć grządek to dwa wielkie pola");

        // Format 9 knew 54 catalog entries and one collecting drone caught in flight.
        old=new Farm {plots=Goods.Bare(),version=9,workshop=true,steps=6,land=9,cash=500,dug=90,rawSold=80,fed=20,sold=70,order=4,mission=31};
        foreach(int i in new[]{0,1,2,3,4,5,Farm.Sprinkler,Farm.Rake,Farm.Boots,Farm.Triple,Farm.Worker,Farm.Intake,Farm.Courier,9,10,24,Farm.Drone}) old.owns[i]=true;
        old.extra[Farm.Drone]=2;
        old.disabled[24]=true;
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
        doc["droneTargetId"]=0; doc["droneCycle"]=0;
        f=doc.Deserialize<Farm>(Options);
        check(f.owns.Length==54 && f.Upgrade() && f.Upgrade() && f.Valid() && f.version==Farm.SaveVersion && f.cash==500 && f.Fields==2 && f.Rank(Farm.Drone)==3 &&
            f.Collectors==2 && f.Rank(Farm.Squad)==1 && f.Rank(Farm.Tools)==3 && !f.owns[24] && f.plots[4].soil==Soil.Ripe && f.order==4 && f.recipes[1],
            "Zapis 0.1.9 zachowuje zakupy, i poziomy, a trzeci poziom drona daje drugiego zbieracza");
        check(!f.Done(Campaign.At(f.mission)),"Kampania zapisu 0.1.9 wraca do pierwszego kroku, którego jeszcze nie było");

        // Format 10: lots at six separate stations, some of them half done.
        old=new Farm {plots=Goods.Bare(),version=10,workshop=true,steps=6,land=6,cash=100,hand=new Batch(6,80,Stage.Fried){done=2},mission=20};
        old.owns[0]=old.owns[3]=old.owns[Farm.Worker]=true;
        old.slots=Enumerable.Range(0,6).Select(_=>new Slot()).ToArray();
        old.slots[0].batch=new Batch(4,90,Stage.Washed); old.Identify(ref old.slots[0].batch);
        old.slots[0].belt=.5f;
        old.slots[3].batch=new Batch(7,90,Stage.Sliced);
        old.rawStock=new Batch(3,90); old.Identify(ref old.rawStock);
        old.washedStock=new Batch(2,95,Stage.Washed); old.Identify(ref old.washedStock);
        old.bins=new[]{new Batch(5,92,Stage.Peeled){done=3},new Batch(8,88,Stage.Packed){flavor=1},default}; old.Identify(ref old.bins[0]);
        old.grip=new Tuber {id=old.nextId++,grade=91,stage=Stage.Peeled};
        doc=JsonSerializer.SerializeToNode(old,Options).AsObject();
        foreach(string name in Newer.SkipWhile(n => n!="hopper")) doc.Remove(name);
        foreach(string name in new[]{"owns","extra","disabled"}) while(doc[name].AsArray().Count>61) doc[name].AsArray().RemoveAt(61);
        f=doc.Deserialize<Farm>(Options);
        check(f.Upgrade() && f.Upgrade() && f.Valid() && f.cash==100+4+35 && f.slots.Length==0 && f.OnLine==8 && f.hand.stage==Stage.Packed &&
            f.hand.count==6 && f.hand.done==0 && f.rawStock.count==10 && f.rawStock.quality==92 &&
            f.Stored(1)==8 && f.grip.stage==Stage.Raw && f.owns[3] && !f.owns[Farm.Width] && f.owns.Length==Farm.EquipmentCount,
            "Zapis 0.2 zamienia półprodukty na ziemniaki i paczki, a zawartość starych maszyn wypłaca");
        doc["slots"].AsArray().RemoveAt(5);
        check(!doc.Deserialize<Farm>(Options).Upgrade(),"Niekompletna stara linia nie przechodzi migracji");

        // Format 18 knew no wheelbarrows, and its drones were counted down by a clock.
        old=new Farm {plots=Goods.Bare(),version=18,workshop=true,steps=6,land=9,cash=700,workerLoad=new Batch(14,90)};
        old.owns[Farm.Worker]=old.owns[Farm.Olek]=old.owns[Farm.Drone]=true;
        old.Identify(ref old.workerLoad);
        old.loose.Add(new Loose {item=new Tuber {id=old.nextId++,grade=90},x=FieldLayout.X(0),y=.41f,z=FieldLayout.Z(0)});
        doc=JsonSerializer.SerializeToNode(old,Options).AsObject();
        foreach(string name in new[]{"staffLoad","staffGrades","droneBag","droneGrades"}) doc.Remove(name);
        doc["droneCycles"]=new JsonArray(.5f,0f,0f,0f,0f); doc["droneTargets"]=new JsonArray(15,0,0,0,0);
        f=doc.Deserialize<Farm>(Options);
        check(f.Upgrade() && f.Upgrade() && f.Valid() && f.cash==701 && f.workerLoad.count==14 && f.loose.Count==0 && f.staffLoad.Length==Farm.Hires && f.DroneCrop==0,
            "Zapis 0.8.0 przechodzi na taczki i nowe loty dronów bez straty ziemniaków");

        // Format 21, the last one with beetles, varieties, switches and three upgrades that hardly did anything.
        old=new Farm {plots=Goods.Bare(),version=21,workshop=true,steps=6,land=30,cash=5000,sold=400,order=3,flavor=2,energyRemainder=17,contractsDone=6,chances=8,records=3};
        foreach(int id in new[]{0,1,2,3,4,5,Farm.Worker,Farm.Courier,Farm.Intake,Farm.Lane,Farm.Drone,Farm.Guard,Farm.Driver,Farm.Olek,47,52,60}) old.owns[id]=true;
        old.extra[47]=1; old.extra[52]=2;
        old.levels[Farm.Grid]=3;
        old.recipes[2]=true;
        foreach(int id in new[]{Farm.Courier,Farm.Lane,Farm.Drone,Farm.Driver,Farm.Olek,47}) old.disabled[id]=true;
        old.contracts[0]=new Contract {client=2,size=10,done=4};
        for(int i=0;i<30;i++) old.plots[i]=new Plot {soil=Soil.Wet,growth=.03f*i,enriched=i%2==0};
        old.Put(new Batch(9,90,Stage.Packed) {flavor=2});
        old.past=new double[Farm.Summed]; old.past[(int)Stat.Chances]=140; old.past[0]=77;
        f=Dated(JsonSerializer.SerializeToNode(old,Options).AsObject()).Deserialize<Farm>(Options);
        int back=(int)(16000*(1+1.6)+400*(1+2.4+2.4*2.4)+6600);
        check(f.Upgrade() && f.Upgrade() && f.Valid() && f.version==Farm.SaveVersion && f.cash==5000+back && f.expenses==old.expenses && f.income==old.income &&
            !f.owns[47] && !f.owns[52] && !f.owns[60] && f.extra[47]==0 && f.extra[52]==0,"Zapis 0.11.0 oddaje dokładnie to, co kosztowały trzy wycofane ulepszenia");
        check(f.Active(Farm.Courier) && f.Active(Farm.Lane) && f.Active(Farm.Drone) && !f.Active(Farm.Driver) && !f.Active(Farm.Olek) && f.owns[Farm.Olek],"Wyłączone maszyny wracają do pracy, a ludzie zostają na przerwie");
        check(f.Fields==5 && Enumerable.Range(0,30).All(i=>f.plots[i].soil==Soil.Ripe && f.CropLeft(i)==f.YieldFor(false)) &&
            f.Stored(2)==9 && f.contracts[0].done==4 && f.contracts[0].size==10 && f.recipes[2] && f.flavor==2 && f.energyRemainder==7 && f.past[0]==77 && f.past[(int)Stat.Chances]==0,
            "Paczki, umowy i przepisy z 0.11.0 zostają, a trzydzieści grządek to pięć wielkich pól");

        // Format 22: small beds, baskets on the belt and a vacuum from the first minute.
        old=new Farm {plots=Goods.Bare(),version=22,workshop=true,steps=6,land=54,cash=100};
        Array.Resize(ref old.plots,54);
        old.plots[53]=new Plot {soil=Soil.Wet,growth=.4f};
        old.owns[Farm.Pail]=old.owns[Farm.Lane]=old.owns[Farm.Worker]=true;
        old.extra[Farm.Pail]=5; old.extra[Farm.Lane]=16;
        old.baskets=new int[18]; old.basketGrades=new int[18]; old.baskets[17]=30; old.basketGrades[17]=2700;
        old.parcels.Add(new Parcel {field=16,count=4,grades=360,left=9});
        old.loose.Add(new Loose {item=new Tuber {id=old.nextId++,grade=90},y=.2f,z=-20});
        old.hand=new Batch(150,90); old.Identify(ref old.hand);
        old.mission=60;
        f=JsonSerializer.Deserialize<Farm>(JsonSerializer.Serialize(old,Options),Options);
        check(f.Upgrade() && f.Upgrade() && f.Valid() && f.version==Farm.SaveVersion && f.Fields==9 && f.plots.Length==Farm.MaxBeds && Enumerable.Range(0,f.Area).All(i=>f.plots[i].soil==Soil.Ripe) && f.plots.Skip(f.Area).All(p=>p.soil==Soil.Grass),
            "Zapis 0.12.0: pięćdziesiąt cztery grządki to dziewięć wielkich pól pełnych ziemniaków");
        check(f.cash==100+30+4+1 && f.baskets.Length==Farm.Rows && f.InTransit==0 && f.loose.Count==0,"Ziemniaki z koszy, taśmy i ziemi zamieniają się w pieniądze");
        check(f.PailLimit>=160 && f.hand.count==150 && f.Rank(Farm.Lane)<=Farm.Rows-1 && f.owns[Farm.Worker] && f.mission<=Campaign.Count,"Wiadro z 0.12.0 mieści co najmniej tyle samo, a zakupy zostają");
    }
}
