using Microsoft.EntityFrameworkCore;
using Proje.Data;
using Proje.Models;
using Proje.Repositories.Interfaces;

namespace Proje.Repositories;

/// <summary>
/// Sipariş veritabanı işlemlerinin implementasyonu.
/// Doğrudan veritabanı ile iletişim kurar.
/// </summary>
public class OrderRepository : IOrderRepository
{
    private readonly AppDbContext _context;

    public OrderRepository(AppDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Yeni bir sipariş kaydı oluşturur (order items ile birlikte).
    /// </summary>
    public async Task<Order> CreateAsync(Order order)
    {
        await _context.Orders.AddAsync(order);
        await _context.SaveChangesAsync();
        return order;
    }

    /// <summary>
    /// ID'ye göre sipariş bilgisini sipariş kalemleri ve ürün bilgisiyle birlikte getirir.
    /// </summary>
    public async Task<Order?> GetByIdAsync(int id)
    {
        return await _context.Orders
            .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Product)
            .FirstOrDefaultAsync(o => o.Id == id);
    }
}
