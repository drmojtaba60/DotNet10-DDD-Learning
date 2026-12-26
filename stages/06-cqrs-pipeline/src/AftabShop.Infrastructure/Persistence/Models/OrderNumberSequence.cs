namespace AftabShop.Infrastructure.Persistence.Models;

/// <summary>
/// شمارنده‌ی روزانه‌ی شماره‌ی سفارش.
/// چرا در دیتابیس و نه در حافظه؟ چون چند نمونه از سرویس به‌طور هم‌زمان کار می‌کنند و
/// شماره‌ی تکراری، یک باگ غیرقابل‌جبران است (سفارش مشتری با سفارش دیگری قاطی می‌شود).
/// </summary>
public sealed class OrderNumberSequence
{
    /// <summary>تاریخ روز به قالب yyyy-MM-dd (کلید اصلی).</summary>
    public string Date { get; set; } = string.Empty;

    public int LastNumber { get; set; }
}
