ASP.NET MVC – N Katmanlı  Projesi

Bu proje, Murat Yücedağ tarafından hazırlanan ve YouTube’da yayınlanan “ASP.NET MVC Proje Kampı (100 Ders)” serisi tamamlanarak geliştirilmiştir.
Eğitim süreci boyunca edinilen bilgiler uygulanmış, proje birebir takip edilmekle kalmayıp geliştirilmeye ve genişletilmeye açık bir yapı hedeflenmiştir.

Uygulama,  kullanıcıların başlıklar altında içerik (entry) girebildiği, yetkilendirme sistemine sahip, ASP.NET MVC mimarisi kullanılarak geliştirilmiş kapsamlı bir web uygulamasıdır.

🧩 Proje Mimarisi

Proje, N Katmanlı Mimari prensiplerine uygun olarak geliştirilmiştir.

Katmanlar:

Entity Layer → Veritabanı tablolarını temsil eden sınıflar

Data Access Layer (DAL) → Entity Framework ile veritabanı işlemleri

Business Layer → İş kuralları ve validasyonlar

Presentation Layer (MVC) → Kullanıcı arayüzü (Admin, Yazar, Vitrin)

Bu yapı sayesinde:

Kod okunabilirliği artırılmış

Bakımı ve geliştirilmesi kolaylaştırılmış

SOLID prensiplerine uygunluk sağlanmıştır

📌 Uygulama Bölümleri
🔐 Admin Paneli

Admin rolüne sahip kullanıcılar için geliştirilmiş yönetim panelidir.

Admin paneli üzerinden:

📂 Kategori ekleme, silme, güncelleme (CRUD)

📝 Başlık (Topic) yönetimi

👤 Yazar (Author) yönetimi

✉️ Kullanıcılar arası mesajlaşma sistemi

⚠️ Yetkilendirme ve rol kontrolü

işlemleri gerçekleştirilebilmektedir.

✍️ Yazar Paneli

Yazar rolüne sahip kullanıcıların içerik üretebildiği paneldir.

Yazar panelinde:

👤 Profil bilgilerini düzenleme

📝 İstenilen başlık altında entry oluşturma

📋 Kendi yazdığı entry’leri listeleme

✉️ Mesaj gönderme ve alma

özellikleri bulunmaktadır.

🌐 Vitrin (Public Alan)

Sisteme giriş yapmayan kullanıcılar için oluşturulmuş bilgilendirme alanıdır.

Vitrin bölümünde:

📖 Proje hakkında genel bilgilendirme

🚀 Projenin geliştirme süreci

🛠 Kullanılan teknolojilerin tanıtımı

yer almaktadır.

⭐ Proje Özellikleri

✔ ASP.NET MVC 5 mimarisi

✔ N Katmanlı Mimari

✔ Entity Framework – Code First yaklaşımı

✔ CRUD (Create, Read, Update, Delete) işlemleri

✔ Admin & Yazar rol bazlı yetkilendirme

✔ Authentication & Authorize kullanımı

✔ Fluent Validation ile doğrulama kuralları

✔ Kullanıcılar arası mesajlaşma sistemi

✔ Session ile oturum yönetimi

✔ Partial View kullanımı

✔ Custom Error Page (404, 403 vb.)

✔ LINQ ile veri sorgulama

✔ SOLID prensiplerine uygun yapı

🛠 Kullanılan Teknolojiler ve Araçlar

ASP.NET MVC 5

C#

MSSQL

Entity Framework (Code First)

LINQ

Fluent Validation

N Katmanlı Mimari

Partial View

Authentication & Authorization

Session Management

SOLID Prensipleri

🎯 Projenin Amacı

Bu projenin amacı:

ASP.NET MVC mimarisini derinlemesine öğrenmek

N Katmanlı Mimari kullanımını pekiştirmek

Gerçek hayatta kullanılabilecek ölçeklenebilir bir yapı kurmak

Backend geliştirme yetkinliklerini artırmaktır

🚀 Geliştirmeye Açık Alanlar

🔔 Bildirim sistemi

🔍 Gelişmiş arama ve filtreleme

📊 Admin paneli için raporlama

🌍 Çoklu dil desteği

🔐 JWT tabanlı modern kimlik doğrulama
PROJEDEN GÖRSELLER
<img width="1924" height="875" alt="Ekran Görüntüsü (433)" src="https://github.com/user-attachments/assets/c8da4140-0240-4a5f-8bbf-883cad4a78b1" />
<img width="1916" height="848" alt="Ekran Görüntüsü (434)" src="https://github.com/user-attachments/assets/adbac5e1-a09b-47af-8a99-c1483845bee7" />
<img width="1926" height="665" alt="Ekran Görüntüsü (435)" src="https://github.com/user-attachments/assets/dbf39407-1ebf-4f2c-aa0c-fe52a2cf90f1" />
<img width="1910" height="604" alt="Ekran Görüntüsü (436)" src="https://github.com/user-attachments/assets/f248fa25-9c51-4c68-9400-1d2083a17ceb" />


👤 Geliştirici

Umut Can Yavru
Bilgisayar Mühendisi
Backend Odaklı Full Stack Developer
