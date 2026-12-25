using System;

namespace Potato
{
    public sealed partial class Farm
    {
        public const int Surplus=42, Premium=44, Pallet=46, Kiosk=47;
        public const int RawReserve=60, PalletSize=20;
        public int SurplusLoad => 10*Rank(Surplus);
        public int PalletBonus => 10*Rank(Pallet);
        public float surplusTimer, kioskTimer;

        bool TradeValid() => surplusTimer>=0 && surplusTimer<3600 && kioskTimer>=0 && kioskTimer<3600;

        int TradePrice(int price, int quality) =>
            Math.Max(2,price) + (quality>=95?Rank(Premium):0);
    }

    public sealed partial class Business
    {
        // Only the two timers belong to the save. Animation cues refer to completed trades.
        public int SurplusSales { get; private set; }
        public int KioskSales { get; private set; }
        public int PalletsSent { get; private set; }
        public float CourierInterval => rules.machines[Farm.Courier].seconds/f.LevelRate(Farm.Courier);

        public int TickTrade(float dt)
        {
            if(!(dt>0) || float.IsInfinity(dt)) return 0;
            int money=SellSurplus(dt) + SellSnack(dt) + MakeStarch(dt);
            unattended+=money;
            return money;
        }

        bool SaleDue(bool ready, ref float timer, float dt, float interval)
        {
            if(!ready) { timer=0; return false; }
            timer+=dt;
            if(timer<interval) return false;
            timer%=interval;
            return true;
        }

        int SellSurplus(float dt)
        {
            if(!f.Active(Farm.Surplus)) return 0;
            int extra=f.rawStock.count-f.RawKept;
            if(!SaleDue(extra>0 && Intact(f.rawStock) && f.rawStock.stage==Stage.Raw,
                ref f.surplusTimer,dt,rules.machines[Farm.Surplus].seconds)) return 0;
            Batch sold=default;
            Pour(ref f.rawStock,ref sold,Math.Min(f.SurplusLoad,extra));
            int money=f.RawValue(rules,sold);
            f.CountRaw(sold.count);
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
            bool reserved=f.autoCourier && f.owns[Farm.Pallet] && count%Farm.PalletSize==0;
            if(!SaleDue(first>=0 && !reserved,ref f.kioskTimer,dt,rules.machines[Farm.Kiosk].seconds/f.LevelRate(Farm.Kiosk))) return 0;
            ref Batch stock=ref f.Bin(first);
            int money=(int)Math.Round(f.GoodsPrice(rules,stock.stage,stock.quality,stock.flavor),MidpointRounding.AwayFromZero)+2+(IsPacks(stock)?f.BonusAt(1):0);
            var piece=new Batch(1,stock.quality,stock.stage);
            if(--stock.count==0) stock=default;
            if(count==1) f.courierTimer=0;
            RecordSale(money,piece);
            KioskSales++;
            return money;
        }
    }
}
