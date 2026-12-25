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

    // Every potato that has ever been dug up is in one of these places.
    public static long Everywhere(this Farm f) => f.loose.Count + f.CellarCount + f.InTransit + f.OnLine + f.DroneCrop + f.staffLoad.Sum() + f.workerLoad.count +
        f.hand.count + (f.grip.Present ? 1 : 0) + f.TruckCount + (long)f.rawSold + f.goodsSold + f.sold;

    // The oldest kind that goes with what already lies in the tank.
    static int Wanted(Business g) => g.f.hand.Empty ? 0 : Enumerable.Range(0, g.f.DepotKinds).Where(i => g.f.DepotLot(i).stage == g.f.hand.stage).DefaultIfEmpty(-1).First();
    public static int PreviewPacks(this Business g) => g.PreviewTake(Wanted(g));
    public static int TakePacks(this Business g) => g.TakeGoods(Wanted(g));
}
