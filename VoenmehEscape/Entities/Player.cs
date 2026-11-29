using System.Collections.Generic;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;
using VoenmehEscape.Interfaces;
using VoenmehEscape.Physics;
using VoenmehEscape.UI;
using VoenmehEscape.Bonuses;

namespace VoenmehEscape.Entities
{
    public class Player : Entity
    {
        private const float MoveSpeed = 220f;
        private const float JumpVelocity = -720f;

        private int maxAmmo = 6;
        private int currentAmmo;
        private int pagesCollected;
        private int score;
        private List<BonusEffect> activeEffects;

        private float invincibilityDuration = 1.5f;
        private float invincibilityTimer = 0f;
        private bool isInvincible => invincibilityTimer > 0;

        private bool isGrounded;
        private bool jumpHeld;
        public void SetJumpHeld(bool held) => jumpHeld = held;
        private float coyoteTime = 0.1f, coyoteTimer;
        private float jumpBuffer = 0.1f, jumpBufferTimer;
        private int jumpsUsed = 0;

        private int lookDirection = 1;
        public int LookDirection => lookDirection;

        private System.Windows.Controls.Image shape;

        public int Score => score;
        public int PagesCollected => pagesCollected;
        public int CurrentAmmo => currentAmmo;


        private System.Windows.Media.Imaging.BitmapSource[] walkFrames;
        private System.Windows.Media.Imaging.BitmapSource jumpFrame;
        private float animTimer;
        private const float animSpeed = 0.13f;
        private int animIndex;
            public Player(Vector2 startPosition)
        {
            position = startPosition;
            size = new Vector2(32, 32);
            maxHP = 3;
            currentHP = maxHP;
            currentAmmo = maxAmmo;
            activeEffects = new List<BonusEffect>();
        }

        public override void Update(float deltaTime)
        {
            if (invincibilityTimer > 0) invincibilityTimer -= deltaTime;
            if (coyoteTimer > 0) coyoteTimer -= deltaTime;
            if (jumpBufferTimer > 0) jumpBufferTimer -= deltaTime;

            for (int i = activeEffects.Count - 1; i >= 0; i--)
            {
                activeEffects[i].Update(deltaTime);
                if (activeEffects[i].IsExpired) activeEffects.RemoveAt(i);
            }

            ApplyGravity(deltaTime);
            if (!jumpHeld && velocity.Y < -250) velocity.Y = -250;

            if (shape != null)
            {
                if (!isGrounded)
                {
                    shape.Source = jumpFrame;
                }
                else if (System.Math.Abs(velocity.X) > 1)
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

                // разворот в сторону движения
                shape.RenderTransform = new System.Windows.Media.ScaleTransform(
                    lookDirection < 0 ? -1 : 1, 1);
            }

        }

        public void SetHorizontalInput(int dir)
        {
            if (dir != 0) lookDirection = dir;
            velocity.X = dir * GetMoveSpeed();
        }

        public void Jump()
        {
            if (isGrounded || coyoteTimer > 0)
            {
                velocity.Y = JumpVelocity;
                isGrounded = false;
                coyoteTimer = 0;
                jumpsUsed = 1;
            }
            else if (HasDoubleJump() && jumpsUsed < 2)
            {
                velocity.Y = JumpVelocity * 0.85f;
                jumpsUsed = 2;
            }
            else jumpBufferTimer = jumpBuffer;
        }

        public Projectile Shoot(int direction)
        {
            if (currentAmmo > 0)
            {
                currentAmmo--;
                Vector2 spawnPos = new Vector2(
                    position.X + (direction > 0 ? size.X : 0),
                    position.Y + size.Y / 2 - 4);
                return new Projectile(spawnPos, direction);
            }
            return null;
        }

        public void Reload() { if (currentAmmo < maxAmmo) currentAmmo = maxAmmo; }
        public void CollectBonus(Bonus bonus) => bonus.Apply(this);
        public void CollectPage() { pagesCollected++; score += 500; }
        public void AddScore(int amount) { score += amount; }

