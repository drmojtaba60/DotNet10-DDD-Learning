using AftabShop.SharedKernel.BuildingBlocks;
using AftabShop.SharedKernel.Exceptions;

namespace AftabShop.Domain.Ordering.ValueObjects;

/// <summary>
/// «ارجاع به کالا» درون سفارش.
/// این‌جا یک تصمیم مهم DDD را می‌بینیم: Aggregate سفارش نباید به Aggregate کالا ارجاع زنده بدهد،
/// چون آن‌گاه دو Aggregate به هم قفل می‌شوند. در عوض یک «عکس فوری» (Snapshot) نگه می‌داریم.
/// در مرحله ۰۴ این نوع از record struct به کلاس تبدیل شد تا به‌صورت Owned Type در EF نگاشت شود.
/// </summary>
public sealed class ProductRef : ValueObject
{
    private ProductRef() { }

    private ProductRef(Guid productId, Sku sku, string name)
    {
        ProductId = productId;
        Sku = sku;
        Name = name;
    }

    public Guid ProductId { get; private set; }

    public Sku Sku { get; private set; }

    public string Name { get; private set; } = string.Empty;

    public static ProductRef Create(Guid productId, string sku, string name)
    {
        if (productId == Guid.Empty)
            throw new InvariantViolationException("product_ref.id", "شناسه‌ی کالا نمی‌تواند خالی باشد.");

        return new ProductRef(productId, Sku.Create(sku), Guard.NotNullOrWhiteSpace(name, "product.name"));
    }

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return ProductId;
        yield return Sku;
        yield return Name;
    }

    public override string ToString() => $"{Name} ({Sku})";
}
