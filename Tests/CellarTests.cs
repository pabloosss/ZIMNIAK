using Potato;
using System;
using System.Linq;
using System.Text.Json;

static class CellarTests
{
    static readonly JsonSerializerOptions Options = new() { IncludeFields = true, IgnoreReadOnlyProperties = true };
    static string Save(Farm farm) => JsonSerializer.Serialize(farm, Options);
    static Farm Restore(Farm farm) => JsonSerializer.Deserialize<Farm>(Save(farm), Options);

    public static void Run(Rules rules, Action<bool,string> check)
    {
        Farm f = new();
        Business b = new(f, rules);
        check(f.CellarCount == 0 && f.CellarLimit == 100 && Farm.Capacity == 20,
            "Na starcie 20 miejsc w wiadrze i 100 wspólnych miejsc na nieobrane ziemniaki");

        void Load(int count, int grade, Stage stage = Stage.Raw)
        {
            if (!f.hand.Empty || count > Farm.Capacity) throw new Exception("Nieprawidłowa partia testowa");
            f.hand = new Batch(count, grade, stage);
            f.Identify(ref f.hand);
        }
        void Store(int count, int grade, Stage stage = Stage.Raw)
        {
            Load(count, grade, stage);
            if (b.PreviewDeposit() != count || b.ToCellar() != count || !f.hand.Empty || !f.Valid())
                throw new Exception("Błąd zapełniania magazynu ziemniaków");
        }

        for (int i = 0; i < 3; i++) Store(20, 90);
        Store(18, 99);
        Store(16, 95);
        Load(20, 100);
        string before = Save(f);
        check(b.PreviewDeposit() == 6 && b.PreviewDeposit(true) == 1 && b.PreviewWithdrawal() == 0 && Save(f) == before,
            "Zapowiedź przeładunku nic nie przenosi");
        check(b.ToCellar() == 6 && f.rawStock.count == 100 && f.hand.count == 14 && f.hand.items[13].id == 108 && f.Valid(),
            "Ostatnie sześć wolnych miejsc, nadmiar zostaje w wiadrze");
        f.loose.Add(new Loose { item=new Tuber { id=f.nextId++, grade=97 } });
        before = Save(f);
        check(b.ToCellar() == 0 && !b.CatchInCellar(115) && !b.CanStoreCrop(1) && Save(f) == before,
            "Pełny magazyn odrzuca rzut i dostawę");
        check(b.PreviewWithdrawal() == 6 && b.FromCellar() == 6 && b.FromCellar() == 0 &&
            f.hand.count == 20 && f.hand.quality == 100 && f.rawStock.count == 94 &&
            f.hand.items.Select(t => t.id).SequenceEqual(Enumerable.Range(95, 20)),
            "Dobieranie do pełnego wiadra zachowuje kolejność i jakość sztuk");
        check(b.CatchInCellar(115) && !b.CatchInCellar(115) && f.loose.Count == 0 &&
            f.rawStock.items[94].id == 115 && f.Valid(),
            "Po opróżnieniu miejsca rzut trafia do magazynu dokładnie raz");
        check(b.FromCellar(true) == 1 && f.grip.id == 115 && b.FromCellar(true) == 0 &&
            b.ToCellar() == 1 && !f.grip.Present && f.hand.count == 20 && f.rawStock.count == 95,
            "Pojedyncza sztuka z dłoni ma pierwszeństwo przed zawartością wiadra");
        check(b.ToCellar(true) == 1 && f.hand.count == 19 && f.rawStock.items[95].id == 114 &&
            b.ToCellar() == 4 && f.CellarCount == 100 && f.hand.count == 15 && f.Valid(),
            "Odkładanie pojedynczej bulwy i uzupełnianie do limitu");
        f = Restore(f);
        b = new Business(f, rules);
        check(f.Upgrade() && f.CellarCount == 100 && f.nextId == 116 && f.rawStock.items[94].grade == 97,
            "Wczytanie zapasu wraz z ocenami i identyfikatorami");
        Farm bad = Restore(f);
        bad.rawStock.items[0] = bad.rawStock.items[1];
        check(!bad.Valid(), "Uszkodzony zapis z powieloną bulwą w dużym magazynie");
        bad = Restore(f);
        bad.washedStock = new Batch(3,90,Stage.Washed);
        check(!bad.Valid(), "Osobna komora umytych należy tylko do starych zapisów");
        bad = Restore(f);
        bad.rawStock.done = 2;
        check(!bad.Valid(), "Nie można wczytać rozpoczętej pracy w magazynie nieobranych");

        f.owns[Farm.Silo] = true;
        check(f.CellarLimit == 200 && f.CellarCount == 100 && b.ToCellar() == 15 && f.hand.Empty,
            "Rozbudowa do 200 miejsc bez usuwania zapasów");
        for (int i = 0; i < 4; i++) Store(20, 94);
        Store(5, 90);
        f.extra[Farm.Silo] = 2;
        for (int i = 0; i < 10; i++) Store(20, 92);
        f = Restore(f);
        b = new Business(f, rules);
        check(f.Valid() && f.CellarLimit == 400 && f.CellarCount == 400 && f.nextId == 401,
            "Druga rozbudowa i odczyt 400 osobnych bulw");
        bad = Restore(f);
        bad.extra[Farm.Silo] = 1;
        check(!bad.Valid(), "Odrzucenie zapasu powyżej pojemności z zapisu");

        f = new Farm {workshop=true,steps=6,land=3,cash=0,workerLoad=new Batch(5,100),workerToCellar=true };
        f.owns[Farm.Worker] = true;
        b = new Business(f, rules);
        f.Identify(ref f.workerLoad);
        for (int i = 0; i < 4; i++) Store(20, 90);
        Store(16, 98);
        f.hopper = f.HopperLimit; f.hopperGrades = 90*f.hopper;
        check(b.WorkerAction(Farm.StoreJob) && f.workerLoad.count == 1 && f.CellarCount == 100 && b.WorkerTarget() == Farm.SellJob &&
            b.FromCellar(true) == 1 && b.WorkerTarget() == Farm.StoreJob && b.WorkerAction(Farm.StoreJob) &&
            f.workerLoad.Empty && f.rawStock.count == 100 && f.rawStock.items[99].id == 1 && f.Valid(),
            "Maja wsypuje tyle, ile się zmieści, a resztę, gdy tylko zwolni się miejsce");
        f.carrying = false;
        check(b.FromCellar() == 0 && b.FromCellar(true) == 0 &&
            b.Release(new Loose()) && b.FromCellar(true) == 1 && b.ToCellar() == 1 && f.Valid(),
            "Z odstawionym wiadrem nadal można przekładać po sztuce");
        f.carrying = true;
        Load(3, 90);
        f.hand.done = 2;
        before = Save(f);
        check(b.ToCellar() == 0 && b.ToCellar(true) == 0 && b.FromCellar() == 0 &&
            Save(f) == before && f.Valid(), "Magazyn nie rozdziela rozpoczętej partii");
    }
}
