namespace Proje.Models;

/// <summary>
/// Kullanıcı modeli
/// </summary>
public class User
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;

    // Navigation properties
    public List<CartItem> CartItems { get; set; } = new();
    public List<Order> Orders { get; set; } = new();
}
