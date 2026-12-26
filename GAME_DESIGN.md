# Potato Empire • projekt gry

## Obietnica dla gracza

Gracz ma zawsze coś do zrobienia, a każda czynność od razu daje widoczny i słyszalny skutek. Poznaje każdą pracę, zanim przekaże ją maszynie. Zaczyna od sprzedaży surowych ziemniaków. Potem otwiera garaż i odkupuje maszyny jedną po drugiej: najpierw sprzedaje umyte ziemniaki, później obrane, plasterki, chipsy, a na końcu paczki. Każdą nową maszyną najpierw sam kręci. W miarę rozwoju firmy obserwuje to samo przetwarzanie z boku, odbiera paczki i wybiera kolejne wąskie gardło do usunięcia. Pierwszym celem jest udana sprzedaż w ciągu kilku minut. Gracz może zautomatyzować cały cykl od sadzenia po wysyłkę, a mimo to jego własna praca zawsze się opłaca: podnosi ceny i łapie okazje.

Zasada prostoty: każda rzecz na farmie robi jedno, każdy skutek widać, a wyboru z jedną dobrą odpowiedzią nie ma w ogóle.

## Świat i pierwsza partia

Na początku masz jedno wielkie pole pełne ziemniaków, 5 zł, puste ręce, garaż zamknięty drewnianą bramą i stragan kupca. Kolejne pola kupujesz w całości, aż do dwudziestu. Bulwa, która leży na ziemi, ma identyfikator, jakość, położenie, obrót i prędkość. Ziemniaki w skrzyni, w rękach i na przyczepie są liczone jako partia: liczba sztuk i suma ocen.

### Ręce, wiadro, taczka, odkurzacz, traktor

Gracz ma dwa przyciski myszy i jeden klawisz (`Core/Vacuum`, `Player/Suction`, `Player/Interaction`, `Player/Driving`, `World/GearView`, `World/Tractor`, `World/VacuumView`).

| Przycisk | Działanie |
| --- | --- |
| Trzymany LPM | Zbiera: ziemniaki z pola i z ziemi oraz towar ze skrzyń. Na pustym miejscu pola sadzi, na maszynie kręci korbą |
| Trzymany PPM | Wrzuca to, co gracz niesie, w to, co jest pod celownikiem: skup, lej, skrzynię na plony, skrzynię na towary, kosz, auto kierowcy, tablicę MIASTO. Gdzie indziej ziemniaki lecą na farmę |
| E | Wszystko inne: kupuje to, co stoi pod celownikiem, albo jego następny poziom, otwiera, sprzedaje całą skrzynię, dzwoni, podnosi pamiątkę |

Jedno ulepszenie zmienia to, w czym gracz nosi ziemniaki. Każdy poziom widać w dłoniach.

| Poziom | Sprzęt | Mieści | Zbiera na sekundę | Szerokość pasa |
| ---: | --- | ---: | ---: | ---: |
| 0 | Ręce | 5 | 7 | 1,4 m |
| 1 | Wiadro | 20 | 14 | 1,7 m |
| 2, 3, 4 | Taczka | 100, 150, 220 | 40 | 2,6 m |
| 5, 6 | Odkurzacz | 400, 700 | 150 | 5 m |
| 7, 8, 9 | Traktor z przyczepą | 1500, 2600, 4000 | 900 | 9 m |

- **Zbieranie to spacer.** Gracz trzyma LPM i idzie, a wszystko w pasie przed nim znika z pola i wpada do ładunku. Pas widać na ziemi. Do 0.17.0 trzeba było celować w każdą część pola osobno, a na dużym polu to się dłużyło.
- **Sadzenie to jeden ruch.** Puste miejsce w pasie obsadza się samo, po 0,5 s, z odkurzaczem po 0,22 s, a z traktorem od razu. Nie ma kopania, podlewania ani nawożenia.
- **Traktor** stoi przy polu. **E** wsiada i wysiada, WASD prowadzi. Bez traktora gracz dalej ma w ręce odkurzacz, który napełnia tę samą przyczepę.
- **Zwinne ręce** przyspieszają zbieranie i sadzenie o 25% na poziom.
- Odkurzacz jest późną nagrodą. Na początku gry nie pasował: gracz miał od razu najlepsze narzędzie.
- Gracz niesie jeden rodzaj towaru naraz. Paczki o różnych smakach mają jedną cenę, więc mogą leżeć razem. Jakość partii to średnia ocen bulw zaokrąglona w dół.
- Pełny ładunek opuszcza ręce w około dwie sekundy, bez względu na wielkość. Sprzedaż idzie po jednej sztuce. Grosze poniżej złotówki czekają w `change`, więc nic nie przepada.
- Każda kolejna zebrana sztuka brzmi trochę wyżej od poprzedniej.
- Naciśnięty na maszynie LPM najpierw podnosi to, co potoczyło się pod taśmę, a potem kręci korbą.

### Okazje

Kopce z dzikimi ziemniakami zniknęły w 0.13.0. Graczowi się nie podobały, a wielkie pole samo daje dość do zbierania.

Okazje (`Core/Chances`) pojawiają się co 35–60 s, nigdy dwa razy z rzędu ta sama.

| Okazja | Zadanie | Nagroda |
| --- | --- | --- |
| Złoty uciekinier | Podejść i trzymać na nim LPM | 4 zł, 6 zł za każde pole i 16 s zarobku farmy |
| Olbrzym | Ciągnąć, aż wyskoczy | Jak wyżej, 22 s zarobku |
| Kret | Trafić trzy razy, gdy wystawi głowę | Jak uciekinier |
| Gorączka na skupie | Sprzedać jak najwięcej, zanim minie | Ceny razy trzy przy sprzedaży ręcznej, także pod E |

Nagrody rosną z zarobkiem farmy, więc opłacają się także pod koniec gry. **Dron strażnik** rusza na siedem ostatnich sekund okazji i przynosi 50% nagrody, a z każdym poziomem o 10 punktów więcej.

### Seria

Każda praca gracza dolewa do płomienia pod pieniędzmi (`Core/Zeal`). Pięć stopni podnosi wszystkie ceny na farmie o 10% każdy. Po 7 s bez pracy płomień gaśnie przez minutę. Dzięki temu praca gracza ma sens także wtedy, gdy farma działa sama.

### Od ziemniaka do paczki

Na starcie skup kupuje tylko surowe ziemniaki. Garaż otwiera się razem z myjką, a każda następna maszyna stoi przy swoim miejscu na taśmie jako skrzynia z ceną. Kupiona zjeżdża z góry na miejsce. Kolejność jest stała, a towar można sprzedawać po każdym kroku.

| Maszyna | Cena | Co sprzedajesz | Cena za sztukę / o jakości od 95 | Co dochodzi |
| --- | ---: | --- | ---: | --- |
| – | – | Ziemniaki | 1 / 1,50 zł | – |
| Myjka, razem z garażem | 190 zł | Umyte ziemniaki | 1,80 / 2,25 zł | Taśma i korba |
| Obieraczka | 250 zł | Obrane ziemniaki | 2,30 / 2,90 zł | Obierki dla rolnika |
| Krajalnica | 400 zł | Plasterki | 2,80 / 3,50 zł | – |
| Frytkownica | 600 zł | Chipsy bez soli | 3,50 / 4,40 zł | Olej 0,40 zł za sztukę |
| Solniczka | 800 zł | Solone chipsy | 4 / 5 zł | Sól 0,20 zł za sztukę, potem smaki |
| Pakowarka | 1 200 zł | Paczki chipsów | 5 / 7 zł | Folia 1 zł za paczkę, zamówienia, umowy z miastem |

Rząd mija puste miejsca bez zatrzymania i trafia do skrzyni na towary. Umyte, obrane i pokrojone ziemniaki leżą w skrzyni, w zbiorniku i na aucie kierowcy tak samo jak paczki. Zamówienia i miasto przyjmują tylko paczki.

Nowa farma po zdobyciu złotych ziemniaków też zaczyna od jednego pola.

### Kampania

Panel w lewym górnym rogu zawsze pokazuje jeden następny krok: co zrobić lub kupić, dlaczego warto, ile już uzbierano i gdzie to kupić. Pod nim widać czynność do wykonania w tej chwili, a żółta strzałka prowadzi na miejsce. Przy pierwszych krokach jest to najbliższy dojrzały kawałek pola, potem skup. Kampania ma 99 kroków w dziewięciu rozdziałach: Jedno wielkie pole (8), Drugie pole (7), Od ziemniaka do chipsa (20), Maszyny zamiast rąk (15), Pole bez rąk (10), Eskadra dronów (11), Duża farma (10), Imperium (8), Za starym płotem (10).

