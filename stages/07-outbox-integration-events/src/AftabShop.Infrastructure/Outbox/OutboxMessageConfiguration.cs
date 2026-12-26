using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AftabShop.Infrastructure.Outbox;

public sealed class OutboxMessageConfiguration : IEntityTypeConfiguration<OutboxMessage>
{
    public void Configure(EntityTypeBuilder<OutboxMessage> builder)
    {
        builder.ToTable("OutboxMessages");
        builder.HasKey(message => message.Id);
        builder.Property(message => message.Type).HasMaxLength(300).IsRequired();
        builder.Property(message => message.Payload).IsRequired();
        builder.Property(message => message.Error).HasMaxLength(500);

        builder.Property(message => message.OccurredOn)
            .HasConversion(value => value.UtcTicks, ticks => new DateTimeOffset(ticks, TimeSpan.Zero))
            .IsRequired();

        builder.Property(message => message.ProcessedOn)
            .HasConversion(
                value => value.HasValue ? value.Value.UtcTicks : (long?)null,
                ticks => ticks.HasValue ? new DateTimeOffset(ticks.Value, TimeSpan.Zero) : null);

        // ایندکس ترکیبی: پردازشگر تنها «پردازش‌نشده‌ها به ترتیب زمان» را می‌خواند.
        builder.HasIndex(message => new { message.ProcessedOn, message.OccurredOn });
    }
}
