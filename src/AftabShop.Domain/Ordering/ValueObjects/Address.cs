using System.Text.RegularExpressions;
using AftabShop.SharedKernel.BuildingBlocks;
using AftabShop.SharedKernel.Exceptions;

namespace AftabShop.Domain.Ordering.ValueObjects;

/// <summary>
/// آدرس تحویل — شیء ارزشی مرکب (چند فیلد که با هم یک مفهوم می‌سازند).
/// این‌جا از کلاس + <see cref="ValueObject"/> استفاده شده تا دو سبک رایج شیء ارزشی را در پروژه ببینید:
/// ۱) record/record struct برای انواع کوچک و تک‌مقداری، ۲) کلاس با مؤلفه‌های برابری برای انواع چندمقداری.
/// </summary>
public sealed class Address : ValueObject
{
    private static readonly Regex PostalCodePattern = new(@"^\d{10}$", RegexOptions.Compiled, TimeSpan.FromSeconds(1));
    private static readonly Regex MobilePattern = new(@"^09\d{9}$", RegexOptions.Compiled, TimeSpan.FromSeconds(1));

    /// <summary>سازنده‌ی خصوصی برای EF Core (نوع تحت مالکیت).</summary>
    private Address() { }

    private Address(string province, string city, string street, string postalCode, string receiverName, string phoneNumber)
    {
        Province = province;
        City = city;
        Street = street;
        PostalCode = postalCode;
        ReceiverName = receiverName;
        PhoneNumber = phoneNumber;
    }

    public string Province { get; private set; } = string.Empty;

    public string City { get; private set; } = string.Empty;

    public string Street { get; private set; } = string.Empty;

    public string PostalCode { get; private set; } = string.Empty;

    public string ReceiverName { get; private set; } = string.Empty;

    public string PhoneNumber { get; private set; } = string.Empty;

    public static Address Create(
        string province,
        string city,
        string street,
        string postalCode,
        string receiverName,
        string phoneNumber)
    {
        var normalizedPostalCode = Guard.NotNullOrWhiteSpace(postalCode, "postalCode");
        if (!PostalCodePattern.IsMatch(normalizedPostalCode))
            throw new InvariantViolationException("address.postal_code", "کد پستی باید ۱۰ رقم باشد.");

        var normalizedPhone = Guard.NotNullOrWhiteSpace(phoneNumber, "phoneNumber");
        if (!MobilePattern.IsMatch(normalizedPhone))
            throw new InvariantViolationException("address.phone", "شماره‌ی همراه باید با ۰۹ شروع شود و ۱۱ رقم باشد.");

        return new Address(
            Guard.NotNullOrWhiteSpace(province, "province"),
            Guard.NotNullOrWhiteSpace(city, "city"),
            Guard.NotNullOrWhiteSpace(street, "street"),
            normalizedPostalCode,
            Guard.NotNullOrWhiteSpace(receiverName, "receiverName"),
            normalizedPhone);
    }

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Province;
        yield return City;
        yield return Street;
        yield return PostalCode;
        yield return ReceiverName;
        yield return PhoneNumber;
    }

    public override string ToString() => $"{Province}، {City}، {Street} (کدپستی {PostalCode}) — گیرنده: {ReceiverName}";
}
