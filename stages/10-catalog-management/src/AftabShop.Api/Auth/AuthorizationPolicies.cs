namespace AftabShop.Api.Auth;

/// <summary>
/// نام سیاست‌های مجوز در یک نقطه.
///
/// چرا ثابت و نه رشته‌ی پراکنده؟ چون رشته‌ی جادویی «Admin» در سه جا تکرار می‌شد
/// (تعریف سیاست، پایانه‌های مدیریتی، تست‌ها) و یک تایپو در یکی از آن‌ها،
/// به «۴۰۳ مرموز» تبدیل می‌شد — خطایی که هیچ کامپایلری نمی‌گیرد.
/// </summary>
public static class AuthorizationPolicies
{
    /// <summary>دسترسی مدیریتی: نقش <c>Admin</c>.</summary>
    public const string Admin = "Admin";
}
