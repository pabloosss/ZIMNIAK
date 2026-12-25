using System;

namespace Potato
{
    public enum Goal { Dig, SellRaw, Feed, Land, Buy, Raise, Workshop, SellPacks, Order, Recipe, Star, Contract, Peels, Goods, Station }

    // One step of the campaign: something to do or to buy, and why it is worth it.
    public sealed class Mission
    {
        public readonly int chapter, id, amount, reward;
        public readonly Goal goal;
        public readonly string hint;
        public Mission(int part, Goal what, int which, int count, string why, int prize=0)
        { chapter=part; goal=what; id=which; amount=count; hint=why; reward=prize; }
        public bool Paid => goal==Goal.Land || goal==Goal.Buy || goal==Goal.Raise || goal==Goal.Workshop || goal==Goal.Station || goal==Goal.Recipe;
    }

    public static class Campaign
    {
        public static readonly string[] Chapters={
            "Jedna grządka","Małe pole","Od ziemniaka do chipsa","Maszyny zamiast rąk","Pole bez rąk","Eskadra dronów","Duża farma","Imperium","Za starym płotem"
        };
        static readonly Mission[] missions=
        {
            new Mission(0,Goal.Dig,0,1,"Podejdź do kopca ziemi i trzymaj LPM. Dzikie ziemniaki same wpadną do odkurzacza.",2),
            new Mission(0,Goal.SellRaw,0,4,"Wyceluj w czerwone stoisko SKUP i trzymaj PPM. Ziemniaki polecą prosto na wagę.",2),
            new Mission(0,Goal.Feed,0,1,"Trzymaj LPM na grządce. Odkurzacz sam przekopie, posadzi, podleje i na końcu nawiezie.",2),
            new Mission(0,Goal.Land,0,2,"Dwie grządki rosną naraz. Kupisz ją przy tabliczce albo w drzewku pod klawiszem Q."),
            new Mission(0,Goal.Buy,Farm.Rake,1,"Strumień sięga dalej, jest szerszy i szybciej uprawia grządki."),
            new Mission(0,Goal.Land,0,3,"Trzecia grządka zamyka pierwsze pole."),

            new Mission(1,Goal.Buy,Farm.Sprinkler,1,"Zraszacze same podlewają każdą grządkę."),
            new Mission(1,Goal.Land,0,5,"Więcej ziemi to więcej ziemniaków z jednego obchodu."),
            new Mission(1,Goal.Buy,Farm.Worker,1,"Twoja pierwsza rolniczka. Sama sadzi, podlewa, nawozi i zbiera. Klawisz K otwiera okno pracowników."),
            new Mission(1,Goal.Buy,Farm.Pail,1,"Trzydzieści ziemniaków zamiast dwudziestu na jeden raz."),
            new Mission(1,Goal.Buy,Farm.Boots,1,"Mniej czasu na chodzenie między polem a skupem."),
            new Mission(1,Goal.Raise,Farm.Compost,1,"Każda grządka da o jednego ziemniaka więcej."),
            new Mission(1,Goal.Workshop,0,1,"W środku czeka taśma i pierwsza maszyna: myjka. Za umyte ziemniaki skup płaci więcej."),

            new Mission(2,Goal.Goods,0,6,"Wystrzel ziemniaki do leja i kręć korbą. Klikaj, gdy wskaźnik jest na zielonym. Umyte sprzedaj w skupie.",10),
            new Mission(2,Goal.Buy,0,1,"Stań przy myjce i naciśnij F. Silnik kręci sam, na początku powoli. Korbą możesz mu pomóc."),
            new Mission(2,Goal.Station,0,2,"Dostawisz ją do taśmy za myjką. Obrane ziemniaki są jeszcze droższe."),
            new Mission(2,Goal.Buy,1,1,"Myjka i obieraczka pracują same. Ty możesz wrócić na pole."),
            new Mission(2,Goal.Buy,Farm.Triple,1,"Każdy obrót korby przepuści dwa rzędy zamiast jednego."),
            new Mission(2,Goal.Peels,0,10,"Obierki wpadają do beczki obok leja. Podejdź i oddaj je rolnikowi za parę złotych.",10),
            new Mission(2,Goal.Station,0,3,"Plasterki biorą restauracje. Płacą więcej niż za całe ziemniaki."),
            new Mission(2,Goal.Buy,Farm.Olek,1,"Drugi rolnik na pole. We dwoje z Mają nakarmią taśmę, gdy Ty kręcisz korbą."),
            new Mission(2,Goal.Buy,2,1,"Każda nowa maszyna może od razu dostać tani silnik."),
            new Mission(2,Goal.Buy,Farm.Depot,1,"Stań przy skrzyni TOWARY na końcu taśmy i naciśnij F. Zmieści się dwa razy więcej."),
            new Mission(2,Goal.Buy,Farm.Width,1,"Trzy ziemniaki w każdym rzędzie. Więcej towaru z tej samej pracy."),
            new Mission(2,Goal.Station,0,4,"Z plasterków powstają chrupiące chipsy. Od teraz zużywasz olej."),
            new Mission(2,Goal.Buy,3,1,"Chipsy same wypływają z oleju."),
            new Mission(2,Goal.Raise,Farm.Brand,1,"Marka podnosi cenę wszystkiego, co schodzi z taśmy."),
            new Mission(2,Goal.Station,0,5,"Sól, a później papryka, ser i trufla. Tu dodajesz smaki."),
            new Mission(2,Goal.Buy,4,1,"Zostaje już tylko pakowanie."),
            new Mission(2,Goal.Station,0,6,"Ostatnia maszyna. Paczki możesz wysyłać na zamówienia i do miasta."),
            new Mission(2,Goal.Buy,5,1,"Cała taśma jedzie sama i nabiera rozpędu: do 30% szybciej."),
            new Mission(2,Goal.SellPacks,0,5,"Twoje pierwsze własne chipsy w paczkach.",25),
            new Mission(2,Goal.Order,0,1,"Każda sprzedana paczka liczy się do zamówienia w prawym dolnym rogu.",20),

            new Mission(3,Goal.Land,0,6,"Dwa pełne pola wykarmią maszyny."),
            new Mission(3,Goal.Buy,3,4,"Najwolniejsza maszyna hamuje całą taśmę. Przyspiesz ją klawiszem F."),
            new Mission(3,Goal.Buy,5,4,"Teraz czeka pakowarka. Klawisz Tab zawsze pokaże, co hamuje resztę."),
            new Mission(3,Goal.Buy,Farm.Bell,1,"Zadzwoń, a rolnicy i ziemniaki przyspieszą dwa razy. Potem dzwon odpoczywa minutę."),
            new Mission(3,Goal.Buy,Farm.Lane,1,"Koniec noszenia. Wystrzel plon do kosza przy polu, a taśma zawiezie go do skrzyni."),
            new Mission(3,Goal.Buy,Farm.Driver,1,"Sam zabiera towar ze skrzyni. W mieście dostaje o 20% więcej niż w skupie."),
            new Mission(3,Goal.Buy,Farm.Drone,1,"Zbiera wszystko, co leży na ziemi, i znajduje ziemniaki przeoczone przez rolników. To dodatkowy plon."),
            new Mission(3,Goal.Buy,Farm.Tools,1,"Lepsze narzędzia przyspieszają wszystkich rolników naraz."),
            new Mission(3,Goal.Buy,Farm.Franek,1,"Trzeci rolnik. Im więcej osób na polu, tym mniej grządek czeka."),
            new Mission(3,Goal.Buy,Farm.Bartek,1,"Dosypuje do leja, nosi towar, oddaje obierki i sprzedaje nadwyżkę. W wolnej chwili pomaga na polu."),
            new Mission(3,Goal.Buy,Farm.Slices,1,"Krajalnica zrobi więcej plasterków z tych samych ziemniaków."),
            new Mission(3,Goal.Buy,Farm.Depot,2,"Więcej miejsca w skrzyni. Taśma nie staje, gdy kierowca jest w mieście."),
            new Mission(3,Goal.Buy,Farm.Intake,1,"Ziemniaki same wjadą do leja, a Bartek zajmie się resztą i polem."),
            new Mission(3,Goal.Buy,Farm.Courier,1,"Zabiera to, czego nie zdąży zawieźć kierowca. Po zwykłej cenie, ale całą skrzynię naraz."),

            new Mission(4,Goal.Land,0,9,"Linia przerobi więcej, niż daje obecne pole."),
            new Mission(4,Goal.Buy,Farm.Zosia,1,"Dziewięć grządek to sporo pracy. W oknie pracowników (K) każdemu wybierzesz stanowisko."),
            new Mission(4,Goal.Buy,Farm.Tools,Farm.OnePass,"Od trzeciego poziomu rolnik zbiera, sadzi i nawozi grządkę za jednym podejściem."),
            new Mission(4,Goal.Buy,Farm.Golden,1,"Co jakiś czas grządka w złotej ramie da dwa razy więcej ziemniaków."),
            new Mission(4,Goal.Recipe,1,1,"Paczki o smaku papryki są droższe."),
            new Mission(4,Goal.Contract,0,1,"Miasto płaci więcej niż skup. Oferty wiszą na tablicy MIASTO i w sklepie.",60),
            new Mission(4,Goal.Buy,Farm.Silo,1,"Nadmiar plonu poczeka na linię zamiast blokować pole."),
            new Mission(4,Goal.Buy,Farm.Thermostat,1,"Każda paczka kosztuje mniej oleju."),
            new Mission(4,Goal.Buy,Farm.Driver,3,"Większe i szybsze auto. Kierowca zabiera więcej i prędzej wraca."),
            new Mission(4,Goal.Raise,Farm.Tuning,1,"Wszystkie maszyny naraz przyspieszają o 10%."),

            new Mission(5,Goal.Buy,Farm.Guard,1,"Sam przepędza stonkę, która zjada ziemniaki z grządek."),
            new Mission(5,Goal.Buy,Farm.Drone,2,"Drugi dron lata obok pierwszego. Co dwa poziomy przybywa następny."),
            new Mission(5,Goal.Buy,Farm.Hives,1,"Pszczoły lecą na pole, które rośnie najdłużej, i całe od razu dojrzewa."),
            new Mission(5,Goal.Buy,Farm.Kasia,1,"Staje przy maszynie, na którą czeka taśma, i ją przyspiesza."),
            new Mission(5,Goal.Buy,Farm.Starch,1,"Przerabia obierki na skrobię i sam ją sprzedaje."),
            new Mission(5,Goal.Buy,Farm.Sprinkler,4,"Im lepsze zraszacze, tym szybciej rosną ziemniaki."),
            new Mission(5,Goal.Buy,Farm.Cargo,1,"Wozi paczki ze skrzyni do klientów w mieście."),
            new Mission(5,Goal.Contract,0,5,"Każda kolejna umowa jest większa. Smak wybierasz w zakładce Smaki.",300),
            new Mission(5,Goal.Buy,Farm.Tools,Farm.WholeField,"Od szóstego poziomu rolnik obrabia całe pole, czyli trzy grządki naraz."),

            new Mission(6,Goal.Land,0,12,"Cztery pola pracują już bez Ciebie."),
            new Mission(6,Goal.Buy,Farm.Staszek,1,"Piąty rolnik. Cała załoga razem obsłuży nawet największe pole."),
            new Mission(6,Goal.Buy,Farm.Lane,2,"Każdy poziom taśmy podłącza następne pole."),
            new Mission(6,Goal.Buy,3,7,"Frytkownica jest najwolniejsza. Klawisz Tab pokaże wąskie gardło."),
            new Mission(6,Goal.Buy,Farm.Width,3,"Pięć ziemniaków w rzędzie przyspiesza wszystkie maszyny naraz."),
            new Mission(6,Goal.Buy,Farm.Sprinkler,Farm.RoofLevel,"Na ósmym poziomie pola dostają szklarnie, a ziemniaki rosną dużo szybciej."),
            new Mission(6,Goal.Buy,Farm.Hania,1,"Sprzedaje ze skrzyni w Twoim skupie, także wtedy, gdy kierowca jest w drodze."),
            new Mission(6,Goal.Buy,Farm.Kiosk,1,"Sprzedaje pojedyncze paczki o 2 zł drożej."),
            new Mission(6,Goal.Buy,Farm.Drone,4,"Trzy drony po cztery ziemniaki sprzątną pole w kilka chwil."),
            new Mission(6,Goal.Raise,Farm.Orders,Farm.TrustLevel,"Od piątego poziomu lepiej płaci też miasto za umowy."),
            new Mission(6,Goal.Recipe,2,1,"Ser i cebula to jeszcze droższa paczka."),
            new Mission(6,Goal.Raise,Farm.Brand,Farm.QualityLevel,"Od dwunastego poziomu dochodzi dopłata do paczek najlepszej jakości."),
            new Mission(6,Goal.Buy,Farm.Slices,4,"Czternaście paczek z dziesięciu ziemniaków."),
            new Mission(6,Goal.Land,0,18,"Sześć pól. Przed Tobą jeszcze cztery do starego płotu."),
            new Mission(6,Goal.Order,0,10,"Kolejne zamówienia są coraz większe i lepiej płatne.",500),

            new Mission(7,Goal.Buy,Farm.Courier,Farm.PalletLevel,"Od piątego poziomu dostajesz premię za każde 20 paczek w wysyłce."),
            new Mission(7,Goal.Recipe,3,1,"Ostre chilli. Sprawdzaj codzienną modę, bo podnosi cenę o połowę."),
            new Mission(7,Goal.Raise,Farm.Tuning,5,"Szybsza linia nadąży za nowymi polami."),
            new Mission(7,Goal.Buy,Farm.Drone,8,"Pełna eskadra: pięć dronów naraz."),
            new Mission(7,Goal.Buy,Farm.Golden,5,"Co czwarta grządka da dwa razy więcej."),
            new Mission(7,Goal.Contract,0,25,"Całe miasto je Twoje chipsy.",5000),
            new Mission(7,Goal.Land,0,24,"Osiem pól z rzędu."),
            new Mission(7,Goal.Buy,Farm.Lane,6,"Osiem koszy i jedna taśma do skrzyni."),
            new Mission(7,Goal.Recipe,4,1,"Trufla to najdroższy smak w grze."),
            new Mission(7,Goal.Land,0,30,"Dziesięć pól, aż po stary płot. Dziadek nigdy nie doszedł dalej."),

            new Mission(8,Goal.Land,0,31,"Płot znika. Za nim czeka jeszcze osiem pól."),
            new Mission(8,Goal.Buy,Farm.Lane,9,"Taśma jedzie dalej na południe, za stary płot."),
            new Mission(8,Goal.Land,0,42,"Czternaście pól. Ziemniaków będzie więcej niż kiedykolwiek."),
            new Mission(8,Goal.Buy,Farm.Hives,8,"Pszczoły zdążą odwiedzić każde pole."),
            new Mission(8,Goal.Raise,Farm.Tuning,15,"Taśma musi przerobić to wszystko."),
            new Mission(8,Goal.Land,0,54,"Wszystkie pola na mapie."),
            new Mission(8,Goal.Buy,Farm.Lane,16,"Osiemnaście koszy i jedna taśma do skrzyni."),
            new Mission(8,Goal.Star,0,1,"Załóż nową farmę. Złoty ziemniak na stałe podnosi ceny o 10%.")
        };
        public static int Count => missions.Length;
        public static Mission At(int i) => i>=0 && i<missions.Length?missions[i]:null;
        public static int First(int chapter) => Array.FindIndex(missions,m => m.chapter==chapter);
        public static int Size(int chapter) => Array.FindAll(missions,m => m.chapter==chapter).Length;
    }

