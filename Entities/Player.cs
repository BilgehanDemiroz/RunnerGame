using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Controls.Shapes;
using RunnerGame.Engine;
using System;
using System.Collections.Generic;
using Avalonia.Media.Imaging;

namespace RunnerGame.Entities
{
    public class Player
    {
        public Panel Visual { get; private set; } = null!;
        private Canvas _container; // Karakterin kendisi (dönme ve ölçekleme için)
        private Canvas _effectsContainer;
        private Image? _spriteImage;
        private bool _useSprite = false;
        private Bitmap?[] _runFrames = Array.Empty<Bitmap?>();
        private Bitmap? _idleFrame;
        private Bitmap? _jumpFrame;
        
        // Robot Parçaları
        private Border? _body;
        private Border? _head;
        private Border? _eye;
        private Border? _jetpack;
        private Border? _legL;
        private Border? _legR;
        
        // Transformlar
        private RotateTransform _bodyRotation;
        private RotateTransform? _legLRotation;
        private RotateTransform? _legRRotation;
        private ScaleTransform _bodyScale;

        // Fizik ve Durum
        public double X { get; set; }
        public double Y { get; set; }
        public double Width { get; private set; } = 50; 
        public double Height { get; private set; } = 70;
        
        public double VelocityY { get; private set; } = 0;
        public bool IsJumping { get; private set; } = false;
        private int _jumpCount = 0;
        private const int MaxJumps = 2;
        private double _groundY;

        public bool IsSliding { get; private set; } = false;
        private double _slideTimer = 0;
        private const double SlideDuration = 0.8;
        private double _originalHeight;
        private readonly double _slideHitboxHeight = 40;
        
        // Oynanabilirlik: jump buffer + coyote time
        private double _coyoteTimer = 0;
        private double _jumpBufferTimer = 0;
        
        // Animasyon Değişkenleri
        private double _runCycle = 0;
        private double _targetRotation = 0;
        private double _spriteAnimTimer = 0;
        
        // Stats ve PowerUp
        public bool IsShieldActive { get; private set; } = false;
        public bool IsMagnetActive { get; private set; } = false;
        public bool IsInvincible { get; private set; } = false;
        public bool IsSlowMotion { get; private set; } = false;
        public bool IsDoubleCoins { get; private set; } = false;
        public bool IsSpeedBoost { get; private set; } = false;
        private double _powerUpTimer = 0;
        public int ObstaclesDestroyed { get; private set; } = 0;
        public int CoinsCollectedThisRun { get; private set; } = 0;
        public double SurvivalTime { get; private set; } = 0;

        public Player(double startX, double groundY)
        {
            X = startX;
            _groundY = groundY;
            _originalHeight = Height;
            Y = _groundY - Height;

            Visual = new Canvas { Width = Width, Height = Height };
            _effectsContainer = new Canvas { Width = Width * 3, Height = Height * 3 };
            Canvas.SetLeft(_effectsContainer, -Width);
            Canvas.SetTop(_effectsContainer, -Height);
            
            _container = new Canvas { Width = Width, Height = Height };
            
            // Dönme ve Eğilme efektleri için Transform Group
            _bodyRotation = new RotateTransform(0);
            _bodyScale = new ScaleTransform(1, 1);
            _container.RenderTransform = new TransformGroup 
            { 
                Children = new Transforms { _bodyScale, _bodyRotation } 
            };
            
            Visual.Children.Add(_effectsContainer);
            Visual.Children.Add(_container);
            
            InitializeVisuals();
            UpdateVisualPosition();
        }

