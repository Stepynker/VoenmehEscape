using System.Windows.Controls;
using System.Windows.Media;
using VoenmehEscape.Graphics;
using VoenmehEscape.Interfaces;
using VoenmehEscape.Physics;
using VoenmehEscape.UI;

namespace VoenmehEscape.Entities
{
    public class Projectile : GameObject, IUpdatable
    {
        private float speed;
        private int damage;
        private float lifetime, timer;
        private int direction;
        private Image shape;

        public int Damage => damage;

        public Projectile(Vector2 position, int direction)
        {
            this.position = position;
            this.size = new Vector2(32, 16);
            this.speed = 600f;
            this.damage = 1;
            this.lifetime = 2f;
            this.timer = 0f;
            this.direction = direction;
        }

        public void Update(float deltaTime)
        {
            timer += deltaTime;
            if (timer >= lifetime) { IsActive = false; return; }
            position.X += speed * direction * deltaTime;
        }

        public System.Windows.Controls.Image GetVisual()
        {
            if (shape == null)
            {
                shape = Graphics.SpriteLoader.CreateImage("UI", "inkblast.png", size.X, size.Y);
                if (direction < 0)
                {
                    shape.RenderTransformOrigin = new System.Windows.Point(0.5, 0.5);
                    shape.RenderTransform = new System.Windows.Media.ScaleTransform(-1, 1);
                }
            }
            return shape;
        }

        public override void Draw(Canvas canvas, Camera camera)
        {
            if (shape == null) return;
            Canvas.SetLeft(shape, position.X);
            Canvas.SetTop(shape, position.Y);
        }

        public void Destroy(Canvas canvas)
        {
            if (shape != null) { canvas.Children.Remove(shape); shape = null; }
            IsActive = false;
        }
    }
}