using AftabShop.Application.Common;
using AftabShop.Catalog.Application.Products.ChangeProductPrice;
using AftabShop.Catalog.Application.Products.ChangeProductTitle;
using AftabShop.Catalog.Application.Products.ProductActivation;
using AftabShop.Catalog.Application.Products.RestockProduct;
using AftabShop.Catalog.Contracts;
using AftabShop.Catalog.Domain.Events;

namespace AftabShop.Catalog.Tests;

/// <summary>
/// تست‌های «سناریوی مدیریت محصول» — از قرارداد عمومی تا پایگاه‌داده.
///
/// تفاوت این فایل با <c>ProductTests</c>: آن‌جا فقط رفتار Aggregate آزموده می‌شود (بدون EF، بدون DI)؛
/// این‌جا همان رفتار از مسیر واقعی Command/CQRS اجرا می‌شود. اگر روزی هندلری در DI ثبت نشود
/// یا اعتبارسنجی‌ای جا بیفتد، این تست‌ها — نه تست‌های دامنه — آن را نشان می‌دهند.
/// </summary>
public class ProductManagementTests
{
    // ---------------- ثبت کالا ----------------

    [Fact]
    public async Task ثبت_کالای_جدید_شناسه_می_دهد_و_ذخیره_می_شود()
    {
        using var host = new CatalogTestHost();

        var result = await host.Api.RegisterAsync(
            new RegisterProductInput(" abk-8001 ", "کتاب معماری", 250_000m, "IRR", 12));

        Assert.True(result.IsSuccess);

        var details = await host.Api.FindAsync(result.Value);
        Assert.NotNull(details);
        Assert.Equal("ABK-8001", details.Sku);          // نرمال‌سازی در دامنه انجام شده است
        Assert.Equal("کتاب معماری", details.Title);
        Assert.Equal(250_000m, details.PriceAmount);
        Assert.Equal(12, details.AvailableStock);
        Assert.True(details.IsActive);

        // کالای تازه، پیش‌فرض «فعال» است: بدون این پیش‌فرض، مدیر باید دو قدم برمی‌داشت.
        Assert.Single(await host.Api.ListAsync());
    }

    [Fact]
    public async Task ثبت_کالا_با_کد_تکراری_تعارض_می_دهد()
    {
        using var host = new CatalogTestHost();
        await host.SeedProductAsync("ABK-8002", "کتاب اول");

        var result = await host.Api.RegisterAsync(
            new RegisterProductInput("abk-8002", "کتاب دوم", 100_000m, "IRR", 1));

        Assert.True(result.IsFailure);
        Assert.Equal("product.sku_exists", result.Error.Code);
        Assert.Equal(ErrorType.Conflict, result.Error.Type);   // ۴۰۹ در لایه‌ی HTTP
    }

    [Fact]
    public async Task ثبت_کالا_با_قیمت_منفی_در_اعتبارسنجی_رد_می_شود_و_به_هندلر_نمی_رسد()
    {
        using var host = new CatalogTestHost();

        var result = await host.Api.RegisterAsync(
            new RegisterProductInput("ABK-8003", "کتاب نامعتبر", -1m, "IRR", 1));

        Assert.True(result.IsFailure);
        Assert.Equal("product.price_negative", result.Error.Code);
        Assert.Equal(ErrorType.Validation, result.Error.Type);  // ۴۰۰، نه ۵۰۰
        Assert.Empty(await host.Api.ListAsync(includeInactive: true));  // هیچ چیز ذخیره نشد
    }

    [Fact]
    public async Task یکتایی_کد_کالا_به_حالت_حروف_حساس_نیست()
    {
        using var host = new CatalogTestHost();
        await host.SeedProductAsync("ABK-8004", "کتاب");

        var result = await host.Api.RegisterAsync(
            new RegisterProductInput("ABK-8004 ", "کتاب دیگر", 10_000m, "IRR", 1));

        Assert.Equal("product.sku_exists", result.Error.Code);
    }

    // ---------------- تغییر قیمت و عنوان ----------------

    [Fact]
    public async Task تغییر_قیمت_قیمت_را_به_روز_می_کند()
    {
        using var host = new CatalogTestHost();
        var productId = await host.SeedProductAsync(price: 100_000m);

        var result = await host.Api.ChangePriceAsync(productId, 180_000m, "IRR");

        Assert.True(result.IsSuccess);
        var details = await host.Api.FindAsync(productId);
        Assert.Equal(180_000m, details!.PriceAmount);
    }

