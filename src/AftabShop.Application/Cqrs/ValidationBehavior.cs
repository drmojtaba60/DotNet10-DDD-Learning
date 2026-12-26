using AftabShop.Application.Common;

namespace AftabShop.Application.Cqrs;

/// <summary>
/// Behavior اعتبارسنجی: پیش از رسیدن درخواست به هندلر، همه‌ی اعتبارسنج‌های ثبت‌شده اجرا می‌شوند.
/// اگر خطایی باشد، پردازش قطع و یک <c>Result</c> ناموفق برگردانده می‌شود (بدون پرتاب Exception).
/// نکته: این Behavior برای هر درخواستی اجرا می‌شود، حتی اگر اعتبارسنج نداشته باشد (هزینه‌اش یک جست‌وجوی DI است).
/// </summary>
public sealed class ValidationBehavior<TRequest, TResponse>(IEnumerable<IRequestValidator<TRequest>> validators)
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
{
    public Task<TResponse> HandleAsync(TRequest request, CancellationToken cancellationToken, RequestHandlerDelegate<TResponse> next)
    {
        var errors = validators.SelectMany(validator => validator.Validate(request)).ToList();

        return errors.Count == 0
            ? next()
            : Task.FromResult(ResultFactory.Failure<TResponse>(errors[0]));
    }
}
