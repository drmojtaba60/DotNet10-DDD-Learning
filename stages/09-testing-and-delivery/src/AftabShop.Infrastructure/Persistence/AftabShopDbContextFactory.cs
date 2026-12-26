using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace AftabShop.Infrastructure.Persistence;

/// <summary>
/// کارخانه‌ی زمان طراحی (Design-Time) برای ابزار <c>dotnet ef</c>.
/// بدون این کلاس، ابزار مهاجرت نمی‌داند DbContext را چگونه بسازد.
/// </summary>
public sealed class AftabShopDbContextFactory : IDesignTimeDbContextFactory<AftabShopDbContext>
{
    public AftabShopDbContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<AftabShopDbContext>()
            .UseSqlite("Data Source=aftabshop-design.db")
            .Options;

        return new AftabShopDbContext(options);
    }
}
