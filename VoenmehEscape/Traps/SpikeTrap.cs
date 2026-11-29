using System.Windows;
using VoenmehEscape.Graphics;
using VoenmehEscape.Physics;

namespace VoenmehEscape.Traps
{
    public class SpikeTrap : Trap
    {
        public SpikeTrap(Vector2 position, float width, float height)
        {
            this.position = position;
            this.size = new Vector2(width, height);
        }

        protected override FrameworkElement CreateVisual()
        {
            var img = SpriteLoader.CreateImage("Traps", "spike.png", size.X, size.Y);
            if (img == null) img = PixelArt.CreateImage(Sprites.Spikes, size.X, size.Y);
            return img;
        }

        public override void Update(float deltaTime) { }
    }
}