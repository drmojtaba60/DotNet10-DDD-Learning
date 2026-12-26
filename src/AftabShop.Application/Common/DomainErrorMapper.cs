using AftabShop.SharedKernel.Exceptions;

namespace AftabShop.Application.Common;

/// <summary>
/// تنها نقطه‌ای که «خطای دامنه» به «خطای اپلیکیشن» ترجمه می‌شود.
/// اگر این ترجمه را در هر Handler تکرار کنیم، روزی یکی از ما فراموش می‌کند و
/// یک exception از دامنه تا لبه‌ی HTTP بالا می‌آید (و کاربر پیام مبهم می‌بیند).
/// </summary>
public static class DomainErrorMapper
{
    public static Error ToError(this DomainException exception) => exception switch
    {
        // ناوردا یعنی ورودی خام یا کد اشتباه ⇒ 400
        InvariantViolationException => Error.Validation(exception.Code, exception.Message),

        // قانون کسب‌وکار یعنی تعارض با وضعیت یا سیاست ⇒ 409
        BusinessRuleViolationException => Error.Conflict(exception.Code, exception.Message),

        _ => Error.Failure(exception.Code, exception.Message),
    };

    /// <summary>اجرای عملیات دامنه‌ای که خروجی خاصی ندارد (فقط موفق/ناموفق).</summary>
    public static async Task<Result> TryAsync(Func<Task<Result>> action)
    {
        try
        {
            return await action().ConfigureAwait(false);
        }
        catch (DomainException exception)
        {
            return Result.Failure(exception.ToError());
        }
    }

    /// <summary>اجرای عملیات دامنه‌ای که خروجی دارد؛ خطای دامنه به Result ناموفق تبدیل می‌شود.</summary>
    public static async Task<Result<TValue>> TryAsync<TValue>(Func<Task<Result<TValue>>> action)
    {
        try
        {
            return await action().ConfigureAwait(false);
        }
        catch (DomainException exception)
        {
            return Result.Failure<TValue>(exception.ToError());
        }
    }
}
