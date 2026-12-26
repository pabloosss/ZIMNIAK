using Potato;
using System;
using System.Text.Json;

static class DispatchTests
{
    public static void Run(Rules rules, Action<bool,string> check)
    {
        var options = new JsonSerializerOptions { IncludeFields = true, IgnoreReadOnlyProperties = true };
        string Save(Farm farm) => JsonSerializer.Serialize(farm, options);
        var f = new Farm {plots=Goods.Bare(),workshop=true,steps=6,land=24,cash=22, income=12, sold=16, day=3, carrying=false }.Bucket();
        var b = new Business(f, rules);
        f.hand = new Batch(2,90,Stage.Packed);
        f.grip = new Tuber { id=f.nextId++, grade=94 };
        string before = Save(f);
        check(b.DispatchQuote(out int count)==0 && count==0 && b.Dispatch()==0 && before==Save(f),
            "Wysyłka omija wiadro i dłoń");

        f.Put(new Batch(4,95,Stage.Packed));
        f.Put(new Batch(3,80,Stage.Packed));
        f.Put(new Batch(5,59,Stage.Packed));
        before = Save(f);
        int quote = b.DispatchQuote(out count);
        check(count==12 && quote==12*5+18 && before==Save(f),
            "Podgląd wysyłki wycenia średnią jakość i jedną premię za 12 paczek");
        check(b.Dispatch()==quote && f.income==12+quote && f.cash==22+quote && f.sold==28 &&
            f.todaySold==12 && f.DepotCount==0 && f.Valid(),
            "Jednorazowy odbiór całej skrzyni");
        check(b.Dispatch()==0 && f.hand.count==2 && f.grip.id==1 && f.cash==22+quote,
            "Powtórne naciśnięcie nie sprzedaje ponownie i nie rusza innych zapasów");
        f.carrying = true;
        check(b.Sell() && f.todaySold==14 && f.income==12+quote+2*6,
            "Sprzedaż ręczna po wysyłce nie dubluje premii");

        f.Put(new Batch(3,60,Stage.Packed));
        b.Tick(Farm.Day);
        check(f.day==4 && b.DispatchQuote(out count)==3*5 && count==3 && b.Dispatch()==3*5 && f.todaySold==3 && f.Valid(),
            "Nowy dzień zaczyna licznik sprzedaży od nowa, a cena zostaje taka sama");
        f.orderDone = 13;
        f.Put(new Batch(5,100,Stage.Packed));
        check(b.Dispatch()==5*7+31 && f.todaySold==8 && f.orderDone==0 && f.income==3*5+5*7+31,
            "Przekroczenie progu drugiego zamówienia nalicza większą nagrodę tylko raz");
    }
}
