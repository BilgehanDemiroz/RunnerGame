# 🎮 Neon Runner - Ultimate Edition

**Profesyonel seviyede, AAA kalitesinde bir endless runner oyunu!**

## 🌟 Özellikler

### 🎯 Temel Oyun Mekanikleri
- ✅ Sonsuz koşu mekaniği
- ✅ Çift zıplama sistemi
- ✅ Kayma hareketi
- ✅ Smooth fizik motoru (Delta time bazlı)
- ✅ Collision detection
- ✅ Dinamik hız artışı

### 🎨 Görsel Efektler
- ✅ **Gelişmiş Particle System**
  - Patlama efektleri
  - İz (trail) efektleri
  - Parıltı (sparkle) animasyonları
  - Duman efektleri
  
- ✅ **Kamera Sistemi**
  - Screen shake efekti
  - Smooth zoom in/out
  - Flash efektleri
  
- ✅ **Animasyonlar**
  - Sprite-based karakter animasyonları
  - Power-up glow efektleri
  - UI animasyonları

### 🏆 İlerleme Sistemleri

#### 📊 Level Sistemi (10 Level)
1. **Şehir Merkezi** - Başlangıç seviyesi
2. **Hızlı Cadde** - Hız artışı
3. **Tehlikeli Bölge** - Daha fazla engel
4. **Gece Kaçışı** - Karanlık tema
5. **Neon Fırtınası** - Maksimum kaos
6. **Uzay Yolu** - Sci-fi ortam
7. **Zaman Tüneli** - Zamanla yarış
8. **Siber Labirent** - Karmaşık yapı
9. **Işık Hızı** - İnanılmaz hız
10. **Sonsuz Yol** - Son meydan okuma

Her level:
- Benzersiz skor ve coin hedefleri
- Artan zorluk çarpanları (hız ve spawn rate)
- Tamamlama bonusları
- Açılabilir ilerlemeler

#### 🎖️ Başarım Sistemi (20+ Achievement)
**Skor Başarımları:**
- İlk Adım (1,000 puan)
- Yükselen Yıldız (5,000 puan)
- Efsane (10,000 puan)
- Tanrı Modu (25,000 puan)

**Coin Başarımları:**
- Altın Avcısı (100 coin)
- Hazine Koleksiyoncusu (500 coin)
- Altın Krallığı (1,000 coin)

**Combo Başarımları:**
- Combo Başlangıcı (10 combo)
- Combo Ustası (25 combo)
- Kombo Tanrısı (50 combo)
- İmkansız Kombo (100 combo)

**Özel Başarımlar:**
- Kusursuz Koşu
- Hız Şeytanı
- Coin Uzmanı
- Hayatta Kalan
- Kalkan Ustası

#### 🎲 Combo Sistemi
- Her coin ve engel yok etme combo sayacını artırır
- Her 5 combo'da bir çarpan artışı (max x5)
- 3 saniye içinde aksiyon olmazsa combo kırılır
- Combo bonusu skorunuzu katlar

#### 📅 Günlük Görevler
Her gün 3 rastgele görev:
- Skor hedefleri
- Coin toplama
- Combo başarıları
- Hayatta kalma süreleri
- Hasarsız geçişler
- Power-up kullanımı

Tüm görevleri tamamla = 250 bonus coin!

### ⚡ Power-Up Sistemi (6 Çeşit)

1. **🛡️ Shield** - 8 saniye süreyle koruma
   - Engellere çarpınca yok eder
   - Combo'yu kırmaz

2. **🧲 Magnet** - 8 saniye manyetik çekim
   - Coinleri otomatik toplar
   - Geniş alan etkisi

3. **⭐ Invincibility** - 5 saniye ölümsüzlük
   - Tüm hasarlara karşı bağışıklık
   - Altın parıltı efekti

4. **⏰ Slow Motion** - 4 saniye yavaş çekim
   - Oyun hızını %50 düşürür
   - Daha kolay kontrol

