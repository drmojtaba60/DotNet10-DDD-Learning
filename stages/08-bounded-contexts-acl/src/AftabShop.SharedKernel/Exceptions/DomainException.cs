namespace AftabShop.SharedKernel.Exceptions;

/// <summary>
/// ریشه‌ی خطاهای دامنه.
/// قانون طلایی: لایه‌ی دامنه هرگز درباره HTTP، JSON یا دیتابیس نمی‌داند؛
/// پس خطا را با یک «کد معنادار» بالا می‌فرستد و لایه‌ی API آن را به کد وضعیت مناسب ترجمه می‌کند.
/// </summary>
public class DomainException : Exception
{
    public DomainException(string code, string message) : base(message) => Code = code;

    public DomainException(string code, string message, Exception innerException)
        : base(message, innerException) => Code = code;

    /// <summary>کد ماشین‌خوان خطا؛ مثل <c>order.empty</c>. پیام فارسی است، کد پایدار و قابل تست.</summary>
    public string Code { get; }
}
