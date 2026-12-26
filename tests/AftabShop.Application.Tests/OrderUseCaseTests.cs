using AftabShop.Application.Common;
using AftabShop.Application.Ordering.Orders;
using AftabShop.Application.Ordering.Orders.AddOrderLine;
using AftabShop.Application.Ordering.Orders.CancelOrder;
using AftabShop.Application.Ordering.Orders.ChangeOrderLineQuantity;
using AftabShop.Application.Ordering.Orders.CreateOrder;
using AftabShop.Application.Ordering.Orders.Lifecycle;
using AftabShop.Application.Ordering.Orders.PlaceOrder;
using AftabShop.Application.Ordering.Orders.Queries;
using AftabShop.Application.Ordering.Orders.RemoveOrderLine;
using AftabShop.Application.Tests.Fakes;
using AftabShop.Domain.Ordering;
using AftabShop.Domain.Ordering.Policies;
using AftabShop.Domain.Ordering.ValueObjects;

namespace AftabShop.Application.Tests;

/// <summary>
/// تست‌های «موارد استفاده». توجه کنید که در این تست‌ها هیچ Mock framework ای استفاده نشده؛
/// جانشین‌های ساده (Fakes) خوانایی بیشتری دارند و رفتار را بهتر مستند می‌کنند.
/// </summary>
public class OrderUseCaseTests
{
    private static readonly DateTimeOffset Now = new(2026, 12, 26, 10, 0, 0, TimeSpan.Zero);
    private static readonly Guid ProductId = Guid.Parse("11111111-1111-1111-1111-111111111111");

    private readonly FakeOrderRepository _repository = new();
    private readonly FakeUnitOfWork _unitOfWork = new();
    private readonly FakeProductPriceProvider _products = new();
    private readonly FakeOrderNumberGenerator _numbers = new();
    private readonly FixedTimeProvider _clock = new(Now);
    private readonly IDiscountPolicy _discountPolicy = new PercentageDiscountPolicy(10);
    private readonly FakeOrderReadModel _readModel;

    public OrderUseCaseTests()
    {
        _products.Add(ProductId, "ABK-1024", "کتاب طراحی دامنه", 400_000m);
        _readModel = new FakeOrderReadModel(_repository);
    }

    private CreateOrderHandler CreateOrderHandler()
        => new(_repository, _numbers, _unitOfWork, _clock);

    private AddOrderLineHandler AddLineHandler()
        => new(_repository, _products, _discountPolicy, _unitOfWork, _clock);

    private PlaceOrderHandler PlaceHandler()
        => new(_repository, _discountPolicy, _unitOfWork, _clock);

    private async Task<Guid> CreateDraftOrderAsync()
    {
        var result = await CreateOrderHandler().HandleAsync(new CreateOrderCommand(Guid.NewGuid(), "IRR"));
        Assert.True(result.IsSuccess);
        return result.Value.OrderId;
    }

    [Fact]
    public async Task ساخت_سفارش_یک_بار_ذخیره_می‌شود_و_شماره_می‌گیرد()
    {
        var result = await CreateOrderHandler().HandleAsync(new CreateOrderCommand(Guid.NewGuid(), "IRR"));

        Assert.True(result.IsSuccess);
        Assert.StartsWith("ORD-20261226-", result.Value.Number);
        Assert.Equal(1, _unitOfWork.SaveCount);
        Assert.Equal(1, _repository.AddCalls);
    }

    [Fact]
    public async Task واحد_پول_نامعتبر_خطای_اعتبارسنجی_می‌دهد()
    {
        var result = await CreateOrderHandler().HandleAsync(new CreateOrderCommand(Guid.NewGuid(), "XYZ"));

        Assert.True(result.IsFailure);
        Assert.Equal(ErrorType.Validation, result.Error.Type);
        Assert.Equal("currency.unknown", result.Error.Code);
    }

    [Fact]
    public async Task افزودن_کالا_قیمت_را_از_کاتالوگ_می‌خواند_و_تخفیف_را_محاسبه_می‌کند()
    {
        var orderId = await CreateDraftOrderAsync();

        var result = await AddLineHandler().HandleAsync(new AddOrderLineCommand(orderId, ProductId, 2));

        Assert.True(result.IsSuccess);
        Assert.Equal(400_000m, result.Value.UnitPrice);
        Assert.Equal(800_000m, result.Value.Total);
        Assert.Equal(80_000m, result.Value.Discount);
        Assert.Equal(720_000m, result.Value.PayableTotal);
    }

    [Fact]
    public async Task سفارش_ناموجود_خطای_NotFound_می‌دهد()
    {
        var result = await AddLineHandler().HandleAsync(new AddOrderLineCommand(Guid.NewGuid(), ProductId, 1));

        Assert.True(result.IsFailure);
        Assert.Equal(ErrorType.NotFound, result.Error.Type);
        Assert.Equal("order.not_found", result.Error.Code);
    }

    [Fact]
    public async Task کالای_ناموجود_خطای_NotFound_می‌دهد()
    {
        var orderId = await CreateDraftOrderAsync();

        var result = await AddLineHandler().HandleAsync(new AddOrderLineCommand(orderId, Guid.NewGuid(), 1));

        Assert.Equal("product.not_found", result.Error.Code);
    }

    [Fact]
    public async Task نقض_قانون_کسب‌وکار_به_Conflict_ترجمه_می‌شود()
    {
        var orderId = await PlaceOrderAsync();

        var result = await AddLineHandler().HandleAsync(new AddOrderLineCommand(orderId, ProductId, 1));

        Assert.True(result.IsFailure);
        Assert.Equal(ErrorType.Conflict, result.Error.Type);
        Assert.StartsWith("order.status.placed", result.Error.Code);
    }

