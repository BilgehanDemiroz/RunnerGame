using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Threading;
using RunnerGame.Engine;
using System;

namespace RunnerGame
{
    public partial class MainWindow : Window
    {
        private GameEngine? _engine;
        
        // UI Elements
        private TextBlock? _scoreText;
        private TextBlock? _coinText;
        private TextBlock? _highScoreText;
        private TextBlock? _levelText;
        private TextBlock? _levelNameText;
        private TextBlock? _progressText;
        private TextBlock? _comboText;
        private TextBlock? _powerUpText;
        private TextBlock? _messageText;
        
        private Border? _gameOverScreen;
        private Border? _startScreen;
        private Border? _levelCompleteScreen;
        private Border? _pauseScreen;
        private Border? _comboIndicator;
        private Border? _settingsScreen;
        
        private Button? _settingsButton;
        private Button? _resetSaveButton;
        private Button? _settingsCloseButton;
        private ComboBox? _difficultyCombo;
        private CheckBox? _soundEnabledCheck;
        private Slider? _soundVolumeSlider;
        private TextBlock? _soundVolumeText;
        
        private TextBlock? _daily1Text;
        private TextBlock? _daily2Text;
        private TextBlock? _daily3Text;
        private TextBlock? _dailyGO1Text;
        private TextBlock? _dailyGO2Text;
        private TextBlock? _dailyGO3Text;
        
        // Start Screen
        private TextBlock? _startLevelText;
        private TextBlock? _startLevelDesc;
        private TextBlock? _startScoreTarget;
        private TextBlock? _startCoinTarget;
        
        // Level Complete
        private TextBlock? _completedLevelText;
        private TextBlock? _finalScoreText;
        private TextBlock? _finalCoinsText;
        private TextBlock? _bonusText;
        private TextBlock? _nextLevelPrompt;
        
        // Stats Screen
        private TextBlock? _totalGamesText;
        private TextBlock? _totalPlayTimeText;
        private TextBlock? _achievementProgressText;
        
        private DispatcherTimer? _messageTimer;

        public MainWindow()
        {
            InitializeComponent();
            _messageTimer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(3) };
            _messageTimer.Tick += (s, e) => {
                if (_messageText != null) _messageText.IsVisible = false;
                _messageTimer?.Stop();
            };
        }

        protected override void OnLoaded(RoutedEventArgs e)
        {
            base.OnLoaded(e);
            
            InitializeUIElements();
            InitializeGameEngine();
            
            this.KeyDown += OnKeyDown;
            _engine?.Start();
            this.Focus();
        }
        
        private void InitializeUIElements()
        {
            // Main UI
            _scoreText = this.FindControl<TextBlock>("ScoreText");
            _coinText = this.FindControl<TextBlock>("CoinText");
            _highScoreText = this.FindControl<TextBlock>("HighScoreText");
            _levelText = this.FindControl<TextBlock>("LevelText");
            _levelNameText = this.FindControl<TextBlock>("LevelNameText");
            _progressText = this.FindControl<TextBlock>("ProgressText");
            _comboText = this.FindControl<TextBlock>("ComboText");
            _powerUpText = this.FindControl<TextBlock>("PowerUpText");
            _messageText = this.FindControl<TextBlock>("MessageText");
            _comboIndicator = this.FindControl<Border>("ComboIndicator");
            
            // Screens
            _gameOverScreen = this.FindControl<Border>("GameOverScreen");
            _startScreen = this.FindControl<Border>("StartScreen");
            _levelCompleteScreen = this.FindControl<Border>("LevelCompleteScreen");
            _pauseScreen = this.FindControl<Border>("PauseScreen");
            _settingsScreen = this.FindControl<Border>("SettingsScreen");
            
            // Settings controls
            _settingsButton = this.FindControl<Button>("SettingsButton");
            _resetSaveButton = this.FindControl<Button>("ResetSaveButton");
            _settingsCloseButton = this.FindControl<Button>("SettingsCloseButton");
            _difficultyCombo = this.FindControl<ComboBox>("DifficultyCombo");
            _soundEnabledCheck = this.FindControl<CheckBox>("SoundEnabledCheck");
            _soundVolumeSlider = this.FindControl<Slider>("SoundVolumeSlider");
            _soundVolumeText = this.FindControl<TextBlock>("SoundVolumeText");
            
            // Daily text blocks
            _daily1Text = this.FindControl<TextBlock>("Daily1Text");
            _daily2Text = this.FindControl<TextBlock>("Daily2Text");
            _daily3Text = this.FindControl<TextBlock>("Daily3Text");
            _dailyGO1Text = this.FindControl<TextBlock>("DailyGO1Text");
            _dailyGO2Text = this.FindControl<TextBlock>("DailyGO2Text");
            _dailyGO3Text = this.FindControl<TextBlock>("DailyGO3Text");
            
            // Start Screen
            _startLevelText = this.FindControl<TextBlock>("StartLevelText");
            _startLevelDesc = this.FindControl<TextBlock>("StartLevelDesc");
            _startScoreTarget = this.FindControl<TextBlock>("StartScoreTarget");
            _startCoinTarget = this.FindControl<TextBlock>("StartCoinTarget");
            
            // Level Complete
            _completedLevelText = this.FindControl<TextBlock>("CompletedLevelText");
            _finalScoreText = this.FindControl<TextBlock>("FinalScoreText");
            _finalCoinsText = this.FindControl<TextBlock>("FinalCoinsText");
            _bonusText = this.FindControl<TextBlock>("BonusText");
            _nextLevelPrompt = this.FindControl<TextBlock>("NextLevelPrompt");
            
            // Stats
            _totalGamesText = this.FindControl<TextBlock>("TotalGamesText");
            _totalPlayTimeText = this.FindControl<TextBlock>("TotalPlayTimeText");
            _achievementProgressText = this.FindControl<TextBlock>("AchievementProgressText");
        }
        
