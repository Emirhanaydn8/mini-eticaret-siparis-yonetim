using Moq;
using Proje.DTOs;
using Proje.Models;
using Proje.Repositories.Interfaces;
using Proje.Services;

namespace Proje.Tests.UnitTests;

/// <summary>
/// CartService iş kuralları birim testleri.
/// 
/// Repository bağımlılıkları Moq ile mock edilmiştir.
/// Sepete ürün ekleme sırasında ürün varlığı ve stok kontrolü test edilir.
/// </summary>
public class CartServiceTests
{
    private readonly Mock<ICartRepository> _mockCartRepo;
    private readonly Mock<IProductRepository> _mockProductRepo;
    private readonly CartService _cartService;

    public CartServiceTests()
    {
        _mockCartRepo = new Mock<ICartRepository>();
        _mockProductRepo = new Mock<IProductRepository>();
        _cartService = new CartService(_mockCartRepo.Object, _mockProductRepo.Object);
    }

    /// <summary>
    /// Test: Sepete başarılı ürün ekleme.
    /// Ürün mevcut ve stok yeterli → sepete eklenmeli.
    /// </summary>
    [Fact]
    public async Task AddToCartAsync_BasariliEkleme_CartItemDonmeli()
    {
        // Arrange
        var product = new Product { Id = 1, Name = "Laptop", Price = 450m, Stock = 10 };
        _mockProductRepo.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(product);

        var request = new AddToCartRequest { UserId = 1, ProductId = 1, Quantity = 2 };

        // Act
        var result = await _cartService.AddToCartAsync(request);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(1, result.UserId);
        Assert.Equal(1, result.ProductId);
        Assert.Equal(2, result.Quantity);
        _mockCartRepo.Verify(r => r.AddAsync(It.IsAny<CartItem>()), Times.Once);
    }

    /// <summary>
    /// Test: Olmayan ürün sepete ekleme.
    /// Ürün veritabanında yoksa hata fırlatılmalı.
    /// </summary>
    [Fact]
    public async Task AddToCartAsync_OlmayanUrun_HataFirlatmali()
    {
        // Arrange
        _mockProductRepo.Setup(r => r.GetByIdAsync(999)).ReturnsAsync((Product?)null);

        var request = new AddToCartRequest { UserId = 1, ProductId = 999, Quantity = 1 };

        // Act & Assert
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(
            () => _cartService.AddToCartAsync(request));

        Assert.Contains("Ürün bulunamadı", exception.Message);
    }

    /// <summary>
    /// Test: Stoktan fazla miktar sepete ekleme.
    /// İstenen miktar stoktan fazlaysa hata fırlatılmalı.
    /// </summary>
    [Fact]
    public async Task AddToCartAsync_StokYetersiz_HataFirlatmali()
    {
        // Arrange
        var product = new Product { Id = 1, Name = "Monitor", Price = 600m, Stock = 2 };
        _mockProductRepo.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(product);

        var request = new AddToCartRequest { UserId = 1, ProductId = 1, Quantity = 5 };

        // Act & Assert
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(
            () => _cartService.AddToCartAsync(request));

        Assert.Contains("Stok yetersiz", exception.Message);
    }
}
