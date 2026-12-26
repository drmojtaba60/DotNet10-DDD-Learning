using AftabShop.Application.Common;

namespace AftabShop.Application.Ordering.Orders;

/// <summary>
/// خطاهای مشترک این Bounded Context در یک جا.
/// چرا متمرکز؟ چون کد خطا بخشی از «قرارداد» با کلاینت است؛ اگر در هر Handler رشته‌ی جدا داشته باشیم،
/// کلاینت نمی‌تواند روی آن حساب کند.
/// </summary>
public static class OrderErrors
{
    public static Error NotFound(Guid orderId)
        => Error.NotFound("order.not_found", $"سفارشی با شناسه‌ی {orderId} یافت نشد.");

    public static Error ProductNotFound(Guid productId)
        => Error.NotFound("product.not_found", $"کالایی با شناسه‌ی {productId} در کاتالوگ یافت نشد.");

    public static Error ProductNotPricedIn(Guid productId, string currencyCode)
        => Error.Conflict("product.currency_unavailable", $"برای کالای {productId} قیمتی به {currencyCode} ثبت نشده است.");
}
