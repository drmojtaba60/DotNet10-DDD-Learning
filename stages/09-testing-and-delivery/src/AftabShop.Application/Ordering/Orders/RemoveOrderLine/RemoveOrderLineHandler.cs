using AftabShop.Application.Abstractions;
using AftabShop.Application.Cqrs;
using AftabShop.Application.Common;
using AftabShop.Domain.Ordering;
using AftabShop.Domain.Ordering.Policies;
using AftabShop.Domain.Ordering.Services;
using AftabShop.Domain.Ordering.ValueObjects;

namespace AftabShop.Application.Ordering.Orders.RemoveOrderLine;

public sealed class RemoveOrderLineHandler(
    IOrderRepository repository,
    IDiscountPolicy discountPolicy,
    IUnitOfWork unitOfWork,
    TimeProvider clock)
: ICommandHandler<RemoveOrderLineCommand, Result>
{
    public Task<Result> HandleAsync(RemoveOrderLineCommand command, CancellationToken cancellationToken = default)
        => DomainErrorMapper.TryAsync(async () =>
        {
            var order = await repository.FindAsync(OrderId.From(command.OrderId), cancellationToken);
            if (order is null)
                return Result.Failure(OrderErrors.NotFound(command.OrderId));

            var now = clock.GetUtcNow();
            order.RemoveLine(command.ProductId, now);

            new OrderPricingService(discountPolicy).ApplyPricing(order, DateOnly.FromDateTime(now.UtcDateTime), now);

            await unitOfWork.SaveChangesAsync(cancellationToken);
            return Result.Success();
        });
}
