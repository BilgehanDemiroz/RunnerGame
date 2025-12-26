using Avalonia.Media.Imaging;
using Avalonia.Platform;
using System;
using System.IO;

namespace RunnerGame.Engine
{
    public static class ImageLoader
    {
        public static Bitmap? Load(string relativePath)
        {
            // 1. Önce "Assets/Images/" ön ekini temizle veya ekle, tutarlı olmasını sağla
            // Gelen path genellikle "Assets/Images/dosyaadi" şeklinde.
            // Biz sadece dosya adını alıp uzantılarla deneyeceğiz.
            
            string fileName = Path.GetFileName(relativePath); 
            // Uzantısı varsa kaldıralım
            if (fileName.Contains('.'))
                fileName = Path.GetFileNameWithoutExtension(fileName);

            string[] extensions = { ".png", ".jpg", ".jpeg", ".webp" };
            
            // Avalonia Resource Yolu (Öncelikli)
            foreach (var ext in extensions)
            {
                try
                {
                    // Proje Adı "RunnerGame" varsayılıyor. Namespace ile aynı olmalı.
                    var uri = new Uri($"avares://RunnerGame/Assets/Images/{fileName}{ext}");
                    if (AssetLoader.Exists(uri))
                    {
                        return new Bitmap(AssetLoader.Open(uri));
                    }
                }
                catch (Exception) { /* Ignored */ }
            }

            // Dosya Sistemi Yolu (Yedek - Geliştirme ortamı için)
            foreach (var ext in extensions)
            {
                try
                {
                    string localPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Assets", "Images", fileName + ext);
                    if (File.Exists(localPath))
                    {
                        return new Bitmap(localPath);
                    }
                    
                    // Bir de projenin çalışma dizinine bakalım
                    string projectPath = Path.Combine(Directory.GetCurrentDirectory(), "Assets", "Images", fileName + ext);
                    if (File.Exists(projectPath))
                    {
                        return new Bitmap(projectPath);
                    }
                }
                catch (Exception) { /* Ignored */ }
            }

            Console.WriteLine($"[ImageLoader] Görsel bulunamadı: {fileName}");
            return null;
        }
    }
}