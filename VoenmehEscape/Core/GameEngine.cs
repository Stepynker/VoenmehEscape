using System.Collections.Generic;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using VoenmehEscape.Bonuses;
using VoenmehEscape.Entities;
using VoenmehEscape.Graphics;
using VoenmehEscape.Levels;
using VoenmehEscape.Managers;
using VoenmehEscape.Physics;
using VoenmehEscape.Serialization;
using VoenmehEscape.Traps;
using VoenmehEscape.UI;

namespace VoenmehEscape.Core
{
    public class GameEngine
    {
        private GameState currentState;
        private Player player;
        private Level currentLevel;
        private Camera camera;
        private RecordManager recordManager;
        private Canvas gameCanvas;
        private List<Enemy> enemies = new List<Enemy>();
        private List<Bonus> bonuses = new List<Bonus>();
        private List<Projectile> projectiles = new List<Projectile>();
        private Rect exitZone;
        private int currentLevelNumber = 1;

        // === бесконечный режим ===
        private InfiniteLevel infiniteLevel;
        private bool isInfiniteMode = false;
        private float infiniteDistance = 0f;
        private List<Rect> activePlatforms = new List<Rect>();
        private List<Trap> activeTraps = new List<Trap>();
        private int renderedPlatformCount = 0;
        private int spawnedTrapCount = 0;
        private int spawnedEnemyCount = 0;
        private int spawnedBonusCount = 0;

        public GameInputManager Input { get; set; }
        public Player Player => player;
        public GameState CurrentState => currentState;
        public int CurrentLevelNumber => currentLevelNumber;
        public bool IsInfiniteMode => isInfiniteMode;
        public float InfiniteDistance => infiniteDistance;

        public GameEngine(Canvas canvas)
        {
            gameCanvas = canvas;
            currentState = GameState.Menu;
            recordManager = new RecordManager();
        }

        public void Initialize() => LoadLevel(1);

        public void StartNewGame()
        {
            Graphics.SpriteLoader.Initialize();
            Managers.AudioManager.Initialize();
            Managers.AudioManager.PlayBgm("bgm.mp3");
            currentLevelNumber = 1;
            player = null;
            LoadLevel(1);
        }

        public void GoToMainMenu()
        {
            Managers.AudioManager.StopBgm();
            currentState = GameState.Menu;
            gameCanvas.Children.Clear();
        }

        // ============ КАМПАНИЯ ============
        public void LoadLevel(int levelNumber)
        {
            isInfiniteMode = false;
            currentLevelNumber = levelNumber;
            enemies.Clear();
            bonuses.Clear();
            projectiles.Clear();
            gameCanvas.Children.Clear();

            currentLevel = new Level(levelNumber);
            currentLevel.Load();

            if (player == null)
                player = new Player(currentLevel.SpawnPoint);
            else
            {
                player.Position = currentLevel.SpawnPoint;
                player.Velocity = new Vector2(0, 0);
            }

            camera = new Camera(player, 1280, 720);
            camera.SetLevelBounds(currentLevel.Width, currentLevel.Height);

            exitZone = new Rect(currentLevel.ExitPoint.X, currentLevel.ExitPoint.Y, 40, 80);

            // единые списки для физики/коллизий
            activePlatforms = new List<Rect>(currentLevel.Platforms);
            activeTraps = new List<Trap>(currentLevel.Traps);

            BuildLevelVisuals();
            SpawnEnemies();
            SpawnBonuses();

            gameCanvas.Children.Add(player.GetVisual());
            currentState = GameState.Playing;
        }
        private const double BG_SCALE = 1.0;

