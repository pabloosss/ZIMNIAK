using System;

namespace Potato
{
    [Serializable] public class Product { public string label; public float price; }
    [Serializable] public class Machine { public string label, description; public int cost, max=1; public float seconds, growth=1.5f; }
    [Serializable] public class Recipe { public string station, verb, description; public int cost; public float seconds; }

    public sealed class Rules
    {
        public readonly Product[] products;
        public readonly Machine[] machines;
        public readonly Recipe[] recipes;
        public readonly Level[] levels;
        public readonly Flavor[] flavors;
        public readonly int land;
        // The garage costs as much as the washer inside it.
        public int workshop => recipes[0].cost;
        public readonly double landGrowth;

        public Rules(Product[] p, Machine[] m, Recipe[] r, Level[] l, Flavor[] v, int landCost, double landRise)
        {
            land = landCost;
            landGrowth = landRise;
            levels = l;
            flavors = v;
            products = p;
            machines = m;
            recipes = r;
            if (landCost <= 0 || !(landRise > 1) || l.Length != Farm.LevelCount || v.Length != Farm.FlavorCount ||
                Array.Exists(l, x => x.cost <= 0 || x.growth <= 1 || x.max <= 0 || x.max > 1000) ||
                Array.Exists(v, x => x.price < 0 || x.spice < 0))
                throw new ArgumentException("Niekompletny katalog rozwoju");
            if (p.Length != 7 || m.Length != Farm.EquipmentCount || r.Length != 6 ||
                Array.Exists(m, x => x.cost <= 0 || x.max < 1 || x.max > 100 || x.growth <= 1 || x.seconds <= 0) ||
                Array.Exists(r, x => x.seconds <= 0 || x.cost <= 0) || Array.Exists(p, x => !(x.price > 0)))
                throw new ArgumentException("Niekompletny katalog gospodarstwa");
        }
    }

    public enum Soil { Empty, Growing, Ripe }
    public enum Stage { Raw, Washed, Peeled, Sliced, Fried, Salted, Packed }

    [Serializable] public class Plot
    {
        public Soil soil;
        public float growth;
        public bool golden;               // A golden bed gives twice the crop.
        public bool lucky;                // Golden by luck. On golden soil this makes it three times the crop.
        public int picked;                // Potatoes already taken from a ripe patch.
        public int cut;                   // Its bare quarters, one bit for each.
        public void Clear() { soil = Soil.Empty; growth = 0; picked = cut = 0; golden = lucky = false; }
    }

    // An empty batch has count == 0. Value semantics allow atomic hand-offs.
    [Serializable] public struct Batch
    {
        public int count, quality, done, flavor;
        public int sum;                   // Of the grades of raw potatoes, so that sharing a load never changes its worth.
        public Tuber[] items;             // Read only by the migration.
        public Stage stage;
        public bool Empty => count == 0;
        public Batch(int size, int grade = 90, Stage step = Stage.Raw)
        { count = size; quality = grade; stage = step; done=0; flavor=0; items=null; sum=step==Stage.Raw?size*grade:0; }
    }

    [Serializable] public class Slot
    {
        public Batch batch;
        public float elapsed, belt;
        public bool Ready(int index) => !batch.Empty && (int)batch.stage == index + 1;
    }

    [Serializable] public sealed partial class Farm
    {
        public const int Sprinkler = 6, Worker = 7;
        public const int StartCash = 5;
        public const float Day = 480;
        public int version = SaveVersion, cash = StartCash, day = 1, sold, todaySold, income, expenses, produced, xp;
        public float time, playerX = 5.2f, playerZ = -8.6f, yaw = 125, pitch = 18, workerX = -6, workerZ;
        public float bucketX, bucketZ;
        public bool carrying = true, workerPaused;
        public bool[] owns = new bool[EquipmentCount];
        public Batch hand, crate, workerLoad, rack;
        public Plot[] plots = FirstField();
        // The first field is ripe from the start, so there is a lot to pick at once.
        static Plot[] FirstField()
        {
            var all = Array.ConvertAll(new int[MaxBeds], _ => new Plot());
            for (int i = 0; i < Patches; i++) { all[i].soil = Soil.Ripe; all[i].growth = 1; }
            return all;
        }
        // Up to format 10 each station held one lot. Read only by the migration.
        public Slot[] slots = Array.Empty<Slot>();
        public int Quote(Rules rules)
        {
            if (hand.Empty) return 0;
            if (hand.stage == Stage.Raw) return RawValue(rules, hand);
            return LotPrice(rules, hand) + (hand.stage == Stage.Packed ? BonusAt(hand.count) : 0);
        }
        internal int LotPrice(Rules rules, Batch lot) =>
            (int)Math.Round(GoodsPrice(rules, lot.stage, lot.quality) * lot.count, MidpointRounding.AwayFromZero);
        // Round whole lots, not single packets. Otherwise small bonuses would vanish.
        public double PackPrice(Rules rules, int quality)
        {
            int price = (int)rules.products[6].price + (quality >= 95 ? 2 : quality >= 80 ? 1 : quality >= 60 ? 0 : -3);
            return TradePrice(price + RecipePrice(rules), quality) * PriceFactor;
        }
        bool BaseValid()
        {
            if (owns?.Length != EquipmentCount || extra?.Length != EquipmentCount || plots?.Length != MaxBeds) return false;
            return Map.Inside(playerX,playerZ,3) && Math.Abs(pitch)<=90 &&
                Map.Inside(workerX,workerZ,3) && Map.Inside(bucketX,bucketZ,3) &&
                day > 0 && time >= 0 && time < Day &&
                Array.TrueForAll(plots, p => p != null && p.soil >= Soil.Empty && p.soil <= Soil.Ripe && p.growth>=0 && p.growth<=1) &&
                ValidBatch(hand,PailLimit) && ValidBatch(crate) && ValidBatch(workerLoad,BarrowLimit) && BarrowsValid() && ValidBatch(rack);
        }
        static bool ValidBatch(Batch b, int limit = Capacity) => b.flavor >= 0 && b.flavor < FlavorCount &&
            (b.flavor == 0 || b.stage >= Stage.Salted) && b.count >= 0 && b.count <= limit && (int)b.stage >= 0 &&
            (int)b.stage <= 6 && b.quality >= 0 && b.quality <= 100;
    }
}
