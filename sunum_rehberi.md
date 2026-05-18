# 🎓 Sunum Rehberi — Yazılım Sınama ve Doğrulama Projesi

> Bu döküman, projenizi hocaya sunarken **neyi, neden, nasıl** anlatacağınızı adım adım açıklar.

---

## 📋 Sunum Akışı (Önerilen Sıra)

| Sıra | Bölüm | Süre |
|------|-------|------|
| 1 | Projeye Genel Bakış | ~2 dk |
| 2 | Mimari ve Katmanlı Yapı | ~5 dk |
| 3 | İş Kuralları ve OrderService | ~5 dk |
| 4 | Mock Payment Servisi | ~3 dk |
| 5 | Unit Testler (Moq ile) | ~8 dk |
| 6 | Integration Testler | ~5 dk |
| 7 | API Testler | ~5 dk |
| 8 | Canlı Demo: Testleri Çalıştırma | ~5 dk |
| 9 | Frontend Demo (Bonus) | ~2 dk |

---

## 1. Projeye Genel Bakış

### Ne anlatacaksın:

> "Bu projede bir mini e-ticaret sipariş yönetim sistemi geliştirdik. Sistem ASP.NET Core Web API üzerine kurulu. SQLite veritabanı kullanıyor. Ürün listeleme, sepete ekleme ve sipariş oluşturma işlemlerini gerçekleştiriyor. Asıl odak noktamız **test edilebilir** bir mimari kurmak ve kapsamlı testler yazmaktı."

### Teknolojiyi söyle:

- **Backend:** ASP.NET Core (.NET 10)
- **ORM:** Entity Framework Core
- **Veritabanı:** SQLite
- **Test Framework:** xUnit
- **Mocking Kütüphanesi:** Moq
- **API Test:** WebApplicationFactory (Microsoft.AspNetCore.Mvc.Testing)

---

## 2. Mimari ve Katmanlı Yapı

### Ne anlatacaksın:

> "Projemiz 3 katmanlı bir mimariye sahip. Bu yapı sayesinde iş kurallarını controller'dan ayırdık ve test edilebilir hale getirdik."

### Mimari diyagramı tahtaya çiz veya göster:

```
┌─────────────────────────────┐
│   Controller Katmanı        │  ← Sadece HTTP request/response
│   (ProductsController,      │     İş kuralı YOK
│    CartController,           │
│    OrdersController)         │
└──────────┬──────────────────┘
           │ çağırır
┌──────────▼──────────────────┐
│   Service Katmanı           │  ← İŞ KURALLARI BURADA
│   (OrderService,            │     Testlerin büyük kısmı burada
│    CartService,              │
│    PaymentService)           │
└──────────┬──────────────────┘
           │ çağırır
┌──────────▼──────────────────┐
│   Repository Katmanı        │  ← Veritabanı erişimi
│   (ProductRepository,       │     EF Core ile SQL sorguları
│    CartRepository,           │
│    OrderRepository)          │
└──────────┬──────────────────┘
           │
┌──────────▼──────────────────┐
│   Veritabanı (SQLite)       │
│   5 tablo: Users, Products, │
│   CartItems, Orders,         │
│   OrderItems                 │
└─────────────────────────────┘
```

### Hoca sorarsa — "Neden katmanlı yapı?"

> "Controller'a iş kuralı yazsaydık, bu kuralları test etmek için gerçek bir HTTP sunucusu ayağa kaldırmamız gerekirdi. Ama iş kurallarını Service katmanında interface'ler arkasına koyduğumuz için, **sadece Service sınıfını new'leyerek** ve bağımlılıklarını **mock'layarak** test edebiliyoruz. Bu, testlerin çok hızlı ve bağımsız çalışmasını sağlar."

### Hoca sorarsa — "Interface neden var?"

> "Her servis ve repository için interface tanımladık. Bunun sebebi **Dependency Injection** ve **Mocking**. Test yazarken gerçek veritabanı yerine sahte (mock) nesneler enjekte edebiliyoruz. Mesela `IPaymentService` interface'i sayesinde, testlerde gerçek ödeme sistemi yerine Moq ile oluşturduğumuz sahte ödeme servisi kullanabiliyoruz."

