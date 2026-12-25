using System;

namespace Potato
{
    public sealed partial class Farm
    {
        public const string GameVersion="0.15.0";
        public const int SaveVersion=24;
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
                    if(!ValidBatch(b,int.MaxValue) || b.stage==Stage.Raw && b.items?.Length!=b.count) return false;
                    var lot=b;
                    if(lot.stage==Stage.Raw)
                    {
                        var fits=new Tuber[Math.Max(0,Math.Min(lot.count,CellarLimit-CellarCount))];
                        Array.Copy(lot.items,fits,fits.Length);
                        if(fits.Length>0) rawStock=Joined(rawStock,fits);
                        lot.count-=fits.Length;
                    }
                    int stored=workshop?Math.Max(0,Math.Min(lot.count,DepotFree)):0;
                    if(stored>0) Store((int)lot.stage,lot.flavor,stored,stored*lot.quality);
                    cash=(int)Math.Min(MaxCash,cash+(long)(lot.count-stored)*(lot.stage==Stage.Raw?2:3+(int)lot.stage));
                }
            bins=transferQueue=Array.Empty<Batch>();
            return true;
        }
        internal static Batch Joined(Batch a,Tuber[] more)
        {
            var all=new Tuber[a.count+more.Length];
            if(!a.Empty) a.items.CopyTo(all,0);
            more.CopyTo(all,a.count);
            int sum=0;
            foreach(var t in all) sum+=t.grade;
            return new Batch(all.Length,sum/all.Length) {items=all};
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
                Append(ref target, Extract(ref source, source.count - 1));
                return;
            }
            f.Identify(ref source);
            if (target.Empty)
            {
                Transfer(ref source, ref target);
                return;
            }
            if (source.stage != Stage.Raw)
            {
                AddPacks(ref target, source);
                source = default;
                return;
            }
            f.Identify(ref target);
            var merged = new Tuber[target.count + source.count];
            Array.Copy(target.items, merged, target.count);
            Array.Copy(source.items, 0, merged, target.count, source.count);
            target = StackOf(merged);
            source = default;
        }

        // Derive the grade from individual tubers. Averaging already rounded batch
        // scores would change the price after repeatedly splitting and combining.
        static Batch StackOf(Tuber[] items)
        {
            int sum = 0;
            foreach (Tuber t in items) sum += t.grade;
            return new Batch(items.Length, sum / items.Length, items[0].stage) { items = items };
        }

        void Append(ref Batch target, Tuber item)
        {
            f.Identify(ref target);
            var items = new Tuber[target.count + 1];
            if (!target.Empty) Array.Copy(target.items, items, target.count);
            items[target.count] = item;
            target = StackOf(items);
        }

        Tuber Extract(ref Batch source, int index)
        {
            f.Identify(ref source);
            Tuber picked = source.items[index];
            if (source.count == 1) source = default;
            else
            {
                var other = new Tuber[source.count - 1];
                Array.Copy(source.items, other, index);
                Array.Copy(source.items, index + 1, other, index, other.Length - index);
                source = StackOf(other);
            }
            return picked;
        }
    }
}
