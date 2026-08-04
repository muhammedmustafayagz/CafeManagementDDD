# CafeManagementDDD Teknik Dokümanı

## 1. Amaç

CafeManagementDDD; kafe operasyonlarında ürün, stok, reçete, masa, rezervasyon, sipariş, ödeme, gider, çalışan ve kullanıcı yönetimini sağlayan bir REST API projesidir.

## 2. Mimari

```text
API (CafeManagementDDD)
  └─ Controllers, middleware, JWT, Swagger, DI

Application
  └─ Servisler, DTO'lar, AutoMapper, iş kuralları

Domain
  └─ Entity'ler, value object'ler, repository sözleşmeleri

Infrastructure
  └─ EF Core DbContext, generic repository, Unit of Work, migration'lar
```

- `Domain`: İş nesnelerini ve veri erişim sözleşmelerini içerir.
- `Application`: İş kurallarını ve DTO dönüşümlerini yönetir.
- `Infrastructure`: SQL Server ve Entity Framework Core erişimini sağlar.
- `CafeManagementDDD`: HTTP endpoint’lerini, middleware yapılandırmasını ve bağımlılık kayıtlarını içerir.

## 3. Ana Varlıklar ve İlişkiler

| Varlık | Görevi | Temel ilişkiler |
|---|---|---|
| ProductCategories | Ürün kategorisi | Bir kategori birçok ürün içerir |
| Products | Menü ürünü | Kategori, stok, sipariş detayı ve reçete ile ilişkilidir |
| Stocks | Ürün stok miktarı | Bir ürüne bağlıdır |
| Recipes | Ürün için reçete/miktar bilgisi | Bir ürüne bağlıdır |
| Table | Kafe masası | Sipariş ve rezervasyon ile ilişkilidir |
| Reservation | Masa rezervasyonu | Bir masaya bağlıdır |
| Orders | Masa siparişi | Masa ve sipariş detayları ile ilişkilidir |
| OrderDetails | Sipariş satırı | Sipariş ve ürün ile ilişkilidir |
| Payments | Ödeme kaydı | Masa ve ödenmemiş sipariş ile ilişkilidir |
| Employee | Çalışan bilgisi | Bağımsız yönetilir |
| Expense | Gider kaydı | Bağımsız yönetilir |
| User / Role / UserRole | Kimlik doğrulama ve rol modeli | Kullanıcı-rol ilişkisi amaçlanmıştır |

Tüm entity’ler `BaseEntity` üzerinden oluşturulma, güncellenme, silinme ve aktiflik alanlarını devralır. Silme işlemleri fiziksel silme yerine `IsDeleted = true` ile yapılır.

## 4. Genel CRUD Akışı Sözde Kodu

```text
FONKSIYON İstekİşle(HTTP isteği):
    Controller isteği alır
    DTO doğrulama / işleme için Application Service'e gider

    Service:
        gerekli kayıtları repository üzerinden getirir
        iş kuralını kontrol eder

        eğer koşul sağlanmıyorsa:
            hata veya false döndür

        entity oluştur veya güncelle
        repository işlemini sıraya al
        UnitOfWork.SaveChangesAsync çağır
        DTO veya işlem sonucunu döndür

    Controller:
        başarılıysa 200/201 yanıtı döndür
        kayıt yoksa 404 döndür
        geçersiz istek varsa 400 döndür

    Beklenmeyen hata varsa:
        GlobalExceptionMiddleware JSON hata yanıtı üretir
```

## 5. Sipariş Oluşturma Sözde Kodu

```text
FONKSIYON SiparişOluştur(tableId):
    masayı getir

    eğer masa yoksa:
        false döndür

    eğer masa doluysa:
        false döndür

    yeni sipariş oluştur:
        TableId = tableId
        OrderDate = şimdi
        TotalPrice = 0
        StatusOrder = false
        StatusPayment = false

    siparişi ekle
    masayı dolu olarak işaretle
    değişiklikleri kaydet

    true döndür
```

