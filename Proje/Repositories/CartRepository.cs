using Microsoft.EntityFrameworkCore;
using Proje.Data;
using Proje.Models;
using Proje.Repositories.Interfaces;

namespace Proje.Repositories;

/// <summary>
/// Sepet veritabanı işlemlerinin implementasyonu.
/// Doğrudan veritabanı ile iletişim kurar.
/// </summary>
public class CartRepository : ICartRepository
{
    private readonly AppDbContext _context;

    public CartRepository(AppDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Kullanıcının sepetindeki tüm öğeleri ürün bilgisiyle birlikte getirir.
    /// </summary>
    public async Task<List<CartItem>> GetByUserIdAsync(int userId)
    {
        return await _context.CartItems
            .Include(ci => ci.Product)
            .Where(ci => ci.UserId == userId)
            .ToListAsync();
    }

    /// <summary>
    /// Sepete yeni bir öğe ekler.
    /// </summary>
    public async Task AddAsync(CartItem item)
    {
        await _context.CartItems.AddAsync(item);
        await _context.SaveChangesAsync();
    }

    /// <summary>
    /// Kullanıcının sepetini tamamen temizler.
    /// Sipariş başarıyla oluşturulduktan sonra çağrılır.
    /// </summary>
    public async Task ClearCartAsync(int userId)
    {
        var items = await _context.CartItems
            .Where(ci => ci.UserId == userId)
            .ToListAsync();

        _context.CartItems.RemoveRange(items);
        await _context.SaveChangesAsync();
    }
}
