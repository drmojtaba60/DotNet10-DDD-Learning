using AftabShop.SharedKernel.Exceptions;

namespace AftabShop.SharedKernel.BuildingBlocks;

/// <summary>
/// «قانون کسب‌وکار» = مشخصه + نام + پیام فارسی.
/// با این ترکیب، هر قاعده یک شیء مستقل با هویت متنی است که هم می‌توان آن را ترکیب کرد،
/// هم مستقل تست کرد و هم پیام خطای یکدست تولید کرد.
/// </summary>
public abstract class BusinessRule<T> : Specification<T>
{
    /// <summary>کد پایدار قانون (ماشین‌خوان).</summary>
    public abstract string RuleName { get; }

    /// <summary>پیام فارسی برای کاربر (انسان‌خوان).</summary>
    public abstract string ViolationMessage { get; }

    /// <summary>اگر قانون برقرار نباشد، خطای دامنه با کد و پیام همین قانون پرتاب می‌شود.</summary>
    public void Ensure(T candidate)
    {
        if (!IsSatisfiedBy(candidate))
            throw new BusinessRuleViolationException(RuleName, ViolationMessage);
    }
}
