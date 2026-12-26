# Potato Empire 0.18.0

Jednoosobowy symulator farmy i produkcji chipsów na PC. Zaczynasz z **5 zł** i jednym **wielkim polem**, na którym leży kilkaset ziemniaków. Najpierw nosisz je w rękach, potem w wiadrze, potem na taczce, potem zbierasz szerokie pasy odkurzaczem, a na końcu wsiadasz na traktor. Dokupujesz następne wielkie pola, a za **190 zł** otwierasz garaż dziadka z pierwszą maszyną. Pięć następnych kupujesz po kolei i z każdą sprzedajesz droższy towar, od umytych ziemniaków po paczki chipsów. Z czasem prowadzisz dwadzieścia ogromnych pól, zatrudniasz ośmioro ludzi i kierowcę i automatyzujesz wszystko od sadzenia po wysyłkę. Po drodze szukasz dwunastu pamiątek po dziadku Stefanie, bo tylko one otwierają jego piwnicę.

**Nie wiesz, co dalej?** Panel w lewym górnym rogu pokazuje następny krok kampanii i jego cenę, a czerwona chorągiewka na ekranie ulepszeń (**Q**) wskazuje, co kupić. Żółta strzałka na farmie prowadzi na miejsce. Obok zawsze wisi drugi, większy cel: następne pole. W każdej chwili możesz też zbierać z pola i łapać okazje.

## Instrukcja gry