---

## 3. İş Kuralları ve OrderService

### Ne anlatacaksın:

> "Sipariş oluşturma sürecinde 4 iş kuralı uygulanıyor. Bunların tamamı `OrderService.CreateOrderAsync` metodunda."

### Dosyayı aç ve göster: `Services/OrderService.cs`

Satır satır akışı anlat:

| Adım | Satır | Açıklama |
|------|-------|----------|
| 1 | 49 | Kullanıcının sepeti veritabanından çekilir |
| 2 | 51-55 | **Kural 1:** Sepet boş mu? Boşsa `InvalidOperationException` fırlatılır |
| 3 | 57-71 | **Kural 2:** Her ürünün stoğu yeterli mi? Yetersizse hata |
| 4 | 73-78 | Toplam fiyat hesaplanır |
| 5 | 80-86 | **Kural 3:** Ödeme servisi çağrılır. Başarısızsa hata |
| 6 | 90-104 | **Kural 4a:** Sipariş kaydı oluşturulur |
| 7 | 106-115 | **Kural 4b:** Stoklar düşürülür |
| 8 | 117-118 | **Kural 4c:** Sepet temizlenir |

### Hoca sorarsa — "Neden exception fırlatıyorsunuz?"

> "İş kuralı ihlallerinde `InvalidOperationException` fırlatıyoruz. Controller bu exception'ı yakalayıp 400 Bad Request olarak kullanıcıya döndürüyor. Bu sayede Service katmanı HTTP'den bağımsız kalıyor — doğrudan test edilebiliyor."

---

## 4. Mock Payment Servisi

### Ne anlatacaksın:

> "Gerçek bir ödeme sistemi entegre etmedik. Bunun yerine basit bir mock kural uyguladık."

### Dosyayı göster: `Services/PaymentService.cs`

```csharp
public bool ProcessPayment(decimal amount)
{
    return amount < 1000;  // 1000'den az → başarılı, 1000+ → başarısız
}
```

### Neden mock?

> "Bu servis testlerde iki farklı şekilde kullanılıyor:
> 1. **Integration testlerde** bu gerçek sınıf kullanılıyor (çünkü zaten basit bir mock)
> 2. **Unit testlerde** ise Moq ile tamamen farklı davranışlar simüle ediliyor — yani bu sınıfın bile yerine sahte nesne koyuyoruz"

---

## 5. Unit Testler — EN ÖNEMLİ BÖLÜM

### Ne anlatacaksın:

> "Unit testlerde **yalnızca iş kurallarını** test ediyoruz. Veritabanı yok, HTTP yok. Tüm dış bağımlılıklar **Moq** kütüphanesi ile sahte nesnelerle değiştirilmiş."

### Dosyayı aç: `UnitTests/OrderServiceTests.cs`

---

### 5.1 Mock Kurulumu (Constructor) — Satır 23-36

```csharp
_mockCartRepo = new Mock<ICartRepository>();
_mockProductRepo = new Mock<IProductRepository>();
_mockOrderRepo = new Mock<IOrderRepository>();
_mockPaymentService = new Mock<IPaymentService>();

_orderService = new OrderService(
    _mockCartRepo.Object,
    _mockProductRepo.Object,
    _mockOrderRepo.Object,
    _mockPaymentService.Object
);
```

### Nasıl anlatacaksın:

> "Her testten önce bu constructor çalışıyor. Burada 4 tane sahte nesne oluşturuyoruz:
> - **Mock CartRepository** → gerçek veritabanına gitmiyor, ne döneceğini biz söylüyoruz
> - **Mock ProductRepository** → ürün bilgilerini biz tanımlıyoruz
> - **Mock OrderRepository** → sipariş kaydetme işlemini simüle ediyoruz
> - **Mock PaymentService** → ödemenin başarılı mı başarısız mı olacağını biz belirliyoruz
>
> Sonra bu 4 sahte nesneyi `OrderService`'e veriyoruz. OrderService bunların gerçek mi sahte mi olduğunu bilmiyor — çünkü interface üzerinden çalışıyor."

---

