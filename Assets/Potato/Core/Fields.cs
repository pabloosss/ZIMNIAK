using System;

namespace Potato
{
    public sealed partial class Farm
    {
        public const int MaxBeds=54, Rows=MaxBeds/3, WashJob=MaxBeds, StoreJob=MaxBeds+1, BasketJob=MaxBeds+2, SellJob=BasketJob+Rows;
        // The part of the farm that grandpa had fenced: ten fields.
        public const int OldLand=30;
        // What one bed gives without any upgrades, and how long it grows.
        public const int BaseYield=4, BaseGrade=90;
        public const float BaseGrowth=22;
        // Beds are bought one at a time. Three beds make up a field.
        public int land=1;
        public int Area => land;
        public int Fields => (land+2)/3;
        // Drones get faster with every field, so a larger farm never outgrows them.
        public float FieldRate => 1+.25f*(Fields-1);
        public int YieldFor(bool enriched) => BaseYield+(enriched?1:0)+levels[Compost];
        public static int GradeFor(bool enriched) => Math.Min(100,BaseGrade+(enriched?10:0));
        public float GrowthTime => BaseGrowth/GrowthRate;
        public int CropSize(int i) => YieldFor(plots[i].enriched)*(plots[i].golden?2:1);

        bool FieldsValid() => land>=1 && land<=MaxBeds && Array.FindLastIndex(plots,p => p.soil!=Soil.Grass)<land;
    }

    public sealed partial class Business
    {
        public int LandCost => PriceOfLand(f.land);
        // The land behind the old fence is large, so its prices rise more slowly.
        internal int PriceOfLand(int owned) =>
            (int)Math.Min(Farm.MaxCash,Math.Round(rules.land*Math.Pow(rules.landGrowth,Math.Min(owned,Farm.OldLand)-1)*Math.Pow(FarLandGrowth,Math.Max(0,owned-Farm.OldLand))));
        const double FarLandGrowth=1.16;
        public bool BuyLand()
        {
            if(f.land>=Farm.MaxBeds || f.cash<LandCost) return false;
            Invest(LandCost);
            f.land++;
            return true;
        }
    }
}
