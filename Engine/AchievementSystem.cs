using System;
using System.Collections.Generic;
using System.Linq;

namespace RunnerGame.Engine
{
    public enum AchievementType
    {
        Score,
        Coins,
        Distance,
        Combo,
        Level,
        Special
    }

    public class Achievement
    {
        public string Id { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public AchievementType Type { get; set; }
        public int TargetValue { get; set; }
        public int RewardCoins { get; set; }
        public bool IsUnlocked { get; set; }
    }

    public class AchievementSystem
    {
        private List<Achievement> _achievements;
        public event Action<Achievement>? OnAchievementUnlocked;

        public AchievementSystem()
        {
            _achievements = new List<Achievement>();
            InitializeAchievements();
            LoadProgress();
        }

        private void InitializeAchievements()
        {
            _achievements = new List<Achievement>
            {
                // Skor Başarımları
                new Achievement { Id = "score_1000", Name = "İlk Adım", Description = "1,000 Puan Yap", Type = AchievementType.Score, TargetValue = 1000, RewardCoins = 50 },
                new Achievement { Id = "score_5000", Name = "Yükselen Yıldız", Description = "5,000 Puan Yap", Type = AchievementType.Score, TargetValue = 5000, RewardCoins = 100 },
                new Achievement { Id = "score_10000", Name = "Efsane", Description = "10,000 Puan Yap", Type = AchievementType.Score, TargetValue = 10000, RewardCoins = 250 },
                
                // Coin Başarımları
                new Achievement { Id = "coin_100", Name = "Altın Avcısı", Description = "Toplam 100 Coin Topla", Type = AchievementType.Coins, TargetValue = 100, RewardCoins = 50 },
                new Achievement { Id = "coin_500", Name = "Hazineci", Description = "Toplam 500 Coin Topla", Type = AchievementType.Coins, TargetValue = 500, RewardCoins = 150 },
                
                // Combo Başarımları
                new Achievement { Id = "combo_10", Name = "Combo Başlangıcı", Description = "10x Combo Yap", Type = AchievementType.Combo, TargetValue = 10, RewardCoins = 25 },
                new Achievement { Id = "combo_25", Name = "Combo Ustası", Description = "25x Combo Yap", Type = AchievementType.Combo, TargetValue = 25, RewardCoins = 75 },
                new Achievement { Id = "combo_50", Name = "Kombo Tanrısı", Description = "50x Combo Yap", Type = AchievementType.Combo, TargetValue = 50, RewardCoins = 200 },
                
                // Level Başarımları
                new Achievement { Id = "level_2", Name = "Şehirden Çıkış", Description = "Level 2'ye Ulaş", Type = AchievementType.Level, TargetValue = 2, RewardCoins = 50 },
                new Achievement { Id = "level_5", Name = "Neon Fırtınası", Description = "Level 5'e Ulaş", Type = AchievementType.Level, TargetValue = 5, RewardCoins = 150 },
                new Achievement { Id = "level_10", Name = "Sonsuzluk", Description = "Son Level'a Ulaş", Type = AchievementType.Level, TargetValue = 10, RewardCoins = 500 },
                
                // Özel Başarımlar (Special tipler elle tetiklenir)
                new Achievement { Id = "speed_demon", Name = "Hız Şeytanı", Description = "Maksimum hızda 30 saniye kal", Type = AchievementType.Special, TargetValue = 1, RewardCoins = 100 },
                new Achievement { Id = "survivor", Name = "Hayatta Kalan", Description = "5 Dakika boyunca ölme", Type = AchievementType.Special, TargetValue = 1, RewardCoins = 150 },
                new Achievement { Id = "coin_master", Name = "Coin Uzmanı", Description = "Tek koşuda 100 coin topla", Type = AchievementType.Special, TargetValue = 1, RewardCoins = 100 },
                new Achievement { Id = "shield_master", Name = "Kalkan Ustası", Description = "Kalkanla 10 engel yok et", Type = AchievementType.Special, TargetValue = 1, RewardCoins = 100 }
            };
        }

        private void LoadProgress()
        {
            var saved = SaveManager.Current.UnlockedAchievements;
            foreach (var ach in _achievements)
            {
                if (saved.Contains(ach.Id))
                {
                    ach.IsUnlocked = true;
                }
            }
        }

        public void CheckAchievement(AchievementType type, int currentValue)
        {
            foreach (var ach in _achievements)
            {
                if (!ach.IsUnlocked && ach.Type == type && currentValue >= ach.TargetValue)
                {
                    Unlock(ach);
                }
            }
        }

        public void CheckSpecialAchievement(string id)
        {
            var ach = _achievements.FirstOrDefault(a => a.Id == id);
            if (ach != null && !ach.IsUnlocked)
            {
                Unlock(ach);
            }
        }

        private void Unlock(Achievement ach)
        {
            ach.IsUnlocked = true;
            SaveManager.Current.UnlockedAchievements.Add(ach.Id);
            SaveManager.Current.TotalCoins += ach.RewardCoins;
            SaveManager.Save();
            
            OnAchievementUnlocked?.Invoke(ach);
        }
        
        public int GetUnlockedCount()
        {
            return _achievements.Count(a => a.IsUnlocked);
        }
        
        public int GetTotalCount()
        {
            return _achievements.Count;
        }
        
        public double GetCompletionPercentage()
        {
            return (double)GetUnlockedCount() / GetTotalCount() * 100;
        }
    }
}
