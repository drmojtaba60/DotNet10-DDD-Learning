using AftabShop.Application.Common;
using AftabShop.Application.Cqrs;
using AftabShop.Application.Ordering.Orders.AddOrderLine;
using AftabShop.Application.Ordering.Orders.ChangeOrderLineQuantity;
using AftabShop.Application.Ordering.Orders.CreateOrder;
using AftabShop.Application.Ordering.Orders.PlaceOrder;

namespace AftabShop.Application.Ordering.Orders.Validators;

/// <summary>
/// اعتبارسنجی «شکل» ورودی‌ها. دقت کنید که این‌ها **جایگزین** قواعد دامنه نیستند:
/// دامنه همچنان ناورداها را تضمین می‌کند. این لایه فقط جلوی رفت‌وبرگشت بی‌فایده به دیتابیس را می‌گیرد
/// و پیام خطای دقیق‌تر و سریع‌تری می‌دهد («دفاع در عمق»).
/// </summary>
public sealed class CreateOrderCommandValidator : IRequestValidator<CreateOrderCommand>
{
    public IEnumerable<Error> Validate(CreateOrderCommand request)
    {
        if (request.CustomerId == Guid.Empty)
            yield return Error.Validation("customer_id.empty", "شناسه‌ی مشتری الزامی است.");

        if (string.IsNullOrWhiteSpace(request.CurrencyCode) || request.CurrencyCode.Length != 3)
            yield return Error.Validation("currency.invalid", "کد واحد پول باید سه‌حرفی باشد (مثلاً IRR).");
    }
}

public sealed class AddOrderLineCommandValidator : IRequestValidator<AddOrderLineCommand>
{
    public IEnumerable<Error> Validate(AddOrderLineCommand request)
    {
        if (request.OrderId == Guid.Empty)
            yield return Error.Validation("order_id.empty", "شناسه‌ی سفارش الزامی است.");

        if (request.ProductId == Guid.Empty)
            yield return Error.Validation("product_id.empty", "شناسه‌ی کالا الزامی است.");

        if (request.Quantity is < 1 or > 1_000)
            yield return Error.Validation("quantity.range", "تعداد باید بین ۱ و ۱۰۰۰ باشد.");
    }
}

public sealed class ChangeOrderLineQuantityCommandValidator : IRequestValidator<ChangeOrderLineQuantityCommand>
{
    public IEnumerable<Error> Validate(ChangeOrderLineQuantityCommand request)
    {
        if (request.Quantity is < 1 or > 1_000)
            yield return Error.Validation("quantity.range", "تعداد باید بین ۱ و ۱۰۰۰ باشد.");
    }
}

public sealed class PlaceOrderCommandValidator : IRequestValidator<PlaceOrderCommand>
{
    public IEnumerable<Error> Validate(PlaceOrderCommand request)
    {
        if (request.OrderId == Guid.Empty)
            yield return Error.Validation("order_id.empty", "شناسه‌ی سفارش الزامی است.");

        if (string.IsNullOrWhiteSpace(request.ReceiverName))
            yield return Error.Validation("receiver.empty", "نام گیرنده الزامی است.");

        // قالب کد پستی و موبایل در دامنه هم بررسی می‌شود؛ این‌جا فقط برای پاسخ سریع‌تر است.
        if (request.PostalCode is null || request.PostalCode.Length != 10 || !request.PostalCode.All(char.IsDigit))
            yield return Error.Validation("address.postal_code", "کد پستی باید ۱۰ رقم باشد.");
    }
}
