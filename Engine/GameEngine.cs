using Avalonia.Controls;
using Avalonia.Threading;
using RunnerGame.Entities;
using Avalonia.Input;
using System;
using System.Collections.Generic;
using Avalonia.Media;
using Avalonia;
using System.Diagnostics;

namespace RunnerGame.Engine
{
    public enum GameState
    {
        Menu,
        Playing,
        GameOver,
        LevelComplete,
        Paused
    }

    public class GameEngine
    {
        private Canvas _gameCanvas;
        private DispatcherTimer _timer;
        private Stopwatch _stopwatch;
        private Player _player;
        private BackgroundManager _bgManager;
        private ParticleSystem _particleSystem;
        private LevelSystem _levelSystem;
        private ComboSystem _comboSystem;
        private CameraSystem _cameraSystem;
        private AchievementSystem _achievementSystem;
        private DailyChallengeSystem _dailyChallengeSystem;
        private Random _rnd;
        
        private List<Obstacle> _obstacles;
        private List<Coin> _coins;
        private List<PowerUp> _powerUps;
        
        private double _gameSpeed = GameConfig.StartSpeed;
        private double _baseSpeed = GameConfig.StartSpeed;
        private double _spawnTimer = 0;
        private double _totalDistance = 0;
        private int _levelStartCoins = 0;
        private double _gameTime = 0;
        private double _maxSpeedTimer = 0;
        private int _shieldDestroyCount = 0;
        private int _lastScore = 0;
        private int _obstaclesPassedThisRun = 0;
        private int _powerUpsCollectedThisRun = 0;
        
        public GameState State { get; private set; } = GameState.Menu;
        private Difficulty _currentDifficulty;
        
        // UI Events
        public Action<int, int>? OnStatsChanged;
        public Action<int>? OnHighScoreChanged;
        public Action? OnGameStart;
        public Action? OnGameOver;
        public Action? OnGameRestart;
        public Action<LevelData>? OnLevelComplete;
        public Action<LevelData>? OnLevelChanged;
        public Action<int, int>? OnLevelProgressChanged;
        public Action<int, int>? OnComboUpdate; // combo, multiplier
        public Action<Achievement>? OnAchievementUnlocked;
        public Action<double>? OnPowerUpTimeUpdate; // remaining time
        public Action<string>? OnGameMessage; // özel mesajlar için
        public Action? OnDailyChallengesUpdated;

        public GameEngine(Canvas canvas)
        {
            _gameCanvas = canvas;
            _obstacles = new List<Obstacle>();
            _coins = new List<Coin>();
            _powerUps = new List<PowerUp>();
            _rnd = new Random();
            _stopwatch = new Stopwatch();
            
            SaveManager.Load();
            _currentDifficulty = SaveManager.Current.GameDifficulty;
            
            _levelSystem = new LevelSystem();
            _levelSystem.OnLevelCompleted += HandleLevelCompleted;
            _levelSystem.OnLevelChanged += HandleLevelChanged;
            _levelSystem.OnProgressChanged += (cur, tar) => OnLevelProgressChanged?.Invoke(cur, tar);
            
            _comboSystem = new ComboSystem();
            _comboSystem.OnComboChanged += (combo, mult) => OnComboUpdate?.Invoke(combo, mult);
            _comboSystem.OnComboBreak += (combo) => OnGameMessage?.Invoke($"Combo kırıldı! x{combo}");
            _comboSystem.OnMaxComboAchieved += (combo) => OnGameMessage?.Invoke($"Yeni rekor combo! x{combo}");
            
            _achievementSystem = new AchievementSystem();
            _achievementSystem.OnAchievementUnlocked += (ach) => {
                OnAchievementUnlocked?.Invoke(ach);
                OnGameMessage?.Invoke($"Başarım açıldı: {ach.Name}!");
            };

            _dailyChallengeSystem = new DailyChallengeSystem();
            _dailyChallengeSystem.OnChallengeCompleted += (c) => OnGameMessage?.Invoke($"📅 Görev tamamlandı: {c.Title} (+{c.RewardCoins}💰)");
            _dailyChallengeSystem.OnAllChallengesCompleted += () => OnGameMessage?.Invoke("🎉 Bugünün tüm görevleri tamamlandı! +250💰");
            _dailyChallengeSystem.OnChallengesUpdated += () => OnDailyChallengesUpdated?.Invoke();
            
            _bgManager = new BackgroundManager(_gameCanvas);
            _particleSystem = new ParticleSystem(_gameCanvas);
            _cameraSystem = new CameraSystem(_gameCanvas);
            
            _player = new Player(100, GameConfig.GroundLevel);
            _gameCanvas.Children.Add(_player.Visual);
            
            _timer = new DispatcherTimer();
            // UI thread üzerinde çok sık tick CPU'yu yükseltebilir; 60fps hedefi yeterli
            _timer.Interval = TimeSpan.FromMilliseconds(16);
            _timer.Tick += GameLoop;
        }
        
