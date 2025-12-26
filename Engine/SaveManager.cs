using System;
using System.IO;
using System.Text.Json;
using System.Collections.Generic;

namespace RunnerGame.Engine
{
    public class SaveData
    {
        public int HighScore { get; set; } = 0;
        public int TotalCoins { get; set; } = 0;
        
        // Level sistemi
        public int CurrentLevel { get; set; } = 1;
        public int UnlockedLevel { get; set; } = 1;
        
        // İstatistikler
        public int TotalGamesPlayed { get; set; } = 0;
        public int TotalDeaths { get; set; } = 0;
        public double TotalPlayTime { get; set; } = 0; // Saniye cinsinden
        public int TotalCoinsCollected { get; set; } = 0;
        public int TotalObstaclesDestroyed { get; set; } = 0;
        public int MaxCombo { get; set; } = 0;
        
        // Başarımlar
        public List<string> UnlockedAchievements { get; set; } = new List<string>();
        
        // Ayarlar
        public Difficulty GameDifficulty { get; set; } = Difficulty.Normal;
        public bool SoundEnabled { get; set; } = true;
        public bool MusicEnabled { get; set; } = true;
        public double SoundVolume { get; set; } = 0.7;
        public double MusicVolume { get; set; } = 0.5;
        
        // Günlük görevler için son giriş tarihi
        public DateTime LastPlayDate { get; set; } = DateTime.Now;
        public int DailyStreak { get; set; } = 0;
    }

    public static class SaveManager
    {
        private static string SaveFile => Path.Combine(AppContext.BaseDirectory, "savegame.json");
        public static SaveData Current { get; private set; } = new SaveData();

        public static void Load()
        {
            try
            {
                if (File.Exists(SaveFile))
                {
                    string json = File.ReadAllText(SaveFile);
                    Current = JsonSerializer.Deserialize<SaveData>(json) ?? new SaveData();
                    
                    // Günlük streak kontrolü
                    CheckDailyStreak();
                }
            }
            catch 
            {
                Current = new SaveData();
            }
        }

        public static void Save()
        {
            try
            {
                Current.LastPlayDate = DateTime.Now;
                string json = JsonSerializer.Serialize(Current, new JsonSerializerOptions 
                { 
                    WriteIndented = true 
                });
                File.WriteAllText(SaveFile, json);
            }
            catch(Exception ex)
            {
                Console.WriteLine($"Save error: {ex.Message}");
            }
        }

        public static void Reset()
        {
            Current = new SaveData();
            Save();
        }
        
        private static void CheckDailyStreak()
        {
            var daysSinceLastPlay = (DateTime.Now - Current.LastPlayDate).TotalDays;
            
            if (daysSinceLastPlay >= 1 && daysSinceLastPlay < 2)
            {
                // Bir gün geçmiş, streak devam ediyor
                Current.DailyStreak++;
            }
            else if (daysSinceLastPlay >= 2)
            {
                // İki günden fazla geçmiş, streak sıfırlandı
                Current.DailyStreak = 1;
            }
            // Aynı gün içinde ise streak değişmez
        }
        
        public static void UpdateStats(int score, int coins, int obstaclesDestroyed, int maxCombo, double playTime)
        {
            Current.TotalGamesPlayed++;
            
            if (score > Current.HighScore)
            {
                Current.HighScore = score;
            }
            
            Current.TotalCoinsCollected += coins;
            Current.TotalObstaclesDestroyed += obstaclesDestroyed;
            Current.TotalPlayTime += playTime;
            
            if (maxCombo > Current.MaxCombo)
            {
                Current.MaxCombo = maxCombo;
            }
        }
        
        public static void RecordDeath()
        {
            Current.TotalDeaths++;
        }
        
        public static string GetFormattedPlayTime()
        {
            var ts = TimeSpan.FromSeconds(Current.TotalPlayTime);
            return $"{(int)ts.TotalHours:D2}:{ts.Minutes:D2}:{ts.Seconds:D2}";
        }
    }
}
