# Speech-to-Text ve Text-to-Speech Uygulaması

Yazılan metni sesli okuyan (TTS) ve mikrofondan alınan konuşmayı metne dönüştüren (STT) Windows Forms uygulaması.

## Kullanılan Teknolojiler

- C# / .NET 8 (`net8.0-windows`), Windows Forms
- NuGet: **System.Speech 8.0.0** (`SpeechSynthesizer`, `SpeechRecognitionEngine`, `DictationGrammar`)

## Kurulum ve Çalıştırma

**Gereksinimler:** Windows 10/11, Visual Studio 2022 (".NET masaüstü geliştirme" iş yükü) veya .NET 8 SDK.

1. `SpeechApp/SpeechApp.csproj` dosyasını Visual Studio 2022 ile açın (NuGet paketi otomatik yüklenir).
2. `F5` ile çalıştırın.
3. Üst bölüme metin yazıp **Oku**, **Duraklat/Devam**, **Durdur**, **Temizle** butonlarını kullanın.
4. Alt bölümde dili seçip **Dinlemeye Başla** ile konuşun; tanınan metin kutuya aktarılır.

> Konuşma tanıma için Windows'ta bir konuşma tanıma dili yüklü olmalıdır: *Ayarlar → Saat ve dil → Konuşma*. System.Speech masaüstü tanıyıcısı genellikle **English (United States)** ile gelir; Türkçe tanıyıcı Windows'ta bulunmayabilir.

## Temel Özellikler

- TTS: Başlat, Duraklat/Devam, Durdur, Temizle.
- Yüklü ses seçimi ve konuşma hızı ayarı.
- STT: mikrofondan sürekli dikte, anlık tahmin ("Algılanıyor...") gösterimi.
- Tanınan cümleler **zaman damgası ve güven oranı** ile listelenir; .txt dosyasına kaydedilebilir.
- Mikrofon yoksa veya dil yüklü değilse anlaşılır hata mesajı.
- Durum çubuğunda hangi işlemin aktif olduğu (Okunuyor / Duraklatıldı / DİNLENİYOR) gösterilir.

## Nesne Tabanlı Tasarım

| Sınıf | Görev |
|---|---|
| `Services/TextToSpeechService` | SpeechSynthesizer sarmalayıcı, durum yönetimi (`Idle/Speaking/Paused`) |
| `Services/SpeechToTextService` | SpeechRecognitionEngine sarmalayıcı, olaylar, hata yönetimi |
| `MainForm` | Arayüz, olay bağlama, durum göstergesi |

## Bilinen Sınırlamalar / Geliştirme Notları

- System.Speech yalnızca Windows'ta çalışır.
- Tanıma doğruluğu mikrofon kalitesine ve yüklü dile bağlıdır.

## Ekran Görüntüleri

![Ekran görüntüsü 1](docs/screenshot1.png)
![Ekran görüntüsü 2](docs/screenshot2.png)

## Öğrenci

- **Ad Soyad:** Edanur Yasak
- **Öğrenci No:** 250541018
- **Ders:** YMH219 Nesne Tabanlı Programlama
