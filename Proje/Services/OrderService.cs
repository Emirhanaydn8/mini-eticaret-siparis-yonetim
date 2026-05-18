using Proje.Models;
using Proje.Repositories.Interfaces;
using Proje.Services.Interfaces;

namespace Proje.Services;

/// <summary>
/// Sipariş servisi implementasyonu.
/// Tüm iş kuralları bu sınıfta yer alır.
/// 
/// Sipariş oluşturma akışı:
///   1. Kullanıcının sepeti getirilir
///   2. Sepet boşsa hata döner (Kural 1)
///   3. Her ürün için stok kontrolü yapılır (Kural 2)
///   4. Toplam fiyat hesaplanır
///   5. Ödeme servisi çağrılır (Kural 3)
///   6. Başarılıysa: sipariş oluşturulur, stok düşürülür, sepet temizlenir (Kural 4)
/// </summary>
public class OrderService : IOrderService
{
    private readonly ICartRepository _cartRepository;
    private readonly IProductRepository _productRepository;
    private readonly IOrderRepository _orderRepository;
    private readonly IPaymentService _paymentService;

    public OrderService(
        ICartRepository cartRepository,
        IProductRepository productRepository,
        IOrderRepository orderRepository,
        IPaymentService paymentService)
    {
        _cartRepository = cartRepository;
        _productRepository = productRepository;
        _orderRepository = orderRepository;
        _paymentService = paymentService;
    }

    /// <summary>
    /// Sipariş oluşturur. Tüm iş kurallarını uygular.
    /// </summary>
    /// <param name="userId">Sipariş veren kullanıcı ID'si</param>
    /// <returns>Oluşturulan sipariş</returns>
    /// <exception cref="InvalidOperationException">
    /// Sepet boşsa, stok yetersizse veya ödeme başarısızsa fırlatılır.
    /// </exception>
    public async Task<Order> CreateOrderAsync(int userId)
    {
        // 1. Kullanıcının sepetini getir
        var cartItems = await _cartRepository.GetByUserIdAsync(userId);

        // Kural 1: Sepet boş ise sipariş oluşturulamaz
        if (cartItems == null || cartItems.Count == 0)
        {
            throw new InvalidOperationException("Sepet boş. Sipariş oluşturulamaz.");
        }

        // Kural 2: Sepetteki tüm ürünlerin stoğu yeterli olmalı
        foreach (var item in cartItems)
        {
            var product = await _productRepository.GetByIdAsync(item.ProductId);
            if (product == null)
            {
                throw new InvalidOperationException($"Ürün bulunamadı: {item.ProductId}");
            }

            if (product.Stock < item.Quantity)
            {
                throw new InvalidOperationException(
                    $"Stok yetersiz: {product.Name} (Mevcut: {product.Stock}, İstenen: {item.Quantity})");
            }
        }

        // Toplam fiyatı hesapla
        decimal totalPrice = 0;
        foreach (var item in cartItems)
        {
            totalPrice += item.Product.Price * item.Quantity;
        }

        // Kural 3: Ödeme başarısız olursa sipariş oluşturulamaz
        bool paymentResult = _paymentService.ProcessPayment(totalPrice);
        if (!paymentResult)
        {
            throw new InvalidOperationException(
                $"Ödeme başarısız. Toplam tutar: {totalPrice:C}");
        }

        // Kural 4: Sipariş başarılıysa

        // 4a. Sipariş kaydı oluştur
        var order = new Order
        {
            UserId = userId,
            TotalPrice = totalPrice,
            Status = "Onaylandı",
            OrderItems = cartItems.Select(ci => new OrderItem
            {
                ProductId = ci.ProductId,
                Quantity = ci.Quantity,
                UnitPrice = ci.Product.Price
            }).ToList()
        };

        await _orderRepository.CreateAsync(order);

        // 4b. Stokları düşür
        foreach (var item in cartItems)
        {
            var product = await _productRepository.GetByIdAsync(item.ProductId);
            if (product != null)
            {
                product.Stock -= item.Quantity;
                await _productRepository.UpdateAsync(product);
            }
        }

        // 4c. Sepeti temizle
        await _cartRepository.ClearCartAsync(userId);

        return order;
    }

    /// <summary>
    /// ID'ye göre sipariş bilgisini getirir.
    /// </summary>
    public async Task<Order?> GetOrderAsync(int id)
    {
        return await _orderRepository.GetByIdAsync(id);
    }
}
