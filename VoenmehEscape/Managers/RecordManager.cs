using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using VoenmehEscape.Serialization;

namespace VoenmehEscape.Managers
{
    public class RecordManager
    {
        private List<RecordData> records = new List<RecordData>();
        private string filePath;

        public RecordManager()
        {
            filePath = System.IO.Path.Combine(Directory.GetCurrentDirectory(), "records.json");
            Load();
        }

        public void AddRecord(string playerName, int score, int level)
        {
            records.Add(new RecordData
            {
                PlayerName = playerName,
                Score = score,
                Level = level,
                Date = DateTime.Now
            });
            Save();
        }

        public List<RecordData> GetTop10()
        {
            records.Sort((a, b) => b.Score.CompareTo(a.Score));
            return records.Count > 10 ? records.GetRange(0, 10) : records;
        }

        public void Save()
        {
            try
            {
                var json = JsonSerializer.Serialize(records,
                    new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(filePath, json);
            }
            catch (Exception ex) { System.Diagnostics.Debug.WriteLine("Save error: " + ex.Message); }
        }

        public void Load()
        {
            try
            {
                if (File.Exists(filePath))
                {
                    string json = File.ReadAllText(filePath);
                    if (json.Length > 0 && json[0] == '\uFEFF') json = json.Substring(1);
                    records = JsonSerializer.Deserialize<List<RecordData>>(json) ?? new List<RecordData>();
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Load error: " + ex.Message);
                records = new List<RecordData>();
            }
        }
    }
}