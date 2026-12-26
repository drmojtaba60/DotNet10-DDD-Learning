using System.Text.Json;
using AftabShop.Application.Abstractions;
using AftabShop.Application.IntegrationEvents;
using AftabShop.Infrastructure.Persistence;

namespace AftabShop.Infrastructure.Outbox;

/// <summary>
/// پیاده‌سازی Outbox روی همان DbContext جاری.
/// نکته‌ی حیاتی: این کلاس **هیچ SaveChanges ای نمی‌زند**؛ فقط پیام را به ChangeTracker اضافه می‌کند
/// تا Unit of Work آن را در همان تراکنش تغییرات دامنه ذخیره کند. اگر این‌جا SaveChanges می‌زدیم،
/// اتمیک‌بودن از بین می‌رفت و همان مشکل قبلی برمی‌گشت.
/// </summary>
public sealed class EfOutbox(AftabShopDbContext dbContext) : IOutbox
{
    private static readonly JsonSerializerOptions SerializerOptions = new(JsonSerializerDefaults.Web);

    public async Task EnqueueAsync(IIntegrationEvent integrationEvent, CancellationToken cancellationToken = default)
    {
        var message = new OutboxMessage
        {
            Id = integrationEvent.EventId,
            Type = integrationEvent.GetType().FullName ?? integrationEvent.GetType().Name,
            Payload = JsonSerializer.Serialize(integrationEvent, integrationEvent.GetType(), SerializerOptions),
            OccurredOn = integrationEvent.OccurredOn,
            Attempts = 0,
            Error = null,
        };

        await dbContext.OutboxMessages.AddAsync(message, cancellationToken);
    }
}
