using Potato;
using System;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Nodes;

// Second ledger of the order chain, one packet at a time. Kept apart from Farm on purpose.
sealed class OrderBook
{
    int left=12, size=12, reward=18, step=13;
    public int Completed { get; private set; }
    public int Deliver(int packs)
    {
        int sum=0;
        for(;packs>0;packs--)
        {
            if(--left>0) continue;
            sum+=reward;
            Completed++;
            // 12, 18, 24... packets for 18, 31, 46, 63... zł, up to 120 for 558 zł.
            size=Math.Min(120,size+6);
            left=size;
            if(Completed>18) continue;
            reward+=step;
            step+=2;
        }
        return sum;
    }
}

static class GrowthTests
{
    static readonly JsonSerializerOptions Options=new() { IncludeFields=true, IgnoreReadOnlyProperties=true };
    static Farm Reload(Farm f) => JsonSerializer.Deserialize<Farm>(JsonSerializer.Serialize(f,Options),Options);

    public static void Run(Rules rules, Action<bool,string> check)
    {
        Orders(rules,check);
        Levels(rules,check);
        Flavors(rules,check);
        Away(rules,check);
        Stars(rules,check);
        Migration(rules,check);
        Damage(check);
    }

    static void Orders(Rules rules, Action<bool,string> check)
    {
        var f=new Farm {plots=Goods.Bare(),workshop=true,steps=6,land=24}.Bucket();
        var b=new Business(f,rules);
        var book=new OrderBook();
        bool same=true;
        // Lots of 1 to 20 packets, sold by hand across several days.
        for(int i=0;i<400;i++)
        {
            int count=1+i*7%20, bonus=book.Deliver(count);
            f.hand=new Batch(count,80,Stage.Packed);
            int price=count*((int)rules.products[6].price+1);
            same&=f.BonusAt(count)==bonus && f.Quote(rules)==price+bonus && b.Sell() && f.order==book.Completed;
            if(i%50==49) b.Tick(Farm.Day-1);
        }
        check(same && f.order>20 && f.day>5 && f.Valid(),"Seria zamówień zgadza się z niezależnym liczeniem paczka po paczce");
        f=new Farm {plots=Goods.Bare(),workshop=true,steps=6,land=24}.Bucket();
        check(f.BonusAt(11)==0 && f.BonusAt(12)==18 && f.BonusAt(29)==18 && f.BonusAt(30)==18+31,
            "Duża dostawa zamyka kilka zamówień naraz");
        f.levels[Farm.Orders]=2;
        check(f.OrderReward(0)==23 && f.OrderReward(1)==40,"Lepsze kontrakty podnoszą nagrody o 15% na poziom");
        check(Farm.OrderSize(500)==120 && f.OrderReward(5000)==f.OrderReward(18),"Wielkość i nagroda zamówienia mają górną granicę");
    }

