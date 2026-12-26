namespace AftabShop.Application.Cqrs;

/// <summary>ادامه‌ی زنجیره‌ی پردازش (برای Pipeline Behaviors).</summary>
public delegate Task<TResponse> RequestHandlerDelegate<TResponse>();

/// <summary>
/// «فرستنده»: نقطه‌ی ورود یکپارچه به لایه‌ی اپلیکیشن.
/// چرا؟ چون پایانه‌ی HTTP نباید بداند کدام کلاس هندلر است؛ فقط می‌گوید «این فرمان را اجرا کن».
/// مزیت بزرگ: می‌توان بدون تغییر هیچ هندلری، رفتارهای عرضی (لاگ، اعتبارسنجی، تراکنش) اضافه کرد.
/// </summary>
public interface ISender
{
    Task<TResponse> SendAsync<TResponse>(IRequest<TResponse> request, CancellationToken cancellationToken = default);
}

/// <summary>
/// «رفتار خط لوله» (Pipeline Behavior) — همان Middleware، اما برای موارد استفاده.
/// نمونه‌ها: لاگ، اعتبارسنجی، تراکنش، سنجش زمان، Retry، Idempotency.
/// </summary>
public interface IPipelineBehavior<in TRequest, TResponse> where TRequest : IRequest<TResponse>
{
    Task<TResponse> HandleAsync(TRequest request, CancellationToken cancellationToken, RequestHandlerDelegate<TResponse> next);
}
