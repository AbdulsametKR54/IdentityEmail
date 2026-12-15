# 📬 PostaKutum — E-posta ve Mesajlaşma Yönetim Paneli

**PostaKutum**, **ASP.NET Core MVC** ve **ASP.NET Core Identity** kullanılarak geliştirilmiş, kullanıcı bazlı veri izolasyonuna sahip web tabanlı bir e-posta ve mesajlaşma yönetim uygulamasıdır. Kullanıcıların mesajlarını kutular halinde organize edebileceği, etiket ve arama filtreleriyle hızlıca bulabileceği, profil ayarlarını yönetebileceği ve kişiselleştirilmiş gösterge paneli üzerinden mesaj trafiğini takip edebileceği şekilde kurgulanmıştır.

Bu proje, **M&Y Yazılım Eğitim Akademi Danışmanlık** eğitim sürecinde ASP.NET Core Identity, Entity Framework Core ve kurumsal panel tasarımını uygulamalı olarak öğrenmek ve pekiştirmek amacıyla geliştirilmiştir.

---

## 📸 Proje Görselleri

| Gösterge Paneli | Global Arama |
| :---: | :---: |
| ![Gösterge Paneli](IdentityEmail/docs/images/dashboard.jpg) | ![Global Arama](IdentityEmail/docs/images/search.jpg) |

| Gelen Kutusu | Mesaj Detayı |
| :---: | :---: |
| ![Gelen Kutusu](IdentityEmail/docs/images/inbox.jpg) | ![Mesaj Detayı](IdentityEmail/docs/images/message-detail.jpg) |

| Yeni Mesaj Oluşturma | Taslaklar |
| :---: | :---: |
| ![Yeni Mesaj](IdentityEmail/docs/images/create-message.jpg) | ![Taslaklar](IdentityEmail/docs/images/drafts.jpg) |

| Çöp Kutusu | Giriş Ekranı |
| :---: | :---: |
| ![Çöp Kutusu](IdentityEmail/docs/images/trash.jpg) | ![Giriş Ekranı](IdentityEmail/docs/images/login.jpg) |

| Kayıt Ekranı | Şifre Kontrolü / Güncelleme |
| :---: | :---: |
| ![Kayıt Ekranı](IdentityEmail/docs/images/register.jpg) | ![Şifre Kontrolü](IdentityEmail/docs/images/password-control.jpg) |

---

## ✨ Proje Özellikleri

### 🔐 1. Kullanıcı ve Hesap Yönetimi
- Kullanıcı kayıt, giriş ve güvenli oturum kapatma akışları
- ASP.NET Core Identity entegrasyonu ve oturum yönetimi
- Kullanıcıya özel veri izolasyonu (`UserManager<AppUser>`)
- Şifre sıfırlama ve profil ekranından şifre değiştirme
- Kullanıcı profil bilgilerinin ve profil fotoğrafının güncellenmesi (baş harfli avatar desteği)

### 📥 2. E-posta ve Mesaj Yönetimi
- Gelen kutusu (`Inbox`), gönderilen mesajlar (`SendBox`) ve taslaklar (`IsDraft`)
- Yıldızlı mesajlar (`MarkedMessage`) ve çöp kutusu (`DeletedMessage`)
- Mesaj detaylarını görüntüleme, yanıtlama ve iletme
- Taslak kaydetme, düzenleme, gönderme ve silme
- Okundu / okunmadı takibi, gönderen/alıcı bilgileri ve tarih kaydı
- Çöp kutusunda geri yükleme, tekil silme ve çöp kutusunu boşaltma

### 🗂️ 3. Kategoriler, Filtreleme ve Arama
- Mesajları kategorilere (etiketlere) ayırma ve kategori bazlı organizasyon
- Kişiye özel sol menü etiket listesi ve adet gösterimi
- Liste ekranlarında etiket seçimi + metin araması ile filtreleme ve filtre temizleme
- Tüm kutularda konu, içerik, kişi ve kategori bazlı global arama

