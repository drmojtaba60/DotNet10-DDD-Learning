using AftabShop.Application.Cqrs;

namespace AftabShop.Application.Ordering.Orders.PlaceOrder;

/// <summary>
/// ثبت نهایی سفارش.
/// آدرس به‌صورت «رشته‌های خام» می‌آید چون ورودی کاربر است؛ تبدیل به شیء ارزشی <c>Address</c>
/// (با اعتبارسنجی کد پستی و موبایل) در همین‌جا انجام می‌شود.
/// </summary>
public sealed record PlaceOrderCommand(
    Guid OrderId,
    string Province,
    string City,
    string Street,
    string PostalCode,
    string ReceiverName,
    string PhoneNumber) : ICommand<Common.Result<PlaceOrderResult>>;

public sealed record PlaceOrderResult(Guid OrderId, string Number, string Status, decimal PayableTotal);
