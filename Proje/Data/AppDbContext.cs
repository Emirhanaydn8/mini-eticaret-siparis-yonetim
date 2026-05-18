using Microsoft.EntityFrameworkCore;
using Proje.Models;

namespace Proje.Data;

/// <summary>
/// Entity Framework Core veritabanı context sınıfı.
/// Tüm tablo tanımlamaları ve seed data burada yer alır.
/// </summary>
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<CartItem> CartItems => Set<CartItem>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // ---- İlişki tanımlamaları ----

        // CartItem → User (many-to-one)
        modelBuilder.Entity<CartItem>()
            .HasOne(ci => ci.User)
            .WithMany(u => u.CartItems)
            .HasForeignKey(ci => ci.UserId);

        // CartItem → Product (many-to-one)
        modelBuilder.Entity<CartItem>()
            .HasOne(ci => ci.Product)
            .WithMany()
            .HasForeignKey(ci => ci.ProductId);

        // Order → User (many-to-one)
        modelBuilder.Entity<Order>()
            .HasOne(o => o.User)
            .WithMany(u => u.Orders)
            .HasForeignKey(o => o.UserId);

        // OrderItem → Order (many-to-one)
        modelBuilder.Entity<OrderItem>()
            .HasOne(oi => oi.Order)
            .WithMany(o => o.OrderItems)
            .HasForeignKey(oi => oi.OrderId);

        // OrderItem → Product (many-to-one)
        modelBuilder.Entity<OrderItem>()
            .HasOne(oi => oi.Product)
            .WithMany()
            .HasForeignKey(oi => oi.ProductId);

        // ---- Decimal hassasiyet ayarları ----
        modelBuilder.Entity<Product>()
            .Property(p => p.Price)
            .HasColumnType("decimal(18,2)");

        modelBuilder.Entity<Order>()
            .Property(o => o.TotalPrice)
            .HasColumnType("decimal(18,2)");

        modelBuilder.Entity<OrderItem>()
            .Property(oi => oi.UnitPrice)
            .HasColumnType("decimal(18,2)");

        // ---- Seed Data ----
        modelBuilder.Entity<User>().HasData(
            new User { Id = 1, Name = "Ali Yılmaz" },
            new User { Id = 2, Name = "Ayşe Kaya" }
        );

        modelBuilder.Entity<Product>().HasData(
            new Product { Id = 1, Name = "Laptop", Price = 450.00m, Stock = 10 },
            new Product { Id = 2, Name = "Mouse", Price = 25.00m, Stock = 50 },
            new Product { Id = 3, Name = "Klavye", Price = 75.00m, Stock = 30 },
            new Product { Id = 4, Name = "Monitor", Price = 600.00m, Stock = 5 },
            new Product { Id = 5, Name = "Kulaklık", Price = 150.00m, Stock = 20 }
        );
    }
}
