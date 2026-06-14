# Hızlı Dosya Arama Aracı (FastGrep)

Bu proje, Görsel Programlama Uygulamaları dersi final ödevi kapsamında geliştirilmiş, terminal tabanlı çalışan hızlı bir dosya arama aracıdır. Sistem programlama dersi alınmadığı için proje tamamen amaca yönelik, hafif ve optimize bir dosya arama motoru mimarisiyle kurulmuştur.

## 🚀 Özellikler
- **Akıllı Klasör Tanıma:** Giriş olarak "İndirilenler" veya "Masaüstü" yazıldığında, program arka planda kullanıcının tam dizin yolunu (`C:\Users\...`) otomatik olarak tespit eder.
- **Maksimum Performans:** `EnumerateFiles` yapısı kullanılarak dosyalar belleğe (RAM) yüklenmeden akış esnasında taranır. Bu sayede binlerce dosya şimşek hızında işlenir.
- **Görsel Geri Bildirim:** Tam eşleşen dosyalar terminal ekranında camgöbeği (Cyan) renginde net bir şekilde listelenir.
- **Harf Hatası Toleransı (Yakın İsim Arama):** Geliştirilmiş benzerlik algoritması sayesinde, aranan kelime 1-2 harf hatalı yazılsa bile isminde %70'in üzerinde benzerlik taşıyan dosyaları bulur ve sarı renkle "Bunu mu aradınız?" mantığıyla listeler.
- **Performans Ölçümü:** Arama işlemi bittiğinde tam olarak kaç saniye ve salise sürdüğünü hassas bir kronometre (`Stopwatch`) ile ekrana raporlar.

## 💻 Kurulum ve Çalıştırma Komutları

Projeyi yerel bilgisayarınızda derlemek ve çalıştırmak için aşağıdaki komutları terminal / komut satırı üzerinden sırasıyla çalıştırabilirsiniz:

1. **Projeyi Klonlayın:**
   git clone https://github.com/magicrainn/FastGrep.git

2. **Proje Dizinine Gidin:**
   cd FastGrep/ConsoleApp3

3. **Projeyi Çalıştırın:**
   dotnet run
