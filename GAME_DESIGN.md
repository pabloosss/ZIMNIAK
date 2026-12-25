# Potato Empire • projekt gry

## Obietnica dla gracza

Gracz poznaje każdą pracę, zanim przekaże ją maszynie. Zaczyna od sprzedaży surowych ziemniaków. Potem otwiera chipsownię, osobiście pilnuje oleju i przenosi zawartość wiadra. W miarę rozwoju firmy obserwuje to samo przetwarzanie z boku, odbiera paczki i wybiera kolejne wąskie gardło do usunięcia. Pierwszym celem jest udana sprzedaż w ciągu kilku minut. W wersji 0.1.6 gracz może zautomatyzować cały cykl od sadzenia po wysyłkę i zostawić wybrane pola do pracy ręcznej. Wybiera, które czynności nadal chce wykonywać sam i kiedy bardziej opłaca się poczekać na większą dostawę.

## Świat i pierwsza partia

Na początku masz jedną działkę z trzema grządkami, garaż zamknięty drewnianą bramą, stragan kupca i sklep z komputerem. Możesz kupić trzy kolejne działki i obsadzić łącznie 12 grządek. Wykopanie uwalnia pojedyncze ziemniaki. Każda bulwa ma identyfikator, jakość, położenie, obrót i prędkość. Gracz chwyta ją do prawej ręki, upuszcza, rzuca lub przekłada do wiadra trzymanego lewą ręką. Przytrzymanie E pozwala zebrać kilka sztuk kolejnymi ruchami celownika. Podświetlenie wskazuje wybraną sztukę. Wspomaganie celowania uwzględnia przeszkody.

Wiadro mieści do 20 sztuk na jednakowym etapie obróbki. Może zawierać ziemniaki z różnych grządek. Jakość partii to średnia ocen bulw zaokrąglona w dół. Z odstawionego wiadra można wybrać konkretną bulwę. Przy rzucie gra wykrywa przecięcie otworu wiadra od góry między krokami fizyki. Pełne wiadro odbija kolejną sztukę. Ziemniak wyrzucony za ogrodzenie wraca na ścieżkę.

### Dwa etapy gospodarstwa

1. **Same ziemniaki.** Gracz uprawia i sprzedaje surowe ziemniaki po 2 zł, a o jakości od 95 po 3 zł. Garaż jest zamknięty. Sprzęt do pola, zbiorów, magazynu i sprzedaży surowych można kupować od razu. Automaty linii, urządzenia do paczek, cztery poziomy rozwoju (Marka, Strojenie maszyn, Oszczędny prąd, Lepsze kontrakty) i smaki czekają na chipsownię.
2. **Chipsy.** Otwarcie chipsowni kosztuje jednorazowo 150 zł, przy bramie albo w zakładce **Produkcja**. Brama się podnosi i pojawiają się zamówienia. Paczka jest warta około trzech ziemniaków, ale każda wymaga folii, oleju, soli i pracy na sześciu stanowiskach albo prądu dla automatów.

W symulacji gracz wydający pieniądze tylko na chipsownię otwiera ją po około 4 minutach. Zakupy na pole wydłużają ten etap. Nowa farma po zdobyciu złotych ziemniaków też zaczyna od pierwszego etapu.

## Pole i narzędzia

### Działki i plan zasiewów

Każde pole ma trzy grządki, wspólny plan zasiewów i własny tryb pracy. Druga działka kosztuje 105 zł w zakładce **Pole**. W zakładce **Pola i logistyka** kolejne działki kosztują 320 i 720 zł. Każda wymaga poprzedniej. Trzecie pole przyspiesza wspólną sadzarkę, kopaczkę i drona o 20%, a czwarte zwiększa tę premię do 40%. Dozownik nawozu zachowuje dotychczasowe tempo.

- **SPRZĘT → Sterowanie → Plan zasiewów** pokazuje odmianę, spodziewany plon i czas wzrostu na każdym polu. Wybór nowej odmiany dotyczy kolejnych nasadzeń. Ziemniaki już rosnące zachowują odmianę i postęp.
- **R** nad pustą lub przekopaną grządką zmienia odmianę dla całej działki. **F** przełącza tryb **Ręczne** lub **Automatyka**. Oba skróty działają poza wykonywanym gestem, gdy prawa dłoń jest wolna.
- W trybie ręcznym pole omijają Maja, sadzarka, zraszacze, dozownik nawozu, kopaczka i dron. Wzrost po podlaniu trwa dalej. Tunel i lampy nadal wpływają na tempo wzrostu.
- Tablica przy polu pokazuje następny zasiew i przewidywany plon. Trzy lampki odpowiadają grządkom od zachodu do wschodu. Niebieska oznacza potrzebę podlania, zielona wzrost, a złota gotowość do zbioru.

