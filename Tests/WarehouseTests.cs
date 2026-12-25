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
        Farm f = new Farm {workshop=true,land=3,version=1, rack=new Batch(3,90,Stage.Washed), crate=new Batch(4) };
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
        check(f.Upgrade() && f.Upgrade() && f.version==Farm.SaveVersion && f.Stock(0).done==1 &&
            f.Stock(1).items[0].id==4 && f.grip.id==8 && f.loose[0].item.id==9 &&
            f.nextId==10 && f.Stock(2).Empty, "Migracja wersji 2 zachowuje numery i postęp");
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
        check(!b.StoreLoose(0,9) && b.StoreLoose(2,9) && !b.StoreLoose(3,9) &&
            f.Stock(2).items[0].id==9 && f.loose.Count==0 && f.Valid(),
            "Jednorazowy odbiór rzutu przez zgodny pojemnik");
        f.carrying=true;
        check(b.Retrieve(1) && !b.Deposit(2) && !b.Retrieve(2) &&
            f.hand.count==Farm.Capacity && f.Stock(2).count==1, "Brak miejsca blokuje całą operację");
        check(b.Deposit(1,true) && f.Stock(1).items[0].id==8 && f.hand.count==19 &&
            f.hand.quality==90 && b.Retrieve(2) && f.hand.quality==90,
            "Podział i łączenie przelicza ocenę z indywidualnych bulw");
        before=Save(f);
        check(!b.Deposit(0) && !b.Deposit(0,true) && !b.Retrieve(0,true) && before==Save(f),
            "Bez zamiany różnych produktów i dzielenia niedokończonej pracy");
        check(b.Deposit(2) && b.Retrieve(0) && f.hand.done==1 && b.Deposit(0) &&
            f.Stock(0).done==1 && f.Valid(), "Przeniesienie partii ze stanem obierania");
        f=Restore(f);
        b=new Business(f,rules);
        check(f.Valid() && b.Retrieve(0) && b.UseStation(1) && b.UseStation(1) &&
            f.hand.stage==Stage.Peeled && f.hand.items[0].id==1,
            "Dokończenie pracy po zmianie skrzyni i wczytaniu");
        f.Bin(0)=f.hand;
        check(!f.Valid(), "Wykrycie powielonej sztuki także na nowych półkach");
        f.bins=new Batch[2];
        check(!f.Valid() && !b.Deposit(5), "Odrzucenie uszkodzonej liczby półek");

        f=new Farm {workshop=true,land=3};
        b=new Business(f,rules);
        f.owns[Farm.Worker]=true; f.workerToCellar=false;
        f.plots[0].soil=Soil.Ripe;
        f.hand=new Batch(3,95,Stage.Packed);
        check(b.WorkerAction(0) && b.Deposit(1) && b.WorkerAction(Farm.StoreJob) &&
            f.rawStock.count==4 && f.Stock(1).stage==Stage.Packed,
            "Maja omija regał i zanosi plon do magazynu polowego");
        check(!b.Retrieve(1,true) && b.Retrieve(1) && f.hand.stage==Stage.Packed && f.Valid(),
            "Paczki w skrzyni pozostają do dyspozycji gracza");
        check(b.Deposit(0) && b.FromCellar(0)==4 && b.Withdraw() && b.Deposit(2) &&
            f.hand.count==3 && f.Stock(2).count==1 && f.grip.id==0,
            "Najpierw odkłada się sztukę z dłoni");
        check(b.Deposit(2) && f.Stock(2).count==4 && f.hand.Empty &&
            b.Retrieve(0) && f.hand.quality==95 && b.Sell() && f.sold==3 && f.Valid(),
            "Scalenie plonu i sprzedaż paczek z magazynu");

        // Replay mixed inputs with intermittent reloads. Every transfer must preserve
        // all 25 unique IDs, their grades, and the original source on a blocked action.
        f=new Farm {workshop=true,land=3};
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

        f=new Farm {workshop=true,land=3,cash=1200};
        b=new Business(f,rules);
        check(!b.ToggleDock(0) && !b.ToggleDock(1) && !f.autoPack && !f.autoWash,
            "Bez pakowarki nie ma odbioru towaru");
        check(b.Purchase(5) && b.ToggleDock(0) && !b.ToggleDock(1) && f.autoPack && f.Valid(),
            "Jeden regał i jeden przełącznik");
        f=Restore(f); b=new Business(f,rules);
        for(int i=0;i<3;i++)
        {
            f.slots[5].batch=new Batch(3+i,92+i,Stage.Packed);
            if(i!=0 && b.TickDocks(.6f)!=-1) throw new Exception("Brak odstępu między paczkami");
            check(b.TickDocks(.11f)==i && f.Stock(i).count==3+i && f.Stock(i).quality==92+i && f.Valid(),
                "Odbiór paczek do skrzyni S"+(i+1));
        }
        f.slots[5].batch=new Batch(4,99,Stage.Packed);
        before=Save(f);
        check(b.TickDocks(1)==-1 && before==Save(f) && f.slots[5].batch.count==4,"Pełny regał zatrzymuje pakowarkę");
        check(b.Retrieve(1) && b.TickDocks(.01f)==1 && f.Stock(1).count==4 && f.hand.quality==93 &&
            f.slots[5].batch.Empty && f.Valid(),"Po odbiorze ze środkowej skrzyni dojeżdża kolejna partia");
        check(b.ToggleDock(0) && !f.autoPack && f.Valid(),"Wstrzymanie odbioru zachowuje towar");
    }
}
