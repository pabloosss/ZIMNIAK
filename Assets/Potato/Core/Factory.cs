using System;

namespace Potato
{
    public sealed partial class Farm
    {
        public const int PressureWash=30, Polisher=31, BladeBank=32, OilFilter=33,
            SpiceMill=34, FilmReel=35, LandIII=36, LandIV=37,
            Consolidator=38, ShelfLoader=39, Bypass=40, FlowSensor=41;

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

        // Add bonuses as percentages of the base rate so one purchase cannot
        // multiply the speed of every other upgrade. Tuning levels scale the total.
        public float MachineRate(int i,int previewCount=-1)
        {
            int count=previewCount>=0?previewCount:slots[i].batch.count;
            float rate=Power;
            if(i==0 && Active(PressureWash)) rate+=count<=5?.5f:.2f;
            if(i==1 && Active(Polisher)) rate+=.2f;
            if(i==2 && Active(BladeBank)) rate+=count>=10?.5f:.2f;
            if(i==3)
            {
                if(Active(Thermostat)) rate+=.2f;
                if(Active(Bypass)) rate+=.2f;
            }
            if(i==4 && Active(SpiceMill)) rate+=.25f;
            if(previewCount<0 && Active(FlowSensor) && Jammed(i)) rate+=.35f;
            return rate*(1+.1f*levels[Tuning]);
        }
    }

    public sealed partial class Business
    {
        static int Portions(Batch b) => (b.count+4)/5;

        // Oil and seasoning go by the started five. Every packet needs its own film.
        int SupplyCost(Batch b)
        {
            int units=Portions(b);
            switch(b.stage)
            {
                case Stage.Sliced: return f.Active(Farm.OilFilter)?units:2*units;
                case Stage.Fried: return units*(1+rules.flavors[f.flavor].spice);
                case Stage.Salted: return f.Active(Farm.FilmReel)?b.count-(f.filmScraps+b.count)/3:b.count;
                default: return 0;
            }
        }

        // The cost is charged once at completion. Previously peeled tubers keep
        // the grade earned by hand. Only the remainder passes through the brush.
        int FinishSupplies(ref Batch batch)
        {
            int price=SupplyCost(batch);
            if(batch.stage==Stage.Washed && f.Active(Farm.Polisher))
            {
                f.Identify(ref batch);
                for(int j=batch.done;j<batch.count;j++)
                    batch.items[j].grade=Math.Min(100,batch.items[j].grade+5);
                batch=StackOf(batch.items);
            }
            if(batch.stage==Stage.Fried && f.Active(Farm.SpiceMill))
                batch.quality=Math.Min(100,batch.quality+10);
            if(batch.stage==Stage.Salted && f.Active(Farm.FilmReel))
                f.filmScraps=(f.filmScraps+batch.count)%3;
            return price;
        }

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

        // Both the player and the return feeder can resume an unfinished lot.
        void LoadStation(int i,ref Batch source)
        {
            Slot slot=f.slots[i];
            Transfer(ref source,ref slot.batch);
            slot.belt=0;
            slot.elapsed=slot.batch.done==0?0:rules.machines[i].seconds*slot.batch.done/slot.batch.count;
        }

        void LoadFromShelf()
        {
            for(int bin=0;bin<Farm.StockCount;bin++)
            {
                ref Batch stock=ref f.Bin(bin);
                int i=(int)stock.stage;
                if(stock.Empty || !CanLoad(i) || i>0 && f.slots[i-1].Ready(i-1)) continue;
                LoadStation(i,ref stock);
                HandOff(Farm.ShelfLoader,FirstBin+bin,i,f.slots[i].batch);
                return;
            }
        }

        bool RunRobot(float dt)
        {
            for(int i=3;i>=0;i--)
            {
                if(f.owns[i+1] || !CanUnload(i) || !CanLoad(i+2) || !f.slots[i+1].batch.Empty) continue;
                Slot source=f.slots[i], dest=f.slots[i+2];
                int fee=3*Portions(source.batch);
                if(f.cash<fee+SupplyCost(source.batch)) continue;
                robotStation=i+1;
                // The original slot stays accessible until the robot completes a stroke.
                if(!Cycle(ref f.robotCycle,dt,Farm.Bypass)) return true;
                Pay(fee);
                Finish(ref source.batch);
                Transfer(ref source.batch,ref dest.batch);
                source.elapsed=dest.elapsed=0;
                HandOff(Farm.Bypass,i,i+2,dest.batch);
                return true;
            }
            return false;
        }

        public void TickFactory(float dt,bool allowReturn=true)
        {
            factoryEvent=robotStation=-1;
            factoryLoad=default;
            if(!(dt>0) || float.IsInfinity(dt)) return;
            f.factoryDelay=Math.Max(0,f.factoryDelay-dt);
            if(f.factoryDelay>0) return;
            if(f.Active(Farm.Bypass) && RunRobot(dt)) return;
            if(allowReturn && f.Active(Farm.ShelfLoader)) LoadFromShelf();
        }
    }
}