### 5.2 Test 1: Başarılı Sipariş

```csharp
[Fact]
public async Task CreateOrderAsync_BasariliSiparis_OrderOlusturulmali()
{
    // Arrange - Test verisini hazırla
    var product = new Product { Id = 1, Name = "Laptop", Price = 450m, Stock = 10 };
    var cartItems = new List<CartItem>
    {
        new CartItem { Id = 1, UserId = 1, ProductId = 1, Quantity = 1, Product = product }
    };

    _mockCartRepo.Setup(r => r.GetByUserIdAsync(1)).ReturnsAsync(cartItems);
    _mockProductRepo.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(product);
    _mockPaymentService.Setup(p => p.ProcessPayment(450m)).Returns(true);
    _mockOrderRepo.Setup(r => r.CreateAsync(It.IsAny<Order>()))
        .ReturnsAsync((Order o) => { o.Id = 1; return o; });

    // Act - Test edilen metodu çağır
    var order = await _orderService.CreateOrderAsync(1);

    // Assert - Sonucu doğrula
    Assert.NotNull(order);
    Assert.Equal("Onaylandı", order.Status);
    Assert.Equal(450m, order.TotalPrice);
}
```

### Nasıl anlatacaksın:

> "Bu testte **her şeyin doğru gittiği** senaryoyu test ediyoruz.
>
> **Arrange** kısmında:
> - 450 TL'lik bir laptop ürünü tanımlıyoruz
> - Sepette 1 adet laptop olduğunu söylüyoruz (`Setup → ReturnsAsync`)
> - Ödeme servisinin 450 TL için `true` döneceğini ayarlıyoruz
>
> **Act** kısmında:
> - `CreateOrderAsync(1)` çağrılıyor — yani sipariş oluştur
>
> **Assert** kısmında:
> - Sipariş null olmamalı (oluşturulmuş olmalı)
> - Status 'Onaylandı' olmalı
> - Toplam fiyat 450 TL olmalı
>
> Bu test veritabanına **hiç dokunmuyor**. Tamamı bellekte çalışıyor."

---

### 5.3 Test 2: Boş Sepet (Kural 1)

```csharp
[Fact]
public async Task CreateOrderAsync_BosSepet_HataFirlatmali()
{
    _mockCartRepo.Setup(r => r.GetByUserIdAsync(1)).ReturnsAsync(new List<CartItem>());

    var exception = await Assert.ThrowsAsync<InvalidOperationException>(
        () => _orderService.CreateOrderAsync(1));

    Assert.Contains("Sepet boş", exception.Message);
}
```

### Nasıl anlatacaksın:

> "Burada **negatif senaryo** test ediyoruz. Mock'a 'sepet boş liste dön' diyoruz. Sonra `Assert.ThrowsAsync` ile **hata fırlatılmasını bekliyoruz**. Eğer hata fırlatılmazsa test BAŞARISIZ olur. Ayrıca hata mesajının 'Sepet boş' içerdiğini de kontrol ediyoruz."

---

### 5.4 Test 3: Stok Yetersiz (Kural 2)

> "Stokta 2 adet olan üründen 5 adet sipariş etmeye çalışıyoruz. Sistem 'Stok yetersiz' hatası fırlatmalı."

### 5.5 Test 4: Ödeme Başarısız (Kural 3)

> "500 TL'lik üründen 2 adet = toplam 1000 TL. Mock payment servisine '1000 TL için false dön' diyoruz. Sistem 'Ödeme başarısız' hatası fırlatmalı."

### 5.6 Test 5: Stok Azaltma Doğrulama (Kural 4)

```csharp
Assert.Equal(47, product.Stock);  // 50 - 3 = 47
_mockProductRepo.Verify(r => r.UpdateAsync(product), Times.Once);
```

### Nasıl anlatacaksın:

> "Burada iki şey kontrol ediyoruz:
> 1. Product nesnesinin Stock değeri 50'den 47'ye düşmüş mü?
> 2. `Verify` ile: repository'nin `UpdateAsync` metodu **tam olarak 1 kez** çağrılmış mı?
>
> `Verify`, Moq'un en güçlü özelliklerinden biri. Sadece sonucu değil, **bir metodun çağrılıp çağrılmadığını** da doğrulayabiliyoruz."

