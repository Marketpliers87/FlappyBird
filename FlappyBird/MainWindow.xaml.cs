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
using System.Collections.Generic;

namespace FlappyBird
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    /// 
    public class Pipes
    {
        public Rectangle topPipe;
        public Rectangle botPipe;
        public double X;

        public bool scored = false;
    }
    public partial class MainWindow : Window
    {
        private List<Pipes> pipes = new List<Pipes>();

        private double pipeSpeed = 4;
        private Random random = new Random();
        private double pipeWidth = 65;
        private double pipeGap = 160;
        private double lastPipeX = 0;

        private Canvas cityLayer;
        private double backgroundX = 0;
        private double backgroundSpeed = 1;
        private double birdY = 150;
        private double velocity = 0;
        private double gravity = 0.4;
        private double jumpForce = -7;
        private bool isPlaying = false;
        private DispatcherTimer gameTimer;
        private int currentScore = 0;

        private List<Rectangle> raindrops = new List<Rectangle>();
        private Random rainRandom = new Random();

        private double rainSpeed = 7;
        private double normalJumpForce = -7;
        private double rainJumpForce = -4.5;

        private bool isRaining = false;
        private int rainCounter = 0;
        private int rainDuration = 500;

        private Rectangle fog;
        private bool isFoggy = false;
        private int fogCounter = 0;
        private int fogDuration = 400;


        public MainWindow()
        {
            InitializeComponent();
            CreateBackground();
            CreateRain();
            CreateFog();

            gameTimer = new DispatcherTimer();
            gameTimer.Interval = TimeSpan.FromMilliseconds(20);
            gameTimer.Tick += GameLoop;
        }


        private void CreateBackground()
        {
            map.Background = Brushes.LightSkyBlue;
            cityLayer = new Canvas();
            cityLayer.Width = 1800;
            cityLayer.Height = 500;

            Random rnd = new Random();

            for (int i = 0; i < 20; i++)
            {
                Rectangle topbuilding = new Rectangle();

                topbuilding.Width = rnd.Next(35, 75);
                topbuilding.Height = rnd.Next(100, 230);
                topbuilding.Fill = Brushes.SteelBlue;

                Canvas.SetLeft(topbuilding, i * 55);
                Canvas.SetTop(topbuilding, 500 - topbuilding.Height);

                cityLayer.Children.Add(topbuilding);
            }

            Rectangle botbuilding = new Rectangle();

            botbuilding.Width = 2000;
            botbuilding.Height = 35;
            botbuilding.Fill = Brushes.ForestGreen;

            Canvas.SetLeft(botbuilding, 0);
            Canvas.SetTop(botbuilding, 500);

            cityLayer.Children.Add(botbuilding);
            map.Children.Insert(0, cityLayer);
        }

        private void start_Click(object sender, RoutedEventArgs e)
        {
            currentScore = 0;
            score.Text = "Score: 0";

            birdY = 150;
            velocity = 0;
            Canvas.SetTop(birdImage, birdY);

            backgroundX = 0;
            Canvas.SetLeft(cityLayer, 0);
            txtGameOver.Visibility = Visibility.Collapsed;

            isPlaying = true;
            start.Content = "Restart";
            gameTimer.Start();
            map.Focus();

            ClearPipes();
            StopRain();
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

            if (Mbackground.IsChecked == true)
            {
                backgroundX -= backgroundSpeed;

                if (backgroundX <= -900)
                {
                    backgroundX = 0;
                }

                Canvas.SetLeft(cityLayer, backgroundX);
            }

            if (isRaining)
            {
                RainMovement();

                rainCounter++;

                if (rainCounter >= rainDuration)
                {
                    StopRain();
                }
            }
            else if (rainRandom.Next(0, 200) == 1)
            {
                StartRain();
            }
            if (CheckCollision())
            {
                GameOver();
                return;
            }


            if (isFoggy)
            {
                fogCounter++;

                if (fogCounter >= fogDuration)
                {
                    StopFog();
                }
            }
            if (!isFoggy && rainRandom.Next(0, 1500) == 1)
            {
                StartFog();
            }

            if (isFoggy)
            {
                map.Children.Remove(fog);
                map.Children.Add(fog);
            }

            PipeMovement();
        }
        private void GameOver()
        {
            isPlaying = false;
            gameTimer.Stop();

            txtGameOver.Visibility = Visibility.Visible;
            start.Content = "Restart";
        }

        private bool CheckCollision()
        {
            Rect birdRect = new Rect(
                Canvas.GetLeft(birdImage) + 25,
                Canvas.GetTop(birdImage) + 25,
                birdImage.Width - 50,
                birdImage.Height - 50
            );

            foreach (Pipes pipe in pipes)
            {
                Rect topRect = new Rect(
                    pipe.X + 10,
                    Canvas.GetTop(pipe.topPipe) + 5,
                    pipeWidth - 20,
                    pipe.topPipe.Height - 10
                );
                Rect bottomRect = new Rect(
                    pipe.X + 10,
                    Canvas.GetTop(pipe.botPipe) + 5,
                    pipeWidth - 20,
                    pipe.botPipe.Height - 10
                );

                if (birdRect.IntersectsWith(topRect) ||
                    birdRect.IntersectsWith(bottomRect))
                {
                    return true;
                }
            }

            if (birdRect.Top <= 0)
            {
                return true;
            }
            if (birdRect.Bottom >= 500)
            {
                return true;
            }
            return false;
        }

        private void PipeCreate ()
        {
            double canvasHeight = map.ActualHeight;
            double gapPosition = random.Next(100, 300);

            Rectangle top = new Rectangle();
            top.Width = pipeWidth;
            top.Height = gapPosition;
            top.Fill = Brushes.Green;

            Rectangle bottom = new Rectangle();

            bottom.Width = pipeWidth;
            bottom.Height = canvasHeight - gapPosition - pipeGap;
            bottom.Fill = Brushes.Green;

            double pipeX = map.ActualWidth;

            Canvas.SetLeft(top, pipeX);
            Canvas.SetTop(top, 0);
            Canvas.SetLeft(bottom, pipeX);
            Canvas.SetTop(bottom, gapPosition + pipeGap);

            map.Children.Add(top);
            map.Children.Add(bottom);

            Pipes pair = new Pipes();

            pair.topPipe = top;
            pair.botPipe = bottom;
            pair.X = pipeX;

            pipes.Add(pair);
        }

        private void PipeMovement()
        {
            foreach (Pipes pipe in pipes)
            {
                pipe.X -= pipeSpeed;

                Canvas.SetLeft(pipe.topPipe, pipe.X);
                Canvas.SetLeft(pipe.botPipe, pipe.X);

                if (!pipe.scored && pipe.X + pipeWidth < Canvas.GetLeft(birdImage))
                {
                    currentScore++;
                    score.Text = "Score: " + currentScore;
                    pipe.scored = true;
                }
            }

            for (int i = pipes.Count - 1; i >= 0; i--)
            {
                if (pipes[i].X < -pipeWidth)
                {
                    map.Children.Remove(pipes[i].topPipe);
                    map.Children.Remove(pipes[i].botPipe);

                    pipes.RemoveAt(i);
                }
            }

            if (pipes.Count == 0)
            {
                PipeCreate();
            }
            else if (pipes[pipes.Count - 1].X < map.ActualWidth - 280)
            {
                PipeCreate();
            }
        }

        private void ClearPipes()
        {
            foreach (Pipes pipe in pipes)
            {
                map.Children.Remove(pipe.topPipe);
                map.Children.Remove(pipe.botPipe);
            }

            pipes.Clear();
        }




        private void CreateRain()
        {
            for (int i = 0; i < 50; i++)
            {
                Rectangle raindrop = new Rectangle();

                raindrop.Width = 2;
                raindrop.Height = 12;
                raindrop.Fill = Brushes.LightBlue;

                Canvas.SetLeft(raindrop, rainRandom.Next(0, 900));
                Canvas.SetTop(raindrop, rainRandom.Next(0, 500));

                raindrop.Visibility = Visibility.Collapsed;

                map.Children.Add(raindrop);
                Panel.SetZIndex(raindrop, 10);

                raindrops.Add(raindrop);
            }
        }

        private void RainMovement()
        {
            foreach (Rectangle raindrop in raindrops)
            {
                double y = Canvas.GetTop(raindrop);

                y += rainSpeed;

                if (y > map.ActualHeight)
                {
                    y = -15;
                    Canvas.SetLeft(raindrop, rainRandom.Next(0, 900));
                }

                Canvas.SetTop(raindrop, y);
            }
        }

        private void StartRain()
        {
            isRaining = true;
            rainCounter = 0;

            jumpForce = rainJumpForce;

            foreach (Rectangle raindrop in raindrops)
            {
                raindrop.Visibility = Visibility.Visible;
            }
        }

        private void StopRain()
        {
            isRaining = false;

            jumpForce = normalJumpForce;

            foreach (Rectangle raindrop in raindrops)
            {
                raindrop.Visibility = Visibility.Collapsed;
            }
        }

        private void CreateFog()
        {
            fog = new Rectangle();

            fog.Width = 900;
            fog.Height = 500;

            fog.Fill = new SolidColorBrush(Color.FromArgb(120, 200, 200, 200));

            Canvas.SetLeft(fog, 0);
            Canvas.SetTop(fog, 0);

            fog.Visibility = Visibility.Collapsed;

            map.Children.Remove(fog);
            map.Children.Add(fog);
        }

        private void StartFog()
        {
            isFoggy = true;
            fogCounter = 0;

            fog.Visibility = Visibility.Visible;
        }

        private void StopFog()
        {
            isFoggy = false;

            fog.Visibility = Visibility.Collapsed;
        }
    }
}