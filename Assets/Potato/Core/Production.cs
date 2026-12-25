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
            if (f.owns[i] || f.cash < cost || (i < 6 && !f.slots[i].batch.Empty)) return false;
            Invest(cost);
            f.owns[i] = true;
            f.disabled[i]=false;
            if(i==Farm.Worker) f.workerToCellar=!f.owns[0] || f.autoIntake;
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
            RecordSale(money, f.hand.stage == Stage.Packed ? f.hand.count : 0);
            f.hand = default;
            return true;
        }

        void RecordSale(int money, int packs)
        {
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
                    if (employee)
                    {
                        Pay(WorkerPay);
                        f.workerLoad = crop;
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

        public bool Reserved(int i) => i>0 && f.slots[i-1].belt>0;

        public bool UseStation(int i)
        {
            if (!f.carrying || !f.workshop) return false;
            Slot slot = f.slots[i];
            if (!slot.batch.Empty)
            {
                if (!f.hand.Empty || slot.belt > 0) return false;
                if (i == 3 && !f.owns[i])
                {
                    if (slot.elapsed < 2) return false;
                    int loss = slot.elapsed < Farm.Perfect ? 25 : slot.elapsed > Farm.Burn ? 55 : 0;
                    slot.batch.quality -= loss;
                    Finish(ref slot.batch);
                    f.basketRaised=false;
                }
                if (!slot.Ready(i)) return false;
                Transfer(ref slot.batch, ref f.hand);
                slot.elapsed = 0;
                return true;
            }
            if (Reserved(i) || f.hand.Empty || (int)f.hand.stage != i) return false;
            f.Identify(ref f.hand);
            if (f.owns[i] || i == 3)
            {
                LoadStation(i,ref f.hand);
            }
            else
            {
                f.hand.done=Math.Min(f.hand.count,f.hand.done+f.StrokeSize);
                if(f.hand.done==f.hand.count) Finish(ref f.hand);
            }
            return true;
        }

        void Finish(ref Batch batch)
        {
            // Oil, seasoning and film are invoiced on use, even on credit.
            Pay(SupplyCost(batch));
            if(batch.stage==Stage.Fried) batch.flavor=f.flavor;
            if(batch.stage==Stage.Washed) f.peels=Math.Min(Farm.PeelLimit,f.peels+batch.count);
            if(batch.stage==Stage.Salted) f.produced+=batch.count;
            batch.done=0;
            batch.stage++;
            if(batch.stage>Stage.Peeled) batch.items=null;
            else if(batch.items!=null)
                for(int j=0;j<batch.items.Length;j++) batch.items[j].stage=batch.stage;
        }

        public void Tick(float dt)
        {
            f.RestoreTransfers();
            f.time += dt;
            if (f.time >= Farm.Day)
            {
                f.time -= Farm.Day;
                f.day++;
                f.todaySold = f.income = f.expenses = f.produced = f.powerBill = 0;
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
            // Downstream first. Never advance one lot through multiple stages in a tick.
            for (int i = 5; i >= 0; --i)
            {
                Slot s = f.slots[i];
                if (s.batch.Empty) continue;
                if (!s.Ready(i))
                {
                    float prior=s.elapsed;
                    s.elapsed += f.owns[i]?dt*CycleRate(i):dt;
                    if(i==3 && !f.owns[i])
                    {
                        if(f.Active(Farm.Thermostat) && prior<=Farm.Perfect && s.elapsed>=Farm.Perfect)
                            f.basketRaised=true;
                        if(f.basketRaised) s.elapsed=Farm.Perfect;
                    }
                    if (f.owns[i] && s.elapsed >= rules.machines[i].seconds)
                    {
                        // Only newly processed units draw power. Carry the rest of the last
                        // złoty across batches, station changes, midnight and reloads.
                        int units=f.energyRemainder+s.batch.count-s.batch.done;
                        f.energyRemainder=units%f.UnitsPerZloty;
                        f.powerBill+=units/f.UnitsPerZloty;
                        Pay(units/f.UnitsPerZloty);
                        Finish(ref s.batch);
                    }
                }
                if (i == 5 || !s.Ready(i) || !f.owns[i+1]) continue;
                Slot next = f.slots[i+1];
                if (!next.batch.Empty) continue;
                s.belt += dt / f.BeltTime;
                if (s.belt < 1) continue;
                Transfer(ref s.batch, ref next.batch);
                next.belt = next.elapsed = s.belt = s.elapsed = 0;
            }
        }

        int UnloadTarget(int count)
        {
            bool washer=f.owns[0] && f.slots[0].batch.Empty;
            if(washer && !f.workerToCellar) return Farm.WashJob;
            if(CanStoreCrop(count)) return Farm.StoreJob;
            return washer?Farm.WashJob:-1;
        }
        public int WorkerTarget()
        {
            if (!f.owns[Farm.Worker] || f.workerPaused || f.rest > 0) return -1;
            if (!f.workerLoad.Empty) return UnloadTarget(f.workerLoad.count);
            if (f.cash < WorkerPay || UnloadTarget(3)<0) return -1;
            for (int i = 0; i < f.Area; i++)
                if (f.Automated(i) && f.plots[i].soil==Soil.Ripe && UnloadTarget(f.CropSize(i))>=0) return i;
            for (int i = 0; i < f.Area; i++)
            {
                if(!f.Automated(i) || UnloadTarget(f.YieldFor(i,false))<0) continue;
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
            if (target==Farm.StoreJob)
            {
                if(!StoreCrop()) return false;
            }
            else if (f.owns[0] && f.slots[0].batch.Empty) Transfer(ref f.workerLoad, ref f.slots[0].batch);
            else return false;
            f.xp++;
            if (f.xp % 3 == 0) f.rest = f.BreakSeconds;
            return true;
        }
    }
}
