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
        public enum Goods { All, Packs, Potatoes }
        public int truckGoods;            // Which goods the driver may take.
        public int truckPacks, truckRaw;  // What is on board.
        public double truckValue;         // What the town will pay for it.
        public float truckWait, truckTrip; // Seconds since the first piece, and the part of the trip behind the van.

        public int TruckLoad => 20+10*extra[Driver];
        public int TruckCount => truckPacks+truckRaw;
        public int TruckFree => TruckLoad-TruckCount;
        public bool TruckHome => truckTrip==0;
        public bool DriverTakes(Goods what) => Active(Driver) && (truckGoods==0 || truckGoods==(int)what);
        // Somebody other than the player sells packets from the shelf.
        public bool PacksCollected => autoCourier || Active(Kiosk) || DriverTakes(Goods.Packs) || PeopleAt(Post.Stall)>0;

        bool DriverValid() =>
            truckPacks>=0 && truckRaw>=0 && (truckPacks==0 || workshop) && TruckCount<=TruckLoad &&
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
                RecordSale(money,f.truckPacks);
                unattended+=money;
                f.truckPacks=f.truckRaw=0;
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
            f.truckWait=0;
            return true;
        }

        // Packets go first, because they bring more. One place is served at a time.
        void LoadTruck()
        {
            if(f.DriverTakes(Farm.Goods.Packs))
            {
                // Without a motor on the packer the driver walks up to the end of the belt.
                if(!f.autoPack && f.outCount>0) { Stow(TakeOut(Math.Min(f.outCount,f.TruckFree))); return; }
                for(int i=0;i<Farm.StockCount;i++)
                {
                    ref Batch bin=ref f.Bin(i);
                    int count=ReadyToShip(bin)?Math.Min(f.TruckFree,Math.Min(bin.count,Spare(bin.flavor))):0;
                    if(count<=0) continue;
                    var packs=new Batch(count,bin.quality,Stage.Packed) {flavor=bin.flavor};
                    bin.count-=count;
                    if(bin.count==0) bin=default;
                    if(DispatchQuote(out _)==0) f.courierTimer=0;
                    Stow(packs);
                    return;
                }
            }
            int extra=f.rawStock.count-f.RawKept;
            if(!f.DriverTakes(Farm.Goods.Potatoes) || extra<=0 || !Intact(f.rawStock) || f.rawStock.stage!=Stage.Raw) return;
            Batch crop=default;
            Pour(ref f.rawStock,ref crop,Math.Min(extra,f.TruckFree));
            Stow(crop);
        }
        // The cargo drone serves contracts, which pay even more. Leave it one flight.
        int Spare(int flavor)
        {
            int total=0;
            for(int i=0;i<Farm.StockCount;i++) if(ReadyToShip(f.Stock(i)) && f.Stock(i).flavor==flavor) total+=f.Stock(i).count;
            bool wanted=f.Active(Farm.Cargo) && Array.Exists(f.contracts,c => !c.Empty && c.flavor==flavor);
            return total-(wanted?Math.Min(Farm.Capacity,f.CargoLoad):0);
        }
        void Stow(Batch goods)
        {
            if(goods.stage==Stage.Packed)
            {
                f.truckPacks+=goods.count;
                f.truckValue+=Farm.TownBonus*f.PackPrice(rules,goods.quality,goods.flavor)*goods.count;
            }
            else
            {
                f.truckRaw+=goods.count;
                f.truckValue+=Farm.TownBonus*f.RawPrice(rules,goods.quality)*goods.count;
            }
            TruckLoaded+=goods.count;
        }

        // The player can load the van too, straight from the pail.
        public int PreviewLoad()
        {
            if(!f.owns[Farm.Driver] || !f.TruckHome || f.grip.Present || !f.carrying) return 0;
            bool fits=ReadyToShip(f.hand) || Intact(f.hand) && f.hand.stage==Stage.Raw;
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
                Stow(new Batch(count,f.hand.quality,Stage.Packed) {flavor=f.hand.flavor});
                f.hand.count-=count;
                if(f.hand.count==0) f.hand=default;
            }
            return count;
        }
    }
}