        public void Start()
        {
            State = GameState.Menu;
            _timer.Start();
            _stopwatch.Start();
            OnLevelChanged?.Invoke(_levelSystem.CurrentLevel);
        }

        public void HandleInput(Key key)
        {
             if (State == GameState.Menu)
             {
                 if (key == Key.Space) StartGame();
             }
             else if (State == GameState.Playing)
             {
                 if (key == Key.Space || key == Key.Up || key == Key.W)
                 {
                     _player.Jump();
                     SoundManager.Play(SoundManager.SndJump);
                 }
                 else if (key == Key.Down || key == Key.S)
                 {
                     _player.Slide();
                 }
                 else if (key == Key.P || key == Key.Escape) PauseGame();
             }
             else if (State == GameState.Paused)
             {
                 if (key == Key.P || key == Key.Escape) ResumeGame();
             }
             else if (State == GameState.GameOver)
             {
                 if (key == Key.R) ResetGame();
             }
             else if (State == GameState.LevelComplete)
             {
                 if (key == Key.Space)
                 {
                     if (_levelSystem.HasNextLevel())
                     {
                         _levelSystem.GoToNextLevel();
                         ResetGame();
                     }
                     else
                     {
                         ResetToMenu();
                     }
                 }
             }
        }
        
        private void StartGame()
        {
            State = GameState.Playing;
            _levelStartCoins = SaveManager.Current.TotalCoins;
            _gameTime = 0;
            _maxSpeedTimer = 0;
            _shieldDestroyCount = 0;
            _obstaclesPassedThisRun = 0;
            _powerUpsCollectedThisRun = 0;
            _stopwatch.Restart();
            OnGameStart?.Invoke();
            OnDailyChallengesUpdated?.Invoke();
        }
        
        private void PauseGame()
        {
            State = GameState.Paused;
            _stopwatch.Stop();
        }
        
        private void ResumeGame()
        {
            State = GameState.Playing;
            _stopwatch.Start();
        }

