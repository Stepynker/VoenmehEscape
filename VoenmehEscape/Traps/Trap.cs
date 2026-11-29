using System.Windows;
using System.Windows.Controls;
using VoenmehEscape.Entities;
using VoenmehEscape.Interfaces;
using VoenmehEscape.Physics;
using VoenmehEscape.UI;

namespace VoenmehEscape.Traps
{
    public abstract class Trap : GameObject, IUpdatable
    {
        protected FrameworkElement visual;
        protected int damage = 1;
        public int Damage => damage;

        public abstract void Update(float deltaTime);

        protected abstract FrameworkElement CreateVisual();

        public FrameworkElement GetVisual()
        {
            if (visual == null) visual = CreateVisual();
            return visual;
        }

        public override void Draw(Canvas canvas, Camera camera)
        {
            if (visual == null) return;
            Canvas.SetLeft(visual, position.X);
            Canvas.SetTop(visual, position.Y);
        }
    }
}