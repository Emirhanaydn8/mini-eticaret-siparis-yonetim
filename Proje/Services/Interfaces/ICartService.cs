using Proje.DTOs;
using Proje.Models;

namespace Proje.Services.Interfaces;

/// <summary>
/// Sepet servisi arayüzü
/// </summary>
public interface ICartService
{
    /// <summary>
    /// Kullanıcının sepetindeki tüm öğeleri getirir.
    /// </summary>
    Task<List<CartItem>> GetCartAsync(int userId);

    /// <summary>
    /// Sepete yeni bir ürün ekler. Ürün varlığı ve stok kontrolü yapar.
    /// </summary>
    Task<CartItem> AddToCartAsync(AddToCartRequest request);
}
