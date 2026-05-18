using System.Net;
using System.Text;
using System.Text.Json;

namespace Proje.Tests.ApiTests;

/// <summary>
/// Sipariş API endpoint testleri.
/// 
/// WebApplicationFactory kullanarak gerçek HTTP pipeline test edilir.
/// Başarılı sipariş, boş sepet, olmayan sipariş ve response yapısı doğrulanır.
/// </summary>
public class OrdersApiTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client;

    public OrdersApiTests(CustomWebApplicationFactory factory)
    {
        _client = factory.CreateClient();
    }

    /// <summary>
    /// Test: POST /api/orders → 400 Bad Request (boş sepet).
    /// Kullanıcının sepeti boş olduğunda sipariş oluşturulamamalı.
    /// </summary>
    [Fact]
    public async Task CreateOrder_BosSepet_400BadRequest()
    {
        // Arrange
        var request = new { UserId = 2 }; // User 2'nin sepeti boş
        var content = new StringContent(
            JsonSerializer.Serialize(request),
            Encoding.UTF8,
            "application/json");

        // Act
        var response = await _client.PostAsync("/api/orders", content);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);

        var responseContent = await response.Content.ReadAsStringAsync();
        var result = JsonSerializer.Deserialize<JsonElement>(responseContent);

        Assert.True(result.TryGetProperty("message", out var message));
        Assert.Contains("Sepet boş", message.GetString());
    }

    /// <summary>
    /// Test: POST /api/orders → 200 OK (başarılı sipariş).
    /// Önce sepete ürün eklenir, ardından sipariş oluşturulur.
    /// </summary>
    [Fact]
    public async Task CreateOrder_BasariliSiparis_200OK()
    {
        // Arrange - Sepete ürün ekle
        var cartRequest = new { UserId = 1, ProductId = 2, Quantity = 1 }; // Mouse - 25 TL
        var cartContent = new StringContent(
            JsonSerializer.Serialize(cartRequest),
            Encoding.UTF8,
            "application/json");
        await _client.PostAsync("/api/cart/add", cartContent);

        // Act - Sipariş oluştur
        var orderRequest = new { UserId = 1 };
        var orderContent = new StringContent(
            JsonSerializer.Serialize(orderRequest),
            Encoding.UTF8,
            "application/json");
        var response = await _client.PostAsync("/api/orders", orderContent);

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var responseBody = await response.Content.ReadAsStringAsync();
        var result = JsonSerializer.Deserialize<JsonElement>(responseBody);

        Assert.True(result.TryGetProperty("message", out var message));
        Assert.Contains("başarıyla oluşturuldu", message.GetString());

        Assert.True(result.TryGetProperty("order", out var order));
        Assert.True(order.TryGetProperty("status", out var status) || order.TryGetProperty("Status", out status));
    }

    /// <summary>
    /// Test: GET /api/orders/{id} → 404 Not Found (olmayan sipariş).
    /// </summary>
    [Fact]
    public async Task GetOrder_OlmayanSiparis_404NotFound()
    {
        // Act
        var response = await _client.GetAsync("/api/orders/999");

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    /// <summary>
    /// Test: POST /api/orders → 400 Bad Request (geçersiz input - boş body).
    /// </summary>
    [Fact]
    public async Task CreateOrder_GecersizInput_400BadRequest()
    {
        // Arrange - Boş/geçersiz JSON
        var content = new StringContent(
            "{}",
            Encoding.UTF8,
            "application/json");

        // Act
        var response = await _client.PostAsync("/api/orders", content);

        // Assert - UserId = 0 olduğu için sepet boş olacak
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }
}
