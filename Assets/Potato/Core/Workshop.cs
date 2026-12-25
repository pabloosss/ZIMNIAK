using System;

namespace Potato
{
    // The farm starts by selling raw potatoes. The garage and everything that
    // serves the chip line stay closed until the player buys the workshop.
    public sealed partial class Farm
    {
        public bool workshop;

        // Without a chip line there is nothing to keep raw potatoes for.
        public int RawKept => workshop?RawReserve:0;

        // Fertilized potatoes bring half as much again. Golden potatoes and the streak raise this price too.
        public double RawPrice(Rules rules,int quality) =>
            rules.products[0].price*(quality>=95?1.5:1)*(1+.1*stars)*ZealFactor;
        // Rounded down, so that selling one by one never pays more than a full pail.
        internal int RawValue(Rules rules,Batch crop) =>
            (int)Math.Floor(RawPrice(rules,crop.quality)*crop.count+1e-6);
    }

    public sealed partial class Business
    {
        // The garage opens together with its first machine.
        public bool OpenWorkshop() => !f.workshop && BuildStation();
    }
}
