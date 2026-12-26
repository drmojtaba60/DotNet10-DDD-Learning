using AftabShop.Application.Abstractions;
using AftabShop.Application.Cqrs;
using AftabShop.Application.Common;
using AftabShop.Domain.Ordering;
using AftabShop.Domain.Ordering.Policies;
using AftabShop.Domain.Ordering.Services;
using AftabShop.Domain.Ordering.ValueObjects;

namespace AftabShop.Application.Ordering.Orders.ChangeOrderLineQuantity;

public sealed class ChangeOrderLineQuantityHandler(
    IOrderRepository repository,
    IDiscountPolicy discountPolicy,
    IUnitOfWork unitOfWork,
    TimeProvider clock)
: ICommandHandler<ChangeOrderLineQuantityCommand, Result<ChangeOrderLineQuantityResult>>
{
    public Task<Result<ChangeOrderLineQuantityResult>> HandleAsync(
        ChangeOrderLineQuantityCommand command,
        CancellationToken cancellationToken = default)
        => DomainErrorMapper.TryAsync(async () =>
        {
            var order = await repository.FindAsync(OrderId.From(command.OrderId), cancellationToken);
            if (order is null)
                return Result.Failure<ChangeOrderLineQuantityResult>(OrderErrors.NotFound(command.OrderId));

            var now = clock.GetUtcNow();
            order.ChangeLineQuantity(command.ProductId, Quantity.Create(command.Quantity), now);

            var quote = new OrderPricingService(discountPolicy)
                .ApplyPricing(order, DateOnly.FromDateTime(now.UtcDateTime), now);

            await unitOfWork.SaveChangesAsync(cancellationToken);

            return Result.Success(new ChangeOrderLineQuantityResult(quote.Subtotal.Amount, quote.PayableTotal.Amount));
        });
}
