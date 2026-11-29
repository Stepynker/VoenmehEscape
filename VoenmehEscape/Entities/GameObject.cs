using System.Windows.Controls;
using VoenmehEscape.Interfaces;
using VoenmehEscape.Physics;
using VoenmehEscape.UI;

namespace VoenmehEscape.Entities
{
    public abstract class GameObject : IDrawable, ICollidable
    {
        protected Vector2 position;
        protected Vector2 size;
        protected bool isActive = true;

        public Vector2 Position { get => position; set => position = value; }
        public Vector2 Size { get => size; set => size = value; }
        public bool IsActive { get => isActive; set => isActive = value; }

        public virtual Rect Bounds => new Rect(position.X, position.Y, size.X, size.Y);

        public abstract void Draw(Canvas canvas, Camera camera);
        public virtual void OnCollision(ICollidable other) { }
    }
}