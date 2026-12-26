using System;

namespace Potato
{
    public enum Goal { Dig, SellRaw, Plant, Land, Field, Buy, Raise, Workshop, SellPacks, Order, Recipe, Star, Contract, Goods, Station, Set }

    // One step of the campaign: something to do or to buy, and why it is worth it.
    public sealed class Mission
    {
        public readonly int chapter, id, amount, reward;
        public readonly Goal goal;
        public readonly string hint;
        public Mission(int part, Goal what, int which, int count, string why, int prize=0)
        { chapter=part; goal=what; id=which; amount=count; hint=why; reward=prize; }
        public bool Paid => goal==Goal.Land || goal==Goal.Field || goal==Goal.Buy || goal==Goal.Raise || goal==Goal.Workshop || goal==Goal.Station || goal==Goal.Recipe;
    }

    public static class Campaign
    {
        public static readonly string[] Chapters={
            "Jedno wielkie pole","Drugie pole","Od ziemniaka do chipsa","Maszyny zamiast rąk","Pole bez rąk","Eskadra dronów","Duża farma","Imperium","Za starym płotem"
        };
        static readonly Mission[] missions=
        {
            new Mission(0,Goal.Dig,0,5,"Podejdź do pola i trzymaj LPM. Do rąk zmieści się pięć ziemniaków.",2),
            new Mission(0,Goal.SellRaw,0,5,"Pobiegnij do SKUPU i trzymaj PPM. Kupiec płaci od ręki.",3),
            new Mission(0,Goal.SellRaw,0,15,"Pole jest pełne. Wróć po następne.",5),
            new Mission(0,Goal.Buy,Farm.Pail,1,"Naciśnij Q i kup wiadro. Zmieści dwadzieścia ziemniaków zamiast pięciu."),
            new Mission(0,Goal.SellRaw,0,75,"Z wiadrem jeden kurs daje cztery razy więcej.",10),
            new Mission(0,Goal.Buy,Farm.Rake,1,"Szybsze ręce to krótsze zbieranie."),
            new Mission(0,Goal.Plant,0,4,"Gdzie nic nie rośnie, trzymaj LPM na ziemi. Jeden ruch i nowe ziemniaki już rosną.",10),
            new Mission(0,Goal.Buy,Farm.Pail,2,"Taczka mieści sto ziemniaków."),

            new Mission(1,Goal.Buy,Farm.Sprinkler,1,"Ze zraszaczami ziemniaki rosną szybciej."),
            new Mission(1,Goal.Buy,Farm.Worker,1,"Twoja pierwsza rolniczka. Sama zbiera i sadzi."),
            new Mission(1,Goal.Buy,Farm.Boots,1,"Mniej czasu na bieganie między polem a skupem."),
            new Mission(1,Goal.Raise,Farm.Compost,1,"Więcej ziemniaków z każdego miejsca na każdym polu."),
            new Mission(1,Goal.Workshop,0,1,"W środku czeka taśma i pierwsza maszyna: myjka. Za umyte ziemniaki skup płaci więcej."),
            new Mission(1,Goal.Field,0,1,"Stań przy tabliczce pola i naciśnij E. Każdy poziom pola to o połowę więcej ziemniaków."),
            new Mission(1,Goal.Land,0,2,"Drugie wielkie pole, od razu pełne ziemniaków."),

            new Mission(2,Goal.Goods,0,6,"Wrzuć ziemniaki do leja, a potem trzymaj LPM na myjce, żeby kręcić korbą. Umyte sprzedaj w skupie.",10),
            new Mission(2,Goal.Buy,0,1,"Stań przy myjce i naciśnij E. Silnik kręci sam, na początku powoli. Korbą możesz mu pomóc."),
            new Mission(2,Goal.Station,0,2,"Dostawisz ją do taśmy za myjką. Obrane ziemniaki są jeszcze droższe."),
            new Mission(2,Goal.Buy,1,1,"Myjka i obieraczka pracują same. Ty możesz wrócić na pole."),
            new Mission(2,Goal.Buy,Farm.Triple,1,"Każdy obrót korby przepuści dwa rzędy zamiast jednego."),
            new Mission(2,Goal.Goods,0,30,"Stań przy SKUPIE i naciśnij E. Kupiec weźmie całą skrzynię towarów naraz.",10),
            new Mission(2,Goal.Station,0,3,"Plasterki biorą restauracje. Płacą więcej niż za całe ziemniaki."),
            new Mission(2,Goal.Buy,Farm.Olek,1,"Jeden rolnik na jedno pole. We dwoje z Mają nakarmią taśmę, gdy Ty kręcisz korbą."),
            new Mission(2,Goal.Buy,2,1,"Każda nowa maszyna może od razu dostać tani silnik."),
            new Mission(2,Goal.Buy,Farm.Depot,1,"Stań przy skrzyni na końcu taśmy i naciśnij E. Zmieści się dwa razy więcej."),
            new Mission(2,Goal.Raise,Farm.Tuning,1,"Więcej ziemniaków w każdym rzędzie. Działa na całej taśmie."),
            new Mission(2,Goal.Station,0,4,"Z plasterków powstają chrupiące chipsy. Od teraz zużywasz olej."),
            new Mission(2,Goal.Buy,3,1,"Chipsy same wypływają z oleju."),
            new Mission(2,Goal.Raise,Farm.Brand,1,"Marka podnosi cenę wszystkiego, co schodzi z taśmy."),
            new Mission(2,Goal.Station,0,5,"Sól, a później papryka, ser i trufla."),
            new Mission(2,Goal.Buy,4,1,"Zostaje już tylko pakowanie."),
            new Mission(2,Goal.Station,0,6,"Ostatnia maszyna. Paczki możesz wysyłać na zamówienia i do miasta."),
            new Mission(2,Goal.Buy,5,1,"Cała taśma jedzie sama i nabiera rozpędu: do 30% szybciej."),
            new Mission(2,Goal.SellPacks,0,5,"Twoje pierwsze własne chipsy w paczkach.",25),
            new Mission(2,Goal.Order,0,1,"Każda sprzedana paczka liczy się do zamówienia. Za całe dostajesz nagrodę.",20),

            new Mission(3,Goal.Buy,Farm.Bell,1,"Zadzwoń klawiszem E, a całe pole przyspieszy dwa razy. Potem dzwon odpoczywa minutę."),
            new Mission(3,Goal.Buy,3,2,"Frytkownica jest najwolniejsza, więc cała taśma na nią czeka. Stań przy niej i naciśnij E."),
            new Mission(3,Goal.Raise,Farm.Tuning,3,"Linia ma nadążać za polem. Pod Q, w miejscu Taśma, zobaczysz, co hamuje resztę."),
            new Mission(3,Goal.Buy,Farm.Pail,3,"Większa taczka. Sto pięćdziesiąt ziemniaków na jeden kurs."),
            new Mission(3,Goal.Buy,Farm.Depot,3,"Więcej miejsca w skrzyni. Taśma nie staje, gdy nie zdążysz sprzedać."),
            new Mission(3,Goal.Raise,Farm.Tuning,5,"Każdy poziom linii to więcej ziemniaków w rzędzie."),
            new Mission(3,Goal.Buy,Farm.Lane,1,"Koniec noszenia. Wrzuć plon do kosza przy polu, a taśma zawiezie go do skrzyni."),
            new Mission(3,Goal.Buy,Farm.Bartek,1,"Dosypuje do leja i sprzedaje nadwyżkę ziemniaków. W wolnej chwili pomaga na polu."),
            new Mission(3,Goal.Buy,Farm.Pail,Farm.VacuumGear,"Odkurzacz do ziemniaków. Wciąga całe rzędy, a w zbiorniku mieści czterysta sztuk."),
            new Mission(3,Goal.Buy,Farm.Driver,1,"Sam zabiera towar ze skrzyni. W mieście dostaje o 20% więcej niż w skupie."),
            new Mission(3,Goal.Buy,Farm.Tools,1,"Lepsze narzędzia przyspieszają wszystkich rolników naraz."),
            new Mission(3,Goal.Buy,Farm.Drone,1,"Zbiera wszystko, co leży na ziemi, i znajduje ziemniaki przeoczone przez rolników. To dodatkowy plon."),
            new Mission(3,Goal.Buy,Farm.Franek,1,"Trzeci rolnik. Każdy bierze inne pole i idzie pas za pasem."),
            new Mission(3,Goal.Buy,Farm.Intake,1,"Ziemniaki same wjadą do leja. Bartek dosypie resztę."),
            new Mission(3,Goal.Buy,Farm.Slices,1,"Krajalnica zrobi więcej plasterków z tych samych ziemniaków."),

            new Mission(4,Goal.Buy,Farm.Golden,1,"Co jakiś czas kawałek pola w złotej ramie da dwa razy więcej ziemniaków."),
            new Mission(4,Goal.Buy,Farm.Courier,1,"Zabiera to, czego nie zdąży zawieźć kierowca. Po zwykłej cenie, ale całą skrzynię naraz."),
            new Mission(4,Goal.Contract,0,1,"Wrzuć paczki w tablicę MIASTO. Miasto płaci więcej niż skup.",60),
            new Mission(4,Goal.Set,0,1,"Wszystkie sześć maszyn na poziomie 4 to komplet. Cała hala przyspiesza na stałe o 15%.",3000),
            new Mission(4,Goal.Raise,Farm.Tuning,9,"Linia znów zostaje w tyle. Przyspiesz ją, a cały plon zamieni się w chipsy."),
            new Mission(4,Goal.Recipe,1,1,"Nowy smak podnosi cenę każdej paczki."),
            new Mission(4,Goal.Buy,Farm.Zosia,1,"Kolejna para rąk na pole. W zakładce Ludzie każdemu wybierzesz zajęcie."),
            new Mission(4,Goal.Buy,Farm.Silo,3,"Nadmiar plonu poczeka na linię zamiast blokować pole."),
            new Mission(4,Goal.Buy,Farm.Driver,3,"Większe i szybsze auto. Kierowca zabiera więcej i prędzej wraca."),
            new Mission(4,Goal.Buy,Farm.Tools,Farm.SmallTractor,"Od trzeciego poziomu rolnicy jeżdżą małymi traktorami i biorą pół pasa naraz."),

            new Mission(5,Goal.Buy,Farm.Belts,1,"Hala urośnie do tyłu, a w niej stanie druga taśma, od razu z silnikami. Dwa razy więcej chipsów."),
            new Mission(5,Goal.Buy,Farm.Guard,1,"Złapie uciekiniera, olbrzyma albo kreta, gdy Ty nie zdążysz, i przyniesie część nagrody."),
            new Mission(5,Goal.Buy,Farm.Kasia,1,"Pilnuje maszyn, więc cała hala pracuje szybciej."),
            new Mission(5,Goal.Buy,Farm.Hives,1,"Pszczoły lecą na pole, które rośnie najdłużej, i całe od razu dojrzewa."),
            new Mission(5,Goal.Buy,Farm.Drone,3,"Drugi dron już lata, a każdy unosi więcej."),
            new Mission(5,Goal.Contract,0,5,"Każda kolejna umowa jest większa i więcej warta.",300),
            new Mission(5,Goal.Raise,Farm.Tuning,12,"Nowe pola dają więcej, niż linia zdąży przerobić."),
            new Mission(5,Goal.Buy,Farm.Cargo,1,"Wozi paczki ze skrzyni do klientów w mieście."),
            new Mission(5,Goal.Buy,Farm.Slices,3,"Trzynaście paczek z dziesięciu ziemniaków."),
            new Mission(5,Goal.Buy,Farm.Hania,1,"Sprzedaje towar ze skrzyni stałym klientom. Płacą o 10% więcej niż skup."),
            new Mission(5,Goal.Order,0,30,"Kolejne zamówienia są coraz większe i lepiej płatne.",3000),

            new Mission(6,Goal.Buy,Farm.Belts,2,"Trzy taśmy naraz. Lej sam dzieli ziemniaki."),
            new Mission(6,Goal.Raise,Farm.Orders,Farm.TrustLevel,"Od piątego poziomu lepiej płaci też miasto za umowy."),
            new Mission(6,Goal.Buy,Farm.Staszek,1,"Piąty rolnik. Cała załoga razem obsłuży nawet największe pole."),
            new Mission(6,Goal.Buy,Farm.Pail,Farm.TractorGear,"Własny traktor. Wsiądź klawiszem E: zbiera i sadzi pas szeroki na dziewięć metrów."),
            new Mission(6,Goal.Recipe,2,1,"Ser i cebula. Paczki znowu drożeją."),
            new Mission(6,Goal.Buy,Farm.Sprinkler,Farm.RoofLevel,"Na ósmym poziomie pola dostają szklarnie, a ziemniaki rosną dużo szybciej."),
            new Mission(6,Goal.Contract,0,25,"Całe miasto je Twoje chipsy.",15000),
            new Mission(6,Goal.Set,0,2,"Drugi komplet: wszystkie maszyny na poziomie 7. Znowu 15% szybciej.",60000),
            new Mission(6,Goal.Raise,Farm.Tuning,14,"Szybsza linia nadąży za nowymi polami."),
            new Mission(6,Goal.Raise,Farm.Brand,Farm.QualityLevel,"Od dwunastego poziomu dochodzi dopłata do paczek najlepszej jakości."),

            new Mission(7,Goal.Buy,Farm.Belts,3,"Hala znów rośnie, a wszystko dalej wpada do jednej skrzyni."),
            new Mission(7,Goal.Buy,Farm.Golden,4,"Co piąte miejsce na polu da dwa razy więcej."),
            new Mission(7,Goal.Buy,Farm.Courier,Farm.PalletLevel,"Od piątego poziomu dostajesz premię za każde 20 paczek w wysyłce."),
            new Mission(7,Goal.Order,0,300,"Trzysta zamówień. Twoje chipsy zna już cała okolica.",50000),
            new Mission(7,Goal.Buy,Farm.Tools,Farm.LargeTractor,"Od szóstego poziomu rolnicy mają duże traktory. Jeden przejazd to cały pas pola."),
            new Mission(7,Goal.Buy,Farm.Hives,5,"Pszczoły wylatują częściej, więc pola dojrzewają szybciej."),
            new Mission(7,Goal.Recipe,3,1,"Ostre chilli. Każdy smak podnosi cenę wszystkich paczek."),
            new Mission(7,Goal.Buy,Farm.Drone,6,"Cztery drony naraz sprzątną pole w kilka chwil."),

            new Mission(8,Goal.Raise,Farm.Tuning,17,"Złota ziemia za płotem daje dwa razy więcej. Linia musi to udźwignąć."),
            new Mission(8,Goal.Buy,Farm.Belts,4,"Piąta taśma. Hala jest pełna, jak w prawdziwej fabryce."),
            new Mission(8,Goal.Buy,Farm.Slices,5,"Piętnaście paczek z dziesięciu ziemniaków."),
            new Mission(8,Goal.Buy,Farm.Driver,7,"Prawdziwa ciężarówka na prawdziwe zakupy."),
            new Mission(8,Goal.Contract,0,60,"Miasto nie wyobraża sobie dnia bez Twoich chipsów.",200000),
            new Mission(8,Goal.Recipe,4,1,"Trufla podnosi cenę paczki najbardziej ze wszystkich smaków."),
            new Mission(8,Goal.Set,0,3,"Trzeci komplet: wszystkie maszyny na najwyższym poziomie.",1000000),
            new Mission(8,Goal.Raise,Farm.Brand,15,"Marka, którą zna cały kraj."),
            new Mission(8,Goal.Land,0,Farm.Rows,"Wszystkie pola na mapie. Tego nie miał nawet dziadek."),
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
        public int mission, dug, rawSold, sown;

        public int Chapter => mission<Campaign.Count?Campaign.At(mission).chapter:Campaign.Chapters.Length-1;
        public int Reached(Mission m)
        {
            switch(m.goal)
            {
                case Goal.Dig: return dug;
                case Goal.SellRaw: return rawSold;
                case Goal.Plant: return sown;
                case Goal.Field: return TopField;
                case Goal.Land: return Fields;
                case Goal.Buy: return Rank(m.id);
                case Goal.Raise: return levels[m.id];
                case Goal.Workshop: return workshop?1:0;
                case Goal.Station: return steps;
                case Goal.Set: return Sets;
                case Goal.Goods: return (int)Math.Min(MaxCash,(long)goodsSold+sold);
                case Goal.SellPacks: return sold;
                case Goal.Order: return order;
                case Goal.Recipe: return recipes[m.id]?1:0;
                case Goal.Contract: return contractsDone;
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
        bool MissionsValid() => mission>=0 && mission<=Campaign.Count && dug>=0 && rawSold>=0 && sown>=0;
    }

    public sealed partial class Business
    {
        // What the missing part of a step costs right now. Zero when there is nothing to pay.
        public int PriceOf(Mission m)
        {
            switch(m.goal)
            {
                case Goal.Land: return LandCost;
                case Goal.Field: return CheapestField<0?0:FieldPrice(CheapestField);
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
                case Goal.Field: price=FieldPrice(0,m.amount-1); break;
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
            if(f.land<Farm.MaxBeds) Offer(Goal.Land,0,f.Fields+1,LandCost,"Więcej ziemniaków dla linii.");
            if(CheapestField>=0) Offer(Goal.Field,0,f.TopField+1,FieldPrice(CheapestField),"Więcej ziemniaków dla linii.");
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
