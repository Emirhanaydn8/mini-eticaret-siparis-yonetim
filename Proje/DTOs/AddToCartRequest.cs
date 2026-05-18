using System.ComponentModel.DataAnnotations;

namespace Proje.DTOs;

/// <summary>
/// Sepete ürün ekleme isteği
/// </summary>
public class AddToCartRequest
{
    [Required]
    public int UserId { get; set; }

    [Required]
    public int ProductId { get; set; }

    [Required]
    [Range(1, int.MaxValue, ErrorMessage = "Miktar en az 1 olmalıdır.")]
    public int Quantity { get; set; }
}
