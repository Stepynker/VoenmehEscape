using System;
using VoenmehEscape.Graphics;
using VoenmehEscape.Physics;

namespace VoenmehEscape.Entities
{
    public class FlyingEnemy : Enemy
    {
        private float startX, startY, amplitude, frequency, time;
        protected override bool IsMoving() => true;
        public FlyingEnemy(Vector2 position, float amplitude, float frequency)
        {
            this.position = position;
            this.startX = position.X;
            this.startY = position.Y;
            this.size = new Vector2(32, 32);
            this.amplitude = amplitude;
            this.frequency = frequency;
            this.maxHP = 1;
            this.currentHP = 1;
            spriteGrid = Sprites.Flying;
            spriteName = "flying";
        }

        public override void Update(float deltaTime)
        {
            time += deltaTime;
            position.X = startX + (float)Math.Sin(time * frequency) * 100;
            position.Y = startY + (float)Math.Cos(time * frequency) * amplitude;
        }
    }
}