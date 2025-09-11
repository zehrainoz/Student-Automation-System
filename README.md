Student Automation System

Basit bir öğrenci otomasyon sistemi örneği.
Backend .NET 8 ile, frontend ise sade HTML/JS/CSS ile geliştirilmiştir.
Kullanıcılar kayıt olabilir ve giriş yapabilir (Admin, Teacher, Student).

Not: Dashboard veya kullanıcı listeleme özelliği henüz eklenmemiştir.

Proje Açıklaması

Bu proje, kullanıcıların (Admin, Teacher, Student) kayıt olabileceği ve giriş yapabileceği basit bir sistemdir.
Backend, PostgreSQL veritabanına bağlanır ve REST API sağlar.
Frontend ise fetch API ile backend’e istek atarak login/register işlemlerini gerçekleştirir.

Kurulum ve Çalıştırma Adımları

Veritabanı

appsettings.json dosyasındaki connection string’i kendi bilgilerinize göre güncelleyin:

"ConnectionStrings": {
"DefaultConnection": "Host=localhost;Database=StudentAutomationSystem;Username=postgres;Password=yourpassword"
}

Migration ile tabloları oluşturun:
dotnet ef database update

Backend

Backend klasörüne gidin:
cd StudentAutomationSystem.Api

Projeyi çalıştırın:
dotnet run

Backend varsayılan olarak http://localhost:5085
 üzerinde çalışır.

Frontend

frontend klasöründe bulunan index.html dosyasını tarayıcıda açın (çift tıklamanız yeterlidir).

Frontend, login ve register işlemleri için backend API’sine fetch ile bağlanır.

Kullanıcı Test Bilgileri

Role | UserName | Password | FullName | Email | Ekstra
Admin | admin1 | 123456 | Admin Example | admin@example.com
 | -
Teacher | teacher1 | 123456 | Teacher Example | teacher@example.com
 | Branch: Math
Student | student1 | 123456 | Student Example | student@example.com
 | StudentNumber: S123

API Endpointleri

Endpoint Method Açıklama
/register POST Yeni kullanıcı kaydı
/login POST Kullanıcı girişi

Örnek JSON - Register:
{
"userName": "admin1",
"password": "123456",
"fullName": "Admin Example",
"email": "admin@example.com
",
"role": "Admin"
}

Örnek JSON - Login:
{
"userName": "admin1",
"password": "123456"
}

Frontend Yapısı

frontend/
index.html → Login ve register formu
app.js → Backend API’sine fetch ile istek gönderir
style.css → Basit stil dosyası

Not: Frontend basit bir HTML/JS yapısıdır; modern framework (React, Angular, vb.) kullanılmamıştır.

Önemli Notlar

Backend ve frontend aynı makinede çalışmalıdır.

Frontend sadece login ve register işlemlerini destekler.

Dashboard veya kullanıcı listeleme özelliği şu anda mevcut değildir.

Sorun yaşarsanız:

Backend’in çalıştığından emin olun.

Doğru port üzerinde olup olmadığını kontrol edin.

API’yi curl veya Invoke-WebRequest ile test edebilirsiniz.

Commit ve Versiyon Notları

Kullanıcı kayıt ve login işlemleri test edilmiştir.

Admin, Teacher ve Student rolleri doğru şekilde veri tabanına kaydedilmektedir.

Parolalar SHA256 ile hashlenmektedir.

Frontend sadece test amaçlı basit fetch işlemleri için hazırlanmıştır.