        private void InitializeVisuals()
        {
            // Sprite'ları yüklemeyi dene; yoksa mevcut robot vektör çizimine fallback yap.
            _runFrames = new Bitmap?[6]
            {
                ImageLoader.Load("run_0"),
                ImageLoader.Load("run_1"),
                ImageLoader.Load("run_2"),
                ImageLoader.Load("run_3"),
                ImageLoader.Load("run_4"),
                ImageLoader.Load("run_5"),
            };
            _idleFrame = ImageLoader.Load("player_idle");
            _jumpFrame = ImageLoader.Load("player_jump");

            // run frame'lerden en az birini bulduysak sprite moduna geç
            bool hasRun = false;
            foreach (var f in _runFrames)
            {
                if (f != null) { hasRun = true; break; }
            }

            if (hasRun)
            {
                CreateSpriteVisual();
                _useSprite = true;
            }
            else
            {
                CreateRobotVisual();
                _useSprite = false;
            }
        }

        private void CreateSpriteVisual()
        {
            _container.Children.Clear();

            _spriteImage = new Image
            {
                Width = Width,
                Height = Height,
                Stretch = Stretch.UniformToFill
            };
            // başlangıç frame
            _spriteImage.Source = _idleFrame ?? FirstRunFrameOrNull();
            _container.Children.Add(_spriteImage);
        }

        private Bitmap? FirstRunFrameOrNull()
        {
            foreach (var f in _runFrames)
            {
                if (f != null) return f;
            }
            return null;
        }

        private void CreateRobotVisual()
        {
            _container.Children.Clear();

            // Bacaklar (Gövdenin arkasında olsun diye önce ekliyoruz)
            _legL = CreateLeg(Brushes.Gray);
            _legR = CreateLeg(Brushes.DarkGray);
            
            _legLRotation = new RotateTransform(0);
            _legL.RenderTransform = _legLRotation;
            
            _legRRotation = new RotateTransform(0);
            _legR.RenderTransform = _legRRotation;

            Canvas.SetLeft(_legL, 15); Canvas.SetTop(_legL, 50);
            Canvas.SetLeft(_legR, 25); Canvas.SetTop(_legR, 50);
            
            _container.Children.Add(_legL);
            _container.Children.Add(_legR);

            // Gövde
            _body = new Border
            {
                Width = 36, Height = 40,
                Background = Brushes.Cyan,
                CornerRadius = new CornerRadius(8),
                BorderBrush = Brushes.White,
                BorderThickness = new Thickness(2),
                BoxShadow = new BoxShadows(new BoxShadow { Blur = 10, Color = Color.Parse("#8000FFFF"), OffsetX = 0, OffsetY = 0 })
            };
            Canvas.SetLeft(_body, 7);
            Canvas.SetTop(_body, 15);
            _container.Children.Add(_body);
            
            // Jetpack
            _jetpack = new Border
            {
                Width = 12, Height = 25,
                Background = Brushes.Gray,
                CornerRadius = new CornerRadius(4),
                BorderBrush = Brushes.Silver,
                BorderThickness = new Thickness(1)
            };
            Canvas.SetLeft(_jetpack, -2);
            Canvas.SetTop(_jetpack, 20);
            _container.Children.Add(_jetpack);

            // Kafa
            _head = new Border
            {
                Width = 32, Height = 28,
                Background = Brushes.White,
                CornerRadius = new CornerRadius(6),
                BorderBrush = Brushes.Cyan,
                BorderThickness = new Thickness(2)
            };
            Canvas.SetLeft(_head, 9);
            Canvas.SetTop(_head, -10);
            _container.Children.Add(_head);
            
            // Göz (Visor)
            _eye = new Border
            {
                Width = 24, Height = 8,
                Background = Brushes.Black,
                CornerRadius = new CornerRadius(2)
            };
            // Göz bebeği (Neon)
            var pupil = new Border { Width = 8, Height = 4, Background = Brushes.Cyan, CornerRadius = new CornerRadius(2), Margin = new Thickness(2) };
            _eye.Child = pupil;
            
            Canvas.SetLeft(_eye, 13);
            Canvas.SetTop(_eye, 0);
            _container.Children.Add(_eye);
        }

