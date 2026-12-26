using AftabShop.SharedKernel.BuildingBlocks;

namespace AftabShop.Catalog.Domain.Events;

/// <summary>
/// «کالا ثبت شد» — اولین رویداد زندگی یک کالا.
/// چرا به‌جای این رویداد، از <c>StockReservedDomainEvent</c> استفاده نمی‌کنیم؟
/// چون «موجودی رزرو شد» و «کالا ثبت شد» دو معنا دارند؛ قاطی‌کردنشان باعث می‌شود
/// مصرف‌کننده نتواند تفکیک کند که موجودی واقعاً کم شده یا کالا تازه ساخته شده است.
/// </summary>
public sealed record ProductRegisteredDomainEvent : DomainEvent
{
    public ProductRegisteredDomainEvent(ProductId productId, string sku, string title, int initialStock, DateTimeOffset occurredOn)
        : base(occurredOn)
    {
        ProductId = productId;
        Sku = sku;
        Title = title;
        InitialStock = initialStock;
    }

    public ProductId ProductId { get; }

    public string Sku { get; }

    public string Title { get; }

    public int InitialStock { get; }
}

/// <summary>«کالا از فروش خارج شد» — رویداد وضعیت، نه رویداد موجودی.</summary>
public sealed record ProductDeactivatedDomainEvent : DomainEvent
{
    public ProductDeactivatedDomainEvent(ProductId productId, string sku, DateTimeOffset occurredOn)
        : base(occurredOn)
    {
        ProductId = productId;
        Sku = sku;
    }

    public ProductId ProductId { get; }

    public string Sku { get; }
}