        private void GameLoop(object? sender, EventArgs e)
        {
            double deltaTime = _stopwatch.Elapsed.TotalSeconds;
            _stopwatch.Restart();
            
            if (deltaTime > 0.1) deltaTime = 0.1;
            
            if (State == GameState.Paused) return;

            if (State == GameState.Playing)
            {
                _gameTime += deltaTime;
                
                // Slow motion etkisi
                if (_player.IsSlowMotion)
                {
                    deltaTime *= 0.5;
                }
                
                _player.Update(deltaTime);
                _bgManager.Update(_gameSpeed, deltaTime);
                _particleSystem.Update(deltaTime);
                _cameraSystem.Update(deltaTime);
                _comboSystem.Update(deltaTime);

                // Güçlendirme görsel feedback'leri
                if (_player.IsSpeedBoost)
                {
                    _particleSystem.SpawnTrail(_player.X + _player.Width * 0.2, _player.Y + _player.Height * 0.7, Colors.OrangeRed, 10);
                }
                else if (_player.IsInvincible)
                {
                    _particleSystem.SpawnSparkle(_player.X + _player.Width * 0.5, _player.Y + _player.Height * 0.3, 1);
                }

                HandleSpawning(deltaTime);
                UpdateObstacles(deltaTime);
                UpdateCoins(deltaTime);
                UpdatePowerUps(deltaTime);
                
                // Hız hesaplamaları
                _totalDistance += _gameSpeed * deltaTime;
                
                double difficultyMult = DifficultySettings.GetSpeedMultiplier(_currentDifficulty);
                double levelMult = _levelSystem.GetCurrentSpeedMultiplier();
                double maxSpeed = GameConfig.MaxSpeed * difficultyMult * levelMult;
                
                // Speed boost varsa
                if (_player.IsSpeedBoost)
                {
                    _baseSpeed = Math.Min(_baseSpeed + GameConfig.SpeedIncrement * 2 * deltaTime, maxSpeed * 1.3);
                }
                else if (_baseSpeed < maxSpeed)
                {
                    _baseSpeed += GameConfig.SpeedIncrement * deltaTime;
                }
                
                _gameSpeed = _baseSpeed;
                
                // Max speed tracking (achievement için)
                if (_gameSpeed >= maxSpeed * 0.95)
                {
                    _maxSpeedTimer += deltaTime;
                    if (_maxSpeedTimer >= 30)
                    {
                        _achievementSystem.CheckSpecialAchievement("speed_demon");
                    }
                }
                else
                {
                    _maxSpeedTimer = 0;
                }
                
                // Power-up timer UI güncellemesi (süresi bitince UI'nın kapanması için her tick bildir)
                OnPowerUpTimeUpdate?.Invoke(Math.Max(0, _player.GetPowerUpTimeRemaining()));
                
                // Survivor achievement
                if (_gameTime >= 300)
                {
                    _achievementSystem.CheckSpecialAchievement("survivor");
                }
                
                UpdateUI();
                CheckLevelProgress();

                // Günlük görev progres güncelle (run-temelli)
                _dailyChallengeSystem.UpdateProgress(ChallengeType.ScoreGoal, _lastScore);
                _dailyChallengeSystem.UpdateProgress(ChallengeType.CoinCollection, _player.CoinsCollectedThisRun);
                _dailyChallengeSystem.UpdateProgress(ChallengeType.ComboAchievement, _comboSystem.MaxCombo);
                _dailyChallengeSystem.UpdateProgress(ChallengeType.SurvivalTime, (int)_gameTime);
                _dailyChallengeSystem.UpdateProgress(ChallengeType.PowerUpUsage, _powerUpsCollectedThisRun);
                _dailyChallengeSystem.UpdateProgress(ChallengeType.NoHit, _obstaclesPassedThisRun);
            }
        }

        private void HandleSpawning(double deltaTime)
        {
            _spawnTimer += deltaTime;
            
            double speedRatio = (_gameSpeed - GameConfig.StartSpeed) / (GameConfig.MaxSpeed - GameConfig.StartSpeed);
            speedRatio = Math.Clamp(speedRatio, 0, 1);
            
            double spawnMultiplier = _levelSystem.GetCurrentSpawnMultiplier() * 
                                    DifficultySettings.GetSpawnMultiplier(_currentDifficulty);
            double currentSpawnThreshold = (GameConfig.MaxSpawnTime - (speedRatio * (GameConfig.MaxSpawnTime - GameConfig.MinSpawnTime))) / spawnMultiplier;

            if (_spawnTimer > currentSpawnThreshold)
            {
                _spawnTimer = 0;
                
                int roll = _rnd.Next(100);
                if (roll < 3) SpawnPowerUp();
                else if (roll < 45) SpawnCoinGroup();
                
                SpawnObstacle();
            }
        }

