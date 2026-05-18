using Microsoft.EntityFrameworkCore;
using Proje.Data;
using Proje.Models;
using Proje.Repositories.Interfaces;

namespace Proje.Repositories;

/// <summary>
/// Ürün veritabanı işlemlerinin implementasyonu.
/// Doğrudan veritabanı ile iletişim kurar.
/// </summary>
public class ProductRepository : IProductRepository
{
    private readonly AppDbContext _context;

    public ProductRepository(AppDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Tüm ürünleri getirir.
    /// </summary>
    public async Task<List<Product>> GetAllAsync()
    {
        return await _context.Products.ToListAsync();
    }

    /// <summary>
    /// ID'ye göre tek bir ürün getirir.
    /// </summary>
    public async Task<Product?> GetByIdAsync(int id)
    {
        return await _context.Products.FindAsync(id);
    }

    /// <summary>
    /// Ürün bilgisini günceller (stok düşürme vb.).
    /// </summary>
    public async Task UpdateAsync(Product product)
    {
        _context.Products.Update(product);
        await _context.SaveChangesAsync();
    }
}
