#include <iostream>
#include <assert.h>
#include <string>
#include <Windows.h>

#define ILOSC_LACINSKICH_LITER 26
using namespace std;


class SzyfrCezara
{
public:
    SzyfrCezara(string tekstJawny_in, int klucz_in)
        :
        tekstJawny(tekstJawny_in),
        klucz(klucz_in),
        tekstZaszyfrowany("")
    {
        for (const char& c : tekstJawny)
        {
            if (c == ' ') tekstZaszyfrowany += ' ';
            else if(klucz >= 0)
                tekstZaszyfrowany += char(int('a') + ((int(c) - int('a') + klucz) % ILOSC_LACINSKICH_LITER));
            else
                tekstZaszyfrowany += char(int('a') + ((int(c) - int('a') + (ILOSC_LACINSKICH_LITER + (klucz % ILOSC_LACINSKICH_LITER)))% ILOSC_LACINSKICH_LITER));

        }
    }
    string GetTekstZaszyfrowany() const
    {
        return tekstZaszyfrowany;
    }

private:
    string tekstJawny;
    int klucz;
    string tekstZaszyfrowany;
};


int main()
{
    SetConsoleOutputCP(1250);
    SetConsoleCP(1250);

    std::string uzytkownikTekstJawny;
    int uzytkownikKlucz;

    cout << "Podaj tekst który ma zostac zaszyfrowany: ";
    getline(cin, uzytkownikTekstJawny);
    cout << "Podaj klucz którym ma być szyfrowany tekst: ";
    cin >> uzytkownikKlucz;

    SzyfrCezara sc(uzytkownikTekstJawny, uzytkownikKlucz);
    cout << "Szyfr Cezara: " << sc.GetTekstZaszyfrowany();
    cin.ignore(999, '\n');
    cin.get();
}