        private Border CreateLeg(IBrush color)
        {
            return new Border
            {
                Width = 10, Height = 25,
                Background = color,
                CornerRadius = new CornerRadius(3),
                RenderTransformOrigin = new RelativePoint(0.5, 0, RelativeUnit.Relative) // Üst noktadan dön
            };
        }

        public void Jump()
        {
            if (IsSliding) return;
            
            if (CanJumpNow())
            {
                PerformJump();
                return;
            }
            
            // Basılan zıplamayı kısa süreli kuyrukla (özellikle iniş anı için)
            _jumpBufferTimer = GameConfig.JumpBufferTime;
        }

        private bool CanJumpNow()
        {
            if (IsSliding) return false;
            
            // Double jump her zaman _jumpCount ile kısıtlı
            if (_jumpCount >= MaxJumps) return false;
            
            // İlk zıplama: zemindeyken ya da coyote time içindeyken
            if (_jumpCount == 0)
            {
                return IsGrounded() || _coyoteTimer > 0;
            }
            
            // İkinci zıplama: havada iken
            return true;
        }

        private void PerformJump()
        {
            VelocityY = GameConfig.JumpStrength;
            IsJumping = true;
            _jumpCount++;
            _jumpBufferTimer = 0;
            _coyoteTimer = 0;
            
            // Zıplama Efekti: Hafifçe ezil ve uza
            _bodyScale.ScaleX = 0.8;
            _bodyScale.ScaleY = 1.2;
        }

        private bool IsGrounded()
        {
            // küçük toleransla zemin temas kontrolü
            return (Y + Height) >= (_groundY - 0.5);
        }
        
        public void Slide()
        {
            if (!IsJumping && !IsSliding)
            {
                IsSliding = true;
                _slideTimer = SlideDuration;
                
                // Kayma Efekti: 90 derece dön ve yere yapış
                _targetRotation = -90;
                _bodyRotation.Angle = -90;
                
                // Slide sırasında hitbox daha kısa olacağı için Y'yi zemine oturt
                Y = _groundY - _slideHitboxHeight;
            }
        }