    static void Levels(Rules rules, Action<bool,string> check)
    {
        int first=rules.levels[Farm.Brand].cost, second=(int)Math.Round(first*rules.levels[Farm.Brand].growth);
        var f=new Farm {plots=Goods.Bare(),workshop=true,steps=6,land=24,cash=first-1}.Bucket();
        var b=new Business(f,rules);
        check(!b.Raise(-1) && !b.Raise(Farm.LevelCount) && !b.Raise(Farm.Brand) && f.cash==first-1,"Poziom bez pieniędzy lub poza listą");
        f.cash=first+second;
        check(b.LevelCost(0)==first && b.Raise(0) && b.LevelCost(0)==second && b.Raise(0) && f.cash==0 &&
            f.expenses==first+second && f.levels[0]==2,"Każdy kolejny poziom kosztuje więcej");
        check(Math.Abs(f.PackPrice(rules,80)-6*1.16)<1e-9 && f.LotPrice(rules,new Batch(5,80,Stage.Packed))==35,
            "Marka podnosi cenę, a grosze zaokrągla się dopiero dla całej partii");
        for(int i=0;i<Farm.LevelCount;i++)
        {
            if(Farm.BundledLevel(i)) continue;
            while(f.levels[i]<rules.levels[i].max)
            {
                f.cash=Farm.MaxCash;
                if(!b.Raise(i)) throw new Exception("Poziom "+i);
            }
            f.cash=Farm.MaxCash;
            if(b.Raise(i) || f.cash!=Farm.MaxCash) throw new Exception("Poziom ponad limit "+i);
        }
        check(f.Valid() && Reload(f).levels.SequenceEqual(rules.levels.Select((l,i)=>Farm.BundledLevel(i)?0:l.max)),"Maksymalne poziomy przechodzą przez zapis");

        for(int s=0;s<Farm.Spots;s++)
        {
            int all=Farm.GearOf((Spot)s).Sum(i=>rules.machines[i].max)+Farm.LevelsOf((Spot)s).Sum(i=>rules.levels[i].max);
            if((Spot)s==Spot.Field) all+=Farm.Rows-1+Farm.Rows*Farm.FieldLevels;
            if((Spot)s==Spot.Price) all+=Farm.FlavorCount-1;
            check(all==Farm.LevelsIn((Spot)s),"Gwiazdki miejsca "+(Spot)s+" liczą wszystkie jego poziomy: "+all);
        }
        var plain=new Farm {plots=Goods.Bare(),land=24}.Bucket();
        double cheap=plain.PriceFactor;
        while(plain.SpotStarsOf(Spot.Field)==0) plain.levels[Farm.Compost]++;
        check(plain.Bought(Spot.Field)==Farm.LevelsFor(Spot.Field,1) && Math.Abs(plain.PriceFactor/cheap-1-Farm.StarBonus)<1e-9,"Gwiazdka miejsca podnosi wszystkie ceny o dwa procent");

        f=new Farm {plots=Goods.Bare(),workshop=true,steps=6,land=24,cash=1000}.Bucket();
        b=new Business(f,rules);
        float grow=f.GrowthTime, belt=f.BeltSpeed;
        b.Purchase(0);
        float rate=f.MachineRate(0);
        f.levels[Farm.Compost]=f.levels[Farm.Tuning]=5;
        f.owns[Farm.Sprinkler]=true;
        f.extra[Farm.Sprinkler]=8;
        check(Math.Abs(f.GrowthTime*(1+.05f*9+.1f*f.Rank(Farm.Greenhouse))-grow)<.001f && f.YieldOf(0)==Farm.BaseYield+5*Farm.SoilYield && Math.Abs(f.MachineRate(0)-rate)<.001f && Math.Abs(f.BeltSpeed-belt)<.001f && f.RowSize==Farm.RowAt(5),
            "Gleba daje więcej sztuk, zraszacze skracają wzrost, a linia dokłada ziemniaki do rzędu");
        f=new Farm {plots=Goods.Bare(),workshop=true,steps=6,land=24,cash=3000}.Bucket();
        b=new Business(f,rules);
        b.Purchase(0);
        f.levels[Farm.Tuning]=3;
        f.hand=new Batch(19);
        b.PourIn();
        b.Tick(20);
        check(f.powerBill==1 && f.energyRemainder==9 && !b.Raise(Farm.Grid) && f.Valid(),
            "Licznik prądu bierze złotówkę za każde dziesięć sztuk");
        f.cash=Farm.MaxCash;
        f.hand=new Batch(20,100,Stage.Packed);
        check(b.Sell() && f.cash==Farm.MaxCash && f.Valid(),"Saldo zatrzymuje się na limicie zamiast się przekręcić");
    }

