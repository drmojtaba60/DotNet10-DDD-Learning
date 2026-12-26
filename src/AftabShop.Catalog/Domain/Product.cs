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
///
/// مرحله ۱۰: این Aggregate حالا «مدیریت» هم دارد — ثبت، تغییر عنوان، تغییر قیمت،
/// شارژ انبار، خروج از فروش و بازگشت به فروش. همه از مسیر رفتار خودش، با ناوردا و رویداد.
/// </summary>
public sealed class Product : AggregateRoot<ProductId>
{
    /// <summary>سقف شارژ انبار در یک عملیات؛ جلوی اشتباه تایپی مثل ۱٬۰۰۰٬۰۰۰ را می‌گیرد.</summary>
    public const int MaxRestockPerOperation = 10_000;

    /// <summary>سقف موجودی انبار؛ ناوردای Aggregate: موجودی هرگز از این عدد بیشتر نمی‌شود.</summary>
    public const int MaxStock = 1_000_000;

    private Product() : base(default) { }

    private Product(ProductId id, string sku, string title, CatalogPrice price, int initialStock) : base(id)
    {
        Sku = sku;
        Title = title;
        Price = price;
        AvailableStock = initialStock;
        IsActive = true;
    }

    /// <summary>کد کالا؛ پس از ثبت تغییر نمی‌کند (شناسه‌ی انسانی کالا برای انبار و فاکتور).</summary>
    public string Sku { get; private set; } = string.Empty;

    public string Title { get; private set; } = string.Empty;

    public CatalogPrice Price { get; private set; } = null!;

    public int AvailableStock { get; private set; }

    public bool IsActive { get; private set; }

    /// <summary>
    /// کارخانه‌ی ثبت کالا — تنها راه ساخت کالای معتبر.
    /// کد کالا با SKU یکتا در سطح ماژول تضمین می‌شود (قرارداد: فراخواننده پیش از ثبت، یکتایی را بررسی می‌کند).
    /// </summary>
    public static Product Register(string sku, string title, CatalogPrice price, int initialStock, DateTimeOffset now)
    {
        var normalizedSku = NormalizeSku(sku);
        var normalizedTitle = Guard.NotNullOrWhiteSpace(title, "title");
        Guard.NotNull(price, nameof(price));

        if (initialStock < 0)
            throw new InvariantViolationException("stock.negative", "موجودی اولیه نمی‌تواند منفی باشد.");

        if (initialStock > MaxStock)
            throw new InvariantViolationException("stock.too_large", $"موجودی اولیه حداکثر {MaxStock} عدد است.");

        if (normalizedTitle.Length > 300)
            throw new InvariantViolationException("product.title_too_long", "عنوان کالا حداکثر ۳۰۰ نویسه است.");

        var product = new Product(ProductId.New(), normalizedSku, normalizedTitle, price, initialStock);

        // رویداد «ثبت شد» جدا از رویدادهای موجودی است (تفکیک معنا، نه تجمیع راحتی)
        product.Raise(new ProductRegisteredDomainEvent(product.Id, normalizedSku, normalizedTitle, initialStock, now));

        return product;
    }

    /// <summary>تغییر عنوان کالا. رویداد ندارد، چون پیامد کسب‌وکاری برای BCهای دیگر ندارد.</summary>
    public void ChangeTitle(string title)
    {
        var normalized = Guard.NotNullOrWhiteSpace(title, "title");

        if (normalized.Length > 300)
            throw new InvariantViolationException("product.title_too_long", "عنوان کالا حداکثر ۳۰۰ نویسه است.");

        if (string.Equals(Title, normalized, StringComparison.Ordinal))
            return; // تغییر واقعی رخ نداده است

        Title = normalized;
    }

    /// <summary>
    /// تغییر قیمت؛ سیاست قیمت‌گذاری (تخفیف) جای دیگری است و این‌جا نیست.
    ///
    /// مرحله ۱۰ — قاعده‌ی تازه: واحد پول کالا پس از ثبت عوض نمی‌شود.
    /// چرا؟ چون سفارش‌های قبلی با قیمت و واحد پول قدیم ثبت شده‌اند؛ عوض کردن واحد پول،
    /// تاریخ را بازنویسی می‌کند (همان چیزی که در DDD «ناوردای Aggregate» نامیده می‌شود).
    /// تغییر واحد پول یعنی «کالای دیگری» — پس باید کالای جدید ثبت شود.
    /// </summary>
    public void ChangePrice(CatalogPrice price, DateTimeOffset now)
    {
        Guard.NotNull(price, nameof(price));

        if (!string.Equals(Price.CurrencyCode, price.CurrencyCode, StringComparison.OrdinalIgnoreCase))
            throw new BusinessRuleViolationException(
                "product.currency_immutable",
                $"واحد پول کالا ({Price.CurrencyCode}) قابل تغییر نیست؛ برای واحد پول دیگر کالای جدید ثبت کنید.");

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

    /// <summary>
    /// شارژ انبار توسط مدیر.
    /// مرحله ۱۰: خطای این متد از <c>InvalidOperationException</c> به
    /// <c>InvariantViolationException</c> تغییر کرد تا مثل بقیه‌ی دامنه، کد ماشین‌خوان
    /// داشته باشد و در API به ۴۰۰ (نه ۵۰۰) ترجمه شود.
    /// </summary>
    public void Restock(int quantity, DateTimeOffset now)
    {
        if (quantity is < 1 or > MaxRestockPerOperation)
            throw new InvariantViolationException(
                "stock.restock_range",
                $"مقدار شارژ انبار باید بین ۱ و {MaxRestockPerOperation} باشد.");

        if (AvailableStock + quantity > MaxStock)
            throw new BusinessRuleViolationException(
                "stock.overflow",
                $"موجودی انبار از سقف {MaxStock} عدد نمی‌تواند بیشتر شود.");

        AvailableStock += quantity;
        Raise(new StockReservedDomainEvent(Id, -quantity, AvailableStock, now));
    }

    /// <summary>خروج کالا از فروش؛ کالای غیرفعال نه قابل رزرو است و نه در فهرست فروشگاه می‌آید.</summary>
    public void Deactivate(DateTimeOffset now)
    {
        if (!IsActive)
            return; // عملیات تکراری، رویداد تکراری تولید نمی‌کند (idempotent در سطح دامنه)

        IsActive = false;
        Raise(new ProductDeactivatedDomainEvent(Id, Sku, now));
    }

    /// <summary>بازگشت کالا به فروش.</summary>
    public void Activate()
    {
        if (IsActive)
            return;

        IsActive = true;
    }

    /// <summary>نرمال‌سازی و اعتبارسنجی کد کالا در یک نقطه (به‌جای تکرار در چند use case).</summary>
    private static string NormalizeSku(string sku)
    {
        var normalized = Guard.NotNullOrWhiteSpace(sku, "sku").ToUpperInvariant();

        if (normalized.Length > 20)
            throw new InvariantViolationException("product.sku_too_long", "کد کالا حداکثر ۲۰ نویسه است.");

        return normalized;
    }
}
