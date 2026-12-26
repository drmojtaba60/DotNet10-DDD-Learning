namespace AftabShop.Application.Ordering.Orders.ChangeOrderLineQuantity;

public sealed record ChangeOrderLineQuantityCommand(Guid OrderId, Guid ProductId, int Quantity);

public sealed record ChangeOrderLineQuantityResult(decimal Total, decimal PayableTotal);
