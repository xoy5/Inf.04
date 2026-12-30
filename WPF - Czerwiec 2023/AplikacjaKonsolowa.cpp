#include <iostream>
#define N_LICZB 100

/******************************************
nazwa funkcji:          WykreslLiczbyZlozone
parametry wejściowe:    liczby - tablica wartości logicznych z ustawionymi wartościami true
                        n - ilosc liczb
wartość zwracana:       brak (void) - funkcja modyfikuje przekazana tablice
informacje:             Wykreśla liczby złożone w zakresie 2...n za pomocą sita Eratostenesa
autor:                  00000000000
*******************************************/
void WykreslLiczbyZlozone(bool* liczby, int n)
{
    for (int i = 2; i * i <= n; i++)
    {
        if (liczby[i] == true)
        {
            for (int j = 2; i * j <= n; j++)
            {
                liczby[i * j] = false;
            }
        }
    }
}

int main()
{
    bool liczbyPierwsze[N_LICZB+1];
    for (int i = 2; i <= N_LICZB; i++)
    {
        liczbyPierwsze[i] = true;
    }

    WykreslLiczbyZlozone(liczbyPierwsze, N_LICZB);

    std::cout << "Liczby pierwsze od z zakresu 2-100: ";
    for (int i = 2; i <= N_LICZB; i++)
    {
        if (liczbyPierwsze[i]) std::cout << i << ", ";
    }

    std::cin.get();
}