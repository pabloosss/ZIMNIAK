using Potato;
using System;
using System.Text.Json;

static class TradeTests
{
    public static void Run(Rules rules, Action<bool,string> check)
    {
        var f=new Farm { cash=9000, todaySold=11, sold=11, day=3 };
        var b=new Business(f,rules);
        check(!b.Purchase(Farm.Express) && b.Purchase(Farm.Courier) && b.CourierInterval==30,
            "Ekspres wymaga kuriera, zwykły odbiór trwa 30 s");
        for(int i=Farm.Surplus;i<=Farm.Kiosk;i++)
            check(b.Purchase(i) && f.Active(i) && !b.Purchase(i),rules.machines[i].label+" działa po jednym zakupie");
        int cash=f.cash;
        f.rawStock=new Batch(71);
        f.washedStock=new Batch(7,88,Stage.Washed);
        f.Identify(ref f.rawStock);
        f.Identify(ref f.washedStock);
        f.hand=new Batch(7,97,Stage.Packed);
        f.grip=new Tuber { id=f.nextId++,grade=91 };
        f.crate=new Batch(11,95,Stage.Packed);
        f.Bin(3)=new Batch(5,85,Stage.Packed);
        f.Bin(5)=new Batch(9,88,Stage.Packed);
        f.rack=new Batch(3,85,Stage.Salted) { done=1 };
        check(b.TickTrade(11)==0 && b.ToggleDevice(Farm.Surplus) && b.TickTrade(55)==0 &&
            f.rawStock.count==71 && f.surplusTimer==11 && f.kioskTimer==0 && f.Valid(),
            "Wstrzymanie skupu zachowuje zegar i nie sprzedaje z innych pojemników");
        var json=new JsonSerializerOptions { IncludeFields=true, IgnoreReadOnlyProperties=true };
        f=JsonSerializer.Deserialize<Farm>(JsonSerializer.Serialize(f,json),json);
        b=new Business(f,rules);
        check(f.Valid() && !f.Active(Farm.Surplus) && b.ToggleDevice(Farm.Surplus) &&
            b.TickTrade(1)==20 && f.rawStock.count==61 && b.TickTrade(12)==2 && b.TickTrade(12)==0 &&
            f.rawStock.count==60 && f.rawStock.items[59].id==60 && f.washedStock.count==7 &&
            f.todaySold==11 && f.income==22 && f.cash==cash+22 && f.Valid(),
            "Po wczytaniu skup sprzedaje 10 i 1 szt., zostawia 60 oryginalnych bulw bez premii za paczki");

        check(f.Quote(rules)==7*9+18 && b.ToggleDevice(Farm.Premium) && f.Quote(rules)==7*8+18 &&
            b.ToggleDevice(Farm.Premium) && f.PackPrice(rules,94)==7 && f.PackPrice(rules,95)==9,
            "Certyfikat dolicza złotówkę od jakości 95 również w wycenie ręcznej");
        check(f.PackPrice(rules,59)==7 && b.ToggleDevice(Farm.Guarantee) && f.PackPrice(rules,59)==3 &&
            b.ToggleDevice(Farm.Guarantee),"Gwarancja chroni słabsze paczki i daje się wyłączyć");

        f.Bin(2)=new Batch(1,97,Stage.Packed);
        f.Bin(4)=new Batch(20,50,Stage.Packed);
        check(b.TickTrade(4)==0 && b.TickTrade(1)==9+2+18 && f.todaySold==12 && f.Stock(2).Empty &&
            f.Stock(4).count==20 && b.TickTrade(5)==0 && b.KioskSales==1,
            "Automat sprzedaje pojedynczą paczkę z A2, zalicza zamówienie i zostawia paletę");
        check(b.DispatchQuote(out int count)==160 && count==20 && b.PalletsSent==0 &&
            b.CourierInterval==10 && b.TickCourier(9)==0 && b.TickCourier(1)==160 &&
            b.PalletsSent==1 && f.Stock(4).Empty && f.sold==32 && f.cash==cash+22+29+160,
            "Ekspres odbiera jedną paletę po 10 s bez ponownej premii dziennej");
        check(f.grip.id==79 && f.hand.count==7 && f.crate.count==11 && f.Stock(3).count==5 &&
            f.Stock(5).count==9 && f.rack.done==1 && f.Valid(),
            "Kurier i automat nie ruszają dłoni, wiadra, rzędu B ani rozpoczętej pracy");

        f.rack=new Batch(19,95,Stage.Packed);
        f.Bin(2)=new Batch(20,90,Stage.Packed);
        f.Bin(4)=new Batch(2,90,Stage.Packed);
        int bulk=19*9+22*7;
        check(b.ToggleDevice(Farm.Pallet) && b.DispatchQuote(out count)==bulk && count==41 &&
            b.ToggleDevice(Farm.Pallet) && b.Dispatch()==bulk+40 && b.PalletsSent==3 && b.Dispatch()==0,
            "Dwie pełne palety z 41 paczek w jednej ręcznej wysyłce z trzech półek");
        f.rack=new Batch(20,95,Stage.Packed);
        check(b.ToggleDevice(Farm.Express) && b.CourierInterval==30 && b.ToggleDevice(Farm.Courier) &&
            b.ToggleDevice(Farm.Kiosk) && b.TickTrade(5)==0 && b.ToggleDevice(Farm.Kiosk) &&
            b.TickTrade(5)==11 && f.rack.count==19 && f.Valid(),
            "Po zatrzymaniu kuriera automat może sprzedać paczkę z pełnej palety");
        f.kioskTimer=float.NaN;
        check(!f.Valid(),"Błędny licznik automatu uniemożliwia wczytanie uszkodzonego zapisu");
    }
}