## 6. Sipariş Detayı ve Stok Akışı Sözde Kodu

```text
FONKSIYON SiparişDetayıEkle(orderId, productId, quantity):
    siparişi getir
    ürünü getir

    eğer sipariş veya ürün yoksa:
        hata döndür

    eğer ürün stok takipliyse:
        stok kaydını getir

        eğer stok yoksa veya stok miktarı yetersizse:
            hata döndür

    detay oluştur:
        UnitPrice = ürün fiyatı
        TotalPrice = quantity × ürün fiyatı

    sipariş detayını ekle

    eğer ürün stok takipliyse:
        stok miktarından quantity çıkar
        ürün aktifliğini kalan stoka göre güncelle

    sipariş toplam tutarını yeniden hesapla
    değişiklikleri kaydet
```

## 7. Ödeme Akışı Sözde Kodu

```text
FONKSIYON ÖdemeAl(tableId):
    masayı getir

    eğer masa yoksa:
        false döndür

    masaya ait ödenmemiş siparişi bul

    eğer sipariş yoksa veya toplam tutar geçersizse:
        false döndür

    ödeme kaydı oluştur:
        Amount = sipariş toplamı
        PaymentDate = şimdi

    siparişi ödenmiş olarak işaretle
    masayı boş olarak işaretle
    tüm değişiklikleri kaydet

    true döndür
```

## 8. Rezervasyon Akışı Sözde Kodu

```text
FONKSIYON RezervasyonOluştur(tableId, müşteriBilgileri):
    masayı getir

    eğer masa yoksa:
        hata döndür

    eğer masa doluysa:
        hata döndür

    rezervasyonu oluştur ve kaydet
    masayı dolu olarak işaretle
    değişiklikleri kaydet
```

## 9. Kimlik Doğrulama Akışı Sözde Kodu

```text
FONKSIYON GirişYap(userName, password):
    kullanıcıyı kullanıcı adı ve parola ile bul

    eğer kullanıcı yoksa:
        401 Unauthorized döndür

    kullanıcı adına göre JWT claim oluştur
    role claim olarak "Admin" ekle
    bir saat geçerli JWT üret

    token döndür
```

## 10. Ana İş Akış Şeması

```mermaid
flowchart TD
    A["İstemci isteği"] --> B["Controller"]
    B --> C["Application Service"]
    C --> D["Repository / Unit of Work"]
    D --> E["SQL Server"]

    C --> F{"İş kuralı geçerli mi?"}
    F -- "Hayır" --> G["Hata / false / 404"]
    F -- "Evet" --> H["Entity oluştur veya güncelle"]
    H --> D
    D --> I["SaveChangesAsync"]
    I --> J["HTTP başarı yanıtı"]

    K["Sipariş oluştur"] --> L["Masa kontrolü"]
    L --> M{"Masa uygun mu?"}
    M -- "Evet" --> N["Sipariş oluştur"]
    N --> O["Masayı dolu yap"]

    P["Sipariş detayı ekle"] --> Q["Ürün ve stok kontrolü"]
    Q --> R{"Stok yeterli mi?"}
    R -- "Evet" --> S["Detay ve toplam tutarı güncelle"]
    S --> T["Stoktan düş"]

    U["Ödeme al"] --> V["Ödenmemiş siparişi bul"]
    V --> W["Ödeme kaydı oluştur"]
    W --> X["Siparişi ödenmiş yap"]
    X --> Y["Masayı boş yap"]
```

## 11. API Uç Nokta Grupları

- `/api/Employee`
- `/api/Expense`
- `/api/Table`
- `/api/Stock`
- `/api/Reservation`
- `/api/Recipes`
- `/api/Payments`
- `/api/Product`
- `/api/ProductCategory`
- `/api/Order`
- `/api/OrderDetails`
- `/api/auth/register`
- `/api/auth/login`
- `/api/auth/{userId}/roles`

