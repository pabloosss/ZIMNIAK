# Potato Empire • projekt gry

## Obietnica dla gracza

Gracz poznaje każdą pracę, zanim przekaże ją maszynie. Zaczyna od sprzedaży surowych ziemniaków. Potem otwiera garaż i odkupuje maszyny jedną po drugiej: najpierw sprzedaje umyte ziemniaki, później obrane, plasterki, chipsy, a na końcu paczki. Każdą nową maszyną najpierw sam kręci. W miarę rozwoju firmy obserwuje to samo przetwarzanie z boku, odbiera paczki i wybiera kolejne wąskie gardło do usunięcia. Pierwszym celem jest udana sprzedaż w ciągu kilku minut. Gracz może zautomatyzować cały cykl od sadzenia po wysyłkę i zostawić wybrane pola do pracy ręcznej. Wybiera, które czynności nadal chce wykonywać sam i kiedy bardziej opłaca się poczekać na większą dostawę.

## Świat i pierwsza partia

Na początku masz jedną grządkę, 5 zł, garaż zamknięty drewnianą bramą, stragan kupca i sklep z komputerem. Kolejne grządki dokupujesz pojedynczo, aż do 30 na dziesięciu polach. Wykopanie uwalnia pojedyncze ziemniaki. Każda bulwa ma identyfikator, jakość, położenie, obrót i prędkość. Gracz chwyta ją do prawej ręki, upuszcza, rzuca lub przekłada do wiadra trzymanego lewą ręką. Przytrzymanie E pozwala zebrać kilka sztuk kolejnymi ruchami celownika. Podświetlenie wskazuje wybraną sztukę. Wspomaganie celowania uwzględnia przeszkody.

Wiadro mieści do 20 sztuk na jednakowym etapie obróbki. Każdy poziom **Większego wiadra** dodaje 10, najwyżej do 100. W pełnym większym wiadrze widać trzy warstwy, a resztę pokazuje pasek. Może zawierać ziemniaki z różnych grządek. Jakość partii to średnia ocen bulw zaokrąglona w dół. Z odstawionego wiadra można wybrać konkretną bulwę. Przy rzucie gra wykrywa przecięcie otworu wiadra od góry między krokami fizyki. Pełne wiadro odbija kolejną sztukę. Ziemniak wyrzucony za ogrodzenie wraca na ścieżkę.

### Od ziemniaka do paczki

Na starcie skup kupuje tylko surowe ziemniaki. Garaż otwiera się razem z myjką, a każda następna maszyna stoi przy swoim miejscu na taśmie jako skrzynia z ceną. Kupiona zjeżdża z góry na miejsce. Kolejność jest stała, a towar można sprzedawać po każdym kroku.

| Maszyna | Cena | Co sprzedajesz | Cena za sztukę / o jakości od 95 | Co dochodzi |
| --- | ---: | --- | ---: | --- |
| – | – | Ziemniaki | 1 / 1,50 zł | – |
| Myjka, razem z garażem | 80 zł | Umyte ziemniaki | 1,80 / 2,25 zł | Taśma i korba |
| Obieraczka | 50 zł | Obrane ziemniaki | 2,30 / 2,90 zł | Obierki dla rolnika |
| Krajalnica | 75 zł | Plasterki | 2,80 / 3,50 zł | – |
| Frytkownica | 110 zł | Chipsy bez soli | 3,50 / 4,40 zł | Olej 0,40 zł za sztukę |
| Solniczka | 130 zł | Solone chipsy | 4 / 5 zł | Sól 0,20 zł za sztukę, smaki |
| Pakowarka | 170 zł | Paczki chipsów | 5 / 7 zł | Folia 1 zł za paczkę, zamówienia, umowy z miastem |

Rząd mija puste miejsca bez zatrzymania i trafia do magazynu towarów na końcu. Umyte, obrane i pokrojone ziemniaki leżą na regale, w wiadrze i na aucie kierowcy tak samo jak paczki. Zamówienia i miasto przyjmują tylko paczki.

Nowa farma po zdobyciu złotych ziemniaków też zaczyna od jednej grządki.

### Kampania

Panel w lewym górnym rogu zawsze pokazuje jeden następny krok: co zrobić lub kupić, dlaczego warto, ile już uzbierano i gdzie to kupić. Pod nim widać czynność do wykonania w tej chwili. Kampania ma 88 kroków w ośmiu rozdziałach: Jedna grządka (6), Małe pole (7), Od ziemniaka do chipsa (20), Maszyny zamiast rąk (11), Pole bez rąk (11), Eskadra dronów (8), Duża farma (15), Imperium (10).

- Za każdy krok jest nagroda, przy zakupach 10% ceny.
- Krok wykonany wcześniej zalicza się od razu.
- Zakładki sklepu otwierają się razem z rozdziałami, więc na starcie widać tylko **Polecane** i **Pole**.
- Po ostatnim kroku panel pokazuje najtańszy zakup, jaki został.
- Starszy zapis zaczyna od pierwszego kroku, którego jeszcze nie wykonano.

### Ekran tytułowy i wstęp

Gra zaczyna się ekranem tytułowym. W tle kamera ogląda ostatnio zapisaną farmę, a przed pierwszą grą dużą, pracującą farmę pokazową (`Farm.Showcase`), której nikt nie zapisuje. Są trzy miejsca na farmy. **Kontynuuj** otwiera najnowszą, **Nowa gra** zajmuje pierwsze wolne miejsce i nigdy nie nadpisuje istniejącej. Usunięcie farmy wymaga potwierdzenia.

Nowa farma zaczyna się listem od dziadka Stefana: zostawił jedną grządkę, wiadro i pięć złotych, a maszyny z garażu musiał kiedyś sprzedać. To tłumaczy, dlaczego gracz odkupuje je po kolei. Dopisek na końcu listu mówi o dwunastu pamiątkach i piwnicy. Po liście trzy krótkie ujęcia pokazują pole, skup i garaż. Esc pomija wstęp.

### Pamiątki i piwnica dziadka

To druga nić gry obok kampanii. Nagradza rozglądanie się po farmie i daje historii koniec.

- Osiem pamiątek jest ukrytych (kaszkiet, klucz trzynastka, zegarek, harmonijka, słoik nasion, podkowa, zdjęcie z babcią, proca). Zagadka w kronice mówi, gdzie szukać. Z bliska widać drobne błyski.
- Cztery trzeba zapracować: 12 grządek, 3 rekordowe bulwy, 10 umów z miastem i 1000 sprzedanych paczek, liczone ze wszystkich farm w zapisie.
- Każda podnosi ceny towaru o 2% i ma krótki wpis dziadka. Zdobyte stoją na półkach nad drzwiami piwnicy.
- Komplet otwiera piwnicę. Gracz czyta drugi list, widzi podsumowanie farmy i dostaje pomnik ziemniaka oraz +20% do cen. Gra toczy się dalej.
- Nowa farma ze złotym ziemniakiem zachowuje pamiątki, piwnicę, osiągnięcia i sumy statystyk.