    static void Flavors(Rules rules, Action<bool,string> check)
    {
        int recipe=rules.flavors[1].cost;
        var f=new Farm {plots=Goods.Bare(),workshop=true,steps=6,land=24,cash=recipe-1}.Bucket();
        var b=new Business(f,rules);
        check(!b.BuyRecipe(1) && !b.BuyRecipe(0) && !b.BuyRecipe(9) && !b.BuyRecipe(-1) && f.cash==recipe-1,"Przepis kosztuje, a solone każdy umie od początku");
        double salted=f.PackPrice(rules,90), chips=f.GoodsPrice(rules,Stage.Salted,90), fried=f.GoodsPrice(rules,Stage.Fried,90);
        f.cash=recipe+50;
        check(b.BuyRecipe(1) && !b.BuyRecipe(1) && f.cash==50 && Math.Abs(f.PackPrice(rules,90)-salted-rules.flavors[1].price)<1e-9 &&
            Math.Abs(f.GoodsPrice(rules,Stage.Salted,90)-chips-rules.flavors[1].price)<1e-9 && f.GoodsPrice(rules,Stage.Fried,90)==fried && f.Valid(),
            "Przepis kupuje się raz i drożeją wszystkie paczki, a chipsy bez przypraw nie");
        // Every recipe must pay for its own spices.
        bool pays=true;
        for(int i=2;i<Farm.FlavorCount;i++)
        {
            double price=f.PackPrice(rules,90), cost=b.PieceCost;
            f.cash=Farm.MaxCash;
            if(!b.BuyRecipe(i)) throw new Exception("Przepis "+i);
            pays&=f.PackPrice(rules,90)-price>b.PieceCost-cost;
        }
        check(pays && Math.Abs(f.PackPrice(rules,90)-salted-rules.flavors.Sum(x=>x.price))<1e-9 && f.Valid(),"Każdy przepis zarabia więcej, niż kosztują przyprawy");

        // The line makes every known flavour in turn, and all of them share the chest.
        f=new Farm {plots=Goods.Bare(),workshop=true,steps=6,land=24,cash=1000}.Bucket();
        b=new Business(f,rules);
        for(int i=0;i<Farm.Machines;i++) f.owns[i]=true;
        f.recipes[1]=f.recipes[3]=true;
        f.hopper=18; f.hopperGrades=18*90;
        for(int i=0;i<900;i++) b.Tick(.1f);
        check(f.DepotCount==18 && f.DepotKinds==3 && f.Stored(0)==6 && f.Stored(1)==6 && f.Stored(3)==6 && f.Stored(2)==0 && f.Valid(),
            "Taśma robi na zmianę każdy smak, który gracz zna");
        int cash=f.cash, quote=b.DispatchQuote(out int all);
        check(all==18 && b.TakePacks()+0*all==18-f.DepotCount && Reload(f).Valid(),"Paczki różnych smaków mieszczą się razem w zbiorniku");
        while(!f.hand.Empty) b.PutGoods();
        check(f.DepotCount==18 && Math.Abs(b.DispatchQuote(out _)-quote)<=2 && b.Dispatch()>0 && f.cash>cash && f.Valid(),"Odłożone paczki są warte tyle samo");
        f.flavor=2;
        check(!f.Valid(),"Smak bez przepisu nie przechodzi kontroli");
    }

    static void Away(Rules rules, Action<bool,string> check)
    {
        var f=new Farm {plots=Goods.Bare(),workshop=true,steps=6,land=24,cash=100,autoRate=2,savedAt=1000}.Bucket();
        check(f.CollectAway(1000+3600)==0 && f.savedAt==4600,"Bez kuriera i automatu farma nie zarabia sama");
        f.owns[Farm.Courier]=true;
        check(f.CollectAway(4600+59)==0,"Krótka przerwa nie daje wypłaty");
        f.savedAt=1000;
        check(f.CollectAway(1000+3600)==720 && f.cash==820 && f.CollectAway(1000+3600)==0 && f.income==0,
            "Godzina nieobecności to 10% tempa, wypłacone raz");
        f.savedAt=1000;
        check(f.CollectAway(1000+100*3600)==2*3600*2/10,"Wypłata zatrzymuje się po dwóch godzinach");
        f.savedAt=90000;
        check(f.CollectAway(1000)==0 && f.savedAt==1000 && f.Valid(),"Cofnięty zegar komputera nic nie daje");
        f.levels[Farm.NightShift]=8;
        f.savedAt=1;
        check(f.CollectAway(1+100*3600)==36000,"Pełna nocna zmiana daje połowę tempa przez dziesięć godzin");

        f=new Farm {plots=Goods.Bare(),workshop=true,steps=6,land=24,cash=3000000}.Bucket();
        var b=new Business(f,rules);
        for(int i=0;i<18;i++) b.Purchase(i);
        b.Purchase(Farm.Tools);
        int from=0;
        for(int step=0;step<8*1200;step++)
        {
            if(step==8*600) from=f.cash;
            b.Tick(.125f);
            if(step%16==0) b.WorkerAction(b.WorkerTarget());
            b.TickIntake(.125f);
            b.TickCourier(.125f);
        }
        float real=(f.cash-from)/600f;
        check(real>0 && Math.Abs(f.autoRate-real)<real*.5f,"Zmierzone tempo odpowiada prawdziwemu zarobkowi linii");
        float before=f.autoRate;
        f.disabled[Farm.Courier]=true;
        for(int i=0;i<8*600;i++) b.Tick(.125f);
        check(f.autoRate<before*.05f,"Po zatrzymaniu sprzedaży tempo spada do zera");
    }

