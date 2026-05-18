using System.Net;
using System.Text;
using System.Text.Json;

namespace Proje.Tests.ApiTests;

/// <summary>
/// Sepet API endpoint testleri.
/// 
/// WebApplicationFactory kullanarak gerçek HTTP pipeline test edilir.
/// Başarılı ekleme, geçersiz input ve sepet listeleme test edilir.
/// </summary>
public class CartApiTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client;

    public CartApiTests(CustomWebApplicationFactory factory)
    {
        _client = factory.CreateClient();
    }

    /// <summary>
    /// Test: POST /api/cart/add → 200 OK (başarılı ekleme).
    /// </summary>
    [Fact]
    public async Task AddToCart_BasariliEkleme_200OK()
    {
        // Arrange
        var request = new { UserId = 1, ProductId = 1, Quantity = 1 };
        var content = new StringContent(
            JsonSerializer.Serialize(request),
            Encoding.UTF8,
            "application/json");

        // Act
        var response = await _client.PostAsync("/api/cart/add", content);

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var responseContent = await response.Content.ReadAsStringAsync();
        var result = JsonSerializer.Deserialize<JsonElement>(responseContent);

        Assert.True(result.TryGetProperty("message", out var message));
        Assert.Contains("sepete eklendi", message.GetString(), StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>
    /// Test: POST /api/cart/add → 400 Bad Request (geçersiz quantity).
    /// </summary>
    [Fact]
    public async Task AddToCart_GecersizMiktar_400BadRequest()
    {
        // Arrange
        var request = new { UserId = 1, ProductId = 1, Quantity = 0 };
        var content = new StringContent(
            JsonSerializer.Serialize(request),
            Encoding.UTF8,
            "application/json");

        // Act
        var response = await _client.PostAsync("/api/cart/add", content);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    /// <summary>
    /// Test: GET /api/cart/{userId} → 200 OK (sepet listesi).
    /// </summary>
    [Fact]
    public async Task GetCart_200OK_ListeDoner()
    {
        // Act
        var response = await _client.GetAsync("/api/cart/1");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var content = await response.Content.ReadAsStringAsync();
        var cart = JsonSerializer.Deserialize<JsonElement>(content);

        Assert.Equal(JsonValueKind.Array, cart.ValueKind);
    }
}
