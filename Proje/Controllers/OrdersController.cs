using Microsoft.AspNetCore.Mvc;
using Proje.DTOs;
using Proje.Services.Interfaces;

namespace Proje.Controllers;

/// <summary>
/// Sipariş API endpoint'leri.
/// Yalnızca HTTP request/response yönetimi yapar, iş kuralı içermez.
/// Controller iş kurallarını OrderService'e delege eder.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class OrdersController : ControllerBase
{
    private readonly IOrderService _orderService;

    public OrdersController(IOrderService orderService)
    {
        _orderService = orderService;
    }

    /// <summary>
    /// Yeni bir sipariş oluşturur.
    /// İş kuralları (stok kontrolü, ödeme doğrulama vb.) OrderService tarafından uygulanır.
    /// </summary>
    /// <param name="request">Sipariş isteği (userId)</param>
    /// <returns>Oluşturulan sipariş veya hata</returns>
    [HttpPost]
    public async Task<IActionResult> CreateOrder([FromBody] CreateOrderRequest request)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        try
        {
            var order = await _orderService.CreateOrderAsync(request.UserId);
            return Ok(new
            {
                message = "Sipariş başarıyla oluşturuldu.",
                order = new
                {
                    order.Id,
                    order.UserId,
                    order.TotalPrice,
                    order.Status,
                    Items = order.OrderItems.Select(oi => new
                    {
                        oi.ProductId,
                        oi.Quantity,
                        oi.UnitPrice
                    })
                }
            });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    /// <summary>
    /// ID'ye göre sipariş bilgisini getirir.
    /// </summary>
    /// <param name="id">Sipariş ID</param>
    /// <returns>Sipariş detayı veya 404</returns>
    [HttpGet("{id}")]
    public async Task<IActionResult> GetOrder(int id)
    {
        var order = await _orderService.GetOrderAsync(id);
        if (order == null)
        {
            return NotFound(new { message = "Sipariş bulunamadı." });
        }

        return Ok(new
        {
            order.Id,
            order.UserId,
            order.TotalPrice,
            order.Status,
            Items = order.OrderItems.Select(oi => new
            {
                oi.ProductId,
                ProductName = oi.Product?.Name,
                oi.Quantity,
                oi.UnitPrice
            })
        });
    }
}
