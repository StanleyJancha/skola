//
// Created by ovast on 5/18/2026.
//

#ifndef OOP_PROJEKT_LOGISTICKAKALKULACKA_H
#define OOP_PROJEKT_LOGISTICKAKALKULACKA_H
#include <cstdint>


class Zasilka;

class LogistickaKalkulacka {
private:
    LogistickaKalkulacka() = delete;

    static double cena_za_kg;

public:
    static double spocitejCenuZasilky(Zasilka* zasilka);

    static void nastavCenuZaKg(double nova_cena);
    static double getCenaZaKg();
};


#endif //OOP_PROJEKT_LOGISTICKAKALKULACKA_H