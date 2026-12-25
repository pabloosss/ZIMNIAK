using Potato;
using System;
using System.Linq;
using System.Text.Json;

static class CampaignTests
{
    static readonly JsonSerializerOptions Options=new() {IncludeFields=true,IgnoreReadOnlyProperties=true};
    static Farm Reload(Farm f) => JsonSerializer.Deserialize<Farm>(JsonSerializer.Serialize(f,Options),Options);

    public static void Run(Rules rules, Action<bool,string> check)
    {
        var f=new Farm();
        var b=new Business(f,rules);
        check(f.cash==5 && f.land==1 && f.Fields==1 && !f.owns.Any(x=>x) && !b.Field(1) && b.Advice().goal==Goal.Dig && f.Valid(),
            "Nowa gra to 5 zł, jedna grządka i pierwszy krok kampanii");
        for(int i=0;i<3;i++) b.Field(0);
        check(b.Field(0) && f.fed==1 && f.cash==3 && b.FinishMission()==null,"Nawożenie liczy się do późniejszej lekcji");
        b.Tick(23);
        b.Field(0);
        check(f.dug==5 && b.FinishMission().goal==Goal.Dig && f.cash==5 && b.FinishMission()==null && f.mission==1,
            "Pierwszy zbiór kończy pierwszy krok i wypłaca nagrodę raz");
        foreach(var p in f.loose.ToArray()) b.Pick(p.item.id,true);
        b.Sell();
        f=Reload(f); b=new Business(f,rules);
        check(f.rawSold==5 && b.FinishMission().goal==Goal.SellRaw && b.FinishMission().goal==Goal.Feed && f.mission==3 && f.Valid(),
            "Sprzedaż przechodzi przez zapis, a wcześniej wykonana lekcja zalicza się od razu");
        check(b.Advice().goal==Goal.Land && b.PriceOf(b.Advice())==10 && f.cash==5+7+2+2 && b.BuyLand() && f.cash==6 && f.land==2 &&
            b.Field(1) && b.LandCost==14 && !b.BuyLand(),"Pierwszy obchód wystarcza na drugą grządkę, a każda następna jest droższa");

        f=new Farm {cash=0};
        b=new Business(f,rules);
        check(f.Broke && b.OddJob() && !b.OddJob() && f.cash==3,"Bez pieniędzy na sadzeniaka zostaje praca przy dostawie");

        // Spend unlimited money strictly on the advice. Every step must be possible when it comes up.
        f=new Farm();
        b=new Business(f,rules);
        int steps=0, chapter=0;
        bool ordered=true, priced=true;
        while(f.mission<Campaign.Count)
        {
            var m=b.Advice();
            ordered&=m.chapter>=chapter;
            chapter=m.chapter;
            for(int n=0;n<200 && !f.Done(m);n++)
            {
                f.cash=Farm.MaxCash;
                int price=b.PriceOf(m), before=f.cash;
                bool ok=true;
                switch(m.goal)
                {
                    case Goal.Dig: f.dug++; break;
                    case Goal.SellRaw: f.hand=new Batch(1); ok=b.Sell(); break;
                    case Goal.Feed: f.fed++; break;
                    case Goal.Land: ok=b.BuyLand(); break;
                    case Goal.Buy: ok=f.owns[m.id]?b.Improve(m.id):b.Purchase(m.id); break;
                    case Goal.Raise: ok=b.Raise(m.id); break;
                    case Goal.Workshop: ok=b.OpenWorkshop(); break;
                    case Goal.Station: ok=b.BuildStation(); break;
                    case Goal.Goods: f.hand=new Batch(2,90,Stage.Washed); ok=b.Sell(); break;
                    case Goal.SellPacks: case Goal.Order: f.hand=new Batch(20,90,Stage.Packed); ok=b.Sell(); break;
                    case Goal.Recipe: ok=b.ChooseFlavor(m.id); break;
                    case Goal.Star: f.stars=1; break;
                    case Goal.Peels: f.peels=30; ok=b.SellPeels(); break;
                    case Goal.Brush:
                        ok=f.PestsAround;
                        f.plots[0]=new Plot {soil=Soil.Wet,pests=Farm.Swarm};
                        ok&=b.Brush(0);
                        break;
                    case Goal.Contract:
                        b.TickContracts(.1f);
                        f.bins[0]=new Batch(20,90,Stage.Packed) {flavor=f.contracts[0].flavor};
                        ok=b.ShipContract(0);
                        f.bins[0]=default;
                        break;
                }
                if(!ok) throw new Exception("Krok kampanii niemożliwy do wykonania "+f.mission+" "+m.goal+" "+m.id);
                if(m.Paid) priced&=price>0 && f.cash==before-price;
                else priced&=price==0;
            }
            f.cash=0;
            f.income=0;
            int reward=b.RewardFor(m);
            if(b.FinishMission()!=m || f.cash!=reward || reward<2) throw new Exception("Nagroda za krok "+f.mission);
            steps++;
        }
        check(steps==Campaign.Count && ordered && priced && f.Valid() && Reload(f).Valid(),
            "Wszystkie "+steps+" kroków kampanii da się wykonać po kolei, a cena w panelu zgadza się z zapłaconą");
        check(Enumerable.Range(0,Campaign.Chapters.Length).Sum(Campaign.Size)==Campaign.Count &&
            Enumerable.Range(0,Campaign.Count).All(i=>!string.IsNullOrEmpty(Campaign.At(i).hint) && !(Campaign.At(i).goal==Goal.Buy && Farm.Retired(Campaign.At(i).id))),
            "Każdy krok ma wyjaśnienie i nie wskazuje wycofanego sprzętu");

        // After the campaign the advice walks through everything that is left.
        int left=0;
        for(var m=b.Advice();m!=null;m=b.Advice())
        {
            f.cash=Farm.MaxCash;
            bool ok=m.goal==Goal.Land?b.BuyLand():m.goal==Goal.Recipe?b.ChooseFlavor(m.id):m.goal==Goal.Raise?b.Raise(m.id):
                f.owns[m.id]?b.Improve(m.id):b.Purchase(m.id);
            if(!ok || ++left>2000) throw new Exception("Porada bez pokrycia "+m.goal+" "+m.id);
        }
        check(left>100 && f.land==30 && f.recipes.All(x=>x) && f.levels.SequenceEqual(rules.levels.Select(l=>l.max)) &&
            Enumerable.Range(0,Farm.EquipmentCount).All(i=>Farm.Retired(i) || b.Maxed(i) || b.Outdated(i)),"Po kampanii porady prowadzą przez "+left+" kolejnych zakupów, aż do ostatniego");

        // The next farm repeats the campaign with a better start.
        f.earned=Farm.StarIncome;
        var next=f.Successor();
        check(next.mission==0 && next.land==1 && next.cash==105 && next.Valid(),"Nowa farma zaczyna kampanię od początku");
    }
}
