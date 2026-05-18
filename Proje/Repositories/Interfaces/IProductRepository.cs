using Proje.Models;

namespace Proje.Repositories.Interfaces;

/// <summary>
/// Ürün veritabanı işlemleri için repository arayüzü
/// </summary>
public interface IProductRepository
{
    Task<List<Product>> GetAllAsync();
    Task<Product?> GetByIdAsync(int id);
    Task UpdateAsync(Product product);
}
