using System;

namespace Potato
{
    public sealed partial class Farm
    {
        public const int StockCount=3, SaveVersion=11;
        public Batch[] bins=new Batch[StockCount];
        public Batch[] transferQueue=Array.Empty<Batch>();
        // Versions 1-5 stored alternating A/B bins as rack, crate and shelves.
        public Batch[] shelves=new Batch[4];

        public Batch Stock(int index) => IsBin(index)?bins[index]:default;
        internal bool IsBin(int index) => index>=0 && index<StockCount && bins?.Length==StockCount;
        internal ref Batch Bin(int index) => ref bins[index];

        // Only migration may enqueue lots. A full destination defers the next lot,
        // keeping a partly processed batch intact even if all three crates are full.
        internal void RestoreTransfers()
        {
            if(transferQueue.Length==0) return;
            int restored=0;
            for(int i=0;i<StockCount && restored<transferQueue.Length;i++)
                if(bins[i].Empty) bins[i]=transferQueue[restored++];
            if(restored==0) return;
            Array.Copy(transferQueue,restored,transferQueue,0,transferQueue.Length-restored);
            Array.Resize(ref transferQueue,transferQueue.Length-restored);
        }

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
            autoWash=false;
            RestoreTransfers();
            return true;
        }
    }

    public sealed partial class Business
    {
        static bool Intact(Batch b) => !b.Empty && b.done == 0 && b.stage <= Stage.Peeled;

        static bool Accepts(Batch target, Tuber item) => item.Valid && target.count < Farm.Capacity &&
            (target.Empty || (Intact(target) && target.stage == item.stage));

        static bool CanMove(Batch source, Batch target, bool single)
        {
            if (source.Empty || (single && !Intact(source))) return false;
            if (target.Empty) return true;
            if (ReadyToShip(source) && ReadyToShip(target))
                return source.flavor == target.flavor && target.count + source.count <= Farm.Capacity;
            return Intact(source) && Intact(target) && source.stage == target.stage &&
                target.count + (single ? 1 : source.count) <= Farm.Capacity;
        }

        public bool CanDeposit(int index, bool single = false)
        {
            if (!f.IsBin(index)) return false;
            Batch bin = f.Stock(index);
            if (f.grip.Present) return Accepts(bin, f.grip);
            return f.carrying && CanMove(f.hand, bin, single);
        }

        public bool CanRetrieve(int index, bool single = false)
        {
            if (!f.IsBin(index) || f.grip.Present) return false;
            Batch bin = f.Stock(index);
            return single ? Intact(bin) : f.carrying && CanMove(bin, f.hand, false);
        }

        public bool Deposit(int index, bool single = false)
        {
            if (!CanDeposit(index, single)) return false;
            ref Batch bin = ref f.Bin(index);
            if (f.grip.Present)
            {
                Append(ref bin, f.grip);
                f.grip = default;
            }
            else Move(ref f.hand, ref bin, single);
            return true;
        }

        public bool Retrieve(int index, bool single = false)
        {
            if (!CanRetrieve(index, single)) return false;
            ref Batch bin = ref f.Bin(index);
            if (single) f.grip = Extract(ref bin, bin.count - 1);
            else Move(ref bin, ref f.hand, false);
            return true;
        }

        public bool CanStoreLoose(int index, int id)
        {
            Loose loose = Find(id);
            return f.IsBin(index) && loose != null && Accepts(f.Stock(index), loose.item);
        }

        public bool StoreLoose(int index, int id)
        {
            Loose loose = Find(id);
            if (!f.IsBin(index) || loose == null || !Accepts(f.Stock(index), loose.item)) return false;
            Append(ref f.Bin(index), loose.item);
            f.loose.Remove(loose);
            return true;
        }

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
            if (source.stage == Stage.Packed)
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
