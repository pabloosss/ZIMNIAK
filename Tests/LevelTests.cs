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
        var active=Enumerable.Range(0,Farm.EquipmentCount).Where(i=>!Farm.Retired(i)).ToArray();
        check(active.Length==31 && active.Select(i=>rules.machines[i].label).Distinct().Count()==31 &&
            active.Count(i=>rules.machines[i].max>=4)==29,"31 ulepszeń, w tym 29 z wieloma poziomami");
        var f=new Farm {workshop=true,cash=1000};
        var g=new Business(f,rules);
        check(!g.Purchase(Farm.Intake) && !g.Purchase(16) && !g.Purchase(12) && !g.Improve(Farm.Boots) && !g.Improve(-1) && !g.Improve(Farm.EquipmentCount) &&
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
        check(Math.Abs(f.WalkRate-1.6f)<.001f && Math.Abs(f.PickupReach-6.05f)<.001f && f.CellarLimit==900 && f.StrokeSize==5 && f.DroneLoad==10 &&
            Math.Abs(f.GrowthRate-2.45f)<.001f && Math.Abs(f.MachineRate(0)-3.8f)<.001f,"Najwyższe poziomy butów, zbieraka, silosu, rąk, drona i pola");

        f=new Farm {workshop=true,land=3,cash=1000,hand=new Batch(8,98,Stage.Sliced)};
        g=new Business(f,rules);
        check(g.Purchase(Farm.Thermostat) && g.UseStation(3),"Włożenie kosza przy włączonym termostacie");
        g.Tick(4.99f); g.Tick(.05f); g.Tick(27);
        f=Restore(f); g=new Business(f,rules);
        check(f.Valid() && f.basketRaised && f.slots[3].elapsed==Farm.Perfect && g.UseStation(3) &&
            !f.basketRaised && f.hand.quality==98 && f.hand.stage==Stage.Fried && f.Valid(),
            "Termostat trzyma kosz poza olejem także po wczytaniu");
        f.hand=new Batch(1,98,Stage.Sliced);
        g.ToggleDevice(Farm.Thermostat);
        g.UseStation(3); g.Tick(11); g.ToggleDevice(Farm.Thermostat); g.Tick(1);
        check(!f.basketRaised && g.UseStation(3) && f.hand.quality==43,"Termostat nie odwraca przypalenia");
        Automation(rules,active,check);
    }

    static void Automation(Rules rules,int[] active,Action<bool,string> check)
    {
        const float dt=.0625f;
        var f=new Farm {workshop=true,land=12,cash=200000,workerPaused=true};
        var g=new Business(f,rules);
        foreach(int i in active) if(!g.Purchase(i)) throw new Exception("Zakup "+i);
        int spent=f.cash;
        g.ToggleDevice(Farm.Courier);
        g.ToggleDevice(Farm.Intake);
        check(g.LinkDocks() && f.autoPack && !f.autoWash && f.autoIntake && !f.autoCourier &&
            !g.LinkDocks() && f.cash==spent,"Skrót połączeń włącza transport bez wznawiania kuriera");
        g.ToggleDevice(Farm.Courier);
        int rawSold=0, dug=0, gathered=0, sent=0, kiosk=0, peak=0, reloads=0;
        int ticksPerDay=(int)(Farm.Day/dt);
        for(int tick=0;tick<ticksPerDay*3;tick++)
        {
            if(tick==ticksPerDay || tick==ticksPerDay+480)
                g.ToggleDevice(Farm.Drone);
            if(tick==ticksPerDay+480 && f.loose.Count<16) throw new Exception("Kopaczka nie wykopała zapasu");
            if(tick==ticksPerDay+300 || tick==ticksPerDay*2)
            {
                f=Restore(f);
                if(!f.Upgrade() || f.Active(Farm.Drone)!=(tick==ticksPerDay*2)) throw new Exception("Odczyt pauzy drona");
                g=new Business(f,rules);
                reloads++;
            }
            // Headless fixture: let the previous frame's ejected tubers settle on the bed.
            // PhysX motion is tested separately in Unity.
            foreach(var p in f.loose) { p.vx=p.vy=p.vz=0; p.y=.24f; }
            g.Tick(dt);
            g.TickFieldMachines(dt,-1);
            g.TickAgriculture(dt,-1);
            if(g.dugBed>=0) dug++;
            gathered+=g.gatheredCount;
            peak=Math.Max(peak,f.loose.Count);
            g.TickDocks(dt);
            g.TickIntake(dt);
            int raw=f.rawStock.count, sold=f.sold;
            g.TickTrade(dt);
            rawSold+=raw-f.rawStock.count;
            kiosk+=f.sold-sold;
            if(g.TickCourier(dt)>0) sent++;
            int total=f.loose.Count+f.CellarCount+f.sold+rawSold+f.workerLoad.count;
            foreach(var slot in f.slots) total+=slot.batch.count;
            for(int i=0;i<Farm.StockCount;i++) total+=f.Stock(i).count;
            if(total!=f.nextId-1 || !f.Valid() || f.loose.Count>f.LooseLimit) throw new Exception("Bilans jednostek w kroku "+tick);
        }
        check(reloads==2 && peak>=16 && peak<=f.LooseLimit && dug>10 && gathered>100 && f.xp==0,
            "Kopaczka, pauza drona i wznowienie z zapisu przy wyłączonej Mai");
        check(f.day==4 && kiosk>0 && sent>5 && f.sold>100 && f.cash>spent,
            "Trzy dni bez obsługi od sadzarki do skupu, kiosku i kuriera, bilans sprawdzony co krok");
        Console.WriteLine($"Linia z dronem • 3 dni, zebrano {gathered}, sprzedano {f.sold} paczek, w tym {kiosk} z kiosku. Odbiory kuriera {sent}. Wynik operacyjny {f.cash-spent} zł.");
    }
}
