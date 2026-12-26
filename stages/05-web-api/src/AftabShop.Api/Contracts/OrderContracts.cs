namespace AftabShop.Api.Contracts;

// قراردادهای ورودی API (Request DTOs).
// نکته‌ی مهم: این‌ها «قرارداد HTTP» هستند، نه Command. اگر فردا API را به gRPC تغییر دهیم،
// Commandها دست‌نخورده می‌مانند و فقط همین لایه ترجمه عوض می‌شود.

public sealed record CreateOrderRequest(Guid CustomerId, string CurrencyCode = "IRR");

public sealed record AddOrderLineRequest(Guid ProductId, int Quantity);

public sealed record ChangeOrderLineQuantityRequest(int Quantity);

public sealed record PlaceOrderRequest(
    string Province,
    string City,
    string Street,
    string PostalCode,
    string ReceiverName,
    string PhoneNumber);

public sealed record CancelOrderRequest(string Reason);
