# Potato Empire 0.1.8

Jednoosobowy symulator farmy i produkcji chipsów na PC. Zaczynasz z **18 zł**, trzema grządkami i wiadrem na **20 ziemniaków**. Najpierw sprzedajesz surowe ziemniaki, a za zarobione **150 zł** otwierasz w garażu chipsownię. Z czasem możesz prowadzić cztery pola, zatrudnić Maję i zautomatyzować produkcję od sadzenia po wysyłkę.

## Instrukcja gry

[Uruchomienie](#uruchomienie-na-pc) · [Pierwsza sprzedaż](#pierwsza-partia) · [Sterowanie](#sterowanie) · [Praca w garażu](#praca-przy-blacie) · [Pola](#rozbudowa-gospodarstwa) · [Magazyn](#magazyn-przy-polu) · [Regał i wysyłka](#regał-i-wysyłka) · [Automatyzacja](#ulepszenia-i-automatyzacja) · [Rozwój](#rozwój-smaki-i-złote-ziemniaki) · [Pomoc](#gdy-produkcja-stoi) · [Zapis](#zapis)

**Droga ziemniaka**

Na początku: grządka → wiadro → **SKUP**

Po otwarciu chipsowni: grządka → wiadro → zlew → obieranie → krojenie → garnek → solenie → pakowanie → **SKUP**

Pierwszą partię zanieś prosto z pola do skupu. Jeśli chcesz najpierw zebrać więcej plonów, w magazynie na lewo od grządek masz **100 miejsc** na nieobrane ziemniaki.

[Sprawdź ceny, wymagania i efekty wszystkich 54 zakupów](GAME_DESIGN.md#ulepszenia-w-wersji-016)

## Uruchomienie na PC

1. Pobierz [projekt Unity w pliku ZIP](https://github.com/pabloosss/ZIMNIAK/archive/refs/heads/main.zip) i rozpakuj archiwum. Możesz też sklonować repozytorium.
2. W Unity Hub dodaj folder zawierający jednocześnie `Assets`, `Packages` i `ProjectSettings`. Wybierz Unity **6000.2.5f1**. Przy pierwszym imporcie edytor pobierze pakiety, w tym URP 17.
3. Poczekaj na kompilację i utworzenie ustawień renderowania. Otwórz scenę [Farma.unity](Assets/Scenes/Farma.unity) w folderze **Assets → Scenes** i kliknij **Play**. Świat powstaje w chwili startu. Przed włączeniem Play scena zawiera kontroler gry.
4. Kliknij widok Game, aby przejąć mysz. Po ponownym uruchomieniu gra odtwarza zapis. Nową rozgrywkę można rozpocząć w menu Esc.

Jeżeli po imporcie w projekcie brakuje ustawień URP, wybierz **Potato Empire → Przygotuj projekt**. Do zbudowania wersji Windows wybierz File → Build Settings → PC, Mac & Linux Standalone → Windows → Build. Scena Farma jest już na liście.

## Pierwsza partia

Na początek wystarczy jedna grządka odmiany **Złota**. LPM i PPM oznaczają lewy i prawy przycisk myszy.

1. **Posadź.** Wyceluj w grządkę przed sobą. Kliknij LPM, żeby przekopać ziemię. Przytrzymaj LPM lub E, wyceluj w bruzdę i puść przycisk. Sadzeniaki kosztują 2 zł.
2. **Podlej i użyźnij.** Przytrzymaj LPM lub E i przeprowadź strumień przez trzy bruzdy. Kiedy ziemia ściemnieje i pojawi się podpowiedź o nawozie, kliknij jeszcze raz. Nawóz kosztuje 1 zł. Od podlania do zbioru miną 22 sekundy.
3. **Zbierz pięć ziemniaków.** Gdy na tablicy zaświeci się złota lampka, przytrzymaj LPM lub E i puść. Krótkie naciśnięcie zostawi bulwy blisko grządki. Ruch myszą w górę wyrzuci je dalej. Przytrzymaj E i przesuń celownik po ziemniakach, żeby zebrać je do wiadra.
4. **Sprzedaj ziemniaki.** Zanieś wiadro do czerwonego stoiska **SKUP** i naciśnij E. Zwykły ziemniak kosztuje 2 zł, a o jakości od 95 (podlany i nawożony) 3 zł. Pasek w prawym dolnym rogu pokazuje, ile brakuje do chipsowni.
5. **Otwórz chipsownię.** Gdy masz 150 zł, podejdź do drewnianej bramy garażu i naciśnij E. Możesz też kliknąć przycisk w sklepie **SPRZĘT**, w zakładce **Produkcja**. Znajdziesz tam porównanie zysku z ziemniaka i z paczki.
6. **Przygotuj plastry.** W garażu wyceluj w zlew i naciśnij E. Przytrzymaj E, żeby umyć całą partię, albo wykonuj [ruchy myszą](#praca-przy-blacie). W ten sam sposób przejdź przez obieranie i krojenie.
7. **Usmaż i zapakuj.** Wsyp plastry do garnka. Gdy zobaczysz zielone pole i komunikat „Złociste!”, naciśnij E lub LPM. Najlepszy moment przypada między 5. a 9. sekundą na wskaźniku. Posól chipsy i zapakuj je przy zgrzewarce.
8. **Sprzedaj paczki.** Z paczkami w wiadrze wróć do **SKUPU**. Sprawdź wycenę i naciśnij E. W niebieskim sklepie **SPRZĘT** możesz teraz kupić zbierak za 24 zł, zraszacze za 32 zł lub myjkę za 45 zł.

**Czy chipsy się opłacają?** Z jednego ziemniaka powstaje jedna paczka. Pierwszego dnia, przy najwyższej jakości i 5 sztukach:

| | Surowe ziemniaki | Paczki chipsów |
| --- | ---: | ---: |
| Sprzedaż | 15 zł | 45 zł |
| Sadzenie i nawóz | 3 zł | 3 zł |
| Olej 2 zł, sól 1 zł, folia 5 × 1 zł | – | 8 zł |
| Zostaje | **12 zł** | **34 zł** |

Przy obróbce maszynami dochodzi prąd, 60 gr na paczkę. Surowe ziemniaki możesz sprzedawać także po otwarciu chipsowni.

## Sterowanie

Wyceluj w przedmiot, żeby zobaczyć dostępne czynności. Przy magazynie i skrzyniach klawisze Q, R i F mają inne działanie niż na polu.

| Gdzie | Klawisz | Działanie |
| --- | --- | --- |
| Na farmie | WASD, mysz, lewy Shift | Chodź, rozglądaj się i biegaj |
| Przy grządce, blacie, sklepie lub skupie | LPM lub E | Wykonaj czynność z podpowiedzi |
| Przy pustej lub przekopanej grządce | R | Zmień odmianę dla kolejnych nasadzeń na całym polu |
| Przy grządce | F | Przełącz całe pole między pracą ręczną a automatyką |
| Przy magazynie lub skrzyni | Q / R | Przełóż jedną bulwę / dobierz zgodny towar do wiadra |
| Przy magazynie / regale | F | Przełącz podajnik z magazynu / odbiór z pakowarki |
| W skupie | E / F | Sprzedaj towar z wiadra / wyślij wszystkie gotowe paczki z regału |
| Na farmie | Przytrzymaj Tab | Sprawdź obciążenie maszyn, blokady i wartość paczek na regale |
| Przy blacie lub garnku | PPM lub Esc | Odejdź od stanowiska |
| Na farmie | Esc / F5 / F9 | Pauza z ustawieniami myszy, głośności i pola widzenia / zapis / wczytanie |

### Podnoszenie i rzucanie

Każdego ziemniaka możesz podnieść i rzucić osobno. Do wiadra mieszczą się bulwy z różnych grządek, o ile są na tym samym etapie obróbki. Po połączeniu partii gra uśrednia ich jakość.

| Przycisk | Co się stanie |
| --- | --- |
| LPM na ziemniaku | Chwyt do prawej dłoni |
| E na ziemniaku | Włóż do niesionego wiadra. Przytrzymaj E i prowadź celownik po kolejnych sztukach. Gdy wiadro stoi na ziemi, E podnosi ziemniaka do dłoni |
| Q poza magazynem i regałem | Wyjmij całą bulwę z niesionego wiadra. Jeśli partia jest częściowo obrobiona, najpierw zakończ etap |
| E z ziemniakiem w dłoni | Włożenie do niesionego lub wskazanego wiadra |
| LPM / PPM z ziemniakiem w dłoni | Rzut / upuszczenie. Celowanie w skrzynię lub odstawione wiadro pokazuje tor i wspomaga rzut |
| PPM z pustą prawą dłonią | Odstawienie wiadra na wolnym miejscu |
| E na odstawionym wiadrze | Podniesienie całego wiadra |
| LPM na podświetlonej bulwie w odstawionym wiadrze | Wyjęcie tej konkretnej sztuki |

## Praca przy blacie

| Stanowisko | Ruch |
| --- | --- |
| Zlew | Trzymaj LPM i szoruj w dowolnym kierunku |
| Obieranie | Trzymaj LPM i ruszaj w górę i w dół |
| Krojenie | Klikaj LPM albo przytrzymaj go, żeby nóż pracował w równym rytmie |
| Garnek | Potrząsaj koszykiem na boki, żeby przyspieszyć smażenie. Na zielonym polu kliknij LPM lub E |
| Solenie | Trzymaj LPM i potrząsaj solniczką na boki |
| Pakowanie | Dociśnij zgrzewarkę LPM. Gdy zaświeci się zielona lampka, puść |

Na blatach **E** wykonuje jeden ruch. Przytrzymaj E, aby kontynuować serię. Potrójne uchwyty pozwalają obrabiać do trzech sztuk naraz. **PPM lub Esc** kończy zbliżenie i zachowuje ukończone sztuki. Po odejściu od garnka olej dalej się grzeje. Pilnuj wskaźnika na ekranie.

## Rozbudowa gospodarstwa

Każde pole ma trzy grządki. Na początku gry masz przed sobą pole I i miejsce na pole II. Za plecami masz teren pod pola III i IV. Działki kupujesz po kolei.

| Pole | Gdzie kupić w sklepie SPRZĘT | Cena | Łącznie grządek | Odmiana początkowa |
| --- | --- | ---: | ---: | --- |
| I | Dostępne od początku | 0 zł | 3 | Złota |
| II | Pole → Druga działka | 105 zł | 6 | Złota |
| III | Pola i logistyka → Pole 3 • Południe | 320 zł | 9 | Wczesna |
| IV | Pola i logistyka → Pole 4 • Za sadem | 720 zł | 12 | Olbrzym |

Po zakupie pola III wspólna sadzarka, kopaczka i dron pracują o 20% szybciej. Pole IV zwiększa łączną premię do 40%.

**Plan zasiewów** znajdziesz w **SPRZĘT → Sterowanie**. Możesz też podejść z wolną prawą dłonią do pustej lub przekopanej grządki i nacisnąć **R**. Zmiana dotyczy kolejnych nasadzeń na całym polu. Rosnące ziemniaki zachowują odmianę.

| Odmiana | Wzrost bez ulepszeń | Plon zwykły / z nawozem | Kiedy warto |
| --- | ---: | ---: | --- |
| Złota | 22 s | 4 / 5 | Na start. Z nawozem daje pięć sztuk o jakości 100. Za materiały zapłacisz tylko raz. |
| Wczesna | 15 s | 3 / 4 | Gdy zależy Ci na szybkim uzupełnieniu zapasów. |
| Olbrzym | 34 s | 6 / 7 | Kiedy Maja ma daleko do magazynu. Przy nawożeniu i selekcji uzyskasz 8 sztuk. |

**F przy grządce** zmienia tryb pracy całego pola. W trybie ręcznym Maja i maszyny polowe omijają działkę. Podlane rośliny nadal rosną, a tunel i lampy nadal działają. Możesz zostawić sobie jedno pole do ręcznego zbioru, a pozostałe oddać pod opiekę Mai.

**Lampki na tablicy** odpowiadają trzem grządkom. Niebieska oznacza, że trzeba podlać ziemię, zielona oznacza wzrost, a złota zapowiada zbiory.

## Magazyn przy polu

Magazyn ma osobne komory na surowe i umyte ziemniaki. Obie dzielą limit **100 sztuk**. Ulepszenia **Magazyn II** i **Magazyn III** zwiększają go kolejno do 200 i 400 sztuk. Przy odkładaniu klawiszem E gra kieruje ziemniaki do właściwej komory. Przy rzucie trzeba trafić w odpowiedni otwór.

| Klawisz | Działanie |
| --- | --- |
| E | Odłóż towar z dłoni lub wsyp zawartość wiadra. Jeśli w magazynie są 3 wolne miejsca, wsypiesz 3 ziemniaki, a pozostałe 17 zostanie w wiadrze |
| LPM | Z wolną prawą dłonią działa jak E. Z ziemniakiem w dłoni rzucasz do wskazanej komory |
| E z pustym wiadrem | Nabierz do 20 sztuk ze wskazanej komory |
| R | Dobierz zgodne ziemniaki do częściowo pełnego wiadra |
| Q | Przełóż jedną sztukę. Z pustym wiadrem lub bez wiadra wyjmij jedną do prawej dłoni |
| F | Po zakupie podajnika włącz lub zatrzymaj dopływ do maszyn |

Obrane ziemniaki, chipsy i partie w trakcie pracy odkładaj na regał w garażu.

## Regał i wysyłka

Po prawej stronie garażu stoi regał ze skrzyniami **S1, S2 i S3** po 20 miejsc. Podejdź do skrzyni i wyceluj w nią. Podświetlona krawędź i podpowiedź wskazują, dokąd trafi towar.

| Przycisk | Przy skrzyni |
| --- | --- |
| E | Odłóż ziemniaka z prawej dłoni lub partię z niesionego wiadra. Z pustym wiadrem odbierz partię |
| Q | Odłóż jedną całą bulwę. Gdy nic nie niesiesz lub wiadro jest puste, wyjmij jedną do ręki |
| R | Dobierz zawartość wskazanej skrzyni do zgodnej partii w wiadrze, jeśli zmieści się w całości |
| LPM | Z ziemniakiem w dłoni rzuć do wskazanej skrzyni. Z wolną dłonią działa jak E |
| F | Po zakupie pakowarki włącz lub wyłącz odbiór paczek |

Przy odkładaniu klawiszem E lub Q gra poszuka miejsca na tym samym regale. Jeśli go zabraknie, zachowasz cały ładunek. Rozpoczętą partię możesz odłożyć do pustej skrzyni i później dokończyć. Przy rzucie musisz trafić do konkretnej skrzyni. Zielony tor oznacza zgodny produkt i wolne miejsce, pomarańczowy ostrzega przed odbiciem.

Maja dostarcza plony do magazynu przy polu lub do wolnej myjki. Po zakupie myjki w zakładce **Sterowanie** wybierzesz, dokąd ma iść w pierwszej kolejności. Gdy zabraknie miejsca, sprawdzi też drugi cel.

W **SKUPIE** naciśnij **E**, żeby sprzedać surowe ziemniaki lub gotowe paczki z wiadra. **F** wysyła wszystkie gotowe paczki ze skrzyń S1–S3. Wycenę widać przed sprzedażą. Każda sprzedana paczka zalicza się do bieżącego **zamówienia**. Pierwsze to 12 paczek za 18 zł. Doba w grze trwa osiem minut.

## Ulepszenia i automatyzacja

W sklepie **SPRZĘT** znajdziesz dziewięć zakładek po sześć zakupów oraz zakładki **Rozwój**, **Smaki** i **Sterowanie**. Każdy zakup ma kartę z rysunkiem, opisem i ceną. Zielona ramka oznacza, że już Cię na niego stać, a żółte tło ceny pokazuje, ile masz odłożone. Liczba w zielonym kółku przy zakładce mówi, ile rzeczy możesz od razu kupić, a zielone kreski, ile już masz. Przy karcie z kłódką kliknij **Pokaż**, żeby przejść do wymaganego sprzętu. Przed wymianą stanowiska na automat opróżnij je. W zakładkach od **Upraw** po **Ekwipunek** możesz przełączać 34 ulepszenia przełącznikiem na karcie. Pola III i IV kupujesz na stałe. Ich tryb pracy zmienisz klawiszem F przy grządce.

### Pierwsze zakupy

- **Szybszy zbiór.** Zbierak za 24 zł poszerza obszar zbierania z wciśniętym E. Chwytak teleskopowy za 52 zł pozwala sięgnąć do 5,5 m. Po zakupie kraty zsypowej przejdź z wiadrem przez żółty zsyp przed garażem. Miej wolną prawą dłoń. Ziemniaki, które się nie zmieszczą, zostaną w wiadrze.
- **Praca w garażu.** Potrójne uchwyty za 59 zł pozwalają obrabiać do trzech sztuk jednym ruchem. Termostat za 62 zł podnosi kosz w odpowiednim momencie. Możesz odejść od garnka, a potem odebrać chipsy.
- **Obsługa maszyn.** Po zakupie skanera wyceluj na 0,7 s w wolny automat z pasującą partią w wiadrze. Ramię odbiorcze oddaje produkt po 0,6 s celowania w ostatnią maszynę z pustym wiadrem. Oba działania można przerwać, odwracając wzrok.

### Linia od grządki do sprzedaży

1. **Uprawa.** W zakładce **Pole** kup sadzarkę i zraszacze. Dozownik nawozu dodaje jedną bulwę i poprawia jakość. W **Sterowaniu** sprawdź, czy pola, które chcesz zautomatyzować, mają włączoną automatykę.
2. **Zbiór.** Zatrudnij Maję za 120 zł i płać 4 zł za zbiór z grządki albo kup **kopaczkę i drona** w zakładce **Zbiory**. Kopaczka wykopuje plon, dron przenosi bulwy do magazynu. Radar zwiększa zasięg, a poczwórny chwytak pozwala zabrać do czterech sztuk naraz.
3. **Produkcja.** W zakładce **Produkcja** kup kolejno myjkę, obieraczkę, krajalnicę, frytkownicę, dozownik soli i pakowarkę. Sąsiednie automaty łączą się taśmami. Dopóki brakuje któregoś urządzenia, odbierz partię pustym wiadrem i wykonaj brakujący etap ręcznie.
4. **Transport.** W **Rozbudowie** kup **Podajnik z magazynu** za 145 zł. Wybierz **SPRZĘT → Sterowanie → Połącz linię**. Przycisk włącza dostępny podajnik i odbiór z pakowarki na regał. Ustawienia Mai i kuriera pozostają bez zmian.
5. **Sprzedaż.** Wysyłaj paczki z regału klawiszem **F** w skupie albo kup **Stały odbiór paczek** za 290 zł w **Rozbudowie**. Sprawdź przełącznik **Kurier z regału** w **Sterowaniu**. Kurier zabierze paczki 30 sekund po pojawieniu się pierwszej partii na regale. Ekspres skraca ten czas do 10 sekund.

### Co ulepszyć w następnej kolejności

Przytrzymaj **Tab** i sprawdź, gdzie czekają partie. Jeśli jedno stanowisko pracuje bez przerwy, zajrzyj do **Modułów**. Jeśli problemem jest transport, otwórz **Pola i logistykę**.

| Co widzisz | Co pomoże |
| --- | --- |
| Na polu zostają wykopane ziemniaki | Radar drona zwiększy zasięg, a poczwórny chwytak zwiększy liczbę bulw zabieranych w jednym locie |
| Między dwoma automatami brakuje jednego etapu | Robot liniowy obsłuży go za 3 zł od każdej rozpoczętej piątki plus materiały. Na pełnej linii przyspieszy frytkownicę o 20% |
| Na regale leżą niedokończone partie | Podajnik zwrotny skieruje je do pasującego automatu |
| Kilka skrzyń zajmują małe partie gotowych paczek | Scalacz dopełni skrzynie przy odbiorze z pakowarki, jeśli paczki mają tę samą jakość |
| Pole produkuje więcej, niż garaż przerabia | Skup nadwyżek z zakładki **Handel** sprzeda do 10 surowych ziemniaków co 12 sekund. Po otwarciu chipsowni zostawia co najmniej 60 sztuk |

**Koszt prądu.** Za każde 10 sztuk obrobionych przez automaty płacisz 1 zł. Licznik jest wspólny dla całej linii. Sześć automatów zużywa prąd za 60 gr na paczkę. Praca ręczna i postój maszyn nie zużywają prądu.

**Wielkość partii.** Każda rozpoczęta piątka ponad pierwsze pięć sztuk dodaje 20% bazowego czasu cyklu. Zwykła myjka potrzebuje 3 s na 5 sztuk i 4,8 s na pełne wiadro. Jeśli masz już zebrane 20 ziemniaków, podaj je razem.

## Rozwój, smaki i złote ziemniaki

**Zamówienia.** Pasek w prawym dolnym rogu pokazuje bieżące zamówienie. Kolejne są większe i lepiej płatne: 12 paczek za 18 zł, 18 za 31 zł, 24 za 46 zł i tak dalej, do 120 paczek za 558 zł. Postęp przechodzi na następny dzień.

**Rozwój.** Sześć ulepszeń możesz kupować wielokrotnie, a każdy poziom jest droższy od poprzedniego. Marka podnosi ceny, strojenie przyspiesza maszyny, żyzna gleba skraca wzrost, oszczędny prąd obniża rachunki, a lepsze kontrakty zwiększają nagrody. Nocna zmiana poprawia zarobek, gdy gra jest wyłączona.

**Smaki.** Paprykę, ser i cebulę, ostre chilli oraz truflę kupujesz raz. Wybrany smak nadaje solenie. Gotowe paczki go zachowują, nawet jeśli potem zmienisz przepis. Każdego dnia jeden z płatnych smaków jest w modzie i sprzedaje się o połowę drożej.

**Gdy nie grasz.** Ze stałym odbiorem paczek lub automatem z chipsami farma zarabia też po wyłączeniu gry. Na początku to 10% zwykłego tempa przez najwyżej 2 godziny.

**Nowa farma.** Od 6000 zł przychodu możesz zacząć od nowa ze złotym ziemniakiem. Każdy podnosi ceny i nagrody o 10% na stałe i dodaje 60 zł na start. Maszyny, poziomy, smaki i gotówka przepadają, dlatego gra prosi o potwierdzenie.

## Gdy produkcja stoi

| Problem | Co zrobić |
| --- | --- |
| Nie mogę zebrać kolejnego ziemniaka | Sprawdź, czy niesiesz wiadro, masz w nim miejsce i zbierasz ten sam produkt. Jeśli zacząłeś obrabiać partię, dokończ etap lub odłóż ją do pustej skrzyni na regale |
| Magazyn nie przyjmuje towaru | Sprawdź wspólny limit obu komór. Przy odkładaniu użyj E. Obrane ziemniaki i dalsze produkty zanieś na regał w garażu |
| Sadzarka lub dozownik stoi | Sprawdź tryb pola, przełączniki w **Sterowaniu**, miejsce na plon i gotówkę. Po opłaceniu sadzeniaków lub nawozu musi Ci zostać co najmniej 6 zł |
| Maja czeka z plonem | Zrób miejsce na całą partię w magazynie lub opróżnij myjkę. Po trzech dostawach Maja robi też krótką przerwę |
| Pakowarka jest pełna | Włącz odbiór na regał klawiszem F przy skrzyni. Jeśli skrzynie są pełne, wyślij gotowe paczki klawiszem F w skupie lub odbierz inne partie pustym wiadrem |
| Brakuje pieniędzy na sadzenie | Sprzedaj surowe ziemniaki lub paczki. Gdy masz mniej niż 2 zł i nic do sprzedaży w wiadrze, przytrzymaj E przez 3 sekundy w skupie, żeby zarobić 10 zł za rozładunek |

## Zapis

**F5** zapisuje grę, a **F9** wczytuje ostatni zapis. Po wczytaniu stracisz niezapisane zmiany.

Format 8 wczytuje zapisy ze wszystkich wcześniejszych wersji. W starszych zapisach chipsownia jest już otwarta. Przy przejściu z wersji 0.1–0.1.5 dotychczasowa sprzedaż zalicza się do pierwszego zamówienia. Po usunięciu magazynu B gra przenosi jego partie do wolnych skrzyń. Gdy wszystkie są zajęte, towar czeka w zapisanej kolejce. Wystarczy zwolnić miejsce. Za cztery usunięte urządzenia z poprzedniej wersji gra zwraca jednorazowo ich dotychczasowe ceny, łącznie do 422 zł.

Zapis lokalny to `farma-v1.json` w katalogu Unity `Application.persistentDataPath`. Gra trzyma poprzednią kopię z rozszerzeniem `.bak`. Autozapis działa co 45 sekund gry, po zakupie i przy zamykaniu.

## Sprawdzenie projektu

- W katalogu głównym uruchom `dotnet run --project Tests/Logic.csproj` z .NET 8. Testy korzystają z tych samych definicji co scena. SDK .NET 8 potrzebne jest tylko do tych testów.
- W Unity po starcie Play wybierz **Potato Empire → Sprawdź scenę podczas gry**. Test sprawdza URP, kamerę, trafianie w cele, trasę NavMesh, siedem odgłosów i serializację Unity. W osobnej scenie fizycznej wykonuje 40 rzutów do kopii skrzyń i komór magazynu bez ingerencji w stan farmy.
- [Projekt gry](GAME_DESIGN.md) · [Wyniki symulacji i testy ręczne](ROADMAP.md#weryfikacja-016) · [Zasady rozwoju](AGENTS.md)
