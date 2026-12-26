using System;

namespace Potato
{
    public sealed partial class Farm
    {
        public const string GameVersion="0.18.0";
        public const int SaveVersion=27;
        // Up to format 19 goods stood in three crates on a shelf. Read only by the migration.
        public Batch[] bins=Array.Empty<Batch>(), transferQueue=Array.Empty<Batch>();
        // Versions 1-5 stored alternating A/B bins as rack, crate and shelves.
        public Batch[] shelves=new Batch[4];

        bool MigrateBins()
        {
            if(version<3)
            {
                if(shelves!=null && Array.Exists(shelves,b=>!b.Empty)) return false;
                shelves=new Batch[4];
            }
            if(shelves?.Length!=4 || (bins!=null && Array.Exists(bins,b=>!b.Empty)) ||
                (transferQueue!=null && transferQueue.Length!=0)) return false;
            bins=new[]{rack,shelves[0],shelves[2]};
            transferQueue=Array.FindAll(new[]{crate,shelves[1],shelves[3]},b=>!b.Empty);
            rack=crate=default;
            shelves=Array.Empty<Batch>();
            return true;
        }
        // Goods from the shelf go to the chest at the end of the belt, potatoes to the crate by the field.
        // Whatever finds no room there is sold, so nobody loses anything.
        bool EmptyShelf()
        {
            foreach(var list in new[]{bins,transferQueue})
                foreach(var b in list ?? Array.Empty<Batch>())
                {
                    if(b.Empty) continue;
                    var lot=b;
                    if(!ValidBatch(b,int.MaxValue) || !Flatten(ref lot)) return false;
                    if(lot.stage==Stage.Raw)
                    {
                        int fits=Math.Max(0,Math.Min(lot.count,CellarLimit-CellarCount)), part=(int)((long)lot.sum*fits/lot.count);
                        if(!AddCrop(ref rawStock,fits,part)) return false;
                        lot.count-=fits;
                    }
                    int stored=workshop?Math.Max(0,Math.Min(lot.count,DepotFree)):0;
                    if(stored>0) Store((int)lot.stage,lot.flavor,stored,stored*lot.quality);
                    cash=(int)Math.Min(MaxCash,cash+(long)(lot.count-stored)*(lot.stage==Stage.Raw?2:3+(int)lot.stage));
                }
            bins=transferQueue=Array.Empty<Batch>();
            return true;
        }
        // Puts so many raw potatoes with this sum of grades on top of a lot from an old save.
        static bool AddCrop(ref Batch lot,int count,int sum)
        {
            if(!Flatten(ref lot)) return false;
            if(count==0) return true;
            sum+=lot.sum;
            count+=lot.count;
            lot=new Batch(count,sum/count) {sum=sum};
            return true;
        }
    }

    public sealed partial class Business
    {
        static bool Intact(Batch b) => !b.Empty && b.done == 0 && b.stage == Stage.Raw;

        static bool Accepts(Batch target, Tuber item, int limit = Farm.Capacity) => item.Valid && target.count < limit &&
            (target.Empty || (Intact(target) && target.stage == item.stage));

        // All operations are checked before moving anything. Never split a batch
        // partway through a recipe, since done describes a prefix of that batch.
        void Move(ref Batch source, ref Batch target, bool single)
        {
            if (single)
            {
                Append(ref target, Extract(ref source));
                return;
            }
            if (target.Empty)
            {
                Transfer(ref source, ref target);
                return;
            }
            if (source.stage != Stage.Raw) AddPacks(ref target, source);
            else target = RawBatch(target.count + source.count, target.sum + source.sum);
            source = default;
        }

        // The grade follows from the sum. Averaging already rounded loads would change the price after
        // repeatedly splitting and combining.
        static Batch RawBatch(int count, int sum) => new Batch(count, sum / count) { sum = sum };

        static void Append(ref Batch target, Tuber item) => target = RawBatch(target.count + 1, target.sum + item.grade);

        // One potato out of a load. It gets a number of its own again.
        Tuber Extract(ref Batch source)
        {
            int grade = source.quality;
            source = source.count == 1 ? default : RawBatch(source.count - 1, source.sum - grade);
            return new Tuber { id = f.nextId++, grade = grade, stage = Stage.Raw };
        }
    }
}
