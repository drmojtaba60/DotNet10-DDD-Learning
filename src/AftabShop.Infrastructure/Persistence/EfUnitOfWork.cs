using AftabShop.Application.Abstractions;
using AftabShop.SharedKernel.BuildingBlocks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace AftabShop.Infrastructure.Persistence;

/// <summary>
/// واحد کار — نسخه‌ی مرحله ۰۷: همه‌چیز در «یک تراکنش» و با «اتمیک‌بودن رویداد».
///
/// چرا این نسخه بهتر از مرحله ۰۴ است؟
/// در مرحله ۰۴، ترتیب «SaveChanges → انتشار» بود؛ اگر پروسه بین این دو از کار می‌افتاد،
/// تغییر ذخیره شده بود ولی رویداد گم می‌شد. اکنون:
///
/// 1. BeginTransaction
/// 2. SaveChanges                 ← تغییرات Aggregateها
/// 3. انتشار رویدادهای دامنه     ← هندلرها پیام Outbox را به همان DbContext اضافه می‌کنند
/// 4. SaveChanges                 ← ذخیره‌ی پیام‌های Outbox
/// 5. Commit                      ← همه یا هیچ
///
/// نتیجه: «سفارش ثبت شد» و «پیام Outbox ثبت شد» سرنوشت مشترک دارند.
/// اگر هندلری خطا بدهد، کل تراکنش برمی‌گردد و داده‌ی نیمه‌کاره‌ای نمی‌ماند.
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

        if (domainEvents.Count == 0)
            return await dbContext.SaveChangesAsync(cancellationToken);

        await using var transaction = await dbContext.Database.BeginTransactionAsync(cancellationToken);

        try
        {
            var affectedRows = await dbContext.SaveChangesAsync(cancellationToken);

            await domainEventPublisher.PublishAsync(domainEvents, cancellationToken);

            // پیام‌های Outbox (و هر تغییر دیگری که هندلرها افزوده‌اند) در همان تراکنش ذخیره می‌شوند.
            await dbContext.SaveChangesAsync(cancellationToken);

            await transaction.CommitAsync(cancellationToken);

            foreach (var aggregate in aggregates)
                aggregate.ClearDomainEvents();

            return affectedRows;
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "تراکنش واحد کار شکست خورد و برگردانده شد.");

            await transaction.RollbackAsync(cancellationToken);
            throw;
        }
    }
}
