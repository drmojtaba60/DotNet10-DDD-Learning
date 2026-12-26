namespace AftabShop.SharedKernel.BuildingBlocks;

/// <summary>
/// ریشه‌ی مشترک «موجودیت» (Entity).
/// موجودیت چیزی است که هویتش مهم است، نه مقادیرش؛ دو موجودیت با شناسه‌ی یکسان،
/// حتی اگر همه‌ی فیلدهایشان متفاوت باشد، «همان یک چیز» هستند.
/// </summary>
public abstract class Entity<TId> where TId : notnull
{
    protected Entity(TId id) => Id = id;

    /// <summary>شناسه‌ی موجودیت. در این پروژه از شناسه‌های «نوع‌دار» (Strongly-Typed Id) استفاده می‌کنیم.</summary>
    public TId Id { get; protected set; }

    public override bool Equals(object? obj)
        => obj is Entity<TId> other && other.GetType() == GetType() && EqualityComparer<TId>.Default.Equals(Id, other.Id);

    public override int GetHashCode() => HashCode.Combine(GetType(), Id);

    public static bool operator ==(Entity<TId>? left, Entity<TId>? right) => Equals(left, right);

    public static bool operator !=(Entity<TId>? left, Entity<TId>? right) => !Equals(left, right);
}
