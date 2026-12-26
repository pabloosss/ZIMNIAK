using System;
using System.Linq;
using Potato;

// Shortcuts for the chest of goods.
static class Goods
{
    public static void Put(this Farm f, Batch lot) => f.Store((int)lot.stage, lot.flavor, lot.count, lot.count * lot.quality);
    public static int Stored(this Farm f, int flavor = 0, Stage stage = Stage.Packed)
    {
        int kind = f.FindLot((int)stage, flavor);
        return kind < 0 ? 0 : f.DepotLot(kind).count;
    }
    public static void Clear(this Farm f) { while (f.DepotCount > 0) f.TakeLot(0, int.MaxValue); }

    // Empty fields. A new farm starts with the first one full.
    public static Plot[] Bare() => Array.ConvertAll(new int[Farm.MaxBeds], _ => new Plot());
    // Raw potatoes as they were kept up to format 26: every one with a number of its own.
    public static Batch Numbered(this Farm f, int count, int grade, Stage stage = Stage.Raw)
    {
        var lot = new Batch(count, grade, stage) {items = new Tuber[count]};
        for (int i = 0; i < count; i++) lot.items[i] = new Tuber {id = f.nextId++, grade = grade, stage = stage};
        return lot;
    }
    // Room for twenty potatoes. Two bare hands hold only five.
    public static Farm Bucket(this Farm f) { f.owns[Farm.Pail] = true; return f; }
    // Picks a whole ripe patch and leaves the crop lying on the ground.
    public static bool Dig(this Business g, int bed)
    {
        var f = g.f;
        if (bed < 0 || bed >= f.Area || f.plots[bed].soil != Soil.Ripe) return false;
        while (f.plots[bed].soil == Soil.Ripe)
        {
            var kept = f.hand; f.hand = default;
            bool carried = f.carrying; f.carrying = true;
            int got = g.Gather(bed, 99);
            for (int i = 0; i < got; i++) if (!g.Eject(new Loose { x = 1, y = 1, z = -5 })) throw new Exception("Ziemia jest pełna");
            f.carrying = carried;
            f.hand = kept;
        }
        return true;
    }

    // Every potato that has ever been dug up is in one of these places.
    public static long Everywhere(this Farm f) => f.loose.Count + f.CellarCount + f.InTransit + f.OnLine + f.DroneCrop + f.staffLoad.Sum() + f.workerLoad.count +
        f.hand.count + (f.grip.Present ? 1 : 0) + f.TruckCount + (long)f.rawSold + f.goodsSold + f.sold;

    // The oldest kind that goes with what already lies in the tank.
    static int Wanted(Business g) => g.f.hand.Empty ? 0 : Enumerable.Range(0, g.f.DepotKinds).Where(i => g.f.DepotLot(i).stage == g.f.hand.stage).DefaultIfEmpty(-1).First();
    public static int PreviewPacks(this Business g) => g.PreviewTake(Wanted(g));
    public static int TakePacks(this Business g) => g.TakeGoods(Wanted(g));
}
