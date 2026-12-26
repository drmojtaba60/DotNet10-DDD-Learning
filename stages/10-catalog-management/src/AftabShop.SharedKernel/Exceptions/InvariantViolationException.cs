namespace AftabShop.SharedKernel.Exceptions;

/// <summary>
/// نقض «ناوردا» (Invariant): حالتی که هرگز نباید رخ دهد.
/// ناورداها معمولاً پیش‌شرط‌های سازنده‌ها و اشیاء ارزشی هستند؛ مثلاً مقدار منفی برای مقدار کالا.
/// </summary>
public sealed class InvariantViolationException : DomainException
{
    public InvariantViolationException(string code, string message) : base(code, message) { }
}
