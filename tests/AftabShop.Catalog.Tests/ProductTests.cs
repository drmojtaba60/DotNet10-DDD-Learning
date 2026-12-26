using AftabShop.Catalog.Domain;
using AftabShop.Catalog.Domain.Events;
using AftabShop.SharedKernel.Exceptions;

namespace AftabShop.Catalog.Tests;

/// <summary>تست‌های دامنه‌ی کاتالوگ — کاملاً مستقل از سفارش و از دیتابیس.</summary>
public class ProductTests
{
    private static readonly DateTimeOffset Now = new(2026, 12, 26, 10, 0, 0, TimeSpan.Zero);

    private static Product Book(int stock = 5)
        => Product.Register("ABK-1024", "طراحی دامنه‌محور", CatalogPrice.Create(450_000m, "IRR"), stock, Now);

    [Fact]
    public void ثبت_کالا_موجودی_و_قیمت_را_تنظیم_می‌کند()
    {
        var product = Book(7);

        Assert.Equal(7, product.AvailableStock);
        Assert.Equal(450_000m, product.Price.Amount);
        Assert.True(product.IsActive);
    }

    [Fact]
    public void رزرو_موجودی_کافی_موفق_و_موجودی_کاهش_می_یابد()
    {
        var product = Book(5);

        Assert.True(product.TryReserve(2, Now));
        Assert.Equal(3, product.AvailableStock);
        Assert.Contains(product.DomainEvents, e => e is StockReservedDomainEvent);
    }

    [Fact]
    public void کمبود_موجودی_خطا_نیست_بازگشت_false_و_رویداد_کمبود_است()
    {
        var product = Book(1);

        Assert.False(product.TryReserve(2, Now));
        Assert.Equal(1, product.AvailableStock);
        Assert.Contains(product.DomainEvents, e => e is StockShortageDomainEvent);
    }

    [Fact]
    public void کالای_غیرفعال_قابل_رزرو_نیست()
    {
        var product = Book(10);
        product.Deactivate(Now);

        Assert.False(product.TryReserve(1, Now));
    }

    [Fact]
    public void برگشت_موجودی_و_شارژ_انبار_کار_می‌کند()
    {
        var product = Book(2);
        product.TryReserve(2, Now);

        product.Release(1, Now);
        product.Restock(5, Now);

        Assert.Equal(6, product.AvailableStock);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-5)]
    public void قیمت_نامعتبر_رد_می_شود(decimal amount)
    {
        Assert.Throws<InvariantViolationException>(() => CatalogPrice.Create(amount, "IRR"));
    }

    [Fact]
    public void واحد_پول_ناشناخته_و_اعشار_اضافی_رد_می_شود()
    {
        Assert.Throws<InvariantViolationException>(() => CatalogPrice.Create(10m, "GBP"));
        Assert.Throws<InvariantViolationException>(() => CatalogPrice.Create(10.5m, "IRR"));
    }

    [Fact]
    public void تغییر_قیمت_رویداد_منتشر_می_کند_و_تکرار_بی_اثر_است()
    {
        var product = Book();
        product.ClearDomainEvents();

        var newPrice = CatalogPrice.Create(500_000m, "IRR");
        product.ChangePrice(newPrice, Now);
        product.ChangePrice(newPrice, Now);

        Assert.Single(product.DomainEvents.OfType<PriceChangedDomainEvent>());
        Assert.Equal(500_000m, product.Price.Amount);
    }

    // ---------------- مرحله ۱۰: قواعد تازه‌ی دامنه ----------------

    [Fact]
    public void ثبت_کالا_رویداد_ثبت_منتشر_می_کند_نه_رزرو_موجودی()
    {
        var product = Book(stock: 7);

        // پیش از مرحله ۱۰ این‌جا یک StockReservedDomainEvent با مقدار صفر تولید می‌شد:
        // رویدادی که معنایش با نامش نمی‌خواند — بدهی طراحی که در همین مرحله پرداخت شد.
        Assert.Single(product.DomainEvents.OfType<ProductRegisteredDomainEvent>());
        Assert.Empty(product.DomainEvents.OfType<StockReservedDomainEvent>());
    }

    [Fact]
    public void واحد_پول_کالا_پس_از_ثبت_قابل_تغییر_نیست()
    {
        var product = Book();
        product.ClearDomainEvents();

        var dollar = CatalogPrice.Create(10m, "USD");

        var exception = Assert.Throws<BusinessRuleViolationException>(() => product.ChangePrice(dollar, Now));
        Assert.Equal("product.currency_immutable", exception.Code);
        Assert.Equal("IRR", product.Price.CurrencyCode);
        Assert.Empty(product.DomainEvents);   // change رد شده، رویدادی هم تولید نکرد
    }

    [Fact]
    public void خروج_و_بازگشت_به_فروش_در_سطح_دامنه_بی_اثر_تکراری_است()
    {
        var product = Book();
        product.ClearDomainEvents();

        product.Deactivate(Now);
        product.Deactivate(Now);
        Assert.Single(product.DomainEvents.OfType<ProductDeactivatedDomainEvent>());
        Assert.False(product.IsActive);

        product.Activate();
        product.Activate();
        Assert.True(product.IsActive);
    }
}
