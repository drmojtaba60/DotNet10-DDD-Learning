using AftabShop.SharedKernel.BuildingBlocks;
using AftabShop.SharedKernel.Exceptions;

namespace AftabShop.Domain.Ordering.ValueObjects;

/// <summary>
/// «مبلغ» یک شیء ارزشی است: ۱۲۵٬۰۰۰ ریال با ۱۲۵٬۰۰۰ ریال برابر است و هویتی جدا ندارد.
/// چرا decimal و نه double؟ چون double خطای باینری دارد و در پول فاجعه می‌سازد.
///
/// چرا کلاس و نه record struct؟ (تصمیم مرحله ۰۴)
/// در مرحله‌های ۰۱ تا ۰۳ این نوع یک <c>readonly record struct</c> بود و برای دامنه‌ی خالص هم مناسب بود.
/// اما برای نگاشت با EF Core، انواع چندفیلدی باید یا «نوع تحت مالکیت» (Owned Type) باشند
/// یا از طریق سازنده بازسازی شوند. کلاس با سازنده‌ی خصوصی + ست‌تر خصوصی، هر دو راه را ممکن می‌کند
/// و در عین حال ناورداها را حفظ می‌کند (بیرون از دامنه و ORM هیچ‌کس نمی‌تواند مقدار را تغییر دهد).
/// این نمونه‌ای از «تکامل مدل با بازخورد زیرساخت» است — یک تصمیم آگاهانه، نه عقب‌نشینی.
/// </summary>
public sealed class Money : ValueObject, IComparable<Money>
{
    /// <summary>سازنده‌ی خصوصی برای EF Core؛ در دامنه هرگز مستقیم استفاده نمی‌شود.</summary>
    private Money() { }

    private Money(decimal amount, Currency currency)
    {
        Amount = amount;
        Currency = currency;
    }

    public decimal Amount { get; private set; }

    public Currency Currency { get; private set; } = null!;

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

    public int CompareTo(Money? other) => other is null ? 1 : Compare(this, other);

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

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Amount;
        yield return Currency;
    }

    public override string ToString() => $"{Amount.ToString($"N{Currency.DecimalPlaces}")} {Currency.Symbol}";
}
