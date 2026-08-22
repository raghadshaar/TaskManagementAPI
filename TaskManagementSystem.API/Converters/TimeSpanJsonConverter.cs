using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace TaskManagementSystem.API.Converters;

public class TimeSpanJsonConverter : JsonConverter<TimeSpan?>
{
    public override TimeSpan? Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options)
    {
        if (reader.TokenType == JsonTokenType.Null)
            return null;

        var value = reader.GetString();

        if (string.IsNullOrWhiteSpace(value))
            return null;

        return TimeSpan.Parse(value, CultureInfo.InvariantCulture);
    }

    public override void Write(
        Utf8JsonWriter writer,
        TimeSpan? value,
        JsonSerializerOptions options)
    {
        if (value.HasValue)
        {
            writer.WriteStringValue(
                value.Value.ToString(@"hh\:mm\:ss"));
        }
        else
        {
            writer.WriteNullValue();
        }
    }
}