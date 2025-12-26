using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;

namespace RunnerGame.Entities
{
    public class BackgroundProp
    {
        public Border Visual { get; private set; }
        public double X { get; set; }
        public double Y { get; set; }
        private double _speedFactor;
        
        public BackgroundProp(double x, double y, double width, double height, Color color, double speedFactor)
        {
            X = x;
            Y = y;
            _speedFactor = speedFactor;
            
            Visual = new Border
            {
                Background = new SolidColorBrush(color),
                Width = width,
                Height = height,
                CornerRadius = new CornerRadius(width/2) // Yuvarlak/Elips şekli
            };
            
            UpdateVisual();
        }
        
        public void Update(double baseSpeed, double deltaTime)
        {
            // Parallax etkisi: Nesne kendi hız çarpanına göre hareket eder
            X -= baseSpeed * _speedFactor * deltaTime;
            
            // Ekranın solundan çıkarsa sağdan tekrar gir (Wrap around)
            // Ekran genişliği 800 varsayıyoruz, 150px pay bırakıyoruz
            if (X < -150)
            {
                X = 900;
            }
            
            UpdateVisual();
        }
        
        private void UpdateVisual()
        {
            Canvas.SetLeft(Visual, X);
            Canvas.SetTop(Visual, Y);
        }
    }
}