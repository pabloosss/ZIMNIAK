# Potato Empire 0.10.0

Jednoosobowy symulator farmy i produkcji chipsów na PC. Zaczynasz z **5 zł**, jedną grządką i wiadrem na **20 ziemniaków**. Sprzedajesz ziemniaki po złotówce, dokupujesz grządki, a za **80 zł** otwierasz garaż dziadka z pierwszą maszyną. Pięć następnych kupujesz po kolei i z każdą sprzedajesz droższy towar, od umytych ziemniaków po paczki chipsów. Z czasem prowadzisz osiemnaście pól, zatrudniasz ośmioro pracowników i kierowcę, i automatyzujesz wszystko od sadzenia po wysyłkę. Po drodze szukasz dwunastu pamiątek po dziadku Stefanie, bo tylko one otwierają jego piwnicę.

**Nie wiesz, co dalej?** Panel w lewym górnym rogu pokazuje następny krok kampanii, jego cenę i miejsce zakupu.

## Instrukcja gry

[Uruchomienie](#uruchomienie-na-pc) · [Pierwsza sprzedaż](#pierwsza-partia) · [Sterowanie](#sterowanie) · [Taśma w przetwórni](#taśma-w-przetwórni) · [Pola](#rozbudowa-gospodarstwa) · [Taśma z pola](#taśma-z-pola) · [Skrzynia na plony](#skrzynia-na-plony) · [Skrzynia na towary](#skrzynia-na-towary) · [Sklep](#ulepszenia-i-automatyzacja) · [Pracownicy](#pracownicy) · [Plan pod Tabem](#plan-farmy-pod-tabem) · [Rozwój](#rozwój-smaki-i-złote-ziemniaki) · [Pamiątki i kronika](#pamiątki-piwnica-i-kronika) · [Pomoc](#gdy-produkcja-stoi) · [Zapis](#zapis)

**Droga ziemniaka**

Na początku: grządka → wiadro → **SKUP**

Po otwarciu garażu: grządka → wiadro → lej → maszyny, które już masz → skrzynia na towary → **SKUP**

Z taśmą z pola: grządka → kosz przy polu → taśma nad drogą → skrzynia na plony → podajnik → lej → maszyny → skrzynia na towary → kierowca

Pierwszą partię zanieś prosto z pola do skupu. Jeśli chcesz najpierw zebrać więcej plonów, w skrzyni na plony, na lewo od grządek, masz **100 miejsc** na nieobrane ziemniaki.

[Sprawdź ceny i efekty wszystkich ulepszeń](GAME_DESIGN.md#ulepszenia-w-wersji-0100)

## Uruchomienie na PC

1. Pobierz [projekt Unity w pliku ZIP](https://github.com/pabloosss/ZIMNIAK/archive/refs/heads/main.zip) i rozpakuj archiwum. Możesz też sklonować repozytorium.
2. W Unity Hub dodaj folder zawierający jednocześnie `Assets`, `Packages` i `ProjectSettings`. Wybierz Unity **6000.2.5f1**. Przy pierwszym imporcie edytor pobierze pakiety, w tym URP 17.
3. Poczekaj na kompilację i utworzenie ustawień renderowania. Otwórz scenę [Farma.unity](Assets/Scenes/Farma.unity) w folderze **Assets → Scenes** i kliknij **Play**. Świat powstaje w chwili startu. Przed włączeniem Play scena zawiera kontroler gry.
4. Kliknij widok Game, aby przejąć mysz. Na ekranie tytułowym wybierz **Nowa gra** albo **Kontynuuj**.

Jeżeli po imporcie w projekcie brakuje ustawień URP, wybierz **Potato Empire → Przygotuj projekt**. Od wersji 0.2.1 to samo polecenie włącza liniową przestrzeń kolorów, poświatę i miękkie cienie w zagłębieniach. Dzieje się to samo przy pierwszym otwarciu, dlatego Unity może raz przetworzyć tekstury na nowo. Do zbudowania wersji Windows wybierz File → Build Settings → PC, Mac & Linux Standalone → Windows → Build. Scena Farma jest już na liście.

## Pierwsza partia

Na początek wystarczy jedna grządka odmiany **Złota**. LPM i PPM oznaczają lewy i prawy przycisk myszy.

1. **Posadź.** Wyceluj w grządkę przed sobą. Kliknij LPM, żeby przekopać ziemię. Przytrzymaj LPM lub E, wyceluj w bruzdę i puść przycisk. Sadzeniaki kosztują 1 zł.
2. **Podlej i użyźnij.** Przytrzymaj LPM lub E i przeprowadź strumień przez trzy bruzdy. Kiedy ziemia ściemnieje i pojawi się podpowiedź o nawozie, kliknij jeszcze raz. Nawóz kosztuje 1 zł. Od podlania do zbioru miną 22 sekundy.
3. **Zbierz pięć ziemniaków.** Gdy na tablicy zaświeci się złota lampka, przytrzymaj LPM lub E i puść. Krótkie naciśnięcie zostawi bulwy blisko grządki. Ruch myszą w górę wyrzuci je dalej. Przytrzymaj E i przesuń celownik po ziemniakach, żeby zebrać je do wiadra.
4. **Sprzedaj ziemniaki.** Zanieś wiadro do czerwonego stoiska **SKUP** i naciśnij E. Zwykły ziemniak kosztuje 1 zł, a nawożony 1,50 zł. Pasek w prawym dolnym rogu pokazuje, ile brakuje do garażu z myjką.
5. **Otwórz garaż.** Kupuj kolejne grządki przy tabliczce na polu i pierwszy sprzęt w sklepie. Gdy masz 80 zł, podejdź do drewnianej bramy garażu i naciśnij E. W środku stoi taśma z pierwszą maszyną, myjką.
6. **Umyj ziemniaki.** Wyceluj w żółty lej po lewej i naciśnij E. Podejdź do myjki i klikaj LPM, gdy wskaźnik jest na zielonym polu. Czyste ziemniaki wpadną do skrzyni **TOWARY** po prawej. Naciśnij przy niej E, wybierz towar z listy i sprzedaj go w **SKUPIE**.
7. **Kupuj następne maszyny.** Przy taśmie czeka skrzynia z nazwą i ceną kolejnej maszyny. Naciśnij przy niej E albo kup ją w **SKLEPIE**, w dziale **Maszyny**. Kręcisz nią tak samo jak myjką.
   Nie chcesz kręcić? Naciśnij przy maszynie **F** i kup tani silnik. Pierwszy kosztuje 30 zł.
8. **Zapakuj chipsy.** Szósta maszyna, pakowarka, robi paczki. Od tej chwili przyjmujesz zamówienia i umowy z miastem.

**Czy przerabianie się opłaca?** Każda maszyna podnosi cenę tego samego ziemniaka. Ceny pierwszego dnia, przy jakości od 95:

| Towar | Potrzebna maszyna | Cena maszyny | Cena za sztukę | Materiały na sztukę |
| --- | --- | ---: | ---: | ---: |
| Surowe ziemniaki | – | – | 1,50 zł | – |
| Umyte ziemniaki | Myjka z garażem | 80 zł | 2,25 zł | – |
| Obrane ziemniaki | Obieraczka | 50 zł | 2,90 zł | – |
| Plasterki | Krajalnica | 75 zł | 3,50 zł | – |
| Chipsy bez soli | Frytkownica | 110 zł | 4,40 zł | 0,40 zł |
| Solone chipsy | Solniczka | 130 zł | 5 zł | 0,60 zł |
| Paczki chipsów | Pakowarka | 170 zł | 7 zł | 1,60 zł |

Przy obróbce silnikami dochodzi prąd, najwyżej 60 gr na paczkę. Surowe ziemniaki możesz sprzedawać zawsze.

## Sterowanie

Wyceluj w przedmiot, żeby zobaczyć dostępne czynności. Przy skrzyniach klawisze R i F mają inne działanie niż na polu.

| Gdzie | Klawisz | Działanie |
| --- | --- | --- |
| Na farmie | B | Zadzwoń dzwonem na polu |
| Na farmie | K | Okno pracowników |
| Na farmie | J | Kronika: pamiątki, osiągnięcia i statystyki |
| Przy koszu obok pola | E | Wsyp ziemniaki na taśmę z pola. Możesz je też wrzucić |
| Przy pamiątce | E | Podnieś ją i przeczytaj, skąd się wzięła |
| Na farmie | Tab, a z nim 1, 2 lub 3 | Plan farmy i szybki zakup z planu |
| Na farmie | WASD, mysz, lewy Shift | Chodź, rozglądaj się i biegaj |
| Przy grządce, sklepie lub skupie | LPM lub E | Wykonaj czynność z podpowiedzi |
| Przy pustej lub przekopanej grządce | R | Zmień odmianę dla kolejnych nasadzeń na całym polu |
| Przy grządce | F | Przełącz całe pole między pracą ręczną a automatyką |
| Przy skrzyni na towary | E | Włóż wszystko z wiadra. Z pustymi rękami otwórz listę towarów |
| Przy skrzyni na towary | R / F | Otwórz listę / kup większą skrzynię |
| Przy skrzyni na plony | E, Q / R | Wsyp lub nabierz, przełóż jedną sztukę / dopełnij wiadro |
| Przy skrzyni na plony | F | Włącz lub zatrzymaj podajnik do leja |
| W skupie | E / F | Sprzedaj towar z wiadra / sprzedaj wszystko ze skrzyni na towary |
| Na farmie | Przytrzymaj Tab | Sprawdź obciążenie maszyn, blokady i wartość towaru w skrzyni |
| Przy maszynie na taśmie | LPM lub E | Kręć korbą. Trafiaj w zielone pole albo przytrzymaj |
| Przy leju | E | Wsyp ziemniaki |
| Przy maszynie | F | Kup silnik lub jego następny poziom |
| Przy skrzyni z następną maszyną | E | Kup i postaw maszynę |
| Wszędzie | P | Zatrzymaj lub wznów grę. Ten sam przycisk jest w sklepie i w menu |
| Przy aucie kierowcy | E | Przełóż towar z wiadra na auto. Bez towaru w wiadrze wyślij auto od razu |
| Na farmie | Esc / F5 / F9 | Menu z ustawieniami i powrotem na ekran tytułowy / zapis / wczytanie |
| We wstępie | LPM, E lub spacja / Esc | Dalej / pomiń |

**Farma nie czeka.** Kiedy kupujesz ulepszenia albo otwierasz menu, ziemniaki rosną, taśma jedzie, a kierowca wozi towar. Grę zatrzymuje tylko pauza.

### Podnoszenie i rzucanie

Każdego ziemniaka możesz podnieść i rzucić osobno. Do wiadra mieszczą się bulwy z różnych grządek, o ile są na tym samym etapie obróbki. Po połączeniu partii gra uśrednia ich jakość.

| Przycisk | Co się stanie |
| --- | --- |
| LPM na ziemniaku | Chwyt do prawej dłoni |
| E na ziemniaku | Włóż do niesionego wiadra. Przytrzymaj E i prowadź celownik po kolejnych sztukach. Gdy wiadro stoi na ziemi, E podnosi ziemniaka do dłoni |
| Q poza skrzyniami | Wyjmij całą bulwę z niesionego wiadra. Jeśli partia jest częściowo obrobiona, najpierw zakończ etap |
| E z ziemniakiem w dłoni | Włożenie do niesionego lub wskazanego wiadra |
| LPM / PPM z ziemniakiem w dłoni | Rzut / upuszczenie. Celowanie w skrzynię lub odstawione wiadro pokazuje tor i wspomaga rzut |
| PPM z pustą prawą dłonią | Odstawienie wiadra na wolnym miejscu |
| E na odstawionym wiadrze | Podniesienie całego wiadra |
| LPM na podświetlonej bulwie w odstawionym wiadrze | Wyjęcie tej konkretnej sztuki |

## Taśma w przetwórni

Cała produkcja jedzie po jednej taśmie, od lewej do prawej. Niczego nie przenosisz między maszynami. Na początku stoi tylko myjka. Ziemniaki przejeżdżają obok pustych miejsc prosto do skrzyni na towary.

| Kolejność | Co robi | Co widać |
| --- | --- | --- |
| Lej | Podaje surowe ziemniaki na taśmę | Ziemniaki ubywają w leju |
| 1. Myjka | Czyści ziemniaki | Obrotowe szczotki i woda |
| 2. Obieraczka | Zdejmuje skórkę | Kręcący się bęben |
| 3. Krajalnica | Kroi na plastry | Nóż na kole |
| 4. Frytkownica | Smaży na złoto | Olej, para i komin |
| 5. Solniczka | Nadaje wybrany smak | Potrząsany pojemnik |
| 6. Pakowarka | Zamyka w folii | Rolka folii i prasa |
| Skrzynia na towary | Zbiera 250 sztuk dowolnego towaru, po ulepszeniach do 3250 | Długa skrzynia z otwartym wiekiem i licznikiem |

**Korba.** Klikaj LPM, gdy wskaźnik jest na zielonym polu. Trzy dobre obroty z rzędu dodają jeden rząd na obrót, najwyżej trzy. Za wczesne kliknięcie zeruje serię. Możesz też trzymać przycisk, wtedy maszyna pracuje wolniej i bez serii. Dobry obrót frytkownicy dodaje 5 punktów jakości. Chipsy się nie przypalają.

**Miejsce między maszynami.** Przed maszyną z korbą mieści się 20 rzędów. Możesz umyć cały lej, a dopiero potem podejść do obieraczki. Gdy miejsca zabraknie, podpowiedź pokaże, którą maszyną zakręcić.

**Silnik** kupisz klawiszem **F** przy maszynie albo w sklepie, w dziale **Maszyny**. Kręci sam, na początku powoli: ma 40% pełnej szybkości. Każdy poziom dodaje 20 punktów, więc pełną szybkość ma czwarty. Korbą możesz mu w każdej chwili pomóc.

| Silnik | Pierwszy poziom |
| --- | ---: |
| Myjka | 30 zł |
| Obieraczka | 40 zł |
| Krajalnica | 50 zł |
| Frytkownica | 80 zł |
| Solniczka | 65 zł |
| Pakowarka | 110 zł |

**Rozpęd.** Gdy paczki spadają bez przerwy, cała linia przyspiesza, najwyżej o 30%. Pokazuje to zegar na ścianie.

**Rekordowa bulwa.** Co 45. rząd wiezie dużą, złotą bulwę. Kliknij ją, zanim zniknie w pakowarce, a dostaniesz premię.

**Lampka na maszynie.** Zielona oznacza pracę, czerwona zator. Zajmij się nim najpierw, bo rzędy z tyłu nie ruszą, dopóki przód nie zwolni miejsca.

## Rozbudowa gospodarstwa

Grządki kupujesz pojedynczo. Podejdź do tabliczki **NOWA GRZĄDKA** i naciśnij **E** albo kup ją w sklepie w dziale **Pole**. Druga grządka kosztuje 10 zł, a każda następna o 40% więcej. Trzy grządki tworzą jedno pole, a na mapie jest miejsce na osiemnaście pól, czyli 54 grządki.

**Za starym płotem.** Po trzydziestej grządce płot na końcu farmy znika i odsłania osiem nowych pól. Grządki za nim drożeją wolniej, o 16% na sztuce.

**Więcej z tych samych grządek.** Każde z tych ulepszeń działa inaczej:

- **Dzwon na polu** (120 zł): naciśnij **B**, a całe pole pracuje dwa razy szybciej przez 15 sekund. Każdy poziom to 5 sekund więcej. Potem dzwon odpoczywa minutę.
- **Podwójny plon** (700 zł): część grządek rodzi dwa razy więcej. Poznasz je po złotej ramie.
- **Ule** (2 500 zł): pszczoły co chwilę kończą wzrost całego pola.
- **Cieńsze plasterki** (500 zł, dział **Maszyny**): więcej chipsów z tych samych ziemniaków, 10% na poziom.

**Zasiewy** ustawisz w sklepie w dziale **Pole**, przyciskiem **Co sadzić na polach**. Możesz też podejść z wolną prawą dłonią do pustej lub przekopanej grządki i nacisnąć **R**. Zmiana dotyczy kolejnych nasadzeń na całym polu.

| Odmiana | Wzrost bez ulepszeń | Plon zwykły / z nawozem | Kiedy warto |
| --- | ---: | ---: | --- |
| Złota | 22 s | 4 / 5 | Na start. Z nawozem daje jakość 100. |
| Wczesna | 15 s | 3 / 4 | Gdy zależy Ci na szybkim uzupełnieniu zapasów. |
| Olbrzym | 34 s | 6 / 7 | Gdy masz dużo grządek i mało rąk do zbioru. |

**F przy grządce** zmienia tryb pracy całego pola. W trybie ręcznym pracownicy i drony omijają pole.

**Lampki na tablicy** odpowiadają trzem grządkom. Niebieska oznacza, że trzeba podlać ziemię, zielona oznacza wzrost, a złota zapowiada zbiory.

## Taśma z pola

**Taśma z pola** to koniec biegania z wiadrem do skrzyni. Kupisz ją w dziale **Pole** za 240 zł, w połowie czwartego rozdziału. Przy każdym podłączonym polu staje kosz. Wsyp do niego ziemniaki, a podnośnik wciągnie je na taśmę nad drogą i zawiezie prosto do skrzyni na plony.

- Pierwszy zakup podłącza trzy pola, każdy następny poziom kolejne. Szesnaście poziomów wystarcza na wszystkie osiemnaście.
- Kosz mieści **120 ziemniaków**. Na tabliczce widać, ile w nim jest.
- Z kosza korzystają też rolnicy i drony. Mają bliżej, więc zbierają szybciej.
- Gdy skrzynia na plony jest pełna, taśma oddaje nadmiar prosto do skupu. Lampka nad zakrętem świeci wtedy na żółto. Kosze nigdy nie czekają.
- Jakość ziemniaków się nie zmienia. Taśmę zatrzymasz przełącznikiem w sklepie.

## Skrzynia na plony

Jest jedna i stoi na lewo od grządek. Mieści **100 surowych ziemniaków**, a każdy poziom z działu **Pole** dodaje 100 miejsc, do 900.

| Klawisz | Działanie |
| --- | --- |
| E | Odłóż ziemniaka z dłoni lub wsyp zawartość wiadra. Jeśli w skrzyni są 3 wolne miejsca, wsypiesz 3 ziemniaki, a pozostałe 17 zostanie w wiadrze |
| LPM | Z wolną prawą dłonią działa jak E. Z ziemniakiem w dłoni rzucasz do skrzyni |
| E z pustym wiadrem | Nabierz do pełnego wiadra |
| R | Dobierz zgodne ziemniaki do częściowo pełnego wiadra |
| Q | Przełóż jedną sztukę. Z pustym wiadrem lub bez wiadra wyjmij jedną do prawej dłoni |
| F | Po zakupie podajnika włącz lub zatrzymaj dopływ do leja |

## Skrzynia na towary

Na końcu taśmy stoi jedna duża skrzynia **TOWARY**. Wpada do niej wszystko, co zrobią maszyny, a Ty możesz dorzucić każdy inny towar, także surowe ziemniaki. Rodzaje się nie mieszają i nie blokują.

- **E** wkłada wszystko z wiadra. Z pustymi rękami otwiera **listę**: rodzaj towaru, liczba sztuk, jakość i przycisk **Weź** z liczbą, która zmieści się w wiadrze.
- **R** otwiera listę także wtedy, gdy coś niesiesz.
- **F** powiększa skrzynię. Na początku mieści **250 sztuk**, a każdy poziom dodaje 250, do 3250. Skrzynia robi się wtedy dłuższa. Pierwszy poziom kosztuje 80 zł.
- Ziemniaka możesz też wrzucić z daleka. Zielony tor oznacza wolne miejsce, pomarańczowy ostrzega przed odbiciem.

Z tej samej skrzyni biorą kierowca, kurier, automat, dron dostawczy i Hania. Nikt nie musi niczego przenosić między magazynami.

W **SKUPIE** naciśnij **E**, żeby sprzedać towar z wiadra. **F** sprzedaje od razu wszystko ze skrzyni. Wycenę widać przed sprzedażą. Każda sprzedana paczka zalicza się do bieżącego **zamówienia**. Pierwsze to 12 paczek za 18 zł. Doba w grze trwa osiem minut.

## Ulepszenia i automatyzacja

Sklep otwiera się na stronie **Polecane**. Jest tam jeden duży zakup, który teraz da Ci najwięcej, i dwa mniejsze. Niżej widać drogę ziemniaka i miejsce, które ją hamuje. Jeśli nie chcesz się zastanawiać, kupuj stąd.

Pozostałe działy mają własny kolor i kilka dużych obrazków na półkach. Na obrazku jest nazwa, poziom i cena. Kliknij go, a po prawej zobaczysz jedno zdanie, zmianę „teraz → po zakupie” i duży przycisk. Zielona cena oznacza, że już Cię na nią stać. Liczba na zakładce mówi, ile rzeczy możesz kupić od razu, a czerwona chorągiewka pokazuje cel kampanii. Działy i ulepszenia dochodzą razem z rozdziałami.

| Dział | Co w nim jest |
| --- | --- |
| Polecane | Najlepszy zakup, dwa tańsze i skrót tego, jak działa farma |
| Pole | Grządki, żyzna gleba, zraszacze, podwójny plon, ule, skrzynia na plony, dzwon, narzędzia rolników, taśma z pola, wiadro, zbierak, buty |
| Ludzie | Zatrudnianie, szkolenia, przydział pracy i przerwy |
| Maszyny | Silniki w kolejności taśmy, cieńsze plasterki, szersza taśma, wszystkie silniki, oszczędne maszyny, podajnik, skrzynia na towary |
| Sprzedaż | Kierowca, kurier, nadwyżka do skupu, automat, marka, zaufanie klientów, skrobiarnia |
| Drony | Zbieracze, strażnik i dron dostawczy |
| Smaki | Droższe przepisy, moda dnia i zamówienia |
| Miasto | Umowy na paczki i obierki |
| Od nowa | Zarobek przy wyłączonej grze i złote ziemniaki |

**Jedno zamiast dwóch.** Ulepszenia, które robiły prawie to samo, są teraz jednym zakupem. Większy poziom daje coś nowego:

| Ulepszenie | Co dochodzi razem z poziomami |
| --- | --- |
| Kierowca | Większy ładunek i szybsze auto |
| Drony zbieracze | Większy ładunek, a co drugi poziom następny dron, razem pięć |
| Zraszacze | Od ósmego poziomu szklarnia |
| Kurier | Od piątego poziomu premia za każde 20 paczek |
| Oszczędne maszyny | Mniej oleju i mniej prądu |
| Marka | Od dwunastego poziomu dopłata za najlepszą jakość |
| Zaufanie klientów | Od piątego poziomu lepiej płaci też miasto |

**Większe wiadro** kupisz w dziale **Pole**. Na początku mieści 20 sztuk, a każdy poziom dodaje 10, najwyżej do 100.

### Pracownicy

Klawisz **K** otwiera okno pracowników z każdego miejsca. Widać w nim, kto co teraz robi. Każdą osobę możesz wyszkolić, przenieść do innej pracy albo wysłać na przerwę.

| Kto | Cena | Ulubiona praca |
| --- | ---: | --- |
| **Maja** | 60 zł | Od drugiego rozdziału. Zawsze dba o pole: kopie, sadzi, podlewa, nawozi, strząsa stonkę i zbiera. Wybierasz, czy nosi plon do skrzyni (z taśmą z pola: do kosza), czy do leja |
| **Olek** | 150 zł | Pole, od trzeciego rozdziału |
| **Franek** | 450 zł | Pole, od czwartego rozdziału |
| **Zosia** | 1 800 zł | Pole, od piątego rozdziału |
| **Staszek** | 12 000 zł | Pole, od siódmego rozdziału |
| **Bartek** | 280 zł | Noszenie: robi to, czego nie robi jeszcze maszyna. Dosypuje do leja, oddaje obierki, sprzedaje nadwyżkę ziemniaków i zbiera rozsypane |
| **Kasia** | 2 400 zł | Taśma: kręci korbą albo przyspiesza maszynę, na którą czeka reszta |
| **Hania** | 8 000 zł | Stoisko: sprzedaje towar ze skrzyni i nadmiar ziemniaków |
| **Kierowca** | 340 zł | Wozi towar do miasta. Wybierasz, co ma zabierać |

Wszyscy poza Mają i kierowcą mogą robić każdą z czterech prac. Swoją ulubioną, z gwiazdką, wykonują o połowę szybciej. Szkolenie dodaje 20% szybkości. Za każde skończone zadanie dostają 1 zł. Kto nie ma nic do roboty na swoim stanowisku, idzie pomagać na pole i wraca, gdy praca się pojawi.

**Narzędzia rolników.** Na grządkach pracują tylko ludzie. Dawna sadzarka, dozownik i kopaczka są teraz sprzętem, który rolnicy wożą przy taczkach. Każdy z 12 poziomów daje wszystkim +20% szybkości. Od trzeciego rolnik kopie, sadzi, podlewa i nawozi całą grządkę za jednym podejściem, a od szóstego całe pole. Mała część ziemniaków zostaje w ziemi i wychodzi na wierzch po zbiorze. Zbiorą je drony, a bez nich rolnicy.

### Plan farmy pod Tabem

Przytrzymaj **Tab**, żeby zobaczyć całą drogę ziemniaka: pole, taśmę z pola, plony, maszyny, towary i sprzedaż. Przy każdym miejscu widać tempo z ostatniej minuty albo zapas, zapełnienie i liczbę osób. Miejsce, które hamuje resztę, jest czerwone. Niżej jest taśma na żywo, lista wszystkich pracujących i trzy polecane zakupy. Kupisz je bez wchodzenia do sklepu: trzymaj **Tab** i naciśnij **1**, **2** albo **3**.

### Kto sprzedaje za Ciebie

**Kierowca** ma własne auto przy wschodniej bramie. Sam ładuje towar, jedzie do miasta i wraca z pieniędzmi. Rusza z pełnym autem albo po 12 sekundach czekania. W dziale **Sprzedaż** albo **Ludzie** wybierzesz, czy ma wozić wszystko, tylko towar, czy tylko ziemniaki. Po otwarciu garażu zostawia w skrzyni na plony 60 ziemniaków dla taśmy.

| Kto | Co sprzedaje | Cena | Tempo | Ograniczenie |
| --- | --- | --- | --- | --- |
| **Kierowca** | Wszystko ze skrzyni na towary i ziemniaki ze skrzyni na plony | O 20% wyższa | Kurs do miasta trwa 40 s, z każdym poziomem krócej | Mieści 20 sztuk, z każdym poziomem o 10 więcej |
| **Kurier** | Wszystko ze skrzyni na towary naraz | Zwykła, od piątego poziomu z premią | Co 30 s | Nie bierze plonów z pola |
| **Nadwyżka do skupu** | Tylko surowe ziemniaki | Zwykła | Co 12 s | 10 sztuk na poziom |
| **Automat z chipsami** | Pojedyncze paczki | O 2 zł wyższa | Po jednej | Wolny przy dużej produkcji |
| **Dron dostawczy** | Paczki zamówione w umowach z miastem | Według umowy | Co 10 s | Nie sprzedaje niczego poza umowami |

Wszystkich możesz mieć naraz. Każdego włączysz i zatrzymasz osobno w dziale **Sprzedaż**.

**Co przyspieszyć?** Przytrzymaj **Tab** i sprawdź, które miejsce jest czerwone. Najwolniejsza maszyna wyznacza tempo całej linii.

**Koszt prądu.** Za każde 10 sztuk obrobionych przez silnik płacisz 1 zł. Praca ręczna i postój maszyn nie zużywają prądu.

**Szersza taśma.** Na początku w rzędzie jadą dwie sztuki. Każdy poziom dodaje jedną, a cała linia robi więcej w tym samym czasie.

## Drony, stonka i miasto

**Stonka.** Od dwóch pełnych pól na grządkach siada stonka i zjada ziemniaki z najbliższego zbioru. Czerwony wykrzyknik pokazuje, gdzie. Podejdź i kliknij, zanim plon dojrzeje. Dostaniesz złotówkę za owada. Kampania tego nie wymaga. **Dron strażnik** robi to za Ciebie.

**Drony zbieracze.** Pierwszy dron kosztuje 420 zł i pojawia się w kampanii po kierowcy. Zbiera ziemniaki rozsypane obok grządek i w całym obejściu, także te, które Ci wypadły. Omija pola w trybie ręcznym i wnętrze garażu. Każdy poziom daje większy ładunek i szybszy lot, a co drugi następnego drona, razem pięć. Drony włączasz i zatrzymujesz w dziale **Drony**.

**Umowy.** Tablica **MIASTO** stoi przy alejce za sklepem. Trzech klientów zamawia paczki o konkretnym smaku i płaci więcej niż skup, ale dopiero za całą dostawę. Podejdź z paczkami w wiadrze albo wyślij je ze skrzyni w dziale **Miasto**. **Dron dostawczy** wozi je sam. Jeśli nie robisz danego smaku, oferta zmieni się po 4 minutach.

**Obierki.** Zbierają się w beczce obok leja. Oddaj je rolnikowi za 2 zł za 10 sztuk albo kup **skrobiarnię**, która płaci więcej i pracuje sama.

## Rozwój, smaki i złote ziemniaki

**Zamówienia.** Pasek w prawym dolnym rogu pokazuje bieżące zamówienie. Kolejne są większe i lepiej płatne: 12 paczek za 18 zł, 18 za 31 zł, 24 za 46 zł i tak dalej, do 120 paczek za 558 zł. Postęp przechodzi na następny dzień.

**Smaki.** Paprykę, ser i cebulę, ostre chilli oraz truflę kupujesz raz. Wybrany smak nadaje solniczka. Gotowe paczki go zachowują, nawet jeśli potem zmienisz przepis. Każdego dnia jeden z płatnych smaków jest w modzie i sprzedaje się o połowę drożej.

**Gdy nie grasz.** Z kierowcą, kurierem lub automatem z chipsami farma zarabia też po wyłączeniu gry. Na początku to 10% zwykłego tempa przez najwyżej 2 godziny.

**Nowa farma.** Od 15 000 zł przychodu możesz zacząć od nowa ze złotym ziemniakiem. Każdy podnosi ceny i nagrody o 10% na stałe i dodaje 50 zł na start. Grządki, maszyny, poziomy, smaki i gotówka przepadają, dlatego gra prosi o potwierdzenie. Pamiątki, otwarta piwnica, osiągnięcia i statystyki zostają.

## Pamiątki, piwnica i kronika

Dziadek zostawił po sobie **dwanaście pamiątek**. Osiem leży ukrytych na farmie i czasem błyśnie. Cztery dostaniesz za pracę: przekopane grządki, rekordowe bulwy, umowy z miastem i sprzedane paczki. Każda podnosi ceny towaru o 2% na stałe.

**Kronika** pod klawiszem **J** ma trzy zakładki. **Pamiątki** podpowiadają zagadką, gdzie szukać tych, których jeszcze nie masz. **Osiągnięcia** to 24 cele na pamiątkę, bez premii. **Statystyki** sumują wszystkie Twoje farmy z tego zapisu.

**Piwnica dziadka** stoi na wschód od garażu. Znalezione pamiątki trafiają na półki nad jej drzwiami. Komplet otwiera drzwi, kończy historię i podnosi ceny o kolejne 20%. Potem możesz grać dalej bez końca.

## Gdy produkcja stoi

| Problem | Co zrobić |
| --- | --- |
| Nie mogę zebrać kolejnego ziemniaka | Sprawdź, czy niesiesz wiadro, masz w nim miejsce i zbierasz ten sam produkt. |
| Skrzynia na plony nie przyjmuje towaru | Sprawdź limit miejsc. Trafiają tu tylko surowe ziemniaki. Umyte, obrane i paczki włóż do skrzyni na towary w garażu |
| Rolnicy nie sadzą lub nie nawożą | Sprawdź tryb pola i gotówkę. Po opłaceniu sadzeniaków lub nawozu musi zostać na ich płacę, 1 zł za zadanie |
| Taśma z pola oddaje ziemniaki do skupu | Skrzynia na plony jest pełna. Kup podajnik do leja albo większą skrzynię, jeśli wolisz zostawić plon na chipsy |
| Maja niesie plon do skupu | Skrzynia na plony i lej są pełne. Zrób miejsce, jeśli wolisz zostawić ziemniaki na chipsy |
| Taśma stoi, a skrzynia na towary jest pełna | Sprzedaj wszystko klawiszem F w skupie albo powiększ skrzynię klawiszem F. Na stałe pomoże kierowca lub kurier |
| Maszyna nie kręci się mimo klikania | Nic przed nią nie czeka albo zator jest dalej. Podpowiedź pod wskaźnikiem poda właściwą maszynę |
| Brakuje pieniędzy na sadzenie | Sprzedaj surowe ziemniaki lub paczki. Gdy nie masz ani złotówki i nic do sprzedaży w wiadrze, przytrzymaj E przez 3 sekundy w skupie, żeby zarobić 3 zł za rozładunek |

## Zapis

Masz **trzy miejsca na farmy**. Na ekranie tytułowym **Kontynuuj** otwiera ostatnią, a **Zapisane farmy** pokazują rozdział, pieniądze, czas gry i datę zapisu każdej z nich. **Nowa gra** zajmuje wolne miejsce, więc niczego nie nadpisze. Zapis usuniesz czerwonym przyciskiem, po potwierdzeniu.

**F5** zapisuje grę, a **F9** wczytuje ostatni zapis tej samej farmy. Po wczytaniu stracisz niezapisane zmiany.

Format 21 wczytuje zapisy ze wszystkich wcześniejszych wersji. Farma z 0.9.1 zachowuje wszystko i dostaje miejsce na nowe pola. W 0.9.0 towar z regału i stojaka trafia do jednej skrzyni, a jeśli się nie mieści, gra powiększa ją za darmo. Poziomy sadzarki, dozownika, kopaczki, drona deszczowego, stacji i regału zamieniają się w poziomy tego, co je zastąpiło. Zatrudnieni ludzie zostają na swoich stanowiskach. Towar ze starej skrzyni na końcu taśmy zostaje. Silniki kupione przed 0.7.1 dostają trzy dodatkowe poziomy, więc pracują tak szybko jak dotąd. Zapis z 0.6.0 zachowuje wszystko i zaczyna kronikę od znanych liczb. Zapis sprzed 0.6.0 to Farma 1, z kompletem sześciu maszyn, jeśli chipsownia była otwarta. Kupione maszyny stają się silnikami na tym samym poziomie. Towar ze starych stanowisk gra odkupuje, umyte i obrane ziemniaki wracają do surowych, a chipsy w wiadrze i na regale zmieniają się w paczki. Zachowujesz pola, zapasy i sprzęt, a za ulepszenia wycofane w 0.1.9 gra zwraca pełną cenę. W zapisach sprzed 0.1.8 chipsownia jest już otwarta. Przy przejściu z wersji 0.1–0.1.5 dotychczasowa sprzedaż zalicza się do pierwszego zamówienia. Po usunięciu magazynu B gra przenosi jego partie do wolnych skrzyń. Gdy wszystkie są zajęte, towar czeka w zapisanej kolejce. Wystarczy zwolnić miejsce. Za cztery usunięte urządzenia z poprzedniej wersji gra zwraca jednorazowo ich dotychczasowe ceny, łącznie do 422 zł.

Zapisy to `farma-v1.json`, `farma-v1-2.json` i `farma-v1-3.json` w katalogu Unity `Application.persistentDataPath`. Gra trzyma poprzednią kopię każdego z nich z rozszerzeniem `.bak`. Autozapis działa co 45 sekund gry, po zakupie i przy zamykaniu. Pliki zapisują się w tle, żeby gra się nie zatrzymywała.

## Sprawdzenie projektu

- W katalogu głównym uruchom `dotnet run --project Tests/Logic.csproj` z .NET 8. Testy korzystają z tych samych definicji co scena. SDK .NET 8 potrzebne jest tylko do tych testów.
- W Unity po starcie Play wybierz **Potato Empire → Sprawdź scenę podczas gry**. Test sprawdza URP, kamerę, trafianie w cele, trasę NavMesh, siedem odgłosów i serializację Unity. W osobnej scenie fizycznej wykonuje 40 rzutów do kopii obu skrzyń bez ingerencji w stan farmy.
- [Projekt gry](GAME_DESIGN.md) · [Wyniki symulacji i testy ręczne](ROADMAP.md#weryfikacja-090) · [Zasady rozwoju](AGENTS.md)
