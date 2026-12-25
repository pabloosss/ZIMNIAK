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
        const float DockInterval=.5f;
        float dockDelay;
        public Batch PacksMoved { get; private set; }

        public bool ToggleDock(int i)
        {
            if(i!=0 || !f.owns[5]) return false;
            f.autoPack=!f.autoPack;
            return true;
        }

        // Fill existing orders first, without moving unfinished stock.
        // If no compatible box is open, look for a free one.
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
                else if(ReadyToShip(stock) && Alike(stock,packs) && stock.count<f.RackLimit) return i;
            }
            return empty;
        }

        public bool PackBlocked => f.autoPack && f.outCount>0 && ShelfLot()<0;

        // The returned index identifies the single receiving crate this frame.
        // Whatever does not fit waits in the store at the end of the belt.
        public int TickDocks(float dt)
        {
            PacksMoved=default;
            if(!(dt>0) || float.IsInfinity(dt) || !f.autoPack || !f.owns[5]) return -1;
            dockDelay=Math.Max(0,dockDelay-dt);
            if(dockDelay>0 || f.outCount==0) return -1;
            int bin=ToShelf(int.MaxValue);
            if(bin>=0) dockDelay=DockInterval;
            return bin;
        }
    }
}
