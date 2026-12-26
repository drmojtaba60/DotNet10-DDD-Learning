using System.Collections;
using System.Reflection;

namespace AftabShop.Application.Cqrs;

/// <summary>
/// پیاده‌سازی سبک‌وزن Dispatcher (جایگزین MediatR، بدون وابستگی بیرونی).
///
/// سازوکار:
/// ۱) نوع هندلر از روی نوع درخواست ساخته می‌شود: <c>IRequestHandler&lt;TRequest, TResponse&gt;</c>.
/// ۲) هندلر و همه‌ی Behaviorهای سازگار از DI گرفته می‌شوند (IServiceProvider از BCL).
/// ۳) Behaviorها از آخر به اول دور هندلر پیچیده می‌شوند؛ نتیجه: اولین Behavior، بیرونی‌ترین لایه است.
///
/// چرا Reflection؟ چون C# راهی برای «MakeGenericType در زمان کامپایل» با نوع متغیر ندارد.
/// هزینه‌ی Reflection در هر درخواست ناچیز است (کش کردن Type ممکن است، اما پیچیدگی‌اش بیشتر از سودش).
/// </summary>
public sealed class Sender(IServiceProvider serviceProvider) : ISender
{
    public Task<TResponse> SendAsync<TResponse>(IRequest<TResponse> request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        var requestType = request.GetType();
        var handlerType = typeof(IRequestHandler<,>).MakeGenericType(requestType, typeof(TResponse));

        var handler = serviceProvider.GetService(handlerType)
            ?? throw new InvalidOperationException($"هیچ هندلری برای «{requestType.Name}» ثبت نشده است.");

        var handleMethod = handlerType.GetMethod(nameof(IRequestHandler<IRequest<TResponse>, TResponse>.HandleAsync))!;

        RequestHandlerDelegate<TResponse> pipeline = () =>
            (Task<TResponse>)handleMethod.Invoke(handler, [request, cancellationToken])!;

        var behaviorType = typeof(IPipelineBehavior<,>).MakeGenericType(requestType, typeof(TResponse));
        var behaviors = ((IEnumerable?)serviceProvider.GetService(typeof(IEnumerable<>).MakeGenericType(behaviorType)))
            ?.Cast<object>()
            .Reverse()
            .ToList() ?? [];

        foreach (var behavior in behaviors)
        {
            var next = pipeline;
            var behaviorMethod = behavior.GetType().GetMethod(nameof(IPipelineBehavior<IRequest<TResponse>, TResponse>.HandleAsync))!;

            pipeline = () => (Task<TResponse>)behaviorMethod.Invoke(behavior, [request, cancellationToken, next])!;
        }

        return pipeline();
    }
}
