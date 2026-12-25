using System;

namespace Potato
{
    // The player's own driver. The van loads packets and spare potatoes by itself, takes
    // them to the town and brings back more money than the buying station pays.
    public sealed partial class Farm
    {
        public const int Driver=62, Truck=63;
        public const double TownBonus=1.2;
        // The van waits this long for more goods once something is on board.
        public const float LoadingTime=12;
        public int truckPacks, truckRaw, truckHalf;  // What is on board: packets, potatoes and goods from a shorter line.
        public double truckValue;         // What the town will pay for it.
        public float truckWait, truckTrip; // Seconds since the first piece, and the part of the trip behind the van.

        public static int TruckAt(int level) => 10*(int)System.Math.Round(2*System.Math.Pow(1.5,level-1));
        public int TruckLoad => TruckAt(1+extra[Driver]);
        public int TruckCount => truckPacks+truckRaw+truckHalf;
        public int TruckFree => TruckLoad-TruckCount;
        public bool TruckHome => truckTrip==0;
        // Somebody other than the player sells what lies in the chest.
        public bool GoodsCollected => Active(Courier) || Active(Driver) || PeopleAt(Post.Stall)>0;
        // Goods the player should sell: all of them while nobody else does, later a heap that the driver cannot keep up with.
        public bool ChestWaits => DepotCount>0 && (!GoodsCollected || !Active(Courier) && DepotCount>=Math.Max(80,4*TruckLoad));

        bool DriverValid() =>
            truckPacks>=0 && truckRaw>=0 && truckHalf>=0 && (truckPacks==0 || FullLine) && (truckHalf==0 || workshop) && TruckCount<=TruckLoad &&
            truckValue>=0 && truckValue<MaxCash && (TruckCount>0 || truckValue==0) &&
            truckWait>=0 && truckWait<3600 && truckTrip>=0 && truckTrip<1 &&
            (owns[Driver] || TruckCount==0 && truckTrip==0);
    }

    public sealed partial class Business
    {
        const float DriverStep=.5f;
        float driverDelay;
        // Counters for effects.
        public int TruckLoaded { get; private set; }
        public int TownSales { get; private set; }
        public float TripTime => rules.machines[Farm.Driver].seconds/(1+.15f*f.Rank(Farm.Truck));
        public int TruckQuote => f.TruckCount==0?0:
            (int)Math.Min(Farm.MaxCash/2,Math.Round(f.truckValue)+f.BonusAt(f.truckPacks)+f.PalletBonus*Pallets(f.truckPacks));

        // Returns the money brought by a sale in the town, or zero.
        public int TickDriver(float dt)
        {
            if(!(dt>0) || float.IsInfinity(dt) || !f.owns[Farm.Driver]) return 0;
            if(!f.TruckHome) return Drive(dt);
            if(!f.Active(Farm.Driver)) return 0;
            driverDelay=Math.Max(0,driverDelay-dt);
            if(driverDelay==0 && f.TruckFree>0)
            {
                driverDelay=DriverStep;
                LoadTruck();
            }
            if(f.TruckCount==0) { f.truckWait=0; return 0; }
            f.truckWait+=dt;
            if(f.TruckFree==0 || f.truckWait>=Farm.LoadingTime) SendTruck();
            return 0;
        }
        // A trip that has started always ends, even if the driver is told to stop.
        int Drive(float dt)
        {
            float before=f.truckTrip;
            f.truckTrip+=dt/TripTime;
            int money=0;
            if(before<.5f && f.truckTrip>=.5f && f.TruckCount>0)
            {
                money=TruckQuote;
                if(f.truckRaw>0) f.CountRaw(f.truckRaw);
                PalletsSent+=Pallets(f.truckPacks);
                RecordSale(money,f.truckPacks,f.truckHalf);
                unattended+=money;
                f.truckPacks=f.truckRaw=f.truckHalf=0;
                f.truckValue=0;
                TownSales++;
            }
            if(f.truckTrip>=1) f.truckTrip=0;
            return money;
        }
        public bool SendTruck()
        {
            if(!f.owns[Farm.Driver] || !f.TruckHome || f.TruckCount==0) return false;
            f.truckTrip=.0001f;
            f.trips++;
            f.truckWait=0;
            return true;
        }

        // Goods go first, because they bring more. One place is served at a time.
        void LoadTruck()
        {
            for(int i=0;i<f.DepotKinds;i++)
            {
                int count=Math.Min(f.TruckFree,Spare(i));
                if(count<=0) continue;
                Stow(f.TakeLot(i,count));
                if(f.DepotCount==0) f.courierTimer=0;
                return;
            }
            int extra=f.rawStock.count-f.RawKept;
            if(extra<=0 || !Intact(f.rawStock) || f.rawStock.stage!=Stage.Raw) return;
            Batch crop=default;
            Pour(ref f.rawStock,ref crop,Math.Min(extra,f.TruckFree));
            Stow(crop);
        }
        // The cargo drone serves contracts, which pay even more. Leave it one flight.
        int Spare(int kind)
        {
            var lot=f.DepotLot(kind);
            if(!IsPacks(lot) || !f.Active(Farm.Cargo) || PacksLot!=kind) return lot.count;
            return Math.Max(0,lot.count-Math.Min(Farm.Capacity,f.CargoLoad));
        }
        void Stow(Batch goods)
        {
            if(goods.stage==Stage.Packed) f.truckPacks+=goods.count;
            else if(goods.stage==Stage.Raw) f.truckRaw+=goods.count;
            else f.truckHalf+=goods.count;
            f.truckValue+=Farm.TownBonus*f.GoodsPrice(rules,goods.stage,goods.quality)*goods.count;
            TruckLoaded+=goods.count;
        }

        // The player can load the van too, straight from the vacuum.
        int PreviewLoad() => f.owns[Farm.Driver] && f.TruckHome && (ReadyToShip(f.hand) || Intact(f.hand))?Math.Min(f.hand.count,f.TruckFree):0;
    }
}
