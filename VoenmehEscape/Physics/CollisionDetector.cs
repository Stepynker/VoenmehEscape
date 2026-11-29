using System.Collections.Generic;
using VoenmehEscape.Entities;

namespace VoenmehEscape.Physics
{
    public static class CollisionDetector
    {
        // Перемещение с поосным разрешением коллизий
        public static void MoveAndCollide(Entity entity, List<Rect> platforms, float dt)
        {
            // Читаем структуры в локальные переменные
            Vector2 pos = entity.Position;
            Vector2 vel = entity.Velocity;

            // --- Ось X ---
            pos.X += vel.X * dt;
            entity.Position = pos;          // записываем обратно
            Rect b = entity.Bounds;
            foreach (var p in platforms)
            {
                if (b.Intersects(p))
                {
                    if (vel.X > 0)
                        pos.X = p.X - entity.Size.X;   // упёрся справа
                    else if (vel.X < 0)
                        pos.X = p.X + p.Width;         // упёрся слева
                    vel.X = 0;
                    entity.Position = pos;             // записываем обратно
                    b = entity.Bounds;
                }
            }

            // --- Ось Y ---
            pos.Y += vel.Y * dt;
            entity.Position = pos;
            b = entity.Bounds;
            bool grounded = false;
            foreach (var p in platforms)
            {
                if (b.Intersects(p))
                {
                    if (vel.Y > 0)        // падение на платформу
                    {
                        pos.Y = p.Y - entity.Size.Y;
                        grounded = true;
                    }
                    else if (vel.Y < 0)   // прыжок в потолок
                    {
                        pos.Y = p.Y + p.Height;
                    }
                    vel.Y = 0;
                    entity.Position = pos;
                    b = entity.Bounds;
                }
            }

            // Записываем итоговые значения обратно в сущность
            entity.Position = pos;
            entity.Velocity = vel;

            if (entity is Player player)
                player.SetGrounded(grounded);
        }
    }
}