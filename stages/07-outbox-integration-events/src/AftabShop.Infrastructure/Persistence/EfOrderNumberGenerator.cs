using AftabShop.Domain.Ordering.Services;
using AftabShop.Domain.Ordering.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace AftabShop.Infrastructure.Persistence;

/// <summary>
/// تولید شماره‌ی سفارش با شمارنده‌ی روزانه‌ی **اتمیک** در دیتابیس.
///
/// چرا SQL خام؟ چون الگوی «خواندن شمارنده + یک افزودن + نوشتن» (Read-Modify-Write) تحت هم‌زمانی
/// شماره‌ی تکراری تولید می‌کند. راه‌حل درست، یک UPSERT اتمیک است:
/// <code>
/// INSERT INTO OrderNumberSequences (Date, LastNumber) VALUES ($date, 1)
/// ON CONFLICT(Date) DO UPDATE SET LastNumber = LastNumber + 1
/// RETURNING LastNumber;
/// </code>
/// این کوئری در SQLite یک دستور است و هر دو حالت «اولین سفارش روز» و «سفارش‌های بعدی» را پوشش می‌دهد.
/// در SQL Server معادل آن <c>MERGE ... OUTPUT</c> یا یک Sequence است.
/// </summary>
public sealed class EfOrderNumberGenerator(AftabShopDbContext dbContext) : IOrderNumberGenerator
{
    private const string UpsertCommand = """
        INSERT INTO OrderNumberSequences (Date, LastNumber)
        VALUES ($date, 1)
        ON CONFLICT(Date) DO UPDATE SET LastNumber = LastNumber + 1
        RETURNING LastNumber;
        """;

    public async Task<OrderNumber> NextAsync(DateOnly today, CancellationToken cancellationToken = default)
    {
        var connection = dbContext.Database.GetDbConnection();
        if (connection.State != System.Data.ConnectionState.Open)
            await connection.OpenAsync(cancellationToken);

        await using var command = connection.CreateCommand();
        command.CommandText = UpsertCommand;
        command.Transaction = (Microsoft.Data.Sqlite.SqliteTransaction?)dbContext.Database.CurrentTransaction?.GetDbTransaction();

        var dateParameter = command.CreateParameter();
        dateParameter.ParameterName = "$date";
        dateParameter.Value = today.ToString("yyyy-MM-dd");
        command.Parameters.Add(dateParameter);

        var result = await command.ExecuteScalarAsync(cancellationToken);
        var sequence = Convert.ToInt32(result, System.Globalization.CultureInfo.InvariantCulture);

        return OrderNumber.Generate(today, sequence);
    }
}