    [Fact]
    public async Task ثبت_سفارش_بدون_آدرس_متعارف_خطای_اعتبارسنجی_آدرس_می‌دهد()
    {
        var orderId = await CreateDraftOrderAsync();
        await AddLineHandler().HandleAsync(new AddOrderLineCommand(orderId, ProductId, 1));

        var result = await PlaceHandler().HandleAsync(new PlaceOrderCommand(orderId, "تهران", "تهران", "خیابان اول", "123", "علی", "09120000000"));

        Assert.Equal("address.postal_code", result.Error.Code);
        Assert.Equal(ErrorType.Validation, result.Error.Type);
    }

    [Fact]
    public async Task ثبت_سفارش_موفق_وضعیت_را_تغییر_می‌دهد()
    {
        var orderId = await CreateDraftOrderAsync();
        await AddLineHandler().HandleAsync(new AddOrderLineCommand(orderId, ProductId, 1));

        var result = await PlaceHandler().HandleAsync(new PlaceOrderCommand(
            orderId, "تهران", "تهران", "خیابان ولیعصر", "1234567890", "سمیرا", "09121234567"));

        Assert.True(result.IsSuccess);
        Assert.Equal("Placed", result.Value.Status);
        Assert.Equal(360_000m, result.Value.PayableTotal); // 400,000 − 10%
    }

    [Fact]
    public async Task گردش_کامل_سفارش_با_موارد_استفاده_کار_می‌کند()
    {
        var orderId = await PlaceOrderAsync();

        Assert.True((await new ConfirmOrderHandler(_repository, _unitOfWork).HandleAsync(new ConfirmOrderCommand(orderId))).IsSuccess);
        Assert.True((await new ShipOrderHandler(_repository, _unitOfWork).HandleAsync(new ShipOrderCommand(orderId))).IsSuccess);
        Assert.True((await new DeliverOrderHandler(_repository, _unitOfWork).HandleAsync(new DeliverOrderCommand(orderId))).IsSuccess);

        var dto = await new GetOrderHandler(_readModel).HandleAsync(new GetOrderQuery(orderId));
        Assert.Equal("Delivered", dto.Value.Status);
    }

    [Fact]
    public async Task ارسال_سفارش_تأییدنشده_تعارض_می‌دهد()
    {
        var orderId = await PlaceOrderAsync();

        var result = await new ShipOrderHandler(_repository, _unitOfWork).HandleAsync(new ShipOrderCommand(orderId));

        Assert.True(result.IsFailure);
        Assert.Equal(ErrorType.Conflict, result.Error.Type);
    }

    [Fact]
    public async Task لغو_سفارش_دلیل_را_ثبت_می‌کند()
    {
        var orderId = await PlaceOrderAsync();

        var cancel = await new CancelOrderHandler(_repository, _unitOfWork, _clock)
            .HandleAsync(new CancelOrderCommand(orderId, "انصراف مشتری"));
        var dto = await new GetOrderHandler(_readModel).HandleAsync(new GetOrderQuery(orderId));

        Assert.True(cancel.IsSuccess);
        Assert.Equal("Cancelled", dto.Value.Status);
        Assert.Equal("انصراف مشتری", dto.Value.CancellationReason);
    }

    [Fact]
    public async Task تغییر_مقدار_و_حذف_قلم_کار_می‌کند()
    {
        var orderId = await CreateDraftOrderAsync();
        await AddLineHandler().HandleAsync(new AddOrderLineCommand(orderId, ProductId, 1));

        var changed = await new ChangeOrderLineQuantityHandler(_repository, _discountPolicy, _unitOfWork, _clock)
            .HandleAsync(new ChangeOrderLineQuantityCommand(orderId, ProductId, 3));
        Assert.Equal(1_200_000m, changed.Value.Total);

        var removed = await new RemoveOrderLineHandler(_repository, _discountPolicy, _unitOfWork, _clock)
            .HandleAsync(new RemoveOrderLineCommand(orderId, ProductId));
        Assert.True(removed.IsSuccess);

        var dto = await new GetOrderHandler(_readModel).HandleAsync(new GetOrderQuery(orderId));
        Assert.Empty(dto.Value.Lines);
        Assert.Equal(0m, dto.Value.Total);
    }

    [Fact]
    public async Task فهرست_سفارش‌های_مشتری_فقط_سفارش‌های_خودش_را_برمی‌گرداند()
    {
        var customerId = Guid.NewGuid();
        await CreateOrderHandler().HandleAsync(new CreateOrderCommand(customerId, "IRR"));
        await CreateOrderHandler().HandleAsync(new CreateOrderCommand(Guid.NewGuid(), "IRR"));

        var result = await new GetCustomerOrdersHandler(_readModel)
            .HandleAsync(new GetCustomerOrdersQuery(customerId));

        Assert.Single(result.Value);
    }

    private async Task<Guid> PlaceOrderAsync()
    {
        var orderId = await CreateDraftOrderAsync();
        await AddLineHandler().HandleAsync(new AddOrderLineCommand(orderId, ProductId, 1));
        await PlaceHandler().HandleAsync(new PlaceOrderCommand(
            orderId, "تهران", "تهران", "خیابان ولیعصر", "1234567890", "سمیرا", "09121234567"));
        return orderId;
    }
}