## 12. Teknik Notlar

- Veri erişimi EF Core, `GenericRepository<T>` ve `UnitOfWork` ile yapılır.
- SQL Server bağlantısı `appsettings.json` içindeki `DefaultConnection` üzerinden alınır.
- Swagger yalnızca Development ortamında aktiftir.
- Global exception middleware; `ArgumentException`, `KeyNotFoundException` ve `UnauthorizedAccessException` türlerini uygun HTTP yanıtlarına çevirir.
- Loglama Serilog ile konsola ve SQL Server’daki `Logs` tablosuna yapılır.

-- Yetki Listesi-- 
Endpoint	Önerilen yetkiler
POST /api/auth/login	Herkese açık
POST /api/auth/register	İlk sistem yöneticisi oluşturulana kadar herkese açık; sonrasında yalnızca Admin
GET /api/auth/{userId}/roles	Admin
GET /api/Role/admin-test	Admin
GET /api/Role, GET /api/Role/{id}	Admin
POST /api/Role, PUT /api/Role, DELETE /api/Role/{id}	Admin
GET /api/UserRole, GET /api/UserRole/{id}, GET /api/UserRole/user/{userId}	Admin
POST /api/UserRole, DELETE /api/UserRole/{id}	Admin
GET /api/Employee, GET /api/Employee/{id}	Admin, HR, Manager
POST /api/Employee, PUT /api/Employee/{id}, DELETE /api/Employee/{id}	Admin, HR
GET /api/Expense, GET /api/Expense/{id}	Admin, Accountant, Manager
POST /api/Expense, PUT /api/Expense/{id}, DELETE /api/Expense/{id}	Admin, Accountant
GET /api/Product, GET /api/Product/{id}	Giriş yapmış tüm operasyon rolleri: Admin, Manager, Waiter, Cashier, Kitchen, StockManager
POST /api/Product, DELETE /api/Product/{id}	Admin, StockManager
GET /api/ProductCategory, GET /api/ProductCategory/{id}	Admin, Manager, Waiter, Cashier, Kitchen, StockManager
POST /api/ProductCategory, PUT /api/ProductCategory, DELETE /api/ProductCategory/{id}	Admin, StockManager
GET /api/Stock, GET /api/Stock/{id}	Admin, Manager, Kitchen, StockManager
POST /api/Stock, PUT /api/Stock/{id}, DELETE /api/Stock/{id}	Admin, StockManager
GET /api/Recipes, GET /api/Recipes/{id}	Admin, Manager, Kitchen, StockManager
POST /api/Recipes, PUT /api/Recipes/{id}, DELETE /api/Recipes/{id}	Admin, Kitchen, StockManager
GET /api/Table, GET /api/Table/{id}	Admin, Manager, Waiter, Cashier, Kitchen
POST /api/Table, PUT /api/Table/{id}, DELETE /api/Table/{id}	Admin, Manager
GET /api/Reservation, GET /api/Reservation/{id}	Admin, Manager, Waiter, Cashier
POST /api/Reservation, PUT /api/Reservation/{id}, DELETE /api/Reservation/{id}	Admin, Manager, Waiter
GET /api/Order, GET /api/Order/{id}	Admin, Manager, Waiter, Cashier, Kitchen
POST /api/Order, PUT /api/Order, DELETE /api/Order/{id}	Admin, Manager, Waiter
POST /api/Order/daily-sales-report	Admin, Manager, Accountant
GET /api/OrderDetails, GET /api/OrderDetails/{id}	Admin, Manager, Waiter, Cashier, Kitchen
POST /api/OrderDetails, PUT /api/OrderDetails, DELETE /api/OrderDetails/{id}	Admin, Manager, Waiter
GET /api/Payments, GET /api/Payments/table/{tableId}	Admin, Manager, Cashier, Accountant
POST /api/Payments	Admin, Manager, Cashier