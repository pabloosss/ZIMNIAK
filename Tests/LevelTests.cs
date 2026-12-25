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
        check(active.Length==38 && active.Select(i=>rules.machines[i].label).Distinct().Count()==38 &&
            active.Count(i=>rules.machines[i].max>=4)==38,"38 ulepszeń, każde z wieloma poziomami");
        var f=new Farm {workshop=true,steps=6,cash=1000,land=Farm.MaxBeds};
        var g=new Business(f,rules);
        check(!g.Purchase(Farm.Squad) && !g.Purchase(16) && !g.Purchase(12) && !g.Improve(Farm.Boots) && !g.Improve(-1) && !g.Improve(Farm.EquipmentCount) &&
            f.cash==1000,"Zablokowany lub wycofany zakup nie pobiera opłaty");
        bool paid=true;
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
        check(Math.Abs(f.WalkRate-1.6f)<.001f && Math.Abs(f.PickupReach-7.9f)<.001f && Math.Abs(f.StreamWidth-3.45f)<.001f && f.CellarLimit==900 && f.RowsPerTurn==5 && f.RowSize==6 && f.OilCost==20 && f.DroneLoad==22 &&
            Math.Abs(f.GrowthRate-2.8f)<.001f && Math.Abs(f.MachineRate(0)-5f)<.001f,"Najwyższe poziomy butów, odkurzacza, silosu, rąk, drona i pola");

        Automation(rules,active,check);
    }

    static void Automation(Rules rules,int[] active,Action<bool,string> check)
    {
        const float dt=.0625f;
        var f=new Farm {workshop=true,steps=6,land=12,cash=200000,workerPaused=true};
        var g=new Business(f,rules);
        // Thinner slices would add goods that nobody has harvested. BoostTests cover them.
        foreach(int i in active) if(i!=Farm.Slices && !g.Purchase(i)) throw new Exception("Zakup "+i);
        int spent=f.cash;
        int gathered=0, sent=0, kiosk=0, town=0, peak=0, reloads=0;
        int ticksPerDay=(int)(Farm.Day/dt);
        for(int tick=0;tick<ticksPerDay*3;tick++)
        {
            if(tick==ticksPerDay || tick==ticksPerDay+480) g.ToggleDevice(Farm.Drone);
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
            int before=g.KioskSales;
            g.TickTrade(dt);
            kiosk+=g.KioskSales-before;
            if(g.TickCourier(dt)>0) sent++;
            g.TickDriver(dt);
            if(f.Everywhere()!=f.harvested || !f.Valid() || f.loose.Count>f.LooseLimit) throw new Exception("Bilans jednostek w kroku "+tick);
        }
        town+=g.TownSales;
        check(reloads==2 && peak>0 && gathered>20 && f.xp==0,
            "Rolnicy, pauza dronów i wznowienie z zapisu przy wyłączonej Mai");
        check(f.day==4 && kiosk>0 && sent>5 && f.sold>100 && f.cash>spent && town>5,
            "Trzy dni bez obsługi od grządki do skupu, kiosku, kuriera i kierowcy, bilans sprawdzony co krok");
        Console.WriteLine($"Farma bez gracza • 3 dni, zebrano {f.harvested}, w tym drony {gathered}, sprzedano {f.sold} paczek, w tym {kiosk} z kiosku. Odbiory kuriera {sent}. Wynik operacyjny {f.cash-spent} zł.");
    }
}
