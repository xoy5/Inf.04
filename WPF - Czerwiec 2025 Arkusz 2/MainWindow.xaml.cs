using Microsoft.Win32;
using System.Windows;

namespace czerwiec2025_szyfrowanie
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private const int ILOSC_LACINSKICH_LITER = 26;

        private void buttonZaszyfruj_Click(object sender, RoutedEventArgs e)
        {
            String tekstJawny = textBoxTekst.Text;
            int klucz = 0;
            if(!string.IsNullOrEmpty(textBoxKlucz.Text))
            {
                klucz = int.Parse(textBoxKlucz.Text);
            }

            String tekstZaszyfrowany = "";

            for (int i = 0; i < tekstJawny.Length; i++)
            {
                char c = tekstJawny[i];

                if (c == ' ') tekstZaszyfrowany += ' ';
                else if (klucz >= 0)
                    tekstZaszyfrowany += (char)('a' + ((c - 'a' + klucz) % ILOSC_LACINSKICH_LITER));
                else
                    tekstZaszyfrowany += (char)('a' + ((c - 'a' + (ILOSC_LACINSKICH_LITER + (klucz % ILOSC_LACINSKICH_LITER))) % ILOSC_LACINSKICH_LITER));
            }

            textBlockTekstZaszyfrowany.Text = tekstZaszyfrowany;
        }

        private void buttonZapiszSzyfrWPliku_Click(object sender, RoutedEventArgs e)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Filter = "Plik tekstowy | *.txt";
            if(saveFileDialog.ShowDialog() == true)
            {
                System.IO.File.WriteAllText(saveFileDialog.FileName, textBlockTekstZaszyfrowany.Text);
            }
        }
    }
}