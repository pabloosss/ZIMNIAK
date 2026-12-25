using Potato;
using System;
using System.Text.Json;

static class TradeTests
{
    public static void Run(Rules rules, Action<bool,string> check)
    {
        var f=new Farm {workshop=true,steps=6,land=3,cash=100000, todaySold=11, sold=11, orderDone=11, day=3 };
        var b=new Business(f,rules);
        check(b.Purchase(Farm.Courier) && b.CourierInterval==30,"Zwykły odbiór trwa 30 s");
        // The two bonuses come with later levels of the brand and the courier. Here they start alone.
        f.owns[Farm.Premium]=f.owns[Farm.Pallet]=true;
        foreach(int i in new[]{Farm.Surplus,Farm.Kiosk})
            check(b.Purchase(i) && f.Active(i) && !b.Purchase(i),rules.machines[i].label+" działa po jednym zakupie");
        int cash=f.cash;
        f.rawStock=new Batch(71);
        f.Identify(ref f.rawStock);
        f.hand=new Batch(7,97,Stage.Packed);
        f.grip=new Tuber { id=f.nextId++,grade=91 };
        check(b.TickTrade(11)==0 && b.ToggleDevice(Farm.Surplus) && b.TickTrade(55)==0 &&
            f.rawStock.count==71 && f.surplusTimer==11 && f.kioskTimer==0 && f.Valid(),
            "Wstrzymanie skupu zachowuje zegar i nie sprzedaje z innych pojemników");
        var json=new JsonSerializerOptions { IncludeFields=true, IgnoreReadOnlyProperties=true };
        f=JsonSerializer.Deserialize<Farm>(JsonSerializer.Serialize(f,json),json);
        b=new Business(f,rules);
        check(f.Valid() && !f.Active(Farm.Surplus) && b.ToggleDevice(Farm.Surplus) &&
            b.TickTrade(1)==10 && f.rawStock.count==61 && b.TickTrade(12)==1 && b.TickTrade(12)==0 &&
            f.rawStock.count==60 && f.rawStock.items[59].id==60 &&
            f.todaySold==11 && f.income==11 && f.cash==cash+11 && f.Valid(),
            "Po wczytaniu skup sprzedaje 10 i 1 szt., zostawia 60 oryginalnych bulw bez premii za paczki");

        // Day 3 lowers the price by 1 zł.
        check(f.Quote(rules)==7*7+18 && f.PackPrice(rules,94)==5 && f.PackPrice(rules,95)==7,"Dopłata za jakość działa od 95");
        f.extra[Farm.Premium]=1;
        check(f.PackPrice(rules,95)==8 && f.PackPrice(rules,94)==5,"Każdy stopień dopłaty to złotówka od jakości 95");
        f.extra[Farm.Premium]=0;

        f.recipes[1]=true;
        f.Put(new Batch(1,97,Stage.Packed));
        f.Put(new Batch(20,80,Stage.Packed) {flavor=1});
        cash=f.cash;
        check(b.TickTrade(4)==0 && b.TickTrade(1)==7+2+18 && f.todaySold==12 && f.Stored()==0 &&
            f.Stored(1)==20 && b.TickTrade(5)==0 && b.KioskSales==1,
            "Automat sprzedaje pojedynczą paczkę, zalicza zamówienie i zostawia paletę");
        f.extra[Farm.Courier]=5;
        int pallet=b.DispatchQuote(out _);
        check(b.DispatchQuote(out int count)==(int)Math.Round(20*f.PackPrice(rules,80,1))+10+31 && count==20 && b.PalletsSent==0 &&
            b.CourierInterval==15 && b.TickCourier(14)==0 && b.TickCourier(1)==pallet &&
            b.PalletsSent==1 && f.DepotCount==0 && f.sold==32 && f.cash==cash+27+pallet,
            "Kurier z poziomem 6 przyjeżdża co 15 s, dolicza dopłatę za paletę i zamyka drugie zamówienie");
        check(f.grip.id==72 && f.hand.count==7 && f.Valid(),
            "Kurier i automat nie ruszają dłoni ani wiadra");

        f.Put(new Batch(41,95,Stage.Packed));
        int bulk=41*7+46;
        f.extra[Farm.Pallet]=2;
        check(b.DispatchQuote(out count)==bulk+60 && count==41 && b.Dispatch()==bulk+60 && b.PalletsSent==3 && b.Dispatch()==0,
            "Dwie pełne palety z 41 paczek i trzeci poziom dopłaty w jednej ręcznej wysyłce");
        f.Put(new Batch(20,95,Stage.Packed));
        check(b.ToggleDevice(Farm.Courier) && b.ToggleDevice(Farm.Kiosk) && b.TickTrade(5)==0 && b.ToggleDevice(Farm.Kiosk) &&
            b.TickTrade(5)==9 && f.Stored()==19 && f.Valid(),
            "Po zatrzymaniu kuriera automat może sprzedać paczkę z pełnej palety");
        f.kioskTimer=float.NaN;
        check(!f.Valid(),"Błędny licznik automatu uniemożliwia wczytanie uszkodzonego zapisu");
    }
}