    public sealed partial class Farm
    {
        // Counters for the first lessons and the number of finished campaign steps.
        public int mission, dug, rawSold, fed;

        public bool Broke => cash<SeedPrice;
        public int Chapter => mission<Campaign.Count?Campaign.At(mission).chapter:Campaign.Chapters.Length-1;
        public int Reached(Mission m)
        {
            switch(m.goal)
            {
                case Goal.Dig: return dug;
                case Goal.SellRaw: return rawSold;
                case Goal.Feed: return fed;
                case Goal.Land: return land;
                case Goal.Buy: return Rank(m.id);
                case Goal.Raise: return levels[m.id];
                case Goal.Workshop: return workshop?1:0;
                case Goal.Station: return steps;
                case Goal.Goods: return (int)Math.Min(MaxCash,(long)goodsSold+sold);
                case Goal.SellPacks: return sold;
                case Goal.Order: return order;
                case Goal.Recipe: return recipes[m.id]?1:0;
                case Goal.Contract: return contractsDone;
                case Goal.Peels: return peelsSold;
                default: return stars;
            }
        }
        public bool Done(Mission m) => Reached(m)>=m.amount;
        // An older save goes straight to the first step it has not reached yet.
        internal void SkipMissions()
        {
            while(mission<Campaign.Count && Done(Campaign.At(mission))) mission++;
        }
        internal void CountRaw(int count) => rawSold=(int)Math.Min(MaxCash,(long)rawSold+count);
        bool MissionsValid() => mission>=0 && mission<=Campaign.Count && dug>=0 && rawSold>=0 && fed>=0;
    }