[Uruchomienie](#uruchomienie-na-pc) · [Pierwsza sprzedaż](#pierwsza-partia) · [Sterowanie](#sterowanie) · [Taśma w przetwórni](#taśma-w-przetwórni) · [Pola](#rozbudowa-gospodarstwa) · [Taśma z pola](#taśma-z-pola) · [Skrzynia na plony](#skrzynia-na-plony) · [Skrzynia na towary](#skrzynia-na-towary) · [Okazje i seria](#okazje-i-seria) · [Ulepszenia](#ulepszenia-i-automatyzacja) · [Pracownicy](#pracownicy) · [Plan pod Tabem](#plan-farmy-pod-tabem) · [Rozwój](#rozwój-smaki-i-złote-ziemniaki) · [Pamiątki i kronika](#pamiątki-piwnica-i-kronika) · [Pomoc](#gdy-produkcja-stoi) · [Zapis](#zapis)

**Droga ziemniaka**

Na początku: pole → Twoje ręce, wiadro albo taczka → **SKUP**

Po otwarciu garażu: pole → Ty albo rolnik → lej → maszyny, które już masz → skrzynia na towary → **SKUP**

Z taśmą z pola: pole → kosz przy polu → taśma nad drogą → skrzynia na plony → podajnik → lej → maszyny → skrzynia na towary → kierowca

Pierwsze ziemniaki zanieś prosto do skupu. Jeśli chcesz najpierw zebrać więcej plonów, w skrzyni na plony, na lewo od pola, masz **1000 miejsc** na nieobrane ziemniaki.

[Sprawdź ceny i efekty wszystkich ulepszeń](GAME_DESIGN.md#ulepszenia-w-wersji-0180)

## Uruchomienie na PC

1. Pobierz [projekt Unity w pliku ZIP](https://github.com/pabloosss/ZIMNIAK/archive/refs/heads/main.zip) i rozpakuj archiwum. Możesz też sklonować repozytorium.
2. W Unity Hub dodaj folder zawierający jednocześnie `Assets`, `Packages` i `ProjectSettings`. Wybierz Unity **6000.2.5f1**. Przy pierwszym imporcie edytor pobierze pakiety, w tym URP 17 i Unity Localization 1.5.9, więc potrzebny jest internet.
3. Poczekaj na kompilację i utworzenie ustawień renderowania. Otwórz scenę [Farma.unity](Assets/Scenes/Farma.unity) w folderze **Assets → Scenes** i kliknij **Play**. Świat powstaje w chwili startu. Przed włączeniem Play scena zawiera kontroler gry.
4. Kliknij widok Game, aby przejąć mysz. Na ekranie tytułowym wybierz **Nowa gra** albo **Kontynuuj**.

Jeżeli po imporcie w projekcie brakuje ustawień URP, wybierz **Potato Empire → Przygotuj projekt**. Od wersji 0.2.1 to samo polecenie włącza liniową przestrzeń kolorów, poświatę i miękkie cienie w zagłębieniach. Dzieje się to samo przy pierwszym otwarciu, dlatego Unity może raz przetworzyć tekstury na nowo. Do zbudowania wersji Windows wybierz File → Build Settings → PC, Mac & Linux Standalone → Windows → Build. Scena Farma jest już na liście.

## Pierwsza partia

Cała gra to dwa przyciski myszy i jeden klawisz: **LPM zbiera i uprawia, PPM wrzuca, E kupuje i otwiera**.

1. **Zbierz ziemniaki.** Wejdź na pole, trzymaj LPM i idź. Zbierasz cały pas przed sobą. W rękach zmieści się pięć ziemniaków.
2. **Sprzedaj.** Pobiegnij do stoiska **SKUP** i trzymaj PPM. Po kilku kursach kup pod **Q wiadro** na 20 sztuk, a potem **taczkę** na 100.
3. **Obsadź puste miejsce.** Przejdź po nim, trzymając LPM. Jeden ruch i nowe ziemniaki już rosną, po 130 sekundach są gotowe. Sadzonki na jedną część pola kosztują 1 zł, a bez pieniędzy sadzisz za darmo.
4. **Kupuj ulepszenia.** Naciśnij **Q**. U góry wybierz miejsce, na przykład Pole. Zielony przycisk oznacza, że Cię stać. Przytrzymany kupuje kolejne poziomy.
5. **Otwórz garaż** za 190 zł klawiszem **E** przy bramie. W środku stoi taśma z pierwszą maszyną, myjką. Wrzuć ziemniaki do żółtego leja, a potem trzymaj LPM na myjce, żeby kręcić korbą. Czyste ziemniaki wpadną do skrzyni na końcu taśmy. Stań przy skupie i naciśnij **E**, a kupiec weźmie całą skrzynię naraz.
6. **Kupuj następne maszyny i silniki** klawiszem **E** na miejscu albo pod **Q**. Z silnikiem maszyna kręci się sama. Potem **E** przy maszynie kupuje następny poziom właśnie tej maszyny.
7. **Zapakuj chipsy.** Szósta maszyna, pakowarka, robi paczki. Od tej chwili przyjmujesz zamówienia i umowy z miastem.

**Czy przerabianie się opłaca?** Każda maszyna podnosi cenę tego samego ziemniaka. Ceny przy jakości od 95:

| Towar | Potrzebna maszyna | Cena maszyny | Cena za sztukę | Materiały na sztukę |
| --- | --- | ---: | ---: | ---: |
| Surowe ziemniaki | – | – | 1,50 zł | – |
| Umyte ziemniaki | Myjka z garażem | 190 zł | 2,25 zł | – |
| Obrane ziemniaki | Obieraczka | 250 zł | 2,90 zł | – |
| Plasterki | Krajalnica | 400 zł | 3,50 zł | – |
| Chipsy bez soli | Frytkownica | 600 zł | 4,40 zł | 0,40 zł |
| Solone chipsy | Solniczka | 800 zł | 5 zł | 0,60 zł |
| Paczki chipsów | Pakowarka | 1 200 zł | 7 zł | 1,60 zł |

Przy obróbce silnikami dochodzi prąd, najwyżej 60 gr na paczkę. Surowe ziemniaki możesz sprzedawać zawsze.

## Sterowanie

| Klawisz | Działanie |
| --- | --- |
| WASD, mysz, lewy Shift | Chodź, rozglądaj się i biegaj |
| trzymaj **LPM** | Zbieraj ziemniaki i towar ze skrzyń. Na pustym miejscu pola: posadź. Na maszynie: kręć korbą |
| trzymaj **PPM** | Wrzucaj to, co niesiesz: do skupu, leja, skrzyni, kosza, auta kierowcy, na tablicę MIASTO albo przed siebie, na przykład w kreta |
| **E** | Kup, ulepsz, otwórz, sprzedaj, zadzwoń, wsiądź na traktor. Zawsze to, co pokazuje podpowiedź przy celowniku |
| **Q** | Ulepszenia, mapa pól, ludzie i miasto |
| **Tab**, a z nim 1, 2 lub 3 | Plan farmy i szybki zakup z planu |
| **P** | Zatrzymaj lub wznów grę |
| **Esc** | Menu: ustawienia, kronika, zapis i wczytanie |

To klawisze na start. Każdy oprócz **Esc** zmienisz w **Ustawienia → Sterowanie**. Podpowiedzi w grze pokazują wtedy Twój klawisz.

**Farma nie czeka.** Kiedy kupujesz ulepszenia albo otwierasz menu, ziemniaki rosną, taśma jedzie, a kierowca wozi towar. Grę zatrzymuje tylko pauza.

**Naraz niesiesz jeden rodzaj towaru**: ziemniaki albo jeden towar ze skrzyni. Paczki o różnych smakach mogą leżeć razem. Bez względu na liczbę sztuk opróżnisz ręce, wiadro, taczkę albo zbiornik w około dwie sekundy.

## Ustawienia i język

Ustawienia są na ekranie tytułowym i w menu pod **Esc**. Gra zapamiętuje je osobno od farm.

| Zakładka | Co zmienisz |
| --- | --- |
| **Wideo** | Rozdzielczość, pełny ekran, okno lub tryb bez ramki, jakość, cienie, trawa, VSync, limit klatek, pole widzenia i jasność |
| **Audio** | Głośność całej gry, Twojej pracy, maszyn oraz przycisków. Cisza, gdy gra jest w tle |
| **Sterowanie** | Czułość i odwrócenie myszy, bieg na trzymanie lub przełączanie i każdy klawisz |

**Polski i angielski** przełączysz na dole ustawień i w rogu ekranu tytułowego. Język zmienia się od razu. Przy pierwszym uruchomieniu gra bierze język komputera.

## Okazje i seria

Ta część gry nigdy się nie kończy i zawsze płaci tyle, ile jest warta Twoja farma.

**Okazje** pojawiają się co 35–60 sekund. Pasek u góry pokazuje, co się dzieje i ile zostało czasu, a żółta strzałka prowadzi na miejsce.

| Okazja | Co zrobić |
| --- | --- |
| Złoty uciekinier | Ziemniak na nogach ucieka po farmie. Podejdź i trzymaj na nim LPM, aż go złapiesz |
| Olbrzym | Wielka bulwa siedzi w ziemi. Ciągnij LPM, aż wyskoczy |
| Kret | Rzucaj w niego ziemniakami (PPM), gdy wystawi głowę. Trzy trafienia |
| Gorączka na skupie | Przez chwilę skup płaci Tobie trzy razy więcej, także za całą skrzynię pod E |

Nie zdążysz? **Dron strażnik** złapie okazję za Ciebie i przyniesie część nagrody.

**Seria.** Każda praca rozgrzewa płomień pod pieniędzmi. Każdy z pięciu stopni podnosi wszystkie ceny o 10%, razem o połowę. Po siedmiu sekundach bez pracy płomień powoli gaśnie.

## Taśma w przetwórni

Cała produkcja jedzie po jednej taśmie, od lewej do prawej. Niczego nie przenosisz między maszynami. Na początku stoi tylko myjka. Ziemniaki przejeżdżają obok pustych miejsc prosto do skrzyni na towary.

| Kolejność | Co robi | Co widać |
| --- | --- | --- |
| Lej | Podaje surowe ziemniaki na taśmę | Ziemniaki ubywają w leju |
| 1. Myjka | Czyści ziemniaki | Obrotowe szczotki i woda |
| 2. Obieraczka | Zdejmuje skórkę | Kręcący się bęben |
| 3. Krajalnica | Kroi na plastry | Nóż na kole |
| 4. Frytkownica | Smaży na złoto | Olej, para i komin |
| 5. Solniczka | Dodaje sól i kolejne smaki | Potrząsany pojemnik |
| 6. Pakowarka | Zamyka w folii | Rolka folii i prasa |
| Skrzynia na towary | Zbiera 250 sztuk dowolnego towaru, po ulepszeniach do 39 000 | Długa skrzynia z otwartym wiekiem i licznikiem |

**Korba.** Trzymaj LPM na maszynie. Lewa ręka łapie koło i kręci coraz szybciej, a po czterech sekundach idzie pełnym tempem. Jeśli pod taśmę potoczył się ziemniak, najpierw go podniesiesz.

**Miejsce między maszynami.** Przed maszyną z korbą mieści się 20 rzędów. Możesz umyć cały lej, a dopiero potem podejść do obieraczki. Gdy miejsca zabraknie, podpowiedź pokaże, którą maszyną zakręcić.

**Silnik** kupisz klawiszem **E** przy maszynie albo pod **Q** w miejscu Taśma. Kręci sam. Każda maszyna ma **dziesięć własnych poziomów**, a każdy przyspiesza tylko ją. Całą halę hamuje najwolniejsza, więc ją ulepszaj najpierw: jest czerwona. Korbą możesz mu w każdej chwili pomóc.

| Silnik | Pierwszy poziom |
| --- | ---: |
| Myjka | 80 zł |
| Obieraczka | 150 zł |
| Krajalnica | 220 zł |
| Frytkownica | 350 zł |
| Solniczka | 450 zł |
| Pakowarka | 700 zł |

**Rozpęd.** Gdy paczki spadają bez przerwy, cała linia przyspiesza, najwyżej o 30%. Pokazuje to zegar na ścianie.

**Rekordowa bulwa.** Co 45. rząd wiezie dużą, złotą bulwę. Kliknij ją, zanim zniknie w pakowarce, a dostaniesz premię.

**Lampka na maszynie.** Zielona oznacza pracę, czerwona zator. Zajmij się nim najpierw, bo rzędy z tyłu nie ruszą, dopóki przód nie zwolni miejsca.

## Rozbudowa gospodarstwa

Pole kupujesz w całości. Naciśnij **E** przy tabliczce z plusem na drodze albo kliknij **Nowe wielkie pole** pod **Q** w miejscu Pole. Drugie pole kosztuje 450 zł, a każde następne kilka razy więcej. Nowe pole jest od razu pełne ziemniaków, a farma rośnie razem z nim. Na mapie jest miejsce na dwadzieścia.

**Jedno pole ma 28 na 18 metrów** i składa się z 24 części, które rosną osobno. Na początku daje 336 ziemniaków. Trawa i chwasty: można sadzić. Krzaki rosną skokami, a gdy ziemniaki wystają z ziemi, są gotowe. Gdy idziesz z wciśniętym LPM, za Tobą zostaje pusty pas.

**Ulepszaj każde pole osobno.** Stań przy tabliczce pola i naciśnij **E** albo otwórz mapę pól pod **Q**. Pole ma pięć poziomów, a każdy dodaje połowę początkowego plonu.

**Za starym płotem.** Po szóstym polu płot na końcu farmy znika i odsłania czternaście następnych. To **złote pola**: zawsze rodzą złote ziemniaki, dwa razy więcej niż zwykłe.

**Każde pole podnosi ceny.** Cały towar drożeje o 2,5% z każdym kolejnym polem.

**Więcej z tych samych pól.** Każde z tych ulepszeń działa inaczej:

- **Dzwon na polu** (300 zł): stań przy nim i naciśnij **E**, a całe pole pracuje dwa razy szybciej przez 15 sekund. Każdy poziom to 5 sekund więcej. Potem dzwon odpoczywa minutę. Gdy jest gotowy, nad dzwonem wisi jego znaczek.
- **Podwójny plon** (15 000 zł): część pola rodzi dwa razy więcej. Poznasz je po złotej ramie.
- **Ule** (63 000 zł): pszczoły co chwilę kończą wzrost całego pola.
- **Cieńsze plasterki** (10 000 zł): więcej chipsów z tych samych ziemniaków, 10% na poziom.

**Hala rośnie.** Gdy pierwsza taśma ma komplet sześciu silników, w wolnej części hali za garażem czeka tablica z ceną drugiej: 60 000 zł. Kup ją klawiszem **E** albo pod **Q**. Nowa taśma zjeżdża z góry cała, z maszynami i silnikami, na miejsce narysowane na podłodze, a hala robi miejsce na następną. Taśm może być **pięć** i każda robi tyle samo co pierwsza. Lej i skrzynia na towary dalej są jedne: górny podajnik dzieli ziemniaki, a druga taśma pod dachem zwozi towar do skrzyni. Wejdź jedną z dwóch bram obok garażu: wzdłuż obu ścian biegną szerokie przejścia, więc między taśmami przejdziesz z każdej strony. Numer taśmy wisi nad przejściem. Dostawy, ładunki i umowy rosną razem z halą.

## Teren

Pola zajmują całe południe farmy, w czterech kolumnach z drogami pośrodku. Na północy stoi hala, na zachód od niej jest **sad** z alejką i młyn, na wschód **staw** z pomostem i **las** z polaną, a za halą **plac** ze studnią i starym wozem. Pierwsze pole, skup i garaż są obok siebie. Od drugiego pola wielka bulwa i kret pojawiają się czasem właśnie tam i dają wtedy nagrodę większą o połowę. W nowych miejscach czeka też pięć pamiątek.

## Taśma z pola

**Taśma z pola** to koniec biegania do skrzyni. Kosztuje 5 000 zł i pojawia się w połowie czwartego rozdziału. Przy każdym podłączonym polu staje kosz. Wrzuć do niego ziemniaki, a podnośnik wciągnie je na taśmę nad drogą i zawiezie prosto do skrzyni na plony.

- Pierwszy zakup podłącza dwa pola, każdy następny poziom kolejne. Dziewiętnaście poziomów wystarcza na wszystkie dwadzieścia.
- Kosz mieści **8000 ziemniaków**. Na tabliczce widać, ile w nim jest.
- Z kosza korzystają też rolnicy i drony. Mają bliżej, więc zbierają szybciej.
- Gdy skrzynia na plony jest pełna, taśma oddaje nadmiar prosto do skupu. Lampka nad zakrętem świeci wtedy na żółto. Kosze nigdy nie czekają.
- Jakość ziemniaków się nie zmienia.

## Skrzynia na plony

Jest jedna i stoi na lewo od pola. Mieści **1000 surowych ziemniaków**, a z ośmioma poziomami 40 000. Pierwszy kosztuje 900 zł. **PPM** wsypuje do niej ziemniaki, **LPM** je zabiera, a **E** powiększa skrzynię. Po zakupie podajnika ziemniaki same jadą z niej do leja.

## Skrzynia na towary

Na końcu taśmy stoi jedna duża skrzynia na towary. Wpada do niej wszystko, co zrobią maszyny, a Ty możesz dorzucić każdy inny towar, także surowe ziemniaki. Rodzaje się nie mieszają i nie blokują.

- **LPM** zabiera towar, a **PPM** wrzuca go z powrotem.
- **E** otwiera **listę**: rodzaj towaru, liczba sztuk, jakość i przycisk **Weź**. Tam też powiększysz skrzynię.
- Na początku mieści **250 sztuk**, a z poziomami coraz więcej, do 39 000. Skrzynia robi się wtedy dłuższa. Pierwszy poziom kosztuje 140 zł.

Z tej samej skrzyni biorą kierowca, kurier, dron dostawczy i Hania. Nikt nie musi niczego przenosić między magazynami.

W **SKUPIE** trzymaj **PPM**, żeby sprzedać to, co niesiesz. **E** sprzedaje od razu wszystko ze skrzyni. Wycenę widać przed sprzedażą. Każda sprzedana paczka zalicza się do bieżącego **zamówienia**. Pierwsze to 12 paczek za 18 zł. Doba w grze trwa osiem minut.

## Ulepszenia i automatyzacja

Klawisz **Q** otwiera ulepszenia z każdego miejsca. Na górze jest droga ziemniaka: **Pole → Plony → Taśma → Sprzedaż → Cena**, a obok **Ty**, **Ludzie** i **Drony**. Kliknij miejsce, a pod spodem zobaczysz tylko jego ulepszenia.

- **Zielone kółko z liczbą** mówi, na ile zakupów w tym miejscu Cię stać. Napis **Hamuje** pokazuje miejsce, które zwalnia całą farmę, a czerwona chorągiewka cel kampanii.
- **Karta** ma jedno zdanie, liczbę „teraz → po zakupie” i cenę. Zielona oznacza, że Cię stać. Na żółtym pasku widać, ile już masz i za ile minut uzbierasz resztę.
- **Kliknij** kartę, żeby kupić. **Przytrzymaj**, żeby kupować kolejne poziomy jeden po drugim.
- **A / D**, kółko myszy albo klawisze **1–8** zmieniają miejsce.

Większość z nich kupisz też na farmie: stań przy maszynie, skrzyni, koszu albo aucie i naciśnij **E**.

**Taśma** ma własny widok: sześć maszyn obok siebie, a przy każdej jej szybkość, poziom i cena. Czerwona jest najwolniejsza i to ona wyznacza tempo całej hali. Zdanie na górze mówi, ile da jej ulepszenie, na przykład „hala 120 → 150 / min”.

- **Komplet.** Gdy wszystkie sześć maszyn ma poziom 4, 7 albo 10, cała hala przyspiesza na stałe o 15%.
- **Gwiazdki.** Każde miejsce ma cztery gwiazdki za kupione poziomy. Każda podnosi wszystkie ceny o 2%, więc żaden zakup się nie marnuje.

| Zakładka | Co w niej jest |
| --- | --- |
| Ulepszenia | Osiem miejsc na farmie, razem z ludźmi i dronami |
| Miasto | Umowy na paczki i zamówienia |
| Od nowa | Nowa farma ze złotym ziemniakiem |

**Jedno zamiast dwóch.** Każda rzecz na farmie to jeden zakup, a większy poziom daje coś nowego:

| Ulepszenie | Co dochodzi razem z poziomami |
| --- | --- |
| Kierowca | Większy ładunek i szybsze auto |
| Drony zbieracze | Większy ładunek, a co drugi poziom następny dron, razem pięć |
| Zraszacze | Od ósmego poziomu szklarnia |
| Kurier | Od piątego poziomu premia za każde 20 paczek |
| Marka | Od dwunastego poziomu dopłata za najlepszą jakość |
| Zaufanie klientów | Od piątego poziomu lepiej płaci też miasto |

**Dla Ciebie** są trzy ulepszenia. **Zwinne ręce** przyspieszają zbieranie i sadzenie o 25% na poziom. **Buty** przyspieszają chodzenie. Na traktor wsiadasz i wysiadasz klawiszem **E**, prowadzisz go WASD, a LPM zbiera i sadzi. Trzecie zmienia to, w czym nosisz ziemniaki:

| Poziom | Co niesiesz | Ile sztuk |
| ---: | --- | ---: |
| 0 | Ręce | 5 |
| 1 | Wiadro | 20 |
| 2 | Taczka | 100 |
| 3–4 | Większa taczka | 150 i 220 |
| 5–6 | Odkurzacz: pas szeroki na pięć metrów | 400 i 700 |
| 7–9 | Traktor z przyczepą: pas szeroki na dziewięć metrów | 1500, 2600 i 4000 |

### Pracownicy

Miejsce **Ludzie** pod **Q** pokazuje całą załogę i to, co kto teraz robi. Każdą osobę możesz wyszkolić, dać jej inne zajęcie albo wysłać na przerwę.

| Kto | Cena | Ulubione zajęcie |
| --- | ---: | --- |
| **Maja** | 150 zł | Od drugiego rozdziału. Zawsze dba o pole: zbiera i sadzi |
| **Olek** | 380 zł | Pole, od trzeciego rozdziału |
| **Franek** | 9 200 zł | Pole, od czwartego rozdziału |
| **Zosia** | 45 000 zł | Pole, od piątego rozdziału |
| **Staszek** | 310 000 zł | Pole, od siódmego rozdziału |
| **Bartek** | 5 900 zł | Noszenie: robi to, czego nie robi jeszcze maszyna. Dosypuje do leja, sprzedaje nadwyżkę ziemniaków i zbiera rozsypane |
| **Kasia** | 60 000 zł | Taśma: kręci korbą, a gdy są wszystkie silniki, przyspiesza całą halę |
| **Hania** | 200 000 zł | Stoisko: sprzedaje towar ze skrzyni o 10% drożej i nadmiar ziemniaków |
| **Kierowca** | 7 100 zł | Wozi towar do miasta |

Wszyscy poza Mają i kierowcą mogą robić każdą z czterech rzeczy. Wybierasz ją jednym z czterech obrazków na karcie. Swoją ulubioną, z gwiazdką, wykonują o połowę szybciej. Szkolenie dodaje 20% szybkości. Za każde skończone zadanie dostają 1 zł. Kto nie ma nic do roboty na swoim miejscu, idzie pomagać na pole i wraca, gdy praca się pojawi.

**Dokąd jedzie plon.** Rolnicy sami wybierają: najpierw kosz przy polu, potem lej, dopóki nie masz podajnika, a potem skrzynia na plony. Gdy wszędzie jest pełno, wiozą ziemniaki do skupu.

**Narzędzia rolników.** Na polach pracują tylko ludzie, a sprzęt wożą przy taczkach. Każdy z 12 poziomów daje wszystkim +20% szybkości. Od trzeciego rolnicy jeżdżą małymi traktorami, a od szóstego dużymi, które biorą naraz cały pas pola. Mała część ziemniaków zostaje w ziemi i wychodzi na wierzch po zbiorze. Zbiorą je drony, a bez nich rolnicy.

### Plan farmy pod Tabem

Przytrzymaj **Tab**, żeby zobaczyć całą drogę ziemniaka: pole, taśmę z pola, plony, maszyny, towary i sprzedaż. Przy każdym miejscu widać tempo z ostatniej minuty albo zapas, zapełnienie i liczbę osób. Miejsce, które hamuje resztę, jest czerwone. Niżej jest taśma na żywo, lista wszystkich pracujących i trzy polecane zakupy. Kupisz je bez otwierania ulepszeń: trzymaj **Tab** i naciśnij **1**, **2** albo **3**.

### Kto sprzedaje za Ciebie

**Kierowca** ma własne auto na drodze do północnej bramy. Sam ładuje towar, jedzie do miasta i wraca z pieniędzmi. Rusza z pełnym autem albo po 12 sekundach czekania. Możesz mu pomóc i wrzucić towar prosto na pakę. Po otwarciu garażu zostawia w skrzyni na plony 60 ziemniaków dla taśmy.

| Kto | Co sprzedaje | Cena | Tempo | Ograniczenie |
| --- | --- | --- | --- | --- |
| **Kierowca** | Wszystko ze skrzyni na towary i ziemniaki ze skrzyni na plony | O 20% wyższa | Kurs do miasta trwa 40 s, z każdym poziomem krócej | Mieści 20 sztuk, z każdym poziomem o połowę więcej |
| **Kurier** | Wszystko ze skrzyni na towary naraz | Zwykła, od piątego poziomu z premią | Co 30 s | Nie bierze plonów z pola |
| **Nadwyżka do skupu** | Tylko surowe ziemniaki | Zwykła | Co 12 s | 10 sztuk na poziom |
| **Dron dostawczy** | Paczki na umowy z miastem | Według umowy | Co 10 s | Nie sprzedaje niczego poza umowami |

Wszystkich możesz mieć naraz.

**Co przyspieszyć?** Przytrzymaj **Tab** i sprawdź, które miejsce jest czerwone. Gdy to taśma, ulepsz jej najwolniejszą maszynę.

**Koszt prądu.** Za każde 10 sztuk obrobionych przez silnik płacisz 1 zł. Praca ręczna i postój maszyn nie zużywają prądu.

**Linia.** Na początku w rzędzie jadą dwie sztuki. Każdy poziom to więcej ziemniaków w każdym rzędzie, na wszystkich taśmach naraz. Dużą moc daje każda nowa taśma.

## Drony i miasto

**Drony zbieracze.** Pierwszy dron kosztuje 8 400 zł i pojawia się w kampanii po kierowcy. Zbiera ziemniaki rozsypane na polach i w całym obejściu, także te, które Ci wypadły. Omija tylko wnętrze garażu. Każdy poziom daje większy ładunek i szybszy lot, a co drugi następnego drona, razem pięć.

**Dron strażnik.** Gdy okazja za chwilę zniknie, leci po nią i przynosi część nagrody: połowę na pierwszym poziomie, całą na szóstym.

**Umowy.** Tablica **MIASTO** stoi przy alejce. Trzech klientów zamawia paczki i płaci więcej niż skup, ale dopiero za całą dostawę. Smak nie ma znaczenia. Wrzuć paczki w tablicę albo wyślij je ze skrzyni na zakładce **Miasto**. **Dron dostawczy** wozi je sam.

**Obierki.** Zbierają się w beczce obok leja. Rolnik ze wsi zabiera je sam i płaci 2 zł za każde 10 sztuk.

## Rozwój, smaki i złote ziemniaki

**Zamówienia.** Bieżące zamówienie pokazuje pasek w prawym dolnym rogu, gdy trzymasz **Tab**, i zakładka **Miasto**. Kolejne są większe i lepiej płatne: 12 paczek za 18 zł, 18 za 31 zł, 24 za 46 zł i tak dalej, do 120 paczek za 558 zł. Postęp przechodzi na następny dzień.

**Smaki.** Paprykę, ser i cebulę, ostre chilli oraz truflę kupujesz raz, na gałęzi **Smaki**. Każdy nowy smak podnosi cenę **wszystkich** paczek na stałe. Solniczka używa ich po kolei, więc skrzynia zapełnia się kolorowymi torebkami.

**Gdy nie grasz.** Gdy ktoś sprzedaje za Ciebie (kierowca, kurier, Hania albo nadwyżka do skupu), farma zarabia też po wyłączeniu gry. Na początku to 10% zwykłego tempa przez najwyżej 2 godziny.

**Nowa farma.** Od 250 000 zł przychodu możesz zacząć od nowa ze złotym ziemniakiem. Na drugi trzeba zarobić 2 miliony, na trzeci prawie 7. Każdy podnosi ceny i nagrody o 10% na stałe i dodaje 50 zł na start. Pola, maszyny, poziomy, smaki i gotówka przepadają, dlatego gra prosi o potwierdzenie. Pamiątki, otwarta piwnica, osiągnięcia i statystyki zostają.

## Pamiątki, piwnica i kronika

Dziadek zostawił po sobie **dwanaście pamiątek**. Osiem leży ukrytych na farmie i czasem błyśnie. Cztery dostaniesz za pracę: kupione pola, rekordowe bulwy, umowy z miastem i sprzedane paczki. Każda podnosi ceny towaru o 2% na stałe.

**Kronika** w menu pod **Esc** ma trzy zakładki. **Pamiątki** podpowiadają zagadką, gdzie szukać tych, których jeszcze nie masz. **Osiągnięcia** to 24 cele na pamiątkę, bez premii. **Statystyki** sumują wszystkie Twoje farmy z tego zapisu.

**Piwnica dziadka** stoi na wschód od garażu. Znalezione pamiątki trafiają na półki nad jej drzwiami. Komplet otwiera drzwi, kończy historię i podnosi ceny o kolejne 20%. Potem możesz grać dalej bez końca.

## Gdy produkcja stoi

| Problem | Co zrobić |
| --- | --- |
| Nie możesz zbierać | Masz pełne ręce, wiadro, taczkę lub zbiornik albo niesiesz inny towar. Opróżnij je prawym przyciskiem w skupie, leju lub skrzyni |
| Skrzynia na plony nie przyjmuje towaru | Sprawdź limit miejsc. Trafiają tu tylko surowe ziemniaki. Resztę wrzuć do skrzyni na towary w garażu |
| Rolnicy nie sadzą | Sprawdź, czy nie mają przerwy, i spójrz na gotówkę. Po opłaceniu sadzeniaków musi zostać na ich płacę, 1 zł za zadanie |
| Taśma z pola oddaje ziemniaki do skupu | Skrzynia na plony jest pełna. Kup podajnik do leja albo większą skrzynię, jeśli wolisz zostawić plon na chipsy |
| Maja niesie plon do skupu | Skrzynia na plony i lej są pełne. Zrób miejsce, jeśli wolisz zostawić ziemniaki na chipsy |
| Taśma stoi, a skrzynia na towary jest pełna | Sprzedaj wszystko klawiszem E w skupie albo powiększ skrzynię. Na stałe pomoże kierowca lub kurier |
| Maszyna nie kręci się, choć trzymasz korbę | Nic przed nią nie czeka albo zator jest dalej. Podpowiedź w lewym górnym rogu poda właściwą maszynę |
| Brakuje pieniędzy na sadzenie | Sadź dalej. Bez pieniędzy sadzisz własne ziemniaki za darmo |

## Zapis

Masz **trzy miejsca na farmy**. Na ekranie tytułowym **Kontynuuj** otwiera ostatnią, a **Zapisane farmy** pokazują rozdział, pieniądze, czas gry i datę zapisu każdej z nich. **Nowa gra** zajmuje wolne miejsce, więc niczego nie nadpisze. Zapis usuniesz czerwonym przyciskiem, po potwierdzeniu.

**Zapisz** w menu zapisuje grę, a **Wczytaj** otwiera ostatni zapis tej samej farmy. Po wczytaniu stracisz niezapisane zmiany.

Gra wczytuje zapisy ze wszystkich wcześniejszych wersji. W 0.18.0 stara farma zachowuje tyle samo pól, ale każde jest pięć razy większe i od razu pełne ziemniaków. Ziemniaki, które leżały na ziemi, zamieniają się w pieniądze. W 0.17.0 silniki starej farmy dostają za darmo tyle poziomów, żeby hala nie zwolniła. W 0.16.0 stara farma dostaje za darmo tyle taśm i poziomów Linii, żeby robić co najmniej tyle samo co dotąd. W 0.14.0 poziomy silników i szerokość taśmy zamieniają się w jedną Linię, co najmniej tak szybką jak dotąd, a pola od siódmego stają się złote. Stara farma dostaje w 0.13.0 wielkie pola: każde sześć grządek zamienia się w jedno pole pełne ziemniaków. Gracz zachowuje sprzęt do noszenia, w którym mieści się co najmniej tyle co dotąd, a ziemniaki z koszy, taśmy z pola i ziemi zamieniają się w pieniądze. Reszta zostaje. Nowy początek najlepiej zobaczysz w **nowej grze**. Farma z 0.11.0 zachowuje pola, ludzi, poziomy, przepisy i zapasy. Za automat z chipsami, skrobiarnię i oszczędne maszyny, których już nie ma, gra zwraca pieniądze. Farma z 0.10.0 zachowuje wszystko: wiadro staje się zbiornikiem, a zbierak mocą ssania na tym samym poziomie. W 0.9.0 towar z regału i stojaka trafia do jednej skrzyni, a jeśli się nie mieści, gra powiększa ją za darmo. Poziomy sadzarki, dozownika, kopaczki, drona deszczowego, stacji i regału zamieniają się w poziomy tego, co je zastąpiło. Zatrudnieni ludzie zostają na swoich stanowiskach. Towar ze starej skrzyni na końcu taśmy zostaje. Silniki kupione przed 0.7.1 dostają trzy dodatkowe poziomy, więc pracują tak szybko jak dotąd. Zapis z 0.6.0 zachowuje wszystko i zaczyna kronikę od znanych liczb. Zapis sprzed 0.6.0 to Farma 1, z kompletem sześciu maszyn, jeśli chipsownia była otwarta. Kupione maszyny stają się silnikami na tym samym poziomie. Towar ze starych stanowisk gra odkupuje, umyte i obrane ziemniaki wracają do surowych, a chipsy w wiadrze i na regale zmieniają się w paczki. Zachowujesz pola, zapasy i sprzęt, a za ulepszenia wycofane w 0.1.9 gra zwraca pełną cenę. W zapisach sprzed 0.1.8 chipsownia jest już otwarta. Przy przejściu z wersji 0.1–0.1.5 dotychczasowa sprzedaż zalicza się do pierwszego zamówienia. Po usunięciu magazynu B gra przenosi jego partie do wolnych skrzyń. Gdy wszystkie są zajęte, towar czeka w zapisanej kolejce. Wystarczy zwolnić miejsce. Za cztery usunięte urządzenia z poprzedniej wersji gra zwraca jednorazowo ich dotychczasowe ceny, łącznie do 422 zł.

Zapisy to `farma-v1.json`, `farma-v1-2.json` i `farma-v1-3.json` w katalogu Unity `Application.persistentDataPath`. Gra trzyma poprzednią kopię każdego z nich z rozszerzeniem `.bak`. Autozapis działa co 45 sekund gry, po zakupie i przy zamykaniu. Pliki zapisują się w tle, żeby gra się nie zatrzymywała.

## Sprawdzenie projektu

- W katalogu głównym uruchom `dotnet run --project Tests/Logic.csproj` z .NET 8. Testy korzystają z tych samych definicji co scena. SDK .NET 8 potrzebne jest tylko do tych testów.
- W Unity po starcie Play wybierz **Potato Empire → Sprawdź scenę podczas gry**. Test sprawdza URP, kamerę, trafianie w cele, trasę NavMesh, siedem odgłosów i serializację Unity. W osobnej scenie fizycznej wykonuje rzuty do kopii obu skrzyń bez ingerencji w stan farmy.
- [Projekt gry](GAME_DESIGN.md) · [Wyniki symulacji i testy ręczne](ROADMAP.md#weryfikacja-0180) · [Zasady rozwoju](AGENTS.md)
