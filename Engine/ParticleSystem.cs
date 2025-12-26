using Avalonia.Controls;
using Avalonia.Media;
using System;
using System.Collections.Generic;
using Avalonia;
using Avalonia.Controls.Shapes;

namespace RunnerGame.Engine
{
    public enum ParticleType
    {
        Explosion,
        Trail,
        Sparkle,
        Smoke
    }

    public class Particle
    {
        public Shape Visual = null!;
        public double X, Y;
        public double VelX, VelY;
        public double Life;
        public double MaxLife;
        public Color Color;
        public ParticleType Type;
        public double Size;
        public double Rotation;
        public double RotationSpeed;
    }

    public class ParticleSystem
    {
        private List<Particle> _particles;
        private Canvas _canvas;
        private Random _rnd;
        private int _maxParticles;

        public ParticleSystem(Canvas canvas)
        {
            _canvas = canvas;
            _particles = new List<Particle>();
            _rnd = new Random();
            _maxParticles = GameConfig.MaxParticles;
        }

        public void SpawnExplosion(double x, double y, Color color, int count = 20, double intensity = 1.0)
        {
            for (int i = 0; i < count && _particles.Count < _maxParticles; i++)
            {
                double angle = (_rnd.NextDouble() * Math.PI * 2);
                double speed = 100 + _rnd.NextDouble() * 200 * intensity;
                
                var p = new Particle
                {
                    X = x,
                    Y = y,
                    VelX = Math.Cos(angle) * speed,
                    VelY = Math.Sin(angle) * speed,
                    Life = 1.0,
                    MaxLife = 1.0,
                    Color = color,
                    Type = ParticleType.Explosion,
                    Size = 3 + _rnd.NextDouble() * 5,
                    Rotation = 0,
                    RotationSpeed = (_rnd.NextDouble() - 0.5) * 360
                };
                
                // Çeşitli şekiller
                if (_rnd.Next(3) == 0)
                {
                    p.Visual = new Rectangle
                    {
                        Width = p.Size,
                        Height = p.Size,
                        Fill = new SolidColorBrush(color)
                    };
                }
                else
                {
                    p.Visual = new Ellipse
                    {
                        Width = p.Size,
                        Height = p.Size,
                        Fill = new SolidColorBrush(color)
                    };
                }
                
                _particles.Add(p);
                _canvas.Children.Add(p.Visual);
            }
        }
        
        public void SpawnTrail(double x, double y, Color color, double size = 8)
        {
            if (_particles.Count >= _maxParticles) return;
            
            var p = new Particle
            {
                X = x,
                Y = y,
                VelX = -50 + _rnd.NextDouble() * 20,
                VelY = (_rnd.NextDouble() - 0.5) * 30,
                Life = 0.5,
                MaxLife = 0.5,
                Color = color,
                Type = ParticleType.Trail,
                Size = size,
                Rotation = 0,
                RotationSpeed = 0
            };
            
            p.Visual = new Ellipse
            {
                Width = p.Size,
                Height = p.Size,
                Fill = new RadialGradientBrush
                {
                    GradientStops = new GradientStops
                    {
                        new GradientStop(Color.FromArgb((byte)(color.A * 0.8), color.R, color.G, color.B), 0),
                        new GradientStop(Colors.Transparent, 1)
                    }
                }
            };
            
            _particles.Add(p);
            _canvas.Children.Add(p.Visual);
        }
        
