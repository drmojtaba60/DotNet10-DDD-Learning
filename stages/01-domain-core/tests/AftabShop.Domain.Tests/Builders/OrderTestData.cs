using AftabShop.Domain.Ordering;
using AftabShop.Domain.Ordering.ValueObjects;

namespace AftabShop.Domain.Tests.Builders;

/// <summary>
/// داده‌ی آزمون مشترک. نکته‌ی مهم: چون دامنه «زمان» را به‌صورت پارامتر می‌گیرد،
/// تست‌ها کاملاً قطعی (Deterministic) هستند و هیچ‌گاه به ساعت سیستم وابسته نیستند.
/// </summary>
internal static class OrderTestData
{
    internal static readonly DateTimeOffset Now = new(2026, 12, 26, 10, 0, 0, TimeSpan.FromHours(3.5));

    internal static readonly Currency Irr = Currency.IRR;

    internal static CustomerId Customer() => CustomerId.New();

    internal static Money Toman(decimal amount) => Money.Create(amount, Currency.IRR);

    internal static ProductRef Product(string name = "کتاب طراحی دامنه", decimal productId = 1)
        => ProductRef.Create(GuidFrom(productId), "ABK-1024", name);

    internal static Order DraftOrder()
        => Order.Create(Customer(), Irr, OrderNumber.Generate(new DateOnly(2026, 12, 26), 1), Now);

    internal static Address ValidAddress()
        => Address.Create("تهران", "تهران", "خیابان ولیعصر، پلاک ۱۲", "1234567890", "سمیرا رضایی", "09121234567");

    internal static Guid GuidFrom(decimal seed)
    {
        var bytes = new byte[16];
        BitConverter.GetBytes((long)seed).CopyTo(bytes, 8);
        return new Guid(bytes);
    }
}
