//
// Created by ovast on 4/21/2026.
//

#include "Kamion.h"

bool Kamion::pripojitNaves() {
    if (pocetNavesu >= 2) {
        return false;
    }
    pocetNavesu++;
    this->celkova_kapacita += kapacita_navesu;
    return true;
}
