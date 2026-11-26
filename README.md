# YMH219 - İstemci-Sunucu Chat Uygulaması

Nesne Tabanlı Programlama (YMH 219) dersi ek uygulama ödevi.
TCP/IP üzerinden çalışan, bir sunucu ve birden fazla istemciden oluşan basit bir sohbet uygulamasıdır.
Çözüm iki Windows Forms projesi içerir: **ChatServer** ve **ChatClient**.

## Kullanılan Teknolojiler

- C# / .NET 10 (net10.0-windows), Windows Forms
- `TcpListener`, `TcpClient`, `NetworkStream`
- `StreamReader` / `StreamWriter` (UTF-8, satır tabanlı protokol)
- `async` / `await` ile asenkron bağlantı kabulü ve mesaj okuma
- Harici NuGet paketi kullanılmamıştır.

## Kurulum ve Çalıştırma

1. Depoyu klonlayın: `git clone https://github.com/yusufdursn0/YMH219-ChatApp.git`
2. `YMH219-ChatApp.sln` dosyasını Visual Studio ile açın.
3. Çözüme sağ tık > **Başlangıç Projelerini Yapılandır** > *Birden çok başlangıç projesi* seçip
   ChatServer ve ChatClient'ı **Başlat** yapın (veya önce sunucuyu, sonra istemciyi ayrı ayrı çalıştırın).
4. Sunucuda port seçip **Sunucuyu Başlat**'a basın (varsayılan 5000).
5. İstemcide sunucu adresi (aynı bilgisayar için `127.0.0.1`, yerel ağ için sunucunun IP adresi), port ve kullanıcı adı girip **Bağlan**'a basın.
   Birden fazla istemci için ChatClient.exe birden fazla kez açılabilir.

Komut satırından:

```
dotnet run --project ChatServer
dotnet run --project ChatClient
```

> Yerel ağda farklı bilgisayardan bağlanırken Windows Güvenlik Duvarı sunucu için izin isteyebilir.

## Temel Özellikler

**Sunucu**
- Belirtilen portta istemci bağlantılarını kabul eder.
- Bağlı istemcileri **kullanıcı adı, IP:Port ve bağlanma saati** ile listeler.
- Gelen mesajları tüm istemcilere dağıtır, katılma/ayrılma bilgisini duyurur.
- Aynı kullanıcı adıyla ikinci bağlantıyı reddeder.
- Sunucu kayıtlarını / mesaj geçmişini dosyaya kaydedebilir.

**İstemci**
- Kullanıcı adı ile bağlanma, **Bağlan / Mesaj Gönder / Bağlantıyı Kes** işlevleri.
- Mesajlar zaman bilgisiyle ve renkli gösterilir (kendi mesajı, diğerleri, sistem, özel mesaj).
- Çevrimiçi kullanıcı listesi.
- **Özel mesaj:** "Alıcı" listesinden bir kullanıcı seçilerek sadece ona mesaj gönderilebilir.
- Mesaj geçmişini `.txt` dosyasına kaydetme.
- Sunucu kapanırsa veya bağlantı koparsa uygulama kapanmaz, kullanıcıya bildirilir.

### Protokol

Her mesaj tek satırdır, alanlar `|` ile ayrılır:

| Yön | Mesaj |
|-----|-------|
| İstemci → Sunucu | `NAME\|kullanici`, `MSG\|metin`, `PM\|alici\|metin` |
| Sunucu → İstemci | `MSG\|saat\|gonderen\|metin`, `PM\|saat\|gonderen\|metin`, `SYS\|saat\|metin`, `USERS\|ad1,ad2`, `ERR\|metin` |

## Sınıf Yapısı

| Proje | Sınıf | Görevi |
|-------|-------|--------|
| ChatServer | `TcpChatServer` | Dinleme, istemci kabulü, mesaj dağıtma, kullanıcı listesi |
| ChatServer | `ClientConnection` | Bir istemcinin bağlantısı, kullanıcı adı, adres ve bağlanma zamanı |
| ChatServer | `ServerForm` | Sunucu arayüzü |
| ChatClient | `TcpChatClient` | Sunucuya bağlanma, mesaj gönderme, gelen mesajları olay ile bildirme |
| ChatClient | `ClientForm` | İstemci arayüzü |

## Ekran Görüntüleri

**Sunucu: bağlı istemciler ve mesaj geçmişi**

![Sunucu](screenshots/sunucu.png)

**İstemci: genel ve özel mesajlar**

![İstemci](screenshots/istemci.png)

**Sunucu kapandığında istemcinin bilgilendirilmesi**

![Sunucu kapandı](screenshots/sunucu-kapandi.png)

## Bilinen Sınırlamalar / Geliştirme Notları

- Mesajlar şifrelenmeden düz metin olarak gönderilir (ders kapsamında yerel ağ için).
- Tek bir ortak sohbet odası vardır; ayrı odalar yoktur.
- Kullanıcı adında `|` ve `,` karakterleri protokolü bozduğu için kullanılamaz.

## Öğrenci

- **Ad Soyad:** Yusuf Dursun
- **Öğrenci No:** 230541104
