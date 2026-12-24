using System;

namespace Potato
{
    public sealed partial class Farm
    {
        public const int MaxBeds=12, Rows=4, WashJob=MaxBeds, StoreJob=MaxBeds+1;
        public const int Varieties=3;
        public int[] plantingPlan={0,0,1,2};
        public bool[] manualField=new bool[Rows];
        public int nextPlant,nextDig;
        public int Area => owns[LandIV]?12:owns[LandIII]?9:owns[Land]?6:3;
        public float FieldRate => owns[LandIV]?1.4f:owns[LandIII]?1.2f:1;
        public bool Automated(int i) => !manualField[i/3];
        public static string Cultivar(int v) => v==1?"Wczesna":v==2?"Olbrzym":"Złota";
        public static int BaseYield(int v) => v==1?3:v==2?6:4;
        public static int BaseGrade(int v) => v==1?84:v==2?87:90;
        public static int BaseGrowth(int v) => v==1?15:v==2?34:22;
        // A seed choice applies to the next sowing, not a crop already in the ground.
        public int Variety(int i) => plots[i].soil>=Soil.Planted?plots[i].variety:plantingPlan[i/3];
        public string VarietyName(int i) => Cultivar(Variety(i));
        public int YieldFor(int i,bool enriched) => BaseYield(Variety(i))+(enriched?Active(Selector)?2:1:0);
        public int GradeFor(int i,bool enriched) =>
            Math.Min(100,BaseGrade(Variety(i))+(enriched?10:Active(Selector)?5:0));
        public float GrowthFor(int i) => BaseGrowth(Variety(i))*(GrowthSeconds/Growth)/GrowthRate;
        public int CropSize(int i) => YieldFor(i,plots[i].enriched);

        bool FieldsValid() => plantingPlan?.Length==Rows && manualField?.Length==Rows &&
            Array.TrueForAll(plantingPlan,v=>v>=0 && v<Varieties) &&
            (!owns[LandIII] || owns[Land]) && (!owns[LandIV] || owns[LandIII]) &&
            nextDig>=0 && nextDig<Area && nextPlant>=0 && nextPlant<Area;
    }

    public sealed partial class Business
    {
        public bool PlanCrop(int row,int variety)
        {
            if(row<0 || row>=f.Area/3 || variety<0 || variety>=Farm.Varieties) return false;
            f.plantingPlan[row]=variety;
            return true;
        }

        public bool ToggleField(int row)
        {
            if(row<0 || row>=f.Area/3) return false;
            f.manualField[row]=!f.manualField[row];
            return true;
        }
    }
}