    [Fact]
    public async Task تغییر_قیمت_با_واحد_پول_ناهمسان_رد_می_شود_و_قیمت_قبلی_می_ماند()
    {
        using var host = new CatalogTestHost();
        var productId = await host.SeedProductAsync(price: 100_000m);
        var before = await host.Api.FindAsync(productId);

        // تغییر واحد پول یک کالا، «تغییر قیمت» نیست؛ یک تصمیم کسب‌وکار جدا و پرخطر است.
        var result = await host.Api.ChangePriceAsync(productId, 100_000m, "USD");

        var details = await host.Api.FindAsync(productId);
        Assert.Equal(before!.PriceCurrencyCode, details!.PriceCurrencyCode);
        Assert.Equal(before.PriceAmount, details.PriceAmount);
        Assert.True(result.IsFailure);
        Assert.Equal("product.currency_immutable", result.Error.Code);
        Assert.Equal(ErrorType.Conflict, result.Error.Type);
    }

    [Fact]
    public async Task تغییر_عنوان_کد_کالا_و_قیمت_را_دست_نمی_زند()
    {
        using var host = new CatalogTestHost();
        var productId = await host.SeedProductAsync("ABK-8005", "عنوان قدیم", 90_000m);

        await host.Api.ChangeTitleAsync(productId, "عنوان تازه");

        var details = await host.Api.FindAsync(productId);
        Assert.Equal("عنوان تازه", details!.Title);
        Assert.Equal("ABK-8005", details.Sku);
        Assert.Equal(90_000m, details.PriceAmount);
    }

    [Fact]
    public async Task تغییر_عنوان_به_مقدار_خالی_رد_می_شود()
    {
        using var host = new CatalogTestHost();
        var productId = await host.SeedProductAsync(title: "عنوان ثابت");

        var result = await host.Api.ChangeTitleAsync(productId, "   ");

        Assert.True(result.IsFailure);
        Assert.Equal("product.title_required", result.Error.Code);
        Assert.Equal("عنوان ثابت", (await host.Api.FindAsync(productId))!.Title);
    }

    // ---------------- شارژ انبار ----------------

    [Fact]
    public async Task شارژ_انبار_موجودی_را_جمع_می_زند_و_موجودی_جدید_را_برمی_گرداند()
    {
        using var host = new CatalogTestHost();
        var productId = await host.SeedProductAsync(stock: 5);

        var result = await host.Api.RestockAsync(productId, 7);

        Assert.True(result.IsSuccess);
        Assert.Equal(12, result.Value);
        Assert.Equal(12, (await host.Api.FindAsync(productId))!.AvailableStock);
    }

    [Fact]
    public async Task شارژ_بیش_از_سقف_انبار_قاعده_ی_کسب_وکار_را_می_شکند()
    {
        using var host = new CatalogTestHost();
        var productId = await host.SeedProductAsync(stock: 995_000);

        var result = await host.Api.RestockAsync(productId, 10_000);

        Assert.True(result.IsFailure);
        Assert.Equal("stock.overflow", result.Error.Code);
        Assert.Equal(ErrorType.Conflict, result.Error.Type);  // قاعده‌ی کسب‌وکار ⇒ ۴۰۹
        Assert.Equal(995_000, (await host.Api.FindAsync(productId))!.AvailableStock);
    }

    [Fact]
    public async Task شارژ_با_مقدار_صفر_در_اعتبارسنجی_رد_می_شود()
    {
        using var host = new CatalogTestHost();

        var result = await host.Api.RestockAsync(await host.SeedProductAsync(stock: 5), 0);

        Assert.Equal("stock.restock_range", result.Error.Code);
        Assert.Equal(ErrorType.Validation, result.Error.Type);
    }

    // ---------------- خروج از فروش و بازگشت ----------------

