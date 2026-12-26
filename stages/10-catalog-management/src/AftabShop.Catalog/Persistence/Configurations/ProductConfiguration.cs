using AftabShop.Catalog.Domain;
using AftabShop.Catalog.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AftabShop.Catalog.Persistence.Configurations;

public sealed class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.ToTable("Products");
        builder.HasKey(product => product.Id);

        builder.Property(product => product.Id)
            .HasConversion(id => id.Value, value => ProductId.From(value))
            .ValueGeneratedNever();

        builder.Property(product => product.Sku).HasMaxLength(20).IsRequired();
        builder.HasIndex(product => product.Sku).IsUnique();
        builder.Property(product => product.Title).HasMaxLength(300).IsRequired();
        builder.Property(product => product.AvailableStock).IsRequired();
        builder.Property(product => product.IsActive).IsRequired();

        builder.OwnsOne(product => product.Price, price =>
        {
            price.Property(p => p.Amount).HasColumnName("PriceAmount").IsRequired();
            price.Property(p => p.CurrencyCode).HasColumnName("PriceCurrency").HasMaxLength(3).IsRequired();
        });

        builder.Ignore(product => product.DomainEvents);
    }
}

public sealed class ProcessedIntegrationEventConfiguration : IEntityTypeConfiguration<ProcessedIntegrationEvent>
{
    public void Configure(EntityTypeBuilder<ProcessedIntegrationEvent> builder)
    {
        builder.ToTable("ProcessedIntegrationEvents");
        builder.HasKey(processed => processed.EventId);
        builder.Property(processed => processed.EventName).HasMaxLength(300).IsRequired();
        builder.Property(processed => processed.ProcessedOn)
            .HasConversion(value => value.UtcTicks, ticks => new DateTimeOffset(ticks, TimeSpan.Zero));
    }
}
