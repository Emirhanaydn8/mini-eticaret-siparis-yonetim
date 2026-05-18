using Proje.Services.Interfaces;

namespace Proje.Services;

/// <summary>
/// Mock ödeme servisi implementasyonu.
/// Gerçek bir ödeme entegrasyonu yerine basit bir kural uygulanır:
///   - amount &lt; 1000 → ödeme başarılı (true)
///   - amount >= 1000 → ödeme başarısız (false)
/// 
/// Bu servis testlerde Moq ile mock edilerek farklı senaryolar test edilir.
/// </summary>
public class PaymentService : IPaymentService
{
    /// <summary>
    /// Mock ödeme işlemi.
    /// </summary>
    /// <param name="amount">Ödeme tutarı</param>
    /// <returns>Tutar 1000'den küçükse true, aksi halde false</returns>
    public bool ProcessPayment(decimal amount)
    {
        // Mock kural: 1000 TL altı ödemeler başarılı
        return amount < 1000;
    }
}
