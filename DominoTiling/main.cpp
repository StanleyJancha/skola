/**
 * @file main.cpp
 * @brief Vstupní bod programu pro výpočet počtu pokrytí plochy A x B parketami 1 x 2.
 *
 * Načítá rozměry pokojů a očekávané počty pokrytí ze zadaného textového souboru
 * a ověřuje je pomocí algoritmu dynamického programování s bitovou maskou
 * (průchod zleva doprava po jednotlivých sloupcích).
 */

#include <fstream>
#include <iostream>
#include <string>
#include <vector>

#include "DominoTiling.h"
#include "Helper.h"

/**
 * @brief Načte cestu k textovému souboru z argumentu programu a ověří jednotlivé pokoje.
 *
 * Každý neprázdný řádek souboru musí obsahovat tři celá čísla oddělená mezerou:
 * rozměry A, B a očekávaný počet způsobů pokrytí.
 *
 * @param argc Počet argumentů příkazové řádky.
 * @param argv Pole argumentů příkazové řádky (argv[1] je cesta ke vstupnímu souboru).
 * @return 0 při úspěšném zpracování, -1 při chybě souboru nebo formátu řádku, -2 při chybějícím argumentu.
 */
int main(int argc, char* argv[]) {
    if (argc < 2) {
        std::cerr << "ERROR: Missing input file path argument.\n";
        return -2;
    }

    std::ifstream File(argv[1]);
    if (!File.is_open()) {
        std::cerr << "ERROR: Failed to open file: " << argv[1] << '\n';
        return -1;
    }

    std::string FileLine;
    while (std::getline(File, FileLine)) {
        if (!FileLine.empty() && FileLine.back() == '\r') {
            FileLine.pop_back();
        }
        if (FileLine.empty()) {
            continue;
        }

        try {
            std::vector<std::string> LineNumbers = Helper::split(FileLine, ' ');
            if (LineNumbers.size() < 3) {
                std::cerr << "ERROR: File line does not contain 3 numbers.\n";
                return -1;
            }

            int A = std::stoi(LineNumbers.at(0));
            int B = std::stoi(LineNumbers.at(1));
            long long CorrectCount = std::stoll(LineNumbers.at(2));

            std::cout << A << ' ' << B << ' ' << CorrectCount << '\n';

            long long NumberOfWays = CountDominoTilings(A, B);
            if (NumberOfWays == CorrectCount) {
                std::cout << "Correct\n";
            } else {
                std::cout << "Incorrect (computed " << NumberOfWays << ")\n";
            }
        } catch (...) {
            std::cerr << "ERROR: File line not loaded correctly.\n";
            return -1;
        }
    }

    return 0;
}