Obok kroku kampanii wisi druga karta: następne pole, z ceną i paskiem oszczędzania. Pole jest dużym celem, a kampania zawsze daje mniejszy, więc oszczędzanie na pole niczego nie blokuje. Kupno pola jest krokiem kampanii tylko dwa razy.

- Za każdy krok jest nagroda, przy zakupach 10% ceny.
- Krok wykonany wcześniej zalicza się od razu.
- Drzewko ulepszeń odsłania się razem z rozdziałami i zakupami. Cel kampanii można kupić zawsze, nawet jeśli należy do następnego rozdziału.
- Po ostatnim kroku panel pokazuje najtańszy zakup, jaki został.
- Starszy zapis zaczyna od pierwszego kroku, którego jeszcze nie wykonano.

### Ekran tytułowy i wstęp

Gra zaczyna się ekranem tytułowym. W tle kamera ogląda ostatnio zapisaną farmę, a przed pierwszą grą dużą, pracującą farmę pokazową (`Farm.Showcase`), której nikt nie zapisuje. Są trzy miejsca na farmy. **Kontynuuj** otwiera najnowszą, **Nowa gra** zajmuje pierwsze wolne miejsce i nigdy nie nadpisuje istniejącej. Usunięcie farmy wymaga potwierdzenia.

Nowa farma zaczyna się listem od dziadka Stefana: zostawił jedno wielkie pole i pięć złotych, a maszyny z garażu musiał kiedyś sprzedać. To tłumaczy, dlaczego gracz odkupuje je po kolei. Dopisek na końcu listu mówi o dwunastu pamiątkach i piwnicy. Po liście trzy krótkie ujęcia pokazują pole, skup i garaż. Esc pomija wstęp.

### Teren

Ogrodzony teren ma 133 × 160 m. Pola zajmują całe południe: cztery kolumny po pięć pól, z drogą pośrodku i alejkami między polami. Skup i garaż stoją tuż przy pierwszym polu, więc początek gry jest zwarty. Północ należy do hali, a obok niej leżą sad z alejką i młyn na zachodzie oraz staw z pomostem i las z polaną na wschodzie. Za halą jest plac ze studnią i wozem. Kierowca jeździ północną bramą.

Od drugiego pola wielka bulwa i kret w połowie przypadków pojawiają się w jednym z dziesięciu miejsc poza polami. Nagroda jest wtedy większa o połowę. Uciekinier zostaje na farmie, bo ucieka. Rolnicy chodzą tylko po części gospodarczej.

### Pamiątki i piwnica dziadka

To druga nić gry obok kampanii. Nagradza rozglądanie się po farmie i daje historii koniec.

- Osiem pamiątek jest ukrytych (kaszkiet, klucz trzynastka, zegarek, harmonijka, słoik nasion, podkowa, zdjęcie z babcią, proca). Zagadka w kronice mówi, gdzie szukać. Z bliska widać drobne błyski.
- Cztery trzeba zapracować: drugie pole, 3 rekordowe bulwy, 10 umów z miastem i 1000 sprzedanych paczek, liczone ze wszystkich farm w zapisie.
- Każda podnosi ceny towaru o 2% i ma krótki wpis dziadka. Zdobyte stoją na półkach nad drzwiami piwnicy.
- Komplet otwiera piwnicę. Gracz czyta drugi list, widzi podsumowanie farmy i dostaje pomnik ziemniaka oraz +20% do cen. Gra toczy się dalej.
- Nowa farma ze złotym ziemniakiem zachowuje pamiątki, piwnicę, osiągnięcia i sumy statystyk.

**Osiągnięcia** (24) nie dają premii, żeby nikt nie musiał ich robić. Karta z medalem pokazuje się tylko w grze, przy otwartym oknie czeka. Są gotowe do podpięcia pod osiągnięcia Steam: mają stałą kolejność i zapis bitowy.

## Wygląd

Farma wygląda jak film rysunkowy: grube, okrągłe kształty, czyste kolory i ciemny obrys. Wszystkie modele, znaki i ikony powstają z kodu.

- **Światło** ma dwa tony z wąskim przejściem, ostry połysk i ciepłe cienie. Trawa i ścieżki wyglądają jak wycięte z kolorowego papieru: czyste plamy, ostra krawędź i cień pod darnią.
- **Obrys** ma podobną grubość z bliska i z daleka, a na horyzoncie prawie znika, więc bliższe rzeczy odcinają się od tła.
- **Ręce** to grube rękawice robocze z czterema palcami. Prawa zawsze trzyma odkurzacz za uchwyt. Lewa pojawia się tylko wtedy, gdy kręci korbą albo coś naciska, więc nic nie zasłania widoku bez powodu.
- **Odkurzacz** ma szeroką trąbę i szklany zbiornik, w którym widać zawartość. Wciąganie rysuje biały wir, a trąba się trzęsie.
- **Postacie** mają duże głowy, wyraźne czapki i fryzury. Każdego poznaje się z daleka po kolorze i sylwetce.
- **Maszyny** stoją na wspólnej taśmie i mają po jednym dużym kształcie, który mówi, co robią: tunel z wodą i szczotkami, klatka z nożami, ostrze z kołem zamachowym, kadź z kominem, solniczka wielkości wiadra, rolka folii z prasą. Korba ma czerwony uchwyt i zawsze stoi z lewej.
- **Znaki** pokazują obrazek i liczbę. Napis zostaje tam, gdzie jest nazwą miejsca: SKUP, TOWARY, MIASTO.
- **Ekran** ma pieniądze, cel i jedną podpowiedź przy celowniku. Reszta jest pod **Tab** i **Q**.

## Pole i narzędzia

### Działki

Wielkie pole ma 28 na 18 metrów, pięć razy więcej niż do 0.17.0, i kupuje się je w całości: przy tabliczce z plusem na drodze albo pod Q w miejscu Pole. Składa się z 24 części, które rosną osobno i stykają się ze sobą, a każda część z czterech ćwiartek, które gracz zbiera po kolei. Nowe pole jest od razu dojrzałe. Drugie kosztuje 450 zł, każde do szóstego 3,6 raza więcej od poprzedniego, a dalsze, za starym płotem, 1,5 raza więcej. Razem jest dwadzieścia pól w czterech kolumnach (`FieldLayout`).

**Poziomy pola.** Każde pole ma pięć własnych poziomów (`Fields.fieldLevels`), a każdy dodaje połowę początkowego plonu, więc na piątym pole rodzi 3,5 raza więcej. Poziom kupuje się klawiszem **E** przy tabliczce pola albo na mapie pól pod **Q** w miejscu Pole. Na mapie widać wszystkie pola naraz: kolor mówi o poziomie, a kliknięcie kupuje następny. Pierwszy poziom kosztuje połowę ceny pola (na pierwszym polu 112 zł), każdy następny 2,3 raza więcej.

Do 0.11.0 gracz wybierał na każdym polu odmianę ziemniaka i tryb pracy. Prawie każdy zostawał przy pierwszej odmianie, a pole w trybie ręcznym wyglądało jak zepsute, dlatego 0.12.0 usuwa oba wybory.

| Jedna część pola | Na początku |
| --- | --- |
| Plon | 14 sztuk o jakości 100, całe pole 336 |
| Czas wzrostu | 130 s |
| Sadzeniak | 1 zł, a bez pieniędzy za darmo |

**Każde pole podnosi ceny całego towaru o 2,5%** (`Growth.FieldFactor`). Dzięki temu nowe pole pomaga także wtedy, gdy w danej chwili hamuje linia, a nie zbiory.

**Złota ziemia.** Pola od siódmego do dwudziestego zawsze rodzą złote ziemniaki (`Fields.GoldenSoil`), czyli dwa razy więcej. Mają złote ramy, żółte kwiaty i złote bulwy, a tabliczka i cel nazywają je „Złote pole”.

**Żyzna gleba** dodaje cztery ziemniaki z każdej części wszystkich pól na poziom, najwyżej dziesięć poziomów. **Zraszacze** i **szklarnia** skracają wzrost.

Stan pola widać z daleka bez napisów (`World/Crop`): trawa i chwasty, sadzonki, dwa rozmiary krzaków i wielkie krzaki z ziemniakami wystającymi z ziemi. Podczas zbioru krzaki znikają ćwiartka po ćwiartce, więc widać pas, którym gracz przeszedł. Dalekie pola mają prostsze modele.

### Więcej z tego samego pola

Cztery ulepszenia działają każde inaczej, żeby nie zlewały się ze sobą (`Boosts`).

