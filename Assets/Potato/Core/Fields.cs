using System;

namespace Potato
{
    public sealed partial class Farm
    {
        // A field is six large patches that touch each other. The code calls a patch a bed.
        public const int Patches=6, Rows=12, MaxBeds=Rows*Patches, WashJob=MaxBeds, StoreJob=MaxBeds+1, BasketJob=MaxBeds+2, SellJob=BasketJob+Rows;
        // The part of the farm that grandpa had fenced: six fields.
        public const int OldLand=6;
        // Behind the fence lies golden soil: every patch there gives twice as much.
        public static bool GoldenSoil(int bed) => bed>=OldLand*Patches;
        // What one patch gives without any upgrades, and how long it grows.
        public const int BaseYield=40, BaseGrade=90;
        public const float BaseGrowth=130;
        // Whole fields are bought, but counted in patches.
        public int land=Patches;
        public int Area => land;
        public int Fields => land/Patches;
        public static int FieldOf(int bed) => bed/Patches;
        // Drones get faster with every field, so a larger farm never outgrows them.
        public float FieldRate => 1+.35f*(Fields-1);
        public int YieldFor(bool enriched) => BaseYield+10*((enriched?1:0)+levels[Compost]);
        public static int GradeFor(bool enriched) => Math.Min(100,BaseGrade+(enriched?10:0));
        public float GrowthTime => BaseGrowth/GrowthRate;
        public int CropSize(int i) => YieldFor(plots[i].enriched)*(plots[i].golden?GoldenSoil(i) && plots[i].lucky?3:2:1);
        // What still lies on a ripe patch after the player has taken a part of it.
        public int CropLeft(int i) => Math.Max(1,CropSize(i)-plots[i].picked);

        bool FieldsValid() => land>=Patches && land<=MaxBeds && land%Patches==0 && Array.TrueForAll(plots,p => p.picked>=0 && (p.picked==0 || p.soil==Soil.Ripe)) && Array.FindLastIndex(plots,p => p.soil!=Soil.Grass)<land;
    }

    public sealed partial class Business
    {
        public int LandCost => PriceOfLand(f.Fields);
        // The land behind the old fence is large, so its prices rise more slowly.
        internal int PriceOfLand(int owned) =>
            (int)Math.Min(Farm.MaxCash,Math.Round(rules.land*Math.Pow(rules.landGrowth,Math.Min(owned,Farm.OldLand)-1)*Math.Pow(FarLandGrowth,Math.Max(0,owned-Farm.OldLand))));
        public const double FarLandGrowth=1.8;
        public bool BuyLand()
        {
            if(f.land>=Farm.MaxBeds || f.cash<LandCost) return false;
            Invest(LandCost);
            // A new field comes with a crop that waits to be picked.
            for(int i=f.land;i<f.land+Farm.Patches;i++) f.plots[i]=new Plot {soil=Soil.Ripe,growth=1,golden=Farm.GoldenSoil(i)};
            f.land+=Farm.Patches;
            return true;
        }
    }
}