### Odmiany

Podane czasy liczą się od podlania. Wartości w tabeli dotyczą uprawy bez ulepszeń.

| Odmiana | Czas | Bez nawozu | Z nawozem za 1 zł | Kiedy ją wybrać |
| --- | ---: | --- | --- | --- |
| Złota | 22 s | 4 szt. o jakości 90 | 5 szt. o jakości 100 | Pięć porcji mieści się w jednej opłacie za materiały. |
| Wczesna | 15 s | 3 szt. o jakości 84 | 4 szt. o jakości 94 | Szybki zbiór, gdy brakuje gotówki lub surowca. |
| Olbrzym | 34 s | 6 szt. o jakości 87 | 7 szt. o jakości 97 | Więcej sztuk na pojedynczy zbiór Mai za stałą stawkę. |

Pola 1 i 2 zaczynają od Złotej, pole 3 od Wczesnej, a pole 4 od Olbrzyma. **Selekcja bulw** daje 5 punktów jakości bez nawozu albo dodatkową bulwę na nawożonej grządce. W ten sposób Olbrzym może dać osiem ziemniaków. **Tunel szklarniowy** skraca czas wzrostu każdej odmiany do 18/22 wartości bazowej. Między 19 a 7 **lampy nocne** zwiększają tempo o 25%. Przy obu ulepszeniach Złota rośnie przez 14,4 s, jeśli cały wzrost przypada na noc.

### Praca ręczna

Łopatka reaguje na pojedyncze uderzenie. Sadzenie kończy się po puszczeniu przycisku nad bruzdą. Przy podlewaniu kolejne pasy grządki ciemnieją, a trzy wskaźniki pokazują ilość wody. Prowadzenie strumienia na boki przyspiesza pracę. Można też trzymać konewkę w miejscu. W trakcie jednej sesji grządka pamięta częściowe podlanie po odsunięciu celownika. Nawóz rozsypuje się jednym ruchem. Podczas zbiorów gracz wybiera siłę wyrzutu przez czas nacisku i ruch w górę. Lekki ruch trzyma ziemniaki blisko grządki.

## Obróbka ręczna

Zbliżenie na blat pozwala operować myszą bez jednoczesnego obracania kamery. Szczotka ściera plamy ziemi. Obieraczka zdejmuje skórkę pionowymi ruchami. Nóż reaguje na kliknięcia i pracuje rytmicznie przy dłuższym wciśnięciu. Solniczka wymaga naprzemiennych ruchów na boki. Zgrzewarka zamyka paczkę po zwolnieniu nacisku, gdy lampka świeci na zielono. Każde naciśnięcie E zastępuje jeden ruch. Przytrzymanie uruchamia serię. Towar pojawia się na blacie rzędami po pięć. Potrójne uchwyty obsługują do trzech sztuk jednocześnie, więc pięć stanowisk z blatem wymaga przy pełnym wiadrze 35 ruchów zamiast 100. PPM lub Esc przerywa pracę bez utraty ukończonych sztuk. W trakcie częściowej obróbki wyjęcie pojedynczej sztuki jest zablokowane do zakończenia etapu.

Gdy licznik garnka dojdzie do 2 sekund, można wyjąć chipsy. Potrząsanie koszykiem przyspiesza grzanie do początku zielonego pola. Bez termostatu gracz ma cztery sekundy na idealne wyjęcie. Po odejściu od garnka wskaźnik pozostaje na ekranie w widoku FPP. Przed piątą sekundą tracą 25 punktów, od 5 do 9 sekund zachowują pełną jakość, później tracą 55 punktów. Przypalone nadal można sprzedać. Frytkownica pilnuje tego samodzielnie.

## Magazyn

Przy polu stoi magazyn na 100 nieobranych ziemniaków. Surowe i umyte mają osobne przegródki i wspólny limit. Przy wsypywaniu gra przenosi tylko tyle sztuk, ile zmieści się w pojemniku. Ze środka można nabrać do 20 sztuk lub wyjąć jedną do dłoni. Magazyn zapamiętuje każdą sztukę i jej ocenę. Widoczna jest górna warstwa, do 42 bulw na komorę. Cały zapas trafia do zapisu.

