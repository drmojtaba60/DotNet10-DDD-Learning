namespace AftabShop.SharedKernel.BuildingBlocks;

/// <summary>
/// ریشه‌ی مشترک «شیء ارزشی» (Value Object).
/// شیء ارزشی هویت ندارد؛ دو نمونه با مقادیر برابر، «همان چیز» هستند (مثل مبلغ، آدرس، کد کالا).
/// پیاده‌سازی برابری بر اساس مؤلفه‌های برابری انجام می‌شود، نه مرجع.
/// </summary>
public abstract class ValueObject : IEquatable<ValueObject>
{
    /// <summary>مؤلفه‌هایی که هویت مقداری شیء را می‌سازند؛ زیرکلاس‌ها پیاده‌سازی می‌کنند.</summary>
    protected abstract IEnumerable<object?> GetEqualityComponents();

    public bool Equals(ValueObject? other)
        => other is not null
           && other.GetType() == GetType()
           && GetEqualityComponents().SequenceEqual(other.GetEqualityComponents());

    public override bool Equals(object? obj) => obj is ValueObject other && Equals(other);

    public override int GetHashCode()
        => GetEqualityComponents().Aggregate(17, (hash, component) => HashCode.Combine(hash, component));

    public static bool operator ==(ValueObject? left, ValueObject? right) => Equals(left, right);

    public static bool operator !=(ValueObject? left, ValueObject? right) => !Equals(left, right);
}