        public void SpawnSparkle(double x, double y, int count = 5)
        {
            for (int i = 0; i < count && _particles.Count < _maxParticles; i++)
            {
                var p = new Particle
                {
                    X = x + (_rnd.NextDouble() - 0.5) * 20,
                    Y = y + (_rnd.NextDouble() - 0.5) * 20,
                    VelX = (_rnd.NextDouble() - 0.5) * 50,
                    VelY = -100 - _rnd.NextDouble() * 100,
                    Life = 1.0,
                    MaxLife = 1.0,
                    Color = Color.FromRgb(
                        (byte)(200 + _rnd.Next(56)),
                        (byte)(200 + _rnd.Next(56)),
                        (byte)(100 + _rnd.Next(156))
                    ),
                    Type = ParticleType.Sparkle,
                    Size = 3 + _rnd.NextDouble() * 4,
                    Rotation = 0,
                    RotationSpeed = (_rnd.NextDouble() - 0.5) * 720
                };
                
                p.Visual = new Polygon
                {
                    Points = new Points { new Point(0, p.Size), new Point(p.Size/2, 0), new Point(p.Size, p.Size), new Point(p.Size/2, p.Size*1.5) },
                    Fill = new SolidColorBrush(p.Color)
                };
                
                _particles.Add(p);
                _canvas.Children.Add(p.Visual);
            }
        }
        
        public void SpawnSmoke(double x, double y, int count = 10)
        {
            for (int i = 0; i < count && _particles.Count < _maxParticles; i++)
            {
                var p = new Particle
                {
                    X = x + (_rnd.NextDouble() - 0.5) * 30,
                    Y = y + (_rnd.NextDouble() - 0.5) * 30,
                    VelX = (_rnd.NextDouble() - 0.5) * 80,
                    VelY = -20 - _rnd.NextDouble() * 60,
                    Life = 2.0,
                    MaxLife = 2.0,
                    Color = Color.FromArgb(150, 100, 100, 100),
                    Type = ParticleType.Smoke,
                    Size = 10 + _rnd.NextDouble() * 20,
                    Rotation = 0,
                    RotationSpeed = (_rnd.NextDouble() - 0.5) * 180
                };
                
                p.Visual = new Ellipse
                {
                    Width = p.Size,
                    Height = p.Size,
                    Fill = new RadialGradientBrush
                    {
                        GradientStops = new GradientStops
                        {
                            new GradientStop(p.Color, 0.3),
                            new GradientStop(Colors.Transparent, 1)
                        }
                    }
                };
                
                _particles.Add(p);
                _canvas.Children.Add(p.Visual);
            }
        }

        public void Update(double deltaTime)
        {
            for (int i = _particles.Count - 1; i >= 0; i--)
            {
                var p = _particles[i];
                
                // Fizik
                switch (p.Type)
                {
                    case ParticleType.Explosion:
                        p.VelY += 400 * deltaTime; // Yerçekimi
                        break;
                    case ParticleType.Trail:
                        p.VelX *= 0.95; // Sürtünme
                        p.VelY *= 0.95;
                        break;
                    case ParticleType.Sparkle:
                        p.VelY += 300 * deltaTime;
                        break;
                    case ParticleType.Smoke:
                        p.VelY -= 20 * deltaTime; // Yukarı yüksel
                        p.Size += 20 * deltaTime; // Genişle
                        if (p.Visual is Ellipse ellipse)
                        {
                            ellipse.Width = p.Size;
                            ellipse.Height = p.Size;
                        }
                        break;
                }
                
                p.X += p.VelX * deltaTime;
                p.Y += p.VelY * deltaTime;
                p.Life -= deltaTime / p.MaxLife;
                p.Rotation += p.RotationSpeed * deltaTime;
                
                // Görsel güncelleme
                double alpha = Math.Max(0, p.Life);
                p.Visual.Opacity = alpha;
                
                // Rotasyon (varsa)
                if (p.RotationSpeed != 0 && p.Visual is Shape shape)
                {
                    shape.RenderTransform = new RotateTransform(p.Rotation);
                }
                
                if (p.Life <= 0)
                {
                    _canvas.Children.Remove(p.Visual);
                    _particles.RemoveAt(i);
                }
                else
                {
                    Canvas.SetLeft(p.Visual, p.X);
                    Canvas.SetTop(p.Visual, p.Y);
                }
            }
        }
        
        public void Clear()
        {
            foreach(var p in _particles)
            {
                _canvas.Children.Remove(p.Visual);
            }
            _particles.Clear();
        }
        
        public int GetParticleCount()
        {
            return _particles.Count;
        }
    }
}
