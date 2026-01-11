# .NET 9 REST API Projesi

Bu proje, .NET 9 kullanılarak geliştirilmiş, katmanlı mimari yapısına sahip, RESTful API standartlarına uygun bir web API projesidir.

## 📋 Proje Açıklaması

Bu API, ürün yönetimi, kategori yönetimi, kullanıcı yönetimi ve yorum sistemi içeren kapsamlı bir e-ticaret backend uygulamasıdır. JWT tabanlı authentication, soft delete, seed data ve Swagger dokümantasyonu gibi modern özellikler içerir.

## ⚡ Hızlı Başlangıç

Projeyi kendi bilgisayarınızda çalıştırmak için aşağıdaki adımları takip edin:

### Gereksinimler
- ✅ .NET 9 SDK ([İndir](https://dotnet.microsoft.com/download/dotnet/9.0))
- ✅ Git ([İndir](https://git-scm.com/downloads))
- ✅ Bir kod editörü (Visual Studio, VS Code, Rider vb.)

> **Not:** Proje SQLite veritabanı kullanıyor - ek veritabanı kurulumu gerekmez!

### 📥 Kurulum Adımları

#### 1️⃣ Projeyi Klonlayın
```bash
git clone https://github.com/ugurtortum7/Net9Proje.git
cd Net9Proje
```

#### 2️⃣ Bağımlılıkları Yükleyin
```bash
dotnet restore
```

#### 3️⃣ Veritabanını Oluşturun
```bash
dotnet ef database update --project src/Net9Proje.Data --startup-project src/Net9Proje.API
```

> **Not:** Bu komut SQLite veritabanını (`Net9ProjeDb.db`) otomatik oluşturacak ve seed data ekleyecektir.

#### 4️⃣ Projeyi Çalıştırın
```bash
cd src/Net9Proje.API
dotnet run
```

**VEYA** root klasörden:
```bash
dotnet run --project src/Net9Proje.API/Net9Proje.API.csproj
```

### 🎉 Tamamlandı!

API şu adreste çalışıyor: **http://localhost:5203**

Swagger UI'a gidin: **http://localhost:5203/swagger**

### 🔑 Test Kullanıcıları

Seed data otomatik oluşturuldu. Hemen test edebilirsiniz:

| Kullanıcı | Username | Password | Rol |
|-----------|----------|----------|-----|
| Admin | `admin` | `Admin123!` | Admin |
| Kullanıcı | `user1` | `User123!` | User |

### 🧪 İlk API Çağrınız

Swagger UI'da veya Postman'de deneyin:

**1. Login yapın:**
```http
POST http://localhost:5203/api/auth/login
Content-Type: application/json

{
  "username": "admin",
  "password": "Admin123!"
}
```

**2. Token'ı alın ve kategorileri listeleyin:**
```http
GET http://localhost:5203/api/categories
```

**3. Swagger'da "Authorize" butonuna tıklayıp token'ı yapıştırın ve tüm endpoint'leri test edin!**

---

## 🏗️ Mimari Yapı

Proje katmanlı mimari (Layered Architecture) prensiplerine göre tasarlanmıştır:

```
Net9Proje/
├── src/
│   ├── Net9Proje.Core/          # Entity sınıfları, DTOs, Interfaces
│   ├── Net9Proje.Data/          # DbContext, Migrations, Configurations
│   ├── Net9Proje.Service/       # Business logic, Service implementations
│   └── Net9Proje.API/           # Minimal API endpoints, Program.cs
```

### Katmanlar

- **Core**: Entity sınıfları, DTO'lar ve interface tanımlamaları
- **Data**: Entity Framework Core, DbContext, veritabanı konfigürasyonları
- **Service**: İş mantığı ve CRUD operasyonları
- **API**: Minimal API endpoint'leri ve middleware yapılandırması

## 🚀 Teknolojiler

- **.NET 9**: Framework
- **Entity Framework Core 9.0**: ORM
- **SQLite**: Veritabanı (dosya tabanlı, kurulum gerektirmez)
- **JWT Bearer Authentication**: Kimlik doğrulama
- **Swagger/OpenAPI**: API dokümantasyonu
- **Serilog**: Loglama
- **BCrypt.Net**: Şifre hashleme

> **Veritabanı Seçimi:** SQLite kullanılmıştır çünkü:
> - ✅ Kurulum gerektirmez
> - ✅ Taşınabilir (tek dosya)
> - ✅ Test ve geliştirme için ideal
> - ✅ Ödev dokümantasyonunda onaylı seçenek

## 📊 Entity İlişkileri

```mermaid
erDiagram
    User ||--o{ Review : creates
    Product ||--o{ Review : has
    Category ||--o{ Product : contains
    
    User {
        int Id PK
        string Username
        string Email
        string PasswordHash
        string Role
        datetime CreatedAt
        datetime UpdatedAt
        bool IsDeleted
    }
    
    Category {
        int Id PK
        string Name
        string Description
        datetime CreatedAt
        datetime UpdatedAt
        bool IsDeleted
    }
    
    Product {
        int Id PK
        string Name
        string Description
        decimal Price
        int Stock
        int CategoryId FK
        datetime CreatedAt
        datetime UpdatedAt
        bool IsDeleted
    }
    
    Review {
        int Id PK
        int Rating
        string Comment
        int UserId FK
        int ProductId FK
        datetime CreatedAt
        datetime UpdatedAt
        bool IsDeleted
    }
```

## 🔌 API Endpoint'leri

### Authentication
- `POST /api/auth/login` - Kullanıcı girişi
- `POST /api/auth/register` - Yeni kullanıcı kaydı

### Users (🔒 Requires Authentication)
- `GET /api/users` - Tüm kullanıcıları listele
- `GET /api/users/{id}` - Kullanıcı detayı
- `POST /api/users` - Yeni kullanıcı oluştur (Admin)
- `PUT /api/users/{id}` - Kullanıcı güncelle
- `DELETE /api/users/{id}` - Kullanıcı sil (Admin)

### Categories
- `GET /api/categories` - Tüm kategorileri listele
- `GET /api/categories/{id}` - Kategori detayı
- `POST /api/categories` - Yeni kategori oluştur (Admin)
- `PUT /api/categories/{id}` - Kategori güncelle (Admin)
- `DELETE /api/categories/{id}` - Kategori sil (Admin)

### Products
- `GET /api/products` - Tüm ürünleri listele
- `GET /api/products/{id}` - Ürün detayı
- `GET /api/products/category/{categoryId}` - Kategoriye göre ürünleri listele
- `POST /api/products` - Yeni ürün oluştur (Admin)
- `PUT /api/products/{id}` - Ürün güncelle (Admin)
- `DELETE /api/products/{id}` - Ürün sil (Admin)

### Reviews (🔒 Requires Authentication)
- `GET /api/reviews` - Tüm yorumları listele
- `GET /api/reviews/{id}` - Yorum detayı
- `GET /api/reviews/product/{productId}` - Ürüne göre yorumları listele
- `GET /api/reviews/user/{userId}` - Kullanıcıya göre yorumları listele
- `POST /api/reviews` - Yeni yorum oluştur
- `PUT /api/reviews/{id}` - Yorum güncelle
- `DELETE /api/reviews/{id}` - Yorum sil

## 📝 API Response Formatı

Tüm endpoint'ler standart bir response formatı kullanır:

```json
{
  "success": true,
  "message": "İşlem başarılı",
  "data": {
    // Response data
  }
}
```

Hata durumunda:

```json
{
  "success": false,
  "message": "Hata mesajı",
  "data": null
}
```

## 🔐 Authentication

API, JWT (JSON Web Token) tabanlı authentication kullanır.

### Login Örneği

**Request:**
```http
POST /api/auth/login
Content-Type: application/json

{
  "username": "admin",
  "password": "Admin123!"
}
```

**Response:**
```json
{
  "success": true,
  "message": "Giriş başarılı",
  "data": {
    "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
    "expiration": "2026-01-12T21:00:00Z",
    "username": "admin",
    "role": "Admin"
  }
}
```

### Token Kullanımı

Korumalı endpoint'lere erişmek için Authorization header'ı kullanın:

```http
GET /api/users
Authorization: Bearer {token}
```

## 💾 Veritabanı Kurulumu

### 1. Connection String Yapılandırması

`appsettings.json` dosyasında connection string'i düzenleyin:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=Net9ProjeDb;Integrated Security=true;TrustServerCertificate=true;"
  }
}
```

### 2. Migration ve Veritabanı Oluşturma

```bash
# Migration oluşturma
dotnet ef migrations add InitialCreate --project src/Net9Proje.Data --startup-project src/Net9Proje.API

# Veritabanını güncelleme
dotnet ef database update --project src/Net9Proje.Data --startup-project src/Net9Proje.API
```

### 3. Seed Data

Uygulama ilk çalıştırıldığında otomatik olarak seed data oluşturulur:

- **Kullanıcılar:**
  - Admin: `username: admin, password: Admin123!`
  - User: `username: user1, password: User123!`
- **3 Kategori** (Elektronik, Giyim, Kitap)
- **10 Ürün**
- **5 Yorum**

## 🚀 Projeyi Çalıştırma

### 1. Bağımlılıkları Yükleme

```bash
dotnet restore
```

### 2. Projeyi Build Etme

```bash
dotnet build
```

### 3. Projeyi Çalıştırma

```bash
cd src/Net9Proje.API
dotnet run
```

Uygulama varsayılan olarak `http://localhost:5203` adresinde çalışacaktır.

### 4. Swagger UI'a Erişim

Tarayıcınızda şu adresi açın:

```
http://localhost:5203/swagger
```

## 🎯 Özellikler

### ✅ Temel Özellikler
- Katmanlı mimari (Core, Data, Service, API)
- Entity Framework Core Code First yaklaşımı
- RESTful API standartları
- DTO kullanımı
- Standart API response formatı
- Doğru HTTP status code kullanımı
- Swagger/OpenAPI dokümantasyonu

### ✅ Bonus Özellikler
- **JWT Authentication**: Güvenli kimlik doğrulama
- **Role-based Authorization**: Admin ve User rolleri
- **Soft Delete**: Veriler fiziksel olarak silinmez
- **Seed Data**: Otomatik örnek veri oluşturma
- **Serilog**: Gelişmiş loglama
- **Global Exception Handling**: Merkezi hata yönetimi

## 📖 HTTP Status Code'ları

API doğru HTTP status code'larını kullanır:

- `200 OK`: Başarılı GET, PUT işlemleri
- `201 Created`: Başarılı POST işlemleri
- `204 No Content`: Başarılı DELETE işlemleri
- `400 Bad Request`: Geçersiz istek
- `401 Unauthorized`: Kimlik doğrulama gerekli
- `403 Forbidden`: Yetki yok
- `404 Not Found`: Kaynak bulunamadı
- `500 Internal Server Error`: Sunucu hatası

## 🧪 Test Örnekleri

### Kategori Oluşturma (Admin)

```http
POST /api/categories
Authorization: Bearer {admin_token}
Content-Type: application/json

{
  "name": "Elektronik",
  "description": "Elektronik ürünler"
}
```

### Ürün Listeleme

```http
GET /api/products
```

### Yorum Ekleme (Authenticated User)

```http
POST /api/reviews
Authorization: Bearer {user_token}
Content-Type: application/json

{
  "rating": 5,
  "comment": "Harika ürün!",
  "userId": 2,
  "productId": 1
}
```

## 📁 Proje Yapısı Detayı

```
Net9Proje/
├── src/
│   ├── Net9Proje.Core/
│   │   ├── Entities/          # Domain entities
│   │   │   ├── BaseEntity.cs
│   │   │   ├── User.cs
│   │   │   ├── Category.cs
│   │   │   ├── Product.cs
│   │   │   └── Review.cs
│   │   └── DTOs/              # Data Transfer Objects
│   │       ├── Common/
│   │       ├── User/
│   │       ├── Category/
│   │       ├── Product/
│   │       ├── Review/
│   │       └── Auth/
│   ├── Net9Proje.Data/
│   │   ├── AppDbContext.cs
│   │   ├── Configurations/    # Entity configurations
│   │   ├── Migrations/        # EF Core migrations
│   │   └── Seed/             # Seed data
│   ├── Net9Proje.Service/
│   │   ├── Interfaces/        # Service interfaces
│   │   └── Services/          # Service implementations
│   └── Net9Proje.API/
│       ├── Endpoints/         # Minimal API endpoints
│       ├── Program.cs
│       └── appsettings.json
└── Net9Proje.sln
```

## 👨‍💻 Geliştirici Notları

- Tüm entity'ler `BaseEntity` sınıfından türetilmiştir
- Soft delete implementasyonu global query filter ile yapılmıştır
- `CreatedAt` ve `UpdatedAt` alanları otomatik olarak güncellenir
- Password'ler BCrypt ile hashlenmiştir
- JWT token süresi 24 saattir
- Swagger UI'da JWT authentication test edilebilir


---

## 📄 Lisans

Bu proje akademik amaçlı geliştirilmiştir.

## 🙏 Teşekkürler

Bu proje .NET 9 REST API gereksinimlerine uygun olarak geliştirilmiştir.
