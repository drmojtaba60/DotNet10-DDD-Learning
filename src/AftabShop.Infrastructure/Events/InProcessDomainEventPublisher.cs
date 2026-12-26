using System.Collections;
using AftabShop.Application.Abstractions;
using AftabShop.SharedKernel.BuildingBlocks;
using Microsoft.Extensions.Logging;

namespace AftabShop.Infrastructure.Events;

/// <summary>
/// انتشار رویدادهای دامنه در همان پروسه (In-Process).
/// برای هر رویداد، هندلرهای <c>IDomainEventHandler&lt;TEvent&gt;</c> از DI گرفته و اجرا می‌شوند.
/// نکته: هیچ پکیج MediatR ای لازم نیست؛ ۳۰ خط کد صریح، قابل خواندن و قابل اشکال‌زدایی.
/// محدودیت آگاهانه: اگر پروسه بین Commit و انتشار از کار بیفتد، رویداد از دست می‌رود ← مرحله ۰۷.
/// </summary>
public sealed class InProcessDomainEventPublisher(
    IServiceProvider serviceProvider,
    ILogger<InProcessDomainEventPublisher> logger) : IDomainEventPublisher
{
    public async Task PublishAsync(IReadOnlyCollection<IDomainEvent> domainEvents, CancellationToken cancellationToken = default)
    {
        foreach (var domainEvent in domainEvents)
        {
            var handlerType = typeof(IDomainEventHandler<>).MakeGenericType(domainEvent.GetType());
            var enumerableType = typeof(IEnumerable<>).MakeGenericType(handlerType);
            var handlers = (IEnumerable?)serviceProvider.GetService(enumerableType);

            if (handlers is null)
            {
                logger.LogDebug("هیچ هندلری برای رویداد {EventName} ثبت نشده است.", domainEvent.EventName);
                continue;
            }

            foreach (var handler in handlers)
            {
                var handleMethod = handlerType.GetMethod(nameof(IDomainEventHandler<IDomainEvent>.HandleAsync))!;
                try
                {
                    await (Task)handleMethod.Invoke(handler, [domainEvent, cancellationToken])!;
                }
                catch (Exception exception)
                {
                    logger.LogError(exception, "اجرای هندلر {Handler} برای رویداد {EventName} شکست خورد.",
                        handler!.GetType().Name, domainEvent.EventName);
                }
            }
        }
    }
}
