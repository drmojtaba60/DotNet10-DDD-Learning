using System.Linq.Expressions;
using AftabShop.SharedKernel.BuildingBlocks;
using AftabShop.SharedKernel.Exceptions;
using AftabShop.Domain.Ordering.Rules;
using AftabShop.Domain.Ordering.ValueObjects;
using AftabShop.Domain.Tests.Builders;

namespace AftabShop.Domain.Tests;

/// <summary>
/// تست الگوی Specification: برابری، ترکیب And/Or/Not و ترجمه‌پذیری به Expression.
/// این مشخصه‌ها عمداً ساده‌اند تا رفتار ترکیب، مستقل از دامنه سنجیده شود.
/// </summary>
public class SpecificationTests
{
    private sealed class PriceAbove(int threshold) : Specification<int>
    {
        public override Expression<Func<int, bool>> ToExpression() => price => price > threshold;
    }

    private sealed class PriceBelow(int threshold) : Specification<int>
    {
        public override Expression<Func<int, bool>> ToExpression() => price => price < threshold;
    }

    [Fact]
    public void ترکیب_And_همه‌ی_شرط‌ها_را_لازم_می‌داند()
    {
        var between = new PriceAbove(100).And(new PriceBelow(1000));

        Assert.False(between.IsSatisfiedBy(50));
        Assert.True(between.IsSatisfiedBy(500));
        Assert.False(between.IsSatisfiedBy(5000));
    }

    [Fact]
    public void ترکیب_Or_یکی_از_شرط‌ها_را_کافی_می‌داند()
    {
        var rule = new PriceAbove(1000).Or(new PriceBelow(100));

        Assert.True(rule.IsSatisfiedBy(50));
        Assert.False(rule.IsSatisfiedBy(500));
        Assert.True(rule.IsSatisfiedBy(5000));
    }

    [Fact]
    public void نفی_شرط_را_برعکس_می‌کند()
    {
        var rule = new PriceAbove(1000).Not();

        Assert.True(rule.IsSatisfiedBy(500));
        Assert.False(rule.IsSatisfiedBy(5000));
    }

    [Fact]
    public void خروجی_ترکیب_یک_Expression_معتبر_و_قابل_استفاده_در_LINQ_است()
    {
        var between = new PriceAbove(100).And(new PriceBelow(1000)).ToExpression();
        var prices = new[] { 50, 500, 5000 };

        // همان Expression همان‌طور که در یک کوئری LINQ/EF استفاده می‌شود
        var filtered = prices.AsQueryable().Where(between).ToArray();

        Assert.Equal([500], filtered);
    }

    [Fact]
    public void قانون_ثبت_سفارش_روی_سفارش_خالی_نقض_می‌شود()
    {
        var order = OrderTestData.DraftOrder();

        var exception = Assert.Throws<BusinessRuleViolationException>(
            () => new OrderMustHaveAtLeastOneLine().Ensure(order));

        Assert.Equal("order.empty", exception.Rule);
        Assert.Equal("order.empty", exception.Code);
    }

    [Fact]
    public void حداقل_مبلغ_سفارش_بر_مبنای_مبلغ_قابل_پرداخت_سنجیده_می‌شود()
    {
        var order = OrderTestData.DraftOrder();
        order.AddLine(OrderTestData.Product(), OrderTestData.Toman(350_000), Quantity.Create(1), OrderTestData.Now);

        Assert.True(new OrderMustMeetMinimumAmount().IsSatisfiedBy(order));

        order.ApplyDiscount(OrderTestData.Toman(100_000), OrderTestData.Now);

        var exception = Assert.Throws<BusinessRuleViolationException>(
            () => new OrderMustMeetMinimumAmount().Ensure(order));

        Assert.Equal("order.min_amount", exception.Rule);
    }

    [Fact]
    public void تخفیف_بیشتر_از_مبلغ_سفارش_در_دامنه_رد_می‌شود()
    {
        var order = OrderTestData.DraftOrder();
        order.AddLine(OrderTestData.Product(), OrderTestData.Toman(350_000), Quantity.Create(1), OrderTestData.Now);

        var exception = Assert.Throws<BusinessRuleViolationException>(
            () => order.ApplyDiscount(OrderTestData.Toman(400_000), OrderTestData.Now));

        Assert.Equal("order.discount_exceeds_total", exception.Code);
    }
}
