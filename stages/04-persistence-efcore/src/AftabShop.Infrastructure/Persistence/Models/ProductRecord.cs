namespace AftabShop.Infrastructure.Persistence.Models;

/// <summary>
/// «مدل ماندگاری» کالا — عمداً از Aggregate کاتالوگ جدا است.
/// در مرحله ۰۴ کاتالوگ فقط یک منبع قیمت برای سفارش است و مدل کامل آن در مرحله ۰۸ به‌عنوان
/// یک Bounded Context مستقل ساخته می‌شود. جدا نگه‌داشتن این مدل، جلوی «مدل آنمیک مشترک» را می‌گیرد.
/// </summary>
public sealed class ProductRecord
{
    public Guid Id { get; set; }

    public string Sku { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public decimal PriceAmount { get; set; }

    public string PriceCurrency { get; set; } = "IRR";

    public bool IsActive { get; set; } = true;
}
