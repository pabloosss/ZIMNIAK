using System;

namespace Potato
{
    public sealed partial class Farm
    {
        public const int MaxBeds=54, Rows=MaxBeds/3, WashJob=MaxBeds, StoreJob=MaxBeds+1, BasketJob=MaxBeds+2, SellJob=BasketJob+Rows;
        // The part of the farm that grandpa had fenced: ten fields.
        public const int OldLand=30;
        public const int Varieties=3;
        public int[] plantingPlan=new int[Rows];
        public bool[] manualField=new bool[Rows];
        // Beds are bought one at a time. Three beds make up a field with a common plan.
        public int land=1;
        public int Area => land;
        public int Fields => (land+2)/3;
        // Drones get faster with every field, so a larger farm never outgrows them.
        public float FieldRate => 1+.25f*(Fields-1);
        public bool Automated(int i) => !manualField[i/3];
        public static string Cultivar(int v) => v==1?"Wczesna":v==2?"Olbrzym":"Złota";
        public static int BaseYield(int v) => v==1?3:v==2?6:4;
        public static int BaseGrade(int v) => v==1?84:v==2?87:90;
        public static int BaseGrowth(int v) => v==1?15:v==2?34:22;
        // A seed choice applies to the next sowing, not a crop already in the ground.
        public int Variety(int i) => plots[i].soil>=Soil.Planted?plots[i].variety:plantingPlan[i/3];
        public string VarietyName(int i) => Cultivar(Variety(i));
        public int YieldFor(int i,bool enriched) => BaseYield(Variety(i))+(enriched?1:0)+levels[Compost];
        public int GradeFor(int i,bool enriched) =>
            Math.Min(100,BaseGrade(Variety(i))+(enriched?10:0));
        public float GrowthFor(int i) => BaseGrowth(Variety(i))/GrowthRate;
        // Beetles eat their share, but never the whole crop.
        public int CropSize(int i) => Math.Max(1,YieldFor(i,plots[i].enriched)*(plots[i].golden?2:1)-plots[i].pests);

        bool FieldsValid() => plantingPlan?.Length==Rows && manualField?.Length==Rows &&
            Array.TrueForAll(plantingPlan,v=>v>=0 && v<Varieties) &&
            land>=1 && land<=MaxBeds && Array.FindLastIndex(plots,p => p.soil!=Soil.Grass)<land;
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

        public bool PlanCrop(int row,int variety)
        {
            if(row<0 || row>=f.Fields || variety<0 || variety>=Farm.Varieties) return false;
            f.plantingPlan[row]=variety;
            return true;
        }

        public bool ToggleField(int row)
        {
            if(row<0 || row>=f.Fields) return false;
            f.manualField[row]=!f.manualField[row];
            return true;
        }
    }
}
