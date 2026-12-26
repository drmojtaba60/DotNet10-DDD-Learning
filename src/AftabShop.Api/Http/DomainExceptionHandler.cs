using AftabShop.Application.Common;
using AftabShop.SharedKernel.Exceptions;
using Microsoft.AspNetCore.Diagnostics;

namespace AftabShop.Api.Http;

/// <summary>
/// «تور نجات» آخر: اگر خطای دامنه‌ای از جایی بیرون بزند که آن را به Result تبدیل نکرده‌ایم
/// (مثلاً یک باگ برنامه‌نویسی)، این‌جا به ProblemDetails تبدیل می‌شود؛
/// وگرنه کاربر یک صفحه‌ی ۵۰۰ خالی و لاگ، یک StackTrace مبهم می‌دید.
/// </summary>
public sealed class DomainExceptionHandler(ILogger<DomainExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        if (exception is not DomainException domainException)
            return false;

        logger.LogWarning("خطای دامنه در {Path}: {Code} — {Message}",
            httpContext.Request.Path, domainException.Code, domainException.Message);

        var error = domainException.ToError();
        var result = ResultHttpExtensions.ToProblem(error);

        await result.ExecuteAsync(httpContext);
        return true;
    }
}
