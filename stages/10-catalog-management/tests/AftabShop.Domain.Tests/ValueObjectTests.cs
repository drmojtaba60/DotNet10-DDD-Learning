using AftabShop.SharedKernel.Exceptions;
using AftabShop.Domain.Ordering.ValueObjects;

namespace AftabShop.Domain.Tests;

/// <summary>آزمون‌های اشیاء ارزشی: برابری مقداری، ناورداها و رفتارهای محاسباتی.</summary>
public class MoneyTests
{
    [Fact]
    public void دو_مبلغ_با_مقدار_یکسان_برابرند()
    {
        var first = Money.Create(150_000m, Currency.IRR);
        var second = Money.Create(150_000m, Currency.IRR);

        Assert.Equal(first, second);
        Assert.True(first == second);
    }

    [Fact]
    public void جمع_دو_مبلغ_هم_واحد_درست_است()
    {
        var total = Money.Create(150_000m, Currency.IRR) + Money.Create(50_000m, Currency.IRR);

        Assert.Equal(200_000m, total.Amount);
    }

    [Fact]
    public void جمع_مبلغ_با_واحد_پول_متفاوت_خطای_دامنه_می‌دهد()
    {
        var exception = Assert.Throws<BusinessRuleViolationException>(() =>
            _ = Money.Create(10m, Currency.USD) + Money.Create(10m, Currency.IRR));

        Assert.Equal("money.currency_mismatch", exception.Code);
    }

    [Fact]
    public void ریال_اعشار_نمی‌پذیرد()
    {
        var exception = Assert.Throws<InvariantViolationException>(() => Money.Create(1000.5m, Currency.IRR));

        Assert.Equal("money.precision", exception.Code);
    }

    [Fact]
    public void مبلغ_منفی_رد_می‌شود()
    {
        Assert.Throws<InvariantViolationException>(() => Money.Create(-1m, Currency.IRR));
    }

    [Fact]
    public void ضرب_مبلغ_در_تعداد_کار_می‌کند()
    {
        var lineTotal = Money.Create(25_000m, Currency.IRR) * 3;

        Assert.Equal(75_000m, lineTotal.Amount);
    }
}

public class QuantityTests
{
    [Theory]
    [InlineData(0)]
    [InlineData(-3)]
    [InlineData(Quantity.MaxPerLine + 1)]
    public void مقدار_بیرون_از_بازه_رد_می‌شود(int value)
    {
        Assert.Throws<InvariantViolationException>(() => Quantity.Create(value));
    }

    [Fact]
    public void سرریز_مقدار_خطای_قانون_کسب‌وکار_است()
    {
        var max = Quantity.Create(Quantity.MaxPerLine);

        Assert.Throws<BusinessRuleViolationException>(() => _ = max + Quantity.Create(1));
    }
}

public class SkuTests
{
    [Theory]
    [InlineData("abk-1024")]
    [InlineData("ABK-1024")]
    public void قالب_درست_پذیرفته_و_یکدست_می‌شود(string value)
    {
        Assert.Equal("ABK-1024", Sku.Create(value).Value);
    }

    [Theory]
    [InlineData("ABK1024")]
    [InlineData("AB-1024")]
    [InlineData("")]
    public void قالب_نادرست_رد_می‌شود(string value)
    {
        Assert.Throws<InvariantViolationException>(() => Sku.Create(value));
    }
}

public class AddressTests
{
    [Fact]
    public void دو_آدرس_با_مقادیر_یکسان_برابرند()
    {
        var first = Address.Create("تهران", "تهران", "میدان آزادی", "1234567890", "علی", "09120000000");
        var second = Address.Create("تهران", "تهران", "میدان آزادی", "1234567890", "علی", "09120000000");

        Assert.Equal(first, second);
    }

    [Fact]
    public void کد_پستی_نامعتبر_رد_می‌شود()
    {
        var exception = Assert.Throws<InvariantViolationException>(() =>
            Address.Create("تهران", "تهران", "میدان آزادی", "12345", "علی", "09120000000"));

        Assert.Equal("address.postal_code", exception.Code);
    }
}