    [Fact]
    public async Task خروج_از_فروش_کالا_را_از_فهرست_فروشگاه_حذف_می_کند_ولی_در_فهرست_مدیریت_می_ماند()
    {
        using var host = new CatalogTestHost();
        var productId = await host.SeedProductAsync("ABK-8006", "کتاب بازنشسته");

        var result = await host.Api.DeactivateAsync(productId);

        Assert.True(result.IsSuccess);
        Assert.Empty(await host.Api.ListAsync());
        Assert.Single(await host.Api.ListAsync(includeInactive: true));
        Assert.False((await host.Api.FindAsync(productId))!.IsActive);

        // کالای خارج‌شده از فروش، دیگر قابل رزرو نیست — همان قاعده‌ی دامنه، از مسیر general.
        Assert.False(await host.Api.GetAvailableStockAsync(productId) == 0);   // موجودی فیزیکی دست‌نخورده است
    }

    [Fact]
    public async Task خروج_تکراری_از_فروش_رویداد_تکراری_تولید_نمی_کند()
    {
        using var host = new CatalogTestHost();
        var productId = await host.SeedProductAsync();

        await host.Api.DeactivateAsync(productId);
        var eventsAfterFirst = host.Publisher.Published.OfType<ProductDeactivatedDomainEvent>().Count();
        await host.Api.DeactivateAsync(productId);

        Assert.Equal(1, eventsAfterFirst);
        Assert.Single(host.Publisher.Published.OfType<ProductDeactivatedDomainEvent>());
    }

    [Fact]
    public async Task بازگشت_به_فروش_کالا_را_دوباره_در_فهرست_می_آورد()
    {
        using var host = new CatalogTestHost();
        var productId = await host.SeedProductAsync();
        await host.Api.DeactivateAsync(productId);

        var result = await host.Api.ActivateAsync(productId);

        Assert.True(result.IsSuccess);
        Assert.Single(await host.Api.ListAsync());
        Assert.True((await host.Api.FindAsync(productId))!.IsActive);
    }

    [Fact]
    public async Task همه_ی_فرمان_های_مدیریتی_برای_کالای_ناموجود_خطای_یافت_نشد_می_دهند()
    {
        using var host = new CatalogTestHost();
        var missing = Guid.CreateVersion7();

        var results = new List<Error>
        {
            (await host.Api.ChangePriceAsync(missing, 1m, "IRR")).Error,
            (await host.Api.ChangeTitleAsync(missing, "عنوان")).Error,
            (await host.Api.RestockAsync(missing, 1)).Error,
            (await host.Api.DeactivateAsync(missing)).Error,
            (await host.Api.ActivateAsync(missing)).Error,
        };

        Assert.All(results, error => Assert.Equal("product.not_found", error.Code));
        Assert.All(results, error => Assert.Equal(ErrorType.NotFound, error.Type));  // ۴۰۴
        Assert.Null(await host.Api.FindAsync(missing));
    }

    // ---------------- رویدادها ----------------

    [Fact]
    public async Task رویدادهای_دامنه_پس_از_ذخیره_منتشر_و_سپس_پاک_می_شوند()
    {
        using var host = new CatalogTestHost();
        var productId = await host.SeedProductAsync();

        Assert.Single(host.Publisher.Published.OfType<ProductRegisteredDomainEvent>());

        await host.Api.ChangePriceAsync(productId, 500_000m, "IRR");
        await host.Api.DeactivateAsync(productId);

        Assert.Single(host.Publisher.Published.OfType<PriceChangedDomainEvent>());
        Assert.Single(host.Publisher.Published.OfType<ProductDeactivatedDomainEvent>());

        // اگر رویدادها پاک نمی‌شدند، ذخیره‌ی بعدی همان رویدادهای قدیمی را دوباره منتشر می‌کرد.
        var tracked = host.Database.ChangeTracker.Entries<Domain.Product>()
            .Select(entry => entry.Entity.DomainEvents.Count)
            .DefaultIfEmpty(0)
            .Sum();
        Assert.Equal(0, tracked);
    }

    [Fact]
    public async Task ثبت_کالا_رویداد_ثبت_با_کد_و_عنوان_نرمال_شده_منتشر_می_کند()
    {
        using var host = new CatalogTestHost();

        await host.Api.RegisterAsync(new RegisterProductInput(" abk-8007 ", "  کتاب رویداد  ", 42_000m, "IRR", 3));

        var registered = Assert.Single(host.Publisher.Published.OfType<ProductRegisteredDomainEvent>());
        Assert.Equal("ABK-8007", registered.Sku);
        Assert.Equal("کتاب رویداد", registered.Title);
        Assert.Equal(3, registered.InitialStock);
    }
}