        private void InitializeGameEngine()
        {
            var canvas = this.FindControl<Canvas>("GameCanvas");
            if (canvas == null) return;

            _engine = new GameEngine(canvas);
            
            // Event subscriptions
            _engine.OnStatsChanged += UpdateStats;
            _engine.OnHighScoreChanged += UpdateHighScore;
            _engine.OnLevelChanged += UpdateLevelUI;
            _engine.OnLevelProgressChanged += UpdateProgress;
            _engine.OnComboUpdate += UpdateCombo;
            _engine.OnPowerUpTimeUpdate += UpdatePowerUpTimer;
            _engine.OnGameMessage += ShowMessage;
            _engine.OnAchievementUnlocked += ShowAchievement;
            _engine.OnDailyChallengesUpdated += RefreshDailyChallenges;
            
            _engine.OnGameStart += () => {
                if (_startScreen != null) _startScreen.IsVisible = false;
                if (_levelCompleteScreen != null) _levelCompleteScreen.IsVisible = false;
                if (_pauseScreen != null) _pauseScreen.IsVisible = false;
                if (_settingsScreen != null) _settingsScreen.IsVisible = false;
            };

            _engine.OnGameOver += () => {
                if (_gameOverScreen != null) _gameOverScreen.IsVisible = true;
                UpdateGameOverStats();
                RefreshDailyChallenges();
            };
            
            _engine.OnLevelComplete += ShowLevelComplete;
            
            _engine.OnGameRestart += () => {
                if (_gameOverScreen != null) _gameOverScreen.IsVisible = false;
                if (_startScreen != null) _startScreen.IsVisible = false;
                if (_levelCompleteScreen != null) _levelCompleteScreen.IsVisible = false;
                if (_pauseScreen != null) _pauseScreen.IsVisible = false;
                if (_settingsScreen != null) _settingsScreen.IsVisible = false;
            };
            
            HookSettingsUi();
            LoadSettingsToUi();
            RefreshDailyChallenges();
        }

        private void OnKeyDown(object? sender, KeyEventArgs e)
        {
            // Ayarlar açıksa ESC ile kapat
            if (_settingsScreen != null && _settingsScreen.IsVisible && e.Key == Key.Escape)
            {
                _settingsScreen.IsVisible = false;
                return;
            }

            _engine?.HandleInput(e.Key);

            // Menüde ayarlar toggle (mouse kullanmadan da ulaşılabilsin)
            if (_engine != null && _engine.State == GameState.Menu && e.Key == Key.O)
            {
                ToggleSettings();
            }
        }

