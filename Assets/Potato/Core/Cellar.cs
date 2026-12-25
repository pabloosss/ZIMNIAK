using System;

namespace Potato
{
    public sealed partial class Farm
    {
        // Washed potatoes were stored apart up to format 10.
        public Batch rawStock, washedStock;
        public int CellarCount => rawStock.count;
        public int CellarLimit => 100*(1+Rank(Silo));

        // Use the same ID set as the rest of the save, including loose tubers.
        bool CellarValid(Func<Batch, bool> inspect) =>
            rawStock.count >= 0 && rawStock.count <= CellarLimit && rawStock.done == 0 && rawStock.stage == Stage.Raw &&
            rawStock.quality >= 0 && rawStock.quality <= 100 && inspect(rawStock) && washedStock.Empty;
    }

    public sealed partial class Business
    {
        public int PreviewDeposit(bool single = false)
        {
            int free = f.CellarLimit - f.CellarCount;
            if (free <= 0) return 0;
            if (f.grip.Present) return f.grip.Valid && f.grip.stage == Stage.Raw ? 1 : 0;
            if (!f.carrying || !Intact(f.hand) || f.hand.stage != Stage.Raw) return 0;
            return single ? 1 : Math.Min(f.hand.count, free);
        }

        public int ToCellar(bool single = false)
        {
            int count = PreviewDeposit(single);
            if (count == 0) return 0;
            if (f.grip.Present)
            {
                Append(ref f.rawStock, f.grip);
                f.grip = default;
            }
            else Pour(ref f.hand, ref f.rawStock, count);
            return count;
        }

        public int PreviewWithdrawal(bool single = false)
        {
            if (f.grip.Present || f.rawStock.Empty) return 0;
            if (single) return 1;
            if (!f.carrying || (!f.hand.Empty && (!Intact(f.hand) || f.hand.stage != Stage.Raw))) return 0;
            return Math.Min(Farm.Capacity - f.hand.count, f.rawStock.count);
        }

        public int FromCellar(bool single = false)
        {
            int count = PreviewWithdrawal(single);
            if (count == 0) return 0;
            if (single) f.grip = Extract(ref f.rawStock, f.rawStock.count - 1);
            else Pour(ref f.rawStock, ref f.hand, count);
            return count;
        }

        public bool CatchInCellar(int id)
        {
            Loose loose = Find(id);
            if (loose == null || !loose.item.Valid || loose.item.stage != Stage.Raw ||
                f.CellarCount >= f.CellarLimit) return false;
            Append(ref f.rawStock, loose.item);
            f.loose.Remove(loose);
            return true;
        }

        public bool CanStoreCrop(int count) => count > 0 && count <= f.CellarLimit - f.CellarCount;

        public bool StoreCrop()
        {
            if (!CanStoreCrop(f.workerLoad.count) || f.workerLoad.stage != Stage.Raw || f.workerLoad.done != 0)
                return false;
            Move(ref f.workerLoad, ref f.rawStock, false);
            return true;
        }

        // Keep the remaining prefix in place. Splitting once avoids repeated array
        // copies for each potato, and StackOf recalculates both grades from the IDs.
        void Pour(ref Batch source, ref Batch target, int count)
        {
            if (count == source.count || count == 1)
            {
                Move(ref source, ref target, count == 1);
                return;
            }
            f.Identify(ref source);
            f.Identify(ref target);
            var remaining = new Tuber[source.count - count];
            var combined = new Tuber[target.count + count];
            Array.Copy(source.items, remaining, remaining.Length);
            if (!target.Empty) Array.Copy(target.items, combined, target.count);
            Array.Copy(source.items, remaining.Length, combined, target.count, count);
            source = StackOf(remaining);
            target = StackOf(combined);
        }
    }
}
