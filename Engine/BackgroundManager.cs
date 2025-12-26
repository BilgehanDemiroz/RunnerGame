using Avalonia.Controls;
using Avalonia.Controls.Shapes;
using Avalonia.Media;
using System;
using System.Collections.Generic;
using Avalonia;

namespace RunnerGame.Engine
{
    public class BackgroundLayer
    {
        public Canvas Visual { get; set; }
        public double SpeedFactor { get; set; }
        public double OffsetX { get; set; }
        public List<Shape> Elements { get; set; } = new List<Shape>();
    }

    public class BackgroundManager
    {
        private Canvas _canvas;
        private List<BackgroundLayer> _layers;
        private Random _rnd;
        private double _screenWidth = 800;
        private double _screenHeight = 450;

        public BackgroundManager(Canvas canvas)
        {
            _canvas = canvas;
            _rnd = new Random();
            _layers = new List<BackgroundLayer>();
            
            // 1. Katman: Uzak Gökyüzü ve Yıldızlar (Çok Yavaş)
            CreateLayer(0.05, 0.5, Colors.Indigo); // Arka plan rengi
            
            // 2. Katman: Uzak Binalar (Yavaş)
            CreateBuildingLayer(0.2, Color.Parse("#301040"), 150, 250);
            
            // 3. Katman: Yakın Binalar (Orta Hız)
            CreateBuildingLayer(0.5, Color.Parse("#501060"), 100, 200);
            
            // 4. Katman: Zemin Detayları (Hızlı - Oyun Hızıyla Aynı)
            // Zemin zaten GameEngine tarafından yönetiliyor, buraya sadece dekor ekleyebiliriz.
        }

        private void CreateLayer(double speed, double opacity, Color color)
        {
            var layerCanvas = new Canvas { Width = _screenWidth * 2, Height = _screenHeight };
            var layer = new BackgroundLayer { Visual = layerCanvas, SpeedFactor = speed };
            
            // Yıldızlar
            for (int i = 0; i < 50; i++)
            {
                var star = new Ellipse
                {
                    Width = 2, Height = 2,
                    Fill = Brushes.White,
                    Opacity = _rnd.NextDouble()
                };
                Canvas.SetLeft(star, _rnd.Next(0, (int)_screenWidth * 2));
                Canvas.SetTop(star, _rnd.Next(0, 300));
                layerCanvas.Children.Add(star);
            }

            _layers.Add(layer);
            _canvas.Children.Insert(0, layerCanvas); // En arkaya ekle
        }

        private void CreateBuildingLayer(double speed, Color color, int minHeight, int maxHeight)
        {
            var layerCanvas = new Canvas { Width = _screenWidth * 2, Height = _screenHeight };
            var layer = new BackgroundLayer { Visual = layerCanvas, SpeedFactor = speed };
            
            double currentX = 0;
            while (currentX < _screenWidth * 2)
            {
                double w = _rnd.Next(40, 100);
                double h = _rnd.Next(minHeight, maxHeight);
                
                var building = new Rectangle
                {
                    Width = w,
                    Height = h,
                    Fill = new SolidColorBrush(color),
                    Stroke = new SolidColorBrush(Color.Parse("#40FFFFFF")), // Hafif parıltı
                    StrokeThickness = 1
                };
                
                // Pencere efekti
                if (_rnd.Next(2) == 0)
                {
                    // Basit pencereler çizmek yerine binayı ekleyelim
                }

                Canvas.SetLeft(building, currentX);
                Canvas.SetTop(building, _screenHeight - h); // Zemine bas
                
                layerCanvas.Children.Add(building);
                currentX += w - 5; // Hafif üst üste binsin
            }

            _layers.Add(layer);
            
            // Katman sırasına dikkat ederek ekle (Zemin üstüne değil, arkasına)
            // _canvas.Children.Insert(1, layerCanvas); 
            // Basitlik için en arkaya ekleyip sıralamayı düzeltiyoruz
            int index = _canvas.Children.Count > 0 ? 1 : 0;
            _canvas.Children.Insert(index, layerCanvas);
        }

        public void Update(double gameSpeed, double deltaTime)
        {
            foreach (var layer in _layers)
            {
                // Katmanı hareket ettir
                double moveAmount = gameSpeed * layer.SpeedFactor * deltaTime;
                layer.OffsetX -= moveAmount;
                
                // Sonsuz döngü (Loop) mantığı
                if (layer.OffsetX <= -_screenWidth)
                {
                    layer.OffsetX += _screenWidth;
                }
                
                Canvas.SetLeft(layer.Visual, layer.OffsetX);
            }
        }
    }
}