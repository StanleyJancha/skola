# Domino Tiling

Program pro výpočet počtu způsobů, jak lze pokrýt obdélníkovou plochu o rozměrech `A x B` pomocí parket (domin) velikosti `1 x 2` a `2 x 1`.

## Algoritmus

Řešení využívá dynamické programování s bitovou maskou (Bitmask DP) po jednotlivých sloupcích zleva doprava:

1. Plocha se otočí tak, aby menší rozměr `R = min(A, B)` tvořil výšku sloupce a větší rozměr `C = max(A, B)` jeho šířku.
2. Stav `Dp[CurrentMask]` udává počet způsobů, jak pokrýt předchozí sloupce tak, aby do aktuálního sloupce přesahovaly vodorovné parkety přesně na pozicích určených bity v `CurrentMask`.
3. Rekurzivní funkce `FillColumn` doplňuje prázdná pole aktuálního sloupce (vodorovně i svisle) a přičítá počty do `NextDp[NextMask]` pro následující sloupec.
4. Výsledkem je hodnota `Dp[0]` po zpracování posledního sloupce (žádná parketa nepřesahuje ven z místnosti).

## Složitost

* **Časová složitost:** `O(C * 3^R)` v nejhorším případě
* **Paměťová složitost:** `O(2^R)`

## Sestavení

Projekt používá build systém CMake:

```bash
cmake -S . -B build
cmake --build build

```

## Zdroje / Inspirace
https://usaco.guide/adv/dp-broken-profile?lang=cpp
https://www.youtube.com/watch?v=byM079e5gmU
https://www.youtube.com/watch?v=LBUqShcWujk
+ AI Gemini diskuze o problematice