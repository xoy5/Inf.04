using System.Windows;
using System.Windows.Media;

namespace czerwiec2025
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void btnPobierz_Click(object sender, RoutedEventArgs e)
        {
            byte r = (byte)sliderR.Value;
            byte g = (byte)sliderG.Value;
            byte b = (byte)sliderB.Value;

            tbRGB.Background = new SolidColorBrush(Color.FromRgb(r, g, b));
            tbRGB.Text = r.ToString() + ", " + g.ToString() + ", " + b.ToString();
        }

        private void slider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            if (!IsInitialized) return;
            byte r = (byte)sliderR.Value;
            tbR.Text = r.ToString();
            byte g = (byte)sliderG.Value;
            tbG.Text = g.ToString();
            byte b = (byte)sliderB.Value;
            tbB.Text = b.ToString();

            bigRectangle.Fill = new SolidColorBrush(Color.FromRgb(r, g, b));
        }
    }
}
