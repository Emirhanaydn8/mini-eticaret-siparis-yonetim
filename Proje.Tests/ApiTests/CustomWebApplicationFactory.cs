using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Proje.Data;
using Proje.Models;

namespace Proje.Tests.ApiTests;

/// <summary>
/// API testleri için özel WebApplicationFactory.
/// 
/// SQLite veritabanını InMemory ile değiştirerek testlerin
/// bağımsız ve hızlı çalışmasını sağlar.
/// 
/// Önemli: Hem DbContextOptions hem de AppDbContext servis kayıtları
/// tamamen kaldırılıp yeniden eklenir. Aksi halde "multiple providers" hatası alınır.
/// </summary>
public class CustomWebApplicationFactory : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(Microsoft.AspNetCore.Hosting.IWebHostBuilder builder)
    {
        builder.ConfigureServices(services =>
        {
            // Mevcut DbContext ve DbContextOptions kayıtlarını kaldır
            var descriptorsToRemove = services
                .Where(d =>
                    d.ServiceType == typeof(DbContextOptions<AppDbContext>) ||
                    d.ServiceType == typeof(AppDbContext) ||
                    d.ServiceType.FullName?.Contains("EntityFrameworkCore") == true)
                .ToList();

            foreach (var descriptor in descriptorsToRemove)
            {
                services.Remove(descriptor);
            }

            // InMemory veritabanı ile yeniden kaydet
            var dbName = $"TestDb_{Guid.NewGuid()}";
            services.AddDbContext<AppDbContext>(options =>
            {
                options.UseInMemoryDatabase(databaseName: dbName);
            });

            // Veritabanını seed et
            var sp = services.BuildServiceProvider();
            using var scope = sp.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            db.Database.EnsureCreated();

            // Test verisi ekle
            if (!db.Users.Any())
            {
                db.Users.AddRange(
                    new User { Id = 1, Name = "Ali Yılmaz" },
                    new User { Id = 2, Name = "Ayşe Kaya" }
                );

                db.Products.AddRange(
                    new Product { Id = 1, Name = "Laptop", Price = 450m, Stock = 10 },
                    new Product { Id = 2, Name = "Mouse", Price = 25m, Stock = 50 },
                    new Product { Id = 3, Name = "Klavye", Price = 75m, Stock = 30 },
                    new Product { Id = 4, Name = "Monitor", Price = 600m, Stock = 5 },
                    new Product { Id = 5, Name = "Kulaklık", Price = 150m, Stock = 20 }
                );

                db.SaveChanges();
            }
        });
    }
}
