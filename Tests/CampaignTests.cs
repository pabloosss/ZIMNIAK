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
        check(f.cash==5 && f.land==Farm.Patches && f.Fields==1 && !f.owns.Any(x=>x) && b.Advice().goal==Goal.Dig && f.Valid(),
            "Nowa gra to 5 zł, jedno wielkie pole i pierwszy krok kampanii");
        int need=b.Advice().amount;
        while(f.dug<need) { f.Clear(); if(b.Gather(0,1)==0) throw new Exception("Nie da się zbierać"); }
        check(b.FinishMission().goal==Goal.Dig && f.mission==1,"Pierwsze zebrane ziemniaki kończą pierwszy krok");
        for(int i=0;i<200 && b.Advice().goal==Goal.SellRaw;i++)
        {
            int bed=Enumerable.Range(0,f.Area).First(n => f.plots[n].soil==Soil.Ripe);
            b.Gather(bed,99); b.Shoot(Into.Sale,99);
            if(i==2) { f=Reload(f); b=new Business(f,rules); }
            b.FinishMission();
        }
        check(f.mission>=2 && f.Valid(),"Sprzedaż przechodzi przez zapis i kończy krok");
        check(b.PriceOf(b.Advice())<=50 && Enumerable.Range(0,f.Area).Sum(f.CropLeft)>100,"Po pierwszej sprzedaży na polu dalej jest pełno ziemniaków");
        int owned=f.land;
        f.cash=Farm.MaxCash;
        int first=b.LandCost;
        check(b.BuyLand() && f.land==owned+Farm.Patches && f.Fields==2 && b.LandCost>first && f.plots[owned].soil==Soil.Ripe && f.Valid(),"Pole kupuje się w całości, od razu pełne, a następne jest droższe");

        // Planting without a grosz.
        f=new Farm {cash=0};
        b=new Business(f,rules);
        f.plots[0].Clear();
        check(b.Tend(0) && !b.Tend(0) && f.plots[0].soil==Soil.Growing && f.cash==0 && f.Valid(),"Bez pieniędzy też da się sadzić");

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
            for(int n=0;n<3000 && !f.Done(m);n++)
            {
                f.cash=Farm.MaxCash;
                int price=b.PriceOf(m), before=f.cash;
                bool ok=true;
                switch(m.goal)
                {
                    case Goal.Dig: f.dug++; break;
                    case Goal.SellRaw: f.hand=new Batch(1); ok=b.Sell(); break;
                    case Goal.Plant: f.sown++; break;
                    case Goal.Land: ok=b.BuyLand(); break;
                    case Goal.Field: ok=b.RaiseField(b.CheapestField); break;
                    case Goal.Buy: ok=f.owns[m.id]?b.Improve(m.id):b.Purchase(m.id); break;
                    case Goal.Raise: ok=b.Raise(m.id); break;
                    case Goal.Workshop: ok=b.OpenWorkshop(); break;
                    case Goal.Station: ok=b.BuildStation(); break;
                    case Goal.Goods: f.hand=new Batch(2,90,Stage.Washed); ok=b.Sell(); break;
                    case Goal.SellPacks: case Goal.Order: f.hand=new Batch(20,90,Stage.Packed); ok=b.Sell(); break;
                    case Goal.Recipe: ok=b.BuyRecipe(m.id); break;
                    case Goal.Set: for(int i=0;i<Farm.Machines;i++) while(f.Rank(i)<Farm.SetLevels[m.amount-1]) { f.cash=Farm.MaxCash; ok&=b.Improve(i); } break;
                    case Goal.Star: f.stars=1; break;
                    case Goal.Contract:
                        b.TickContracts();
                        f.Put(new Batch(f.contracts[0].size-f.contracts[0].done,90,Stage.Packed));
                        ok=b.ShipContract(0);
                        f.Clear();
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
            Enumerable.Range(0,Campaign.Count).All(i=>!string.IsNullOrEmpty(Campaign.At(i).hint) && !(Campaign.At(i).goal==Goal.Buy && !Farm.ForSale(Campaign.At(i).id))),
            "Każdy krok ma wyjaśnienie i nie wskazuje wycofanego sprzętu");

        // After the campaign the advice walks through everything that is left.
        int left=0;
        for(var m=b.Advice();m!=null;m=b.Advice())
        {
            f.cash=Farm.MaxCash;
            bool ok=m.goal==Goal.Land?b.BuyLand():m.goal==Goal.Field?b.RaiseField(b.CheapestField):m.goal==Goal.Recipe?b.BuyRecipe(m.id):m.goal==Goal.Raise?b.Raise(m.id):
                f.owns[m.id]?b.Improve(m.id):b.Purchase(m.id);
            if(!ok || ++left>2000) throw new Exception("Porada bez pokrycia "+m.goal+" "+m.id);
        }
        check(left>100 && f.land==Farm.MaxBeds && f.fieldLevels.All(n=>n==Farm.FieldLevels) && f.recipes.All(x=>x) && Enumerable.Range(0,Farm.LevelCount).All(i=>Farm.BundledLevel(i) || f.levels[i]==rules.levels[i].max) &&
            Enumerable.Range(0,Farm.EquipmentCount).All(i=>!Farm.ForSale(i) || b.Maxed(i) || b.Outdated(i)),"Po kampanii porady prowadzą przez "+left+" kolejnych zakupów, aż do ostatniego");

        // The next farm repeats the campaign with a better start.
        f.earned=Farm.StarIncome;
        var next=f.Successor();
        check(next.mission==0 && next.land==Farm.Patches && next.cash==105 && next.Valid(),"Nowa farma zaczyna kampanię od początku");
    }
}
