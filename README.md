# Potato Empire 0.1.5

Jednoosobowy symulator gospodarstwa i produkcji chipsów. Zaczynasz z wiadrem, trzema grządkami i 18 zł. Pierwszą partię przygotowujesz w garażu. Później możesz przekazać uprawę Mai i połączyć sześć maszyn w linię.

**Wiadro mieści 20 sztuk.** Duży magazyn na lewo od grządek ma od początku **100 miejsc** na nieobrane ziemniaki. Dwie nadstawki powiększą go do 200, a potem 400 sztuk. Przytrzymaj **Tab**, żeby sprawdzić, które maszyny pracują, gdzie stoi produkcja i ile warte są paczki na regale.

**Wersja 0.1.5** powiększa farmę do czterech pól i 12 grządek. Możesz wybrać odmianę i sposób pracy dla każdego pola. W garażu został jeden regał z trzema skrzyniami. [Zobacz ceny i działanie wszystkich 54 zakupów](GAME_DESIGN.md#ulepszenia-w-wersji-015).

## Uruchomienie na PC

1. Pobierz [ZIP z GitHuba](https://github.com/pabloosss/ZIMNIAK/archive/refs/heads/main.zip) i rozpakuj. Możesz też sklonować repozytorium.
2. W Unity Hub dodaj folder zawierający jednocześnie `Assets`, `Packages` i `ProjectSettings`. Wybierz Unity **2022.3.62f1**. Przy pierwszym imporcie edytor pobierze pakiety, w tym URP 14.
3. Poczekaj na kompilację i utworzenie ustawień renderowania. Otwórz **Assets → Scenes → Farma** i kliknij **Play**. Świat powstaje w chwili startu. Przed włączeniem Play scena zawiera kontroler gry.
4. Kliknij widok Game, aby przejąć mysz. Po ponownym uruchomieniu gra odtwarza zapis. Nową rozgrywkę można rozpocząć w menu Esc.

Jeżeli po imporcie w projekcie brakuje ustawień URP, wybierz **Potato Empire → Przygotuj projekt**. Do zbudowania wersji Windows wybierz File → Build Settings → PC, Mac & Linux Standalone → Windows → Build. Scena Farma jest już na liście.

## Pierwsza partia

1. Wyceluj w grządkę i kliknij, żeby przekopać ziemię. Przytrzymaj **LPM lub E**, wyceluj i puść, żeby zasadzić ziemniaki. Przytrzymaj przycisk ponownie i przeprowadź strumień wody przez trzy bruzdy. Ciemna ziemia pokazuje, gdzie już dotarła woda.
2. Kliknij, aby rozsypać nawóz. Po 22 sekundach wzrostu podważ plon i puść. Ruch myszą w górę wzmocni wyrzut. Przytrzymaj **E** i poprowadź celownik po bulwach. Z nawożonej grządki zbierzesz pięć sztuk.
3. Podejdź do zlewu w garażu. Kliknij blat, żeby zbliżyć widok. Wykonaj ruch pokazany na ekranie. Po umyciu wszystkich ziemniaków przejdź do obierania, a potem do krojenia.
4. Wsyp plastry do garnka. Gdy wskaźnik znajdzie się na zielonym polu, wyjmij koszyk. Dopraw i zapakuj chipsy.
5. Przy czerwonym stoisku **SKUP** sprzedaj paczki z wiadra. Pięć najlepszych paczek pierwszego dnia daje 45 zł. Po kosztach masz 56 zł. W niebieskim sklepie **SPRZĘT** możesz kupić zraszacze lub myjkę.

## Rozbudowa gospodarstwa

W sklepie **SPRZĘT → Pole** kup drugą działkę za 105 zł. W zakładce **Pola i logistyka** znajdziesz trzecie pole za 320 zł i czwarte za 720 zł. Dodatkowe pola są za plecami gracza na starcie, na południe od garażu. Lampki nad tablicami pokazują stan każdej z trzech grządek. Złoty kolor oznacza gotowość do zbioru.

W **Sterowaniu** wybierz odmianę dla każdego pola. Klawisz **R** na pustej lub przekopanej grządce zmienia plan następnego siewu. Trwające uprawy zachowują odmianę. **F** przełącza całe pole między pracą ręczną a pomocą maszyn i Mai.

| Odmiana | Wzrost bez ulepszeń | Plon zwykły / z nawozem | Kiedy warto |
| --- | ---: | ---: | --- |
| Złota | 22 s | 4 / 5 | Na start. Z nawozem ma jakość 100 i mieści się w jednej porcji materiałów. |
| Wczesna | 15 s | 3 / 4 | Gdy zależy Ci na szybkim uzupełnieniu zapasów. |
| Olbrzym | 34 s | 6 / 7 | Kiedy Maja ma daleko do magazynu. Przy nawożeniu i selekcji uzyskasz 8 sztuk. |

## Podnoszenie i rzucanie

| Przycisk | Co się stanie |
| --- | --- |
| WASD, mysz, lewy Shift | Ruch, rozglądanie się, bieg |
| LPM na ziemniaku | Chwyt do prawej dłoni |
| E na ziemniaku | Włożenie do niesionego wiadra. Przytrzymaj i prowadź celownik po kolejnych sztukach |
| Q | Wyjęcie sztuki z niesionego wiadra przed rozpoczęciem danej czynności |
| E z ziemniakiem w dłoni | Włożenie do niesionego lub wskazanego wiadra |
| LPM / PPM z ziemniakiem w dłoni | Rzut / upuszczenie. Celowanie w skrzynię lub odstawione wiadro pokazuje tor i wspomaga rzut |
| PPM z pustą prawą dłonią | Odstawienie wiadra na wolnym miejscu |
| E na odstawionym wiadrze | Podniesienie całego wiadra |
| LPM na podświetlonej bulwie w odstawionym wiadrze | Wyjęcie tej konkretnej sztuki |
| F5 / F9 | Zapis / wczytanie |
| Esc | Pauza poza stanowiskiem |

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

## Magazyn przy polu

Obie komory dzielą wspólny limit. Przy odkładaniu klawiszem E gra kieruje ziemniaki do właściwej komory. Przy rzucie trzeba trafić w odpowiedni otwór.

| Klawisz | Działanie |
| --- | --- |
| E | Odłóż towar z dłoni lub wsyp zawartość wiadra. Jeśli zostały 3 wolne miejsca, z pełnego wiadra przejdą 3 ziemniaki, a 17 zostanie w środku |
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

Przy odkładaniu klawiszem E lub Q gra poszuka miejsca na tym samym regale. Jeśli go zabraknie, zachowasz cały ładunek. Rozpoczętą partię możesz odłożyć do pustej skrzyni i później dokończyć. W fizycznym rzucie liczy się konkretny pojemnik. Zielony tor oznacza zgodny produkt i wolne miejsce, pomarańczowy ostrzega przed odbiciem.

Maja dostarcza plony do magazynu przy polu lub do wolnej myjki. Po zakupie myjki w zakładce **Sterowanie** wybierzesz, dokąd ma iść w pierwszej kolejności. Gdy zabraknie miejsca, sprawdzi też drugi cel.

W **SKUPIE** wybierz **E** dla zawartości wiadra lub **F** dla wszystkich gotowych paczek z regału. Wycenę widać przed sprzedażą. Premia za sprzedaż dwunastej paczki przysługuje raz dziennie.

## Ulepszenia i automatyzacja

W **SPRZĘCIE** masz dziewięć zakładek po sześć pozycji. Zielone kreski pod nazwą zakładki oznaczają zakupione pozycje. Kliknij **Wymaga sprzętu**, żeby przejść do odpowiedniej kategorii. Nowe ulepszenia włączają się po zakupie. Przyciski **Wstrzymaj** i **Włącz** obok każdej z 36 nowych pozycji pozwalają zmienić ustawienie bez ponownego zakupu.

### Pierwsze zakupy

- **Szybszy zbiór.** Zbierak za 24 zł poszerza obszar zbierania z wciśniętym E. Chwytak teleskopowy za 52 zł pozwala sięgnąć do 5,5 m. Po zakupie kraty zsypowej przejdź z wiadrem przez żółty zsyp przed garażem. Miej wolną prawą dłoń. Ziemniaki, które się nie zmieszczą, zostaną w wiadrze.
- **Praca w garażu.** Potrójne uchwyty za 59 zł pozwalają obrabiać do trzech sztuk jednym ruchem. Termostat za 62 zł podnosi kosz w odpowiednim momencie. Możesz odejść od garnka, a potem odebrać chipsy.
- **Obsługa maszyn.** Po zakupie skanera wyceluj na 0,7 s w wolny automat z pasującą partią w wiadrze. Ramię odbiorcze oddaje produkt po 0,6 s celowania w ostatnią maszynę z pustym wiadrem. Oba działania można przerwać, odwracając wzrok.

### Linia od grządki do sprzedaży

1. W zakładce **Pole** kup sadzarkę i zraszacze. Dozownik nawozu dodaje jedną bulwę i poprawia jakość. W **Uprawach** znajdziesz m.in. pług z siewnikiem i tunel szklarniowy.
2. Do zbierania zatrudnij Maję albo kup **kopaczkę i drona** w zakładce **Zbiory**. Kopaczka wykopuje plon, dron przenosi pojedyncze bulwy do magazynu. Radar zwiększa zasięg, a poczwórny chwytak pozwala zabrać do czterech sztuk naraz.
3. W **Produkcji** kup sześć automatów. W **Rozbudowie** dodaj podajnik z magazynu i stały odbiór paczek. W **Sterowaniu** wybierz **Połącz linię**. Skrót włącza podawanie ziemniaków z magazynu przy polu i odbiór paczek na regał. Stan kuriera pozostaje bez zmian.
4. Kurier zabierze paczki 30 sekund po pojawieniu się pierwszej partii. Ekspres skraca ten czas do 10 sekund. W **Handlu** możesz też uruchomić automat z chipsami lub skup nadwyżek, który zostawia 60 surowych sztuk w magazynie.
5. Przytrzymaj **Tab**, żeby sprawdzić, gdzie stoi produkcja. W **Modułach** ulepsz konkretną maszynę. W **Polach i logistyce** kup scalacz, żeby dopełniać skrzynie paczkami tej samej jakości. Podajnik zwrotny wznowi rozpoczętą partię z regału w odpowiednim automacie. Robot liniowy obsłuży brakujący etap między maszynami albo przyspieszy frytkownicę.

**Koszty i tempo pracy.** Za każde dwie sztuki obrobione na jednym automatycznym stanowisku płacisz 1 zł za prąd. Paczka przechodząca przez sześć maszyn zużywa prąd za 3 zł. Postój i praca ręczna są bezpłatne. Każda rozpoczęta piątka ponad pierwsze pięć sztuk dodaje 20% bazowego czasu cyklu. Zwykła myjka potrzebuje 3 s na 5 sztuk i 4,8 s na pełne wiadro.

## Zapis

Format 6 wczytuje zapisy z wersji 0.1–0.1.4. Po usunięciu magazynu B gra przenosi jego partie do wolnych skrzyń. Gdy wszystkie są zajęte, towar czeka w zapisanej kolejce. Wystarczy zwolnić miejsce. Za cztery usunięte urządzenia z poprzedniej wersji gra zwraca jednorazowo ich dotychczasowe ceny, łącznie do 422 zł.

Zapis lokalny to `farma-v1.json` w katalogu Unity `Application.persistentDataPath`. Gra trzyma poprzednią kopię z rozszerzeniem `.bak`. Autozapis działa co 45 sekund gry, po zakupie i przy zamykaniu.

## Sprawdzenie projektu

- W katalogu głównym uruchom `dotnet run --project Tests/Logic.csproj` z .NET 8. Testy korzystają z tych samych definicji co scena. SDK .NET 8 potrzebne jest tylko do tych testów.
- W Unity po starcie Play wybierz **Potato Empire → Sprawdź scenę podczas gry**. Test sprawdza URP, kamerę, trafianie w cele, trasę NavMesh, siedem odgłosów i serializację Unity. W osobnej scenie fizycznej wykonuje 40 rzutów do kopii skrzyń i komór magazynu bez ingerencji w stan farmy.
- [Projekt gry](GAME_DESIGN.md) · [Postęp i testy ręczne](ROADMAP.md) · [Zasady rozwoju](AGENTS.md)
