Delta Time ve Ses Yöneticisi başarıyla eklendi.

Yapılan değişiklikler:
1.  **Delta Time Entegrasyonu:**
    *   `GameConfig` sınıfı oluşturuldu, tüm oyun ayarları (Hız, Yerçekimi vb.) buraya toplandı.
    *   Oyun döngüsü (`GameLoop`) artık geçen süreyi (`deltaTime`) hesaplıyor.
    *   Tüm hareketler (Karakter, Engeller, Coinler, Arka Plan) saniye bazlı hesaplanıyor. Bu sayede oyun her bilgisayarda aynı hızda ve akıcı çalışacak.

2.  **Sound Manager (Ses Sistemi):**
    *   `NetCoreAudio` kütüphanesi projeye eklendi.
    *   `SoundManager` sınıfı oluşturuldu. Çoklu ses çalabilmesi için havuz (pool) mantığı kuruldu.
    *   Zıplama, Altın Toplama, Çarpma ve Game Over durumlarına ses efektleri bağlandı.

**⚠️ Önemli Not:**
Seslerin çalışması için `RunnerGame/Assets/Audio` klasörüne şu dosyaları (.wav formatında) eklemeniz gerekmektedir:
*   `jump.wav`
*   `coin.wav`
*   `hit.wav`
*   `powerup.wav`
*   `gameover.wav`

Dosyalar yoksa oyun hatasız çalışır ancak ses çıkmaz. İyi oyunlar!