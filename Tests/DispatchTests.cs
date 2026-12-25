using Potato;
using System;
using System.Text.Json;

static class DispatchTests
{
    public static void Run(Rules rules, Action<bool,string> check)
    {
        var options = new JsonSerializerOptions { IncludeFields = true, IgnoreReadOnlyProperties = true };
        string Save(Farm farm) => JsonSerializer.Serialize(farm, options);
        var f = new Farm {workshop=true,land=3,cash=22, income=12, sold=16, day=3, carrying=false };
        var b = new Business(f, rules);
        f.hand = new Batch(2,90,Stage.Packed);
        f.grip = new Tuber { id=f.nextId++, grade=94 };
        f.owns[5] = true;
        f.slots[5].batch = new Batch(2,95,Stage.Packed);
        string before = Save(f);
        check(b.DispatchQuote(out int count)==0 && count==0 && b.Dispatch()==0 && before==Save(f),
            "Wysyłka omija wiadro, dłoń, i pakowarkę");

        f.Bin(0) = new Batch(4,95,Stage.Packed);
        f.Bin(1) = new Batch(3,80,Stage.Packed);
        f.Bin(2) = new Batch(5,59,Stage.Packed);
        before = Save(f);
        int quote = b.DispatchQuote(out count);
        check(count==12 && quote==4*6+3*5+5*2+18 && before==Save(f),
            "Podgląd wysyłki wycenia każdą jakość i jedną premię za 12 paczek");
        check(b.Dispatch()==quote && f.income==12+quote && f.cash==22+quote && f.sold==28 &&
            f.todaySold==12 && f.Stock(0).Empty && f.Stock(1).Empty && f.Stock(2).Empty && f.Valid(),
            "Jednorazowy odbiór wszystkich gotowych partii z S1, S2 i S3");
        check(b.Dispatch()==0 && f.hand.count==2 && f.grip.id==1 && f.slots[5].batch.count==2 && f.cash==22+quote,
            "Powtórne naciśnięcie nie sprzedaje ponownie i nie rusza innych zapasów");
        f.carrying = true;
        check(b.Sell() && f.todaySold==14 && f.income==12+quote+2*5,
            "Sprzedaż ręczna po wysyłce nie dubluje premii");

        f.Bin(0) = new Batch(3,100,Stage.Salted) { done=2 };
        f.Bin(1) = new Batch(4,90,Stage.Raw);
        f.Identify(ref f.Bin(1));
        int id = f.Stock(1).items[0].id;
        f.Bin(2) = new Batch(3,60,Stage.Packed);
        b.Tick(Farm.Day);
        check(f.day==4 && b.DispatchQuote(out count)==3*7 && count==3 && b.Dispatch()==3*7 &&
            f.todaySold==3 && f.Bin(0).done==2 && f.Stock(1).items[0].id==id && f.Valid(),
            "Nowy dzień zmienia cenę, ziemniaki i niedokończona praca zostają");
        f.orderDone = 13;
        f.Bin(2) = new Batch(5,100,Stage.Packed);
        check(b.Dispatch()==5*9+31 && f.todaySold==8 && f.orderDone==0 && f.income==3*7+5*9+31,
            "Przekroczenie progu drugiego zamówienia nalicza większą nagrodę tylko raz");
    }
}
