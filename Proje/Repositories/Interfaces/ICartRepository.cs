using Proje.Models;

namespace Proje.Repositories.Interfaces;

/// <summary>
/// Sepet veritabanı işlemleri için repository arayüzü
/// </summary>
public interface ICartRepository
{
    Task<List<CartItem>> GetByUserIdAsync(int userId);
    Task AddAsync(CartItem item);
    Task ClearCartAsync(int userId);
}
