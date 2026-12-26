using AftabShop.Application.Abstractions;
using AftabShop.Application.Cqrs;
using AftabShop.Application.Common;
using AftabShop.Domain.Ordering;
using AftabShop.Domain.Ordering.Policies;
using AftabShop.Domain.Ordering.Services;
using AftabShop.Domain.Ordering.ValueObjects;

namespace AftabShop.Application.Ordering.Orders.PlaceOrder;

public sealed class PlaceOrderHandler(
    IOrderRepository repository,
    IDiscountPolicy discountPolicy,
    IUnitOfWork unitOfWork,
    TimeProvider clock)
: ICommandHandler<PlaceOrderCommand, Result<PlaceOrderResult>>
{
    public Task<Result<PlaceOrderResult>> HandleAsync(PlaceOrderCommand command, CancellationToken cancellationToken = default)
        => DomainErrorMapper.TryAsync(async () =>
        {
            var order = await repository.FindAsync(OrderId.From(command.OrderId), cancellationToken);
            if (order is null)
                return Result.Failure<PlaceOrderResult>(OrderErrors.NotFound(command.OrderId));

            var now = clock.GetUtcNow();

            order.SetShippingAddress(Address.Create(
                command.Province,
                command.City,
                command.Street,
                command.PostalCode,
                command.ReceiverName,
                command.PhoneNumber));

            // قیمت نهایی با آخرین وضعیت سبد و سیاست جاری محاسبه می‌شود
            new OrderPricingService(discountPolicy).ApplyPricing(order, DateOnly.FromDateTime(now.UtcDateTime), now);

            order.Place(now);

            await unitOfWork.SaveChangesAsync(cancellationToken);

            return Result.Success(new PlaceOrderResult(
                order.Id.Value,
                order.Number.Value,
                order.Status.ToString(),
                order.PayableTotal.Amount));
        });
}
