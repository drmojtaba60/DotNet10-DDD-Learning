using AftabShop.SharedKernel.BuildingBlocks;
using AftabShop.Domain.Ordering.ValueObjects;

namespace AftabShop.Domain.Ordering.Events;

/// <summary>
/// سفارش نهایی شد. این رویداد در مرحله ۰۸ به «رویداد یکپارچه‌سازی» تبدیل می‌شود
/// تا Bounded Context کاتالوگ موجودی را رزرو کند.
/// </summary>
public sealed record OrderPlacedDomainEvent : DomainEvent
{
    public OrderPlacedDomainEvent(OrderId orderId, CustomerId customerId, Money total, IReadOnlyCollection<(Guid ProductId, int Quantity)> items, DateTimeOffset occurredOn)
        : base(occurredOn)
    {
        OrderId = orderId;
        CustomerId = customerId;
        Total = total;
        Items = items;
    }

    public OrderId OrderId { get; }

    public CustomerId CustomerId { get; }

    public Money Total { get; }

    public IReadOnlyCollection<(Guid ProductId, int Quantity)> Items { get; }
}
