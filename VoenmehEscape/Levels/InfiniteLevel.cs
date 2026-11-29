using System;
using System.Collections.Generic;
using VoenmehEscape.Physics;
using VoenmehEscape.Serialization;
namespace VoenmehEscape.Levels
{
    public class InfiniteLevel
    {
        private List<ChunkTemplate> chunks = new List<ChunkTemplate>();
        private float nextChunkX = 0;
        private int chunksGenerated = 0;
        private Random rng = new Random();
        private int currentDifficulty = 1;
        public float TotalWidth => nextChunkX;
        public int ChunksGenerated => chunksGenerated;

        public InfiniteLevel()
        {
            // Генерируем стартовые 3 чанка
            for (int i = 0; i < 3; i++)
                GenerateNextChunk();
        }

        private void GenerateNextChunk()
        {
            // Каждые 5 чанков повышаем сложность
            if (chunksGenerated > 0 && chunksGenerated % 5 == 0)
                currentDifficulty = Math.Min(currentDifficulty + 1, 5);

            // Выбираем шаблон: чаще лёгкие на старте, сложнее потом
            int difficulty = ChooseDifficulty();
            var chunk = ChunkTemplates.Create(difficulty, rng);

            // Сдвигаем все координаты чанка на nextChunkX
            foreach (var p in chunk.Platforms) p.X += nextChunkX;
            foreach (var e in chunk.Enemies) e.X += nextChunkX;
            foreach (var b in chunk.Bonuses) b.X += nextChunkX;
            foreach (var t in chunk.Traps)
            {
                t.X += nextChunkX;
                if (t.StartX > 0) t.StartX += nextChunkX;
                if (t.EndX > 0) t.EndX += nextChunkX;
            }

            chunks.Add(chunk);
            nextChunkX += ChunkTemplates.ChunkWidth;
            chunksGenerated++;
        }

        private int ChooseDifficulty()
        {
            // Вероятности зависят от текущей сложности
            int roll = rng.Next(100);
            if (currentDifficulty == 1)
                return roll < 70 ? 1 : 2;
            else if (currentDifficulty == 2)
                return roll < 40 ? 1 : roll < 80 ? 2 : 3;
            else if (currentDifficulty == 3)
                return roll < 20 ? 1 : roll < 50 ? 2 : roll < 80 ? 3 : 4;
            else
                return roll < 10 ? 2 : roll < 30 ? 3 : roll < 60 ? 4 : 5;
        }

        // Вызывается каждый кадр: если игрок близко к правому краю — генерируем новый чанк
        public void Update(float playerX)
        {
            float triggerX = nextChunkX - ChunkTemplates.ChunkWidth * 2;
            if (playerX > triggerX)
                GenerateNextChunk();
        }

        // Удаляет чанки позади игрока (оптимизация)
        public void Cleanup(float playerX)
        {
            float removeThreshold = playerX - ChunkTemplates.ChunkWidth * 2;
            chunks.RemoveAll(c =>
            {
                float chunkRight = 0;
                foreach (var p in c.Platforms)
                    chunkRight = Math.Max(chunkRight, p.X + p.Width);
                return chunkRight < removeThreshold;
            });
        }

        // Возвращает все платформы текущих чанков
        public List<Rect> GetAllPlatforms()
        {
            var result = new List<Rect>();
            foreach (var c in chunks)
                foreach (var p in c.Platforms)
                    result.Add(new Rect(p.X, p.Y, p.Width, p.Height));
            return result;
        }

        public List<EnemyData> GetAllEnemies()
        {
            var result = new List<EnemyData>();
            foreach (var c in chunks)
                result.AddRange(c.Enemies);
            return result;
        }

        public List<BonusData> GetAllBonuses()
        {
            var result = new List<BonusData>();
            foreach (var c in chunks)
                result.AddRange(c.Bonuses);
            return result;
        }

        public List<TrapData> GetAllTraps()
        {
            var result = new List<TrapData>();
            foreach (var c in chunks)
                result.AddRange(c.Traps);
            return result;
        }
    }
}