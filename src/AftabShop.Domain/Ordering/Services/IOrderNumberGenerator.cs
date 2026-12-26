using AftabShop.Domain.Ordering.ValueObjects;

namespace AftabShop.Domain.Ordering.Services;

/// <summary>
/// پورت «تولید شماره‌ی سفارش».
/// تولید شماره‌ی یکتا به وضعیت بیرونی (شمارنده‌ی روزانه در دیتابیس) نیاز دارد،
/// پس یک «سرویس دامنه» است: مفهومی از دامنه، اما بدون وضعیتِ درون Aggregate.
/// قرارداد در دامنه تعریف می‌شود؛ پیاده‌سازی در لایه‌ی زیرساخت (مرحله ۰۴).
/// </summary>
public interface IOrderNumberGenerator
{
    OrderNumber Next(DateOnly date);
}
