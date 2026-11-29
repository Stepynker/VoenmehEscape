using System.Collections.Generic;

namespace VoenmehEscape.Serialization
{
    public class LevelData
    {
        public int Number { get; set; }
        public string Name { get; set; }
        public float Width { get; set; }
        public float Height { get; set; }
        public Vector2Data Spawn { get; set; }
        public Vector2Data Exit { get; set; }
        public List<PlatformData> Platforms { get; set; } = new List<PlatformData>();
        public List<EnemyData> Enemies { get; set; } = new List<EnemyData>();
        public List<BonusData> Bonuses { get; set; } = new List<BonusData>();
        public List<TrapData> Traps { get; set; } = new List<TrapData>();
    }

    public class Vector2Data
    {
        public float X { get; set; }
        public float Y { get; set; }
    }

    public class PlatformData
    {
        public float X { get; set; }
        public float Y { get; set; }
        public float Width { get; set; }
        public float Height { get; set; }
    }

    public class EnemyData
    {
        public string Type { get; set; }
        public float X { get; set; }
        public float Y { get; set; }
        public float PatrolRange { get; set; }
        public float Speed { get; set; }
    }

    public class BonusData
    {
        public string Type { get; set; }
        public float X { get; set; }
        public float Y { get; set; }
    }

    public class TrapData
    {
        public string Type { get; set; }
        public float X { get; set; }
        public float Y { get; set; }
        public float Width { get; set; }
        public float Height { get; set; }
        public float StartX { get; set; }
        public float EndX { get; set; }
        public float Speed { get; set; }
    }
}