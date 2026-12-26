using AftabShop.Application.Common;

namespace AftabShop.Catalog.Contracts;

/// <summary>خلاصه‌ی کالا برای مصرف‌کننده‌های بیرونی ماژول.</summary>
public sealed record CatalogProductSummary(
    Guid ProductId,
    string Sku,
    string Title,
    decimal PriceAmount,
    string PriceCurrencyCode,
    int AvailableStock,
    bool IsActive);

/// <summary>قیمت کالا از دید بیرون (قرارداد، نه مدل دامنه).</summary>
public sealed record CatalogProductPrice(
    Guid ProductId,
    string Sku,
    string Title,
    decimal Amount,
    string CurrencyCode);

/// <summary>جزئیات کامل کالا برای صفحه‌ی مدیریت.</summary>
public sealed record CatalogProductDetails(
    Guid ProductId,
    string Sku,
    string Title,
    decimal PriceAmount,
    string PriceCurrencyCode,
    int AvailableStock,
    bool IsActive);

/// <summary>ورودی ثبت کالا — قرارداد عمومی است، پس همه‌ی فیلدها ابتدایی‌اند.</summary>
public sealed record RegisterProductInput(
    string Sku,
    string Title,
    decimal PriceAmount,
    string CurrencyCode,
    int InitialStock);

/// <summary>
/// «قرارداد عمومی» Bounded Context کاتالوگ.
///
/// قاعده‌ی سخت: ماژول‌های دیگر فقط به این قرارداد دسترسی دارند — نه به <c>Product</c>،
/// نه به <c>CatalogDbContext</c>، نه به Commandهای مدیریتی. هرچه این‌جا نباشد، جزئیات داخلی است
/// و آزادانه تغییر می‌کند.
///
/// مرحله ۱۰: این قرارداد «نوشتنی» هم شد (ثبت، تغییر قیمت و عنوان، شارژ انبار، خروج/بازگشت به فروش).
/// نکته‌ی طراحی: امضای متدها با <see cref="Result"/> است، نه Exception؛ همان قرارداد لایه‌ی اپلیکیشن
/// تا لایه‌ی HTTP بتواند ۴۰۰/۴۰۴/۴۰۹ را بدون try/catch بسازد.
/// </summary>
public interface ICatalogApi
{
    // ---------- سمت خواندن ----------
    Task<CatalogProductPrice?> GetPriceAsync(Guid productId, string currencyCode, CancellationToken cancellationToken = default);

    /// <param name="includeInactive">برای صفحه‌ی مدیریت، کالاهای خارج‌شده از فروش هم لازم‌اند.</param>
    Task<IReadOnlyList<CatalogProductSummary>> ListAsync(bool includeInactive = false, CancellationToken cancellationToken = default);

    Task<CatalogProductDetails?> FindAsync(Guid productId, CancellationToken cancellationToken = default);

    Task<int> GetAvailableStockAsync(Guid productId, CancellationToken cancellationToken = default);

    // ---------- سمت نوشتن (مدیریت محصولات) ----------
    Task<Result<Guid>> RegisterAsync(RegisterProductInput input, CancellationToken cancellationToken = default);

    Task<Result> ChangePriceAsync(Guid productId, decimal amount, string currencyCode, CancellationToken cancellationToken = default);

    Task<Result> ChangeTitleAsync(Guid productId, string title, CancellationToken cancellationToken = default);

    Task<Result<int>> RestockAsync(Guid productId, int quantity, CancellationToken cancellationToken = default);

    Task<Result> DeactivateAsync(Guid productId, CancellationToken cancellationToken = default);

    Task<Result> ActivateAsync(Guid productId, CancellationToken cancellationToken = default);
}
