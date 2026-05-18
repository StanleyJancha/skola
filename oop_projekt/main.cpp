#include <cstdio>
#include <vector>
#include <string>

#include "./Zasilky/Skladiste.h"
#include "./Zasilky/Zasilka.h"
#include "./Prostredek/Kamion.h"
#include "./Prostredek/Lod.h"
#include "./Prostredek/NakladniAuto.h"
#include "./Prostredek/Vlak.h"
#include "Pomocne/LogistickaKalkulacka.h"

using namespace std;

int main() {
    // INICIALIZACE SKLADU
    Skladiste skladPraha(200);
    Skladiste skladBrno(100);
    Skladiste skladOstrava(100);

    // Generovani zasilek v Praze s cilovou destinaci v nazvu
    printf("--- Naplneni skladu v Praze ---\n");
    for (int i = 0; i < 189; ++i) {
        uint8_t vaha = (i % 15) + 1;
        uint8_t objem = (i % 5) + 1;

        // Polovina zasilek jede do Brna a pulka do Ostravy
        if (i % 2 == 0) {
            Zasilka *z1 = new Zasilka("Zasilka_Brno_" + to_string(i), vaha, objem);
            printf("Cena za zasilku o hmotnosti %d je %fczk\n",z1->get_vaha(),LogistickaKalkulacka::spocitejCenuZasilky(z1));
            skladPraha.prijmoutZasilku(z1);
        } else {
            Zasilka *z2 = new Zasilka("Zasilka_Ostrava_" + to_string(i), vaha, objem);
            printf("Cena za zasilku o hmotnosti %d je %fczk\n",z2->get_vaha(),LogistickaKalkulacka::spocitejCenuZasilky(z2));
            skladPraha.prijmoutZasilku(z2);
        }
    }
    printf("%s\n", skladPraha.vypis(true).c_str());

    // Vytvoreni voziel ve flotilach pro cilove destinace
    vector<Prostredek*> flotilaBrno;
    auto *kamion1 = new Kamion(90, 60, 1, 15);
    kamion1->pripojitNaves();
    flotilaBrno.push_back(kamion1);
    kamion1 = nullptr;
    flotilaBrno.push_back(new NakladniAuto(70, 20, 30));

    vector<Prostredek*> flotilaOstrava;
    flotilaOstrava.push_back(new Vlak(120, 5, 10));
    flotilaOstrava.push_back(new Lod(40, 50, 200));

    // NAKLADANI FLOTIL V PRAZE (trideni podle cile)
    printf("\n--- Nakladani do vozidel v Praze ---\n");

    for (int i = skladPraha.get_kapacita()-1; i >= 0; i--) {
        Zasilka* z = skladPraha.get_zasilka(i);
        if (z != nullptr) {
            string nazev = z->get_nazev();

            // Pokud patri do Brna
            if (nazev.find("Brno") != string::npos) {
                for (Prostredek* p : flotilaBrno) {
                    if (p->muzeNabratZasilku(z)) {
                        skladPraha.vybratZasilku(z);
                        p->nabratZasilku(z);
                        break;
                    }
                }
            }
            // Pokud patri do Ostravy
            else if (nazev.find("Ostrava") != string::npos) {
                for (Prostredek* p : flotilaOstrava) {
                    if (p->muzeNabratZasilku(z)) {
                        skladPraha.vybratZasilku(z);
                        p->nabratZasilku(z);
                        break;
                    }
                }
            }
        }
    }


    printf("Po nalozeni do flotil zbyva v Praze: \n%s\n", skladPraha.vypis(true).c_str());

    // Spojeni prostredku s vybranym cilovym skladem kvuli serazeni podle rcyhlosit
    printf("\n--- Cesta a nakladani vozidel do skladu ---\n");
    vector<pair<Prostredek*, Skladiste*>> vsechnaVozidla;
    for (Prostredek* p : flotilaBrno) vsechnaVozidla.emplace_back(p, &skladBrno);
    for (Prostredek* p : flotilaOstrava) vsechnaVozidla.emplace_back(p, &skladOstrava);

    // Lambda funkce pro sestupne razeni podle rychlosti
    sort(
        vsechnaVozidla.begin(), vsechnaVozidla.end(),
        [](const pair<Prostredek*, Skladiste*>& a, const pair<Prostredek*, Skladiste*>& b) {
        return a.first->get_rychlost() > b.first->get_rychlost();
    });

    // Vylozeni v cilovych skladech
    for (auto& par : vsechnaVozidla) {
        Prostredek* p = par.first;
        Skladiste* cilovySklad = par.second;
        string nazevCile = (cilovySklad == &skladBrno) ? "Brno" : "Ostrava";

        printf("Prijizdi Prostredek ID:%d (Rychlost: %d) do skladu %s. Vykladam %d zasilek.\n",
               p->get_id(), p->get_rychlost(), nazevCile.c_str(), p->get_naklad_pocet());

        // Vybirani vsech zasilek z vozidla
        while (p->get_naklad_pocet() > 0) {
            Zasilka* z = p->vyndatZasilku((uint8_t)0);
            if (z != nullptr) {
                cilovySklad->prijmoutZasilku(z);
            }
        }
    }

    // Vypis vsech skladu po vylozeni zasilek z flotil
    printf("\n--- Stav skladu po vylozeni vsech flotil ---\n");
    printf("%s\n", skladBrno.vypis(true).c_str());
    printf("%s\n", skladOstrava.vypis(true).c_str());

    // Uvolneni pameti
    Skladiste* vsechnySklady[] = {&skladPraha, &skladBrno, &skladOstrava};

    // Vymazani zasilek uvolnenim z pameti
    for (Skladiste* s : vsechnySklady) {
        uint8_t idx = 0;
        Zasilka* z = s->get_zasilka(idx);
        while (z != nullptr) {
            delete z;
            idx++;
            z = s->get_zasilka(idx);
        }
    }

    // Vymazani dopravnich prostredku
    for (auto& par : vsechnaVozidla) {
        delete par.first;
    }

    return 0;
}