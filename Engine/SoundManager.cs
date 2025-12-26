using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;

namespace RunnerGame.Engine
{
    public static class SoundManager
    {
        // Ses Dosyası Yolları
        public static string SndJump = "jump.wav";
        public static string SndCoin = "coin.wav";
        public static string SndHit = "hit.wav";
        public static string SndPowerUp = "powerup.wav";
        public static string SndGameOver = "gameover.wav";

        private static readonly Dictionary<string, DateTime> _lastPlayedUtc = new();
        private static readonly object _lock = new();

        public static void Play(string fileName)
        {
            try
            {
                if (!SaveManager.Current.SoundEnabled) return;

                // Spam'i engelle (coin gibi sık seslerde önemli)
                int minIntervalMs = fileName == SndCoin ? 60 : 120;
                lock (_lock)
                {
                    if (_lastPlayedUtc.TryGetValue(fileName, out var last) &&
                        (DateTime.UtcNow - last).TotalMilliseconds < minIntervalMs)
                        return;
                    _lastPlayedUtc[fileName] = DateTime.UtcNow;
                }

                var path = ResolveAudioPath(fileName);
                if (path == null) return;

                // Basit cross-platform backend:
                // - Windows: powershell üzerinden SoundPlayer (compile-time dependency yok)
                // - macOS: afplay (volume var)
                // - Linux: aplay (volume yok)
                if (OperatingSystem.IsWindows())
                {
                    // Not: volume ayarı burada uygulanmıyor.
                    // Bu komut ayrı process'te çalıştığı için UI'yi bloklamaz.
                    var escaped = path.Replace("'", "''");
                    StartProcess("powershell",
                        $"-NoProfile -WindowStyle Hidden -Command \"(New-Object Media.SoundPlayer '{escaped}').PlaySync()\"");
                    return;
                }

                if (OperatingSystem.IsMacOS())
                {
                    double v = Math.Clamp(SaveManager.Current.SoundVolume, 0.0, 1.0);
                    StartProcess("afplay", $"-v {v:0.00} \"{path}\"");
                    return;
                }

                StartProcess("aplay", $"\"{path}\"");
            }
            catch
            {
                // Oyunu kırmasın
            }
        }

        private static string? ResolveAudioPath(string fileName)
        {
            if (File.Exists(fileName)) return Path.GetFullPath(fileName);

            string p1 = Path.Combine(AppContext.BaseDirectory, "Assets", "Audio", fileName);
            if (File.Exists(p1)) return p1;

            string p2 = Path.Combine(Directory.GetCurrentDirectory(), "Assets", "Audio", fileName);
            if (File.Exists(p2)) return p2;

            return null;
        }

        private static void StartProcess(string exe, string args)
        {
            try
            {
                var psi = new ProcessStartInfo
                {
                    FileName = exe,
                    Arguments = args,
                    UseShellExecute = false,
                    CreateNoWindow = true,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true
                };
                Process.Start(psi);
            }
            catch { }
        }
    }
}