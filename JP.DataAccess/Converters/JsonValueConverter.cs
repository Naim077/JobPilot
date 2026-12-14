using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace JP.DataAccess.Converters;

/// <summary>
/// Serializes and deserializes typed JSON value objects to/from <c>nvarchar(max)</c> columns in SQL Server.
/// </summary>
public sealed class JsonValueConverter<T> : ValueConverter<T, string>
{
    private static readonly JsonSerializerOptions SerializerOptions = new(JsonSerializerDefaults.Web);

    public JsonValueConverter()
        : base(
            v => JsonSerializer.Serialize(v, SerializerOptions),
            v => JsonSerializer.Deserialize<T>(v, SerializerOptions)!)
    {
    }

    public static ValueComparer<T> CreateComparer() => new(
        (left, right) => JsonSerializer.Serialize(left, SerializerOptions) == JsonSerializer.Serialize(right, SerializerOptions),
        v => v == null ? 0 : JsonSerializer.Serialize(v, SerializerOptions).GetHashCode(StringComparison.Ordinal),
        v => JsonSerializer.Deserialize<T>(JsonSerializer.Serialize(v, SerializerOptions), SerializerOptions)!);
}

public static class JsonPropertyBuilderExtensions
{
    /// <summary>Configures a property as a JSON-serialized <c>nvarchar(max)</c> column.</summary>
    public static PropertyBuilder<TProperty> HasJsonColumn<TProperty>(
        this PropertyBuilder<TProperty> builder,
        string columnName)
        => builder
            .HasColumnName(columnName)
            .HasColumnType("nvarchar(max)")
            .HasConversion(new JsonValueConverter<TProperty>(), JsonValueConverter<TProperty>.CreateComparer());
}
