using AftabShop.Application.Abstractions;
using AftabShop.Application.IntegrationEvents;
using AftabShop.Catalog.Domain;
using AftabShop.Catalog.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace AftabShop.Catalog.Application;

/// <summary>
/// مصرف‌کننده‌ی رویداد «سفارش ثبت شد»: رزرو موجودی انبار.
///
/// این کلاس، نمونه‌ی عملی «مصرف‌کننده‌ی idempotent» است:
/// ۱) اگر شناسه‌ی رویداد قبلاً پردازش شده باشد، هیچ کاری نمی‌کند (تکرار امن).
/// ۲) تغییر موجودی و ثبت شناسه‌ی رویداد در **یک** SaveChanges انجام می‌شود.
/// ۳) کمبود موجودی، خطا نیست؛ یک اتفاق کسب‌وکار است که لاگ می‌شود.
///
/// نکته‌ی مرزی: این هندلر در ماژول کاتالوگ است و فقط قرارداد رویداد (نه مدل سفارش) را می‌شناسد.
/// </summary>
public sealed class OrderPlacedStockReservationHandler(
    CatalogDbContext dbContext,
    TimeProvider clock,
    ILogger<OrderPlacedStockReservationHandler> logger) : IIntegrationEventHandler<OrderPlacedIntegrationEvent>
{
    public async Task HandleAsync(OrderPlacedIntegrationEvent integrationEvent, CancellationToken cancellationToken = default)
    {
        var alreadyProcessed = await dbContext.ProcessedIntegrationEvents
            .AnyAsync(processed => processed.EventId == integrationEvent.EventId, cancellationToken);

        if (alreadyProcessed)
        {
            logger.LogInformation("رویداد {EventId} قبلاً پردازش شده بود؛ تکرار نادیده گرفته شد.", integrationEvent.EventId);
            return;
        }

        var now = clock.GetUtcNow();

        foreach (var item in integrationEvent.Items)
        {
            var productId = ProductId.From(item.ProductId);
            var product = await dbContext.Products
                .FirstOrDefaultAsync(candidate => candidate.Id == productId, cancellationToken);

            if (product is null)
            {
                logger.LogWarning("کالای {ProductId} در کاتالوگ یافت نشد (سفارش {OrderId}).",
                    item.ProductId, integrationEvent.OrderId);
                continue;
            }

            if (!product.TryReserve(item.Quantity, now))
            {
                logger.LogWarning("کمبود موجودی برای کالای {Sku}: درخواست {Requested}، موجود {Available} (سفارش {OrderId}).",
                    product.Sku, item.Quantity, product.AvailableStock, integrationEvent.OrderId);
            }
        }

        dbContext.ProcessedIntegrationEvents.Add(new ProcessedIntegrationEvent
        {
            EventId = integrationEvent.EventId,
            EventName = integrationEvent.EventName,
            ProcessedOn = now,
        });

        await dbContext.SaveChangesAsync(cancellationToken);
    }
}
