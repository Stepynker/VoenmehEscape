using System.Windows;
using System.Windows.Media;
using VoenmehEscape.Graphics;
using VoenmehEscape.Physics;

namespace VoenmehEscape.Traps
{
    public class SawTrap : Trap
    {
        private float startX, endX, speed;
        private int direction = 1;
        private RotateTransform rot;
        private double angle;

        public SawTrap(Vector2 position, float startX, float endX, float speed)
        {
            this.position = position;
            this.size = new Vector2(40, 40);
            this.startX = startX;
            this.endX = endX;
            this.speed = speed;
        }

        protected override FrameworkElement CreateVisual()
        {
            var img = SpriteLoader.CreateImage("Traps", "saw.png", size.X, size.Y);
            if (img == null) img = PixelArt.CreateImage(Sprites.Saw, size.X, size.Y);
            rot = new RotateTransform(0);
            img.RenderTransformOrigin = new Point(0.5, 0.5);
            img.RenderTransform = rot;
            return img;
        }

        public override void Update(float deltaTime)
        {
            position.X += speed * direction * deltaTime;
            if (position.X > endX) { direction = -1; position.X = endX; }
            else if (position.X < startX) { direction = 1; position.X = startX; }

            angle += 540 * deltaTime;
            if (angle >= 360) angle -= 360;
            if (rot != null) rot.Angle = angle;
        }
    }
}