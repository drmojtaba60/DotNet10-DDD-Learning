using AftabShop.SharedKernel.BuildingBlocks;
using AftabShop.Domain.Ordering.ValueObjects;

namespace AftabShop.Domain.Ordering.Events;

/// <summary>تخفیفی روی سفارش اعمال شد.</summary>
public sealed record OrderDiscountAppliedDomainEvent : DomainEvent
{
    public OrderDiscountAppliedDomainEvent(OrderId orderId, Money discount, Money payableTotal, DateTimeOffset occurredOn)
        : base(occurredOn)
    {
        OrderId = orderId;
        Discount = discount;
        PayableTotal = payableTotal;
    }

    public OrderId OrderId { get; }

    public Money Discount { get; }

    public Money PayableTotal { get; }
}
