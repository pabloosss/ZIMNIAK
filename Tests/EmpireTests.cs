using Potato;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;

static class EmpireTests
{
    public static void Run(Rules rules, Action<bool,string> check)
    {
        const int opening=20000, hz=8;
        const float dt=1f/hz;
        var f=new Farm {workshop=true,steps=6,land=6,cash=opening };
        var game=new Business(f,rules);
        var json=new JsonSerializerOptions { IncludeFields=true, IgnoreReadOnlyProperties=true };
        int[] devices=Enumerable.Range(0,18).Where(i=>!Farm.Retired(i)).ToArray();
        int investment=devices.Sum(i=>rules.machines[i].cost);
        int expenses=investment, sales=0, income=0;
        int step=0, day=1, oldSales=0, oldIncome=0, oldExpenses=0, oldPacked=0, packed=0;
        int crops=0, delivered=0, sown=0, fertilized=0, intakes=0, pickups=0, saved=0, peak=0;
        int courierOn=-1, intakeOn=-1, stoppedSales=0;
        float courierTime=0, intakeTime=0;
        bool blocked=false, resumed=false, loadedFull=false, resumedIntake=false;
        var whole=new Dictionary<int,int>();
        var seen=new HashSet<int>();
        int harvested=0;
        var book=new OrderBook();

        void Require(bool good,string detail)
        {
            if(!good) throw new Exception($"Automatyzacja, dzień {f.day}, krok {step}. {detail}");
        }
        void Reload()
        {
            string snapshot=JsonSerializer.Serialize(f,json);
            f=JsonSerializer.Deserialize<Farm>(snapshot,json);
            Require(f.Upgrade() && snapshot==JsonSerializer.Serialize(f,json),"Niezgodny stan po odczycie");
            game=new Business(f,rules);
            saved++;
        }

        foreach(int i in devices) Require(game.Purchase(i),"Zakup "+i);
        for(int i=0;i<2;i++)
        {
            investment+=game.PriceOf(Farm.Silo);
            Require(game.Improve(Farm.Silo),"Poziom silosu");
        }
        expenses=investment;
        check(f.owns.Length==Farm.EquipmentCount && devices.All(i=>f.owns[i]) && f.owns.Count(x=>x)==devices.Length && f.cash==opening-expenses && f.CellarLimit==400 &&
            f.autoFeed && f.autoPlant && f.autoIntake && f.autoCourier && (f.workerToCellar || game.ToggleDevice(Farm.Worker)) &&
            game.ToggleDock(0) && f.autoPack, "Cały podstawowy sprzęt i automatyczna trasa od pola do kuriera");

        // A trip to the next job takes two seconds here. A real NavMesh run is separate.
        void Worker()
        {
            int job=game.WorkerTarget();
            // With the store full she would sell the crop. This test waits for the courier instead.
            if(job<0 || job==Farm.SellJob) return;
            Soil soil=job<f.Area?f.plots[job].soil:Soil.Grass;
            bool rich=job<f.Area && f.plots[job].enriched;
            int held=f.workerLoad.count;
            Require(game.WorkerAction(job),"Odmowa zadania Mai");
            if(job==Farm.StoreJob) delivered++;
            if(soil==Soil.Dug) sown++;
            if(job>=f.Area || soil!=Soil.Ripe) return;
            crops++;
            Require(f.workerLoad.count==held+(rich?5:4),"Niezgodny plon po zbiorze");
            foreach(var t in f.workerLoad.items.Skip(held))
            {
                harvested++;
                Require(t.id==harvested && t.grade==(rich?100:90),"Numer lub jakość nowej bulwy");
                whole.Add(t.id,t.grade);
            }
        }

        // Recreate the courier manifest and value before Dispatch clears the shelves.
        void Pickup()
        {
            int count=0, amount=0;
            for(int i=0;i<Farm.StockCount;i++)
            {
                Batch lot=f.Stock(i);
                if(lot.Empty) continue;
                Require(lot.stage==Stage.Packed && lot.done==0,"Niedokończona paczka na wysyłce");
                count+=lot.count;
                int quality=lot.quality>=95?2:1;
                amount+=lot.count*((int)rules.products[6].price+f.Demand+quality);
            }
            Require(count>0 && f.autoCourier,"Pusty lub wstrzymany odbiór");
            amount+=book.Deliver(count);
            sales+=count;
            income+=amount;
            pickups++;
        }

        void Audit()
        {
            seen.Clear();
            int units=sales, work=sales*6, small=sales*160;
            packed=sales;
            void Count(int count,Stage stage)
            {
                units+=count;
                work+=(int)stage*count;
                small+=count*((stage>=Stage.Fried?40:0)+(stage>=Stage.Salted?20:0)+(stage==Stage.Packed?100:0));
                if(stage==Stage.Packed) packed+=count;
            }
            void Whole(Batch lot)
            {
                if(lot.Empty) return;
                Count(lot.count,lot.stage);
                foreach(var t in lot.items)
                    Require(seen.Add(t.id) && whole.TryGetValue(t.id,out int grade) && grade==t.grade,
                        "Podwójny, utracony lub zmieniony ziemniak");
            }
            Whole(f.workerLoad);
            Whole(f.rawStock);
            Count(f.hopper,Stage.Raw);
            foreach(var row in f.line) Count(row.count,row.stage);
            Count(f.DepotCount,Stage.Packed);
            for(int i=0;i<Farm.StockCount;i++) Count(f.Stock(i).count,Stage.Packed);
            expenses=investment+sown+fertilized+crops+work/10+small/100;
            Require(f.energyRemainder==work%10 && f.groszy==small%100 && f.Valid() && f.hand.Empty && !f.grip.Present && f.loose.Count==0 &&
                harvested==units && harvested==f.nextId-1,"Nie zgadza się bilans sztuk");
            Require(f.sold==sales && f.todaySold==sales-oldSales && f.produced==packed-oldPacked &&
                f.cash==opening+income-expenses && f.income==income-oldIncome && f.expenses==expenses-oldExpenses,
                "Niezgodna sprzedaż, produkcja lub bilans finansowy");
        }

        // Stop dispatch for three days, then let the line drain. Pause intake in the
        // middle of its cooldown while the courier continues to collect packages.
        int daySteps=(int)(Farm.Day*hz), stop=5*daySteps;
        for(step=0;step<stop+2*daySteps;step++)
        {
            if(step>=stop && f.workerLoad.Empty) f.workerPaused=true;
            if(step==stop)
            {
                Require(game.ToggleDevice(Farm.Planter) && game.ToggleDevice(Farm.Feeder),"Wyłączenie uprawy");
            }
            if(courierOn<0 && f.courierTimer>=5)
            {
                courierOn=step+3*daySteps;
                courierTime=f.courierTimer;
                stoppedSales=f.sold;
                Require(game.ToggleDevice(Farm.Courier) && !f.autoCourier,"Wstrzymanie kuriera");
                Reload();
            }
            if(step==courierOn) Require(game.ToggleDevice(Farm.Courier) && f.autoCourier,"Wznowienie odbiorów");
            if(resumed && intakeOn<0 && f.intakeTimer>0)
            {
                intakeOn=step+60*hz;
                intakeTime=f.intakeTimer;
                Require(game.ToggleDevice(Farm.Intake) && !f.autoIntake,"Wstrzymanie podajnika");
                Reload();
            }
            if(step==intakeOn) Require(game.ToggleDevice(Farm.Intake) && f.autoIntake,"Wznowienie podajnika");

            // This ledger counts equal harvests. Beetles have their own tests.
            f.pestTimer=0;
            game.Tick(dt);
            if(f.day!=day)
            {
                day=f.day;
                oldIncome=income; oldExpenses=expenses; oldPacked=packed; oldSales=sales;
            }
            if(step%(2*hz)==0) Worker();
            game.TickFieldMachines(dt,-1);
            if(game.plantedBed>=0) sown++;
            if(game.fedBed>=0) fertilized++;
            game.TickDocks(dt);
            int fedIn=game.TickIntake(dt);
            if(fedIn>0)
            {
                Require(f.autoIntake,"Nieoczekiwane pobranie z magazynu");
                intakes++;
                if(intakeOn>=0 && step>=intakeOn) resumedIntake=true;
            }
            if(!f.autoIntake) Require(f.intakeTimer==intakeTime && fedIn==0,"Podajnik zadziałał podczas pauzy");
            int prior=income;
            int value=game.TickCourier(dt,Pickup);
            Require(value==income-prior,"Kurier zapłacił inną kwotę niż wycena");
            if(!f.autoCourier)
                Require(f.sold==stoppedSales && value==0 && courierTime==f.courierTimer,"Kurier zadziałał podczas pauzy");
            if(blocked && value>0) resumed=true;
            peak=Math.Max(peak,f.CellarCount);
            if(!f.autoCourier && f.CellarLimit-f.CellarCount<5 && game.WorkerTarget()==Farm.SellJob &&
                f.DepotCount==f.DepotLimit && f.HopperFree==0)
            {
                blocked=true;
                if(!loadedFull) { Reload(); loadedFull=true; }
            }
            Audit();
            if(step>=stop && harvested==sales) break;
        }
        check(sown>0 && fertilized>0 && crops>0 && delivered>0 && intakes>0,
            "Automatyczna uprawa i dostawy Mai do magazynu nieobranych");
        check(courierOn>0 && peak>395 && peak<=400 && blocked && resumed && pickups>1,
            "Trzy doby bez kuriera, pełne 400 miejsc i wznowienie odbiorów");
        check(intakeOn>0 && resumedIntake && loadedFull && saved==3,
            "Zapis podczas obu pauz i przy pełnej linii, potem ponowne podawanie");
        check(f.day>=5 && f.workerPaused && sales==harvested &&
            f.sold==sales && f.cash==opening+income-expenses && income>expenses,
            "Pełny rozładunek automatycznej linii, każda bulwa sprzedana raz");
        Console.WriteLine($"Pełna automatyzacja • {step+1} kroków, {harvested} ziemniaków, {sales} sprzedanych paczek, odbiory kuriera {pickups}, pobrania z magazynu {intakes}, {income} zł wpływów, {expenses} zł kosztów.");
    }
}
