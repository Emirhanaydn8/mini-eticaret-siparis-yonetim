using Microsoft.AspNetCore.Mvc;
using Proje.DTOs;
using Proje.Services.Interfaces;

namespace Proje.Controllers;

/// <summary>
/// Sepet API endpoint'leri.
/// Yalnızca HTTP request/response yönetimi yapar, iş kuralı içermez.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class CartController : ControllerBase
{
    private readonly ICartService _cartService;

    public CartController(ICartService cartService)
    {
        _cartService = cartService;
    }

    /// <summary>
    /// Sepete ürün ekler.
    /// </summary>
    /// <param name="request">Ekleme isteği (userId, productId, quantity)</param>
    /// <returns>Eklenen sepet öğesi veya hata</returns>
    [HttpPost("add")]
    public async Task<IActionResult> AddToCart([FromBody] AddToCartRequest request)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        try
        {
            var cartItem = await _cartService.AddToCartAsync(request);
            return Ok(new
            {
                message = "Ürün sepete eklendi.",
                cartItem = new
                {
                    cartItem.Id,
                    cartItem.UserId,
                    cartItem.ProductId,
                    cartItem.Quantity
                }
            });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    /// <summary>
    /// Kullanıcının sepetini getirir.
    /// </summary>
    /// <param name="userId">Kullanıcı ID</param>
    /// <returns>Sepetteki ürünler</returns>
    [HttpGet("{userId}")]
    public async Task<IActionResult> GetCart(int userId)
    {
        var cartItems = await _cartService.GetCartAsync(userId);
        return Ok(cartItems.Select(ci => new
        {
            ci.Id,
            ci.UserId,
            ci.ProductId,
            ci.Quantity,
            ProductName = ci.Product?.Name,
            ProductPrice = ci.Product?.Price
        }));
    }
}
