using System;

namespace Potato
{
    // Peeling leaves waste in a barrel. A farmer takes it for a few złoty,
    // and the starch works turns it into something worth more.
    public sealed partial class Farm
    {
        public const int Starch=60, PeelLimit=500, PeelBag=10;
        public int peels, peelsSold;
        public float starchTimer;
        public int StarchPrice => 2+2*Rank(Starch);

        bool PeelsValid() => peels>=0 && peels<=PeelLimit && peelsSold>=0 && starchTimer>=0 && starchTimer<3600;
    }

    public sealed partial class Business
    {
        public int StarchSales { get; private set; }
        // By hand: whole bags only, two złoty each.
        public int PeelValue => f.peels/Farm.PeelBag*2;

        int UsePeels(int price)
        {
            int bags=f.peels/Farm.PeelBag, money=bags*price;
            f.peels-=bags*Farm.PeelBag;
            f.peelsSold=(int)Math.Min(Farm.MaxCash,(long)f.peelsSold+bags*Farm.PeelBag);
            RecordSale(money,0);
            return money;
        }
        public bool SellPeels()
        {
            if(PeelValue==0) return false;
            UsePeels(2);
            return true;
        }
        int MakeStarch(float dt)
        {
            if(!f.Active(Farm.Starch)) return 0;
            if(!SaleDue(f.peels>=Farm.PeelBag,ref f.starchTimer,dt,rules.machines[Farm.Starch].seconds)) return 0;
            StarchSales++;
            return UsePeels(f.StarchPrice);
        }
    }
}
