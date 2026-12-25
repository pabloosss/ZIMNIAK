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
        public enum Goods { All, Products, Potatoes }
        public int truckGoods;            // Which goods the driver may take.
        public int truckPacks, truckRaw, truckHalf;  // What is on board: packets, potatoes and goods from a shorter line.
        public double truckValue;         // What the town will pay for it.
        public float truckWait, truckTrip; // Seconds since the first piece, and the part of the trip behind the van.

        public int TruckLoad => 20+10*extra[Driver];
        public int TruckCount => truckPacks+truckRaw+truckHalf;
        public int TruckFree => TruckLoad-TruckCount;
        public bool TruckHome => truckTrip==0;
        public bool DriverTakes(Goods what) => Active(Driver) && (truckGoods==0 || truckGoods==(int)what);
        // Somebody other than the player sells what lies in the chest.
        public bool GoodsCollected => autoCourier || Active(Kiosk) || DriverTakes(Goods.Products) || PeopleAt(Post.Stall)>0;
        // Goods the player should sell: all of them while nobody else does, later a heap that the driver cannot keep up with.
        public bool ChestWaits => DepotCount>0 && (!GoodsCollected || !autoCourier && DepotCount>=Math.Max(80,4*TruckLoad));

        bool DriverValid() =>
            truckPacks>=0 && truckRaw>=0 && truckHalf>=0 && (truckPacks==0 || FullLine) && (truckHalf==0 || workshop) && TruckCount<=TruckLoad &&
            truckValue>=0 && truckValue<MaxCash && (TruckCount>0 || truckValue==0) &&
            truckGoods>=0 && truckGoods<=2 && truckWait>=0 && truckWait<3600 && truckTrip>=0 && truckTrip<1 &&
            (owns[Driver] || TruckCount==0 && truckTrip==0 && truckGoods==0);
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

        public bool ChooseGoods(int goods)
        {
            if(!f.owns[Farm.Driver] || goods<0 || goods>2) return false;
            f.truckGoods=goods;
            return true;
        }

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
                if(!f.DriverTakes(f.DepotLot(i).stage==Stage.Raw?Farm.Goods.Potatoes:Farm.Goods.Products)) continue;
                int count=Math.Min(f.TruckFree,Spare(i));
                if(count<=0) continue;
                Stow(f.TakeLot(i,count));
                if(f.DepotCount==0) f.courierTimer=0;
                return;
            }
            int extra=f.rawStock.count-f.RawKept;
            if(!f.DriverTakes(Farm.Goods.Potatoes) || extra<=0 || !Intact(f.rawStock) || f.rawStock.stage!=Stage.Raw) return;
            Batch crop=default;
            Pour(ref f.rawStock,ref crop,Math.Min(extra,f.TruckFree));
            Stow(crop);
        }
        // The cargo drone serves contracts, which pay even more. Leave it one flight.
        int Spare(int kind)
        {
            var lot=f.DepotLot(kind);
            if(!IsPacks(lot) || !f.Active(Farm.Cargo) || !Array.Exists(f.contracts,c => !c.Empty && c.flavor==lot.flavor)) return lot.count;
            return Math.Max(0,lot.count-Math.Min(Farm.Capacity,f.CargoLoad));
        }
        void Stow(Batch goods)
        {
            if(goods.stage==Stage.Packed) f.truckPacks+=goods.count;
            else if(goods.stage==Stage.Raw) f.truckRaw+=goods.count;
            else f.truckHalf+=goods.count;
            f.truckValue+=Farm.TownBonus*f.GoodsPrice(rules,goods.stage,goods.quality,goods.flavor)*goods.count;
            TruckLoaded+=goods.count;
        }

        // The player can load the van too, straight from the pail.
        public int PreviewLoad()
        {
            if(!f.owns[Farm.Driver] || !f.TruckHome || f.grip.Present || !f.carrying) return 0;
            bool fits=ReadyToShip(f.hand) || Intact(f.hand);
            return fits?Math.Min(f.hand.count,f.TruckFree):0;
        }
        public int LoadFromPail()
        {
            int count=PreviewLoad();
            if(count==0) return 0;
            if(f.hand.stage==Stage.Raw)
            {
                Batch crop=default;
                Pour(ref f.hand,ref crop,count);
                Stow(crop);
            }
            else
            {
                Stow(new Batch(count,f.hand.quality,f.hand.stage) {flavor=f.hand.flavor});
                f.hand.count-=count;
                if(f.hand.count==0) f.hand=default;
            }
            return count;
        }
    }
}
