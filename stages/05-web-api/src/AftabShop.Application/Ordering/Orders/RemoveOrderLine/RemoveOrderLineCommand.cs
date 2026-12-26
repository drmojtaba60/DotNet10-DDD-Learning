namespace AftabShop.Application.Ordering.Orders.RemoveOrderLine;

public sealed record RemoveOrderLineCommand(Guid OrderId, Guid ProductId);
