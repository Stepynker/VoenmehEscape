using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using VoenmehEscape.Entities;
using VoenmehEscape.Physics;

namespace VoenmehEscape.UI
{
    public class Camera
    {
        private Player target;
        private Vector2 offset;
        private float viewportWidth;
        private float viewportHeight;
        private float levelWidth;
        private float levelHeight;

        public float OffsetX => offset.X;
        public float OffsetY => offset.Y;

        public Camera(Player target, float viewportWidth, float viewportHeight)
        {
            this.target = target;
            this.viewportWidth = viewportWidth;
            this.viewportHeight = viewportHeight;
        }

        public void SetLevelBounds(float width, float height)
        {
            levelWidth = width;
            levelHeight = height;
        }

        public void Update()
        {
            offset.X = target.Position.X - viewportWidth / 2;
            offset.Y = target.Position.Y - viewportHeight / 2;

            if (offset.X < 0) offset.X = 0;
            if (offset.Y < 0) offset.Y = 0;
            if (offset.X > levelWidth - viewportWidth) offset.X = levelWidth - viewportWidth;
            float maxDown = 100f;
            if (offset.Y > maxDown) offset.Y = maxDown;
        }

        public void Apply(Canvas canvas)
        {
            canvas.RenderTransform = new TranslateTransform(-offset.X, -offset.Y);
        }
    }
}