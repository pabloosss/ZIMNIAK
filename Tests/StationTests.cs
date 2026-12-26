using Potato;
using System;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Nodes;

// The line built one machine at a time and goods of every stage on their way to a customer.
static class StationTests
{
    static readonly JsonSerializerOptions Options=new() { IncludeFields=true, IgnoreReadOnlyProperties=true };
    static Farm Restore(Farm f) => JsonSerializer.Deserialize<Farm>(JsonSerializer.Serialize(f,Options),Options);

    public static void Run(Rules rules, Action<bool,string> check)
    {
        var f=new Farm {plots=Goods.Bare(),land=24,cash=100000}.Bucket();
        var b=new Business(f,rules);
        void Crank(int rounds)
        {
            for(int i=0;i<rounds;i++)
            {
                b.Tick(.02f);
                for(int m=0;m<Farm.Machines;m++) if(f.Waiting(m) && f.work[m]<1) b.Turn(m,1);
            }
        }

        // Each machine is bought in turn. The product of the last one can be sold at once.
        bool grows=true, sells=true, whole=true;
        double last=f.RawPrice(rules,95);
        for(int step=1;step<=Farm.Machines;step++)
        {
            int cost=b.StationCost, cash=f.cash;
            double gain=b.StationGain;
            grows&=cost==rules.recipes[step-1].cost && (step==1?b.OpenWorkshop():b.BuildStation()) && f.steps==step && f.cash==cash-cost && f.workshop && f.Valid();
            double net=f.MadePrice(rules,95)-b.PieceCost;
            grows&=net>last && Math.Abs(net-last-gain)<1e-6;
            last=net;
            f.hand=new Batch(6,95);
            whole&=b.PourIn()==6;
            Crank(1500);
            whole&=f.outCount==6 && f.outStage==step && f.line.Count==0 && f.Valid() && Restore(f).Valid() && b.TakePacks()==6 && (int)f.hand.stage==step;
            int want=(int)Math.Round(f.GoodsPrice(rules,(Stage)step,f.hand.quality)*6,MidpointRounding.AwayFromZero), sold=f.sold, half=f.goodsSold;
            cash=f.cash;
            sells&=f.Quote(rules)==want && b.Sell() && f.cash==cash+want && f.sold==sold+(step==6?6:0) && f.goodsSold==half+(step==6?0:6) && f.Valid();
        }
        check(grows,"Każda kolejna maszyna podnosi zysk z jednego ziemniaka po odjęciu kosztów");
        check(whole && f.goodsSold==30,"Towar po każdej maszynie dojeżdża do skrzyni bez strat");
        check(sells && b.StationCost==0 && b.StationGain==0 && !b.BuildStation(),"Skup płaci za towar z każdego etapu, a siódmej maszyny nie ma");

        // Potatoes already past the new machine leave the belt as they are.
        f=new Farm {plots=Goods.Bare(),land=24,cash=1000,workshop=true,steps=1}.Bucket();
        b=new Business(f,rules);
        for(int i=0;i<2;i++) { f.hand=new Batch(15); b.PourIn(); }
        for(int i=0;i<3000 && (f.line.Count==0 || f.line[0].at<5);i++) { b.Tick(.02f); if(f.Waiting(0) && f.work[0]<1) b.Turn(0,1); }
        int riding=f.line.Where(r => r.at>Farm.Gate(1)).Sum(r => r.count), before=f.OnLine;
        check(riding>4 && b.BuildStation() && f.Valid() && f.Queue(1)<=f.line.Count,"Obieraczkę można dostawić przy pełnej taśmie");
        Crank(400);
        check(f.outStage==1 && f.outCount==riding && f.DepotKinds==2 && f.OnLine==before && f.Valid(),"Obrane ziemniaki trafiają do magazynu obok umytych");
        int washed=b.TakePacks();
        check(washed==riding && washed<20 && f.hand.stage==Stage.Washed && b.PreviewPacks()==0 && f.outStage==2 && b.Sell(),"Umyte odbiera się osobno");
        Crank(2500);
        check(f.outStage==2 && f.line.Count==0 && f.outCount==before-washed && f.peels==f.outCount && f.Valid(),"Reszta partii schodzi z taśmy obrana");

        // Requirements follow the machines.
        f=new Farm {plots=Goods.Bare(),cash=100000,workshop=true,steps=1}.Bucket();
        b=new Business(f,rules);
        check(b.MissingRequirement(0)=="" && b.MissingRequirement(1)=="Obieraczka" && b.MissingRequirement(Farm.Slices)=="Krajalnica" &&
            b.MissingRequirement(Farm.Cargo)=="Pakowarka" && !b.Purchase(1) && b.Purchase(0),"Silnik kupisz dopiero do maszyny, która już stoi");
        check(!b.BuyRecipe(1) && b.Raise(Farm.Brand) && !b.Raise(Farm.Orders),"Smaki czekają na solniczkę, a zamówienia na pakowarkę");
        b.TickContracts();
        check(f.contracts.All(c => c.Empty) && f.Valid(),"Miasto nie składa umów, póki nie ma paczek");
        f.steps=5;
        check(b.BuyRecipe(1) && f.Valid(),"Solniczka otwiera przepisy");

        // Goods of every kind in the chest, in the van and with the employees.
        f=new Farm {plots=Goods.Bare(),cash=200000,workshop=true,steps=3,land=24}.Bucket();
        b=new Business(f,rules);
        f.Put(new Batch(30,96,Stage.Washed));
        f.Put(new Batch(12,90,Stage.Sliced));
        f.hand=new Batch(8,90,Stage.Washed);
        check(f.Valid() && b.PutGoods()==8 && f.Stored(0,Stage.Washed)==38 && f.DepotCount==50,"Skrzynia trzyma każdy towar osobno");
        int kind=f.DepotLot(0).quality;
        double worth=Math.Round(f.GoodsPrice(rules,f.DepotLot(0).stage,f.DepotLot(0).quality)*f.DepotLot(0).count,MidpointRounding.AwayFromZero)+Math.Round(f.GoodsPrice(rules,f.DepotLot(1).stage,f.DepotLot(1).quality)*f.DepotLot(1).count,MidpointRounding.AwayFromZero);
        check(b.DispatchQuote(out int all)==(int)worth && all==50 && f.BonusAt(all)>0,"Wysyłka liczy różne towary, ale premia za zamówienie należy się tylko za paczki");
        b.Purchase(Farm.Driver);
        for(int i=0;i<20 && f.TruckFree>0;i++) b.TickDriver(.6f);
        double town=f.truckValue;
        check(f.truckHalf==f.TruckLoad && f.truckPacks==0 && f.Valid() && Restore(f).Valid() && Math.Abs(town-1.2*f.GoodsPrice(rules,Stage.Washed,kind)*f.TruckLoad)<1e-6,"Kierowca wozi też towar przed pakowaniem");
        int shipped=f.goodsSold, load=f.TruckLoad;
        for(int i=0;i<200 && b.TownSales==0;i++) b.TickDriver(.5f);
        check(b.TownSales==1 && f.goodsSold==shipped+load && f.sold==0 && f.orderDone==0,"Sprzedaż w mieście nie zalicza zamówienia na paczki");

        // Fields added in format 14 are missing from older saves.
        var old=new Farm {plots=Goods.Bare(),version=13,workshop=true,land=6,cash=77,hopper=3,hopperGrades=270,outCount=5,outGrades=450};
        old.line.Add(new Row {stage=Stage.Washed,count=2,quality=90,at=4});
        old.bins=new[]{default,new Batch(9,90,Stage.Packed),default};
        var doc=JsonSerializer.SerializeToNode(old,Options).AsObject();
        foreach(string name in new[]{"steps","outStage","goodsSold","played","truckHalf"}) doc.Remove(name);
        f=doc.Deserialize<Farm>(Options);
        check(f.steps==0 && f.Upgrade() && f.steps==6 && f.FullLine && f.Outbox.stage==Stage.Packed && f.OnLine==19 && f.cash==77 && f.version==Farm.SaveVersion && f.Stored()==14,
            "Zapis w formacie 13 zachowuje całą linię i towar");
        old=new Farm {plots=Goods.Bare(),version=13,land=6,cash=12,dug=20,rawSold=20,sown=3};
        doc=JsonSerializer.SerializeToNode(old,Options).AsObject();
        doc.Remove("steps");
        f=doc.Deserialize<Farm>(Options);
        check(f.Upgrade() && f.steps==0 && !f.workshop && Campaign.At(f.mission).chapter==0,"Zapis sprzed otwarcia garażu dalej zaczyna od ziemniaków");
        var broken=new Action<Farm>[] {
            x => x.steps=7, x => x.steps=0, x => x.workshop=false, x => x.goodsSold=-1, x => x.played=double.NaN, x => x.truckHalf=-1, x => x.outStage=-1,
            x => x.line.Add(new Row {stage=Stage.Peeled,count=2,quality=90,at=5}), x => x.owns[1]=true, x => x.sold=4, x => x.flavor=1
        };
        bool refused=broken.All(spoil =>
        {
            var x=new Farm {plots=Goods.Bare(),workshop=true,steps=1,outCount=2,outGrades=180,outStage=1}.Bucket();
            bool good=x.Valid();
            spoil(x);
            return good && !x.Valid();
        });
        check(refused,"Zapis z niemożliwym zestawem maszyn jest odrzucany");

        // The farm behind the title screen has to be as sound as a real one.
        f=Farm.Showcase(rules);
        bool sound=f.Valid();
        b=new Business(f,rules);
        for(int k=0;k<1200;k++) { b.Tick(.05f); b.TickIntake(.05f); b.TickTrade(.05f); }
        check(sound && f.Valid() && f.produced>=50 && f.FullLine,"Farma za ekranem tytułowym jest poprawna i pracuje");
    }
}
