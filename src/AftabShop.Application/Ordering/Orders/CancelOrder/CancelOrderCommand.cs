using AftabShop.Application.Cqrs;

namespace AftabShop.Application.Ordering.Orders.CancelOrder;

public sealed record CancelOrderCommand(Guid OrderId, string Reason) : ICommand<Common.Result>;
