using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Shapes;
using Avalonia.Media;
using RunnerGame.Engine;
using System;
using System.Collections.Generic;

namespace RunnerGame.Entities
{
    public enum ObstacleType
    {
        Ground,
        Flying
    }

    public class Obstacle
    {
        public Panel Visual { get; private set; }
        public double X { get; set; }
        public double Y { get; set; }
        public double Width { get; private set; } = 40;
        public double Height { get; private set; } = 60;
        public bool IsActive { get; set; } = true;
        
        private double _pulseTimer = 0;
        private Polygon? _spikeShape;
        private SolidColorBrush? _glowBrush;
        private Image? _sprite;
        private bool _useSprite;

        public Obstacle(double startX, double groundY, double gameSpeed, ObstacleType type)
        {
            X = startX;
            Visual = new Canvas { Width = Width, Height = Height };

            _useSprite = TryCreateSpriteVisual(type);
            if (!_useSprite)
            {
                if (type == ObstacleType.Ground)
                {
                    Y = groundY - Height;
                    CreateGroundSpike();
                }
                else
                {
                    // Flying engel: koşarken çarpış, slide yapınca altından geçilebilsin
                    // Slide hitbox yüksekliği (Player) ~40px olduğundan, engelin altı yerden ~40px yukarıda kalır.
                    Y = groundY - Height - 40;
                    CreateFlyingDrone();
                }
            }

            UpdateVisualPosition();
        }

        private bool TryCreateSpriteVisual(ObstacleType type)
        {
            var bmp = ImageLoader.Load("obstacle");
            if (bmp == null) return false;

            // Sprite modunda da aynı hitbox boyutlarını koruyoruz
            if (type == ObstacleType.Ground)
            {
                // sprite daha okunaklı olsun diye biraz büyüt
                Width = 64;
                Height = 64;
                (Visual as Canvas)!.Width = Width;
                (Visual as Canvas)!.Height = Height;
                Y = GameConfig.GroundLevel - Height;
            }
            else
            {
                Width = 64;
                Height = 64;
                (Visual as Canvas)!.Width = Width;
                (Visual as Canvas)!.Height = Height;
                Y = GameConfig.GroundLevel - Height - 40;
            }

            _sprite = new Image
            {
                Width = Width,
                Height = Height,
                Source = bmp,
                Stretch = Stretch.UniformToFill
            };
            Visual.Children.Add(_sprite);
            return true;
        }

        private void CreateGroundSpike()
        {
            _glowBrush = new SolidColorBrush(Color.Parse("#FF0055"));
            
            // Üçgen Diken
            _spikeShape = new Polygon
            {
                Points = new List<Point> 
                { 
                    new Point(0, Height),       // Sol Alt
                    new Point(Width/2, 0),      // Tepe
                    new Point(Width, Height)    // Sağ Alt
                },
                Fill = _glowBrush,
                Stroke = Brushes.White,
                StrokeThickness = 2
            };
            
            Visual.Children.Add(_spikeShape);
        }

        private void CreateFlyingDrone()
        {
             _glowBrush = new SolidColorBrush(Color.Parse("#FF5500"));
             
             // Uçan Dron (Altıgenimsi)
             var droneBody = new Polygon
             {
                 Points = new List<Point>
                 {
                     new Point(0, Height/2),
                     new Point(Width/4, 0),
                     new Point(Width*3/4, 0),
                     new Point(Width, Height/2),
                     new Point(Width*3/4, Height),
                     new Point(Width/4, Height)
                 },
                 Fill = _glowBrush,
                 Stroke = Brushes.Yellow,
                 StrokeThickness = 2
             };
             
             Visual.Children.Add(droneBody);
        }

        public void Update(double gameSpeed, double deltaTime)
        {
            X -= gameSpeed * deltaTime;
            
            // Yanıp sönme efekti (Pulse)
            _pulseTimer += deltaTime * 10;
            double alpha = 0.7 + Math.Sin(_pulseTimer) * 0.3;
            if (_useSprite)
            {
                Visual.Opacity = alpha;
            }
            else if (_glowBrush != null)
            {
                _glowBrush.Opacity = alpha;
            }
            
            if (X < -100) IsActive = false;
            
            UpdateVisualPosition();
        }

        public Rect GetBounds()
        {
            return new Rect(X, Y, Width, Height);
        }

        private void UpdateVisualPosition()
        {
            Canvas.SetLeft(Visual, X);
            Canvas.SetTop(Visual, Y);
        }
    }
}