        private void SpawnObstacle()
        {
            ObstacleType type = _rnd.Next(10) > 7 ? ObstacleType.Flying : ObstacleType.Ground;
            var obs = new Obstacle(900, GameConfig.GroundLevel, _gameSpeed, type);
            _obstacles.Add(obs);
            _gameCanvas.Children.Add(obs.Visual);
        }
        
        private void SpawnCoinGroup()
        {
            int count = _rnd.Next(3, 7);
            double startX = 900 + _rnd.Next(100);
            
            int pattern = _rnd.Next(3);
            for(int i=0; i<count; i++)
            {
                double x = startX + (i * 40);
                double y = pattern switch
                {
                    0 => GameConfig.GroundLevel - 30,
                    1 => GameConfig.GroundLevel - 150,
                    _ => GameConfig.GroundLevel - 90 + Math.Sin(i) * 30
                };
                
                var coin = new Coin(x, y);
                _coins.Add(coin);
                _gameCanvas.Children.Add(coin.Visual);
            }
        }
        
        private void SpawnPowerUp()
        {
            PowerUpType[] types = { PowerUpType.Shield, PowerUpType.Magnet, PowerUpType.Invincibility, 
                                   PowerUpType.SlowMotion, PowerUpType.DoubleCoins, PowerUpType.SpeedBoost };
            PowerUpType type = types[_rnd.Next(types.Length)];
            var p = new PowerUp(900 + _rnd.Next(200), GameConfig.GroundLevel - 100, type);
            _powerUps.Add(p);
            _gameCanvas.Children.Add(p.Visual);
        }

        private void UpdateObstacles(double deltaTime)
        {
            for (int i = _obstacles.Count - 1; i >= 0; i--)
            {
                var obs = _obstacles[i];
                obs.Update(_gameSpeed, deltaTime);
                
                // Oyuncunun çarpışma alanını küçültüyoruz (-10)
                // Böylece engellere teğet geçmek mümkün olacak.
                if (CheckCollision(_player.GetBounds().Inflate(-10), obs.GetBounds()))
                {
                    if (_player.IsShieldActive || _player.IsInvincible)
                    {
                        _player.HitObstacle();
                        _shieldDestroyCount++;
                        _comboSystem.AddCombo();
                        SoundManager.Play(SoundManager.SndHit);
                        _particleSystem.SpawnExplosion(obs.X, obs.Y, Colors.Cyan, 30);
                        _cameraSystem.Shake();
                        
                        if (_shieldDestroyCount >= 10)
                        {
                            _achievementSystem.CheckSpecialAchievement("shield_master");
                        }
                        
                        _gameCanvas.Children.Remove(obs.Visual);
                        _obstacles.RemoveAt(i);
                        continue;
                    }
                    else
                    {
                         GameOver();
                         return;
                    }
                }
                
                if (!obs.IsActive)
                {
                    // Oyuncu çarpmadan geçti -> "no hit" için say
                    _obstaclesPassedThisRun++;
                    _gameCanvas.Children.Remove(obs.Visual);
                    _obstacles.RemoveAt(i);
                }
            }
        }
        
