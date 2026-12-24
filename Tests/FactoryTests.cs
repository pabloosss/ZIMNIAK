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
            f=new Farm{cash=5000};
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
        check(f.MachineRate(0)==3 && game.SecondsLeft(0)==1 && f.MachineRate(2)==1,
            "Dysze skracają mycie małej partii, ostrza czekają na dziesiątą sztukę");
        f.slots[0].batch=Lot(6,Stage.Raw);
        f.slots[2].batch=Lot(10,Stage.Peeled);
        check(f.MachineRate(0)==1.5f && f.MachineRate(2)==2 &&
            game.Purchase(Farm.Drive) && f.MachineRate(2)==3,
            "Duże partie korzystają z dysz, ostrzy i wspólnego napędu");

        Reset(1,Farm.Polisher);
        f.slots[1].batch=Lot(2,Stage.Washed,88);
        f.slots[1].batch.items[1].grade=98;
        f.slots[1].batch.quality=93;
        game.Tick(4);
        var peeled=f.slots[1].batch;
        check(peeled.stage==Stage.Peeled && peeled.items[0].id==1 && peeled.items[1].id==2 &&
            peeled.items[0].grade==93 && peeled.items[1].grade==100 && peeled.quality==96 && f.Valid(),
            "Szczotki polerują każdą bulwę oddzielnie i zachowują jej numer");

        Reset(3,Farm.OilFilter,Farm.Thermostat);
        int start=f.cash;
        f.slots[3].batch=Lot(11,Stage.Sliced);
        game.Tick(5);
        check(f.slots[3].Ready(3) && f.cash==start-3 && f.MachineRate(3)==1.2f,
            "Termostat skraca cykl, filtr obniża rachunek za każdą rozpoczętą piątkę");
        game.ToggleDevice(Farm.OilFilter);
        f.slots[3]=new Slot{batch=Lot(11,Stage.Sliced)};
        game.Tick(5);
        check(f.cash==start-9 && f.Valid(),"Wyłączenie filtra przywraca pełny koszt oleju");

        Reset(4,Farm.SpiceMill);
        f.slots[4].batch=Lot(3,Stage.Fried,65);
        game.Tick(2);
        check(f.slots[4].Ready(4) && f.slots[4].batch.quality==80,
            "Młynek poprawia słabszą partię o piętnaście punktów");
        Reset(5,Farm.FilmReel);
        start=f.cash;
        void Pack(int n)
        {
            f.slots[5]=new Slot{batch=Lot(n,Stage.Salted)};
            game.Tick(4);
        }
        Pack(6);
        Reload();
        game.ToggleDevice(Farm.FilmReel);
        Pack(4);
        check(f.filmScraps==2 && f.cash==start-3,"Resztki folii przetrwają zapis i pauzę nawijarki");
        game.ToggleDevice(Farm.FilmReel);
        Pack(20);
        check(f.filmScraps==0 && f.cash==start-5 && f.produced==30 && f.Valid(),
            "Dwie darmowe porcje folii w jednym pełnym cyklu, bez podwójnego liczenia produkcji");

        Reset(0,1,Farm.FlowSensor,Farm.ShelfLoader,Farm.FactoryCrane);
        f.slots[0].batch=Lot(4,Stage.Washed);
        f.slots[1].batch=Lot(1,Stage.Washed);
        game.Tick(1);
        check(f.slots[1].elapsed==2 && f.Jammed(1),"Czujnik przyspiesza automat, przed którym czeka partia");
        f.crate=Lot(2,Stage.Raw);
        f.Bin(3)=Lot(1,Stage.Packed);
        game.TickFactory(.1f);
        check(f.Stock(5).count==4 && f.Stock(5).items[0].id==1 && f.Stock(3).count==1 &&
            f.crate.count==2 && f.slots[0].batch.Empty && f.MachineRate(1)==1,
            "Suwnica zwalnia zator bez ruszania B1 i zajętego B2");
        f.slots[0].batch=Lot(4,Stage.Washed);
        game.TickFactory(1);
        check(f.slots[0].Ready(0) && f.Valid(),"Pełny bufor zatrzymuje suwnicę");
        f.slots[1]=new Slot();
        f.slots[0].belt=.4f;
        game.TickFactory(1);
        check(f.Stock(5).count==4 && f.slots[1].batch.Empty && f.Valid(),
            "Taśma rezerwuje maszynę przed podajnikiem z regału");
        f.slots[0]=new Slot();
        game.TickFactory(1);
        check(f.Stock(5).Empty && f.slots[1].batch.items[0].id==1 && f.Valid(),
            "Powrót tej samej partii z bufora do właściwej maszyny");

        Reset(Farm.Consolidator);
        f.Bin(3)=Lot(11,Stage.Washed,90);
        f.Bin(5)=Lot(10,Stage.Washed,100);
        game.TickFactory(1);
        check(f.Stock(5).count==10 && f.Stock(3).count==11,"Scalacz nie przekracza pojemności skrzyni");
        f.Bin(5)=Lot(9,Stage.Washed,100);
        f.Bin(3).done=1;
        game.TickFactory(1);
        check(f.Stock(3).done==1 && f.Stock(5).count==9,"Scalacz zostawia niedokończoną pracę graczowi");
        f.Bin(3).done=0;
        game.TickFactory(1);
        check(f.Stock(5).Empty && f.Stock(3).count==20 && f.Stock(3).quality==94 &&
            f.Stock(3).items[11].id==22 && f.Valid(),"Połączenie dwóch skrzyń zachowuje tożsamość i średnią jakość");
        f.Bin(3)=Lot(3,Stage.Fried,80);
        f.Bin(5)=Lot(2,Stage.Fried,90);
        game.TickFactory(1);
        check(f.Stock(5).count==2 && f.Stock(3).count==3,"Scalacz rozdziela chipsy różnej jakości");
        f.Bin(5).quality=80;
        game.TickFactory(1);
        check(f.Stock(5).Empty && f.Stock(3).count==5 && f.Valid(),"Połączenie zgodnych partii chipsów");

        Reset(5,Farm.DispatchArm);
        f.slots[5].batch=Lot(15,Stage.Packed);
        f.rack=Lot(1,Stage.Fried);
        f.Bin(2)=f.Bin(4)=Lot(4,Stage.Packed);
        game.TickFactory(1);
        check(f.slots[5].Ready(5),"Pauza odbioru z pakowarki zatrzymuje też przekierowanie na B");
        game.ToggleDock(0);
        f.Bin(3)=Lot(3,Stage.Peeled);
        game.TickFactory(1);
        Reload();
        f.Bin(4)=default;
        game.TickFactory(.1f);
        check(f.Stock(5).count==15 && f.Stock(4).Empty && f.slots[5].batch.Empty,
            "Nadmiar paczek czeka na B3, a zapis pamięta czas powrotu ramienia");
        game.TickFactory(1);
        check(f.Stock(4).count==15 && f.Stock(4).stage==Stage.Packed && f.Stock(5).Empty &&
            f.Stock(3).count==3 && f.rack.stage==Stage.Fried && f.Valid(),
            "Paczki trafiają na wolne A do wysyłki, bez sprzedaży ani przesuwania półproduktów");

        Reset(2,4,Farm.Bypass,Farm.FactoryCrane);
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
            f.slots[4].batch.count==7 && f.Stock(3).Empty && f.Valid(),
            "Po wczytaniu robot kończy brakujący etap i pobiera opłatę dokładnie raz");
        f.filmScraps=3;
        check(!f.Valid(),"Walidacja odrzuca błędny stan nawijarki");
        f.filmScraps=0;
        f.robotCycle=float.NaN;
        check(!f.Valid(),"Walidacja odrzuca uszkodzony zegar robota");

        Reset(0,1,2,3,4,5);
        for(int i=Farm.PressureWash;i<=Farm.FlowSensor;i++)
            if(!game.Purchase(i)) throw new Exception("Moduł "+i);
        game.ToggleDock(0);
        f.Bin(3)=Lot(14,Stage.Raw);
        f.Bin(5)=Lot(6,Stage.Raw);
        start=f.cash;
        for(int i=0;i<500;i++)
        {
            game.Tick(.1f);
            game.TickDocks(.1f);
            game.TickFactory(.1f);
            if(i%37==0) Reload();
            int total=f.slots.Sum(s=>s.batch.count)+Enumerable.Range(0,6).Sum(j=>f.Stock(j).count);
            if(total!=20 || !f.Valid()) throw new Exception("Utrata albo podwojenie partii w ruchu");
        }
        check(f.rack.stage==Stage.Packed && f.rack.count==20 && f.rack.quality==100 &&
            f.produced==20 && f.cash==start-11,"Cała linia od dwóch skrzyń B do dwudziestu paczek na A po wielokrotnym wczytaniu");
    }
}
