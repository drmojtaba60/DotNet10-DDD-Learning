using AftabShop.Application.Common;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace AftabShop.Api.Http;

/// <summary>
/// نگاشت «نتیجه‌ی اپلیکیشن» به پاسخ HTTP.
/// این تنها جایی است که <see cref="ErrorType"/> به کد وضعیت تبدیل می‌شود؛
/// لایه‌های پایین‌تر هیچ‌گاه چیزی از HTTP نمی‌دانند.
/// خروجی از نوع ProblemDetails است (RFC 9457) تا کلاینت‌ها شکل یکدستی ببینند.
/// </summary>
public static class ResultHttpExtensions
{
    public static IResult ToHttpResult(this Result result, int successStatusCode = StatusCodes.Status204NoContent)
        => result.IsSuccess
            ? Results.StatusCode(successStatusCode)
            : ToProblem(result.Error);

    public static IResult ToHttpResult<TValue>(this Result<TValue> result, Func<TValue, IResult> onSuccess)
        => result.IsSuccess ? onSuccess(result.Value) : ToProblem(result.Error);

    /// <summary>میان‌بر مرحله ۱۰: تبدیل مستقیم شکست به ProblemDetails، برای هندلرهای چندمرحله‌ای.</summary>
    public static IResult ToProblem(this Result result) => ToProblem(result.Error);

    /// <summary>همان میان‌بر برای نتیجه‌ی مقدار‌دار.</summary>
    public static IResult ToProblem<TValue>(this Result<TValue> result) => ToProblem(result.Error);

    public static IResult ToProblem(Error error)
    {
        var statusCode = error.Type switch
        {
            ErrorType.Validation => StatusCodes.Status400BadRequest,
            ErrorType.NotFound => StatusCodes.Status404NotFound,
            ErrorType.Conflict => StatusCodes.Status409Conflict,
            ErrorType.Forbidden => StatusCodes.Status403Forbidden,
            _ => StatusCodes.Status500InternalServerError,
        };

        return TypedResults.Problem(
            title: TitleFor(error.Type),
            detail: error.Message,
            statusCode: statusCode,
            extensions: new Dictionary<string, object?> { ["code"] = error.Code });
    }

    private static string TitleFor(ErrorType errorType) => errorType switch
    {
        ErrorType.Validation => "ورودی نامعتبر است",
        ErrorType.NotFound => "منبع یافت نشد",
        ErrorType.Conflict => "تعارض با وضعیت فعلی",
        ErrorType.Forbidden => "دسترسی مجاز نیست",
        _ => "خطای سرور",
    };
}
