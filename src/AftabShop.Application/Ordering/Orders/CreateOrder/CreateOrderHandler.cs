using AftabShop.Application.Abstractions;
using AftabShop.Application.Cqrs;
using AftabShop.Application.Common;
using AftabShop.Domain.Ordering;
using AftabShop.Domain.Ordering.Services;
using AftabShop.Domain.Ordering.ValueObjects;

namespace AftabShop.Application.Ordering.Orders.CreateOrder;

/// <summary>
/// مورد استفاده‌ی «ساخت سفارش».
/// الگوی هر Handler:
/// ۱) ورودی را به اشیاء ارزشی تبدیل کن (اعتبارسنجی شکل داده).
/// ۲) عملیات دامنه را صدا بزن (قواعد کسب‌وکار این‌جا نیستند!).
/// ۳) تغییر را ذخیره کن (Unit of Work).
/// ۴) خطاهای دامنه را به Result ترجمه کن.
/// توجه: هیچ دانشی از HTTP، JSON، دیتابیس یا DI این‌جا نیست.
/// </summary>
public sealed class CreateOrderHandler(
    IOrderRepository repository,
    IOrderNumberGenerator numberGenerator,
    IUnitOfWork unitOfWork,
    TimeProvider clock)
: ICommandHandler<CreateOrderCommand, Result<CreateOrderResult>>
{
    public Task<Result<CreateOrderResult>> HandleAsync(CreateOrderCommand command, CancellationToken cancellationToken = default)
        => DomainErrorMapper.TryAsync(async () =>
        {
            var now = clock.GetUtcNow();
            var currency = Currency.FromCode(command.CurrencyCode);
            var number = await numberGenerator.NextAsync(DateOnly.FromDateTime(now.UtcDateTime), cancellationToken);

            var order = Order.Create(CustomerId.From(command.CustomerId), currency, number, now);

            await repository.AddAsync(order, cancellationToken);
            await unitOfWork.SaveChangesAsync(cancellationToken);

            return Result.Success(new CreateOrderResult(order.Id.Value, order.Number.Value));
        });
}
