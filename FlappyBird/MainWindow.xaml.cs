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
using System.Windows.Threading;

namespace FlappyBird
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {

        private double birdY = 150;
        private double velocity = 0;
        private double gravity = 0.4;
        private double jumpForce = -7;
        private bool isPlaying = false;
        private DispatcherTimer gameTimer;

        public MainWindow()
        {
            InitializeComponent();
            CreateBackground();

            gameTimer = new DispatcherTimer();
            gameTimer.Interval = TimeSpan.FromMilliseconds(20);
            gameTimer.Tick += GameLoop;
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
            isPlaying = true;
            gameTimer.Start();
            this.Focus();
        }

        private void Window_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Space && isPlaying)
            {
                velocity = jumpForce;
            }
        }

        private void GameLoop(object sender, EventArgs e)
        {
            velocity += gravity;
            birdY += velocity;

            Canvas.SetTop(birdImage, birdY);
        }
    }
}