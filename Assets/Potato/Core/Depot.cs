using System;
using System.Collections.Generic;

namespace Potato
{
    // Goods of one kind, summed the same way as the lot in front.
    [Serializable]
    public struct Lot
    {
        public int stage, flavor, count, grades;
    }

    // The store at the end of the belt. It takes every kind of goods, so a new machine or
    // a new flavour never stops the line. The oldest kind lies in front and leaves first.
    public sealed partial class Farm
    {
        public const int Depot=71, DepotSize=100;
        public List<Lot> outMore=new List<Lot>();         // The other kinds, the oldest first.

        public int DepotLimit => DepotSize*(1+Rank(Depot));
        public int DepotCount
        {
            get
            {
                int sum=outCount;
                foreach(var lot in outMore) sum+=lot.count;
                return sum;
            }
        }
        // Kind 0 lies in front, the others follow in the order of the list.
        public int DepotKinds => outCount==0?0:1+outMore.Count;
        public Batch DepotLot(int kind)
        {
            if(kind==0) return Outbox;
            var lot=outMore[kind-1];
            return new Batch(lot.count,lot.grades/lot.count,(Stage)lot.stage) {flavor=lot.flavor};
        }
        int FindLot(int stage,int flavor)
        {
            for(int i=0;i<DepotKinds;i++)
            {
                var lot=DepotLot(i);
                if((int)lot.stage==stage && lot.flavor==flavor) return i;
            }
            return -1;
        }
        internal void Store(int stage,int flavor,int count,int grades)
        {
            int i=FindLot(stage,flavor);
            if(outCount==0) { outStage=stage; outFlavor=flavor; outCount=count; outGrades=grades; }
            else if(i==0) { outCount+=count; outGrades+=grades; }
            else if(i<0) outMore.Add(new Lot {stage=stage,flavor=flavor,count=count,grades=grades});
            else
            {
                var lot=outMore[i-1];
                lot.count+=count;
                lot.grades+=grades;
                outMore[i-1]=lot;
            }
        }
        // Puts the chosen kind in front of all the others.
        internal void BringForward(int kind)
        {
            if(kind<=0) return;
            var lot=outMore[kind-1];
            outMore.RemoveAt(kind-1);
            if(outCount>0) outMore.Insert(0,new Lot {stage=outStage,flavor=outFlavor,count=outCount,grades=outGrades});
            outStage=lot.stage; outFlavor=lot.flavor; outCount=lot.count; outGrades=lot.grades;
        }

        bool DepotValid()
        {
            if(outMore==null || outMore.Count>Machines+FlavorCount*2 || outCount<0 || outCount==0 && outMore.Count>0 ||
                outGrades<0 || outGrades>100L*outCount || outFlavor<0 || outFlavor>=FlavorCount) return false;
            long sum=outCount;
            for(int i=0;i<outMore.Count;i++)
            {
                var lot=outMore[i];
                if(lot.stage<1 || lot.stage>steps || lot.flavor<0 || lot.flavor>=FlavorCount || lot.flavor>0 && lot.stage<(int)Stage.Salted ||
                    lot.count<1 || lot.grades<0 || lot.grades>100L*lot.count || FindLot(lot.stage,lot.flavor)!=i+1) return false;
                sum+=lot.count;
            }
            return sum<=DepotLimit;
        }
    }

    public sealed partial class Business
    {
        // Which kind the player would take now: more of what lies in the pail, or the one in front.
        int WantedLot => f.hand.Empty?f.outCount>0?0:-1:FindGoods(f.hand);
        int FindGoods(Batch like)
        {
            for(int i=0;i<f.DepotKinds;i++) if(Alike(f.DepotLot(i),like)) return i;
            return -1;
        }
        public Batch PreviewGoods()
        {
            int kind=!f.carrying || f.grip.Present?-1:WantedLot;
            if(kind<0) return default;
            var lot=f.DepotLot(kind);
            lot.count=Math.Min(lot.count,f.PailLimit-f.hand.count);
            return lot.count>0?lot:default;
        }
        // The first kind that still has room on the shelf, or -1.
        int ShelfLot()
        {
            for(int i=0;i<f.DepotKinds;i++) if(PackDestination(f.DepotLot(i))>=0) return i;
            return -1;
        }
        // Moves up to this many pieces to the shelf and returns the crate that took them.
        int ToShelf(int most)
        {
            int kind=ShelfLot();
            if(kind<0) return -1;
            f.BringForward(kind);
            int bin=PackDestination(f.Outbox);
            ref Batch stock=ref f.Bin(bin);
            PacksMoved=TakeOut(Math.Min(most,Math.Min(f.outCount,f.RackLimit-stock.count)));
            AddPacks(ref stock,PacksMoved);
            return bin;
        }
    }
}