        private void UpdateCoins(double deltaTime)
        {
             for (int i = _coins.Count - 1; i >= 0; i--)
            {
                var c = _coins[i];
                
                // --- PASİF MIKNATIS MANTIĞI ---
                // Oyuncu altına yakınsa, altın oyuncuya doğru çekilir (Power-up olmasa bile)
                double distX = _player.X - c.X;
                double distY = (_player.Y + _player.Height/2) - c.Y;
                double distance = Math.Sqrt(distX*distX + distY*distY);
                
                bool isMagnetActive = _player.IsMagnetActive;
                double attractionRadius = isMagnetActive ? 600 : 150; // Normalde 150px, Magnet ile 600px
                
                if (!c.IsCollected && distance < attractionRadius)
                {
                    if (distance < 0.0001) distance = 0.0001;
                    double pullSpeed = isMagnetActive ? 800 : 200;
                    c.X += (distX / distance) * pullSpeed * deltaTime;
                    c.Y += (distY / distance) * pullSpeed * deltaTime;
                }
                else
                {
                    // Normal akış (sadece X ekseninde)
                    c.Update(_gameSpeed, _player.X, _player.Y, false, deltaTime);
                }
                
                // Çarpışma Kontrolü (Daha geniş alan - Inflate 10)
                if (!c.IsCollected && CheckCollision(_player.GetBounds().Inflate(10), c.GetBounds()))
                {
                    c.IsCollected = true;
                    
                    int coinValue = _player.IsDoubleCoins ? 2 : 1;
                    SaveManager.Current.TotalCoins += coinValue;
                    _player.CollectCoin(coinValue);
                    _comboSystem.AddCombo();
                    
                    SoundManager.Play(SoundManager.SndCoin);
                    _particleSystem.SpawnExplosion(c.X, c.Y, Colors.Gold, 8);
                    
                    if (_player.CoinsCollectedThisRun >= 100)
                    {
                        _achievementSystem.CheckSpecialAchievement("coin_master");
                    }
                    
                    _gameCanvas.Children.Remove(c.Visual);
                    _coins.RemoveAt(i);
                }
                else if (c.X < -50)
                {
                     _gameCanvas.Children.Remove(c.Visual);
                    _coins.RemoveAt(i);
                }
            }
        }
        
        private void UpdatePowerUps(double deltaTime)
        {
             for (int i = _powerUps.Count - 1; i >= 0; i--)
            {
                var p = _powerUps[i];
                p.Update(_gameSpeed, deltaTime);
                
                // Power-up toplamak için alanı çok genişlettim (Inflate 20)
                // Oyuncu hafifçe ıskalasa bile toplamış sayılacak.
                if (!p.IsCollected && CheckCollision(_player.GetBounds().Inflate(20), p.GetBounds()))
                {
                    p.IsCollected = true;
                    _powerUpsCollectedThisRun++;
                    SoundManager.Play(SoundManager.SndPowerUp);
                    
                    switch(p.Type)
                    {
                        case PowerUpType.Shield: _player.ActivateShield(); break;
                        case PowerUpType.Magnet: _player.ActivateMagnet(); break;
                        case PowerUpType.Invincibility: _player.ActivateInvincibility(); break;
                        case PowerUpType.SlowMotion: _player.ActivateSlowMotion(); break;
                        case PowerUpType.DoubleCoins: _player.ActivateDoubleCoins(); break;
                        case PowerUpType.SpeedBoost: _player.ActivateSpeedBoost(); break;
                    }
                    
                    _particleSystem.SpawnExplosion(p.X, p.Y, Colors.White, 20);
                    _cameraSystem.FlashEffect(0.5);
                    
                    _gameCanvas.Children.Remove(p.Visual);
                    _powerUps.RemoveAt(i);
                }
                else if (p.X < -50)
                {
                     _gameCanvas.Children.Remove(p.Visual);
                    _powerUps.RemoveAt(i);
                }
            }
        }

        private bool CheckCollision(Rect r1, Rect r2)
        {
            r1 = r1.Inflate(-5); 
            r2 = r2.Inflate(-5);
            return r1.Intersects(r2);
        }

        private void UpdateUI()
        {
            int currentScore = GetCurrentScore();
            _lastScore = currentScore;
            // UI'da "bu koşu coin" göstermek daha anlaşılır; toplam coin yine UI'dan gösterilebilir
            OnStatsChanged?.Invoke(currentScore, _player.CoinsCollectedThisRun);
        }
        
        private void CheckLevelProgress()
        {
            int currentScore = GetCurrentScore();
            int levelCoins = SaveManager.Current.TotalCoins - _levelStartCoins;
            _levelSystem.CheckLevelCompletion(currentScore, levelCoins);
        }
        
