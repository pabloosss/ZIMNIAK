using System;

namespace Potato
{
    // Where every field lies. There are four columns: two next to the lane and one more behind each of them.
    // A field is six patches wide and four deep, and the patches touch each other.
    public static class FieldLayout
    {
        public const int Across=6, Deep=4, Columns=4, Lines=5;
        public const float FieldWidth=28, FieldDepth=18, Width=FieldWidth/Across, Depth=FieldDepth/Deep;
        // From one field to the next one in the column, and the middle of the northern line of fields.
        public const float Step=FieldDepth+2.6f, First=-18.6f;
        // The middle of the columns. The outer ones lie behind a lane of their own.
        const float NearEast=19.7f, NearWest=-13.1f, Aside=FieldWidth+3.6f;
        // The nearest fields come first, and always one on each side of the lane.
        static readonly int[] line={0,1,0,2,1,3,2,4,3,4};
        static readonly bool[] outer={false,false,true,false,true,false,true,false,true,true};
        public static bool East(int field) => field%2==0;
        public static bool Outer(int field) => outer[field/2];
        public static int Line(int field) => line[field/2];
        // From the west, 0 to 3.
        public static int Column(int field) => East(field)?Outer(field)?3:2:Outer(field)?0:1;
        public static float Middle(int field) => East(field)?NearEast+(Outer(field)?Aside:0):NearWest-(Outer(field)?Aside:0);
        public static float Centre(int field) => First-Step*Line(field);
        public static float X(int i) => Middle(Farm.FieldOf(i))+(i%Across-(Across-1)*.5f)*Width;
        public static float Z(int i) => Centre(Farm.FieldOf(i))+((Deep-1)*.5f-i%Farm.Patches/Across)*Depth;
        // How deep a point lies inside a field, in metres from its edge. Negative outside.
        public static float Inside(int field,float x,float z) =>
            Math.Min(FieldWidth/2-Math.Abs(x-Middle(field)),FieldDepth/2-Math.Abs(z-Centre(field)));
        // The patch under a point or at most this far from it, or -1.
        public static int At(float x,float z,float margin,int fields)
        {
            for(int field=0;field<fields;field++)
            {
                if(Inside(field,x,z)<-margin) continue;
                int across=Math.Max(0,Math.Min(Across-1,(int)((x-Middle(field)+FieldWidth/2)/Width)));
                int deep=Math.Max(0,Math.Min(Deep-1,(int)((Centre(field)+FieldDepth/2-z)/Depth)));
                return field*Farm.Patches+deep*Across+across;
            }
            return -1;
        }
        // The southern edge of the first so many fields.
        public static float South(int fields)
        {
            float least=0;
            for(int i=0;i<fields;i++) least=Math.Min(least,Centre(i)-FieldDepth/2);
            return least;
        }
        // A patch has four quarters, and each of them is picked at once.
        public static float QuarterX(int patch,int quarter) => X(patch)+(quarter%2*2-1)*Width/4;
        public static float QuarterZ(int patch,int quarter) => Z(patch)+(1-quarter/2*2)*Depth/4;
    }

    public sealed partial class Farm
    {
        // A field is twenty-four patches that touch each other. The code calls a patch a bed.
        public const int Patches=FieldLayout.Across*FieldLayout.Deep, Rows=FieldLayout.Columns*FieldLayout.Lines, Quarters=4,
            MaxBeds=Rows*Patches, WashJob=MaxBeds, StoreJob=MaxBeds+1, BasketJob=MaxBeds+2, SellJob=BasketJob+Rows;
        // The part of the farm that grandpa had fenced: six fields.
        public const int OldLand=6;
        // Behind the fence lies golden soil: every patch there gives twice as much.
        public static bool GoldenSoil(int bed) => bed>=OldLand*Patches;
        // What one patch gives without any upgrades, and how long it grows.
        public const int BaseYield=14, SoilYield=4, CropGrade=100;
        public const float BaseGrowth=130;
        // Every field has levels of its own, and each of them adds a half of what it gave at the start.
        public const int FieldLevels=5;
        public const float LevelYield=.5f;
        public int[] fieldLevels=new int[Rows];
        // Whole fields are bought, but counted in patches.
        public int land=Patches;
        public int Area => land;
        public int Fields => land/Patches;
        public static int FieldOf(int bed) => bed/Patches;
        // Drones get faster with every field, so a larger farm never outgrows them.
        public float FieldRate => 1+.2f*(Fields-1);
        // The highest level of any field.
        public int TopField { get { int best=0; foreach(int n in fieldLevels) best=Math.Max(best,n); return best; } }
        // One patch of a field at a level.
        public int YieldAt(int level) => (int)Math.Round((BaseYield+SoilYield*levels[Compost])*(1+LevelYield*level));
        public int YieldOf(int field) => YieldAt(fieldLevels[field]);
        public int BestYield { get { int best=0; for(int i=0;i<Fields;i++) best=Math.Max(best,YieldOf(i)); return best; } }
        // The whole field at once, without the luck.
        public int FieldCrop(int field,int level) => Patches*YieldAt(level)*(field>=OldLand?2:1);
        public float GrowthTime => BaseGrowth/GrowthRate;
        public int CropSize(int i) => YieldOf(FieldOf(i))*(plots[i].golden?GoldenSoil(i) && plots[i].lucky?3:2:1);
        // What still lies on a ripe patch after the player has taken a part of it.
        public int CropLeft(int i) => Math.Max(1,CropSize(i)-plots[i].picked);