### 5.7 Test 6: Sepet Temizleme Doğrulama (Kural 4)

```csharp
_mockCartRepo.Verify(r => r.ClearCartAsync(userId), Times.Once);
```

> "`ClearCartAsync` metodunun sipariş sonrası çağrıldığını doğruluyoruz."

---

### 5.8 CartService Testleri — `UnitTests/CartServiceTests.cs`

| Test | Ne test ediyor |
|------|---------------|
| `AddToCartAsync_BasariliEkleme` | Ürün var, stok yeterli → sepete eklenmeli |
| `AddToCartAsync_OlmayanUrun` | Olmayan ürün → "Ürün bulunamadı" hatası |
| `AddToCartAsync_StokYetersiz` | Stoktan fazla miktar → "Stok yetersiz" hatası |

---

## 6. Integration Testler

### Ne anlatacaksın:

> "Unit testlerde mock kullandık — her şey sahte nesnelerle çalıştı. Integration testlerde ise **gerçek bir veritabanı** kullanıyoruz. Burada tüm katmanlar (Service → Repository → Database) birlikte test ediliyor."

### Dosyayı aç: `IntegrationTests/OrderIntegrationTests.cs`

### Unit Test vs Integration Test farkını anlat:

| Özellik | Unit Test | Integration Test |
|---------|-----------|------------------|
| Veritabanı | ❌ Yok (Mock) | ✅ Var (InMemory) |
| Repository | Sahte (Moq) | Gerçek (ProductRepository vb.) |
| Hız | Çok hızlı (< 1ms) | Biraz yavaş (~500ms) |
| Ne test ediyor | Sadece iş kuralları | Katmanlar arası etkileşim |
| Bağımlılık | Yok | EF Core InMemory Provider |

### Veritabanı izolasyonu:

```csharp
var dbName = $"IntegrationTest_{Guid.NewGuid()}";
using var context = CreateContext(dbName);
```

> "Her test kendi benzersiz veritabanını oluşturuyor. `Guid.NewGuid()` sayesinde testler birbirini etkilemez. Bir test veritabanına veri yazsa bile diğer test bunu görmez."

---

### Test 1: Uçtan Uca Sipariş Akışı

> "Bu testte gerçek bir akışı simüle ediyoruz:
> 1. Veritabanına kullanıcı ve ürün ekliyoruz (SeedTestData)
> 2. Gerçek Service ve Repository nesnelerini oluşturuyoruz
> 3. Sepete ürün ekliyoruz
> 4. Sipariş oluşturuyoruz
> 5. **Veritabanından tekrar okuyarak** siparişin kaydedildiğini doğruluyoruz"

### Test 2: Stok Kontrolü

> "Sipariş sonrası veritabanından ürünü tekrar okuyoruz ve stokun 10'dan 8'e düştüğünü doğruluyoruz."

### Test 3: Sepet Temizleme

> "Sipariş sonrası veritabanındaki `CartItems` tablosunu sorguluyoruz. Kullanıcıya ait sepet öğesi kalmamalı."

---

## 7. API Testler

### Ne anlatacaksın:

> "API testleri en üst seviye testlerdir. Gerçek HTTP istekleri göndererek endpoint'lerin doğru çalıştığını kontrol ediyoruz."

### `WebApplicationFactory` nedir:

> "Microsoft'un sağladığı `WebApplicationFactory` sınıfı, test içinde gerçek bir ASP.NET Core uygulaması ayağa kaldırıyor — ama ağ üzerinden değil, bellekte. Biz bu fabrikayı özelleştirdik: SQLite veritabanını kaldırıp InMemory veritabanı koyduk."

### Dosyayı göster: `ApiTests/CustomWebApplicationFactory.cs`

> "Bu sınıf, test uygulamasının veritabanını değiştiriyor. Production'da SQLite kullanılırken, testlerde InMemory kullanılıyor. Bu sayede testler hızlı çalışıyor ve gerçek dosya sistemi etkilenmiyor."

### Ne kontrol ediliyor:

