using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Shapes;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using RunnerGame.Engine;
using System;

namespace RunnerGame.Entities
{
    public class Coin
    {
        public Panel Visual { get; private set; }
        public double X { get; set; }
        public double Y { get; set; }
        public bool IsCollected { get; set; } = false;
        
        private double _size = 25;
        private double _spinTimer = 0;
        private Ellipse? _coinShape;
        private TextBlock? _symbol;
        private Image? _sprite;
        private bool _useSprite;
        private ScaleTransform _spinScale = new ScaleTransform(1, 1);

        public Coin(double startX, double startY)
        {
            X = startX;
            Y = startY;

            Visual = new Canvas { Width = _size, Height = _size };

            var bmp = ImageLoader.Load("coin");
            if (bmp != null)
            {
                _useSprite = true;
                _sprite = new Image
                {
                    Width = _size,
                    Height = _size,
                    Source = bmp,
                    Stretch = Stretch.UniformToFill,
                    RenderTransform = _spinScale,
                    RenderTransformOrigin = new RelativePoint(0.5, 0.5, RelativeUnit.Relative)
                };
                Visual.Children.Add(_sprite);
            }
            else
            {
                _useSprite = false;
                _coinShape = new Ellipse
                {
                    Width = _size,
                    Height = _size,
                    Fill = Brushes.Gold,
                    Stroke = Brushes.Orange,
                    StrokeThickness = 2
                };
                
                _symbol = new TextBlock
                {
                    Text = "$",
                    FontSize = 16,
                    Foreground = Brushes.OrangeRed,
                    FontWeight = FontWeight.Bold,
                    HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Center,
                    VerticalAlignment = Avalonia.Layout.VerticalAlignment.Center
                };
                Canvas.SetLeft(_symbol, 8);
                Canvas.SetTop(_symbol, 2);

                Visual.Children.Add(_coinShape);
                Visual.Children.Add(_symbol);
            }

            UpdateVisualPosition();
        }

        public void Update(double gameSpeed, double playerX, double playerY, bool isMagnetActive, double deltaTime)
        {
            if (IsCollected) return;

            // X Hareketi (Oyun hızı)
            X -= gameSpeed * deltaTime;
            
            // Dönme Efekti (3D Spin)
            _spinTimer += deltaTime * 5;
            double scaleX = Math.Abs(Math.Cos(_spinTimer));

            if (_useSprite && _sprite != null)
            {
                _spinScale.ScaleX = Math.Max(0.1, scaleX);
            }
            else if (_coinShape != null && _symbol != null)
            {
                _coinShape.Width = _size * scaleX;
                Canvas.SetLeft(_coinShape, (_size - _coinShape.Width) / 2); // Merkeze hizala
                
                // Sembolü de ölçekle veya gizle
                _symbol.IsVisible = scaleX >= 0.3;
            }

            UpdateVisualPosition();
        }
        
        public Rect GetBounds()
        {
            return new Rect(X, Y, _size, _size);
        }

        private void UpdateVisualPosition()
        {
            Canvas.SetLeft(Visual, X);
            Canvas.SetTop(Visual, Y);
        }
    }
}