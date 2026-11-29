using System;
using VoenmehEscape.Graphics;
using VoenmehEscape.Physics;

namespace VoenmehEscape.Entities
{
    public class ChaserEnemy : Enemy
    {
        private float speed, detectionRadius;
        private Player target;

        public ChaserEnemy(Vector2 position, Player target, float speed, float detectionRadius)
        {
            this.position = position;
            this.size = new Vector2(32, 32);
            this.target = target;
            this.speed = speed;
            this.detectionRadius = detectionRadius;
            this.maxHP = 2;
            this.currentHP = 2;
            spriteGrid = Sprites.Chaser;
            spriteName = "chaser";
        }

        public override void Update(float deltaTime)
        {
            float dx = target.Position.X - position.X;
            float dy = target.Position.Y - position.Y;
            float dist = (float)Math.Sqrt(dx * dx + dy * dy);
            if (dist < detectionRadius && dist > 0)
            {
                velocity.X = dx / dist * speed;
                velocity.Y = dy / dist * speed;
            }
            else { velocity.X = 0; velocity.Y = 0; }
        }
    }
}