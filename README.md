# YMH219 - ChatApp

| Ad Soyad | Öğrenci Numarası | Dersin Adı |
| :--- | :--- | :--- |
| [Melike Keke] | [250541003] | YMH219 |

C# Windows Forms kullanılarak geliştirilmiş TCP tabanlı temel sohbet uygulaması.

## Özellikler
- **Sunucu ve İstemci Modu:** Belirtilen port üzerinden sunucu başlatma ve IP/Port bilgisiyle sunucuya bağlanma.
- **Gerçek Zamanlı Mesajlaşma:** `TcpClient`, `TcpListener` ve `NetworkStream` üzerinden mesaj gönderme ve alma.
- **Sohbet Ekranını Temizleme:** Sohbet geçmişini tek tıkla temizleme (`Temizle` butonu).
- **Sohbeti `.txt` Dosyasına Kaydetme:** Sohbet geçmişini metin belgesi olarak bilgisayara kaydetme (`Kaydet` butonu).

## Kullanım
1. Projeyi Visual Studio ile açın ve çalıştırın.
2. Sunucu tarafında port numarasını girip **Sunucuyu Başlat** butonuna basın.
3. İstemci tarafında IP ve port bilgisini girip **Bağlan** butonuna basın.
4. Mesaj kutusuna yazarak **Gönder** butonu veya `Enter` tuşu ile mesajlaşın.

## Ekran Görüntüleri

### 1. Sunucu ve İstemci Bağlantısı
![Ekran Görüntüsü 1](resim1.png)

### 2. Gerçek Zamanlı Mesajlaşma
![Ekran Görüntüsü 2](resim2.png)

### 3. Sohbet Geçmişini Kaydetme ve Temizleme
![Ekran Görüntüsü 3](resim3.png)
