using VoenmehEscape.Graphics;
using VoenmehEscape.Physics;

namespace VoenmehEscape.Entities
{
    public class PatrolEnemy : Enemy
    {
        private float startX, patrolRange, speed;
        private int direction = 1;

        public PatrolEnemy(Vector2 position, float patrolRange, float speed)
        {
            this.position = position;
            this.size = new Vector2(32, 32);
            this.startX = position.X;
            this.patrolRange = patrolRange;
            this.speed = speed;
            this.maxHP = 2;
            this.currentHP = 2;
            spriteGrid = Sprites.Patrol; 
            spriteName = "patrol";
        }

        public override void Update(float deltaTime)
        {
            velocity.X = speed * direction;
            if (position.X > startX + patrolRange) { direction = -1; position.X = startX + patrolRange; }
            else if (position.X < startX - patrolRange) { direction = 1; position.X = startX - patrolRange; }
        }
    }
}