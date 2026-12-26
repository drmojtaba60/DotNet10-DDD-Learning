using AftabShop.Application.Abstractions;
using AftabShop.Application.Cqrs;
using AftabShop.Application.Common;
using AftabShop.Domain.Ordering;
using AftabShop.Domain.Ordering.ValueObjects;

namespace AftabShop.Application.Ordering.Orders.CancelOrder;

public sealed class CancelOrderHandler(IOrderRepository repository, IUnitOfWork unitOfWork, TimeProvider clock)
: ICommandHandler<CancelOrderCommand, Result>
{
    public Task<Result> HandleAsync(CancelOrderCommand command, CancellationToken cancellationToken = default)
        => DomainErrorMapper.TryAsync(async () =>
        {
            var order = await repository.FindAsync(OrderId.From(command.OrderId), cancellationToken);
            if (order is null)
                return Result.Failure(OrderErrors.NotFound(command.OrderId));

            order.Cancel(command.Reason, clock.GetUtcNow());

            await unitOfWork.SaveChangesAsync(cancellationToken);
            return Result.Success();
        });
}
