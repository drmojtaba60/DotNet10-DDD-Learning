namespace AftabShop.SharedKernel.BuildingBlocks;

/// <summary>
/// قرارداد پایه‌ی «رویداد دامنه».
/// رویداد دامنه یک اتفاق معنادار در زبان فراگیر (Ubiquitous Language) است که
/// گذشته و قابل بازگشت نیست؛ مثلاً «سفارش ثبت شد».
/// نکته‌ی مهم: رویداد دامنه درون همان تراکنش و همان پروسه تولید می‌شود و
/// برخلاف «رویداد یکپارچه‌سازی» (Integration Event) برای دنیای بیرون از BC نیست.
/// </summary>
public interface IDomainEvent
{
    /// <summary>شناسه‌ی یکتای نمونه‌ی رویداد؛ برای جلوگیری از پردازش تکراری (idempotency) کاربرد دارد.</summary>
    Guid EventId { get; }

    /// <summary>زمان وقوع رویداد (از دید دامنه؛ نباید با DateTime.Now در جاهای مختلف ساخته شود).</summary>
    DateTimeOffset OccurredOn { get; }

    /// <summary>نام رویداد به‌صورت متنی؛ برای لاگ، Outbox و رهگیری مفید است.</summary>
    string EventName { get; }
}