W garażu jest **jeden regał po prawej**, z trzema skrzyniami **S1, S2 i S3**. Każda mieści do 20 sztuk. Etykiety nad skrzyniami pokazują produkt i liczbę sztuk. Pięć pasków na froncie wskazuje zapełnienie.

| Sterowanie przy skrzyni | Działanie |
| --- | --- |
| E lub LPM | Odłożenie partii lub odbiór do pustego wiadra. Z bulwą w dłoni E odkłada ją, a LPM wykonuje rzut. |
| Q | Odłożenie jednej całej bulwy albo wyjęcie jej do wolnej dłoni. |
| R | Dobranie zawartości wskazanej skrzyni do zgodnej partii w wiadrze, jeśli zmieści się w całości. |
| F | Po zakupie pakowarki włączenie lub wstrzymanie odbioru paczek na cały regał. |

Przy odkładaniu gra sprawdza wskazaną skrzynię, potem dwie pozostałe. Podświetlenie pokazuje docelowe miejsce. Gdy brakuje miejsca, gracz zachowuje ładunek. Przy rzucie liczy się otwór konkretnej skrzyni. Jeśli skrzynia jest pełna lub zawiera niezgodny produkt, ziemniak odbije się od obrzeża.

Całe bulwy na tym samym etapie można łączyć. Jakość partii wynika z ocen poszczególnych sztuk. Rozpoczętą partię można w całości odłożyć do pustej skrzyni, a potem dokończyć obróbkę ręcznie lub w maszynie. **Podajnik zwrotny** może zrobić to sam. **Scalacz paczek** dopełnia przy odbiorze z pakowarki skrzynie z paczkami tej samej jakości. Jeśli w skrzyni jest już 18 paczek, z partii pięciu przyjmie dwie. Trzy poczekają w pakowarce na kolejny przeładunek.

W skupie **E** sprzedaje surowe ziemniaki lub gotowe paczki z wiadra. **F** wysyła wszystkie gotowe paczki z trzech skrzyń. Każda partia ma własną cenę zależną od jakości. Ręczna wysyłka, kurier, automat z chipsami i sprzedaż z wiadra zaliczają paczki do jednej serii zamówień.

## Finanse

Poniższe kwoty są stawkami bazowymi. Ulepszenia mogą obniżyć koszty materiałów lub podwyższyć cenę sprzedaży.

| Pozycja | Kwota |
| --- | ---: |
| Kapitał początkowy | 18 zł |
| Sadzeniaki / nawóz | 2 zł / 1 zł |
| Otwarcie chipsowni | 150 zł |
| Olej / sól za każde rozpoczęte 5 sztuk | 2 zł / 1 zł |
| Folia za każdą paczkę | 1 zł |
| Prąd za każde 10 sztuk obrobionych przez automaty | 1 zł |
| Surowy ziemniak / o jakości od 95 | 2 zł / 3 zł |
| Bazowa cena paczki | 7 zł |
| Pierwsze zamówienie na 12 paczek | 18 zł |
| Zlecenie przy saldzie poniżej 2 zł | 10 zł |

Doba trwa osiem minut i zaczyna się o 7 rano. Cena bazowa zmienia się w czterodniowym cyklu o 0, +1, −1 i +2 zł. Jakość od 95 dodaje 2 zł, od 80 dodaje 1 zł, od 60 nie zmienia ceny, niższa odejmuje 3 zł. Komputer pokazuje przepływy gotówki, w tym zakupy inwestycyjne, produkcję i sprzedaż. Koszty przetwarzania naliczane są przy zmianie produktu. Ujemne saldo można odbudować, sprzedając plony albo pomagając przy dostawie w skupie.

Prąd kosztuje tylko wtedy, gdy maszyna wykona obróbkę. Licznik jest wspólny dla całej linii. Nierozliczone sztuki przechodzą na następną dobę i pozostają w zapisie. Gdy automat kończy pracę po graczu, płacisz tylko za sztuki obrobione maszynowo. Pięć sztuk z myjki tylko przesuwa licznik. Po obróbce tych samych pięciu sztuk w obieraczce płacisz 1 zł. Na pełnej linii sześciu automatów koszt wynosi 60 gr na paczkę. Praca ręczna i bezczynne maszyny nie zużywają prądu.

