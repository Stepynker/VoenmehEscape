using System;
using System.Collections.Generic;
using VoenmehEscape.Serialization;

namespace VoenmehEscape.Levels
{
    public class ChunkTemplate
    {
        public string Name { get; set; }
        public int Difficulty { get; set; }
        public List<PlatformData> Platforms { get; set; } = new List<PlatformData>();
        public List<EnemyData> Enemies { get; set; } = new List<EnemyData>();
        public List<BonusData> Bonuses { get; set; } = new List<BonusData>();
        public List<TrapData> Traps { get; set; } = new List<TrapData>();
    }

    public static class ChunkTemplates
    {
        public const float ChunkWidth = 1200f;
        public const float ChunkHeight = 1000f;
        public const float FloorY = 680f;

        public static ChunkTemplate Create(int difficulty, Random rng)
        {
            switch (difficulty)
            {
                case 1: return CreateEasy(rng);
                case 2: return CreateMedium(rng);
                case 3: return CreateHard(rng);
                case 4: return CreateVertical(rng);
                case 5: return CreateTrap(rng);
                default: return CreateEasy(rng);
            }
        }

        private static ChunkTemplate CreateEasy(Random rng)
        {
            return new ChunkTemplate
            {
                Name = "Easy",
                Difficulty = 1,
                Platforms = new List<PlatformData>
                {
                    new PlatformData { X = 0f, Y = FloorY, Width = ChunkWidth, Height = 40f },
                    new PlatformData { X = 200f, Y = 560f, Width = 160f, Height = 24f },
                    new PlatformData { X = 700f, Y = 500f, Width = 160f, Height = 24f }
                },
                Enemies = new List<EnemyData>
                {
                    new EnemyData { Type = "Patrol", X = 400f, Y = 640f, PatrolRange = 150f, Speed = 80f }
                },
                Bonuses = new List<BonusData>
                {
                    new BonusData { Type = RandomBonus(rng), X = 750f, Y = 476f }
                },
                Traps = new List<TrapData>()
            };
        }

        private static ChunkTemplate CreateMedium(Random rng)
        {
            return new ChunkTemplate
            {
                Name = "Medium",
                Difficulty = 2,
                Platforms = new List<PlatformData>
                {
                    new PlatformData { X = 0f, Y = FloorY, Width = 500f, Height = 40f },
                    new PlatformData { X = 650f, Y = FloorY, Width = 550f, Height = 40f },
                    new PlatformData { X = 150f, Y = 540f, Width = 140f, Height = 24f },
                    new PlatformData { X = 450f, Y = 460f, Width = 140f, Height = 24f },
                    new PlatformData { X = 800f, Y = 520f, Width = 140f, Height = 24f }
                },
                Enemies = new List<EnemyData>
                {
                    new EnemyData { Type = "Patrol", X = 300f, Y = 640f, PatrolRange = 120f, Speed = 90f },
                    new EnemyData { Type = "Flying", X = 600f, Y = 300f, PatrolRange = 100f, Speed = 2f }
                },
                Bonuses = new List<BonusData>
                {
                    new BonusData { Type = RandomBonus(rng), X = 480f, Y = 436f }
                },
                Traps = new List<TrapData>
                {
                    new TrapData { Type = "Spike", X = 550f, Y = 660f, Width = 60f, Height = 20f }
                }
            };
        }