| Test | HTTP Method | Endpoint | Beklenen Status | Kontrol |
|------|-------------|----------|-----------------|---------|
| Ürün listesi | GET | `/api/products` | 200 OK | JSON array dönüyor mu |
| Ürün detay | GET | `/api/products/1` | 200 OK | ID alanı var mı |
| Olmayan ürün | GET | `/api/products/999` | 404 | - |
| Sepete ekleme | POST | `/api/cart/add` | 200 OK | "sepete eklendi" mesajı |
| Geçersiz miktar | POST | `/api/cart/add` | 400 | Validation hatası |
| Sepet listele | GET | `/api/cart/1` | 200 OK | JSON array |
| Boş sepet sipariş | POST | `/api/orders` | 400 | "Sepet boş" mesajı |
| Başarılı sipariş | POST | `/api/orders` | 200 OK | "başarıyla oluşturuldu" |
| Olmayan sipariş | GET | `/api/orders/999` | 404 | - |
| Geçersiz input | POST | `/api/orders` | 400 | - |

---

## 8. Canlı Demo — Testleri Çalıştırma

### 🖥️ Terminal'de yapacağın adımlar:

#### Adım 1: Tüm testleri çalıştır

```powershell
cd c:\Users\User\source\repos\Proje
dotnet test --verbosity normal
```

> "Şimdi tüm testleri çalıştırıyorum. 22 test var: 9 unit test, 3 integration test, 10 API test."

**Beklenen çıktı:**
```
Başarılı!  - Başarısız: 0, Başarılı: 22, Atlanan: 0, Toplam: 22
```

#### Adım 2: Sadece unit testleri çalıştır

```powershell
dotnet test --filter "FullyQualifiedName~UnitTests" --verbosity normal
```

> "Sadece unit testleri çalıştırdım. 9 test geçti. Bu testler veritabanı olmadan çalıştı."

#### Adım 3: Sadece integration testleri çalıştır

```powershell
dotnet test --filter "FullyQualifiedName~IntegrationTests" --verbosity normal
```

#### Adım 4: Sadece API testleri çalıştır

```powershell
dotnet test --filter "FullyQualifiedName~ApiTests" --verbosity normal
```

#### Adım 5 (Bonus): Tek bir testi çalıştır

```powershell
dotnet test --filter "CreateOrderAsync_BosSepet_HataFirlatmali" --verbosity normal
```

> "Spesifik bir testi de ismiyle çalıştırabiliriz."

---

## 9. Hoca Sorabilecek Sorular ve Cevaplar

### ❓ "Mock nedir, neden kullanıyorsunuz?"

> "Mock, gerçek bir nesnenin sahte bir kopyasıdır. Testlerde dış bağımlılıkları (veritabanı, ödeme servisi vb.) izole etmek için kullanırız. Böylece sadece test etmek istediğimiz kodu test ederiz, dış etkenlerden bağımsız olarak. Moq kütüphanesi ile interface'lerin sahte implementasyonlarını otomatik oluşturuyoruz."

### ❓ "Arrange-Act-Assert nedir?"

> "Test yazımında kullanılan bir kalıptır:
> - **Arrange:** Test verisini ve mock'ları hazırla
> - **Act:** Test edilen metodu çağır
> - **Assert:** Sonucu doğrula
>
> Her testimizde bu 3 bölüm açıkça ayrılmış durumda."

### ❓ "Unit test ile integration test arasındaki fark nedir?"

> "Unit test tek bir birimi (mesela tek bir metodu) izole olarak test eder. Dış bağımlılıklar mock'lanır.
>
> Integration test ise birden fazla katmanı birlikte test eder. Gerçek veritabanı, gerçek repository kullanılır. Katmanların birlikte doğru çalışıp çalışmadığını kontrol ederiz."

### ❓ "Controller'da neden iş kuralı yok?"

> "Single Responsibility Principle gereği controller sadece HTTP işlemlerinden sorumlu. İş kurallarını service katmanına koyduk çünkü:
> 1. Service'i **HTTP sunucusu olmadan** test edebiliyoruz
> 2. Aynı iş kuralı farklı controller'lardan çağrılabilir
> 3. Kod tekrarı önleniyor"