Pierwszego dnia pięć nawożonych ziemniaków odmiany Złota daje po udanej obróbce pięć paczek wartych 45 zł. Sadzenie i nawóz kosztują 3 zł, a materiały 8 zł. Przy ręcznej pracy zysk wynosi 34 zł. Po przejściu przez sześć automatów zostaje 31 zł. Te same ziemniaki sprzedane na surowo dają 15 zł, czyli 12 zł zysku. Oba przykłady zakładają własny zbiór, bez jednorazowych zakupów i nagród za zamówienia.

## Rozwój długoterminowy

Po zakupie wszystkich urządzeń gracz nadal ma na co wydawać pieniądze. Wartości poziomów i smaków są w `Progress.asset`.

### Zamówienia

Zamówienie numer n (od zera) wymaga 12 + 6n paczek i daje 18 + 12n + n² zł. Od dziewiętnastego wielkość i nagroda stoją na 120 paczkach i 558 zł, żeby nagrody nie wyprzedziły cen. Liczy się każda sprzedaż paczek. Duża wysyłka może zamknąć kilka zamówień naraz, a nadwyżka przechodzi na kolejne.

### Ulepszenia z poziomami

Koszt poziomu to cena bazowa pomnożona przez wzrost do potęgi kupionych poziomów.

| Ulepszenie | Cena bazowa | Wzrost | Poziomy | Efekt jednego poziomu |
| --- | ---: | ---: | ---: | --- |
| Marka | 60 zł | ×1,38 | 40 | +8% do ceny paczek |
| Strojenie maszyn | 90 zł | ×1,45 | 20 | +10% do tempa automatów i taśm |
| Żyzna gleba | 50 zł | ×1,40 | 20 | +8% do tempa wzrostu |
| Oszczędny prąd | 70 zł | ×1,60 | 10 | +5 sztuk za 1 zł |
| Lepsze kontrakty | 75 zł | ×1,50 | 15 | +15% do nagród za zamówienia |
| Nocna zmiana | 120 zł | ×1,70 | 8 | +5% tempa i +1 h zarobku przy wyłączonej grze |

### Smaki

| Smak | Przepis | Dopłata do ceny paczki | Przyprawy za rozpoczętą piątkę |
| --- | ---: | ---: | ---: |
| Solone | 0 zł | 0 zł | 0 zł |
| Papryka | 250 zł | 3 zł | 1 zł |
| Ser i cebula | 1200 zł | 6 zł | 2 zł |
| Ostre chilli | 5000 zł | 11 zł | 4 zł |
| Trufla | 20 000 zł | 20 zł | 8 zł |

Smak nadaje solenie, ręczne lub maszynowe. Moda zmienia się co dobę i obejmuje po kolei płatne smaki. Modny smak kosztuje o połowę więcej. Ceny liczą się dokładnie, a zaokrągla się wartość całej partii.

### Zarobek przy wyłączonej grze

Gra mierzy tempo zarobku ze sprzedaży bez udziału gracza, po odjęciu kosztów i z pominięciem inwestycji. Po co najmniej minucie przerwy wypłaca 10% tego tempa, najwyżej za 2 godziny. Potrzebny jest działający kurier, automat z chipsami albo skup nadwyżek. Wypłata następuje raz, przy uruchomieniu gry. F9 jej nie powtarza.

### Złote ziemniaki

Liczba złotych ziemniaków do zdobycia to pierwiastek z przychodu farmy podzielonego przez 6000, zaokrąglony w dół. Każdy daje na stałe +10% do cen i nagród oraz 60 zł na start nowej farmy. Nowa farma zeruje urządzenia, poziomy, przepisy, zapasy, chipsownię i serię zamówień.

## Automatyzacja

W sklepie **SPRZĘT** jest dziewięć kategorii po sześć zakupów oraz zakładki **Rozwój**, **Smaki** i **Sterowanie**. Zakupy są kartami z rysunkiem, a przycisk **Pokaż** na karcie z kłódką prowadzi do zakładki z wymaganym zakupem. Stanowisko trzeba opróżnić przed wymianą na automat. W zakładce **Sterowanie** można ustawić pola, trasę Mai, sadzarkę, dozownik nawozu, podajnik z magazynu, odbiór z pakowarki i kuriera. Przycisk **Połącz linię** włącza dostępny podajnik z magazynu przy polu i odbiór z pakowarki na regał. Zachowuje ustawienia Mai i kuriera.

### Od grządki do garażu

