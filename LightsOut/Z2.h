//
// Created by ovast on 9/28/2026.
//

#ifndef LIGHTSOUT_Z2_H
#define LIGHTSOUT_Z2_H
#include <stdexcept>


class Z2 {
private:
    int value;

public:
    // Constructor: the +2 factor guarantees positive output of %
    Z2(int v = 0) : value((v % 2 + 2) % 2) {}

    [[nodiscard]] int getValue() const {
        return value;
    }

    // Overload arithmetic operators for Z2
    Z2 operator+(const Z2& other) const { return Z2(value + other.value); }
    Z2 operator-(const Z2& other) const { return Z2(value - other.value); }
    Z2 operator*(const Z2& other) const { return Z2(value * other.value); }
    Z2 operator/(const Z2& other) const {
        if (other.value == 0) {
            throw std::runtime_error("Division by zero in Z2.");
        }
        return Z2(value); // only possible division is by 1
    }

    Z2& operator+=(const Z2& other) { value = (value + other.value) % 2; return *this; }
    Z2& operator-=(const Z2& other) { value = (value - other.value + 2) % 2; return *this; }
    Z2& operator*=(const Z2& other) { value = (value * other.value) % 2; return *this; }

    bool operator==(const Z2& other) const { return value == other.value; }
    bool operator!=(const Z2& other) const { return value != other.value; }

    bool operator>(const Z2& other) const {return value > other.value;};

    friend std::ostream& operator<<(std::ostream& os, const Z2& z) {
        os << z.value;
        return os;
    }
};

namespace std {
    inline Z2 abs(const Z2& z) {
        return z;
    }
}


#endif //LIGHTSOUT_Z2_H