        private System.Windows.Controls.Image backgroundVisual;
        private void BuildLevelVisuals()
        {

            // === ФОН: одна картинка на экран, не скроллится ===
            var bg = new System.Windows.Controls.Image
            {
                Width = 1280,
                Height = 720,
                Stretch = System.Windows.Media.Stretch.Fill,
                Source = Textures.CreateBackground(1280, 720)
            };
            Canvas.SetLeft(bg, 0);
            Canvas.SetTop(bg, 0);
            gameCanvas.Children.Add(bg);
            backgroundVisual = bg;

            // === ПЛАТФОРМЫ ===
            foreach (var p in currentLevel.Platforms)
            {
                var plat = Textures.CreatePlatform(p.Width, p.Height);
                Canvas.SetLeft(plat, p.X);
                Canvas.SetTop(plat, p.Y);
                gameCanvas.Children.Add(plat);
            }

            // === ЛОВУШКИ ===
            foreach (var t in currentLevel.Traps)
                gameCanvas.Children.Add(t.GetVisual());

            // === ВЫХОД ===
            var exit = Graphics.SpriteLoader.CreateImage("UI", "door.png", exitZone.Width, exitZone.Height);
            if (exit == null)
                exit = Graphics.PixelArt.CreateImage(Graphics.Sprites.Door, exitZone.Width, exitZone.Height);
            Canvas.SetLeft(exit, exitZone.X);
            Canvas.SetTop(exit, exitZone.Y);
            gameCanvas.Children.Add(exit);
        }
        private void SpawnEnemies()
        {
            foreach (var data in currentLevel.EnemySpawns)
            {
                Enemy enemy = CreateEnemy(data);
                if (enemy != null) { enemies.Add(enemy); gameCanvas.Children.Add(enemy.GetVisual()); }
            }
        }

        private void SpawnBonuses()
        {
            foreach (var data in currentLevel.BonusSpawns)
            {
                var bonus = BonusFactory.Create(data.Type);
                if (bonus != null)
                {
                    bonus.Position = new Vector2(data.X, data.Y);
                    bonuses.Add(bonus);
                    gameCanvas.Children.Add(bonus.GetVisual());
                }
            }
        }

        // ============ БЕСКОНЕЧНЫЙ РЕЖИМ ============
        public void StartInfiniteMode()
        {
            isInfiniteMode = true;
            currentLevelNumber = 0;
            infiniteDistance = 0f;
            enemies.Clear();
            bonuses.Clear();
            projectiles.Clear();
            activeTraps.Clear();
            renderedPlatformCount = 0;
            spawnedTrapCount = 0;
            spawnedEnemyCount = 0;
            spawnedBonusCount = 0;
            gameCanvas.Children.Clear();
            Graphics.SpriteLoader.Initialize();
            Managers.AudioManager.Initialize();
            Managers.AudioManager.PlayBgm("bgm.mp3");
            infiniteLevel = new InfiniteLevel();

            player = new Player(new Vector2(100, 500));
            camera = new Camera(player, 1280, 720);
            camera.SetLevelBounds(infiniteLevel.TotalWidth, 1000);


            // === ФОН бесконечного режима: одна картинка на экран ===
            var bg = new System.Windows.Controls.Image
            {
                Width = 1280,
                Height = 720,
                Stretch = System.Windows.Media.Stretch.Fill,
                Source = Textures.CreateBackground(1280, 720)
            };
            Canvas.SetLeft(bg, 0);
            Canvas.SetTop(bg, 0);
            gameCanvas.Children.Add(bg);
            backgroundVisual = bg;
            gameCanvas.Children.Add(player.GetVisual());
            currentState = GameState.Playing;
        }

        private void UpdateInfinite()
        {
            infiniteDistance = player.Position.X / 10f;
            infiniteLevel.Update(player.Position.X);

            // новые платформы
            activePlatforms = infiniteLevel.GetAllPlatforms();
            while (renderedPlatformCount < activePlatforms.Count)
            {
                var p = activePlatforms[renderedPlatformCount];
                var plat = Textures.CreatePlatform(p.Width, p.Height);
                Canvas.SetLeft(plat, p.X);
                Canvas.SetTop(plat, p.Y);
                gameCanvas.Children.Add(plat);
                renderedPlatformCount++;
            }

            // новые ловушки
            var allTraps = infiniteLevel.GetAllTraps();
            while (spawnedTrapCount < allTraps.Count)
            {
                var t = CreateTrapFromData(allTraps[spawnedTrapCount]);
                activeTraps.Add(t);
                gameCanvas.Children.Add(t.GetVisual());
                spawnedTrapCount++;
            }

            // новые враги
            var allEnemies = infiniteLevel.GetAllEnemies();
            while (spawnedEnemyCount < allEnemies.Count)
            {
                var enemy = CreateEnemy(allEnemies[spawnedEnemyCount]);
                if (enemy != null) { enemies.Add(enemy); gameCanvas.Children.Add(enemy.GetVisual()); }
                spawnedEnemyCount++;
            }

            // новые бонусы
            var allBonuses = infiniteLevel.GetAllBonuses();
            while (spawnedBonusCount < allBonuses.Count)
            {
                var bonus = BonusFactory.Create(allBonuses[spawnedBonusCount].Type);
                if (bonus != null)
                {
                    bonus.Position = new Vector2(allBonuses[spawnedBonusCount].X, allBonuses[spawnedBonusCount].Y);
                    bonuses.Add(bonus);
                    gameCanvas.Children.Add(bonus.GetVisual());
                }
                spawnedBonusCount++;
            }
            camera.SetLevelBounds(infiniteLevel.TotalWidth, 1000);
        }

