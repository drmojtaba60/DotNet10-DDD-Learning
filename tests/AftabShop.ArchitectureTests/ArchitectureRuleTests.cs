using System.Reflection;

namespace AftabShop.ArchitectureTests;

/// <summary>
/// «تست معماری»: قواعدی که هیچ کامپایلری نمی‌گیرد اما نابودی مرزها را زودتر از تولید نشان می‌دهد.
/// چرا بدون NetArchTest؟ چون همان قاعده‌ها با Reflection و ۱۵۰ خط خوانا نوشته می‌شوند و
/// وابستگی اضافه‌ای تحمیل نمی‌کنند. (NetArchTest برای پروژه‌های بزرگ‌تر گزینه‌ی خوبی است.)
///
/// این تست‌ها همان «قانون وابستگی» را تضمین می‌کنند که در README گفتیم:
///     SharedKernel → (هیچ) ، Domain → SharedKernel ، Application → Domain ، Infrastructure → Application ، Api → همه
/// </summary>
public class ArchitectureRuleTests
{
    private static Assembly Load(string name) => Assembly.Load(name);

    private static readonly Assembly SharedKernel = Load("AftabShop.SharedKernel");
    private static readonly Assembly OrderingDomain = Load("AftabShop.Domain");
    private static readonly Assembly Application = Load("AftabShop.Application");
    private static readonly Assembly Infrastructure = Load("AftabShop.Infrastructure");
    private static readonly Assembly Catalog = Load("AftabShop.Catalog");
    private static readonly Assembly Integration = Load("AftabShop.Integration");

    private static IEnumerable<string> ReferencedAssemblyNames(Assembly assembly)
        => assembly.GetReferencedAssemblies().Select(reference => reference.Name ?? string.Empty);

    [Fact]
    public void هسته_ی_مشترک_به_هیچ_پروژه_ای_وابسته_نیست()
    {
        var forbidden = new[] { "AftabShop.Domain", "AftabShop.Application", "AftabShop.Infrastructure", "AftabShop.Catalog", "AftabShop.Api" };

        Assert.DoesNotContain(ReferencedAssemblyNames(SharedKernel), name => forbidden.Contains(name));
    }

    [Fact]
    public void دامنه_ی_سفارش_به_زیرساخت_و_اپلیکیشن_وابسته_نیست()
    {
        var references = ReferencedAssemblyNames(OrderingDomain).ToList();

        Assert.Contains("AftabShop.SharedKernel", references);
        Assert.DoesNotContain("AftabShop.Application", references);
        Assert.DoesNotContain("AftabShop.Infrastructure", references);
        Assert.DoesNotContain("Microsoft.EntityFrameworkCore", references);
        Assert.DoesNotContain("Microsoft.AspNetCore", references);
    }

    [Fact]
    public void لایه_ی_اپلیکیشن_به_زیرساخت_و_API_وابسته_نیست()
    {
        var references = ReferencedAssemblyNames(Application).ToList();

        Assert.DoesNotContain("AftabShop.Infrastructure", references);
        Assert.DoesNotContain("AftabShop.Api", references);
        Assert.DoesNotContain("Microsoft.EntityFrameworkCore", references);
        Assert.DoesNotContain("Microsoft.AspNetCore", references);
    }

    [Fact]
    public void کاتالوگ_به_دامنه_و_زیرساخت_سفارش_وابسته_نیست()
    {
        var references = ReferencedAssemblyNames(Catalog).ToList();

        Assert.DoesNotContain("AftabShop.Domain", references);
        Assert.DoesNotContain("AftabShop.Infrastructure", references);

        // اما برای مصرف رویداد یکپارچه‌سازی، به قرارداد لایه‌ی اپلیکیشن نیاز دارد
        Assert.Contains("AftabShop.Application", references);
    }

    [Fact]
    public void تنها_پروژه_ی_مبدل_هر_دو_طرف_را_می_بیند()
    {
        var references = ReferencedAssemblyNames(Integration).ToList();

        Assert.Contains("AftabShop.Catalog", references);
        Assert.Contains("AftabShop.Application", references);

        // و هیچ ماژول دیگری نباید هم‌زمان به کاتالوگ و سفارش وابسته باشد
        Assert.DoesNotContain("AftabShop.Catalog", ReferencedAssemblyNames(Infrastructure));
        Assert.DoesNotContain("AftabShop.Catalog", ReferencedAssemblyNames(OrderingDomain));
        Assert.DoesNotContain("AftabShop.Catalog", ReferencedAssemblyNames(Application));
    }

    [Fact]
    public void همه_ی_Aggregate_ها_sealed_هستند()
    {
        var aggregateTypes = new[] { OrderingDomain, Catalog }
            .SelectMany(assembly => assembly.GetTypes())
            .Where(type => type is { IsClass: true, IsAbstract: false })
            .Where(type => InheritsAggregateRoot(type))
            .ToList();

        Assert.NotEmpty(aggregateTypes);
        Assert.All(aggregateTypes, type => Assert.True(type.IsSealed, $"Aggregate «{type.Name}» باید sealed باشد."));
    }

    [Fact]
    public void دارایی_های_دامنه_setter_عمومی_ندارند()
    {
        var violations = new[] { OrderingDomain, Catalog }
            .SelectMany(assembly => assembly.GetTypes())
            .Where(type => type.Namespace?.Contains("Domain", StringComparison.Ordinal) == true && type is { IsClass: true })
            .SelectMany(type => type.GetProperties(BindingFlags.Public | BindingFlags.Instance))
            .Where(property => property.SetMethod is { IsPublic: true })
            .Select(property => $"{property.DeclaringType?.Name}.{property.Name}")
            .ToList();

        Assert.True(violations.Count == 0,
            "این خصوصیات setter عمومی دارند و ناورداهای دامنه را قابل شکستن می‌کنند: " + string.Join("، ", violations));
    }

    [Fact]
    public void نام_گذاری_هندلرها_و_فرمان‌ها_یکدست_است()
    {
        var handlerTypes = Application.GetTypes()
            .Where(type => type is { IsClass: true, IsAbstract: false } && type.Name.EndsWith("Handler", StringComparison.Ordinal))
            .ToList();

        Assert.NotEmpty(handlerTypes);
        Assert.All(handlerTypes, handler =>
        {
            var hasHandleMethod = handler.GetMethods().Any(method => method.Name == "HandleAsync");
            Assert.True(hasHandleMethod, $"هندلر «{handler.Name}» متد HandleAsync ندارد.");
        });
    }

    private static bool InheritsAggregateRoot(Type type)
    {
        for (var current = type.BaseType; current is not null; current = current.BaseType)
            if (current.IsGenericType && current.GetGenericTypeDefinition().Name.StartsWith("AggregateRoot", StringComparison.Ordinal))
                return true;

        return false;
    }
}
