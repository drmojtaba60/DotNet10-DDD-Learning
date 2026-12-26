namespace AftabShop.Application.Common;

/// <summary>نوع خطا از دید لایه‌ی اپلیکیشن؛ در مرحله ۰۵ مستقیماً به کد وضعیت HTTP ترجمه می‌شود.</summary>
public enum ErrorType
{
    /// <summary>ورودی نامعتبر یا نقض ناوردا → 400</summary>
    Validation = 0,

    /// <summary>منبع یافت نشد → 404</summary>
    NotFound = 1,

    /// <summary>تعارض با وضعیت فعلی یا نقض قانون کسب‌وکار → 409</summary>
    Conflict = 2,

    /// <summary>دسترسی مجاز نیست → 403</summary>
    Forbidden = 3,

    /// <summary>خطای غیرمنتظره → 500</summary>
    Failure = 4,
}

/// <summary>
/// خطای قابل انتظار در لایه‌ی اپلیکیشن.
/// چرا Result و نه Exception برای این‌ها؟ چون «سفارش یافت نشد» یا «سبد خالی است»
/// شرایط عادی یک عملیات‌اند، نه اتفاق استثنایی؛ کنترل جریان با exception گران و ناخواناست.
/// </summary>
public sealed record Error(string Code, string Message, ErrorType Type)
{
    public static readonly Error None = new(string.Empty, string.Empty, ErrorType.Failure);

    public static Error Validation(string code, string message) => new(code, message, ErrorType.Validation);

    public static Error NotFound(string code, string message) => new(code, message, ErrorType.NotFound);

    public static Error Conflict(string code, string message) => new(code, message, ErrorType.Conflict);

    public static Error Failure(string code, string message) => new(code, message, ErrorType.Failure);
}
