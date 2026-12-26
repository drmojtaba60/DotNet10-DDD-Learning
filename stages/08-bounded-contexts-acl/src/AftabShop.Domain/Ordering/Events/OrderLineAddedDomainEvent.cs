using AftabShop.SharedKernel.BuildingBlocks;
using AftabShop.Domain.Ordering.ValueObjects;

namespace AftabShop.Domain.Ordering.Events;

/// <summary>قلمی به سفارش افزوده شد.</summary>
public sealed record OrderLineAddedDomainEvent : DomainEvent
{
    public OrderLineAddedDomainEvent(OrderId orderId, ProductRef product, Quantity quantity, DateTimeOffset occurredOn)
        : base(occurredOn)
    {
        OrderId = orderId;
        Product = product;
        Quantity = quantity;
    }

    public OrderId OrderId { get; }

    public ProductRef Product { get; }

    public Quantity Quantity { get; }
}
