using System;

namespace Potato
{
    [Serializable] public class Level { public string label, description; public int cost, max; public float growth; }
    [Serializable] public class Flavor { public string label, color; public int cost, price, spice; }

    // Long-term progress: repeatable upgrades, recipes, a chain of orders, earnings
    // while the game is closed and a fresh start with a permanent bonus.
    public sealed partial class Farm
    {
        public const int Brand=0, Tuning=1, Compost=2, Grid=3, Orders=4, NightShift=5, LevelCount=6;
        public const int FlavorCount=5;
        public const int MaxCash=2000000000;
        // The price of the next level of anything. Long lists of levels rise more slowly near the end, so that
        // even the last one can be paid for and each is dearer than the one before.
        const double Knee=5e6, TopPrice=1.2e9;
        internal static int PriceOn(int cost,double growth,int max,int level)
        {
            double price=cost*Math.Pow(growth,level), last=cost*Math.Pow(growth,max-1);
            if(price>Knee && last>TopPrice) price=Knee*Math.Pow(price/Knee,Math.Log(TopPrice/Knee)/Math.Log(last/Knee));
            return (int)Math.Min(MaxCash,Math.Round(price));
        }
        public int[] levels=new int[LevelCount];
        public bool[] recipes={true,false,false,false,false};
        public int flavor, order, orderDone, stars;     // The flavour of the last row that was salted.
        public double earned;           // Income of the current farm. Decides how many stars it is worth.
        public float autoRate;          // Smoothed net income of unattended sales, zł per second.
        public long savedAt;            // Unix time in seconds.

        // Pieces that go through a machine for one złoty of power.
        public const int UnitsPerZloty=10;
        public double PriceFactor => (1+.08*levels[Brand])*(1+.1*stars)*Heritage*ZealFactor*FieldFactor*MasteryFactor;
        // A larger farm has a better name in town, so every field raises all prices.
        public const double FieldBonus=.025;
        public double FieldFactor => 1+FieldBonus*(Fields-1);
        // Every recipe makes all packets dearer, so the line can make each flavour in turn.
        public int RecipePrice(Rules rules)
        {
            int sum=0;
            for(int i=0;i<FlavorCount;i++) if(recipes[i]) sum+=rules.flavors[i].price;
            return sum;
        }

        // Orders stop growing at 120 packets. An endless rise would make packet prices irrelevant.
        const int LargestOrder=18;
        public static int OrderSize(int n) => 12+6*Math.Min(n,LargestOrder);
        public int OrderReward(int n)
        {
            n=Math.Min(n,LargestOrder);
            return (int)Math.Round((18+12*n+n*n)*(1+.15*levels[Orders])*(1+.1*stars));
        }
        // A large delivery may complete several orders in a row.
        public int BonusAt(int count)
        {
            int sum=0, n=order, left=orderDone+count;
            while(left>=OrderSize(n))
            {
                left-=OrderSize(n);
                sum+=OrderReward(n++);
            }
            return sum;
        }
        internal void AdvanceOrder(int count)
        {
            orderDone+=count;
            while(orderDone>=OrderSize(order)) orderDone-=OrderSize(order++);
        }

        // Every next star asks for much more than the one before: the income grows with the cube of their number.
        public const double StarIncome=250000;
        public static double StarAt(int number) => StarIncome*Math.Pow(number,3);
        public int StarsAvailable
        {
            get
            {
                int n=(int)Math.Cbrt(earned/StarIncome);
                return StarAt(n+1)<=earned?n+1:n;
            }
        }
        public Farm Successor()
        {
            int total=stars+StarsAvailable;
            // Memories stay with the family, whatever happens to the farm.
            return new Farm {stars=total,cash=StartCash+50*total,played=played,past=Totals(),feats=feats,keepsakes=keepsakes,vault=vault};
        }

        public float AwayShare => .10f+.05f*levels[NightShift];
        public int AwayLimit => 3600*(2+levels[NightShift]);
        public bool SellsAlone => Active(Courier) || Active(Surplus) || Active(Driver) || PeopleAt(Post.Stall)>0;
        // Moves the clock as well, so the same absence is never paid twice.
        public int CollectAway(long now)
        {
            long away=savedAt>0?Math.Min(now-savedAt,AwayLimit):0;
            savedAt=now;
            if(away<60 || !SellsAlone) return 0;
            int money=(int)Math.Min(MaxCash/4,away*(double)autoRate*AwayShare);
            if(money<=0) return 0;
            cash=(int)Math.Min(MaxCash,(long)cash+money);
            earned+=money;
            return money;
        }

        bool GrowthValid()
        {
            if(levels?.Length!=LevelCount || Array.Exists(levels,n=>n<0 || n>1000) ||
                recipes?.Length!=FlavorCount || !recipes[0] || flavor<0 || flavor>=FlavorCount || !recipes[flavor]) return false;
            return stars>=0 && order>=0 && orderDone>=0 && orderDone<OrderSize(order) &&
                earned>=0 && !double.IsInfinity(earned) && autoRate>=0 && !float.IsInfinity(autoRate) && savedAt>=0;
        }
    }

    public sealed partial class Business
    {
        // Investments are left out of the rate used for earnings while away.
        double unattended;
        float rateClock;

        public int LevelCost(int i) => LevelPrice(i,f.levels[i]);
        int LevelPrice(int i,int level)
        {
            var d=rules.levels[i];
            return Farm.PriceOn(d.cost,d.growth,d.max,level);
        }
        public bool Raise(int i)
        {
            if(i<0 || i>=Farm.LevelCount || Farm.BundledLevel(i) || f.steps<Farm.LevelStep(i) || f.levels[i]>=rules.levels[i].max || f.cash<LevelCost(i)) return false;
            Invest(LevelCost(i));
            f.levels[i]++;
            f.Bundle();
            return true;
        }
        public bool BuyRecipe(int i)
        {
            if(i<0 || i>=Farm.FlavorCount || f.recipes[i] || f.steps<Farm.SaltStep || f.cash<rules.flavors[i].cost) return false;
            Invest(rules.flavors[i].cost);
            f.recipes[i]=true;
            return true;
        }
        // The next flavour that the player knows.
        int NextFlavor()
        {
            do f.flavor=(f.flavor+1)%Farm.FlavorCount; while(!f.recipes[f.flavor]);
            return f.flavor;
        }

        void Invest(int amount)
        {
            Pay(amount);
            unattended+=amount;
        }
        void TrackRate(float dt)
        {
            rateClock+=dt;
            if(rateClock<60) return;
            float rate=f.SellsAlone?(float)Math.Max(0,unattended/rateClock):0;
            f.autoRate+=(rate-f.autoRate)*(rate<f.autoRate && f.SellsAlone?.25f:.4f);
            rateClock=0;
            unattended=0;
        }
    }
}
