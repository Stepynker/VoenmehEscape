using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;
using VoenmehEscape.Bonuses;
using VoenmehEscape.Physics;
using VoenmehEscape.Serialization;
using VoenmehEscape.Traps;
using VoenmehEscape.UI;

namespace VoenmehEscape.Levels
{
    public class Level
    {
        public int Number { get; private set; }
        public string Name { get; private set; }
        public Vector2 SpawnPoint { get; private set; }
        public Vector2 ExitPoint { get; private set; }
        public float Width { get; private set; }
        public float Height { get; private set; }

        public List<Rect> Platforms { get; private set; } = new List<Rect>();
        public List<Trap> Traps { get; private set; } = new List<Trap>();
        public List<EnemyData> EnemySpawns { get; private set; } = new List<EnemyData>();
        public List<BonusData> BonusSpawns { get; private set; } = new List<BonusData>();

        public Level(int number)
        {
            Number = number;
        }

        public void Load()
        {
            Platforms.Clear();
            Traps.Clear();
            EnemySpawns.Clear();
            BonusSpawns.Clear();

            string path = System.IO.Path.Combine(Directory.GetCurrentDirectory(), "Assets", "Levels", $"level_{Number:D2}.json");

            if (!File.Exists(path))
            {
                LoadHardcoded();
                return;
            }

            try
            {
                string json = File.ReadAllText(path, System.Text.Encoding.UTF8);
                if (json.Length > 0 && json[0] == '\uFEFF') json = json.Substring(1);

                var data = JsonSerializer.Deserialize<LevelData>(json, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                if (data == null) { LoadHardcoded(); return; }

                Number = data.Number;
                Name = data.Name;
                Width = data.Width;
                Height = data.Height;
                SpawnPoint = new Vector2(data.Spawn.X, data.Spawn.Y);
                ExitPoint = new Vector2(data.Exit.X, data.Exit.Y);

                foreach (var p in data.Platforms)
                    Platforms.Add(new Rect(p.X, p.Y, p.Width, p.Height));

                foreach (var t in data.Traps)
                    Traps.Add(CreateTrap(t));

                EnemySpawns = data.Enemies;
                BonusSpawns = data.Bonuses;
            }
            catch (System.Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Ошибка JSON: " + ex.Message);
                LoadHardcoded();
            }
        }

        private Trap CreateTrap(TrapData data)
        {
            Vector2 pos = new Vector2(data.X, data.Y);
            switch (data.Type)
            {
                case "Spike":
                    return new SpikeTrap(pos, data.Width, data.Height);
                case "Saw":
                    return new SawTrap(pos, data.StartX, data.EndX, data.Speed);
                case "FallingTile":
                    return new FallingTileTrap(pos);
                case "Steam":
                    return new SteamTrap(pos);
                default:
                    return new SpikeTrap(pos, data.Width, data.Height);
            }
        }

        public List<Bonus> CreateBonuses()
        {
            var result = new List<Bonus>();
            foreach (var b in BonusSpawns)
            {
                var bonus = BonusFactory.Create(b.Type);
                if (bonus != null)
                {
                    bonus.Position = new Vector2(b.X, b.Y);
                    result.Add(bonus);
                }
            }
            return result;
        }

        private void LoadHardcoded()
        {
            Width = 5760;
            Height = 720;
            SpawnPoint = new Vector2(100, 500);
            ExitPoint = new Vector2(5500, 600);

            Platforms.Add(new Rect(0, 680, 5760, 40));
            Platforms.Add(new Rect(300, 560, 160, 24));
            Platforms.Add(new Rect(560, 480, 160, 24));
            Platforms.Add(new Rect(820, 400, 160, 24));
            Platforms.Add(new Rect(1100, 520, 200, 24));
            Platforms.Add(new Rect(1400, 440, 160, 24));
            Platforms.Add(new Rect(1700, 560, 200, 24));
            Platforms.Add(new Rect(2000, 480, 160, 24));
            Platforms.Add(new Rect(2300, 380, 200, 24));
            Platforms.Add(new Rect(2600, 500, 160, 24));
            Platforms.Add(new Rect(2900, 580, 200, 24));

            Traps.Add(new SpikeTrap(new Vector2(1000, 660), 60, 20));
            Traps.Add(new SpikeTrap(new Vector2(2200, 660), 60, 20));
            Traps.Add(new SpikeTrap(new Vector2(3700, 660), 60, 20));
        }

        public void Update(float deltaTime)
        {
            foreach (var trap in Traps)
                trap.Update(deltaTime);
        }

        public void Draw(Canvas canvas, Camera camera)
        {
            foreach (var trap in Traps)
                trap.Draw(canvas, camera);
        }
    }
}