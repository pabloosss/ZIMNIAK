using System;

namespace Potato
{
    public sealed partial class Farm
    {
        public const int Surplus=42, Express=43, Premium=44, Guarantee=45, Pallet=46, Kiosk=47;
        public const int RawReserve=60, PalletSize=20;
        public float surplusTimer, kioskTimer;

        bool TradeValid() => (!owns[Express] || owns[Courier]) &&
            surplusTimer>=0 && surplusTimer<3600 && kioskTimer>=0 && kioskTimer<3600;

        int TradePrice(int price, int quality) =>
            Math.Max(Active(Guarantee) && quality>=80?8:2,price) + (quality>=95 && Active(Premium)?1:0);
    }

    public sealed partial class Business
    {
        // Only the two timers belong to the save. Animation cues refer to completed trades.
        public int SurplusSales { get; private set; }
        public int KioskSales { get; private set; }
        public int PalletsSent { get; private set; }
        public float CourierInterval => rules.machines[f.Active(Farm.Express)?Farm.Express:Farm.Courier].seconds;

        public int TickTrade(float dt)
        {
            if(!(dt>0) || float.IsInfinity(dt)) return 0;
            int money=SellSurplus(dt) + SellSnack(dt);
            unattended+=money;
            return money;
        }

        bool SaleDue(int id, bool ready, ref float timer, float dt)
        {
            if(!ready) { timer=0; return false; }
            var interval=rules.machines[id].seconds;
            timer+=dt;
            if(timer<interval) return false;
            timer%=interval;
            return true;
        }

        int SellSurplus(float dt)
        {
            if(!f.Active(Farm.Surplus)) return 0;
            int extra=f.rawStock.count-Farm.RawReserve;
            if(!SaleDue(Farm.Surplus,extra>0 && Intact(f.rawStock) && f.rawStock.stage==Stage.Raw,
                ref f.surplusTimer,dt)) return 0;
            Batch sold=default;
            Pour(ref f.rawStock,ref sold,Math.Min(10,extra));
            int money=sold.count*rules.products[0].price;
            RecordSale(money,0);
            SurplusSales++;
            return money;
        }

        int SellSnack(float dt)
        {
            if(!f.Active(Farm.Kiosk)) return 0;
            int first=-1,count=0;
            for(int i=0;i<Farm.StockCount;i++)
            {
                var batch=f.Stock(i);
                if(!ReadyToShip(batch)) continue;
                if(first<0) first=i;
                count+=batch.count;
            }
            // Reserve complete pallets only while a courier is actually collecting.
            bool reserved=f.autoCourier && f.Active(Farm.Pallet) && count%Farm.PalletSize==0;
            if(!SaleDue(Farm.Kiosk,first>=0 && !reserved,ref f.kioskTimer,dt)) return 0;
            ref Batch stock=ref f.Bin(first);
            int money=(int)Math.Round(f.PackPrice(rules,stock.quality,stock.flavor),MidpointRounding.AwayFromZero)+2+f.BonusAt(1);
            if(--stock.count==0) stock=default;
            if(count==1) f.courierTimer=0;
            RecordSale(money,1);
            KioskSales++;
            return money;
        }
    }
}