    public sealed partial class Business
    {
        // What the missing part of a step costs right now. Zero when there is nothing to pay.
        public int PriceOf(Mission m)
        {
            switch(m.goal)
            {
                case Goal.Land: return LandCost;
                case Goal.Buy: return PriceOf(m.id);
                case Goal.Raise: return LevelCost(m.id);
                case Goal.Workshop: case Goal.Station: return StationCost;
                case Goal.Recipe: return rules.flavors[m.id].cost;
                default: return 0;
            }
        }
        // Paid steps give back a tenth of the price of the last level they asked for.
        public int RewardFor(Mission m)
        {
            int price=0;
            switch(m.goal)
            {
                case Goal.Land: price=PriceOfLand(m.amount-1); break;
                case Goal.Buy: price=PriceAt(m.id,m.amount-1); break;
                case Goal.Raise: price=LevelPrice(m.id,m.amount-1); break;
                case Goal.Workshop: price=rules.workshop; break;
                case Goal.Station: price=rules.recipes[m.amount-1].cost; break;
                case Goal.Recipe: price=rules.flavors[m.id].cost; break;
            }
            return m.reward>0?m.reward:Math.Max(2,price/10);
        }
        // Finishes at most one step at a time, so each gets its own message.
        public Mission FinishMission()
        {
            var m=Campaign.At(f.mission);
            if(m==null || !f.Done(m)) return null;
            f.mission++;
            Earn(RewardFor(m));
            return m;
        }

