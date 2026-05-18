namespace Proje.Services.Interfaces;

/// <summary>
/// Ödeme servisi arayüzü.
/// Mock edilebilir olması için interface olarak tanımlanmıştır.
/// </summary>
public interface IPaymentService
{
    /// <summary>
    /// Ödeme işlemini gerçekleştirir.
    /// </summary>
    /// <param name="amount">Ödeme tutarı</param>
    /// <returns>Ödeme başarılıysa true, aksi halde false</returns>
    bool ProcessPayment(decimal amount);
}
