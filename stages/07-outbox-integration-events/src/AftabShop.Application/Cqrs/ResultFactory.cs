using System.Reflection;
using AftabShop.Application.Common;

namespace AftabShop.Application.Cqrs;

/// <summary>
/// ساخت پاسخی از جنس <c>Result</c> یا <c>Result&lt;T&gt;</c> وقتی نوع دقیق آن در زمان کامپایل معلوم نیست.
/// این «ترفند» لازم است چون Behaviorها عمومی (generic) هستند و باید بتوانند بدون دانستن T،
/// یک پاسخ ناموفق بسازند. تنها یک نقطه از کد چنین Reflection ای دارد و همان‌جا مستند شده است.
/// </summary>
internal static class ResultFactory
{
    private static readonly MethodInfo GenericFailureMethod = typeof(Result)
        .GetMethods()
        .Single(method => method is { Name: nameof(Result.Failure), IsGenericMethod: true });

    public static TResponse Failure<TResponse>(Error error)
    {
        if (typeof(TResponse) == typeof(Result))
            return (TResponse)(object)Result.Failure(error);

        if (typeof(TResponse).IsGenericType && typeof(TResponse).GetGenericTypeDefinition() == typeof(Result<>))
            return (TResponse)GenericFailureMethod
                .MakeGenericMethod(typeof(TResponse).GetGenericArguments()[0])
                .Invoke(null, [error])!;

        throw new InvalidOperationException(
            $"پاسخ نوع «{typeof(TResponse).Name}» از جنس Result نیست؛ ValidationBehavior از آن پشتیبانی نمی‌کند.");
    }
}