    static void Stars(Rules rules, Action<bool,string> check)
    {
        var f=new Farm {plots=Goods.Bare(),workshop=true,steps=6,land=24,earned=Farm.StarIncome-1,stars=2}.Bucket();
        check(f.StarsAvailable==0,"Za wcześnie na złotego ziemniaka");
        f.earned=Farm.StarIncome*27;
        var next=f.Successor();
        check(f.StarsAvailable==3 && next.stars==5 && next.cash==5+250 && next.earned==0 && next.Valid() &&
            !next.owns.Any(x=>x) && next.sold==0,"Nowa farma zachowuje tylko złote ziemniaki i kapitał startowy");
        check(Math.Abs(next.PackPrice(rules,80)-6*1.5)<1e-9 && next.OrderReward(0)==27,"Pięć złotych ziemniaków daje +50% do cen i nagród");
    }

    static void Migration(Rules rules, Action<bool,string> check)
    {
        var old=new Farm {plots=Goods.Bare(),workshop=true,steps=6,land=6,version=6,cash=321,sold=40,todaySold=7,day=4};
        old.owns[0]=true;
        old.bins=new[]{default,new Batch(9,92,Stage.Packed),default};
        var doc=JsonSerializer.SerializeToNode(old,Options).AsObject();
        foreach(string name in new[]{"levels","recipes","flavor","order","orderDone","stars","earned","autoRate","savedAt"})
            if(!doc.Remove(name)) throw new Exception("Brak pola "+name);
        foreach(var bin in doc["bins"].AsArray()) bin.AsObject().Remove("flavor");
        var f=doc.Deserialize<Farm>(Options);
        check(f.Upgrade() && f.version==Farm.SaveVersion && f.cash==321 && f.sold==40 && f.owns[0] &&
            f.Stored()==9 && f.outFlavor==0 && f.order==1 && f.orderDone==0 && f.earned==240 &&
            f.levels.Where((x,i)=>i!=Farm.Tuning).All(x=>x==0) && f.recipes[0] && f.Valid(),"Zapis w formacie 6 zachowuje farmę i zaczyna serię od drugiego zamówienia");
        check(Reload(f).Upgrade() && f.CollectAway(5000000)==0,"Pierwsze wczytanie starego zapisu nie wypłaca zaległości");
        old.sold=8;
        doc["sold"]=8;
        f=doc.Deserialize<Farm>(Options);
        check(f.Upgrade() && f.order==0 && f.orderDone==8,"Rozpoczęte pierwsze zamówienie przechodzi do nowej wersji");
    }

    static void Damage(Action<bool,string> check)
    {
        Action<Farm>[] faults={f=>f.levels=null,f=>f.levels[2]=-1,f=>f.recipes[0]=false,f=>f.flavor=3,f=>f.flavor=-1,
            f=>f.orderDone=12,f=>f.order=-1,f=>f.stars=-1,f=>f.earned=double.NaN,f=>f.autoRate=float.NaN,
            f=>f.savedAt=-1,f=>f.land=0,f=>f.land=Farm.MaxBeds+1,f=>f.mission=-1,f=>f.mission=Campaign.Count+1,f=>f.extra=null,
            f=>f.extra[0]=1,f=>f.owns[Farm.Boots]=(f.extra[Farm.Boots]=-1)<0,f=>f.owns[16]=true,f=>f.plots[24].soil=Soil.Growing,f=>f.land=25,f=>f.fieldLevels[0]=6,f=>f.fieldLevels[1]=1,f=>f.fieldLevels=null,f=>f.plots[0].cut=1,f=>f.plots[0].picked=3,f=>f.hand=new Batch(2,90,Stage.Packed){flavor=7},f=>f.hand=new Batch(2,90,Stage.Fried){flavor=1},
            f=>f.hopper=5,f=>f.outCount=251,f=>f.momentum=float.NaN,f=>f.work=null,f=>f.groszy=100,f=>f.line=null,
            f=>f.line.Add(new Row {count=1,quality=90,at=3}),f=>f.line.Add(new Row {count=9,quality=90}),
            f=>{ f.line.Add(new Row {count=1,quality=90,at=.5f}); f.line.Add(new Row {count=1,quality=90,at=.45f}); }};
        check(faults.All(fault=>{ var f=new Farm {plots=Goods.Bare(),workshop=true,steps=6,land=24}.Bucket(); fault(f); return !f.Valid(); }),"Uszkodzone dane rozwoju nie przechodzą walidacji");
    }
}
