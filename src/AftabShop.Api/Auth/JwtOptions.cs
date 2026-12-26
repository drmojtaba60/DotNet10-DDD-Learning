namespace AftabShop.Api.Auth;

/// <summary>
/// تنظیمات احراز هویت. همه‌چیز از پیکربندی می‌آید (appsettings/متغیر محیطی)،
/// چون کلید امضا هرگز نباید در کد باشد.
/// </summary>
public sealed class JwtOptions
{
    public const string SectionName = "Auth";

    /// <summary>صادرکننده‌ی توکن (iss).</summary>
    public string Issuer { get; set; } = "AftabShop";

    /// <summary>مخاطب توکن (aud).</summary>
    public string Audience { get; set; } = "AftabShopClients";

    /// <summary>کلید متقارن امضا؛ حداقل ۳۲ بایت (الزام HMAC-SHA256).</summary>
    public string SigningKey { get; set; } = string.Empty;

    /// <summary>عمر توکن به دقیقه.</summary>
    public int ExpiryMinutes { get; set; } = 60;

    /// <summary>
    /// کلید پایانه‌ی «صدور توکن توسعه». این پایانه فقط در محیط Development سیم‌کشی می‌شود
    /// و در تولید وجود ندارد؛ کلیدش هم فقط برای جلوگیری از استفاده‌ی تصادفی است، نه امنیت واقعی.
    /// </summary>
    public string DevApiKey { get; set; } = string.Empty;
}
