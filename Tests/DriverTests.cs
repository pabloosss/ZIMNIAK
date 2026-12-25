using Potato;
using System;
using System.Linq;
using System.Text.Json;

// The van and its driver: loading, the trip to the town and work beside the courier.
static class DriverTests
{
    static readonly JsonSerializerOptions Options=new() {IncludeFields=true,IgnoreReadOnlyProperties=true};
    static Farm Restore(Farm f) => JsonSerializer.Deserialize<Farm>(JsonSerializer.Serialize(f,Options),Options);

    public static void Run(Rules rules, Action<bool,string> check)
    {
        const float dt=.1f;
        var f=new Farm {plots=Goods.Bare(),workshop=true,steps=6,cash=20000,orderDone=11}.Bucket();
        var g=new Business(f,rules);
        int Drive(float seconds)
        {
            int sum=0;
            for(float t=0;t<seconds;t+=dt) sum+=g.TickDriver(dt);
            return sum;
        }
        check(!g.Purchase(Farm.Truck) && !g.SendTruck() && Drive(5)==0 && f.Valid(),"Bez kierowcy auto nie jeździ, a jego części nie można kupić osobno");
        check(g.Purchase(Farm.Driver) && f.SellsAlone && Drive(60)==0 && f.TruckHome && f.truckWait==0,"Bez towaru kierowca czeka na miejscu");

        // Packets straight from the belt, then the shelf. Good quality adds to the price.
        f.outCount=5; f.outGrades=500;
        f.recipes[1]=true;
        f.Put(new Batch(4,80,Stage.Packed) {flavor=1});
        double worth=1.2*(5*f.PackPrice(rules,100)+4*f.PackPrice(rules,80));
        Drive(1.2f);
        check(f.truckPacks==9 && f.DepotCount==0 && Math.Abs(f.truckValue-worth)<.001 && f.TruckHome && f.Valid(),"Kierowca zabiera paczki każdego smaku ze skrzyni");
        int cash=f.cash, bonus=f.BonusAt(9), sale=Drive(12+g.TripTime/2+.3f);
        check(sale==(int)Math.Round(worth)+bonus && f.cash==cash+sale && f.sold==9 && f.TruckCount==0 && f.truckValue==0 && f.orderDone==8 && !f.TruckHome && f.Valid(),
            "Miasto płaci 120% ceny, a paczki liczą się do zamówienia");
        f.outCount=3; f.outGrades=300;
        Drive(1);
        check(f.outCount==3 && f.TruckCount==0,"Poza farmą kierowca niczego nie ładuje");
        Drive(g.TripTime/2+1);
        check(f.TruckHome && f.truckPacks==3,"Po powrocie ładuje dalej");

        // A pause keeps the goods. A trip that has started still ends.
        g.ToggleBreak(Farm.Driver);
        Drive(30);
        check(f.TruckHome && f.truckPacks==3 && !f.SellsAlone && Restore(f).truckPacks==3 && Restore(f).Valid(),"Pauza zatrzymuje auto z ładunkiem, także po wczytaniu");
        check(g.SendTruck() && !g.SendTruck() && Drive(g.TripTime+1)>0 && f.TruckHome && f.TruckCount==0,"Kurs wysłany ręcznie kończy się mimo pauzy");
        g.ToggleBreak(Farm.Driver);

        // Potatoes: the reserve stays for the line.
        f.rawStock=new Batch(75); f.Identify(ref f.rawStock);
        int raw=f.rawSold;
        Drive(1);
        check(f.truckRaw==15 && f.rawStock.count==Farm.RawReserve && Math.Abs(f.truckValue-1.2*15*f.RawPrice(rules,90))<.001 && f.Valid(),"Ziemniaki ponad zapas dla linii też jadą do miasta");
        f.Put(new Batch(3,90,Stage.Packed));
        Drive(12+g.TripTime+1);
        check(f.rawSold==raw+15 && f.DepotCount==0 && f.sold==15,"Paczki i ziemniaki jadą jednym kursem");

        // Levels.
        f.cash=100000;
        float slow=g.TripTime;
        check(g.Improve(Farm.Driver) && f.TruckLoad==30 && f.Rank(Farm.Truck)==1 && Farm.TruckAt(3)==40 && Farm.TruckAt(11)>1000 && Math.Abs(g.TripTime-slow/1.15f)<.001f,"Poziomy zwiększają ładunek i skracają kurs");
        f.Put(new Batch(40,90,Stage.Packed));
        Drive(1.2f);
        check(!f.TruckHome && f.truckPacks==30 && f.Stored()==10 && f.Valid(),"Pełne auto rusza od razu, a reszta czeka");
        check(g.Purchase(Farm.Courier) && g.TickCourier(g.CourierInterval+.1f)>0 && f.DepotCount==0 && f.truckPacks==30,"Kurier zabiera to, co zostało w skrzyni");
        Drive(g.TripTime+1);

        // The pail.
        f.carrying=true; f.hand=new Batch(6,90,Stage.Packed);
        check(g.Room(Into.Van)==6 && g.Shoot(Into.Van,2)==2 && g.Shoot(Into.Van,99)==4 && f.hand.Empty && f.truckPacks==6 && g.Shoot(Into.Van,99)==0,"Paczki można wystrzelić do auta");
        f.hand=new Batch(4); f.Identify(ref f.hand);
        check(g.Shoot(Into.Van,99)==4 && f.truckRaw==4 && f.Valid(),"Surowe ziemniaki też");
        Drive(12+g.TripTime+1);

        // Contracts pay more, so the cargo drone keeps its share.
        g.TickContracts();
        f.owns[Farm.Cargo]=true;
        f.Put(new Batch(10,90,Stage.Packed));
        Drive(2);
        check(f.truckPacks==7 && f.DepotCount==3,"Kierowca zostawia dronowi paczki na umowę");

        // A new field farm can use the driver before the chip line is open.
        var early=new Farm {plots=Goods.Bare(),cash=rules.machines[Farm.Driver].cost,rawStock=new Batch(30)}.Bucket();
        early.Identify(ref early.rawStock);
        var e=new Business(early,rules);
        check(e.Purchase(Farm.Driver),"Kierowcę można mieć przed chipsownią");
        for(int i=0;i<400;i++) e.TickDriver(.1f);
        check(early.rawSold==20 && early.rawStock.count==10 && early.Valid(),"Przed chipsownią wozi wszystkie ziemniaki");

        var bad=Restore(f); bad.truckTrip=1;
        var over=Restore(f); over.truckPacks=500;
        var empty=new Farm {plots=Goods.Bare(),workshop=true,steps=6,truckPacks=1,truckValue=5}.Bucket();
        check(!bad.Valid() && !over.Valid() && !empty.Valid(),"Uszkodzony stan auta nie przechodzi kontroli");

        // Format 11 did not know the driver.
        var old=new Farm {plots=Goods.Bare(),version=11,workshop=true,steps=6,cash=70,land=6,sold=40,order=1,mission=25};
        old.owns[0]=old.owns[1]=old.owns[2]=old.owns[Farm.Triple]=old.owns[61]=true;
        old.dug=old.rawSold=old.fed=old.peelsSold=1000;
        foreach(int i in new[]{Farm.Rake,Farm.Sprinkler,Farm.Boots}) old.owns[i]=true;
        old.levels[Farm.Compost]=old.levels[Farm.Brand]=1;
        old.hopper=3; old.hopperGrades=270;
        var doc=JsonSerializer.SerializeToNode(old,Options).AsObject();
        foreach(string name in new[]{"truckPacks","truckRaw","truckValue","truckWait","truckTrip"}) doc.Remove(name);
        foreach(string name in new[]{"owns","extra","disabled"}) while(doc[name].AsArray().Count>62) doc[name].AsArray().RemoveAt(62);
        var now=doc.Deserialize<Farm>(Options);
        check(now.owns.Length==62 && now.Upgrade() && now.Upgrade() && now.Valid() && now.version==Farm.SaveVersion && now.cash==70 && now.hopper==3 &&
            !now.owns[61] && now.levels[Farm.Tuning]>0 && now.RowSize>=3 && !now.owns[Farm.Driver] && Campaign.At(now.mission).id==Farm.Pail && now.Rank(Farm.Pail)==1,"Zapis 0.3.0 zachowuje farmę, a kampania wskazuje taczkę");
    }
}
