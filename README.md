# KaraKedi Veteriner Kliniği — Randevu ve Hasta Takip Sistemi

Sakarya Üniversitesi **Web Programlama** dersi (2026–2027) kapsamında geliştirilen, **ASP.NET Core MVC (.NET 10 LTS)** tabanlı modern veteriner kliniği yönetim, randevu ve hasta takip sistemidir.

## Kullanılan Teknolojiler
- **Backend:** ASP.NET Core MVC & Web API (.NET 10 LTS)
- **Veritabanı & ORM:** SQLite, Entity Framework Core
- **Kimlik Doğrulama:** ASP.NET Core Identity (Rol Bazlı Yetkilendirme: Admin, Veteriner, Üye)
- **Frontend:** Bootstrap 5, Bootstrap Icons, Plus Jakarta Sans
- **Entegrasyon:** Shared Service Layer (IClinicService), REST API, JSON-RPC 2.0 MCP Server

## Temel Özellikler
- **Yönetim Paneli (Admin):** Klinik, hizmet ve veteriner hekim (uzmanlık, hizmet eşleştirme ve çalışma saatleri) yönetimi.
- **Evcil Hayvan ve Aşı Takibi (Üye):** Sahiplik doğrulamalı (OwnerId / IDOR korumalı) dijital sağlık karnesi ve aşı geçmişi.
- **Akıllı Randevu Sistemi:** Hekim çalışma saatlerine uygunluk kontrolü ve çakışma tespiti (Conflict Detection).
- **Veteriner Hekim Paneli (Veteriner):** Randevuları onaylama/reddetme/tamamlama ve muayene notu ekleme.
- **REST API (/api/clinic):** DTO ve LINQ sorgularıyla klinikler, hizmetler, hekimler, randevular ve uygun saatler.
- **MCP Server (/api/mcp):** Yapay zeka ajanları için IClinicService katmanını paylaşan JSON-RPC 2.0 araçları.

## Varsayılan Yönetici Hesabı
- **E-posta:** b241200554@sakarya.edu.tr
- **Şifre:** sau

## Çalıştırma
dotnet run --project KaraKediPetShop.Web
Tarayıcıdan http://localhost:5175 adresine giderek uygulamayı kullanabilirsiniz.
