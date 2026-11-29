using System.Windows;
using VoenmehEscape.Graphics;
using VoenmehEscape.Physics;

namespace VoenmehEscape.Traps
{
    public class FallingTileTrap : Trap
    {
        private float originalY;
        private bool isTriggered = false;
        private float fallTimer = 0f;
        private float fallDelay = 0.5f;
        private float fallSpeed = 300f;
        private bool hasFallen = false;

        public FallingTileTrap(Vector2 position)
        {
            this.position = position;
            this.size = new Vector2(60, 20);
            this.originalY = position.Y;
        }

        protected override FrameworkElement CreateVisual()
        {
            var img = SpriteLoader.CreateImage("Traps", "tile.png", size.X, size.Y);
            if (img == null) img = PixelArt.CreateImage(Sprites.Tile, size.X, size.Y);
            return img;
        }

        public override void Update(float deltaTime)
        {
            if (hasFallen) return;
            if (isTriggered)
            {
                fallTimer += deltaTime;
                if (fallTimer >= fallDelay)
                {
                    position.Y += fallSpeed * deltaTime;
                    if (position.Y > originalY + 200) hasFallen = true;
                }
            }
        }

        public void Trigger() { if (!isTriggered) isTriggered = true; }
        public void Reset() { position.Y = originalY; isTriggered = false; fallTimer = 0f; hasFallen = false; }
    }
}