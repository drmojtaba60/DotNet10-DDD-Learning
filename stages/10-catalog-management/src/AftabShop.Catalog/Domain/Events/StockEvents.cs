using AftabShop.SharedKernel.BuildingBlocks;

namespace AftabShop.Catalog.Domain.Events;

public sealed record StockReservedDomainEvent : DomainEvent
{
    public StockReservedDomainEvent(ProductId productId, int quantity, int remainingStock, DateTimeOffset occurredOn)
        : base(occurredOn)
    {
        ProductId = productId;
        Quantity = quantity;
        RemainingStock = remainingStock;
    }

    public ProductId ProductId { get; }

    public int Quantity { get; }

    public int RemainingStock { get; }
}

public sealed record StockShortageDomainEvent : DomainEvent
{
    public StockShortageDomainEvent(ProductId productId, int requestedQuantity, int availableStock, DateTimeOffset occurredOn)
        : base(occurredOn)
    {
        ProductId = productId;
        RequestedQuantity = requestedQuantity;
        AvailableStock = availableStock;
    }

    public ProductId ProductId { get; }

    public int RequestedQuantity { get; }

    public int AvailableStock { get; }
}

public sealed record PriceChangedDomainEvent : DomainEvent
{
    public PriceChangedDomainEvent(ProductId productId, decimal newAmount, string currencyCode, DateTimeOffset occurredOn)
        : base(occurredOn)
    {
        ProductId = productId;
        NewAmount = newAmount;
        CurrencyCode = currencyCode;
    }

    public ProductId ProductId { get; }

    public decimal NewAmount { get; }

    public string CurrencyCode { get; }
}
