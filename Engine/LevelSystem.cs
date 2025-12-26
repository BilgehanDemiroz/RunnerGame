using System;
using System.Collections.Generic;

namespace RunnerGame.Engine
{
    public class LevelData
    {
        public int LevelNumber { get; set; }
        public string Name { get; set; }
        public int ScoreTarget { get; set; }
        public int CoinsTarget { get; set; }
        public double SpeedMultiplier { get; set; }
        public double SpawnRateMultiplier { get; set; }
        public string Description { get; set; }
        public bool IsUnlocked { get; set; }
        public bool IsCompleted { get; set; }
        
        public LevelData(int level, string name, int scoreTarget, int coinsTarget, 
                        double speedMult, double spawnMult, string desc)
        {
            LevelNumber = level;
            Name = name;
            ScoreTarget = scoreTarget;
            CoinsTarget = coinsTarget;
            SpeedMultiplier = speedMult;
            SpawnRateMultiplier = spawnMult;
            Description = desc;
            IsUnlocked = level == 1; // İlk level açık
            IsCompleted = false;
        }
    }

    public class LevelSystem
    {
        private List<LevelData> _levels = new();
        public LevelData CurrentLevel { get; private set; } = null!;
        
        public event Action<LevelData>? OnLevelCompleted;
        public event Action<LevelData>? OnLevelChanged;
        public event Action<int, int>? OnProgressChanged; // current score, target score
        
        public LevelSystem()
        {
            InitializeLevels();
            LoadProgress();
        }
        
        private void InitializeLevels()
        {
            _levels = new List<LevelData>
            {
                new LevelData(1, "Şehir Merkezi", 500, 20, 1.0, 1.0, 
                    "Yolculuğunuzu başlatın!"),
                
                new LevelData(2, "Hızlı Cadde", 1000, 40, 1.15, 1.1, 
                    "Hız artıyor, dikkatli ol!"),
                
                new LevelData(3, "Tehlikeli Bölge", 1500, 60, 1.3, 1.25, 
                    "Engeller çoğaldı!"),
                
                new LevelData(4, "Gece Kaçışı", 2000, 80, 1.45, 1.4, 
                    "Karanlıkta hayatta kal!"),
                
                new LevelData(5, "Neon Fırtınası", 2500, 100, 1.6, 1.6, 
                    "Maksimum hız ve kaos!"),
                
                new LevelData(6, "Uzay Yolu", 3000, 120, 1.75, 1.75, 
                    "Sınırları aş!"),
                
                new LevelData(7, "Zaman Tüneli", 3500, 150, 1.9, 1.9, 
                    "Zamanla yarış!"),
                
                new LevelData(8, "Siber Labirent", 4000, 180, 2.0, 2.0, 
                    "Karmaşık engeller!"),
                
                new LevelData(9, "Işık Hızı", 4500, 210, 2.15, 2.15, 
                    "İnanılmaz hız!"),
                
                new LevelData(10, "Sonsuz Yol", 5000, 250, 2.3, 2.3, 
                    "Son meydan okuma!")
            };
            
            CurrentLevel = _levels[0];
        }
        
        public void LoadProgress()
        {
            // SaveManager'dan level verilerini yükle
            if (SaveManager.Current.UnlockedLevel > 1)
            {
                for (int i = 0; i < SaveManager.Current.UnlockedLevel && i < _levels.Count; i++)
                {
                    _levels[i].IsUnlocked = true;
                    if (i < SaveManager.Current.UnlockedLevel - 1)
                    {
                        _levels[i].IsCompleted = true;
                    }
                }
            }
            
            // Mevcut level'ı ayarla
            int currentLevelIndex = Math.Min(SaveManager.Current.CurrentLevel - 1, _levels.Count - 1);
            CurrentLevel = _levels[Math.Max(0, currentLevelIndex)];
        }
        
        public void SaveProgress()
        {
            SaveManager.Current.CurrentLevel = CurrentLevel.LevelNumber;
            
            // Açık olan en yüksek level'ı bul
            int maxUnlocked = 1;
            foreach (var level in _levels)
            {
                if (level.IsUnlocked && level.LevelNumber > maxUnlocked)
                {
                    maxUnlocked = level.LevelNumber;
                }
            }
            SaveManager.Current.UnlockedLevel = maxUnlocked;
            SaveManager.Save();
        }
        
        public void SetLevel(int levelNumber)
        {
            if (levelNumber >= 1 && levelNumber <= _levels.Count)
            {
                var level = _levels[levelNumber - 1];
                if (level.IsUnlocked)
                {
                    CurrentLevel = level;
                    OnLevelChanged?.Invoke(CurrentLevel);
                }
            }
        }
        
        public void CheckLevelCompletion(int currentScore, int currentCoins)
        {
            if (CurrentLevel.IsCompleted) return;
            
            OnProgressChanged?.Invoke(currentScore, CurrentLevel.ScoreTarget);
            
            bool scoreReached = currentScore >= CurrentLevel.ScoreTarget;
            bool coinsReached = currentCoins >= CurrentLevel.CoinsTarget;
            
            if (scoreReached && coinsReached)
            {
                CompleteLevelWithReward();
            }
        }
        
        private void CompleteLevelWithReward()
        {
            CurrentLevel.IsCompleted = true;
            
            // Coin bonusu ver
            int bonus = CurrentLevel.LevelNumber * 10;
            SaveManager.Current.TotalCoins += bonus;
            
            // Sonraki level'ı aç
            if (CurrentLevel.LevelNumber < _levels.Count)
            {
                _levels[CurrentLevel.LevelNumber].IsUnlocked = true;
            }
            
            SaveProgress();
            OnLevelCompleted?.Invoke(CurrentLevel);
        }
        
        public bool HasNextLevel()
        {
            return CurrentLevel.LevelNumber < _levels.Count;
        }
        
        public void GoToNextLevel()
        {
            if (HasNextLevel())
            {
                CurrentLevel = _levels[CurrentLevel.LevelNumber];
                OnLevelChanged?.Invoke(CurrentLevel);
            }
        }
        
        public List<LevelData> GetAllLevels()
        {
            return new List<LevelData>(_levels);
        }
        
        public double GetCurrentSpeedMultiplier()
        {
            return CurrentLevel.SpeedMultiplier;
        }
        
        public double GetCurrentSpawnMultiplier()
        {
            return CurrentLevel.SpawnRateMultiplier;
        }
    }
}
