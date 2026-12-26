using AftabShop.Application.Common;

namespace AftabShop.Application.Cqrs;

/// <summary>
/// اعتبارسنجی «شکل ورودی» — نه قواعد کسب‌وکار.
/// مرز دقیق: این‌جا فقط چیزهایی بررسی می‌شود که «هیچ وقت معتبر نیستند» (مقدار منفی، GUID خالی، رشته‌ی خیلی بلند).
/// قواعدی که ممکن است فردا تغییر کنند (حداقل مبلغ، سیاست تخفیف) جایشان دامنه است.
/// </summary>
public interface IRequestValidator<in TRequest>
{
    IEnumerable<Error> Validate(TRequest request);
}
