using Microsoft.AspNetCore.Mvc;
using Proje.Repositories.Interfaces;

namespace Proje.Controllers;

/// <summary>
/// Ürün API endpoint'leri.
/// Yalnızca HTTP request/response yönetimi yapar, iş kuralı içermez.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly IProductRepository _productRepository;

    public ProductsController(IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }

    /// <summary>
    /// Tüm ürünleri listeler.
    /// </summary>
    /// <returns>Ürün listesi</returns>
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var products = await _productRepository.GetAllAsync();
        return Ok(products);
    }

    /// <summary>
    /// ID'ye göre tek bir ürün getirir.
    /// </summary>
    /// <param name="id">Ürün ID</param>
    /// <returns>Ürün bilgisi veya 404</returns>
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var product = await _productRepository.GetByIdAsync(id);
        if (product == null)
        {
            return NotFound(new { message = "Ürün bulunamadı." });
        }
        return Ok(product);
    }
}
