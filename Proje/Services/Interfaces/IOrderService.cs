using Proje.Models;

namespace Proje.Services.Interfaces;

/// <summary>
/// Sipariş servisi arayüzü
/// </summary>
public interface IOrderService
{
    /// <summary>
    /// Kullanıcının sepetindeki ürünlerden sipariş oluşturur.
    /// İş kurallarını (stok, ödeme, sepet kontrolü) uygular.
    /// </summary>
    Task<Order> CreateOrderAsync(int userId);

    /// <summary>
    /// ID'ye göre sipariş bilgisini getirir.
    /// </summary>
    Task<Order?> GetOrderAsync(int id);
}
