/**
 * @file DominoTiling.h
 * @brief Deklarace promennych a funkci pro pocitani pocet rozlozeni parket 1x2 a 2x1 na plose AxB
 */

#ifndef PARKETY_PROJEKT_DOMINOTILLING_H
#define PARKETY_PROJEKT_DOMINOTILLING_H

#include <vector>

using std::vector;
using std::min;
using std::max;

/** @brief modulo pouzivame pri pocitani poctu zpusobu, aby jsme zabranili interger overflow */
constexpr long long Mod = 1'000'000'007;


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
void FillColumn(int Row, int CurrentMask, int NextMask, long long Ways, int R, vector<long long>& NextDp);
/**
 * @brief Pocita pocet moznych zpusobu, jak poskladat 1x2 a 2x1 prarkety na plochu AxB.
 *
 * @param A Prvni delka.
 * @param B Druha delka.
 * @return Total number of valid tilings modulo Mod (0 if A * B is odd).
 */
long long CountDominoTilings(int A, int B);

#endif //PARKETY_PROJEKT_DOMINOTILLING_H