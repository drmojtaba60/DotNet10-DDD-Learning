namespace AftabShop.SharedKernel.BuildingBlocks;

/// <summary>
/// قرارداد «دارای رویداد دامنه». جدا از <see cref="AggregateRoot{TId}"/> تعریف شده
/// تا زیرساخت بتواند بدون آشنایی با نوع شناسه، Aggregateها را در ChangeTracker پیدا کند.
/// </summary>
public interface IHasDomainEvents
{
    IReadOnlyCollection<IDomainEvent> DomainEvents { get; }

    void ClearDomainEvents();
}
