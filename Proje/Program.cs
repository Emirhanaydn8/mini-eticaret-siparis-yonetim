using Microsoft.EntityFrameworkCore;
using Proje.Data;
using Proje.Repositories;
using Proje.Repositories.Interfaces;
using Proje.Services;
using Proje.Services.Interfaces;

var builder = WebApplication.CreateBuilder(args);

// ---- Veritabanı (EF Core + SQLite) ----
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")
        ?? "Data Source=ecommerce.db"));

// ---- Repository DI Kayıtları ----
builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped<ICartRepository, CartRepository>();
builder.Services.AddScoped<IOrderRepository, OrderRepository>();

// ---- Service DI Kayıtları ----
builder.Services.AddScoped<IPaymentService, PaymentService>();
builder.Services.AddScoped<ICartService, CartService>();
builder.Services.AddScoped<IOrderService, OrderService>();

// ---- Controller & OpenAPI ----
builder.Services.AddControllers();
builder.Services.AddOpenApi();

var app = builder.Build();

// ---- Otomatik Migration (Development) ----
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();
}

// ---- HTTP Pipeline ----
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseDefaultFiles();
app.UseStaticFiles();
app.UseAuthorization();
app.MapControllers();

app.Run();

// Test projesinde WebApplicationFactory tarafından erişilebilmesi için partial class
public partial class Program { }
