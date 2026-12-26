using AftabShop.SharedKernel.BuildingBlocks;
using AftabShop.Domain.Ordering.ValueObjects;

namespace AftabShop.Domain.Ordering.Events;

/// <summary>مقدار یک قلم سفارش تغییر کرد.</summary>
public sealed record OrderLineQuantityChangedDomainEvent : DomainEvent
{
    public OrderLineQuantityChangedDomainEvent(OrderId orderId, ProductRef product, Quantity quantity, DateTimeOffset occurredOn)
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