        bool FieldsValid()
        {
            if(land<Patches || land>MaxBeds || land%Patches!=0 || fieldLevels?.Length!=Rows) return false;
            for(int i=0;i<Rows;i++) if(fieldLevels[i]<0 || fieldLevels[i]>FieldLevels || fieldLevels[i]>0 && i>=Fields) return false;
            return Array.TrueForAll(plots,p => p.picked>=0 && p.cut>=0 && p.cut<1<<Quarters && (p.picked==0 && p.cut==0 || p.soil==Soil.Ripe)) &&
                Array.FindLastIndex(plots,p => p.soil!=Soil.Empty)<land;
        }
    }

    public sealed partial class Business
    {
        public int LandCost => PriceOfLand(f.Fields);
        // The land behind the old fence is large, so its prices rise more slowly.
        internal int PriceOfLand(int owned) =>
            (int)Math.Min(Farm.MaxCash,Math.Round(rules.land*Math.Pow(rules.landGrowth,Math.Min(owned,Farm.OldLand)-1)*Math.Pow(FarLandGrowth,Math.Max(0,owned-Farm.OldLand))));
        public const double FarLandGrowth=1.5;
        public bool BuyLand()
        {
            if(f.land>=Farm.MaxBeds || f.cash<LandCost) return false;
            Invest(LandCost);
            // A new field comes with a crop that waits to be picked.
            for(int i=f.land;i<f.land+Farm.Patches;i++) f.plots[i]=new Plot {soil=Soil.Ripe,growth=1,golden=Farm.GoldenSoil(i)};
            f.land+=Farm.Patches;
            return true;
        }

        // The next level of a single field. The first one costs a part of what the field itself did.
        public const double FieldShare=.5, FieldGrowth=2.3;
        public int FieldPrice(int field) => FieldPrice(field,f.fieldLevels[field]);
        internal int FieldPrice(int field,int level) =>
            (int)Math.Min(Farm.MaxCash,Math.Round((field==0?rules.land*.5:PriceOfLand(field))*FieldShare*Math.Pow(FieldGrowth,level)));
        public bool FieldMaxed(int field) => f.fieldLevels[field]>=Farm.FieldLevels;
        public bool RaiseField(int field)
        {
            if(field<0 || field>=f.Fields || FieldMaxed(field) || f.cash<FieldPrice(field)) return false;
            Invest(FieldPrice(field));
            f.fieldLevels[field]++;
            return true;
        }
        // For the campaign: the field that is closest to its next level.
        public int CheapestField
        {
            get
            {
                int best=-1;
                for(int i=0;i<f.Fields;i++) if(!FieldMaxed(i) && (best<0 || FieldPrice(i)<FieldPrice(best))) best=i;
                return best;
            }
        }
        // The field whose next level gives the most for the money, or -1.
        public int BestField
        {
            get
            {
                int best=-1;
                double most=0;
                for(int i=0;i<f.Fields;i++)
                {
                    if(FieldMaxed(i)) continue;
                    double worth=(f.FieldCrop(i,f.fieldLevels[i]+1)-f.FieldCrop(i,f.fieldLevels[i]))/(double)FieldPrice(i);
                    if(worth>most) { best=i; most=worth; }
                }
                return best;
            }
        }
    }
}
