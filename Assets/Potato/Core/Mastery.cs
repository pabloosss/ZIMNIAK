using System;

namespace Potato
{
    // Where an upgrade belongs. The first five follow the way of a potato, the others help everywhere.
    public enum Spot { Field, Crop, Line, Sales, Price, You, People, Drones }

    // Every place has four stars. A quarter of all its levels gives the first one, all of them the fourth.
    // Each star raises all prices for good, so no level is ever bought for nothing.
    public sealed partial class Farm
    {
        public const int Spots=8, SpotStars=4;
        public const double StarBonus=.02;
        // Equipment of every place, in the order in which it is worth buying.
        static readonly int[][] spotGear=
        {
            new[]{Sprinkler,Tools,Bell,Golden,Hives},
            new[]{Silo,Lane,Intake},
            new[]{0,1,2,3,4,5,Belts,Slices},
            new[]{Depot,Surplus,Driver,Courier},
            new int[0],
            new[]{Pail,Rake,Boots},
            new[]{Worker,Olek,Franek,Zosia,Staszek,Bartek,Kasia,Hania},
            new[]{Drone,Guard,Cargo}
        };
        static readonly int[][] spotLevels={new[]{Compost},new int[0],new[]{Tuning},new[]{NightShift},new[]{Brand,Orders},new int[0],new int[0],new int[0]};
        // All levels that can be bought in a place. The catalog lives in the data, and a test compares both.
        static readonly int[] spotTotals={188,41,91,53,40,25,78,26};
        public static int[] GearOf(Spot s) => spotGear[(int)s];
        public static int[] LevelsOf(Spot s) => spotLevels[(int)s];
        public static int LevelsIn(Spot s) => spotTotals[(int)s];

        public int Bought(Spot s)
        {
            int sum=0;
            foreach(int id in spotGear[(int)s]) sum+=Rank(id);
            foreach(int id in spotLevels[(int)s]) sum+=levels[id];
            // The first field was a gift, and so was the salt.
            if(s==Spot.Field) { sum+=Fields-1; foreach(int n in fieldLevels) sum+=n; }
            if(s==Spot.Price) for(int i=1;i<FlavorCount;i++) if(recipes[i]) sum++;
            return sum;
        }
        // Levels in a place that bring this many stars.
        public static int LevelsFor(Spot s,int stars) => (LevelsIn(s)*stars+SpotStars-1)/SpotStars;
        public int SpotStarsOf(Spot s) => Math.Min(SpotStars,Bought(s)*SpotStars/LevelsIn(s));
        public int MasteryStars
        {
            get
            {
                int sum=0;
                for(int i=0;i<Spots;i++) sum+=SpotStarsOf((Spot)i);
                return sum;
            }
        }
        public double MasteryFactor => 1+StarBonus*MasteryStars;
    }
}