### 📊 4. Kişiselleştirilmiş Gösterge Paneli (Dashboard)
- Gelen, gönderilen, okunmamış, yıldızlı, taslak ve silinen mesaj özet kartları
- `7 / 14 / 30 / 60` gün seçenekli mesaj trafiği grafiği (yalnızca mesaj olan günler)
- Etiket / kategori dağılımı (daire grafik) ile kutu ve okunma durumu grafikleri
- Grafik ve kart üzerinden ilgili sayfalara tıklanabilir yönlendirme

### 🎨 5. Kullanıcı Arayüzü
- Temiz ve düzenli panel navigasyonu
- Header üzerinden global arama ve kullanıcı menüsü erişimi
- Kullanıcı dostu form ve liste görünümleri

---

## 🛠️ Kullanılan Teknolojiler

| Teknoloji | Kullanım Amacı |
| :--- | :--- |
| **C#** | Ana programlama dili |
| **.NET / ASP.NET Core MVC** | Web uygulaması ve MVC mimarisi |
| **Entity Framework Core** | Veritabanı işlemleri ve ORM (Code First + Migrations) |
| **Microsoft SQL Server** | İlişkisel veritabanı |
| **ASP.NET Core Identity** | Kullanıcı ve kimlik yönetimi |
| **MailKit / MimeKit** | SMTP üzerinden e-posta işlemleri |
| **Tailwind CSS & Chart.js** | Arayüz stillendirme ve interaktif grafikler |
| **HTML5 / CSS3 / JavaScript** | Sayfa yapısı ve istemci tarafı etkileşimleri |

---

## 🏗️ Proje Mimarisi

Proje, **Model-View-Controller (MVC)** mimari yapısı kullanılarak geliştirilmiştir.

### Temel Bileşenler
- **Controllers:** HTTP isteklerini ve uygulama akışlarını yönetir (`DashboardController`, `MessageController`, `ProfileController`, `LoginController`).
- **Entities:** Veritabanında kullanılan varlıkları temsil eder (`AppUser`, `Message`, `Category`, `MessageUser`).
- **Models (ViewModels):** Controller ve View arasındaki veri aktarımını sağlar.
- **Context:** Entity Framework Core aracılığıyla veritabanı işlemlerini yönetir (`EmailContext`).
- **ViewComponents:** Tekrar eden veya kişiye özel dinamik menü/etiket bileşenlerini sunar.
- **Views:** Razor görünümleri ile kullanıcı arayüzünü oluşturur.
- **IdentityEmail/docs/images & wwwroot:** Dokümantasyon ekran görüntüleri, profil görselleri ve statik dosyaları barındırır.

---

## 🔒 Güvenlik

Projede kullanılan temel güvenlik ve yapılandırma mekanizmaları:
- ASP.NET Core Identity ile kullanıcı ve oturum yönetimi
- Şifre doğrulama ve güncelleme kontrolleri
- Kimlik doğrulama gerektiren sayfa/aksiyonların `[Authorize]` ile korunması
- POST işlemlerinde CSRF koruması (`[ValidateAntiForgeryToken]`)
- Kullanıcı bazlı veri sorguları ile yetkisiz veri erişiminin önlenmesi

> **Güvenlik notu:** SMTP bilgileri, uygulama şifreleri ve hassas yapılandırmalar herkese açık GitHub depolarında paylaşılmamalıdır; gerekli alanlar yer tutucu veya ortam değişkeni / User Secrets ile yönetilmelidir.

---

## 👨‍💻 Geliştirici

Bu proje, C#, ASP.NET Core MVC, .NET ve backend web geliştirme alanlarında kendimi geliştirmek amacıyla **Abdulsamet Kır** tarafından hazırlanmıştır.

- **GitHub:** [@AbdulsametKR54](https://github.com/AbdulsametKR54)