**Osiągnięcia** (24) nie dają premii, żeby nikt nie musiał ich robić. Karta z medalem pokazuje się tylko w grze, przy otwartym oknie czeka. Są gotowe do podpięcia pod osiągnięcia Steam: mają stałą kolejność i zapis bitowy.

## Pole i narzędzia

### Działki i plan zasiewów

Grządki kupuje się pojedynczo przy tabliczce **NOWA GRZĄDKA** na polu albo w zakładce **Pole**. Druga kosztuje 10 zł, a każda następna o 36% więcej. Trzy grządki tworzą pole ze wspólnym planem zasiewów i trybem pracy. Farma ma dziesięć pól: sześć po zachodniej i cztery po wschodniej stronie alejki. Każde pole przyspiesza sadzarkę, dozownik, kopaczkę i drona o 25%.

- **SPRZĘT → Pole → Zasiewy** pokazuje odmianę, spodziewany plon i czas wzrostu na każdym polu. Wybór nowej odmiany dotyczy kolejnych nasadzeń.
- **R** nad pustą lub przekopaną grządką zmienia odmianę dla całego pola. **F** przełącza tryb **Ręczne** lub **Automatyka**.
- W trybie ręcznym pole omijają Maja, sadzarka, zraszacze, dozownik nawozu, kopaczka i dron.
- Tablica przy polu pokazuje następny zasiew i przewidywany plon. Trzy lampki odpowiadają grządkom od zachodu do wschodu. Niebieska oznacza potrzebę podlania, zielona wzrost, a złota gotowość do zbioru.

### Odmiany

Podane czasy liczą się od podlania. Wartości w tabeli dotyczą uprawy bez ulepszeń.

| Odmiana | Czas | Bez nawozu | Z nawozem za 1 zł | Kiedy ją wybrać |
| --- | ---: | --- | --- | --- |
| Złota | 22 s | 4 szt. o jakości 90 | 5 szt. o jakości 100 | Pięć porcji mieści się w jednej opłacie za materiały. |
| Wczesna | 15 s | 3 szt. o jakości 84 | 4 szt. o jakości 94 | Szybki zbiór, gdy brakuje gotówki lub surowca. |
| Olbrzym | 34 s | 6 szt. o jakości 87 | 7 szt. o jakości 97 | Więcej sztuk na pojedynczy zbiór Mai za stałą stawkę. |

Wszystkie nowe pola zaczynają od Złotej. **Żyzna gleba** dodaje jednego ziemniaka z każdej grządki na poziom, najwyżej sześć. **Zraszacze** i **szklarnia** skracają wzrost każdej odmiany.

### Praca ręczna

Łopatka reaguje na pojedyncze uderzenie. Sadzenie kończy się po puszczeniu przycisku nad bruzdą. Przy podlewaniu kolejne pasy grządki ciemnieją, a trzy wskaźniki pokazują ilość wody. Prowadzenie strumienia na boki przyspiesza pracę. Można też trzymać konewkę w miejscu. W trakcie jednej sesji grządka pamięta częściowe podlanie po odsunięciu celownika. Nawóz rozsypuje się jednym ruchem. Podczas zbiorów gracz wybiera siłę wyrzutu przez czas nacisku i ruch w górę. Lekki ruch trzyma ziemniaki blisko grządki.

## Taśma

Produkcja to jedna taśma w garażu: lej po lewej, od jednej do sześciu maszyn, magazyn towarów po prawej. Gracz wsypuje surowe ziemniaki, a one jadą rzędami i zatrzymują się przed maszyną, która ich jeszcze nie obrobiła. Nic nie trzeba nosić między maszynami. Na taśmie widać każdą sztukę: brudną, umytą, obraną, plastry, chipsy i paczkę.

### Korba

Każda maszyna zaczyna z korbą. Jeden obrót trwa 0,8 s i przepuszcza jeden rząd. Wskaźnik biegnie po pasku, a zielone pole zajmuje od 56% do 86% obrotu.

| Jak kręcisz | Efekt |
| --- | --- |
| Kliknięcie w zielonym polu | Obrót kończy się od razu, a seria rośnie |
| Trzy dobre obroty z rzędu | Jeden rząd więcej na obrót, najwyżej trzy dodatkowe |
| Kliknięcie za wcześnie | Obrót przepada, seria wraca do zera |
| Przytrzymanie przycisku | Pełne obroty jeden po drugim, bez serii |
| Dobry obrót frytkownicy | +5 punktów jakości dla usmażonych rzędów |

**Sprawne ręce** dodają jeden rząd na obrót za poziom. Chipsów nie da się przypalić.

### Silniki

**Silnik** kręci maszyną zamiast gracza. Bazowe czasy na jeden rząd: myjka 0,9 s, obieraczka 1 s, krajalnica 0,75 s, frytkownica 1,3 s, solniczka 0,7 s, pakowarka 1 s. Pierwszy poziom pracuje z 40% bazowej szybkości, a każdy następny dodaje 20 punktów, więc bazową szybkość ma czwarty. Dzięki temu automat jest tani i dostępny zaraz po zakupie maszyny, a szybki dopiero po ulepszeniach. **Napęd linii** przyspiesza maszyny i taśmę o 10% za poziom. **Szersza taśma** dodaje jedną sztukę w rzędzie, z dwóch do sześciu, i tyle samo razy powiększa lej (20 miejsc na sztukę w rzędzie).

Najwolniejsza maszyna wyznacza tempo. Zator rośnie do tyłu, dlatego gra zawsze wskazuje maszynę najbliżej paczek, przed którą czeka kolejka: pięć rzędów przy silniku albo piętnaście przy korbie.

Silnik i jego następne poziomy kupuje się klawiszem **F** przy maszynie albo w sklepie. Kampania proponuje go od razu po każdej maszynie. Korba działa także przy maszynie z silnikiem i dodaje swoje rzędy do jego pracy.

**Miejsce przed maszyną.** Gdy maszyna albo ta przed nią działa na korbę, rzędy układają się w stos i mieści się ich 20, czyli cały lej. Gracz obrabia całą porcję na jednej maszynie i przechodzi do następnej. Między dwoma silnikami rzędy jadą w zwykłych odstępach. Przy pełnym miejscu karta maszyny mówi, którą korbą zakręcić.

### Rozpęd i rekordowa bulwa

**Rozpęd** rośnie przez 45 s, dopóki paczki spadają bez przerw dłuższych niż 4 s, i przyspiesza całą linię najwyżej o 30%. Po zatrzymaniu znika w 12 s. Pokazuje go zegar na ścianie.

Co 45. rząd wiezie **rekordową bulwę**. Kliknięta daje premię równą wartości czterech rzędów najlepszych paczek wybranego smaku. Nieklikniętej nic nie zabiera: rząd daje zwykłe paczki.

### Magazyn towarów

Na końcu taśmy stoi duży stojak **TOWARY**. Mieści 100 sztuk, a każdy z dziewięciu poziomów dodaje 100, do 1000. Przyjmuje każdy rodzaj towaru i każdy smak naraz, więc nowa maszyna ani zmiana smaku nie zatrzymują taśmy. Taśma staje dopiero, gdy stojak jest pełny.