| Ulepszenie | Co widać na farmie | Działanie | Rozdział |
| --- | --- | --- | ---: |
| Dzwon na polu | Dzwon na słupie przy alejce, a nad nim znaczek, gdy jest gotowy | Gracz dzwoni klawiszem **E** przy dzwonie. Uprawy rosną, a rolnicy pracują dwa razy szybciej przez 15–50 s. Potem minuta przerwy | 4 |
| Cieńsze plasterki | Więcej sztuk w skrzyni na towary | 10% więcej towaru na poziom, od plasterków aż po paczki | 4 |
| Podwójny plon | Złota rama i iskry na części pola | Losowana przy sadzeniu: 5% na poziom, najwyżej 45%. Ta część daje dwa razy więcej | 5 |
| Ule | Trzy ule i pszczoły lecące na pole | Kończą wzrost na polu, na którym najwięcej zostało do zbioru | 6 |

Dzwon wymaga co najmniej jednego rolnika.

### Praca ręczna

Trzymany LPM zbiera i sadzi w pasie w poprzek drogi gracza. Najpierw znikają najbliższe ćwiartki. Szerokość pasa zależy od sprzętu, od 1,4 m w rękach do 9 m na traktorze. Zebrane ziemniaki lecą prosto w ręce, do wiadra, na taczkę, do trąby albo na przyczepę. Gdy nie ma miejsca lub gracz niesie inny towar, gra mówi dlaczego. Bez pieniędzy gracz sadzi za darmo, więc nigdy nie utknie.

## Taśma

Produkcja to jedna taśma w garażu: lej po lewej, od jednej do sześciu maszyn, skrzynia na towary po prawej. Gracz wsypuje surowe ziemniaki, a one jadą rzędami i zatrzymują się przed maszyną, która ich jeszcze nie obrobiła. Nic nie trzeba nosić między maszynami. Na taśmie widać każdą sztukę: brudną, umytą, obraną, plastry, chipsy i paczkę.

### Korba

Każda maszyna zaczyna z korbą: kołem z czerwonym uchwytem po lewej stronie. Trzymany LPM kręci nią tak długo, jak chce gracz. Lewa ręka trzyma uchwyt i idzie za nim.

| Chwila | Czas jednego obrotu |
| --- | --- |
| Początek | 0,7 s, a pierwszy obrót jest krótszy, żeby skutek było widać od razu |
| Po czterech sekundach | 0,26 s |
| Po puszczeniu | Koło traci pęd w pół sekundy |

Jeden obrót przepuszcza jeden rząd. **Sprawne ręce** dodają jeden rząd na obrót za poziom. Do 0.11.0 korba miała wskaźnik, zielone pole i serię trafień. Dla nowego gracza był to drugi, niewyjaśniony system obok odkurzacza, więc został sam ruch, który przyspiesza.

### Silniki

**Silnik** kręci maszyną zamiast gracza i ma dziesięć poziomów. Każdy przyspiesza tylko tę jedną maszynę, na wszystkich taśmach, o 20%. Bazowe czasy na jeden rząd: myjka 0,9 s, obieraczka 1 s, krajalnica 0,75 s, frytkownica 1,3 s, solniczka 0,7 s, pakowarka 1 s. Silnik na pierwszym poziomie ma 40% tej szybkości.

Do 0.13.1 większość poziomów silników nic nie dawała, bo liczy się tylko najwolniejsza maszyna, więc 0.14.0 zostawiła jedną wspólną Linię. Graczowi brakowało ulepszania pojedynczej maszyny, dlatego poziomy wróciły z trzema zmianami:

- Ekran pokazuje szybkość wszystkich sześciu maszyn obok siebie, najwolniejszą na czerwono, i mówi, ile da jej ulepszenie całej hali.
- **Komplet**: gdy wszystkie maszyny mają poziom 4, 7 albo 10, cała hala przyspiesza na stałe o 15%. Kampania prowadzi do każdego z trzech kompletów.
- Każdy poziom liczy się do gwiazdek miejsca, a gwiazdka podnosi wszystkie ceny o 2%.

**Linia** robi jedną rzecz: dokłada ziemniaki do każdego rzędu, na każdej taśmie. W rzędzie jedzie 2 × 1,18^poziom + 0,45 × poziom sztuk, od 2 do 48. Na taśmie widać najwyżej sześć sztuk w rzędzie, a liczbę podaje karta. Lej rośnie razem z rzędem i z poziomami maszyn. Od trzeciego poziomu maszyna dostaje koronę.

Najwolniejsza maszyna wyznacza tempo. Zator rośnie do tyłu, dlatego gra zawsze wskazuje maszynę najbliżej paczek, przed którą czeka kolejka: pięć rzędów przy silniku albo piętnaście przy korbie.

Klawisz **E** przy maszynie kupuje najpierw jej silnik, a potem jej następny poziom. To samo jest pod Q w miejscu Taśma. Kampania proponuje silnik od razu po każdej maszynie. Korba działa także przy maszynie z silnikiem i dodaje swoje rzędy do jego pracy.

**Miejsce przed maszyną.** Gdy maszyna albo ta przed nią działa na korbę, rzędy układają się w stos i mieści się ich 20, czyli cały lej. Gracz obrabia całą porcję na jednej maszynie i przechodzi do następnej. Między dwoma silnikami rzędy jadą w zwykłych odstępach. Przy pełnym miejscu karta maszyny mówi, którą korbą zakręcić.

### Pięć taśm

Taśma numer 1 powstaje maszyna po maszynie. Gdy ma sześć silników, można kupić następną: 60 000 zł, potem × 3,8, razem do pięciu. Kupuje się ją w całości, z maszynami i silnikami, przy tablicy w hali albo pod Q.

Hala za garażem ma 22 m szerokości i zawsze jedno wolne przęsło. Na jego podłodze jest obrys następnej taśmy i tablica z ceną. Po zakupie taśma zjeżdża z góry na obrys, a hala rośnie o 6,2 m, razem do 25 m. Wzdłuż obu ścian biegną przejścia o szerokości 2,5 m, z bramami z przodu i z tyłu, więc każdą taśmę da się obejść z obu stron. Podajniki są pod dachem i niczego nie zagradzają. Kładek nad taśmami nie ma: maszyny mają ponad dwa metry, a szerokie przejście jest szybsze niż wchodzenie po schodach.

- Wszystkie taśmy jadą równo. Reguły trzymają jedną listę rzędów, a liczba ziemniaków w rzędzie to rząd jednej taśmy razy liczba taśm. Prędkość, rozpęd i najwolniejsza maszyna są więc wspólne i nie trzeba pilnować pięciu osobnych kolejek.
- Lej jest jeden. Podajnik pod dachem rozwozi ziemniaki do małych lejów przy taśmach.
- Skrzynia na towary jest jedna. Wspólna taśma pod dachem zwozi do niej towar.
- Wszystkie taśmy robią to samo, czyli chipsy ze wszystkich znanych smaków.
- Ładunki kierowcy, drona dostawczego, Bartka i Hani, nadwyżka oraz umowy rosną z wielkością rzędu. Do 0.15.1 były stałe, więc przy rozwiniętej farmie prawie wszystko sprzedawał kurier, a inni nie mieli znaczenia.

### Rozpęd i rekordowa bulwa

**Rozpęd** rośnie przez 45 s, dopóki paczki spadają bez przerw dłuższych niż 4 s, i przyspiesza całą linię najwyżej o 30%. Po zatrzymaniu znika w 12 s. Pokazuje go zegar na ścianie.

Co 45. rząd wiezie **rekordową bulwę**. Kliknięta daje premię równą wartości czterech rzędów najlepszych paczek. Nieklikniętej nic nie zabiera: rząd daje zwykłe paczki.

### Skrzynia na towary

Na końcu taśmy stoi jedna długa skrzynia **TOWARY**. Mieści 250 sztuk, na pierwszym poziomie 729, a na dwunastym 39 000. Przyjmuje każdy rodzaj towaru, każdy smak i surowe ziemniaki naraz, więc nowa maszyna ani zmiana smaku nie zatrzymują taśmy. Taśma staje dopiero, gdy skrzynia jest pełna.

Z tej jednej skrzyni bierze każdy: gracz, kierowca, kurier, dron dostawczy i sprzedawczyni. Najpierw wychodzi najstarszy rodzaj. Paczki na jeden lot czekają na drona dostawczego.

| Klawisz | Działanie |
| --- | --- |
| LPM / PPM | Wciąga towar do zbiornika / wrzuca go z powrotem |
| E | Otwiera listę, a w niej następny poziom |

**Lista** pokazuje każdy rodzaj towaru: obrazek, nazwę, liczbę sztuk, średnią jakość i przycisk **Weź**. Bierze tyle, ile zmieści się w zbiorniku. Pod listą jest przycisk **Włóż wszystko** i powiększenie skrzyni.

