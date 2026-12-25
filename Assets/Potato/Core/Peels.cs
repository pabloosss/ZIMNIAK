using System;

namespace Potato
{
    // Peeling leaves waste in a barrel. A farmer from the village takes it away in whole bags and pays a little.
    public sealed partial class Farm
    {
        public const int PeelLimit=500, PeelBag=10, PeelPrice=2;
        public int peels, peelsSold;
        public float peelTimer;

        bool PeelsValid() => peels>=0 && peels<=PeelLimit && peelsSold>=0 && peelTimer>=0 && peelTimer<3600;
    }

    public sealed partial class Business
    {
        const float PeelRest=6;
        public int PeelSales { get; private set; }
        int SellPeels(float dt)
        {
            if(!SaleDue(f.peels>=Farm.PeelBag,ref f.peelTimer,dt,PeelRest)) return 0;
            int bags=f.peels/Farm.PeelBag, money=bags*Farm.PeelPrice;
            f.peels-=bags*Farm.PeelBag;
            f.peelsSold=(int)Math.Min(Farm.MaxCash,(long)f.peelsSold+bags*Farm.PeelBag);
            RecordSale(money,0);
            PeelSales++;
            return money;
        }
    }
}
