using System.Windows;

namespace styczen2023
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private string wygenerowaneHaslo = "";
        private string maleLiteryString = "qwertyuiopasdfghjklzxcvbnm";
        private string wielkieLiteryString = "QWERTYUIOPASDFGHJKLZXCVBNM";
        private string cyfryString = "0123456789";
        private string znakiSpecjalneString = "!@#$%^&*()_+-=";
        private void btnGenerujHaslo_Click(object sender, RoutedEventArgs e)
        {
            bool wielkieLitery = cbWielkieLitery.IsChecked == true;
            bool cyfry = cbCyfry.IsChecked == true;
            bool znakiSpecjalne = cbZnakiSpecjalne.IsChecked == true;

            int dlugosc = int.Parse(tboxIleZnakow.Text);

            wygenerowaneHaslo = "";
            Random random = new Random();
            if(wielkieLitery && wygenerowaneHaslo.Length < dlugosc)
            {
                wygenerowaneHaslo += wielkieLiteryString[random.Next(wielkieLiteryString.Length)];
            }
            if (cyfry && wygenerowaneHaslo.Length < dlugosc)
            {
                wygenerowaneHaslo += cyfryString[random.Next(cyfryString.Length)];
            }
            if (znakiSpecjalne && wygenerowaneHaslo.Length < dlugosc)
            {
                wygenerowaneHaslo += znakiSpecjalneString[random.Next(znakiSpecjalneString.Length)];
            }
            while(wygenerowaneHaslo.Length < dlugosc)
            {
                wygenerowaneHaslo += maleLiteryString[random.Next(maleLiteryString.Length)];
            }
            MessageBox.Show(wygenerowaneHaslo);
        }

        private void btnZatwierdz_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Dane pracownika:" + tBoxImie.Text + " " + tBoxNazwisko.Text + " " + comboBoxStanowisko.Text + " Hasło: " + wygenerowaneHaslo);
        }
    }
}