Sadzarka i dozownik nawozu zostawiają 6 zł na zbiór. Urządzenia omijają grządkę obsługiwaną przez gracza i sprawdzają miejsce na przewidywany plon. Dozownik najpierw nawozi podlane grządki, na których plon jest najbliżej dojrzałości. Sadzarka i kopaczka rozpoczynają kolejne poszukiwanie od następnej grządki, żeby regularnie obsługiwać także dalsze pola. Kopaczka i sadzarka omijają cel Mai. Kopaczka uwzględnia wolne miejsce w magazynie oraz limit 20 luźnych surowych ziemniaków na polach automatycznych i w pasie do metra wokół ich grządek. Jeśli gracz podniesie bulwę, po którą leciał dron, dron szuka kolejnej.

Maja najpierw zbiera dojrzałe plony. Potem zajmuje się podlewaniem i siewem. Dostarcza zbiory do magazynu przy polu lub do wolnej myjki. Po zakupie myjki gracz wybiera priorytet w **Sterowaniu**. Gdy pierwszy cel nie przyjmie całej partii, Maja sprawdza drugi. Przy obu zajętych czeka z ładunkiem. Każda dostawa zwiększa tempo pracy i ruchu o 4,5 punktu procentowego, maksymalnie o 60%. Co trzy dostawy Maja odpoczywa przez 12 sekund.

### Linia i wysyłka

Każdy automat obsługuje jedną partię do 20 sztuk. Taśma między sąsiednimi maszynami przewozi ją w 1,15 s. Gdy odbiornik jest zajęty, towar czeka na poprzednim stanowisku. Jeśli część partii została obrobiona ręcznie, automat zaczyna od pozostałych sztuk. **Tab** pokazuje obciążenie stanowisk, zablokowane odbiory i wartość paczek na regale.

Po pierwszych pięciu sztukach każda kolejna rozpoczęta piątka wydłuża pracę automatu o 20% czasu bazowego. Pełne wiadro opłaca się podać razem, gdy jest już zebrane. Małą partię warto uruchomić od razu, gdy pozostałe maszyny czekają.

| Sztuki w partii | Czas względem bazowego | Myjka bez ulepszeń |
| --- | ---: | ---: |
| 1–5 | 100% | 3 s |
| 6–10 | 120% | 3,60 s |
| 11–15 | 140% | 4,20 s |
| 16–20 | 160% | 4,80 s |

Premie do szybkości automatów sumują się względem wartości bazowej. Przykładowo myjka z napędem i dyszami przy pięciu sztukach ma 100% + 25% + 50% tempa bazowego. Przetwarza partię w około 1,71 s. Przy sześciu sztukach premia z dysz spada do 20%, a czas bez premii rośnie do 3,60 s. Mycie trwa wtedy około 2,48 s.

Kurier rozpoczyna odliczanie po pojawieniu się pierwszych paczek na regale. Ręczna wysyłka zeruje odliczanie. Przy 41 paczkach i włączonych paletach można uzyskać 40 zł premii hurtowej za dwie pełne palety. Jeżeli automat z chipsami zdąży sprzedać jedną paczkę z dopłatą 2 zł, pozostałe 40 zostawi aktywnemu kurierowi. Po wstrzymaniu kuriera może sprzedawać dalej. Sprzedaż surowych ziemniaków nie wlicza się do zamówień.

## Ulepszenia w wersji 0.1.6

Ceny zakupu są jednorazowe. Czasy automatów produkcyjnych dotyczą partii do pięciu sztuk przed doliczeniem premii. W zakładkach od **Upraw** po **Ekwipunek** można osobno wstrzymywać i wznawiać urządzenia oraz premie. Kupione pola pozostają własnością gracza. Ich automatykę przełącza się w planie zasiewów.

