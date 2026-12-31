using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace czerwiec2024
{
    class AlbumMuzyczny
    {
        private string artysta;
        private string nazwaAlbumu;
        private int liczbaUtworow;
        private int rokPowstania;
        private int liczbaPobran;

        public AlbumMuzyczny(string artysta, string nazwaAlbumu, int liczbaUtworow, int rokPowstania, int liczbaPobran)
        {
            this.artysta = artysta;
            this.nazwaAlbumu = nazwaAlbumu;
            this.liczbaUtworow = liczbaUtworow;
            this.rokPowstania = rokPowstania;
            this.liczbaPobran = liczbaPobran;
        }

        /************************************
         nazwa metody:         WypiszDane
         opis funkcji:         metoda wypisuje w konsol wartości znajdujących się w polach obiektu.
                               Wartości wypisywane: artysta, nazwaAlbumu, liczbaUtworow, rokPowstania, liczbaPobran
         parametry:            brak - metoda nie przyjmuje parametry, jedyne dane wykorzystywane to pola obiektu
         zwracany typ i opis:  void - brak 
         autor:                00000000000
         ************************************/
        public void WypiszDane()
        {
            Console.WriteLine(artysta);
            Console.WriteLine(nazwaAlbumu);
            Console.WriteLine(liczbaUtworow);
            Console.WriteLine(rokPowstania);
            Console.WriteLine(liczbaPobran);
        }
    }

    internal class Program
    {
        /************************************
         nazwa metody:         DodajAlbumyMuzyczne
         opis metody:          wczytuje z pliku dane o albumach i dodaje je do listy
         parametry:            sciezkaDoDanych - ścieżka do pliku z danymi
                               albumyMuzyczne - lista, do której trafiają albumy
         zwracany typ i opis:  void - brak
         autor:                00000000000
         ************************************/
        static void DodajAlbumyMuzyczne(string sciezkaDoDanych, List<AlbumMuzyczny> albumyMuzyczne)
        {
            string[] linie = File.ReadAllLines(sciezkaDoDanych);
            for (int i = 0; i+4 < linie.Length; i+=6)
            {
                albumyMuzyczne.Add(new AlbumMuzyczny(linie[i], linie[i + 1], int.Parse(linie[i + 2]), int.Parse(linie[i + 3]), int.Parse(linie[i + 4])));
            }
        }

        /************************************
         nazwa metody:         WyswietlAlbumyMuzyczne
         opis metody:          wyświetla w konsoli dane wszystkich albumów z listy,
                               oddzielając je pustą linią
         parametry:            albumyMuzyczne - lista albumów do wyświetlenia
         zwracany typ i opis:  void - brak
         autor:                00000000000
         ************************************/
        static void WyswietlAlbumyMuzyczne(List<AlbumMuzyczny> albumyMuzyczne)
        {
            for(int i = 0; i < albumyMuzyczne.Count; i++)
            {
                albumyMuzyczne[i].WypiszDane();
                Console.WriteLine();
            }
        }

        static void Main(string[] args)
        {
            List<AlbumMuzyczny> albumyMuzyczne = new List<AlbumMuzyczny>();
            DodajAlbumyMuzyczne("Data.txt", albumyMuzyczne);
            WyswietlAlbumyMuzyczne(albumyMuzyczne);
            Console.ReadLine();
        }
    }
}
