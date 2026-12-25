using Potato;
using System;
using System.Text.Json;

static class TradeTests
{
    public static void Run(Rules rules, Action<bool,string> check)
    {
        var f=new Farm {plots=Goods.Bare(),workshop=true,steps=6,land=6,cash=100000, todaySold=11, sold=11, orderDone=11, day=3 }.Bucket();
        var b=new Business(f,rules);
        check(b.Purchase(Farm.Courier) && b.CourierInterval==30,"Zwykły odbiór trwa 30 s");
        // The two bonuses come with later levels of the brand and the courier. Here they start alone.
        f.owns[Farm.Premium]=f.owns[Farm.Pallet]=true;
        check(b.Purchase(Farm.Surplus) && f.Active(Farm.Surplus) && !b.Purchase(Farm.Surplus),rules.machines[Farm.Surplus].label+" działa po jednym zakupie");
        int cash=f.cash;
        f.rawStock=new Batch(71);
        f.Identify(ref f.rawStock);
        f.hand=new Batch(7,97,Stage.Packed);
        f.grip=new Tuber { id=f.nextId++,grade=91 };
        check(b.TickTrade(11)==0 && f.rawStock.count==71 && f.surplusTimer==11 && f.Valid(),"Skup czeka na swoją porę");
        var json=new JsonSerializerOptions { IncludeFields=true, IgnoreReadOnlyProperties=true };
        f=JsonSerializer.Deserialize<Farm>(JsonSerializer.Serialize(f,json),json);
        b=new Business(f,rules);
        check(f.Valid() && b.TickTrade(1)==10 && f.rawStock.count==61 && b.TickTrade(12)==1 && b.TickTrade(12)==0 &&
            f.rawStock.count==60 && f.rawStock.items[59].id==60 &&
            f.todaySold==11 && f.income==11 && f.cash==cash+11 && f.Valid(),
            "Po wczytaniu skup sprzedaje 10 i 1 szt., zostawia 60 oryginalnych bulw bez premii za paczki");

        // The price of packs is the same every day.
        check(f.Quote(rules)==7*8+18 && f.PackPrice(rules,94)==6 && f.PackPrice(rules,95)==8,"Dopłata za jakość działa od 95");
        f.extra[Farm.Premium]=1;
        check(f.PackPrice(rules,95)==9 && f.PackPrice(rules,94)==6,"Każdy stopień dopłaty to złotówka od jakości 95");
        f.extra[Farm.Premium]=0;

        f.recipes[1]=true;
        f.Put(new Batch(20,80,Stage.Packed) {flavor=1});
        cash=f.cash;
        f.extra[Farm.Courier]=5;
        int pallet=b.DispatchQuote(out _);
        check(b.DispatchQuote(out int count)==(int)Math.Round(20*f.PackPrice(rules,80))+10+18+31 && count==20 && b.PalletsSent==0 &&
            b.CourierInterval==15 && b.TickCourier(14)==0 && b.TickCourier(1)==pallet &&
            b.PalletsSent==1 && f.DepotCount==0 && f.sold==31 && f.cash==cash+pallet,
            "Kurier z poziomem 6 przyjeżdża co 15 s, dolicza dopłatę za paletę i zamyka dwa zamówienia");
        check(f.grip.id==72 && f.hand.count==7 && f.Valid(),"Kurier nie rusza dłoni ani zbiornika");

        f.Put(new Batch(41,95,Stage.Packed));
        int bulk=(int)Math.Round(41*f.PackPrice(rules,95))+f.BonusAt(41);
        f.extra[Farm.Pallet]=2;
        check(b.DispatchQuote(out count)==bulk+60 && count==41 && b.Dispatch()==bulk+60 && b.PalletsSent==3 && b.Dispatch()==0,
            "Dwie pełne palety z 41 paczek i trzeci poziom dopłaty w jednej ręcznej wysyłce");
        f.surplusTimer=float.NaN;
        check(!f.Valid(),"Błędny licznik skupu uniemożliwia wczytanie uszkodzonego zapisu");
    }
}