        private static ChunkTemplate CreateHard(Random rng)
        {
            return new ChunkTemplate
            {
                Name = "Hard",
                Difficulty = 3,
                Platforms = new List<PlatformData>
                {
                    new PlatformData { X = 0f, Y = FloorY, Width = 350f, Height = 40f },
                    new PlatformData { X = 500f, Y = FloorY, Width = 300f, Height = 40f },
                    new PlatformData { X = 950f, Y = FloorY, Width = 250f, Height = 40f },
                    new PlatformData { X = 100f, Y = 540f, Width = 140f, Height = 24f },
                    new PlatformData { X = 400f, Y = 460f, Width = 140f, Height = 24f },
                    new PlatformData { X = 700f, Y = 540f, Width = 140f, Height = 24f },
                    new PlatformData { X = 1000f, Y = 460f, Width = 140f, Height = 24f }
                },
                Enemies = new List<EnemyData>
                {
                    new EnemyData { Type = "Patrol", X = 200f, Y = 640f, PatrolRange = 100f, Speed = 100f },
                    new EnemyData { Type = "Chaser", X = 700f, Y = 640f, PatrolRange = 200f, Speed = 130f }
                },
                Bonuses = new List<BonusData>
                {
                    new BonusData { Type = RandomBonus(rng), X = 430f, Y = 436f }
                },
                Traps = new List<TrapData>
                {
                    new TrapData { Type = "Spike", X = 400f, Y = 660f, Width = 60f, Height = 20f },
                    new TrapData { Type = "Spike", X = 850f, Y = 660f, Width = 60f, Height = 20f }
                }
            };
        }

        private static ChunkTemplate CreateVertical(Random rng)
        {
            return new ChunkTemplate
            {
                Name = "Vertical",
                Difficulty = 4,
                Platforms = new List<PlatformData>
                {
                    new PlatformData { X = 0f, Y = FloorY, Width = 200f, Height = 40f },
                    new PlatformData { X = 1000f, Y = FloorY, Width = 200f, Height = 40f },
                    new PlatformData { X = 100f, Y = 560f, Width = 140f, Height = 24f },
                    new PlatformData { X = 300f, Y = 460f, Width = 140f, Height = 24f },
                    new PlatformData { X = 500f, Y = 380f, Width = 140f, Height = 24f },
                    new PlatformData { X = 700f, Y = 460f, Width = 140f, Height = 24f },
                    new PlatformData { X = 900f, Y = 560f, Width = 140f, Height = 24f }
                },
                Enemies = new List<EnemyData>
                {
                    new EnemyData { Type = "Flying", X = 500f, Y = 280f, PatrolRange = 120f, Speed = 2.5f }
                },
                Bonuses = new List<BonusData>
                {
                    new BonusData { Type = RandomBonus(rng), X = 530f, Y = 356f }
                },
                Traps = new List<TrapData>()
            };
        }

        private static ChunkTemplate CreateTrap(Random rng)
        {
            return new ChunkTemplate
            {
                Name = "Trap",
                Difficulty = 5,
                Platforms = new List<PlatformData>
                {
                    new PlatformData { X = 0f, Y = FloorY, Width = ChunkWidth, Height = 40f },
                    new PlatformData { X = 300f, Y = 540f, Width = 140f, Height = 24f },
                    new PlatformData { X = 800f, Y = 540f, Width = 140f, Height = 24f }
                },
                Enemies = new List<EnemyData>
                {
                    new EnemyData { Type = "Patrol", X = 600f, Y = 640f, PatrolRange = 200f, Speed = 110f }
                },
                Bonuses = new List<BonusData>
                {
                    new BonusData { Type = RandomBonus(rng), X = 850f, Y = 516f }
                },
                Traps = new List<TrapData>
                {
                    new TrapData { Type = "Spike", X = 200f, Y = 660f, Width = 60f, Height = 20f },
                    new TrapData { Type = "Spike", X = 500f, Y = 660f, Width = 80f, Height = 20f },
                    new TrapData { Type = "Saw", X = 700f, Y = 640f, StartX = 650f, EndX = 850f, Speed = 120f },
                    new TrapData { Type = "Spike", X = 1000f, Y = 660f, Width = 60f, Height = 20f }
                }
            };
        }

        private static string RandomBonus(Random rng)
        {
            string[] bonuses = { "Health", "Ink", "Page", "Coffee", "Energy", "Shield" };
            return bonuses[rng.Next(bonuses.Length)];
        }
    }
}