        private int GetCurrentScore()
        {
            int distanceScore = (int)(_totalDistance / 100) * GameConfig.ScorePerDistance;
            int coinScore = _player.CoinsCollectedThisRun * GameConfig.ScorePerCoin;
            int obstacleScore = _player.ObstaclesDestroyed * GameConfig.ScorePerObstacleDestroyed;
            int comboBonus = _comboSystem.GetBonusScore();
            return distanceScore + coinScore + obstacleScore + comboBonus;
        }

        private void HandleLevelCompleted(LevelData level)
        {
            State = GameState.LevelComplete;
            
            // Achievements kontrol
            _achievementSystem.CheckAchievement(AchievementType.Level, level.LevelNumber);
            
            OnLevelComplete?.Invoke(level);
        }
        
        private void HandleLevelChanged(LevelData level)
        {
            OnLevelChanged?.Invoke(level);
        }

        private void GameOver()
        {
            State = GameState.GameOver;
            SoundManager.Play(SoundManager.SndGameOver);
            _cameraSystem.Shake(15, 0.5);
            _comboSystem.BreakCombo();
            
            int currentScore = GetCurrentScore();
            
            // İstatistikleri kaydet
            SaveManager.UpdateStats(
                currentScore, 
                _player.CoinsCollectedThisRun,
                _player.ObstaclesDestroyed,
                _comboSystem.MaxCombo,
                _gameTime
            );
            SaveManager.RecordDeath();
            
            if (currentScore > SaveManager.Current.HighScore)
            {
                SaveManager.Current.HighScore = currentScore;
            }
            
            // Achievements kontrol
            _achievementSystem.CheckAchievement(AchievementType.Score, currentScore);
            _achievementSystem.CheckAchievement(AchievementType.Coins, SaveManager.Current.TotalCoins);
            _achievementSystem.CheckAchievement(AchievementType.Combo, _comboSystem.MaxCombo);
            
            SaveManager.Save();
            
            OnHighScoreChanged?.Invoke(SaveManager.Current.HighScore);
            OnGameOver?.Invoke();
            OnDailyChallengesUpdated?.Invoke();
        }
        
        private void ResetGame()
        {
            State = GameState.Playing;
            _totalDistance = 0;
            _gameSpeed = GameConfig.StartSpeed;
            _baseSpeed = GameConfig.StartSpeed;
            _spawnTimer = 0;
            _levelStartCoins = SaveManager.Current.TotalCoins;
            _gameTime = 0;
            _maxSpeedTimer = 0;
            _shieldDestroyCount = 0;
            _obstaclesPassedThisRun = 0;
            _powerUpsCollectedThisRun = 0;
            
            _particleSystem.Clear();
            foreach(var o in _obstacles) _gameCanvas.Children.Remove(o.Visual); _obstacles.Clear();
            foreach(var c in _coins) _gameCanvas.Children.Remove(c.Visual); _coins.Clear();
            foreach(var p in _powerUps) _gameCanvas.Children.Remove(p.Visual); _powerUps.Clear();
            
            _player.Reset();
            _comboSystem.Reset();
            _cameraSystem.ResetZoom();
            _stopwatch.Restart();
            
            OnGameRestart?.Invoke();
            UpdateUI();
            OnDailyChallengesUpdated?.Invoke();
        }
        
        private void ResetToMenu()
        {
            State = GameState.Menu;
            ResetGame();
        }
        
        public LevelSystem GetLevelSystem() => _levelSystem;
        public ComboSystem GetComboSystem() => _comboSystem;
        public AchievementSystem GetAchievementSystem() => _achievementSystem;
        public DailyChallengeSystem GetDailyChallengeSystem() => _dailyChallengeSystem;
        public void SetDifficulty(Difficulty diff) => _currentDifficulty = diff;
    }
}