        private Enemy CreateEnemy(EnemyData data)
        {
            if (data.Type == "Patrol") return new PatrolEnemy(new Vector2(data.X, data.Y), data.PatrolRange, data.Speed);
            if (data.Type == "Flying") return new FlyingEnemy(new Vector2(data.X, data.Y), data.PatrolRange, data.Speed);
            if (data.Type == "Chaser") return new ChaserEnemy(new Vector2(data.X, data.Y), player, data.Speed, data.PatrolRange);
            return null;
        }

        private Trap CreateTrapFromData(TrapData data)
        {
            Vector2 pos = new Vector2(data.X, data.Y);
            switch (data.Type)
            {
                case "Spike": return new SpikeTrap(pos, data.Width, data.Height);
                case "Saw": return new SawTrap(pos, data.StartX, data.EndX, data.Speed);
                case "FallingTile": return new FallingTileTrap(pos);
                case "Steam": return new SteamTrap(pos);
                default: return new SpikeTrap(pos, data.Width, data.Height);
            }
        }

        // ============ ОБЩИЙ ЦИКЛ ============
        public void Update(float deltaTime)
        {
            if (currentState != GameState.Playing) return;

            if (isInfiniteMode) UpdateInfinite();

            int dir = 0;
            if (Input != null)
            {
                if (Input.IsKeyPressed(Key.A) || Input.IsKeyPressed(Key.Left)) dir -= 1;
                if (Input.IsKeyPressed(Key.D) || Input.IsKeyPressed(Key.Right)) dir += 1;
                if (Input.IsKeyJustPressed(Key.Space) || Input.IsKeyJustPressed(Key.W)) player.Jump();
                player.SetJumpHeld(Input.IsKeyPressed(Key.Space) || Input.IsKeyPressed(Key.W));

                if (Input.IsKeyJustPressed(Key.J) || Input.IsMouseJustPressed())
                {
                    var proj = player.Shoot(player.LookDirection);
                    if (proj != null) { projectiles.Add(proj); gameCanvas.Children.Add(proj.GetVisual()); proj.Draw(gameCanvas, camera); }
                }
                if (Input.IsKeyJustPressed(Key.R)) player.Reload();
            }
            player.SetHorizontalInput(dir);

            player.Update(deltaTime);
            CollisionDetector.MoveAndCollide(player, activePlatforms, deltaTime);

            foreach (var enemy in enemies)
            {
                if (!enemy.IsAlive) continue;
                enemy.Update(deltaTime);
                enemy.Animate(deltaTime);   // ← ДОБАВИТЬ
                if (enemy is PatrolEnemy || enemy is ChaserEnemy)
                    CollisionDetector.MoveAndCollide(enemy, activePlatforms, deltaTime);
            }

            foreach (var trap in activeTraps)
                trap.Update(deltaTime);

            CheckPlayerEnemyCollisions();
            CheckPlayerTrapCollisions();
            CheckPlayerBonusCollisions();
            UpdateProjectiles(deltaTime);

            Vector2 pp = player.Position;
            if (pp.X < 0) pp.X = 0;
            if (!isInfiniteMode && pp.X > currentLevel.Width - player.Size.X)
                pp.X = currentLevel.Width - player.Size.X;
            player.Position = pp;

            float worldHeight = isInfiniteMode ? 1000f : currentLevel.Height;
            if (player.Position.Y > worldHeight - 40) GameOver();

            if (!isInfiniteMode && player.PagesCollected >= 10)
            {
                player.AddScore(5000);
                Victory();
            }

            if (!isInfiniteMode && player.Bounds.Intersects(exitZone))
            {
                if (currentLevelNumber < 3) LoadLevel(currentLevelNumber + 1);
                else Victory();
            }

            camera.Update();
        }

