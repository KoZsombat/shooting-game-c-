using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Windows.Threading;
using System.Linq;

namespace game
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private DispatcherTimer timer = new DispatcherTimer();
        private Random random = new Random();
        private int score = 0;
        private int life = 5;

        private DateTime lastFire = DateTime.MinValue;
        private readonly TimeSpan fireDelay = TimeSpan.FromMilliseconds(200);
        private const double BulletSpeed = 6.0;
        private const double StarSpeed = 1.0;

        public MainWindow()
        {
            InitializeComponent();
            timer.Interval = TimeSpan.FromMilliseconds(16);
            timer.Tick += GameLoop;
            timer.Start();

            this.KeyDown += Window_KeyDown;
        }

        private void Window_KeyDown(object sender, KeyEventArgs e)
        {
            double left = Canvas.GetLeft(Player);
            if (e.Key == Key.Left && left > 0)
            {
                Canvas.SetLeft(Player, (left - 10));
            }
            else if (e.Key == Key.Right && left < 900)
            {
                Canvas.SetLeft(Player, (left + 10));
            }

            if (e.Key == Key.Space)
            {
                TryFireBullet();
            }
        }

        private void TryFireBullet()
        {
            if (DateTime.UtcNow - lastFire < fireDelay) return;
            lastFire = DateTime.UtcNow;
            FireBullet();
        }

        private void FireBullet()
        {
            double l = Canvas.GetLeft(Player);
            double t = Canvas.GetTop(Player);
            var bulletRect = new Rectangle
            {
                Width = 10,
                Height = 10,
                Fill = Brushes.Yellow,
                Tag = "bullet"
            };
            Canvas.SetLeft(bulletRect, l + (Player.Width - 10) / 2);
            Canvas.SetTop(bulletRect, t - 10);
            GameArea.Children.Add(bulletRect);
        }

        private void GameLoop(object? sender, EventArgs e)
        {
            if (random.NextDouble() < 0.025)
            {
                SpawnStar();
            }

            var children = GameArea.Children.Cast<UIElement>().ToList();
            foreach (var child in children)
            {

                if (child is Rectangle bullet && (string)bullet.Tag == "bullet")
                {
                    double yb = Canvas.GetTop(bullet);
                    Canvas.SetTop(bullet, yb - BulletSpeed);

                    if (Canvas.GetTop(bullet) < -20)
                    {
                        GameArea.Children.Remove(bullet);
                        continue;
                    }

                    for (int j = GameArea.Children.Count - 1; j >= 0; j--)
                    {
                        if (GameArea.Children[j] is Ellipse star2 && checkCollision(star2, bullet))
                        {
                            StarShot(star2);
                            GameArea.Children.Remove(bullet);
                        }
                    }
                }

                if (child is Ellipse star)
                {
                    double y = Canvas.GetTop(star);
                    Canvas.SetTop(star, y + StarSpeed);
                    Canvas.SetLeft(star, Canvas.GetLeft(star) + Math.Sin(y / 20) * 0.5);

                    if (Canvas.GetTop(star) > 550)
                    {
                        GameArea.Children.Remove(star);
                        life--;
                        UpdateScore(score, life);

                        if (life <= 0)
                        {
                            MessageBox.Show("Game Over! Final Score: " + score, "Game Over", MessageBoxButton.OK);
                            foreach (var childToRemove in GameArea.Children.Cast<UIElement>().ToList())
                            {
                                if (childToRemove is FrameworkElement fe && fe.Tag?.ToString() != "Player")
                                {
                                    GameArea.Children.Remove(childToRemove);
                                }
                            }
                            score = 0;
                            life = 5;
                            UpdateScore(score, life);
                        }
                    }
                }
            }
        }

        private void SpawnStar()
        {

            var star = new Ellipse
            {
                Width = 20,
                Height = 20,
                Fill = new SolidColorBrush(Color.FromRgb(225, 225, 225))
            };

            Canvas.SetLeft(star, random.NextDouble() * 880);
            Canvas.SetTop(star, -20);
            GameArea.Children.Add(star);
        }

        private bool checkCollision(Ellipse ellipse, Rectangle rectangle) //Itt hasznaltam ai-t
        {
            EllipseGeometry ellipseGeo = new EllipseGeometry
            {
                Center = new Point(Canvas.GetLeft(ellipse) + ellipse.Width / 2,
                           Canvas.GetTop(ellipse) + ellipse.Height / 2),
                RadiusX = ellipse.Width / 2,
                RadiusY = ellipse.Height / 2
            };

            RectangleGeometry rectGeo = new RectangleGeometry(new Rect(
                Canvas.GetLeft(rectangle),
                Canvas.GetTop(rectangle),
                rectangle.Width,
                rectangle.Height));

            bool intersects = ellipseGeo.FillContainsWithDetail(rectGeo) != IntersectionDetail.Empty;

            return intersects;
        }

        private void StarShot(Ellipse star)
        {
            score++;
            UpdateScore(score, life);
            AnimatePop(star);
        }

        private void UpdateScore(int score, int life)
        {
            ScoreText.Text = $"Score: {score}";
            LifeText.Text = $"Life: {life}";
        }

        private void AnimatePop(Ellipse star)
        {
            var anim = new DoubleAnimation
            {
                To = 40,
                Duration = TimeSpan.FromMilliseconds(200),
                AutoReverse = false
            };

            star.BeginAnimation(Ellipse.WidthProperty, anim);
            star.BeginAnimation(Ellipse.HeightProperty, anim);

            var t = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(210) };
            t.Tick += (s2, e3) =>
            {
                GameArea.Children.Remove(star);
                t.Stop();
            };
            t.Start();
        }
    }
}