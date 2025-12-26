using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Shapes;
using Avalonia.Media;
using RunnerGame.Engine;
using System;

namespace RunnerGame.Entities
{
    public enum PowerUpType
    {
        Shield,
        Magnet,
        Invincibility,
        SlowMotion,
        DoubleCoins,
        SpeedBoost
    }

    public class PowerUp
    {
        public Panel Visual { get; private set; }
        public double X { get; set; }
        public double Y { get; set; }
        public PowerUpType Type { get; private set; }
        public bool IsCollected { get; set; } = false;
        public double Size { get; private set; } = 35;

        public PowerUp(double startX, double startY, PowerUpType type)
        {
            X = startX;
            Y = startY;
            Type = type;

            Visual = new Canvas { Width = Size, Height = Size };
            CreateVisual();
            UpdateVisualPosition();
        }

        private void CreateVisual()
        {
            // Dış Çerçeve (Glow efekti için)
            var outer = new Ellipse {
                Width = Size, Height = Size,
                StrokeThickness = 2,
                Opacity = 0.9
            };
            
            // İç Sembol
            Path innerSymbol = new Path();
            
            switch (Type)
            {
                case PowerUpType.Shield:
                    outer.Fill = Brushes.Cyan;
                    outer.Stroke = Brushes.White;
                    innerSymbol.Data = Geometry.Parse("M 17,5 L 27,10 L 27,20 C 27,25 17,30 17,30 C 17,30 7,25 7,20 L 7,10 Z");
                    innerSymbol.Fill = Brushes.White;
                    break;
                    
                case PowerUpType.Magnet:
                    outer.Fill = Brushes.Red;
                    outer.Stroke = Brushes.White;
                    innerSymbol.Data = Geometry.Parse("M 10,10 L 10,20 C 10,25 25,25 25,20 L 25,10 L 22,10 L 22,20 C 22,22 13,22 13,20 L 13,10 Z");
                    innerSymbol.Fill = Brushes.White;
                    break;

                case PowerUpType.Invincibility:
                    outer.Fill = Brushes.Gold;
                    outer.Stroke = Brushes.Orange;
                    // Yıldız şekli
                    innerSymbol.Data = Geometry.Parse("M 17.5,2 L 20,10 L 28,10 L 22,15 L 24,23 L 17.5,18 L 11,23 L 13,15 L 7,10 L 15,10 Z");
                    innerSymbol.Fill = Brushes.White;
                    break;

                case PowerUpType.SlowMotion:
                    outer.Fill = Brushes.Purple;
                    outer.Stroke = Brushes.Violet;
                    // Saat/Zaman simgesi
                    innerSymbol.Data = Geometry.Parse("M 17.5,5 A 12.5,12.5 0 1 1 17.4,5 Z M 17.5,8 L 17.5,17.5 L 23,20");
                    innerSymbol.Stroke = Brushes.White;
                    innerSymbol.StrokeThickness = 2;
                    break;

                case PowerUpType.DoubleCoins:
                    outer.Fill = Brushes.Green;
                    outer.Stroke = Brushes.Lime;
                    // "2x" metni yerine iki para simgesi
                    innerSymbol.Data = Geometry.Parse("M 10,10 A 5,5 0 1 1 10,20 A 5,5 0 1 1 10,10 M 20,15 A 5,5 0 1 1 20,25 A 5,5 0 1 1 20,15");
                    innerSymbol.Fill = Brushes.Gold;
                    innerSymbol.Stroke = Brushes.White;
                    innerSymbol.StrokeThickness = 1;
                    break;

                case PowerUpType.SpeedBoost:
                    outer.Fill = Brushes.OrangeRed;
                    outer.Stroke = Brushes.Yellow;
                    // Şimşek/Ok
                    innerSymbol.Data = Geometry.Parse("M 15,5 L 25,15 L 18,15 L 22,28 L 10,18 L 16,18 Z");
                    innerSymbol.Fill = Brushes.Yellow;
                    break;
            }

            Visual.Children.Add(outer);
            Visual.Children.Add(innerSymbol);
        }

        public void Update(double gameSpeed, double deltaTime)
        {
            X -= gameSpeed * deltaTime;
            
            // Hafif süzülme efekti
            double floatY = Math.Sin(DateTime.Now.TimeOfDay.TotalSeconds * 5) * 0.5;
            Canvas.SetTop(Visual, Y + floatY);
            
            UpdateVisualPosition();
        }
        
        public Rect GetBounds()
        {
            return new Rect(X, Y, Size, Size);
        }

        private void UpdateVisualPosition()
        {
            Canvas.SetLeft(Visual, X);
        }
    }
}
