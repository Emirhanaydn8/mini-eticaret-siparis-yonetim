using Moq;
using Proje.Models;
using Proje.Repositories.Interfaces;
using Proje.Services;
using Proje.Services.Interfaces;

namespace Proje.Tests.UnitTests;

/// <summary>
/// OrderService iş kuralları birim testleri.
/// 
/// Tüm dış bağımlılıklar (repository, payment service) Moq ile mock edilmiştir.
/// Bu sayede testler bağımsız çalışır ve yalnızca iş kuralları doğrulanır.
/// </summary>
public class OrderServiceTests
{
    private readonly Mock<ICartRepository> _mockCartRepo;
    private readonly Mock<IProductRepository> _mockProductRepo;
    private readonly Mock<IOrderRepository> _mockOrderRepo;
    private readonly Mock<IPaymentService> _mockPaymentService;
    private readonly OrderService _orderService;

    public OrderServiceTests()
    {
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
    }

    /// <summary>
    /// Test: Başarılı sipariş oluşturma.
    /// Sepet dolu, stok yeterli, ödeme başarılı → sipariş oluşturulmalı.
    /// </summary>
    [Fact]
    public async Task CreateOrderAsync_BasariliSiparis_OrderOlusturulmali()
    {
        // Arrange
        var userId = 1;
        var product = new Product { Id = 1, Name = "Laptop", Price = 450m, Stock = 10 };
        var cartItems = new List<CartItem>
        {
            new CartItem { Id = 1, UserId = userId, ProductId = 1, Quantity = 1, Product = product }
        };

        _mockCartRepo.Setup(r => r.GetByUserIdAsync(userId)).ReturnsAsync(cartItems);
        _mockProductRepo.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(product);
        _mockPaymentService.Setup(p => p.ProcessPayment(450m)).Returns(true);
        _mockOrderRepo.Setup(r => r.CreateAsync(It.IsAny<Order>()))
            .ReturnsAsync((Order o) => { o.Id = 1; return o; });

        // Act
        var order = await _orderService.CreateOrderAsync(userId);

        // Assert
        Assert.NotNull(order);
        Assert.Equal("Onaylandı", order.Status);
        Assert.Equal(450m, order.TotalPrice);
        Assert.Single(order.OrderItems);
    }

    /// <summary>
    /// Test: Boş sepet ile sipariş oluşturma.
    /// Kural 1: Sepet boş ise sipariş oluşturulamaz.
    /// </summary>
    [Fact]
    public async Task CreateOrderAsync_BosSepet_HataFirlatmali()
    {
        // Arrange
        var userId = 1;
        _mockCartRepo.Setup(r => r.GetByUserIdAsync(userId)).ReturnsAsync(new List<CartItem>());

        // Act & Assert
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(
            () => _orderService.CreateOrderAsync(userId));

        Assert.Contains("Sepet boş", exception.Message);
    }

    /// <summary>
    /// Test: Stok yetersizliği.
    /// Kural 2: Sepetteki ürünlerin stoğu yeterli olmalı.
    /// </summary>
    [Fact]
    public async Task CreateOrderAsync_StokYetersiz_HataFirlatmali()
    {
        // Arrange
        var userId = 1;
        var product = new Product { Id = 1, Name = "Monitor", Price = 600m, Stock = 2 };
        var cartItems = new List<CartItem>
        {
            new CartItem { Id = 1, UserId = userId, ProductId = 1, Quantity = 5, Product = product }
        };

        _mockCartRepo.Setup(r => r.GetByUserIdAsync(userId)).ReturnsAsync(cartItems);
        _mockProductRepo.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(product);

        // Act & Assert
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(
            () => _orderService.CreateOrderAsync(userId));

        Assert.Contains("Stok yetersiz", exception.Message);
    }

    /// <summary>
    /// Test: Ödeme başarısızlığı.
    /// Kural 3: Ödeme başarısız olursa sipariş oluşturulamaz.
    /// (Toplam tutar >= 1000 olduğunda mock payment false döner)
    /// </summary>
    [Fact]
    public async Task CreateOrderAsync_OdemeBasarisiz_HataFirlatmali()
    {
        // Arrange
        var userId = 1;
        var product = new Product { Id = 1, Name = "Laptop", Price = 500m, Stock = 10 };
        var cartItems = new List<CartItem>
        {
            new CartItem { Id = 1, UserId = userId, ProductId = 1, Quantity = 2, Product = product }
        };
        // 500 * 2 = 1000 → ödeme başarısız

        _mockCartRepo.Setup(r => r.GetByUserIdAsync(userId)).ReturnsAsync(cartItems);
        _mockProductRepo.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(product);
        _mockPaymentService.Setup(p => p.ProcessPayment(1000m)).Returns(false);

        // Act & Assert
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(
            () => _orderService.CreateOrderAsync(userId));

        Assert.Contains("Ödeme başarısız", exception.Message);
    }

    /// <summary>
    /// Test: Başarılı siparişte stok azalıyor mu?
    /// Kural 4: Sipariş başarılı olursa stok düşürülmeli.
    /// </summary>
    [Fact]
    public async Task CreateOrderAsync_BasariliSiparis_StokAzaltilmali()
    {
        // Arrange
        var userId = 1;
        var product = new Product { Id = 1, Name = "Mouse", Price = 25m, Stock = 50 };
        var cartItems = new List<CartItem>
        {
            new CartItem { Id = 1, UserId = userId, ProductId = 1, Quantity = 3, Product = product }
        };

        _mockCartRepo.Setup(r => r.GetByUserIdAsync(userId)).ReturnsAsync(cartItems);
        _mockProductRepo.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(product);
        _mockPaymentService.Setup(p => p.ProcessPayment(75m)).Returns(true);
        _mockOrderRepo.Setup(r => r.CreateAsync(It.IsAny<Order>()))
            .ReturnsAsync((Order o) => { o.Id = 1; return o; });

        // Act
        await _orderService.CreateOrderAsync(userId);

        // Assert - Stok 50'den 47'ye düşmeli (3 adet alındı)
        Assert.Equal(47, product.Stock);
        _mockProductRepo.Verify(r => r.UpdateAsync(product), Times.Once);
    }

    /// <summary>
    /// Test: Başarılı siparişte sepet temizleniyor mu?
    /// Kural 4: Sipariş başarılı olursa sepet temizlenmeli.
    /// </summary>
    [Fact]
    public async Task CreateOrderAsync_BasariliSiparis_SepetTemizlenmeli()
    {
        // Arrange
        var userId = 1;
        var product = new Product { Id = 1, Name = "Kulaklık", Price = 150m, Stock = 20 };
        var cartItems = new List<CartItem>
        {
            new CartItem { Id = 1, UserId = userId, ProductId = 1, Quantity = 1, Product = product }
        };

        _mockCartRepo.Setup(r => r.GetByUserIdAsync(userId)).ReturnsAsync(cartItems);
        _mockProductRepo.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(product);
        _mockPaymentService.Setup(p => p.ProcessPayment(150m)).Returns(true);
        _mockOrderRepo.Setup(r => r.CreateAsync(It.IsAny<Order>()))
            .ReturnsAsync((Order o) => { o.Id = 1; return o; });

        // Act
        await _orderService.CreateOrderAsync(userId);

        // Assert - Sepet temizleme metodu çağrılmalı
        _mockCartRepo.Verify(r => r.ClearCartAsync(userId), Times.Once);
    }
}
