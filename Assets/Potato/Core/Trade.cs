using System;

namespace Potato
{
    public sealed partial class Farm
    {
        public const int Surplus=42, Premium=44, Pallet=46;
        public const int RawReserve=60, PalletSize=20;
        public int SurplusLoad => Scaled(10*Rank(Surplus));
        public int PalletBonus => 10*Rank(Pallet);
        public float surplusTimer;

        bool TradeValid() => surplusTimer>=0 && surplusTimer<3600;

        int TradePrice(int price, int quality) =>
            Math.Max(2,price) + (quality>=95?Rank(Premium):0);
    }

    public sealed partial class Business
    {
        // Animation cues that refer to completed trades. They do not belong to the save.
        public int SurplusSales { get; private set; }
        public int PalletsSent { get; private set; }
        public float CourierInterval => rules.machines[Farm.Courier].seconds/f.LevelRate(Farm.Courier);

        public int TickTrade(float dt)
        {
            if(!(dt>0) || float.IsInfinity(dt)) return 0;
            int money=SellSurplus(dt) + SellPeels(dt);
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
    }
}
