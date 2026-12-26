namespace AftabShop.Application.Ordering.ReadModels;

/// <summary>
/// پورت «سمت خواندن». جدا از <c>IOrderRepository</c> است چون قراردادش متفاوت است:
/// Repository برای «Aggregate کامل» است، این برای «داده‌ی نمایشی، سبک و بهینه».
/// یکسان‌گرفتن این دو، شایع‌ترین اشتباه در CQRSِ نیمه‌کاره است.
/// </summary>
public interface IOrderReadModel
{
    Task<OrderDetailsView?> FindAsync(Guid orderId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<OrderSummaryView>> ListByCustomerAsync(Guid customerId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<OrderSummaryView>> ListRecentAsync(int take, CancellationToken cancellationToken = default);
}
