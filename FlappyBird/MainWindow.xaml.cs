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

namespace FlappyBird
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            CreateBackground();
        }

        private void CreateBackground()
        {
            map.Background = Brushes.LightSkyBlue;
            Random rnd = new Random();

            for (int i = 0; i < 20; i++)
            {
                Rectangle topbuilding = new Rectangle();

                topbuilding.Width = rnd.Next(35, 75);
                topbuilding.Height = rnd.Next(100, 230);
                topbuilding.Fill = Brushes.SteelBlue;

                Canvas.SetLeft(topbuilding, i * 55);
                Canvas.SetTop(topbuilding, 500 - topbuilding.Height);

                map.Children.Insert(0, topbuilding);
            }

            Rectangle botbuilding = new Rectangle();

            botbuilding.Width = 2000;
            botbuilding.Height = 35;
            botbuilding.Fill = Brushes.ForestGreen;

            Canvas.SetLeft(botbuilding, 0);
            Canvas.SetTop(botbuilding, 500);

            map.Children.Insert(0, botbuilding);
        }


        private void start_Click(object sender, RoutedEventArgs e)
        {

        }

        private void Window_KeyDown(object sender, KeyEventArgs e)
        {

        }
    }
}