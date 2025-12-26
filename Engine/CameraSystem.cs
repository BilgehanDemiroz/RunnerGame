using Avalonia.Controls;
using Avalonia.Media;
using System;

namespace RunnerGame.Engine
{
    public class CameraSystem
    {
        private Canvas _targetCanvas;
        private Random _rnd;
        
        // Shake
        private double _shakeTimer = 0;
        private double _shakeIntensity = 0;
        private double _initialLeft = 0;
        private double _initialTop = 0;
        
        // Flash
        private Border _flashOverlay;
        private double _flashTimer = 0;
        
        public CameraSystem(Canvas canvas)
        {
            _targetCanvas = canvas;
            _rnd = new Random();
            
            // Flash efekti için overlay oluştur
            _flashOverlay = new Border
            {
                Background = Brushes.White,
                Opacity = 0,
                IsHitTestVisible = false,
                Width = 2000, // Ekranı kaplasın
                Height = 2000
            };
            Canvas.SetLeft(_flashOverlay, -100);
            Canvas.SetTop(_flashOverlay, -100);
            
            // Canvas'ın en üstüne eklemiyoruz, çünkü UI katmanı ayrı
            // Oyun canvasının içine ekliyoruz
            _targetCanvas.Children.Add(_flashOverlay);
        }
        
        public void Shake(double intensity = 5.0, double duration = 0.3)
        {
            _shakeIntensity = intensity;
            _shakeTimer = duration;
        }
        
        public void FlashEffect(double duration = 0.2)
        {
            _flashOverlay.Opacity = 0.6; // Parlaklık şiddeti
            _flashTimer = duration;
        }
        
        public void ResetZoom()
        {
            if (_targetCanvas.RenderTransform is ScaleTransform scale)
            {
                scale.ScaleX = 1.0;
                scale.ScaleY = 1.0;
            }
            else
            {
                _targetCanvas.RenderTransform = new ScaleTransform(1.0, 1.0);
            }
        }
        
        public void Zoom(double factor)
        {
             if (_targetCanvas.RenderTransform is ScaleTransform scale)
            {
                scale.ScaleX = factor;
                scale.ScaleY = factor;
            }
            else
            {
                _targetCanvas.RenderTransform = new ScaleTransform(factor, factor);
            }
        }

        public void Update(double deltaTime)
        {
            // Shake Efekti
            if (_shakeTimer > 0)
            {
                _shakeTimer -= deltaTime;
                double offsetX = (_rnd.NextDouble() - 0.5) * _shakeIntensity * 2;
                double offsetY = (_rnd.NextDouble() - 0.5) * _shakeIntensity * 2;
                
                _targetCanvas.Margin = new Avalonia.Thickness(offsetX, offsetY, 0, 0);
                
                if (_shakeTimer <= 0)
                {
                    _targetCanvas.Margin = new Avalonia.Thickness(0);
                }
            }
            
            // Flash Efekti
            if (_flashTimer > 0)
            {
                _flashTimer -= deltaTime;
                _flashOverlay.Opacity = Math.Max(0, _flashTimer * 3); // Fade out
            }
            else
            {
                _flashOverlay.Opacity = 0;
            }
        }
    }
}
