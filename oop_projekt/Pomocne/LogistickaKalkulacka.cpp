//
// Created by ovast on 5/18/2026.
//

#include "LogistickaKalkulacka.h"

#include "../Zasilky/Zasilka.h"

double LogistickaKalkulacka::cena_za_kg = 15.5;

double LogistickaKalkulacka::spocitejCenuZasilky(Zasilka* zasilka) {
    if (!zasilka) return 0.0;
    return (zasilka->get_vaha() * cena_za_kg);
}

void LogistickaKalkulacka::nastavCenuZaKg(double nova_cena) {
    cena_za_kg = nova_cena;
}

double LogistickaKalkulacka::getCenaZaKg() {
    return cena_za_kg;
}