using Potato;
using System;
using System.Linq;
using System.Text.Json;

static class FlowTests
{
    public static void Run(Rules rules, Action<bool,string> check)
    {
        const float dt=.125f;
        const int opening=5000, perCrop=50;
        var json=new JsonSerializerOptions { IncludeFields=true, IgnoreReadOnlyProperties=true };
        var f=new Farm {plots=Goods.Bare(),workshop=true,steps=6,land=6,cash=opening }.Bucket();
        var b=new Business(f,rules);
        int investments=rules.machines.Take(8).Sum(m=>m.cost);
        for(int i=0;i<8;i++)
            if(!b.Purchase(i)) throw new Exception("Nieudany zakup maszyny "+i);
        // Motors of the fourth level run at the base speed.
        for(int i=0;i<Farm.Machines;i++) f.extra[i]=3;
        check(f.cash==opening-investments,
            "Start pełnej linii z pracownicą i odbiorem paczek");

        int step=0, sown=0, crops=0, direct=0, buffered=0, fed=0;
        int shipped=0, revenue=0, expenses=investments, packed=0, bonuses=0;
        int day=1, priorSales=0, priorRevenue=0, priorExpenses=0, priorPacked=0;
        int jams=0, held=0, restarts=0, reloads=0;
        bool savedBelt=false, savedBlock=false, waitingForRestart=false;
        var book=new OrderBook();

        void Require(bool good,string message)
        {
            if(!good) throw new Exception($"Cykl produkcji, krok {step}, dzień {f.day}. {message}");
        }

        void Reload()
        {
            string snapshot=JsonSerializer.Serialize(f,json);
            f=JsonSerializer.Deserialize<Farm>(snapshot,json);
            Require(f.Upgrade() && JsonSerializer.Serialize(f,json)==snapshot,"Zmiana stanu po wczytaniu");
            b=new Business(f,rules);
            reloads++;
        }

        void Dispatch()
        {
            int amount=f.DepotCount;
            int bonus=book.Deliver(amount);
            // Each harvest is fertilized. Its grade is 100, adding 2 zł per pack.
            int price=(int)rules.products[6].price+2;
            int value=(int)Math.Round(amount*price*f.MasteryFactor,MidpointRounding.AwayFromZero)+bonus;
            Require(b.DispatchQuote(out int count)==value && count==amount &&
                    b.Dispatch()==value && b.Dispatch()==0,"Niezgodna wycena lub podwójna sprzedaż");
            revenue+=value;
            shipped+=amount;
            if(bonus>0) bonuses++;
        }

        // Recreate the ledger from inventories and farm operations, independently
        // of the business's payment methods. Every piece has exactly one owner.
        void Audit()
        {
            int units=shipped, work=shipped*6, small=shipped*160;
            packed=shipped;
            void Count(int count,int quality,Stage stage)
            {
                if(count==0) return;
                Require(quality==100,"Zmieniona jakość");
                units+=count;
                work+=count*(int)stage;
                small+=count*((stage>=Stage.Fried?40:0)+(stage>=Stage.Salted?20:0)+(stage==Stage.Packed?100:0));
                if(stage==Stage.Packed) packed+=count;
            }
            void Lot(Batch lot) => Count(lot.count,lot.quality,lot.stage);
            Lot(f.workerLoad);
            Lot(f.rawStock);
            for(int i=0;i<f.DepotKinds;i++) Lot(f.DepotLot(i));
            if(f.hopper>0) Count(f.hopper,f.hopperGrades/f.hopper,Stage.Raw);
            foreach(var row in f.line) Count(row.count,row.quality,row.stage);
            expenses=investments+sown+crops+work/10+small/100;
            Require(f.energyRemainder==work%10 && f.groszy==small%100 && f.Valid() && f.hand.Empty && !f.grip.Present && f.loose.Count==0 &&
                units==crops*perCrop && f.sold==shipped && f.nextId==1+units,"Nie zgadza się liczba porcji");
            Require(f.cash==opening+revenue-expenses && f.income==revenue-priorRevenue &&
                f.expenses==expenses-priorExpenses,"Nie zgadza się saldo lub przepływy dnia");
            Require(f.produced==packed-priorPacked && f.todaySold==shipped-priorSales,"Nie zgadza się raport dnia");
        }

        // Four full in-game days at 8 Hz. Simulate arrival once per second,
        // leaving movement, rendering and NavMesh to the Unity Play checks.
        int productionSteps=(int)(4*Farm.Day/dt);
        for(step=0;step<productionSteps+12000;step++)
        {
            bool drain=step>=productionSteps;
            // Nothing new ripens at the end, so Maja only brings the last load home.
            if(drain) foreach(var p in f.plots.Take(f.Area)) { p.soil=Soil.Wet; p.enriched=true; p.growth=0; }
            if(drain && f.workerLoad.Empty) f.workerPaused=true;
            // The ledger needs equal harvests.
            foreach(var p in f.plots) p.enriched|=p.soil==Soil.Wet;
            b.Tick(dt);
            if(f.day!=day)
            {
                day=f.day;
                priorSales=shipped; priorRevenue=revenue;
                priorExpenses=expenses; priorPacked=packed;
            }
            if(step%8==0)
            {
                int job=b.WorkerTarget();
                // Surplus has its own tests. Here Maja waits with a full pail, so the jam can be seen.
                if(job>=0 && job!=Farm.SellJob)
                {
                    if(job==Farm.WashJob) direct++;
                    else if(job==Farm.StoreJob) buffered++;
                    else if(f.plots[job].soil==Soil.Dug) sown++;
                    else if(f.plots[job].soil==Soil.Ripe) crops++;
                    Require(b.WorkerAction(job),"Pracownica nie wykonała dostępnej czynności");
                }
            }
            if(step%16==0 && b.FromCellar()>0) { b.PourIn(); b.ToCellar(); fed++; }
            if(waitingForRestart && !f.OutBlocked) { restarts++; waitingForRestart=false; }
            if(!savedBelt && f.line.Count>5) { Reload(); savedBelt=true; }

            bool blocked=f.DepotCount==f.DepotLimit &&
                f.HopperFree<perCrop && f.CellarLimit-f.CellarCount<perCrop;
            if(blocked && !drain)
            {
                if(!savedBlock) { Reload(); savedBlock=true; }
                if(++held==40)
                {
                    Dispatch();
                    jams++;
                    held=0;
                    waitingForRestart=true;
                }
            }
            else if(drain) Dispatch();
            else Require(held==0,"Zator zniknął bez odbioru towaru");
            Audit();
            if(drain && shipped==crops*perCrop) break;
        }
        check(direct>0 && buffered>0 && fed>0 && f.xp==direct+buffered,
            "Maja dostarczyła ziemniaki bezpośrednio i przez magazyn przy polu. Wszystko trafiło do leja");
        check(savedBlock && savedBelt && reloads==2,
            "Wczytanie podczas ruchu taśmy i przy pełnych buforach zachowało cały stan");
        check(jams>=3 && restarts==jams,
            "Pełne magazyny wstrzymują produkcję. Każda wysyłka wznawia linię");
        check(f.day>=5 && bonuses>=4 && revenue>expenses && f.cash==opening+revenue-expenses,
            "Cztery doby produkcji z uwzględnieniem kosztów, dziennych cen i zamówień");
        check(shipped==crops*perCrop && packed==shipped,
            "Po opróżnieniu linii każda zebrana porcja została sprzedana dokładnie raz");
        Console.WriteLine($"Cykl magazynu • {step+1} kroków, {jams} zatorów, dostawy przez magazyn przy polu {fed}, sprzedane paczki {shipped}, przychód {revenue} zł, wydatki {expenses} zł, saldo {f.cash} zł.");
    }
}
