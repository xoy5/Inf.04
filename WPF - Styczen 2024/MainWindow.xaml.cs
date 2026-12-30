using System.Drawing;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace styczen2024
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void textBoxNumer_LostFocus(object sender, RoutedEventArgs e)
        {
            string numer = textBoxNumer.Text;
            imageZdjecie.Source = new BitmapImage( new Uri("/Images/" + numer + "-zdjecie.jpg", UriKind.Relative));
            imageOdcisk.Source = new BitmapImage(new Uri("/Images/" + numer + "-odcisk.jpg", UriKind.Relative));
        }

        private void btnOk_Click(object sender, RoutedEventArgs e)
        {
            string numer = textBoxNumer.Text;
            string imie = textBoxImie.Text;
            string nazwisko = textBoxNazwisko.Text;
            bool niebieski = radioNiebieskie.IsChecked == true;
            bool zielony = radioZielone.IsChecked == true;
            bool piwny = radioPiwne.IsChecked == true;

            string kolor = "";
            if (niebieski) kolor = "niebieskie";
            else if (zielony) kolor = "zielone";
            else if (piwny) kolor = "piwne";

            if (string.IsNullOrEmpty(numer) || 
                string.IsNullOrEmpty(imie)  || 
                string.IsNullOrEmpty(nazwisko)
                )
            {
                MessageBox.Show("Wprowadź dane");
            }
            else
            {
                MessageBox.Show(imie + " " + nazwisko + " kolor oczu " + kolor);
            }
        }
    }
}