        private void HookSettingsUi()
        {
            if (_settingsButton != null)
            {
                _settingsButton.Click += (_, _) => ToggleSettings();
            }
            if (_settingsCloseButton != null)
            {
                _settingsCloseButton.Click += (_, _) => { if (_settingsScreen != null) _settingsScreen.IsVisible = false; };
            }
            if (_resetSaveButton != null)
            {
                _resetSaveButton.Click += (_, _) =>
                {
                    SaveManager.Reset();
                    LoadSettingsToUi();
                    RefreshDailyChallenges();
                    ShowMessage("Kayıt sıfırlandı.");
                };
            }

            if (_difficultyCombo != null)
            {
                _difficultyCombo.SelectionChanged += (_, _) => SaveSettingsFromUi();
            }
            if (_soundEnabledCheck != null)
            {
                _soundEnabledCheck.IsCheckedChanged += (_, _) => SaveSettingsFromUi();
            }
            if (_soundVolumeSlider != null)
            {
                _soundVolumeSlider.PropertyChanged += (_, args) =>
                {
                    if (args.Property.Name == "Value")
                    {
                        UpdateSoundVolumeText();
                        SaveSettingsFromUi();
                    }
                };
            }
        }

        private void ToggleSettings()
        {
            if (_settingsScreen == null) return;
            _settingsScreen.IsVisible = !_settingsScreen.IsVisible;
            if (_settingsScreen.IsVisible)
            {
                LoadSettingsToUi();
            }
        }

        private void LoadSettingsToUi()
        {
            if (_difficultyCombo != null)
            {
                _difficultyCombo.SelectedIndex = (int)SaveManager.Current.GameDifficulty;
            }
            if (_soundEnabledCheck != null)
            {
                _soundEnabledCheck.IsChecked = SaveManager.Current.SoundEnabled;
            }
            if (_soundVolumeSlider != null)
            {
                _soundVolumeSlider.Value = SaveManager.Current.SoundVolume;
            }
            UpdateSoundVolumeText();
        }

        private void SaveSettingsFromUi()
        {
            if (_engine == null) return;

            if (_difficultyCombo != null && _difficultyCombo.SelectedIndex >= 0)
            {
                SaveManager.Current.GameDifficulty = (Difficulty)_difficultyCombo.SelectedIndex;
                _engine.SetDifficulty(SaveManager.Current.GameDifficulty);
            }
            if (_soundEnabledCheck != null && _soundEnabledCheck.IsChecked.HasValue)
            {
                SaveManager.Current.SoundEnabled = _soundEnabledCheck.IsChecked.Value;
            }
            if (_soundVolumeSlider != null)
            {
                SaveManager.Current.SoundVolume = _soundVolumeSlider.Value;
            }
            SaveManager.Save();
        }

        private void UpdateSoundVolumeText()
        {
            if (_soundVolumeText == null || _soundVolumeSlider == null) return;
            _soundVolumeText.Text = $"{(int)Math.Round(_soundVolumeSlider.Value * 100)}%";
        }

        private void RefreshDailyChallenges()
        {
            if (_engine == null) return;
            var list = _engine.GetDailyChallengeSystem().GetTodaysChallenges();
            SetDailyText(_daily1Text, list, 0);
            SetDailyText(_daily2Text, list, 1);
            SetDailyText(_daily3Text, list, 2);
            SetDailyText(_dailyGO1Text, list, 0);
            SetDailyText(_dailyGO2Text, list, 1);
            SetDailyText(_dailyGO3Text, list, 2);
        }

        private static void SetDailyText(TextBlock? tb, System.Collections.Generic.List<DailyChallenge> list, int idx)
        {
            if (tb == null) return;
            if (idx < 0 || idx >= list.Count) { tb.Text = "-"; return; }

            var c = list[idx];
            string status = c.IsCompleted ? "✅" : "⬜";
            tb.Text = $"{status} {c.Description} ({c.CurrentProgress}/{c.TargetValue}) +{c.RewardCoins}💰";
        }
        
        private void UpdateStats(int score, int coins)
        {
            if (_scoreText != null) _scoreText.Text = $"SKOR: {score:N0}";
            if (_coinText != null) _coinText.Text = $"💰 {coins:N0} (Toplam {SaveManager.Current.TotalCoins:N0})";
        }
        
        private void UpdateHighScore(int highScore)
        {
            if (_highScoreText != null) 
                _highScoreText.Text = $"EN YÜKSEK SKOR: {highScore:N0}";
        }
        
