using System;

namespace Potato
{
    public sealed partial class Farm
    {
        public const int PressureWash=30, Polisher=31, BladeBank=32, OilFilter=33,
            SpiceMill=34, FilmReel=35, ShelfLoader=36, FactoryCrane=37,
            Consolidator=38, DispatchArm=39, Bypass=40, FlowSensor=41;

        public int filmScraps;
        public float factoryDelay, robotCycle;

        public bool FactoryValid()
        {
            for(int i=0;i<6;i++) if(owns[PressureWash+i] && !owns[i]) return false;
            return filmScraps>=0 && filmScraps<3 && (filmScraps==0 || owns[FilmReel]) &&
                robotCycle>=0 && robotCycle<1 && (robotCycle==0 || owns[Bypass]) &&
                factoryDelay>=0 && factoryDelay<3600;
        }

        public bool Jammed(int i) => i>0 && slots[i-1].Ready(i-1) && slots[i-1].belt==0 &&
            !slots[i].batch.Empty && !slots[i].Ready(i);

        public float MachineRate(int i)
        {
            float rate=Power;
            if(i==0 && Active(PressureWash)) rate*=slots[i].batch.count<=5?3:1.5f;
            if(i==2 && Active(BladeBank) && slots[i].batch.count>=10) rate*=2;
            if(i==3 && Active(Thermostat)) rate*=1.2f;
            if(Active(FlowSensor) && Jammed(i)) rate*=2;
            return rate;
        }
    }

    public sealed partial class Business
    {
        static int Portions(Batch b) => (b.count+4)/5;

        int SupplyCost(Batch b)
        {
            int units=Portions(b);
            switch(b.stage)
            {
                case Stage.Sliced: return f.Active(Farm.OilFilter)?units:2*units;
                case Stage.Fried: return units;
                case Stage.Salted: return f.Active(Farm.FilmReel)?units-(f.filmScraps+units)/3:units;
                default: return 0;
            }
        }

        // All three ways to finish a step share the same bill and quality rules.
        int FinishSupplies(ref Batch batch)
        {
            int price=SupplyCost(batch);
            if(batch.stage==Stage.Washed && f.Active(Farm.Polisher))
            {
                f.Identify(ref batch);
                for(int j=0;j<batch.count;j++)
                    batch.items[j].grade=Math.Min(100,batch.items[j].grade+5);
                batch=StackOf(batch.items);
            }
            if(batch.stage==Stage.Fried && f.Active(Farm.SpiceMill))
                batch.quality=Math.Min(100,batch.quality+15);
            if(batch.stage==Stage.Salted && f.Active(Farm.FilmReel))
                f.filmScraps=(f.filmScraps+Portions(batch))%3;
            return price;
        }

        // A transient hand-off for the view. Stations are 0..5, bins are 6..11.
        // Only the destination owns the lot, even when saving during the animation.
        internal const int FirstBin=6;
        internal int factoryEvent=-1, factoryFrom, factoryTo, robotStation=-1;
        internal Batch factoryLoad;

        void HandOff(int module,int from,int to,Batch load)
        {
            factoryEvent=module;
            factoryFrom=from;
            factoryTo=to;
            factoryLoad=load;
            f.factoryDelay=module==Farm.Bypass?DockInterval:rules.machines[module].seconds;
        }

        bool CanLoad(int i) => i>=0 && i<6 && f.owns[i] && f.slots[i].batch.Empty &&
            f.slots[i].belt==0 && !Reserved(i);

        bool CanUnload(int i) => f.owns[i] && f.slots[i].Ready(i) &&
            f.slots[i].batch.done==0 && f.slots[i].belt==0;

        bool LoadFromShelf()
        {
            for(int bin=3;bin<=5;bin+=2)
            {
                ref Batch stock=ref f.Bin(bin);
                int i=(int)stock.stage;
                if(stock.Empty || stock.done!=0 || !CanLoad(i)) continue;
                Slot slot=f.slots[i];
                Move(ref stock,ref slot.batch,false);
                slot.elapsed=0;
                HandOff(Farm.ShelfLoader,FirstBin+bin,i,slot.batch);
                return true;
            }
            return false;
        }

