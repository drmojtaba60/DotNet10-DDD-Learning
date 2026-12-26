using AftabShop.Domain.BuildingBlocks;
using AftabShop.Domain.Exceptions;

namespace AftabShop.Domain.Ordering.ValueObjects;

/// <summary>
/// «ارجاع به کالا» درون سفارش.
/// این‌جا یک تصمیم مهم DDD را می‌بینیم: Aggregate سفارش نباید به Aggregate کالا ارجاع زنده (Entity Reference) بدهد،
/// چون آن‌گاه دو Aggregate به هم قفل می‌شوند. در عوض یک «عکس فوری» (Snapshot) از داده‌های لازم نگه می‌داریم:
/// شناسه + کد + نام + قیمت لحظه‌ی سفارش.
/// </summary>
public readonly record struct ProductRef
{
    private ProductRef(Guid productId, Sku sku, string name)
    {
        ProductId = productId;
        Sku = sku;
        Name = name;
    }

    public Guid ProductId { get; }

    public Sku Sku { get; }

    public string Name { get; }

    public static ProductRef Create(Guid productId, string sku, string name)
    {
        if (productId == Guid.Empty)
            throw new InvariantViolationException("product_ref.id", "شناسه‌ی کالا نمی‌تواند خالی باشد.");

        return new ProductRef(productId, Sku.Create(sku), Guard.NotNullOrWhiteSpace(name, "product.name"));
    }

    public override string ToString() => $"{Name} ({Sku})";
}
