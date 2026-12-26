using AftabShop.SharedKernel.BuildingBlocks;
using AftabShop.Domain.Ordering.ValueObjects;

namespace AftabShop.Domain.Ordering.Events;

/// <summary>قلمی از سفارش حذف شد.</summary>
public sealed record OrderLineRemovedDomainEvent : DomainEvent
{
    public OrderLineRemovedDomainEvent(OrderId orderId, ProductRef product, DateTimeOffset occurredOn) : base(occurredOn)
    {
        OrderId = orderId;
        Product = product;
    }

    public OrderId OrderId { get; }

    public ProductRef Product { get; }
}
