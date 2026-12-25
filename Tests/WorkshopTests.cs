using Potato;
using System;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Nodes;

static class WorkshopTests
{
    static readonly JsonSerializerOptions Options=new() { IncludeFields=true, IgnoreReadOnlyProperties=true };

    public static void Run(Rules rules, Action<bool,string> check)
    {
        var f=new Farm{cash=100000};
        var b=new Business(f,rules);
        check(!f.workshop && f.Valid(),"Nowa gra zaczyna się z zamkniętą chipsownią");
        // The first stage must still offer something to buy, and nothing for the closed line.
        int open=0;
        for(int i=0;i<Farm.EquipmentCount;i++)
        {
            if(!Farm.ForSale(i)) continue;
            int need=Farm.StepNeeded(i);
            bool locked=need>0;
            if(locked && (b.MissingRequirement(i)!=(need==1?"Garaż":rules.recipes[need-1].station) || b.Purchase(i))) throw new Exception("Zakup przed otwarciem "+i);
            if(!locked && b.Purchase(i)) open++;
        }
        check(open==19 && f.Valid(),"Przed otwarciem działa sprzęt do pola i sprzedaży, a linia chipsów jest zablokowana");
        check(!b.Raise(Farm.Brand) && !b.Raise(Farm.Tuning) && !b.Raise(Farm.Grid) && !b.Raise(Farm.Orders) &&
            b.Raise(Farm.Compost) && b.Raise(Farm.NightShift) && !b.ChooseFlavor(0) && !b.ChooseFlavor(1),
            "Poziomy i smaki związane z paczkami czekają na chipsownię");
        f.hand=new Batch(5);
        check(b.PourIn()==0 && f.hand.count==5,"Lej nie działa przed otwarciem");

        check(f.Quote(rules)==5,"Zwykły ziemniak kosztuje złotówkę");
        f.hand=new Batch(5,95);
        check(f.Quote(rules)==7 && b.Sell() && f.sold==0 && f.orderDone==0,"Nawożone ziemniaki są warte o połowę więcej, a sprzedaż nie zalicza zamówienia");
        f.rawStock=new Batch(14);
        check(b.TickTrade(12)==10 && b.TickTrade(12)==4 && f.rawStock.Empty && f.SellsAlone,
            "Przed otwarciem skup nadwyżek sprzedaje cały magazyn");

        f=new Farm{cash=rules.workshop-1};
        b=new Business(f,rules);
        check(!b.OpenWorkshop(),"Za mało pieniędzy na chipsownię");
        f.cash=rules.workshop+300;
        check(b.OpenWorkshop() && !b.OpenWorkshop() && f.cash==300 && f.expenses==rules.workshop && b.Purchase(0) && f.Valid(),
            "Chipsownię kupuje się raz i odblokowuje myjkę");
        f=JsonSerializer.Deserialize<Farm>(JsonSerializer.Serialize(f,Options),Options);
        check(f.workshop && f.Upgrade(),"Otwarta chipsownia przechodzi przez zapis");

        // Chips must beat raw potatoes after all costs, at every grade that is not burnt and on every day.
        f=new Farm{workshop=true,steps=6};
        b=new Business(f,rules);
        check(Math.Abs(b.PieceCost-1.6)<1e-9,"Folia kosztuje 1 zł za paczkę, a olej i sól 60 groszy");
        bool better=true;
        for(f.day=1;f.day<=4;f.day++)
            for(int q=60;q<=100;q++) better&=f.PackPrice(rules,q)-b.PieceCost-.6>f.RawPrice(rules,q)*1.4;
        check(better,"Chipsy zostawiają więcej z każdego ziemniaka niż sprzedaż na surowo");

        f=new Farm{workshop=true,steps=6,land=3,stars=3,earned=15000};
        var next=f.Successor();
        check(!next.workshop && next.stars==4 && next.Valid() && Math.Abs(next.RawPrice(rules,90)-1.4)<1e-9,
            "Nowa farma znów zaczyna od ziemniaków, a złote ziemniaki podnoszą ich cenę");

        var old=new Farm{version=7,cash=44,sold=12,order=1,levels=new[]{2,0,0,0,0,0},workshop=true,steps=6};
        old.owns[2]=true;
        var doc=JsonSerializer.SerializeToNode(old,Options).AsObject();
        doc.Remove("workshop");
        doc.Remove("steps");
        f=doc.Deserialize<Farm>(Options);
        check(!f.workshop && f.Upgrade() && f.workshop && f.version==Farm.SaveVersion && f.cash==44 && f.owns[2] &&
            f.levels[0]==2 && f.order==1,"Zapis w formacie 7 zachowuje otwarty garaż i postęp");
        f=new Farm();
        f.owns[0]=true;
        check(!f.Valid(),"Automat bez chipsowni to uszkodzony zapis");
    }
}