### ❓ "Verify ne işe yarıyor?"

> "Moq'un Verify metodu, bir mock nesne üzerindeki belirli bir metodun **kaç kez çağrıldığını** kontrol eder. Mesela sipariş başarılı olunca `ClearCartAsync` tam 1 kez çağrılmalı — bunu `Times.Once` ile doğruluyoruz. Eğer çağrılmazsa veya 2 kez çağrılırsa test başarısız olur."

### ❓ "WebApplicationFactory nedir?"

> "Microsoft'un test kütüphanesinden gelen bir sınıf. Gerçek ASP.NET Core uygulamasını bellekte ayağa kaldırır. HttpClient ile gerçek HTTP istekleri gönderebiliriz — ama ağ üzerinden değil, bellekte çalışır. Böylece endpoint'lerin doğru status code ve response yapısı döndüğünü test edebiliriz."

### ❓ "InMemory veritabanı nedir?"

> "EF Core'un sağladığı bir test aracı. Gerçek SQLite/SQL Server yerine bellekte çalışan bir veritabanı. Disk I/O olmadığı için testler çok hızlı çalışır ve her test bittiğinde otomatik temizlenir."

### ❓ "Testler birbirini etkiler mi?"

> "Hayır. Unit testlerde her test kendi mock'larını oluşturur. Integration testlerde her test `Guid.NewGuid()` ile benzersiz bir veritabanı adı kullanır. API testlerde `CustomWebApplicationFactory` her test sınıfı için ayrı bir uygulama oluşturur."

---

## 10. Test Piramidi

Bu kavramdan bahsedersen ekstra puan alırsın:

```
         ╱╲
        ╱  ╲       API Testler (10 test)
       ╱ UI ╲      → En yavaş, en kapsamlı
      ╱──────╲     → Gerçek HTTP pipeline
     ╱ Entgr. ╲    Integration Testler (3 test)
    ╱──────────╲   → Gerçek DB, katmanlar birlikte
   ╱   Unit     ╲  Unit Testler (9 test)
  ╱──────────────╲ → En hızlı, en izole
 ╱________________╲
```

> "Test piramidine göre en altta unit testler olmalı — çünkü en hızlı ve en çok sayıda. Üste doğru integration ve API testler azalır ama kapsamları artar. Bizim projemizde bu dağılım: 9 unit + 3 integration + 10 API = 22 test."

---

## 11. Kodda Önemli Tasarım Kararları

Bunları söylemen profesyonel bir izlenim bırakır:

### 1. Dependency Injection (DI)

> "`Program.cs`'de tüm servisler `AddScoped` ile kaydedildi. Bu sayede controller ve service'ler birbirlerine doğrudan bağımlı değil — interface üzerinden iletişim kuruyorlar."

```csharp
builder.Services.AddScoped<IPaymentService, PaymentService>();
builder.Services.AddScoped<IOrderService, OrderService>();
```

### 2. Exception-Based Error Handling

> "İş kuralı ihlallerinde exception fırlatıyoruz. Controller bu exception'ları yakalayıp 400 Bad Request'e çeviriyor. Bu pattern sayesinde Service katmanı HTTP'den tamamen bağımsız."

### 3. Seed Data

> "`AppDbContext.OnModelCreating`'de başlangıç verileri tanımladık. Uygulama ilk çalıştığında 2 kullanıcı ve 5 ürün otomatik ekleniyor."

---

## 12. Sunum Sonu Kontrol Listesi

Sunumdan önce bunları kontrol et:

- [ ] `dotnet build` → 0 hata
- [ ] `dotnet test` → 22/22 geçiyor
- [ ] `dotnet run --project Proje --urls "http://localhost:5000"` → site açılıyor
- [ ] Tarayıcıda `http://localhost:5000` → ürünler görünüyor
- [ ] Sepete ürün ekle → çalışıyor
- [ ] Sipariş oluştur → çalışıyor
- [ ] Proje klasör yapısı düzgün (Models, Services, Repositories, Controllers, DTOs, Data)
- [ ] Test klasör yapısı düzgün (UnitTests, IntegrationTests, ApiTests)
