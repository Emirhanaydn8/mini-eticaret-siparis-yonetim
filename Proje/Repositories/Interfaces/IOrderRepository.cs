using Proje.Models;

namespace Proje.Repositories.Interfaces;

/// <summary>
/// Sipariş veritabanı işlemleri için repository arayüzü
/// </summary>
public interface IOrderRepository
{
    Task<Order> CreateAsync(Order order);
    Task<Order?> GetByIdAsync(int id);
}
