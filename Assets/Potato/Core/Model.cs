using System;

namespace Potato
{
    [Serializable] public class Product { public string label; public int price; }
    [Serializable] public class Machine { public string label, description; public int cost, requires; public float seconds; }
    [Serializable] public class Recipe { public string station, verb; public float seconds; }

    public sealed class Rules
    {
        public readonly Product[] products;
        public readonly Machine[] machines;
        public readonly Recipe[] recipes;
        public readonly Level[] levels;
        public readonly Flavor[] flavors;
        public readonly int workshop;

        public Rules(Product[] p, Machine[] m, Recipe[] r, Level[] l, Flavor[] v, int workshopCost)
        {
            workshop = workshopCost;
            levels = l;
            flavors = v;
            products = p;
            machines = m;
            recipes = r;
            if (workshopCost <= 0 || l.Length != Farm.LevelCount || v.Length != Farm.FlavorCount ||
                Array.Exists(l, x => x.cost <= 0 || x.growth <= 1 || x.max <= 0 || x.max > 1000) ||
                Array.Exists(v, x => x.price < 0 || x.spice < 0))
                throw new ArgumentException("Niekompletny katalog rozwoju");
            if (p.Length != 7 || m.Length != Farm.EquipmentCount || r.Length != 6 ||
                Array.Exists(m, x => x.cost <= 0 || x.seconds <= 0) ||
                Array.Exists(r, x => x.seconds <= 0))
                throw new ArgumentException("Niekompletny katalog gospodarstwa");
            // requires is one-based. Every prerequisite must precede the purchase.
            for(int i=0;i<m.Length;i++)
                if(m[i].requires<0 || m[i].requires>i)
                    throw new ArgumentException("Błędne wymaganie zakupu "+i);
        }
    }

    public enum Soil { Grass, Dug, Planted, Wet, Ripe }
    public enum Stage { Raw, Washed, Peeled, Sliced, Fried, Salted, Packed }

    [Serializable] public class Plot
    {
        public Soil soil;
        public int variety;
        public float growth;
        public bool enriched;
        public void Clear() { soil = Soil.Grass; growth = 0; enriched = false; variety=0; }
    }

    // An empty batch has count == 0. Value semantics allow atomic hand-offs.
    [Serializable] public struct Batch
    {
        public int count, quality, done, flavor;
        public Tuber[] items;
        public Stage stage;
        public bool Empty => count == 0;
        public Batch(int size, int grade = 90, Stage step = Stage.Raw)
        { count = size; quality = grade; stage = step; done=0; flavor=0; items=null; }
    }

    [Serializable] public class Slot
    {
        public Batch batch;
        public float elapsed, belt;
        public bool Ready(int index) => !batch.Empty && (int)batch.stage == index + 1;
    }

    [Serializable] public sealed partial class Farm
    {
        public const int Sprinkler = 6, Worker = 7, Land = 8;
        public const float Growth = 22, Day = 480, Perfect = 5, Burn = 9;
        public int version = SaveVersion, cash = 18, day = 1, sold, todaySold, income, expenses, produced, xp;
        public float time, rest, playerX = -2.4f, playerZ = -7.8f, yaw, pitch = 16, workerX = -6, workerZ;
        public float bucketX, bucketZ;
        public bool carrying = true, workerPaused;
        public bool[] owns = new bool[EquipmentCount];
        public Batch hand, crate, workerLoad, rack;
        public Plot[] plots = Array.ConvertAll(new int[MaxBeds], _ => new Plot());
        public Slot[] slots = Array.ConvertAll(new int[6], _ => new Slot());
        static readonly int[] Market={0,1,-1,2};
        public int Demand => Market[(day - 1) % 4];
        public int Quote(Rules rules)
        {
            if (hand.Empty) return 0;
            if (hand.stage == Stage.Raw) return RawValue(rules, hand);
            if (hand.stage != Stage.Packed) return 0;
            return LotPrice(rules, hand) + BonusAt(hand.count);
        }
        internal int LotPrice(Rules rules, Batch packs) =>
            (int)Math.Round(PackPrice(rules, packs.quality, packs.flavor) * packs.count, MidpointRounding.AwayFromZero);
        // Round whole lots, not single packets. Otherwise small bonuses would vanish.
        public double PackPrice(Rules rules, int quality, int flavor = 0)
        {
            int price = rules.products[6].price + Demand + (quality >= 95 ? 2 :
                        quality >= 80 ? 1 : quality >= 60 ? 0 : -3);
            price = TradePrice(price + rules.flavors[flavor].price, quality);
            return price * PriceFactor * (flavor > 0 && flavor == Trend ? 1.5 : 1);
        }
        bool BaseValid()
        {
            if (owns?.Length != EquipmentCount || slots?.Length != 6 || plots?.Length != MaxBeds) return false;
            for (int i=0; i<6; i++)
            {
                Slot s=slots[i];
                if(s==null || s.elapsed<0 || s.belt<0 || s.belt>=1) return false;
                if(!s.batch.Empty && ((!owns[i] && i!=3) ||
                    ((int)s.batch.stage!=i && !s.Ready(i)))) return false;
                if(s.belt>0 && (i==5 || !s.Ready(i) || !owns[i+1])) return false;
            }
            return Math.Abs(playerX)<=11 && playerZ>=-18 && playerZ<=11 && Math.Abs(pitch)<=90 &&
                Math.Abs(workerX)<=11 && workerZ>=-18 && workerZ<=11 && Math.Abs(bucketX)<=11 && bucketZ>=-18 && bucketZ<=11 &&
                day > 0 && time >= 0 && time < Day &&
                Array.TrueForAll(plots, p => p != null && (int)p.soil >= 0 && (int)p.soil <= 4 && p.variety>=0 && p.variety<Varieties && p.growth>=0 && p.growth<=1) &&
                Array.TrueForAll(slots, s => s != null && ValidBatch(s.batch)) &&
                ValidBatch(hand) && ValidBatch(crate) && ValidBatch(workerLoad) && ValidBatch(rack);
        }
        static bool ValidBatch(Batch b) => b.flavor >= 0 && b.flavor < FlavorCount &&
            (b.flavor == 0 || b.stage >= Stage.Salted) && b.count >= 0 && b.count <= Capacity && (int)b.stage >= 0 &&
            (int)b.stage <= 6 && b.quality >= 0 && b.quality <= 100;
    }
}
