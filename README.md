# 🌬️ AirDesktop - Powered by AirConnect

[![Platform](https://img.shields.io/badge/windows-platform?style=for-the-badge&label=platform&labelColor=21262d&color=6e7681)](https://www.windows.com) [![OS](https://img.shields.io/badge/10/11-level?style=for-the-badge&logo=windows&logoColor=3cd382&label=Version&labelColor=21262d&color=ff663b)](https://www.windows.com) [![Release](https://img.shields.io/github/v/release/RRechz/AirDesktop?display_name=tag&style=for-the-badge&logo=github&labelColor=21262d&color=1f6feb)](https://github.com/RRechz/AirDesktop/releases)

**AirDesktop**, bulut sunucularına bel bağlamadan cihazlarınız arasında kusursuz bir veri köprüsü kuran, minimalist ve yapay zeka destekli yerel (local-first) çalışma alanıdır. 

AirNote mobil uygulamasının masaüstü partneri olarak tasarlanmış olup, WinUI 3 (.NET 8) mimarisinin tüm gücünü ve akıcılığını kullanır.

![AirDesktop Banner](https://img.shields.io/badge/WinUI_3-0078D4?style=for-the-badge&logo=windows&logoColor=white) ![.NET 8](https://img.shields.io/badge/.NET_8-512BD4?style=for-the-badge&logo=dotnet&logoColor=white) ![Local First](https://img.shields.io/badge/Local_First-10B981?style=for-the-badge&logo=shield&logoColor=white) ![AI Powered](https://img.shields.io/badge/AI_Powered_by_Kai-F59E0B?style=for-the-badge&logo=googlebard&logoColor=white)

---

## ✨ Öne Çıkan Özellikler

### 📡 AirConnect Merkezi (Bulutsuz Senkronizasyon)
Verileriniz size aittir. AirDesktop, hiçbir üçüncü parti bulut sunucusu kullanmaz. Wi-Fi veya Hotspot üzerinden **UDP Broadcast** ve **TCP Streams** kullanarak cihazlarınızı yerel ağda otomatik bulur ve eşleştirir.
* **Live Notes (Canlı Akış):** Telefonda yazılan her harf, saniyesinde masaüstü ekranınıza yansır.
* **Dinamik Dashboard:** Bağlantı sürelerini, senkronize edilen not sayılarını ve cihaz IP'lerini anlık olarak izleyin.

### 🤖 Kai: Tam Yetkili AI Asistanı
Sadece metin üreten bir bot değil; notlarınızı okuyabilen, düzenleyebilen ve onlarla etkileşime giren tam yetkili bir eküri.
* **Akıllı Aksiyon Planları:** Kai sizden aldığı komutlarla not oluşturabilir, silebilir veya klasörleyebilir (JSON tabanlı aksiyon mimarisi).
* **Farklı Personalar:** İhtiyacınıza göre Kai'yi *Academic Researcher*, *Creative Mind* veya *Professional Strategist* olarak yapılandırın.

### 🎨 Minimalist ve Odak Odaklı Arayüz
Gereksiz detaylardan arındırılmış, dikkatinizi sadece işinize vermenizi sağlayan monokromatik (siyah & beyaz) esintili temiz arayüz.

---

## 🚀 Kurulum (Beta Sürümü)

Uygulamayı derlemekle uğraşmadan hemen denemek isterseniz:
1. [Releases](https://github.com/RRechz/AirDesktop/releases/latest) sekmesine gidin.
2. En güncel `AirDesktop_Setup.exe` dosyasını indirin.
3. Çift tıklayarak saniyeler içinde kurulumu tamamlayın. (Gerekli tüm Windows App SDK bileşenleri otomatik olarak ayarlanır).

NOT: Uygulama şu anda resmi olarak sadece Türkçe dilini desteklemektedir.  
NOTE: The application currently officially supports only the Turkish language.

---

## 👨‍💻Developed by
* Mustafa Burak "RRechz" Özcan

## 🛠️ Geliştiriciler İçin

Projeyi kendi makinenizde derlemek ve geliştirmek istiyorsanız (Lisans şartları çerçevesinde):

### Gereksinimler
* [Visual Studio 2022](https://visualstudio.microsoft.com/) veya [VS Code](https://code.visualstudio.com/)
* .NET 8.0 SDK
* Windows App SDK / WinUI 3 iş yükleri

### Çalıştırma
```bash
# Depoyu klonlayın
git clone [https://github.com/RRechz/AirDesktop.git](https://github.com/RRechz/AirDesktop.git)

# Klasöre girin
cd AirDesktop

# Projeyi çalıştırın
dotnet run