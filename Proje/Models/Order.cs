namespace Proje.Models;

/// <summary>
/// Sipariş modeli
/// </summary>
public class Order
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public decimal TotalPrice { get; set; }
    public string Status { get; set; } = string.Empty;

    // Navigation properties
    public User User { get; set; } = null!;
    public List<OrderItem> OrderItems { get; set; } = new();
}
