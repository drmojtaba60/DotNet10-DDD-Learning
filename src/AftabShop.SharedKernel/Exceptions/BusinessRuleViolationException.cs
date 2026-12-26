namespace AftabShop.SharedKernel.Exceptions;

/// <summary>
/// نقض «قانون کسب‌وکار» (Business Rule): قاعده‌ای که متخصص دامنه (Domain Expert) بیان کرده؛
/// مثلاً «سفارش بدون قلم قابل ثبت نیست». این خطاها «غیرعادی نیستند»، بخشی از رفتار سیستم‌اند.
/// </summary>
public sealed class BusinessRuleViolationException : DomainException
{
    public BusinessRuleViolationException(string rule, string message) : base(rule, message) => Rule = rule;

    /// <summary>نام قانون نقض‌شده؛ در لاگ و تست‌ها استفاده می‌شود.</summary>
    public string Rule { get; }
}