        private void UpdateLevelUI(LevelData level)
        {
            if (_levelText != null) _levelText.Text = $"LEVEL {level.LevelNumber}";
            if (_levelNameText != null) _levelNameText.Text = level.Name;
            if (_progressText != null) 
                _progressText.Text = $"Hedef: {level.ScoreTarget:N0}";
            
            // Start screen güncelle
            if (_startLevelText != null) 
                _startLevelText.Text = $"LEVEL {level.LevelNumber}: {level.Name}";
            if (_startLevelDesc != null) 
                _startLevelDesc.Text = level.Description;
            if (_startScoreTarget != null) 
                _startScoreTarget.Text = level.ScoreTarget.ToString("N0");
            if (_startCoinTarget != null) 
                _startCoinTarget.Text = level.CoinsTarget.ToString("N0");
        }
        
        private void UpdateProgress(int current, int target)
        {
            if (_progressText != null)
            {
                double percentage = (double)current / target * 100;
                _progressText.Text = $"İlerleme: {current:N0}/{target:N0} ({percentage:F0}%)";
            }
        }
        
        private void UpdateCombo(int combo, int multiplier)
        {
            if (_comboText != null && _comboIndicator != null)
            {
                if (combo > 0)
                {
                    _comboText.Text = $"COMBO x{combo}";
                    if (multiplier > 1)
                    {
                        _comboText.Text += $" (Çarpan: x{multiplier})";
                    }
                    _comboIndicator.IsVisible = true;
                }
                else
                {
                    _comboIndicator.IsVisible = false;
                }
            }
        }
        
        private void UpdatePowerUpTimer(double timeRemaining)
        {
            if (_powerUpText != null)
            {
                if (timeRemaining > 0)
                {
                    _powerUpText.Text = $"⚡ {timeRemaining:F1}s";
                    _powerUpText.IsVisible = true;
                }
                else
                {
                    _powerUpText.IsVisible = false;
                }
            }
        }
        
        private void ShowMessage(string message)
        {
            if (_messageText != null)
            {
                _messageText.Text = message;
                _messageText.IsVisible = true;
                _messageTimer?.Stop();
                _messageTimer?.Start();
            }
        }
        
        private void ShowAchievement(Achievement ach)
        {
            ShowMessage($"🏆 {ach.Name} - +{ach.RewardCoins} Altın!");
        }
        
        private void ShowLevelComplete(LevelData level)
        {
            if (_levelCompleteScreen == null) return;
            
            if (_completedLevelText != null)
                _completedLevelText.Text = $"LEVEL {level.LevelNumber}: {level.Name}";
            
            if (_finalScoreText != null && _scoreText != null)
            {
                var scoreStr = _scoreText.Text?.Replace("SKOR: ", "").Replace(",", "") ?? "0";
                _finalScoreText.Text = scoreStr;
            }
            
            if (_finalCoinsText != null)
            {
                _finalCoinsText.Text = SaveManager.Current.TotalCoins.ToString("N0");
            }
            
            if (_bonusText != null)
            {
                int bonus = level.LevelNumber * 10;
                _bonusText.Text = $"+{bonus} Altın";
            }
            
            var levelSystem = _engine?.GetLevelSystem();
            if (_nextLevelPrompt != null && levelSystem != null)
            {
                if (levelSystem.HasNextLevel())
                {
                    _nextLevelPrompt.Text = "SONRAKI LEVEL İÇİN [SPACE] BASIN";
                }
                else
                {
                    _nextLevelPrompt.Text = "🎉 TÜM LEVELLERİ TAMAMLADINIZ! TEBRİKLER! 🎉";
                }
            }
            
            _levelCompleteScreen.IsVisible = true;
        }
        
        private void UpdateGameOverStats()
        {
            if (_totalGamesText != null)
            {
                _totalGamesText.Text = $"Toplam Oyun: {SaveManager.Current.TotalGamesPlayed}";
            }
            
            if (_totalPlayTimeText != null)
            {
                _totalPlayTimeText.Text = $"Toplam Süre: {SaveManager.GetFormattedPlayTime()}";
            }
            
            if (_achievementProgressText != null && _engine != null)
            {
                var achSystem = _engine.GetAchievementSystem();
                _achievementProgressText.Text = $"Başarımlar: {achSystem.GetUnlockedCount()}/{achSystem.GetTotalCount()} ({achSystem.GetCompletionPercentage():F0}%)";
            }
        }
    }
}
