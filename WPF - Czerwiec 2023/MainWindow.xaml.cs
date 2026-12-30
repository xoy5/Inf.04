using System.Windows;
using System.Windows.Media.Imaging;

namespace AplikacjaDesktopowa
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void buttonSprawdzCene_Click(object sender, RoutedEventArgs e)
        {
            bool pocztowka = radioPocztowka.IsChecked == true;
            bool list = radioList.IsChecked == true;
            bool paczka = radioPaczka.IsChecked == true;

            if(pocztowka)
            {
                imageRodzajPrzesylki.Source = new BitmapImage(new Uri("\\Zdjecia\\pocztowka.png", UriKind.Relative));
                textBoxCenaPrzesylki.Text = "Cena: 1 zł";
            }
            else if(list)
            {
                imageRodzajPrzesylki.Source = new BitmapImage(new Uri("\\Zdjecia\\list.png", UriKind.Relative));
                textBoxCenaPrzesylki.Text = "Cena: 1,5 zł";

            }
            else if(paczka)
            {
                imageRodzajPrzesylki.Source = new BitmapImage(new Uri("\\Zdjecia\\paczka.png", UriKind.Relative));
                textBoxCenaPrzesylki.Text = "Cena: 10 zł";
            }
        }

        private void buttonZatwierdz_Click(object sender, RoutedEventArgs e)
        {
            string kodPocztowy = textBoxKodPocztowy.Text;
            bool flagaZnakInnyNizCyfra = false;
            for (int i = 0; i < kodPocztowy.Length; i++)
            {
                if (!(kodPocztowy[i] >= '0' && kodPocztowy[i] <= '9'))
                {
                    flagaZnakInnyNizCyfra = true;
                }
            }
            if(flagaZnakInnyNizCyfra)
            {
                MessageBox.Show("Kod pocztowy powinien się składać z samych cyfr");
            }
            else if (kodPocztowy.Length != 5)
            {
                MessageBox.Show("Nieprawidłowa liczba cyfr w kodzie pocztowym");
            }
            else
            {
                MessageBox.Show("Dane przesyłki zostały wprowadzone");
            }
        }
    }
}