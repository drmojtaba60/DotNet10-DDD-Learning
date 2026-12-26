using AftabShop.SharedKernel.Exceptions;
using AftabShop.Domain.Ordering;
using AftabShop.Domain.Ordering.Events;
using AftabShop.Domain.Ordering.ValueObjects;
using AftabShop.Domain.Tests.Builders;

namespace AftabShop.Domain.Tests;

/// <summary>
/// آزمون‌های Aggregate سفارش. الگوی نام‌گذاری: «رفتار_شرط_نتیجه».
/// توجه کنید که هیچ دیتابیس، سرور یا Mock ای در کار نیست؛ این بزرگ‌ترین مزیت
/// «دامنه‌ی مستقل» (Isolated Domain) است: قواعد کسب‌وکار در میلی‌ثانیه تست می‌شوند.
/// </summary>
public class OrderTests
{
    [Fact]
    public void سفارش_تازه_در_وضعیت_پیش‌نویس_است_و_رویداد_ساخت_ثبت_می‌کند()
    {
        var order = OrderTestData.DraftOrder();

        Assert.Equal(OrderStatus.Draft, order.Status);
        Assert.Empty(order.Lines);
        Assert.Equal(0m, order.Total.Amount);
        Assert.IsType<OrderCreatedDomainEvent>(Assert.Single(order.DomainEvents));
    }

    [Fact]
    public void افزودن_کالا_مبلغ_و_تعداد_را_به‌روز_می‌کند()
    {
        var order = OrderTestData.DraftOrder();

        order.AddLine(OrderTestData.Product(), OrderTestData.Toman(120_000), Quantity.Create(2), OrderTestData.Now);

        var line = Assert.Single(order.Lines);
        Assert.Equal(2, line.Quantity.Value);
        Assert.Equal(240_000m, order.Total.Amount);
        Assert.Equal(2, order.TotalItems);
    }

    [Fact]
    public void افزودن_کالای_تکراری_مقدار_را_جمع_می‌کند_نه_سطر_تکراری()
    {
        var order = OrderTestData.DraftOrder();
        var product = OrderTestData.Product();

        order.AddLine(product, OrderTestData.Toman(100_000), Quantity.Create(1), OrderTestData.Now);
        order.AddLine(product, OrderTestData.Toman(100_000), Quantity.Create(3), OrderTestData.Now);

        Assert.Single(order.Lines);
        Assert.Equal(4, order.TotalItems);
    }

    [Fact]
    public void قیمت_با_واحد_پول_متفاوت_رد_می‌شود()
    {
        var order = OrderTestData.DraftOrder();

        var exception = Assert.Throws<BusinessRuleViolationException>(() =>
            order.AddLine(OrderTestData.Product(), Money.Create(10m, Currency.USD), Quantity.Create(1), OrderTestData.Now));

        Assert.Equal("order.currency_mismatch", exception.Code);
    }

    [Fact]
    public void سفارش_بدون_کالا_ثبت_نمی‌شود()
    {
        var order = OrderTestData.DraftOrder();
        order.SetShippingAddress(OrderTestData.ValidAddress());

        var exception = Assert.Throws<BusinessRuleViolationException>(() => order.Place(OrderTestData.Now));

        Assert.Equal("order.empty", exception.Code);
    }

    [Fact]
    public void سفارش_بدون_آدرس_ثبت_نمی‌شود()
    {
        var order = OrderTestData.DraftOrder();
        order.AddLine(OrderTestData.Product(), OrderTestData.Toman(100_000), Quantity.Create(1), OrderTestData.Now);

        var exception = Assert.Throws<BusinessRuleViolationException>(() => order.Place(OrderTestData.Now));

        Assert.Equal("order.address_required", exception.Code);
    }

    [Fact]
    public void ثبت_سفارش_معتبر_وضعیت_و_رویداد_را_تغییر_می‌دهد()
    {
        var order = OrderTestData.DraftOrder();
        order.AddLine(OrderTestData.Product(), OrderTestData.Toman(150_000), Quantity.Create(2), OrderTestData.Now);
        order.SetShippingAddress(OrderTestData.ValidAddress());

        order.Place(OrderTestData.Now);

        Assert.Equal(OrderStatus.Placed, order.Status);
        Assert.NotNull(order.PlacedAt);
        Assert.Contains(order.DomainEvents, e => e is OrderPlacedDomainEvent);
    }

    [Fact]
    public void پس_از_ثبت_نمی‌توان_کالا_افزود()
    {
        var order = PlacedOrder();

        var exception = Assert.Throws<BusinessRuleViolationException>(() =>
            order.AddLine(OrderTestData.Product("کتاب دیگر", 2), OrderTestData.Toman(50_000), Quantity.Create(1), OrderTestData.Now));

        Assert.StartsWith("order.status.placed", exception.Code);
    }

    [Fact]
    public void گردش_کامل_حالت_از_ثبت_تا_تحویل_کار_می‌کند()
    {
        var order = PlacedOrder();

        order.Confirm();
        order.Ship();
        order.Deliver();

        Assert.Equal(OrderStatus.Delivered, order.Status);
    }

    [Fact]
    public void سفارش_ارسال_شده_قابل_لغو_نیست()
    {
        var order = PlacedOrder();
        order.Confirm();
        order.Ship();

        var exception = Assert.Throws<BusinessRuleViolationException>(() => order.Cancel("انصراف مشتری", OrderTestData.Now));

        Assert.Equal("order.not_cancellable", exception.Code);
    }

    [Fact]
    public void لغو_بدون_دلیل_رد_می‌شود()
    {
        var order = PlacedOrder();

        Assert.Throws<InvariantViolationException>(() => order.Cancel("   ", OrderTestData.Now));
    }

    [Fact]
    public void حذف_کالای_ناموجود_خطای_دامنه_می‌دهد()
    {
        var order = OrderTestData.DraftOrder();

        var exception = Assert.Throws<BusinessRuleViolationException>(() =>
            order.RemoveLine(Guid.NewGuid(), OrderTestData.Now));

        Assert.Equal("order.line_not_found", exception.Code);
    }

    [Fact]
    public void سقف_تعداد_اقلام_رعایت_می‌شود()
    {
        var order = OrderTestData.DraftOrder();

        for (var i = 1; i <= Order.MaxLines; i++)
            order.AddLine(OrderTestData.Product($"کتاب {i}", i), OrderTestData.Toman(10_000), Quantity.Create(1), OrderTestData.Now);

        var exception = Assert.Throws<BusinessRuleViolationException>(() =>
            order.AddLine(OrderTestData.Product("کتاب اضافه", 999), OrderTestData.Toman(10_000), Quantity.Create(1), OrderTestData.Now));

        Assert.Equal("order.max_lines", exception.Code);
    }

    private static Order PlacedOrder()
    {
        var order = OrderTestData.DraftOrder();
        order.AddLine(OrderTestData.Product(), OrderTestData.Toman(400_000), Quantity.Create(1), OrderTestData.Now);
        order.SetShippingAddress(OrderTestData.ValidAddress());
        order.Place(OrderTestData.Now);
        return order;
    }
}