| Kategoria | Zakup | Cena | Działanie i wymagania |
| --- | --- | ---: | --- |
| Pole | Zbierak do wiadra | 24 zł | Poszerza zasięg zbierania z wciśniętym E i skraca przerwę między sztukami. |
| Pole | Zraszacze | 32 zł | Podlewają obsadzone grządki na polach z włączoną automatyką. |
| Pole | Druga działka | 105 zł | Odblokowuje grządki 4–6 z własnym planem zasiewów. |
| Pole | Sadzarka | 125 zł | Co 2,5 s przekopuje grządkę albo sadzi za 2 zł. |
| Pole | Dozownik nawozu | 78 zł | Co 1 s za 1 zł nawozi podlaną grządkę. Dodaje 1 bulwę i 10 punktów jakości. |
| Pole | Maja • rolniczka | 120 zł | Uprawia i dostarcza plon. Pobiera 4 zł za zbiór z grządki. |
| Produkcja | Myjka bębnowa | 45 zł | Myje partię w 3 s. Przyjmuje plon z wiadra, od Mai lub z podajnika. |
| Produkcja | Obieraczka | 72 zł | Obiera partię w 3,8 s. |
| Produkcja | Krajalnica | 94 zł | Tnie partię na plasterki w 2,4 s. |
| Produkcja | Frytkownica | 165 zł | Smaży przez 6 s i zapobiega przypaleniu. |
| Produkcja | Dozownik soli | 100 zł | Doprawia partię w 2 s. |
| Produkcja | Pakowarka | 220 zł | Pakuje partię w 4 s. Odbiór paczek na regał włącza się osobno. |
| Rozbudowa | Potrójne uchwyty | 59 zł | Pozwalają ręcznie obrabiać do 3 porcji jednym ruchem przy blacie. |
| Rozbudowa | Magazyn II | 110 zł | Zwiększa wspólną pojemność obu komór do 200 sztuk. |
| Rozbudowa | Magazyn III | 285 zł | Powiększa magazyn do 400 sztuk. Wymaga Magazynu II. |
| Rozbudowa | Podajnik z magazynu | 145 zł | Co 1,6 s podaje do 20 sztuk do myjki lub obieraczki. Wymaga co najmniej jednej z tych maszyn. |
| Rozbudowa | Napęd linii | 310 zł | Zwiększa tempo maszyn i taśm o 25%. Przejazd trwa 0,92 s. Wymaga dowolnego automatu produkcyjnego. |
| Rozbudowa | Stały odbiór paczek | 290 zł | Kurier odbiera paczki z regału po 30 s. |
| Uprawy | Tunel szklarniowy | 165 zł | Skraca wzrost Złotej z 22 do 18 s, pozostałych odmian proporcjonalnie. |
| Uprawy | Własne sadzeniaki | 38 zł | Sadzenie kosztuje 1 zł również u Mai i w sadzarce. |
| Uprawy | Pług z siewnikiem | 175 zł | Sadzarka przekopuje i obsadza grządkę w jednym przejeździe. Wymaga sadzarki. |
| Uprawy | Kompostownik | 46 zł | Zwraca 1 zł za co drugą porcję z automatycznego dozownika nawozu. Wymaga dozownika. |
| Uprawy | Selekcja bulw | 225 zł | Daje 5 punktów jakości bez nawozu lub dodatkową bulwę na nawożonej grządce. |
| Uprawy | Lampy nocne | 155 zł | Od 19 do 7 zwiększają tempo wzrostu o 25%. Działają też w tunelu. |
| Zbiory | Kopaczka polowa | 245 zł | Co 2,5 s wykopuje dojrzały plon, jeśli zmieści się w całości. |
| Zbiory | Dron zbierający | 325 zł | Co 1,2 s zabiera jedną surową bulwę z grządki do magazynu. Czeka, aż bulwa przestanie się toczyć. |
| Zbiory | Radar drona | 42 zł | Zwiększa zasięg zbierania o 1 m wokół grządek. Wymaga drona. |
| Zbiory | Poczwórny chwytak | 295 zł | Pozwala zabrać do 4 bulw w promieniu 1,5 m od celu na jeden lot. Wymaga drona. |
| Zbiory | Taczka dla Mai | 85 zł | Przyspiesza pracę i ruch Mai o 40% bez zmiany stawki. Wymaga zatrudnienia Mai. |
| Zbiory | Termos z kawą | 55 zł | Skraca przerwy z 12 do 4 s. Wymaga zatrudnienia Mai. |
| Moduły | Dysze ciśnieniowe | 65 zł | Przyspieszają myjkę o 50% przy partii do 5 bulw, przy większej o 20%. Wymagają myjki. |
| Moduły | Szczotki polerujące | 110 zł | Przyspieszają obieraczkę o 20% i dodają po 5 punktów jakości bulwom obrobionym przez maszynę. Wymagają obieraczki. |
| Moduły | Podwójne ostrza | 85 zł | Przyspieszają krajalnicę o 20% przy partii do 9 sztuk i o 50% od 10 sztuk. Wymagają krajalnicy. |
| Moduły | Filtr oleju | 155 zł | Obniża koszt oleju z 2 do 1 zł za każde rozpoczęte 5 sztuk. Wymaga frytkownicy. |
| Moduły | Młynek do przypraw | 120 zł | Przyspiesza dozownik soli o 25% i dodaje 10 punktów jakości, do 100. Wymaga dozownika soli. |
| Moduły | Nawijarka folii | 95 zł | Folia na co trzecią paczkę jest darmowa. Zapas ścinków przechodzi między partiami. Wymaga pakowarki. |
| Pola i logistyka | Pole 3 • Południe | 320 zł | Grządki 7–9 i osobny plan. Sadzarka, kopaczka i dron pracują o 20% szybciej. Wymaga drugiej działki. |
| Pola i logistyka | Pole 4 • Za sadem | 720 zł | Grządki 10–12 i osobny plan. Łączna premia szybkości sadzarki, kopaczki i drona rośnie do 40%. Wymaga pola 3. |
| Pola i logistyka | Scalacz paczek | 165 zł | Dopełnia skrzynie do 20 paczek tej samej jakości. Wymaga pakowarki. Działa przy włączonym odbiorze. |
| Pola i logistyka | Podajnik zwrotny | 150 zł | Co 0,9 s kieruje partię z regału do pasującego automatu. Taśma ma pierwszeństwo. Wymaga dowolnego automatu produkcyjnego. |
| Pola i logistyka | Robot liniowy | 235 zł | W 3 s zastępuje jeden brakujący etap między maszynami za 3 zł od każdej rozpoczętej piątki plus materiały. Przyspiesza frytkownicę o 20%. Wymaga frytkownicy lub takiej luki w linii. |
| Pola i logistyka | Czujniki zatorów | 245 zł | Gdy gotowa partia czeka na taśmę, blokujący ją automat przyspiesza o 35%. Wymagają dwóch sąsiednich automatów. |
| Handel | Skup nadwyżek | 160 zł | Co 12 s sprzedaje do 10 surowych ziemniaków po 2–3 zł, zależnie od jakości. Po otwarciu chipsowni zostawia co najmniej 60 sztuk. |
| Handel | Kurier ekspres | 255 zł | Skraca czas odbioru z 30 do 10 s. Wymaga stałego odbioru paczek. |
| Handel | Złoty certyfikat | 280 zł | Dodaje 1 zł za każdą paczkę o jakości co najmniej 95. |
| Handel | Cena gwarantowana | 105 zł | Zapewnia minimum 8 zł przy jakości od 80. Nie obejmuje przypalonych chipsów. |
| Handel | Palety hurtowe | 325 zł | Dają 20 zł za każde pełne 20 paczek w jednej ręcznej lub kurierskiej wysyłce z regału. |
| Handel | Automat z chipsami | 170 zł | Co 5 s sprzedaje jedną paczkę z regału z dopłatą 2 zł. Zachowuje pełne palety dla aktywnego kuriera. |
| Ekwipunek | Buty terenowe | 28 zł | Przyspieszają chód i bieg o 30%, także z pełnym wiadrem. |
| Ekwipunek | Chwytak teleskopowy | 52 zł | Zwiększa zasięg chwytu widocznego ziemniaka z 3,35 do 5,5 m. |
| Ekwipunek | Krata zsypowa | 82 zł | Wejście na żółtą kratę przed garażem z wolną prawą dłonią przenosi nieobrane ziemniaki z wiadra do magazynu. Nadmiar zostaje w wiadrze. |
| Ekwipunek | Skaner załadunku | 60 zł | Po 0,7 s celowania ładuje pasującą partię do wolnego automatu. Wymaga dowolnego automatu produkcyjnego. |
| Ekwipunek | Termostat z koszem | 62 zł | Podnosi kosz w 5. sekundzie ręcznego smażenia. Przyspiesza frytkownicę o 20%. |
| Ekwipunek | Ramię odbiorcze | 78 zł | Po 0,6 s celowania odbiera produkt z końca linii do pustego wiadra. Ustępuje taśmie i odbiorowi z pakowarki. Wymaga dowolnego automatu produkcyjnego. |

