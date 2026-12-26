using AftabShop.Domain.Ordering;
using AftabShop.Domain.Ordering.ValueObjects;
using Microsoft.EntityFrameworkCore;

namespace AftabShop.Infrastructure.Persistence.Repositories;

/// <summary>
/// پیاده‌سازی ماندگاری <see cref="IOrderRepository"/> با EF Core.
/// نکته‌های مهم:
/// ۱) «بارگذاری کامل Aggregate»: سفارش همیشه همراه اقلامش بارگذاری می‌شود (Include) تا ناورداها برقرار بمانند.
/// ۲) هیچ <c>SaveChanges</c> ای این‌جا نیست؛ Commit کار Unit of Work است.
/// ۳) ردیابی تغییرات (Tracking) فعال است تا تغییرات Aggregate به‌صورت خودکار تشخیص داده شوند؛
///    این همان «الگوی تغییر واحد» است که با Aggregate هم‌خوانی طبیعی دارد.
/// </summary>
public sealed class EfOrderRepository(AftabShopDbContext dbContext) : IOrderRepository
{
    public Task<Order?> FindAsync(OrderId id, CancellationToken cancellationToken = default)
        => dbContext.Orders
            .Include(order => order.Lines)
            .FirstOrDefaultAsync(order => order.Id == id, cancellationToken);

    public async Task AddAsync(Order order, CancellationToken cancellationToken = default)
        => await dbContext.Orders.AddAsync(order, cancellationToken);

    public Task<bool> ExistsByNumberAsync(OrderNumber number, CancellationToken cancellationToken = default)
        => dbContext.Orders.AnyAsync(order => order.Number == number, cancellationToken);

    public async Task<IReadOnlyList<Order>> ListByCustomerAsync(CustomerId customerId, CancellationToken cancellationToken = default)
        => await dbContext.Orders
            .Include(order => order.Lines)
            .Where(order => order.CustomerId == customerId)
            .OrderByDescending(order => order.CreatedAt)
            .ToListAsync(cancellationToken);
}
