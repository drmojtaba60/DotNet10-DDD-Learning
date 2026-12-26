using System.Text.Json;
using AftabShop.Application.Abstractions;
using AftabShop.Application.IntegrationEvents;
using AftabShop.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace AftabShop.Infrastructure.Outbox;

/// <summary>
/// پردازشگر پس‌زمینه‌ی Outbox: پیام‌های پردازش‌نشده را برمی‌دارد، منتشر می‌کند و علامت می‌زند.
///
/// چرا BackgroundService؟
/// چون انتشار رویداد نباید زمان پاسخ HTTP را افزایش دهد و اگر بروکر در دسترس نباشد،
/// درخواست کاربر نباید شکست بخورد (درخواست کاربر و ارسال پیام دو مسیر جدا هستند).
///
/// نکته‌ی صادقانه درباره‌ی At-least-once:
/// ترتیب «انتشار → علامت‌گذاری» عمدی است. اگر پروسه بین این دو از کار بیفتد، پیام دوباره ارسال می‌شود.
/// پس مصرف‌کننده باید با <c>EventId</c> تکرار را تشخیص دهد (idempotency) — در مرحله ۰۸ پیاده می‌شود.
/// </summary>
public sealed class OutboxProcessor(
    IServiceScopeFactory scopeFactory,
    TimeProvider clock,
    ILogger<OutboxProcessor> logger) : BackgroundService
{
    private const int BatchSize = 20;
    private const int MaxAttempts = 5;

    private static readonly JsonSerializerOptions SerializerOptions = new(JsonSerializerDefaults.Web);
    private static readonly TimeSpan PollingInterval = TimeSpan.FromSeconds(5);

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        logger.LogInformation("پردازشگر Outbox 시작 شد.");

        using var timer = new PeriodicTimer(PollingInterval);
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await ProcessPendingAsync(stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "خطا در چرخه‌ی پردازش Outbox.");
            }

            try
            {
                await timer.WaitForNextTickAsync(stoppingToken);
            }
            catch (OperationCanceledException)
            {
                break;
            }
        }
    }

    /// <summary>پردازش یک دسته پیام. عمومی است تا تست بتواند بدون انتظار برای تایمر، آن را اجرا کند.</summary>
    public async Task<int> ProcessPendingAsync(CancellationToken cancellationToken = default)
    {
        await using var scope = scopeFactory.CreateAsyncScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<AftabShopDbContext>();

        // گذرگاه، Scoped است (چون مصرف‌کننده‌هایش Scoped هستند و DbContext می‌گیرند)؛
        // پس در هر چرخه از همان Scope گرفته می‌شود، نه از ریشه.
        var eventBus = scope.ServiceProvider.GetRequiredService<IIntegrationEventBus>();

        var messages = await dbContext.OutboxMessages
            .Where(message => message.ProcessedOn == null && message.Attempts < MaxAttempts)
            .OrderBy(message => message.OccurredOn)
            .Take(BatchSize)
            .ToListAsync(cancellationToken);

        var processed = 0;

        foreach (var message in messages)
        {
            try
            {
                var integrationEvent = Deserialize(message);
                await eventBus.PublishAsync(integrationEvent, cancellationToken);

                message.ProcessedOn = clock.GetUtcNow();
                message.Error = null;
                processed++;
            }
            catch (Exception exception)
            {
                message.Attempts++;
                message.Error = exception.Message.Length > 500 ? exception.Message[..500] : exception.Message;
                logger.LogWarning(exception, "انتشار پیام {Id} شکست خورد (تلاش {Attempts}).", message.Id, message.Attempts);
            }
        }

        await dbContext.SaveChangesAsync(cancellationToken);
        return processed;
    }

    private static IIntegrationEvent Deserialize(OutboxMessage message)
    {
        var type = OutboxTypeRegistry.Resolve(message.Type);
        return (IIntegrationEvent)JsonSerializer.Deserialize(message.Payload, type, SerializerOptions)!;
    }
}