## Architektura

- `Farm` przechowuje stan, pozycje, partie, rozliczenia i zegary. `Business` obsługuje wspólne reguły pracy ręcznej i automatycznej. Zmiany stanu zachodzą po zakończeniu czynności.
- `Products`, `Recipes`, `Machines` i `Progress` są katalogami ScriptableObject. Kolejność pozycji odpowiada etapom produkcji i identyfikatorom zakupów. Zmiana kolejności wymaga migracji.
- Interfejs korzysta z IMGUI. `Paint` rysuje w skali ekranu ramki, tekst i ikony z `Resources/Ui`, a `Controls` zawiera wspólne tablice, karty, przyciski i klawisze w podpowiedziach. Ikony i tła powstają z kodu w `Tools/ui`: po zmianie uruchom `node Tools/ui/build.js`. Kolejność ikon odpowiada numerom urządzeń.
- `Ranch` w scenie Farma buduje świat, wiąże zasoby i obsługuje kamerę, sterowanie oraz HUD. `Yard` odpowiada za modele, ścieżki i animacje. Statyczne siatki są łączone według materiału. `PotatoPhysics` przypisuje każdej bulwie obiekt z Rigidbody i SphereCollider aż do krojenia. Luźne sztuki mają aktywną fizykę. W czasie przenoszenia, przy blacie i na taśmach obiekty są kinematyczne. Po krojeniu `Cargo` wyświetla porcje i paczki. Oba rodzaje modeli wracają do swoich pul.
- `Stroke` rozpoznaje ruchy przy blacie. `Interaction` przełącza kamerę i sterowanie. `Bench` ustawia narzędzia, produkty i efekty. `Foley` odtwarza krótkie odgłosy z Resources/Foley.
- `SaveGame` zapisuje stan w JSON z plikiem tymczasowym i kopią poprzedniej wersji. Po odtworzeniu świata pracownik ponownie wyznacza cel, a gracz wraca do widoku FPP.
- Format 8 dodaje stan chipsowni. Zapisy z formatów 1–7 mają ją otwartą i zachowują cały postęp.
- Format 7 dodaje poziomy rozwoju, przepisy, smak każdej partii, serię zamówień, złote ziemniaki, przychód farmy, tempo zarobku i godzinę zapisu. Przy migracji z formatu 6 sprzedane paczki zaliczają się do pierwszego zamówienia, a przychód farmy jest szacowany na 6 zł za paczkę.
- Format 7 zapisuje też plany czterech pól, odmiany już posadzonych ziemniaków, wzrost i tryby pracy. Zachowuje także zakupy, ustawienia, kolejność obsługi grządek, stan maszyn, nierozliczone sztuki z licznika prądu, zawartość obu komór i trzech skrzyń, ręce gracza, loty bulw oraz ładunki w transporcie.
- Przy wczytywaniu formatów 1–5 gra zachowuje dotychczasowe grządki. Dawne nasadzenia stają się Złotą. Format 1 otrzymuje identyfikatory całych bulw, nowsze zachowują zapisane numery. Zawartość starego prawego regału trafia do S1–S3. Partie z usuniętego regału B zajmują wolne skrzynie. Reszta pozostaje w zapisanej kolejce i pojawia się po zwolnieniu miejsca. Wskaźnik przy regale podaje liczbę oczekujących partii.
- Przy migracji z formatu 5 gra jednorazowo zwraca pieniądze za kupione pozycje 36–39 według starych cen. Podajnik z regału B kosztował 118 zł, suwnica buforowa 96 zł, scalacz partii 76 zł, a ramię wysyłkowe 132 zł. Pełny zwrot wynosi 422 zł. Nowe pozycje pod tymi identyfikatorami pozostają do kupienia. Kolejne wczytania nie powtarzają zwrotu.
- Zmiana rozmiaru buforów, liczby stanowisk albo działek wymaga nowej wersji formatu zapisu i testu migracji.

## Inspiracje projektowe

- [Potato Please](https://store.steampowered.com/app/5266240/Potato_Please/) pokazuje przejście od pracy z pojedynczą bulwą do większej skali. U nas zaczyna się od rzutu do wiadra, a kończy wysyłką z trzech skrzyń.
- [Supermarket Simulator, aktualizacja Restockers](https://store.steampowered.com/news/app/2670630/view/4149576298034368620) pokazuje przydatność etykiet na półkach. Nad każdą skrzynią widać etap obróbki i zajętość.
- [PlateUp!, Smart Grabber](https://wiki.plateupgame.com/appliances/SmartGrabber) pokazuje selektywny transport produktów. Na naszej linii każde połączenie ma z góry określony produkt i warunek odbioru.

## Kierunek rozwoju

Po ustabilizowaniu garażu kolejnym celem jest swobodne ustawianie urządzeń w hali. Następnie dochodzą własne mieszanki i projekt paczki, kontrakty, dostawy do miasteczka i kolejne role. Docelowy etap obejmuje wiele zakładów, niezależne zespoły i eksport. Szczegóły oraz granice obecnej wersji opisuje ROADMAP.md.
