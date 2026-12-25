using Potato;
using System;
using System.Text.Json;

static class WarehouseTests
{
    static readonly JsonSerializerOptions Options = new() { IncludeFields = true, IgnoreReadOnlyProperties = true };

    static string Save(Farm f) => JsonSerializer.Serialize(f, Options);
    static Farm Restore(Farm f) => JsonSerializer.Deserialize<Farm>(Save(f), Options);

    public static void Run(Rules rules, Action<bool,string> check)
    {
        Farm f = new Farm {workshop=true,steps=6,land=3,version=1, rack=new Batch(3,90,Stage.Washed), crate=new Batch(4) };
        check(f.Upgrade() && f.version==Farm.SaveVersion && f.Stock(0).items.Length==3 &&
            f.Stock(1).items.Length==4 && f.nextId==8, "Stary magazyn zachowuje oba pojemniki");
        f.version=2;
        f.rack=f.Stock(0);
        f.crate=f.Stock(1);
        f.bins=null;
        f.grip=new Tuber { id=f.nextId++, grade=97 };
        f.loose.Add(new Loose { item=new Tuber { id=f.nextId++, grade=91 }, y=.6f, vx=.8f });
        f.rack.done=1;
        var legacy=JsonSerializer.SerializeToNode(f,Options).AsObject();
        legacy.Remove("shelves");
        f=legacy.Deserialize<Farm>(Options);
        check(f.Upgrade() && f.Upgrade() && f.version==Farm.SaveVersion && f.Stock(0).done==0 && f.Stock(0).stage==Stage.Raw &&
            f.Stock(1).items[0].id==4 && f.grip.id==8 && f.loose[0].item.id==9 &&
            f.nextId==10 && f.Stock(2).Empty, "Migracja wersji 2 zachowuje numery, a rozpoczęta partia wraca do surowych");
        var b=new Business(f,rules);
        string before=Save(f);
        check(!b.Deposit(-1) && !b.Retrieve(6) && !b.StoreLoose(6,9) &&
            b.CanStoreLoose(2,9) && b.CanDeposit(2) && !b.CanRetrieve(0) && before==Save(f),
            "Podpowiedzi i błędne cele nie zmieniają zapisu");
        f.carrying=false;
        check(b.Deposit(2) && f.Stock(2).items[0].id==8 && !f.grip.Present &&
            !b.Retrieve(2) && b.Retrieve(2,true) && f.grip.id==8 && f.Stock(2).Empty,
            "Odłożenie i podniesienie sztuki bez wiadra");
        // Fill to the new capacity while preserving the original four and their IDs.
        f.hand=new Batch(15,90);
        f.Identify(ref f.hand);
        f.carrying=true;
        var last=f.grip; f.grip=default;
        check(b.Deposit(1) && f.Stock(1).count==19,"Połączenie dwóch zbiorów w skrzyni");
        f.grip=last;
        check(b.Deposit(1) && f.Stock(1).count==Farm.Capacity && f.Stock(1).quality==90 &&
            !b.StoreLoose(1,9) && b.Find(9)!=null, "Pełna skrzynia nie zabiera rzuconej sztuki");
        check(b.StoreLoose(2,9) && !b.StoreLoose(3,9) &&
            f.Stock(2).items[0].id==9 && f.loose.Count==0 && f.Valid(),
            "Jednorazowy odbiór rzutu przez zgodny pojemnik");
        f.carrying=true;
        check(b.Retrieve(1) && !b.Deposit(2) && !b.Retrieve(2) &&
            f.hand.count==Farm.Capacity && f.Stock(2).count==1, "Brak miejsca blokuje całą operację");
        check(b.Deposit(1,true) && f.Stock(1).items[0].id==8 && f.hand.count==19 &&
            f.hand.quality==90 && b.Retrieve(2) && f.hand.quality==90,
            "Podział i łączenie przelicza ocenę z indywidualnych bulw");
        f.Bin(2)=new Batch(4,95,Stage.Packed);
        before=Save(f);
        check(!b.Deposit(2) && !b.Deposit(2,true) && !b.Retrieve(2) && before==Save(f),"Ziemniaki nie mieszają się z paczkami");
        f.Bin(0)=f.hand;
        check(!f.Valid(), "Wykrycie powielonej sztuki także na nowych półkach");
        f.bins=new Batch[2];
        check(!f.Valid() && !b.Deposit(5), "Odrzucenie uszkodzonej liczby półek");
        f=new Farm {workshop=true,steps=6,hand=new Batch(6,100,Stage.Packed)};
        b=new Business(f,rules);
        f.Bin(0)=new Batch(4,80,Stage.Packed);
        f.Bin(1)=new Batch(4,80,Stage.Packed) {flavor=2};
        check(!b.CanDeposit(1) && b.Deposit(0) && f.Stock(0).count==10 && f.Stock(0).quality==92 && f.Valid(),
            "Paczki jednego smaku łączą się w skrzyni, a jakość jest średnią");

        // Packets have more room than potatoes, and every level of the shelf adds some.
        f=new Farm {workshop=true,steps=6,cash=100000,autoPack=true};
        b=new Business(f,rules);
        f.Bin(0)=new Batch(50,80,Stage.Packed);
        f.Bin(1)=new Batch(20,80,Stage.Packed) {flavor=1};
        f.Bin(2)=new Batch(20,80,Stage.Packed) {flavor=2};
        f.outCount=10; f.outGrades=800;
        f.owns[5]=true;
        check(f.RackLimit==50 && f.Valid() && b.TickDocks(5)<0 && b.PackBlocked,"Pełna skrzynia na 50 paczek zatrzymuje odbiór z taśmy");
        check(b.Purchase(Farm.Rack) && f.RackLimit==100,"Pierwszy poziom regału podwaja miejsce");
        for(int i=0;i<200;i++) b.TickDocks(.1f);
        check(f.Stock(0).count==60 && f.outCount==0 && f.GoodsStored==100 && f.Valid(),"Po ulepszeniu taśma rusza dalej");
        check(b.Improve(Farm.Rack) && f.RackLimit==150,"Każdy kolejny poziom dodaje tyle samo");
        f.carrying=true;
        check(b.CanRetrieve(0) && b.Retrieve(0) && f.hand.count==Farm.Capacity && f.Stock(0).count==40 && !b.CanRetrieve(0) && f.Valid(),
            "Z dużej skrzyni bierze się tyle, ile wejdzie do wiadra");
        check(b.Deposit(0) && f.Stock(0).count==60 && f.hand.Empty && f.Valid(),"Odłożenie ponad 20 paczek do jednej skrzyni");
        f.Bin(0)=new Batch(151,80,Stage.Packed);
        check(!f.Valid(),"Za dużo paczek w skrzyni nie przechodzi kontroli");
        f.Bin(0)=new Batch(21,80);
        check(!f.Valid(),"Nieobranych ziemniaków nadal mieści się 20");

        f=new Farm {workshop=true,steps=6,land=3};
        b=new Business(f,rules);
        f.owns[Farm.Worker]=true;
        f.plots[0].soil=Soil.Ripe;
        f.hand=new Batch(3,95,Stage.Packed);
        check(b.WorkerAction(0) && b.Deposit(1) && BarrowTests.Unloads(b,Farm.StoreJob) &&
            f.rawStock.count==4 && f.Stock(1).stage==Stage.Packed,
            "Maja omija regał i zanosi plon do magazynu polowego");
        check(!b.Retrieve(1,true) && b.Retrieve(1) && f.hand.stage==Stage.Packed && f.Valid(),
            "Paczki w skrzyni pozostają do dyspozycji gracza");
        check(b.Deposit(0) && b.FromCellar()==4 && b.Withdraw() && b.Deposit(2) &&
            f.hand.count==3 && f.Stock(2).count==1 && f.grip.id==0,
            "Najpierw odkłada się sztukę z dłoni");
        check(b.Deposit(2) && f.Stock(2).count==4 && f.hand.Empty &&
            b.Retrieve(0) && f.hand.quality==95 && b.Sell() && f.sold==3 && f.Valid(),
            "Scalenie plonu i sprzedaż paczek z magazynu");

        // Replay mixed inputs with intermittent reloads. Every transfer must preserve
        // all 25 unique IDs, their grades, and the original source on a blocked action.
        f=new Farm {workshop=true,steps=6,land=3};
        b=new Business(f,rules);
        for(int i=0;i<3;i++)
        {
            f.hand=new Batch(i==2?5:10,90+i);
            if(!b.Deposit(i)) throw new Exception("Nieudane przygotowanie magazynu");
        }
        var random=new Random(624);
        for(int n=0;n<2000;n++)
        {
            int bin=random.Next(Farm.StockCount);
            bool single=random.Next(2)==0, take=random.Next(2)==0;
            bool allowed=take?b.CanRetrieve(bin,single):b.CanDeposit(bin,single);
            string original=allowed?null:Save(f);
            bool moved=take?b.Retrieve(bin,single):b.Deposit(bin,single);
            if(allowed!=moved || (!moved && Save(f)!=original)) throw new Exception("Niezgodna operacja "+n);
            if(n%43==0) { f=Restore(f); b=new Business(f,rules); }
            int amount=f.hand.count+(f.grip.Present?1:0);
            for(int i=0;i<Farm.StockCount;i++) amount+=f.Stock(i).count;
            if(amount!=25 || f.nextId!=26 || !f.Valid()) throw new Exception("Błąd bilansu w kroku "+n);
        }
        check(f.Valid(), "2000 losowych operacji i powrotów do zapisu bez utraty sztuk");

        f=new Farm {workshop=true,steps=6,land=3,cash=1200};
        b=new Business(f,rules);
        check(!b.ToggleDock(0) && !b.ToggleDock(1) && !f.autoPack && !f.autoWash,
            "Bez pakowarki nie ma odbioru towaru");
        check(b.Purchase(5) && b.ToggleDock(0) && !b.ToggleDock(1) && f.autoPack && f.Valid(),
            "Jeden regał i jeden przełącznik");
        f=Restore(f); b=new Business(f,rules);
        for(int i=0;i<3;i++)
        {
            f.outCount=3+i; f.outGrades=(92+i)*(3+i); f.outFlavor=i;
            if(i!=0 && b.TickDocks(.4f)!=-1) throw new Exception("Brak odstępu między paczkami");
            check(b.TickDocks(.11f)==i && f.Stock(i).count==3+i && f.Stock(i).quality==92+i && f.Valid(),
                "Odbiór paczek do skrzyni S"+(i+1));
        }
        f.outCount=4; f.outGrades=396; f.outFlavor=3;
        before=Save(f);
        check(b.TickDocks(1)==-1 && before==Save(f) && f.outCount==4 && b.PackBlocked,"Regał z innymi smakami zatrzymuje taśmę");
        check(b.Retrieve(1) && b.TickDocks(.01f)==1 && f.Stock(1).count==4 && f.hand.quality==93 &&
            f.outCount==0 && f.Valid(),"Po odbiorze ze środkowej skrzyni dojeżdża kolejna partia");
        check(b.ToggleDock(0) && !f.autoPack && f.Valid(),"Wstrzymanie odbioru zachowuje towar");
    }
}
