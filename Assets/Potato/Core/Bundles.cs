using System;

namespace Potato
{
    // Upgrades that used to be sold side by side although they did nearly the same. One purchase
    // now carries the other: its levels follow the levels of the whole and are never sold alone.
    public sealed partial class Farm
    {
        const int LevelPart=1000;
        // Part, whole, the level of the whole that brings the first level of the part,
        // how many levels bring the next one, and the highest level of the whole for old saves.
        static readonly int[,] bundles={
            {Truck,Driver,2,1,11},
            {Squad,Drone,2,2,10},
            {Pallet,Courier,PalletLevel,1,14},
            {Greenhouse,Sprinkler,RoofLevel,1,17},
            {LevelPart+Grid,Thermostat,1,1,5},
            {Fame,LevelPart+Orders,TrustLevel,1,15},
            {Premium,LevelPart+Brand,QualityLevel,4,0}
        };
        public const int RoofLevel=8, PalletLevel=5, TrustLevel=5, QualityLevel=12;

        // True for an entry of the catalog that comes with another purchase.
        public static bool Bundled(int id)
        {
            for(int i=0;i<bundles.GetLength(0);i++) if(bundles[i,0]==id) return true;
            return false;
        }
        public static bool BundledLevel(int i) => Bundled(LevelPart+i);
        public static bool ForSale(int id) => !Retired(id) && !Bundled(id);
        static int Whole(int id)
        {
            for(int i=0;i<bundles.GetLength(0);i++) if(bundles[i,0]==id) return bundles[i,1];
            return -1;
        }
        public static int WholeOf(int id) => Whole(id);

        int BundleRank(int id) => id>=LevelPart?levels[id-LevelPart]:Rank(id);
        bool Fits(int id) => steps>=(id>=LevelPart?LevelStep(id-LevelPart):StepNeeded(id));
        void SetBundle(int id,int rank)
        {
            if(id>=LevelPart) { levels[id-LevelPart]=rank; return; }
            if(!owns[id]) disabled[id]=false;
            owns[id]=true;
            extra[id]=rank-1;
        }
        // Brings every part up to the level its whole gives. Nothing is ever taken away.
        internal void Bundle()
        {
            for(int i=0;i<bundles.GetLength(0);i++)
            {
                int part=bundles[i,0], first=bundles[i,2], rank=BundleRank(bundles[i,1]);
                if(rank<first || !Fits(part)) continue;
                int given=(rank-first)/bundles[i,3]+1;
                if(BundleRank(part)<given) SetBundle(part,given);
            }
        }
        // Up to format 19 the field had machines of its own beside the farmers, and the goods had two stores.
        // Every level bought then becomes a level of what does the job now.
        const int OldFeeder=10, OldDigger=24, OldRain=55, OldStation=58, OldRack=64;
        static readonly int[,] merged={{OldFeeder,Tools,12},{OldDigger,Tools,12},{OldRain,Sprinkler,17},{OldStation,Drone,10},{OldRack,Depot,12}};
        void MergeMachines()
        {
            // Machines used to work alone. Tools need somebody to hold them.
            if(owns[Tools] || owns[OldFeeder] || owns[OldDigger]) owns[Worker]=true;
            for(int i=0;i<merged.GetLength(0);i++)
            {
                int old=merged[i,0], now=merged[i,1];
                if(owns[old]) SetBundle(now,Math.Max(Rank(now),Math.Min(merged[i,2],Rank(now)+Rank(old))));
                owns[old]=disabled[old]=false;
                extra[old]=0;
            }
        }
        // Up to format 18 the parts were bought separately. Money spent on them raises the whole,
        // so the next level of it is again worth something.
        void JoinBundles()
        {
            for(int i=0;i<bundles.GetLength(0);i++)
            {
                int part=bundles[i,0], whole=bundles[i,1], had=BundleRank(part);
                if(part<LevelPart) disabled[part]=false;
                if(had==0 || !Fits(whole)) continue;
                int level=Math.Min(bundles[i,4],bundles[i,2]+(had-1)*bundles[i,3]);
                if(BundleRank(whole)<level) SetBundle(whole,level);
            }
            Bundle();
        }
    }
}