        // After the campaign the panel keeps pointing at the cheapest thing left to buy.
        public Mission Advice()
        {
            var m=Campaign.At(f.mission);
            if(m!=null) return m;
            long best=long.MaxValue;
            void Offer(Goal goal,int id,int amount,int price,string why)
            {
                if(price>=best) return;
                best=price;
                m=new Mission(Campaign.Chapters.Length-1,goal,id,amount,why);
            }
            if(f.land<Farm.MaxBeds) Offer(Goal.Land,0,f.land+1,LandCost,"Więcej ziemniaków dla linii.");
            for(int i=0;i<Farm.FlavorCount;i++)
                if(!f.recipes[i]) Offer(Goal.Recipe,i,1,rules.flavors[i].cost,"Droższe paczki.");
            for(int i=0;i<Farm.EquipmentCount;i++)
                if(Farm.ForSale(i) && !Outdated(i) && MissingRequirement(i)=="" && !Maxed(i)) Offer(Goal.Buy,i,f.Rank(i)+1,PriceOf(i),"Najtańsze ulepszenie, jakie zostało.");
            for(int i=0;i<Farm.LevelCount;i++)
                if(!Farm.BundledLevel(i) && f.levels[i]<rules.levels[i].max) Offer(Goal.Raise,i,f.levels[i]+1,LevelCost(i),"Najtańsze ulepszenie, jakie zostało.");
            return m;
        }
    }
}
