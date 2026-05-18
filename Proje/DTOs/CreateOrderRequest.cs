using System.ComponentModel.DataAnnotations;

namespace Proje.DTOs;

/// <summary>
/// Sipariş oluşturma isteği
/// </summary>
public class CreateOrderRequest
{
    [Required]
    public int UserId { get; set; }
}
