using AftabShop.Application.IntegrationEvents;

namespace AftabShop.Application.Abstractions;

/// <summary>
/// پورت «صندوق خروجی» (Outbox).
/// قرارداد: رویداد را **در همان تراکنش** تغییرات دامنه ثبت کن؛ ارسال واقعی بعداً و با اطمینان انجام می‌شود.
/// این پورت، هسته‌ی حل مشکل «Commit شد ولی رویداد گم شد» است.
/// </summary>
public interface IOutbox
{
    Task EnqueueAsync(IIntegrationEvent integrationEvent, CancellationToken cancellationToken = default);
}

/// <summary>
/// پورت «گذرگاه رویداد یکپارچه‌سازی» (Message Bus).
/// در تولید، این‌جا RabbitMQ/Kafka می‌نشیند؛ در این پروژه یک پیاده‌سازی درون‌پروسه‌ای داریم
/// تا معماری و تست‌ها بدون وابستگی به بروکر کار کنند.
/// </summary>
public interface IIntegrationEventBus
{
    Task PublishAsync(IIntegrationEvent integrationEvent, CancellationToken cancellationToken = default);
}

/// <summary>قرارداد مصرف‌کننده‌ی یک رویداد یکپارچه‌سازی.</summary>
public interface IIntegrationEventHandler<in TIntegrationEvent> where TIntegrationEvent : IIntegrationEvent
{
    Task HandleAsync(TIntegrationEvent integrationEvent, CancellationToken cancellationToken = default);
}
