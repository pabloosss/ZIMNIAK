using Potato;
using System;
using System.Linq;
using System.Text.Json;

static class ModuleTests
{
    static readonly JsonSerializerOptions json=new JsonSerializerOptions {IncludeFields=true,IgnoreReadOnlyProperties=true};
    static Farm Restore(Farm f) => JsonSerializer.Deserialize<Farm>(JsonSerializer.Serialize(f,json),json);

    public static void Run(Rules rules, Action<bool,string> check)
    {
        var old=new Farm {workshop=true,version=4,owns=new bool[18],cash=71,autoCourier=true,courierTimer=8,
            workerToCellar=false,rawStock=new Batch(92,93),washedStock=new Batch(8,97,Stage.Washed)};
        old.owns[7]=old.owns[17]=true;
        old.Identify(ref old.rawStock);
        old.Identify(ref old.washedStock);
        old.rack=new Batch(16,93,Stage.Packed);
        var doc=JsonSerializer.SerializeToNode(old,json).AsObject();
        foreach(string name in new[]{"disabled","droneCycle","digCycle","factoryDelay","droneTargetId","filmScraps",
            "compostReady","robotCycle","basketRaised","surplusTimer","kioskTimer"}) doc.Remove(name);
        var f=doc.Deserialize<Farm>(json);
        check(f.Upgrade() && f.Upgrade() && f.version==Farm.SaveVersion && f.owns.Length==54 && f.disabled.Length==54 &&
            !f.disabled.Any(x=>x) && f.owns[7] && f.owns[17] && !f.owns.Skip(18).Any(x=>x) &&
            f.autoCourier && f.courierTimer==8 && f.workerToCellar && f.cash==71 && f.Stock(0).count==16 &&
            f.rawStock.items[91].id==92 && f.washedStock.items[7].id==100 && f.Valid(),
            "Migracja 0.1.3 zachowuje 100 ID, kuriera, trasę Mai, gotówkę i ładunek na A");
        f.disabled=new bool[53];
        check(!f.Valid(),"Niekompletna lista przełączników nie przechodzi walidacji");

        f=new Farm {workshop=true,cash=25000};
        var g=new Business(f,rules);
        check(!g.Purchase(Farm.AutoLoad) && !g.Purchase(Farm.AutoUnload) &&
            !g.ToggleDevice(Farm.Grabber) && !g.Purchase(Farm.Radar) && f.cash==25000,
            "Zablokowany zakup bez wymaganej maszyny nie pobiera opłaty");
        check(rules.machines.Select(x=>x.label).Distinct().Count()==54 &&
            Enumerable.Range(0,54).All(i=>g.Purchase(i) && !g.Purchase(i) && f.Active(i) && f.Valid()) &&
            f.cash==25000-rules.machines.Sum(m=>m.cost),"54 różne zakupy, każdy opłacony dokładnie raz");
        check(f.WalkRate==1.3f && f.PickupReach==5.5f && Enumerable.Range(18,36).Where(i=>i!=Farm.LandIII && i!=Farm.LandIV).All(i=>g.ToggleDevice(i)) &&
            f.WalkRate==1 && f.PickupReach==3.35f,"Buty i chwytak reagują na włączenie i pauzę");
        f=Restore(f);
        g=new Business(f,rules);
        check(f.Valid() && Enumerable.Range(18,36).Where(i=>i!=Farm.LandIII && i!=Farm.LandIV).All(i=>!f.Active(i) && f.owns[i] && g.ToggleDevice(i) &&
            f.Active(i)) && f.Valid(),"Zapis pauzy i wznowienie 34 modułów bez ponownego zakupu");

        f=new Farm {workshop=true,cash=700,rawStock=new Batch(97),hand=new Batch(20,96,Stage.Washed)};
        f.Identify(ref f.rawStock); f.Identify(ref f.hand);
        g=new Business(f,rules);
        int Enter() => g.CrossGrate(Farm.GrateX,Farm.GrateZ);
        check(g.Purchase(Farm.Grate) && Enter()==3 && f.washedStock.count==3 && f.hand.count==17 &&
            f.rawStock.count==97 && f.Valid(),"Zsyp dzieli pełne wiadro przy 3 wolnych miejscach, 17 zostaje");
        check(g.FromCellar(1)==3 && Enter()==0 && f.hand.count==20,"Zsyp nie zapętla się po odbiorze towaru");
        g.CrossGrate(0,0);
        check(g.Withdraw() && Enter()==0 && f.grip.Present && f.hand.count==19 && f.Valid(),
            "Zsyp nie zabiera ziemniaka z prawej dłoni");
        g.CrossGrate(0,0);
        check(g.Pocket(false) && Enter()==3 && f.Valid(),"Ponowne wejście uruchamia zsyp");

        f=new Farm {workshop=true,cash=2000,hand=new Batch(6,98)};
        f.Identify(ref f.hand);
        g=new Business(f,rules);
        check(g.Purchase(0) && g.Purchase(Farm.AutoLoad) && g.Purchase(Farm.AutoUnload) &&
            !g.TickScan(0,.5f) && g.ScanProgress>.6f && !g.TickScan(-1,.1f) && g.ScanProgress==0 &&
            !g.TickScan(0,.3f) && g.TickScan(0,.41f) && g.Loading && f.hand.Empty &&
            f.slots[0].batch.items[5].id==6 && !g.TickScan(0,1),"Skaner wymaga ciągłego celowania i wolnej maszyny");
        g.Tick(4.1f);
        check(!g.TickScan(0,.5f) && g.TickScan(0,.11f) && !g.Loading && f.hand.stage==Stage.Washed &&
            f.hand.count==6 && f.Valid(),"Ramię odbiera gotową partię z końca linii");
        f.hand=new Batch(2);
        f.Identify(ref f.hand);
        check(g.Purchase(1) && g.TickScan(0,1),"Skaner dostarcza surowe do pierwszej maszyny");
        g.Tick(3);
        check(!g.CanScan(0) && f.hand.Empty && f.slots[1].batch.count==2 && f.Valid(),
            "Ramię nie przejmuje towaru transportowanego taśmą");
        f.slots[5].batch=new Batch(5,96,Stage.Packed);
        f.owns[5]=true;
        check(g.CanScan(5) && g.ToggleDock(0) && !g.CanScan(5) && f.Valid(),"Pakowarka z odbiorem na A ma pierwszeństwo");

        f=new Farm {workshop=true,cash=1000,hand=new Batch(8,98,Stage.Sliced)};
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
        Automation(rules,check);
    }

