# Potato Empire 0.11.0

Jednoosobowy symulator farmy i produkcji chipsów na PC. Zaczynasz z **5 zł**, jedną grządką i odkurzaczem dziadka, który mieści **20 ziemniaków**. Wciągasz ziemniaki lewym przyciskiem myszy i strzelasz nimi do skupu prawym. Dokupujesz grządki, a za **190 zł** otwierasz garaż dziadka z pierwszą maszyną. Pięć następnych kupujesz po kolei i z każdą sprzedajesz droższy towar, od umytych ziemniaków po paczki chipsów. Z czasem prowadzisz osiemnaście pól, zatrudniasz ośmioro pracowników i kierowcę, i automatyzujesz wszystko od sadzenia po wysyłkę. Po drodze szukasz dwunastu pamiątek po dziadku Stefanie, bo tylko one otwierają jego piwnicę.

**Nie wiesz, co dalej?** Panel w lewym górnym rogu pokazuje następny krok kampanii i jego cenę, a czerwona chorągiewka w drzewku ulepszeń (**Q**) wskazuje, co kupić. W każdej chwili możesz też opróżniać kopce i łapać okazje.

## Instrukcja gry

[Uruchomienie](#uruchomienie-na-pc) · [Pierwsza sprzedaż](#pierwsza-partia) · [Sterowanie](#sterowanie) · [Taśma w przetwórni](#taśma-w-przetwórni) · [Pola](#rozbudowa-gospodarstwa) · [Taśma z pola](#taśma-z-pola) · [Skrzynia na plony](#skrzynia-na-plony) · [Skrzynia na towary](#skrzynia-na-towary) · [Okazje i seria](#okazje-kopce-i-seria) · [Drzewko ulepszeń](#ulepszenia-i-automatyzacja) · [Pracownicy](#pracownicy) · [Plan pod Tabem](#plan-farmy-pod-tabem) · [Rozwój](#rozwój-smaki-i-złote-ziemniaki) · [Pamiątki i kronika](#pamiątki-piwnica-i-kronika) · [Pomoc](#gdy-produkcja-stoi) · [Zapis](#zapis)

**Droga ziemniaka**

Na początku: kopiec albo grządka → odkurzacz → **SKUP**

Po otwarciu garażu: grządka → odkurzacz → lej → maszyny, które już masz → skrzynia na towary → **SKUP**

Z taśmą z pola: grządka → kosz przy polu → taśma nad drogą → skrzynia na plony → podajnik → lej → maszyny → skrzynia na towary → kierowca

Pierwszą partię wystrzel prosto w skup. Jeśli chcesz najpierw zebrać więcej plonów, w skrzyni na plony, na lewo od grządek, masz **100 miejsc** na nieobrane ziemniaki.

[Sprawdź ceny i efekty wszystkich ulepszeń](GAME_DESIGN.md#ulepszenia-w-wersji-0110)

## Uruchomienie na PC

1. Pobierz [projekt Unity w pliku ZIP](https://github.com/pabloosss/ZIMNIAK/archive/refs/heads/main.zip) i rozpakuj archiwum. Możesz też sklonować repozytorium.
2. W Unity Hub dodaj folder zawierający jednocześnie `Assets`, `Packages` i `ProjectSettings`. Wybierz Unity **6000.2.5f1**. Przy pierwszym imporcie edytor pobierze pakiety, w tym URP 17.
3. Poczekaj na kompilację i utworzenie ustawień renderowania. Otwórz scenę [Farma.unity](Assets/Scenes/Farma.unity) w folderze **Assets → Scenes** i kliknij **Play**. Świat powstaje w chwili startu. Przed włączeniem Play scena zawiera kontroler gry.
4. Kliknij widok Game, aby przejąć mysz. Na ekranie tytułowym wybierz **Nowa gra** albo **Kontynuuj**.

Jeżeli po imporcie w projekcie brakuje ustawień URP, wybierz **Potato Empire → Przygotuj projekt**. Od wersji 0.2.1 to samo polecenie włącza liniową przestrzeń kolorów, poświatę i miękkie cienie w zagłębieniach. Dzieje się to samo przy pierwszym otwarciu, dlatego Unity może raz przetworzyć tekstury na nowo. Do zbudowania wersji Windows wybierz File → Build Settings → PC, Mac & Linux Standalone → Windows → Build. Scena Farma jest już na liście.

## Pierwsza partia

LPM i PPM oznaczają lewy i prawy przycisk myszy. Odkurzacz robi wszystko: **LPM wciąga i uprawia, PPM strzela**.

1. **Opróżnij kopiec.** Podejdź do kopca ziemi przy drodze i trzymaj LPM. Dzikie ziemniaki same wpadną do zbiornika.
2. **Sprzedaj.** Wyceluj w czerwone stoisko **SKUP** i trzymaj PPM. Ziemniaki polecą na wagę, a kasa rośnie z każdą sztuką.
3. **Uprawiaj grządkę.** Trzymaj na niej LPM. Strumień po kolei przekopie ziemię, posadzi, podleje i nawiezie. Sadzeniaki i nawóz kosztują po 1 zł. Po 22 sekundach plon jest gotowy i tak samo go wciągniesz.
4. **Kupuj ulepszenia.** Naciśnij **Q**. Zielona cena oznacza, że Cię stać. Kliknij kółko, a przytrzymane kupuje kolejne poziomy.
5. **Otwórz garaż** za 190 zł. W środku stoi taśma z pierwszą maszyną, myjką. Wystrzel ziemniaki w żółty lej i trzymaj LPM na myjce, żeby kręcić korbą. Czyste ziemniaki wpadną do skrzyni **TOWARY**. Wciągnij je i sprzedaj albo naciśnij **F** w skupie, żeby sprzedać całą skrzynię.
6. **Kupuj następne maszyny i silniki** w drzewku albo na miejscu, klawiszami E i F. Z silnikiem maszyna kręci się sama.
7. **Zapakuj chipsy.** Szósta maszyna, pakowarka, robi paczki. Od tej chwili przyjmujesz zamówienia i umowy z miastem.

**Czy przerabianie się opłaca?** Każda maszyna podnosi cenę tego samego ziemniaka. Ceny pierwszego dnia, przy jakości od 95:

| Towar | Potrzebna maszyna | Cena maszyny | Cena za sztukę | Materiały na sztukę |
| --- | --- | ---: | ---: | ---: |
| Surowe ziemniaki | – | – | 1,50 zł | – |
| Umyte ziemniaki | Myjka z garażem | 190 zł | 2,25 zł | – |
| Obrane ziemniaki | Obieraczka | 120 zł | 2,90 zł | – |
| Plasterki | Krajalnica | 180 zł | 3,50 zł | – |
| Chipsy bez soli | Frytkownica | 260 zł | 4,40 zł | 0,40 zł |
| Solone chipsy | Solniczka | 310 zł | 5 zł | 0,60 zł |
| Paczki chipsów | Pakowarka | 410 zł | 7 zł | 1,60 zł |

Przy obróbce silnikami dochodzi prąd, najwyżej 60 gr na paczkę. Surowe ziemniaki możesz sprzedawać zawsze.

## Sterowanie

| Gdzie | Klawisz | Działanie |
| --- | --- | --- |
| Na farmie | WASD, mysz, lewy Shift | Chodź, rozglądaj się i biegaj |
| Ziemniaki, kopiec, skrzynia | trzymaj LPM | Wciągaj do zbiornika |
| Grządka | trzymaj LPM | Przekop, posadź, podlej, nawieź, zbierz i strząśnij stonkę |
| Skup, lej, skrzynia, kosz, tablica MIASTO | trzymaj PPM | Wystrzel zawartość zbiornika do środka |
| Gdziekolwiek indziej | PPM | Wystrzel ziemniaki przed siebie, na przykład w kreta |
| Maszyna na taśmie | LPM | Kręć korbą. Klikaj w zielonym polu albo przytrzymaj |
| Złota bulwa, pamiątka | LPM | Podnieś |
| Skup | F | Sprzedaj wszystko ze skrzyni na towary |
| Maszyna | F | Kup silnik lub jego następny poziom |
| Tabliczka, brama, skrzynia z maszyną, beczka, auto | E | Kup, otwórz, oddaj albo wyślij, zgodnie z podpowiedzią |
| Skrzynia na towary | E / F | Lista towarów / większa skrzynia |
| Skrzynia na plony | F | Włącz lub zatrzymaj podajnik do leja |
| Grządka | R / F | Zmień odmianę na całym polu / zostaw pole sobie albo wpuść rolników |
| Wszędzie | **Q** | Drzewko ulepszeń |
| Wszędzie | Tab, a z nim 1, 2 lub 3 | Plan farmy i szybki zakup z planu |
| Wszędzie | K / J | Okno pracowników / kronika |
| Wszędzie | B | Zadzwoń dzwonem na polu |
| Wszędzie | P | Zatrzymaj lub wznów grę |
| Wszędzie | Esc / F5 / F9 | Menu / zapis / wczytanie |

**Farma nie czeka.** Kiedy kupujesz ulepszenia albo otwierasz menu, ziemniaki rosną, taśma jedzie, a kierowca wozi towar. Grę zatrzymuje tylko pauza.

**Zbiornik** mieści jeden rodzaj towaru naraz: ziemniaki z różnych grządek albo jeden towar ze skrzyni. Bez względu na wielkość opróżnisz go w około dwie sekundy.

## Okazje, kopce i seria

Ta część gry nigdy się nie kończy i zawsze płaci tyle, ile jest warta Twoja farma.

**Kopce.** Przy drodze leżą kopce z dzikimi ziemniakami. Rosną od nowa po około 45 sekundach, a z każdym nowym polem przybywa jeden. Co kilka kopców znajdziesz **słoik dziadka** z pieniędzmi.

**Okazje** pojawiają się co 35–60 sekund. Pasek u góry pokazuje, co się dzieje i ile zostało czasu, a żółta strzałka prowadzi na miejsce.

| Okazja | Co zrobić |
| --- | --- |
| Złoty uciekinier | Ziemniak na nogach ucieka po farmie. Trzymaj go w strumieniu, aż wpadnie |
| Olbrzym | Wielka bulwa siedzi w ziemi. Ciągnij LPM, aż wyskoczy |
| Kret | Strzelaj w niego ziemniakami (PPM), gdy wystawi głowę. Trzy trafienia |
| Gorączka na skupie | Przez chwilę skup płaci Tobie trzy razy więcej, także za całą skrzynię pod F |

**Seria.** Każda praca rozgrzewa płomień przy pieniądzach. Każdy z pięciu stopni podnosi wszystkie ceny o 10%, razem o połowę. Po siedmiu sekundach bez pracy płomień powoli gaśnie.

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

**Silnik** kupisz klawiszem **F** przy maszynie albo w drzewku pod **Q**. Kręci sam, na początku powoli: ma 40% pełnej szybkości. Każdy poziom dodaje 20 punktów, więc pełną szybkość ma czwarty. Korbą możesz mu w każdej chwili pomóc.

| Silnik | Pierwszy poziom |
| --- | ---: |
| Myjka | 55 zł |
| Obieraczka | 70 zł |
| Krajalnica | 90 zł |
| Frytkownica | 140 zł |
| Solniczka | 120 zł |
| Pakowarka | 280 zł |

**Rozpęd.** Gdy paczki spadają bez przerwy, cała linia przyspiesza, najwyżej o 30%. Pokazuje to zegar na ścianie.

**Rekordowa bulwa.** Co 45. rząd wiezie dużą, złotą bulwę. Kliknij ją, zanim zniknie w pakowarce, a dostaniesz premię.

**Lampka na maszynie.** Zielona oznacza pracę, czerwona zator. Zajmij się nim najpierw, bo rzędy z tyłu nie ruszą, dopóki przód nie zwolni miejsca.

## Rozbudowa gospodarstwa

Grządki kupujesz pojedynczo. Kliknij **Nowa grządka** w środku drzewka albo naciśnij **E** przy tabliczce na polu. Druga grządka kosztuje 10 zł, a każda następna o 43% więcej. Trzy grządki tworzą jedno pole, a na mapie jest miejsce na osiemnaście pól, czyli 54 grządki.

**Za starym płotem.** Po trzydziestej grządce płot na końcu farmy znika i odsłania osiem nowych pól. Grządki za nim drożeją wolniej, o 16% na sztuce.

**Więcej z tych samych grządek.** Każde z tych ulepszeń działa inaczej:

- **Dzwon na polu** (300 zł): naciśnij **B**, a całe pole pracuje dwa razy szybciej przez 15 sekund. Każdy poziom to 5 sekund więcej. Potem dzwon odpoczywa minutę.
- **Podwójny plon** (1 800 zł): część grządek rodzi dwa razy więcej. Poznasz je po złotej ramie.
- **Ule** (7 500 zł): pszczoły co chwilę kończą wzrost całego pola.
- **Cieńsze plasterki** (1 200 zł): więcej chipsów z tych samych ziemniaków, 10% na poziom.

**Zasiewy** ustawisz pod **Q**, na zakładce **Pola**. Możesz też podejść do pustej lub przekopanej grządki i nacisnąć **R**. Zmiana dotyczy kolejnych nasadzeń na całym polu.

| Odmiana | Wzrost bez ulepszeń | Plon zwykły / z nawozem | Kiedy warto |
| --- | ---: | ---: | --- |
| Złota | 22 s | 4 / 5 | Na start. Z nawozem daje jakość 100. |
| Wczesna | 15 s | 3 / 4 | Gdy zależy Ci na szybkim uzupełnieniu zapasów. |
| Olbrzym | 34 s | 6 / 7 | Gdy masz dużo grządek i mało rąk do zbioru. |

**F przy grządce** zostawia całe pole Tobie: pracownicy i drony je wtedy omijają. Drugie naciśnięcie wpuszcza ich z powrotem.

**Lampki na tablicy** odpowiadają trzem grządkom. Niebieska oznacza, że trzeba podlać ziemię, zielona oznacza wzrost, a złota zapowiada zbiory.

## Taśma z pola

**Taśma z pola** to koniec biegania do skrzyni. Kosztuje 600 zł i pojawia się w połowie czwartego rozdziału. Przy każdym podłączonym polu staje kosz. Wystrzel do niego ziemniaki, a podnośnik wciągnie je na taśmę nad drogą i zawiezie prosto do skrzyni na plony.

- Pierwszy zakup podłącza trzy pola, każdy następny poziom kolejne. Szesnaście poziomów wystarcza na wszystkie osiemnaście.
- Kosz mieści **120 ziemniaków**. Na tabliczce widać, ile w nim jest.
- Z kosza korzystają też rolnicy i drony. Mają bliżej, więc zbierają szybciej.
- Gdy skrzynia na plony jest pełna, taśma oddaje nadmiar prosto do skupu. Lampka nad zakrętem świeci wtedy na żółto. Kosze nigdy nie czekają.
- Jakość ziemniaków się nie zmienia. Taśmę zatrzymasz przełącznikiem na jej karcie w drzewku.

## Skrzynia na plony

Jest jedna i stoi na lewo od grządek. Mieści **100 surowych ziemniaków**, a każdy poziom dodaje 100 miejsc, do 900. **PPM** wsypuje do niej ziemniaki ze zbiornika, a **LPM** je wciąga. Po zakupie podajnika **F** włącza i zatrzymuje dopływ do leja.

## Skrzynia na towary

Na końcu taśmy stoi jedna duża skrzynia **TOWARY**. Wpada do niej wszystko, co zrobią maszyny, a Ty możesz dorzucić każdy inny towar, także surowe ziemniaki. Rodzaje się nie mieszają i nie blokują.

- **LPM** wciąga towar do zbiornika, a **PPM** wrzuca go z powrotem.
- **E** otwiera **listę**: rodzaj towaru, liczba sztuk, jakość i przycisk **Weź**.
- **F** powiększa skrzynię. Na początku mieści **250 sztuk**, a każdy poziom dodaje 250, do 3250. Skrzynia robi się wtedy dłuższa. Pierwszy poziom kosztuje 140 zł.

Z tej samej skrzyni biorą kierowca, kurier, automat, dron dostawczy i Hania. Nikt nie musi niczego przenosić między magazynami.

W **SKUPIE** trzymaj **PPM**, żeby sprzedać towar ze zbiornika. **F** sprzedaje od razu wszystko ze skrzyni. Wycenę widać przed sprzedażą. Każda sprzedana paczka zalicza się do bieżącego **zamówienia**. Pierwsze to 12 paczek za 18 zł. Doba w grze trwa osiem minut.

## Ulepszenia i automatyzacja

Klawisz **Q** otwiera **drzewko ulepszeń** z każdego miejsca. W środku jest grządka, a od niej rosną gałęzie: Pole, Ty, Ludzie, Taśma, Sprzedaż, Drony i Smaki. Na początku widać tylko kilka kółek. Każdy zakup odsłania następne.

- **Kolor ceny** mówi wszystko: zielona oznacza, że Cię stać, żółta, że jeszcze nie. Kłódka podaje rozdział, który otwiera ulepszenie.
- **Najedź** na kółko, a zobaczysz jedno zdanie, liczbę „teraz → po zakupie”, cenę i czas, w którym na nią zarobisz.
- **Kliknij**, żeby kupić. **Przytrzymaj**, żeby kupować kolejne poziomy jeden po drugim.
- **Pasek wokół kółka** pokazuje poziom, a czerwona chorągiewka cel kampanii.
- **Kółko myszy** przybliża, **PPM** albo **WASD** przesuwa widok, a **spacja** pokazuje całe drzewko.
- Urządzenia, które można zatrzymać, mają przełącznik na swojej karcie.

| Zakładka | Co w niej jest |
| --- | --- |
| Ulepszenia | Całe drzewko |
| Pola | Odmiany na każdym polu i to, kto na nim pracuje |
| Ludzie | Szkolenia, przydział pracy i przerwy |
| Miasto | Umowy na paczki, zamówienia i moda dnia |
| Dzisiaj | Przychody, koszty i skrót tego, jak działa farma |
| Od nowa | Nowa farma ze złotym ziemniakiem |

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

**Dla Ciebie** są trzy ulepszenia. **Moc ssania** wydłuża i poszerza strumień i przyspiesza uprawę: na wyższych poziomach obrabiasz kilka grządek naraz. **Zbiornik** rośnie z 20 do 300 sztuk. **Buty** przyspieszają chodzenie.

### Pracownicy

Klawisz **K** otwiera okno pracowników z każdego miejsca. Widać w nim, kto co teraz robi. Każdą osobę możesz wyszkolić, przenieść do innej pracy albo wysłać na przerwę.

| Kto | Cena | Ulubiona praca |
| --- | ---: | --- |
| **Maja** | 110 zł | Od drugiego rozdziału. Zawsze dba o pole: kopie, sadzi, podlewa, nawozi, strząsa stonkę i zbiera. Wybierasz, czy nosi plon do skrzyni (z taśmą z pola: do kosza), czy do leja |
| **Olek** | 380 zł | Pole, od trzeciego rozdziału |
| **Franek** | 1 100 zł | Pole, od czwartego rozdziału |
| **Zosia** | 5 400 zł | Pole, od piątego rozdziału |
| **Staszek** | 36 000 zł | Pole, od siódmego rozdziału |
| **Bartek** | 700 zł | Noszenie: robi to, czego nie robi jeszcze maszyna. Dosypuje do leja, oddaje obierki, sprzedaje nadwyżkę ziemniaków i zbiera rozsypane |
| **Kasia** | 7 200 zł | Taśma: kręci korbą albo przyspiesza maszynę, na którą czeka reszta |
| **Hania** | 24 000 zł | Stoisko: sprzedaje towar ze skrzyni i nadmiar ziemniaków |
| **Kierowca** | 850 zł | Wozi towar do miasta. Wybierasz, co ma zabierać |

Wszyscy poza Mają i kierowcą mogą robić każdą z czterech prac. Swoją ulubioną, z gwiazdką, wykonują o połowę szybciej. Szkolenie dodaje 20% szybkości. Za każde skończone zadanie dostają 1 zł. Kto nie ma nic do roboty na swoim stanowisku, idzie pomagać na pole i wraca, gdy praca się pojawi.

**Narzędzia rolników.** Na grządkach pracują tylko ludzie. Dawna sadzarka, dozownik i kopaczka są teraz sprzętem, który rolnicy wożą przy taczkach. Każdy z 12 poziomów daje wszystkim +20% szybkości. Od trzeciego rolnik kopie, sadzi, podlewa i nawozi całą grządkę za jednym podejściem, a od szóstego całe pole. Mała część ziemniaków zostaje w ziemi i wychodzi na wierzch po zbiorze. Zbiorą je drony, a bez nich rolnicy.

### Plan farmy pod Tabem

Przytrzymaj **Tab**, żeby zobaczyć całą drogę ziemniaka: pole, taśmę z pola, plony, maszyny, towary i sprzedaż. Przy każdym miejscu widać tempo z ostatniej minuty albo zapas, zapełnienie i liczbę osób. Miejsce, które hamuje resztę, jest czerwone. Niżej jest taśma na żywo, lista wszystkich pracujących i trzy polecane zakupy. Kupisz je bez otwierania drzewka: trzymaj **Tab** i naciśnij **1**, **2** albo **3**.

### Kto sprzedaje za Ciebie

**Kierowca** ma własne auto przy wschodniej bramie. Sam ładuje towar, jedzie do miasta i wraca z pieniędzmi. Rusza z pełnym autem albo po 12 sekundach czekania. Na jego karcie w drzewku albo na zakładce **Ludzie** wybierzesz, czy ma wozić wszystko, tylko towar, czy tylko ziemniaki. Po otwarciu garażu zostawia w skrzyni na plony 60 ziemniaków dla taśmy.

| Kto | Co sprzedaje | Cena | Tempo | Ograniczenie |
| --- | --- | --- | --- | --- |
| **Kierowca** | Wszystko ze skrzyni na towary i ziemniaki ze skrzyni na plony | O 20% wyższa | Kurs do miasta trwa 40 s, z każdym poziomem krócej | Mieści 20 sztuk, z każdym poziomem o 10 więcej |
| **Kurier** | Wszystko ze skrzyni na towary naraz | Zwykła, od piątego poziomu z premią | Co 30 s | Nie bierze plonów z pola |
| **Nadwyżka do skupu** | Tylko surowe ziemniaki | Zwykła | Co 12 s | 10 sztuk na poziom |
| **Automat z chipsami** | Pojedyncze paczki | O 2 zł wyższa | Po jednej | Wolny przy dużej produkcji |
| **Dron dostawczy** | Paczki zamówione w umowach z miastem | Według umowy | Co 10 s | Nie sprzedaje niczego poza umowami |

Wszystkich możesz mieć naraz. Każdego włączysz i zatrzymasz osobno na jego karcie w drzewku.

**Co przyspieszyć?** Przytrzymaj **Tab** i sprawdź, które miejsce jest czerwone. Najwolniejsza maszyna wyznacza tempo całej linii.

**Koszt prądu.** Za każde 10 sztuk obrobionych przez silnik płacisz 1 zł. Praca ręczna i postój maszyn nie zużywają prądu.

**Szersza taśma.** Na początku w rzędzie jadą dwie sztuki. Każdy poziom dodaje jedną, a cała linia robi więcej w tym samym czasie.

## Drony, stonka i miasto

**Stonka.** Od dwóch pełnych pól na grządkach siada stonka i zjada ziemniaki z najbliższego zbioru. Czerwony wykrzyknik pokazuje, gdzie. Wciągnij ją strumieniem, zanim plon dojrzeje. Dostaniesz złotówkę za owada. Kampania tego nie wymaga. **Dron strażnik** robi to za Ciebie.

**Drony zbieracze.** Pierwszy dron kosztuje 1 000 zł i pojawia się w kampanii po kierowcy. Zbiera ziemniaki rozsypane obok grządek i w całym obejściu, także te, które Ci wypadły. Omija pola w trybie ręcznym i wnętrze garażu. Każdy poziom daje większy ładunek i szybszy lot, a co drugi następnego drona, razem pięć. Włączasz je i zatrzymujesz na ich karcie w drzewku.

**Umowy.** Tablica **MIASTO** stoi przy alejce. Trzech klientów zamawia paczki o konkretnym smaku i płaci więcej niż skup, ale dopiero za całą dostawę. Wystrzel paczki w tablicę albo wyślij je ze skrzyni na zakładce **Miasto**. **Dron dostawczy** wozi je sam. Jeśli nie robisz danego smaku, oferta zmieni się po 4 minutach.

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
| Odkurzacz nie wciąga | Zbiornik jest pełny albo jest w nim inny towar. Opróżnij go prawym przyciskiem w skupie, leju lub skrzyni |
| Skrzynia na plony nie przyjmuje towaru | Sprawdź limit miejsc. Trafiają tu tylko surowe ziemniaki. Resztę wystrzel do skrzyni na towary w garażu |
| Rolnicy nie sadzą lub nie nawożą | Sprawdź tryb pola i gotówkę. Po opłaceniu sadzeniaków lub nawozu musi zostać na ich płacę, 1 zł za zadanie |
| Taśma z pola oddaje ziemniaki do skupu | Skrzynia na plony jest pełna. Kup podajnik do leja albo większą skrzynię, jeśli wolisz zostawić plon na chipsy |
| Maja niesie plon do skupu | Skrzynia na plony i lej są pełne. Zrób miejsce, jeśli wolisz zostawić ziemniaki na chipsy |
| Taśma stoi, a skrzynia na towary jest pełna | Sprzedaj wszystko klawiszem F w skupie albo powiększ skrzynię klawiszem F. Na stałe pomoże kierowca lub kurier |
| Maszyna nie kręci się mimo klikania | Nic przed nią nie czeka albo zator jest dalej. Podpowiedź pod wskaźnikiem poda właściwą maszynę |
| Brakuje pieniędzy na sadzenie | Opróżnij kopiec i sprzedaj dzikie ziemniaki. Kopce są darmowe |

## Zapis

Masz **trzy miejsca na farmy**. Na ekranie tytułowym **Kontynuuj** otwiera ostatnią, a **Zapisane farmy** pokazują rozdział, pieniądze, czas gry i datę zapisu każdej z nich. **Nowa gra** zajmuje wolne miejsce, więc niczego nie nadpisze. Zapis usuniesz czerwonym przyciskiem, po potwierdzeniu.

**F5** zapisuje grę, a **F9** wczytuje ostatni zapis tej samej farmy. Po wczytaniu stracisz niezapisane zmiany.

Gra wczytuje zapisy ze wszystkich wcześniejszych wersji. Farma z 0.10.0 zachowuje wszystko: wiadro staje się zbiornikiem, a zbierak mocą ssania na tym samym poziomie. W 0.9.0 towar z regału i stojaka trafia do jednej skrzyni, a jeśli się nie mieści, gra powiększa ją za darmo. Poziomy sadzarki, dozownika, kopaczki, drona deszczowego, stacji i regału zamieniają się w poziomy tego, co je zastąpiło. Zatrudnieni ludzie zostają na swoich stanowiskach. Towar ze starej skrzyni na końcu taśmy zostaje. Silniki kupione przed 0.7.1 dostają trzy dodatkowe poziomy, więc pracują tak szybko jak dotąd. Zapis z 0.6.0 zachowuje wszystko i zaczyna kronikę od znanych liczb. Zapis sprzed 0.6.0 to Farma 1, z kompletem sześciu maszyn, jeśli chipsownia była otwarta. Kupione maszyny stają się silnikami na tym samym poziomie. Towar ze starych stanowisk gra odkupuje, umyte i obrane ziemniaki wracają do surowych, a chipsy w wiadrze i na regale zmieniają się w paczki. Zachowujesz pola, zapasy i sprzęt, a za ulepszenia wycofane w 0.1.9 gra zwraca pełną cenę. W zapisach sprzed 0.1.8 chipsownia jest już otwarta. Przy przejściu z wersji 0.1–0.1.5 dotychczasowa sprzedaż zalicza się do pierwszego zamówienia. Po usunięciu magazynu B gra przenosi jego partie do wolnych skrzyń. Gdy wszystkie są zajęte, towar czeka w zapisanej kolejce. Wystarczy zwolnić miejsce. Za cztery usunięte urządzenia z poprzedniej wersji gra zwraca jednorazowo ich dotychczasowe ceny, łącznie do 422 zł.

Zapisy to `farma-v1.json`, `farma-v1-2.json` i `farma-v1-3.json` w katalogu Unity `Application.persistentDataPath`. Gra trzyma poprzednią kopię każdego z nich z rozszerzeniem `.bak`. Autozapis działa co 45 sekund gry, po zakupie i przy zamykaniu. Pliki zapisują się w tle, żeby gra się nie zatrzymywała.

## Sprawdzenie projektu

- W katalogu głównym uruchom `dotnet run --project Tests/Logic.csproj` z .NET 8. Testy korzystają z tych samych definicji co scena. SDK .NET 8 potrzebne jest tylko do tych testów.
- W Unity po starcie Play wybierz **Potato Empire → Sprawdź scenę podczas gry**. Test sprawdza URP, kamerę, trafianie w cele, trasę NavMesh, siedem odgłosów i serializację Unity. W osobnej scenie fizycznej wykonuje rzuty do kopii obu skrzyń bez ingerencji w stan farmy.
- [Projekt gry](GAME_DESIGN.md) · [Wyniki symulacji i testy ręczne](ROADMAP.md#weryfikacja-0110) · [Zasady rozwoju](AGENTS.md)