Towar zabiera gracz wiadrem, kierowca, Bartek albo, po zakupie silnika pakowarki, regał. Najpierw wychodzi najstarszy rodzaj. Wiadro z towarem dobiera ten sam rodzaj, a regał bierze pierwszy, na który ma miejsce.

Winda wozi towar z końca taśmy na skośne półki. Na starcie jest 11 skrzynek, z każdym poziomem przybywa ich do 21. Wypełnienie i kolor skrzynek pokazują, ile czego leży. Szyld podaje zapas, a lampka świeci na zielono, od 80% na żółto, a przy pełnym stojaku na czerwono. Klawisz **F** przy stojaku kupuje następny poziom.

## Taśma z pola

Druga taśma w grze wiezie plon z pól do magazynu. Biegnie na słupach nad drogą między polami, na wysokości 2,6 m, więc nikt jej nie obchodzi. Przy każdym podłączonym polu stoi kosz na 60 sztuk z otwartym podnośnikiem.

| Zasada | Wartość |
| --- | --- |
| Podłączone pola | 3 na pierwszym poziomie, potem po jednym, do 10 |
| Porcja | 4 ziemniaki, odstęp co najmniej 0,6 m |
| Szybkość | 2,4 m/s, około 6 s z najbliższego i 15 s z najdalszego pola |
| Pełny magazyn | Cała taśma staje, ładunek czeka |

Do kosza wsypują gracz (E albo rzut), Maja, Olek i drony. Dron leci do najbliższego kosza, więc z koszem przy polu robi krótszy kurs. Ziemniaki na taśmie są liczone jako sztuki z sumą jakości, a w magazynie dostają nowe numery. Następny poziom czeka, aż gracz kupi grządkę na kolejnym polu, żeby nie dało się zapłacić za nic.

## Magazyn

Przy polu stoi magazyn na 100 surowych ziemniaków. Dwie komory mają wspólny zapas i limit. Przy wsypywaniu gra przenosi tylko tyle sztuk, ile zmieści się w pojemniku. Ze środka można nabrać pełne wiadro lub wyjąć jedną do dłoni. Magazyn zapamiętuje każdą sztukę i jej ocenę. Widoczna jest górna warstwa. Cały zapas trafia do zapisu.

W garażu jest **jeden regał po prawej**, z trzema skrzyniami **S1, S2 i S3**. Każda mieści 50 paczek, a z każdym poziomem **Większego regału** o 50 więcej, do 650. Nieobranych ziemniaków mieści się w niej 20, bo zajmują więcej miejsca. Nowy poziom stawia na regale kolejny karton. W skrzyni widać najwyżej 20 paczek, resztę pokazują etykieta, pasek i zapełnione kartony. Etykiety nad skrzyniami pokazują produkt i liczbę sztuk. Pięć pasków na froncie wskazuje zapełnienie.

| Sterowanie przy skrzyni | Działanie |
| --- | --- |
| E lub LPM | Odłożenie partii lub odbiór do pustego wiadra. Z bulwą w dłoni E odkłada ją, a LPM wykonuje rzut. |
| Q | Odłożenie jednej całej bulwy albo wyjęcie jej do wolnej dłoni. |
| R | Dobranie ze wskazanej skrzyni do zgodnej partii w wiadrze. Paczek tyle, ile się zmieści, ziemniaki tylko w całości. |
| F | Po zakupie silnika pakowarki włączenie lub wstrzymanie odbioru paczek na cały regał. |

Przy odkładaniu gra sprawdza wskazaną skrzynię, potem dwie pozostałe. Podświetlenie pokazuje docelowe miejsce. Gdy brakuje miejsca, gracz zachowuje ładunek. Przy rzucie liczy się otwór konkretnej skrzyni. Jeśli skrzynia jest pełna lub zawiera niezgodny produkt, ziemniak odbije się od obrzeża.

Całe bulwy można łączyć. Jakość partii wynika z ocen poszczególnych sztuk. Paczki tego samego smaku trafiają do jednej skrzyni bez względu na jakość, a gra liczy średnią. Jeśli w skrzyni na 50 jest już 48 paczek, z pięciu przyjmie dwie. Trzy poczekają w magazynie towarów.

W skupie **E** sprzedaje surowe ziemniaki lub gotowe paczki z wiadra. **F** wysyła wszystkie gotowe paczki z trzech skrzyń. Każda partia ma własną cenę zależną od jakości. Ręczna wysyłka, kurier, automat z chipsami i sprzedaż z wiadra zaliczają paczki do jednej serii zamówień.

## Finanse

| Pozycja | Kwota |
| --- | ---: |
| Kapitał początkowy | 5 zł |
| Sadzeniaki / nawóz | 1 zł / 1 zł |
| Surowy ziemniak / o jakości od 95 | 1 zł / 1,50 zł |
| Druga grządka | 10 zł |
| Garaż z myjką / pięć następnych maszyn | 80 zł / razem 535 zł |
| Bazowa cena paczki | 5 zł |
| Olej / sól za każdą paczkę | 0,40 zł / 0,20 zł |
| Folia za każdą paczkę | 1 zł |
| Prąd za każde 10 sztuk obrobionych przez silnik | 1 zł |
| Maja za zbiór z grządki | 1 zł |
| Pierwsze zamówienie na 12 paczek | 18 zł |
| Pomoc przy dostawie, gdy brakuje na sadzeniaki | 3 zł |

Doba trwa osiem minut i zaczyna się o 7 rano. Cena paczki zmienia się w czterodniowym cyklu o 0, +1, −1 i +2 zł. Jakość od 95 dodaje 2 zł, od 80 dodaje 1 zł, od 60 nie zmienia ceny, niższa odejmuje 3 zł. Wartość surowych ziemniaków zaokrągla się w dół dla całej partii.

Prąd kosztuje tylko wtedy, gdy rząd przepuści maszyna z silnikiem. Praca korbą jest darmowa. Licznik jest wspólny dla całej linii i przechodzi na następną dobę. **Termostat** zmniejsza koszt oleju o 10% za poziom, najwyżej o połowę.

Pierwszego dnia pięć nawożonych ziemniaków daje na surowo 7 zł, a jako paczki 35 zł. Sadzenie i nawóz kosztują 2 zł, a materiały na paczki 8 zł.

### Tempo

Symulacja z powolnym graczem, który trzyma się kampanii: Maja po około 11 minutach, garaż z myjką po 19, pierwszy silnik i obieraczka po 20, krajalnica po 23, Olek po 28, frytkownica po 31, solniczka po 34, pakowarka po 35, szósty silnik po 37, taśma z pola po 45, kierowca po 46, pierwszy dron, Franek i Bartek po 47–49, kurier po 54, Zosia po 64, Kasia po 70, Staszek po 92, wszystkie grządki po około 2 godzinach i 28 minutach. Najdłuższa przerwa między zakupami to około 3 minut. Liczby są orientacyjne, bo symulacja nie zna ruchów prawdziwego gracza.

## Rozwój długoterminowy

Po zakupie wszystkich urządzeń gracz nadal ma na co wydawać pieniądze. Wartości poziomów i smaków są w `Progress.asset`.

