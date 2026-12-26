using System;

namespace Potato
{
    public sealed partial class Farm
    {
        // Washed potatoes were stored apart up to format 10.
        public Batch rawStock, washedStock;
        public int CellarCount => rawStock.count;
        static readonly int[] cellar={1000,2000,3500,6000,9500,14000,21000,30000,40000};
        public static int CellarAt(int rank) => cellar[Math.Max(0,Math.Min(rank,cellar.Length-1))];
        public int CellarLimit => CellarAt(Rank(Silo));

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
            return Math.Min(f.PailLimit - f.hand.count, f.rawStock.count);
        }

        public int FromCellar(bool single = false)
        {
            int count = PreviewWithdrawal(single);
            if (count == 0) return 0;
            if (single) f.grip = Extract(ref f.rawStock);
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

        // Moves a part of a load of raw potatoes with its share of the grades.
        static void Pour(ref Batch source, ref Batch target, int count)
        {
            int sum = count == source.count ? source.sum : (int)((long)source.sum * count / source.count);
            target = RawBatch(target.count + count, target.sum + sum);
            source = count == source.count ? default : RawBatch(source.count - count, source.sum - sum);
        }
    }
}
