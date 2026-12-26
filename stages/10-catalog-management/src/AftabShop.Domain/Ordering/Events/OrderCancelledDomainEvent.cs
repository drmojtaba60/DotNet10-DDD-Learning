using AftabShop.SharedKernel.BuildingBlocks;
using AftabShop.Domain.Ordering.ValueObjects;

namespace AftabShop.Domain.Ordering.Events;

/// <summary>سفارش لغو شد.</summary>
public sealed record OrderCancelledDomainEvent : DomainEvent
{
    public OrderCancelledDomainEvent(OrderId orderId, string reason, OrderStatus previousStatus, DateTimeOffset occurredOn)
        : base(occurredOn)
    {
        OrderId = orderId;
        Reason = reason;
        PreviousStatus = previousStatus;
    }

    public OrderId OrderId { get; }

    public string Reason { get; }

    public OrderStatus PreviousStatus { get; }
}
