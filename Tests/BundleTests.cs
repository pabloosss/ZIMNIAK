using Potato;
using System;
using System.Text.Json;

// Purchases that carry another upgrade with them, and old saves in which both were bought apart.
static class BundleTests
{
    static readonly JsonSerializerOptions Options=new() {IncludeFields=true,IgnoreReadOnlyProperties=true};
    static Farm Restore(Farm f) => JsonSerializer.Deserialize<Farm>(JsonSerializer.Serialize(f,Options),Options);

    public static void Run(Rules rules, Action<bool,string> check)
    {
        var f=new Farm {workshop=true,steps=6,land=6,cash=Farm.MaxCash};
        var g=new Business(f,rules);
        int Buy(int id,int level) { while(f.Rank(id)<level) if(!(f.owns[id]?g.Improve(id):g.Purchase(id))) throw new Exception("Zakup "+id); f.cash=Farm.MaxCash; return f.Rank(id); }
        void Raise(int id,int level) { while(f.levels[id]<level) if(!g.Raise(id)) throw new Exception("Poziom "+id); f.cash=Farm.MaxCash; }

        foreach(int part in new[]{Farm.Truck,Farm.Squad,Farm.Pallet,Farm.Greenhouse,Farm.Fame,Farm.Premium})
            if(g.Purchase(part) || Farm.ForSale(part) || Farm.WholeOf(part)<0) throw new Exception("Część w sprzedaży "+part);
        check(!g.Raise(Farm.Grid) && f.cash==Farm.MaxCash,"Połączonych ulepszeń nie da się kupić osobno");

        float grow=f.GrowthRate;
        Buy(Farm.Sprinkler,Farm.RoofLevel-1);
        bool bare=!f.owns[Farm.Greenhouse];
        Buy(Farm.Sprinkler,Farm.RoofLevel);
        check(bare && f.Rank(Farm.Greenhouse)==1 && Math.Abs(f.GrowthRate-grow-.45f)<.001f,"Ósmy poziom zraszaczy stawia szklarnie");
        Buy(Farm.Courier,Farm.PalletLevel+1);
        check(f.PalletBonus==20,"Kurier od piątego poziomu daje premię za palety");
        double town=f.ContractFactor(0);
        Raise(Farm.Orders,Farm.TrustLevel);
        check(Math.Abs(f.ContractFactor(0)-town-.1)<1e-9,"Zaufanie klientów podnosi też umowy z miastem");
        double normal=f.PackPrice(rules,90), best=f.PackPrice(rules,95);
        Raise(Farm.Brand,Farm.QualityLevel);
        check(f.PackPrice(rules,95)-f.PackPrice(rules,90)>best-normal && f.Rank(Farm.Premium)==1,"Marka z dwunastym poziomem dopłaca do najlepszych paczek");
        Buy(Farm.Thermostat,2);
        check(f.levels[Farm.Grid]==2 && f.UnitsPerZloty==20 && f.Valid() && Restore(f).Valid(),"Oszczędne maszyny zmniejszają też rachunek za prąd");

        // The brand may be known before there is a packer. The bonus waits for it.
        f=new Farm {workshop=true,steps=5,cash=Farm.MaxCash};
        g=new Business(f,rules);
        Raise(Farm.Brand,Farm.QualityLevel);
        bool early=f.owns[Farm.Premium];
        check(!early && g.BuildStation() && f.owns[Farm.Premium] && f.Valid(),"Dopłata do paczek czeka na pakowarkę");

        // Format 18: parts bought on their own.
        var old=new Farm {version=18,workshop=true,steps=6,land=9,cash=77,sold=40};
        foreach(int id in new[]{64,Farm.Driver,Farm.Truck,Farm.Drone,Farm.Squad,Farm.Greenhouse,Farm.Premium,Farm.Fame}) old.owns[id]=true;
        old.extra[64]=4; old.extra[Farm.Truck]=2; old.extra[Farm.Squad]=1; old.extra[Farm.Premium]=2;
        old.levels[Farm.Grid]=7; old.disabled[Farm.Greenhouse]=true;
        var next=Restore(old);
        check(next.Upgrade() && next.Valid() && next.cash==77 && next.Rank(Farm.Depot)==5 && next.Rank(Farm.Driver)==4 && next.Rank(Farm.Drone)==4 &&
            next.Rank(Farm.Sprinkler)==Farm.RoofLevel && next.Active(Farm.Greenhouse) && next.levels[Farm.Orders]==Farm.TrustLevel && next.levels[Farm.Grid]==7 &&
            next.Rank(Farm.Thermostat)==5 && next.Rank(Farm.Premium)==3 && next.levels[Farm.Brand]==0 && Restore(next).Valid(),
            "Zapis 0.8.0 nie traci żadnego poziomu, a połączone ulepszenia rosną do poziomu swoich części");
    }
}
