#include "DominoTiling.h"

#include <vector>

/**
 * @file DominoTiling.cpp
 * @brief Definice funkci pro pocitani pocet rozlozeni parket 1x2 a 2x1 na plose AxB
 */

using std::vector;
using std::min;
using std::max;

/**
 * @brief Recursively fills empty cells in a single column and accumulates valid transitions into NextDp.
 * @brief Rekuznivne naplnujeme prazdne policka v jednom sloupecku. Validni moznosti, ktere presahuji do dalsiho sloupce si ukladame do NextDp
 *
 * @param Row         Index radku, se kterym prave pracujeme (0 to R).
 * @param CurrentMask Bitmask pro sloupec, kam si ukladame jake policka jsou uz zaplnene.
 * @param NextMask    Bitmask pro sloupec, kam si ukladame policka, ktere byly zaplneny uz v predchozim sloupecku.
 * @param Ways        Pocet zpusoby, ktere jsou validni az do CurrentMask.
 * @param R           Pocet radku v originalnim gridu.
 * @param NextDp      DP tabulka, kam si ukladame pocet zpusobu pro dalsi radek.
 */
void FillColumn(int Row, int CurrentMask, int NextMask, long long Ways,
                int R, vector<long long>& NextDp) {
    if (Row == R) {
        NextDp[NextMask] = (NextDp[NextMask] + Ways) % Mod;
        return;
    }

    bool IsBlocked = (CurrentMask & (1 << Row)) != 0;
    if (IsBlocked) {
        FillColumn(Row + 1, CurrentMask, NextMask, Ways, R, NextDp);
        return;
    }

    int UpdatedNextMask = NextMask | (1 << Row);
    FillColumn(Row + 1, CurrentMask, UpdatedNextMask, Ways, R, NextDp);

    bool NextRowExists = (Row + 1 < R);
    bool NextRowEmpty = NextRowExists && ((CurrentMask & (1 << (Row + 1))) == 0);

    if (NextRowEmpty) {
        FillColumn(Row + 2, CurrentMask, NextMask, Ways, R, NextDp);
    }
}
/**
 * @brief Pocita pocet moznych zpusobu, jak poskladat 1x2 a 2x1 prarkety na plochu AxB.
 *
 * @param A Prvni delka.
 * @param B Druha delka.
 * @return Total number of valid tilings modulo Mod (0 if A * B is odd).
 */
long long CountDominoTilings(int A, int B) {
    if ((1LL * A * B) % 2 == 1) return 0;

    int R = min(A, B);
    int C = max(A, B);
    int NumMasks = 1 << R;

    vector<long long> Dp(NumMasks, 0);
    Dp[0] = 1;

    for (int Col = 0; Col < C; ++Col) {
        vector<long long> NextDp(NumMasks, 0);

        for (int CurrentMask = 0; CurrentMask < NumMasks; ++CurrentMask) {
            if (Dp[CurrentMask] == 0) continue;

            FillColumn(0, CurrentMask, 0, Dp[CurrentMask], R, NextDp);
        }

        Dp = NextDp;
    }

    return Dp[0];
}