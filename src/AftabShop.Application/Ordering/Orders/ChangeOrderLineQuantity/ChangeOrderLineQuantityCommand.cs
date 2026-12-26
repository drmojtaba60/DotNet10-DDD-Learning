using AftabShop.Application.Cqrs;

namespace AftabShop.Application.Ordering.Orders.ChangeOrderLineQuantity;

public sealed record ChangeOrderLineQuantityCommand(Guid OrderId, Guid ProductId, int Quantity)
    : ICommand<Common.Result<ChangeOrderLineQuantityResult>>;

public sealed record ChangeOrderLineQuantityResult(decimal Total, decimal PayableTotal);