        public void Heal(int amount)
        {
            currentHP += amount;
            if (currentHP > maxHP) currentHP = maxHP;
        }

        public void AddAmmo(int amount)
        {
            currentAmmo += amount;
            if (currentAmmo > maxAmmo) currentAmmo = maxAmmo;
        }

        public void AddEffect(BonusEffect effect)
        {
            activeEffects.RemoveAll(e => e.Type == effect.Type);
            activeEffects.Add(effect);
        }

        public bool HasEffect(BonusType type) => activeEffects.Exists(e => e.Type == type);
        public bool HasDoubleJump() => HasEffect(BonusType.Energy);
        public bool HasShield() => HasEffect(BonusType.Shield);
        public float GetMoveSpeed() => HasEffect(BonusType.Coffee) ? MoveSpeed * 1.25f : MoveSpeed;

        public void Respawn(Vector2 checkpoint)
        {
            position = checkpoint;
            currentHP = maxHP;
            currentAmmo = maxAmmo;
            activeEffects.Clear();
            invincibilityTimer = 0f;
            jumpsUsed = 0;
        }

        public void SetGrounded(bool grounded)
        {
            if (isGrounded && !grounded) coyoteTimer = coyoteTime;
            isGrounded = grounded;
            if (grounded) jumpsUsed = 0;
            if (grounded && jumpBufferTimer > 0) { Jump(); jumpBufferTimer = 0; }
        }

        public override void TakeDamage(int amount)
        {
            if (isInvincible) return;
            if (HasShield())
            {
                activeEffects.RemoveAll(e => e.Type == BonusType.Shield);
                return;
            }
            currentHP -= amount;
            if (currentHP < 0) currentHP = 0;
            invincibilityTimer = invincibilityDuration;
        }

        private void EnsureFrames()
        {
            if (walkFrames != null) return;

            var idle = Graphics.SpriteLoader.Load("Player", "idle.png")
                     ?? Graphics.PixelArt.CreateBitmap(Graphics.Sprites.SashaIdle);
            var walk1 = Graphics.SpriteLoader.Load("Player", "walk1.png")
                     ?? Graphics.PixelArt.CreateBitmap(Graphics.Sprites.SashaWalk1);
            var walk2 = Graphics.SpriteLoader.Load("Player", "walk2.png")
                     ?? Graphics.PixelArt.CreateBitmap(Graphics.Sprites.SashaWalk2);
            jumpFrame = Graphics.SpriteLoader.Load("Player", "jump.png")
                     ?? Graphics.PixelArt.CreateBitmap(Graphics.Sprites.SashaJump);

            walkFrames = new System.Windows.Media.Imaging.BitmapSource[] { idle, walk1, idle, walk2 };
        }

        public System.Windows.Controls.Image GetVisual()
        {
            if (shape == null)
            {
                EnsureFrames();   // ← обязательно
                shape = new System.Windows.Controls.Image
                {
                    Width = size.X,
                    Height = size.Y,
                    Stretch = System.Windows.Media.Stretch.Fill,
                    Source = walkFrames[0],
                    RenderTransformOrigin = new System.Windows.Point(0.5, 0.5)
                };
                System.Windows.Media.RenderOptions.SetBitmapScalingMode(
                    shape, System.Windows.Media.BitmapScalingMode.NearestNeighbor);
            }
            return shape;
        }

        public override void Draw(Canvas canvas, Camera camera)
        {
            if (shape == null) return;
            if (isInvincible)
            {
                bool visible = ((int)(invincibilityTimer * 20)) % 2 == 0;
                shape.Visibility = visible ? System.Windows.Visibility.Visible
                                           : System.Windows.Visibility.Hidden;
            }
            else shape.Visibility = System.Windows.Visibility.Visible;

            Canvas.SetLeft(shape, position.X);
            Canvas.SetTop(shape, position.Y);
        }
    }
}