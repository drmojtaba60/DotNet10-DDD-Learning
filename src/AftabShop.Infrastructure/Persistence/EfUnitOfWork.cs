using AftabShop.Application.Abstractions;
using AftabShop.Domain.BuildingBlocks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace AftabShop.Infrastructure.Persistence;

/// <summary>
/// واحد کار واقعی: تراکنش + انتشار رویدادهای دامنه.
///
/// ترتیب کارها مهم است:
/// ۱) رویدادها **پیش از** ذخیره از ChangeTracker جمع می‌شوند (بعد از ذخیره، دامنه پاک می‌شود).
/// ۲) SaveChanges یک تراکنش ضمنی می‌سازد و همه‌ی تغییرات Aggregateها را با هم Commit می‌کند.
/// ۳) پس از موفقیت، رویدادها منتشر می‌شوند.
///
/// نکته‌ی صادقانه: اگر انتشار رویداد شکست بخورد، تغییرات دیتابیس Already Commit شده‌اند.
/// این یک «اتصال شکسته» است و راه‌حل استاندارد آن الگوی Outbox است که در مرحله ۰۷ می‌سازیم.
/// تا آن زمان، خطا لاگ می‌شود و رویداد از دست می‌رود — که آگاهانه و مستند پذیرفته شده است.
/// </summary>
public sealed class EfUnitOfWork(
    AftabShopDbContext dbContext,
    IDomainEventPublisher domainEventPublisher,
    ILogger<EfUnitOfWork> logger) : IUnitOfWork
{
    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        var aggregates = dbContext.ChangeTracker
            .Entries<IHasDomainEvents>()
            .Select(entry => entry.Entity)
            .Where(aggregate => aggregate.DomainEvents.Count > 0)
            .ToList();

        var domainEvents = aggregates.SelectMany(aggregate => aggregate.DomainEvents).ToList();

        var affectedRows = await dbContext.SaveChangesAsync(cancellationToken);

        foreach (var aggregate in aggregates)
            aggregate.ClearDomainEvents();

        if (domainEvents.Count == 0)
            return affectedRows;

        try
        {
            await domainEventPublisher.PublishAsync(domainEvents, cancellationToken);
        }
        catch (Exception exception)
        {
            // TODO(مرحله ۰۷): با Outbox، رویداد در همان تراکنش ذخیره و بعداً با اطمینان منتشر می‌شود.
            logger.LogError(exception, "انتشار {Count} رویداد دامنه ناموفق بود؛ رویدادها از دست رفتند.", domainEvents.Count);
        }

        return affectedRows;
    }
}
