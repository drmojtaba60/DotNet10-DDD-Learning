using AftabShop.Domain.Ordering;
using AftabShop.Domain.Ordering.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AftabShop.Infrastructure.Persistence.Configurations;

/// <summary>نگاشت Aggregate سفارش به جداول رابطه‌ای.</summary>
public sealed class OrderConfiguration : IEntityTypeConfiguration<Order>
{
    public void Configure(EntityTypeBuilder<Order> builder)
    {
        builder.ToTable("Orders");
        builder.HasKey(order => order.Id);

        // ---- شناسه‌ها و مقادیر تک‌ستونی: «مبدل مقدار» (Value Converter) ----
        builder.Property(order => order.Id)
            .HasConversion(id => id.Value, value => OrderId.From(value))
            .ValueGeneratedNever();

        builder.Property(order => order.Number)
            .HasConversion(number => number.Value, value => OrderNumber.Create(value))
            .HasMaxLength(32)
            .IsRequired();

        builder.HasIndex(order => order.Number).IsUnique();

        builder.Property(order => order.CustomerId)
            .HasConversion(id => id.Value, value => CustomerId.From(value))
            .IsRequired();

        builder.HasIndex(order => order.CustomerId);

        builder.Property(order => order.Currency)
            .HasConversion(currency => currency.Code, code => Currency.FromCode(code))
            .HasMaxLength(3)
            .IsRequired();

        builder.Property(order => order.Status)
            .HasConversion<string>()
            .HasMaxLength(24)
            .IsRequired();

        builder.Property(order => order.CancellationReason).HasMaxLength(500);

        // نکته‌ی عملی مهم: SQLite از ORDER BY روی DateTimeOffset پشتیبانی نمی‌کند
        // (چون فرمت ذخیره‌سازی‌اش رشته‌ای است و مقایسه‌ی درست ندارد).
        // راه‌حل استاندارد: تبدیل به Ticks (عدد صحیح) که هم مرتب‌شدنی است و هم دقیق.
        builder.Property(order => order.CreatedAt)
            .HasConversion(
                value => value.UtcTicks,
                ticks => new DateTimeOffset(ticks, TimeSpan.Zero))
            .IsRequired();

        builder.Property(order => order.PlacedAt)
            .HasConversion(
                value => value.HasValue ? value.Value.UtcTicks : (long?)null,
                ticks => ticks.HasValue ? new DateTimeOffset(ticks.Value, TimeSpan.Zero) : (DateTimeOffset?)null);

        // ---- اشیاء ارزشی چندفیلدی: «نوع تحت مالکیت» (Owned Type) ----
        // ستون‌ها در همان جدول سفارش قرار می‌گیرند (Table Splitting) و ستون‌های اضافی ایجاد نمی‌شود.
        builder.OwnsOne(order => order.Discount, money =>
        {
            money.Property(m => m.Amount).HasColumnName("DiscountAmount").IsRequired();
            money.Property(m => m.Currency)
                .HasColumnName("DiscountCurrency")
                .HasConversion(currency => currency.Code, code => Currency.FromCode(code))
                .HasMaxLength(3)
                .IsRequired();
        });

        builder.OwnsOne(order => order.ShippingAddress, address =>
        {
            address.Property(a => a.Province).HasColumnName("ShipProvince").HasMaxLength(100);
            address.Property(a => a.City).HasColumnName("ShipCity").HasMaxLength(100);
            address.Property(a => a.Street).HasColumnName("ShipStreet").HasMaxLength(400);
            address.Property(a => a.PostalCode).HasColumnName("ShipPostalCode").HasMaxLength(10);
            address.Property(a => a.ReceiverName).HasColumnName("ShipReceiverName").HasMaxLength(150);
            address.Property(a => a.PhoneNumber).HasColumnName("ShipPhoneNumber").HasMaxLength(11);
        });

        // ---- اقلام: موجودیت‌های درون Aggregate ----
        // نکته‌ی کلیدی: ناوبری «فقط خواندنی» است و EF باید از طریق فیلد پشتیبان (_lines) کار کند.
        builder.HasMany(order => order.Lines)
            .WithOne()
            .HasForeignKey("OrderId")
            .IsRequired()
            .OnDelete(DeleteBehavior.Cascade);

        builder.Navigation(order => order.Lines)
            .UsePropertyAccessMode(PropertyAccessMode.Field)
            .HasField("_lines");

        // ---- خصوصیات محاسبه‌شده و رویدادها: هرگز ستون نمی‌شوند ----
        builder.Ignore(order => order.Total);
        builder.Ignore(order => order.PayableTotal);
        builder.Ignore(order => order.TotalItems);
        builder.Ignore(order => order.DomainEvents);
    }
}

/// <summary>نگاشت موجودیت درون‌Aggregate: قلم سفارش.</summary>
public sealed class OrderLineConfiguration : IEntityTypeConfiguration<OrderLine>
{
    public void Configure(EntityTypeBuilder<OrderLine> builder)
    {
        builder.ToTable("OrderLines");
        builder.HasKey(line => line.Id);

        builder.Property(line => line.Id)
            .HasConversion(id => id.Value, value => OrderLineId.From(value))
            .ValueGeneratedNever();

        builder.OwnsOne(line => line.Product, product =>
        {
            product.Property(p => p.ProductId).HasColumnName("ProductId").IsRequired();
            product.Property(p => p.Sku)
                .HasColumnName("ProductSku")
                .HasConversion(sku => sku.Value, value => Sku.Create(value))
                .HasMaxLength(20)
                .IsRequired();
            product.Property(p => p.Name).HasColumnName("ProductName").HasMaxLength(300).IsRequired();
        });

        builder.OwnsOne(line => line.UnitPrice, money =>
        {
            money.Property(m => m.Amount).HasColumnName("UnitPriceAmount").IsRequired();
            money.Property(m => m.Currency)
                .HasColumnName("UnitPriceCurrency")
                .HasConversion(currency => currency.Code, code => Currency.FromCode(code))
                .HasMaxLength(3)
                .IsRequired();
        });

        builder.Property(line => line.Quantity)
            .HasConversion(quantity => quantity.Value, value => Quantity.Create(value))
            .IsRequired();

        builder.Ignore(line => line.LineTotal);
    }
}

/// <summary>نگاشت مدل‌های ماندگاری کمکی.</summary>
public sealed class ProductRecordConfiguration : IEntityTypeConfiguration<Models.ProductRecord>
{
    public void Configure(EntityTypeBuilder<Models.ProductRecord> builder)
    {
        builder.ToTable("Products");
        builder.HasKey(product => product.Id);
        builder.Property(product => product.Sku).HasMaxLength(20).IsRequired();
        builder.HasIndex(product => product.Sku).IsUnique();
        builder.Property(product => product.Name).HasMaxLength(300).IsRequired();
        builder.Property(product => product.PriceAmount).HasColumnType("TEXT");
        builder.Property(product => product.PriceCurrency).HasMaxLength(3).IsRequired();
    }
}

public sealed class OrderNumberSequenceConfiguration : IEntityTypeConfiguration<Models.OrderNumberSequence>
{
    public void Configure(EntityTypeBuilder<Models.OrderNumberSequence> builder)
    {
        builder.ToTable("OrderNumberSequences");
        builder.HasKey(sequence => sequence.Date);
        builder.Property(sequence => sequence.Date).HasMaxLength(10);
    }
}
