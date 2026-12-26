using Potato;
using System;
using System.Linq;
using System.Text.Json;

// Upgrades with many levels, and a long run with everything switched on.
static class LevelTests
{
    static readonly JsonSerializerOptions Options=new() {IncludeFields=true,IgnoreReadOnlyProperties=true};
    static Farm Restore(Farm f) => JsonSerializer.Deserialize<Farm>(JsonSerializer.Serialize(f,Options),Options);

    public static void Run(Rules rules, Action<bool,string> check)
    {
        var active=Enumerable.Range(0,Farm.EquipmentCount).Where(Farm.ForSale).ToArray();
        check(active.Length==35 && active.Select(i=>rules.machines[i].label).Distinct().Count()==35 &&
            active.Count(i=>rules.machines[i].max>=4)==35 && Enumerable.Range(0,6).All(i=>rules.machines[i].max==Farm.MachineLevels),"35 zakupów, każdy z wieloma poziomami, a każda maszyna ma ich dziesięć");
        var f=new Farm {plots=Goods.Bare(),workshop=true,steps=6,cash=1000,land=Farm.MaxBeds}.Bucket();
        var g=new Business(f,rules);
        check(!g.Purchase(Farm.Squad) && !g.Purchase(16) && !g.Purchase(12) && !g.Improve(Farm.Boots) && !g.Improve(-1) && !g.Improve(Farm.EquipmentCount) &&
            f.cash==1000,"Zablokowany lub wycofany zakup nie pobiera opłaty");
        bool paid=true;
        f.owns[Farm.Pail]=false;
        foreach(int i in active)
        {
            f.cash=Farm.MaxCash;
            int before=f.cash, price=g.PriceOf(i);
            paid&=price==rules.machines[i].cost && g.Purchase(i) && !g.Purchase(i) && f.cash==before-price && f.Rank(i)==1;
            while(!g.Maxed(i))
            {
                f.cash=Farm.MaxCash;
                int next=g.PriceOf(i);
                f.cash=next-1;
                paid&=next>price && !g.Improve(i);
                f.cash=next;
                paid&=g.Improve(i) && f.cash==0;
                price=next;
            }
            f.cash=Farm.MaxCash;
            paid&=!g.Improve(i) && f.cash==Farm.MaxCash && f.Rank(i)==rules.machines[i].max;
        }
        check(paid && f.Valid(),"Każdy poziom jest droższy od poprzedniego, opłacony raz i kończy się na limicie");
        check(Restore(f).Valid() && Restore(f).extra.SequenceEqual(f.extra),"Maksymalne poziomy przechodzą przez zapis");
        check(Math.Abs(f.WalkRate-1.6f)<.001f && f.HasTractor && f.Gear==Gear.Vacuum && f.PailLimit==4000 && f.PickRate>70 && f.CellarLimit==Farm.CellarAt(8) && f.RowsPerTurn==5 && f.RowSize==2*Farm.MaxBelts && f.DroneLoad==22 &&
            Math.Abs(f.GrowthRate-2.85f)<.001f && Math.Abs(f.MachineRate(0)-Farm.MotorAt(10)*1.45f)<.001f,"Najwyższe poziomy butów, odkurzacza, silosu, rąk, drona i pola");

        Automation(rules,active,check);
    }

    static void Automation(Rules rules,int[] active,Action<bool,string> check)
    {
        const float dt=.0625f;
        var f=new Farm {plots=Goods.Bare(),workshop=true,steps=6,land=48,cash=2000000,workerPaused=true}.Bucket();
        var g=new Business(f,rules);
        // Thinner slices would add goods that nobody has harvested. BoostTests cover them.
        foreach(int i in active) if(i!=Farm.Slices && i!=Farm.Pail && !g.Purchase(i)) throw new Exception("Zakup "+i);
        int spent=f.cash;
        int gathered=0, sent=0, town=0, peak=0, reloads=0;
        int ticksPerDay=(int)(Farm.Day/dt);
        for(int tick=0;tick<ticksPerDay*3;tick++)
        {
            if(tick==ticksPerDay || tick==ticksPerDay+480) f.disabled[Farm.Drone]=tick==ticksPerDay;
            if(tick==ticksPerDay+300 || tick==ticksPerDay*2)
            {
                f=Restore(f);
                if(!f.Upgrade() || f.Active(Farm.Drone)!=(tick==ticksPerDay*2)) throw new Exception("Odczyt pauzy drona");
                town+=g.TownSales;
                g=new Business(f,rules);
                reloads++;
            }
            // Headless fixture: let the previous frame's ejected tubers settle on the bed.
            // PhysX motion is tested separately in Unity.
            foreach(var p in f.loose) { p.vx=p.vy=p.vz=0; p.y=.24f; }
            g.Tick(dt);
            g.TickAgriculture(dt,-1);
            g.TickStaff(dt,-1);
            gathered+=g.grabs.Count;
            peak=Math.Max(peak,f.loose.Count);
            g.TickIntake(dt);
            g.TickTrade(dt);
            if(g.TickCourier(dt)>0) sent++;
            g.TickDriver(dt);
            if(f.Everywhere()!=f.harvested || !f.Valid() || f.loose.Count>f.LooseLimit) throw new Exception("Bilans jednostek w kroku "+tick);
        }
        town+=g.TownSales;
        check(reloads==2 && peak>0 && gathered>20 && f.xp==0,
            "Rolnicy, pauza dronów i wznowienie z zapisu przy wyłączonej Mai");
        check(f.day==4 && sent>5 && f.sold>100 && f.cash>spent && town>5,
            "Trzy dni bez obsługi od grządki do skupu, kuriera i kierowcy, bilans sprawdzony co krok");
        Console.WriteLine($"Farma bez gracza • 3 dni, zebrano {f.harvested}, w tym drony {gathered}, sprzedano {f.sold} paczek. Odbiory kuriera {sent}. Wynik operacyjny {f.cash-spent} zł.");
    }
}
