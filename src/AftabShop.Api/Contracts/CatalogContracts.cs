namespace AftabShop.Api.Contracts;

// قراردادهای ورودی API مدیریت کاتالوگ (DTOهای HTTP، جدا از Commandهای ماژول).

/// <summary>ثبت کالای جدید.</summary>
public sealed record RegisterProductRequest(
    string Sku,
    string Title,
    decimal PriceAmount,
    string CurrencyCode = "IRR",
    int InitialStock = 0);

/// <summary>
/// ویرایش کالا: هر فیلد می‌تواند خالی باشد تا فقط همان بخش تغییر کند.
/// چرا PATCH و نه PUT؟ چون «تغییر عنوان» و «تغییر قیمت» دو قصد جدا هستند و
/// فرستادن کل شیء، خطر بازنویسی ناخواسته‌ی فیلدهای دیگر را دارد.
/// </summary>
public sealed record UpdateProductRequest(string? Title, decimal? PriceAmount, string? CurrencyCode);

/// <summary>شارژ انبار.</summary>
public sealed record RestockProductRequest(int Quantity);
