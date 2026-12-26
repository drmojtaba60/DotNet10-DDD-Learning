using AftabShop.Application.Abstractions;
using AftabShop.Catalog.Domain;
using AftabShop.SharedKernel.BuildingBlocks;
using Microsoft.Extensions.Logging;

namespace AftabShop.Catalog.Persistence;

/// <summary>
/// واحد کار ماژول کاتالوگ.
///
/// ترتیب کار عمدی است: **اول ذخیره، بعد انتشار** — همان الگویی که در ماژول سفارش دیدیم.
/// اگر پیش از ذخیره منتشر می‌کردیم، ممکن بود مصرف‌کننده خبری بگیرد که هرگز در پایگاه‌داده ثبت نشده است.
///
/// تفاوت آگاهانه با واحد کار سفارش (مرحله ۰۷): این‌جا Outbox نداریم. دلیلش سطح پیامد است:
/// از دست رفتن «تغییر قیمت» با از دست رفتن «سفارش ثبت‌شده» یکی نیست. اگر روزی BC دیگری
/// لازم داشت از تغییر قیمت مطمئن مطلع شود، دقیقاً همان جدول Outbox و همان تضمین At-least-once
/// این‌جا هم تکرار می‌شود. درس اصلی: الگو را در هر مرزی که سود دارد تکرار می‌کنیم،
/// نه این‌که یک «الگوی مرکزی» بسازیم که همه به آن وابسته شوند.
/// </summary>
public sealed class EfCatalogUnitOfWork(
    CatalogDbContext dbContext,
    IDomainEventPublisher domainEventPublisher,
    ILogger<EfCatalogUnitOfWork> logger) : ICatalogUnitOfWork
{
    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        // رویدادها را **قبل** از Save جمع می‌کنیم؛ چون پس از Save موجودیت‌ها پاک می‌شوند.
        var domainEvents = dbContext.ChangeTracker
            .Entries<Product>()
            .Select(entry => entry.Entity)
            .OfType<IHasDomainEvents>()
            .SelectMany(entity => entity.DomainEvents)
            .ToList();

        var affectedRows = await dbContext.SaveChangesAsync(cancellationToken);

        if (domainEvents.Count > 0)
            await domainEventPublisher.PublishAsync(domainEvents, cancellationToken);   // پس از ذخیره

        foreach (var entry in dbContext.ChangeTracker.Entries<Product>())
            entry.Entity.ClearDomainEvents();

        if (affectedRows > 0)
            logger.LogDebug("کاتالوگ: {Count} تغییر ذخیره شد.", affectedRows);

        return affectedRows;
    }
}