        bool MergeShelves()
        {
            ref Batch source=ref f.Bin(5);
            ref Batch dest=ref f.Bin(3);
            if(source.Empty || dest.Empty || source.done!=0 || dest.done!=0 ||
                source.stage!=dest.stage || source.count+dest.count>Farm.Capacity) return false;
            Batch load=source;
            if(source.stage<=Stage.Peeled) Move(ref source,ref dest,false);
            else
            {
                // Keep unlike chip grades separate, including across price thresholds.
                if(source.quality!=dest.quality) return false;
                dest.count+=source.count;
                source=default;
            }
            HandOff(Farm.Consolidator,FirstBin+5,FirstBin+3,load);
            return true;
        }

        bool Buffer(int i,int module)
        {
            for(int bin=3;bin<=5;bin+=2)
            {
                if(!f.Stock(bin).Empty) continue;
                Slot slot=f.slots[i];
                Move(ref slot.batch,ref f.Bin(bin),false);
                slot.elapsed=0;
                HandOff(module,i,FirstBin+bin,f.Stock(bin));
                return true;
            }
            return false;
        }

        bool SendPacks()
        {
            for(int a=0;a<Farm.StockCount;a+=2)
            {
                if(!f.Stock(a).Empty) continue;
                for(int b=3;b<=5;b+=2)
                {
                    Batch lot=f.Stock(b);
                    if(lot.Empty || lot.stage!=Stage.Packed || lot.done!=0) continue;
                    Move(ref f.Bin(b),ref f.Bin(a),false);
                    HandOff(Farm.DispatchArm,FirstBin+b,FirstBin+a,lot);
                    return true;
                }
                // A free dispatch bay belongs to the existing packer dock.
                return false;
            }
            return f.autoPack && CanUnload(5) && Buffer(5,Farm.DispatchArm);
        }

        bool Bridge(int i) => i<4 && f.Active(Farm.Bypass) && !f.owns[i+1] && f.owns[i+2];

        bool RunRobot(float dt)
        {
            for(int i=3;i>=0;i--)
            {
                if(!Bridge(i) || !CanUnload(i) || !CanLoad(i+2) || !f.slots[i+1].batch.Empty) continue;
                Slot source=f.slots[i], dest=f.slots[i+2];
                int fee=3*Portions(source.batch);
                if(f.cash<fee+SupplyCost(source.batch)) continue;
                robotStation=i+1;
                // The original slot stays accessible until the robot completes a stroke.
                if(!Cycle(ref f.robotCycle,dt,Farm.Bypass)) return false;
                Pay(fee);
                Finish(ref source.batch);
                Transfer(ref source.batch,ref dest.batch);
                source.elapsed=dest.elapsed=0;
                HandOff(Farm.Bypass,i,i+2,dest.batch);
                return true;
            }
            return false;
        }

        public void TickFactory(float dt)
        {
            factoryEvent=robotStation=-1;
            factoryLoad=default;
            if(!(dt>0) || float.IsInfinity(dt)) return;
            f.factoryDelay=Math.Max(0,f.factoryDelay-dt);
            if(f.factoryDelay>0) return;
            // Leave B1 for the worker and the washer dock. A moving belt and a
            // bridge across a missing machine take priority over the buffer.
            if(f.Active(Farm.Bypass) && RunRobot(dt)) return;
            if(f.Active(Farm.DispatchArm) && SendPacks()) return;
            if(f.Active(Farm.Consolidator) && MergeShelves()) return;
            if(f.Active(Farm.ShelfLoader) && LoadFromShelf()) return;
            if(!f.Active(Farm.FactoryCrane)) return;
            for(int i=4;i>=0;i--)
            {
                if(!CanUnload(i) || Bridge(i) || CanLoad(i+1)) continue;
                Buffer(i,Farm.FactoryCrane);
                return;
            }
        }
    }
}
