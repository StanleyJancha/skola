# Domino Tilings

Program pro výpočet počtu způsobů, jak jde pokrýt obdélníkovou mřížku o rozměrech $A \times B$ pomocí dlaždic velikosti $1 \times 2$ a $2 \times 1$.

## Algoritmus

Řešení využívá dynamické programování s bitovou maskou (Bitmask DP) po jednotlivých sloupcích:

1. Mřížka se otočí tak, aby menší rozměr $R = \min(A, B)$ tvořil výšku sloupce a $C = \max(A, B)$ šířku.
2. Stav `Dp[CurrentMask]` udává počet způsobů, jak pokrýt předchozí sloupce tak, aby do aktuálního sloupce přesahovaly vodorovné dlaždice přesně na pozicích určených bity v `CurrentMask`.
3. Funkce `FillColumn` rekurzivně doplňuje prázdná pole aktuálního sloupce (vodorovně nebo svisle) a přičítá počty do `NextDp[NextMask]` pro následující sloupec.
4. Výsledkem je hodnota `Dp[0]` po zpracování posledního sloupce (žádná dlaždice nepřesahuje ven z mřížky), počítaná modulo $10^9 + 7$.

## Složitost

* **Časová složitost:** $O(C \cdot 3^R)$ v nejhorším případě
* **Paměťová složitost:** $O(2^R)$

## Sestavení a spuštění

```bash
make
echo "3 4" | ./domino_tilings