using AftabShop.SharedKernel.BuildingBlocks;
using AftabShop.Domain.Ordering.ValueObjects;

namespace AftabShop.Domain.Ordering.Events;

/// <summary>سفارش جدید (پیش‌نویس) ساخته شد.</summary>
public sealed record OrderCreatedDomainEvent : DomainEvent
{
    public OrderCreatedDomainEvent(OrderId orderId, CustomerId customerId, OrderNumber number, DateTimeOffset occurredOn)
        : base(occurredOn)
    {
        OrderId = orderId;
        CustomerId = customerId;
        Number = number;
    }

    public OrderId OrderId { get; }

    public CustomerId CustomerId { get; }

    public OrderNumber Number { get; }
}
