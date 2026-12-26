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

    // One big chest for everything that is for sale. The belt fills it, the player can throw in
    // whatever they carry, and everybody who sells takes from it, the oldest kind first.
    public sealed partial class Farm
    {
        public const int Depot=71, DepotSize=250;
        public List<Lot> outMore=new List<Lot>();         // The other kinds, the oldest first.

        public static int DepotAt(int level) => DepotSize*(1+level)*(4+level)*(6+level)/24;
        public int DepotLimit => DepotAt(Rank(Depot));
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
        internal int FindLot(int stage,int flavor)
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
        public int DepotFree => DepotLimit-DepotCount;
        // Takes up to this many pieces of one kind out of the chest.
        internal Batch TakeLot(int kind,int most)
        {
            var lot=kind==0?new Lot {stage=outStage,flavor=outFlavor,count=outCount,grades=outGrades}:outMore[kind-1];
            int count=Math.Min(most,lot.count);
            var taken=new Batch(count,Business.Share(ref lot.grades,lot.count,count),(Stage)lot.stage) {flavor=lot.flavor};
            lot.count-=count;
            if(kind>0)
            {
                if(lot.count>0) outMore[kind-1]=lot; else outMore.RemoveAt(kind-1);
                return taken;
            }
            if(lot.count==0 && outMore.Count>0) { lot=outMore[0]; outMore.RemoveAt(0); }
            outStage=lot.stage; outFlavor=lot.flavor; outCount=lot.count; outGrades=lot.count==0?0:lot.grades;
            return taken;
        }

        bool DepotValid()
        {
            if(outMore==null || outMore.Count>1+Machines+FlavorCount*2 || outCount<0 || outCount==0 && outMore.Count>0 ||
                outGrades<0 || outGrades>100L*outCount || outFlavor<0 || outFlavor>=FlavorCount) return false;
            long sum=outCount;
            for(int i=0;i<outMore.Count;i++)
            {
                var lot=outMore[i];
                if(lot.stage<0 || lot.stage>steps || lot.flavor<0 || lot.flavor>=FlavorCount || lot.flavor>0 && lot.stage<(int)Stage.Salted ||
                    lot.count<1 || lot.grades<0 || lot.grades>100L*lot.count || FindLot(lot.stage,lot.flavor)!=i+1) return false;
                sum+=lot.count;
            }
            return sum<=DepotLimit;
        }
    }

    public sealed partial class Business
    {
        // How many pieces of this kind the player would take now. The pail holds one kind at a time.
        public int PreviewTake(int kind)
        {
            if(kind<0 || kind>=f.DepotKinds || !f.carrying || f.grip.Present) return 0;
            var lot=f.DepotLot(kind);
            if(!f.hand.Empty && (!Alike(f.hand,lot) || f.hand.done!=0)) return 0;
            return Math.Max(0,Math.Min(lot.count,f.PailLimit-f.hand.count));
        }
        public int TakeGoods(int kind)
        {
            int count=PreviewTake(kind);
            if(count==0) return 0;
            var lot=f.TakeLot(kind,count);
            if(lot.stage==Stage.Raw)
            {
                var crop=Numbered(count,lot.quality*count);
                Move(ref crop,ref f.hand,false);
            }
            else AddPacks(ref f.hand,lot);
            return count;
        }
        // Everything from the pail, or the single potato in hand.
        public int PreviewPut()
        {
            if(!f.workshop) return 0;
            if(f.grip.Present) return Math.Min(1,f.DepotFree);
            return f.carrying && !f.hand.Empty && f.hand.done==0?Math.Max(0,Math.Min(f.hand.count,f.DepotFree)):0;
        }
        public int PutGoods()
        {
            int count=PreviewPut();
            if(count==0) return 0;
            if(f.grip.Present)
            {
                f.Store(0,0,1,f.grip.grade);
                f.grip=default;
                return 1;
            }
            Batch part=default;
            if(f.hand.stage==Stage.Raw) Pour(ref f.hand,ref part,count);
            else
            {
                part=f.hand;
                part.count=count;
                f.hand.count-=count;
                if(f.hand.count==0) f.hand=default;
            }
            f.Store((int)part.stage,part.flavor,count,GradesOf(part));
            return count;
        }
        public bool CatchInDepot(int id)
        {
            var p=Find(id);
            if(!f.workshop || p==null || !p.item.Valid || p.item.stage!=Stage.Raw || f.DepotFree<1) return false;
            f.Store(0,0,1,p.item.grade);
            f.loose.Remove(p);
            return true;
        }
    }
}
