using AftabShop.Application.Common;
using AftabShop.Application.Cqrs;
using AftabShop.Catalog.Application.Products.ChangeProductPrice;
using AftabShop.Catalog.Application.Products.ChangeProductTitle;
using AftabShop.Catalog.Application.Products.RegisterProduct;
using AftabShop.Catalog.Application.Products.RestockProduct;

namespace AftabShop.Catalog.Application.Products;

/// <summary>
/// اعتبارسنجی «شکل ورودی» برای فرمان‌های مدیریت کاتالوگ.
/// مرز دقیق (درس مرحله ۰۶): این‌جا فقط چیزهایی بررسی می‌شود که «هرگز معتبر نیستند».
/// قواعد وابسته به وضعیت (مثل یکتایی کد کالا یا سقف موجودی) جایشان دامنه و use case است.
/// </summary>
public sealed class RegisterProductCommandValidator : IRequestValidator<RegisterProductCommand>
{
    public IEnumerable<Error> Validate(RegisterProductCommand request)
    {
        if (string.IsNullOrWhiteSpace(request.Sku))
            yield return Error.Validation("product.sku_required", "کد کالا الزامی است.");
        else if (request.Sku.Trim().Length > 20)
            yield return Error.Validation("product.sku_too_long", "کد کالا حداکثر ۲۰ نویسه است.");

        if (string.IsNullOrWhiteSpace(request.Title))
            yield return Error.Validation("product.title_required", "عنوان کالا الزامی است.");
        else if (request.Title.Trim().Length > 300)
            yield return Error.Validation("product.title_too_long", "عنوان کالا حداکثر ۳۰۰ نویسه است.");

        if (request.PriceAmount < 0)
            yield return Error.Validation("product.price_negative", "قیمت نمی‌تواند منفی باشد.");

        if (string.IsNullOrWhiteSpace(request.CurrencyCode) || request.CurrencyCode.Trim().Length != 3)
            yield return Error.Validation("product.currency_invalid", "کد واحد پول باید سه‌حرفی باشد (مثل IRR).");

        if (request.InitialStock is < 0 or > 1_000_000)
            yield return Error.Validation("product.stock_range", "موجودی اولیه باید بین ۰ و ۱٬۰۰۰٬۰۰۰ باشد.");
    }
}

public sealed class ChangeProductPriceCommandValidator : IRequestValidator<ChangeProductPriceCommand>
{
    public IEnumerable<Error> Validate(ChangeProductPriceCommand request)
    {
        if (request.ProductId == Guid.Empty)
            yield return Error.Validation("product.id_required", "شناسه‌ی کالا الزامی است.");

        if (request.Amount < 0)
            yield return Error.Validation("product.price_negative", "قیمت نمی‌تواند منفی باشد.");
    }
}

public sealed class ChangeProductTitleCommandValidator : IRequestValidator<ChangeProductTitleCommand>
{
    public IEnumerable<Error> Validate(ChangeProductTitleCommand request)
    {
        if (string.IsNullOrWhiteSpace(request.Title))
            yield return Error.Validation("product.title_required", "عنوان کالا الزامی است.");
    }
}

public sealed class RestockProductCommandValidator : IRequestValidator<RestockProductCommand>
{
    public IEnumerable<Error> Validate(RestockProductCommand request)
    {
        if (request.Quantity is < 1 or > 10_000)
            yield return Error.Validation("stock.restock_range", "مقدار شارژ انبار باید بین ۱ و ۱۰٬۰۰۰ باشد.");
    }
}
