namespace Potato
{
    public sealed partial class Business
    {
        // Anything that has been through a machine can be sold from the shelf.
        static bool ReadyToShip(Batch batch) => !batch.Empty && batch.stage != Stage.Raw && batch.done == 0;
        static bool IsPacks(Batch batch) => !batch.Empty && batch.stage == Stage.Packed;
        static bool Alike(Batch a, Batch b) => a.stage == b.stage && a.flavor == b.flavor;

        int Pallets(int count) => f.owns[Farm.Pallet] ? count / Farm.PalletSize : 0;

        public int DispatchQuote(out int count)
        {
            count = 0;
            int money = 0, packs = PacksOnShelf;
            for (int i = 0; i < Farm.StockCount; i++)
            {
                Batch batch = f.Stock(i);
                if (!ReadyToShip(batch)) continue;
                count += batch.count;
                money += f.LotPrice(rules, batch);
            }
            // The daily order is a single threshold across all bins and hand sales.
            return money + f.BonusAt(packs) + f.PalletBonus * Pallets(packs);
        }
        int PacksOnShelf
        {
            get
            {
                int sum = 0;
                for (int i = 0; i < Farm.StockCount; i++) if (IsPacks(f.Stock(i))) sum += f.Stock(i).count;
                return sum;
            }
        }

        public int Dispatch()
        {
            int money = DispatchQuote(out int count);
            if (count == 0) return 0;
            int packs = PacksOnShelf;
            for (int i = 0; i < Farm.StockCount; i++)
                if (ReadyToShip(f.Stock(i))) f.Bin(i) = default;
            f.courierTimer = f.kioskTimer = 0;
            PalletsSent += Pallets(packs);
            RecordSale(money, packs, count - packs);
            return money;
        }
    }
}
