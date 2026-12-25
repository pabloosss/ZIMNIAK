using System;

namespace Potato
{
    public sealed partial class Business
    {
        public readonly Farm f;
        public readonly Rules rules;
        public Business(Farm farm, Rules definitions) { f = farm; rules = definitions; }
        void Pay(int amount) { f.cash -= amount; f.expenses += amount; unattended -= amount; }
        void Earn(int amount)
        {
            f.cash = (int)Math.Min(Farm.MaxCash, (long)f.cash + amount);
            f.income = (int)Math.Min(Farm.MaxCash, (long)f.income + amount);
            f.earned += amount;
        }

        public bool Purchase(int i)
        {
            if(i<0 || i>=rules.machines.Length || MissingRequirement(i)!="") return false;
            int cost = rules.machines[i].cost;
            if (f.owns[i] || f.cash < cost) return false;
            Invest(cost);
            f.owns[i] = true;
            f.disabled[i]=false;
            if(i==Farm.Worker) f.workerToCellar=!f.workshop || f.autoIntake || f.owns[Farm.Lane];
            if(i==Farm.Lane) f.workerToCellar=true;
            if(i==Farm.Planter) f.autoPlant=true;
            if(i==Farm.Feeder) f.autoFeed=true;
            if(i==Farm.Intake) f.autoIntake=true;
            if(i==Farm.Courier) f.autoCourier=true;
            return true;
        }

        public bool Sell()
        {
            int money = f.Quote(rules);
            if (!f.carrying || money == 0) return false;
            if(f.hand.stage==Stage.Raw) f.CountRaw(f.hand.count);
            RecordSale(money, f.hand);
            f.hand = default;
            return true;
        }

        void RecordSale(int money, Batch lot) =>
            RecordSale(money, lot.stage == Stage.Packed ? lot.count : 0, lot.stage == Stage.Packed || lot.stage == Stage.Raw ? 0 : lot.count);
        void RecordSale(int money, int packs, int goods = 0)
        {
            f.goodsSold = (int)Math.Min(Farm.MaxCash, (long)f.goodsSold + goods);
            f.sold += packs;
            f.todaySold += packs;
            f.AdvanceOrder(packs);
            Earn(money);
        }

        public const int OddPay = 3, WorkerPay = 1;
        // A helping hand for a player who cannot even pay for seed.
        public bool OddJob()
        {
            if (!f.Broke) return false;
            Earn(OddPay);
            return true;
        }

        public bool Field(int i, bool employee = false)
        {
            if (i < 0 || i >= f.Area || (employee && !f.Automated(i))) return false;
            Plot p = f.plots[i];
            switch (p.soil)
            {
                case Soil.Grass: p.soil = Soil.Dug; break;
                case Soil.Dug:
                    if (f.cash < (employee ? WorkerPay+Farm.SeedPrice : Farm.SeedPrice)) return false;
                    Pay(Farm.SeedPrice);
                    p.variety=f.plantingPlan[i/3];
                    p.soil = Soil.Planted;
                    break;
                case Soil.Planted: p.soil = Soil.Wet; break;
                case Soil.Wet:
                    if (employee || p.enriched || f.cash < Farm.FeedPrice) return false;
                    Pay(Farm.FeedPrice);
                    f.fed++;
                    p.enriched = true;
                    break;
                case Soil.Ripe:
                    Batch crop = new Batch(f.CropSize(i), f.GradeFor(i,p.enriched));
                    if(employee && (!f.workerLoad.Empty || f.cash<WorkerPay)) return false;
                    f.Identify(ref crop);
                    Harvested(crop.count);
                    if (employee)
                    {
                        Pay(WorkerPay);
                        f.wagesToday += WorkerPay;
                        f.workerLoad = crop;
                        carriedFrom = i;
                    }
                    else Unearth(crop,i);
                    p.Clear();
                    break;
                default: return false;
            }
            return true;
        }

        static void Transfer(ref Batch source, ref Batch target)
        {
            target = source;
            source = default;
        }

        public void Tick(float dt)
        {
            f.RestoreTransfers();
            f.time += dt;
            f.played += dt;
            if (f.time >= Farm.Day)
            {
                f.time -= Farm.Day;
                f.day++;
                f.todaySold = f.income = f.expenses = f.produced = f.powerBill = f.wagesToday = 0;
            }
            TrackRate(dt);
            TickPests(dt);
            TickContracts(dt);
            TickDrones(dt);
            f.rest = Math.Max(0, f.rest - dt);
            for (int i = 0; i < f.Area; i++)
            {
                var p = f.plots[i];
                if (p.soil == Soil.Planted && f.Automated(i) && f.owns[Farm.Sprinkler]) p.soil = Soil.Wet;
                if (p.soil != Soil.Wet) continue;
                p.growth = Math.Min(1, p.growth + dt / f.GrowthFor(i));
                if (p.growth >= 1) p.soil = Soil.Ripe;
            }
            TickLane(dt);
            TickLine(dt);
            Watch(dt);
        }

        // The basket by the field is always closer than the store.
        int UnloadTarget(int count,int bed)
        {
            if(f.workerToCellar && f.OnLane(bed) && f.BasketRoom(bed/3)>=count) return Farm.BasketJob+bed/3;
            bool room=f.workshop && f.HopperFree>=count;
            if(room && !f.workerToCellar) return Farm.WashJob;
            if(CanStoreCrop(count)) return Farm.StoreJob;
            return room?Farm.WashJob:-1;
        }
        public int WorkerTarget()
        {
            if (!f.owns[Farm.Worker] || f.workerPaused || f.rest > 0) return -1;
            if (!f.workerLoad.Empty) return UnloadTarget(f.workerLoad.count,carriedFrom);
            if (f.cash < WorkerPay) return -1;
            for (int i = 0; i < f.Area; i++)
                if (f.Automated(i) && f.plots[i].soil==Soil.Ripe && UnloadTarget(f.CropSize(i),i)>=0) return i;
            for (int i = 0; i < f.Area; i++)
            {
                if(!f.Automated(i) || UnloadTarget(f.YieldFor(i,false),i)<0) continue;
                Soil soil = f.plots[i].soil;
                if ((soil == Soil.Planted && !f.owns[Farm.Sprinkler]) ||
                    (f.cash >= WorkerPay+Farm.SeedPrice && (soil == Soil.Dug || soil == Soil.Grass))) return i;
            }
            return -1;
        }
        public bool WorkerAction(int target)
        {
            if (target < 0 || target != WorkerTarget()) return false;
            if (target < f.Area) return Field(target, true);
            if (target>=Farm.BasketJob)
            {
                Load(target-Farm.BasketJob,f.workerLoad.count,GradesOf(f.workerLoad));
                f.workerLoad=default;
            }
            else if (target==Farm.StoreJob)
            {
                if(!StoreCrop()) return false;
            }
            else ToHopper(ref f.workerLoad,f.workerLoad.count);
            f.xp++;
            if (f.xp % 3 == 0) f.rest = f.BreakSeconds;
            return true;
        }
    }
}
