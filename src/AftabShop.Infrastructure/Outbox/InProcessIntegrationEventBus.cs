using System.Collections;
using AftabShop.Application.Abstractions;
using AftabShop.Application.IntegrationEvents;
using Microsoft.Extensions.Logging;

namespace AftabShop.Infrastructure.Outbox;

/// <summary>
/// گذرگاه رویداد یکپارچه‌سازی درون‌پروسه‌ای (جایگزین بروکر واقعی).
/// در تولید: RabbitMQ / Kafka / Azure Service Bus.
/// نکته: رفتار «حداقل یک‌بار» (At-least-once) است؛ پس مصرف‌کننده‌ها باید idempotent باشند.
/// </summary>
public sealed class InProcessIntegrationEventBus(
    IServiceProvider serviceProvider,
    ILogger<InProcessIntegrationEventBus> logger) : IIntegrationEventBus
{
    public async Task PublishAsync(IIntegrationEvent integrationEvent, CancellationToken cancellationToken = default)
    {
        var handlerType = typeof(IIntegrationEventHandler<>).MakeGenericType(integrationEvent.GetType());
        var enumerableType = typeof(IEnumerable<>).MakeGenericType(handlerType);
        var handlers = (IEnumerable?)serviceProvider.GetService(enumerableType);

        if (handlers is null)
        {
            logger.LogInformation("رویداد {EventName} منتشر شد؛ مصرف‌کننده‌ای ثبت نشده است.", integrationEvent.EventName);
            return;
        }

        foreach (var handler in handlers)
        {
            var handleMethod = handlerType.GetMethod(nameof(IIntegrationEventHandler<IIntegrationEvent>.HandleAsync))!;
            await (Task)handleMethod.Invoke(handler, [integrationEvent, cancellationToken])!;
        }

        logger.LogInformation("رویداد {EventName} برای مصرف‌کننده‌ها منتشر شد.", integrationEvent.EventName);
    }
}
