using Microsoft.EntityFrameworkCore;
using Proje.Data;
using Proje.Models;
using Proje.Repositories;
using Proje.Services;

namespace Proje.Tests.IntegrationTests;

/// <summary>
/// Sipariş entegrasyon testleri.
/// 
/// Gerçek veritabanı (InMemory) ile uçtan uca test yapılır.
/// Mock kullanılmaz — tüm katmanlar (Service → Repository → Database) birlikte test edilir.
/// 
/// Her test kendi izole veritabanını oluşturur (benzersiz DB adı ile).
/// </summary>
public class OrderIntegrationTests
{
    /// <summary>
    /// Her test için yeni bir InMemory veritabanı ve context oluşturur.
    /// </summary>
    private static AppDbContext CreateContext(string dbName)
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: dbName)
            .Options;

        var context = new AppDbContext(options);
        return context;
    }

    /// <summary>
    /// Veritabanına test verisi ekler (kullanıcı + ürünler).
    /// </summary>
    private static async Task SeedTestData(AppDbContext context)
    {
        context.Users.Add(new User { Id = 1, Name = "Test Kullanıcı" });
        context.Products.AddRange(
            new Product { Id = 1, Name = "Laptop", Price = 450m, Stock = 10 },
            new Product { Id = 2, Name = "Mouse", Price = 25m, Stock = 50 }
        );
        await context.SaveChangesAsync();
    }

    /// <summary>
    /// Test: Uçtan uca sipariş akışı.
    /// Ürün ekleme → sepete ekleme → sipariş oluşturma → veritabanı doğrulama.
    /// </summary>
    [Fact]
    public async Task UctanUca_SiparisAkisi_Basarili()
    {
        // Arrange
        var dbName = $"IntegrationTest_{Guid.NewGuid()}";
        using var context = CreateContext(dbName);
        await SeedTestData(context);

        var productRepo = new ProductRepository(context);
        var cartRepo = new CartRepository(context);
        var orderRepo = new OrderRepository(context);
        var paymentService = new PaymentService(); // Gerçek mock payment (< 1000 = başarılı)

        var cartService = new CartService(cartRepo, productRepo);
        var orderService = new OrderService(cartRepo, productRepo, orderRepo, paymentService);

        // Act - Sepete ürün ekle
        var addRequest = new DTOs.AddToCartRequest { UserId = 1, ProductId = 1, Quantity = 1 };
        await cartService.AddToCartAsync(addRequest);

        // Act - Sipariş oluştur
        var order = await orderService.CreateOrderAsync(1);

        // Assert - Sipariş doğrulama
        Assert.NotNull(order);
        Assert.Equal("Onaylandı", order.Status);
        Assert.Equal(450m, order.TotalPrice);
        Assert.Single(order.OrderItems);

        // Assert - Veritabanı doğrulama: sipariş kaydedildi mi?
        var savedOrder = await context.Orders
            .Include(o => o.OrderItems)
            .FirstOrDefaultAsync(o => o.Id == order.Id);
        Assert.NotNull(savedOrder);
        Assert.Equal(1, savedOrder.UserId);
    }

    /// <summary>
    /// Test: Sipariş sonrası stok düşürülmeli.
    /// 10 stoklu üründen 2 adet sipariş → stok 8 olmalı.
    /// </summary>
    [Fact]
    public async Task SiparisSonrasi_StokDusmeli()
    {
        // Arrange
        var dbName = $"IntegrationTest_{Guid.NewGuid()}";
        using var context = CreateContext(dbName);
        await SeedTestData(context);

        var productRepo = new ProductRepository(context);
        var cartRepo = new CartRepository(context);
        var orderRepo = new OrderRepository(context);
        var paymentService = new PaymentService();
        var cartService = new CartService(cartRepo, productRepo);
        var orderService = new OrderService(cartRepo, productRepo, orderRepo, paymentService);

        // Act
        await cartService.AddToCartAsync(new DTOs.AddToCartRequest { UserId = 1, ProductId = 1, Quantity = 2 });
        await orderService.CreateOrderAsync(1);

        // Assert - Stok kontrolü
        var product = await context.Products.FindAsync(1);
        Assert.NotNull(product);
        Assert.Equal(8, product.Stock); // 10 - 2 = 8
    }

    /// <summary>
    /// Test: Sipariş sonrası sepet boş olmalı.
    /// Sipariş başarılı olunca tüm sepet öğeleri temizlenmeli.
    /// </summary>
    [Fact]
    public async Task SiparisSonrasi_SepetBosOlmali()
    {
        // Arrange
        var dbName = $"IntegrationTest_{Guid.NewGuid()}";
        using var context = CreateContext(dbName);
        await SeedTestData(context);

        var productRepo = new ProductRepository(context);
        var cartRepo = new CartRepository(context);
        var orderRepo = new OrderRepository(context);
        var paymentService = new PaymentService();
        var cartService = new CartService(cartRepo, productRepo);
        var orderService = new OrderService(cartRepo, productRepo, orderRepo, paymentService);

        // Act
        await cartService.AddToCartAsync(new DTOs.AddToCartRequest { UserId = 1, ProductId = 1, Quantity = 1 });
        await cartService.AddToCartAsync(new DTOs.AddToCartRequest { UserId = 1, ProductId = 2, Quantity = 2 });
        await orderService.CreateOrderAsync(1);

        // Assert - Sepet boş mu?
        var remainingItems = await context.CartItems.Where(ci => ci.UserId == 1).ToListAsync();
        Assert.Empty(remainingItems);
    }
}
