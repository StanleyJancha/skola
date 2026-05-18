cmake_minimum_required(VERSION 4.0)
project(oop_projekt)

set(CMAKE_CXX_STANDARD 20)

set(CMAKE_C_FLAGS "${CMAKE_C_FLAGS} -O0 -g -fsanitize=address -LSAN_OPTIONS=verbosity=1:log_threads=1")

#set(CMAKE_BUILD_TYPE Debug)

#set(CMAKE_C_FLAGS_DEBUG "-g -O0")

add_executable(oop_projekt main.cpp
        Prostredek/Prostredek.cpp
        Prostredek/Prostredek.h
        Zasilky/Zasilka.cpp
        Zasilky/Zasilka.h
        Zasilky/Skladiste.cpp
        Zasilky/Skladiste.h
        Pomocne/ID_Manager.cpp
        Pomocne/ID_Manager.h
        Prostredek/Vlak.cpp
        Prostredek/Vlak.h
        Pomocne/ToStringHelper.cpp
        Pomocne/ToStringHelper.h
        Prostredek/Lod.cpp
        Prostredek/Lod.h
        Prostredek/NakladniAuto.cpp
        Prostredek/NakladniAuto.h
        Prostredek/Kamion.cpp
        Prostredek/Kamion.h
        Pomocne/LogistickaKalkulacka.cpp
        Pomocne/LogistickaKalkulacka.h
)
