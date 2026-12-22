# Unity VR / AR Projeleri

Unity ile hazırladığım mobil, sanal gerçeklik (VR), artırılmış gerçeklik (AR) ve PC ders projeleri.

> Ders projeleri · Bahar 2026 · Unity 6 (6000.0.67f1)

| # | Proje | Platform | Ne yapıyor |
|---|---|---|---|
| 1 | **Mobil oyun** | Android | Ekrandaki joystick ile köyde dolaşıp küreleri topluyorsun. Zıplama, puan, gündüz / gece ve yağmur düğmeleri var. |
| 2 | **VR şehir** | Android, Google Cardboard | Kumanda gerekmiyor: aşağı bakınca yürüyor, yukarı bakınca zıplıyor. Yürürken ayak sesi çalıyor. |
| 3 | **AR sahne** | Android, Vuforia | Telefon kamerasıyla tanıtılan görselin üzerinde 3B sahne. Gündüz / gece ve yağmur düğmeyle değişiyor. |
| 4 | **AR kitap** | Android, Vuforia | Beş görsel hedef: bina, araç, şehir, hareketli köpek ve video. Ek kod yazılmadı, Unity ve Vuforia bileşenleriyle kuruldu. |
| 5 | **PC oyunu** | Windows | İki sahneli 3B ortam, düğmeyle sahneler arasında geçiş. |

## Bu depoda ne var

Projelere eklenen C# kodları, proje proje klasörlenmiş hâlde. Projelerin tamamı burada **değil**:
sahnelerde başkalarına ait hazır 3B modeller ve paketler kullanıldığı için bunlar paylaşılmadı.
Bu yüzden depo tek başına Unity'de açılıp çalıştırılamaz.

Sahne kurulumu, bileşenlerin bağlanması ve telefona yükleme Unity içinde yapıldı.

## Kodlardan birkaçı

| Dosya | Görevi |
|---|---|
| `1-mobil-oyun/MobilePlayerController.cs` | Karakterin yürümesi, zıplaması ve kamera takibi |
| `1-mobil-oyun/VirtualJoystick.cs` | Dokunmatik ekran joystick'i |
| `1-mobil-oyun/ScoreManager.cs` | Puan ve görev yazıları |
| `2-vr-sehir/Look.cs` | Baş hareketiyle yürüme ve zıplama |
| `3-ar-sahne/WeatherSwitcher.cs` | Gündüz / gece / yağmur geçişi |

## Kullanılan araçlar

Unity 6 · Universal Render Pipeline · Google Cardboard XR Plugin · Vuforia Engine 11.4
