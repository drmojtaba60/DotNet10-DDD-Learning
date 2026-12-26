using AftabShop.Domain.Ordering.ValueObjects;

namespace AftabShop.Domain.Ordering.Services;

/// <summary>
/// پورت «تولید شماره‌ی سفارش».
/// تولید شماره‌ی یکتا به وضعیت بیرونی (شمارنده‌ی روزانه در دیتابیس) نیاز دارد،
/// پس یک «سرویس دامنه» با پیاده‌سازی در زیرساخت است.
/// تصحیح مهم در این مرحله: امضا async شد، چون پیاده‌سازی واقعی به دیتابیس نگاه می‌کند؛
/// پورت باید «قید واقعیت» را بپذیرد، نه اینکه پیاده‌سازی مجبور شود با <c>.Result</c> دور بزند.
/// </summary>
public interface IOrderNumberGenerator
{
    Task<OrderNumber> NextAsync(DateOnly today, CancellationToken cancellationToken = default);
}