        private void UpdateProjectiles(float deltaTime)
        {
            for (int i = projectiles.Count - 1; i >= 0; i--)
            {
                var proj = projectiles[i];
                proj.Update(deltaTime);
                bool hit = false;
                foreach (var enemy in enemies)
                {
                    if (enemy.IsAlive && proj.Bounds.Intersects(enemy.Bounds))
                    {
                        enemy.TakeDamage(proj.Damage);
                        hit = true;
                        if (!enemy.IsAlive) { player.AddScore(100); gameCanvas.Children.Remove(enemy.GetVisual()); }
                        break;
                    }
                }
                foreach (var p in activePlatforms)
                    if (proj.Bounds.Intersects(p)) { hit = true; break; }

                if (hit || !proj.IsActive) { proj.Destroy(gameCanvas); projectiles.RemoveAt(i); }
            }
        }

        private void CheckPlayerEnemyCollisions()
        {
            Rect pb = player.Bounds;
            foreach (var enemy in enemies)
            {
                if (!enemy.IsAlive) continue;
                if (pb.Intersects(enemy.Bounds))
                {
                    if (player.Velocity.Y > 0 && player.Position.Y + player.Size.Y < enemy.Position.Y + enemy.Size.Y / 2)
                    {
                        enemy.TakeDamage(1);
                        Vector2 vel = player.Velocity; vel.Y = -400; player.Velocity = vel;
                        if (!enemy.IsAlive) { player.AddScore(100); gameCanvas.Children.Remove(enemy.GetVisual()); }
                    }
                    else
                    {
                        player.TakeDamage(1);
                        Vector2 vel = player.Velocity; vel.Y = -350;
                        vel.X = player.Position.X < enemy.Position.X ? -300 : 300; player.Velocity = vel;
                        if (player.HP <= 0) GameOver();
                    }
                }
            }
        }

        private void CheckPlayerTrapCollisions()
        {
            Rect pb = player.Bounds;
            foreach (var trap in activeTraps)
            {
                if (pb.Intersects(trap.Bounds))
                {
                    if (trap is FallingTileTrap falling)
                        falling.Trigger();

                    if (trap is SteamTrap steam && !steam.IsSteamActive)
                        continue;

                    player.TakeDamage(trap.Damage);
                    Vector2 vel = player.Velocity; vel.Y = -400; player.Velocity = vel;
                    if (player.HP <= 0) GameOver();
                    break;
                }
            }
        }

        private void CheckPlayerBonusCollisions()
        {
            Rect pb = player.Bounds;
            foreach (var bonus in bonuses)
            {
                if (bonus.IsCollected) continue;
                if (pb.Intersects(bonus.Bounds))
                {
                    player.CollectBonus(bonus);
                    bonus.IsCollected = true;
                    gameCanvas.Children.Remove(bonus.GetVisual());
                }
            }
        }

        public void Draw()
        {
            if (currentState == GameState.Playing)
            {
                camera.Apply(gameCanvas);

                // компенсация сдвига: фон всегда на экране
                if (backgroundVisual != null)
                {
                    Canvas.SetLeft(backgroundVisual, camera.OffsetX);
                    Canvas.SetTop(backgroundVisual, camera.OffsetY);
                }

                player.Draw(gameCanvas, camera);
                foreach (var enemy in enemies) if (enemy.IsAlive) enemy.Draw(gameCanvas, camera);
                foreach (var b in bonuses) if (!b.IsCollected) b.Draw();
                foreach (var p in projectiles) if (p.IsActive) p.Draw(gameCanvas, camera);
                foreach (var t in activeTraps) t.Draw(gameCanvas, camera);
            }
        }

        public void Pause() { if (currentState == GameState.Playing) currentState = GameState.Paused; }
        public void Resume() { if (currentState == GameState.Paused) currentState = GameState.Playing; }

        public void GameOver()
        {
            if (currentState == GameState.Playing)
            {
                currentState = GameState.GameOver;
                if (isInfiniteMode)
                    recordManager.AddRecord("Александр", (int)infiniteDistance, 0);
                else
                    recordManager.AddRecord("Александр", player.Score, currentLevelNumber);
            }
        }

        public void Victory() { if (currentState == GameState.Playing) currentState = GameState.Victory; }

        public void SaveRecord(string name) => recordManager.AddRecord(name, player.Score, currentLevelNumber);
        public List<RecordData> GetTopRecords() => recordManager.GetTop10();
    }

    public enum GameState { Menu, Playing, Paused, GameOver, Victory }
}