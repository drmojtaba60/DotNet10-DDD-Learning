using AftabShop.Domain.Ordering.ValueObjects;

namespace AftabShop.Domain.Ordering;

/// <summary>
/// «مخزن» (Repository) در معنای DDD: یک مجموعه‌ی رفتاری در سطح **Aggregate**.
/// نکته‌های مهم:
/// ۱) قرارداد در دامنه است، پیاده‌سازی در زیرساخت (وارونگی وابستگی).
/// ۲) هیچ‌جا <c>IQueryable</c> برنمی‌گردانیم؛ اگر برگردانیم، لایه‌ی بالاتر می‌تواند کوئری دلخواه بسازد
///    و «مدل دامنه» به «مدل دیتابیس» فروبپاشد.
/// ۳) برای هر Aggregate فقط یک Repository؛ نه یکی برای Order و یکی برای OrderLine.
/// </summary>
public interface IOrderRepository
{
    Task<Order?> FindAsync(OrderId id, CancellationToken cancellationToken = default);

    Task AddAsync(Order order, CancellationToken cancellationToken = default);

    Task<bool> ExistsByNumberAsync(OrderNumber number, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Order>> ListByCustomerAsync(CustomerId customerId, CancellationToken cancellationToken = default);
}
