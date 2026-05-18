using System.Net;
using System.Text.Json;

namespace Proje.Tests.ApiTests;

/// <summary>
/// Ürün API endpoint testleri.
/// 
/// WebApplicationFactory kullanarak gerçek HTTP pipeline test edilir.
/// Doğru status code, response yapısı ve edge case'ler doğrulanır.
/// </summary>
public class ProductsApiTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client;

    public ProductsApiTests(CustomWebApplicationFactory factory)
    {
        _client = factory.CreateClient();
    }

    /// <summary>
    /// Test: GET /api/products → 200 OK + ürün listesi döner.
    /// </summary>
    [Fact]
    public async Task GetProducts_200OK_UrunListesiDoner()
    {
        // Act
        var response = await _client.GetAsync("/api/products");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var content = await response.Content.ReadAsStringAsync();
        var products = JsonSerializer.Deserialize<JsonElement>(content);

        Assert.Equal(JsonValueKind.Array, products.ValueKind);
        Assert.True(products.GetArrayLength() > 0);
    }

    /// <summary>
    /// Test: GET /api/products/{id} → 200 OK (mevcut ürün).
    /// </summary>
    [Fact]
    public async Task GetProductById_MevcutUrun_200OK()
    {
        // Act
        var response = await _client.GetAsync("/api/products/1");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var content = await response.Content.ReadAsStringAsync();
        var product = JsonSerializer.Deserialize<JsonElement>(content);

        Assert.True(product.TryGetProperty("id", out _) || product.TryGetProperty("Id", out _));
    }

    /// <summary>
    /// Test: GET /api/products/{id} → 404 Not Found (olmayan ürün).
    /// </summary>
    [Fact]
    public async Task GetProductById_OlmayanUrun_404NotFound()
    {
        // Act
        var response = await _client.GetAsync("/api/products/999");

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
