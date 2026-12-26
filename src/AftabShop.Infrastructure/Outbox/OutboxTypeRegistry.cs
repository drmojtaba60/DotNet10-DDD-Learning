using System.Collections.Concurrent;
using System.Reflection;
using AftabShop.Application.IntegrationEvents;

namespace AftabShop.Infrastructure.Outbox;

/// <summary>
/// نقشه‌ی «نام نوع → نوع رویداد» برای بازسازی رویدادها از جدول Outbox.
/// چرا از اسمبلی اسکن می‌کنیم؟ چون ثبت دستی هر رویداد جدید، روزی فراموش می‌شود و
/// پیام‌ها بی‌صدا در Outbox می‌مانند (یک باگ بسیار سخت برای تشخیص).
/// </summary>
public static class OutboxTypeRegistry
{
    private static readonly ConcurrentDictionary<string, Type> TypesByName = Load();

    public static Type Resolve(string typeName)
        => TypesByName.TryGetValue(typeName, out var type)
            ? type
            : throw new InvalidOperationException($"نوع رویداد «{typeName}» در ثبت Outbox پیدا نشد.");

    private static ConcurrentDictionary<string, Type> Load()
    {
        var assembly = typeof(IIntegrationEvent).Assembly;

        var types = assembly.GetTypes()
            .Where(type => type is { IsClass: true, IsAbstract: false } && typeof(IIntegrationEvent).IsAssignableFrom(type));

        var map = new ConcurrentDictionary<string, Type>(StringComparer.Ordinal);
        foreach (var type in types)
            map[type.FullName ?? type.Name] = type;

        return map;
    }
}
