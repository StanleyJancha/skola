/**
* @file Helper.h
* @brief Helper trida s funkci split na rozdeleni stringu
*/
#ifndef PARKETY_PROJEKT_HELPER_H
#define PARKETY_PROJEKT_HELPER_H
#include <sstream>
#include <string>
#include <vector>

//Zdroje
/*
  https://stackoverflow.com/questions/14265581/parse-split-a-string-in-c-using-string-delimiter-standard-c
*/
/**
 *@brief Helper trida s funkci split na rozdeleni stringu
 */
class Helper {
public:
    /**
    * @brief rozdeli string na vector stringu
    * @param s - retezeec, ktery chceme rozdelit. Zustava nedotceny
    * @param delimiter - znak, podle ktereho se string rozdeli na substringy
    * @return vector substringu
    */
    static std::vector<std::string> split(const std::string& s, char delimiter) {
        std::vector<std::string> tokens;
        std::stringstream ss(s);
        std::string item;
        while (std::getline(ss, item, delimiter)) {
            tokens.push_back(item);
        }
        return tokens;
    }
};


#endif //PARKETY_PROJEKT_HELPER_H