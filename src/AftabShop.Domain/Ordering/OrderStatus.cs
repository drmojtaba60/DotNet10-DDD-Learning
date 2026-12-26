namespace AftabShop.Domain.Ordering;

/// <summary>
/// وضعیت سفارش — یک «ماشین حالت» دامنه‌ای.
/// تغییر وضعیت فقط از طریق رفتارهای Aggregate ممکن است؛ هیچ‌جا setter عمومی نداریم.
/// گردش مجاز: Draft → Placed → Confirmed → Shipped → Delivered و امکان Cancel از Draft/Placed/Confirmed.
/// </summary>
public enum OrderStatus
{
    /// <summary>پیش‌نویس: مشتری در حال انتخاب کالا است.</summary>
    Draft = 0,

    /// <summary>ثبت‌شده: سفارش نهایی شده و در انتظار تأیید فروشگاه است.</summary>
    Placed = 1,

    /// <summary>تأییدشده: موجودی و شرایط تأیید شده است.</summary>
    Confirmed = 2,

    /// <summary>ارسال‌شده.</summary>
    Shipped = 3,

    /// <summary>تحویل‌شده (پایان موفق چرخه).</summary>
    Delivered = 4,

    /// <summary>لغوشده (پایان ناموفق چرخه).</summary>
    Cancelled = 5,
}
