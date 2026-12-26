namespace AftabShop.Infrastructure.Outbox;

/// <summary>
/// جدول Outbox: هر رویداد یکپارچه‌سازی، پیش از ارسال، این‌جا ذخیره می‌شود.
/// چرا در دیتابیس؟ چون دیتابیس همان تراکنشی را دارد که تغییرات دامنه را ثبت می‌کند؛
/// پس «تغییر دامنه» و «ثبت رویداد» با هم یا هر دو موفق‌اند یا هر دو شکست می‌خورند.
/// </summary>
public sealed class OutboxMessage
{
    public Guid Id { get; set; }

    /// <summary>نام کامل نوع CLR رویداد؛ برای بازسازی نوع هنگام پردازش.</summary>
    public string Type { get; set; } = string.Empty;

    /// <summary>محتوا به شکل JSON.</summary>
    public string Payload { get; set; } = string.Empty;

    public DateTimeOffset OccurredOn { get; set; }

    public DateTimeOffset? ProcessedOn { get; set; }

    public int Attempts { get; set; }

    public string? Error { get; set; }
}