Rodzaje leżą obok siebie na kupce, a każdy zajmuje miejsce zgodne ze swoją liczbą. Wieko pokazuje zapas i pasek zapełnienia, a lampka świeci na zielono, od 80% na żółto, a przy pełnej skrzyni na czerwono. Każdy poziom wydłuża skrzynię.

## Taśma z pola

Druga taśma w grze wiezie plon z pól do skrzyni na plony. Biegnie na słupach nad drogą między polami, na wysokości 2,6 m, więc nikt jej nie obchodzi. Pola z zewnętrznych kolumn mają dłuższe odnogi. Przy każdym podłączonym polu stoi kosz na 8000 sztuk z otwartym podnośnikiem.

| Zasada | Wartość |
| --- | --- |
| Podłączone pola | 2 na pierwszym poziomie, potem po jednym, do 20 |
| Porcja | Od 20 ziemniaków, z pełnego kosza więcej, najwyżej 2500. Odstęp co najmniej 0,6 m. Kosz dosypuje też do porcji, która go mija, więc dalekie pola nie blokują bliskich |
| Szybkość | 2,4 m/s |
| Pełna skrzynia na plony | Nadmiar idzie od razu do skupu, taśma jedzie dalej |

Do kosza wsypują gracz (PPM), rolnicy i drony. Dron leci do najbliższego kosza, więc z koszem przy polu robi krótszy kurs. Ziemniaki na taśmie są liczone jako sztuki z sumą jakości. Następny poziom czeka, aż gracz kupi kolejne pole, żeby nie dało się zapłacić za nic.

## Skrzynia na plony

Przy polu stoi jedna szeroka skrzynia na 1000 surowych ziemniaków. Osiem poziomów powiększa ją do 2000, 3500, 6000, 9500, 14 000, 21 000, 30 000 i 40 000. **PPM** wsypuje tylko tyle sztuk, ile się zmieści, a **LPM** je zabiera. **E** kupuje następny poziom. Podajnik do leja bierze z niej sam. Skrzynia pamięta liczbę sztuk i sumę ich ocen. Widoczna jest górna warstwa. Cały zapas trafia do zapisu.

Do 0.8.1 plony miały dwie komory, a towar leżał w stojaku na końcu taśmy i w trzech skrzyniach na regale. Gracz nie wiedział, czemu jest ich kilka, dlatego od 0.9.0 każdy rodzaj zapasu ma jedno miejsce.

W skupie **PPM** sprzedaje to, co gracz niesie, a **E** wszystko ze skrzyni na towary. Każda partia ma własną cenę zależną od jakości. Każda droga sprzedaży zalicza paczki do jednej serii zamówień.

## Finanse

| Pozycja | Kwota |
| --- | ---: |
| Kapitał początkowy | 5 zł |
| Sadzeniaki na jedną część pola | 1 zł |
| Surowy ziemniak / o jakości od 95 | 1 zł / 1,50 zł |
| Drugie wielkie pole | 450 zł |
| Garaż z myjką / pięć następnych maszyn | 190 zł / razem 3 250 zł |
| Bazowa cena paczki | 5 zł |
| Olej / sól za każdą paczkę | 0,40 zł / 0,20 zł |
| Folia za każdą paczkę | 1 zł |
| Prąd za każde 10 sztuk obrobionych przez silnik | 1 zł |
| Maja za zbiór z jednej części pola | 1 zł |
| Pierwsze zamówienie na 12 paczek | 18 zł |

Doba trwa osiem minut i zaczyna się o 7 rano. Ceny nie zależą od dnia. Jakość od 95 dodaje 2 zł, od 80 dodaje 1 zł, od 60 nie zmienia ceny, niższa odejmuje 3 zł. Wartość surowych ziemniaków zaokrągla się w dół dla całej partii.

Prąd kosztuje tylko wtedy, gdy rząd przepuści maszyna z silnikiem. Praca korbą jest darmowa. Licznik jest wspólny dla całej linii i przechodzi na następną dobę.

Pięć ziemniaków daje na surowo 7 zł, a jako paczki 35 zł. Materiały na te paczki kosztują 8 zł.

### Tempo

Symulacja gry na kodzie 0.18.0:

| Minuta | Zarobek na minutę |
| ---: | ---: |
| 10 | 1 500 zł |
| 20 | 11 100 zł |
| 30 | 30 500 zł |
| 40 | 59 000 zł |
| 60 | 292 000 zł |
| 90 | 1 mln zł |
| 120 | 4,5 mln zł |
| 150 | 10,5 mln zł |

Pierwszy komplet maszyn jest w 25. minucie, drugi w 76., trzeci w 154. Druga taśma w 45., trzecia w 65., czwarta w 105., piąta w 152. Traktor w 74., pole 20 w 171. Gracz kupuje coś najrzadziej co 2,6 minuty.

**Zasada cen.** Zakupy za kilkaset złotych są na początek i zostały tanie. Droższe kosztują tyle, żeby nie dało się ich kupić hurtem w kilka minut, a każdy następny poziom drożeje szybciej niż rośnie zarobek. Od 5 milionów ceny długich list rosną wolniej (`Farm.PriceOn`), tak że ostatni poziom kosztuje najwyżej 1,2 miliarda, a każdy i tak jest droższy od poprzedniego.

Próba prawdziwym sterowaniem (mysz, klawisze Q i E, ekran ulepszeń) przez 8 minut: garaż z myjką i drugie pole przed 6. minutą, cztery z sześciu maszyn po 8. Liczby są orientacyjne, bo żadna próba nie zna ruchów prawdziwego gracza.

## Rozwój długoterminowy

Po zakupie wszystkich urządzeń gracz nadal ma na co wydawać pieniądze. Wartości poziomów i smaków są w `Progress.asset`.

### Zamówienia

Zamówienie numer n (od zera) wymaga 12 + 6n paczek i daje 18 + 12n + n² zł. Od dziewiętnastego wielkość i nagroda stoją na 120 paczkach i 558 zł, żeby nagrody nie wyprzedziły cen. Liczy się każda sprzedaż paczek. Duża wysyłka może zamknąć kilka zamówień naraz, a nadwyżka przechodzi na kolejne.

### Ulepszenia z poziomami

