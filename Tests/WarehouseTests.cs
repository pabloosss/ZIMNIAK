using Potato;
using System;
using System.Linq;
using System.Text.Json;

// One chest for goods and one crate for potatoes, and the way old shelves are emptied into them.
static class WarehouseTests
{
    static readonly JsonSerializerOptions Options = new() { IncludeFields = true, IgnoreReadOnlyProperties = true };

    static string Save(Farm f) => JsonSerializer.Serialize(f, Options);
    static Farm Restore(Farm f) => JsonSerializer.Deserialize<Farm>(Save(f), Options);

    public static void Run(Rules rules, Action<bool,string> check)
    {
        OldShelves(rules, check);

        // Everything fits into one chest, whatever it is.
        var f = new Farm {plots=Goods.Bare(), workshop = true, steps = 6, land = 6 }.Bucket();
        var b = new Business(f, rules);
        check(f.DepotLimit == 250 && b.PreviewPut() == 0 && b.PutGoods() == 0 && b.PreviewTake(0) == 0 && b.TakeGoods(0) == 0 && b.TakeGoods(-1) == 0,
            "Pusta skrzynia i puste wiadro nic nie robią");
        void Drop(Batch lot) { f.hand = lot; if (lot.stage == Stage.Raw) f.Identify(ref f.hand); if (b.PutGoods() != lot.count) throw new Exception("Skrzynia nie przyjęła " + lot.stage); }
        Drop(new Batch(6, 90, Stage.Packed));
        Drop(new Batch(5, 80, Stage.Packed) { flavor = 2 });
        Drop(new Batch(4, 84));
        Drop(new Batch(7, 90, Stage.Washed));
        Drop(new Batch(4, 100, Stage.Packed));
        check(f.DepotKinds == 4 && f.DepotCount == 26 && f.hand.Empty && f.Stored() == 10 && f.DepotLot(0).quality == 94 && f.Stored(2) == 5 && f.Stored(0, Stage.Raw) == 4 && f.Stored(0, Stage.Washed) == 7 &&
            f.Valid() && Restore(f).Valid(), "Do jednej skrzyni wchodzą paczki dwóch smaków, umyte i surowe ziemniaki, a jakość się uśrednia");
        int raw = f.FindLot(0, 0);
        check(b.PreviewTake(raw) == 4 && b.TakeGoods(raw) == 4 && f.hand.stage == Stage.Raw && f.hand.items.Length == 4 && f.hand.quality == 84 && f.DepotKinds == 3 && f.Valid(),
            "Z listy bierze się dokładnie to, co się wybierze");
        check(b.PreviewTake(0) == 0 && b.TakeGoods(0) == 0 && f.hand.count == 4, "Wiadro nie miesza dwóch towarów");
        check(b.Withdraw() && b.PutGoods() == 1 && !f.grip.Present && f.Stored(0, Stage.Raw) == 1 && b.TakeGoods(f.FindLot(0, 0)) == 1 && f.hand.count == 4 && f.Valid(),
            "Sztuka z dłoni też wchodzi do skrzyni");
        f.loose.Add(new Loose { item = new Tuber { id = f.nextId++, grade = 91 }, y = 1 });
        int id = f.loose[0].item.id;
        check(b.CatchInDepot(id) && !b.CatchInDepot(id) && f.Stored(0, Stage.Raw) == 1 && f.loose.Count == 0 && f.Valid(), "Rzucony ziemniak wpada raz");

        // Everything in the chest is for sale.
        f.hand = default;
        f.sold = f.todaySold = f.orderDone = 0;
        int quote = b.DispatchQuote(out int count), rawSold = f.rawSold, cash = f.cash;
        double worth = 10 * f.PackPrice(rules, 94) + 5 * f.PackPrice(rules, 80) + 7 * f.GoodsPrice(rules, Stage.Washed, 90) + Math.Floor(f.RawPrice(rules, 91));
        check(count == 23 && Math.Abs(quote - f.BonusAt(15) - worth) <= 2 && b.Dispatch() == quote && f.cash == cash + quote && f.sold == 15 && f.rawSold == rawSold + 1 && f.goodsSold == 7 && f.DepotCount == 0 && b.Dispatch() == 0 && f.Valid(),
            "Wysyłka sprzedaje całą skrzynię, każdy towar po jego cenie");

        // A full chest takes what fits.
        f.Store(6, 0, 245, 245 * 90);
        f.hand = new Batch(20, 90, Stage.Packed);
        check(b.PutGoods() == 5 && f.hand.count == 15 && f.DepotFree == 0 && b.PutGoods() == 0 && f.Valid(), "Pełna skrzynia bierze tyle, ile się zmieści");
        f.cash = 100000;
        check(b.Purchase(Farm.Depot) && f.DepotLimit == 625 && b.PutGoods() == 15 && f.hand.Empty, "Pierwsze powiększenie daje ponad dwa razy więcej miejsca");
        f.carrying = false;
        check(b.PreviewTake(0) == 0, "Bez wiadra nie ma w co zabrać towaru");
        check(new Business(new Farm {plots=Goods.Bare(), hand = new Batch(3, 90) }.Bucket(), rules).PutGoods() == 0, "Przed otwarciem przetwórni skrzyni jeszcze nie ma");

        // Random hands and reloads.
        f = new Farm {plots=Goods.Bare(), workshop = true, steps = 6, land = 6 }.Bucket();
        b = new Business(f, rules);
        var random = new Random(624);
        int total = 0;
        for (int n = 0; n < 4000; n++)
        {
            if (f.hand.Empty && n % 7 == 0 && total < 240)
            {
                var stage = (Stage)random.Next(7);
                f.hand = new Batch(random.Next(1, 21), random.Next(60, 101), stage) { flavor = stage == Stage.Packed ? random.Next(3) : 0 };
                f.Identify(ref f.hand);
                total += f.hand.count;
            }
            if (random.Next(2) == 0) b.PutGoods(); else b.TakeGoods(random.Next(5));
            if (n % 43 == 0) { f = Restore(f); b = new Business(f, rules); }
            if (f.DepotCount + f.hand.count != total || !f.Valid()) throw new Exception("Błąd bilansu skrzyni w kroku " + n);
        }
        check(total > 200, "4000 losowych ruchów przy skrzyni bez utraty sztuk");
    }

