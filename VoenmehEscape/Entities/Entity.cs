using System.Windows.Controls;
using VoenmehEscape.Interfaces;
using VoenmehEscape.Physics;
using VoenmehEscape.UI;

namespace VoenmehEscape.Entities
{
    public abstract class Entity : GameObject, IUpdatable, IDamageable
    {
        protected Vector2 velocity;
        protected int maxHP;
        protected int currentHP;

        public Vector2 Velocity { get => velocity; set => velocity = value; }
        public int HP => currentHP;
        public bool IsAlive => currentHP > 0;

        public abstract void Update(float deltaTime);
        public abstract void TakeDamage(int amount);

        protected void ApplyGravity(float deltaTime, float gravity = 1500f)
        {
            velocity.Y += gravity * deltaTime;
        }
    }
}