Każdy poziom kosztuje więcej od poprzedniego: cena pierwszego poziomu razy wzrost za każdy kupiony. Pełna lista jest w [tabeli ulepszeń](#ulepszenia-w-wersji-0180).

### Smaki

| Smak | Przepis | O ile drożeje każda paczka | Przyprawy na każde 5 paczek |
| --- | ---: | ---: | ---: |
| Solone | 0 zł | – | 1 zł |
| Papryka | 28 000 zł | +1 zł | +1 zł |
| Ser i cebula | 340 000 zł | +1 zł | +1 zł |
| Ostre chilli | 2 100 000 zł | +2 zł | +2 zł |
| Trufla | 6 700 000 zł | +3 zł | +4 zł |

Przepis kupuje się raz i działa od razu na wszystkie paczki. Solniczka używa znanych smaków po kolei, więc skrzynia zapełnia się torebkami w różnych kolorach. Z kompletem paczka jest droższa o 7 zł, zanim podniosą ją Marka i pola. Do 0.11.0 gracz wybierał smak i śledził modę dnia, a najdroższy smak i tak był zawsze najlepszy.

### Zarobek przy wyłączonej grze

Gra mierzy tempo zarobku ze sprzedaży bez udziału gracza, po odjęciu kosztów i z pominięciem inwestycji. Po co najmniej minucie przerwy wypłaca 10% tego tempa, najwyżej za 2 godziny. Potrzebny jest działający kierowca, kurier, sprzedawczyni albo skup nadwyżek. Wypłata następuje raz, przy uruchomieniu gry. F9 jej nie powtarza.

### Złote ziemniaki

Liczba złotych ziemniaków do zdobycia to pierwiastek trzeciego stopnia z przychodu farmy podzielonego przez 250 000, zaokrąglony w dół. Dawny wzór dawał ich 145 po trzech godzinach, więc druga farma nie miała żadnego początku. Każdy daje na stałe +10% do cen i nagród oraz 50 zł na start nowej farmy. Nowa farma zeruje urządzenia, poziomy, przepisy, zapasy, maszyny przy taśmie i serię zamówień. Pamiątki, piwnica i kronika zostają.

## Automatyzacja

Farma pracuje także wtedy, gdy ekran ulepszeń lub menu jest otwarte. Zatrzymuje ją tylko pauza: klawisz **P** albo przycisk na górnym pasku i w menu.

### Ekran ulepszeń

Do 0.10.0 sklep był listą działów, a od 0.11.0 drzewkiem kółek. Drzewko łatwo było zrozumieć, ale trudno się w nim odnaleźć. Od 0.17.0 układ ekranu jest układem farmy (`Player/UpgradePages`, `Player/UpgradeCard`, `Player/LinePage`). Otwiera go **Q** z każdego miejsca.

- Pasek na górze to droga ziemniaka: **Pole → Plony → Taśma → Sprzedaż → Cena**, a obok pomocnicy: **Ty, Ludzie, Drony**. Każde miejsce ma jedną liczbę na żywo, cztery gwiazdki i zieloną liczbę zakupów, na które gracza stać. Miejsce, które hamuje farmę, ma czerwoną ramkę i napis **Hamuje**.
- Pod paskiem są ulepszenia tylko wybranego miejsca, zawsze w tej samej kolejności. Z zablokowanych widać jedno, najbliższe.
- Karta: obrazek w pierścieniu poziomów, jedno zdanie, liczba „teraz → po zakupie”, najbliższy próg i cena. Cała karta jest przyciskiem, a przytrzymanie kupuje dalej, coraz szybciej.
- Ekran otwiera się na celu kampanii, jeśli gracza na niego stać, potem na miejscu, które hamuje farmę, a w innym razie na ostatnio oglądanym.
- Klawisze 1–8, A i D, strzałki oraz kółko myszy zmieniają miejsce.
- **Taśma** pokazuje sześć maszyn nad jadącą taśmą: szybkość każdej, pasek do porównania, poziom z progami kompletów i cenę. Kreska na paskach to obecne tempo całej hali.
- **Gwiazdki**: 25, 50, 75 i 100% wszystkich poziomów miejsca. Każda z 32 podnosi wszystkie ceny o 2%.
- Pozostałe zakładki to Miasto i Od nowa. Pojawiają się, gdy są potrzebne.
- To samo można kupić na farmie klawiszem **E**, stojąc przy maszynie, skrzyni, koszu, leju albo aucie.

Trzy polecane zakupy są na planie pod Tabem: krok kampanii, najtańszy zakup, który pomaga najsłabszemu miejscu farmy (przy taśmie jest to najwolniejsza maszyna), i najtańsze ulepszenie posiadanego sprzętu.

### Połączone ulepszenia

Zasada: jedna rzecz na farmie to jeden zakup. Część nie ma własnej ceny i dochodzi razem z poziomami całości (`Bundles`).

| Kupujesz | Dostajesz też | Od poziomu |
| --- | --- | ---: |
| Kierowca | Szybsze auto, +15% na poziom | 2 |
| Drony zbieracze | Kolejny dron co dwa poziomy, razem pięć | 2 |
| Zraszacze | Szklarnia, +10% na poziom | 8 |
| Kurier | Wysyłka na paletach, +10 zł za każde 20 paczek na poziom | 5 |
| Marka | Certyfikat jakości, +1 zł co cztery poziomy | 12 |
| Zaufanie klientów | Zaufanie miasta, +10% na poziom | 5 |

### Najsłabsze miejsce i plan pod Tabem

Gra mierzy w krokach po 5 s, ile ziemniaków wykopano, ile paczek spadło z taśmy i ile towaru sprzedano w ostatniej minucie. Najsłabsze miejsce zmienia się dopiero po 3 s, żeby plan nie migał.

| Miejsce | Kiedy hamuje farmę |
| --- | --- |
| Towary i sprzedaż | Skrzynia na towary jest pełna. Przed otwarciem garażu: skrzynia na plony jest pełna |
| Taśma | Przed maszyną stoi zator albo skrzynia na plony jest pełna |
| Lej | Jest pusty, choć w skrzyni na plony leżą ziemniaki |
| Pole | Lej i skrzynia na plony są puste |

Plan pokazuje pięć miejsc, a z taśmą z pola sześć, z tempem, zapełnieniem i liczbą osób, taśmę na żywo, rozpęd, stan każdego pracownika i urządzenia oraz trzy zakupy na klawiszach 1, 2 i 3.

### Pracownicy

Okno to zakładka **Ludzie** pod **Q**. Maja zawsze pracuje na polu, kierowca zawsze jeździ. Siedmioro pozostałych gracz przydziela do jednej z czterech prac.

| Praca | Czas zadania | Co robi |
| --- | ---: | --- |
| Pole | 8 s | Zbiór, a zaraz po nim sadzenie. Plon trafia do kosza albo skrzyni na plony, a gdy są pełne, prosto do skupu |
| Taśma | 10 s | Pomaga maszynie z zatorem, potem maszynie bez silnika, potem najwolniejszej. Bez silnika przepuszcza rzędy jak korba. Gdy są wszystkie silniki, przyspiesza całą halę |
| Noszenie | 7 s | Robi pierwszą z prac, której nie wykonuje maszyna: dosypuje do leja po 10, sprzedaje po 10 ziemniaków, gdy skrzynia na plony jest pełna w ponad 80% (bez nadwyżki do skupu), zbiera do 10 rozsypanych ziemniaków (bez drona) |
| Stoisko | 10 s | Sprzedaje po 10 sztuk towaru ze skrzyni o 10% drożej, a bez towaru nadmiar ziemniaków ponad 60 |

Porcje po 10 sztuk rosną razem z rzędem na wszystkich taśmach. Podane czasy dotyczą pierwszego poziomu. Każdy poziom szkolenia dodaje 20% szybkości, a ulubiona praca przyspiesza o połowę. Skończone zadanie kosztuje 1 zł. Przy pustej kasie zbiór i sprzedaż idą dalej bez wypłaty, więc farma nie staje, a płace nie robią długu. Kto przez 3 sekundy nie ma pracy na swoim stanowisku, pomaga na polu, kończy zaczętą część pola i wraca. Rolnicy bez zadania obchodzą części pola. Pracownicy omijają części pola, przy których jest gracz, Maja lub inny pracownik. Postacie na farmie pokazują pracę, a o jej wyniku decydują zegary w `Staff`.

### Od pola do garażu

Na polach pracują tylko ludzie. Do 0.8.1 robiły to też sadzarka, dozownik i kopaczka, więc trzy systemy wchodziły sobie w drogę. Od 0.9.0 to **Narzędzia rolników**, które każdy rolnik ma przy taczce.

| Poziom narzędzi | Co daje |
| --- | --- |
| Każdy, razem 12 | +20% szybkości pracy na polu dla wszystkich rolników |
| 3 | Rolnik dostaje mały traktor z przyczepą i obrabia trzy części pola naraz |
| 6 | Rolnik dostaje duży traktor i obrabia cały pas w poprzek pola, sześć części naraz |

Podział pracy jest stały: rolnik zbiera i sadzi, zraszacze przyspieszają wzrost, dron zbiera to, co leży na ziemi, taśma z pola wozi. Raz na trzydzieści wykopanych ziemniaków rolnik jeden przeoczy: dostajesz go dodatkowo, leży na polu. Dron po niego przyleci, a bez drona zabierze go rolnik. Rolnicy czekają ze zbiorem tylko wtedy, gdy na ziemi leży za dużo ziemniaków: 40, a z każdym dronem o 10 więcej.

Maja wybiera część pola według tej samej kolejności co inni rolnicy: zbiór, potem sadzenie. Zostaje przy niej, dopóki jest tam coś do zrobienia, i nie zawraca w pół drogi. Omija części pola zajęte przez gracza i innych rolników. Po zbiorze od razu sadzi na tej samej części pola, a plon wozi w **taczce**, potem na przyczepie. Taczka mieści plon z sześciu części pola, mały traktor z dwunastu, a duży z dwudziestu jeden. Rozładować się jedzie dopiero z pełnym ładunkiem albo wtedy, gdy nie ma już nic do zrobienia. Jeśli jakaś część pola dojrzeje w ciągu 5 sekund, czeka na nią. Cel wybiera sama: kosz przy polu, potem lej, dopóki nie ma podajnika, potem skrzynia na plony. Gdy wszędzie jest pełno, sprzedaje ładunek w skupie. Pozostali rolnicy robią to samo i mają własne taczki. Dopóki nie działa żaden dron zbieracz, rolnicy zabierają też ziemniaki leżące przy polach. Każda dostawa zwiększa tempo pracy i ruchu Mai o 10 punktów procentowych, maksymalnie o 60%. Od 0.8.0 nie robi przerw po dostawach.

### Linia i wysyłka

Zasady maszyn opisuje sekcja [Taśma](#taśma). **Podajnik do leja** co chwilę dosypuje ziemniaki ze skrzyni na plony, a każdy z 14 poziomów robi to o 20% częściej. **Tab** pokazuje taśmę na żywo i tempo każdej maszyny.

Kurier rozpoczyna odliczanie po pojawieniu się towaru w skrzyni i zabiera wszystko naraz. Ręczna wysyłka zeruje odliczanie. Przy 41 paczkach i piątym poziomie kuriera premia należy się za dwie pełne dwudziestki. Sprzedaż surowych ziemniaków nie wlicza się do zamówień.

### Sprzedawcy

Cztery urządzenia i osoby sprzedają bez udziału gracza. Każde ma inne zadanie, dlatego nie trzeba wybierać, kto co bierze.

| Kto | Co sprzedaje | Cena | Tempo | Ograniczenie |
| --- | --- | --- | --- | --- |
| **Kierowca** | Wszystko ze skrzyni na towary i ziemniaki ze skrzyni na plony | O 20% wyższa | Kurs do miasta trwa 40 s, z każdym poziomem krócej | Mieści 20 sztuk, z każdym poziomem o 10 więcej |
| **Kurier** | Wszystko ze skrzyni na towary naraz | Zwykła, od piątego poziomu z premią | Co 30 s | Nie bierze plonów z pola |
| **Nadwyżka do skupu** | Tylko surowe ziemniaki | Zwykła | Co 12 s | 10 sztuk na poziom |
| **Dron dostawczy** | Paczki na umowy z miastem | Według umowy | Co 10 s | Nie sprzedaje niczego poza umowami |

**Kierowca** jest pierwszą automatyczną sprzedażą w kampanii i jedyną, która łączy ziemniaki z paczkami. Ładuje towar przed ziemniakami, po jednym rodzaju naraz. Rusza z pełnym autem albo po 12 s postoju z ładunkiem. Cena liczy się przy załadunku, a pieniądze przychodzą w połowie kursu. Rozpoczęty kurs zawsze się kończy, także w czasie przerwy. Gracz może dorzucić towar prosto na pakę. Po otwarciu garażu zostawia 60 ziemniaków dla taśmy, a gdy działa dron dostawczy, także paczki na jeden jego lot. Sprzedaż paczek zalicza się do zamówień i palet.

### Drony

Wszystkie drony startują z pomostu **DRONY** przy skrzyni na plony.

| Dron | Co robi |
| --- | --- |
| Zbieracz | Zabiera do najbliższego kosza albo skrzyni na plony ziemniaki rozsypane na polach i w całym obejściu. Omija część pola, przy której pracuje gracz, i wnętrze garażu. Dolatuje na miejsce, zabiera wszystko w promieniu ponad dwóch metrów, zagląda po drodze do następnych i dopiero wtedy wraca z ładunkiem. Pierwszy poziom unosi 4 sztuki, każdy następny o 2 więcej i leci o 5% szybciej. Zbiera też ziemniaki leżące na innych ziemniakach. Przy pełnej skrzyni oddaje ładunek w skupie, więc nic nie zostaje na ziemi. Co drugi poziom dochodzi kolejny dron, najwyżej pięć naraz. Dwa drony nigdy nie lecą w to samo miejsce. |
| Strażnik | Łapie okazję, na którą gracz nie zdążył, i przynosi od 50% do 100% nagrody. Bez pracy patroluje pola. |
| Dostawczy | Co 10 s zabiera ze skrzyni na towary 3 paczki na poziom i wiezie je pierwszemu klientowi z umową. |

Każde pole przyspiesza zbieracze o 20%, więc większa farma nie potrzebuje osobnych ulepszeń szybkości.

### Umowy z miastem

Na tablicy **MIASTO** i na zakładce **Miasto** są zawsze trzy oferty. Każdy klient weźmie paczki o dowolnym smaku.

- Zapłata to zwykła cena paczki z premiami, powiększona o 40%, 50% albo 60%. Im większa oferta, tym większa dopłata. Każdy poziom **Zaufania klientów** od piątego dodaje 10 punktów.
- Najmniejsza oferta zaczyna się od 6 paczek i rośnie o 2 z każdą wykonaną umową, do 60. Druga jest o połowę większa, trzecia dwa razy większa.
- Pieniądze przychodzą po całej dostawie. Jakość paczek nie ma znaczenia, więc umowy przyjmą też słabsze partie.
- Paczki z umów liczą się również do zwykłego zamówienia.
- Wystrzelone w tablicę paczki idą do pierwszej otwartej umowy.

### Obierki

Każdy obrany ziemniak zostawia jedną obierkę w beczce obok leja. Beczka mieści 500 sztuk i po zapełnieniu nie zatrzymuje pracy. Rolnik ze wsi zabiera je sam co 6 s i płaci 2 zł za każde 10 obierek. Gracz niczego przy nich nie robi.

## Ulepszenia w wersji 0.18.0

| Miejsce | Zakup | Pierwszy poziom | Wzrost ceny | Poziomy | Działanie |
| --- | --- | ---: | ---: | ---: | --- |
| Pole | Nowe wielkie pole | 450 zł | ×3,6, od siódmego pola ×1,5 | 20 | Całe pole naraz, od razu pełne. Każde podnosi ceny o 2,5%, a od siódmego rodzi złote ziemniaki. |
| Pole | Poziom jednego pola | 112 zł, potem połowa ceny pola | ×2,3 | 5 na każdym polu | To pole rodzi o połowę więcej niż na początku. |
| Pole | Żyzna gleba | 140 zł | ×5 | 10 | Każdy poziom: cztery ziemniaki więcej z każdej części wszystkich pól. |
| Pole | Zraszacze | 110 zł | ×3,46 | 17 | Każdy poziom: wzrost szybszy o 5%, od ósmego o 15%. |
| Pole | Podwójny plon | 15 000 zł | ×5,67 | 9 | Każdy poziom: 5% szans, że część pola urodzi dwa razy więcej. |
| Pole | Ule | 63 000 zł | ×2,79 | 13 | Pszczoły co chwilę kończą wzrost całego pola. Na początku co 200 s, każdy poziom: 20% częściej. |
| Plony | Skrzynia na plony | 900 zł | ×4,91 | 8 | Dużo więcej miejsca na surowe ziemniaki, od 1000 do 40 000. |
| Pole | Dzwon na polu | 300 zł | ×4,5 | 8 | Klawisz E przy dzwonie: całe pole pracuje dwa razy szybciej przez 15 s. Każdy poziom: 5 s dłużej. Potem minuta przerwy. |
| Pole | Narzędzia rolników | 8 000 zł | ×3,71 | 12 | Każdy poziom: rolnicy pracują o 20% szybciej. Od trzeciego jeżdżą małymi traktorami, od szóstego dużymi. |
| Plony | Taśma z pola | 5 000 zł | ×3,12 | 19 | Kosze przy polach i taśma nad drogą. Dwa pola, potem po jednym. |
| Ty | Noszenie | 40 zł | ×3,4 | 9 | Uniesiesz 20, 100, 150, 220, 400, 700, 1500, 2600 i 4000 sztuk. Od siódmego poziomu jeździsz traktorem. |
| Ty | Zwinne ręce | 60 zł | ×5,67 | 10 | Każdy poziom: zbierasz i sadzisz o 25% szybciej. |
| Ty | Buty | 65 zł | ×4,5 | 6 | Chodzisz szybciej. Każdy poziom: +10%. |
| Ludzie | Maja, rolniczka | 150 zł | ×4,23 | 10 | Zbiera i sadzi. Każdy poziom: +20% szybkości. |
| Ludzie | Olek, rolnik | 380 zł | ×4,23 | 10 | Zbiera i sadzi. Każdy poziom: +20% szybkości. |
| Ludzie | Franek, rolnik | 9 200 zł | ×4,23 | 10 | Zbiera i sadzi. Każdy poziom: +20% szybkości. |
| Ludzie | Zosia, rolniczka | 45 000 zł | ×4,23 | 10 | Zbiera i sadzi. Każdy poziom: +20% szybkości. |
| Ludzie | Staszek, rolnik | 310 000 zł | ×4,23 | 8 | Zbiera i sadzi. Każdy poziom: +20% szybkości. |
| Ludzie | Bartek, pomocnik | 5 900 zł | ×3,46 | 10 | Nosi to, czego nie nosi maszyna. Każdy poziom: +20% szybkości. |
| Ludzie | Kasia, operatorka | 60 000 zł | ×3,46 | 10 | Przyspiesza maszynę, na którą czeka taśma. Każdy poziom: +20% szybkości. |
| Ludzie | Hania, sprzedawczyni | 200 000 zł | ×3,46 | 10 | Sprzedaje towar ze skrzyni. Każdy poziom: +20% szybkości. |
| Taśma | Silnik myjki | 80 zł | ×2,6 | 10 | Kręci sam. Każdy poziom: ta maszyna szybsza o 20%. |
| Taśma | Silnik obieraczki | 150 zł | ×2,6 | 10 | Kręci sam. Każdy poziom: ta maszyna szybsza o 20%. |
| Taśma | Silnik krajalnicy | 220 zł | ×2,6 | 10 | Kręci sam. Każdy poziom: ta maszyna szybsza o 20%. |
| Taśma | Silnik frytkownicy | 350 zł | ×2,6 | 10 | Kręci sam. Każdy poziom: ta maszyna szybsza o 20%. |
| Taśma | Silnik solniczki | 450 zł | ×2,6 | 10 | Kręci sam. Każdy poziom: ta maszyna szybsza o 20%. |
| Taśma | Silnik pakowarki | 700 zł | ×2,6 | 10 | Kręci sam. Każdy poziom: ta maszyna szybsza o 20%. |
| Taśma | Cieńsze plasterki | 10 000 zł | ×6,32 | 9 | Każdy poziom: 10% więcej plasterków, chipsów i paczek z tych samych ziemniaków. |
| Taśma | Nowa taśma | 60 000 zł | ×8,1 | 4 | Cała taśma z sześcioma maszynami i silnikami. Hala rośnie. |
| Taśma | Linia | 90 zł | ×1,6 | 18 | Każdy poziom: więcej ziemniaków w każdym rzędzie, od 2 do 48. |
| Taśma | Sprawne ręce | 110 zł | ×7,75 | 4 | Każdy poziom: jeden rząd więcej na jeden obrót korby. |
| Plony | Podajnik do leja | 9 200 zł | ×3 | 14 | Sam dosypuje ziemniaki ze skrzyni na plony. Każdy poziom: 20% częściej. |
| Sprzedaż | Skrzynia na towary | 140 zł | ×4,23 | 12 | Każdy poziom: dużo więcej miejsca, od 250 do 39 000. |
| Sprzedaż | Kierowca | 7 100 zł | ×3,96 | 11 | Wozi towar do miasta, 20% drożej. Każdy poziom: o połowę większy ładunek i +15% szybkości. |
| Sprzedaż | Kurier | 17 000 zł | ×3,71 | 12 | Sprzedaje wszystko ze skrzyni. Każdy poziom: 20% częściej, od piątego premia za każde 20 paczek. |
| Sprzedaż | Nadwyżka do skupu | 320 zł | ×3,46 | 10 | Co 12 s sprzedaje ziemniaki. Każdy poziom: większa porcja, rośnie też z taśmami. |
| Cena | Marka | 300 zł | ×2,23 | 22 | Każdy poziom: ceny towaru +8%. Od dwunastego dopłata do paczek o jakości od 95. |
| Cena | Zaufanie klientów | 8 400 zł | ×3 | 14 | Każdy poziom: nagrody za zamówienia +15%. Od piątego miasto też płaci więcej. |
| Drony | Drony zbieracze | 8 400 zł | ×4,23 | 10 | Zbierają rozsypane ziemniaki. Każdy poziom: 2 sztuki więcej, co drugi kolejny dron. |
| Drony | Dron strażnik | 60 000 zł | ×3 | 6 | Łapie okazję, gdy nie zdążysz, i przynosi połowę nagrody. Każdy poziom: 10 punktów więcej. |
| Drony | Dron dostawczy | 120 000 zł | ×3 | 10 | Wozi paczki na umowy z miastem. Każdy poziom: 3 paczki więcej. |
| Sprzedaż | Nocna zmiana | 4 500 zł | ×4,48 | 8 | Zarobek, gdy nie grasz. Każdy poziom: +5% i +1 godzina. |

### Wycofane w 0.14.0

| Wycofane | Dlaczego i co zostało |
| --- | --- |
| Poziomy sześciu silników, Wszystkie silniki, Szersza taśma | Liczyła się tylko najwolniejsza maszyna, więc większość z tych zakupów nie dawała nic. Została jedna **Linia**, która przyspiesza wszystko naraz. Stara farma dostaje taki poziom Linii, żeby pracować co najmniej tak szybko jak dotąd |

### Wycofane w 0.12.0

Zniknęło to, czego skutku gracz nie widział, i wybory z jedną dobrą odpowiedzią. Zapis dostaje zwrot za kupione poziomy.

| Wycofane | Dlaczego i co zostało |
| --- | --- |
| Automat z chipsami | Czwarty sprzedawca tej samej skrzyni. Zostali kierowca, kurier i Hania |
| Skrobiarnia, oddawanie obierek | Parę złotych za osobny system. Rolnik zabiera obierki sam |
| Oszczędne maszyny | Grosze na paczce, których nie widać. Olej kosztuje zawsze 0,40 zł, a prąd 1 zł za 10 sztuk |
| Stonka | Kara, o którą nikt nie prosił. Strażnik łapie teraz okazje |
| Odmiany ziemniaków i tryb pola | Złota wygrywała prawie zawsze. Każda grządka działa tak samo |
| Wybór smaku i moda dnia | Najdroższy smak był zawsze najlepszy. Każdy przepis podnosi ceny na stałe |
| Rytm korby | Drugi system obok odkurzacza. Wystarczy trzymać przycisk |
| Przełączniki urządzeń, wybór towaru dla kierowcy, cel Mai | Maszyny działają zawsze, a ludzie sami wybierają najlepsze miejsce |

### Wycofane w 0.9.0

| Wycofane | Co je zastępuje |
| --- | --- |
| Sadzarka, dozownik nawozu, kopaczka | Narzędzia rolników, z poziomami starych maszyn |
| Dron deszczowy, szklarnia | Zraszacze |
| Stacja dronów, eskadra zbieraczy | Drony zbieracze |
| Regał ze skrzyniami S1–S3, magazyn towarów | Skrzynia na towary |
| Szybsze auto | Kierowca |
| Wysyłka na paletach | Kurier |
| Oszczędny prąd, termostat | Oszczędne maszyny |
| Certyfikat jakości | Marka |
| Zaufanie miasta, lepsze zamówienia | Zaufanie klientów |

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
| Chwytak teleskopowy, krata zsypowa, skaner załadunku, ramię odbiorcze | Poziomy Mocy ssania. Reszta usunięta |

## Architektura

- `Vacuum`, `Chances` i `Zeal` zawierają reguły noszenia, okazji i serii. `Suction` łączy je ze sterowaniem, `GearView` rysuje ręce, wiadro i taczkę w dłoniach gracza, a `VacuumView` i `ChanceView` strumień, lecące sztuki i postacie. Pola `change`, `chances` i `zeal` mają w starym zapisie zero.
- `Clay` buduje obłe modele: kolejne bryły dodają się do pola odległości z miękkim szwem, a powierzchnia powstaje z siatki. Każdy kolor to osobna zamknięta bryła, więc krawędzie między kolorami są ostre. Siatki powstają raz, przy budowie farmy.
- Obrys to osobne przejście `Ink` w `World.shader`: ta sama siatka powiększona wzdłuż normalnych i widziana od środka. Grubość zależy od odległości każdego wierzchołka, dlatego bardzo długie elementy (droga, tory, ogrodzenia) trzeba składać z krótkich kawałków.
- Ziemia na farmie to mapa liczb, a nie obraz: głębokość w ścieżce, odcień trawy, odcień ziemi i przejście w łąkę (`Yard.GroundMap`). `World.shader` rysuje z niej krawędzie przy każdej klatce, więc są ostre także tuż pod nogami.
- `Clay` i `Models.Land` liczą na wszystkich rdzeniach procesora, bo gracz czeka na zbudowanie farmy. Dostarczane im funkcje nie mogą używać obiektów Unity.
- `Figures` zawiera postacie, `Hands` ręce, `Stall` skup, `Pictures` tablice z obrazkami, `Crop` grządki i rośliny, `Heap` kopce i kupki jako jedną siatkę, której krótsza lista trójkątów daje mniejszą kupkę. `Models.Weld` skleja części modelu w jedną siatkę na każdy materiał, a `Models.Fuse` w jedną siatkę z kolorami zapisanymi w wierzchołkach, więc pszczoła albo torebka nasion to jeden obiekt do narysowania.
- `Core/Mastery` mówi, do którego miejsca należy ulepszenie, i liczy gwiazdki. Nowe ulepszenie wymaga wpisu w tej tabeli, nowej sumy poziomów (pilnuje jej test) i ikony. `UpgradePages` rysuje miejsca i karty, `LinePage` widok taśmy.
- `Farm` przechowuje stan, pozycje, partie, rozliczenia i zegary. `Business` obsługuje wspólne reguły pracy ręcznej i automatycznej. Zmiany stanu zachodzą po zakończeniu czynności.
- `Products`, `Recipes`, `Machines` i `Progress` są katalogami ScriptableObject. Kolejność pozycji odpowiada etapom produkcji i identyfikatorom zakupów. Zmiana kolejności wymaga migracji.
- Interfejs korzysta z IMGUI. `Paint` rysuje w skali ekranu ramki, tekst i ikony z `Resources/Ui`, a `Controls` zawiera wspólne tablice, karty, przyciski i klawisze w podpowiedziach. Ikony i tła powstają z kodu w `Tools/ui`: po zmianie uruchom `node Tools/ui/build.js`. Kolejność ikon odpowiada numerom urządzeń.
- Teksty w kodzie i danych są polskie. `Words.L` zamienia je na wybrany język tuż przed rysowaniem: całe zdanie, a przy szerokich odstępach każdą część osobno. Brak tłumaczenia zostawia polski tekst. `Assets/Potato/Resources/Language/Texts.txt` to jedyne miejsce do edycji.
- `Assets/Language` łączy grę z Unity Localization 1.5.9. Skrypt edytora tworzy z pliku tekstowego ustawienia, dwa języki i tabelę „Gra” (`Assets/Localization`, poza repozytorium). `Library` wczytuje tabelę w grze. Do tego czasu, albo bez biblioteki, słowa pochodzą wprost z pliku.
- `Keys` trzyma klawisze czynności. Podpowiedzi w kodzie używają klawiszy startowych, na przykład „E   Otwórz”, a rysowany jest klawisz gracza. Zajęty klawisz zamienia się miejscami. Ustawienia leżą w PlayerPrefs, nie w zapisie farmy.
- `Foley` ma trzy grupy głośności: praca gracza, farma i menu. Gra działa dalej, gdy okno jest w tle.
- `Ranch` w scenie Farma buduje świat, wiąże zasoby i obsługuje kamerę, sterowanie oraz HUD. `Yard` odpowiada za modele, ścieżki i animacje. Statyczne siatki są łączone według materiału. `PotatoPhysics` przypisuje każdej bulwie obiekt z Rigidbody i SphereCollider poza taśmą. Luźne sztuki mają aktywną fizykę, w czasie przenoszenia obiekty są kinematyczne. `Cargo` wyświetla paczki. Oba rodzaje modeli wracają do swoich pul.
- `Line` przechowuje taśmę jako listę rzędów (etap, liczba, jakość, smak, położenie) i przesuwa ją krokiem najwyżej 0,05 s. `Crank` liczy rozpęd korby bez silnika Unity. `Conveyor` i `LineMachines` rysują taśmę i maszyny z jednej puli modeli rzędów. `LineWork` łączy je ze sterowaniem i ekranem. `Foley` odtwarza krótkie odgłosy z Resources/Foley.
- `Staff` liczy pracę zatrudnionych osób, a `Crew` porusza ich postaciami. `Advisor` mierzy przepływ, wskazuje najsłabsze miejsce i wybiera polecane zakupy dla sklepu i planu pod Tabem (`FarmPlan`).
- `SaveGame` zapisuje stan w JSON z plikiem tymczasowym i kopią poprzedniej wersji. Po odtworzeniu świata pracownik ponownie wyznacza cel, a gracz wraca do widoku FPP.
- `SaveGame` ma trzy miejsca: `farma-v1.json`, `farma-v1-2.json` i `farma-v1-3.json`. Pierwsze zachowuje dawną nazwę, więc zapis sprzed 0.6.0 jest po prostu Farmą 1. Folder zależy od nazwy firmy i produktu w ustawieniach projektu, dlatego ich zmiana wymaga przeniesienia zapisów.
- `TitleScreen`, `Intro` i `Options` to osobne ekrany gracza, a `Cinema` prowadzi kamerę. W tym czasie postać stoi, a gra nie zapisuje stanu.
- `Lane` liczy kosze i porcje na taśmie z pola, a `LaneView` ją rysuje. `Keepsakes` i `Chronicle` zawierają pamiątki, osiągnięcia i statystyki, `Heirlooms` kryjówki i piwnicę, a okno kroniki jest w `Player/Chronicle`.
- Format 27 wprowadza pola pięć razy większe. `land` liczy 24 części na pole, `fieldLevels` trzyma poziomy pól, a `cut` w każdej części mówi, które ćwiartki są już zebrane. Liczba pól zostaje. Partie ziemniaków to liczba i suma ocen zamiast listy bulw. Ładunki większe niż nowe miejsce zamieniają się w pieniądze, po złotówce za sztukę.
- `FieldSigns` rysuje tabliczki pól, `Tractor` traktory gracza i rolników, `Driving` prowadzi kamerę i jazdę, a `FieldPage` mapę pól pod Q.
- Format 26 oddaje maszynom ich własne poziomy. Linia nie przyspiesza już maszyn, więc silniki starej farmy zaczynają od poziomu, który to wyrównuje.
- Format 25 dodaje pozycję 79 (Nowa taśma). Rząd rośnie wolniej z Linią (1,285 zamiast 1,4), więc stara farma dostaje za darmo tyle taśm i poziomów, żeby nie zwolnić. Reguły są w `Core/Line` i `Core/Tubers`, a hala w `World/Hall`: przęsło powiela maszyny pierwszej taśmy i przestaje powtarzać ich ruch, gdy gracz jest dalej niż 42 m.
- Format 23 wprowadza wielkie pola. `land` liczy części pól, po sześć na pole, a `picked` w każdej części mówi, ile ziemniaków gracz już zebrał. Sześć starych grządek to jedno pole, od razu dojrzałe. Zawartość koszy, porcje na taśmie i ziemniaki z ziemi zamieniają się w pieniądze, a poziom dawnego zbiornika w sprzęt, który mieści co najmniej tyle samo.
- Format 22 usuwa z zapisu to, co wycofała wersja 0.12.0: odmiany, plany i tryby pól, stonkę, modę, wybór smaku, przełączniki urządzeń, cel Mai i towar kierowcy. Zwraca pieniądze za pozycje 47 (Automat z chipsami), 52 (Oszczędne maszyny) i 60 (Skrobiarnia). Rozpoczęte umowy biorą odtąd paczki o dowolnym smaku. Kampania wraca do pierwszego nowego kroku.
- Format 18 dodaje pozycje 72–74 (Franek, Zosia, Staszek) i miejsca dla siedmiu pracowników w listach stanowisk, postępu i zadań. Przerwa Mai (`rest`) znika z zapisu.
- `Boosts` zawiera dzwon, ule, podwójny plon i cieńsze plasterki, a `BoostsView` ich modele i stary płot. Format 21 dodaje pozycje 75–78, grządki 31–54, pola 11–18 z koszami i zegary dzwonu i uli. Zapis z formatu 20 zachowuje wszystko, a kampania wraca do pierwszego nowego kroku.
- Format 20 łączy regał (`slots`) i stojak w jedną skrzynię (`outMore`), a wycofane maszyny polowe, stację, drona deszczowego i regał zamienia w poziomy tego, co je zastąpiło. Jeśli towar się nie mieści, skrzynia dostaje brakujące poziomy za darmo.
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

- [Potato Please](https://store.steampowered.com/app/5266240/Potato_Please/) pokazuje przejście od pracy z pojedynczą bulwą do większej skali. U nas zaczyna się od kopca i odkurzacza, a kończy taśmą, która pakuje sama.
- [Find The Needle](https://store.steampowered.com/app/5160800/Find_The_Needle/) i [SHRED A BILLION](https://store.steampowered.com/app/5472080/SHRED_A_BILLION/) pokazują, jak dać długiej automatyzacji cel: coś ukrytego do odnalezienia i zamknięte drzwi na końcu. Planowane na 0.7.0.
- [Supermarket Simulator, aktualizacja Restockers](https://store.steampowered.com/news/app/2670630/view/4149576298034368620) pokazuje przydatność etykiet na półkach. Nad każdą skrzynią widać produkt i zajętość.
- [PlateUp!, Smart Grabber](https://wiki.plateupgame.com/appliances/SmartGrabber) pokazuje selektywny transport produktów. Na naszej linii każde połączenie ma z góry określony produkt i warunek odbioru.

## Kierunek rozwoju

Po ustabilizowaniu garażu kolejnym celem jest swobodne ustawianie urządzeń w hali. Następnie dochodzą własne mieszanki i projekt paczki, ziemniaki o różnej zawartości skrobi i kolejne role. Docelowy etap obejmuje wiele zakładów, niezależne zespoły i eksport. Szczegóły oraz granice obecnej wersji opisuje ROADMAP.md.
