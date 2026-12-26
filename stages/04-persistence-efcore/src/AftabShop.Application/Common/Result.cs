namespace AftabShop.Application.Common;

/// <summary>
/// نتیجه‌ی یک عملیات: موفق یا ناموفق با یک <see cref="Error"/>.
/// این نوع، جایگزین سبک‌وزن exception برای «شکست‌های قابل انتظار» است.
/// </summary>
public class Result
{
    protected Result(bool isSuccess, Error error)
    {
        if (isSuccess && error != Error.None)
            throw new InvalidOperationException("نتیجه‌ی موفق نمی‌تواند خطا داشته باشد.");

        if (!isSuccess && error == Error.None)
            throw new InvalidOperationException("نتیجه‌ی ناموفق باید خطا داشته باشد.");

        IsSuccess = isSuccess;
        Error = error;
    }

    public bool IsSuccess { get; }

    public bool IsFailure => !IsSuccess;

    public Error Error { get; }

    public static Result Success() => new(true, Error.None);

    public static Result Failure(Error error) => new(false, error);

    public static Result<TValue> Success<TValue>(TValue value) => new(value, true, Error.None);

    public static Result<TValue> Failure<TValue>(Error error) => new(default, false, error);

    /// <summary>نتیجه‌ی بدون مقدار را به نتیجه‌ی دارای مقدار تبدیل می‌کند.</summary>
    internal static Result<TValue> Create<TValue>(TValue? value) =>
        value is not null ? Success(value) : Failure<TValue>(Error.Failure("result.null", "مقدار نتیجه تهی است."));
}

/// <summary>نتیجه‌ی دارای مقدار.</summary>
public sealed class Result<TValue> : Result
{
    private readonly TValue? _value;

    internal Result(TValue? value, bool isSuccess, Error error) : base(isSuccess, error) => _value = value;

    /// <summary>مقدار موفق؛ در صورت شکست، دسترسی برنامه‌نویسانه ممنوع است (خطای برنامه‌نویسی، نه دامنه).</summary>
    public TValue Value => IsSuccess
        ? _value!
        : throw new InvalidOperationException("مقدار نتیجه‌ی ناموفق قابل خواندن نیست.");

    public static implicit operator Result<TValue>(TValue value) => Success(value);
}
