using AftabShop.Catalog.Domain.Events;
using AftabShop.SharedKernel.BuildingBlocks;
using AftabShop.SharedKernel.Exceptions;

namespace AftabShop.Catalog.Domain;

/// <summary>
/// «کالا» — Aggregate ریشه‌ی Bounded Context کاتالوگ.
///
/// دو تفاوت آگاهانه با مدل سفارش:
/// ۱) هیچ ارجاعی به سفارش ندارد؛ کاتالوگ نمی‌داند سفارش چیست.
/// ۲) موجودی انبار مالک این Aggregate است. سفارش فقط «تقاضا» می‌فرستد (رویداد OrderPlaced)
///    و کاتالوگ تصمیم می‌گیرد که موجودی رزرو شود یا کمبود ثبت شود.
///    نتیجه: هر BC مالک داده‌ی خودش است (Single Writer Principle).
/// </summary>
public sealed class Product : AggregateRoot<ProductId>
{
    public const int MaxRestockPerOperation = 10_000;

    private Product() : base(default) { }

    private Product(ProductId id, string sku, string title, CatalogPrice price, int initialStock) : base(id)
    {
        Sku = sku;
        Title = title;
        Price = price;
        AvailableStock = initialStock;
        IsActive = true;
    }

    public string Sku { get; private set; } = string.Empty;

    public string Title { get; private set; } = string.Empty;

    public CatalogPrice Price { get; private set; } = null!;

    public int AvailableStock { get; private set; }

    public bool IsActive { get; private set; }

    public static Product Register(string sku, string title, CatalogPrice price, int initialStock, DateTimeOffset now)
    {
        var normalizedSku = Guard.NotNullOrWhiteSpace(sku, "sku").ToUpperInvariant();
        var normalizedTitle = Guard.NotNullOrWhiteSpace(title, "title");
        Guard.NotNull(price, nameof(price));

        if (initialStock < 0)
            throw new InvariantViolationException("stock.negative", "موجودی اولیه نمی‌تواند منفی باشد.");

        var product = new Product(ProductId.New(), normalizedSku, normalizedTitle, price, initialStock);
        product.Raise(new StockReservedDomainEvent(product.Id, 0, initialStock, now)); // ثبت موجودی اولیه
        return product;
    }

    /// <summary>تغییر قیمت؛ سیاست قیمت‌گذاری (تخفیف) جای دیگری است و این‌جا نیست.</summary>
    public void ChangePrice(CatalogPrice price, DateTimeOffset now)
    {
        Guard.NotNull(price, nameof(price));

        if (Price == price)
            return;

        Price = price;
        Raise(new PriceChangedDomainEvent(Id, price.Amount, price.CurrencyCode, now));
    }

    /// <summary>
    /// تلاش برای رزرو موجودی.
    /// تصمیم آگاهانه: در صورت کمبود، استثنا پرتاب نمی‌کنیم؛ «کمبود موجودی» یک اتفاق عادی کسب‌وکار است
    /// و فراخواننده (مصرف‌کننده‌ی رویداد) باید بتواند تصمیم بگیرد (پیش‌فروش، اعلان، لغو سفارش).
    /// </summary>
    public bool TryReserve(int quantity, DateTimeOffset now)
    {
        if (quantity < 1)
            throw new InvariantViolationException("stock.quantity", "مقدار رزرو باید دست‌کم ۱ باشد.");

        if (!IsActive || AvailableStock < quantity)
        {
            Raise(new StockShortageDomainEvent(Id, quantity, AvailableStock, now));
            return false;
        }

        AvailableStock -= quantity;
        Raise(new StockReservedDomainEvent(Id, quantity, AvailableStock, now));
        return true;
    }

    /// <summary>برگشت موجودی (مثلاً وقتی سفارش لغو می‌شود) — نمونه‌ای از عملیات جبرانی (Compensating).</summary>
    public void Release(int quantity, DateTimeOffset now)
    {
        if (quantity < 1)
            throw new InvariantViolationException("stock.quantity", "مقدار برگشت باید دست‌کم ۱ باشد.");

        AvailableStock += quantity;
        Raise(new StockReservedDomainEvent(Id, -quantity, AvailableStock, now));
    }

    public void Restock(int quantity, DateTimeOffset now)
    {
        if (quantity is < 1 or > MaxRestockPerOperation)
            throw new InvalidOperationException($"مقدار شارژ انبار باید بین ۱ و {MaxRestockPerOperation} باشد.");

        AvailableStock += quantity;
        Raise(new StockReservedDomainEvent(Id, -quantity, AvailableStock, now));
    }

    public void Deactivate() => IsActive = false;
}
