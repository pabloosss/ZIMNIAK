using System;

namespace Potato
{
    public sealed partial class Business
    {
        static bool ReadyToShip(Batch batch) => !batch.Empty && batch.stage != Stage.Raw && batch.done == 0;
        static bool IsPacks(Batch batch) => !batch.Empty && batch.stage == Stage.Packed;
        // Packs of every flavour cost the same, so they may lie together in the tank.
        static bool Alike(Batch a, Batch b) => a.stage == b.stage;
        int LotValue(Batch lot) => lot.stage == Stage.Raw ? f.RawValue(rules, lot) : f.LotPrice(rules, lot);

        int Pallets(int count) => f.owns[Farm.Pallet] ? count / Farm.PalletSize : 0;

        // Everything in the chest of goods is for sale, potatoes included.
        public int DispatchQuote(out int count)
        {
            count = f.DepotCount;
            int money = 0, packs = PacksStored;
            for (int i = 0; i < f.DepotKinds; i++) money += LotValue(f.DepotLot(i));
            // The daily order is a single threshold across all kinds and hand sales.
            return money + f.BonusAt(packs) + f.PalletBonus * Pallets(packs);
        }
        int PacksStored
        {
            get
            {
                int sum = 0;
                for (int i = 0; i < f.DepotKinds; i++) if (IsPacks(f.DepotLot(i))) sum += f.DepotLot(i).count;
                return sum;
            }
        }

        public int Dispatch()
        {
            int money = DispatchQuote(out int count);
            if (count == 0) return 0;
            int packs = PacksStored, raw = 0;
            while (f.DepotCount > 0)
            {
                var lot = f.TakeLot(0, int.MaxValue);
                if (lot.stage == Stage.Raw) raw += lot.count;
            }
            if (raw > 0) f.CountRaw(raw);
            f.courierTimer = 0;
            PalletsSent += Pallets(packs);
            RecordSale(money, packs, count - packs - raw);
            return money;
        }
    }
}
