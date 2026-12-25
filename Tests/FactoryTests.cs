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
            f=new Farm {workshop=true,cash=5000};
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

        Reset();
        for(int i=0;i<6;i++)
        {
            int id=Farm.PressureWash+i;
            if(game.Purchase(id) || !game.Purchase(i) || !game.Purchase(id) || !f.Active(id) ||
                !game.ToggleDevice(id) || f.Active(id) || !game.ToggleDevice(id))
                throw new Exception("Wymagania i przełącznik "+rules.machines[id].label);
        }
        check(f.Valid(),"Każdy z sześciu modułów wymaga własnego automatu i ma przełącznik");
        f.slots[0].batch=Lot(5,Stage.Raw);
        f.slots[2].batch=Lot(9,Stage.Peeled);
        bool Near(float a,float b) => Math.Abs(a-b)<.0001f;
        check(Near(f.MachineRate(0),1.5f) && Near(game.SecondsLeft(0),rules.machines[0].seconds/1.5f) &&
            Near(f.MachineRate(2),1.2f),"Dysze pomagają w małych partiach, ostrza działają też poniżej dziesięciu sztuk");
        f.slots[0].batch=Lot(6,Stage.Raw);
        f.slots[2].batch=Lot(10,Stage.Peeled);
        check(Near(f.MachineRate(0),1.2f) && Near(f.MachineRate(2),1.5f) &&
            game.Purchase(Farm.Drive) && Near(f.MachineRate(2),1.75f),
            "Duże partie korzystają z dysz, ostrzy i napędu bez mnożenia premii");

        Reset(1,Farm.Polisher);
        f.slots[1].batch=Lot(2,Stage.Washed,88);
        f.slots[1].batch.items[1].grade=98;
        f.slots[1].batch.quality=93;
        game.Tick(4);
        var peeled=f.slots[1].batch;
        check(peeled.stage==Stage.Peeled && peeled.items[0].id==1 && peeled.items[1].id==2 &&
            peeled.items[0].grade==93 && peeled.items[1].grade==100 && peeled.quality==96 && f.Valid(),
            "Szczotki polerują każdą bulwę oddzielnie i zachowują jej numer");

        f.slots[1]=new Slot{batch=Lot(4,Stage.Washed,100)};
        game.Tick(rules.machines[1].seconds/1.2f+.01f);
        check(f.slots[1].Ready(1) && f.slots[1].batch.quality==100,"Szczotki przyspieszają też partie najwyższej jakości");

        Reset(3,Farm.OilFilter,Farm.Thermostat);
        int start=f.cash;
        f.slots[3].batch=Lot(11,Stage.Sliced);
        game.Tick(game.SecondsLeft(3)+.01f);
        check(f.slots[3].Ready(3) && f.cash==start-4 && f.powerBill==1 && f.MachineRate(3)==1.2f,
            "Termostat skraca cykl, filtr obniża rachunek za każdą rozpoczętą piątkę");
        game.ToggleDevice(Farm.OilFilter);
        f.slots[3]=new Slot{batch=Lot(11,Stage.Sliced)};
        game.Tick(game.SecondsLeft(3)+.01f);
        check(f.cash==start-11 && f.powerBill==2 && f.Valid(),"Wyłączenie filtra przywraca pełny koszt oleju");

        Reset(4,Farm.SpiceMill);
        f.slots[4].batch=Lot(3,Stage.Fried,65);
        game.Tick(2);
        check(f.slots[4].Ready(4) && f.slots[4].batch.quality==75,
            "Młynek poprawia słabszą partię o dziesięć punktów");
        f.slots[4]=new Slot{batch=Lot(3,Stage.Fried,100)};
        game.Tick(rules.machines[4].seconds/1.25f+.01f);
        check(f.slots[4].Ready(4) && f.slots[4].batch.quality==100,"Młynek skraca dozowanie przy maksymalnej jakości");
        Reset(5,Farm.FilmReel);
        start=f.cash;
        void Pack(int n)
        {
            f.slots[5]=new Slot{batch=Lot(n,Stage.Salted)};
            game.Tick(game.SecondsLeft(5)+.01f);
        }
        Pack(7);
        Reload();
        game.ToggleDevice(Farm.FilmReel);
        Pack(4);
        check(f.filmScraps==1 && f.cash==start-10 && f.powerBill==1,"Resztki folii przetrwają zapis i pauzę nawijarki");
        game.ToggleDevice(Farm.FilmReel);
        Pack(20);
        check(f.filmScraps==0 && f.cash==start-25 && f.powerBill==3 && f.produced==31 && f.Valid(),
            "Siedem darmowych folii w jednym pełnym cyklu, bez podwójnego liczenia produkcji");

        Reset();
        check(!game.Purchase(Farm.Consolidator) && !game.Purchase(Farm.ShelfLoader) &&
            !game.Purchase(Farm.FlowSensor) && !game.Purchase(Farm.Bypass),
            "Moduły logistyczne wymagają urządzeń, które mogą wykorzystać");
        Reset(0,1,Farm.FlowSensor,Farm.ShelfLoader);
        f.slots[0].batch=Lot(4,Stage.Washed);
        f.slots[1].batch=Lot(1,Stage.Washed);
        game.Tick(1);
        check(Near(f.slots[1].elapsed,1.35f) && f.Jammed(1),"Czujnik podnosi tempo blokującego automatu o 35%");
        f.Bin(1)=Lot(2,Stage.Washed);
        f.Bin(2)=Lot(1,Stage.Packed);
        game.TickFactory(.1f);
        check(f.slots[0].Ready(0) && f.Stock(1).count==2 && f.Stock(2).count==1 && f.Valid(),
            "Zator nie przenosi partii do regału i nie zabiera zapasu");
        f.slots[1]=new Slot();
        game.TickFactory(.1f);
        check(f.Stock(1).count==2 && f.slots[1].batch.Empty,"Partia czekająca na taśmę ma pierwszeństwo przed podajnikiem");
        f.slots[0].belt=.4f;
        game.TickFactory(1);
        check(f.Stock(1).count==2 && f.slots[1].batch.Empty && f.Valid(),
            "Taśma rezerwuje maszynę przed podajnikiem z regału");
        f.slots[0]=new Slot();
        game.TickFactory(1);
        check(f.Stock(1).Empty && f.slots[1].batch.items[0].id==6 && f.Stock(2).stage==Stage.Packed && f.Valid(),
            "Podajnik zwrotny uruchamia właściwy automat i zostawia paczki do wysyłki");

        Reset(1,Farm.ShelfLoader,Farm.Polisher);
        f.Bin(2)=Lot(4,Stage.Washed);
        f.Bin(2).done=3;
        game.ToggleDevice(Farm.ShelfLoader);
        game.TickFactory(1);
        check(f.Stock(2).done==3 && f.slots[1].batch.Empty,"Wyłączony podajnik chroni rozpoczętą partię gracza");
        game.ToggleDevice(Farm.ShelfLoader);
        game.TickFactory(.1f,false);
        check(f.Stock(2).done==3 && f.slots[1].batch.Empty,"Podajnik czeka na zakończenie ruchu gracza");
        game.TickFactory(.1f);
        Reload();
        check(f.Stock(2).Empty && Near(f.slots[1].elapsed,rules.machines[1].seconds*.75f) &&
            f.slots[1].batch.done==3,"Wznowienie ostatniej ćwiartki partii ze skrzyni po zapisie");
        game.Tick(game.SecondsLeft(1)+.01f);
        peeled=f.slots[1].batch;
        check(peeled.stage==Stage.Peeled && peeled.items[2].grade==90 && peeled.items[3].grade==95 &&
            peeled.quality==91 && f.Valid(),"Polerowanie objęło wyłącznie bulwę pozostawioną maszynie");
        Reset(1);
        f.hand=Lot(4,Stage.Washed);
        f.hand.done=2;
        check(game.UseStation(1) && Near(f.slots[1].elapsed,rules.machines[1].seconds*.5f),
            "Ręczny załadunek automatu również zachowuje pracę przy blacie");

        Reset(5,Farm.Consolidator);
        f.Bin(0)=Lot(14,Stage.Packed,91);
        f.Bin(1)=Lot(17,Stage.Packed,90);
        f.Bin(2)=Lot(5,Stage.Fried);
        f.slots[5].batch=Lot(9,Stage.Packed,90);
        check(game.TickDocks(1)==-1 && f.slots[5].batch.count==9,"Wyłączony odbiór zatrzymuje też scalacz");
        game.ToggleDock(0);
        check(game.TickDocks(1)==1 && game.PacksMoved.count==3 && f.Stock(1).count==20 &&
            f.slots[5].batch.count==6 && f.Stock(0).count==14 && f.Stock(2).stage==Stage.Fried &&
            f.Valid(),"Scalacz dopełnia zgodną skrzynię do 20 i zachowuje resztę w pakowarce");
        Reload();
        check(game.TickDocks(1)==-1 && f.slots[5].batch.count==6,
            "Po wczytaniu brak miejsca nadal chroni partie o różnych ocenach");
        f.Bin(0)=default;
        check(game.TickDocks(1)==0 && game.PacksMoved.count==6 && f.Stock(0).count==6 &&
            f.slots[5].batch.Empty && f.produced==0 && f.Valid(),"Wolna skrzynia przyjmuje resztę bez ponownego naliczania produkcji");
        f.Bin(2)=default;
        f.slots[5].batch=Lot(5,Stage.Packed,90);
        game.ToggleDevice(Farm.Consolidator);
        check(game.TickDocks(1)==2 && f.Stock(0).count==6 && f.Stock(2).count==5,
            "Przy wyłączonym scalaczu nowa partia zajmuje pustą skrzynię");

        Reset(2,4,Farm.Bypass);
        f.slots[2].batch=Lot(7,Stage.Sliced);
        f.cash=9;
        game.TickFactory(3);
        check(f.slots[2].Ready(2) && f.cash==9,"Robot czeka na pieniądze na pracę i materiały");
        f.cash=10;
        f.slots[3].batch=Lot(3,Stage.Sliced);
        game.TickFactory(3);
        check(f.slots[2].Ready(2) && f.slots[3].batch.count==3 && f.cash==10,
            "Robot nie przejmuje garnka gracza");
        f.slots[3]=new Slot();
        game.TickFactory(1.5f);
        Reload();
        game.TickFactory(1.5f);
        check(f.cash==0 && f.slots[2].batch.Empty && f.slots[4].batch.stage==Stage.Fried &&
            f.slots[4].batch.count==7 && f.Stock(0).Empty && f.Valid(),
            "Po wczytaniu robot kończy brakujący etap i pobiera opłatę dokładnie raz");
        f.filmScraps=3;
        check(!f.Valid(),"Walidacja odrzuca błędny stan nawijarki");
        f.filmScraps=0;
        f.robotCycle=float.NaN;
        check(!f.Valid(),"Walidacja odrzuca uszkodzony zegar robota");

        Reset(0,1,2,3,4,5,Farm.Land);
        for(int i=Farm.PressureWash;i<=Farm.FlowSensor;i++)
            if(!game.Purchase(i)) throw new Exception("Moduł "+i);
        check(Near(f.MachineRate(3),1.2f),"Po zakupie frytkownicy robot wciąż przyspiesza smażenie o 20%");
        game.ToggleDock(0);
        f.Bin(0)=Lot(14,Stage.Raw);
        f.Bin(2)=Lot(6,Stage.Raw);
        start=f.cash;
        for(int i=0;i<500;i++)
        {
            game.Tick(.1f);
            game.TickDocks(.1f);
            game.TickFactory(.1f);
            if(i%37==0) Reload();
            int total=f.slots.Sum(s=>s.batch.count)+Enumerable.Range(0,Farm.StockCount).Sum(j=>f.Stock(j).count);
            if(total!=20 || !f.Valid()) throw new Exception("Utrata albo podwojenie partii w ruchu");
        }
        check(f.Stock(0).stage==Stage.Packed && f.Stock(0).count==20 && f.Stock(0).quality==100 &&
            f.produced==20 && f.cash==start-36 && f.powerBill==12,
            "Podajnik wznowił dwie partie i scalacz połączył 20 paczek mimo wielokrotnego wczytania");
    }
}
