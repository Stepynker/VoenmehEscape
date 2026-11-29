using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;
using VoenmehEscape.Graphics;
using VoenmehEscape.Physics;

namespace VoenmehEscape.Traps
{
    public class SteamTrap : Trap
    {
        private float cycleTime = 0f;
        private float activeDuration = 2f;
        private float inactiveDuration = 2f;
        private bool steamOn = false;
        private StackPanel steamCloud;

        public SteamTrap(Vector2 position)
        {
            this.position = position;
            this.size = new Vector2(30, 60);
        }

        protected override FrameworkElement CreateVisual()
        {
            var grid = new Grid { Width = size.X, Height = size.Y };

            var pipe = SpriteLoader.CreateImage("Traps", "pipe.png", size.X, size.Y);
            if (pipe == null) pipe = PixelArt.CreateImage(Sprites.Pipe, size.X, size.Y);
            pipe.VerticalAlignment = VerticalAlignment.Bottom;

            steamCloud = new StackPanel
            {
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Top,
                Visibility = Visibility.Hidden
            };
            steamCloud.Children.Add(MakePuff(18));
            steamCloud.Children.Add(MakePuff(14));
            steamCloud.Children.Add(MakePuff(10));

            grid.Children.Add(pipe);
            grid.Children.Add(steamCloud);
            return grid;
        }

        private Ellipse MakePuff(double d)
        {
            return new Ellipse
            {
                Width = d,
                Height = d,
                Fill = new SolidColorBrush(Color.FromArgb(220, 245, 245, 250)),
                HorizontalAlignment = HorizontalAlignment.Center,
                Margin = new Thickness(0, 0, 0, -4)
            };
        }

        public override void Update(float deltaTime)
        {
            cycleTime += deltaTime;
            float total = activeDuration + inactiveDuration;
            steamOn = (cycleTime % total) < activeDuration;
            if (steamCloud != null)
                steamCloud.Visibility = steamOn ? Visibility.Visible : Visibility.Hidden;
        }

        public bool IsSteamActive => steamOn;
    }
}