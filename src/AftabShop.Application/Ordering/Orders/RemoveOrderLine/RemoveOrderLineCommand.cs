using AftabShop.Application.Cqrs;

namespace AftabShop.Application.Ordering.Orders.RemoveOrderLine;

public sealed record RemoveOrderLineCommand(Guid OrderId, Guid ProductId)
    : ICommand<Common.Result>;
