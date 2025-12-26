namespace RunnerGame.Engine
{
    public static class GameConfig
    {
        // Fizik Ayarları (Daha kolay kontrol için yumuşatıldı)
        public const double Gravity = 1800.0; // Daha az yerçekimi (daha süzülen zıplama)
        public const double JumpStrength = -850.0; // Buna uygun zıplama gücü
        public const double GroundLevel = 350.0;
        
        // Oyun Hızı (Daha yavaş başlangıç)
        public const double StartSpeed = 250.0; // 300'den 250'ye düşürüldü
        public const double MaxSpeed = 1000.0; // Max hız düşürüldü
        public const double SpeedIncrement = 10.0; // Hızlanma yavaşlatıldı
        
        // Spawn Ayarları
        public const double MinSpawnTime = 1.0; // Engeller arası mesafe arttı
        public const double MaxSpawnTime = 2.5;
        
        // Toplama Kolaylığı
        public const double BaseCollectionRadius = 150.0; // Altın çekim mesafesi
        
        // Combo Sistemi
        public const double ComboTimeWindow = 2.0; // Combo için geçen süre
        public const int ComboMultiplierMax = 5; // Maksimum combo çarpanı

        // Kontrol Hissi (oynanabilirlik)
        public const double CoyoteTime = 0.10;     // Zeminden ayrıldıktan sonra kısa süre zıplamaya izin ver
        public const double JumpBufferTime = 0.12; // Yere inmeden hemen önce basılan zıplamayı kuyrukla
        
        // Power-Up Süreleri
        public const double ShieldDuration = 8.0;
        public const double MagnetDuration = 8.0;
        public const double InvincibilityDuration = 5.0;
        public const double SlowMotionDuration = 4.0;
        
        // Particle Ayarları
        public const int MaxParticles = 500;
        public const double ParticleLifetime = 1.5;
        
        // Kamera Shake
        public const double ShakeIntensity = 8.0;
        public const double ShakeDuration = 0.3;
        
        // Skor Çarpanları
        public const int ScorePerDistance = 1;
        public const int ScorePerCoin = 5;
        public const int ScorePerObstacleDestroyed = 10;
        public const int ScorePerCombo = 25;
    }
    
    public enum Difficulty
    {
        Easy,
        Normal,
        Hard,
        Extreme,
        Nightmare
    }
    
    public static class DifficultySettings
    {
        public static double GetSpeedMultiplier(Difficulty diff)
        {
            return diff switch
            {
                Difficulty.Easy => 0.7,
                Difficulty.Normal => 1.0,
                Difficulty.Hard => 1.3,
                Difficulty.Extreme => 1.6,
                Difficulty.Nightmare => 2.0,
                _ => 1.0
            };
        }
        
        public static double GetSpawnMultiplier(Difficulty diff)
        {
            return diff switch
            {
                Difficulty.Easy => 0.7,
                Difficulty.Normal => 1.0,
                Difficulty.Hard => 1.4,
                Difficulty.Extreme => 1.8,
                Difficulty.Nightmare => 2.2,
                _ => 1.0
            };
        }
    }
}
