using AftabShop.Application.Abstractions;
using AftabShop.Application.IntegrationEvents;
using AftabShop.Domain.Ordering.Events;

namespace AftabShop.Application.Ordering.EventHandlers;

/// <summary>
/// پل «رویداد دامنه → رویداد یکپارچه‌سازی».
///
/// چرا این تبدیل لازم است؟
/// رویداد دامنه بخشی از مدل داخلی است و آزادانه تغییر می‌کند؛ رویداد یکپارچه‌سازی قرارداد عمومی است.
/// اگر مدل داخلی را مستقیم منتشر کنیم، هر بازآرایی در دامنه، مصرف‌کننده‌های بیرونی را می‌شکند.
/// این هندلر، همان «مرز ترجمه» است.
/// </summary>
public sealed class OrderPlacedOutboxHandler(IOutbox outbox) : IDomainEventHandler<OrderPlacedDomainEvent>
{
    public Task HandleAsync(OrderPlacedDomainEvent domainEvent, CancellationToken cancellationToken = default)
        => outbox.EnqueueAsync(
            new OrderPlacedIntegrationEvent(
                domainEvent.OrderId.Value,
                domainEvent.CustomerId.Value,
                domainEvent.Total.Amount,
                domainEvent.Total.Currency.Code,
                domainEvent.Items.Select(item => new OrderItemPayload(item.ProductId, item.Quantity)).ToList(),
                domainEvent.OccurredOn),
            cancellationToken);
}