        public void Update(double deltaTime)
        {
            SurvivalTime += deltaTime;

            // Jump buffer / coyote timer güncelle
            if (_jumpBufferTimer > 0) _jumpBufferTimer -= deltaTime;
            if (IsGrounded() && !IsSliding)
            {
                _coyoteTimer = GameConfig.CoyoteTime;
            }
            else if (_coyoteTimer > 0)
            {
                _coyoteTimer -= deltaTime;
            }
            
            // --- FİZİK ---
            if (!IsSliding)
            {
                VelocityY += GameConfig.Gravity * deltaTime;
                Y += VelocityY * deltaTime;
            }

            // Zemin Kontrolü
            if (Y + Height >= _groundY)
            {
                if (!IsSliding)
                {
                    Y = _groundY - Height;
                    // Yere iniş "Squash" efekti
                    if (IsJumping)
                    {
                        _bodyScale.ScaleX = 1.2;
                        _bodyScale.ScaleY = 0.8;
                    }
                    else
                    {
                        // Normale dön
                        _bodyScale.ScaleX += (1 - _bodyScale.ScaleX) * 10 * deltaTime;
                        _bodyScale.ScaleY += (1 - _bodyScale.ScaleY) * 10 * deltaTime;
                    }
                }
                
                VelocityY = 0;
                IsJumping = false;
                _jumpCount = 0;
            }
            else
            {
                // Havada ise normale yavaşça dön
                _bodyScale.ScaleX += (1 - _bodyScale.ScaleX) * 5 * deltaTime;
                _bodyScale.ScaleY += (1 - _bodyScale.ScaleY) * 5 * deltaTime;
            }

            // --- ANİMASYON ---
            
            if (IsSliding)
            {
                _slideTimer -= deltaTime;
                // Kayarken kafa hafif yukarı baksın (robot modunda)
                if (!_useSprite && _head != null)
                    _head.RenderTransform = new RotateTransform(20);
                
                if (_slideTimer <= 0)
                {
                    IsSliding = false;
                    // Slide bittiğinde normal hitbox'a dönüp zemine oturt
                    Y = _groundY - Height;
                    _bodyRotation.Angle = 0;
                    if (!_useSprite && _head != null)
                        _head.RenderTransform = null;
                }
            }
            else if (IsJumping)
            {
                // Havada hafif arkaya yaslanma
                _targetRotation = -20;
                _bodyRotation.Angle += (_targetRotation - _bodyRotation.Angle) * 5 * deltaTime;
                
                // Bacaklar havada sabit dursun
                if (!_useSprite && _legLRotation != null && _legRRotation != null)
                {
                    _legLRotation.Angle = 30;
                    _legRRotation.Angle = -10;
                }
            }
            else
            {
                // KOŞMA ANİMASYONU
                _runCycle += deltaTime * 15; // Koşma hızı
                
                // Gövde hafif öne eğik
                _targetRotation = 10; 
                _bodyRotation.Angle += (_targetRotation - _bodyRotation.Angle) * 5 * deltaTime;

                // Bacaklar sarkaç gibi sallansın
                if (!_useSprite && _legLRotation != null && _legRRotation != null)
                {
                    _legLRotation.Angle = Math.Sin(_runCycle) * 45;
                    _legRRotation.Angle = Math.Sin(_runCycle + Math.PI) * 45;
                }
                
                // Kafa hafif sarsılsın
                if (!_useSprite && _head != null)
                    Canvas.SetTop(_head, -10 + Math.Abs(Math.Sin(_runCycle * 2)) * 3);
            }

            // Sprite animasyon seçimi
            if (_useSprite)
            {
                UpdateSprite(deltaTime);
            }
            
            // PowerUp Timer
            if (_powerUpTimer > 0)
            {
                _powerUpTimer -= deltaTime;
                if (_powerUpTimer <= 0) DeactivatePowerUps();
            }

            // Jump buffer: inişten hemen sonra otomatik zıpla
            if (_jumpBufferTimer > 0 && CanJumpNow())
            {
                PerformJump();
            }

            UpdateVisualPosition();
        }

        private void UpdateSprite(double deltaTime)
        {
            if (_spriteImage == null) return;

            // State'e göre uygun source
            if (IsJumping)
            {
                _spriteImage.Source = _jumpFrame ?? FirstRunFrameOrNull();
                return;
            }

            if (IsSliding)
            {
                // Ayrı slide sprite yoksa koşu frame'i kullan
                _spriteImage.Source = FirstRunFrameOrNull();
                return;
            }

            // Koşu: run_0..run_5 döngüsü
            _spriteAnimTimer += deltaTime;
            const double frameRate = 12.0; // fps
            int idx = (int)Math.Floor(_spriteAnimTimer * frameRate) % Math.Max(1, _runFrames.Length);
            _spriteImage.Source = _runFrames[idx] ?? _idleFrame ?? FirstRunFrameOrNull();
        }
        
        // Power-Up Sistemi
        public void ActivateShield() { DeactivatePowerUps(); IsShieldActive = true; _powerUpTimer = GameConfig.ShieldDuration; UpdatePowerUpVisual(); }
        public void ActivateMagnet() { DeactivatePowerUps(); IsMagnetActive = true; _powerUpTimer = GameConfig.MagnetDuration; UpdatePowerUpVisual(); }
        public void ActivateInvincibility() { DeactivatePowerUps(); IsInvincible = true; _powerUpTimer = GameConfig.InvincibilityDuration; UpdatePowerUpVisual(); }
        public void ActivateSlowMotion() { DeactivatePowerUps(); IsSlowMotion = true; _powerUpTimer = GameConfig.SlowMotionDuration; UpdatePowerUpVisual(); }
        public void ActivateDoubleCoins() { DeactivatePowerUps(); IsDoubleCoins = true; _powerUpTimer = 10.0; UpdatePowerUpVisual(); }
        public void ActivateSpeedBoost() { DeactivatePowerUps(); IsSpeedBoost = true; _powerUpTimer = 6.0; UpdatePowerUpVisual(); }