    static void OldShelves(Rules rules, Action<bool,string> check)
    {
        // Format 1: potatoes without numbers.
        var f = new Farm {plots=Goods.Bare(), workshop = true, steps = 6, land = 6, version = 1, rack = new Batch(3, 90, Stage.Washed), crate = new Batch(4) };
        check(f.Upgrade() && f.version == Farm.SaveVersion && f.rawStock.count == 7 && f.nextId == 8 && f.Fields == 1 && f.bins.Length == 0 && f.DepotCount == 0,
            "Najstarszy regał oddaje ziemniaki do skrzyni na plony");
        // Format 2 with a half finished batch, a potato in hand and one in the air.
        f.version = 2;
        f.rack = f.rawStock; f.rawStock = default;
        f.grip = new Tuber { id = f.nextId++, grade = 97 };
        f.loose.Add(new Loose { item = new Tuber { id = f.nextId++, grade = 91 }, y = .6f, vx = .8f });
        f.rack.done = 1;
        var legacy = JsonSerializer.SerializeToNode(f, Options).AsObject();
        legacy.Remove("shelves"); legacy.Remove("bins"); legacy.Remove("transferQueue");
        f = legacy.Deserialize<Farm>(Options);
        check(f.Upgrade() && f.Upgrade() && f.rawStock.items.Select(t => t.id).SequenceEqual(new[] { 1, 2, 3, 4, 5, 6, 7 }) && f.rawStock.done == 0 && f.grip.id == 8 && f.loose.Count == 0 && f.cash == Farm.StartCash + 1 && f.nextId == 10,
            "Migracja wersji 2 zachowuje numery, rozpoczęta partia wraca do surowych, a ziemniak z ziemi zamienia się w złotówkę");

        // Format 19: three crates on a shelf beside the stand at the end of the belt, both upgraded apart.
        Farm Old() => new Farm {plots=Goods.Bare(), version = 19, workshop = true, steps = 6, land = 6, cash = 100, outCount = 180, outGrades = 180 * 90 };
        var old = Old();
        old.owns[64] = true; old.extra[64] = 11; old.owns[Farm.Depot] = true; old.extra[Farm.Depot] = 8;
        old.outCount = 1000; old.outGrades = 90000;
        old.bins = new[] { new Batch(650, 80, Stage.Packed), new Batch(650, 90, Stage.Packed) { flavor = 1 }, new Batch(650, 90, Stage.Salted) };
        f = Restore(old);
        check(f.Upgrade() && f.Upgrade() && f.Valid() && f.cash == 100 && f.DepotCount == 2950 && f.DepotLimit == 13000 && f.Stored() == 1650 && f.DepotLot(0).quality == 86 && f.Stored(1) == 650 && f.Stored(0, Stage.Salted) == 650 && f.bins.Length == 0,
            "Największy regał i stojak z wersji 0.8.1 mieszczą się w jednej skrzyni");
        old = Old();
        old.bins = new[] { new Batch(50, 90, Stage.Packed), new Batch(20, 88), new Batch(50, 90, Stage.Packed) { flavor = 1 } };
        old.nextId = 700;
        old.rawStock = new Batch(390, 90); old.Identify(ref old.rawStock); old.Identify(ref old.bins[1]);
        f = Restore(old);
        check(f.Upgrade() && f.Valid() && f.rawStock.count == 400 && f.DepotCount == 250 && f.cash == 100 + 40 * 9 && Restore(f).Valid(),
            "Co się nie mieści w skrzyniach, zostaje sprzedane, więc nic nie przepada");
        f.bins = new Batch[3];
        check(!f.Valid(), "Nowy zapis nie ma już regału");
    }
}
