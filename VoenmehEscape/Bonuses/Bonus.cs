using System.Windows.Controls;
using VoenmehEscape.Entities;
using VoenmehEscape.Graphics;
using VoenmehEscape.Physics;

namespace VoenmehEscape.Bonuses
{
    public abstract class Bonus
    {
        public BonusType Type { get; protected set; }
        public int ScoreValue { get; protected set; }

        public Vector2 Position { get; set; }
        public Vector2 Size { get; set; } = new Vector2(24, 24);
        public bool IsCollected { get; set; } = false;

        private Image shape;

        public Rect Bounds => new Rect(Position.X, Position.Y, Size.X, Size.Y);

        public abstract void Apply(Player player);

        public System.Windows.Controls.Image GetVisual()
        {
            if (shape == null)
            {
                string filename = GetFilename();
                shape = Graphics.SpriteLoader.CreateImage("Bonuses", filename, Size.X, Size.Y)
                     ?? Graphics.PixelArt.CreateImage(GetFallbackGrid(), Size.X, Size.Y);
            }
            return shape;
        }

        private string GetFilename()
        {
            switch (Type)
            {
                case BonusType.Health: return "heart.png";
                case BonusType.Ink: return "ink.png";
                case BonusType.Page: return "page.png";
                case BonusType.Coffee: return "coffee.png";
                case BonusType.Energy: return "energy.png";
                case BonusType.Shield: return "shield.png";
                default: return "heart.png";
            }
        }

        private string[] GetFallbackGrid()
        {
            switch (Type)
            {
                case BonusType.Health: return Graphics.Sprites.Heart;
                case BonusType.Ink: return Graphics.Sprites.Ink;
                case BonusType.Page: return Graphics.Sprites.Page;
                case BonusType.Coffee: return Graphics.Sprites.Coffee;
                case BonusType.Energy: return Graphics.Sprites.Energy;
                case BonusType.Shield: return Graphics.Sprites.Shield;
                default: return Graphics.Sprites.Heart;
            }
        }   
        public void Draw()
        {
            if (shape == null) return;
            Canvas.SetLeft(shape, Position.X);
            Canvas.SetTop(shape, Position.Y);
        }

        public void Hide()
        {
            if (shape != null)
                shape.Visibility = System.Windows.Visibility.Hidden;
        }
    }
}