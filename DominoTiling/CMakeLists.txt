cmake_minimum_required(VERSION 3.16)
project(DominoTiling LANGUAGES CXX)

set(CMAKE_CXX_STANDARD 17)
set(CMAKE_CXX_STANDARD_REQUIRED ON)
set(CMAKE_CXX_EXTENSIONS OFF)

option(ENABLE_ASAN "Enable AddressSanitizer" OFF)

add_executable(DominoTiling
        main.cpp
        DominoTiling.cpp
        DominoTiling.h
        Helper.h
)

target_compile_options(DominoTiling PRIVATE
        -Wall
        -Wextra
        -Wno-unused-result
        -Wdangling-pointer=1
        -Werror=uninitialized
        -Werror=return-type
        -Werror=vla
)

if (ENABLE_ASAN)
    target_compile_options(DominoTiling PRIVATE -g -O1 -fsanitize=address -fno-omit-frame-pointer)
    target_link_options(DominoTiling PRIVATE -fsanitize=address)
endif()