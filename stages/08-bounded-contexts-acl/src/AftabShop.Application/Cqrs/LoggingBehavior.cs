using System.Diagnostics;
using Microsoft.Extensions.Logging;

namespace AftabShop.Application.Cqrs;

/// <summary>
/// Behavior لاگ و زمان‌سنجی: هر مورد استفاده به‌صورت خودکار لاگ می‌شود،
/// بدون آنکه یک خط کد در هندلرها تغییر کند. این «قدرت واقعی» Pipeline است.
/// در مرحله ۰۹ همین‌جا می‌توان OpenTelemetry/متریک تزریق کرد.
/// </summary>
public sealed class LoggingBehavior<TRequest, TResponse>(ILogger<LoggingBehavior<TRequest, TResponse>> logger)
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
{
    public async Task<TResponse> HandleAsync(TRequest request, CancellationToken cancellationToken, RequestHandlerDelegate<TResponse> next)
    {
        var requestName = typeof(TRequest).Name;
        var stopwatch = Stopwatch.StartNew();

        try
        {
            var response = await next().ConfigureAwait(false);
            stopwatch.Stop();

            logger.LogInformation("مورد استفاده {Request} در {Elapsed} میلی‌ثانیه اجرا شد.",
                requestName, stopwatch.ElapsedMilliseconds);

            return response;
        }
        catch (Exception exception)
        {
            stopwatch.Stop();
            logger.LogError(exception, "مورد استفاده {Request} پس از {Elapsed} میلی‌ثانیه شکست خورد.",
                requestName, stopwatch.ElapsedMilliseconds);
            throw;
        }
    }
}
