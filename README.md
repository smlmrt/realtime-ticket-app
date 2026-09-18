# 🎫 TicketChatApp - Gerçek Zamanlı Müşteri Hizmetleri Platformu

Bu proje, ASP.NET Core MVC ve **SignalR** teknolojileri kullanılarak geliştirilmiş, gerçek zamanlı (real-time) bir müşteri destek ve anlık mesajlaşma platformudur. Kullanıcıların destek talebi (ticket) oluşturabildiği ve yöneticilerle (admin) sayfayı yenilemeye gerek kalmadan anlık olarak sohbet edebildiği role dayalı (role-based) bir mimariye sahiptir.

## 🚀 Öne Çıkan Özellikler

- **Gerçek Zamanlı Mesajlaşma (SignalR):** WebSockets üzerinden çalışan SignalR altyapısı sayesinde mesajlar anında karşı tarafın ekranına iletilir.
- **Rol Bazlı Yetkilendirme (Role-Based UI):** Cookie Authentication kullanılarak `Admin` ve `Customer` rolleri ayrıştırılmıştır. Müşteriler sadece kendi taleplerini görebilirken, Admin tüm sisteme hakimdir.
- **Özel Sohbet Odaları (SignalR Groups):** Her destek talebi (ticket) kendi içinde izole edilmiş bir SignalR grubudur. Mesajlar sadece o odadaki kişilere iletilir.
- **Code-First Veritabanı:** Entity Framework Core kullanılarak ilişkisel veritabanı (User, Ticket, Message) tasarlanmış ve SQLite üzerinde yapılandırılmıştır.

## 🛠️ Kullanılan Teknolojiler

- **Backend:** C#, ASP.NET Core MVC (.NET 10)
- **Gerçek Zamanlı İletişim:** Microsoft SignalR
- **Veritabanı & ORM:** SQLite, Entity Framework Core
- **Kimlik Doğrulama:** Cookie Authentication (Claim tabanlı)
- **Frontend:** HTML5, CSS3, Bootstrap 5, Vanilla JavaScript

## 📂 Veritabanı Mimarisi (Modeller)
Sistem 3 temel tablo üzerine inşa edilmiştir:
1. **User:** Sistemi kullanan Müşteri ve Yöneticiler.
2. **Ticket:** Açılan destek talepleri (User ile bire-çok ilişkili).
3. **Message:** Taleplerin içindeki anlık mesajlar (User ve Ticket ile ilişkili).

## 💻 Projeyi Kendi Bilgisayarında Çalıştırma

Projeyi yerel ortamınızda çalıştırmak için aşağıdaki adımları izleyebilirsiniz:

**1. Depoyu klonlayın:**
```bash
git clone https://github.com/smlmrt/realtime-ticket-app.git
cd realtime-ticket-app
```

**2. Bağımlılıkları yükleyin ve veritabanını oluşturun:**
```bash
dotnet restore
dotnet ef database update
```

**3. Uygulamayı çalıştırın:**
```bash
dotnet run
```

Uygulama `http://localhost:5107` adresinde açılır.

### 🔑 Demo Kullanıcılar

Veritabanında kullanıcı yoksa uygulama açılışta aşağıdaki hesapları otomatik oluşturur:

| Kullanıcı Adı | Şifre | Rol |
|---------------|-------|-----|
| `admin` | `123` | Admin |
| `musteri` | `123` | Customer |

> Not: Şifreler demo amaçlı düz metin olarak saklanmaktadır; gerçek kullanımda hash'lenmelidir.

## 🔌 Sayfalar ve Uç Noktalar

| Adres | Açıklama |
|-------|----------|
| `/Auth/Login` | Giriş sayfası |
| `/Auth/Logout` | Çıkış |
| `/Home/Index` | Talep listesi ve yeni talep formu |
| `/Home/CreateTicket` (POST) | Yeni talep oluşturur |
| `/Ticket/Detail/{id}` | Talep detayı ve canlı sohbet |
| `/chatHub` | SignalR hub'ı (`JoinTicketGroup`, `SendMessage`, `ReceiveMessage`) |

## 📁 Proje Yapısı

```
TicketChatApp/
├── Controllers/
│   ├── AuthController.cs
│   ├── HomeController.cs
│   └── TicketController.cs
├── Hubs/ChatHub.cs          # SignalR hub
├── Data/AppDbContext.cs
├── Models/                  # User, Ticket, Message
├── Views/
├── Migrations/
└── Program.cs               # Auth, SignalR ve seed ayarları
```
