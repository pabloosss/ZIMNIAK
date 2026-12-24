using System;

namespace Potato
{
    public sealed partial class Farm
    {
        public bool autoPack;
        public bool autoWash; // Read only by the legacy save migration.
    }

    public sealed partial class Business
    {
        const float DockInterval=.7f;
        float dockDelay;
        public Batch PacksMoved { get; private set; }
        internal int mergedLoads;

        public bool ToggleDock(int i)
        {
            if(i!=0 || !f.owns[5]) return false;
            f.autoPack=!f.autoPack;
            return true;
        }

        // Fill existing orders first, without changing their quality or moving
        // unfinished stock. If no compatible box is open, look for a free one.
        int PackDestination(Batch packs)
        {
            int empty=-1;
            for(int i=0;i<Farm.StockCount;i++)
            {
                Batch stock=f.Stock(i);
                if(stock.Empty)
                {
                    if(empty<0) empty=i;
                }
                else if(f.Active(Farm.Consolidator) && ReadyToShip(stock) &&
                    stock.quality==packs.quality && stock.flavor==packs.flavor && stock.count<Farm.Capacity) return i;
            }
            return empty;
        }

        public bool PackBlocked => f.autoPack && CanUnload(5) && PackDestination(f.slots[5].batch)<0;

        // The returned index identifies the single receiving crate this frame.
        // Partial transfers leave the rest in the packer, blocking its inlet.
        public int TickDocks(float dt)
        {
            PacksMoved=default;
            if(!(dt>0) || float.IsInfinity(dt) || !f.autoPack || !f.owns[5]) return -1;
            dockDelay=Math.Max(0,dockDelay-dt);
            if(dockDelay>0 || !CanUnload(5)) return -1;
            Slot packer=f.slots[5];
            int bin=PackDestination(packer.batch);
            if(bin<0) return -1;
            ref Batch stock=ref f.Bin(bin);
            int count=Math.Min(packer.batch.count,Farm.Capacity-stock.count);
            PacksMoved=new Batch(count,packer.batch.quality,Stage.Packed) {flavor=packer.batch.flavor};
            if(stock.Empty) stock=PacksMoved;
            else
            {
                stock.count+=count;
                mergedLoads++;
            }
            packer.batch.count-=count;
            if(packer.batch.Empty)
            {
                packer.batch=default;
                packer.elapsed=0;
            }
            dockDelay=f.Active(Farm.Consolidator)?rules.machines[Farm.Consolidator].seconds:DockInterval;
            return bin;
        }
    }
}
