using Proje.DTOs;
using Proje.Models;
using Proje.Repositories.Interfaces;
using Proje.Services.Interfaces;

namespace Proje.Services;

/// <summary>
/// Sepet servisi implementasyonu.
/// Sepete ürün ekleme sırasında ürün varlığı ve stok kontrolü yapar.
/// </summary>
public class CartService : ICartService
{
    private readonly ICartRepository _cartRepository;
    private readonly IProductRepository _productRepository;

    public CartService(ICartRepository cartRepository, IProductRepository productRepository)
    {
        _cartRepository = cartRepository;
        _productRepository = productRepository;
    }

    /// <summary>
    /// Kullanıcının sepetindeki tüm öğeleri getirir.
    /// </summary>
    public async Task<List<CartItem>> GetCartAsync(int userId)
    {
        return await _cartRepository.GetByUserIdAsync(userId);
    }

    /// <summary>
    /// Sepete ürün ekler. Ekleme öncesinde aşağıdaki kontroller yapılır:
    ///   1. Ürün mevcut mu?
    ///   2. İstenen miktar stokta var mı?
    /// </summary>
    /// <exception cref="InvalidOperationException">
    /// Ürün bulunamazsa veya stok yetersizse fırlatılır.
    /// </exception>
    public async Task<CartItem> AddToCartAsync(AddToCartRequest request)
    {
        // Ürün var mı kontrol et
        var product = await _productRepository.GetByIdAsync(request.ProductId);
        if (product == null)
        {
            throw new InvalidOperationException("Ürün bulunamadı.");
        }

        // Stok yeterli mi kontrol et
        if (product.Stock < request.Quantity)
        {
            throw new InvalidOperationException("Stok yetersiz.");
        }

        var cartItem = new CartItem
        {
            UserId = request.UserId,
            ProductId = request.ProductId,
            Quantity = request.Quantity
        };

        await _cartRepository.AddAsync(cartItem);
        return cartItem;
    }
}
