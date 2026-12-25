using Potato;
using System;
using System.Linq;
using System.Text.Json;

static class FactoryTests
{
    public static void Run(Rules rules, Action<bool,string> check)
    {
        Farm f=null;
        Business game=null;
        var options=new JsonSerializerOptions{IncludeFields=true,IgnoreReadOnlyProperties=true};
        void Reset(params int[] devices)
        {
            f=new Farm {workshop=true,land=6,cash=20000};
            game=new Business(f,rules);
            foreach(int id in devices)
                if(!game.Purchase(id)) throw new Exception("Nie można kupić "+id);
        }
        void Reload()
        {
            f=JsonSerializer.Deserialize<Farm>(JsonSerializer.Serialize(f,options),options);
            if(!f.Upgrade()) throw new Exception("Odczyt stanu zakładu");
            game=new Business(f,rules);
        }
        Batch Lot(int count,Stage stage,int quality=90)
        {
            var b=new Batch(count,quality,stage);
            f.Identify(ref b);
            return b;
        }
        bool Near(float a,float b) => Math.Abs(a-b)<.0001f;

        Reset(0,1,2,3,4,5);
        for(int i=0;i<6;i++)
        {
            float slow=f.MachineRate(i);
            if(!game.Improve(i) || !game.Improve(i) || !Near(f.MachineRate(i),slow+.4f)) throw new Exception("Tempo "+i);
        }
        check(f.Valid(),"Każdy poziom każdej z sześciu maszyn dodaje 20% szybkości");
        game.Raise(Farm.Tuning);
        check(Near(f.MachineRate(0),1.4f*1.1f) && f.MachineRate(3)==f.MachineRate(2),"Napęd linii przyspiesza wszystkie maszyny o 10%");

        Reset(3,Farm.Thermostat);
        int start=f.cash;
        f.slots[3].batch=Lot(11,Stage.Sliced);
        game.Tick(game.SecondsLeft(3)+.01f);
        check(f.slots[3].Ready(3) && f.cash==start-7 && f.powerBill==1 && f.MachineRate(3)==1.2f,
            "Olej płaci się za każdą rozpoczętą piątkę, termostat skraca cykl");
        Reset(5);
        start=f.cash;
        void Pack(int n)
        {
            f.slots[5]=new Slot{batch=Lot(n,Stage.Salted)};
            game.Tick(game.SecondsLeft(5)+.01f);
        }
        Pack(7);
        Reload();
        Pack(4);
        check(f.cash==start-12 && f.powerBill==1 && f.energyRemainder==1 && f.produced==11 && f.Valid(),
            "Folia kosztuje złotówkę za paczkę, a licznik prądu przechodzi przez zapis");

        Reset(1);
        f.hand=Lot(4,Stage.Washed);
        f.hand.done=2;
        check(game.UseStation(1) && Near(f.slots[1].elapsed,rules.machines[1].seconds*.5f),
            "Maszyna kończy partię rozpoczętą ręcznie");
        Reload();
        game.Tick(game.SecondsLeft(1)+.01f);
        check(f.slots[1].batch.stage==Stage.Peeled && f.slots[1].batch.items[3].id==4 && f.Valid(),
            "Rozpoczęta partia kończy się po wczytaniu z tymi samymi bulwami");

        Reset(5);
        f.Bin(0)=Lot(14,Stage.Packed,91);
        f.Bin(1)=Lot(17,Stage.Packed,90);
        f.Bin(2)=Lot(5,Stage.Fried);
        f.slots[5].batch=Lot(9,Stage.Packed,90);
        check(game.TickDocks(1)==-1 && f.slots[5].batch.count==9,"Wyłączony odbiór zostawia paczki w pakowarce");
        game.ToggleDock(0);
        check(game.TickDocks(1)==1 && game.PacksMoved.count==3 && f.Stock(1).count==20 &&
            f.slots[5].batch.count==6 && f.Stock(0).count==14 && f.Stock(2).stage==Stage.Fried &&
            f.Valid(),"Pakowarka dopełnia zgodną skrzynię do 20 i zachowuje resztę");
        Reload();
        check(game.TickDocks(1)==-1 && f.slots[5].batch.count==6,
            "Po wczytaniu brak miejsca nadal chroni partie o różnych ocenach");
        f.Bin(0)=default;
        check(game.TickDocks(1)==0 && game.PacksMoved.count==6 && f.Stock(0).count==6 &&
            f.slots[5].batch.Empty && f.produced==0 && f.Valid(),"Wolna skrzynia przyjmuje resztę bez ponownego naliczania produkcji");

        Reset(0,1,2,3,4,5,Farm.Intake);
        game.LinkDocks();
        for(int i=0;i<2;i++) { f.hand=Lot(20,Stage.Raw); game.ToCellar(); }
        for(int i=0;i<900;i++)
        {
            game.Tick(.1f);
            game.TickDocks(.1f);
            game.TickIntake(.1f);
            if(i%37==0) Reload();
            int total=f.CellarCount+f.slots.Sum(s=>s.batch.count)+Enumerable.Range(0,Farm.StockCount).Sum(j=>f.Stock(j).count);
            if(total!=40 || !f.Valid()) throw new Exception("Utrata albo podwojenie partii w ruchu "+total);
        }
        check(f.Stock(0).stage==Stage.Packed && f.Stock(0).count==20 && f.Stock(1).count==20 && f.produced==40 && f.powerBill==24,
            "Cała linia przerabia 40 ziemniaków z magazynu na 40 paczek mimo wielokrotnego wczytania");
    }
}
