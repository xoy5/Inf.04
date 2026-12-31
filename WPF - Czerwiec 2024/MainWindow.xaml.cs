using System.IO;
using System.Windows;

namespace czerwiec2024wpf
{
    class AlbumMuzyczny
    {
        public string artysta { private set; get; }
        public string nazwaAlbumu { private set; get; }
        public int liczbaUtworow { private set; get; }
        public int rokPowstania { private set; get; }
        public int liczbaPobran { set; get; }

        public AlbumMuzyczny(string artysta, string nazwaAlbumu, int liczbaUtworow, int rokPowstania, int liczbaPobran)
        {
            this.artysta = artysta;
            this.nazwaAlbumu = nazwaAlbumu;
            this.liczbaUtworow = liczbaUtworow;
            this.rokPowstania = rokPowstania;
            this.liczbaPobran = liczbaPobran;
        }
    }

    public partial class MainWindow : Window
    {
        private void DodajAlbumyMuzyczne(string sciezkaDoDanych, List<AlbumMuzyczny> albumyMuzyczne)
        {
            string[] linie = File.ReadAllLines(sciezkaDoDanych);

            for (int i = 0; i + 4 < linie.Length; i += 6)
            {
                albumyMuzyczne.Add(new AlbumMuzyczny(linie[i], linie[i + 1], int.Parse(linie[i + 2]), int.Parse(linie[i + 3]), int.Parse(linie[i + 4])));
            }
        }


        private List<AlbumMuzyczny> albumyMuzyczne = new List<AlbumMuzyczny>();
        private int obecnyIndeks = 0;
        private int nAlbumow;
        public MainWindow()
        {
            DodajAlbumyMuzyczne("Pliki/Data.txt", albumyMuzyczne);
            nAlbumow = albumyMuzyczne.Count;
            InitializeComponent();
            WyswietlAlbum();
        }
        private void WyswietlAlbum()
        {
            labelArtysta.Content = albumyMuzyczne[obecnyIndeks].artysta;
            labelNazwaAlbumu.Content = albumyMuzyczne[obecnyIndeks].nazwaAlbumu;
            labelLiczbaUtworow.Content = albumyMuzyczne[obecnyIndeks].liczbaUtworow + " utworów";
            labelRokPowstania.Content = albumyMuzyczne[obecnyIndeks].rokPowstania;
            labelLiczbaPobran.Content = albumyMuzyczne[obecnyIndeks].liczbaPobran;
        }

        private void NastepnyAlbum(object sender, RoutedEventArgs e)
        {
            obecnyIndeks += 1;
            obecnyIndeks %= nAlbumow;
            WyswietlAlbum();
        }

        private void PoprzedniAlbum(object sender, RoutedEventArgs e)
        {
            obecnyIndeks -= 1;
            if(obecnyIndeks < 0)
            {
                obecnyIndeks = nAlbumow - 1;
            }
            obecnyIndeks %= nAlbumow;
            WyswietlAlbum();
        }

        private void PobierzKlikniety(object sender, RoutedEventArgs e)
        {
            albumyMuzyczne[obecnyIndeks].liczbaPobran += 1;
            labelLiczbaPobran.Content = albumyMuzyczne[obecnyIndeks].liczbaPobran;
        }
    }
}