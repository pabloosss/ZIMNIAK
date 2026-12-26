using Potato;
using System;
using System.Linq;
using System.Text.Json;

// The drone fleet, contracts with the town and potato peels.
static class DroneTests
{
    static readonly JsonSerializerOptions Options=new() {IncludeFields=true,IgnoreReadOnlyProperties=true};
    static Farm Restore(Farm f) => JsonSerializer.Deserialize<Farm>(JsonSerializer.Serialize(f,Options),Options);
    static Farm Open(int land=24) => new Farm {plots=Goods.Bare(),workshop=true,steps=6,land=land,cash=1000}.Bucket();

    public static void Run(Rules rules, Action<bool,string> check)
    {
        var top=new Farm {plots=Goods.Bare(),workshop=true,steps=6,land=24,cash=Farm.MaxCash}.Bucket();
        var boss=new Business(top,rules);
        boss.Purchase(Farm.Drone);
        while(boss.Improve(Farm.Drone)) {}
        for(int i=0;i<100;i++) { boss.Tick(.1f); boss.TickAgriculture(.1f,-1); }
        check(boss.Maxed(Farm.Drone) && top.Collectors==Farm.MaxCollectors && top.Valid(),"Na ostatnim poziomie dronów lata pięć, a gra działa dalej");

        Fleet(rules,check);
        Guard(rules,check);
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

    static void Guard(Rules rules, Action<bool,string> check)
    {
        // The player stands still and misses a mole. The guard brings a part of the prize.
        int Missed(int level,out Farm f,out Business g)
        {
            f=Open(); g=new Business(f,rules);
            if(level>0) { f.owns[Farm.Guard]=true; f.extra[Farm.Guard]=level-1; }
            f.rawSold=9;
            g.Begin(Chance.Giant);
            int cash=f.cash;
            bool early=false;
            for(int i=0;i<1300 && g.chance!=Chance.None;i++) { early|=g.GuardComes && g.ChanceLeft>7; g.Tick(.05f); }
            if(early || g.chance!=Chance.None) throw new Exception("Strażnik rusza za wcześnie");
            return f.cash-cash;
        }
        int prize=new Func<int>(() => { var f=Open(); f.rawSold=9; var g=new Business(f,rules); g.Begin(Chance.Giant); return g.ChancePrize; })();
        int none=Missed(0,out _,out var alone), some=Missed(1,out _,out var first), all=Missed(6,out var last,out var best);
        check(none==0 && alone.Rescued==0 && some==prize*50/100 && first.Rescued==1 && first.ChanceWon==some && all==prize && best.Rescued==1 && last.chances==0 && last.Valid(),
            "Dron strażnik łapie okazję, na którą gracz nie zdążył, i przynosi od połowy do całej nagrody");
        check(Farm.GuardShare(0)==0 && Enumerable.Range(0,rules.machines[Farm.Guard].max).All(i=>Farm.GuardShare(i+1)>Farm.GuardShare(i)),"Każdy poziom strażnika daje większą część nagrody");
        var rush=Open(); rush.owns[Farm.Guard]=true;
        var shop=new Business(rush,rules);
        shop.Begin(Chance.Rush);
        for(int i=0;i<800;i++) { if(shop.GuardComes) throw new Exception("Strażnik na zakupach"); shop.Tick(.05f); if(shop.chance==Chance.None) break; }
        check(shop.Rescued==0,"Szału zakupów strażnik nie rusza, bo tam sprzedaje gracz");
    }

    static void Town(Rules rules, Action<bool,string> check)
    {
        var f=new Farm {plots=Goods.Bare()}.Bucket();
        var g=new Business(f,rules);
        g.TickContracts();
        check(f.contracts.All(c=>c.Empty) && !g.ShipContract(0) && g.PacksFor(0)==0,"Przed otwarciem chipsowni miasto nie składa ofert");
        f=Open(); g=new Business(f,rules);
        g.TickContracts();
        check(f.contracts.All(c=>c.size>0) && f.contracts.Select(c=>c.client).Distinct().Count()==3 &&
            f.contracts[0].size==6 && f.contracts[2].size==12 && f.Valid(),"Trzech różnych klientów czeka na paczki");
        int reward=g.ContractReward(0);
        f.recipes[1]=f.recipes[2]=true;
        check(g.ContractReward(0)>reward,"Każdy przepis podnosi też zapłatę z miasta");
        reward=g.ContractReward(0);
        f.Put(new Batch(3,60,Stage.Packed) {flavor=1});
        f.Put(new Batch(1,60,Stage.Packed) {flavor=2});
        f.hand=new Batch(4,60,Stage.Packed);
        double market=f.PackPrice(rules,90)*6;
        int cash=f.cash;
        check(reward>market && g.PacksFor(0)==6 && g.ShipContract(0) && f.cash==cash+reward && f.contractsDone==1 && f.sold==6 && f.orderDone==6 &&
            f.hand.Empty && f.DepotCount==2 && f.contracts[0].size==8 && f.contracts[0].done==0 && f.Valid(),
            "Paczki każdego smaku ze zbiornika i skrzyni zamykają umowę drożej niż w skupie, a nadwyżka zostaje");
        g.ShipContract(0);
        check(f.contracts[0].done==2 && Restore(f).contracts[0].done==2,"Częściowa dostawa czeka na resztę także po wczytaniu");
        f.contracts[0].client=99;
        check(!f.Valid(),"Nieznany klient unieważnia zapis");

        f=Open(); g=new Business(f,rules);
        g.TickContracts();
        f.owns[Farm.Cargo]=f.owns[Farm.Courier]=true;
        f.recipes[1]=true;
        f.Put(new Batch(4,90,Stage.Packed));
        f.Put(new Batch(4,90,Stage.Packed) {flavor=1});
        g.TickDrones(rules.machines[Farm.Cargo].seconds);
        check(f.contracts[0].done==3 && f.DepotCount==5 && g.CargoFlights==1,"Dron dostawczy zabiera trzy paczki na poziomie 1");
        for(int i=0;i<6 && f.contractsDone==0;i++) g.TickDrones(rules.machines[Farm.Cargo].seconds);
        check(f.contractsDone==1 && f.DepotCount==2 && f.Valid(),"Potem bierze paczki innego smaku i kończy umowę");
        g.TickDrones(float.NaN); g.TickDrones(-1);
        check(f.DepotCount==2 && f.Valid(),"Błędny czas nie rusza drona");
    }

    static void Peels(Rules rules, Action<bool,string> check)
    {
        var f=Open();
        var g=new Business(f,rules);
        f.owns[0]=f.owns[1]=true;
        f.hand=new Batch(12);
        g.PourIn();
        g.Tick(20);
        check(f.Queue(2)>0 && f.peels==12,"Każdy obrany ziemniak zostawia obierkę");
        int cash=f.cash;
        check(g.TickTrade(5)==0 && g.TickTrade(1.1f)==Farm.PeelPrice && g.TickTrade(60)==0 && f.cash==cash+Farm.PeelPrice && f.peels==2 && f.peelsSold==10 && g.PeelSales==1 && f.Valid(),
            "Pełne worki obierek sprzedają się same, reszta czeka w beczce");
        f.peels=Farm.PeelLimit;
        f.hopper=1; f.hopperGrades=90; f.line.Clear();
        g.Tick(20);
        check(f.Queue(2)==1 && f.peels==Farm.PeelLimit && f.Valid(),"Pełna beczka nie blokuje obierania");
        f.peelTimer=float.NaN;
        check(!f.Valid(),"Uszkodzony zegar obierek nie przechodzi kontroli");
    }
}
