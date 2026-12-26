using AftabShop.Application.Common;

namespace AftabShop.Catalog.Application.Products;

/// <summary>خطاهای ماژول کاتالوگ در یک نقطه؛ کد خطا بخشی از قرارداد با کلاینت است.</summary>
public static class ProductErrors
{
    public static Error NotFound(Guid productId)
        => Error.NotFound("product.not_found", $"کالایی با شناسه‌ی {productId} یافت نشد.");

    public static Error DuplicateSku(string sku)
        => Error.Conflict("product.sku_exists", $"کالایی با کد «{sku}» از قبل ثبت شده است.");
}
