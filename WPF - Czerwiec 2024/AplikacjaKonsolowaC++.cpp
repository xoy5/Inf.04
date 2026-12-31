#include <iostream>
#include <fstream>
#include <vector>
#include <cassert>
#include <Windows.h>
#include <string>

using namespace std;

class AlbumMuzyczny
{
public:
	AlbumMuzyczny(string artysta_in, string nazwaAlbumu_in, int liczbaUtworow_in, int rokPowstania_in, int liczbaPobran_in)
		:
		artysta(artysta_in),
		nazwaAlbumu(nazwaAlbumu_in),
		liczbaUtworow(liczbaUtworow_in),
		rokPowstania(rokPowstania_in),
		liczbaPobran(liczbaPobran_in)
	{}
	void WypiszDane() const
	{
		cout << artysta << '\n' << nazwaAlbumu << '\n' << liczbaUtworow << '\n' << rokPowstania << '\n' << liczbaPobran << '\n';
	}
private:
	string artysta;
	string nazwaAlbumu;
	int liczbaUtworow;
	int rokPowstania;
	int liczbaPobran;
};

void DodajAlbumyMuzyczne(string sciezkaDoDanych, vector<AlbumMuzyczny>& albumyMuzyczne)
{
	ifstream plik = ifstream(sciezkaDoDanych);
	assert(plik.is_open());

	string daneArtysta;
	string daneNazwaAlbumu;
	string daneLiczbaUtworow;
	string daneRokPowstania;
	string daneLiczbaPobran;
	
	while (getline(plik, daneArtysta) && getline(plik, daneNazwaAlbumu) && getline(plik, daneLiczbaUtworow) &&
		getline(plik, daneRokPowstania) && getline(plik, daneLiczbaPobran))
	{
		albumyMuzyczne.emplace_back(AlbumMuzyczny(daneArtysta, daneNazwaAlbumu,
			stoi(daneLiczbaUtworow), stoi(daneRokPowstania), stoi(daneLiczbaPobran)));
		string pusta;
		getline(plik, pusta);
	}
}

void WyswietlAlbumyMuzyczne(const vector<AlbumMuzyczny>& albumyMuzyczne)
{
	for (const auto& album : albumyMuzyczne)
	{
		album.WypiszDane();
		cout << '\n';
	}
}

int main()
{
	SetConsoleOutputCP(CP_UTF8);
	SetConsoleCP(CP_UTF8);

	vector<AlbumMuzyczny> albumyMuzyczne;
	DodajAlbumyMuzyczne("Pliki\\Data.txt", albumyMuzyczne);
	WyswietlAlbumyMuzyczne(albumyMuzyczne);
}