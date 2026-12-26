using AftabShop.SharedKernel.Exceptions;
using AftabShop.Domain.Ordering.Policies;
using AftabShop.Domain.Ordering.Services;
using AftabShop.Domain.Ordering.ValueObjects;
using AftabShop.Domain.Tests.Builders;

namespace AftabShop.Domain.Tests;

public class DiscountPolicyTests
{
    private static DiscountContext Context(decimal subtotal, int items = 1)
        => new(Money.Create(subtotal, Currency.IRR), items, OrderTestData.Customer(), new DateOnly(2026, 12, 26));

    [Fact]
    public void سیاست_بدون_تخفیف_همیشه_صفر_برمی‌گرداند()
    {
        Assert.Equal(0m, new NoDiscountPolicy().Calculate(Context(100_000)).Amount);
    }

    [Fact]
    public void تخفیف_درصدی_درست_محاسبه_می‌شود()
    {
        var discount = new PercentageDiscountPolicy(10).Calculate(Context(1_000_000));

        Assert.Equal(100_000m, discount.Amount);
    }

    [Fact]
    public void سقف_تخفیف_رعایت_می‌شود()
    {
        var policy = new PercentageDiscountPolicy(50, OrderTestData.Toman(200_000));

        Assert.Equal(200_000m, policy.Calculate(Context(1_000_000)).Amount);
    }

    [Fact]
    public void درصد_نامعتبر_رد_می‌شود()
    {
        Assert.Throws<InvariantViolationException>(() => new PercentageDiscountPolicy(0));
        Assert.Throws<InvariantViolationException>(() => new PercentageDiscountPolicy(95));
    }

    [Fact]
    public void تخفیف_پله‌ای_فقط_بالای_آستانه_فعال_می‌شود()
    {
        var policy = new QuantityTierDiscountPolicy(5, 7);

        Assert.Equal(0m, policy.Calculate(Context(1_000_000, items: 4)).Amount);
        Assert.Equal(70_000m, policy.Calculate(Context(1_000_000, items: 5)).Amount);
    }

    [Fact]
    public void ترکیب_سیاست‌ها_بهترین_تخفیف_را_انتخاب_می‌کند()
    {
        var policy = new BestOfDiscountPolicies(
            new PercentageDiscountPolicy(5),
            new QuantityTierDiscountPolicy(5, 12));

        var discount = policy.Calculate(Context(1_000_000, items: 6));

        Assert.Equal(120_000m, discount.Amount);
    }
}

public class OrderPricingServiceTests
{
    [Fact]
    public void قیمت‌گذاری_مبلغ_قابل_پرداخت_را_محاسبه_و_اعمال_می‌کند()
    {
        var order = OrderTestData.DraftOrder();
        order.AddLine(OrderTestData.Product(), OrderTestData.Toman(500_000), Quantity.Create(2), OrderTestData.Now);

        var service = new OrderPricingService(new PercentageDiscountPolicy(10));
        var quote = service.ApplyPricing(order, new DateOnly(2026, 12, 26), OrderTestData.Now);

        Assert.Equal(1_000_000m, quote.Subtotal.Amount);
        Assert.Equal(100_000m, quote.Discount.Amount);
        Assert.Equal(900_000m, quote.PayableTotal.Amount);
        Assert.Equal(100_000m, order.Discount.Amount);
        Assert.Equal(900_000m, order.PayableTotal.Amount);
    }

    [Fact]
    public void تخفیف_نمی‌تواند_از_مبلغ_اقلام_بیشتر_شود()
    {
        var order = OrderTestData.DraftOrder();
        order.AddLine(OrderTestData.Product(), OrderTestData.Toman(100_000), Quantity.Create(1), OrderTestData.Now);

        var service = new OrderPricingService(new PercentageDiscountPolicy(90));
        var quote = service.Quote(order, new DateOnly(2026, 12, 26));

        Assert.True(quote.PayableTotal.Amount >= 0);
        Assert.Equal(90_000m, quote.Discount.Amount);
    }
}