        private void UpdatePowerUpVisual()
        {
            _effectsContainer.Children.Clear();
            if (IsShieldActive)
            {
                var shield = new Ellipse { Width = Width + 40, Height = Height + 40, Stroke = Brushes.Cyan, StrokeThickness = 3, Opacity = 0.5 };
                Canvas.SetLeft(shield, -20); Canvas.SetTop(shield, -20);
                _effectsContainer.Children.Add(shield);
            }
            else if (IsMagnetActive)
            {
                var ring = new Ellipse { Width = Width + 120, Height = Height + 120, Stroke = Brushes.Red, StrokeThickness = 3, Opacity = 0.25 };
                Canvas.SetLeft(ring, -60); Canvas.SetTop(ring, -60);
                _effectsContainer.Children.Add(ring);
            }
            else if (IsInvincible)
            {
                var glow = new Ellipse { Width = Width + 60, Height = Height + 60, Stroke = Brushes.Gold, StrokeThickness = 4, Opacity = 0.35 };
                Canvas.SetLeft(glow, -30); Canvas.SetTop(glow, -30);
                _effectsContainer.Children.Add(glow);
            }
            else if (IsSlowMotion)
            {
                var aura = new Ellipse { Width = Width + 60, Height = Height + 60, Stroke = Brushes.Violet, StrokeThickness = 3, Opacity = 0.25 };
                Canvas.SetLeft(aura, -30); Canvas.SetTop(aura, -30);
                _effectsContainer.Children.Add(aura);
            }
            else if (IsDoubleCoins)
            {
                var aura = new Ellipse { Width = Width + 60, Height = Height + 60, Stroke = Brushes.Lime, StrokeThickness = 3, Opacity = 0.25 };
                Canvas.SetLeft(aura, -30); Canvas.SetTop(aura, -30);
                _effectsContainer.Children.Add(aura);
            }
            else if (IsSpeedBoost)
            {
                var aura = new Ellipse { Width = Width + 60, Height = Height + 60, Stroke = Brushes.OrangeRed, StrokeThickness = 3, Opacity = 0.25 };
                Canvas.SetLeft(aura, -30); Canvas.SetTop(aura, -30);
                _effectsContainer.Children.Add(aura);
            }
        }

        public void HitObstacle() { if (IsShieldActive) { ObstaclesDestroyed++; DeactivatePowerUps(); } }
        private void DeactivatePowerUps() { IsShieldActive = false; IsMagnetActive = false; IsInvincible = false; IsSlowMotion = false; IsDoubleCoins = false; IsSpeedBoost = false; _effectsContainer.Children.Clear(); }
        public void CollectCoin(int amount = 1) { CoinsCollectedThisRun += amount; }
        public double GetPowerUpTimeRemaining() { return _powerUpTimer; }
        
        public void Reset()
        {
             Y = _groundY - Height;
             VelocityY = 0;
             IsJumping = false;
             IsSliding = false;
             _jumpCount = 0;
             _coyoteTimer = 0;
             _jumpBufferTimer = 0;
             ObstaclesDestroyed = 0;
             CoinsCollectedThisRun = 0;
             SurvivalTime = 0;
             _bodyRotation.Angle = 0;
             _bodyScale.ScaleX = 1; _bodyScale.ScaleY = 1;
             DeactivatePowerUps();
             UpdateVisualPosition();
        }
        
        public Rect GetBounds()
        {
            // Slide sırasında daha küçük bir hitbox kullan: gerçekten engel altından geçilebilir olsun
            if (IsSliding)
            {
                return new Rect(X, _groundY - _slideHitboxHeight, Width, _slideHitboxHeight);
            }
            return new Rect(X, Y, Width, Height);
        }
        private void UpdateVisualPosition() { Canvas.SetLeft(Visual, X); Canvas.SetTop(Visual, Y); }
    }
}