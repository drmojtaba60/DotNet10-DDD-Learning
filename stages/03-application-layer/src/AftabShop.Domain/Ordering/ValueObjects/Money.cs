using AftabShop.Domain.BuildingBlocks;
using AftabShop.Domain.Exceptions;

namespace AftabShop.Domain.Ordering.ValueObjects;

/// <summary>
/// «مبلغ» یک شیء ارزشی است: ۱۲۵٬۰۰۰ ریال با ۱۲۵٬۰۰۰ ریال برابر است و هویتی جدا ندارد.
/// چرا decimal و نه double؟ چون double خطای باینری دارد و در پول فاجعه می‌سازد.
/// چرا record struct؟ چون کوچک است، تغییرناپذیر و برابری مقداری می‌خواهیم.
/// توجه: در این نوع، «جمع دو مبلغ با واحدهای پول متفاوت» یک خطای دامنه است، نه یک باگ محاسباتی.
/// </summary>
public readonly record struct Money : IComparable<Money>
{
    private Money(decimal amount, Currency currency)
    {
        Amount = amount;
        Currency = currency;
    }

    public decimal Amount { get; }

    public Currency Currency { get; }

    /// <summary>سازنده‌ی کنترل‌شده: منفی‌بودن و دقت اعشار بیش از حد را رد می‌کند.</summary>
    public static Money Create(decimal amount, Currency currency)
    {
        Guard.NotNull(currency, nameof(currency));

        if (amount < 0)
            throw new InvariantViolationException("money.negative", "مبلغ نمی‌تواند منفی باشد.");

        var rounded = decimal.Round(amount, currency.DecimalPlaces, MidpointRounding.AwayFromZero);
        if (rounded != amount)
            throw new InvariantViolationException(
                "money.precision",
                $"مبلغ به {currency.Symbol} حداکثر {currency.DecimalPlaces} رقم اعشار می‌تواند داشته باشد.");

        return new Money(rounded, currency);
    }

    public static Money Zero(Currency currency) => Create(0m, currency);

    public static Money operator +(Money left, Money right)
    {
        EnsureSameCurrency(left, right);
        return Create(left.Amount + right.Amount, left.Currency);
    }

    public static Money operator -(Money left, Money right)
    {
        EnsureSameCurrency(left, right);
        return Create(left.Amount - right.Amount, left.Currency);
    }

    public static Money operator *(Money money, int factor) => Create(money.Amount * factor, money.Currency);

    public static bool operator >(Money left, Money right) => Compare(left, right) > 0;

    public static bool operator <(Money left, Money right) => Compare(left, right) < 0;

    public static bool operator >=(Money left, Money right) => Compare(left, right) >= 0;

    public static bool operator <=(Money left, Money right) => Compare(left, right) <= 0;

    public int CompareTo(Money other) => Compare(this, other);

    private static int Compare(Money left, Money right)
    {
        EnsureSameCurrency(left, right);
        return left.Amount.CompareTo(right.Amount);
    }

    private static void EnsureSameCurrency(Money left, Money right)
    {
        if (left.Currency != right.Currency)
            throw new BusinessRuleViolationException(
                "money.currency_mismatch",
                $"جمع مبالغ با واحدهای پول متفاوت ممکن نیست ({left.Currency} و {right.Currency}).");
    }

    public override string ToString() => $"{Amount.ToString($"N{Currency.DecimalPlaces}")} {Currency.Symbol}";
}
