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
        Farm f = new Farm { plots = Goods.Bare() }.Bucket();
        Business b = new(f, rules);
        check(f.CellarCount == 0 && f.CellarLimit == 1000 && f.PailLimit == 20,
            "Na starcie 20 miejsc w wiadrze i 1000 wspólnych miejsc na nieobrane ziemniaki");

        void Load(int count, int grade, Stage stage = Stage.Raw)
        {
            if (!f.hand.Empty || count > Farm.Capacity) throw new Exception("Nieprawidłowa partia testowa");
            f.hand = new Batch(count, grade, stage);
        }
        void Store(int count, int grade, Stage stage = Stage.Raw)
        {
            Load(count, grade, stage);
            if (b.PreviewDeposit() != count || b.ToCellar() != count || !f.hand.Empty || !f.Valid())
                throw new Exception("Błąd zapełniania magazynu ziemniaków");
        }

        for (int i = 0; i < 48; i++) Store(20, 90);
        Store(18, 99);
        Store(16, 95);
        Load(20, 100);
        string before = Save(f);
        check(b.PreviewDeposit() == 6 && b.PreviewDeposit(true) == 1 && b.PreviewWithdrawal() == 0 && Save(f) == before,
            "Zapowiedź przeładunku nic nie przenosi");
        check(b.ToCellar() == 6 && f.rawStock.count == 1000 && f.hand.count == 14 && f.hand.sum == 1400 && f.Valid(),
            "Ostatnie sześć wolnych miejsc, nadmiar zostaje w wiadrze");
        int lying = f.nextId++;
        f.loose.Add(new Loose { item=new Tuber { id=lying, grade=97 } });
        before = Save(f);
        check(b.ToCellar() == 0 && !b.CatchInCellar(lying) && !b.CanStoreCrop(1) && Save(f) == before,
            "Pełny magazyn odrzuca rzut i dostawę");
        int whole = f.hand.sum + f.rawStock.sum;
        check(b.PreviewWithdrawal() == 6 && b.FromCellar() == 6 && b.FromCellar() == 0 &&
            f.hand.count == 20 && f.rawStock.count == 994 && f.hand.sum + f.rawStock.sum == whole,
            "Dobieranie do pełnego wiadra nie zmienia sumy jakości");
        check(b.CatchInCellar(lying) && !b.CatchInCellar(lying) && f.loose.Count == 0 &&
            f.rawStock.sum + f.hand.sum == whole + 97 && f.Valid(),
            "Po opróżnieniu miejsca rzut trafia do magazynu dokładnie raz");
        check(b.FromCellar(true) == 1 && f.grip.Present && b.FromCellar(true) == 0 &&
            b.ToCellar() == 1 && !f.grip.Present && f.hand.count == 20 && f.rawStock.count == 995,
            "Pojedyncza sztuka z dłoni ma pierwszeństwo przed zawartością wiadra");
        check(b.ToCellar(true) == 1 && f.hand.count == 19 && f.rawStock.count == 996 &&
            b.ToCellar() == 4 && f.CellarCount == 1000 && f.hand.count == 15 && f.Valid(),
            "Odkładanie pojedynczej bulwy i uzupełnianie do limitu");
        f = Restore(f);
        b = new Business(f, rules);
        check(f.Upgrade() && f.CellarCount == 1000 && f.rawStock.sum + f.hand.sum == whole + 97,
            "Wczytanie zapasu wraz z jakością");
        Farm bad = Restore(f);
        bad.rawStock.quality++;
        check(!bad.Valid(), "Uszkodzony zapis z jakością, która nie zgadza się z sumą");
        bad = Restore(f);
        bad.washedStock = new Batch(3,90,Stage.Washed);
        check(!bad.Valid(), "Osobna komora umytych należy tylko do starych zapisów");
        bad = Restore(f);
        bad.rawStock.done = 2;
        check(!bad.Valid(), "Nie można wczytać rozpoczętej pracy w magazynie nieobranych");

        f.owns[Farm.Silo] = true;
        check(f.CellarLimit == 2000 && f.CellarCount == 1000 && b.ToCellar() == 15 && f.hand.Empty,
            "Rozbudowa do 2000 miejsc bez usuwania zapasów");
        for (int i = 0; i < 49; i++) Store(20, 94);
        Store(5, 90);
        f.extra[Farm.Silo] = 2;
        for (int i = 0; i < 200; i++) Store(20, 92);
        f = Restore(f);
        b = new Business(f, rules);
        check(f.Valid() && f.CellarLimit == 6000 && f.CellarCount == 6000,
            "Druga rozbudowa i odczyt 6000 ziemniaków");
        bad = Restore(f);
        bad.extra[Farm.Silo] = 1;
        check(!bad.Valid(), "Odrzucenie zapasu powyżej pojemności z zapisu");

        f = new Farm {plots=Goods.Bare(),workshop=true,steps=6,land=24,cash=0,workerLoad=new Batch(5,100) }.Bucket();
        f.owns[Farm.Worker] = true;
        b = new Business(f, rules);
        for (int i = 0; i < 49; i++) Store(20, 90);
        Store(16, 98);
        f.hopper = f.HopperLimit; f.hopperGrades = 90*f.hopper;
        check(b.WorkerAction(Farm.StoreJob) && f.workerLoad.count == 1 && f.CellarCount == 1000 && b.WorkerTarget() == Farm.SellJob &&
            b.FromCellar(true) == 1 && b.WorkerTarget() == Farm.StoreJob && b.WorkerAction(Farm.StoreJob) &&
            f.workerLoad.Empty && f.rawStock.count == 1000 && f.Valid(),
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
