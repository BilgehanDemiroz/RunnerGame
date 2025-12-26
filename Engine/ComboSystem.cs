using System;

namespace RunnerGame.Engine
{
    public class ComboSystem
    {
        public int CurrentCombo { get; private set; } = 0;
        public int MaxCombo { get; private set; } = 0;
        public int Multiplier { get; private set; } = 1;
        
        private double _comboTimer = 0;
        
        // Events
        public event Action<int, int>? OnComboChanged; // combo, multiplier
        public event Action<int>? OnComboBreak;
        public event Action<int>? OnMaxComboAchieved;
        
        public void AddCombo()
        {
            CurrentCombo++;
            _comboTimer = GameConfig.ComboTimeWindow;
            
            if (CurrentCombo > MaxCombo)
            {
                MaxCombo = CurrentCombo;
                OnMaxComboAchieved?.Invoke(MaxCombo);
            }
            
            UpdateMultiplier();
            OnComboChanged?.Invoke(CurrentCombo, Multiplier);
        }
        
        public void Update(double deltaTime)
        {
            if (CurrentCombo > 0)
            {
                _comboTimer -= deltaTime;
                if (_comboTimer <= 0)
                {
                    BreakCombo();
                }
            }
        }
        
        public void BreakCombo()
        {
            if (CurrentCombo > 5) // Sadece kayda değer kombolar kırıldığında bildir
            {
                OnComboBreak?.Invoke(CurrentCombo);
            }
            
            CurrentCombo = 0;
            Multiplier = 1;
            OnComboChanged?.Invoke(CurrentCombo, Multiplier);
        }
        
        public void Reset()
        {
            CurrentCombo = 0;
            MaxCombo = 0;
            Multiplier = 1;
            _comboTimer = 0;
            OnComboChanged?.Invoke(0, 1);
        }
        
        private void UpdateMultiplier()
        {
            // Her 10 komboda çarpan artar (max 5x)
            int newMultiplier = 1 + (CurrentCombo / 10);
            Multiplier = Math.Min(newMultiplier, GameConfig.ComboMultiplierMax);
        }
        
        public int GetBonusScore()
        {
            // O anki skora eklenecek bonus
            // Örnek: Combo 15 ise -> 15 * 10 * 2(mult) = 300 puan gibi
            return CurrentCombo * GameConfig.ScorePerCombo * Multiplier;
        }
    }
}