    static void Automation(Rules rules,Action<bool,string> check)
    {
        const float dt=.0625f;
        var f=new Farm {workshop=true,cash=10000,workerPaused=true};
        var g=new Business(f,rules);
        for(int i=0;i<54;i++) if(!g.Purchase(i)) throw new Exception("Zakup "+i);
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
            g.TickFactory(dt);
            int raw=f.rawStock.count, sold=f.sold;
            g.TickTrade(dt);
            rawSold+=raw-f.rawStock.count;
            kiosk+=f.sold-sold;
            if(g.TickCourier(dt)>0) sent++;
            int total=f.loose.Count+f.CellarCount+f.sold+rawSold+f.workerLoad.count;
            foreach(var slot in f.slots) total+=slot.batch.count;
            for(int i=0;i<Farm.StockCount;i++) total+=f.Stock(i).count;
            if(total!=f.nextId-1 || !f.Valid() || peak>20) throw new Exception("Bilans jednostek w kroku "+tick);
        }
        check(reloads==2 && peak>=16 && peak<=20 && dug>10 && gathered>100 && f.xp==0,
            "Kopaczka, pauza drona i wznowienie z zapisu przy wyłączonej Mai");
        check(f.day==4 && kiosk>0 && sent>5 && f.sold>100 && f.cash>spent,
            "Trzy dni bez obsługi od sadzarki do skupu, kiosku i kuriera, bilans sprawdzony co krok");
        Console.WriteLine($"Linia z dronem • 3 dni, zebrano {gathered}, sprzedano {f.sold} paczek, w tym {kiosk} z kiosku. Odbiory kuriera {sent}. Wynik operacyjny {f.cash-spent} zł.");
    }
}
