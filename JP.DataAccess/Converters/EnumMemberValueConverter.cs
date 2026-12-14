using System.Reflection;
using System.Runtime.Serialization;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace JP.DataAccess.Converters;

/// <summary>
/// Converts C# enums decorated with <see cref="EnumMemberAttribute"/> to and from exact PostgreSQL snake_case text values.
/// Also provides SQL <c>CHECK</c> constraint value list generation.
/// </summary>
public sealed class EnumMemberValueConverter<TEnum> : ValueConverter<TEnum, string>
    where TEnum : struct, Enum
{
    private static readonly Dictionary<TEnum, string> ToDbMap = BuildToDbMap();
    private static readonly Dictionary<string, TEnum> FromDbMap = ToDbMap.ToDictionary(kv => kv.Value, kv => kv.Key, StringComparer.Ordinal);

    public EnumMemberValueConverter()
        : base(
            v => ToDbMap[v],
            v => FromDbMap[v])
    {
    }

    /// <summary>Returns all PostgreSQL string literals for use in a <c>CHECK</c> constraint.</summary>
    public static string ToSqlInList()
        => string.Join(", ", ToDbMap.Values.Select(v => $"'{v}'"));

    private static Dictionary<TEnum, string> BuildToDbMap()
    {
        var map = new Dictionary<TEnum, string>();
        foreach (var value in Enum.GetValues<TEnum>())
        {
            var member = typeof(TEnum).GetField(value.ToString());
            var attr = member?.GetCustomAttribute<EnumMemberAttribute>();
            map[value] = attr?.Value ?? value.ToString().ToLowerInvariant();
        }
        return map;
    }
}