### Zamówienia

Zamówienie numer n (od zera) wymaga 12 + 6n paczek i daje 18 + 12n + n² zł. Od dziewiętnastego wielkość i nagroda stoją na 120 paczkach i 558 zł, żeby nagrody nie wyprzedziły cen. Liczy się każda sprzedaż paczek. Duża wysyłka może zamknąć kilka zamówień naraz, a nadwyżka przechodzi na kolejne.

### Ulepszenia z poziomami

Każdy poziom kosztuje więcej od poprzedniego: cena pierwszego poziomu razy wzrost za każdy kupiony. Pełna lista jest w [tabeli ulepszeń](#ulepszenia-w-wersji-080).

### Smaki

| Smak | Przepis | Dopłata do ceny paczki | Przyprawy za 5 paczek |
| --- | ---: | ---: | ---: |
| Solone | 0 zł | 0 zł | 0 zł |
| Papryka | 1 200 zł | 3 zł | 1 zł |
| Ser i cebula | 9 000 zł | 6 zł | 2 zł |
| Ostre chilli | 30 000 zł | 11 zł | 4 zł |
| Trufla | 120 000 zł | 20 zł | 8 zł |

Smak nadaje solniczka. Moda zmienia się co dobę i obejmuje po kolei płatne smaki. Modny smak kosztuje o połowę więcej. Ceny liczą się dokładnie, a zaokrągla się wartość całej partii.

### Zarobek przy wyłączonej grze

Gra mierzy tempo zarobku ze sprzedaży bez udziału gracza, po odjęciu kosztów i z pominięciem inwestycji. Po co najmniej minucie przerwy wypłaca 10% tego tempa, najwyżej za 2 godziny. Potrzebny jest działający kierowca, kurier, automat z chipsami albo skup nadwyżek. Wypłata następuje raz, przy uruchomieniu gry. F9 jej nie powtarza.

### Złote ziemniaki

Liczba złotych ziemniaków do zdobycia to pierwiastek z przychodu farmy podzielonego przez 15 000, zaokrąglony w dół. Każdy daje na stałe +10% do cen i nagród oraz 50 zł na start nowej farmy. Nowa farma zeruje urządzenia, poziomy, przepisy, zapasy, maszyny przy taśmie i serię zamówień. Pamiątki, piwnica i kronika zostają.

## Automatyzacja

Farma pracuje także wtedy, gdy sklep lub menu jest otwarte. Zatrzymuje ją tylko pauza: klawisz **P** albo przycisk w sklepie i w menu.

### Sklep

Sklep **SPRZĘT** ma dziewięć zakładek: Polecane, Pole, Pracownicy, Przetwórnia, Sprzedaż, Drony, Smaki, Miasto i Nowa farma. Zakładka i każde ulepszenie pojawiają się razem z rozdziałem kampanii, który je wprowadza. Wcześniej sklep pisze tylko, ile ulepszeń jeszcze dojdzie.

Zasada pola z ulepszeniem: nazwa, jedno zdanie, jedna liczba „teraz → po zakupie”, cena. Włącznik urządzenia jest tam, gdzie jego zakup. Silnik można kupić w każdej chwili, także gdy na taśmie jedzie towar. **Sprawne ręce** znikają ze sklepu, gdy każda maszyna ma silnik.

**Polecane** podaje najwyżej trzy różne zakupy: krok kampanii, najtańszy zakup, który pomaga najsłabszemu miejscu farmy, i najtańsze ulepszenie posiadanego sprzętu. Przy każdym jest powód. Te same trzy zakupy są na planie pod Tabem.

### Najsłabsze miejsce i plan pod Tabem

Gra mierzy w krokach po 5 s, ile ziemniaków wykopano, ile paczek spadło z taśmy i ile towaru sprzedano w ostatniej minucie. Najsłabsze miejsce zmienia się dopiero po 3 s, żeby plan nie migał.

| Miejsce | Kiedy hamuje farmę |
| --- | --- |
| Regał i sprzedaż | Magazyn towarów jest pełny albo na regale nie ma miejsca na paczki. Przed otwarciem garażu: magazyn jest pełny |
| Taśma | Przed maszyną stoi zator albo magazyn przy polu jest pełny |
| Lej | Jest pusty, choć w magazynie leżą ziemniaki |
| Pole | Lej i magazyn są puste |

Plan pokazuje pięć miejsc, a z taśmą z pola sześć, z tempem, zapełnieniem i liczbą osób, taśmę na żywo, rozpęd, stan każdego pracownika i urządzenia oraz trzy zakupy na klawiszach 1, 2 i 3.

### Pracownicy

Okno otwiera klawisz **K** albo zakładka sklepu. Maja zawsze pracuje na polu, kierowca zawsze jeździ. Siedmioro pozostałych gracz przydziela do jednej z czterech prac.

| Praca | Czas zadania | Co robi |
| --- | ---: | --- |
| Pole | 8 s | Kolejno: zbiór, stonka, podlewanie, kopanie z sadzeniem, nawożenie (bez dozownika). Plon trafia do kosza albo magazynu, a gdy są pełne, prosto do skupu |
| Taśma | 10 s | Pomaga maszynie z zatorem, potem maszynie bez silnika, potem najwolniejszej. Bez silnika przepuszcza rzędy jak korba, z silnikiem dodaje 0,6 podstawowej szybkości |
| Magazyn | 7 s | Robi pierwszą z prac, której nie wykonuje maszyna: dosypuje do leja po 10 (bez podajnika), nosi towar na regał po 10 (bez silnika pakowarki), oddaje obierki od 20 sztuk (bez skrobiarni), sprzedaje po 10 ziemniaków, gdy magazyn jest pełny w ponad 80% (bez skupu nadwyżek), zbiera do 10 rozsypanych ziemniaków (bez drona) |
| Stoisko | 10 s | Sprzedaje po 10 paczek z regału po zwykłej cenie, a bez paczek nadmiar ziemniaków ponad 60 |

Podane czasy dotyczą pierwszego poziomu. Każdy poziom szkolenia dodaje 20% szybkości, a ulubiona praca przyspiesza o połowę. Skończone zadanie kosztuje 1 zł. Przy pustej kasie zbiór i sprzedaż idą dalej bez wypłaty, więc farma nie staje, a płace nie robią długu. Kto przez 3 sekundy nie ma pracy na swoim stanowisku, pomaga na polu, kończy zaczętą grządkę i wraca. Rolnicy bez zadania obchodzą grządki. Pracownicy omijają grządki, przy których jest gracz, Maja, kopaczka lub inny pracownik, i pola w trybie ręcznym. Postacie na farmie pokazują pracę, a o jej wyniku decydują zegary w `Staff`.

### Od grządki do garażu

Sadzarka i dozownik nawozu zostawiają 2 zł na zbiór. Urządzenia omijają grządkę obsługiwaną przez gracza i sprawdzają miejsce na przewidywany plon. Dozownik najpierw nawozi podlane grządki, na których plon jest najbliżej dojrzałości. Sadzarka i kopaczka rozpoczynają kolejne poszukiwanie od następnej grządki, żeby regularnie obsługiwać także dalsze pola. Kopaczka i sadzarka omijają cel Mai. Kopaczka czeka tylko wtedy, gdy na ziemi leży za dużo ziemniaków: 40, a z każdym dronem o 10 więcej. Jeśli gracz podniesie bulwę, po którą leciał dron, dron szuka kolejnej.

Maja wybiera grządkę według tej samej kolejności co inni rolnicy: zbiór, stonka, podlewanie, sadzenie, nawożenie. Zostaje przy niej, dopóki jest tam coś do zrobienia, i nie zawraca w pół drogi. Omija grządki zajęte przez gracza, ludzi i kopaczkę. Po zbiorze od razu kopie, sadzi i podlewa tę samą grządkę, a plon wozi w **taczce**. Taczka mieści plon z sześciu grządek, najmniej 30 sztuk. Do kosza, magazynu lub leja jedzie dopiero z pełną albo wtedy, gdy nie ma już nic do zrobienia. Jeśli jakaś grządka dojrzeje w ciągu 5 sekund, czeka na nią. Gracz wybiera cel w oknie pracowników. Przy pełnym magazynie sprzedaje ładunek w skupie. Pozostali rolnicy robią to samo i mają własne taczki. Dopóki nie działa żaden dron zbieracz, rolnicy zabierają też ziemniaki leżące przy grządkach. Każda dostawa zwiększa tempo pracy i ruchu Mai o 10 punktów procentowych, maksymalnie o 60%. Od 0.8.0 nie robi przerw po dostawach.

### Linia i wysyłka

Zasady maszyn opisuje sekcja [Taśma](#taśma). **Podajnik do leja** co chwilę dosypuje ziemniaki z magazynu przy polu. **Tab** pokazuje taśmę na żywo i tempo każdej maszyny.

Kurier rozpoczyna odliczanie po pojawieniu się pierwszych paczek na regale. Ręczna wysyłka zeruje odliczanie. Przy 41 paczkach i włączonych paletach można uzyskać 40 zł premii hurtowej za dwie pełne palety. Jeżeli automat z chipsami zdąży sprzedać jedną paczkę z dopłatą 2 zł, pozostałe 40 zostawi aktywnemu kurierowi. Po wstrzymaniu kuriera może sprzedawać dalej. Sprzedaż surowych ziemniaków nie wlicza się do zamówień.

### Sprzedawcy

Pięć urządzeń sprzedaje bez udziału gracza. Każde ma inne zadanie.

| Kto | Co sprzedaje | Cena | Tempo | Ograniczenie |
| --- | --- | --- | --- | --- |
| **Kierowca** | Paczki z regału i z końca taśmy oraz ziemniaki z magazynu | O 20% wyższa | Kurs do miasta trwa 40 s | Mieści 20 sztuk, z każdym poziomem o 10 więcej |
| **Kurier** | Wszystkie paczki z regału naraz | Zwykła | Co 30 s | Nie bierze ziemniaków i niczego poza regałem |
| **Skup z magazynu** | Tylko surowe ziemniaki | Zwykła | Co 12 s | 10 sztuk na poziom |
| **Automat z chipsami** | Pojedyncze paczki z regału | O 2 zł wyższa | Po jednej | Wolny przy dużej produkcji |
| **Dron dostawczy** | Paczki zamówione w umowach z miastem | Według umowy | Co 10 s | Nie sprzedaje niczego poza umowami |

**Kierowca** jest pierwszą automatyczną sprzedażą w kampanii i jedyną, która łączy ziemniaki z paczkami. Ładuje paczki przed ziemniakami, po jednym miejscu naraz. Rusza z pełnym autem albo po 12 s postoju z ładunkiem. Cena liczy się przy załadunku, a pieniądze przychodzą w połowie kursu. Rozpoczęty kurs zawsze się kończy, także po wstrzymaniu kierowcy. Po otwarciu garażu zostawia 60 ziemniaków dla taśmy, a gdy działa dron dostawczy, także paczki na jeden jego lot. Dopóki pakowarka nie odkłada na regał, kierowca sam zabiera paczki z końca taśmy. Sprzedaż paczek zalicza się do zamówień i palet.

### Drony

Wszystkie drony startują z pomostu **DRONY** przy magazynie. Każdy ma własny włącznik w panelu obok zakładki **Drony**.

| Dron | Co robi |
| --- | --- |
| Zbieracz | Zabiera do najbliższego kosza albo magazynu ziemniaki rozsypane obok grządek i w całym obejściu. Omija pola w trybie ręcznym (z metrowym pasem wokół), grządkę, przy której pracuje gracz, i wnętrze garażu. Dolatuje na miejsce, zabiera wszystko w promieniu półtora metra i dopiero wtedy wraca z ładunkiem. Pierwszy poziom unosi 4 sztuki, każdy następny o 2 więcej. Zbiera też ziemniaki leżące na innych ziemniakach. Przy pełnym magazynie oddaje ładunek w skupie, więc nic nie zostaje na ziemi. **Eskadra zbieraczy** dodaje kolejne drony, najwyżej pięć naraz. Dwa drony nigdy nie lecą w to samo miejsce. |
| Deszczowy | Leci nad najmłodszą rosnącą grządkę i przyspiesza ją o 6% pełnego wzrostu na poziom. |
| Strażnik | Przepędza stonkę. Bez pracy patroluje pola. |
| Dostawczy | Co 10 s zabiera z regału 3 paczki na poziom i wiezie je klientowi, który zamówił ten smak. |

**Stacja dronów** przyspiesza całą eskadrę o 10% na poziom. Każde pole przyspiesza zbieracze, drona deszczowego i strażnika o 25%, tak jak maszyny polowe.

### Stonka

To dodatek, nie zadanie: od 0.7.2 nie ma jej w kampanii ani wśród podpowiedzi, co robić dalej.

Pojawia się po otwarciu garażu, gdy farma ma dwa pełne pola. Rój trzech owadów siada na jednej rosnącej grządce i każdy zjada jednego ziemniaka z najbliższego zbioru. Zostaje zawsze co najmniej jeden. Przy dwóch polach rój nadlatuje co minutę, a z każdym polem częściej, przy dziesięciu co około 7 s. Gracz strząsa stonkę jednym kliknięciem i dostaje 1 zł za owada. Po dojrzeniu plonu strat nie da się już cofnąć. Stonka nie niszczy grządek ani maszyn.

### Umowy z miastem

Na tablicy **MIASTO** i w zakładce **Miasto** są zawsze trzy oferty. Pierwszy klient chce smaku, który właśnie produkujesz, pozostali dowolnego kupionego przepisu.

- Zapłata to zwykła cena paczki z premiami, powiększona o 40%, 50% albo 60%. Im większa oferta, tym większa dopłata. Każdy poziom **Zaufania miasta** dodaje 10 punktów.
- Najmniejsza oferta zaczyna się od 6 paczek i rośnie o 2 z każdą wykonaną umową, do 60. Druga jest o połowę większa, trzecia dwa razy większa.
- Pieniądze przychodzą po całej dostawie. Jakość paczek nie ma znaczenia, więc umowy przyjmą też słabsze partie.
- Paczki z umów liczą się również do zwykłego zamówienia.
- Klient, którego smaku nie produkujesz, czeka 4 minuty. Potem oferta się zmienia, a za wysłane już paczki dostajesz zwykłą cenę. Tak samo działa przycisk **Inna oferta**.

### Obierki i skrobia

Każdy obrany ziemniak zostawia jedną obierkę w beczce obok leja. Beczka mieści 500 sztuk i po zapełnieniu nie zatrzymuje pracy. Rolnik płaci 2 zł za każde 10 obierek. **Skrobiarnia** skupuje je sama co 6 s i płaci 4 zł za 10 sztuk, a każdy kolejny poziom dodaje 2 zł.

## Ulepszenia w wersji 0.8.0

| Zakładka | Zakup | Pierwszy poziom | Wzrost ceny | Poziomy | Działanie |
| --- | --- | ---: | ---: | ---: | --- |
| Pole | Nowa grządka | 10 zł | ×1,36 | 30 | Kolejne miejsce na ziemniaki. Trzy grządki to jedno pole. |
| Pole | Zraszacze | 40 zł | ×1,7 | 10 | Podlewają same. Każdy poziom: wzrost szybszy o 5%. |
| Pole | Zbierak | 16 zł | ×2 | 6 | Zbierasz ziemniaki z daleka. Każdy poziom: +0,45 m zasięgu. |
| Pole | Większe wiadro | 45 zł | ×1,9 | 8 | Każdy poziom: 10 sztuk więcej. |
| Pole | Buty | 35 zł | ×1,9 | 6 | Chodzisz szybciej. Każdy poziom: +10%. |
| Pole | Żyzna gleba | 75 zł | ×4,2 | 6 | Każdy poziom: jeden ziemniak więcej z każdej grządki. |
| Pole | Szklarnia | 4 000 zł | ×1,7 | 10 | Dach nad polami. Każdy poziom: wzrost szybszy o 10%. |
| Pracownicy | Maja, rolniczka | 60 zł | ×1,85 | 10 | Sadzi, podlewa, nawozi i zbiera. Każdy poziom: +20% szybkości. |
| Pracownicy | Olek, rolnik | 150 zł | ×1,85 | 10 | Sadzi, podlewa, nawozi i zbiera. Każdy poziom: +20% szybkości. |
| Pracownicy | Franek, rolnik | 450 zł | ×1,85 | 10 | Sadzi, podlewa, nawozi i zbiera. Każdy poziom: +20% szybkości. |
| Pracownicy | Zosia, rolniczka | 1 800 zł | ×1,85 | 10 | Sadzi, podlewa, nawozi i zbiera. Każdy poziom: +20% szybkości. |
| Pracownicy | Staszek, rolnik | 12 000 zł | ×1,85 | 10 | Sadzi, podlewa, nawozi i zbiera. Każdy poziom: +20% szybkości. |
| Pracownicy | Bartek, pomocnik | 280 zł | ×1,7 | 10 | Nosi to, czego nie nosi maszyna, i pomaga na polu. Każdy poziom: +20% szybkości. |
| Pracownicy | Kasia, operatorka | 2 400 zł | ×1,7 | 10 | Przyspiesza zapchaną maszynę. Każdy poziom: +20% szybkości. |
| Pracownicy | Hania, sprzedawczyni | 8 000 zł | ×1,7 | 10 | Sprzedaje z regału w skupie. Każdy poziom: +20% szybkości. |
| Pole | Sadzarka | 950 zł | ×1,6 | 10 | Kopie i sadzi za 1 zł. Każdy poziom: +20% szybkości. |
| Pole | Dozownik nawozu | 700 zł | ×1,6 | 10 | Nawozi grządki za 1 zł. Każdy poziom: +20% szybkości. |
| Pole | Kopaczka | 1 500 zł | ×1,6 | 10 | Wykopuje dojrzałe ziemniaki. Każdy poziom: +20% szybkości. |
| Pole | Silos | 240 zł | ×1,9 | 8 | Każdy poziom to miejsce na 100 ziemniaków więcej. |
| Pole | Taśma z pola | 240 zł | ×1,6 | 8 | Wozi plon prosto do magazynu. Pierwszy poziom: trzy pola, każdy następny: jedno więcej. |
| Przetwórnia | Podajnik do leja | 450 zł | – | 1 | Sam przenosi ziemniaki z magazynu przy polu do leja. |
| Drony | Dron zbieracz | 420 zł | ×1,85 | 10 | Zbiera rozsypane ziemniaki. Każdy poziom: dwie sztuki więcej w jednym locie. |
| Drony | Eskadra zbieraczy | 1 500 zł | ×2,6 | 4 | Każdy poziom: jeszcze jeden dron zbieracz na polu. |
| Drony | Stacja dronów | 5 000 zł | ×1,7 | 10 | Każdy poziom: wszystkie drony latają szybciej o 10%. |
| Drony | Dron deszczowy | 3 200 zł | ×1,6 | 10 | Przyspiesza najmłodszą grządkę. Każdy poziom: +6% wzrostu. |
| Drony | Dron strażnik | 2 400 zł | ×1,6 | 8 | Przepędza stonkę z pól. Każdy poziom: +25% szybkości. |
| Drony | Dron dostawczy | 4 500 zł | ×1,6 | 10 | Wozi paczki z regału na umowy. Każdy poziom: 3 paczki więcej. |
| Przetwórnia | Silnik myjki | 30 zł | ×1,5 | 18 | Kręci sam. Pierwszy poziom ma 40% szybkości, każdy następny dodaje 20 punktów. |
| Przetwórnia | Silnik obieraczki | 40 zł | ×1,5 | 18 | Kręci sam. Pierwszy poziom ma 40% szybkości, każdy następny dodaje 20 punktów. |
| Przetwórnia | Silnik krajalnicy | 50 zł | ×1,5 | 18 | Kręci sam. Pierwszy poziom ma 40% szybkości, każdy następny dodaje 20 punktów. |
| Przetwórnia | Silnik frytkownicy | 80 zł | ×1,5 | 18 | Kręci sam. Pierwszy poziom ma 40% szybkości, każdy następny dodaje 20 punktów. |
| Przetwórnia | Silnik solniczki | 65 zł | ×1,5 | 18 | Kręci sam. Pierwszy poziom ma 40% szybkości, każdy następny dodaje 20 punktów. |
| Przetwórnia | Silnik pakowarki | 110 zł | ×1,5 | 18 | Kręci sam. Pierwszy poziom ma 40% szybkości, każdy następny dodaje 20 punktów. |
| Przetwórnia | Szersza taśma | 150 zł | ×3,2 | 4 | Więcej sztuk obok siebie na taśmie. Każdy poziom: jedna. |
| Przetwórnia | Sprawne ręce | 60 zł | ×2,4 | 4 | Każdy poziom: jeden rząd więcej na jeden obrót korby. |
| Przetwórnia | Termostat | 110 zł | ×2,2 | 5 | Mniej oleju w każdej paczce. Każdy poziom: 10% mniej. |
| Przetwórnia | Magazyn towarów | 60 zł | ×1,75 | 9 | Więcej miejsca na końcu taśmy. Każdy poziom: +100 sztuk. |
| Przetwórnia | Większy regał | 260 zł | ×1,9 | 12 | Magazyn na chipsy. Każdy poziom: 150 paczek więcej. |
| Przetwórnia | Napęd linii | 2 200 zł | ×1,5 | 20 | Każdy poziom: wszystkie maszyny i taśmy +10% szybkości. |
| Przetwórnia | Oszczędny prąd | 900 zł | ×1,7 | 10 | Każdy poziom: 1 zł prądu wystarcza na 5 sztuk więcej. |
| Sprzedaż | Kierowca | 340 zł | ×1,65 | 10 | Wozi towar do miasta, 20% drożej. Każdy poziom: +10 sztuk. |
| Sprzedaż | Szybsze auto | 900 zł | ×1,6 | 10 | Kierowca szybciej wraca. Każdy poziom: +15% szybkości. |
| Sprzedaż | Kurier | 800 zł | ×1,6 | 10 | Sprzedaje paczki z regału. Każdy poziom: 20% częściej. |
| Sprzedaż | Skup z magazynu | 130 zł | ×1,7 | 10 | Co 12 s sprzedaje ziemniaki. Każdy poziom: 10 sztuk więcej. |
| Sprzedaż | Automat z chipsami | 5 500 zł | ×1,6 | 10 | Sprzedaje paczki o 2 zł drożej. Każdy poziom: 20% szybciej. |
| Sprzedaż | Wysyłka na paletach | 14 000 zł | ×1,7 | 10 | Każdy poziom: +10 zł za każde 20 paczek w jednej wysyłce. |
| Sprzedaż | Marka | 120 zł | ×1,42 | 40 | Każdy poziom: ceny paczek +8%. |
| Sprzedaż | Lepsze zamówienia | 400 zł | ×1,6 | 15 | Każdy poziom: nagrody za zamówienia +15%. |
| Sprzedaż | Certyfikat jakości | 9 000 zł | ×2 | 10 | Każdy poziom: +1 zł za paczkę o jakości od 95. |
| Miasto | Zaufanie miasta | 6 000 zł | ×1,7 | 10 | Miasto płaci więcej za umowy. Każdy poziom: +10%. |
| Miasto | Skrobiarnia | 2 200 zł | ×1,6 | 10 | Sama skupuje obierki. Każdy poziom: +2 zł za 10 obierek. |
| Nowa farma | Nocna zmiana | 1 500 zł | ×1,9 | 8 | Zarobek, gdy nie grasz. Każdy poziom: +5% i +1 godzina. |

### Wycofane w 0.1.9

Sklep miał 54 jednorazowe zakupy. Zostały 24 urządzenia, każde z jednym działaniem, prawie wszystkie z wieloma poziomami. Stary zapis dostaje zwrot pełnej ceny wycofanych pozycji.

| Wycofane | Co je zastępuje |
| --- | --- |
| Druga działka, pole 3, pole 4 | Grządki kupowane pojedynczo |
| Magazyn II i III | Poziomy silosu |
| Dysze, szczotki, ostrza, filtr oleju, młynek, nawijarka folii, napęd linii | Poziomy każdej maszyny i Napęd linii |
| Pług z siewnikiem, własne sadzeniaki, kompostownik, selekcja bulw, lampy nocne | Sadzarka robi obie czynności, tańsze sadzeniaki i nawóz, Żyzna gleba, szklarnia |
| Radar drona, poczwórny chwytak | Poziomy drona. Pełny zasięg od początku |
| Taczka, termos | Poziomy Mai |
| Scalacz paczek, podajnik zwrotny, robot liniowy, czujniki zatorów | Pakowarka sama dopełnia skrzynie. Reszta usunięta |
| Kurier ekspres | Poziomy kuriera |
| Cena gwarantowana | Usunięta |
| Chwytak teleskopowy, krata zsypowa, skaner załadunku, ramię odbiorcze | Poziomy zbieraka. Reszta usunięta |

## Architektura

- `Farm` przechowuje stan, pozycje, partie, rozliczenia i zegary. `Business` obsługuje wspólne reguły pracy ręcznej i automatycznej. Zmiany stanu zachodzą po zakończeniu czynności.
- `Products`, `Recipes`, `Machines` i `Progress` są katalogami ScriptableObject. Kolejność pozycji odpowiada etapom produkcji i identyfikatorom zakupów. Zmiana kolejności wymaga migracji.
- Interfejs korzysta z IMGUI. `Paint` rysuje w skali ekranu ramki, tekst i ikony z `Resources/Ui`, a `Controls` zawiera wspólne tablice, karty, przyciski i klawisze w podpowiedziach. Ikony i tła powstają z kodu w `Tools/ui`: po zmianie uruchom `node Tools/ui/build.js`. Kolejność ikon odpowiada numerom urządzeń.
- `Ranch` w scenie Farma buduje świat, wiąże zasoby i obsługuje kamerę, sterowanie oraz HUD. `Yard` odpowiada za modele, ścieżki i animacje. Statyczne siatki są łączone według materiału. `PotatoPhysics` przypisuje każdej bulwie obiekt z Rigidbody i SphereCollider poza taśmą. Luźne sztuki mają aktywną fizykę, w czasie przenoszenia obiekty są kinematyczne. `Cargo` wyświetla paczki. Oba rodzaje modeli wracają do swoich pul.
- `Line` przechowuje taśmę jako listę rzędów (etap, liczba, jakość, smak, położenie) i przesuwa ją krokiem najwyżej 0,05 s. `Crank` liczy rytm korby bez silnika Unity. `Conveyor` i `LineMachines` rysują taśmę i maszyny z jednej puli modeli rzędów. `LineWork` łączy je ze sterowaniem i ekranem. `Foley` odtwarza krótkie odgłosy z Resources/Foley.
- `Staff` liczy pracę zatrudnionych osób, a `Crew` porusza ich postaciami. `Advisor` mierzy przepływ, wskazuje najsłabsze miejsce i wybiera polecane zakupy dla sklepu i planu pod Tabem (`FarmPlan`).
- `SaveGame` zapisuje stan w JSON z plikiem tymczasowym i kopią poprzedniej wersji. Po odtworzeniu świata pracownik ponownie wyznacza cel, a gracz wraca do widoku FPP.
- `SaveGame` ma trzy miejsca: `farma-v1.json`, `farma-v1-2.json` i `farma-v1-3.json`. Pierwsze zachowuje dawną nazwę, więc zapis sprzed 0.6.0 jest po prostu Farmą 1. Folder zależy od nazwy firmy i produktu w ustawieniach projektu, dlatego ich zmiana wymaga przeniesienia zapisów.
- `TitleScreen`, `Intro` i `Options` to osobne ekrany gracza, a `Cinema` prowadzi kamerę. W tym czasie postać stoi, a gra nie zapisuje stanu.
- `Lane` liczy kosze i porcje na taśmie z pola, a `LaneView` ją rysuje. `Keepsakes` i `Chronicle` zawierają pamiątki, osiągnięcia i statystyki, `Heirlooms` kryjówki i piwnicę, a okno kroniki jest w `Player/Chronicle`.
- Format 18 dodaje pozycje 72–74 (Franek, Zosia, Staszek) i miejsca dla siedmiu pracowników w listach stanowisk, postępu i zadań. Przerwa Mai (`rest`) znika z zapisu.
- Format 19 dodaje ładunki taczek rolników i dronów. Zegary i cele dronów znikają z zapisu. Dawny plon Mai jedzie dalej w taczce.
- Format 17 dodaje pozycję 71 (Magazyn towarów) i listę rodzajów towaru na końcu taśmy (`outMore`). Najstarszy rodzaj zostaje w polach `outCount`, `outGrades`, `outStage` i `outFlavor`, więc zawartość dawnej skrzyni przechodzi bez zmian. Reguły są w `Core/Depot`, a wygląd w `World/DepotView`.
- Format 16 zmienia szybkość silników. Silnik ze starszego zapisu dostaje trzy poziomy, więc pracuje tak samo szybko, a jego następny poziom kosztuje mniej niż wcześniej.
- Format 15 dodaje pozycję 70 (Taśma z pola), kosze, porcje na taśmie, pamiątki, piwnicę, osiągnięcia i statystyki. Zapis z formatu 14 zachowuje wszystko, a licznik zebranych ziemniaków zaczyna od znanej sprzedaży.
- Format 14 dodaje liczbę kupionych maszyn (`steps`), rodzaj towaru w skrzyni na końcu taśmy, licznik sprzedanego towaru i czas gry. Otwarta chipsownia ze starszych zapisów ma od razu sześć maszyn, a towar na taśmie i regale zostaje. Umyte i obrane ziemniaki z formatów 11–13 stają się towarem bez osobnych bulw.
- Format 13 dodaje pozycje 65–69 (Bartek, Olek, Kasia, Hania, Większe wiadro), stanowiska, postęp i liczbę zadań pracowników oraz dzienne płace. Zapis z formatu 12 zachowuje wszystko, a kampania wraca do pierwszego nowego kroku. Sklep nie chowa przy tym niczego, co gracz już odblokował.
- Format 12 dodaje pozycje 62–64 (Kierowca, Szybsze auto, Większy regał), ładunek i położenie auta oraz większe skrzynie na paczki. Zapis z formatu 11 zachowuje wszystko, a kampania wraca do pierwszego nowego kroku, którego jeszcze nie wykonano.
- Format 11 zastępuje sześć stanowisk jedną taśmą i dodaje pozycję 61, Szersza taśma. Przy migracji z formatu 10 maszyny stają się silnikami na tym samym poziomie, termostat pierwszym poziomem nowego. Towar ze stanowisk jest odkupowany, 1 zł za sztukę przed krojeniem i 5 zł później. Umyte i obrane ziemniaki stają się surowe, a chipsy w wiadrze i na regale paczkami.
- Format 10 dodaje siedem pozycji katalogu (54–60), loty pięciu zbieraczy, zegary pozostałych dronów, stonkę na grządkach, umowy i obierki. Zapis z formatu 9 zachowuje wszystko, a kampania wraca do pierwszego nowego kroku, którego jeszcze nie wykonano.
- Format 9 dodaje liczbę grządek, poziomy urządzeń i postęp kampanii. Zapisy z formatów 1–8 zachowują pola, zapasy i sprzęt, a wycofane ulepszenia są zwracane w gotówce. Numery grządek w polu zmieniły się na środek, lewa, prawa, ale uprawy zostają na swoich miejscach.
- `Campaign` zawiera kroki kampanii, a `Map` granice farmy wspólne dla zapisu, fizyki i świata.
- Format 8 dodał stan chipsowni, dziś garażu. Zapisy z formatów 1–7 mają ją otwartą i zachowują cały postęp.
- Format 7 dodaje poziomy rozwoju, przepisy, smak każdej partii, serię zamówień, złote ziemniaki, przychód farmy, tempo zarobku i godzinę zapisu. Przy migracji z formatu 6 sprzedane paczki zaliczają się do pierwszego zamówienia, a przychód farmy jest szacowany na 6 zł za paczkę.
- Format 7 zapisuje też plany czterech pól, odmiany już posadzonych ziemniaków, wzrost i tryby pracy. Zachowuje także zakupy, ustawienia, kolejność obsługi grządek, stan maszyn, nierozliczone sztuki z licznika prądu, zawartość obu komór i trzech skrzyń, ręce gracza, loty bulw oraz ładunki w transporcie.
- Przy wczytywaniu formatów 1–5 gra zachowuje dotychczasowe grządki. Dawne nasadzenia stają się Złotą. Format 1 otrzymuje identyfikatory całych bulw, nowsze zachowują zapisane numery. Zawartość starego prawego regału trafia do S1–S3. Partie z usuniętego regału B zajmują wolne skrzynie. Reszta pozostaje w zapisanej kolejce i pojawia się po zwolnieniu miejsca. Wskaźnik przy regale podaje liczbę oczekujących partii.
- Przy migracji z formatu 5 gra jednorazowo zwraca pieniądze za kupione pozycje 36–39 według starych cen. Podajnik z regału B kosztował 118 zł, suwnica buforowa 96 zł, scalacz partii 76 zł, a ramię wysyłkowe 132 zł. Pełny zwrot wynosi 422 zł. Nowe pozycje pod tymi identyfikatorami pozostają do kupienia. Kolejne wczytania nie powtarzają zwrotu.
- Zmiana rozmiaru buforów, liczby stanowisk albo działek wymaga nowej wersji formatu zapisu i testu migracji.

## Inspiracje projektowe

- [Potato Please](https://store.steampowered.com/app/5266240/Potato_Please/) pokazuje przejście od pracy z pojedynczą bulwą do większej skali. U nas zaczyna się od rzutu do wiadra, a kończy taśmą, która pakuje sama.
- [Find The Needle](https://store.steampowered.com/app/5160800/Find_The_Needle/) i [SHRED A BILLION](https://store.steampowered.com/app/5472080/SHRED_A_BILLION/) pokazują, jak dać długiej automatyzacji cel: coś ukrytego do odnalezienia i zamknięte drzwi na końcu. Planowane na 0.7.0.
- [Supermarket Simulator, aktualizacja Restockers](https://store.steampowered.com/news/app/2670630/view/4149576298034368620) pokazuje przydatność etykiet na półkach. Nad każdą skrzynią widać produkt i zajętość.
- [PlateUp!, Smart Grabber](https://wiki.plateupgame.com/appliances/SmartGrabber) pokazuje selektywny transport produktów. Na naszej linii każde połączenie ma z góry określony produkt i warunek odbioru.

## Kierunek rozwoju

Po ustabilizowaniu garażu kolejnym celem jest swobodne ustawianie urządzeń w hali. Następnie dochodzą własne mieszanki i projekt paczki, ziemniaki o różnej zawartości skrobi i kolejne role. Docelowy etap obejmuje wiele zakładów, niezależne zespoły i eksport. Szczegóły oraz granice obecnej wersji opisuje ROADMAP.md.