5. **💰 Double Coins** - 10 saniye çift coin
   - Her coin 2 değerinde
   - Hızlı altın kazanımı

6. **🚀 Speed Boost** - 6 saniye hız artışı
   - %30 daha hızlı koşma
   - Daha fazla puan

### 🎚️ Zorluk Seviyeleri
- **Easy** - Yeni başlayanlar için (0.7x hız)
- **Normal** - Standart deneyim (1.0x)
- **Hard** - Deneyimli oyuncular (1.3x)
- **Extreme** - Uzmanlar için (1.6x)
- **Nightmare** - İmkansıza yakın (2.0x)

### 📊 İstatistik Takibi
Oyun şunları kaydeder:
- En yüksek skor
- Toplam coin
- Toplam oyun sayısı
- Toplam ölüm sayısı
- Toplam oyun süresi
- Maksimum combo
- Level ilerlemesi
- Başarım ilerlemesi
- Günlük giriş streak'i

### 🎮 Kontroller
- **SPACE / UP / W** - Zıplama
- **DOWN / S** - Kayma
- **P / ESC** - Duraklat/Devam
- **R** - Yeniden Başlat (Game Over'da)

### 🔊 Ses Sistemi
- Zıplama sesi
- Coin toplama sesi
- Hasar sesi
- Power-up sesi
- Game over sesi
- Ayarlanabilir ses seviyeleri

## 📁 Proje Yapısı

```
RunnerGame/
├── Engine/
│   ├── GameEngine.cs (Ana oyun motoru)
│   ├── GameConfig.cs (Ayarlar)
│   ├── LevelSystem.cs (Level yönetimi)
│   ├── ComboSystem.cs (Combo mekanikleri)
│   ├── AchievementSystem.cs (Başarımlar)
│   ├── DailyChallengeSystem.cs (Günlük görevler)
│   ├── CameraSystem.cs (Kamera efektleri)
│   ├── ParticleSystem.cs (Parçacık efektleri)
│   ├── BackgroundManager.cs (Arka plan)
│   ├── SaveManager.cs (Kayıt sistemi)
│   ├── SoundManager.cs (Ses yönetimi)
│   └── ImageLoader.cs (Görsel yükleme)
│
├── Entities/
│   ├── Player.cs (Oyuncu karakteri)
│   ├── Obstacle.cs (Engeller)
│   ├── Coin.cs (Altınlar)
│   ├── PowerUp.cs (Güç artırıcılar)
│   └── BackgroundProp.cs (Arka plan nesneleri)
│
├── Assets/
│   ├── Images/
│   │   ├── player_run.png
│   │   ├── run_0.png, run_1.png, ... (Animasyon kareleri)
│   │   ├── obstacle.png
│   │   ├── coin.png
│   │   └── city_bg.png (Arka plan)
│   └── Audio/
│       ├── jump.wav
│       ├── coin.wav
│       ├── hit.wav
│       ├── powerup.wav
│       └── gameover.wav
│
├── MainWindow.axaml (UI tasarımı)
├── MainWindow.axaml.cs (UI mantığı)
├── App.axaml
├── App.axaml.cs
├── Program.cs
└── RunnerGame.csproj
```

## 🚀 Kurulum

### Gereksinimler
- .NET 9.0 SDK
- Avalonia UI 11.3.10
- NetCoreAudio 2.0.0

### Adımlar
1. Projeyi oluşturun:
```bash
dotnet new avalonia.app -n RunnerGame
```

2. Gerekli paketleri yükleyin:
```bash
dotnet add package NetCoreAudio --version 2.0.0
```

3. Dosyaları ilgili klasörlere kopyalayın

4. Assets klasörünü oluşturun ve görselleri ekleyin

5. Çalıştırın:
```bash
dotnet run
```

## 🤝 GitHub'da Paylaşma (Kaynak Kod / Düzenlenebilir)

Karşı tarafın projeyi açıp düzenleyebilmesi için en iyi yöntem GitHub repo paylaşımıdır.

### 1) Repo'yu klonlayıp çalıştırma

```bash
git clone <REPO_URL>
cd RunnerGame
dotnet run --project RunnerGame.csproj
```

### 2) Notlar
- `bin/`, `obj/` ve log dosyaları repoya konmaz (`.gitignore` ile hariç).
- `savegame.json` kişisel/local bir dosya olduğu için repoya konmaz.

## 🎨 Görsel Asset'leri Oluşturma

### Player Animasyonu
Karakter için 4-8 kare animasyon oluşturun:
- `run_0.png`, `run_1.png`, `run_2.png`, ...
- 64x64 piksel boyutunda
- PNG formatında transparency ile

### Engeller
- `obstacle.png` - 64x64 piksel kaktüs/bariyer
- Transparent background

### Coin
- `coin.png` - 32x32 piksel altın coin
- Parıltılı efekt

### Arka Plan
- `city_bg.png` - 800x450 piksel şehir silüeti
- Paralaks efekti için tasarlanmış

## 🎵 Ses Dosyaları

WAV formatında kısa ses efektleri:
- **jump.wav** - Yumuşak sıçrama sesi (~0.2s)
- **coin.wav** - Metalik ping sesi (~0.1s)
- **hit.wav** - Patlama/çarpma sesi (~0.3s)
- **powerup.wav** - Magic/güç sesi (~0.5s)
- **gameover.wav** - Üzgün melodi (~1.0s)

## 🔧 Özelleştirme

### GameConfig.cs'de Ayarlar
```csharp
// Fizik
public const double Gravity = 2500.0;
public const double JumpStrength = -950.0;

// Hız
public const double StartSpeed = 300.0;
public const double MaxSpeed = 1200.0;

// Power-up Süreleri
public const double ShieldDuration = 8.0;
public const double MagnetDuration = 8.0;
```

### Yeni Level Ekleme
`LevelSystem.cs` içinde `InitializeLevels()`:
```csharp
new LevelData(11, "Yeni Level", 5500, 300, 2.5, 2.5, "Açıklama")
```

### Yeni Başarım Ekleme
`AchievementSystem.cs` içinde `InitializeAchievements()`:
```csharp
new Achievement("id", "İsim", "Açıklama", AchievementType.Score, 1000, 50)
```

## 📈 Performans Optimizasyonları

- Delta time bazlı fizik (frame rate bağımsız)
- Particle limitleri (max 500)
- Akıllı spawn sistemi
- Ekran dışı nesneleri otomatik temizleme
- Object pooling için hazır yapı

## 🐛 Bilinen Sorunlar ve Çözümler

### Ses Çalmıyor
- Assets/Audio klasörünün doğru konumda olduğundan emin olun
- WAV dosyalarının doğru formatta olduğunu kontrol edin

### Görseller Görünmüyor
- .csproj'da `<AvaloniaResource Include="Assets\**" />` satırının olduğundan emin olun
- Build action'ın "AvaloniaResource" olarak ayarlandığını kontrol edin

### Performans Sorunları
- Particle limitini düşürün (GameConfig.MaxParticles)
- Timer interval'ı artırın (8ms -> 16ms)

## 🎯 Gelecek Özellikler (Roadmap)

- [ ] Multiplayer leaderboard
- [ ] Daha fazla karakter seçeneği
- [ ] Tema değişimi (gündüz/gece)
- [ ] Endless mod yanında story mode
- [ ] Mobil platform desteği
- [ ] Online ranking sistemi
- [ ] Sosyal medya entegrasyonu
- [ ] Replay sistemi
- [ ] Daha fazla power-up çeşidi

## 📄 Lisans

Bu proje MIT lisansı altındadır.

## 👨‍💻 Geliştirici Notları

Bu oyun modern game development prensipleriyle oluşturulmuştur:
- **Component-based architecture**
- **Event-driven design**
- **Separation of concerns**
- **Clean code principles**
- **Performance optimization**
- **Scalable systems**

---

**Oyunun tadını çıkarın! 🎮✨**
