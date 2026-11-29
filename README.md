# SK nexilis — Awizacje i Ochrona

Dwa programy Windows (C# / .NET 8 / WinForms), budowane jako aplikacje **32-bitowe x86**.

## Awizacje

- Awizacja pojazdu, jednej osoby lub grupowa (kierowca + dodatkowe osoby).
- Numer przepustki kierowcy i osobny numer przepustki dla każdej osoby dodatkowej.
- Uwagi i adnotacja przekazywane ochronie.
- Zapamiętywanie adresów e-mail; wielu odbiorców można podać po średniku lub przecinku.
- Historia wysłanych awizacji, podpowiedzi danych i drukowanie.
- Zapis pojedynczej awizacji do PDF przez drukarkę systemową Microsoft Print to PDF.

## Ochrona

- Zakładki awizacji dziennych, tygodniowych i długoterminowych.
- Wpuszczanie i wypuszczanie, liczniki aut oraz osób (również osób z awizacji grupowej).
- Szczegóły awizacji z listą osób, przepustkami, uwagami, adnotacją i godzinami wjazdu/wyjazdu.
- Sortowanie według statusu, daty utworzenia, daty awizacji lub nazwiska.
- Archiwum zakończonych awizacji oraz usuwanie wpisów.
- Raport dzienny do pliku TXT i wysyłka raportu e-mailem.

## Wspólna skrzynka na kilku komputerach

Wszystkie stanowiska mogą pobierać te same awizacje ze wspólnej skrzynki Gmail. Odbieranie nie oznacza wiadomości jako przeczytanych, więc jeden komputer nie blokuje pobrania awizacji na pozostałych. Na każdym stanowisku trzeba skonfigurować dostęp do tej samej skrzynki.

**Ważne ograniczenie tej wersji:** dane lokalne (np. status „wpuszczono/wypuszczono”, archiwum i historia) są zapisywane na danym komputerze. Wspólna skrzynka rozsyła treść awizacji, ale nie jest centralną bazą statusów. Aby wszystkie trzy komputery widziały natychmiast te same zmiany statusu i archiwum, potrzebna jest wspólna baza danych/usługa serwerowa lub synchronizacja zdarzeń — tego nie należy utożsamiać z samym odbiorem e-maili.

## Instalatory x86

Instalatory Windows są budowane przez GitHub Actions:

1. Wgraj repozytorium na GitHub (gałąź `main`).
2. Otwórz zakładkę **Actions** i pobierz artefakt **instalatory**.
3. Dostępne pliki: `Awizacje-Setup-*-x86.exe` oraz `Ochrona-Setup-*-x86.exe`.
4. Tag `v1.0.0` tworzy również GitHub Release.

Publikacja używa `win-x86` oraz `--self-contained true`, więc aplikacja zawiera środowisko .NET i nie wymaga osobnej instalacji .NET. Aplikacje 32-bitowe działają na Windows 32- i 64-bitowym. Wymagany jest Windows 10 lub nowszy.

## Gmail

Programy korzystają z Gmail IMAP/SMTP i hasła aplikacji Google (nie zwykłego hasła). Włącz weryfikację dwuetapową i utwórz hasło aplikacji w ustawieniach konta Google. Hasła są szyfrowane Windows DPAPI — należy skonfigurować je osobno na każdym koncie Windows.

## Budowanie lokalnie

Otwórz `SK-Awizacje.sln` w Visual Studio 2022 z obsługą .NET 8 Windows Desktop. Ustaw jako projekt startowy `Awizacje` lub `Ochrona`.

Dane są przechowywane w `%AppData%\SKnexilis\Awizacje` i `%AppData%\SKnexilis\Ochrona`.
