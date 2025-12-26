using System;
using System.Collections.Generic;
using System.Linq;

namespace RunnerGame.Engine
{
    public enum ChallengeType
    {
        ScoreGoal,
        CoinCollection,
        ComboAchievement,
        SurvivalTime,
        NoHit,
        PowerUpUsage
    }
    
    public class DailyChallenge
    {
        public string Id { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public ChallengeType Type { get; set; }
        public int TargetValue { get; set; }
        public int CurrentProgress { get; set; }
        public int RewardCoins { get; set; }
        public bool IsCompleted { get; set; }
        public DateTime Date { get; set; }
        
        public double GetProgressPercentage()
        {
            return Math.Min(100, (double)CurrentProgress / TargetValue * 100);
        }
    }
    
    public class DailyChallengeSystem
    {
        private List<DailyChallenge> _challenges;
        private Random _rnd;
        
        public event Action<DailyChallenge>? OnChallengeCompleted;
        public event Action? OnAllChallengesCompleted;
        public event Action? OnChallengesUpdated;
        
        public DailyChallengeSystem()
        {
            _rnd = new Random();
            _challenges = new List<DailyChallenge>();
            GenerateDailyChallenges();
        }
        
        private void GenerateDailyChallenges()
        {
            var today = DateTime.Now.Date;
            
            // Eğer bugünün görevleri zaten varsa, yeniden oluşturma
            if (_challenges.Any() && _challenges[0].Date == today)
                return;
            
            _challenges.Clear();
            
            // Her gün 3 rastgele görev oluştur
            var seed = today.Year * 10000 + today.Month * 100 + today.Day;
            var dailyRnd = new Random(seed); // Aynı gün için aynı görevler
            
            var possibleChallenges = new List<(ChallengeType type, string title, string desc, int target, int reward)>
            {
                (ChallengeType.ScoreGoal, "Skor Hedefi", "Bu gün {0} puan kazan", dailyRnd.Next(800, 2000), 100),
                (ChallengeType.CoinCollection, "Altın Avcısı", "Bu gün {0} altın topla", dailyRnd.Next(30, 80), 75),
                (ChallengeType.ComboAchievement, "Kombo Ustası", "Bir koşuda {0} kombo yap", dailyRnd.Next(15, 40), 125),
                (ChallengeType.SurvivalTime, "Hayatta Kalma", "{0} saniye boyunca hayatta kal", dailyRnd.Next(120, 240), 150),
                (ChallengeType.NoHit, "Kusursuz Koşu", "{0} engeli hasarsız geç", dailyRnd.Next(20, 50), 200),
                (ChallengeType.PowerUpUsage, "Güç Toplayıcı", "{0} power-up topla", dailyRnd.Next(5, 15), 100)
            };
            
            // Rastgele 3 görev seç
            var shuffled = possibleChallenges.OrderBy(x => dailyRnd.Next()).Take(3).ToList();
            
            for (int i = 0; i < shuffled.Count; i++)
            {
                var (type, title, desc, target, reward) = shuffled[i];
                
                _challenges.Add(new DailyChallenge
                {
                    Id = $"daily_{i}_{today:yyyyMMdd}",
                    Title = title,
                    Description = string.Format(desc, target),
                    Type = type,
                    TargetValue = target,
                    CurrentProgress = 0,
                    RewardCoins = reward,
                    IsCompleted = false,
                    Date = today
                });
            }
        }
        
        public void UpdateProgress(ChallengeType type, int value)
        {
            foreach (var challenge in _challenges.Where(c => c.Type == type && !c.IsCompleted))
            {
                challenge.CurrentProgress = Math.Max(challenge.CurrentProgress, value);
                
                if (challenge.CurrentProgress >= challenge.TargetValue)
                {
                    CompleteChallenge(challenge);
                }
            }
            OnChallengesUpdated?.Invoke();
        }
        
        private void CompleteChallenge(DailyChallenge challenge)
        {
            challenge.IsCompleted = true;
            SaveManager.Current.TotalCoins += challenge.RewardCoins;
            SaveManager.Save();
            
            OnChallengeCompleted?.Invoke(challenge);
            OnChallengesUpdated?.Invoke();
            
            // Tüm görevler tamamlandı mı?
            if (_challenges.All(c => c.IsCompleted))
            {
                // Bonus ödül
                SaveManager.Current.TotalCoins += 250;
                SaveManager.Save();
                OnAllChallengesCompleted?.Invoke();
                OnChallengesUpdated?.Invoke();
            }
        }
        
        public List<DailyChallenge> GetTodaysChallenges()
        {
            GenerateDailyChallenges(); // Güne göre güncelle
            return new List<DailyChallenge>(_challenges);
        }
        
        public int GetCompletedCount()
        {
            return _challenges.Count(c => c.IsCompleted);
        }
        
        public int GetTotalRewardAvailable()
        {
            return _challenges.Where(c => !c.IsCompleted).Sum(c => c.RewardCoins);
        }
    }
}
