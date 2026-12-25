using System;

namespace Potato
{
    public sealed partial class Farm
    {
        public const string GameVersion="0.6.0";
        public const int StockCount=3, SaveVersion=14;
        // Crates on the shelf start with room for 50 pieces of goods. Raw potatoes are bulky, so 20 fill a crate.
        public const int Rack=64;
        public int RackLimit => 50*(1+Rank(Rack));
        internal int BinLimit(Batch lot) => lot.stage==Stage.Raw?Capacity:RackLimit;
        public int GoodsStored
        {
            get
            {
                int sum=0;
                foreach(var b in bins) if(b.stage!=Stage.Raw) sum+=b.count;
                return sum;
            }
        }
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
        static bool Intact(Batch b) => !b.Empty && b.done == 0 && b.stage == Stage.Raw;

        static bool Accepts(Batch target, Tuber item, int limit = Farm.Capacity) => item.Valid && target.count < limit &&
            (target.Empty || (Intact(target) && target.stage == item.stage));

        bool CanMove(Batch source, Batch target, bool single, int limit)
        {
            if (source.Empty || (single && !Intact(source))) return false;
            if (target.Empty) return true;
            if (ReadyToShip(source) && ReadyToShip(target))
                return Alike(source, target) && target.count + source.count <= limit;
            return Intact(source) && Intact(target) && source.stage == target.stage &&
                target.count + (single ? 1 : source.count) <= limit;
        }

        public bool CanDeposit(int index, bool single = false)
        {
            if (!f.IsBin(index)) return false;
            Batch bin = f.Stock(index);
            if (f.grip.Present) return Accepts(bin, f.grip);
            int limit = f.BinLimit(f.hand);
            // A large pail can hold more than one crate. Then the crate is simply filled up.
            return f.carrying && (!single && f.hand.count > limit ? FillUp(bin, limit) > 0 : CanMove(f.hand, bin, single, limit));
        }

        int FillUp(Batch bin, int limit)
        {
            bool fits = bin.Empty || (ReadyToShip(f.hand) ? ReadyToShip(bin) && Alike(bin, f.hand) :
                Intact(f.hand) && Intact(bin) && bin.stage == f.hand.stage);
            return fits ? Math.Max(0, limit - bin.count) : 0;
        }

        int PreviewPacks(Batch bin) => !f.carrying || f.grip.Present ||
            !f.hand.Empty && !(ReadyToShip(f.hand) && Alike(f.hand, bin)) ? 0 : Math.Min(bin.count, f.PailLimit - f.hand.count);

        public bool CanRetrieve(int index, bool single = false)
        {
            if (!f.IsBin(index) || f.grip.Present) return false;
            Batch bin = f.Stock(index);
            if (single) return Intact(bin);
            return ReadyToShip(bin) ? PreviewPacks(bin) > 0 : f.carrying && CanMove(bin, f.hand, false, f.PailLimit);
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
            else if (!single && f.hand.count > f.BinLimit(f.hand))
            {
                int count = FillUp(bin, f.BinLimit(f.hand));
                if (f.hand.stage == Stage.Raw) { Pour(ref f.hand, ref bin, count); return true; }
                AddPacks(ref bin, new Batch(count, f.hand.quality, f.hand.stage) { flavor = f.hand.flavor });
                f.hand.count -= count;
            }
            else Move(ref f.hand, ref bin, single);
            return true;
        }

        public bool Retrieve(int index, bool single = false)
        {
            if (!CanRetrieve(index, single)) return false;
            ref Batch bin = ref f.Bin(index);
            if (ReadyToShip(bin))
            {
                // A crate holds more than a pail, so take what fits.
                int count = PreviewPacks(bin);
                AddPacks(ref f.hand, new Batch(count, bin.quality, bin.stage) { flavor = bin.flavor });
                bin.count -= count;
                if (bin.count == 0) bin = default;
            }
            else if (single) f.grip = Extract(ref bin, bin.count - 1);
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
