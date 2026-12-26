using AftabShop.Application.Common;
using AftabShop.Application.Cqrs;
using AftabShop.Application.Ordering.Orders.AddOrderLine;
using AftabShop.Application.Ordering.Orders.CreateOrder;
using AftabShop.Application.Ordering.Orders.Queries;
using AftabShop.Application.Ordering.Orders.Validators;
using Microsoft.Extensions.DependencyInjection;

namespace AftabShop.Application.Tests;

/// <summary>
/// تست‌های «ستون فقرات» لایه‌ی اپلیکیشن: Dispatcher و رفتارهای خط لوله.
/// این‌ها با یک ServiceProvider واقعی تست می‌شوند، چون بخشی از ارزششان در «ترکیب با DI» است.
/// </summary>
public class SenderAndBehaviorTests
{
    private sealed record PingQuery(string Message) : IQuery<Result<string>>;

    private sealed class PingHandler : IQueryHandler<PingQuery, Result<string>>
    {
        public int Calls { get; private set; }

        public Task<Result<string>> HandleAsync(PingQuery query, CancellationToken cancellationToken = default)
        {
            Calls++;
            return Task.FromResult(Result.Success(query.Message));
        }
    }

    [Fact]
    public async Task فرستنده_هندلر_درست_را_پیدا_و_اجرا_می‌کند()
    {
        var handler = new PingHandler();
        await using var provider = new ServiceCollection()
            .AddSingleton<IRequestHandler<PingQuery, Result<string>>>(handler)
            .AddScoped<ISender, Sender>()
            .BuildServiceProvider();

        var sender = provider.GetRequiredService<ISender>();
        var result = await sender.SendAsync(new PingQuery("سلام"));

        Assert.True(result.IsSuccess);
        Assert.Equal("سلام", result.Value);
        Assert.Equal(1, handler.Calls);
    }

    [Fact]
    public async Task اگر_هندلری_ثبت_نشده_باشد_خطای_روشن_می_دهد()
    {
        await using var provider = new ServiceCollection().AddScoped<ISender, Sender>().BuildServiceProvider();
        var sender = provider.GetRequiredService<ISender>();

        var exception = await Assert.ThrowsAsync<InvalidOperationException>(
            () => sender.SendAsync(new PingQuery("سلام")));

        Assert.Contains("PingQuery", exception.Message);
    }

    [Fact]
    public async Task رفتار_اعتبارسنجی_پیش_از_هندلر_اجرا_می_شود_و_در_خطا_هندلر_صدا_زده_نمی_شود()
    {
        var handlerInvoked = false;

        var services = new ServiceCollection();
        services.AddSingleton<IRequestHandler<CreateOrderCommand, Result<CreateOrderResult>>>(
            new DelegateHandler(_ => handlerInvoked = true));
        services.AddSingleton<IRequestValidator<CreateOrderCommand>, CreateOrderCommandValidator>();
        services.AddScoped<ISender, Sender>();
        services.AddScoped(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));

        await using var provider = services.BuildServiceProvider();
        var sender = provider.GetRequiredService<ISender>();

        // شناسه‌ی مشتری خالی ⇒ اعتبارسنجی باید جلوی اجرا را بگیرد
        var result = await sender.SendAsync(new CreateOrderCommand(Guid.Empty, "IRR"));

        Assert.True(result.IsFailure);
        Assert.Equal("customer_id.empty", result.Error.Code);
        Assert.Equal(ErrorType.Validation, result.Error.Type);
        Assert.False(handlerInvoked);
    }

    [Fact]
    public async Task رفتار_اعتبارسنجی_برای_درخواست_معتبر_اجازه_ی_عبور_می_دهد()
    {
        var services = new ServiceCollection();
        services.AddSingleton<IRequestHandler<AddOrderLineCommand, Result<AddOrderLineResult>>>(
            new AddLineDelegateHandler());
        services.AddSingleton<IRequestValidator<AddOrderLineCommand>, AddOrderLineCommandValidator>();
        services.AddScoped<ISender, Sender>();
        services.AddScoped(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));

        await using var provider = services.BuildServiceProvider();
        var sender = provider.GetRequiredService<ISender>();

        var result = await sender.SendAsync(new AddOrderLineCommand(Guid.NewGuid(), Guid.NewGuid(), 2));

        Assert.True(result.IsSuccess);
        Assert.Equal(2, result.Value.Quantity);
    }

    [Fact]
    public async Task مقدار_غیرمجاز_توسط_اعتبارسنج_رد_می_شود()
    {
        var services = new ServiceCollection();
        services.AddSingleton<IRequestHandler<AddOrderLineCommand, Result<AddOrderLineResult>>>(
            new AddLineDelegateHandler());
        services.AddSingleton<IRequestValidator<AddOrderLineCommand>, AddOrderLineCommandValidator>();
        services.AddScoped<ISender, Sender>();
        services.AddScoped(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));

        await using var provider = services.BuildServiceProvider();
        var sender = provider.GetRequiredService<ISender>();

        var result = await sender.SendAsync(new AddOrderLineCommand(Guid.NewGuid(), Guid.NewGuid(), 0));

        Assert.Equal("quantity.range", result.Error.Code);
    }

    private sealed class DelegateHandler(Action<CreateOrderCommand> onHandle)
        : IRequestHandler<CreateOrderCommand, Result<CreateOrderResult>>
    {
        public Task<Result<CreateOrderResult>> HandleAsync(CreateOrderCommand request, CancellationToken cancellationToken = default)
        {
            onHandle(request);
            return Task.FromResult(Result.Success(new CreateOrderResult(Guid.NewGuid(), "ORD-20261226-0001")));
        }
    }

    private sealed class AddLineDelegateHandler : IRequestHandler<AddOrderLineCommand, Result<AddOrderLineResult>>
    {
        public Task<Result<AddOrderLineResult>> HandleAsync(AddOrderLineCommand request, CancellationToken cancellationToken = default)
            => Task.FromResult(Result.Success(new AddOrderLineResult(400_000m, request.Quantity, 400_000m, 0m, 400_000m)));
    }
}
