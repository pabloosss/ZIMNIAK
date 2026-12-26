# Potato Empire • postęp

Zaznaczenie oznacza implementację w kodzie. Testy uruchomieniowe mają osobną listę. Projekt jest prototypem na PC. Aktualne zasady i cennik opisuje [projekt gry](GAME_DESIGN.md#ulepszenia-w-wersji-0140). Wpisy do 0.1.4 przedstawiają historię wcześniejszych wersji.

## 0.1 • gospodarstwo i garaż

- [x] Kamera FPP, widoczne dłonie, WASD, bieg, działania myszą i E.
- [x] Scena Farma, modele low-poly, garaż, oświetlenie, cykl dobowy i polski HUD.
- [x] Kopanie, sadzenie, podlewanie, nawóz, wzrost i zbiór do wiadra.
- [x] Odkładanie i podnoszenie wiadra oraz skrzynia do wymiany partii.
- [x] Mycie, obieranie, krojenie, smażenie z oknem jakości, solenie, pakowanie.
- [x] Skup ziemniaków i paczek, dzienna premia, zlecenie ratunkowe i komputer z bilansem.
- [x] Sklep, sześć automatów na stałych stanowiskach, taśmy i zatrzymanie przy pełnym buforze.
- [x] Zraszacze, zakup działki i zatrudnienie Mai z transportem, doświadczeniem, przerwami i płacą.
- [x] Zapis, wczytanie, kopia zapasowa, autozapis i rozpoczęcie od nowa.

## Weryfikacja 0.1

- [x] Kompilacja skryptów wykonawczych C# z bibliotekami UnityEngine 2022.3.62 poza edytorem.
- [x] Testy logiki .NET, w tym 48 000 kroków symulacji i kontrola liczby porcji po odtworzeniu stanu. Praca NPC w tym teście symuluje dotarcie do celu, pomija przejście po mapie.
- [x] Sprawdzenie składni YAML, odwołań w scenie, prefabie i katalogach oraz identyfikatorów .meta.
- [ ] Pierwszy import w Unity, kompilacja skryptów edytora, Play i test z menu Potato Empire.
- [ ] Kontrola cieni, materiałów, tekstów, dłoni, widoku przy 16:9 i 16:10 oraz kolizji.
- [ ] Ręczne przejście od grządki do sprzedaży, zakup maszyny i obserwacja trasy Mai na obu działkach.
- [ ] Zapis F5 w trakcie pracy taśmy, F9, ponowne otwarcie programu i sprawdzenie pliku zapasowego.
- [ ] Build Windows i pomiar wydajności oraz alokacji w Profilerze.

## 0.1.1 • podnoszenie i praca ręczna

- [x] Osobny obiekt i identyfikator każdego ziemniaka, fizyka lotu, odbić i toczenia.
- [x] Chwyt, upuszczanie, rzut, wybór sztuki z wiadra, szybkie zbieranie celownikiem i podświetlenie.
- [x] Wiadro na pięć sztuk, mieszanie jakości i zachowanie produktów przy przepełnieniu.
- [x] Zbliżenie na stół, czyszczenie, obieranie, krojenie, solenie i pakowanie na ruchy. Zmiana koloru podczas smażenia.
- [x] Pył przy kopaniu, skórki, strumień wody, dźwięki uderzeń i narzędzi.
- [x] Migracja poprzednich zapisów, odtworzenie pozycji i prędkości bulw oraz częściowo wykonanej pracy.
- [x] Kompilacja skryptów wykonawczych poza edytorem i 69 testów logiki .NET.
- [ ] W Play sprawdzić chwyt z różnych odległości, rzuty do pełnego i pustego wiadra, trafienia w blat, gesty przy różnym DPI i głośność efektów.
- [ ] W Play wczytać zapis z wersji 0.1, a następnie wykonać zapis i odczyt podczas lotu, pracy przy stole oraz transportu na taśmie.

## 0.1.2 • ręczna produkcja i magazyn

- [x] Łopatka, sadzenie na zwolnienie przycisku, podlewanie trzech bruzd, nawóz i siła wyrzutu przy zbiorze.
- [x] Rzut od dłoni ze wskazaniem toru i miejsca, odstawianie wiadra przy przeszkodach, animowanie przenoszenia towaru.
- [x] Plamy ziemi, skórki, rytmiczne cięcie, potrząsanie koszykiem, naprzemienne solenie i zgrzewarka z lampką. Dźwięki wody, drewna i smażenia.
- [x] Dwa regały po trzy skrzynie, odkładanie po sztuce i partiami, częściowa obróbka, dostawy do B1, dwa podajniki i wysyłka z A.
- [x] Format zapisu 3 z migracją z formatów 1 i 2.

### Weryfikacja 0.1.2

- [x] Kompilacja skryptów gry i pomocniczego testu rzutów z bibliotekami UnityEngine 2022.3.62 poza edytorem. Sprawdzenie YAML i odwołań zasobów.
- [x] 128 testów logiki .NET. Obejmują 2000 losowych operacji magazynowych, 216 obliczonych torów do skrzyń i 15 do wiadra. Obliczenia torów pomijają kolizje silnika.
- [x] Symulacja czterech dób i opróżnienia linii. 15 695 kroków, 41 zatrzymań i wznowień po wysyłce, 524 sprzedane paczki. Co krok sprawdzono stan towaru i pieniędzy. Przybycie Mai do celu jest symulowane.
- [ ] W Play uruchomić test z menu Potato Empire. Obejmuje 48 dodatkowych rzutów w scenie PhysX z kopiami ścian skrzyń.
- [ ] W Play sprawdzić tor i odbicia przy pełnej skrzyni i wiadrze, widoczność etykiet, kolizje, tempo ruchów, głośność i zbliżenia na różnych proporcjach obrazu.
- [ ] Sprawdzić przejście od pierwszego sadzenia do sprzedaży, zapis z wcześniejszej wersji w JsonUtility, wizualny przebieg dostaw i obciążenie w Profilerze.

## 0.1.3 • większe zbiory i automatyzacja

- [x] Wiadro na 20 sztuk, warstwy bulw, partie do 20 sztuk w garażu, praca seriami i potrójne uchwyty.
- [x] Magazyn przy polu na 100 nieobranych ziemniaków, rozbudowa do 200 i 400, podział na surowe i umyte, przeładunek z pozostawieniem nadmiaru.
- [x] 18 pozycji sklepu, panel sterowania automatami, zbierak, sadzarka, dozownik nawozu, napęd linii, podajnik, kurier i monitor pod Tab.
- [x] Format zapisu 4 z migracją formatów 1–3. Sprawdzenie starych pozycji gracza, wiadra i luźnych sztuk w miejscu nowego magazynu.
- [x] 190 testów logiki .NET. W tym pełna obróbka 20 sztuk z zapisem i wznowieniem, 72 trajektorie do nowych komór oraz symulacja 16 199 kroków. Przy wstrzymaniu odbioru przez dwie doby magazyn osiągnął 400/400. Po odblokowaniu sprzedano 1050 paczek z 1050 bulw. Dojście Mai do celu jest symulowane.
- [x] Kompilacja skryptów wykonawczych oraz testu rzutów z bibliotekami UnityEngine poza edytorem i walidacja zasobów.
- [ ] W Play sprawdzić 64 rzuty PhysX z menu, ergonomię wiadra, Tab, zbliżenia i czytelność sklepu.
- [ ] Sprawdzić drogę Mai do obu celów, zapis Unity podczas dostawy, widoczność transportu i wydajność przy pełnym magazynie.

## 0.1.4 • od sadzenia do wysyłki

Sklep oferuje 54 zakupy w dziewięciu kategoriach po sześć pozycji. Osobna zakładka **Sterowanie** służy do obsługi podstawowych urządzeń. W tej wersji każde z 36 nowych ulepszeń otrzymało własny przełącznik.

- [x] **Uprawy.** Tunel i lampy skracają wzrost. Sadzeniaki i kompost obniżają koszty, selekcja podnosi jakość, a pług pozwala sadzarce wykonać dwa zadania jednym przejazdem.
- [x] **Zbiory.** Kopaczka wykopuje pojedyncze bulwy. Dron może dostać radar i poczwórny chwytak. Taczka przyspiesza pracę Mai, termos skraca przerwy.
- [x] **Moduły.** Każdy z sześciu automatów otrzymał własne ulepszenie. Zmienia ono szybkość, jakość produktu lub zużycie materiałów.
- [x] **Logistyka.** B2 i B3 służą do przechowywania, łączenia i ponownego podawania partii. Ramię przenosi paczki na A, robot uzupełnia brakujący etap między maszynami, a czujniki przyspieszają automat blokujący taśmę.
- [x] **Handel.** Skup odbiera nadwyżki ponad 60 surowych ziemniaków. Ekspres, automat z chipsami, premia za pełne palety, certyfikat i gwarancja ceny zmieniają opłacalność wysyłek.
- [x] **Ekwipunek.** Buty, chwytak teleskopowy, krata zsypowa, skaner załadunku, termostat z koszem i ramię odbiorcze ułatwiają pracę przy ręcznej obsłudze linii.
- [x] **Zapis.** Format 5 obsługuje migrację formatów 1–4, pamięta przełączniki, postęp pracy nowych urządzeń i rozliczenia materiałów.

### Weryfikacja 0.1.4

- [x] Kompilacja skryptów wykonawczych C# z bibliotekami UnityEngine poza edytorem.
- [x] Testy logiki .NET dla wysyłek, w tym częściowa sprzedaż nadwyżek, rezerwa dla kuriera, jednokrotne przyznanie premii i wznowienie po zapisie.
- [x] Trzy doby symulacji .NET bez Mai, z przerwą drona, dwoma odczytami zapisu i kontrolą liczby sztuk co krok. Zebrano 2414 ziemniaków, sprzedano 2345 paczek. Test symuluje spoczynek bulw na grządce. Loty i kolizje wymagają osobnej próby w Unity.
- [x] Testy rozładunku przez zsyp, priorytetów skanera i ramienia, termostatu, skrótu **Połącz magazyny** oraz migracji z wersji 0.1.3.
- [ ] W Play sprawdzić każdą zakładkę sklepu, wymagania zakupów, widoczność przełączników i oznaczenia wyłączonych urządzeń.
- [ ] W Play przejąć bulwę przed dronem, zapełnić magazyn i zwolnić miejsce. Sprawdzić reakcję kopaczki i drona, trasę Mai i działanie kraty z częściowo pełnym magazynem.
- [ ] Sprawdzić w Unity odczyt starego zapisu oraz F5 i F9 podczas lotu drona, pracy robota, odliczania kuriera i oczekiwania na odbiór podniesionego kosza.
- [ ] Zmierzyć wydajność w Profilerze przy wszystkich zakupach, pełnym magazynie i luźnych ziemniakach na polu. Obejrzeć modele oraz animacje w gotowym buildzie Windows.

## 0.1.5 • większa farma i jeden regał

- [x] Rozbudowa z jednej do czterech działek po trzy grządki. Południe i pole za sadem mają własne tablice i ścieżki. Zakup trzeciego i czwartego pola przyspiesza obsługę sadzarki, kopaczki i drona.
- [x] Plan zasiewów w zakładce **Sterowanie**. Złota, Wczesna i Olbrzym różnią się czasem wzrostu, liczbą bulw i jakością. **R** na wolnej grządce wybiera odmianę dla kolejnych nasadzeń. **F** zmienia tryb całej działki.
- [x] Osobne sterowanie pomocą maszyn i Mai na każdym polu. Sadzarka i kopaczka obsługują grządki po kolei. Dron omija pola ręczne.
- [x] Jeden regał w garażu z trzema skrzyniami S1–S3, wspólnym odbiorem paczek, etykietami produktów i podświetleniem celu. Maja dostarcza do magazynu przy polu lub do myjki.
- [x] Scalacz dopełnia skrzynie paczkami o równej jakości. Podajnik zwrotny oddaje partię do odpowiedniego automatu z zachowaniem postępu. Przenośniki mają pierwszeństwo.
- [x] Zmienione ceny i warunki zakupów. Premie automatów sumują się. Wielkość partii wpływa na czas obróbki. Wspólny licznik opłat za prąd obejmuje tylko produkty obrabiane maszynowo. Gwarancja 8 zł działa od jakości 80.
- [x] Format zapisu 6 z migracją formatów 1–5. Stare partie czekają na wolne miejsce w zapisanej kolejce. Usunięte urządzenia z wersji 0.1.4 dają jednorazowy zwrot do 422 zł.

### Weryfikacja 0.1.5

- [x] Kompilacja skryptów gry i testu fizyki z bibliotekami UnityEngine 2022.3.62 poza edytorem. Kontrola identyfikatorów i odwołań zasobów.
- [x] Symulacja migracji pełnych sześciu skrzyń, 100 ziemniaków przy polu, czterech wycofanych zakupów oraz wczytania gry w trakcie odbierania kolejki.
- [x] Porównanie dwóch dób z tą samą odmianą Złota i pełnym wyposażeniem poza dodatkowymi gruntami. Maja jest wstrzymana. Test .NET ustawia wykopane ziemniaki w spoczynku na grządce przed zbiorem drona. Wynik obejmuje sprzedaż, zużyte materiały i prąd, pomija jednorazowe inwestycje.

| Grządki | Sprzedane paczki | Sprzedane surowe sztuki | Wynik operacyjny |
| ---: | ---: | ---: | ---: |
| 3 | 779 | 0 | 5336 zł |
| 6 | 1530 | 0 | 10 970 zł |
| 9 | 2354 | 0 | 17 616 zł |
| 12 | 2518 | 430 | 19 996 zł |

### Do sprawdzenia w Unity

- [ ] Uruchomić scenę Farma i wybrać **Potato Empire → Sprawdź scenę podczas gry**. Skontrolować trafienia do wszystkich trzech skrzyń i obu komór magazynu ziemniaków. Sprawdzić drogę Mai od ostatniej grządki do magazynu.
- [ ] Otworzyć działki po kolei. Obejrzeć tablice i lampki od strony garażu oraz od strony sadu. Zmienić plan po zasadzeniu jednej grządki. Sprawdzić, czy obecna uprawa kończy wzrost bez zmiany odmiany, a dwie następne dostają nowe sadzeniaki.
- [ ] Przełączyć jedno pole na tryb ręczny przy włączonych wszystkich urządzeniach. Porównać pracę zraszaczy, Mai, drona i kopaczki na sąsiednich polach. Wykonać ręczny zbiór Olbrzyma z nawozem i selekcją bulw.
- [ ] Zapełnić skrzynie i włączyć odbiór z pakowarki. Przy 18 paczkach w skrzyni skierować do niej 5 paczek tej samej jakości. Obejrzeć transfer dwóch sztuk, następnie zwolnić miejsce na trzy pozostałe. Powtórzyć dla różnych jakości.
- [ ] Przerwać obieranie partii, odłożyć ją na regał i włączyć podajnik zwrotny. Sprawdzić czas pozostałej pracy, opłatę za prąd i zatrzymanie przed zarezerwowaną taśmą. Porównać czasy partii z 5, 6 i 20 sztuk.
- [ ] Wczytać zapis z poprzednimi urządzeniami i sześcioma zajętymi skrzyniami. Zweryfikować zwrot według starych cen, kolejność odbioru zapasów i zachowanie jakości. Zrobić F5 i F9 przed zwolnieniem ostatniej skrzyni. Sprawdzić, że zwrot się nie powtarza.
- [ ] Sprawdzić wydajność w Profilerze przy dwunastu obsadzonych grządkach, pełnym magazynie i włączonej linii. Sprawdzić czytelność planu zasiewów w buildzie Windows.

## 0.1.6 • rozwój bez końca i nowy wygląd

- [x] Seria rosnących zamówień zamiast jednej premii dziennie.
- [x] Sześć ulepszeń z poziomami, cztery płatne smaki, moda dnia, zarobek przy wyłączonej grze i nowa farma ze złotymi ziemniakami.
- [x] Prąd pięć razy tańszy. Pełna linia zużywa 60 gr na paczkę zamiast 3 zł.
- [x] Napisy na tablicach zasłaniane przez ściany i niewidoczne od tyłu. Łagodniejsze światło, malowany grunt, nowe rośliny, dłonie i narzędzia, zamknięty tył dachu.
- [x] Wykopane ziemniaki pojawiają się od razu we właściwym miejscu. Komunikaty nie zasłaniają pracy przy blacie ani nagłówka sklepu.
- [x] Nowy HUD z paskiem zamówienia i animowanym saldem. Ustawienia czułości myszy, głośności i pola widzenia. E zamyka sklep.
- [x] Format zapisu 7 z migracją formatów 1–6.

### Weryfikacja 0.1.6

- [x] Testy logiki .NET, w tym seria zamówień liczona niezależnie, migracja zapisu w formacie 6 i odrzucanie uszkodzonych danych.
- [x] Kompilacja skryptów gry poza edytorem z bibliotekami UnityEngine 2021.3.33, bo wersji 2022.3 nie było w publicznym repozytorium pakietów. Skrypty z `Assets/Editor` nie były kompilowane. Kontrola identyfikatorów i odwołań zasobów.
- [x] Rozgrywka na zastępczej wersji silnika poza Unity: droga od grządki do sprzedaży, losowe klawisze i kliknięcia oraz podgląd ekranów. Światło, cienie i NavMesh mogą w Unity wyglądać lub działać inaczej.
- [x] Symulacja tempa z uproszczonym graczem, który kupuje, gdy tylko może. Komplet 54 urządzeń po około 35 minutach, pierwszy złoty ziemniak po około 30, osiem po godzinie. Człowiek będzie potrzebował więcej czasu.
- [x] Porównanie dwóch dób z pełnym wyposażeniem, jak w 0.1.5:

| Grządki | Sprzedane paczki | Sprzedane surowe sztuki | Wynik operacyjny |
| ---: | ---: | ---: | ---: |
| 3 | 779 | 0 | 9374 zł |
| 6 | 1530 | 0 | 20 329 zł |
| 9 | 2354 | 0 | 32 891 zł |
| 12 | 2518 | 430 | 36 247 zł |

### Przejście na Unity 6

- [x] Projekt działa odtąd na Unity 6000.2.5f1 i URP 17.2. Nowe nazwy fizyki: `linearVelocity`, `linearDamping`, `PhysicsMaterial`. Starsze wersje Unity nie skompilują projektu.
- [x] Naprawiony błąd CS1061 w `PlayCheck.cs`, który blokował uruchomienie gry. Skrypty edytora są teraz sprawdzane poza Unity jako osobny moduł, z atrapami `UnityEditor` i URP.

### Do sprawdzenia w Unity 0.1.6

- [ ] Import projektu, konsola bez błędów, Play i **Potato Empire → Sprawdź scenę podczas gry**.
- [ ] Napisy na tablicach z przodu, z tyłu i zza ściany. Shader `Sign` nie był jeszcze kompilowany.
- [ ] Światło i cienie w dzień, wieczorem i w garażu. Ustawienia URP zmienia skrypt przy otwarciu projektu.
- [ ] Wczytanie własnego zapisu z 0.1.5, zakup poziomu i smaku, nowa farma, wypłata po ponownym uruchomieniu.
- [ ] Trasa Mai, dźwięk, build Windows i wydajność w Profilerze.

## 0.1.7 • nowy wygląd interfejsu

- [x] Wspólny styl całego interfejsu: drewniane tablice, papier, czcionka Baloo 2 z polskimi znakami i 96 własnych ikon.
- [x] Sklep jako stragan z kartami ulepszeń, zakładkami po lewej, liczbą dostępnych zakupów i paskiem odkładania na cenę.
- [x] Nowe karty poziomów i smaków, przełączniki automatów, plan zasiewów, zamówienia i złote ziemniaki.
- [x] Nowy HUD: cel, portfel z porą dnia, wiadro, magazyn, zamówienie, linia produkcyjna oraz podpowiedzi z rysowanymi klawiszami i myszą.
- [x] Nowe menu pauzy. Zasady gry, ceny i format zapisu bez zmian.

### Weryfikacja 0.1.7

- [x] Testy logiki .NET i kompilacja skryptów gry poza Unity z bibliotekami 2021.3.33, z zamienionymi nazwami fizyki.
- [x] Podgląd HUD, sklepu i menu narysowany przez kod gry poza Unity, na nowej i pełnej farmie, z kontrolą mieszczenia się tekstów. Kliknięcia zakupu, przełącznika i zakładek.
- [ ] W Unity 6000.2.5f1: import grafik i czcionki, ostrość tekstu, kolory, wydajność OnGUI oraz **Potato Empire → Sprawdź scenę podczas gry**.

## 0.1.8 • najpierw ziemniaki, potem chipsy

- [x] Pierwszy etap gry: uprawa i sprzedaż surowych ziemniaków po 2 zł, a o jakości od 95 po 3 zł.
- [x] Chipsownia za 150 zł: drewniana brama garażu z ceną, otwieranie klawiszem E lub w sklepie, animacja podnoszenia.
- [x] Porównanie zysku z ziemniaka i paczki oraz kosztów sześciu etapów w zakładce **Produkcja**.
- [x] Folia za 1 zł na każdą paczkę zamiast 1 zł na pięć. Koszt materiałów widoczny przy stanowisku.
- [x] Sprzęt linii, poziomy i smaki z kłódką do czasu otwarcia chipsowni. Cele i postęp dla pierwszego etapu.
- [x] Format zapisu 8. Starsze zapisy mają otwartą chipsownię.

### Weryfikacja 0.1.8

- [x] 351 testów logiki .NET, w tym pierwszy etap, otwarcie, koszty, migracja z formatu 7 i nowa farma.
- [x] Kompilacja gry i osobno skryptów edytora poza Unity z bibliotekami 2021.3.33, z zamienionymi nazwami fizyki.
- [x] Przejście od pierwszej grządki przez bramę do sprzedaży paczek oraz losowe sterowanie na zastępczym silniku. Podgląd bramy, HUD i sklepu.
- [x] Symulacja tempa: chipsownia po około 4 minutach, wszystkie urządzenia po około 42 minutach.
- [ ] W Unity 6000.2.5f1: wygląd i kolizja bramy, animacja otwierania, czytelność szyldu, tempo pierwszych 10 minut oraz **Potato Empire → Sprawdź scenę podczas gry**.

## 0.1.9 • od jednej grządki

- [x] Start z 5 zł i jedną grządką. Nowe ceny od złotówki za ziemniaka po 120 000 zł za ostatni przepis.
- [x] Kampania w lewym górnym rogu: 50 kroków w siedmiu rozdziałach z wyjaśnieniem, paskiem postępu, ceną i nagrodą. Po niej stałe porady zakupowe.
- [x] 30 grządek na dziesięciu polach, kupowanych pojedynczo przy tabliczce na polu lub w sklepie.
- [x] Większa mapa: wschodnia i południowa część farmy, alejka z latarniami, staw, droga, dom, traktor, strach na wróble i sad.
- [x] Sklep od nowa: osiem zakładek otwieranych z rozdziałami, 24 urządzenia i 6 ulepszeń ogólnych, na każdej karcie jedno działanie „teraz → po zakupie”.
- [x] 30 wycofanych pozycji. Ich działanie weszło do poziomów innych ulepszeń albo zniknęło, a stare zapisy dostają zwrot.
- [x] Format zapisu 9 z migracją formatów 1–8.

### Weryfikacja 0.1.9

- [x] 330 testów logiki .NET, w tym przejście całej kampanii, każdy poziom każdego ulepszenia, 30 grządek, migracja z formatu 8 i zwroty.
- [x] Kompilacja gry i osobno skryptów edytora poza Unity z bibliotekami 2021.3.33, z zamienionymi nazwami fizyki.
- [x] Przejście od pierwszej grządki do paczek oraz losowe sterowanie na zastępczym silniku. Podgląd kampanii, sklepu i mapy.
- [x] Symulacja tempa: chipsownia po około 21 minutach, pełna automatyka po około 110, wszystkie pola po około 5 godzinach.
- [ ] W Unity 6000.2.5f1: tempo pierwszych 20 minut, droga Mai na wschodnie pola, wydajność przy 30 grządkach, wygląd nowej mapy oraz **Potato Empire → Sprawdź scenę podczas gry**.

## 0.2.0 • eskadra i miasto

- [x] Cztery rodzaje dronów: do pięciu zbieraczy naraz, deszczowy, strażnik i dostawczy, oraz stacja przyspieszająca wszystkie loty.
- [x] Stonka na uprawach od dwóch pól. Gracz strząsa ją ręcznie, dron strażnik automatycznie.
- [x] Umowy z miastem: trzy oferty na paczki o wybranym smaku, tablica przy alejce i zakładka w sklepie.
- [x] Obierki z obieraczki, skup u rolnika i skrobiarnia.
- [x] Siedem nowych ulepszeń, zakładki **Drony** i **Miasto**, nowe ikony, nowy rozdział kampanii. Razem 64 kroków.
- [x] Format zapisu 10 z migracją formatów 1–9.

### Weryfikacja 0.2.0

- [x] 358 testów logiki .NET, w tym loty pięciu dronów i ich wczytanie, stonka, umowy, obierki, migracja z formatu 9 i cała kampania.
- [x] Kompilacja gry i osobno skryptów edytora poza Unity z bibliotekami 2021.3.33, z zamienionymi nazwami fizyki.
- [x] Przejście od pierwszej grządki do paczek i losowe sterowanie na zastępczym silniku. Podgląd nowych obiektów i zakładek.
- [x] Symulacja tempa: chipsownia po około 21 minutach, pierwszy dron po około 118, pełny rozdział o dronach po około 135.
- [ ] W Unity 6000.2.5f1: płynność lotu pięciu dronów, widoczność stonki, celowanie w tablicę i beczkę, wydajność przy 30 grządkach oraz **Potato Empire → Sprawdź scenę podczas gry**.

## 0.2.1 • nowa grafika świata

- [x] Własne shadery: powierzchnie z fakturą, światło przechodzące przez liście, kołysanie na wietrze i cienie chmur; niebo ze słońcem, chmurami, gwiazdami i księżycem; woda w stawie.
- [x] Zaokrąglone krawędzie wszystkich brył, faktury drewna, metalu i ziemi, lekko różne odcienie desek i dachówek.
- [x] Dęby, brzozy, świerki, jabłonie i krzewy z pojedynczych liści, trawa, kwiaty, wzgórza z polami, lasy i wieś na horyzoncie.
- [x] Nowe krzaki i kwiaty ziemniaka, redliny, dłonie, Maja, traktor, wiatrak, dom, staw z pomostem i dachy z dachówek.
- [x] Dym z komina, motyle, ptaki, kaczki, spadające liście i świetliki. Latarnie i okna świecą po zmroku.
- [x] Poświata, korekcja kolorów, winieta i zacienienie zagłębień (SSAO).

### Weryfikacja 0.2.1

- [x] Shadery skompilowane kompilatorem DXC z bibliotekami URP 17.2, kod skompilowany z bibliotekami UnityEngine.
- [x] Testy logiki, przejście początku gry i losowe akcje w silniku zastępczym, podgląd 3D poza Unity.
- [ ] Wygląd i liczba klatek w Unity 6000.2.5f1, także na słabszej karcie graficznej.

## 0.3.0 • jedna taśma

- [x] Sześć osobnych stanowisk zastąpiła jedna taśma od leja do skrzyni z paczkami. Nic nie trzeba nosić między maszynami.
- [x] Korba z rytmem, serią i premią jakości za dobre smażenie. Przytrzymanie jako spokojniejszy sposób.
- [x] Silnik do każdej maszyny, 15 poziomów. Nowe ulepszenie Szersza taśma, termostat z pięcioma poziomami.
- [x] Rozpęd linii z zegarem na ścianie i rekordowa bulwa do złapania.
- [x] Nowe modele i animacje: lej, myjka ze szczotkami, bęben, nóż na kole, frytkownica z kominem, solniczka, prasa z folią.
- [x] Plan taśmy pod Tab, podpowiedź, którą maszyną zakręcić, i przebudowana kampania. Razem 66 kroków.
- [x] Format zapisu 11 z migracją formatów 1–10.

### Weryfikacja 0.3.0

- [x] 338 testów logiki .NET, w tym rytm korby, zatory, pełna skrzynia, zmiana smaku, rozliczenie materiałów, migracja z formatu 10 i cała kampania.
- [x] Kompilacja gry poza Unity z bibliotekami 2021.3.33 i zastępczymi typami URP 17.
- [x] Przejście od pierwszej grządki do sprzedaży paczek i losowe sterowanie na zastępczym silniku. Podgląd 3D hali i każdej maszyny.
- [x] Symulacja tempa: pierwsze paczki po około 24 minutach, sześć silników po około 56, wszystkie grządki po około 4,5 godziny.
- [ ] W Unity 6000.2.5f1: wyczucie rytmu korby, czytelność taśmy, płynność przy pełnej linii, wczytanie zapisu z 0.2.1 oraz **Potato Empire → Sprawdź scenę podczas gry**.

## 0.4.2 • spokojne drony

- [x] Drony zbieracze nie skaczą już nad magazynem. Na dużej farmie następny zbiór był gotowy przed końcem lotu, więc dron zaczynał powrót od nowa i nigdy nie dolatywał na pole.
- [x] Przy pełnym magazynie drony czekają na pomoście, aż zwolni się 10 miejsc, zamiast latać tam i z powrotem po jedną sztukę.
- [x] Lot ma ograniczoną prędkość.
- [ ] Sprawdzić w Play na farmie z 30 grządkami.

## 0.5.0 • pracownicy, prostszy sklep i plan farmy

- [x] Sklep od nowa: strona Polecane z trzema zakupami i powodem, dziewięć zakładek zamiast jedenastu, jedno zdanie i jedna liczba przy każdym ulepszeniu. Zakładki i ulepszenia pojawiają się z kampanią.
- [x] Włączniki urządzeń przeniesione do miejsc, w których się je kupuje. Osobna zakładka Sterowanie usunięta.
- [x] Czworo nowych pracowników: Bartek, Olek, Kasia i Hania. Cztery prace do wyboru, ulubiona praca, szkolenia, płaca za zadanie.
- [x] Okno zarządzania pracownikami pod klawiszem K, razem z Mają i kierowcą.
- [x] Postacie pracowników na farmie, każda w innym ubraniu.
- [x] Większe wiadro: od 20 do 100 sztuk.
- [x] Dron zbieracz zbiera z całego obejścia, kosztuje 420 zł zamiast 2 000 zł i pojawia się w rozdziale 4.
- [x] Plan pod Tabem: droga ziemniaka z tempem z ostatniej minuty, najsłabsze miejsce, stan pracowników i zakupy klawiszami 1, 2 i 3.
- [x] Format zapisu 13 z migracją i testem zapisu 0.4. Kampania ma 74 kroki.

### Weryfikacja 0.5.0

- [x] Testy logiki .NET, w tym praca na każdym stanowisku, brak pieniędzy na płace, duże wiadro, zbieranie z podwórka i zakupy z planu.
- [x] Kompilacja skryptów gry i edytora poza Unity, przejście gry w silniku zastępczym i losowe klikanie bez błędów.
- [x] Podgląd wszystkich zakładek, planu i postaci poza Unity.
- [x] Symulacja tempa: najdłuższa przerwa między zakupami 4,6 minuty, wszystkie grządki po 2 godzinach i 35 minutach.
- [ ] W Unity sprawdzić trasy pracowników między garażem, magazynem, polami i skupem oraz to, czy nie zasłaniają maszyn.
- [ ] W Unity sprawdzić sklep i plan przy 16:9 i 16:10, z prawdziwą czcionką.
- [ ] W Unity zmierzyć płynność z pięcioma dronami, wszystkimi pracownikami i 30 grządkami.
- [ ] Ocenić tempo końcówki. Od drugiej godziny zarobek rośnie bardzo szybko.

## 0.6.0 • maszyna po maszynie i menu główne

- [x] Na start tylko surowe ziemniaki. Garaż otwiera się z myjką za 80 zł, a pięć następnych maszyn kupuje się po kolei przy taśmie albo w sklepie.
- [x] Każdy etap daje towar do sprzedania: umyte i obrane ziemniaki, plasterki, chipsy bez soli, solone chipsy i paczki.
- [x] Miejsca na maszyny wzdłuż taśmy, skrzynia z ceną następnej i maszyna zjeżdżająca z góry po zakupie.
- [x] Rozdział 3 kampanii prowadzi przez wszystkie maszyny. Kampania ma 80 kroków.
- [x] Ekran tytułowy z logo i widokiem na farmę, trzy miejsca zapisu, autorzy.
- [x] Wstęp: list od dziadka i trzy ujęcia najważniejszych miejsc.
- [x] Ustawienia: jakość grafiki, pełny ekran, rozdzielczość i synchronizacja obrazu.
- [x] Format zapisu 14 z migracją i testem zapisu 0.5.

### Weryfikacja 0.6.0

- [x] Testy logiki .NET: sprzedaż po każdej maszynie, przejazd obok pustych miejsc, blokady zamówień i smaków, migracja formatów 1–13, odrzucanie niemożliwych zapisów.
- [x] Kompilacja skryptów gry poza Unity. Przejście gry w silniku zastępczym od pierwszej grządki przez sześć zakupów maszyn do paczki, losowe klikanie bez błędów.
- [x] W silniku zastępczym: trzy zapisy, kontynuacja, usuwanie, uszkodzony plik, brak wolnego miejsca, pominięcie wstępu.
- [x] Symulacja tempa: garaż po 18 minutach, komplet maszyn po 39, najdłuższa przerwa między zakupami około 4 minut.
- [ ] W Unity sprawdzić czcionkę listu, ujęcia kamery na ekranie tytułowym i czas wczytywania farmy.
- [ ] W wersji Windows sprawdzić zmianę rozdzielczości, pełny ekran i trzy poziomy grafiki.
- [ ] Przed wydaniem na Steam ustalić nazwę firmy i produktu w ustawieniach projektu, a zapisy przenieść do nowego folderu.

## 0.18.0 • ogromne pola i nowe zbieranie

- [x] Dwadzieścia pól, każde pięć razy większe niż dotąd (28 × 18 m), w czterech kolumnach.
- [x] Zbieranie całego pasa podczas marszu. Im lepszy sprzęt, tym szerszy pas.
- [x] Sadzenie jednym ruchem. Koniec z kopaniem, podlewaniem i nawożeniem.
- [x] Traktor do jazdy jako sprzęt po odkurzaczu. Rolnicy też jeżdżą traktorami.
- [x] Każde pole ma pięć własnych poziomów i tabliczkę, a pod Q jest mapa pól.
- [x] Skrzynia na plony do 40 000, a na towary do 39 000 sztuk.
- [x] Sad, staw i las przeniesione na północ, obok hali.
- [x] Drony zbieracze szybciej sprzątają duże pola.
- [x] Format zapisu 27 z migracją i testem starej farmy.

### Weryfikacja 0.18.0

- [x] Testy zasad gry i kompilacja z bibliotekami Unity.
- [x] Symulacja tempa do 170. minuty.
- [x] Pola, jazda, mapa pól, hala, sad, staw i las obejrzane w silniku zastępczym, także po angielsku. Osiem minut gry prawdziwym sterowaniem.
- [ ] Płynność w Unity z dwudziestoma polami i pięcioma taśmami.
- [ ] Prowadzenie traktora myszą i klawiszami w Unity.

## 0.17.0 • ulepszenia jak mapa farmy i dużo większa hala

- [x] Ekran pod **Q** ułożony jak droga ziemniaka: osiem miejsc, a pod wybranym tylko jego ulepszenia.
- [x] Każda z sześciu maszyn ma dziesięć własnych poziomów. Najwolniejsza jest czerwona, a ekran mówi, ile da jej ulepszenie.
- [x] Komplety maszyn (poziomy 4, 7 i 10) przyspieszają halę, a gwiazdki miejsc podnoszą ceny.
- [x] Linia robi jedną rzecz: więcej ziemniaków w rzędzie.
- [x] Hala szeroka na 22 m, do 25 m w głąb, z przejściami po obu stronach taśm i bramami z przodu i z tyłu. Podajniki pod dachem.
- [x] Tablice na farmie: liczba dobiera wielkość do miejsca i nie chowa się za obrazkiem. Cena pola i stan skrzyni nie znikają po wczytaniu farmy.
- [x] Format zapisu 26 z migracją i testem starej farmy.

### Weryfikacja 0.17.0

- [x] Testy zasad gry i kompilacja z bibliotekami Unity.
- [x] Symulacja tempa do 150. minuty.
- [x] Ekrany, hala, tablice i zakup taśmy obejrzane w silniku zastępczym, także po angielsku. Dwanaście minut gry prawdziwym sterowaniem.
- [ ] Płynność w Unity z pięcioma taśmami i dwunastoma polami.
- [ ] Chodzenie po hali w Unity, światło w jej głębi i wielkość liter na tablicach.

## 0.16.0 • pięć taśm i większy teren

- [x] Do pięciu taśm z chipsami. Pierwsza powstaje maszyna po maszynie, następne kupuje się w całości, z silnikami.
- [x] Hala rosnąca do tyłu, z szerokimi przejściami, jednym lejem i jedną skrzynią na towary.
- [x] Teren ponad dwa razy większy: sad, staw z pomostem, las z polaną, plac za halą.
- [x] Wielka bulwa i kret także w nowych miejscach, z większą nagrodą. Pięć pamiątek ma nowe kryjówki.
- [x] Linia słabsza i tańsza, moc dają taśmy. Każde pole po pierwszej godzinie podnosi zarobek o 16–34%, a nie o 3–7%.
- [x] Ładunki ludzi, kierowcy, drona i umów rosną z produkcją. Złotych ziemniaków jest mniej, a taczki rolników mieszczą złoty plon.
- [x] Zapis nie psuje się już przy bardzo dużym zarobku. Podwójny plon działa też na złotych polach.
- [x] Format zapisu 25 z migracją i testem starej farmy.

### Weryfikacja 0.16.0

- [x] Testy zasad gry i kompilacja z bibliotekami Unity.
- [x] Symulacja tempa: druga taśma około 45. minuty, trzecia około 78., czwarta około 118., pole 12 po 155 minutach.
- [x] Zakup taśmy, hala i nowe miejsca obejrzane w silniku zastępczym, także po angielsku. Dwanaście minut gry prawdziwym sterowaniem.
- [ ] Płynność w Unity z pięcioma taśmami i dwunastoma polami: hala dodaje około 900 rysowanych części.
- [ ] Chodzenie po sadzie, lesie, pomoście i między taśmami w Unity.

## 0.15.0 • angielski i ustawienia

- [x] Cała gra po polsku i angielsku, razem z tablicami na farmie. Przełącznik w ustawieniach i na ekranie tytułowym, bez ponownego startu.
- [x] Unity Localization 1.5.9: tabela tworzona z jednego pliku tekstowego, a bez biblioteki te same słowa prosto z pliku.
- [x] Ustawienia w trzech zakładkach: Wideo, Audio, Sterowanie. Suwaki i przywracanie domyślnych.
- [x] Zmiana wszystkich klawiszy, bieg na przełączanie, odwrócona mysz. Podpowiedzi pokazują klawisz gracza.
- [x] Karta kierowcy pokazuje prawdziwy następny ładunek, a praca rolnika właściwy numer pola.

### Weryfikacja 0.15.0

- [x] Testy zasad gry, w tym zamiany tekstów i tłumaczenia danych. Kompilacja z bibliotekami Unity.
- [x] Ekrany po angielsku, zmiana klawiszy i kilkanaście minut gry prawdziwym sterowaniem w silniku zastępczym.
- [x] Unity pobiera Unity Localization (konsola Pawła).
- [x] 0.15.1: skrypt tabeli widzi część gry z językiem, a materiał Oak ma nazwę zgodną z plikiem.
- [ ] Utworzenie tabeli tekstów w edytorze.
- [ ] Tryby ekranu, limit klatek, jasność i głośności w Unity.
- [ ] Zbudowana gra na Windows po angielsku.

## 0.14.0 • ekonomia i rozwój

Analiza pokazała, że od 20. minuty hamowała taśma, więc nowe pola nie dawały prawie nic, a cele stawały na zakupie pola.

- [x] Jedno ulepszenie **Linia** zamiast poziomów sześciu silników, Wszystkich silników i Szerszej taśmy.
- [x] Każde pole podnosi ceny o 10%. Pola od siódmego rodzą złote ziemniaki i mają złoty wygląd.
- [x] Pole to osobny, duży cel obok kroku kampanii. Kampania ma 90 kroków.
- [x] Nowe ceny pól, maszyn, ludzi, smaków, odkurzacza i dronów.
- [x] Skrzynia na towary i auto kierowcy rosną szybciej, bo po zmianie Linii to one zatrzymywały farmę.
- [x] Format zapisu 24 z migracją i testem zapisu 0.13.0.

### Weryfikacja 0.14.0

Wykonane poza Unity:

- [x] Testy zasad gry i starych zapisów, kompilacja z bibliotekami Unity.
- [x] Symulacja tempa trzech godzin. Wyniki są w [projekcie gry](GAME_DESIGN.md#tempo).
- [x] Dwanaście minut gry prawdziwym sterowaniem i podgląd obrazów w silniku zastępczym.

Do sprawdzenia w Unity i do poprawy:

- [ ] Między 20. a 40. minutą nowe pole daje tylko 3–7% zarobku.
- [ ] Najdłuższe czekanie na krok kampanii to nadal prawie 16 minut.
- [ ] Czy tempo z symulacji zgadza się z grą człowieka.
- [ ] Wczytanie prawdziwego zapisu z 0.13.0 i liczba klatek przy dwunastu polach.

Dalszy krok, jeszcze niezatwierdzony: linia frytek, własny sklep w miasteczku, finał i bogatszy nowy początek.

## 0.13.0 • wielkie pola: ręce, wiadro, taczka, odkurzacz

Prośba gracza: bez odkurzacza na starcie i bez kopców. Na początku jedno duże pole pełne ziemniaków, które nosi się w rękach, potem w wiadrze, potem na taczce, a na końcu zbiera odkurzaczem. Pola bardzo duże i ma być ich dużo.

- [x] Dwanaście wielkich pól po obu stronach drogi. Kupuje się je w całości i od razu są pełne ziemniaków.
- [x] Pierwsze pole ma na starcie 240 ziemniaków. Krzaki znikają stopniowo w miarę zbierania.
- [x] Nowe modele w dłoniach: złożone rękawice, wiadro, taczka z obracającym się kołem. W każdym widać, ile jest w środku.
- [x] Odkurzacz to piąty poziom noszenia i zbiera całe rzędy.
- [x] Kopce i słoiki dziadka zniknęły.
- [x] Większa mapa, nowe rozmieszczenie taśmy z pola, koszy, szklarni, uli i starego płotu.
- [x] Nowe ceny, 101 kroków kampanii, podpowiedzi, list dziadka i drzewko ulepszeń.
- [x] Bez pieniędzy gracz sadzi za darmo, więc nie może utknąć.
- [x] Olbrzym nie chowa się już w skrzyni na plony.
- [x] Format zapisu 23 z migracją i testem zapisu 0.12.0.

### Weryfikacja 0.13.0

Wykonane poza Unity:

- [x] 508 testów zasad gry i wczytywania starych zapisów.
- [x] Kompilacja całego projektu z bibliotekami Unity.
- [x] Krótka rozgrywka od zera prawdziwym sterowaniem (12 minut gry). Znalazła za wolne odrastanie pola i olbrzyma w skrzyni, oba poprawione.
- [x] Symulacja tempa trzech godzin gry.
- [x] Podgląd obrazów w silniku zastępczym: start, cztery sposoby noszenia, mapa na początku i później, drzewko.

Do sprawdzenia w Unity:

- [ ] Odczucie zbierania i noszenia: ruch rąk, wiadra i taczki przy chodzeniu.
- [ ] Trasy rolników po większej mapie i polecenie **Sprawdź scenę podczas gry**.
- [ ] Liczba klatek przy dwunastu pełnych polach. Mierzone było sześć, bez rysowania na karcie graficznej.
- [ ] Wczytanie prawdziwego zapisu z 0.12.0.
- [ ] Tempo dziesiątego, jedenastego i dwunastego pola. W trzygodzinnej symulacji ostatnie nie zostało kupione.

## 0.12.0 • nowy wygląd i prostsza gra

Prośba gracza: przebudować grę, zrobić ją bardziej graficzną, trochę uprościć i poprawić ręce, bo są dziwne.

Ręce i wygląd:

- [x] Nowe ręce: grube rękawice z palcami. Prawa trzyma odkurzacz za uchwyt, lewa pojawia się tylko przy korbie i przy naciskaniu.
- [x] Nowy odkurzacz z szeroką trąbą i szklanym zbiornikiem, w którym widać zawartość.
- [x] Lewa ręka trzyma uchwyt korby i idzie za nim przez cały obrót.
- [x] Rysunkowy styl całej farmy: światło w dwóch tonach, ciemny obrys, okrągłe kształty, nowe kolory.
- [x] Od nowa zbudowane postacie, grządki i rośliny, kopce, skup, maszyny, auto, garaż, płoty, drzewa i miasteczko w tle.
- [x] Trawa i ścieżki z ostrą krawędzią i cieniem, także tuż pod nogami.
- [x] Tablice z obrazkiem i liczbą zamiast zdań.

Prostsza gra:

- [x] Jeden klawisz **E** zamiast E, F, R, K, J i B. Korbę kręci się, trzymając LPM, bez zielonego pola i rytmu.
- [x] Sklep pod **Q** ma 4 zakładki zamiast 6. Strony Pola i Dzisiaj zniknęły.
- [x] Bez odmian, trybów pola, stonki, mody dnia, wyboru smaku, przełączników urządzeń i oddawania obierek.
- [x] Każdy przepis podnosi ceny wszystkich paczek na stałe, a solniczka używa smaków po kolei. Umowy przyjmują każdy smak.
- [x] Automat z chipsami, Skrobiarnia i Oszczędne maszyny wycofane ze zwrotem pieniędzy.
- [x] Dron strażnik łapie okazje, na które gracz nie zdążył.
- [x] Pierwszy krok prowadzi do najbliższego kopca strzałką, a cel i podpowiedź zawsze mówią to samo.
- [x] Format zapisu 22 z migracją i testem zapisu 0.11.0.

### Weryfikacja 0.12.0

Wykonane poza Unity:

- [x] 506 testów zasad gry i wczytywania starych zapisów. Było ich więcej, zniknęły razem z odmianami, stonką i modą.
- [x] Kompilacja całego projektu z bibliotekami Unity 6000.2.
- [x] Rozgrywka od zera prawdziwym sterowaniem przez 40 minut gry: garaż w czwartej minucie, komplet maszyn w dwunastej, 22 grządki na końcu. Znalazła jeden błąd, już poprawiony: ziemniaka, który wpadł za maszynę, nie dało się wciągnąć.
- [x] Symulacja tempa do 54 grządek: 2 godziny i 52 minuty, tak jak w 0.11.0.
- [x] Losowe klikanie po grze i drzewku, bez wyjątków i z poprawnym stanem po każdej próbie.
- [x] Ekran tytułowy, trzy miejsca zapisu i wczytanie dwugodzinnej farmy gracza zapisanej w poprzedniej wersji.
- [x] Podgląd ponad stu obrazów w silniku zastępczym, z bliska i z daleka, od pierwszej grządki do najwyższych poziomów.
- [x] Koszt klatki przy 54 grządkach i najwyższych poziomach: 1,1–1,4 ms kodu gry, bez rysowania. Na dwugodzinnej farmie gracza jest 2288 obiektów do narysowania, a w 0.11.0 było ich 4125, przy podobnej liczbie trójkątów. Zbudowanie farmy trwa 1,6 s zamiast 2,7 s.

Do sprawdzenia w Unity:

- [ ] Ręce i odkurzacz w ruchu: chwyt, bieg, drżenie przy wciąganiu.
- [ ] Obrys i szkło na prawdziwej karcie graficznej, przy różnych rozdzielczościach i poziomach jakości.
- [ ] Zmieniony `World.shader` i nowy `Glass.shader`: w tej wersji sprawdzone tylko po przekładzie na GLSL i w podglądzie, bez kompilatora Unity.
- [ ] Liczba klatek na dużej farmie. Obrys rysuje każdy model drugi raz.
- [ ] Odczucie korby: czy cztery sekundy do pełnej szybkości to dobry czas.
- [ ] Czytelność tablic bez zdań i rozmiar napisów na ekranie.
- [ ] Wczytanie prawdziwego zapisu z 0.11.0 i zwrot za wycofane ulepszenia.

## 0.11.0 • odkurzacz, okazje i drzewko ulepszeń

Prośba gracza: przebudować grę tak, żeby dawała satysfakcję, cały czas było co robić, a sklep był interaktywny i czytelny.

- [x] Odkurzacz zamiast wiadra. LPM wciąga i wykonuje wszystkie prace na grządce, PPM strzela do skupu, leja, skrzyń, koszy i na farmę. Chwytanie do ręki, odstawianie wiadra i celowanie łopatką zniknęły.
- [x] Kopce z dzikimi ziemniakami, które odrastają, i słoiki dziadka z pieniędzmi.
- [x] Okazje co 35–60 s: złoty uciekinier, olbrzym, kret i gorączka na skupie. Nagrody rosną z zarobkiem farmy.
- [x] Seria: praca gracza podnosi wszystkie ceny, najwyżej o połowę.
- [x] Drzewko ulepszeń pod **Q** zamiast działów i półek sklepu. Kliknięcie kupuje, przytrzymanie kupuje dalej.
- [x] Nowe ceny, bo gracz zarabia sam znacznie więcej.
- [x] Podpowiedź przypomina o skrzyni na towary, gdy kierowca nie nadąża jej opróżniać.

### Weryfikacja 0.11.0

Wykonane poza Unity:

- [x] 513 testów zasad gry i wczytywania starych zapisów, nowe testy w `Tests/VacuumTests.cs`.
- [x] Kompilacja całego projektu z bibliotekami Unity 6000.2.
- [x] Rozgrywka od zera prawdziwym sterowaniem przez 40 minut gry. Znalazła dwa błędy, oba poprawione: garażu nie dało się kupić w drzewku, a podpowiedź pomijała grządki.
- [x] Losowe klikanie po grze i drzewku, bez wyjątków i z poprawnym stanem po każdej próbie.
- [x] Dwugodzinny zapis z 0.10.0 wczytuje się i gra dalej.
- [x] Koszt klatki przy 54 grządkach i najwyższych poziomach: 1,3 ms kodu gry, bez rysowania.

Do sprawdzenia w Unity:

- [ ] Siła i szerokość strumienia, odczucie wciągania i strzelania, czułość celowania.
- [ ] Głośność buczenia odkurzacza i dźwięków zakupów.
- [ ] Wygląd uciekiniera, olbrzyma i kreta w ruchu.
- [ ] Czytelność drzewka przy różnych rozdzielczościach.

## 0.10.0 • większa farma i więcej chipsów

- [x] 54 grządki na osiemnastu polach zamiast 30 na dziesięciu. Trzydziesta pierwsza grządka zdejmuje stary płot. Mapa, ścieżki, taśma z pola, plan pod Tabem i lista zasiewów obejmują nową część.
- [x] Cztery nowe ulepszenia: dzwon na polu, podwójny plon, ule z pszczołami i cieńsze plasterki.
- [x] Silniki mają 24 poziomy, wszystkie silniki 30, żyzna gleba 10, taśma z pola 16, a podajnik do leja 14.
- [x] Jeden przycisk **Wszędzie** ustawia tę samą odmianę na wszystkich polach.
- [x] Nowy rozdział kampanii **Za starym płotem**. Kampania ma 99 kroków.
- [x] Naprawiony błąd z 0.9.0: przy dziesiątym poziomie dronów zbieraczy gra zgłaszała błąd w każdej klatce.
- [x] Format zapisu 21 z testem farmy z 0.9.1.

### Weryfikacja 0.10.0

- [x] 489 testów logiki .NET, kompilacja gry i edytora z bibliotekami Unity.
- [x] Silnik zastępczy: pełna farma, dzwon klawiszem B i E, lot pszczół, sklep, zapis i losowe klikanie bez błędów. Kosze przy polach nie stoją pełne, a każdą pamiątkę da się podnieść.
- [x] Symulacja tempa: 30 grządek po około 1 h 39 min, wszystkie 54 po około 3 h 13 min, najdłuższa przerwa 5,4 min.
- [ ] W Unity 6000.2.5f1 zmierzyć płynność przy 54 grządkach i sprawdzić drogę rolników na najdalsze pola.
- [ ] W Unity sprawdzić dźwięk dzwonu, złote ramy, pszczoły i granicę mapy na południu.

## 0.9.1 • kosze się nie zapychają

- [x] Porcje z dalekich pól zajmowały całą taśmę, więc bliższe kosze stały pełne. Teraz kosz dosypuje do mijającej porcji. W symulacji pełnej farmy kosze były pełne przez 41–100% czasu, a teraz wcale.
- [x] Pełna skrzynia na plony nie zatrzymuje taśmy. Nadmiar idzie do skupu, tak jak u rolników i dronów.
- [ ] W Unity sprawdzić kosze na farmie z dziesięcioma polami.

## 0.9.0 • prostsze systemy i sklep

- [x] Jedna skrzynia na plony zamiast dwóch komór i jedna skrzynia na towary zamiast stojaka i regału S1–S3. Lista towarów z wyborem, co zabrać. Skrzynia rośnie z poziomem, od 250 do 3250 sztuk.
- [x] Na grządkach pracują tylko ludzie. Sadzarka, dozownik i kopaczka to narzędzia rolników: szybciej, potem cała grządka i całe pole za jednym podejściem.
- [x] Drony tylko zbierają, pilnują i dostarczają. Dron deszczowy i stacja usunięte, kolejne zbieracze przychodzą z poziomami.
- [x] Siedem par podobnych ulepszeń połączonych w jedno. W sklepie zostało 40 zakupów.
- [x] Nowy sklep: kolorowe zakładki na górze, półki z obrazkami, jeden panel szczegółów i strona Polecane z jednym dużym zakupem.
- [x] Format zapisu 20 z testem starszych zapisów: towar i poziomy nie przepadają.
- [x] Symulacja tempa: wszystkie grządki po około 2 h 6 min.

## Weryfikacja 0.9.0

- [x] 467 testów logiki .NET, kompilacja gry i edytora z bibliotekami Unity.
- [x] Silnik zastępczy: przejście kampanii, zapis, ekran tytułowy, rolnicy bez NavMesh, 3 minuty pracy dronów, osiem przebiegów losowego klikania, w tym w oknie skrzyni.
- [x] Podgląd dziewięciu działów sklepu na początku, w środku i na końcu gry oraz obu skrzyń.
- [ ] W Unity 6000.2.5f1 sprawdzić w Play listę towarów, rzuty do obu skrzyń i czytelność sklepu przy 16:9 i 16:10.
- [ ] Wczytać zapis z 0.8.1 z pełnym regałem i sprawdzić, czy towar jest w skrzyni.
- [ ] Sprawdzić narzędzia rolników na poziomach 1, 3 i 6.
- [ ] Muzyka w tle z osobną głośnością i wersja angielska.

## 0.8.1 • plon dojeżdża do magazynu

- [x] Rolnik po zbiorze od razu sieje na tej samej grządce i zbiera dalej. Do magazynu jedzie dopiero z pełną taczką. Każdy rolnik ma własną taczkę z widocznym ładunkiem.
- [x] Drony zbieracze naprawdę latają: dolatują, zabierają cały plon i lecą z nim do kosza albo magazynu. Wcześniej o zbiorze decydował zegar, więc ziemniaki leciały bez drona.
- [x] Drony i rolnicy zabierają ziemniaki leżące na innych ziemniakach. Wcześniej takie sztuki zostawały na zawsze i zatrzymywały kopaczkę.
- [x] Przy pełnym magazynie dron sprzedaje ładunek w skupie, tak jak rolnicy. Bez drona rozsypane ziemniaki zbierają rolnicy.
- [x] Taśma z pola: łączniki koszy wisiały w powietrzu za płotem. Są na miejscu, koniec taśmy sięga skrzyni magazynu i ma podporę.
- [x] Format zapisu 19 z migracją i testem zapisu 0.8.0.

### Weryfikacja 0.8.1

- [x] Testy logiki .NET, w tym dziesięć minut bez gracza w pięciu zestawach pomocników, także gdy rolnicy, sadzarka, dozownik, kopaczka, dron, taśma i zraszacze działają jednocześnie. Najdłużej ziemniak leżał na ziemi 11 sekund.
- [x] Silnik zastępczy: trzy minuty z rolnikami i eskadrą, losowe klikanie, obejrzana taśma z pola na pięciu poziomach i linia w garażu z każdą liczbą maszyn.
- [ ] W Unity sprawdzić taczki przy słupach taśmy i loty dronów przy 30 grządkach.

## 0.8.0 • załoga na polu

- [x] Maja dba o grządki od kopania do zbioru: sadzi, podlewa, nawozi, strząsa stonkę i zbiera. Kończy zaczętą grządkę i nie zawraca.
- [x] Koniec postojów: bez przerw po dostawach, przy pełnym magazynie plon idzie do skupu, przy pustej kasie zbiór trwa dalej, a po zgubieniu drogi postać idzie prosto do celu.
- [x] Maja od drugiego rozdziału za 60 zł, Olek od trzeciego za 150 zł. Nowi rolnicy: Franek, Zosia i Staszek.
- [x] Bartek ma pracę także po zakupie podajnika do leja: obierki, nadwyżka ziemniaków, rozsypane sztuki. Kto nie ma nic do roboty, pomaga na polu.
- [x] Okno pracowników na dziewięć osób, z bieżącą czynnością każdej z nich. Kampania ma 88 kroków.
- [x] Format zapisu 18 z migracją i testem zapisu 0.7.2.

### Weryfikacja 0.8.0

- [x] Testy logiki .NET: kolejność prac Mai, pół godziny z pełnym magazynem i pustą kasą bez postoju, praca Bartka z podajnikiem i pakowarką, pomoc na polu, migracja.
- [x] Kompilacja skryptów gry poza Unity. W silniku zastępczym: cztery minuty pracy Mai ze sprawną i z niedziałającą nawigacją (najdłuższy postój 2,5 s), zapisy, ekran tytułowy, losowe klikanie.
- [x] Symulacja tempa: sześć silników po 37 minutach, wszystkie grządki po 2 godzinach i 28 minutach, najdłuższa przerwa między zakupami 3 minuty.
- [ ] W Unity sprawdzić chodzenie całej załogi między grządkami i przy słupach taśmy z pola.

## 0.7.2 • duży magazyn towarów

- [x] Stojak **TOWARY** na końcu taśmy zamiast małej skrzyni: 100 miejsc zamiast 20, winda, skośne półki, szyld z zapasem i lampka.
- [x] Ulepszenie Magazyn towarów, 9 poziomów po 100 miejsc, także klawiszem F przy stojaku. Z poziomem przybywa skrzynek.
- [x] Różne towary i smaki leżą obok siebie i nie zatrzymują taśmy.
- [x] Zadanie ze stonką usunięte z kampanii i z podpowiedzi. Zamiast niego krok z magazynem towarów, razem dalej 85.
- [x] Format zapisu 17 z migracją. Towar ze starej skrzyni zostaje.

### Weryfikacja 0.7.2

- [x] Testy logiki .NET: wiele rodzajów towaru, kolejność wydawania, dobieranie do wiadra, pełny magazyn, regał z innym smakiem, poziomy, uszkodzone zapisy, migracja z formatów 15 i 16.
- [x] Kompilacja skryptów gry poza Unity. W silniku zastępczym: przejście gry, ekran tytułowy, zapisy, trzy serie losowego klikania, podgląd pustego i pełnego stojaka.
- [x] Symulacja tempa: sześć silników po 40 minutach, wszystkie grządki po 2 godzinach i 56 minutach, najdłuższa przerwa między zakupami 6,6 minuty.
- [ ] W Unity sprawdzić dojście do stojaka, celowanie obok skrzyni S1 i oświetlenie półek.

## 0.7.1 • tanie silniki i miejsce na taśmie

- [x] Przed maszyną z korbą mieści się 20 rzędów zamiast pięciu lub sześciu. Rzędy układają się w stos.
- [x] Podpowiedź przy pełnym miejscu nazywa maszynę, którą trzeba zakręcić.
- [x] Silniki od 30 zł, na początku wolne (40% szybkości), 18 poziomów.
- [x] Zakup silnika i jego poziomów klawiszem F przy maszynie.
- [x] Korba pomaga także maszynie z silnikiem.
- [x] Kampania proponuje silnik od razu po każdej maszynie. Razem 85 kroków.
- [x] Format zapisu 16 z migracją. Silniki ze starszych zapisów zachowują szybkość.

### Weryfikacja 0.7.1

- [x] Testy logiki .NET: cały lej umyty bez ruszania obieraczki, zgłaszanie pełnego miejsca, cena i szybkość silnika, pomoc korbą, migracja z formatu 15.
- [x] Kompilacja skryptów gry poza Unity. W silniku zastępczym: przejście gry, trzy serie losowego klikania, zapisy, zakup klawiszem F i podgląd stosu.
- [x] Symulacja tempa: pierwszy silnik po 19 minutach, sześć silników po 39, wszystkie grządki po 2 godzinach i 53 minutach, najdłuższa przerwa między zakupami 5,2 minuty.
- [ ] W Unity sprawdzić wygląd stosu na taśmie i czytelność karty maszyny.

## 0.7.0 • tajemnica dziadka

- [x] Taśma z pola: kosz i podnośnik przy każdym polu, taśma nad drogą, przejazd prosto do magazynu. Osiem poziomów na dziesięć pól.
- [x] Z koszy korzystają gracz, Maja, Olek i drony. Pełny magazyn zatrzymuje taśmę bez strat.
- [x] Dwanaście pamiątek dziadka: osiem ukrytych na farmie i cztery za wyzwania, każda z wpisem i premią 2% do cen.
- [x] Piwnica dziadka z półkami na pamiątki. Komplet otwiera ją, pokazuje drugi list i podsumowanie gry, a farma działa dalej.
- [x] Kronika pod klawiszem J: pamiątki z zagadkami, 24 osiągnięcia i statystyki wszystkich farm z zapisu.
- [x] Plan pod Tabem pokazuje taśmę z pola. Trzy nowe kroki kampanii, razem 83.
- [x] Nowe ujęcie na ekranie tytułowym, wzdłuż taśmy z ziemniakami.
- [x] Format zapisu 15 z migracją i testem zapisu 0.6.0.

### Weryfikacja 0.7.0

- [x] Testy logiki .NET: bilans i jakość na taśmie, odstępy porcji z dziesięciu pól, postój przy pełnym magazynie, trafienie do kosza, pamiątki, piwnica, osiągnięcia, sumy statystyk po nowej farmie, migracja i odrzucanie uszkodzonych zapisów.
- [x] Kompilacja skryptów gry poza Unity. Przejście gry w silniku zastępczym, dziewięć serii losowego klikania i test zapisów bez błędów.
- [x] W silniku zastępczym: do każdej z ośmiu ukrytych pamiątek da się dojść i wycelować, na początku gry i na pełnej farmie.
- [x] Symulacja tempa: taśma z pola po 50 minutach, wszystkie grządki po 2 godzinach i 53 minutach, najdłuższa przerwa między zakupami 4,8 minuty.
- [ ] W Unity sprawdzić rzuty do kosza, ruch taśmy i podnośników, przejście pod taśmą oraz drogę Mai do koszy.
- [ ] W Unity zmierzyć płynność z dziesięcioma podłączonymi polami i 30 grządkami.
- [ ] W Unity odszukać pamiątki bez podpowiedzi i ocenić, czy zagadki wystarczają.
- [ ] Podpiąć osiągnięcia i zapis w chmurze pod Steamworks, gdy będzie numer aplikacji.
- [ ] Muzyka w tle z osobną głośnością i wersja angielska.

## 0.4.1 • płynna gra

- [x] Odbiór paczek przez kuriera i wysyłka klawiszem F pokazują najwyżej 20 paczek z każdej skrzyni. Od 0.4.0 gra tworzyła naraz model każdej paczki z regału, razem ponad 1000 obiektów, i stawała co kilkadziesiąt sekund.
- [x] Modele paczek i rzędów na taśmie powstają przy wczytaniu farmy, nie w trakcie gry.
- [x] Pliki zapisu powstają w tle. F5, nowa gra i wyjście czekają na zakończenie zapisu.
- [x] Po długiej klatce gra nadrabia najwyżej 0,1 s fizyki.
- [ ] W Unity 6000.2.5f1 sprawdzić w Play odbiór kuriera przy pełnym regale oraz F5, F9 i ponowne uruchomienie.

## 0.4.0 • własny kierowca

- [x] Farma pracuje przy otwartym sklepie i menu. Pauza pod klawiszem P oraz przyciski w sklepie i w menu.
- [x] Kierowca z autem: sam ładuje paczki i ziemniaki, jedzie do miasta przez wschodnią bramę i wraca z pieniędzmi. Ceny o 20% wyższe, wybór towaru, wysłanie auta ręcznie.
- [x] Dwa ulepszenia po 10 poziomów: Kierowca (ładowność) i Szybsze auto (czas kursu).
- [x] Zakładka Sprzedaż z listą wszystkich sprzedawców i włącznikami. Osobna zakładka Ceny.
- [x] Magazyn na chipsy na 150 paczek zamiast 60 i ulepszenie Większy regał, 12 poziomów po 150 miejsc. Kartony na regale rosną z poziomem.
- [x] Trzy nowe kroki kampanii, razem 69. Format zapisu 12 z migracją z formatu 11.

### Weryfikacja 0.4.0

- [x] 367 testów logiki .NET, w tym załadunek i kursy, rezerwa dla taśmy, bilans towaru przy pięciu sprzedawcach, limity skrzyń i odczyt zapisu 0.3.0.
- [x] Kompilacja z bibliotekami Unity z NuGet, przejście gry i losowe klikanie na zastępczym silniku z otwartym sklepem i pauzą, bez błędów stanu.
- [x] Obrazy podglądowe auta, bramy, regału, sklepu i pauzy z kodu gry, poza Unity.
- [x] Symulacja tempa: kierowca po około 40 minutach, najdłuższa przerwa między zakupami 5 minut, wszystkie grządki po 2 godzinach i 45 minutach. Końcówka jest szybsza niż w 0.3.0.
- [ ] W Unity 6000.2.5f1 uruchomić Play i **Potato Empire → Sprawdź scenę podczas gry**.
- [ ] W Play sprawdzić jazdę auta przez bramę, kolizję z graczem, działanie P w sklepie i w menu oraz dźwięk po wznowieniu.
- [ ] W Play wczytać zapis z 0.3.0 i sprawdzić, czy końcówka gry nie jest za szybka.

## 0.2 • mały biznes

- [ ] Wymienne narzędzia, taczka prowadzona przez gracza i ręczne przesypywanie zawartości między pojemnikami.
- [ ] Nalewanie oleju, temperatura, świeżość, regulacja grubości plastrów i dozowanie przypraw.
- [x] Pierwsze cztery płatne smaki i codzienna moda (0.1.6).
- [ ] Wasabi, własne mieszanki oraz receptury.
- [ ] Nazwa, logo, gramatura, projekt paczki, własne ceny, opinie i marketing.
- [ ] Zmienny popyt i podaż, koszty jednostkowe, marże, podatki i rachunki.
- [x] Stonka (0.2.0).
- [ ] Pogoda, susza, awarie i inne wydarzenia losowe.
- [ ] Miasteczko, mieszkańcy, bank, sklepy, hurtownia, salon pojazdów.
- [x] Umowy na dostawy do miasta (0.2.0).

## 0.3 • manufaktura

- [ ] Traktor, kombajn, dostawczak i wózek widłowy z możliwością prowadzenia.
- [ ] Hala, obracanie i przenoszenie maszyn, budowanie własnych połączeń.
- [ ] Indywidualne prędkości taśm, rozdzielacze, łączniki, sortowniki, magazyny, programowalne czujniki, energia i naprawy.
- [ ] Fizyczne układanie kartonów na paletach, kontrola jakości i załadunek ciężarówek.
- [ ] Role operatora, pakowacza, zbieracza, magazyniera, mechanika i kierowcy.
- [ ] Cechy postaci, harmonogramy, podwyżki i odejścia.

## 0.4 • fabryka

- [ ] Kierownicy zmian i technolodzy, laboratorium smaków i pełne delegowanie sprzedaży.
- [ ] Flota, supermarkety, kontrola sanitarna, konkurenci i regionalne rynki.

## 1.0 • imperium

- [ ] Wiele gospodarstw i zakładów, sieć dystrybucji i eksport.
- [ ] Wykup konkurencji, autonomiczne maszyny i własne odmiany ziemniaków.
