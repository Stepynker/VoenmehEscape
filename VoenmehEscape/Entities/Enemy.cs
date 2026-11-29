using System;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using VoenmehEscape.Graphics;
using VoenmehEscape.Interfaces;
using VoenmehEscape.Physics;
using VoenmehEscape.UI;

namespace VoenmehEscape.Entities
{
    public abstract class Enemy : Entity
    {
        protected Image shape;
        protected string[] spriteGrid;     // запасная матрица (fallback)
        protected string spriteName;       // "patrol" / "flying" / "chaser"
        protected int scoreValue = 100;
        public int ScoreValue => scoreValue;

        private BitmapSource[] walkFrames;
        private float animTimer;
        private int animIndex;
        private const float animSpeed = 0.15f;

        public override void TakeDamage(int amount)
        {
            currentHP -= amount;
            if (currentHP < 0) currentHP = 0;
        }

        // летун всегда «в движении», остальные — по скорости
        protected virtual bool IsMoving()
            => Math.Abs(velocity.X) + Math.Abs(velocity.Y) > 1f;

        public Image GetVisual()
        {
            if (shape == null)
            {
                LoadFrames();
                shape = new Image
                {
                    Width = size.X,
                    Height = size.Y,
                    Stretch = Stretch.Fill,
                    Source = walkFrames[0]
                };
                RenderOptions.SetBitmapScalingMode(shape, BitmapScalingMode.NearestNeighbor);
            }
            return shape;
        }

        private void LoadFrames()
        {
            var idle = SpriteLoader.Load("Enemies", "idle_" + spriteName + ".png")
                    ?? PixelArt.CreateBitmap(spriteGrid);
            var w1 = SpriteLoader.Load("Enemies", "walk1_" + spriteName + ".png") ?? idle;
            var w2 = SpriteLoader.Load("Enemies", "walk2_" + spriteName + ".png") ?? idle;
            walkFrames = new BitmapSource[] { idle, w1, idle, w2 };
        }

        // вызывается из GameEngine каждый кадр
        public void Animate(float deltaTime)
        {
            if (shape == null || walkFrames == null) return;

            if (IsMoving())
            {
                animTimer += deltaTime;
                if (animTimer >= animSpeed)
                {
                    animTimer = 0;
                    animIndex = (animIndex + 1) % walkFrames.Length;
                }
                shape.Source = walkFrames[animIndex];
            }
            else
            {
                animIndex = 0;
                shape.Source = walkFrames[0];
            }
        }

        public override void Draw(Canvas canvas, Camera camera)
        {
            if (shape == null) return;
            Canvas.SetLeft(shape, position.X);
            Canvas.SetTop(shape, position.Y);
        }
    }
}