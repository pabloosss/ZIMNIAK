using System;

namespace Potato
{
    public sealed partial class Business
    {
        public readonly Farm f;
        public readonly Rules rules;
        public Business(Farm farm, Rules definitions) { f = farm; rules = definitions; ParkDrones(); }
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
            if(i==Farm.Intake) f.autoIntake=true;
            if(i==Farm.Courier) f.autoCourier=true;
            f.Bundle();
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
                    PlantLuck(p);
                    p.soil = Soil.Planted;
                    break;
                case Soil.Planted: p.soil = Soil.Wet; break;
                case Soil.Wet:
                    if (p.enriched || f.cash < Farm.FeedPrice) return false;
                    Pay(Farm.FeedPrice);
                    f.fed++;
                    p.enriched = true;
                    break;
                case Soil.Ripe:
                    Batch crop = new Batch(f.CropSize(i), f.GradeFor(i,p.enriched));
                    if(employee && !Fits(f.workerLoad.count,i)) return false;
                    f.Identify(ref crop);
                    Harvested(crop.count);
                    if (employee)
                    {
                        PayWage(WorkerPay);
                        LeaveSome(i,crop.count,crop.quality);
                        Move(ref crop,ref f.workerLoad,false);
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
            f.time += dt;
            f.played += dt;
            if (f.time >= Farm.Day)
            {
                f.time -= Farm.Day;
                f.day++;
                f.todaySold = f.income = f.expenses = f.produced = f.powerBill = f.wagesToday = 0;
            }
            TrackRate(dt);
            FindLitter();
            TickPests(dt);
            TickContracts(dt);
            TickDrones(dt);
            float tempo=f.FieldTempo;
            TickBoosts(dt);
            for (int i = 0; i < f.Area; i++)
            {
                var p = f.plots[i];
                Sprinkle(i);
                if (p.soil != Soil.Wet) continue;
                p.growth = Math.Min(1, p.growth + tempo * dt / f.GrowthFor(i));
                if (p.growth >= 1) p.soil = Soil.Ripe;
            }
            TickLane(dt);
            TickLine(dt);
            Watch(dt);
        }

        // Maja looks after the beds from the spade to the harvest. She keeps the bed she has chosen
        // until it needs nothing more, so she never turns back halfway.
        int workerBed=-1;
        public int WorkerTarget()
        {
            if (!f.owns[Farm.Worker] || f.workerPaused) return workerBed=-1;
            int target=Chore(f.workerLoad.count,carriedFrom,workerBed,-1,-1);
            workerBed=target<f.Area?target:-1;
            return target;
        }
        public bool WorkerAction(int target)
        {
            if (target < 0 || target != WorkerTarget()) return false;
            if (target >= f.Area)
            {
                if(Unload(ref f.workerLoad,target)==0) return false;
                f.xp++;
                return true;
            }
            return Pass(target,-1,TendBed,() => f.workerLoad.count);
        }
        bool TendBed(int target)
        {
            var p=f.plots[target];
            if(p.soil!=Soil.Ripe && Littered(target))
            {
                carriedFrom=target;
                return PickUp(target,f.workerLoad.count,t => Append(ref f.workerLoad,t))>0;
            }
            return p.pests>0 && p.soil==Soil.Wet?Brush(target):Field(target,true);
        }
    }
}
