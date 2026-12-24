using System;

namespace Potato
{
    public sealed partial class Farm
    {
        public const int Boots=48, Grabber=49, Grate=50, AutoLoad=51, Thermostat=52, AutoUnload=53;
        public const float GrateX=2.6f, GrateZ=.36f;
        public bool basketRaised;
        public float WalkRate => Active(Boots)?1.3f:1;
        public float PickupReach => Active(Grabber)?5.5f:3.35f;
    }

    public sealed partial class Business
    {
        bool onGrate;
        int watching=-1, sensedCount;
        float dwell;
        public float ScanProgress {get; private set;}
        public bool Loading {get; private set;}

        public int CrossGrate(float x,float z)
        {
            bool inside=Math.Abs(x-Farm.GrateX)<.78f && Math.Abs(z-Farm.GrateZ)<.62f;
            bool entered=inside && !onGrate;
            onGrate=inside;
            if(!entered || !f.Active(Farm.Grate) || !f.carrying || f.grip.Present || f.hand.Empty) return 0;
            return ToCellar();
        }
        // Never take a package that is reserved for its neighbour or an enabled conveyor.
        public bool CanScan(int i)
        {
            if(i<0 || i>=6 || !f.owns[i] || f.grip.Present || !f.carrying || Reserved(i)) return false;
            Slot slot=f.slots[i];
            if(slot.belt>0) return false;
            if(!f.hand.Empty)
                return f.Active(Farm.AutoLoad) && slot.batch.Empty && (int)f.hand.stage==i && f.hand.done==0;
            return f.Active(Farm.AutoUnload) && slot.Ready(i) && (i==5?!f.autoPack:!f.owns[i+1]);
        }
        public bool TickScan(int i,float dt)
        {
            if(i!=watching || f.hand.count!=sensedCount || !CanScan(i))
            {
                watching=i;
                sensedCount=f.hand.count;
                dwell=ScanProgress=0;
                if(!CanScan(i)) return false;
            }
            if(!(dt>0)) return false;
            Loading=!f.hand.Empty;
            float seconds=rules.machines[Loading?Farm.AutoLoad:Farm.AutoUnload].seconds;
            dwell+=dt;
            ScanProgress=Math.Min(1,dwell/seconds);
            if(dwell<seconds) return false;
            dwell=ScanProgress=0;
            watching=-1;
            return UseStation(i);
        }
    }
}
